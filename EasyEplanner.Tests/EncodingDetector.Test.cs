using EasyEPlanner;
using NUnit.Framework;
using System.IO;
using System.Text;

namespace EasyEplannerTests
{
    public class EncodingDetectorTest
    {
        /// <summary>
        /// В тексте есть русские буквы: файл только из латинских символов
        /// выглядит одинаково в обеих кодировках
        /// </summary>
        private const string Text = "name = 'Танк №1'";

        private string path;

        [SetUp]
        public void SetUp() => path = Path.GetTempFileName();

        [TearDown]
        public void TearDown() => File.Delete(path);

        [TestCase("utf-8", false, "utf-8")]
        // С BOM файл длиннее на три байта. Раньше сравнивался размер, и такой
        // файл определялся как Windows-1251
        [TestCase("utf-8", true, "utf-8")]
        [TestCase("windows-1251", false, "windows-1251")]
        public void DetectFileEncoding_ReturnsFileEncoding(string encodingName,
            bool withBom, string expected)
        {
            var encoding = withBom
                ? new UTF8Encoding(encoderShouldEmitUTF8Identifier: true)
                : encodingName == "utf-8"
                    ? new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)
                    : Encoding.GetEncoding(encodingName);
            File.WriteAllText(path, Text, encoding);

            var detected = EncodingDetector.DetectFileEncoding(path);

            Assert.Multiple(() =>
            {
                Assert.AreEqual(expected, detected.WebName);
                // Главное, что текст читается без искажений
                Assert.AreEqual(Text, File.ReadAllText(path, detected));
            });
        }

        [Test]
        public void DetectFileEncoding_NoFile_ReturnsUtf8()
        {
            // Проверять нечего: используется UTF-8.
            File.Delete(path);

            Assert.AreEqual("utf-8",
                EncodingDetector.DetectFileEncoding(path).WebName);
        }
    }
}
