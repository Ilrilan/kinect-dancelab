// Тесты сущности UiModeSwitcher (T111f8in2): игровое оформление применяет ступень (ApplyStage)
// и прячет полосы отладки и табло, доигровное возвращает их и прячет корень экранов до игры;
// повтор с тем же оформлением ничего не делает; кольцо ракурсов получает подписи и поля игрового
// экрана, нижняя полоса видна в игре; следящему кадру уходит округлённый масштаб; «Сцена»
// уводит список режимов в «Пробу». Хост — заглушка на настоящих элементах WPF и настоящем
// GameChrome (StaRunner), окно не создаётся.
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Переключение оформления (T111f8in2): видимость, подписи, побочные вызовы.</summary>
    public class UiModeSwitcherTests
    {
        /// <summary>Заглушка поверхности окна: настоящие элементы WPF и настоящий GameChrome.</summary>
        private sealed class HostStub : IUiModeSwitchHost
        {
            public UiMode Mode = UiMode.Debug;
            public InputOptions OptionsValue = new InputOptions();
            public Options OptsValue = new Options();
            public double Zoom = 1.234;
            public bool SceneMode;
            public int ApplyStageCount;
            public int CloseScreensCount;
            public int ScreensClosedCount;
            public List<double> FollowerResets { get; } = new List<double>();
            public List<string> Statuses { get; } = new List<string>();

            public readonly Grid PreGameRootValue = new Grid();
            public readonly DockPanel PlayRootValue = new DockPanel();
            public readonly GameChrome ChromeValue = new GameChrome();
            public readonly Grid ViewsValue = new Grid();
            public readonly StackPanel BarsValue = new StackPanel();
            public readonly Border HudPlateValue = new Border();
            public readonly Grid DuoViewsValue = new Grid();
            public readonly Grid VideoPanelValue = new Grid();
            public readonly Grid GhostPanelValue = new Grid();
            public readonly GhostCanvas GhostValue = new GhostCanvas();
            public readonly List<Button> Ring = new List<Button> { new Button { Tag = "c01" } };
            public readonly ComboBox ModeBoxValue = new ComboBox();

            public HostStub()
            {
                ModeBoxValue.Items.Add("Проба");
                ModeBoxValue.Items.Add("Сцена");
            }

            UiMode IUiModeSwitchHost.UiMode { get => Mode; set => Mode = value; }
            InputOptions IUiModeSwitchHost.InputOptions => OptionsValue;
            Options IUiModeSwitchHost.Opts => OptsValue;
            string? IUiModeSwitchHost.CurrentCamera => "c01";
            double IUiModeSwitchHost.SpeedFactor => 1.0;
            double IUiModeSwitchHost.ZoomValue => Zoom;
            bool IUiModeSwitchHost.ModeScene => SceneMode;
            ComboBox IUiModeSwitchHost.ModeBox => ModeBoxValue;
            StackPanel IUiModeSwitchHost.Bars => BarsValue;
            Border IUiModeSwitchHost.HudPlate => HudPlateValue;
            FrameworkElement IUiModeSwitchHost.PreGameRoot => PreGameRootValue;
            DockPanel IUiModeSwitchHost.PlayRoot => PlayRootValue;
            GameChrome IUiModeSwitchHost.Chrome => ChromeValue;
            Grid IUiModeSwitchHost.Views => ViewsValue;
            Grid IUiModeSwitchHost.DuoViews => DuoViewsValue;
            Grid IUiModeSwitchHost.VideoPanel => VideoPanelValue;
            Grid IUiModeSwitchHost.GhostPanel => GhostPanelValue;
            GhostCanvas IUiModeSwitchHost.Ghost => GhostValue;
            IReadOnlyList<Button> IUiModeSwitchHost.RingButtons => Ring;
            void IUiModeSwitchHost.ApplyStage() => ApplyStageCount++;
            void IUiModeSwitchHost.ClosePauseCameraScreens() => CloseScreensCount++;
            void IUiModeSwitchHost.PauseScreensClosedByWindow() => ScreensClosedCount++;
            void IUiModeSwitchHost.UpdatePlayButton() { }
            void IUiModeSwitchHost.UpdateCardViewCamera() { }
            string IUiModeSwitchHost.GameTrackTitle(string seq, bool gameForm, RecordEntry? entry) => "трек";
            RecordEntry? IUiModeSwitchHost.TitleEntry(string seq) => null;
            string IUiModeSwitchHost.AngleButtonLabel(string cam) => "угол " + cam;
            void IUiModeSwitchHost.FollowerReset(double zoom) => FollowerResets.Add(zoom);
            void IUiModeSwitchHost.SetStatus(string text) => Statuses.Add(text);
        }

        private static void Run(Action<HostStub> body)
        {
            StaRunner.Run(() =>
            {
                var host = new HostStub();
                body(host);
            });
        }

        /// <summary>Игровое оформление (S50): ступень применяется (корень игры показывается
        /// ApplyStage), полосы отладки и табло скрыты, игровой экран показан, режим уходит
        /// во включатель источников.</summary>
        [Fact]
        public void GameMode_AppliesStage_HidesBarsAndHudPlate()
        {
            Run(host =>
            {
                var switcher = new UiModeSwitcher(host);

                switcher.SetUiMode(UiMode.Game);

                Assert.Equal(1, host.ApplyStageCount);
                Assert.Equal(Visibility.Collapsed, ((IUiModeSwitchHost)host).Bars.Visibility);
                Assert.Equal(Visibility.Collapsed, ((IUiModeSwitchHost)host).HudPlate.Visibility);
                Assert.Equal(Visibility.Visible, host.ChromeValue.Top.Visibility);
                Assert.Equal(UiMode.Game, host.OptionsValue.Mode);
                Assert.Equal(UiMode.Game, host.Mode);
            });
        }

        /// <summary>Отладочное оформление (S51): полосы и табло возвращаются, игровой экран
        /// скрыт, корень экранов до игры спрятан, корень игры показан.</summary>
        [Fact]
        public void DebugMode_RestoresBars_HidesPreGameRoot()
        {
            Run(host =>
            {
                var switcher = new UiModeSwitcher(host);
                switcher.SetUiMode(UiMode.Game);

                switcher.SetUiMode(UiMode.Debug);

                Assert.Equal(Visibility.Visible, ((IUiModeSwitchHost)host).Bars.Visibility);
                Assert.Equal(Visibility.Visible, ((IUiModeSwitchHost)host).HudPlate.Visibility);
                Assert.Equal(Visibility.Collapsed, host.ChromeValue.Top.Visibility);
                Assert.Equal(Visibility.Collapsed, host.PreGameRootValue.Visibility);
                Assert.Equal(Visibility.Visible, host.PlayRootValue.Visibility);
            });
        }

        /// <summary>Повтор с тем же оформлением (S50): ранний выход — ступень и строка
        /// состояния второй раз не выполняются.</summary>
        [Fact]
        public void SameMode_DoesNothing()
        {
            Run(host =>
            {
                var switcher = new UiModeSwitcher(host);
                switcher.SetUiMode(UiMode.Game);
                var applied = host.ApplyStageCount;
                var statuses = host.Statuses.Count;

                switcher.SetUiMode(UiMode.Game);

                Assert.Equal(applied, host.ApplyStageCount);
                Assert.Equal(statuses, host.Statuses.Count);
            });
        }

        /// <summary>Игровое оформление (specs/player/trial-labels.md, раздел 3): подписи кольца
        /// ракурсов в игровой форме, поля сетки видов игрового экрана, подписи сцены выключены,
        /// нижняя полоса видна (в игре без меню паузы, T110y1b).</summary>
        [Fact]
        public void GameMode_LabelsMarginsGhost_AndBottomVisible()
        {
            Run(host =>
            {
                var switcher = new UiModeSwitcher(host);

                switcher.SetUiMode(UiMode.Game);

                Assert.Equal("угол c01", host.Ring[0].Content);
                Assert.Equal(new Thickness(16, 8, 16, 8), host.ViewsValue.Margin);
                Assert.False(((IUiModeSwitchHost)host).Ghost.ShowLabels);
                Assert.Equal(Visibility.Visible, host.ChromeValue.Bottom.Visibility);
            });
        }

        /// <summary>Следящий кадр (S51): сброс получает округлённый до десятой масштаб,
        /// как у ползунка.</summary>
        [Fact]
        public void FollowerReset_ReceivesRoundedZoom()
        {
            Run(host =>
            {
                var switcher = new UiModeSwitcher(host);

                switcher.SetUiMode(UiMode.Game);

                var reset = Assert.Single(host.FollowerResets);
                Assert.Equal(1.2, reset);
            });
        }

        /// <summary>«Сцена» (S16): игровое оформление уводит список режимов в «Пробу».</summary>
        [Fact]
        public void SceneMode_InGame_SelectsProbe()
        {
            Run(host =>
            {
                host.SceneMode = true;
                var switcher = new UiModeSwitcher(host);

                switcher.SetUiMode(UiMode.Game);

                Assert.Equal(0, host.ModeBoxValue.SelectedIndex);
            });
        }
    }
}
