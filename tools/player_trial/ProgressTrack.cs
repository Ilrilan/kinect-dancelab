// Дорожка времени нижней полосы игрового экрана (S52) — подвид нижней полосы BottomBand
// (T111f8m, specs/player/trial-architecture.md, задача T111f8 «Размеры файлов»): надпись
// времени «m:ss / m:ss», дорожка прогресса и её заполнение. Построение (часть бывшего
// GameChrome.BuildBottom) и сеттер SetTime — здесь; заполнение ведёт UpdateProgressFill
// по SizeChanged дорожки, формат часов — FormatClock. Вид GameChrome и полоса связывают
// подвид с окном тонкими пересылками — внешняя поверхность GameChrome не меняется.

using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PlayerTrial
{
    /// <summary>Дорожка времени (S52; T111f8m): надпись «m:ss / m:ss», дорожка прогресса
    /// и её заполнение; долю прогресса ведёт SetTime, ширину заполнения — UpdateProgressFill.</summary>
    internal sealed class ProgressTrack
    {
        private const string NoTimeText = "--:--";

        private TextBlock _timeText = null!;
        private Border _progressTrack = null!;
        private Border _progressFill = null!;
        private double _progressFraction;

        /// <summary>Надпись времени — для безоконных тестов подвида (T111f8m).</summary>
        internal FrameworkElement TimeTextElement => _timeText;

        /// <summary>Дорожка прогресса — для безоконных тестов подвида (T111f8m).</summary>
        internal FrameworkElement TrackElement => _progressTrack;

        /// <summary>Заполнение дорожки — для безоконных тестов подвида (T111f8m).</summary>
        internal FrameworkElement FillElement => _progressFill;

        /// <summary>Построение дорожки времени (часть бывшего GameChrome.BuildBottom):
        /// надпись времени и дорожка 6px с заполнением градиентом; плашка-рамка — корень,
        /// полоса ставит её в центр колонки, как прежде.</summary>
        public FrameworkElement Build()
        {
            _timeText = GameStyle.MakeText("0:00 / 0:00", 20, GameStyle.Solid(GameStyle.TextColor));
            _timeText.FontFamily = new FontFamily("Consolas");

            var progressGrid = new Grid { Height = 6, Margin = new Thickness(0, 8, 0, 0) };
            _progressTrack = new Border
            {
                Background = GameStyle.Solid(GameStyle.TrackColor),
                CornerRadius = new CornerRadius(3),
            };
            var fillBrush = new LinearGradientBrush(GameStyle.AccentColor, GameStyle.ScoreColor, 0.0);
            fillBrush.Freeze();
            _progressFill = new Border
            {
                Background = fillBrush,
                CornerRadius = new CornerRadius(3),
                HorizontalAlignment = HorizontalAlignment.Left,
                Width = 0,
            };
            progressGrid.Children.Add(_progressTrack);
            progressGrid.Children.Add(_progressFill);
            _progressTrack.SizeChanged += (sender, e) => UpdateProgressFill();

            var timerGrid = new Grid();
            timerGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            timerGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            Grid.SetRow(_timeText, 0);
            Grid.SetRow(progressGrid, 1);
            timerGrid.Children.Add(_timeText);
            timerGrid.Children.Add(progressGrid);

            var timerPlate = GameStyle.MakePlate();
            timerPlate.Margin = new Thickness(16, 0, 16, 0);
            timerPlate.Padding = new Thickness(16, 8, 16, 8);
            timerPlate.VerticalAlignment = VerticalAlignment.Center;
            timerPlate.Child = timerGrid;
            return timerPlate;
        }

        /// <summary>Время «m:ss / m:ss» и заполнение дорожки; duration ≤ 0 → «--:--».</summary>
        public void SetTime(double tSec, double durationSec)
        {
            _timeText.Text = durationSec > 0
                ? FormatClock(tSec) + " / " + FormatClock(durationSec)
                : NoTimeText;
            _progressFraction = durationSec > 0
                ? Math.Max(0.0, Math.Min(1.0, tSec / durationSec))
                : 0.0;
            UpdateProgressFill();
        }

        private void UpdateProgressFill()
        {
            _progressFill.Width = Math.Max(0.0, _progressTrack.ActualWidth * _progressFraction);
        }

        /// <summary>Формат часов «m:ss» (T111f8m): внутренний — для безоконных тестов подвида.</summary>
        internal static string FormatClock(double seconds)
        {
            int total = (int)Math.Floor(Math.Max(0.0, seconds));
            int minutes = total / 60;
            int rest = total % 60;
            return minutes + ":" + rest.ToString("00", CultureInfo.InvariantCulture);
        }
    }
}
