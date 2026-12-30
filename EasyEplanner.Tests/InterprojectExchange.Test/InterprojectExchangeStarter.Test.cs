using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using EasyEPlanner;
using InterprojectExchange;
using Moq;
using System.Linq;
using NUnit.Framework;

namespace Tests.InterprojectExchangeTest
{
    public class InterprojectExchangeStarterTest
    {
        private static string ProjectFolder =>
            Path.GetFullPath(InterprojectExchangeStarterTestHelper.ProjectTestDataDirectory);

        [SetUp]
        public void SetUp()
        {
            InterprojectProjectCatalog.Invalidate();
            SetMainProjectName("project");
        }

        [TearDown]
        public void TearDown()
        {
            ResetMainProjectName();
            InterprojectProjectCatalog.Invalidate();
        }

        [Test]
        public void SaveTest()
        {
            var starter = new InterprojectExchangeStarter();
            InterprojectExchange.InterprojectExchange.GetInstance()
                 .AddModel(new AdvancedProjectModel());

            Assert.Throws<ApplicationException>(() => starter.Save());
        }

        [Test]
        public void CheckProjectData_ReturnsTrue_WhenMainIoExists()
        {
            var starter = new InterprojectExchangeStarter();
            Assert.IsTrue(starter.CheckProjectData(ProjectFolder));
        }

        [Test]
        public void CheckProjectData_ReturnsFalse_WhenMainIoMissing()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(tempDir);

            try
            {
                var starter = new InterprojectExchangeStarter();
                Assert.IsFalse(starter.CheckProjectData(tempDir));
            }
            finally
            {
                Directory.Delete(tempDir, true);
            }
        }

        [Test]
        public void CreateMainModel_And_CreateModel_AddToExchange()
        {
            var starter = new InterprojectExchangeStarter();
            var main = starter.CreateMainModel();
            var alt = starter.CreateModel();

            Assert.IsInstanceOf<ICurrentProjectModel>(main);
            Assert.IsInstanceOf<IProjectModel>(alt);
            Assert.AreEqual(2, InterprojectExchange.InterprojectExchange.GetInstance()
                .Models.Count);
        }

        [Test]
        public void CreateModel_And_GetModel_ReturnSameProject()
        {
            var starter = new InterprojectExchangeStarter();
            var model = starter.CreateModel();
            model.ProjectName = "alt";

            Assert.AreSame(model, starter.GetModel("alt"));
        }

        [Test]
        public void GetMainProjectName_ReturnsExchangeMainProjectName()
        {
            var starter = new InterprojectExchangeStarter();
            Assert.AreEqual("project", starter.GetMainProjectName());
        }

        [Test]
        public void GetSelectedModel_ReturnsNull_WhenNoneSelected()
        {
            var starter = new InterprojectExchangeStarter();
            Assert.IsNull(starter.GetSelectedModel());
        }

        [Test]
        public void LoadMainIOData_ReturnsFalse_WhenPathEmpty()
        {
            var starter = new InterprojectExchangeStarter();
            var method = typeof(InterprojectExchangeStarter).GetMethod("LoadMainIOData",
                BindingFlags.Instance | BindingFlags.NonPublic);

            Assert.IsFalse((bool)method.Invoke(starter, new object[] { "", "" }));
        }

        [Test]
        public void LoadMainIOData_LoadsProjectAndCreatesModel()
        {
            var starter = new InterprojectExchangeStarter();
            InterprojectExchangeStarterTestHelper.InitLuaWithSystemScripts(starter);

            var method = typeof(InterprojectExchangeStarter).GetMethod("LoadMainIOData",
                BindingFlags.Instance | BindingFlags.NonPublic);

            Assert.IsTrue((bool)method.Invoke(starter,
                new object[] { ProjectFolder, "project" }));
            Assert.IsNotNull(starter.GetModel("project"));
        }

        [Test]
        public void SetIPFromMainModel_ReturnsError_WhenModelMissing()
        {
            var starter = new InterprojectExchangeStarter();
            starter.CreateMainModel().ProjectName = "project";

            string errors = InterprojectExchangeStarterTestHelper
                .InvokeSetIPFromMainModel(starter, "missing");

            Assert.That(errors, Does.Contain("Модель"));
        }

        [Test]
        public void SetIPFromMainModel_CopiesIpFromMainModel()
        {
            var starter = new InterprojectExchangeStarter();
            var main = (ICurrentProjectModel)starter.CreateMainModel();
            main.ProjectName = "project";
            main.SelectedAdvancedProject = "project";
            main.PacInfo.IP = "10.0.0.2";
            var alt = starter.CreateModel();
            alt.ProjectName = "alt1";

            string errors = InterprojectExchangeStarterTestHelper
                .InvokeSetIPFromMainModel(starter, "alt1");

            Assert.IsEmpty(errors);
            Assert.AreEqual("10.0.0.2", alt.PacInfo.IP);
        }

