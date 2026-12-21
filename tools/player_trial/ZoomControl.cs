// Ползунок кадра нижней полосы игрового экрана (S52) — подвид нижней полосы BottomBand
// (T111f8m, specs/player/trial-architecture.md, задача T111f8 «Размеры файлов»): надпись
// «Кадр», ползунок 1..3 и значение «xN.N». Построение (часть бывшего GameChrome.
// BuildBottom) и сеттер SetZoom — здесь; смену ползунка ведёт OnZoomValueChanged, вид
// поднимает её своим подписчикам как ZoomSelected. Внешняя поверхность GameChrome
// не меняется.

using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PlayerTrial
{
    /// <summary>Ползунок кадра (S52; T111f8m): надпись «Кадр», ползунок и значение «xN.N»;
    /// защита от повторной записи _zoomUpdateGuard ведёт SetZoom.</summary>
    internal sealed class ZoomControl
    {
        private Slider _zoomSlider = null!;
        private TextBlock _zoomValue = null!;

        /// <summary>Признак защиты от повторной записи (SetZoom): событие не поднимается.</summary>
        private bool _zoomUpdateGuard;

        /// <summary>Смена ползунка рукой: вид поднимает своё ZoomSelected.</summary>
        public event EventHandler<double>? ZoomSelected;

        /// <summary>Ползунок — для безоконных тестов подвида (T111f8m).</summary>
        internal FrameworkElement SliderElement => _zoomSlider;

        /// <summary>Значение «xN.N» — для безоконных тестов подвида (T111f8m).</summary>
        internal FrameworkElement ValueTextElement => _zoomValue;

        /// <summary>Построение ползунка кадра (часть бывшего GameChrome.BuildBottom):
        /// надпись «Кадр», ползунок 1..3 с шагом 0,1 и значение; плашка-рамка — корень,
        /// полоса ставит её в правый ряд между скоростью и кнопкой ракурса, как прежде.</summary>
        public FrameworkElement Build()
        {
            var zoomLabel = GameStyle.MakeText("Кадр", 13, GameStyle.Solid(GameStyle.DimColor));
            zoomLabel.VerticalAlignment = VerticalAlignment.Center;
            zoomLabel.Margin = new Thickness(0, 0, 8, 0);

            _zoomSlider = new Slider
            {
                Width = 100,
                Minimum = 1,
                Maximum = 3,
                TickFrequency = 0.1,
                IsSnapToTickEnabled = true,
                VerticalAlignment = VerticalAlignment.Center,
                Background = GameStyle.Solid(GameStyle.TrackColor),
                BorderBrush = GameStyle.Solid(GameStyle.PanelBorder),
            };
            _zoomSlider.ValueChanged += OnZoomValueChanged;

            _zoomValue = GameStyle.MakeText("x1.0", 13, GameStyle.Solid(GameStyle.TextColor));
            _zoomValue.FontFamily = new FontFamily("Segoe UI");
            _zoomValue.VerticalAlignment = VerticalAlignment.Center;
            _zoomValue.Margin = new Thickness(8, 0, 0, 0);

            var zoomStack = new StackPanel { Orientation = Orientation.Horizontal };
            zoomStack.Children.Add(zoomLabel);
            zoomStack.Children.Add(_zoomSlider);
            zoomStack.Children.Add(_zoomValue);

            var zoomPlate = GameStyle.MakePlate();
            zoomPlate.Padding = new Thickness(10, 4, 10, 4);
            zoomPlate.Margin = new Thickness(8, 0, 0, 0);
            zoomPlate.Child = zoomStack;
            return zoomPlate;
        }

        /// <summary>Задать «Кадр» слайдером и подписью, не вызывая ZoomSelected.</summary>
        public void SetZoom(double zoom)
        {
            _zoomUpdateGuard = true;
            try
            {
                _zoomSlider.Value = zoom;
            }
            finally
            {
                _zoomUpdateGuard = false;
            }

            _zoomValue.Text = "x" + zoom.ToString("0.0", CultureInfo.InvariantCulture);
        }

        private void OnZoomValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_zoomUpdateGuard)
            {
                return;
            }

            ZoomSelected?.Invoke(this, Math.Round(_zoomSlider.Value, 1));
        }
    }
}
