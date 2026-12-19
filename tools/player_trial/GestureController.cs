using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;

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
    /// Слой жестов окна (specs/player/trial-gesture-menu.md, редакция 2, S73-S77): часы трекера, курсор
    /// строго за рукой со сглаживанием, ореолы всех целей (GestureTargetsMath.Build), выбранный элемент
    /// по ореолу под курсором с отпуском по HystFrac, нажатие кивком по переднему фронту сигнала,
    /// событие покачивания. Курсор идёт по лучу руки на плоскость экрана сцены
    /// (specs/player/trial-scene.md, S115); пересечения нет — последняя точка, где оно было,
    /// или центр окна. Прилипания к кнопкам и нажатия задержкой нет, кольца задержки нет.
    /// </summary>
    internal sealed class GestureController
    {
        public const double CursorSmooth = 0.3;

        private readonly GestureTracker tracker = new GestureTracker();
        private readonly List<Rect> haloBounds = new List<Rect>();
        private double clockSec;
        private bool cursorVisible;
        private double cursorX;
        private double cursorY;
        private bool rayHitSeen;                                // пересечение луча с экраном уже было (S115)
        private double rayHitX;                                 // последняя точка пересечения, пиксели окна
        private double rayHitY;
        private int selectedIndex;
        private FrameworkElement? activeElement;
        private bool nodWasOn;                                 // сигнал Nod на прошлом кадре: нажатие по переднему фронту (строка 228)
        private Rect activeBounds;
        private PointingState? lastPointing;                   // покой и рука последнего кадра (S149, T110y2)

        /// <summary>Клавиша G: жесты включены.</summary>
        public bool Enabled { get; set; } = true;

        /// <summary>Сколько раз вызван Step (для регрессии: где жесты не должны вызываться).</summary>
        public int StepCount { get; private set; }

        public bool CursorVisible => cursorVisible;
        public double CursorX => cursorX;
        public double CursorY => cursorY;

        /// <summary>Указывающая рука и признак покоя последнего кадра трекера (S149, T110y2):
        /// листанию у края Pointing.Still нужен от того же кадра, что и курсор, — без второго
        /// GestureTracker в окне.</summary>
        public PointingState? LastPointing => lastPointing;

        public bool HasTarget => activeElement != null;
        public FrameworkElement? ActiveElement => activeElement;

        /// <summary>Ореол выбранного элемента (S74).</summary>
        public Rect ActiveBounds => activeBounds;

        /// <summary>Ореолы всех целей, в порядке targets (S95).</summary>
        public IReadOnlyList<Rect> HaloBounds => haloBounds;

        /// <summary>Цель нажата кивком.</summary>
        public event Action<FrameworkElement>? Activated;

        /// <summary>Кивок без выбранного элемента (S121, T110b): «да» экрана-вопроса решает окно
        /// по preGame.HeadAnswer; когда элемент выбран, кивок нажимает его, и события нет.</summary>
        public event Action? FreeNod;

        /// <summary>Покачивание головой: «нет, назад».</summary>
        public event Action? Shake;

        /// <summary>Курсор появился или пропал.</summary>
        public event Action? PointingChanged;

        /// <summary>При смене экрана или выключении: курсор, выбор и сглаживание начинаются заново.</summary>
        public void Reset()
        {
            tracker.Reset();
            clockSec = 0.0;
            cursorVisible = false;
            cursorX = 0.0;
            cursorY = 0.0;
            rayHitSeen = false;
            rayHitX = 0.0;
            rayHitY = 0.0;
            nodWasOn = false;
            Select(-1, Array.Empty<GestureTarget>());
            haloBounds.Clear();
        }

        /// <summary>Один тик: поза человека (null: человека нет), цели видимого экрана, размер окна,
        /// экран сцены (null: плоскости нет, S115, T110b — кивок и покачивание считаются,
        /// курсор и выбор не считаются, S121).</summary>
        public void Step(double dtSec, ReconstructedPose? pose, IReadOnlyList<GestureTarget> targets, double width, double height, ScreenPlane? screen)
        {
            StepCount++;
            if (!Enabled)
            {
                return; // выключенные жесты: окно само очищает слой (S79)
            }

            clockSec += dtSec;
            var frame = tracker.Update(clockSec, pose);
            lastPointing = frame.Pointing; // покой руки последнего кадра — листанию у края (S149, T110y2)
            var nodPressed = frame.Nod && !nodWasOn; // передний фронт: сигнал Nod стал истиной (строка 228)
            nodWasOn = frame.Nod;
            if (frame.Shake)
            {
                Shake?.Invoke();
            }

            if (screen == null)
            {
                // Плоскость пропала (S115, T110d): нарисованный курсор не остаётся — курсор скрыт,
                // выбор и ореолы пусты, об исчезновении курсора узнаёт слой окна
                if (cursorVisible || activeElement != null)
                {
                    cursorVisible = false;
                    Select(-1, Array.Empty<GestureTarget>());
                    haloBounds.Clear();
                    PointingChanged?.Invoke();
                }

                // Плоскости экрана нет (S115, T110b): кивок и покачивание считаются, курсора,
                // ореолов и выбора нет — CursorVisible остаётся ложью, ореолы пусты
                HandleNodPress(nodPressed);
                return;
            }

            if (frame.Pointing.Hand == PointingHand.None)
            {
                if (cursorVisible)
                {
                    cursorVisible = false;
                    Select(-1, Array.Empty<GestureTarget>()); // пропажа курсора сбрасывает выбор (строка 223)
                    haloBounds.Clear(); // ореолы скрыты вместе с курсором (S95)
                    PointingChanged?.Invoke();
                }

                // Плоскость есть, указывающей руки нет (T110i3, S76, S121): игрок на экранах-вопросах
                // стоит с опущенными руками, кивок и покачивание считаются, как без плоскости, —
                // тот же HandleNodPress; покачивание учтено выше, до веток. Курсора, ореолов и
                // выбора нет — CursorVisible остаётся ложью
                HandleNodPress(nodPressed);
                return;
            }

            var (x, y) = CursorFromRay(frame.Pointing, screen, width, height);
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

            // ореолы всех целей считаются по границам целей и высоте окна (S95); кнопки полосы
            // (Tag «band-target», «Считалка» редакции 3, T110y1) — по BuildStrip: зона по границам
            // кнопки, соседи не расталкиваются (зазор полосы 0,011-0,031 H задан раскладкой),
            // прочие цели — по Build с раздвижкой пар до 0,10 H; группы между собой не мешают
            haloBounds.Clear();
            var zones = new Zone[targets.Count];
            var stripIndexes = new List<int>();
            var otherIndexes = new List<int>();
            for (var i = 0; i < targets.Count; i++)
            {
                var bounds = targets[i].Bounds;
                zones[i] = new Zone(bounds.Left, bounds.Top, bounds.Width, bounds.Height);
                if ((targets[i].Element.Tag as string) == "band-target")
                {
                    stripIndexes.Add(i);
                }
                else
                {
                    otherIndexes.Add(i);
                }
            }

            var stripBounds = new Zone[stripIndexes.Count];
            for (var i = 0; i < stripIndexes.Count; i++)
            {
                stripBounds[i] = zones[stripIndexes[i]];
            }

            var otherBounds = new Zone[otherIndexes.Count];
            for (var i = 0; i < otherIndexes.Count; i++)
            {
                otherBounds[i] = zones[otherIndexes[i]];
            }

            var builtStrip = GestureTargetsMath.BuildStrip(stripBounds, width, height);
            var builtOther = GestureTargetsMath.Build(otherBounds, width, height);
            for (var i = 0; i < stripIndexes.Count; i++)
            {
                zones[stripIndexes[i]] = builtStrip[i];
            }

            for (var i = 0; i < otherIndexes.Count; i++)
            {
                zones[otherIndexes[i]] = builtOther[i];
            }

            var built = zones;
            for (var i = 0; i < built.Length; i++)
            {
                haloBounds.Add(new Rect(built[i].X, built[i].Y, built[i].Width, built[i].Height));
            }

            // выбранный элемент: ореол, в котором стоит курсор; выбранный держится, пока курсор не
            // вышел из его ореола снаружи больше чем на HystFrac, или внутри ореола не оказался
            // центр другой цели (строка 223)
            var keep = selectedIndex < built.Length ? selectedIndex : -1;
            if (keep >= 0)
            {
                var zone = built[keep];
                var hyst = GestureTargetsMath.HystFrac * height;
                if (cursorX < zone.X - hyst || cursorX > zone.Right + hyst
                    || cursorY < zone.Y - hyst || cursorY > zone.Bottom + hyst)
                {
                    keep = -1;
                }
                else
                {
                    var picked = GestureTargetsMath.Pick(built, cursorX, cursorY);
                    if (picked >= 0 && picked != keep)
                    {
                        keep = picked;
                    }
                }
            }

            if (keep < 0)
            {
                keep = GestureTargetsMath.Pick(built, cursorX, cursorY);
            }

            Select(keep, targets);

            // нажатие только кивком при выбранном элементе, по переднему фронту сигнала (строка 228):
            // сигнал Nod держится ложью и становится истиной, тогда цель нажимается; если сигнал
            // держится истиной несколько кадров, нажатие одно. Отдельный кивок после паузы трекера
            // (0,8 секунды) нажимает ту же цель снова, отводить руку не нужно: так листают страницы.
            // Кивок без выбранного элемента зовёт FreeNod: «да» экрана-вопроса решает окно (S121, T110b)
            HandleNodPress(nodPressed);
        }

        /// <summary>Кивок по переднему фронту (строка 228): с выбранным элементом — нажатие (S76),
        /// без него — FreeNod, окно решает по экрану-вопросу (S121, T110b).</summary>
        private void HandleNodPress(bool nodPressed)
        {
            if (!nodPressed)
            {
                return;
            }

            if (activeElement != null)
            {
                Activate(activeElement);
            }
            else
            {
                FreeNod?.Invoke();
            }
        }

        /// <summary>Выбор цели по индексу ореола.</summary>
        private void Select(int index, IReadOnlyList<GestureTarget> targets)
        {
            selectedIndex = index;
            activeElement = index >= 0 && index < targets.Count ? targets[index].Element : null;
            activeBounds = index >= 0 && index < haloBounds.Count ? haloBounds[index] : default;
        }

        /// <summary>
        /// Курсор по лучу руки (specs/player/trial-scene.md, S115): пересечение луча плечо → запястье
        /// с плоскостью экрана сцены; пересечения нет — последняя точка, где оно было, или центр окна.
        /// </summary>
        private (double X, double Y) CursorFromRay(PointingState pointing, ScreenPlane screen, double width, double height)
        {
            var ray = new AimRay(pointing.Shoulder, (pointing.Wrist - pointing.Shoulder).Normalized());
            var hit = GestureMath.ToScreen(ray, screen, width, height);
            if (hit.HasValue)
            {
                rayHitSeen = true;
                rayHitX = hit.Value.X;
                rayHitY = hit.Value.Y;
            }

            return rayHitSeen ? (rayHitX, rayHitY) : (width / 2.0, height / 2.0);
        }

        private void Activate(FrameworkElement element)
        {
            Activated?.Invoke(element);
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
