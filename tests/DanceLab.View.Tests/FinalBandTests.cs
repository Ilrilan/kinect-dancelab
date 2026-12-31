// T111f8sl16: безоконные проверки подвида полосы итогов FinalBand
// (specs/player/architecture.md, задача T111f8 «Размеры файлов»): построение
// даёт скрытую панель с двумя кнопками-целями «Старт» и «К трекам» и строкой подсказки;
// Layout ставит высоту панели, строки и шрифт подсказки от игровой площади, нулевой
// размер ничего не меняет. Поток STA (StaRunner), окно не создаётся.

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
    /// <summary>Подвид полосы итогов (T111f8sl16): построение, кнопки-цели, Layout.</summary>
    public class FinalBandTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF), окно не создаётся.</summary>
        private static void Run(Action<FinalBand> body)
        {
            StaRunner.Run(() =>
            {
                var band = new FinalBand();
                band.Build();
                body(band);
            });
        }

        /// <summary>(а) Построение даёт скрытую панель (S151) с двумя кнопками в порядке
        /// «Старт», «К трекам»; кнопки — цели жеста с ореолом (T110y4).</summary>
        [Fact]
        public void Build_GivesCollapsedRoot_WithTwoBandTargets()
        {
            Run((band) =>
            {
                Assert.Equal(Visibility.Collapsed, band.Root.Visibility);
                Assert.Equal(2, band.Buttons.Count);
                Assert.Equal("Старт", ((TextBlock)band.Buttons[0].Content).Text);
                Assert.Equal("К трекам", ((TextBlock)band.Buttons[1].Content).Text);
                Assert.Equal("band-target", band.Buttons[0].Tag);
            });
        }

        /// <summary>(б) Кнопки объявляют команды сами (T111f5d2p): «Старт» — Retry,
        /// «К трекам» — ToTracks, целей Press ни у одной нет.</summary>
        [Fact]
        public void Buttons_DeclareKinds_WithoutTarget()
        {
            Run((band) =>
            {
                Assert.Equal(CommandKind.Retry, FlowDecl.GetKind(band.Buttons[0]));
                Assert.Equal(CommandKind.ToTracks, FlowDecl.GetKind(band.Buttons[1]));
                Assert.Null(FlowDecl.GetTarget(band.Buttons[0]));
            });
        }

        /// <summary>(в) Строка подсказки — текст словаря жестов (S151), цели не даёт.</summary>
        [Fact]
        public void Hint_ShowsGestureHintFinal_AndSkipsGestures()
        {
            Run((band) =>
            {
                Assert.Equal(GestureHints.GestureHintFinal, band.HintText.Text);
                Assert.Equal("no-gesture", band.HintText.Tag);
            });
        }

        /// <summary>(в2) Строка подсказки всегда на подложке цвета панели с непрозрачностью
        /// 0,9 (S151, T110y3f; T112z-e5, ux-game-duo замечание 2): родитель строки — плашка
        /// #16181F с альфой 0xE6, при любом фоне — видео, призрак без видео, второй ракурс;
        /// итоги вдвоём показываются той же полосой (ShowFinalDuo, T107d).</summary>
        [Fact]
        public void Hint_StandsOnPanelPlateWithOpacity09()
        {
            Run((band) =>
            {
                var plate = Assert.IsType<Border>(band.HintText.Parent);
                Assert.Same(band.Root, plate.Parent); // родитель плашки — сама полоса, не любой родитель (ревью T112z-e5-c)
                var background = Assert.IsType<SolidColorBrush>(plate.Background);
                Assert.Equal(0x16, background.Color.R);
                Assert.Equal(0x18, background.Color.G);
                Assert.Equal(0x1F, background.Color.B);
                Assert.Equal(0xE6, background.Color.A); // непрозрачность около 0,9 (S151)
            });
        }

        /// <summary>(г) Нулевой размер окно ещё не передавало — раскладки нет.</summary>
        [Fact]
        public void Layout_WithZeroSize_DoesNothing()
        {
            Run((band) =>
            {
                band.Layout(0, 780);
                band.Layout(1000, 0);
                Assert.True(double.IsNaN(band.Root.Height));
            });
        }

        /// <summary>(д) Layout от игровой площади (S151): высота панели — подсказка 0,033 H,
        /// зазор из одного места (S148, ревью T112z-e5-c — строка подсказки целиком выше
        /// ореолов полосы, как на паузе), полоса, нижнее поле; шрифт подсказки 0,023 H;
        /// кнопки по слотам StripMath, высота BandHeightFrac · H.</summary>
        [Fact]
        public void Layout_SizesRootRows_HintAndButtons()
        {
            Run((band) =>
            {
                band.Layout(1000, 780);

                Assert.Equal(241.80, band.Root.Height, 2); // (0,033 + 0,051 + 0,164 + 0,062) · 780
                Assert.Equal(25.74, band.Root.RowDefinitions[0].Height.Value, 2); // подсказка 0,033 · 780
                Assert.Equal(39.78, band.Root.RowDefinitions[1].Height.Value, 2); // зазор StripMath.BandGapFrac
                Assert.Equal(127.92, band.Root.RowDefinitions[2].Height.Value, 2); // полоса 0,164 · 780
                Assert.Equal(48.36, band.Root.RowDefinitions[3].Height.Value, 2); // нижнее поле 0,062 · 780
                Assert.Equal(17.94, band.HintText.FontSize, 2); // 0,023 · 780

                var slots = StripMath.Slots(2, 1000, 780, false);
                for (var i = 0; i < 2; i++)
                {
                    Assert.Equal(slots[i].Width, band.Buttons[i].Width, 5);
                    Assert.Equal(127.92, band.Buttons[i].Height, 2); // BandHeightFrac · 780
                }
            });
        }
    }
}
