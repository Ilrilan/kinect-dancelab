// Regression/PreGameTutorialStepsRegression.cs — сегмент «обучение жестам по шагам» прогона
// pregame (К16-j, нарезка водителей регрессий, specs/player/trial-architecture.md): шаги
// Point, Nod, SideArm, Foot, Hold, Shake, Stop жестами демо-человека с учебной кнопкой,
// маска способов на шаге, поза остановки завершает обучение, отметка в профиле и хранилище,
// «Пропустить» отмечает обучение, выход иначе обучение не отмечает, маска способов
// возвращается к настройкам. Код перенесён слово в слово (К16, строка T111f8y–T111f8af);
// обращение к членам окна — через window, к журналу проверок — через checks, к проверкам
// интерфейса — через ui.

using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;

namespace PlayerTrial
{
    /// <summary>Сегмент «обучение жестам по шагам» прогона pregame: семь шагов демо-человеком,
    /// маска способов на шаге, завершение позой остановки, «Пропустить» и выход, возврат
    /// маски способов (S80, S82, S137, S138, S156, S157, T157, T109ze, T110ae4).</summary>
    internal sealed class PreGameTutorialStepsRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly PreGameUiChecks ui;
        private readonly CultureInfo inv;

        public PreGameTutorialStepsRegression(MainWindow window, RegressionChecks checks, PreGameUiChecks ui, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.ui = ui;
            this.inv = inv;
        }

        /// <param name="profilesPath">путь к хранилищу профилей прогона: его читают и поздние группы корня.</param>
        public void Run(string profilesPath)
        {
            // 1g-обучение: шаги подряд жестами демо-человека (trial-gesture-menu S80, S82,
            // редакция 3, S137-S138; S157, T157 — план по включателям): Point, Nod, SideArm,
            // Foot, Hold, Shake, Stop; на каждом шаге учебный курсор (на Point и шагах «да»)
            // и текст своего шага; после обучения профиль помнит, что оно пройдено, отметка
            // записана, открыто главное меню. S157, T157: перед обучением включены все способы
            // (умолчание настройки), после — возвращены; шаги «да» проходят нажатием учебной
            // кнопки своим способом (вторая рука и нога — источники GestureDemo, как в
            // GestureSideArmFootInputTests; удержание — тактами по 1/30 с по времени из настройки)
            window.ApplyTuning(TuningSettings.Default);
            checks.Assert(window.profiles.Current != null && window.profiles.Current.TutorialDoneUtc == null, "до обучения оно не пройдено",
                "profile=" + (window.profiles.Current != null ? window.profiles.Current.Name : "нет"));
            window.OpenTutorial();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Tutorial && window.preGame.CurrentTutorialStep == TutorialStep.Point,
                "обучение открыто с шага наведения", "screen=" + window.preGame.CurrentScreen + ", step=" + window.preGame.CurrentTutorialStep);
            ui.AssertScreenFits("обучение");
            checks.Assert(window.gestures.Methods.Nod && window.gestures.Methods.Shake
                    && window.gestures.Methods.SideArm && window.gestures.Methods.Foot && window.gestures.Methods.CursorHold,
                "шаг наведения: маска способов — из настроек (не сужена)",
                "nod=" + window.gestures.Methods.Nod + ", shake=" + window.gestures.Methods.Shake
                + ", sideArm=" + window.gestures.Methods.SideArm + ", foot=" + window.gestures.Methods.Foot
                + ", hold=" + window.gestures.Methods.CursorHold);
            checks.Assert(window.preGame.HeaderText == "Обучение", "шапка обучения называет экран", "header=" + window.preGame.HeaderText);
            checks.Assert(window.preGame.TutorialCursorVisibility == Visibility.Visible
                    && window.preGame.TutorialTitleText == GestureLeader.Title(TutorialStep.Point),
                "шаг наведения: учебный курсор показан и текст своего шага",
                "курсор=" + window.preGame.TutorialCursorVisibility + ", заголовок=" + window.preGame.TutorialTitleText);
            for (var i = 0; i < window.HoldTicks(0.5); i++)
            {
                window.DriveGestures(window.GesturePointAt(window.shell.ActualWidth / 2.0, window.shell.ActualHeight / 2.0), 1); // рука поднята: курсор показан дольше удержания из настроек (плюс полсекунды на появление курсора)
                window.StepTutorial(1.0 / 30.0);
            }

