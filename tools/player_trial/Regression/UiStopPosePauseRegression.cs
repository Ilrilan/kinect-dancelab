// Regression/UiStopPosePauseRegression.cs — сегмент «поза остановки и пауза» прогона ui
// (T111f8sr, нарезка сценария прогона ui на сегменты, specs/player/trial-architecture.md):
// поза остановки при открытом экране положений закрывает экраны и ставит паузу с меню
// (T109le3, S103), индикатор позы остановки отдельным эпизодом со своей взлётной полосой
// (T110p), поза ведёт в паузу с меню паузы и откатом (T109m, S101-S103), «Ракурс» меню
// паузы открывает экран положений, «нет» закрывает его (T109le, S148). Код перенесён
// слово в слово из UiRegression.cs (T111f5a1); обращение к членам окна — через window,
// к журналу проверок — через checks, к статическим помощникам окна — через MainWindow.
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DanceLab.Core.Canonical;
using DanceLab.Core.Gestures;

namespace PlayerTrial
{
    /// <summary>Сегмент «поза остановки и пауза» прогона ui: поза при открытом экране
    /// положений (T109le3), индикатор позы отдельным эпизодом (T110p), пауза с меню
    /// и откатом (T109m), «Ракурс» меню паузы открывает экран положений (T109le).</summary>
    internal sealed class UiStopPosePauseRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public UiStopPosePauseRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        // посадка носителя перед позой (ступень 1.0 и носитель на targetSec, T110ae4) — локальная
        // функция корня прогона, её зовут и остаток: приходит делегатом параметром Run
        public async Task Run(Func<string, double, Task> StopPoseRunwayAsync)
        {
            // T109le3: при открытом экране положений поза остановки ставит паузу с меню
            // и закрывает экраны (S103): экран открыт поверх идущего трека — состояние
            // дефекта второго контура T109le, постановка паузы обязана его убрать
            await StopPoseRunwayAsync("позой при открытом экране", 0.0);
            window.game.OpenPauseCamera(); // хром-состояние дефекта: экран при идущем треке
            window.shell.UpdateLayout();
            checks.Assert(window.game.PauseCameraOpen && !window.game.PauseViewsOpen && !window.paused,
                "экран положений открыт при идущем треке (состояние дефекта T109le)",
                "camera=" + window.game.PauseCameraOpen + ", views=" + window.game.PauseViewsOpen
                + ", paused=" + window.paused);
            window.stopPoseDemoFrame = StopPoseDemo.Pose();
            var poseScreensFired = await MainWindow.WaitFor(() => window.paused && window.stopPoseRollback, TimeSpan.FromSeconds(10));
            window.debugPanel.SpeedSlider.Value = 1.5; // ступень для шагов после позы (см. StopPoseRunwayAsync)
            checks.Assert(poseScreensFired, "поза остановки при открытом экране ставит паузу с откатом",
                "paused=" + window.paused + ", откат=" + window.stopPoseRollback);
            checks.Assert(!window.game.PauseCameraOpen && !window.game.PauseViewsOpen,
                "поза остановки при открытом экране закрыла экраны ракурсов (S103)",
                "camera=" + window.game.PauseCameraOpen + ", views=" + window.game.PauseViewsOpen);
            checks.Assert(window.pauseMenuOpen && window.game.PauseMenuRoot.Visibility == Visibility.Visible,
                "поза остановки при открытом экране оставила меню паузы видимым",
                "menu=" + window.pauseMenuOpen + ", Root=" + window.game.PauseMenuRoot.Visibility);
            window.stopPoseDemoFrame = null;
            window.SendKey(Key.Space); // продолжение с откатом — тот же путь, что «Продолжить» (S102)
            await Task.Delay(300);
            checks.Assert(window.resumeCountdown && window.countdownRemaining > 0,
                "после позы при открытом экране идёт отсчёт «Приготовиться»",
                "осталось=" + window.countdownRemaining.ToString(inv) + "s");
            var poseScreensResumed = await MainWindow.WaitFor(() => !window.paused, TimeSpan.FromSeconds(8));
            checks.Assert(poseScreensResumed, "после отсчёта трек продолжился (поза при открытом экране)",
                "paused=" + window.paused);

            // T110p: индикатор позы остановки — отдельный эпизод со своей взлётной полосой,
            // проверки не должны съедать запись у срабатывания ниже (блок T109m)
            await StopPoseRunwayAsync("индикатором позы остановки", 0.0);
            var stopClock0 = window.ClockSeconds();
            checks.Assert(window.stopPoseIntervals.Count == 0,
                "у записи регрессии нет эталонных интервалов позы (T109l)",
                "интервалов=" + window.stopPoseIntervals.Count.ToString(inv) + ", clock=" + stopClock0.ToString("0.000", inv));
            window.stopPoseDemoFrame = StopPoseDemo.Pose();
            // T110p: во время удержания индикатор виден, число — оставшиеся до удержания
            // из настроек секунды (округление вверх); два момента удержания — числа
            // разные и убывают (T110ae4)
            var holdFirstMark = Math.Max(0.5, window.settingsState.StopPoseParams.HoldSec - 2.0);
            var holdSecondMark = Math.Max(1.0, window.settingsState.StopPoseParams.HoldSec - 1.0);
            var holdAt1 = await MainWindow.WaitFor(() => window.stopPoseTrackers[0].HeldSec >= holdFirstMark, TimeSpan.FromSeconds(3));
            checks.Assert(holdAt1 && window.game.StopPoseHoldVisible
                    && window.game.StopPoseHoldSeconds == GameChrome.StopPoseSecondsLeft(holdFirstMark, window.settingsState.StopPoseParams.HoldSec),
                "во время удержания индикатор виден, осталось до удержания из настроек",
                "виден=" + window.game.StopPoseHoldVisible + ", осталось=" + window.game.StopPoseHoldSeconds.ToString(inv)
                + ", держится=" + window.stopPoseTrackers[0].HeldSec.ToString("0.00", inv) + "s");
            var holdAt2 = await MainWindow.WaitFor(() => window.stopPoseTrackers[0].HeldSec >= holdSecondMark, TimeSpan.FromSeconds(3));
            checks.Assert(holdAt2 && window.game.StopPoseHoldVisible
                    && window.game.StopPoseHoldSeconds == GameChrome.StopPoseSecondsLeft(holdSecondMark, window.settingsState.StopPoseParams.HoldSec)
                    && window.game.StopPoseHoldSeconds < GameChrome.StopPoseSecondsLeft(holdFirstMark, window.settingsState.StopPoseParams.HoldSec),
                "во время удержания число убывает к удержанию из настроек",
                "виден=" + window.game.StopPoseHoldVisible + ", осталось=" + window.game.StopPoseHoldSeconds.ToString(inv)
                + ", держится=" + window.stopPoseTrackers[0].HeldSec.ToString("0.00", inv) + "s");
            // T110p: рука ушла (кадр не в позе) — индикатор скрыт, танец продолжается
            window.stopPoseDemoFrame = null;
            var armAwayHidden = await MainWindow.WaitFor(() => !window.game.StopPoseHoldVisible, TimeSpan.FromSeconds(2));
            checks.Assert(armAwayHidden && !window.paused, "рука ушла — индикатор скрыт",
                "виден=" + window.game.StopPoseHoldVisible + ", paused=" + window.paused
                + ", держится=" + window.stopPoseTrackers[0].HeldSec.ToString("0.00", inv) + "s");
            // за весь эпизод удержания поза не сработала (HoldSec не истекли)
            checks.Assert(!window.stopPoseRollback, "за эпизод индикатора поза остановки не сработала",
                "откат=" + window.stopPoseRollback + ", paused=" + window.paused);

            // T109m: поза остановки ведёт в паузу с меню паузы и откатом (S101-S103):
            // синтетический кадр StopPoseDemo.Pose() вместо сенсора
            await StopPoseRunwayAsync("позой остановки", 0.0);
            window.stopPoseDemoFrame = StopPoseDemo.Pose();
            var stopFired = await MainWindow.WaitFor(() => window.paused && window.stopPoseRollback, TimeSpan.FromSeconds(10));
            window.debugPanel.SpeedSlider.Value = 1.5; // ступень для шагов после позы (см. StopPoseRunwayAsync)
            checks.Assert(stopFired, "поза остановки через HoldSec ставит паузу с откатом",
                "paused=" + window.paused + ", откат=" + window.stopPoseRollback
                + ", начало=" + window.attemptFeature.StopPoseStartClock.ToString("0.000", inv));
            checks.Assert(window.pauseMenuOpen && window.game.PauseMenuRoot.Visibility == Visibility.Visible,
                "меню паузы открыто", "pauseMenuOpen=" + window.pauseMenuOpen
                + ", Root=" + window.game.PauseMenuRoot.Visibility);
            checks.Assert(!window.game.StopPoseHoldVisible,
                "после срабатывания позы (пауза с меню) индикатор скрыт",
                "виден=" + window.game.StopPoseHoldVisible + ", paused=" + window.paused);
            window.shell.UpdateLayout();
            var pauseMenuTargets = window.CollectPauseGestureTargets();
            checks.Assert(pauseMenuTargets.Count == 5 && pauseMenuTargets.All(t => t.Element is Button)
                    && ReferenceEquals(pauseMenuTargets[0].Element, window.game.NoButton),
                "в меню паузы целей пять: «Нет» шапки первой и четыре кнопки меню (S155)",
                "целей=" + pauseMenuTargets.Count.ToString(inv));
            checks.Assert(MainWindow.FindButtonByText(window.game.PauseMenuRoot!, "Продолжить") != null
                && MainWindow.FindButtonByText(window.game.PauseMenuRoot!, "Сначала") != null
                && MainWindow.FindButtonByText(window.game.PauseMenuRoot!, "Ракурс") != null
                && MainWindow.FindButtonByText(window.game.PauseMenuRoot!, "К трекам") != null,
                "кнопки меню паузы: Продолжить, Сначала, Ракурс, К трекам",
                "тексты сверены по словарю (trial-labels.md)");
            checks.Assert(Math.Abs(window.attemptFeature.StopPoseStartClock - stopClock0) <= 0.5,
                "отметка отката — часы трека на начало позы",
                "начало=" + window.attemptFeature.StopPoseStartClock.ToString("0.000", inv) + ", старт=" + stopClock0.ToString("0.000", inv));

            // T109le: «Ракурс» меню паузы на паузе открывает экран положений (S148): планшет
            // меню спрятан, цели жеста — только кнопки экрана; «нет» закрывает экран в меню
            // паузы, танец остаётся на паузе
            var menuCameraButton = MainWindow.FindButtonByText(window.game.PauseMenuRoot!, "Ракурс");
            menuCameraButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // тот же путь, что клик мышью
            window.shell.UpdateLayout();
            checks.Assert(window.game.PauseCameraOpen && !window.game.PauseViewsOpen
                    && window.game.PauseMenuRoot.Visibility == Visibility.Collapsed,
                "«Ракурс» меню паузы открыл экран положений поверх паузы",
                "camera=" + window.game.PauseCameraOpen + ", views=" + window.game.PauseViewsOpen
                + ", Root=" + window.game.PauseMenuRoot.Visibility);
            var pauseCamMenuTargets = window.CollectPauseGestureTargets();
            checks.Assert(pauseCamMenuTargets.Count <= GestureTargetsMath.MaxTargets
                    && pauseCamMenuTargets.All(t => t.Element is Button
                        || ReferenceEquals(t.Element, window.game.NoButton)),
                "на экране положений целей жеста не больше предела 13: его кнопки и «Нет» шапки (S155)",
                "целей=" + pauseCamMenuTargets.Count.ToString(inv)
                + ", предел=" + GestureTargetsMath.MaxTargets.ToString(inv));
            checks.Assert(!menuCameraButton.IsVisible,
                "кнопка «Ракурс» меню паузы вне целей открытого экрана",
                "видимость=" + menuCameraButton.Visibility + ", IsVisible=" + menuCameraButton.IsVisible);
            window.OnGestureShake();
            checks.Assert(!window.game.PauseCameraOpen && window.pauseMenuOpen
                    && window.game.PauseMenuRoot.Visibility == Visibility.Visible && window.paused,
                "«нет» закрывает экран положений в меню паузы, танец на паузе (S148)",
                "camera=" + window.game.PauseCameraOpen + ", menu=" + window.pauseMenuOpen
                + ", Root=" + window.game.PauseMenuRoot.Visibility + ", paused=" + window.paused);
            window.shell.UpdateLayout();
            var menuTargetsBack = window.CollectPauseGestureTargets();
            checks.Assert(menuTargetsBack.Count == 5,
                "после закрытия экрана цели паузы — снова «Нет» и четыре кнопки меню (S155)",
                "целей=" + menuTargetsBack.Count.ToString(inv));
        }
    }
}
