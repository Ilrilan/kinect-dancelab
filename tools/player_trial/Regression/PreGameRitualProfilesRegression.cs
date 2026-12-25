// Regression/PreGameRitualProfilesRegression.cs — сегмент «таймаут входа, вопрос входа,
// профили» прогона pregame (К16-i, нарезка водителей регрессий,
// specs/player/trial-architecture.md): стояние без движения кончается таймаутом, человек
// узнаётся по стойке, панели входа целиком в площади, таймаут перезапускает ритуал сам,
// на входе жесты не читаются, кивок без курсора выполняет «Это я»; вход без совпадения зовёт
// создать или выбрать профиль: ответ головой, голос «да» и «нет», выбор профиля и создание
// профиля дописывают мерки версией. Код перенесён слово в слово (К16, строка
// T111f8y–T111f8af); обращение к членам окна — через window, к журналу проверок — через
// checks, к проверкам интерфейса — через ui.

using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Voice;

namespace PlayerTrial
{
    /// <summary>Сегмент «таймаут входа, вопрос входа, профили» прогона pregame: таймаут
    /// стояния и узнавание по стойке, перезапуск ритуала после таймаута, жесты и кивок на
    /// входе, вход без совпадения (ответ головой, голос, выбор и создание профиля)
    /// (S61, S63, S72, S111, S121, T76, T109s, T110b, T110g2, T110v, T110z4).</summary>
    internal sealed class PreGameRitualProfilesRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly PreGameUiChecks ui;
        private readonly CultureInfo inv;

        public PreGameRitualProfilesRegression(MainWindow window, RegressionChecks checks, PreGameUiChecks ui, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.ui = ui;
            this.inv = inv;
        }

        public void Run()
        {
            // 1d: человек стоит и не поднимает руки: таймаут, узнавание по стойке (S63)
            window.ritualState.RitualDemo = true;
            window.ritualState.RitualDemoStand = true;
            window.ShowLogin();
            for (var spent = 0.0; spent < WindowRitualState.RitualTimeoutLimitSec && window.ritualState.LastRitualState.Phase != RitualPhase.TimedOut; spent += 1.0 / 30.0)
            {
                window.StepRitual(1.0 / 30.0);
            }

            checks.Assert(window.ritualState.LastRitualState.Phase == RitualPhase.TimedOut, "стояние без движения кончается таймаутом",
                "phase=" + window.ritualState.LastRitualState.Phase);
            checks.Assert(window.ritualState.RitualMatch.Profile != null && window.ritualState.RitualMatch.Profile.Name == "Демо", "после таймаута человек узнаётся по стойке",
                "match=" + (window.ritualState.RitualMatch.Profile != null ? window.ritualState.RitualMatch.Profile.Name : "null")
                + ", similarity=" + window.ritualState.RitualMatch.Similarity.ToString("0.000", inv));
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Login, "после таймаута окно ждёт человека на входе",
                "screen=" + window.preGame.CurrentScreen);

            // 1d-проверка: панели «Эталон» и «Вы» целиком в площади (T110g2)
            ui.AssertLoginPanelsInArea();

            // 1d-повтор (specs/player/trial-scene.md, S111, T109s): кнопки «Повторить» нет,
            // подсказка «Встаньте в кадр и повторите», через 1,5 секунды ритуал начинается сам
            checks.Assert(MainWindow.FindButtonByText(window.preGame.Root, "Повторить") == null,
                "кнопки «Повторить» на входе после таймаута нет", "screen=" + window.preGame.CurrentScreen);
            checks.Assert(window.preGame.LoginNoteText == "Встаньте в кадр и повторите",
                "после таймаута подсказка «Встаньте в кадр и повторите»",
                "note=" + (window.preGame.LoginNoteText.Length == 0 ? "пусто" : "«" + window.preGame.LoginNoteText + "»"));
            var restarted = false;
            for (var spent = 0.0; spent < 2.0 && window.ritualState.LastRitualState.Phase == RitualPhase.TimedOut; spent += 1.0 / 30.0)
            {
                window.StepRitual(1.0 / 30.0);
                if (window.ritualState.LastRitualState.Phase == RitualPhase.Waiting)
                {
                    restarted = true;
                }
            }