            checks.Assert(window.preGame.CurrentTutorialStep == TutorialStep.Nod, "наведение засчитано: открыт шаг кивка",
                "step=" + window.preGame.CurrentTutorialStep);
            checks.Assert(window.preGame.TutorialCursorVisibility == Visibility.Visible
                    && window.preGame.TutorialTitleText == GestureLeader.Title(TutorialStep.Nod),
                "шаг кивка: учебный курсор показан и текст своего шага",
                "курсор=" + window.preGame.TutorialCursorVisibility + ", заголовок=" + window.preGame.TutorialTitleText);
            window.shell.UpdateLayout();
            // учебная кнопка — цель полосы (раскладка «Обучение», T109ze; рамка T110y3a):
            // найдена в корне жестов и стоит в полосе (0,774-0,938 высоты площади, «Считалка»)
            var practiceRowButton = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Нажмите жестом");
            checks.Assert(practiceRowButton != null && ReferenceEquals(practiceRowButton, window.preGame.TutorialPracticeButton),
                "учебная кнопка «Нажмите жестом» найдена в корне жестов",
                "кнопка=" + (practiceRowButton != null ? "есть" : "нет"));
            var practiceRowBounds = practiceRowButton!.TransformToAncestor(window.shell)
                .TransformBounds(new Rect(practiceRowButton.RenderSize));
            var practiceRowCenterY = (practiceRowBounds.Top + practiceRowBounds.Bottom) / 2.0;
            checks.Assert(practiceRowCenterY >= 0.774 * window.shell.ActualHeight && practiceRowCenterY <= 0.938 * window.shell.ActualHeight,
                "учебная кнопка «Нажмите жестом» стоит в полосе",
                "центр=" + practiceRowCenterY.ToString("0", inv)
                + ", полоса=" + (0.774 * window.shell.ActualHeight).ToString("0", inv) + "-"
                + (0.938 * window.shell.ActualHeight).ToString("0", inv));
            var practiceAim = window.GestureAimAt(window.preGame.TutorialPracticeButton);
            var practicePointing = window.GesturePointAt(practiceAim.X, practiceAim.Y);
            window.DriveGestures(practicePointing, 12); // после смены шага курсор появляется заново на учебной кнопке
            checks.Say("шаг=обучение-кивок курсор=" + window.gestures.CursorVisible + ", цель=" + window.gestures.HasTarget
                + ", кнопка=" + (ReferenceEquals(window.gestures.ActiveElement, window.preGame.TutorialPracticeButton) ? "учебная" : "другая"));

            // S157, T157: на шаге кивка работает только кивок — удержание курсора, включённое
            // в настройках, кнопку не нажимает (маска шага сужена), шаг кивка остаётся
            window.DriveGestures(practicePointing, window.HoldTicks(0.5));
            checks.Assert(window.preGame.CurrentTutorialStep == TutorialStep.Nod,
                "на шаге кивка удержание кнопку не нажимает: шаг кива остаётся",
                "step=" + window.preGame.CurrentTutorialStep);
            checks.Assert(!window.gestures.Methods.Shake && window.gestures.Methods.Nod
                    && !window.gestures.Methods.SideArm && !window.gestures.Methods.Foot && !window.gestures.Methods.CursorHold,
                "на шаге кивка маска сужена до показываемого способа",
                "nod=" + window.gestures.Methods.Nod + ", shake=" + window.gestures.Methods.Shake
                + ", sideArm=" + window.gestures.Methods.SideArm + ", foot=" + window.gestures.Methods.Foot
                + ", hold=" + window.gestures.Methods.CursorHold);
            // правка первого контура T157b: подсказка экрана обучения — по маске шага,
            // слова про покачивание на шаге кива нет
            checks.Assert(window.preGame.StatusLineText == GestureHints.GestureHint(false, nod: true, shake: false),
                "шаг кивка: подсказка экрана собрана по маске шага",
                "подсказка=" + window.preGame.StatusLineText);

