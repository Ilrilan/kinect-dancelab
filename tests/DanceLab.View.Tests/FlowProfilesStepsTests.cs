// T111f4: проверка окна — шаги экрана Profiles в таблице переходов (specs/player/
// trial-pregame-states.md, «Профили и редактор»): читатель шага даёт Plain, FromLogin,
// Remeasure и DuoSlot; все 15 условий закрытия списка зарегистрированы в реестре
// условий окна; общая проверка шага проходит на Plain, FromLogin и DuoSlot (на
// Remeasure у видимой кнопки «Новый профиль» строки в таблице нет, шаг проверяется
// строками напрямую); действие Profile.Close оставляет окно на цели строки: с
// FromLogin на вход, с Plain на экран, откуда список открыт. Окно без Show, по
// образцу FlowCameraStepsTests.cs; список кормится демо-профилями; адрес возврата
// списка пишет вид при входе в поддерево профилей (PreGameChrome.Navigation.cs),
// поэтому перед показом списка явно показывается экран входа.

using System.Reflection;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;
using static DanceLab.View.Tests.LayoutFitsProfilesData;

namespace DanceLab.View.Tests
{
    /// <summary>Шаги экрана Profiles (T111f4). Коллекция без параллельности: создание
    /// MainWindow держит статические незамороженные кисти окна (thread affinity),
    /// как в MainWindowFlowWiringTests.</summary>
    [Collection("MainWindowSerial")]
    public class FlowProfilesStepsTests
    {
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

        /// <summary>Окно в тестовом хосте, в игровом оформлении и на ступени PreGame, без
        /// Show; вид — поле preGame отражением, координатор — поле окна.</summary>
        private static MainWindow WindowInGame(out PreGameChrome preGame, out FlowCoordinator coordinator)
        {
            var window = new MainWindow(new Options());
            typeof(MainWindow).GetMethod("SetUiMode", Private)!.Invoke(window, new object[] { UiMode.Game });
            typeof(MainWindow).GetMethod("ShowPreGame", Private)!.Invoke(window, new object[] { true });
            preGame = (PreGameChrome)typeof(MainWindow).GetField("preGame", Private)!.GetValue(window)!;
            coordinator = window.coordinator;
            return window;
        }

        /// <summary>Список «Кто играет» с демо-профилями, открытый с названного экрана:
        /// адрес возврата списка пишет вид при Show, поэтому экран входа показывается
        /// явно перед списком.</summary>
        private static void OpenProfilesFrom(PreGameChrome preGame, PreGameScreen entry)
        {
            DemoProfilesInto(preGame);
            preGame.Show(entry);
            preGame.Show(PreGameScreen.Profiles);
        }

        /// <summary>Выбираемое место окна: закрытое свойство duoSlotChoosing (оно
        /// пересылает в фичу профилей), чтобы не строить вход вдвоём.</summary>
        private static void SetDuoSlotChoosing(MainWindow window, int? slot)
        {
            typeof(MainWindow).GetProperty("duoSlotChoosing", Private)!.SetValue(window, slot);
        }

        /// <summary>(1) Читатель шага: список с меню даёт Plain, со входа — FromLogin,
        /// в перезаписи мерок — Remeasure, при выбираемом месте — DuoSlot; после сброса
        /// флагов список с меню снова даёт Plain.</summary>
        [Fact]
        public void StepReader_GivesPlainFromLoginRemeasureDuoSlot()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame, out _);
                OpenProfilesFrom(preGame, PreGameScreen.Menu);
                Assert.Equal("Plain", window.stepReaders.Read(PreGameScreen.Profiles));

                OpenProfilesFrom(preGame, PreGameScreen.Login);
                Assert.Equal("FromLogin", window.stepReaders.Read(PreGameScreen.Profiles));

                window.RemeasureProfileIdForChecks = "p1";
                Assert.Equal("Remeasure", window.stepReaders.Read(PreGameScreen.Profiles));
                window.RemeasureProfileIdForChecks = null;

