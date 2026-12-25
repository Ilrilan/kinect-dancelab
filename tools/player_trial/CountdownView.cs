// T111f8sl24: отсчёт до старта и надпись «Приготовиться» — подвид GameChrome
// (S54, S102): кольцо 260 с крупной цифрой (масштаб анимируется при смене числа)
// и надпись под кольцом. Правило таблетки «Пауза» вид передаёт действием.
// Спека: specs/player/trial.md, раздел «Игровой экран (S50-S57)», trial-dance-flow.md.

using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace PlayerTrial
{
    /// <summary>
    /// Отсчёт (S54) и «Приготовиться» (S102) — подвид GameChrome (T111f8sl24):
    /// построение, анимация масштаба цифры и показ у подвида.
    /// </summary>
    internal sealed class CountdownView
    {
        private readonly string _countdownFillColor;
        private readonly Action _updatePausePill;
        private readonly Grid _countdown = null!;
        private readonly TextBlock _countdownText = null!;
        private int? _countdownShown;
        private readonly TextBlock _prepareText = null!;

        public CountdownView(string countdownFillColor, Action updatePausePill)
        {
            _countdownFillColor = countdownFillColor;
            _updatePausePill = updatePausePill;

            // Отсчёт: эллипс 260 с затемнением и крупная цифра; масштаб анимируется в ShowCountdown.
            _countdown = new Grid
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                IsHitTestVisible = false,
                RenderTransform = new ScaleTransform(0.7, 0.7),
                RenderTransformOrigin = new Point(0.5, 0.5),
                Visibility = Visibility.Collapsed,
            };
            var ring = new Ellipse
            {
                Width = 260,
                Height = 260,
                Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString(_countdownFillColor)),
                Stroke = GameStyle.Solid(GameStyle.AccentColor),
                StrokeThickness = 2,
            };
            _countdownText = GameStyle.MakeText(string.Empty, 150, GameStyle.Solid(GameStyle.AccentColor), semiBold: true);
            _countdownText.HorizontalAlignment = HorizontalAlignment.Center;
            _countdownText.VerticalAlignment = VerticalAlignment.Center;
            _countdown.Children.Add(ring);
            _countdown.Children.Add(_countdownText);

            // Надпись «Приготовиться» под кольцом отсчёта (S102, trial-dance-flow.md): короткий
            // отсчёт 3 секунды после отката к началу позы остановки.
            _prepareText = GameStyle.MakeText(string.Empty, 26, GameStyle.Solid(GameStyle.AccentColor), semiBold: true);
            _prepareText.HorizontalAlignment = HorizontalAlignment.Center;
            _prepareText.VerticalAlignment = VerticalAlignment.Center;
            _prepareText.Margin = new Thickness(0, 160, 0, 0); // ниже кольца отсчёта (радиус 130)
            _prepareText.IsHitTestVisible = false;
            _prepareText.Visibility = Visibility.Collapsed;
        }

        /// <summary>Кольцо отсчёта — элемент слоя Overlay.</summary>
        public Grid Root => _countdown;

        /// <summary>Надпись «Приготовиться» — элемент слоя Overlay.</summary>
        public TextBlock PrepareText => _prepareText;

        /// <summary>
        /// Отсчёт (S54): null или меньше 1 — скрыт; иначе цифра видна, при смене числа —
        /// анимация масштаба 0.7 → 1.0 за 200 мс.
        /// </summary>
        public void ShowCountdown(int? seconds)
        {
            if (seconds is null || seconds.Value < 1)
            {
                _countdown.Visibility = Visibility.Collapsed;
                _countdownShown = null;
                _updatePausePill();
                return;
            }

            _countdownText.Text = seconds.Value.ToString(CultureInfo.InvariantCulture);
            bool animate = _countdownShown != seconds.Value;
            _countdownShown = seconds.Value;
            _countdown.Visibility = Visibility.Visible;
            _updatePausePill();
            if (animate)
            {
                var scale = (ScaleTransform)_countdown.RenderTransform;
                scale.BeginAnimation(ScaleTransform.ScaleXProperty,
                    new DoubleAnimation(0.7, 1.0, TimeSpan.FromMilliseconds(200)));
                scale.BeginAnimation(ScaleTransform.ScaleYProperty,
                    new DoubleAnimation(0.7, 1.0, TimeSpan.FromMilliseconds(200)));
            }
        }

        /// <summary>Надпись «Приготовиться» под кольцом отсчёта (S102): пусто или null — скрыта.</summary>
        public void ShowPrepare(string? text)
        {
            _prepareText.Text = text ?? string.Empty;
            _prepareText.Visibility = text != null && text.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}