            window.DriveGestures(MainWindow.WithHeadShift(practicePointing, 0.0, -0.10), 1); // кивок одним тиком: голова сразу возвращена
            checks.Assert(window.preGame.CurrentTutorialStep == TutorialStep.SideArm, "кивок на учебной кнопке засчитан: открыт шаг второй руки",
                "step=" + window.preGame.CurrentTutorialStep);
            checks.Assert(window.preGame.TutorialTitleText == GestureLeader.Title(TutorialStep.SideArm),
                "шаг второй руки: текст своего шага", "заголовок=" + window.preGame.TutorialTitleText);
            // правка первого контура T157b: на шаге второй руки подсказка — только про руку
            // (второй способ в сборщике подсказок не называется, слова про голову из маски шага пропали)
            checks.Assert(window.preGame.StatusLineText == GestureHints.GestureHintArmOnly,
                "шаг второй руки: подсказка экрана собрана по маске шага",
                "подсказка=" + window.preGame.StatusLineText);

            // шаг второй руки (S157, T157): учебная кнопка и курсор на шаге «да», нажатие
            // второй рукой — источник GestureDemo (как в GestureSideArmFootInputTests):
            // рука в стороне 90 градусов, подтверждение на ~18-м кадре
            window.shell.UpdateLayout();
            var sideArmAim = window.GestureAimAt(window.preGame.TutorialPracticeButton);
            var sideArmPointing = window.GesturePointAt(sideArmAim.X, sideArmAim.Y);
            window.DriveGestures(sideArmPointing, 12);
            checks.Assert(window.preGame.TutorialCursorVisibility == Visibility.Visible
                    && ReferenceEquals(window.gestures.ActiveElement, window.preGame.TutorialPracticeButton),
                "шаг второй руки: курсор на учебной кнопке",
                "курсор=" + window.preGame.TutorialCursorVisibility + ", кнопка="
                + (ReferenceEquals(window.gestures.ActiveElement, window.preGame.TutorialPracticeButton) ? "учебная" : "другая"));
            window.DriveGestures(GestureDemo.WithSideArm(sideArmPointing, 90.0), 20);
            checks.Assert(window.preGame.CurrentTutorialStep == TutorialStep.Foot, "вторая рука на учебной кнопке засчитана: открыт шаг ноги",
                "step=" + window.preGame.CurrentTutorialStep);
            checks.Assert(window.preGame.TutorialTitleText == GestureLeader.Title(TutorialStep.Foot),
                "шаг ноги: текст своего шага", "заголовок=" + window.preGame.TutorialTitleText);

            // шаг ноги (S157, T157): правая нога вперёд, подтверждение через ~1,2 с
            // удержания выдвижения (36-й кадр, как в GestureSideArmFootInputTests)
            window.shell.UpdateLayout();
            var footAim = window.GestureAimAt(window.preGame.TutorialPracticeButton);
            var footPointing = window.GesturePointAt(footAim.X, footAim.Y);
            window.DriveGestures(footPointing, 12);
            window.DriveGestures(GestureDemo.WithFootOut(footPointing, FootSide.Right, 0.30), 45);
            checks.Assert(window.preGame.CurrentTutorialStep == TutorialStep.Hold, "нога на учебной кнопке засчитана: открыт шаг удержания",
                "step=" + window.preGame.CurrentTutorialStep);
            checks.Assert(window.preGame.TutorialTitleText == GestureLeader.Title(TutorialStep.Hold),
                "шаг удержания: текст своего шага", "заголовок=" + window.preGame.TutorialTitleText);

