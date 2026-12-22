// T111f3b3: безоконная проверка тонких методов экранов паузы фичи попытки
// (specs/player/trial-play-states.md, «Действия»): каждый метод зовёт ровно свою операцию
// вида через IAttemptView и ничего больше — проверок состояния внутри нет, шаг уже решён
// таблицей. Фича создаётся и вызывается в одном STA-потоке StaRunner (владение WPF), окно
// не создаётся; сводка фичи — как в AttemptFeatureTests (заглушки IAttemptView/IAttemptHost).

using System;
using System.Windows.Controls;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Тонкие методы экранов паузы: по факту на каждый метод — четыре
    /// открытия-закрытия и листание +1/−1.</summary>
    public class AttemptPauseScreensTests
    {
        /// <summary>Фича с заглушками создаётся и вызывается в одном STA-потоке (владение WPF) —
        /// та же сводка, что в AttemptFeatureTests.Run.</summary>
        private static void Run(Action<AttemptFeature, StubAttemptView> body)
            => Run((feature, view, _) => body(feature, view));

        /// <summary>То же с двойником событий попытки в руках факта: факты B5 проверяют,
        /// что действие шага не пишет.</summary>
        private static void Run(Action<AttemptFeature, StubAttemptView, StubAttemptFlow> body)
        {
            var card = new StubAttemptCard();
            var media = new StubAttemptMedia();
            var history = new StubAttemptHistory();
            var login = new StubAttemptLogin();
            var views = new StubAttemptViews();
            var scene = new StubAttemptScene();
            StaRunner.Run(() =>
            {
                var view = new StubAttemptView();
                var host = new StubAttemptHost();
                host.SetupWpf();
                host.MediaValue.LoadedBehavior = MediaState.Manual; // носителем управляет фича (S102): факт паузы PauseAndOpenPauseCamera
                var flow = new StubAttemptFlow();
                var feature = new AttemptFeature(host, view, null, new RestartState(), host.CarrierStateValue, host.MediaValue, host.Media2Value,
                    host.SpeedMediaValue, host.FollowerValue, host.PlayerPickerValue,
                    host.SoloBodyValue, host.DuoPlayersValue, host.StopPoseTrackersValue, host.StopPoseParamsValue,
                    host.CountdownTimerValue, () => card, () => media, () => history, () => login,
                    () => views, () => scene, flow); // двойник событий попытки (T111f3b4)
                body(feature, view, flow);
            });
        }

        /// <summary>Действие PauseViewsOpen (S146, S148): экран «Ракурсы эталона» — операция вида OpenPauseViews.</summary>
        [Fact]
        public void OpenPauseViewsScreen_ForwardsToOpenPauseViews()
        {
            Run((feature, view) =>
            {
                feature.OpenPauseViewsScreen();
                Assert.Equal(new[] { "OpenPauseViews" }, view.Calls);
            });
        }

        /// <summary>Действия PauseViewsClose и Cancel шага PauseViews (S146): возврат на экран
        /// положений — операция вида ClosePauseViewsToCamera.</summary>
        [Fact]
        public void ClosePauseViewsToCamera_ForwardsToView()
        {
            Run((feature, view) =>
            {
                feature.ClosePauseViewsToCamera();
                Assert.Equal(new[] { "ClosePauseViewsToCamera" }, view.Calls);
            });
        }

        /// <summary>Действие PauseSecondRowOpen (S146): ряд второго ракурса — операция вида
        /// OpenPauseSecondRow.</summary>
        [Fact]
        public void OpenPauseSecondRow_ForwardsToView()
        {
            Run((feature, view) =>
            {
                feature.OpenPauseSecondRow();
                Assert.Equal(new[] { "OpenPauseSecondRow" }, view.Calls);
            });
        }

        /// <summary>Действие PauseMainRow (S146): возврат в основной ряд — операция вида
        /// OpenPauseMainRow.</summary>
        [Fact]
        public void OpenPauseMainRow_ForwardsToView()
        {
            Run((feature, view) =>
            {
                feature.OpenPauseMainRow();
                Assert.Equal(new[] { "OpenPauseMainRow" }, view.Calls);
            });
        }

        /// <summary>Действие PauseCameraPage для PageNext (S146, T110y2): шаг +1 — операция вида.</summary>
        [Fact]
        public void TurnPauseCameraPage_Forward_CallsViewWithPlusOne()
        {
            Run((feature, view) =>
            {
                feature.TurnPauseCameraPage(1);
                Assert.Equal(new[] { "TurnPauseCameraPage +1" }, view.Calls);
            });
        }

        /// <summary>Действие PauseCameraPage для PagePrev (S146, T110y2): шаг −1 — операция вида.</summary>
        [Fact]
        public void TurnPauseCameraPage_Backward_CallsViewWithMinusOne()
        {
            Run((feature, view) =>
            {
                feature.TurnPauseCameraPage(-1);
                Assert.Equal(new[] { "TurnPauseCameraPage -1" }, view.Calls);
            });
        }

        /// <summary>Действие PauseCameraOpen (B5): экран положений на стоящей паузе — операции
        /// вида SetPauseCameraScreens и OpenPauseCamera, шаг не пишется: его пишет автомат.</summary>
        [Fact]
        public void PauseCameraOpen_CallsViewOps_WritesNoStep()
        {
            Run((feature, view, flow) =>
            {
                feature.PauseCameraOpen();
                Assert.Contains(view.Calls, c => c.StartsWith("SetPauseCameraScreens"));
                Assert.Equal("OpenPauseCamera", view.Calls[view.Calls.Count - 1]);
                Assert.Empty(flow.Jumps);
            });
        }

        /// <summary>Действие PauseCameraClose (B5): закрыть экраны ракурсов — операция вида
        /// ClosePauseCameraScreens, шаг не пишется: его пишет автомат.</summary>
        [Fact]
        public void PauseCameraClose_CallsClosePauseCameraScreens_WritesNoStep()
        {
            Run((feature, view, flow) =>
            {
                feature.PauseCameraClose();
                Assert.Equal(new[] { "ClosePauseCameraScreens" }, view.Calls);
                Assert.Empty(flow.Jumps);
            });
        }

        /// <summary>Действие PauseAndOpenPauseCamera на идущем треке (B5): сначала пауза с меню,
        /// потом экран положений (S103, T109le3); шаг не пишется: его пишет автомат.</summary>
        [Fact]
        public void PauseAndOpenPauseCamera_PausesFirst_ThenOpensScreens_WritesNoStep()
        {
            Run((feature, view, flow) =>
            {
                feature.PauseAndOpenPauseCamera();
                Assert.Contains("SetPauseMenu True", view.Calls); // пауза с меню паузы (S103)
                Assert.True(
                    view.Calls.IndexOf("SetPauseMenu True") < view.Calls.IndexOf("OpenPauseCamera"),
                    "пауза с меню раньше экрана положений");
                Assert.Equal("OpenPauseCamera", view.Calls[view.Calls.Count - 1]);
                Assert.Empty(flow.Jumps);
            });
        }
    }
}
