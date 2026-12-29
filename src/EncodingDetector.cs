using System.IO;
using System.Text;

namespace EasyEPlanner
{
    /// <summary>
    /// Класс-менеджер кодировки проекта
    /// </summary>
    public static class EncodingDetector
    {
        public static Encoding DetectFileEncoding(string pathToFile)
        {
            if (!File.Exists(pathToFile))
            {
                return UTF8;
            }

            try
            {
                // Строгая проверка: в тексте Windows-1251 с русскими буквами
                // встречаются последовательности, недопустимые в UTF-8.
                new UTF8Encoding(false, throwOnInvalidBytes: true)
                    .GetCharCount(File.ReadAllBytes(pathToFile));
                return UTF8;
            }
            catch (DecoderFallbackException)
            {
                return Windows1251;
            }
        }

        public static Encoding Windows1251 
        { 
            get
            {
                return Encoding.GetEncoding(1251);
            } 
        }

        public static Encoding UTF8
        {
            get
            {
                return new UTF8Encoding(false);
            }
        }

        public static Encoding UTF8Bom
        {
            get
            {
                return Encoding.UTF8;
            }
        }

        public static Encoding MainFilesEncoding { get; set; }
    }
}
