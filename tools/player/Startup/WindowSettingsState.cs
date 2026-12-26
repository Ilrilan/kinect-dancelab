// Настройки окна, загружаемые при старте: пути файлов (appearance, tuning, сцена),
// настройка игры, параметры позы остановки и оценки, оформление и размеры окна.
// Вынесено из MainWindow.cs, T111f8mw6. Читатели обращаются к держателю напрямую.

using DanceLab.Core.Canonical;
using DanceLab.Core.Settings;

namespace DanceLab.Player
{
    /// <summary>Настройки, загружаемые WindowSettingsLoader при старте окна (T111f8mw6).</summary>
    internal sealed class WindowSettingsState
    {
        /// <summary>Путь файла настройки вида (T109zc): обычный запуск — AppearanceStore.DefaultPath,
        /// регрессия и снимки состояний — data/preview/appearance-demo.json (рабочий файл не пишется).</summary>
        public string AppearancePath { get; set; } = string.Empty;

        /// <summary>Путь файла настройки (S4, S6): обычный запуск — TuningStore.DefaultPath,
        /// регрессия и снимки состояний — data/preview/tuning-demo.json (рабочий файл не пишется).</summary>
        public string TuningPath { get; set; } = string.Empty;

        /// <summary>Настройка игры (specs/player/settings.md, T110ae2): время удержания позы
        /// и жеста. Читается при старте, меняется экраном «Настройки» (ApplyTuning), действует
        /// сразу — потребители читают HoldSec на каждом шаге (S3).</summary>
        public TuningSettings Tuning { get; set; } = TuningSettings.Default;

        /// <summary>Общие параметры позы остановки (S3): один экземпляр на трекеры обучения и
        /// танца, индикатор кольца и StopPoseSearch; HoldSec держит настройку.</summary>
        public StopPoseParams StopPoseParams { get; } = new StopPoseParams();

        /// <summary>Файл сцены этого запуска (S110, T109s): туда же окно пишет сцену после ритуала и проверки.</summary>
        public string ScenePath { get; set; } = string.Empty;

        /// <summary>Текущее оформление окна (S50): отладка или игра.</summary>
        public UiMode UiMode { get; set; } = DanceLab.Player.UiMode.Debug;

        /// <summary>
        /// Полный экран (specs/player/fullscreen.md, S2): MaxWidth и MaxHeight обычного окна
        /// из конструктора; по F11 и при выходе из полного экрана возвращаются.
        /// </summary>
        public double NormalMaxWidth { get; set; }
        public double NormalMaxHeight { get; set; }

        // предварительные пороги оценки (DeadZone 0.35, Saturation 1.0, MinCoverageBones 4): один экземпляр
        // и для скорера, и для гейта подсветки/процента позы — значения не расходятся
        public ScoringParams AttemptParams { get; } = new ScoringParams();
    }
}
