// T111f4 (шаг второй): тесты окна — шаги входа без вдвоём (specs/player/trial-pregame-states.md,
// таблица «Вход (экран Login)», поправки 08:45 и 10:10): читатель шага даёт NoSensor без сенсора,
// Counting в начале счёта, Done.Known/Suggest/None по данным совпадения, Remeasure в режиме
// перезаписи мерок; девять условий исхода счёта зарегистрированы в реестре условий окна; общая
// проверка шага PreGameStepRowsCoverage.Check проходит на Counting (вид Cancel) и NoSensor.
// Регистрации и вызовы действий строк события проверяет FlowPreGameActionsTests.Login.cs.
// Окно без Show, по образцу FlowSceneCheckStepsTests.cs.

using System;
using System.Reflection;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using PlayerTrial;
using Xunit;
using static DanceLab.View.Tests.LayoutFitsProfilesData;

namespace DanceLab.View.Tests
{
    /// <summary>Строки шагов входа без вдвоём в окне (T111f4, шаг второй). Коллекция без
    /// параллельности: создание MainWindow держит статические кисти окна.</summary>
    [Collection("MainWindowSerial")]
    public class FlowLoginSoloStepsTests
    {
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

        /// <summary>Окно в тестовом хосте, в игровом оформлении и на ступени PreGame,
        /// без Show; вид — поле preGame отражением.</summary>
        private static MainWindow WindowInGame(out PreGameChrome preGame)
        {
            var window = new MainWindow(new Options());
            typeof(MainWindow).GetMethod("SetUiMode", Private)!.Invoke(window, new object[] { UiMode.Game });
            typeof(MainWindow).GetMethod("ShowPreGame", Private)!.Invoke(window, new object[] { true });
            preGame = (PreGameChrome)typeof(MainWindow).GetField("preGame", Private)!.GetValue(window)!;
            return window;
        }

        /// <summary>Поле или свойство вида по имени (T111f8lg2): состояние счёта и совпадения
        /// живёт в LoginRitualState, у класса остались свойства-переходники с прежними именами;
        /// остальные имена — поля класса.</summary>
        private static void Set(PreGameChrome preGame, string name, object value)
        {
            var field = typeof(PreGameChrome).GetField(name, Private);
            if (field != null)
            {
                field.SetValue(preGame, value);
                return;
            }

            typeof(PreGameChrome).GetProperty(name, Private)!.SetValue(preGame, value);
        }

        private static void UpdateLoginState(PreGameChrome preGame)
        {
            typeof(PreGameChrome).GetMethod("UpdateLoginState", Private)!.Invoke(preGame, null);
        }

        private static UserProfile Profile(string name)
        {
            return UserProfile.Create(name, "#224488", new DateTime(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc));
        }

        /// <summary>(1) Читатель шага: сенсор не запущен — NoSensor, счёт идёт — Counting.</summary>
        [Fact]
        public void StepReader_CountingAndNoSensor_BySensor()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                DemoProfilesInto(preGame);
                Assert.Equal("NoSensor", window.stepReaders.Read(PreGameScreen.Login));

                Set(preGame, "sensorRunning", true);
                Assert.Equal("Counting", window.stepReaders.Read(PreGameScreen.Login));
            });
        }

        /// <summary>(2) Читатель шага по данным совпадения после оконченного счёта:
        /// профиль узнан — Done.Known, предложен — Done.Suggest, без совпадения — Done.None.</summary>
        [Fact]
        public void StepReader_DoneByMatch_KnownSuggestNone()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                DemoProfilesInto(preGame);
                Set(preGame, "ritualState", new RitualState(RitualPhase.Done, 3, 1.0, null, null, false));
                Set(preGame, "ritualMatch", new ProfileMatch(Profile("Аня"), 1.0));
                Assert.Equal("Done.Known", window.stepReaders.Read(PreGameScreen.Login));

                Set(preGame, "ritualMatch", new ProfileMatch(
                    Profile("Боря"), (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2));
                Assert.Equal("Done.Suggest", window.stepReaders.Read(PreGameScreen.Login));

                Set(preGame, "ritualMatch", new ProfileMatch(null, 0.0));
                Assert.Equal("Done.None", window.stepReaders.Read(PreGameScreen.Login));
            });
        }

        /// <summary>(3) Читатель шага в режиме перезаписи мерок — Remeasure.</summary>
        [Fact]
        public void StepReader_Remeasure_InRemeasureMode()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                Set(preGame, "remeasureMode", true);
                Assert.Equal("Remeasure", window.stepReaders.Read(PreGameScreen.Login));
            });
        }

        /// <summary>(4) Восемь условий исхода счёта зарегистрированы в реестре условий окна.</summary>
        [Fact]
        public void OutcomeGuards_Registered()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                var guards = (FlowGuards)typeof(MainWindow).GetField("guards", Private)!.GetValue(window)!;
                foreach (var name in new[]
                {
                    PreGameGuards.RitualRestart, PreGameGuards.RitualRemeasured,
                    PreGameGuards.RitualDoneKnown, PreGameGuards.RitualDoneSuggest, PreGameGuards.RitualDoneNone,
                    PreGameGuards.RitualTimedOutKnown, PreGameGuards.RitualTimedOutSuggest, PreGameGuards.RitualTimedOutNone,
                })
                {
                    Assert.True(guards.IsRegistered(name), "не зарегистрировано: " + name);
                }
            });
        }

        /// <summary>(5) Общая проверка шага проходит на Counting (событие и Cancel) и
        /// NoSensor (событие); ряд входа перестраивается под состояние счёта.</summary>
        [Fact]
        public void Coverage_Check_PassesOnCountingAndNoSensor()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                DemoProfilesInto(preGame);

                Set(preGame, "sensorRunning", true);
                UpdateLoginState(preGame);
                PreGameStepRowsCoverage.Check(
                    window, PreGameScreen.Login, "Counting", CommandKind.LoginOutcome, CommandKind.Cancel);

                Set(preGame, "sensorRunning", false);
                UpdateLoginState(preGame);
                PreGameStepRowsCoverage.Check(window, PreGameScreen.Login, "NoSensor", CommandKind.LoginOutcome);
            });
        }
    }
}
