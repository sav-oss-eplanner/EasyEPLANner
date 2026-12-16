using System.Collections.Generic;

namespace EasyEPlanner
{
    /// <summary>
    /// Конфигурация проекта для standalone App (без рантайма EPLAN).
    /// </summary>
    /// <remarks>
    /// Диапазоны IP-адресов проекта в EPLAN хранятся в свойствах проекта,
    /// которых в standalone нет, поэтому по-умолчанию они не заданы
    /// и проверки IP-адресов по диапазону пропускаются.
    /// </remarks>
    public class StandaloneProjectConfiguration : IProjectConfiguration
    {
        public List<(long, long)> RangesIP { get; set; }

        public long StartingIPInterval { get; set; }

        public long EndingIPInterval { get; set; }

        public bool BelongToRangesIP(long ip)
            => RangesIP?.Exists(range => ip >= range.Item1 && ip <= range.Item2)
            ?? true;

        public void ResetIPAddressesInterval()
        {
            StartingIPInterval = 0;
            EndingIPInterval = 0;
            RangesIP = null;
        }
    }
}
