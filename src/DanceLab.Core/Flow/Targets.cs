// T111f3a: имена целей нажатия ступени Play (specs/player/trial-play-states.md,
// «Контракт» → «Новое публичное API»). Единый источник имён целей — принцип 7
// родительского контракта (specs/player/trial-architecture.md).

namespace DanceLab.Core.Flow
{
    using System.Globalization;

    /// <summary>
    /// Единый источник имён целей нажатия ступени Play (T111f3a, принцип 7 родительского
    /// контракта specs/player/trial-architecture.md): простые цели — константы, составные
    /// цели вида «имя:аргумент» строятся функциями; префиксы с двоеточием — ключи строк
    /// таблицы для составных целей.
    /// </summary>
    public static partial class Targets
    {
        /// <summary>Кнопка «Плей/Пауза» нижней полосы, клавиша Space.</summary>
        public const string PlayPause = "PlayPause";

        /// <summary>Кнопка ракурса «◉» нижней полосы, «Ракурс» меню паузы.</summary>
        public const string PauseCameraScreen = "PauseCameraScreen";

        /// <summary>«Ракурсы ›» экрана положений.</summary>
        public const string PauseViewsScreen = "PauseViewsScreen";

        /// <summary>«Второй ›» экрана «Ракурсы эталона».</summary>
        public const string PauseSecondRow = "PauseSecondRow";

        /// <summary>«Основной ›» ряда второго ракурса.</summary>
        public const string PauseMainRow = "PauseMainRow";

        /// <summary>Щелчок по затемнению экрана положений.</summary>
        public const string PauseScreensClose = "PauseScreensClose";

        /// <summary>Щелчок по затемнению экрана «Ракурсы эталона».</summary>
        public const string PauseViewsClose = "PauseViewsClose";

        /// <summary>Кнопка «Остановить показ».</summary>
        public const string StopPreview = "StopPreview";

        /// <summary>Ключ строки таблицы для выбора положения: PauseCamera:&lt;cNN&gt;.</summary>
        public const string PauseCameraPrefix = "PauseCamera:";

        /// <summary>Ключ строки таблицы для выбора положения ряда второго ракурса: PauseSecond:&lt;n&gt;.</summary>
        public const string PauseSecondPrefix = "PauseSecond:";

        /// <summary>Ключ строки таблицы для числа ракурсов: PauseViewsCount:&lt;n&gt;.</summary>
        public const string PauseViewsCountPrefix = "PauseViewsCount:";

        /// <summary>Ключ строки таблицы для голосового «ракурс N»: Camera:&lt;cNN&gt;.</summary>
        public const string CameraPrefix = "Camera:";

        /// <summary>Полная цель выбора положения: PauseCamera:cNN.</summary>
        public static string PauseCamera(string cNN)
        {
            return PauseCameraPrefix + cNN;
        }

        /// <summary>Полная цель выбора положения ряда второго ракурса: PauseSecond:n, число инвариантной культурой.</summary>
        public static string PauseSecond(int n)
        {
            return PauseSecondPrefix + n.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>Полная цель числа ракурсов: PauseViewsCount:n, число инвариантной культурой.</summary>
        public static string PauseViewsCount(int n)
        {
            return PauseViewsCountPrefix + n.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>Полная цель голосового «ракурс N»: Camera:cNN.</summary>
        public static string Camera(string cNN)
        {
            return CameraPrefix + cNN;
        }

        /// <summary>Аргумент составной цели «имя:значение» — часть после двоеточия:
        /// «Camera:c03» и «PauseCamera:c03» → «c03» (T111f8o: тело прежнего AfterColon окна
        /// слово в слово).</summary>
        public static string AfterColon(FlowStep step)
        {
            return step.Command.TargetId!.Substring(step.Command.TargetId.LastIndexOf(':') + 1);
        }

        /// <summary>Число составной цели «имя:n» (PauseSecond, PauseViewsCount, номер
        /// игрока события StopPoseFired; T111f8o: тело прежнего ActionNumber окна
        /// слово в слово).</summary>
        public static int Number(FlowStep step)
        {
            return int.Parse(AfterColon(step), CultureInfo.InvariantCulture);
        }
    }
}