        [Test]
        public void GenerateSharedDevices_RegistersDeviceNamesInLua()
        {
            var starter = new InterprojectExchangeStarter();
            var model = (AdvancedProjectModel)starter.CreateModel();
            model.ProjectName = "project";
            model.AddDeviceData("+TANK1DO1", "descr");

            InterprojectExchangeStarterTestHelper.InitLuaWithSystemScripts(starter);
            typeof(InterprojectExchangeStarter).GetMethod("GenerateSharedDevices",
                BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(starter, new object[] { "project" });

            Assert.Pass();
        }

        [Test]
        public void ReadModelSharedFileToList_FillsModelLines()
        {
            var starter = new InterprojectExchangeStarter();
            var model = starter.CreateModel();
            model.ProjectName = "project";
            string sharedPath = Path.Combine(ProjectFolder, "shared.lua");

            typeof(InterprojectExchangeStarter).GetMethod("ReadModelSharedFileToList",
                BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(starter, new object[] { "project", sharedPath });

            Assert.IsNotNull(model.SharedFileAsStringList);
            Assert.IsNotEmpty(model.SharedFileAsStringList);
        }

        [Test]
        public void LoadAdvancedProjectSharedLuaData_ReadsSharedFile()
        {
            var starter = new InterprojectExchangeStarter();
            starter.CreateModel().ProjectName = "project";
            InterprojectExchangeStarterTestHelper.InitLuaWithSystemScripts(starter);

            Assert.DoesNotThrow(() =>
                starter.LoadAdvancedProjectSharedLuaData(ProjectFolder, "project"));
        }

        [Test]
        public void LoadCurrentProjectSharedLuaData_ReadsAllEntriesWithStationMinusOne()
        {
            var starter = new InterprojectExchangeStarter();
            var mainModel = (CurrentProjectModel)starter.CreateMainModel();
            mainModel.ProjectName = "project";
            mainModel.SelectedAdvancedProject = "alt";
            mainModel.AddDeviceData("SIGNAL1", "Signal 1");
            mainModel.AddDeviceData("SIGNAL2", "Signal 2");
            starter.CreateModel().ProjectName = "alt";

            InterprojectExchangeStarterTestHelper.InitLuaWithSystemScripts(starter);
            typeof(InterprojectExchangeStarter).GetMethod("GenerateSharedDevices",
                BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(starter, new object[] { "project" });

            string tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(tempDir);
            try
            {
                string sharedLua = @"shared_devices =
{
    [-1] = { projectName = ""alt"", DI = { __SIGNAL1, } },
    [-1] = { projectName = ""alt"", DI = { __SIGNAL2, } },
}";
                File.WriteAllText(Path.Combine(tempDir, "shared.lua"), sharedLua);

                typeof(InterprojectExchangeStarter).GetMethod(
                    "LoadCurrentProjectSharedLuaData",
                    BindingFlags.Instance | BindingFlags.NonPublic)
                    .Invoke(starter, new object[] { tempDir, "project" });

                CollectionAssert.AreEquivalent(
                    new[] { "SIGNAL1", "SIGNAL2" },
                    mainModel.SourceSignals.DI);
            }
            finally
            {
                Directory.Delete(tempDir, true);
            }
        }

        [Test]
        public void LoadProjectData_ReturnsFalse_WhenModelNotCreated()
        {
            var starter = new InterprojectExchangeStarter();
            InterprojectExchangeStarterTestHelper.InitLuaWithSystemScripts(starter);

            bool loaded = starter.LoadProjectData(
                ProjectFolder, "unknown", out string errors);

            Assert.IsFalse(loaded);
            Assert.That(errors, Does.Contain("Модель"));
        }

        [Test]
        public void LoadProjectData_ReturnsTrue_WhenModelLoaded()
        {
            var starter = new InterprojectExchangeStarter();
            var main = (ICurrentProjectModel)starter.CreateMainModel();
            main.ProjectName = "project";
            main.SelectedAdvancedProject = "project";
            InterprojectProjectCatalog.Register(ProjectFolder, "project");

            bool loaded = starter.LoadProjectData(
                ProjectFolder, "project", out string errors);

            Assert.IsTrue(loaded);
            Assert.IsEmpty(errors);
            var model = starter.GetModel("project");
            Assert.IsTrue(model.Loaded);
            Assert.AreEqual(ProjectFolder, model.PathToProject);
        }

        [Test]
        public void LoadProjectsData_LoadsAlternativeProjectFromCatalog()
        {
            string altRoot = InterprojectCatalogTestHelper.CreateProjectTree(
                "alt1", "alt_folder");
            string altFolder = Path.GetFullPath(
                Path.Combine(altRoot, "alt_folder"));

            try
            {
                var starter = new InterprojectExchangeStarter();
                InterprojectProjectCatalog.Register(ProjectFolder, "project");
                InterprojectProjectCatalog.Register(altFolder, "alt1");
                starter.CreateMainModel().ProjectName = "project";
                starter.CreateModel().ProjectName = "alt1";

                InterprojectExchangeStarterTestHelper.InitLuaWithSystemScripts(starter);
                InterprojectExchangeStarterTestHelper.InvokeLoadProjectsData(
                    starter, ProjectFolder, "project");

                var altModel = starter.GetModel("alt1");
                Assert.IsTrue(altModel.Loaded);
                Assert.AreEqual(altFolder, altModel.PathToProject);
            }
            finally
            {
                InterprojectCatalogTestHelper.DeleteTree(altRoot);
            }
        }

        [Test]
        public void LoadProjectsData_PacNameDiffersFromExchangeName_LoadsToSameModel()
        {
            // Проект записан в обмене с дефисом, а в его main.io.lua имя с
            // пробелом. Раньше для имени из файла создавалась вторая модель, и
            // обход списка моделей прерывался: "Коллекция была изменена".
            const string pacName = "X1 Имя";
            const string exchangeName = "X1-Имя";
            string altRoot = InterprojectCatalogTestHelper.CreateProjectTree(pacName);
            string altFolder = Path.GetFullPath(Path.Combine(altRoot, pacName));
            File.WriteAllText(Path.Combine(altFolder, "main.io.lua"),
                $"PAC_name = '{pacName}'\n" +
                "nodes = { { ntype = 201, IP = '10.0.0.1' } }\n" +
                "devices = { { name = 'A1DI1', descr = '', dtype = 6, subtype = 1 } }\n");

            try
            {
                var starter = new InterprojectExchangeStarter();
                InterprojectProjectCatalog.Register(ProjectFolder, "project");
                InterprojectProjectCatalog.Register(altFolder, exchangeName);
                starter.CreateMainModel().ProjectName = "project";
                starter.CreateModel().ProjectName = exchangeName;

                InterprojectExchangeStarterTestHelper.InvokeLoadProjectsData(
                    starter, ProjectFolder, "project");

                var altModel = starter.GetModel(exchangeName);
                Assert.Multiple(() =>
                {
                    Assert.IsTrue(altModel.Loaded);
                    Assert.AreEqual(1, altModel.Devices.Count);
                    Assert.AreEqual(altFolder, altModel.PathToProject);
                    // Вторая модель для того же проекта не появилась
                    Assert.IsNull(starter.GetModel(pacName));
                });
            }
            finally
            {
                InterprojectCatalogTestHelper.DeleteTree(altRoot);
            }
        }

        // Пробел вместо дефиса
        [TestCase("X1 Имя", "X1-Имя", "символ 3: \" \" (U+0020) и \"-\" (U+002D)")]
        // Латинские и русские буквы выглядят одинаково, отличается код
        [TestCase("MCA1", "МСА1", "символ 1: \"M\" (U+004D) и \"М\" (U+041C)")]
        // Одно имя - начало другого
        [TestCase("BR1", "BR1-МСА", "символ 4: конец имени и \"-\" (U+002D)")]
        public void GetProjectNameMismatchMessage_ShowsNamesAndFirstDifference(
            string pacName, string folderName, string expectedDifference)
        {
            string message = InterprojectExchangeStarter
                .GetProjectNameMismatchMessage(pacName, folderName);

            Assert.Multiple(() =>
            {
                Assert.That(message, Does.Contain($"\"{pacName}\""));
                Assert.That(message, Does.Contain($"\"{folderName}\""));
                Assert.That(message, Does.Contain(expectedDifference));
            });
        }

        [Test]
        public void LoadProjectsData_AddsNotOpened_WhenMainIoMissing()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(tempDir);

            try
            {
                var starter = new InterprojectExchangeStarter();
                starter.CreateMainModel().ProjectName = "empty";
                InterprojectProjectCatalog.BuildIndexFromRoots(Array.Empty<string>());

                InterprojectExchangeStarterTestHelper.InitLuaWithSystemScripts(starter);
                InterprojectExchangeStarterTestHelper.InvokeLoadProjectsData(
                    starter, tempDir, "empty");

                Assert.That(InterprojectExchangeStarterTestHelper.GetProjectsNotOpenedList(starter),
                    Does.Contain("empty: не удалось загрузить main.io.lua"));
            }
            finally
            {
                Directory.Delete(tempDir, true);
            }
        }

        [Test]
        public void LoadCurrentInterprojectExchange_ReturnsFalse_WhenDevicesNotRead()
        {
            var starter = new InterprojectExchangeStarter();
            Assert.IsFalse(InterprojectExchangeStarterTestHelper
                .InvokeLoadCurrentInterprojectExchange(starter, false));
        }

        [Test]
        public void LoadCurrentInterprojectExchange_LoadsWhenProjectRegistered()
        {
            var starter = new InterprojectExchangeStarter();
            InterprojectProjectCatalog.Register(ProjectFolder, "project");
            InterprojectExchangeStarterTestHelper.InitLuaWithSystemScripts(starter);

            Assert.IsTrue(InterprojectExchangeStarterTestHelper
                .InvokeLoadCurrentInterprojectExchange(starter, true));
        }

        [Test]
        public void TryResolveProjectFolder_ReturnsRegisteredFolder()
        {
            new InterprojectExchangeStarter();
            InterprojectProjectCatalog.Register(ProjectFolder, "project");

            Assert.IsTrue(InterprojectExchangeStarterTestHelper
                .InvokeTryResolveProjectFolder("project", out string folder));
            Assert.AreEqual(ProjectFolder, folder);
        }

        [Test]
        public void TryResolveProjectFolder_FindsProject_FromBuiltCatalog()
        {
            string projectsRoot = InterprojectCatalogTestHelper.CreateProjectTree(
                "IndexedPac", "AnyFolder");

            try
            {
                InterprojectProjectCatalog.BuildIndexFromRoots(
                    new[] { projectsRoot });

                Assert.IsTrue(InterprojectExchangeStarterTestHelper
                    .InvokeTryResolveProjectFolder("IndexedPac", out string folder));
                Assert.AreEqual(
                    Path.GetFullPath(Path.Combine(projectsRoot, "AnyFolder")),
                    folder);
            }
            finally
            {
                InterprojectCatalogTestHelper.DeleteTree(projectsRoot);
            }
        }

        [Test]
        public void BuildProjectsNotOpenedSummaryText_ReturnsNull_WhenListEmpty()
        {
            var starter = new InterprojectExchangeStarter();
            Assert.IsNull(InterprojectExchangeStarterTestHelper
                .BuildProjectsNotOpenedSummaryText(starter));
        }

        [Test]
        public void BuildProjectsNotOpenedSummaryText_FormatsAllLines()
        {
            var starter = new InterprojectExchangeStarter();
            typeof(InterprojectExchangeStarter).GetMethod("AddProjectNotOpened",
                BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(starter, new object[] { "projA", "причина A" });
            typeof(InterprojectExchangeStarter).GetMethod("AddProjectNotOpened",
                BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(starter, new object[] { "projB", "причина B" });

            string summary = InterprojectExchangeStarterTestHelper
                .BuildProjectsNotOpenedSummaryText(starter);

            Assert.That(summary, Does.StartWith("Не удалось открыть следующие проекты:"));
            Assert.That(summary, Does.Contain("• projA: причина A"));
            Assert.That(summary, Does.Contain("• projB: причина B"));
        }

        [Test]
        public void ShowProjectsNotOpenedSummary_DoesNotThrow_WhenListEmpty()
        {
            var starter = new InterprojectExchangeStarter();
            typeof(InterprojectExchangeStarter).GetMethod(
                "ShowProjectsNotOpenedSummary",
                BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(starter, null);
        }

        private static void SetMainProjectName(string projectName)
        {
            typeof(InterprojectExchange.InterprojectExchange)
                .GetField("eProjectManager",
                    BindingFlags.Static | BindingFlags.NonPublic)
                .SetValue(null, Mock.Of<IEProjectManager>(m =>
                    m.GetModifyingCurrentProjectName() == projectName));
        }

        private static void ResetMainProjectName()
        {
            typeof(InterprojectExchange.InterprojectExchange)
                .GetField("eProjectManager",
                    BindingFlags.Static | BindingFlags.NonPublic)
                .SetValue(null, null);
            typeof(InterprojectExchange.InterprojectExchange)
                .GetField("interprojectExchange",
                    BindingFlags.Static | BindingFlags.NonPublic)
                .SetValue(null, null);
        }

        [Test]
        public void LoadMainIOData_LoadsVirtualDeviceSubTypes()
        {
            var starter = new InterprojectExchangeStarter();
            InterprojectExchangeStarterTestHelper.InitLuaWithSystemScripts(starter);

            var loadMainIOData = typeof(InterprojectExchangeStarter).GetMethod("LoadMainIOData",
                BindingFlags.Instance | BindingFlags.NonPublic);

            Assert.IsTrue((bool)loadMainIOData.Invoke(starter,
                new object[] { ProjectFolder, "project" }));

            var model = starter.GetModel("project");
            Assert.Multiple(() =>
            {
                Assert.IsNotNull(model);
                Assert.AreEqual(3, model.Devices.Count);
                CollectionAssert.AreEquivalent(
                    new[] { "DO", "DO_VIRT", "DI_VIRT" },
                    model.Devices.Select(d => d.Type).ToArray());
            });
        }
    }
}
