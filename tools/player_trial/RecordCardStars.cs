// RecordCardStars.cs — оформление сведений записи: пять звёзд сложности и длительность «м:сс».
// Вынесено из PreGameChrome.Card.cs (T111f8sl6, S65, T68, T69): код перенесён слово в слово;
// вызовы из PreGameChrome.Styles.cs идут через прежние обёртки MakeStars и FormatDuration.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace PlayerTrial
{
    /// <summary>
    /// Оформление сведений записи в карточке: пять звёзд сложности (заполненные цветом оценки,
    /// пустые цветом нажатой кнопки, без показателей «—») и длительность «м:сс» (S65, T68, T69).
    /// Код перенесён из PreGameChrome.Card.cs без изменений (T111f8sl6).
    /// </summary>
    internal static class RecordCardStars
    {
        /// <summary>Пять звёзд сложности: заполненные цветом оценки, пустые цветом нажатой кнопки; без показателей «—» (S65, T68, T69).</summary>
        internal static FrameworkElement MakeStars(int? stars, double size = 22)
        {
            if (stars == null)
            {
                return GameStyle.MakeText("—", size, GameStyle.Solid(GameStyle.DimColor));
            }

            var text = new TextBlock { FontSize = size };
            var filled = Math.Min(5, Math.Max(0, stars.Value));
            for (var i = 0; i < filled; i++)
            {
                text.Inlines.Add(new Run("★") { Foreground = GameStyle.Solid(GameStyle.ScoreColor) });
            }

            for (var i = filled; i < 5; i++)
            {
                text.Inlines.Add(new Run("☆") { Foreground = GameStyle.Solid(GameStyle.ButtonPressed) });
            }

            return text;
        }
        /// <summary>Длительность записи «м:сс» из DurationSec (S65, T68).</summary>
        internal static string FormatDuration(double seconds)
        {
            var total = (int)Math.Round(seconds);
            return string.Format(
                    System.Globalization.CultureInfo.InvariantCulture,
                    "{0}:{1:00}",
                    total / 60,
                    total % 60);
        }
    }
}
