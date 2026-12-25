using System;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using PlayerTrial;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка ответов на входе вдвоём (trial-login-no-mouse-change,
    /// T110aa, S23; T111f4 вход вдвоём; «Безоконные тесты»): экран PreGameChrome строится
    /// в корне Grid 1320 на 780 в потоке STA без создания окна, как в LoginDuoConfirmTests.
    /// Факты из кода (T111f4, «Механизм» п. 7):
    /// - на входе вдвоём пара ответов головы HeadAnswer.Yes и HeadAnswer.No не задана:
    ///   ответ места и голос без места идут строкой шага Duo через слой окна
    ///   (команды Confirm, Cancel и Press целей мест, MainWindow.VoiceAnswers.cs);
    /// - на шаге Done.Known с узнанным профилем команда Confirm ведёт строкой таблицы
    ///   с действием Login.ThisIsMe: вход выполняет тело действия окна (T111f4k2).
    /// </summary>
    public class LoginDuoAnswerTests
    {
        /// <summary>Размеры окна тестов (окно по умолчанию 1320 на 780, «Считалка»).</summary>
        private const double RootWidth = 1320.0;

        private const double RootHeight = 780.0;

        /// <summary>Строит экран входа без окна: корень окна 1320 на 780, обёртка игровой
        /// площади (PlayArea.Layout, как окно и LoginDuoConfirmTests), в площади chrome.Root;
        /// экран показан до подачи. Замер выполняется в том же STA-потоке.</summary>
        private static void BuildLogin(Action<PreGameChrome> feed, Action<PreGameChrome> measure)
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var chromeRoot = (Grid)chrome.Root;
                var (areaWidth, areaHeight, top) = PlayArea.Layout(RootWidth, RootHeight);
                var window = new Grid { Width = RootWidth, Height = RootHeight };
                var area = new Grid();
                window.Children.Add(area);
                area.Children.Add(chrome.Root);
                area.Width = areaWidth;
                area.Height = areaHeight;
                area.VerticalAlignment = VerticalAlignment.Top; // сдвиг сверху, полосы поровну
                area.Margin = new Thickness(0, top, 0, 0);
                chrome.Show(PreGameScreen.Login);
                feed(chrome);
                window.Measure(new Size(RootWidth, RootHeight));
                window.Arrange(new Rect(0, 0, RootWidth, RootHeight));
                window.UpdateLayout();
                measure(chrome);
                GC.KeepAlive(chromeRoot);
            });
        }

        /// <summary>На входе вдвоём пара ответов головы не задана (T111f4, «Механизм» п. 7):
        /// UpdateLoginDuo пару не ставит, ответ места и голос без места ведут строки шага Duo
        /// (команды Confirm, Cancel и Press целей мест), которые подаёт слой окна.</summary>
        [Fact]
        public void DuoLogin_HeadAnswerPair_NotSet()
        {
            bool hasYes = false, hasNo = false;
            BuildLogin(chrome =>
            {
                chrome.SetLoginDuo(true); // вход вдвоём: UpdateLoginDuo пару не задаёт (T111f4)
            }, chrome =>
            {
                hasYes = chrome.HeadAnswer.Yes != null;
                hasNo = chrome.HeadAnswer.No != null;
            });

            Assert.False(hasYes, "пара ответов головы задана на входе вдвоём: ответ идёт строкой шага Duo");
            Assert.False(hasNo, "пара ответов головы задана на входе вдвоём: ответ идёт строкой шага Duo");
        }

        /// <summary>На шаге Done.Known с узнанным профилем команда Confirm ведёт строкой
        /// таблицы с действием Login.ThisIsMe (S121, T110b; T111f4k2: события LoginAccepted
        /// больше нет): вход выполняет тело действия EnterAsCurrentProfile, проверка через
        /// заглушку узла потока. Условия «Вход» ложны — безусловный вариант ведёт в меню.</summary>
        [Fact]
        public void SoloLogin_DoneKnown_ConfirmRow_PerformsThisIsMe()
        {
            var stub = new LoginFlowNodeStub();
            var actions = new FlowActions();
            MainWindow.RegisterLoginFlowActions(actions, stub);
            var machine = new FlowMachine(PlayerFlow.Table, PreGameSteps.State(PreGameScreen.Login, "Done.Known"));
            var guards = new FlowGuards();
            guards.Register(PreGameGuards.TutorialDue, _ => false);
            guards.Register(PreGameGuards.SceneCheckNoScreen, _ => false);
            guards.Register(PreGameGuards.SceneCheckWanted, _ => false);
            var coordinator = new FlowCoordinator(machine, actions, guards, null, () => machine.State);

            coordinator.Handle(new FlowCommand(CommandKind.Confirm, null, FlowSource.Gesture));

            Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), machine.State);
            Assert.True(stub.EnterAsCurrentProfileCalled, "действие Login.ThisIsMe не выполнило вход");
        }
    }

    /// <summary>Заглушка узла потока Login (T111f4k2): регистрации действий окна поверх
    /// неё проверяют, что действие строки выполнено (вход).</summary>
    internal sealed class LoginFlowNodeStub : ILoginFlowNode
    {
        public bool EnterAsCurrentProfileCalled { get; private set; }

        public void EnterAsCurrentProfile() => EnterAsCurrentProfileCalled = true;

        public void ShowScreen(PreGameScreen screen) { }

        public void RemeasureMeasures() { }

        public void EnterDuo() { }

        public void EnterSolo(PlayerSide side) { }

        public void AcceptDuoSlot(PlayerSide side) { }

        public void OpenDuoSlotProfiles(PlayerSide side) { }

        public void OpenDuoSlotNewProfile(PlayerSide side) { }

        public void EnterDuoMode() { }

        public void DeclineDuoConfirm() { }

        public void SetPlayersCount(int count) { }

        public void OpenNewProfileScreen() { }

        public void OpenProfilesFromLogin() { }

        public void RitualRestart() { }

        public void RitualResult() { }

        public void RitualEnter() { }

        public void RitualRemeasured() { }

        public void AskSolo(PlayerSide side) { }

        public void VoiceYes() { }

        public void VoiceNo() { }

        public void DuoLost() { }
    }
}
