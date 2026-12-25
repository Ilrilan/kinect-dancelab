using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Тесты нажатий тика GesturePresses (T111f8sk3, T110ah2, S153/T153b): кивок,
    /// вторая рука и нога с выбранной целью и без, страховка пустой стороны ноги.
    /// Приёмник — стаб; журнал null, строки ввода не пишутся. WPF-элементы в STA.</summary>
    public class GesturePressesTests
    {
        /// <summary>Приёмник нажатий: запоминает источник, разряды, нажатия и события.</summary>
        private sealed class StubSink : GesturePressSink
        {
            public FrameworkElement? ActiveElement { get; set; }

            public SessionJournal? Journal => null;

            public List<string> Sources { get; } = new List<string>();

            public int Disarms { get; private set; }

            public List<FrameworkElement> Activated { get; } = new List<FrameworkElement>();

            public int FreeNodCount { get; private set; }

            public int SideArmCount { get; private set; }

            public List<FootSide> FootSides { get; } = new List<FootSide>();

            public void SetConfirmSource(string source) => Sources.Add(source);

            public void DisarmHold() => Disarms++;

            public void ActivateTarget(FrameworkElement element) => Activated.Add(element);

            public string JournalCursor() => "курсор";

            public string JournalHead() => "голова";

            public void RaiseFreeNod() => FreeNodCount++;

            public void RaiseSideArm() => SideArmCount++;

            public void RaiseFoot(FootSide side) => FootSides.Add(side);
        }

        /// <summary>Трекер ноги с состоявшимся подтверждением: одна нога выдвинута на 0,3 м
        /// (FootOutMinM 0,25), другая на месте, 1,33 с кадров 1/30 (FootOutHoldSec 1,2).</summary>
        private static FootConfirmTracker ConfirmedFoot(bool right)
        {
            var tracker = new FootConfirmTracker();
            var spineZ = 3.0;
            for (var i = 0; i < 40; i++)
            {
                var pose = new ReconstructedPose(0, new[]
                {
                    new ReconstructedJoint("SpineBase", 0.0, 1.0, spineZ, JointOrigin.Measured, 1.0),
                    new ReconstructedJoint(right ? "AnkleRight" : "AnkleLeft", 0.0, 0.0, spineZ - 0.3, JointOrigin.Measured, 1.0),
                    new ReconstructedJoint(right ? "AnkleLeft" : "AnkleRight", 0.0, 0.0, spineZ - 0.02, JointOrigin.Measured, 1.0),
                });
                tracker.Update(1.0 / 30.0, pose);
            }

            return tracker;
        }

        [Fact]
        public void NodWithoutTargetRaisesFreeNod()
        {
            var sink = new StubSink();
            var presses = new GesturePresses(new FootConfirmTracker());
            presses.Handle(sink, nodPressed: true, sideArmPressed: false, footPressed: false);
            Assert.Equal(1, sink.FreeNodCount);
            Assert.Empty(sink.Sources);
            Assert.Empty(sink.Activated);
            Assert.Equal(0, sink.Disarms);
        }

        [Fact]
        public void NodWithTargetActivatesAndDisarms()
        {
            StaRunner.Run(() =>
            {
                var button = new Button();
                var sink = new StubSink { ActiveElement = button };
                var presses = new GesturePresses(new FootConfirmTracker());
                presses.Handle(sink, nodPressed: true, sideArmPressed: false, footPressed: false);
                Assert.Equal(new[] { "nod" }, sink.Sources);
                Assert.Equal(new[] { button }, sink.Activated);
                Assert.Equal(1, sink.Disarms);
                Assert.Equal(0, sink.FreeNodCount);
            });
        }

        [Fact]
        public void SideArmWithoutTargetRaisesSideArm()
        {
            var sink = new StubSink();
            var presses = new GesturePresses(new FootConfirmTracker());
            presses.Handle(sink, nodPressed: false, sideArmPressed: true, footPressed: false);
            Assert.Equal(1, sink.SideArmCount);
            Assert.Empty(sink.Sources);
            Assert.Empty(sink.Activated);
        }

        [Fact]
        public void SideArmWithTargetActivates()
        {
            StaRunner.Run(() =>
            {
                var button = new Button();
                var sink = new StubSink { ActiveElement = button };
                var presses = new GesturePresses(new FootConfirmTracker());
                presses.Handle(sink, nodPressed: false, sideArmPressed: true, footPressed: false);
                Assert.Equal(new[] { "side-arm" }, sink.Sources);
                Assert.Equal(new[] { button }, sink.Activated);
                Assert.Equal(0, sink.SideArmCount);
            });
        }

        [Fact]
        public void FootWithoutTargetRaisesFootWithSide()
        {
            var sink = new StubSink();
            var presses = new GesturePresses(ConfirmedFoot(right: true));
            presses.Handle(sink, nodPressed: false, sideArmPressed: false, footPressed: true);
            Assert.Equal(new[] { FootSide.Right }, sink.FootSides);
            Assert.Empty(sink.Activated);
            Assert.Empty(sink.Sources);
        }

        [Fact]
        public void FootWithTargetActivates()
        {
            StaRunner.Run(() =>
            {
                var button = new Button();
                var sink = new StubSink { ActiveElement = button };
                var presses = new GesturePresses(ConfirmedFoot(right: true));
                presses.Handle(sink, nodPressed: false, sideArmPressed: false, footPressed: true);
                Assert.Equal(new[] { "foot" }, sink.Sources);
                Assert.Equal(new[] { button }, sink.Activated);
                Assert.Empty(sink.FootSides);
            });
        }

        [Fact]
        public void FootWithoutConfirmationDoesNothing()
        {
            var sink = new StubSink();
            var presses = new GesturePresses(new FootConfirmTracker());
            presses.Handle(sink, nodPressed: false, sideArmPressed: false, footPressed: true);
            Assert.Empty(sink.FootSides);
            Assert.Empty(sink.Activated);
            Assert.Empty(sink.Sources);
        }

        [Fact]
        public void NoPressesDoNothing()
        {
            var sink = new StubSink();
            var presses = new GesturePresses(ConfirmedFoot(right: true));
            presses.Handle(sink, nodPressed: false, sideArmPressed: false, footPressed: false);
            Assert.Empty(sink.Sources);
            Assert.Empty(sink.Activated);
            Assert.Empty(sink.FootSides);
            Assert.Equal(0, sink.FreeNodCount);
            Assert.Equal(0, sink.SideArmCount);
            Assert.Equal(0, sink.Disarms);
        }
    }
}
