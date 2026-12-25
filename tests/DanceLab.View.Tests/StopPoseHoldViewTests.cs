// T111f8sl24: безоконные проверки подвида индикатора позы остановки (specs/player/trial.md,
// S107, trial-dance-flow.md, T110p): построение даёт скрытую плашку 220 на 140 без кликов;
// SetVisible ставит число секунд и показывает плашку; SecondsLeft считает секунды до паузы
// с округлением вверх и минимумом 1. Поток STA (StaRunner), окно не создаётся.

using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид индикатора позы остановки (T111f8sl24): построение, показ, SecondsLeft.</summary>
    public class StopPoseHoldViewTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF), окно не создаётся.</summary>
        private static void Run(Action<StopPoseHoldView> body)
        {
            StaRunner.Run(() =>
            {
                body(new StopPoseHoldView("#B30B0C10"));
            });
        }

        /// <summary>(а) Построение: плашка скрыта, размер 220 на 140, клики не ловит.</summary>
        [Fact]
        public void Build_GivesCollapsedPlate()
        {
            Run((view) =>
            {
                var plate = (Grid)view.Root;
                Assert.Equal(Visibility.Collapsed, plate.Visibility);
                Assert.Equal(220, plate.Width);
                Assert.Equal(140, plate.Height);
                Assert.False(plate.IsHitTestVisible);
            });
        }

        /// <summary>(б) SetVisible(true, 7): плашка видима, текст секунд «7» (S107, T110p).</summary>
        [Fact]
        public void SetVisible_True_ShowsPlateWithSeconds()
        {
            Run((view) =>
            {
                view.SetVisible(true, 7);
                Assert.Equal(Visibility.Visible, view.Root.Visibility);
                var content = (Grid)((Border)((Grid)view.Root).Children[0]).Child;
                Assert.Equal("7", content.Children.OfType<TextBlock>().First().Text);
            });
        }

        /// <summary>(в) SetVisible(false, 0): плашка скрыта снова (S107, T110p).</summary>
        [Fact]
        public void SetVisible_False_HidesPlate()
        {
            Run((view) =>
            {
                view.SetVisible(true, 7);
                view.SetVisible(false, 0);
                Assert.Equal(Visibility.Collapsed, view.Root.Visibility);
            });
        }

        /// <summary>(г) SecondsLeft: округление вверх до целой секунды (S107, T110p).</summary>
        [Fact]
        public void SecondsLeft_CeilsToWholeSecond()
        {
            Assert.Equal(5, StopPoseHoldView.SecondsLeft(0.0, 5.0));
            Assert.Equal(3, StopPoseHoldView.SecondsLeft(2.0, 4.5));
            Assert.Equal(1, StopPoseHoldView.SecondsLeft(0.5, 1.2));
        }

        /// <summary>(д) SecondsLeft: остаток меньше секунды даёт минимум 1 (S107, T110p).</summary>
        [Fact]
        public void SecondsLeft_MinimumIsOne()
        {
            Assert.Equal(1, StopPoseHoldView.SecondsLeft(3.0, 2.5));
            Assert.Equal(1, StopPoseHoldView.SecondsLeft(2.0, 2.0));
            Assert.Equal(1, StopPoseHoldView.SecondsLeft(4.0, 2.0));
        }

        /// <summary>(е) SecondsLeft: нечисловой аргумент или не положительный holdSec дают 1
        /// (S107, T110p).</summary>
        [Fact]
        public void SecondsLeft_NaNOrNonPositiveHold_IsOne()
        {
            Assert.Equal(1, StopPoseHoldView.SecondsLeft(double.NaN, 5.0));
            Assert.Equal(1, StopPoseHoldView.SecondsLeft(1.0, double.NaN));
            Assert.Equal(1, StopPoseHoldView.SecondsLeft(1.0, 0.0));
            Assert.Equal(1, StopPoseHoldView.SecondsLeft(1.0, -2.0));
        }
    }
}
