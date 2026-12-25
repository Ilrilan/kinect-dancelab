using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using DanceLab.Core.Gestures;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконные тесты точек шагов обучения (T111f8sl14): построение по числу шагов плана
    /// и раскраска состояний. Окно не создаётся: WPF-элементы в STA-потоке (StaRunner).
    /// </summary>
    public class TutorialDotsTrackTests
    {
        [Fact]
        public void Rebuild_CreatesOneDotPerPlanStep()
        {
            StaRunner.Run(() =>
            {
                var panel = new StackPanel();
                var dots = new List<Ellipse>();
                var track = new TutorialDotsTrack(panel, dots);
                track.Rebuild(new[] { TutorialStep.Point, TutorialStep.Nod, TutorialStep.Hold });
                Assert.Equal(3, dots.Count);
                Assert.Equal(3, panel.Children.Count);
                Assert.Equal(10.0, dots[0].Width);
                Assert.Equal(new Thickness(4), dots[0].Margin);
            });
        }

        [Fact]
        public void Rebuild_KeepsDots_WhenPlanUnchanged()
        {
            StaRunner.Run(() =>
            {
                var panel = new StackPanel();
                var dots = new List<Ellipse>();
                var track = new TutorialDotsTrack(panel, dots);
                var plan = new[] { TutorialStep.Point, TutorialStep.Nod };
                track.Rebuild(plan);
                var first = dots[0];
                track.Mark(1); // метки должны уцелеть при повторной подаче того же плана
                track.Rebuild(plan);
                Assert.Equal(2, dots.Count);
                Assert.Same(first, dots[0]); // перестройки нет: те же точки
                Assert.Equal(2.0, dots[1].StrokeThickness); // метка текущего шага сохранена
            });
        }

        [Fact]
        public void Rebuild_RebuildsDots_WhenPlanChanges()
        {
            StaRunner.Run(() =>
            {
                var panel = new StackPanel();
                var dots = new List<Ellipse>();
                var track = new TutorialDotsTrack(panel, dots);
                track.Rebuild(new[] { TutorialStep.Point, TutorialStep.Nod, TutorialStep.Hold });
                var first = dots[0];
                track.Rebuild(new[]
                {
                    TutorialStep.Point, TutorialStep.Nod, TutorialStep.Hold, TutorialStep.Foot, TutorialStep.SideArm,
                });
                Assert.Equal(5, dots.Count);
                Assert.Equal(5, panel.Children.Count);
                Assert.NotSame(first, dots[0]); // точки построены заново
            });
        }

        [Fact]
        public void Mark_PaintsPassedCurrentAndFuture()
        {
            StaRunner.Run(() =>
            {
                var panel = new StackPanel();
                var dots = new List<Ellipse>();
                var track = new TutorialDotsTrack(panel, dots);
                track.Rebuild(new[]
                {
                    TutorialStep.Point, TutorialStep.Nod, TutorialStep.Hold, TutorialStep.Foot,
                });
                track.Mark(1);
                Assert.NotNull(dots[0].Fill); // пройдено: залита
                Assert.Equal(0.0, dots[0].StrokeThickness);
                Assert.Null(dots[0].Stroke);
                Assert.Null(dots[1].Fill); // текущая: без заливки
                Assert.NotNull(dots[1].Stroke);
                Assert.Equal(2.0, dots[1].StrokeThickness);
                Assert.NotNull(dots[2].Stroke); // будущее: только обводка
                Assert.Equal(2.0, dots[2].StrokeThickness);
            });
        }
    }
}
