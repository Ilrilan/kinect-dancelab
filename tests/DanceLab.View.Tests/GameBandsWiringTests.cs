// T111f8m: безоконная проверка проводки полос — вид GameChrome повторно поднимает
// события подвидов TopBand и BottomBand (specs/player/architecture.md, задача
// T111f8 «Размеры файлов»), как сегодня для PauseCameraScreens. Кнопки нажимают
// RaiseEvent по корням Top/Bottom — окно не создаётся, поток STA (StaRunner).

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Проводка полос (T111f8m; T111f5d2p): кнопки подвидов TopBand и BottomBand
    /// несут команды через FlowDecl вида — те же цели, что стояли в подписках окна;
    /// отладка «⚙» и сегмент скорости остаются событиями вида. Окно не создаётся,
    /// поток STA (StaRunner).</summary>
    public class GameBandsWiringTests
    {
        /// <summary>(а) Кнопки верхней и нижней полос объявляют команды — читается так же,
        /// как в PointerInput (FlowDecl.GetKind/GetTarget); у Submit-кнопок цели нет;
        /// переведённые кнопки без своего обработчика, клик ничего не зовёт; отладка и
        /// скорость остаются событиями вида.</summary>
        [Fact]
        public void Chrome_BandsDeclareCommands_DebugAndSpeedRemainEvents()
        {
            StaRunner.Run(() =>
            {
                var chrome = new GameChrome();
                var debug = 0;
                chrome.DebugClick += (sender, e) => debug++;

                // нижняя полоса: слева playStack (плей, рестарт, «Старт», «Остановить показ»),
                // справа rightStack (скорость, «Кадр», ракурс)
                var bottom = (Grid)chrome.Bottom;
                var playStack = (StackPanel)bottom.Children[0];
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind((Button)playStack.Children[0]));
                Assert.Equal(Targets.PlayPause, FlowDecl.GetTarget((Button)playStack.Children[0]));
                Assert.Equal(CommandKind.Restart, FlowDecl.GetKind((Button)playStack.Children[1]));
                Assert.Null(FlowDecl.GetTarget((Button)playStack.Children[1])); // Submit без цели
                Assert.Equal(CommandKind.Start, FlowDecl.GetKind((Button)playStack.Children[2]));
                Assert.Null(FlowDecl.GetTarget((Button)playStack.Children[2])); // Submit без цели
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind((Button)playStack.Children[3]));
                Assert.Equal(Targets.StopPreview, FlowDecl.GetTarget((Button)playStack.Children[3]));
                var rightStack = (StackPanel)bottom.Children[2];
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind((Button)rightStack.Children[2]));
                Assert.Equal(Targets.PauseCameraScreen, FlowDecl.GetTarget((Button)rightStack.Children[2]));
                Click((Button)playStack.Children[0]); // переведённые кнопки без своего обработчика

                // сегменты скорости несут команду Press с целью Speed:<ступень> (T111f11c, S5):
                // ступени в порядке GameChrome.SpeedSteps: 0.5, 1.0, 1.5, 2.0
                var segmentStack = (StackPanel)((Border)rightStack.Children[0]).Child!;
                for (var i = 0; i < GameChrome.SpeedSteps.Length; i++)
                {
                    var segment = (Button)segmentStack.Children[i];
                    Assert.Equal((CommandKind.Press, (string?)Targets.Speed(GameChrome.SpeedSteps[i].Speed)),
                        (FlowDecl.GetKind(segment), FlowDecl.GetTarget(segment)));
                }

                // верхняя полоса: справа rightStack (оценка, «К трекам», отладка)
                var topRight = (StackPanel)((Grid)chrome.Top).Children[1];
                var back = (Button)topRight.Children[1]; // «К трекам»
                Assert.Equal(CommandKind.ToTracks, FlowDecl.GetKind(back));
                Assert.Null(FlowDecl.GetTarget(back)); // Submit без цели
                Click(back);
                Click((Button)topRight.Children[2]); // «⚙» отладка

                Assert.Equal(1, debug);
            });
        }

        private static void Click(Button button)
        {
            button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        }
    }
}