            // шаг удержания (S157, T157): кивок кнопку не нажимает (маска шага сужена),
            // удержание курсора из настройки нажимает — шаг засчитан
            window.shell.UpdateLayout();
            var holdAim = window.GestureAimAt(window.preGame.TutorialPracticeButton);
            var holdPointing = window.GesturePointAt(holdAim.X, holdAim.Y);
            window.DriveGestures(holdPointing, 12);
            window.DriveGestures(MainWindow.WithHeadShift(holdPointing, 0.0, -0.10), 3);
            checks.Assert(window.preGame.CurrentTutorialStep == TutorialStep.Hold,
                "на шаге удержания кивок кнопку не нажимает: шаг остаётся",
                "step=" + window.preGame.CurrentTutorialStep);
            window.DriveGestures(holdPointing, window.HoldTicks(1.5));
            checks.Assert(window.preGame.CurrentTutorialStep == TutorialStep.Shake, "удержание на учебной кнопке засчитано: открыт шаг покачивания",
                "step=" + window.preGame.CurrentTutorialStep);
            checks.Assert(window.preGame.TutorialTitleText == GestureLeader.Title(TutorialStep.Shake),
                "шаг покачивания: текст своего шага", "заголовок=" + window.preGame.TutorialTitleText);
            window.DriveGestures(GestureDemo.Stance(), 3);
            window.DriveGestures(GestureDemo.Shake(0.10), 5);
            window.DriveGestures(GestureDemo.Shake(-0.10), 15);
            checks.Assert(window.preGame.CurrentTutorialStep == TutorialStep.Stop, "покачивание засчитано: открыт шаг остановки танца",
                "step=" + window.preGame.CurrentTutorialStep);
            checks.Assert(window.preGame.TutorialCursorVisibility == Visibility.Collapsed
                    && window.preGame.TutorialTitleText == GestureLeader.Title(TutorialStep.Stop)
                    && window.preGame.TutorialHoldText == "Держите " + TuningSettings.HoldWords(window.settingsState.Tuning.HoldSec)
                    && window.preGame.TutorialHoldVisibility == Visibility.Visible,
                "шаг остановки: наставник в позе, счёт времени из настройки, курсора нет",
                "курсор=" + window.preGame.TutorialCursorVisibility + ", заголовок=" + window.preGame.TutorialTitleText
                + ", счёт=" + window.preGame.TutorialHoldText + ", виден=" + window.preGame.TutorialHoldVisibility);
            ui.AssertScreenFits("обучение-остановка");

            // четвёртый шаг (S137, T109ze): в трекер обучения подаётся StopPoseDemo.Pose();
            // HoldSec — время удержания из настроек (T110ae4): шаг засчитан, обучение пройдено
            window.tutorial.tutorialDemoFrame = StopPoseDemo.Pose();
            for (var i = 0; i < (int)((window.settingsState.Tuning.HoldSec + 1.5) * 30) && window.preGame.CurrentScreen == PreGameScreen.Tutorial; i++)
            {
                window.StepTutorial(1.0 / 30.0); // удержание из настроек с запасом 1,5 с, тик 1/30 с
            }

