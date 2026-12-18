using EasyEPlanner;
using IO;
using IO.ViewModel;
using Moq;
using NUnit.Framework;
using System.Reflection;

namespace IOTests
{
    public class ClampFunctionalTextBinderTest
    {
        private static readonly BindingFlags InstanceFlags =
            BindingFlags.Instance | BindingFlags.NonPublic;

        private bool savedStandalone;

        [SetUp]
        public void SetUp()
        {
            var projectManager = ProjectManager.GetInstance();
            var field = typeof(ProjectManager).GetField("isStandalone",
                InstanceFlags);
            savedStandalone = (bool)field.GetValue(projectManager);
            field.SetValue(projectManager, true);
        }

        [TearDown]
        public void TearDown()
        {
            typeof(ProjectManager).GetField("isStandalone", InstanceFlags)
                .SetValue(ProjectManager.GetInstance(), savedStandalone);
        }

        [Test]
        public void TryApply_InStandaloneMode_DoesNotTouchEplanApi()
        {
            // В standalone нет ни функции EPLAN, ни загружаемых сборок EPLAN
            // API, поэтому правка функционального текста клеммы ничего не
            // меняет и не должна обращаться к EPLAN-обёртке.
            var clamp = Mock.Of<IClamp>();

            Assert.IsFalse(ClampFunctionalTextBinder.TryApply(clamp, "Резерв"));
        }
    }
}
