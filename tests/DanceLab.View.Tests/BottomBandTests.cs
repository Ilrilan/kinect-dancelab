// T111f8m: безоконные проверки подвида нижней полосы HUD BottomBand
// (specs/player/architecture.md, задача T111f8 «Размеры файлов»): построение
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
using DanceLab.Core.Flow;
using DanceLab.Player;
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

        /// <summary>(г) Кнопки полосы объявляют команды (T111f5d2p), читается так же, как в
        /// PointerInput (FlowDecl.GetKind/GetTarget): плей — Press PlayPause, рестарт — Restart
        /// без цели, «Старт» — Start без цели, «Остановить показ» — Press StopPreview, ракурс
        /// «◉» — Press PauseCameraScreen; своего обработчика у переведённых кнопок нет, клик
        /// ничего не зовёт. Сегмент скорости остаётся событием (значение 1,0).</summary>
        [Fact]
        public void Buttons_DeclareCommands_AndSpeedRaisesEvent()
        {
            Run((band) =>
            {
                var playStack = (StackPanel)((Button)band.PlayButtonElement).Parent!;
                var play = (Button)playStack.Children[0];
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind(play));
                Assert.Equal(Targets.PlayPause, FlowDecl.GetTarget(play));
                var restart = (Button)playStack.Children[1];
                Assert.Equal(CommandKind.Restart, FlowDecl.GetKind(restart));
                Assert.Null(FlowDecl.GetTarget(restart)); // Submit без цели
                var attempt = (Button)playStack.Children[2];
                Assert.Equal(CommandKind.Start, FlowDecl.GetKind(attempt));
                Assert.Null(FlowDecl.GetTarget(attempt)); // Submit без цели
                var stop = (Button)playStack.Children[3];
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind(stop));
                Assert.Equal(Targets.StopPreview, FlowDecl.GetTarget(stop));
                var camera = (Button)band.CameraButtonElement;
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind(camera));
                Assert.Equal(Targets.PauseCameraScreen, FlowDecl.GetTarget(camera));

                Click(play); // переведённые кнопки без своего обработчика: клик ничего не зовёт
                Click(restart);
                Click(attempt);
                Click(stop);
                Click(camera);

                // сегменты скорости несут команду Press с целью Speed:<ступень> (T111f11c, S5)
                Assert.Equal(4, band.SpeedSegments.Count);
                for (var i = 0; i < band.SpeedSegments.Count; i++)
                {
                    Assert.Equal((CommandKind.Press, (string?)Targets.Speed(band.SpeedSegments[i].Speed)),
                        (FlowDecl.GetKind(band.SpeedSegments[i].Button), FlowDecl.GetTarget(band.SpeedSegments[i].Button)));
                }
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
