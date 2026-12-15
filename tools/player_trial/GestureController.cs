using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;

namespace PlayerTrial
{
    /// <summary>Цель жеста: кнопка или элемент с прикреплённым действием; границы в координатах корня окна (S74).</summary>
    internal readonly struct GestureTarget
    {
        public GestureTarget(FrameworkElement element, Rect bounds)
        {
            Element = element;
            Bounds = bounds;
        }

        public FrameworkElement Element { get; }

        public Rect Bounds { get; }
    }

    /// <summary>
    /// Слой жестов окна (specs/player/trial-gesture-menu.md, S73-S76, T76): часы трекера, курсор со сглаживанием,
    /// прилипание к ближайшей цели, кольцо задержки, нажатие задержкой и кивком, событие покачивания.
    /// </summary>
    internal sealed class GestureController
    {
        public const double SnapRadiusPx = 150.0;
        public const double DwellSec = 1.0;
        public const double CursorSmooth = 0.3;

        private readonly GestureTracker tracker = new GestureTracker();
        private double clockSec;
        private bool cursorVisible;
        private double cursorX;
        private double cursorY;
        private double dwell01;
        private FrameworkElement? activeElement;
        private FrameworkElement? firedElement;
        private Rect activeBounds;

        /// <summary>Клавиша G: жесты включены.</summary>
        public bool Enabled { get; set; } = true;

        /// <summary>Сколько раз вызван Step (для регрессии: где жесты не должны вызываться).</summary>
        public int StepCount { get; private set; }

        public bool CursorVisible => cursorVisible;
        public double CursorX => cursorX;
        public double CursorY => cursorY;

        /// <summary>Заполнение кольца задержки, 0..1.</summary>
        public double Dwell01 => dwell01;

        public bool HasTarget => activeElement != null;
        public FrameworkElement? ActiveElement => activeElement;
        public Rect ActiveBounds => activeBounds;

        /// <summary>Цель нажата жестом: true задержкой, false кивком.</summary>
        public event Action<FrameworkElement, bool>? Activated;

        /// <summary>Покачивание головой: «нет, назад».</summary>
        public event Action? Shake;

        /// <summary>Курсор появился или пропал.</summary>
        public event Action? PointingChanged;

        /// <summary>При смене экрана или выключении: курсор, кольцо и сглаживание начинаются заново.</summary>
        public void Reset()
        {
            tracker.Reset();
            clockSec = 0.0;
            cursorVisible = false;
            cursorX = 0.0;
            cursorY = 0.0;
            dwell01 = 0.0;
            activeElement = null;
            firedElement = null;
        }

        /// <summary>Один тик: поза человека (null: человека нет), цели видимого экрана, размер окна.</summary>
        public void Step(double dtSec, ReconstructedPose? pose, IReadOnlyList<GestureTarget> targets, double width, double height)
        {
            StepCount++;
            clockSec += dtSec;
            var frame = tracker.Update(clockSec, pose);
            if (frame.Shake)
            {
                Shake?.Invoke();
            }

            if (frame.Pointing.Hand == PointingHand.None)
            {
                if (cursorVisible)
                {
                    cursorVisible = false;
                    dwell01 = 0.0;
                    activeElement = null;
                    firedElement = null;
                    PointingChanged?.Invoke();
                }
            }
            else
            {
                var (x, y) = GestureMath.ToScreen(frame.Pointing.YawRad, frame.Pointing.PitchRad, width, height);
                if (!cursorVisible)
                {
                    cursorVisible = true;
                    cursorX = x;
                    cursorY = y;
                    PointingChanged?.Invoke();
                }
                else
                {
                    cursorX += (x - cursorX) * CursorSmooth;
                    cursorY += (y - cursorY) * CursorSmooth;
                }

                // цель: ближайшая к курсору по расстоянию до её центра, не дальше SnapRadiusPx
                FrameworkElement? best = null;
                var bestBounds = default(Rect);
                var bestDistance = SnapRadiusPx;
                for (var i = 0; i < targets.Count; i++)
                {
                    var bounds = targets[i].Bounds;
                    var distance = Math.Sqrt(
                        Math.Pow((bounds.Left + (bounds.Width / 2.0)) - cursorX, 2.0)
                        + Math.Pow((bounds.Top + (bounds.Height / 2.0)) - cursorY, 2.0));
                    if (distance <= bestDistance)
                    {
                        bestDistance = distance;
                        best = targets[i].Element;
                        bestBounds = bounds;
                    }
                }

                if (!ReferenceEquals(best, activeElement))
                {
                    activeElement = best;
                    activeBounds = bestBounds;
                    dwell01 = 0.0;
                    firedElement = null;
                }

                // задержка копится, пока цель та же и ещё не нажата; после нажатия цель не нажимается снова
                if (activeElement != null && !ReferenceEquals(activeElement, firedElement))
                {
                    dwell01 += dtSec / DwellSec;
                    if (dwell01 >= 1.0)
                    {
                        dwell01 = 0.0;
                        firedElement = activeElement;
                        Activate(activeElement, true);
                    }
                }
            }

            if (frame.Nod && activeElement != null && !ReferenceEquals(activeElement, firedElement))
            {
                dwell01 = 0.0;
                firedElement = activeElement;
                Activate(activeElement, false);
            }
        }

        private void Activate(FrameworkElement element, bool byDwell)
        {
            Activated?.Invoke(element, byDwell);
            if (element is Button button)
            {
                button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            }
            else
            {
                Gesture.GetAction(element)?.Invoke();
            }
        }
    }
}
