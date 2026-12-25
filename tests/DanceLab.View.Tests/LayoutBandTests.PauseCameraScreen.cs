using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class LayoutBandTests
    {
        /// <summary>Экран положений на паузе (S148, T110y2, GameChrome без окна): страница 1 —
        /// пять кнопок полосы, листание у края (TurnPauseCameraPage) ведёт на страницу 2 —
        /// четыре положения и «Ракурсы ›»; «Ракурсы эталона» — две-три кнопки; кнопки обоих
        /// экранов строятся тем же CameraRowsBuilder, что до игры.</summary>
        [Fact]
        public void PauseCameraScreen_BandPages_ByStripMath()
        {
            (string, Rect)? result = null;
            var failures = new List<string>();
            StaRunner.Run(() =>
            {
                try
                {
                    var game = new GameChrome();
                    game.SetWindowSize(RootWidth, RootHeight);
                    game.SetPauseCameraScreens(new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 }, 1, 1, 3);
                    game.OpenPauseCamera();
                    var host = new Grid { Width = RootWidth, Height = RootHeight };
                    host.Children.Add(game.Overlay);
                    host.Measure(new Size(RootWidth, RootHeight));
                    host.Arrange(new Rect(0, 0, RootWidth, RootHeight));
                    host.UpdateLayout();
                    Assert.Equal(2, game.PauseCameraPagesCount());
                    var buttons = DescendantButtons(game.PauseCameraRoot)
                        .Where(b => b.Visibility == Visibility.Visible && b.IsEnabled).ToList();
                    Assert.Equal(5, buttons.Count);
                    var slots = StripMath.Slots(5, RootWidth, RootHeight, true);
                    for (var i = 0; i < buttons.Count; i++)
                    {
                        var rect = buttons[i].TransformToAncestor(host)
                            .TransformBounds(new Rect(buttons[i].RenderSize));
                        Assert.True(Math.Abs(rect.X - slots[i].X) <= Px,
                            "кнопка положений паузы " + i + ": X не из StripMath.Slots(5, paged)");
                        Assert.True(Math.Abs(rect.Y - StripMath.BandTopFrac * RootHeight) <= Px,
                            "кнопка положений паузы " + i + ": верх " + rect.Y.ToString("0.00", CultureInfo.InvariantCulture)
                            + ", ожидался 0,774 H");
                    }

                    // страница 2: четыре положения и «Ракурсы ›»
                    game.TurnPauseCameraPage(1);
                    host.UpdateLayout();
                    buttons = DescendantButtons(game.PauseCameraRoot)
                        .Where(b => b.Visibility == Visibility.Visible && b.IsEnabled).ToList();
                    Assert.Equal(5, buttons.Count);
                    Assert.True(buttons.Any(b => b.Content is TextBlock t && t.Text == "Ракурсы ›"),
                        "«Ракурсы ›» не найдена на странице 2 экрана положений паузы");

                    // «Ракурсы эталона» на паузе: две кнопки при одном ракурсе, та же полоса;
                    // открыть действием таблицы (OpenViews) — угловая кнопка объявляет
                    // Press PauseViewsScreen (T111f5d2p), читается как в PointerInput
                    var corner = buttons.FirstOrDefault(b => b.Content is TextBlock t && t.Text == "Ракурсы ›");
                    Assert.True(corner != null, "«Ракурсы ›» не найдена для открытия «Ракурсов эталона»");
                    Assert.Equal(CommandKind.Press, FlowDecl.GetKind(corner));
                    Assert.Equal(Targets.PauseViewsScreen, FlowDecl.GetTarget(corner));
                    game.OpenPauseViews();
                    host.UpdateLayout();
                    var viewsButtons = DescendantButtons(game.PauseViewsRoot)
                        .Where(b => b.Visibility == Visibility.Visible && b.IsEnabled).ToList();
                    Assert.Equal(2, viewsButtons.Count);
                    var viewSlots = StripMath.Slots(2, RootWidth, RootHeight, false);
                    Assert.True(Math.Abs(viewsButtons[0].ActualWidth - viewSlots[0].Width) <= Px,
                        "кнопка «Ракурсов эталона» паузы шириной " + viewsButtons[0].ActualWidth.ToString("0.00", CultureInfo.InvariantCulture));
                    result = ("pause-camera", Rect.Empty);
                }
                catch (Exception ex)
                {
                    failures.Add(ex.GetType().Name + ": " + ex.Message);
                }
            });
            Assert.True(failures.Count == 0, "экран положений паузы без окна не строится: " + string.Join("; ", failures));
            Assert.True(result != null, "экран положений паузы не проверен");
        }
    }
}
