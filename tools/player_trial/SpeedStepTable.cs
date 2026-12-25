// T111f8gc1: таблица ступеней скорости игрового экрана — вынесена из GameChrome
// (правило размеров файлов, T111f8). Спека: specs/player/trial-labels.md, раздел 1.

namespace PlayerTrial
{
    /// <summary>
    /// Ступени скорости «0,5×», «1×», «1,5×», «2×» (specs/player/trial-labels.md, раздел 1,
    /// запятая как десятичный разделитель — решение 18.12.2026, T109le):
    /// один источник текстов и значений для кнопок игрового экрана и ряда «Скорость»
    /// на карточке записи (T93). Читают фасад GameChrome.SpeedSteps, BottomBand,
    /// MainWindow.Input и SpeedSoundController.
    /// </summary>
    internal static class SpeedStepTable
    {
        /// <summary>Таблица ступеней: текст кнопки и значение скорости.</summary>
        public static (string Text, double Speed)[] All { get; } = new[]
        {
            ("0,5×", 0.5),
            ("1×", 1.0),
            ("1,5×", 1.5),
            ("2×", 2.0),
        };
    }
}