            checks.Assert(restarted && window.ritualState.LastRitualState.Phase == RitualPhase.Waiting,
                "таймаут перезапускает ритуал сам за 1,5 секунды",
                "phase=" + window.ritualState.LastRitualState.Phase + ", restarted=" + restarted);

            // 1d-жесты: на входе жесты не читаются (trial-gesture-menu S72, T76): Step не вызывается
            var gestureSteps = window.gestures.StepCount;
            window.DriveGestures(window.GesturePointAt(window.shell.ActualWidth / 2.0, window.shell.ActualHeight / 2.0), 5);
            checks.Assert(window.gestures.StepCount == gestureSteps && !window.gestures.CursorVisible, "на входе жесты не читаются",
                "StepCount+" + (window.gestures.StepCount - gestureSteps).ToString(inv) + ", cursor=" + window.gestures.CursorVisible);
            window.ritualState.RitualDemoStand = false;

            // 1d-кивок (S121, T110b): на входе после ритуала кивок без курсора выполняет
            // «Это я»: целей и плоскости на входе нет, Step идёт с пустым списком целей,
            // ответ головой решает окно
            window.ritualState.RitualDemo = true;
            window.ShowLogin();
            for (var spent = 0.0; spent < window.RitualDemoLimitSec && window.ritualState.LastRitualState.Phase != RitualPhase.Done; spent += 1.0 / 30.0)
            {
                window.StepRitual(1.0 / 30.0);
            }

            checks.Assert(window.ritualState.LastRitualState.Phase == RitualPhase.Done
                    && window.preGame.LoginStep() == "Done.Known" && LoginScreenProbe.ButtonByText(window.preGame, "Это я") != null,
                "после ритуала на входе ждёт строка шага Done.Known и кнопка «Это я» (S121, T111f4k2: кивок ведёт строка Confirm шага)",
                "phase=" + window.ritualState.LastRitualState.Phase + ", step=" + window.preGame.LoginStep());
            var loginNodSteps = window.gestures.StepCount;
            window.DriveGestures(GestureDemo.Stance(), 30); // стойка: часы трекера идут, жеста нет
            checks.Assert(window.gestures.StepCount > loginNodSteps && !window.gestures.CursorVisible,
                "на входе-вопросе тики жестов идут без курсора",
                "StepCount+" + (window.gestures.StepCount - loginNodSteps).ToString(inv)
                + ", курсор=" + window.gestures.CursorVisible);
            window.DriveGestures(MainWindow.WithHeadShift(GestureDemo.Stance(), 0.0, -0.10), 3);
            checks.Assert(!window.gestures.CursorVisible && window.preGame.CurrentScreen == PreGameScreen.Menu,
                "на входе после ритуала кивок без курсора выполняет «Это я»",
                "screen=" + window.preGame.CurrentScreen + ", курсор=" + window.gestures.CursorVisible);
            window.ritualState.RitualDemo = false;

            // 1e: после ритуала без совпадения профиль выбран или создан из списка со входа: мерки входа дописаны (S61)
            window.profiles = DemoProfiles.Build(withDemo: false, demoCurrent: false);
            window.Profiles.appliedProfileId = null;
            window.preGame.SetProfiles(window.profiles);
            window.ShowLogin();
            window.ritualState.RitualDemo = true;
            for (var spent = 0.0; spent < window.RitualDemoLimitSec; spent += 1.0 / 30.0)
            {
                window.StepRitual(1.0 / 30.0);
                if (window.ritualState.RitualFinished)
                {
                    break; // Done: дальше ведут следующие шаги (граница от констант, T110v)
                }
            }

            checks.Assert(window.ritualState.RitualFinished && window.ritualState.RitualMatch.Similarity < ProfileMatcher.SuggestAt, "без совпадения профиль не предложен",
                "similarity=" + window.ritualState.RitualMatch.Similarity.ToString("0.000", inv));
            checks.Assert(window.preGame.LoginNoteText == "Создайте профиль или выберите из списка"
                    + "\nКивните — новый профиль, покачайте головой — выбрать из списка",
                "вход без совпадения зовёт создать или выбрать профиль (T110z4)",
                "note=" + (window.preGame.LoginNoteText.Length == 0 ? "пусто" : "«" + window.preGame.LoginNoteText + "»"));

