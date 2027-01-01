using System;
using DanceLab.Core.Canonical;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконные тесты якоря фигуры игрока (T111f8ea1, S123, T110j): первый кадр становится якорем,
    /// краткие пропадания трекинга якорь не трогают, перерыв дольше ResetSec ставит якорь заново,
    /// часы назад без эффекта, Reset обнуляет, DisplayRoot считает перемещение от якоря, DrawnFrame
    /// переподставляет корень только при включённом переключателе.
    /// </summary>
    public class GhostUserAnchorTests
    {
        private static readonly DateTime BaseUtc = new DateTime(2026, 12, 24, 12, 0, 0, DateTimeKind.Utc);

        private static CanonicalFrame Frame(double rootForward, double rootSide, double rootHeight = 0)
        {
            return new CanonicalFrame(0.0, new double[24], new bool[8], 0, 0, 0, rootForward, rootSide, rootHeight, 0);
        }

        [Fact]
        public void FirstFrameBecomesAnchor()
        {
            var now = BaseUtc;
            var clock = new FakeClock(now);
            var anchor = new GhostUserAnchor { Clock = clock }; // часы теперь IClock (T112s-a9)
            var f = Frame(1, 0);
            anchor.Observe(f);
            Assert.Same(f, anchor.Anchor);
        }

        [Fact]
        public void ShortGapKeepsAnchor()
        {
            var now = BaseUtc;
            var clock = new FakeClock(now);
            var anchor = new GhostUserAnchor { Clock = clock }; // часы теперь IClock (T112s-a9)
            var first = Frame(1, 0);
            var second = Frame(2, 0);
            anchor.Observe(first);
            clock.AdvanceSeconds(0.2);
            anchor.Observe(second);
            Assert.Same(first, anchor.Anchor);
        }

        [Fact]
        public void LongGapReanchors()
        {
            var now = BaseUtc;
            var clock = new FakeClock(now);
            var anchor = new GhostUserAnchor { Clock = clock }; // часы теперь IClock (T112s-a9)
            var second = Frame(2, 0);
            anchor.Observe(Frame(1, 0));
            clock.AdvanceSeconds(0.6);
            anchor.Observe(second);
            Assert.Same(second, anchor.Anchor);
        }

        [Fact]
        public void ExactResetSecKeepsAnchor()
        {
            var now = BaseUtc;
            var clock = new FakeClock(now);
            var anchor = new GhostUserAnchor { Clock = clock }; // часы теперь IClock (T112s-a9)
            var first = Frame(1, 0);
            var second = Frame(2, 0);
            anchor.Observe(first);
            clock.AdvanceSeconds(0.5);
            anchor.Observe(second);
            Assert.Same(first, anchor.Anchor);
        }

        [Fact]
        public void BackwardClockKeepsAnchor()
        {
            var now = BaseUtc;
            var clock = new FakeClock(now);
            var anchor = new GhostUserAnchor { Clock = clock }; // часы теперь IClock (T112s-a9)
            var first = Frame(1, 0);
            var second = Frame(2, 0);
            anchor.Observe(first);
            clock.AdvanceSeconds(-5);
            anchor.Observe(second);
            Assert.Same(first, anchor.Anchor);
        }

        [Fact]
        public void ResetClearsAnchorAndNextFrameAnchors()
        {
            var now = BaseUtc;
            var clock = new FakeClock(now);
            var anchor = new GhostUserAnchor { Clock = clock }; // часы теперь IClock (T112s-a9)
            anchor.Observe(Frame(1, 0));
            anchor.Reset();
            Assert.Null(anchor.Anchor);
            var next = Frame(3, 0);
            anchor.Observe(next);
            Assert.Same(next, anchor.Anchor);
        }

        [Fact]
        public void ResetSecDefaultsToHalfSecond()
        {
            Assert.Equal(0.5, new GhostUserAnchor().ResetSec, 10);
        }

        [Fact]
        public void DisplayRootAndDrawnFramePlaceUserAtReferenceRoot()
        {
            var reference = Frame(1.0, 0.5);
            var user = Frame(2.0, -0.5, rootHeight: 1.0);
            var anchorFrame = Frame(0.5, 0.25);

            var (fwd, side) = GhostUserAnchor.DisplayRoot(user, reference, anchorFrame);
            Assert.Equal(2.5, fwd, 10);
            Assert.Equal(-0.25, side, 10);

            var drawn = GhostUserAnchor.DrawnFrame(user, reference, anchorFrame, userAtReferenceRoot: true);
            Assert.NotNull(drawn);
            Assert.Equal(2.5, drawn!.RootForward, 10);
            Assert.Equal(-0.25, drawn.RootSide, 10);
            Assert.Equal(1.0, drawn.RootHeight, 10);

            Assert.Same(user, GhostUserAnchor.DrawnFrame(user, reference, anchorFrame, userAtReferenceRoot: false));
            Assert.Null(GhostUserAnchor.DrawnFrame(null, reference, anchorFrame, userAtReferenceRoot: true));
        }
    }
}
