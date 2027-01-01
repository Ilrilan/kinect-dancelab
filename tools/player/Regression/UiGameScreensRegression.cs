// Regression/UiGameScreensRegression.cs — сегмент «F4 включает игру: экраны ракурсов на паузе,
// «Нет» шапки, сохранение параметров и снимок» прогона ui (T111f8sr, нарезка сценария прогона
// ui на сегменты, specs/player/architecture.md): код перенесён слово в слово из
// UiRegression.cs (T111f5a1); обращение к членам окна — через window, к журналу проверок —
// через checks, к статическим помощникам окна — через MainWindow.
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Сегмент «игра включена: экраны ракурсов на паузе» прогона ui: F4 включает игру
    /// по реальному пути окна (панели отладки скрыты, полосы HUD вне жестов), «◉» и «Ракурс»
    /// открывают экран положений, «Ракурсы ›» — экран «Ракурсы эталона», число ракурсов
    /// применяется сразу, «нет» закрывает экраны, «Нет» шапки продолжает танец, скорость,
    /// «Кадр» и ракурс сохранены, снимок игрового оформления (S50-S51, S57, S94, S103, S130,
    /// S134, S146, S148, S149, S155, T108b, T109le, T109le3, T110y2, T110ae4, T155b, T112w-a,
    /// T112w-a2: ожидание факта вместо фиксированной паузы в проверке «видео прошло
    /// дальше», окно контроля только при достигнутом факте).</summary>
    internal sealed class UiGameScreensRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public UiGameScreensRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        // состояние листалки в подробностях отказов листания (T110ae4): кольца, зоны,
        // доля курсора — следующий отказ читается по журналу
        private string PagerState() => "кольцо›=" + window.edgePager.ForwardProgress.ToString("0.00", inv)
            + ", кольцо‹=" + window.edgePager.BackwardProgress.ToString("0.00", inv)
            + ", зона›=" + window.edgePager.InForwardZone.ToString(inv)
            + ", зона‹=" + window.edgePager.InBackwardZone.ToString(inv)
            + ", u=" + (window.gestures.CursorX / window.shell.ActualWidth).ToString("0.000", inv);

        public async Task Run()
        {
            // F4 включает игру (по реальному пути обработки окна)
            var cam = window.viewsFeature.CurrentCamera;
            var p0 = window.media.Position.TotalSeconds;
            window.SendKey(Key.F4);
            await Task.Delay(300);
            checks.Say("шаг=F4-игра uiMode=" + window.settingsState.UiMode + " pos=" + window.Pos() + "s paused=" + window.paused);
            checks.Assert(window.settingsState.UiMode == UiMode.Game, "F4 включает игру", "uiMode=" + window.settingsState.UiMode);
            checks.Assert(window.debugPanel.Bars.Visibility == Visibility.Collapsed, "панели отладки скрыты", "bars=" + window.debugPanel.Bars.Visibility);
            checks.Assert(window.game.Top.Visibility == Visibility.Visible, "полоса HUD сверху показана", "Top=" + window.game.Top.Visibility);
            checks.Assert(window.game.Bottom.Visibility == Visibility.Visible, "полоса HUD снизу показана", "Bottom=" + window.game.Bottom.Visibility);
            checks.Assert(window.game.Overlay.Visibility == Visibility.Visible, "слой оверлеев показан", "Overlay=" + window.game.Overlay.Visibility);
            checks.Assert(window.angleRing.Parent == window.debugPanel.Controls,
                "кольцо камер осталось в панели отладки (T109le: в игре — экраны крупных кнопок)",
                "parent=" + (window.angleRing.Parent?.GetType().Name ?? "null"));

            // Полосы HUD вне жестов (S148 layout-gesture.md, T109m): цели паузы — только
            // кнопки меню паузы и открытых экранов ракурсов; у записи регрессии все девять
            // файлов камер есть (data/aist/video/10M, gLO_sBM_d14_mLO5_ch01)
            checks.Assert((window.game.Top.Tag as string) == BandItem.NoGestureTag,
                "верхняя полоса HUD помечена no-gesture",
                "tag=" + (window.game.Top.Tag ?? "null"));
            checks.Assert((window.game.Bottom.Tag as string) == BandItem.NoGestureTag,
                "нижняя полоса HUD помечена no-gesture",
                "tag=" + (window.game.Bottom.Tag ?? "null"));
            checks.Assert((window.game.CameraButtonElement.Tag as string) == BandItem.NoGestureTag,
                "кнопка ракурса в полосе — не цель жеста",
                "tag=" + (window.game.CameraButtonElement.Tag ?? "null"));
            var playingTargets = window.CollectPauseGestureTargets();
            checks.Assert(playingTargets.Count == 0,
                "без меню паузы целей жеста нет (трек идёт)",
                "целей=" + playingTargets.Count.ToString(inv));

            // T109le/T109le3: «◉» нижней полосы во время танца ставит паузу с меню и открывает
            // экран положений тем же путём, что «Ракурс» меню паузы (S103) — крупные кнопки вместо
            // прежнего кольца (S148); при открытом экране цели жеста — только его кнопки
            var camBeforeScreens = window.viewsFeature.CurrentCamera;
            ((Button)window.game.CameraButtonElement).RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // тот же путь, что клик мышью
            window.shell.UpdateLayout();
            checks.Assert(window.paused && window.pauseMenuOpen && window.game.PauseCameraOpen && !window.game.PauseViewsOpen
                    && window.game.PauseMenuRoot.Visibility == Visibility.Collapsed,
                "«◉» во время танца поставил паузу с меню и открыл экран положений",
                "paused=" + window.paused + ", menu=" + window.pauseMenuOpen
                + ", camera=" + window.game.PauseCameraOpen + ", views=" + window.game.PauseViewsOpen
                + ", Root=" + window.game.PauseMenuRoot.Visibility);
            var pauseCamTargets = window.CollectPauseGestureTargets();
            checks.Assert(pauseCamTargets.Count == 6 && pauseCamTargets.All(t => t.Element is Button),
                "цели экрана положений на паузе, страница 1 — пять положений и «Нет» шапки (S146, T110y2; S155)",
                "целей=" + pauseCamTargets.Count.ToString(inv));
            checks.Assert(MainWindow.FindButtonByText(window.game.PauseCameraRoot!, "Ракурсы ›") == null
                    && window.game.PauseCameraPage == 0 && window.game.PauseCameraPagesCount() == 2,
                "страница 1 экрана положений без «Ракурсы ›», страниц две",
                "страница=" + window.game.PauseCameraPage.ToString(inv)
                + ", страниц=" + window.game.PauseCameraPagesCount().ToString(inv));

            // выбор положения тем же путём, что кнопка ракурса: экран закрывается, ракурс
            // меняется с сохранением времени трека (S146, S148); положение берём не текущее
            var camBefore = camBeforeScreens ?? "c01";
            var pickNumber = camBefore == "c03" ? 5 : 3;
            var pickButton = MainWindow.FindButtonByText(window.game.PauseCameraRoot!, pickNumber == 3 ? "3 Справа" : "5 Сзади");
            checks.Assert(pickButton != null, "кнопка положения на экране найдена",
                "положение=" + pickNumber.ToString(inv) + ", кнопка=" + (pickButton != null));
            pickButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Task.Delay(300);
            checks.Assert(!window.game.PauseCameraOpen && !window.game.PauseViewsOpen,
                "выбор положения закрыл экран положений",
                "camera=" + window.game.PauseCameraOpen + ", views=" + window.game.PauseViewsOpen);
            checks.Assert(window.viewsFeature.CurrentCamera == "c" + pickNumber.ToString("00", inv),
                "выбор положения сменил ракурс тем же путём, что кнопка ракурса",
                "cam=" + (window.viewsFeature.CurrentCamera ?? "null") + ", было=" + camBefore);
            window.SwitchAngle(camBefore); // прежний ракурс для шагов ниже (позиция сохраняется)
            await Task.Delay(300);

            // «Ракурсы ›» открывает экран «Ракурсы эталона» (S146): при открытом экране цели
            // жеста — только его кнопки, ровно 2 при одном ракурсе, ровно 3 при двух.
            // Листание у края на паузе (S148, S149, T110y2): рука за правым краем на высоте
            // полосы время удержания из настроек (T110ae4) — страница 2 (четыре положения
            // и «Ракурсы ›»)
            window.userInput.Press(Targets.PauseCameraScreen, FlowSource.Pointer); // тот же путь, что кнопка «◉» (B7c: совместимый вход снят)
            window.shell.UpdateLayout();
            var pauseBandCenterY = 0.86 * window.shell.ActualHeight; // центр полосы подложки экрана
            window.DriveGestures(window.GesturePointAt(window.shell.ActualWidth / 2.0, window.shell.ActualHeight / 2.0), 5);
            window.DriveGestures(window.GesturePointAt(1.06 * window.shell.ActualWidth, pauseBandCenterY), window.HoldTicks(1.5));
            window.shell.UpdateLayout();
            checks.Assert(window.game.PauseCameraPage == 1 && window.game.PauseCameraCornerButton != null
                    && MainWindow.FindButtonByText(window.game.PauseCameraRoot!, "Ракурсы ›") == window.game.PauseCameraCornerButton,
                "листание у края на паузе переворачивает на страницу 2 с «Ракурсы ›»",
                "страница=" + window.game.PauseCameraPage.ToString(inv)
                + ", corner=" + (window.game.PauseCameraCornerButton != null)
                + ", " + PagerState());
            var cornerViews = MainWindow.FindButtonByText(window.game.PauseCameraRoot!, "Ракурсы ›");
            cornerViews!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.shell.UpdateLayout();
            checks.Assert(window.game.PauseViewsOpen && !window.game.PauseCameraOpen,
                "«Ракурсы ›» открыл экран «Ракурсы эталона»",
                "views=" + window.game.PauseViewsOpen + ", camera=" + window.game.PauseCameraOpen);
            var viewsTargets = window.CollectPauseGestureTargets();
            var expectedViewsButtons = (window.viewsFeature.ViewCount == 2 ? 3 : 2) + 1; // «Второй ›» только при двух ракурсах (S146); плюс «Нет» шапки (S155)
            checks.Assert(viewsTargets.Count == expectedViewsButtons
                    && MainWindow.FindButtonByText(window.game.PauseViewsRoot!, "Один ракурс") != null
                    && MainWindow.FindButtonByText(window.game.PauseViewsRoot!, "Два ракурса") != null,
                "экран «Ракурсы эталона»: кнопки числа ракурсов и «Нет» (3 при одном ракурсе, 4 при двух)",
                "целей=" + viewsTargets.Count.ToString(inv)
                + ", ожидалось=" + expectedViewsButtons.ToString(inv));

            // выбор числа ракурсов применяется сразу: панель второго вида показывается или
            // прячется (S130, S134); настройка сохраняется — этот путь проверяет раздел голоса
            // ниже, здесь экран и возврат
            var viewsBefore = window.viewsFeature.ViewCount;
            var flipViewsButton = MainWindow.FindButtonByText(window.game.PauseViewsRoot!, viewsBefore == 2 ? "Один ракурс" : "Два ракурса");
            flipViewsButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Task.Delay(300);
            checks.Assert(window.viewsFeature.ViewCount != viewsBefore
                    && window.secondViewPanel.Visibility == (window.viewsFeature.ViewCount == 2 ? Visibility.Visible : Visibility.Collapsed),
                "число ракурсов с экрана «Ракурсы эталона» применяется сразу",
                "viewCount=" + window.viewsFeature.ViewCount.ToString(inv) + ", было=" + viewsBefore.ToString(inv)
                + ", панель=" + window.secondViewPanel.Visibility);
            if (window.viewsFeature.ViewCount == 2)
            {
                var openedFlip2 = await MainWindow.WaitFor(() => window.carrierState.Media2Ok, TimeSpan.FromSeconds(15));
                checks.Assert(openedFlip2, "второй носитель открылся после «Два ракурса»", "media2Ok=" + window.carrierState.Media2Ok);
            }

            var restoreViewsButton = MainWindow.FindButtonByText(window.game.PauseViewsRoot!, viewsBefore == 2 ? "Два ракурса" : "Один ракурс");
            restoreViewsButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Task.Delay(300);
            checks.Assert(window.viewsFeature.ViewCount == viewsBefore, "число видов возвращено к исходному",
                "viewCount=" + window.viewsFeature.ViewCount.ToString(inv) + ", было=" + viewsBefore.ToString(inv));
            if (viewsBefore == 2)
            {
                var openedRestore2 = await MainWindow.WaitFor(() => window.carrierState.Media2Ok, TimeSpan.FromSeconds(15));
                checks.Assert(openedRestore2, "второй носитель открылся после возврата числа видов", "media2Ok=" + window.carrierState.Media2Ok);
            }

            // «нет» головой: с «Ракурсов эталона» — на «Ракурс» (S146), с экрана положений —
            // закрытие в прежнее состояние (S148)
            window.OnGestureShake();
            checks.Assert(window.game.PauseCameraOpen && !window.game.PauseViewsOpen,
                "«нет» с «Ракурсов эталона» ведёт на экран положений (S146)",
                "camera=" + window.game.PauseCameraOpen + ", views=" + window.game.PauseViewsOpen);
            window.OnGestureShake();
            checks.Assert(!window.game.PauseCameraOpen && !window.game.PauseViewsOpen,
                "«нет» закрывает экран положений",
                "camera=" + window.game.PauseCameraOpen + ", views=" + window.game.PauseViewsOpen);
            // T109le3: экраны открывались на паузе — продолжаем танец, дальнейшие шаги
            // рассчитаны на идущий трек (S103: продолжение убирает меню и экраны)
            window.SendKey(Key.Space); // продолжение с места паузы, пауза от «◉» без отката (S102)
            await Task.Delay(300);
            checks.Assert(!window.paused && !window.pauseMenuOpen && !window.game.PauseCameraOpen && !window.game.PauseViewsOpen,
                "после экранов продолжение с места паузы убрало меню и экраны",
                "paused=" + window.paused + ", menu=" + window.pauseMenuOpen
                + ", camera=" + window.game.PauseCameraOpen + ", views=" + window.game.PauseViewsOpen);
            checks.Assert(window.hudPlate.Visibility == Visibility.Collapsed, "HUD отладки скрыт", "hudPlate=" + window.hudPlate.Visibility);
            checks.Assert(window.ghost.ShowLabels == false, "подписи сцены скрыты", "ShowLabels=" + window.ghost.ShowLabels);
            checks.Assert(!window.paused, "видео не на паузе", "paused=" + window.paused);

            // «Нет» шапки игрового экрана (S155, T155b): пауза ставится заново, кнопка
            // видима и объявляет Cancel; нажатие мышью идёт через PointerInput и таблицу —
            // строка Cancel шага Play.PauseMenu (покачивание с источником Gesture идёт по
            // той же строке) ведёт действие PauseResume — продолжение с места паузы
            window.SendKey(Key.Space); // пауза заново, с меню паузы (S103)
            await Task.Delay(300);
            checks.Assert(window.paused && window.pauseMenuOpen, "пауза поставлена заново для шага «Нет» шапки",
                "paused=" + window.paused + ", menu=" + window.pauseMenuOpen);
            var playNoButton = window.game.NoButton;
            checks.Assert(playNoButton.Visibility == Visibility.Visible
                    && FlowDecl.GetKind(playNoButton) == CommandKind.Cancel,
                "«Нет» шапки видима на паузе и объявляет Cancel (S155)",
                "видимость=" + playNoButton.Visibility + ", команда=" + FlowDecl.GetKind(playNoButton));
            playNoButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // путь мыши: PointerInput → таблица
            await Task.Delay(300);
            checks.Assert(!window.paused && !window.pauseMenuOpen,
                "«Нет» на паузе продолжила танец: Cancel → Play.PauseMenu, действие PauseResume (S155)",
                "paused=" + window.paused + ", menu=" + window.pauseMenuOpen);

            // видео прошло дальше: ждём первого роста позиции не дольше 8 с, затем окно
            // 1,2 с от момента зафиксированного роста (T112w-a, смена regression-waits-change)
            var grew0 = await MediaPositionWait.Until(window, MediaPositionFactKind.FirstGrowth, 0.0, TimeSpan.FromSeconds(8));
            checks.Assert(grew0.Achieved, "видео прошло дальше: первый рост позиции не дольше чем за 8 с",
                (grew0.Achieved ? "" : "рост не зафиксирован: ")
                + "p0=" + p0.ToString("0.000", inv) + "s, pos=" + window.Pos() + "s, paused=" + window.paused
                + ", ожидание=" + grew0.Elapsed.TotalSeconds.ToString("0.00", inv) + "s");
            if (grew0.Achieved)
            {
                await Task.Delay(1200); // окно контроля от момента зафиксированного роста
                var delta0 = window.media.Position.TotalSeconds - grew0.Position;
                checks.Say("шаг=игра-1.2с delta=" + delta0.ToString("0.000", inv) + "s speedFactor=" + window.speedFactor.ToString("0.0", inv));
                checks.Assert(delta0 >= 0.5 && delta0 <= 5.0, "видео прошло дальше: за окно контроля 1,2 с от первого роста прирост от 0,5 до 5,0 с",
                    "p0=" + p0.ToString("0.000", inv) + "s, рост=" + grew0.Position.ToString("0.000", inv)
                    + "s, конец=" + window.media.Position.TotalSeconds.ToString("0.000", inv)
                    + "s, paused=" + window.paused
                    + ", ожидание=" + grew0.Elapsed.TotalSeconds.ToString("0.00", inv) + "s");
            }
            checks.Assert(window.speedFactor == 1.5, "скорость 1.5 сохранена в игре", "speedFactor=" + window.speedFactor.ToString("0.0", inv));
            checks.Assert(Math.Round(window.debugPanel.ZoomSlider.Value, 1) == 2.0, "«Кадр» 2.0 сохранён в игре", "zoom=" + Math.Round(window.debugPanel.ZoomSlider.Value, 1).ToString("0.0", inv));
            checks.Assert(window.media.SpeedRatio == 1.5, "SpeedRatio=1.5 в игре", "SpeedRatio=" + window.media.SpeedRatio.ToString("0.000", inv));
            checks.Assert(window.viewsFeature.CurrentCamera == cam, "ракурс сохранён", "cam=" + (window.viewsFeature.CurrentCamera ?? "null") + ", было " + (cam ?? "null"));

            // снимок игрового оформления
            window.SavePng(MainWindow.RepoPath("data/preview/trial-regress-ui.png"));
        }
    }
}
