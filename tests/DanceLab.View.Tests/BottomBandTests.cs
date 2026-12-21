// T111f8m: безоконные проверки подвида нижней полосы HUD BottomBand
// (specs/player/trial-architecture.md, задача T111f8 «Размеры файлов»): построение
// даёт элементы полосы и сегменты скорости, сеттеры меняют глиф play-кнопки,
// выделение скорости и видимость «Остановить показ», правило видимости полосы
// читает состояние вида (меню паузы, итоги), нажатия кнопок поднимают события.
// Поток STA (StaRunner), окно не создаётся — как в PauseCameraScreensTests.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид нижней полосы (T111f8m): построение, SetPlaying, SetSpeed,
    /// SetPreviewStopVisible, правило UpdateBottomVisibility, события кнопок и скорости.</summary>
    public class BottomBandTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF), окно не создаётся;
        /// состояние вида передают функции связи (меню паузы, итоговая карточка).</summary>
        private static BottomBand Build(Func<bool>? pauseMenuRequested = null, Func<bool>? finalShown = null)
        {
            var band = new BottomBand(new ProgressTrack(), new ZoomControl(),
                pauseMenuRequested ?? (() => false), finalShown ?? (() => false));
            band.Build();
            return band;
        }

        private static void Run(Action<BottomBand> body)
        {
            StaRunner.Run(() => body(Build()));
        }

        /// <summary>(а) Построение даёт элементы полосы: четыре сегмента скорости по
        /// GameChrome.SpeedSteps, кнопка ракурса «◉», «Остановить показ» скрыта, дорожка
        /// времени — в центральной колонке.</summary>
        [Fact]
        public void Build_GivesBandElements_AndSpeedSegments()
        {
            Run((band) =>
            {
                Assert.Equal(GameChrome.SpeedSteps.Length, band.SpeedSegments.Count);
                for (var i = 0; i < band.SpeedSegments.Count; i++)
                {
                    Assert.Equal(GameChrome.SpeedSteps[i].Speed, band.SpeedSegments[i].Speed);
                }

                var camera = Assert.IsType<Button>(band.CameraButtonElement);
                Assert.Equal("Ракурс", camera.ToolTip);
                Assert.Equal(Visibility.Collapsed, band.PreviewStopButtonElement.Visibility);
                var root = (Grid)((StackPanel)((Button)band.PlayButtonElement).Parent!).Parent!;
                Assert.Equal("no-gesture", root.Tag);
                Assert.Equal(1, Grid.GetColumn(root.Children[1])); // дорожка времени в центре
            });
        }

        /// <summary>(б) Сеттеры: SetPlaying меняет глиф и подсказку play-кнопки, SetSpeed
        /// выделяет сегмент (фон акцента), SetPreviewStopVisible показывает кнопку показа.</summary>
        [Fact]
        public void Setters_UpdateGlyph_Selection_AndPreviewStop()
        {
            Run((band) =>
            {
                var playButton = (Button)band.PlayButtonElement;
                var glyph = Assert.IsType<TextBlock>(playButton.Tag);
                Assert.Equal("⏸", glyph.Text);
                band.SetPlaying(playing: false);
                Assert.Equal("▶", glyph.Text);
                Assert.Equal("Продолжить (Space)", playButton.ToolTip);
                band.SetPlaying(playing: true);
                Assert.Equal("⏸", glyph.Text);
                Assert.Equal("Пауза (Space)", playButton.ToolTip);

                band.SetSpeed(1.0);
                Assert.Equal(GameStyle.AccentColor, ((SolidColorBrush)band.SpeedSegments[1].Button.Background).Color);
                Assert.Equal(GameStyle.TrackColor, ((SolidColorBrush)band.SpeedSegments[0].Button.Background).Color);

                Assert.Equal(Visibility.Collapsed, band.PreviewStopButtonElement.Visibility);
                band.SetPreviewStopVisible(on: true);
                Assert.Equal(Visibility.Visible, band.PreviewStopButtonElement.Visibility);
            });
        }

        /// <summary>(в) Правило видимости (T110y1b): полоса видна при показанном оформлении
        /// и закрытом меню паузы без итогов; меню паузы или итоги прячут.</summary>
        [Fact]
        public void UpdateBottomVisibility_FollowsGameUiPauseMenuAndFinal()
        {
            StaRunner.Run(() =>
            {
                var shown = Build();
                shown.UpdateBottomVisibility(true);
                Assert.Equal(Visibility.Visible, RootVisibility(shown));
                var hidden = Build();
                hidden.UpdateBottomVisibility(false);
                Assert.Equal(Visibility.Collapsed, RootVisibility(hidden));
                var menuOpen = Build(pauseMenuRequested: () => true);
                menuOpen.UpdateBottomVisibility(true);
                Assert.Equal(Visibility.Collapsed, RootVisibility(menuOpen));
                var finalShown = Build(finalShown: () => true);
                finalShown.UpdateBottomVisibility(true);
                Assert.Equal(Visibility.Collapsed, RootVisibility(finalShown));
            });
        }

        /// <summary>(г) Нажатия кнопок поднимают события подвида: плей, рестарт, «Старт»,
        /// «Остановить показ», ракурс и сегмент скорости (значение 1,0).</summary>
        [Fact]
        public void Clicks_RaiseBandEvents_AndSpeedSelection()
        {
            Run((band) =>
            {
                var play = 0;
                var restart = 0;
                var attempt = 0;
                var camera = 0;
                var stop = 0;
                var speeds = new List<double>();
                band.PlayClick += (sender, e) => play++;
                band.RestartClick += (sender, e) => restart++;
                band.AttemptClick += (sender, e) => attempt++;
                band.CameraMenuClick += (sender, e) => camera++;
                band.PreviewStopClick += (sender, e) => stop++;
                band.SpeedSelected += (sender, speed) => speeds.Add(speed);

                var playStack = (StackPanel)((Button)band.PlayButtonElement).Parent!;
                Click((Button)playStack.Children[0]); // ⏸/▶
                Click((Button)playStack.Children[1]); // ⟳
                Click((Button)playStack.Children[2]); // «Старт»
                Click((Button)playStack.Children[3]); // «Остановить показ»
                Click((Button)band.CameraButtonElement); // «◉» ракурс
                Click(band.SpeedSegments[1].Button); // сегмент «1×»

                Assert.Equal(1, play);
                Assert.Equal(1, restart);
                Assert.Equal(1, attempt);
                Assert.Equal(1, camera);
                Assert.Equal(1, stop);
                Assert.Equal(new List<double> { 1.0 }, speeds);
            });
        }

        private static void Click(Button button)
        {
            button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        }

        /// <summary>Видимость корня полосы после UpdateBottomVisibility (для факта «в»).</summary>
        private static Visibility RootVisibility(BottomBand band)
        {
            return ((StackPanel)((Button)band.PlayButtonElement).Parent!).Parent is Grid root
                ? root.Visibility
                : throw new InvalidOperationException("полоса не построена");
        }
    }
}
