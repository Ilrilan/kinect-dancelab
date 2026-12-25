// T111f8vw4: безоконные проверки подвида отладочной панели (B7b, specs/player/player.md,
// S12-S24, S50): построение элементов, наполнение селекторов, стартовые --zoom/--speed,
// тёмные стили окна и порядок сборки bar/controls/bars. Поток STA (StaRunner), окно
// не создаётся — как в PausePillViewTests.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид отладочной панели (T111f8vw4): построение, селекторы, стартовые
    /// значения, стили и порядок детей панелей.</summary>
    public class DebugPanelViewTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF), окно не создаётся;
        /// status, sensorButton и angleRing — элементы-параметры, как из окна.</summary>
        private static void Build(Action<DebugPanelView, TextBlock, Button, Canvas, ResourceDictionary> body,
            double? startZoom = null, double? startSpeed = null)
        {
            StaRunner.Run(() =>
            {
                var status = new TextBlock();
                var sensorButton = new Button();
                var angleRing = new Canvas();
                var resources = new ResourceDictionary();
                var text = new SolidColorBrush(Color.FromRgb(0xe6, 0xe6, 0xea));
                var panel = new SolidColorBrush(Color.FromRgb(0x1b, 0x1c, 0x22));
                var view = new DebugPanelView(text, panel, resources,
                    new Style(typeof(Button)), new Style(typeof(ComboBox)), new Style(typeof(ComboBoxItem)),
                    0, startZoom, startSpeed, status, sensorButton, angleRing);
                body(view, status, sensorButton, angleRing, resources);
            });
        }

        /// <summary>(а) Селекторы наполнены и стоят на стартовых значениях:
        /// трекер по индексу из аргументов окна, режим «Проба», отсчёт 5 (S14).</summary>
        [Fact]
        public void Build_FillsSelectorsWithStartIndices()
        {
            Build((view, _, _, _, _) =>
            {
                Assert.Equal(3, view.TrackerBox.Items.Count);
                Assert.Equal(0, view.TrackerBox.SelectedIndex);
                Assert.Equal(2, view.ModeBox.Items.Count);
                Assert.Equal(0, view.ModeBox.SelectedIndex);
                Assert.Equal(3, view.CountdownBox.Items.Count);
                Assert.Equal(2, view.CountdownBox.SelectedIndex);
            });
        }

        /// <summary>(б) Начальные значения и видимости: слайдеры на 1.0, подписи «x1.0»,
        /// подпись звука пуста, затмение отсчёта скрыто, HUD построен.</summary>
        [Fact]
        public void Build_GivesDefaultValuesAndVisibilities()
        {
            Build((view, _, _, _, _) =>
            {
                Assert.Equal(1.0, view.SpeedSlider.Value);
                Assert.Equal(1.0, view.ZoomSlider.Value);
                Assert.Equal("x1.0", view.SpeedValue.Text);
                Assert.Equal("x1.0 × авто", view.ZoomValue.Text);
                Assert.Equal(string.Empty, view.SoundValue.Text);
                Assert.Equal(Visibility.Collapsed, view.CountdownText.Visibility);
                Assert.False(view.Hud.IsHitTestVisible);
            });
        }

        /// <summary>(в) Стартовые значения аргументов окна применены к слайдерам (--zoom, --speed).</summary>
        [Fact]
        public void Build_AppliesStartValuesFromOptions()
        {
            Build((view, _, _, _, _) =>
            {
                Assert.Equal(2.0, view.ZoomSlider.Value);
                Assert.Equal(1.5, view.SpeedSlider.Value);
            }, startZoom: 2.0, startSpeed: 1.5);
        }

        /// <summary>(г) Тёмные стили кнопки, ComboBox и ComboBoxItem добавлены в словарь
        /// ресурсов окна как умолчания (S23, E32).</summary>
        [Fact]
        public void Build_AppliesDarkWindowStyles()
        {
            Build((_, _, _, _, resources) =>
            {
                Assert.True(resources.Contains(typeof(Button)));
                Assert.True(resources.Contains(typeof(ComboBox)));
                Assert.True(resources.Contains(typeof(ComboBoxItem)));
            });
        }

        /// <summary>(д) Сборка bars: строка режима (bar) затем панель управления (controls);
        /// в bar status пришит первым (Dock.Right), sensorButton между трекером и записью.</summary>
        [Fact]
        public void Build_AssemblesBarsWithBarThenControls()
        {
            Build((view, status, sensorButton, _, _) =>
            {
                Assert.Equal(2, view.Bars.Children.Count);
                Assert.Same(view.Controls, view.Bars.Children[1]);
                var bar = Assert.IsType<DockPanel>(view.Bars.Children[0]);
                Assert.Same(status, bar.Children[0]);
                Assert.Equal("Режим:", ((TextBlock)bar.Children[1]).Text);
                Assert.Same(view.ModeBox, bar.Children[2]);
                Assert.Same(view.UiButton, bar.Children[3]);
                Assert.Same(view.TrackerBox, bar.Children[4]);
                Assert.Same(sensorButton, bar.Children[5]);
                Assert.Same(view.RecordButton, bar.Children[6]);
            });
        }

        /// <summary>(е) Порядок детей панели управления: плеер, рестарт, попытка, отсчёт,
        /// кольцо ракурсов, скорость, звук, кадр (S12-S21).</summary>
        [Fact]
        public void Build_AssemblesControlsRowInOrder()
        {
            Build((view, _, _, angleRing, _) =>
            {
                Assert.Equal(13, view.Controls.Children.Count);
                Assert.Same(view.PlayButton, view.Controls.Children[0]);
                Assert.Same(view.RestartButton, view.Controls.Children[1]);
                Assert.Same(view.AttemptButton, view.Controls.Children[2]);
                Assert.Equal("Отсчёт:", ((TextBlock)view.Controls.Children[3]).Text);
                Assert.Same(view.CountdownBox, view.Controls.Children[4]);
                Assert.Same(angleRing, view.Controls.Children[5]);
                Assert.Equal("Скорость", ((TextBlock)view.Controls.Children[6]).Text);
                Assert.Same(view.SpeedSlider, view.Controls.Children[7]);
                Assert.Same(view.SpeedValue, view.Controls.Children[8]);
                Assert.Same(view.SoundValue, view.Controls.Children[9]);
                Assert.Equal("Кадр", ((TextBlock)view.Controls.Children[10]).Text);
                Assert.Same(view.ZoomSlider, view.Controls.Children[11]);
                Assert.Same(view.ZoomValue, view.Controls.Children[12]);
            });
        }
    }
}