                SetDuoSlotChoosing(window, 0);
                Assert.Equal("DuoSlot", window.stepReaders.Read(PreGameScreen.Profiles));
                SetDuoSlotChoosing(window, null);

                OpenProfilesFrom(preGame, PreGameScreen.Menu);
                Assert.Equal("Plain", window.stepReaders.Read(PreGameScreen.Profiles));
            });
        }

        /// <summary>(2) Все 15 условий закрытия списка зарегистрированы в реестре условий
        /// окна; перечень — FlowPreGameActionsTests.ProfileReturnScreens (публичные
        /// константы PreGameGuards).</summary>
        [Fact]
        public void AllReturnGuards_RegisteredInWindowGuards()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out _, out _);
                var guards = (FlowGuards)typeof(MainWindow).GetField("guards", Private)!.GetValue(window)!;
                Assert.Equal(15, FlowPreGameActionsTests.ProfileReturnScreens.Length);
                foreach (var (_, guard) in FlowPreGameActionsTests.ProfileReturnScreens)
                {
                    Assert.True(guards.IsRegistered(guard), "не зарегистрировано: " + guard);
                }
            });
        }

        /// <summary>(3) Общая проверка шага проходит на Plain, FromLogin и DuoSlot (список
        /// с демо-профилями); на Remeasure у видимой кнопки «Новый профиль» строки в
        /// таблице нет (спека: на шаге Remeasure кнопки нет), поэтому шаг проверяется
        /// строками напрямую: закрытие и карточка есть, строки New нет.</summary>
        [Fact]
        public void Coverage_Check_PassesOnPlainFromLoginDuoSlot_RemeasureCheckedByRows()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame, out _);

                OpenProfilesFrom(preGame, PreGameScreen.Menu);
                PreGameStepRowsCoverage.Check(
                    window, PreGameScreen.Profiles, "Plain", CommandKind.Cancel, CommandKind.Back);

                OpenProfilesFrom(preGame, PreGameScreen.Login);
                PreGameStepRowsCoverage.Check(
                    window, PreGameScreen.Profiles, "FromLogin", CommandKind.Cancel, CommandKind.Back);

                SetDuoSlotChoosing(window, 0);
                PreGameStepRowsCoverage.Check(
                    window, PreGameScreen.Profiles, "DuoSlot", CommandKind.Cancel, CommandKind.Back);
                SetDuoSlotChoosing(window, null);

                window.RemeasureProfileIdForChecks = "p1";
                window.machine.Jump(FlowState.PreGame(PreGameScreen.Profiles, "Remeasure"));
                Assert.NotEmpty(window.machine.Rows(
                    new FlowCommand(CommandKind.Cancel, null, FlowSource.Program)));
                Assert.NotEmpty(window.machine.Rows(
                    new FlowCommand(CommandKind.Back, null, FlowSource.Program)));
                Assert.NotEmpty(window.machine.Rows(
                    new FlowCommand(CommandKind.Press, Targets.ProfileCardPrefix + "p1", FlowSource.Program)));
                Assert.Empty(window.machine.Rows(
                    new FlowCommand(CommandKind.Press, Targets.ProfileNew, FlowSource.Program)));
                window.RemeasureProfileIdForChecks = null;
            });
        }

        /// <summary>(4) Действие Profile.Close оставляет окно на цели строки: с шага
        /// FromLogin закрывает на вход, с шага Plain — на экран, откуда список открыт.</summary>
        [Fact]
        public void ProfileClose_Action_LeavesWindowOnReturnScreen()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame, out var coordinator);

                OpenProfilesFrom(preGame, PreGameScreen.Login);
                coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.ProfileClose, FlowSource.Pointer));
                Assert.Equal(PreGameScreen.Login, preGame.CurrentScreen);
                Assert.Equal(FlowState.PreGame(PreGameScreen.Login), window.machine.State);

                OpenProfilesFrom(preGame, PreGameScreen.Menu);
                coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.ProfileClose, FlowSource.Pointer));
                Assert.Equal(PreGameScreen.Menu, preGame.CurrentScreen);
                Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), window.machine.State);
            });
        }
    }
}