            // T110z4, T111f4k2: в «Не узнал» кивок и покачивание ведут строки шага Done.None
            // (Confirm «Новый профиль», Cancel «Выбрать профиль»), а ряд кнопок между тиками
            // ритуала не перестраивается — кнопка под мышью сохраняется между нажатием и отпусканием
            var doneNone = PlayerFlow.Table[FlowState.PreGame(PreGameScreen.Login, "Done.None")];
            checks.Assert(
                doneNone[new FlowKey(CommandKind.Confirm, null)][0].Action == Targets.LoginNewProfile
                && doneNone[new FlowKey(CommandKind.Cancel, null)][0].Action == Targets.LoginPickProfile,
                "вход без совпадения ждёт и кивок, и покачивание: строки шага Done.None ведут те же действия",
                "confirm=" + doneNone[new FlowKey(CommandKind.Confirm, null)][0].Action
                + ", cancel=" + doneNone[new FlowKey(CommandKind.Cancel, null)][0].Action);
            var newProfileButton = LoginScreenProbe.ButtonByText(window.preGame, "Новый профиль");
            checks.Assert(newProfileButton != null, "вход без совпадения показывает «Новый профиль»",
                "screen=" + window.preGame.CurrentScreen);
            window.StepRitual(1.0 / 30.0);
            window.StepRitual(1.0 / 30.0);
            checks.Assert(ReferenceEquals(LoginScreenProbe.ButtonByText(window.preGame, "Новый профиль"), newProfileButton),
                "кнопка ряда входа не перестраивается между тиками ритуала",
                "та же ссылка=" + ReferenceEquals(LoginScreenProbe.ButtonByText(window.preGame, "Новый профиль"), newProfileButton));

            // голос в «Не узнал» (T110z4): «да» — создание профиля, «нет» — выбор из списка,
            // тот же путь OnVoiceCommand, что на экранах-вопросах (S121)
            window.OnVoiceCommand(new VoiceCommand("да", 1.0, 0.0, VoiceAction.Yes, null, null));
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.ProfileEdit,
                "в состоянии «Не узнал» голос «да» открывает создание профиля",
                "screen=" + window.preGame.CurrentScreen);
            window.preGame.Show(PreGameScreen.Login); // ряд и ответ головой собираются при показе экрана (T110z4)
            window.OnVoiceCommand(new VoiceCommand("нет", 1.0, 0.0, VoiceAction.No, null, null));
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Profiles,
                "в состоянии «Не узнал» голос «нет» открывает выбор профиля",
                "screen=" + window.preGame.CurrentScreen);

            window.preGame.Show(PreGameScreen.Profile); // «Выбрать профиль»: экран профиля открыт с входа
            var anya = window.profiles.Profiles.First(p => p.Name == "Аня");
            window.SelectProfile(anya.Id);
            checks.Assert(window.profiles.Current != null && window.profiles.Current.Name == "Аня" && window.profiles.Current.Versions.Count == 2,
                "выбор профиля со входа дописывает мерки версией",
                "current=" + (window.profiles.Current != null ? window.profiles.Current.Name : "null")
                + ", versions=" + (window.profiles.Current != null ? window.profiles.Current.Versions.Count.ToString(inv) : "нет"));

            window.ShowLogin();
            window.ritualState.RitualDemo = true;
            for (var spent = 0.0; spent < window.RitualDemoLimitSec; spent += 1.0 / 30.0)
            {
                window.StepRitual(1.0 / 30.0);
                if (window.ritualState.RitualFinished)
                {
                    break; // Done: дальше ведут следующие шаги (граница от констант, T110v)
                }
            }

            window.preGame.Show(PreGameScreen.Profile);
            window.CreateProfile("Тест", "#7FD3FF");
            checks.Assert(window.profiles.Current != null && window.profiles.Current.Name == "Тест" && window.profiles.Current.Versions.Count == 1,
                "новый профиль со входа получает мерки первой версией",
                "current=" + (window.profiles.Current != null ? window.profiles.Current.Name : "null")
                + ", versions=" + (window.profiles.Current != null ? window.profiles.Current.Versions.Count.ToString(inv) : "нет"));
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu, "после создания профиля открыто главное меню",
                "screen=" + window.preGame.CurrentScreen);
            window.ritualState.RitualDemo = false;
        }
    }
}
