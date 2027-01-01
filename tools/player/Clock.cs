// Clock.cs: устройство часов игрока (T112s-a6, находка D2, specs/player/architecture.md,
// принципы 7 и 9): единый источник всемирного времени для фич и служб. Фича или служба,
// которой нужно время, получает часы напрямую (свойство с рабочим значением по умолчанию
// или необязательный параметр); окно передаёт им свои часы при создании (проводка T112s-a9),
// рабочий экземпляр читает DateTime.UtcNow, тесты подставляют свои часы. Прямых чтений
// DateTime.UtcNow/DateTime.Now в рабочих классах вне Regression не осталось: единственное
// такое чтение — реализация SystemClock ниже (grep по tools/player 01.01.2027, T112s-a9);
// сценарии Regression читают системное время сами и часам игры не подчиняются.
using System;
using System.Globalization;

namespace DanceLab.Player
{
    /// <summary>Устройство часов (T112s-a6, D2): одно свойство всемирного времени, только
    /// чтение. Интервалы и дедлайны считаются разностью показаний одних и тех же часов.</summary>
    internal interface IClock
    {
        /// <summary>Текущее всемирное время (UTC).</summary>
        DateTime UtcNow { get; }
    }

    /// <summary>Рабочая реализация часов: читает DateTime.UtcNow. Единственное место продукта
    /// вне Regression с прямым чтением времени; в тестах подставляются свои реализации IClock.</summary>
    internal sealed class SystemClock : IClock
    {
        /// <summary>Единый рабочий экземпляр часов: значение по умолчанию для свойств и параметров.</summary>
        internal static readonly SystemClock Instance = new SystemClock();

        private SystemClock()
        {
        }

        /// <summary>Текущее всемирное время (UTC).</summary>
        public DateTime UtcNow => DateTime.UtcNow;
    }

    /// <summary>Помощник местных штампов (T112s-a6): местное время для имён файлов и строк
    /// журналов получается из показания всемирных часов одним местом; формат строки задаёт
    /// вызывающий, формат на диске и в журнале остаётся прежним. Потребители в продукции
    /// (T112s-a7/a8, части B1 и B2): AdvisorCheck (штамп строки проверки; консольный режим без
    /// окна, часы системные по умолчанию), DemoHistory (местные даты записей демо-истории),
    /// SessionJournal (имя каталога сеанса), SessionRecorder (имя каталога записи),
    /// NextUpAdvisor (сегодняшняя местная дата рекомендаций), RegressionLog (штампы строк
    /// журнала, RegressionLog.cs:50 и :76).</summary>
    internal static class LocalStamp
    {
        /// <summary>Местное время, соответствующее показанию всемирных часов.</summary>
        internal static DateTime FromUtc(DateTime utc)
        {
            return utc.ToLocalTime();
        }

        /// <summary>Местный штамп в заданном формате, инвариантная культура.</summary>
        internal static string Text(DateTime utc, string format)
        {
            return FromUtc(utc).ToString(format, CultureInfo.InvariantCulture);
        }
    }
}
