using EasyEPlanner;
using EplanDevice;
using Moq;
using NUnit.Framework;
using StaticHelper;
using System.Collections.Generic;
using System.Reflection;
using TechObject;

namespace Tests.EplanDevices
{
    public class DeviceSynchronizerTest
    {
        private const int NotChanged = -2;
        private const int Deleted = -1;

        [Test]
        public void Synchronize_RenamedDevice_ChangesIndex()
        {
            var first = CreateFunction();
            var second = CreateFunction();

            var indexes = Synchronize(
                new List<IODevice>
                {
                    CreateDevice("OBJ1V1", first),
                    CreateDevice("OBJ1V3", second),
                },
                new List<IODevice>
                {
                    CreateDevice("OBJ1V0", second),
                    CreateDevice("OBJ1V1", first),
                });

            Assert.AreEqual(new[] { 1, 0 }, indexes);
        }

        [Test]
        public void Synchronize_DeviceIsNotReadAnymore_DeletesBinding()
        {
            var first = CreateFunction();

            // Например, второму устройству дали уже занятое имя
            var indexes = Synchronize(
                new List<IODevice>
                {
                    CreateDevice("OBJ1V1", first),
                    CreateDevice("OBJ1V2", CreateFunction()),
                },
                new List<IODevice> { CreateDevice("OBJ1V1", first) });

            Assert.AreEqual(new[] { NotChanged, Deleted }, indexes);
        }

        [Test]
        public void Synchronize_NoDevicesAnymore_DeletesBinding()
        {
            var indexes = Synchronize(
                new List<IODevice> { CreateDevice("OBJ1V1", CreateFunction()) },
                new List<IODevice>());

            Assert.AreEqual(new[] { Deleted }, indexes);
        }

        private static int[] Synchronize(List<IODevice> before,
            List<IODevice> after)
        {
            var devices = before;
            var reader = new Mock<IDeviceReader>();
            reader.SetupGet(r => r.Devices).Returns(() => devices);
            reader.SetupGet(r => r.DevicesCount).Returns(() => devices.Count);
            reader.Setup(r => r.CopyDevices(It.IsAny<IODevice[]>()))
                .Callback<IODevice[]>(array => devices.CopyTo(array));
            reader.Setup(r => r.Read()).Callback(() => devices = after);

            int[] indexes = null;
            var techObjectManager = new Mock<ITechObjectManager>();
            techObjectManager.Setup(m => m.Synch(It.IsAny<int[]>()))
                .Callback<int[]>(array => indexes = array);

            var synchronizer = new DeviceSynchronizer(reader.Object);
            typeof(DeviceSynchronizer).GetField("techObjectManager",
                BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(synchronizer, techObjectManager.Object);

            synchronizer.Synchronize();
            return indexes;
        }

        private static IODevice CreateDevice(string name,
            IEplanFunction function) =>
            new V(name, name, string.Empty, 1, "OBJ", 1, string.Empty)
            {
                Function = function
            };

        private static IEplanFunction CreateFunction() =>
            Mock.Of<IEplanFunction>(f => f.IsValid && f.IsMainFunction && !f.Off);
    }
}
