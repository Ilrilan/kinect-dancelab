// T111f5d2a2: семейство Misc — имена целей нажатия до игры: обучение и настройка
// (specs/player/trial-architecture.md, пункт T111f5d2a2; факты facts-t111f5d2-raise.md,
// разделы 1 и 3). Правило имени: <Область>.<Кнопка>, первый сегмент — приставка семейства
// (Tutorial, Settings). Цель с аргументом строится функцией, ключ её строки оканчивается
// двоеточием, аргумент двоеточия не содержит — по образцу PauseCameraPrefix и PauseCamera
// в Targets.cs; пустой аргумент и аргумент с двоеточием отвергаются (ArgumentException).

namespace DanceLab.Core.Flow
{
    using System;
    using System.Globalization;

    /// <summary>Части класса Targets: семейство Misc (обучение и настройка; T111f5d2a2).</summary>
    public static partial class Targets
    {
        /// <summary>Кнопка «Обучение» главного меню (PreGameChrome.Menu.cs:46).</summary>
        public const string TutorialOpen = "Tutorial.Open";

        /// <summary>Кнопка «Пропустить» экрана обучения (MainWindow.cs:1731 по факту).</summary>
        public const string TutorialSkip = "Tutorial.Skip";

        /// <summary>Действие строки шага обучения (T111f4f): переход к шагу-цели строки;
        /// имя действия, не цель команды — команды строки шага: Cancel и Tutorial.Skip.</summary>
        public const string TutorialStep = "Tutorial.Step";

        /// <summary>Действие строк «Пропустить» экрана обучения (T111f4f): завершение
        /// обучения; цель варианта строки решает прежний код.</summary>
        public const string TutorialFinish = "Tutorial.Finish";

        /// <summary>Кнопка «Настройки» главного меню (PreGameChrome.Menu.cs:50).</summary>
        public const string SettingsOpen = "Settings.Open";

        /// <summary>Кнопка «›» экрана настроек: страница способов, страница 1
        /// (PreGameChrome.Settings.cs:179).</summary>
        public const string SettingsMethodsPage = "Settings.MethodsPage";

        /// <summary>Кнопка «‹» экрана настроек: страница удержания, страница 0
        /// (PreGameChrome.Settings.cs:188).</summary>
        public const string SettingsHoldPage = "Settings.HoldPage";

        /// <summary>Ключ строки таблицы для шага удержания «−»/«+»: Settings.HoldStep:&lt;n&gt;.</summary>
        public const string SettingsHoldStepPrefix = "Settings.HoldStep:";

        /// <summary>Ключ строки таблицы для включателя способа:
        /// Settings.MethodToggle:&lt;метод&gt;On|Off.</summary>
        public const string SettingsMethodTogglePrefix = "Settings.MethodToggle:";

        /// <summary>Полная цель шага удержания: Settings.HoldStep:n (−1 или 1),
        /// число инвариантной культурой.</summary>
        public static string SettingsHoldStep(int steps)
        {
            return Prefixed(SettingsHoldStepPrefix, steps.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>Полная цель включателя способа: Settings.MethodToggle:&lt;метод&gt;On|Off,
        /// например Settings.MethodToggle:NodOn; аргумент — метод и новое значение
        /// (PreGameChrome.SettingsMethod) одним куском без двоеточий.</summary>
        public static string SettingsMethodToggle(string methodState)
        {
            return Prefixed(SettingsMethodTogglePrefix, methodState);
        }

        /// <summary>Строитель составной цели по приставке и аргументу: пустой аргумент и
        /// аргумент с двоеточием отвергаются (ArgumentException; контракт T111f5d2a2,
        /// проверка тестом).</summary>
        internal static string Prefixed(string prefix, string argument)
        {
            if (string.IsNullOrEmpty(argument))
            {
                throw new ArgumentException("Аргумент составной цели пуст.", nameof(argument));
            }

            if (argument.IndexOf(':') >= 0)
            {
                throw new ArgumentException(
                    "Аргумент составной цели содержит двоеточие: " + argument, nameof(argument));
            }

            return prefix + argument;
        }
    }
}
