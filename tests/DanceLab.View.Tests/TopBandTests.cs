// T111f8m: безоконные проверки подвида верхней полосы HUD TopBand
// (specs/player/trial-architecture.md, задача T111f8 «Размеры файлов»): построение
// даёт элементы полосы, сеттеры пишут название, ракурс, оценку и видимость плашки
// «Совпадение», нажатия «К трекам» и отладки поднимают события подвида.
// Поток STA (StaRunner), окно не создаётся — как в PauseCameraScreensTests.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид верхней полосы (T111f8m): построение, сеттеры SetTrack, SetCamera,
    /// SetScore, режимы «вдвоём» и «Показ» на плашке оценки, события DebugClick и BackClick.</summary>
    public class TopBandTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF), окно не создаётся.</summary>
        private static void Run(Action<TopBand> body)
        {
            StaRunner.Run(() =>
            {
                var band = new TopBand();
                var root = band.Build();
                Assert.IsType<Grid>(root);
                Assert.Equal("no-gesture", ((Grid)root).Tag); // полосы HUD вне жестов (S148)
                body(band);
            });
        }

        /// <summary>(а) Построение даёт элементы полосы: надписи трека и ракурса, плашка
        /// оценки; SetTrack и SetCamera пишут тексты (в игре «Ракурс 5», в отладке «Ракурс c05»).</summary>
        [Fact]
        public void Build_GivesElements_SetTrackAndCamera_WriteTexts()
        {
            Run((band) =>
            {
                Assert.Equal("—", ((TextBlock)band.TrackTextElement).Text);
                Assert.Equal("Ракурс —", ((TextBlock)band.CameraTextElement).Text);
                band.SetTrack("LO · базовый · mLO5");
                Assert.Equal("LO · базовый · mLO5", ((TextBlock)band.TrackTextElement).Text);
                band.SetCamera("5", gameForm: true);
                Assert.Equal("Ракурс 5", ((TextBlock)band.CameraTextElement).Text);
                band.SetCamera("c05", gameForm: false);
                Assert.Equal("Ракурс c05", ((TextBlock)band.CameraTextElement).Text);
            });
        }

        /// <summary>(б) SetScore пишет значение и пояснение или прочерк без сенсора.</summary>
        [Fact]
        public void SetScore_WritesValueAndDetail_OrDash()
        {
            Run((band) =>
            {
                band.SetScore(hasScore: true, running01: 0.523, total01: 0.44, errors: 2);
                Assert.Equal("52%", ((TextBlock)band.ScoreValueElement).Text);
                Assert.Equal("итог 44% · ошибки 2", ((TextBlock)band.ScoreDetailElement).Text);
                band.SetScore(hasScore: false, running01: 0, total01: 0, errors: 0);
                Assert.Equal("—", ((TextBlock)band.ScoreValueElement).Text);
                Assert.Equal("нужен сенсор", ((TextBlock)band.ScoreDetailElement).Text);
            });
        }

        /// <summary>(в) Плашка «Совпадение» скрыта вдвоём (SetDuoScreen) и в режиме показа
        /// (SetPreview), видна в одиночной игре без показа (S6, S106).</summary>
        [Fact]
        public void DuoScreen_And_Preview_HideScorePlate()
        {
            Run((band) =>
            {
                Assert.Equal(Visibility.Visible, band.ScorePlateElement.Visibility);
                band.SetDuoScreen(duoOn: true);
                Assert.Equal(Visibility.Collapsed, band.ScorePlateElement.Visibility);
                band.SetDuoScreen(duoOn: false);
                band.SetPreview(on: true);
                Assert.Equal(Visibility.Collapsed, band.ScorePlateElement.Visibility);
                band.SetPreview(on: false);
                Assert.Equal(Visibility.Visible, band.ScorePlateElement.Visibility);
            });
        }

        /// <summary>(г) «К трекам» объявляет команду без цели (T111f5d2p) — читается так же,
        /// как в PointerInput (FlowDecl.GetKind); отладка «⚙» остаётся событием DebugClick.</summary>
        [Fact]
        public void BackDeclaresCommand_AndDebugRaisesEvent()
        {
            Run((band) =>
            {
                var debug = 0;
                band.DebugClick += (sender, e) => debug++;

                var rightStack = (StackPanel)band.ScorePlateElement.Parent!; // плашка оценки — первый ребёнок правого ряда
                var back = (Button)rightStack.Children[1]; // «К трекам»
                Assert.Equal(CommandKind.ToTracks, FlowDecl.GetKind(back)); // без цели (GetTarget null)
                Assert.Null(FlowDecl.GetTarget(back));
                Click(back); // своего обработчика нет: клик ничего не зовёт
                Click((Button)rightStack.Children[2]); // «⚙» отладка
                Assert.Equal(1, debug);
            });
        }

        private static void Click(Button button)
        {
            button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        }
    }
}
