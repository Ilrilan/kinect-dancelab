// T111f8sl16: безоконные проверки подвида меню паузы PauseMenuBand
// (specs/player/architecture.md, задача T111f8 «Размеры файлов»): построение
// даёт скрытый планшет с четырьмя кнопками «Продолжить», «Сначала», «Ракурс»,
// «К трекам» и их командами; Layout ставит высоту панели, шрифты и слоты кнопок
// от игровой площади, нулевой размер ничего не меняет. Поток STA (StaRunner),
// окно не создаётся — как в ProgressTrackTests.

using System;
using System.Collections.Generic;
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
        /// #16181F с альфой 0xE6, при любом фоне — видео, призрак без видео, второй ракурс;
        /// плашка стоит в дереве полосы (ревью T112z-e5).</summary>
        [Fact]
        public void Hint_StandsOnPanelPlateWithOpacity09()
        {
            Run((menu) =>
            {
                var plate = Assert.IsType<Border>(menu.Hint.Parent);
                Assert.NotNull(plate.Parent); // плашка стоит в дереве полосы (ревью T112z-e5)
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

        /// <summary>(д) Layout от игровой площади (S148): высота панели — строка подсказки,
        /// зазор от полного размера зон (T112z-e5-b), полоса и нижнее поле; шрифт подсказки
        /// 0,023 H; кнопки по слотам StripMath.Slots(4), высота BandHeightFrac · H, шрифт
        /// кнопки 0,028 H, слева от своего слота.</summary>
        [Fact]
        public void Layout_SizesRootHint_AndButtonsBySlots()
        {
            Run((menu) =>
            {
                menu.Layout(1000, 780);

                var gap = (GestureTargetsMath.MinZoneFrac - StripMath.BandHeightFrac) / 2.0 + 0.008;
                Assert.Equal((0.033 + gap + StripMath.BandHeightFrac + 0.062) * 780, menu.Root.Height, 5);
                Assert.Equal(0.023 * 780, menu.Hint.FontSize, 5);

                // Б3 (T112z-e5-b, снимок gesture-pause): строка подсказки целиком выше ореолов
                // полосы — низ строки стоит выше верха ореола кнопки (ореол выше кнопки на
                // (0,25 − 0,164)/2 H, S96/S100). Расстояния считаются от нижнего края окна.
                var hintBottom = 780 * (0.062 + StripMath.BandHeightFrac + gap);
                var haloTop = 780 * (0.062 + StripMath.BandHeightFrac
                    + (GestureTargetsMath.MinZoneFrac - StripMath.BandHeightFrac) / 2.0);
                Assert.True(hintBottom >= haloTop - 0.5, "строка подсказки пересекает ореолы полосы");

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

    /// <summary>Факты снимка gesture-pause без окна (T112z-e5-b): зоны строит HaloLayout
    /// (S95, S96, S100), выбор по курсору — GestureTargetsMath.Pick; границы целей как на
    /// снимке 1265×713: «Нет» шапки 16..112 × 22..66, кнопки полосы по слотам StripMath.</summary>
    public class GesturePauseZoneFacts
    {
        /// <summary>Цели паузы: «Нет» шапки (S155, без Tag) и четыре кнопки полосы
        /// (Tag «band-target») по слотам полосы.</summary>
        private static IReadOnlyList<GestureTarget> Targets(double width, double height)
        {
            var slots = StripMath.Slots(4, width, height, false);
            var top = StripMath.BandTopFrac * height;
            var bandHeight = StripMath.BandHeightFrac * height;
            var targets = new List<GestureTarget>
            {
                new GestureTarget(new Button(), new Rect(16, 22, 96, 44)), // «Нет» шапки (S155)
            };
            for (var i = 0; i < 4; i++)
            {
                targets.Add(new GestureTarget(new Button { Tag = "band-target" },
                    new Rect(slots[i].X, top, slots[i].Width, bandHeight)));
            }

            return targets;
        }

        /// <summary>Б1: курсор на центре «К трекам» выбирает её (индекс 4), не «Нет» (индекс 0) —
        /// зоны те же, по которым контроллер ведёт выбор (S95).</summary>
        [Fact]
        public void Pick_TracksCenter_SelectsTracks_NotNoButton()
        {
            StaRunner.Run(() =>
            {
                var targets = Targets(1265, 713);
                var zones = HaloLayout.Build(targets, 1265, 713);
                var tracks = StripMath.Slots(4, 1265, 713, false)[3];
                var pick = GestureTargetsMath.Pick(zones,
                    tracks.X + tracks.Width / 2.0, StripMath.BandTopFrac * 713 + StripMath.BandHeightFrac * 713 / 2.0);
                Assert.Equal(4, pick);
                Assert.NotEqual(0, pick);
            });
        }

        /// <summary>Б4: зоны полосы по горизонтали равны кнопкам с допуском 1 пиксель (S100) —
        /// раздвижка зазором 0,10 H зоны полосы не двигает.</summary>
        [Fact]
        public void StripZones_HorizontallyEqualButtons()
        {
            StaRunner.Run(() =>
            {
                var targets = Targets(1265, 713);
                var zones = HaloLayout.Build(targets, 1265, 713);
                var slots = StripMath.Slots(4, 1265, 713, false);
                for (var i = 0; i < 4; i++)
                {
                    Assert.InRange(zones[i + 1].X, slots[i].X - 1.0, slots[i].X + 1.0);
                    Assert.InRange(zones[i + 1].Right, slots[i].Right - 1.0, slots[i].Right + 1.0);
                }
            });
        }

        /// <summary>Б2: ореол «Нет» — зона 0,25 H на центре кнопки, левый край подрезан краем
        /// окна (S96): правый край 64 + 0,125·713 = 153,1 — плашка сцены уходит за него.</summary>
        [Fact]
        public void NoButtonHalo_RightEdgeBeforeScenePlate()
        {
            StaRunner.Run(() =>
            {
                var targets = Targets(1265, 713);
                var zone = HaloLayout.Build(targets, 1265, 713)[0];
                Assert.Equal(0.0, zone.X, 1);
                Assert.Equal(64.0 + 0.25 * 713.0 / 2.0, zone.Right, 1);
            });
        }
    }
}
