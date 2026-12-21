// T111f8m: безоконная проверка проводки полос — вид GameChrome повторно поднимает
// события подвидов TopBand и BottomBand (specs/player/trial-architecture.md, задача
// T111f8 «Размеры файлов»), как сегодня для PauseCameraScreens. Кнопки нажимают
// RaiseEvent по корням Top/Bottom — окно не создаётся, поток STA (StaRunner).

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Проводка полос (T111f8m): события подвидов доходят до подписчиков вида
    /// с теми же именами и значением скорости.</summary>
    public class GameBandsWiringTests
    {
        /// <summary>(а) Нажатия кнопок верхней и нижней полос поднимают события вида:
        /// плей, рестарт, «Старт», «Остановить показ», ракурс, «1×», «К трекам», отладка.</summary>
        [Fact]
        public void Chrome_ReraisesBandEvents()
        {
            StaRunner.Run(() =>
            {
                var chrome = new GameChrome();
                var play = 0;
                var restart = 0;
                var attempt = 0;
                var camera = 0;
                var debug = 0;
                var back = 0;
                var stop = 0;
                var speeds = new List<double>();
                chrome.PlayClick += (sender, e) => play++;
                chrome.RestartClick += (sender, e) => restart++;
                chrome.AttemptClick += (sender, e) => attempt++;
                chrome.CameraMenuClick += (sender, e) => camera++;
                chrome.DebugClick += (sender, e) => debug++;
                chrome.BackClick += (sender, e) => back++;
                chrome.PreviewStopClick += (sender, e) => stop++;
                chrome.SpeedSelected += (sender, speed) => speeds.Add(speed);

                // нижняя полоса: слева playStack (плей, рестарт, «Старт», «Остановить показ»),
                // справа rightStack (скорость, «Кадр», ракурс)
                var bottom = (Grid)chrome.Bottom;
                var playStack = (StackPanel)bottom.Children[0];
                Click((Button)playStack.Children[0]);
                Click((Button)playStack.Children[1]);
                Click((Button)playStack.Children[2]);
                Click((Button)playStack.Children[3]);
                var rightStack = (StackPanel)bottom.Children[2];
                Click((Button)rightStack.Children[2]);
                var segmentStack = (StackPanel)((Border)rightStack.Children[0]).Child!;
                Click((Button)segmentStack.Children[1]); // сегмент «1×»

                // верхняя полоса: справа rightStack (оценка, «К трекам», отладка)
                var topRight = (StackPanel)((Grid)chrome.Top).Children[1];
                Click((Button)topRight.Children[1]); // «К трекам»
                Click((Button)topRight.Children[2]); // «⚙» отладка

                Assert.Equal(1, play);
                Assert.Equal(1, restart);
                Assert.Equal(1, attempt);
                Assert.Equal(1, camera);
                Assert.Equal(1, debug);
                Assert.Equal(1, back);
                Assert.Equal(1, stop);
                Assert.Equal(new List<double> { 1.0 }, speeds);
            });
        }

        private static void Click(Button button)
        {
            button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        }
    }
}
