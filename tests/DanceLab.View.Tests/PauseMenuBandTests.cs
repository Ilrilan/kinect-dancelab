// T111f8sl16: безоконные проверки подвида меню паузы PauseMenuBand
// (specs/player/architecture.md, задача T111f8 «Размеры файлов»): построение
// даёт скрытый планшет с четырьмя кнопками «Продолжить», «Сначала», «Ракурс»,
// «К трекам» и их командами; Layout ставит высоту панели, шрифты и слоты кнопок
// от игровой площади, нулевой размер ничего не меняет. Поток STA (StaRunner),
// окно не создаётся — как в ProgressTrackTests.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид меню паузы (T111f8sl16): построение, кнопки-цели, подсказка, Layout.</summary>
    public class PauseMenuBandTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF), окно не создаётся.</summary>
        private static void Run(Action<PauseMenuBand> body)
        {
            StaRunner.Run(() =>
            {
                var menu = new PauseMenuBand();
                menu.Build();
                body(menu);
            });
        }

        /// <summary>(а) Построение даёт скрытый планшет (S103) с четырьмя кнопками в порядке
        /// «Продолжить», «Сначала», «Ракурс», «К трекам».</summary>
        [Fact]
        public void Build_GivesCollapsedRoot_WithFourButtons()
        {
            Run((menu) =>
            {
                Assert.Equal(Visibility.Collapsed, menu.Root.Visibility);
                Assert.Equal(4, menu.Buttons.Count);
                Assert.Equal("Продолжить", ((TextBlock)menu.Buttons[0].Content).Text);
                Assert.Equal("Сначала", ((TextBlock)menu.Buttons[1].Content).Text);
                Assert.Equal("Ракурс", ((TextBlock)menu.Buttons[2].Content).Text);
                Assert.Equal("К трекам", ((TextBlock)menu.Buttons[3].Content).Text);
            });
        }

        /// <summary>(б) Команды кнопок (T111f5d2p): Resume, Restart, Press с целью экрана
        /// положений, ToTracks; у Press цель — Targets.PauseCameraScreen.</summary>
        [Fact]
        public void Buttons_DeclareKinds_AndPressTarget()
        {
            Run((menu) =>
            {
                Assert.Equal(CommandKind.Resume, FlowDecl.GetKind(menu.Buttons[0]));
                Assert.Equal(CommandKind.Restart, FlowDecl.GetKind(menu.Buttons[1]));
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind(menu.Buttons[2]));
                Assert.Equal(Targets.PauseCameraScreen, FlowDecl.GetTarget(menu.Buttons[2]));
                Assert.Equal(CommandKind.ToTracks, FlowDecl.GetKind(menu.Buttons[3]));
                Assert.Null(FlowDecl.GetTarget(menu.Buttons[0]));
            });
        }

        /// <summary>(в) Строка подсказки: текст ставит окно при открытии меню, целей
        /// строка не даёт (S148, редакция 3, T110y1).</summary>
        [Fact]
        public void Hint_TakesWindowText_AndSkipsGestures()
        {
            Run((menu) =>
            {
                Assert.Equal("no-gesture", menu.Hint.Tag);
                menu.Hint.Text = "Кивни, чтобы продолжить";
                Assert.Equal("Кивни, чтобы продолжить", menu.Hint.Text);
            });
        }

        /// <summary>(е) Строка подсказки всегда на подложке цвета панели с непрозрачностью
        /// 0,9 (S148, T110y3f; T112z-e5, ux-game-duo замечание 2): родитель строки — плашка
        /// #16181F с альфой 0xE6, при любом фоне — видео, призрак без видео, второй ракурс.</summary>
        [Fact]
        public void Hint_StandsOnPanelPlateWithOpacity09()
        {
            Run((menu) =>
            {
                var plate = Assert.IsType<Border>(menu.Hint.Parent);
                var background = Assert.IsType<SolidColorBrush>(plate.Background);
                Assert.Equal(0x16, background.Color.R);
                Assert.Equal(0x18, background.Color.G);
                Assert.Equal(0x1F, background.Color.B);
                Assert.Equal(0xE6, background.Color.A); // непрозрачность около 0,9 (S148)
            });
        }

        /// <summary>(г) Нулевой размер окно ещё не передавало — раскладки нет.</summary>
        [Fact]
        public void Layout_WithZeroSize_DoesNothing()
        {
            Run((menu) =>
            {
                menu.Layout(0, 780);
                menu.Layout(1000, 0);
                Assert.True(double.IsNaN(menu.Root.Height));
            });
        }

        /// <summary>(д) Layout от игровой площади (S148): высота панели 0,267 H, шрифт
        /// подсказки 0,023 H; кнопки по слотам StripMath.Slots(4), высота BandHeightFrac · H,
        /// шрифт кнопки 0,028 H, слева от своего слота.</summary>
        [Fact]
        public void Layout_SizesRootHint_AndButtonsBySlots()
        {
            Run((menu) =>
            {
                menu.Layout(1000, 780);

                Assert.Equal(0.267 * 780, menu.Root.Height, 5);
                Assert.Equal(0.023 * 780, menu.Hint.FontSize, 5);

                var slots = StripMath.Slots(4, 1000, 780, false);
                for (var i = 0; i < 4; i++)
                {
                    Assert.Equal(slots[i].Width, menu.Buttons[i].Width, 5);
                    Assert.Equal(StripMath.BandHeightFrac * 780.0, menu.Buttons[i].Height, 5);
                    Assert.Equal(HorizontalAlignment.Left, menu.Buttons[i].HorizontalAlignment);
                    Assert.Equal(slots[i].X, menu.Buttons[i].Margin.Left, 5);
                    Assert.Equal(0.028 * 780, ((TextBlock)menu.Buttons[i].Content).FontSize, 5);
                }
            });
        }
    }
}
