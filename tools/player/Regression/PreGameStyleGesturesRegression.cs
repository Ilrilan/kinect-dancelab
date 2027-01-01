// Regression/PreGameStyleGesturesRegression.cs — сегмент «жесты на экране стиля» прогона
// pregame (К16-j, нарезка водителей регрессий, specs/player/architecture.md): без
// сцены курсор не показывается и отладочная строка называет причину, ореолы всех целей,
// выбор «Локинг» по ореолу, курсор по лучу руки (первый кадр и спокойный курсор), кивок
// нажимает один раз и второй раз через секунду, точка вне ореолов ничего не нажимает,
// опущенная рука прячет курсор. Код перенесён слово в слово (К16, строка
// T111f8y–T111f8af); обращение к членам окна — через window, к журналу проверок — через
// checks, к проверкам интерфейса — через ui.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>Сегмент «жесты на экране стиля» прогона pregame: без сцены, ореолы и выбор
    /// цели по ореолу, курсор по лучу руки, кивок один раз и второй раз через секунду,
    /// точка вне ореолов, опущенная рука (S73–S75, S95, S115, T109u, T109li, T110b, T110h,
    /// T110h3).</summary>
    internal sealed class PreGameStyleGesturesRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly PreGameUiChecks ui;
        private readonly CultureInfo inv;

        public PreGameStyleGesturesRegression(MainWindow window, RegressionChecks checks, PreGameUiChecks ui, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.ui = ui;
            this.inv = inv;
        }

        /// <summary>Шаги сегмента. Кнопку «Локинг» и счёт нажатий кивком задаёт корень:
        /// счёт потом читают его поздние группы.</summary>
        public void Run(Button? locButton, List<FrameworkElement> gestureActivations)
        {
            // 1g-без-сцены (specs/player/scene.md, S115, T109u): сцены нет и демо-подмены нет —
            // Step не вызывается, курсор не показывается, отладочная строка знает причину.
            // Экран стиля уже показан выше; повторный Show пересобирает цели и отвязывает
            // найденную «Локинг» от дерева (T109li: после него ZoneAim давал точку (0;0), а
            // GestureAimAt бросал «элемент Visual не является предком»)
            window.gestureSceneSuppressed = true;
            window.gestures.Reset();
            var noSceneSteps = window.gestures.StepCount;
            window.DriveGestures(window.GesturePointAt(window.shell.ActualWidth / 2.0, window.shell.ActualHeight / 2.0), 6);
            checks.Assert(window.gestures.StepCount > noSceneSteps && !window.gestures.CursorVisible && !window.gestures.HasTarget,
                "без сцены курсор жеста не показывается, а Step считает кивок и покачивание (S115, T110b)",
                "StepCount+" + (window.gestures.StepCount - noSceneSteps).ToString(inv)
                + ", cursor=" + window.gestures.CursorVisible + ", target=" + window.gestures.HasTarget);
            checks.Assert(window.status.Text == MainWindow.GestureSceneMissingText, "без сцены отладочная строка называет причину",
                "status=" + window.status.Text);
            window.gestureSceneSuppressed = false;

            var libTargets = window.CollectGestureTargets(window.preGame.GestureRoot!);
            var locNodOk = ui.ZoneNodAim(libTargets, locButton!, "жесты-стиль", out var aimPoint, out var aimZone);
            checks.Assert(locNodOk,
                "зона «Локинг» вмещает кивок", "кнопка=Локинг, "
                + PreGameUiChecks.NodAimText(aimZone, aimPoint, window.shell.ActualHeight));
            if (!locNodOk)
            {
                return; // отказ помощника — конец шага: прицел NaN не подаётся, зависимые проверки шага не выполняются (T112z-e5-e-b)
            }

            var aimPointing = window.GesturePointAt(aimPoint.X, aimPoint.Y);
            window.DriveGestures(aimPointing, 10);
var visibleHalos = window.gestureOverlay.Root.Children.OfType<System.Windows.Shapes.Rectangle>()
.Count(rectangle => rectangle.Visibility == Visibility.Visible
&& (rectangle.Tag as string) != "hold-fill"); // заполнение удержания (S154) — не ореол: растёт на цели при HoldProgress > 0, считаются только ореолы
checks.Assert(visibleHalos == libTargets.Count && window.gestures.HaloBounds.Count == libTargets.Count,
"на стиле показаны ореолы всех целей (заполнение удержания не считается)",
"прямоугольников=" + visibleHalos.ToString(inv)
+ ", целей=" + libTargets.Count.ToString(inv)
+ ", зон=" + window.gestures.HaloBounds.Count.ToString(inv)
+ ", курсор=" + window.gestures.CursorVisible);
            checks.Assert(ReferenceEquals(window.gestures.ActiveElement, locButton) && window.gestures.HasTarget,
                "наведение выбирает «Локинг» по его ореолу",
                "hasTarget=" + window.gestures.HasTarget
                + ", курсор=" + window.gestures.CursorVisible
                + ", x=" + window.gestures.CursorX.ToString("0.0", inv)
                + ", y=" + window.gestures.CursorY.ToString("0.0", inv));
            var cursorFromAim = Math.Sqrt(Math.Pow(window.gestures.CursorX - aimPoint.X, 2.0) + Math.Pow(window.gestures.CursorY - aimPoint.Y, 2.0));
            checks.Assert(cursorFromAim <= 3.0, "курсор стоит под рукой, а не в центре кнопки",
                "от-точки-наведения=" + cursorFromAim.ToString("0.0", inv));

            // 1g-луч (specs/player/scene.md, S115, T109u): с демо-сценой курсор идёт по лучу
            // руки. Спокойный курсор (T110h, T110h3: One Euro 0,3 Гц, заморозка 0,3 градуса)
            // сходится к новой цели не мгновенно, поэтому проверка разделена на две: геометрия
            // «луч → пиксели окна» — первый кадр наведения выдаёт сырой луч, равный поданному,
            // и установившийся спокойный курсор — с допуском в градусах.
            const double FirstFrameTolerancePx = 3.0; // первый кадр: луч ещё сырой
            const double CalmCursorTolerancePx = 41.0; // 1,0 градус при 41 пикселе на градус
            const double PxPerDegree = 41.0;
            var locBounds = locButton!.TransformToAncestor(window.shell).TransformBounds(new Rect(locButton.RenderSize));
            var locCenter = window.GestureAimAt(locButton!);
            var locPointing = window.GesturePointAt(locCenter.X, locCenter.Y);
            // Перед наведением — стойка с опущенными руками дольше HoldOffSec (0,4 с): трекер
            // теряет указывающую руку и сбрасывает ступени успокоения (T110h3), поэтому первый
            // кадр нового наведения выдаёт сырой луч, равный поданному.
            window.DriveGestures(GestureDemo.Stance(), 15); // 0,5 с: дольше HoldOffSec 0,4 с
            window.gestureDemoPose = locPointing;
            var firstFrameFromCenter = -1.0;
            var stopFromCenter = -1.0;
            var cursorArrivedTick = -1;
            for (var tick = 0; tick < 90 && cursorArrivedTick < 0; tick++) // 90 тиков по 1/30 с = 3 с
            {
                window.UpdateGestures();
                if (!window.gestures.CursorVisible)
                {
                    continue;
                }

                var fromCenter = Math.Sqrt(Math.Pow(window.gestures.CursorX - locCenter.X, 2.0)
                    + Math.Pow(window.gestures.CursorY - locCenter.Y, 2.0));
                if (firstFrameFromCenter < 0.0)
                {
                    firstFrameFromCenter = fromCenter; // первый видимый кадр: луч ещё сырой
                }

                stopFromCenter = fromCenter;
                if (fromCenter <= CalmCursorTolerancePx)
                {
                    cursorArrivedTick = tick;
                }
            }

            window.gestureDemoPose = null;
            var cursorArrivedSec = cursorArrivedTick < 0 ? -1.0 : (cursorArrivedTick + 1) / 30.0;
            checks.Assert(window.gestures.CursorVisible && firstFrameFromCenter >= 0.0
                    && firstFrameFromCenter <= FirstFrameTolerancePx,
                "наведение на «Локинг» по лучу: первый кадр даёт курсор в её центре с погрешностью не больше 3 пикселей",
                "от-центра=" + (firstFrameFromCenter < 0.0
                    ? "нет"
                    : firstFrameFromCenter.ToString("0.0", inv))
                + ", курсор=" + window.gestures.CursorVisible
                + ", центр=" + locCenter.X.ToString("0.0", inv) + "x" + locCenter.Y.ToString("0.0", inv));
            checks.Assert(window.gestures.CursorVisible && stopFromCenter >= 0.0 && stopFromCenter <= CalmCursorTolerancePx
                    && locBounds.Contains(window.gestures.CursorX, window.gestures.CursorY),
                "наведение на «Локинг» по лучу: спокойный курсор останавливается не дальше 1,0 градуса (41 пиксель) от центра кнопки и внутри кнопки",
                "от-центра=" + (stopFromCenter < 0.0
                    ? "нет"
                    : stopFromCenter.ToString("0.0", inv) + " пикселя ("
                        + (stopFromCenter / PxPerDegree).ToString("0.00", inv) + " градуса)")
                + ", дошёл-за=" + (cursorArrivedSec < 0.0
                    ? "нет"
                    : cursorArrivedSec.ToString("0.00", inv) + " с")
                + ", кнопка=" + locBounds.Left.ToString("0", inv) + "x" + locBounds.Top.ToString("0", inv)
                    + " " + locBounds.Width.ToString("0", inv) + "x" + locBounds.Height.ToString("0", inv)
                + ", курсор=" + window.gestures.CursorVisible);

            window.DriveGestures(aimPointing, 60); // две секунды курсора на цели
            checks.Assert(gestureActivations.Count == 0 && window.preGame.CurrentScreen == PreGameScreen.Styles,
                "курсор держится на кнопке 2 секунды: кнопка не нажата",
                "нажатий=" + gestureActivations.Count.ToString(inv) + ", screen=" + window.preGame.CurrentScreen);
            window.DriveGestures(MainWindow.WithHeadShift(aimPointing, 0.0, -0.10), 3); // поза кивка три кадра подряд
            checks.Assert(gestureActivations.Count == 1 && ReferenceEquals(gestureActivations[0], locButton)
                    && window.preGame.CurrentScreen == PreGameScreen.Records && window.preGame.CurrentGenre == "LO",
                "один кивок при выбранном ореоле нажимает цель один раз: открыт выбранный стиль",
                "нажатий=" + gestureActivations.Count.ToString(inv) + ", screen=" + window.preGame.CurrentScreen
                + ", genre=" + window.preGame.CurrentGenre);

            // второй кивок на той же цели через секунду: «‹ Стили» возвращает, кнопка пересоздана
            var backStylesButton = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "‹ Стили");
            checks.Assert(backStylesButton != null, "«‹ Стили» шапки найдена для возврата", "screen=" + window.preGame.CurrentScreen);
            backStylesButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.shell.UpdateLayout();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Styles, "«‹ Стили» вернула на экран стиля",
                "screen=" + window.preGame.CurrentScreen);
            window.preGame.TurnStylesPage(1); // «Локинг» на второй странице (редакция 3)
            window.shell.UpdateLayout();
            var sameStyleButton = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Локинг");
            checks.Assert(sameStyleButton != null, "нажатая цель найдена на стиле после пересборки", "кнопка=Локинг");
            window.DriveGestures(aimPointing, 30); // секунда на той же цели: пауза трекера прошла, курсор не выходил из ореола
            window.DriveGestures(MainWindow.WithHeadShift(aimPointing, 0.0, -0.10), 3);
            checks.Assert(gestureActivations.Count == 2 && ReferenceEquals(gestureActivations[1], sameStyleButton)
                    && window.preGame.CurrentScreen == PreGameScreen.Records,
                "второй кивок на той же цели через секунду нажимает её снова",
                "нажатий=" + gestureActivations.Count.ToString(inv) + ", screen=" + window.preGame.CurrentScreen);

            // листание стилей кивком по кнопкам «‹»/«›» заменено листанием у края (S149,
            // редакция 3): шаги — в блоке 1new выше. Сброс на первую страницу для остальных шагов.
            window.preGame.Show(PreGameScreen.Styles);
            window.shell.UpdateLayout();

            // 1g-вне-ореолов: точка вне всех зон: выбранного элемента нет, кивок ничего не нажимает (S75)
            var targetsAfterPaging = window.CollectGestureTargets(window.preGame.GestureRoot!);
            var builtZones = ScreenZones.Build(targetsAfterPaging, window.shell.ActualWidth, window.shell.ActualHeight); // полоса — BuildStrip (T110y1)
            var freeX = -1.0;
            var freeY = -1.0;
            for (var gy = 20.0; gy < window.shell.ActualHeight && freeX < 0.0; gy += 40.0)
            {
                for (var gx = 20.0; gx < window.shell.ActualWidth && freeX < 0.0; gx += 40.0)
                {
                    if (GestureTargetsMath.Pick(builtZones, gx, gy) < 0)
                    {
                        freeX = gx;
                        freeY = gy;
                    }
                }
            }

            checks.Assert(freeX >= 0.0, "вне ореолов есть точка для проверки кивка без выбора",
                "окно=" + window.shell.ActualWidth.ToString("0", inv) + "x" + window.shell.ActualHeight.ToString("0", inv));
            var freePointing = window.GesturePointAt(freeX, freeY);
            window.DriveGestures(freePointing, 10);
            checks.Assert(window.gestures.CursorVisible && !window.gestures.HasTarget,
                "курсор вне ореолов: выбранного элемента нет", "hasTarget=" + window.gestures.HasTarget);
            var activationsBeforeFreeNod = gestureActivations.Count;
            window.DriveGestures(MainWindow.WithHeadShift(freePointing, 0.0, -0.10), 1);
            checks.Assert(gestureActivations.Count == activationsBeforeFreeNod
                    && window.preGame.CurrentScreen == PreGameScreen.Styles,
                "кивок без выбранного элемента ничего не нажимает",
                "нажатий=" + gestureActivations.Count.ToString(inv)
                + ", было=" + activationsBeforeFreeNod.ToString(inv)
                + ", screen=" + window.preGame.CurrentScreen);

            window.preGame.SetGenre("LO"); // записи «Локинг» для шагов голоса и карточки (S143)
            window.shell.UpdateLayout();
            window.DriveGestures(GestureDemo.Stance(), 20);
            checks.Assert(!window.gestures.CursorVisible && !window.gestures.HasTarget, "опущенная рука прячет курсор",
                "cursor=" + window.gestures.CursorVisible + ", target=" + window.gestures.HasTarget);
        }
    }
}
