using EasyEPlanner;
using EasyEPlanner.Binding.View;
using EasyEPlanner.Devices.View;
using IO.View;
using NUnit.Framework;
using System;
using System.Reflection;
using System.Runtime.Serialization;
using System.Threading;
using System.Windows.Forms;

namespace EasyEplannerTests.ProjectContext
{
    [TestFixture]
    [Apartment(ApartmentState.STA)]
    public class StandaloneContextMenuTest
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
        public void DevicesContextMenu_OpensInStandaloneModeWithoutEplanApi()
        {
            var view = CreateUninitialized<DevicesViewControl>();
            var menuItem = new ToolStripMenuItem();
            SetField(view, "goToFasMenuItem", menuItem);

            Assert.DoesNotThrow(() => InvokeOpening(view,
                "ContextMenu_Opening"));
            Assert.IsFalse(menuItem.Enabled);
        }

        [Test]
        public void BindingContextMenu_OpensInStandaloneModeWithoutEplanApi()
        {
            var view = CreateUninitialized<BindingViewControl>();
            var menuItem = new ToolStripMenuItem();
            SetField(view, "goToFasMenuItem", menuItem);

            Assert.DoesNotThrow(() => InvokeOpening(view,
                "ContextMenu_Opening"));
            Assert.IsFalse(menuItem.Enabled);
        }

        [Test]
        public void PlcContextMenu_OpensInStandaloneModeWithoutEplanApi()
        {
            var view = CreateUninitialized<IOViewControl>();
            var plcTreeField = typeof(IOViewControl).GetField("StructPLC",
                InstanceFlags);
            var plcTree = Activator.CreateInstance(plcTreeField.FieldType);
            SetField(view, "StructPLC", plcTree);

            foreach (string fieldName in new[]
            {
                "shiftModulesToolStripMenuItem",
                "goToFasToolStripMenuItem",
                "reserveErrorClampsToolStripMenuItem",
                "restoreDeletedModulesToolStripMenuItem",
                "deleteUndefinedModuleToolStripMenuItem",
            })
            {
                SetField(view, fieldName, new ToolStripMenuItem());
            }

            Assert.DoesNotThrow(() => InvokeOpening(view,
                "StructPLCContextMenu_Opening"));
            Assert.Multiple(() =>
            {
                Assert.IsFalse(((ToolStripMenuItem)GetField(view,
                    "shiftModulesToolStripMenuItem")).Enabled);
                Assert.IsFalse(((ToolStripMenuItem)GetField(view,
                    "goToFasToolStripMenuItem")).Enabled);
                Assert.IsFalse(((ToolStripMenuItem)GetField(view,
                    "restoreDeletedModulesToolStripMenuItem")).Enabled);
                Assert.IsFalse(((ToolStripMenuItem)GetField(view,
                    "deleteUndefinedModuleToolStripMenuItem")).Enabled);
            });
        }

        private static T CreateUninitialized<T>() where T : class =>
            (T)FormatterServices.GetUninitializedObject(typeof(T));

        private static void SetField(object instance, string fieldName,
            object value)
        {
            instance.GetType().GetField(fieldName, InstanceFlags)
                .SetValue(instance, value);
        }

        private static object GetField(object instance, string fieldName) =>
            instance.GetType().GetField(fieldName, InstanceFlags)
                .GetValue(instance);

        private static void InvokeOpening(object instance, string methodName)
        {
            instance.GetType().GetMethod(methodName, InstanceFlags)
                .Invoke(instance, new object[] { null, new System.ComponentModel.CancelEventArgs() });
        }
    }
}
