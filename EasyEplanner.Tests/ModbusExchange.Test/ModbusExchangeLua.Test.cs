using EasyEPlanner.ModbusExchange;
using EasyEPlanner.ModbusExchange.Model;
using LuaInterface;
using NUnit.Framework;
using System.IO;
using System.Linq;

namespace EasyEplannerTests.ModbusExchangeTest
{
    /// <summary>
    /// Проверка файлов шлюза в Lua: загрузка в редактор и сам обмен
    /// </summary>
    public class ModbusExchangeLuaTest
    {
        /// <summary>
        /// Область записи начинается не с нулевого адреса, есть группа
        /// </summary>
        /// <remarks>
        /// Адреса в CSV указаны в байтах, а в запросах - в регистрах по два
        /// байта: байт 200 - это регистр 100.
        /// </remarks>
        private const string SignalsAndGroup =
            "snd;UNKNOWN_TYPE;0;\r\n" +
            "Сигнал 1;Real;0;0\r\n" +
            "rcv;UNKNOWN_TYPE;200;\r\n" +
            "Сигнал 2;Real;200;0\r\n" +
            "Группа 1;Struct;204;\r\n" +
            "Сигнал 3;Int;204;0\r\n" +
            "Сигнал 4;Real;206;0\r\n";

        /// <summary>
        /// В областях только группы
        /// </summary>
        private const string OnlyGroups =
            "snd;UNKNOWN_TYPE;0;\r\n" +
            "Группа 1;Struct;600;\r\n" +
            "Сигнал 1;Int;600;0\r\n" +
            "Группа 2;Struct;602;\r\n" +
            "Сигнал 2;Real;602;0\r\n" +
            "rcv;UNKNOWN_TYPE;700;\r\n" +
            "Группа 3;Struct;700;\r\n" +
            "Сигнал 3;Int;700;0\r\n";

        // Число после двоеточия - количество регистров: Int занимает один,
        // Real - два. Раньше группа записывалась в регистр 2, а не 102
        [TestCase(SignalsAndGroup, "read 0:2; write 100:2; write 102:3; ")]
        // Раньше у групп не было отступа, и запрос начинался с регистра 0
        [TestCase(OnlyGroups, "read 300:1; read 301:2; write 350:1; ")]
        public void Exchange_RequestsRegistersFromCsv(string csv, string expected)
        {
            Assert.AreEqual(expected, RunExchange(SaveGateway(csv)));
        }

        [TestCase(SignalsAndGroup)]
        [TestCase(OnlyGroups)]
        public void SaveAndLoad_KeepsText(string csv)
        {
            // Повторное сохранение не должно сдвигать адреса: отступ области
            // при чтении и записи учитывается один раз.
            var text = SaveGateway(csv);

            Assert.AreEqual(text, LoadGateway(text).GetTextToSave("-- test"));
        }

        [Test]
        public void Load_OldFile_KeepsAddresses()
        {
            // Раньше отступ области записывался в группе с пустым именем
            const string oldFile = @"
                return
                {
                    write =
                    {
                        offset = 0,
                        { name = '', offset = 100, { 0, 0, 'Real', '', 'Сигнал 2' }, },
                        { name = 'Группа 1', offset = 2, { 0, 0, 'Int', '', 'Сигнал 3' }, },
                    },
                }";

            var gateway = LoadGateway(oldFile);
            var group = gateway.Write.Items.OfType<IGroup>().Single();

            Assert.Multiple(() =>
            {
                Assert.AreEqual(100, gateway.Write.Offset);
                Assert.AreEqual(2, group.Offset);
                Assert.AreEqual("write 100:2; write 102:1; ",
                    RunExchange(gateway.GetTextToSave("-- test")));
            });
        }

        private static string SaveGateway(string csv)
        {
            var gateway = new Gateway("test");
            gateway.Parse(csv);
            return gateway.GetTextToSave("-- test");
        }

        private static IGateway LoadGateway(string text)
        {
            var lua = new Lua();
            // Скрипт загрузки вызывает эти функции надстройки
            lua.RegisterFunction("AddSignal", null, typeof(ModbusExchangeLoader)
                .GetMethod(nameof(ModbusExchangeLoader.AddSignal)));
            lua.RegisterFunction("GetGroup", null, typeof(ModbusExchangeLoader)
                .GetMethod(nameof(ModbusExchangeLoader.GetGroup)));
            lua.DoString(ReadScript("sys_modbus_exchange.lua"));

            var gateway = new Gateway("test");
            lua["gate"] = lua.DoString(text)[0];
            lua.GetFunction("init").Call(gateway);
            return gateway;
        }

        /// <summary>
        /// Выполнить один цикл обмена с клиентом-заглушкой
        /// </summary>
        /// <returns>Запросы в виде "read адрес:количество регистров"</returns>
        private static string RunExchange(string gate)
        {
            var lua = new Lua();
            // Окружение контроллера: клиент ничего не передает, а записывает
            // запросы в log. Ответ 1 означает, что запрос выполнен.
            lua.DoString(@"
                log = ''
                G_PAC_INFO = function()
                    return { is_emulator = function() return false end }
                end
                modbus_client = function()
                    return
                    {
                        set_station = function() end,
                        zero_output_buff = function() end,
                        async_read_holding_registers = function( _, address, count )
                            log = log..'read '..address..':'..count..'; '
                            return 1
                        end,
                        async_write_multiply_registers = function( _, address, count )
                            log = log..'write '..address..':'..count..'; '
                            return 1
                        end,
                    }
                end");
            // Файл шлюза подключает этот модуль через require, поэтому кладем
            // его в список уже загруженных.
            lua.DoString("package.loaded[ 'modbusexchange' ] = ( function()\n" +
                ReadScript("modbus_exchange_pattern.lua") + "\nend )()");
            lua.DoString("gate = ( function()\n" + gate + "\nend )()");
            // Первый вызов только выбирает станцию, каждый следующий
            // обменивается одной группой.
            lua.DoString(@"
                gate:Init()
                for _ = 0, #gate.read + #gate.write do gate:Evaluate() end");

            return (string)lua["log"];
        }

        /// <summary>
        /// Прочитать скрипт из исходников. Тесты запускаются из каталога
        /// EasyEplanner.Tests/bin/Release/net472, до корня четыре уровня.
        /// </summary>
        private static string ReadScript(string name) =>
            File.ReadAllText(Path.Combine(
                TestContext.CurrentContext.TestDirectory,
                "..", "..", "..", "..", "src", "Lua", name));
    }
}
