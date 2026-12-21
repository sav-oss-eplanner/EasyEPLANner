using EplanDevice;
using IO;
using NUnit.Framework;

namespace EasyEplannerTests.DeviceTest
{
    public class IOChannelSaveAsLuaTableTest
    {
        [SetUp]
        public void SetUp()
        {
            IOManager.GetInstance().Clear();
        }

        [TearDown]
        public void TearDown()
        {
            IOManager.GetInstance().Clear();
        }

        [Test]
        public void SaveAsLuaTable_UnboundChannel_PreservesPlaceholderPosition()
        {
            var channel = new IODevice.IOChannel("DI", -1, -1, -1,
                "reserve position");

            string actual = channel.SaveAsLuaTable("    ");

            Assert.AreEqual(
                "    {\n" +
                "    -- reserve position\n" +
                "    node          = -1,\n" +
                "    offset        = -1,\n" +
                "    physical_port = -1,\n" +
                "    logical_port  = -1,\n" +
                "    module_offset = -1\n" +
                "    },\n",
                actual);
        }

        [TestCase("DI", 17)]
        [TestCase("AI", 17)]
        [TestCase("DO", 29)]
        [TestCase("AO", 29)]
        public void SaveAsLuaTable_BoundChannel_UsesModuleAddress(
            string channelName, int expectedOffset)
        {
            var moduleInfo = IOModuleInfo.GetModuleInfoByNumber(530);
            moduleInfo.ChannelAddressesIn = new[] { 0, 7 };
            moduleInfo.ChannelAddressesOut = new[] { 0, 9 };
            var module = new IOModule(10, 20, moduleInfo);
            var node = new IONode("750-352", 1, 100, string.Empty,
                "A100", string.Empty, string.Empty);
            node.IOModules.Add(module);
            IOManager.GetInstance().IONodes.Add(node);

            var channel = new IODevice.IOChannel(channelName, -1, -1, -1,
                "bound channel");
            channel.SetChannel(0, 1, 1, 530, 4, 6);

            string actual = channel.SaveAsLuaTable("  ");

            StringAssert.Contains("node          = 0,", actual);
            StringAssert.Contains($"offset        = {expectedOffset},", actual);
            StringAssert.Contains("physical_port = 1,", actual);
            StringAssert.Contains("logical_port  = 4,", actual);
            StringAssert.Contains("module_offset = 6", actual);
            StringAssert.Contains("-- bound channel", actual);
        }

        [Test]
        public void Compare_HandlesNullChannels()
        {
            var channel = new IODevice.IOChannel("DI", -1, -1, -1,
                string.Empty);

            Assert.Multiple(() =>
            {
                Assert.AreEqual(0, IODevice.IOChannel.Compare(null, null));
                Assert.Less(IODevice.IOChannel.Compare(null, channel), 0);
                Assert.Greater(IODevice.IOChannel.Compare(channel, null), 0);
            });
        }

        [Test]
        public void SaveAsLuaTable_UnboundChannelWithoutComment_OmitsCommentLine()
        {
            var channel = new IODevice.IOChannel("AO", -1, -1, -1,
                string.Empty);

            string actual = channel.SaveAsLuaTable(string.Empty);

            StringAssert.DoesNotContain("--", actual);
            StringAssert.Contains("node          = -1,", actual);
            StringAssert.Contains("offset        = -1,", actual);
            StringAssert.Contains("physical_port = -1,", actual);
            StringAssert.Contains("logical_port  = -1,", actual);
            StringAssert.Contains("module_offset = -1", actual);
        }
    }
}