            window.tutorial.tutorialDemoFrame = null;
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu, "поза остановки держится время удержания из настроек: обучение пройдено, открыто главное меню",
                "screen=" + window.preGame.CurrentScreen);
            checks.Assert(window.profiles.Current != null && window.profiles.Current.TutorialDoneUtc != null, "после обучения профиль помнит, что оно пройдено",
                "profile=" + (window.profiles.Current != null ? window.profiles.Current.Name : "нет"));
            checks.Say("шаг=обучение-остановка экран=" + window.preGame.CurrentScreen);

            var savedProfiles = ProfileStore.Load(profilesPath);
            checks.Assert(savedProfiles.Current != null && savedProfiles.Current.TutorialDoneUtc != null,
                "отметка обучения записана в хранилище", "path=" + profilesPath);

            // S157, T157: после обучения маска способов возвращена к настройкам
            checks.Assert(window.gestures.Methods.Nod == window.settingsState.Tuning.Nod && window.gestures.Methods.Shake == window.settingsState.Tuning.Shake
                    && window.gestures.Methods.SideArm == window.settingsState.Tuning.SideArm && window.gestures.Methods.Foot == window.settingsState.Tuning.Foot
                    && window.gestures.Methods.CursorHold == window.settingsState.Tuning.CursorHold,
                "после обучения маска способов равна настройкам",
                "nod=" + window.gestures.Methods.Nod + "/" + window.settingsState.Tuning.Nod + ", shake=" + window.gestures.Methods.Shake + "/" + window.settingsState.Tuning.Shake
                + ", sideArm=" + window.gestures.Methods.SideArm + "/" + window.settingsState.Tuning.SideArm
                + ", foot=" + window.gestures.Methods.Foot + "/" + window.settingsState.Tuning.Foot
                + ", hold=" + window.gestures.Methods.CursorHold + "/" + window.settingsState.Tuning.CursorHold);
            // правка первого контура T157b: вид получил маску настроек обратно — подсказка
            // главного меню снова собрана по включателям (кивок и покачивание включены)
            checks.Assert(window.preGame.StatusLineText == GestureHints.GestureHintMenu,
                "после обучения подсказка экранов собрана по включателям из настроек",
                "подсказка=" + window.preGame.StatusLineText);
            window.ApplyTuning(TuningSettings.Default); // включатели способов возвращены: шаги ниже идут с умолчанием (S156)

            // «Пропустить» отмечает обучение; выход иначе обучение не отмечает (S80)
            window.SelectProfile(window.profiles.Profiles.First(p => p.Name == "Аня").Id);
            window.OpenTutorial();
            var skipButton = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Пропустить");
            checks.Assert(skipButton != null, "кнопка «Пропустить» найдена", "screen=" + window.preGame.CurrentScreen);
            skipButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu && window.profiles.Current != null
                && window.profiles.Current.Name == "Аня" && window.profiles.Current.TutorialDoneUtc != null,
                "«Пропустить» отмечает обучение и открывает главное меню",
                "screen=" + window.preGame.CurrentScreen + ", profile=" + (window.profiles.Current != null ? window.profiles.Current.Name : "нет"));

            window.SelectProfile(window.profiles.Profiles.First(p => p.Name == "Гость").Id);
            window.OpenTutorial();
            window.BackToLibrary(); // уход из обучения без «Пропустить»
            window.StepTutorial(1.0 / 30.0);
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu && window.profiles.Current != null
                && window.profiles.Current.Name == "Гость" && window.profiles.Current.TutorialDoneUtc == null,
                "выход из обучения иначе обучение не отмечает",
                "screen=" + window.preGame.CurrentScreen + ", profile=" + (window.profiles.Current != null ? window.profiles.Current.Name : "нет"));

            // S157, T157: обрыв обучения («назад») возвращает маску способов к настройкам
            checks.Assert(window.gestures.Methods.Nod == window.settingsState.Tuning.Nod && window.gestures.Methods.Shake == window.settingsState.Tuning.Shake
                    && window.gestures.Methods.SideArm == window.settingsState.Tuning.SideArm && window.gestures.Methods.Foot == window.settingsState.Tuning.Foot
                    && window.gestures.Methods.CursorHold == window.settingsState.Tuning.CursorHold,
                "выход из обучения возвращает маску способов к настройкам",
                "nod=" + window.gestures.Methods.Nod + "/" + window.settingsState.Tuning.Nod + ", shake=" + window.gestures.Methods.Shake + "/" + window.settingsState.Tuning.Shake
                + ", sideArm=" + window.gestures.Methods.SideArm + "/" + window.settingsState.Tuning.SideArm
                + ", foot=" + window.gestures.Methods.Foot + "/" + window.settingsState.Tuning.Foot
                + ", hold=" + window.gestures.Methods.CursorHold + "/" + window.settingsState.Tuning.CursorHold);
        }
    }
}
