// Тесты сущности UiModeSwitcher (T111f7h): сущность отдаёт операции в заданном порядке —
// переключение в игру и в отладку, сброс списка режимов при «Сцене» в игре, шаг после закрытия
// экранов паузы только если они были открыты, повтор с тем же оформлением ничего не делает,
// включатель источников видит новый режим до первой операции. Хост — записывающая заглушка
// без элементов экрана, окно не создаётся.
using System;
using System.Collections.Generic;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Переключение оформления (T111f7h): порядок операций, запись режимов.</summary>
    public class UiModeSwitcherTests
    {
        /// <summary>Записывающая заглушка поверхности окна: без элементов экрана, только имена
        /// операций с формой оформления и режимы, виденные включателем источников.</summary>
        private sealed class HostStub : IUiModeSwitchHost
        {
            public UiMode Mode = UiMode.Debug;
            public bool SceneMode;
            public bool ScreensWereOpen;
            public List<string> Calls { get; } = new List<string>();
            public List<UiMode> ModesSeenByInput { get; } = new List<UiMode>();

            UiMode IUiModeSwitchHost.UiMode { get => Mode; set => Mode = value; }
            bool IUiModeSwitchHost.ModeScene => SceneMode;
            bool IUiModeSwitchHost.PauseScreensOpen => ScreensWereOpen;
            void IUiModeSwitchHost.ApplyInputMode()
            {
                ModesSeenByInput.Add(Mode);
                Calls.Add("ApplyInputMode");
            }
            void IUiModeSwitchHost.ShowShell(bool isGame) => Calls.Add("ShowShell:" + isGame);
            void IUiModeSwitchHost.ResetModeBox() => Calls.Add("ResetModeBox");
            void IUiModeSwitchHost.ApplyModeLayout(bool isGame) => Calls.Add("ApplyModeLayout:" + isGame);
            void IUiModeSwitchHost.ClosePauseCameraScreens() => Calls.Add("ClosePauseCameraScreens");
            void IUiModeSwitchHost.PauseScreensClosedByWindow() => Calls.Add("PauseScreensClosedByWindow");
            void IUiModeSwitchHost.HideOverlays() => Calls.Add("HideOverlays");
            void IUiModeSwitchHost.SetTrackTitle(bool isGame) => Calls.Add("SetTrackTitle:" + isGame);
            void IUiModeSwitchHost.SetCameraForm(bool isGame) => Calls.Add("SetCameraForm:" + isGame);
            void IUiModeSwitchHost.RelabelRingButtons() => Calls.Add("RelabelRingButtons");
            void IUiModeSwitchHost.RefreshModeForms(bool isGame) => Calls.Add("RefreshModeForms:" + isGame);
        }

        private static void Run(Action<HostStub> body)
        {
            StaRunner.Run(() =>
            {
                var host = new HostStub();
                body(host);
            });
        }

        /// <summary>Повтор с тем же оформлением (S50): ранний выход — ни одной операции.</summary>
        [Fact]
        public void SameMode_DoesNothing()
        {
            Run(host =>
            {
                host.Mode = UiMode.Game;
                var switcher = new UiModeSwitcher(host);

                switcher.SetUiMode(UiMode.Game);

                Assert.Empty(host.Calls);
            });
        }

        /// <summary>Игровое оформление (S50): операции в порядке фичи; сброса списка режимов нет
        /// («Сцены» нет), шага после закрытия экранов нет (экраны закрыты).</summary>
        [Fact]
        public void GameMode_AppliesOperationsInOrder()
        {
            Run(host =>
            {
                var switcher = new UiModeSwitcher(host);

                switcher.SetUiMode(UiMode.Game);

                Assert.Equal(new[]
                {
                    "ApplyInputMode", "ShowShell:True", "ApplyModeLayout:True", "ClosePauseCameraScreens",
                    "SetTrackTitle:True", "SetCameraForm:True", "RelabelRingButtons", "RefreshModeForms:True",
                }, host.Calls);
            });
        }

        /// <summary>«Сцена» (S16): игровое оформление сбрасывает список режимов сразу после
        /// показа корней игры.</summary>
        [Fact]
        public void SceneMode_InGame_ResetsModeBoxAfterShell()
        {
            Run(host =>
            {
                host.SceneMode = true;
                var switcher = new UiModeSwitcher(host);

                switcher.SetUiMode(UiMode.Game);

                Assert.Equal("ResetModeBox", host.Calls[host.Calls.IndexOf("ShowShell:True") + 1]);
            });
        }

        /// <summary>Экраны паузы (T109le, B7c): шаг после закрытия пишется только если экраны
        /// были открыты до переключения.</summary>
        [Fact]
        public void PauseScreensClosedByWindow_OnlyWhenScreensWereOpen()
        {
            Run(host =>
            {
                host.ScreensWereOpen = true;
                var switcher = new UiModeSwitcher(host);
                switcher.SetUiMode(UiMode.Game);

                var index = host.Calls.IndexOf("ClosePauseCameraScreens");
                Assert.Equal("PauseScreensClosedByWindow", host.Calls[index + 1]);
            });

            Run(host =>
            {
                var switcher = new UiModeSwitcher(host);
                switcher.SetUiMode(UiMode.Game);

                Assert.DoesNotContain("PauseScreensClosedByWindow", host.Calls);
            });
        }

        /// <summary>Отладочное оформление (S51): операции в порядке фичи; сброса списка режимов
        /// нет даже при «Сцене».</summary>
        [Fact]
        public void DebugMode_AppliesOperationsInOrder()
        {
            Run(host =>
            {
                host.Mode = UiMode.Game;
                host.SceneMode = true;
                var switcher = new UiModeSwitcher(host);

                switcher.SetUiMode(UiMode.Debug);

                Assert.Equal(new[]
                {
                    "ApplyInputMode", "ShowShell:False", "ApplyModeLayout:False", "ClosePauseCameraScreens",
                    "HideOverlays", "SetTrackTitle:False", "SetCameraForm:False", "RelabelRingButtons",
                    "RefreshModeForms:False",
                }, host.Calls);
            });
        }

        /// <summary>Включатель источников (К3, T111f2b2): новый режим виден уже в первой
        /// операции переключения.</summary>
        [Fact]
        public void InputMode_SeesNewModeBeforeFirstOperation()
        {
            Run(host =>
            {
                var switcher = new UiModeSwitcher(host);

                switcher.SetUiMode(UiMode.Game);

                Assert.Equal(new[] { UiMode.Game }, host.ModesSeenByInput);
            });
        }
    }
}
