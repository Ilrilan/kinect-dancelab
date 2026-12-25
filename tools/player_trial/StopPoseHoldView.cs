// T111f8sl24: индикатор позы остановки — подвид GameChrome (S107, trial-dance-flow.md,
// T110p): плашка 220 на 140 по центру игрового экрана — силуэт человека с правой рукой
// вбок под 60 градусов и число секунд до паузы; без анимации, кликов не ловит.
// Спека: specs/player/trial.md и specs/player/trial-dance-flow.md.

using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace PlayerTrial
{
    /// <summary>Индикатор позы остановки (S107, T110p) — подвид GameChrome (T111f8sl24):
    /// построение плашки, силуэт и текст секунд; видимость и флаги ведёт вид
    /// (SetStopPoseHold).</summary>
    internal sealed class StopPoseHoldView
    {
        private readonly string _countdownFillColor;
        private readonly Grid _hold = null!;
        private readonly TextBlock _seconds = null!;

        public StopPoseHoldView(string countdownFillColor)
        {
            _countdownFillColor = countdownFillColor;

            // Индикатор позы остановки (S107, trial-dance-flow.md, T110p): плашка 220 на 140 по
            // центру игрового экрана — слева силуэт человека 72 на 96 с правой рукой, поднятой
            // вбок под 60 градусов от вертикали (как поза StopPoseDemo), справа число секунд
            // до паузы шрифтом цифры отсчёта. Фон и скругление — как у кольца отсчёта
            // (CountdownFillColor) и плашек (GameStyle.Radius); кликов не ловит, без анимации;
            // показывает и прячет SetStopPoseHold.
            _hold = new Grid
            {
                Width = 220,
                Height = 140,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                IsHitTestVisible = false,
                Visibility = Visibility.Collapsed,
            };
            var stopPosePlate = new Border
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(_countdownFillColor)),
                BorderBrush = GameStyle.Solid(GameStyle.AccentColor),
                BorderThickness = new Thickness(2),
                CornerRadius = new CornerRadius(GameStyle.Radius),
            };
            var stopPoseContent = new Grid { Margin = new Thickness(8, 0, 8, 0) };
            stopPoseContent.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(88) });
            stopPoseContent.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var stopPoseIcon = MakeStopPoseIcon();
            Grid.SetColumn(stopPoseIcon, 0);
            stopPoseContent.Children.Add(stopPoseIcon);
            _seconds = GameStyle.MakeText(string.Empty, 100, GameStyle.Solid(GameStyle.AccentColor), semiBold: true);
            _seconds.HorizontalAlignment = HorizontalAlignment.Center;
            _seconds.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(_seconds, 1);
            stopPoseContent.Children.Add(_seconds);
            stopPosePlate.Child = stopPoseContent;
            _hold.Children.Add(stopPosePlate);
        }

        /// <summary>Плашка индикатора — элемент слоя Overlay.</summary>
        public FrameworkElement Root => _hold;

        /// <summary>Индикатор позы остановки (S107, T110p): visible — плашка с силуэтом и числом
        /// секунд по центру игрового экрана, иначе скрыта; без анимации. Зовёт вид каждый тик
        /// распознавания позы; пауза, отсчёт попытки, «Приготовиться», итоговая карточка,
        /// ожидание начальной позы и показ зовут с visible=false.</summary>
        public void SetVisible(bool visible, int secondsLeft)
        {
            _seconds.Text = secondsLeft.ToString(CultureInfo.InvariantCulture);
            _hold.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>Секунды до паузы на индикаторе позы остановки (S107, trial-dance-flow.md,
        /// T110p): holdSec − heldSec с округлением вверх, минимум 1. Нечисловой аргумент или
        /// не положительный holdSec дают 1.</summary>
        public static int SecondsLeft(double heldSec, double holdSec)
        {
            if (double.IsNaN(heldSec) || double.IsNaN(holdSec) || holdSec <= 0)
            {
                return 1;
            }

            var left = Math.Ceiling(holdSec - heldSec);
            return left < 1.0 ? 1 : (int)Math.Min(left, int.MaxValue);
        }

        /// <summary>Силуэт человека для индикатора позы остановки (S107, trial-dance-flow.md,
        /// T110p): 72 на 96, светлый, нарисован геометрией кодом, без картинок — голова (круг),
        /// торс, две ноги, левая рука вдоль тела, правая рука поднята вбок под 60 градусов от
        /// вертикали (как поза StopPoseDemo).</summary>
        private static Canvas MakeStopPoseIcon()
        {
            var ink = GameStyle.Solid(GameStyle.TextColor);
            var canvas = new Canvas { Width = 72, Height = 96 };

            void Bone(double x1, double y1, double x2, double y2, double thickness)
            {
                canvas.Children.Add(new Line
                {
                    X1 = x1,
                    Y1 = y1,
                    X2 = x2,
                    Y2 = y2,
                    Stroke = ink,
                    StrokeThickness = thickness,
                    StrokeStartLineCap = PenLineCap.Round,
                    StrokeEndLineCap = PenLineCap.Round,
                });
            }

            // голова: круг радиуса 8 с центром (36, 14)
            var head = new Ellipse { Width = 16, Height = 16, Fill = ink };
            Canvas.SetLeft(head, 28);
            Canvas.SetTop(head, 6);
            canvas.Children.Add(head);
            // торс: от плеч (36, 26) до таза (36, 56)
            Bone(36, 26, 36, 56, 8);
            // левая рука вдоль тела: от плеча (34, 30) к кисти (28, 56)
            Bone(34, 30, 28, 56, 6);
            // правая рука вбок под 60 градусов от вертикали: из плеча (38, 30), длина 26 —
            // вбок 22,5 (26·sin 60°), вверх 13 (26·cos 60°); конец (60,5, 17)
            Bone(38, 30, 60.5, 17, 6);
            // ноги от таза (36, 56): левая к ступне (28, 90), правая к (44, 90)
            Bone(36, 56, 28, 90, 6);
            Bone(36, 56, 44, 90, 6);
            return canvas;
        }
    }
}
