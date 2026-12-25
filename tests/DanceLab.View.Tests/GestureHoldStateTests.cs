using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Тесты удержания курсора GestureHoldState (T111f8sk3, S154, T154a): взвод и
    /// разряд, приход курсора, накопление такта, нажатие по достижению HoldSec. Без окна;
    /// WPF-элементы создаются в STA-потоке (StaRunner, T109lt).</summary>
    public class GestureHoldStateTests
    {
        /// <summary>Маска с одним включателем удержания (S156).</summary>
        private static ConfirmMethods Methods(bool cursorHold)
        {
            return new ConfirmMethods { CursorHold = cursorHold };
        }

        [Fact]
        public void ResetArmsAndClears()
        {
            StaRunner.Run(() =>
            {
                var state = new GestureHoldState();
                state.OnArrival(new Grid());
                state.Disarm();
                state.Reset();
                Assert.Null(state.Target);
                Assert.Equal(0.0, state.ElapsedSec);
                Assert.Equal(0.0, state.Progress);
                Assert.True(state.Armed);
            });
        }

        [Fact]
        public void ArrivalSetsTarget()
        {
            StaRunner.Run(() =>
            {
                var state = new GestureHoldState();
                var element = new Grid();
                state.OnArrival(element);
                Assert.Same(element, state.Target);
                Assert.True(state.Armed);
                Assert.Equal(0.0, state.ElapsedSec);
            });
        }

        [Fact]
        public void LostTargetResets()
        {
            StaRunner.Run(() =>
            {
                var state = new GestureHoldState();
                state.OnArrival(new Grid());
                state.Disarm();
                state.OnArrival(null);
                Assert.Null(state.Target);
                Assert.True(state.Armed);
                Assert.Equal(0.0, state.Progress);
            });
        }

        [Fact]
        public void ArrivalOnOtherTargetStartsFresh()
        {
            StaRunner.Run(() =>
            {
                var state = new GestureHoldState();
                var first = new Grid();
                var second = new Grid();
                state.OnArrival(first);
                state.Disarm(); // нажатие другим способом разрядило удержание (S154)
                state.OnArrival(second);
                Assert.Same(second, state.Target);
                Assert.True(state.Armed);
                Assert.Equal(0.0, state.ElapsedSec);
            });
        }

        [Fact]
        public void DisarmKeepsTargetAndBlocks()
        {
            StaRunner.Run(() =>
            {
                var state = new GestureHoldState();
                var element = new Grid();
                state.OnArrival(element);
                state.Disarm();
                Assert.Same(element, state.Target);
                Assert.False(state.Armed);
                Assert.Equal(0.0, state.ElapsedSec);
                Assert.Equal(0.0, state.Progress);
            });
        }

        [Fact]
        public void TickAccumulatesAndFires()
        {
            StaRunner.Run(() =>
            {
                var state = new GestureHoldState();
                var element = new Grid();
                state.OnArrival(element);
                // первые такты копят накопление, нажатия нет
                var early = state.Tick(0.1, Methods(true), 0.3);
                Assert.Null(early.Target);
                Assert.Equal(0.1, state.ElapsedSec, 5);
                Assert.Equal(1.0 / 3.0, state.Progress, 5);
                // накопление достигло HoldSec: цель нажата, накопление разряжено
                var fired = state.Tick(0.2, Methods(true), 0.3);
                Assert.Same(element, fired.Target);
                Assert.Equal(0.3, fired.ElapsedSec, 5);
                Assert.False(state.Armed);
                Assert.Equal(0.0, state.ElapsedSec);
            });
        }

        [Fact]
        public void DisabledHoldDoesNotAccumulate()
        {
            StaRunner.Run(() =>
            {
                var state = new GestureHoldState();
                state.OnArrival(new Grid());
                var fired = state.Tick(0.5, Methods(false), 0.3);
                Assert.Null(fired.Target);
                Assert.Equal(0.0, state.ElapsedSec);
                Assert.Equal(0.0, state.Progress);
            });
        }
    }
}
