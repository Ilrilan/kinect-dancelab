using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>
    /// Прозрачный слой жестов поверх обеих ступеней окна (specs/player/gesture-menu.md, редакция 2,
    /// S73, S95): курсор строго под рукой (полупрозрачный тёмный диск 26 пикселей с белой обводкой) и
    /// ореолы всех целей: прямоугольник с радиусом 12, линия 2 пикселя AccentColor с прозрачностью
    /// 45 процентов, заливка 10 процентов; ореол выбранной цели: линия непрозрачная, заливка
    /// 25 процентов. Кольца задержки нет. Мышь слой не перехватывает.
    /// </summary>
    internal sealed class GestureOverlay
    {
        private const double HaloRadius = 12.0;
        private const byte NormalStrokeAlpha = 115;   // 45 процентов
        private const byte NormalFillAlpha = 26;      // 10 процентов
        private const byte SelectedFillAlpha = 64;    // 25 процентов
        private const byte HoldFillAlpha = 90;        // заполнение удержания: полупрозрачное (S154, T154a)

        private readonly Ellipse cursor = new Ellipse
        {
            Width = 26,
            Height = 26,
            StrokeThickness = 2.5,
            Stroke = Brushes.White,
            Fill = new SolidColorBrush(Color.FromArgb(0xA6, 0x2A, 0x2C, 0x34)), // полупрозрачный тёмный диск: виден на светлой кнопке, надпись под ним читается
        };

        private readonly List<Rectangle> halos = new List<Rectangle>();

        /// <summary>Заполнение удержания (S154, T154a): полупрозрачный прямоугольник на цели,
        /// снизу вверх, цветом активного кольца; виден при HoldProgress больше нуля. Tag
        /// «hold-fill» отделяет его от ореолов: ровно один прямоугольник-ореол на цель.</summary>
        private readonly Rectangle holdFill = new Rectangle
        {
            Fill = new SolidColorBrush(Color.FromArgb(HoldFillAlpha, GameStyle.AccentColor.R, GameStyle.AccentColor.G, GameStyle.AccentColor.B)),
            RadiusX = HaloRadius,
            RadiusY = HaloRadius,
            Visibility = Visibility.Collapsed,
            Tag = "hold-fill",
        };

        /// <summary>Слой в корневой сетке окна; пустой слой ничего не рисует и мышь не перехватывает.
        /// Root всегда видим: у свернутого Canvas размеры не считаются, и ShowHalos не смог бы
        /// построить ореолы до первого прохода разметки.</summary>
        public Canvas Root { get; } = new Canvas { IsHitTestVisible = false, ClipToBounds = true };

        public GestureOverlay()
        {
            cursor.Visibility = Visibility.Collapsed;
            Root.Children.Add(cursor); // ореолы вставляются перед курсором
            Root.Children.Add(holdFill); // заполнение удержания поверх ореолов, под курсором (S154)
        }

        /// <summary>Курсор в координатах окна: строго под рукой, без переноса к кнопке (S73).</summary>
        public void SetCursor(double x, double y)
        {
            cursor.Visibility = Visibility.Visible;
            Canvas.SetLeft(cursor, x - 13.0);
            Canvas.SetTop(cursor, y - 13.0);
        }

        /// <summary>Ореолы всех целей текущего экрана; selected: индекс выбранной цели или −1 (S95).</summary>
        public void ShowHalos(IReadOnlyList<GestureTarget> targets, int selected)
        {
            var width = Root.ActualWidth;
            var height = Root.ActualHeight;
            if (width <= 0.0 || height <= 0.0)
            {
                return; // слой ещё не разметлен: рисовать нечего
            }

            // зоны ореолов — те же, по которым контроллер ведёт выбор (S95, S100): кнопки полосы
            // (Tag «band-target») по границам кнопки, прочие цели по Build; прежде оверлей считал
            // все зоны одним GestureTargetsMath.Build, и ореолы расходились с зонами выбора
            // (T112z-e5-b, снимок gesture-pause: ореолы полосы смещала раздвижка зазора 0,10 H)
            var built = HaloLayout.Build(targets, width, height);
            for (var i = 0; i < built.Length; i++)
            {
                if (halos.Count <= i)
                {
                    var added = NewHalo();
                    halos.Add(added);
                    Root.Children.Insert(Root.Children.Count - 1, added); // ореолы под курсором
                }

                var halo = halos[i];
                var isSelected = i == selected;
                halo.Stroke = isSelected
                    ? GameStyle.Solid(GameStyle.AccentColor)
                    : new SolidColorBrush(Color.FromArgb(NormalStrokeAlpha, GameStyle.AccentColor.R, GameStyle.AccentColor.G, GameStyle.AccentColor.B));
                halo.Fill = new SolidColorBrush(Color.FromArgb(
                    isSelected ? SelectedFillAlpha : NormalFillAlpha,
                    GameStyle.AccentColor.R, GameStyle.AccentColor.G, GameStyle.AccentColor.B));
                halo.Visibility = Visibility.Visible;
                Canvas.SetLeft(halo, built[i].X);
                Canvas.SetTop(halo, built[i].Y);
                halo.Width = built[i].Width;
                halo.Height = built[i].Height;
            }

            for (var i = built.Length; i < halos.Count; i++)
            {
                halos[i].Visibility = Visibility.Collapsed;
            }
        }

        /// <summary>Заполнение удержания (S154, T154a): на цели holdTarget — поверх её границ,
        /// снизу вверх, полупрозрачное, цветом активного кольца; высота — доля HoldProgress
        /// от зоны цели. Прогресс 0 или цели нет — заполнение скрыто. Границы берутся те же,
        /// что у ореола цели (Build по границам целей).</summary>
        public void SetHold(IReadOnlyList<GestureTarget> targets, FrameworkElement? holdTarget, double progress)
        {
            var width = Root.ActualWidth;
            var height = Root.ActualHeight;
            var index = -1;
            if (holdTarget != null && progress > 0.0 && width > 0.0 && height > 0.0)
            {
                for (var i = 0; i < targets.Count; i++)
                {
                    if (ReferenceEquals(targets[i].Element, holdTarget))
                    {
                        index = i;
                        break;
                    }
                }
            }

            if (index < 0)
            {
                holdFill.Visibility = Visibility.Collapsed;
                return;
            }

            // зона та же, что у ореола цели (ревью T112z-e5-c): HaloLayout.Build по всем
            // целям экрана — у кнопок полосы границы кнопки (S100), у прочих раздвижка пар.
            // Построение на каждом тике дёшево — несколько аллокаций по числу целей экрана,
            // без измерений и раскладки WPF, поэтому кэш по размеру окна не нужен (T112z-e5-d)
            var built = HaloLayout.Build(targets, width, height);
            var zone = built[index];
            holdFill.Height = Math.Max(0.0, Math.Min(1.0, progress)) * zone.Height;
            holdFill.Width = zone.Width;
            holdFill.Visibility = Visibility.Visible;
            Canvas.SetLeft(holdFill, zone.X);
            Canvas.SetTop(holdFill, zone.Bottom - holdFill.Height);
        }

        /// <summary>Слой пуст: курсора и ореолов нет.</summary>
        public void Clear()
        {
            foreach (var halo in halos)
            {
                halo.Visibility = Visibility.Collapsed;
            }

            holdFill.Visibility = Visibility.Collapsed;
            cursor.Visibility = Visibility.Collapsed;
        }

        private static Rectangle NewHalo()
        {
            return new Rectangle
            {
                StrokeThickness = 2,
                RadiusX = HaloRadius,
                RadiusY = HaloRadius,
                Visibility = Visibility.Collapsed,
            };
        }
    }
}
