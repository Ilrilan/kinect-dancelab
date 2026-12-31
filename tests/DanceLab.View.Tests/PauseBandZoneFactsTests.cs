// Факты снимка gesture-pause без окна (T112z-e5-b, ревью T112z-e5-c): цели — настоящая
// полоса, собранная PauseMenuBand (метки «band-target» ставит полоса, в тесте ручных
// меток нет), и «Нет» шапки из раскладки (поле TopBand, кнопка GameButtons), не со
// снимка. Зоны строит HaloLayout.Build (S95, S96, S100), выбор — GestureTargetsMath.Pick.
// Окно 1265×713, как на снимке. Поток STA (StaRunner), окно не создаётся.

using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Зоны и выбор на настоящей полосе паузы (T112z-e5-c): сильный вариант
    /// фактов Б1/Б2/Б4 — на прежнем общем GestureTargetsMath.Build проверки зон падают
    /// (раздвижка пар 0,10 H сдвигает края зон полосы), на HaloLayout.Build зелёные.</summary>
    public class PauseBandZoneFactsTests
    {
        private const double Width = 1265.0;
        private const double Height = 713.0;

        /// <summary>Цели паузы: «Нет» шапки (S155, без Tag) и четыре кнопки меню паузы
        /// с фактическими границами в окне (меню размечено и замерено 1265×713).</summary>
        private static IReadOnlyList<GestureTarget> LaidOutTargets()
        {
            var menu = new PauseMenuBand();
            menu.Build();
            menu.Layout(Width, Height);
            menu.Root.Visibility = Visibility.Visible; // построенное меню скрыто: без показа замер не даёт границ
            var host = new Grid();
            host.Children.Add(menu.Root);
            host.Measure(new Size(Width, Height));
            host.Arrange(new Rect(0, 0, Width, Height));
            host.UpdateLayout();

            // «Нет» шапки из раскладки, не со снимка (ревью T112z-e5-c): размеры — та же
            // фабрика, что в AttachNoButton (GameButtons), место — поле шапки TopBand,
            // кнопка по центру высоты шапки
            var header = new TopBand().Build();
            var noButton = GameButtons.MakeSecondaryButton("Нет", 96);
            var targets = new List<GestureTarget>
            {
                new GestureTarget(noButton, new Rect(
                    header.Margin.Left,
                    header.Margin.Top + (header.Height - noButton.Height) / 2.0,
                    noButton.Width,
                    noButton.Height)),
            };
            foreach (var button in menu.Buttons)
            {
                var topLeft = button.TranslatePoint(new Point(0, 0), host);
                targets.Add(new GestureTarget(button, new Rect(
                    topLeft.X, topLeft.Y, button.ActualWidth, button.ActualHeight)));
            }

            return targets;
        }

        /// <summary>Б4 (ревью T112z-e5-c): зоны полосы по горизонтали равны кнопкам в
        /// пределах 1 пиксель (S100), высота зоны не меньше 0,25 H (S96).</summary>
        [Fact]
        public void StripZones_EqualButtons_Horizontal_AndQuarterHeight()
        {
            StaRunner.Run(() =>
            {
                var targets = LaidOutTargets();
                var zones = HaloLayout.Build(targets, Width, Height);
                for (var i = 1; i < zones.Length; i++) // 0 — «Нет», 1..4 — полоса
                {
                    Assert.InRange(zones[i].X, targets[i].Bounds.X - 1.0, targets[i].Bounds.X + 1.0);
                    Assert.InRange(zones[i].Right, targets[i].Bounds.Right - 1.0, targets[i].Bounds.Right + 1.0);
                    Assert.True(zones[i].Height >= 0.25 * Height - 0.5, "высота зоны меньше 0,25 H (S96)");
                }
            });
        }

        /// <summary>Б1: курсор на центре «К трекам» выбирает её (индекс 4), не «Нет» (индекс 0) —
        /// зоны те же, по которым контроллер ведёт выбор (S95).</summary>
        [Fact]
        public void Pick_TracksCenter_SelectsTracks_NotNoButton()
        {
            StaRunner.Run(() =>
            {
                var targets = LaidOutTargets();
                var zones = HaloLayout.Build(targets, Width, Height);
                var bounds = targets[4].Bounds;
                var pick = GestureTargetsMath.Pick(
                    zones, bounds.X + bounds.Width / 2.0, bounds.Y + bounds.Height / 2.0);
                Assert.Equal(4, pick);
                Assert.NotEqual(0, pick);
            });
        }

        /// <summary>Б2: ореол «Нет» — зона 0,25 H на центре кнопки, левый край подрезан краем
        /// окна (S96): правый край 64 + 0,125·713 = 153,1 — плашка сцены уходит за него.</summary>
        [Fact]
        public void NoButtonHalo_RightEdgeBeforeScenePlate()
        {
            StaRunner.Run(() =>
            {
                var targets = LaidOutTargets();
                var zone = HaloLayout.Build(targets, Width, Height)[0];
                Assert.Equal(0.0, zone.X, 1);
                Assert.Equal(
                    targets[0].Bounds.X + targets[0].Bounds.Width / 2.0 + 0.25 * Height / 2.0,
                    zone.Right, 1);
            });
        }
    }
}
