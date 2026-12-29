// T111f7h2: операции переключения оформления окна (MainWindow.ModeView.cs) проверяются
// на настоящих элементах окна без показа окна; окно создаётся как в InputWindowHostTests.
// Дополняет UiModeSwitcherTests, который на записывающей заглушке проверяет только порядок
// операций. Код игры не меняется, окно в тестах не показывается.

using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class MainWindowModeViewTests
    {
        [Fact]
        public void ApplyModeLayout_Game_HidesBarsAndPlate_ShowsChromeAndMargins()
        {
            StaRunner.Run(() =>
            {
                var window = new MainWindow(new Options());
                window.ApplyModeLayout(true);
                Assert.Equal(Visibility.Collapsed, window.debugPanel.Bars.Visibility);
                Assert.Equal(Visibility.Collapsed, window.hudPlate.Visibility);
                Assert.Equal(Visibility.Visible, window.game.Top.Visibility);
                Assert.Equal(Visibility.Visible, window.game.Overlay.Visibility);
                Assert.Equal(Visibility.Visible, window.game.Bottom.Visibility);
                Assert.False(window.ghost.ShowLabels);
                Assert.Equal(new Thickness(16, 8, 16, 8), window.views.Margin);
                Assert.Equal(window.views.Margin, window.duoScreen.DuoViews.Margin);
                Assert.Equal(new Thickness(0, 0, 6, 0), window.videoPanel.Margin);
                Assert.Equal(new Thickness(6, 0, 0, 0), window.ghostPanel.Margin);
            });
        }

        [Fact]
        public void ApplyModeLayout_Debug_RestoresBarsAndPlate_HidesChromeAndMargins()
        {
            StaRunner.Run(() =>
            {
                var window = new MainWindow(new Options());
                window.ApplyModeLayout(true);
                window.ApplyModeLayout(false);
                Assert.Equal(Visibility.Visible, window.debugPanel.Bars.Visibility);
                Assert.Equal(Visibility.Visible, window.hudPlate.Visibility);
                Assert.Equal(Visibility.Collapsed, window.game.Top.Visibility);
                Assert.Equal(Visibility.Collapsed, window.game.Overlay.Visibility);
                Assert.Equal(Visibility.Collapsed, window.game.Bottom.Visibility);
                Assert.True(window.ghost.ShowLabels);
                Assert.Equal(new Thickness(0), window.views.Margin);
                Assert.Equal(window.views.Margin, window.duoScreen.DuoViews.Margin);
                Assert.Equal(new Thickness(10, 0, 5, 10), window.videoPanel.Margin);
                Assert.Equal(new Thickness(5, 0, 10, 10), window.ghostPanel.Margin);
            });
        }

        [Fact]
        public void ShowShell_Debug_HidesPreGameRoot_ShowsPlayRoot()
        {
            StaRunner.Run(() =>
            {
                var window = new MainWindow(new Options());
                window.ShowModeShell(false);
                Assert.Equal(Visibility.Collapsed, window.preGame.Root.Visibility);
                Assert.Equal(Visibility.Visible, window.hudShell.PlayRoot.Visibility);
            });
        }

        [Fact]
        public void ResetModeBox_SelectsFirstItem()
        {
            StaRunner.Run(() =>
            {
                var window = new MainWindow(new Options());
                window.debugPanel.ModeBox.SelectedIndex = 1;
                window.ResetModeBox();
                Assert.Equal(0, window.debugPanel.ModeBox.SelectedIndex);
            });
        }

        [Fact]
        public void RelabelModeRing_WritesAngleButtonLabel()
        {
            StaRunner.Run(() =>
            {
                var window = new MainWindow(new Options());
                window.ringButtons.Clear();
                var button = new Button { Tag = "c01" };
                window.ringButtons.Add(button);
                window.RelabelModeRing();
                Assert.Equal(window.AngleButtonLabel("c01"), (string?)button.Content);
            });
        }

        [Fact]
        public void ApplyInputMode_CopiesUiModeToInputOptions()
        {
            StaRunner.Run(() =>
            {
                var window = new MainWindow(new Options());
                window.settingsState.UiMode = UiMode.Game;
                window.ApplyInputMode();
                Assert.Equal(UiMode.Game, window.inputOptions.Mode);
            });
        }

        [Fact]
        public void ModePauseScreensOpen_FalseWhenScreensClosed()
        {
            StaRunner.Run(() =>
            {
                var window = new MainWindow(new Options());
                Assert.False(window.ModePauseScreensOpen);
                window.game.OpenPauseCamera();
                Assert.True(window.ModePauseScreensOpen);
                window.ClosePauseCameraScreens();
                Assert.False(window.ModePauseScreensOpen);
            });
        }

        [Fact]
        public void SetModeCamera_WritesCameraInBothForms()
        {
            StaRunner.Run(() =>
            {
                var window = new MainWindow(new Options());
                var camera = window.viewsFeature.CurrentCamera ?? "c01";
                var number = int.TryParse(camera.TrimStart('c'), NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed)
                    ? parsed.ToString(CultureInfo.InvariantCulture)
                    : camera; // форма числа игрового оформления, как в TopBand.SetCamera
                window.SetModeCamera(true);
                Assert.Contains("Ракурс " + number, TextsUnder(window.game.Top));
                window.SetModeCamera(false);
                Assert.Contains("Ракурс " + camera, TextsUnder(window.game.Top));
            });
        }

        [Fact]
        public void SetModeTrackTitle_WritesTitleOfCurrentForm()
        {
            StaRunner.Run(() =>
            {
                var window = new MainWindow(new Options());
                window.SetModeTrackTitle(true);
                Assert.Contains(
                    RecordCardFeature.GameTrackTitle(window.opts.Seq, true, window.TitleEntry(window.opts.Seq)),
                    TextsUnder(window.game.Top));
                window.SetModeTrackTitle(false);
                Assert.Contains(
                    RecordCardFeature.GameTrackTitle(window.opts.Seq, false, window.TitleEntry(window.opts.Seq)),
                    TextsUnder(window.game.Top));
            });
        }

        [Fact]
        public void RefreshModeForms_ShowsZoomValueAndWritesStatus()
        {
            StaRunner.Run(() =>
            {
                var window = new MainWindow(new Options());
                window.debugPanel.ZoomSlider.Value = 1.234;
                window.RefreshModeForms(true);
                Assert.Contains("x1.2", TextsUnder(window.game.Bottom));
                // у непоказанного окна у самого Window нет визуальных детей (шаблон не применён),
                // обход всего окна идёт от корня содержимого window.Content
                Assert.Contains("Игровое оформление: F4 или шестерёнка возвращают отладку.", TextsUnder((DependencyObject)window.Content));
                window.RefreshModeForms(false);
                Assert.Contains("Режим игры: " + window.opts.Seq + ".", TextsUnder((DependencyObject)window.Content));
            });
        }

        /// <summary>Тексты TextBlock в поддереве элемента: обход визуального дерева из LayoutFitsScreen.</summary>
        private static List<string> TextsUnder(DependencyObject node) =>
            LayoutFitsScreen.Descendants(node).OfType<TextBlock>().Select(t => t.Text).ToList();
    }
}
