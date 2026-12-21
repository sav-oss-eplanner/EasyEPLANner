using EplanDevice;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace IOTests
{
    public class IOLinkCalculatorTest
    {
        private const string TestModuleName = "Test AXL F IOL8 VTUG sizing";

        [TearDown]
        public void RemoveTestModuleInfo()
        {
            IO.IOModuleInfo.Modules.RemoveAll(module =>
                module.Name == TestModuleName);
        }

        [Test]
        public void CalculateForPhoenixContact_UsesVtugRuntimeSizeForNextPort()
        {
            var addressesIn = Enumerable.Repeat(-1, 80).ToArray();
            var addressesOut = Enumerable.Repeat(-1, 80).ToArray();
            IO.IOModuleInfo.AddModuleInfo(
                (int)IO.IOManager.IOLinkModules.PhoenixContactStandard,
                TestModuleName,
                "Test IO-Link module",
                (int)IO.IOModuleInfo.ADDRESS_SPACE_TYPE.AOAIDODI,
                "IO-Link Master",
                "AXL F",
                new[] { 30, 31, 70, 73 },
                new List<List<int>>(),
                addressesIn,
                addressesOut,
                512,
                512,
                32,
                32,
                0,
                "Orange");

            var moduleInfo = IO.IOModuleInfo.GetModuleInfo(
                TestModuleName, out _);
            var module = new IO.IOModule(192, 192, moduleInfo);
            var firstSensor = CreateVtug("Sensor 1", "V_IOLINK_VTUG_DO1");
            firstSensor.IOLinkProperties.SizeIn = 2;
            firstSensor.IOLinkProperties.SizeOut = 1;
            var secondSensor = CreateVtug("Sensor 2", "V_IOLINK_VTUG_DO1");
            secondSensor.IOLinkProperties.SizeIn = 2;
            secondSensor.IOLinkProperties.SizeOut = 1;
            var vtug = CreateVtug("VTUG", "V_IOLINK_VTUG_DO1_FB_OFF");
            vtug.IOLinkProperties.SizeIn = 0;
            vtug.IOLinkProperties.SizeOut = 0;
            vtug.SetRuntimeParameter("R_VTUG_SIZE", 2);
            var followingDevice = CreateG("G_IOL_4", "PXC.1252696");

            module.AssignChannelToDevice(30, firstSensor,
                firstSensor.GetChannels(
                    IO.IOModuleInfo.ADDRESS_SPACE_TYPE.AO, "", "")[0]);
            module.AssignChannelToDevice(31, secondSensor,
                secondSensor.GetChannels(
                    IO.IOModuleInfo.ADDRESS_SPACE_TYPE.AO, "", "")[0]);
            module.AssignChannelToDevice(70, vtug,
                vtug.GetChannels(
                    IO.IOModuleInfo.ADDRESS_SPACE_TYPE.AO, "", "")[0]);
            module.AssignChannelToDevice(73, followingDevice,
                followingDevice.GetChannels(
                    IO.IOModuleInfo.ADDRESS_SPACE_TYPE.AO, "", "")[0]);

            module.CalculateIOLinkAdresses();

            Assert.AreEqual(7, module.Info.ChannelAddressesOut[70]);
            Assert.AreEqual(7, module.Info.ChannelAddressesIn[70]);
            Assert.AreEqual(9, module.Info.ChannelAddressesOut[73]);
            Assert.AreEqual(9, module.Info.ChannelAddressesIn[73]);
        }

        private static G CreateG(string name, string article)
        {
            var device = new G(name, name, string.Empty, 0, string.Empty, 0,
                article);
            Assert.That(device.SetSubType("G_IOL_4"), Is.Empty);
            return device;
        }

        private static V CreateVtug(string name, string subtype)
        {
            var device = new V(name, name, string.Empty, 0, string.Empty, 0,
                "IFM.IFT203");
            Assert.That(device.SetSubType(subtype), Is.Empty);
            return device;
        }
    }
}
