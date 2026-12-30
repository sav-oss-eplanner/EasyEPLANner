using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using TechObject;


namespace EasyEplannerTests
{
    public class ParamsManagerTest
    {
        [TestCase(ParamsManager.ParFloatRuntimeLuaName)]
        [TestCase(ParamsManager.ParUintLuaName)]
        [TestCase(ParamsManager.ParUintRuntimeLuaName)]
        public void UpdateOnGenericTechObject_UpdatesEachGroupFromTheSameGroup(
            string group)
        {
            // Раньше все группы обновлялись по параметрам float типового
            // объекта. Параметр FLOAT здесь для проверки: он не должен попасть
            // в другую группу.
            var generic = new ParamsManager();
            generic.AddParam(ParamsManager.ParFloatLuaName, "Float", 1, "c", "FLOAT");
            generic.AddParam(group, "Новое имя", 0, "c", "NAME");
            var inherited = new ParamsManager();
            inherited.AddParam(group, "Старое имя", 0, "шт", "NAME");

            inherited.UpdateOnGenericTechObject(generic);

            var parameters = GetGroup(inherited, group);
            Assert.Multiple(() =>
            {
                Assert.AreEqual(1, parameters.Parameters.Count());
                Assert.AreEqual("NAME", parameters.GetParam(0).GetNameLua());
                Assert.AreEqual("Новое имя", parameters.GetParam(0).GetName());
            });
        }

        [TestCase(ParamsManager.ParFloatRuntimeLuaName)]
        [TestCase(ParamsManager.ParUintLuaName)]
        [TestCase(ParamsManager.ParUintRuntimeLuaName)]
        public void CreateGenericByTechObjects_CreatesMissingGroup(string group)
        {
            // У нового типового объекта есть только группа float, остальные
            // создаются вместе с первым параметром. Раньше здесь было
            // исключение NullReferenceException.
            var sources = new[] { new ParamsManager(), new ParamsManager() };
            foreach (var source in sources)
                source.AddParam(group, "Имя", 0, "c", "NAME");
            var generic = new ParamsManager();

            generic.CreateGenericByTechObjects(sources);

            var parameters = GetGroup(generic, group);
            Assert.Multiple(() =>
            {
                Assert.AreEqual("NAME", parameters.GetParam(0).GetNameLua());
                // Сравниваем сохраненный текст: в нем видно, что параметр не
                // получил лишних полей (значение, операция)
                Assert.AreEqual(
                    GetGroup(sources[0], group).SaveAsLuaTable(""),
                    parameters.SaveAsLuaTable(""));
            });
        }

        private static Params GetGroup(ParamsManager paramsManager,
            string luaName) => paramsManager.Items.OfType<Params>()
                .Single(group => group.LuaName == luaName);

        [TestCase(ParamsManager.ParFloatLuaName, 1.2, "1.2")]
        [TestCase(ParamsManager.ParFloatRuntimeLuaName, 1.5, "0")]
        [TestCase(ParamsManager.ParUintLuaName, 1, "1")]
        [TestCase(ParamsManager.ParUintRuntimeLuaName, 4, "0")]
        [TestCase(ParamsManager.ParFloatLuaName, "not number", "0")]
        public void AddParamTest(string group, object valueObj, string expectedValue)
        {
            var paramsManager = new ParamsManager();

            var param = paramsManager.AddParam(group, "par1", valueObj, "с.", "P_PAR1");

            Assert.IsNotNull(param);
            Assert.AreEqual(expectedValue, param.GetValue());
        }

        [Test]
        public void Autocomplete()
        {
            var baseTechObject = new BaseTechObject()
            {
                Name = "Объект",
                EplanName = "Object",
                BaseOperations = new List<BaseOperation>()
                {
                    new BaseOperation(null)
                    {
                        LuaName = "Operation_1",
                        Name = "Операция 1",
                        DefaultPosition = 1,
                        Parameters = new List<IBaseFloatParameter>()
                        {
                            new BaseFloatParameter("PAR_1", "Параметр 1", 0, "шт"),
                            new BaseFloatParameter("PAR_2", "Параметр 2", 1.4, "шт"),
                        }
                    },
                    new BaseOperation(null)
                    {
                        LuaName = "Operation_2",
                        Name = "Операция 2",
                        DefaultPosition = 2,
                        Parameters = new List<IBaseFloatParameter>()
                        {
                            new BaseFloatParameter("PAR_1", "Параметр 1", 0, "шт"),
                            new BaseFloatParameter("PAR_3", "Параметр 3", 1, "шт"),
                        }
                    },
                    new BaseOperation(null)
                    {
                        LuaName = "Operation_3",
                        Name = "Операция 3",
                        DefaultPosition = 3,
                        Parameters = new List<IBaseFloatParameter>()
                        {
                            new BaseFloatParameter("PAR_2", "Параметр 2", 0, "шт"),
                        }
                    },
                },
            };
            baseTechObject.ParamsManager.AddFloatParam("Общий параметр 1", 0, "шт", "SYS_PAR1");


            var techObject = new TechObject.TechObject("", getN => 1, 1, 2, "", -1, "", "", baseTechObject);
            techObject.SetUpFromBaseTechObject();

            var paramsManager = techObject.GetParamsManager();
            paramsManager.Autocomplete();

            Assert.Multiple(() =>
            {
                Assert.AreEqual("PAR_1", paramsManager.Float.GetParam(20).GetNameLua());
                Assert.AreEqual("PAR_2", paramsManager.Float.GetParam(21).GetNameLua());
                Assert.AreEqual("P", paramsManager.Float.GetParam(22).GetNameLua());
                Assert.AreEqual("P", paramsManager.Float.GetParam(23).GetNameLua());

                Assert.AreEqual("PAR_3", paramsManager.Float.GetParam(30).GetNameLua());
                Assert.AreEqual("P", paramsManager.Float.GetParam(31).GetNameLua());
                Assert.AreEqual("P", paramsManager.Float.GetParam(32).GetNameLua());

                Assert.AreEqual("1 2", paramsManager.Float.GetParam(20).Operations);
                Assert.AreEqual("1.4", paramsManager.Float.GetParam(21).GetValue());
                Assert.AreEqual("1", paramsManager.Float.GetParam(30).GetValue());

                Assert.IsNull(paramsManager.Float.GetParam(40));
            });
        }
    }
}
