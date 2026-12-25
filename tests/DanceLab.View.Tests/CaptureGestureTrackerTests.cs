// CaptureGestureTrackerTests — факты трекера протокола записи на заглушке хоста (T111f8sv1):
// тела TrackCaptureGestures и снимка плоскости переехали в Features/CaptureGestureTracker.cs;
// позы строит GestureDemo (стойка, кивок Nod, наведение PointAt) как в тестах жестов ядра (T111c).
using System;
using System.Globalization;
using System.Linq;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class CaptureGestureTrackerTests
    {
        /// <summary>Кадры подаются шагом 1/30 с, окно и сцена — как в тестах жестов ядра.</summary>
        private const double Step = 1.0 / 30.0;
        private const double WindowW = 1320.0;
        private const double WindowH = 780.0;

        /// <summary>Заглушка хоста окна: секунда записи идёт шагом кадра, поза задаётся тестом.</summary>
        private sealed class StubHost : ICaptureGestureTrackerHost
        {
            private double sec;
            public ReconstructedPose? Pose { get; set; }
            public double ReplaySec() => sec;
            public void NextFrame() => sec += Step;
            public ReconstructedPose? NearestPoseForGestures(bool hold) => Pose;
        }

        /// <summary>Кивок даёт одну строку nod и секунду в списке кивков.</summary>
        [Fact]
        public void NodFrame_WritesEventLineAndSecond()
        {
            var host = new StubHost { Pose = GestureDemo.Stance() };
            var tracker = new CaptureGestureTracker();
            for (var i = 0; i < 30; i++)
            {
                host.NextFrame();
                tracker.Track(host);
            }

            host.Pose = GestureDemo.Nod(-0.10);
            for (var i = 30; i < 90; i++)
            {
                host.NextFrame();
                tracker.Track(host);
            }

            Assert.Single(tracker.captureNodSecs);
            Assert.Contains(tracker.captureEvents, line => line.EndsWith(" nod", StringComparison.Ordinal));
            Assert.DoesNotContain(tracker.captureEvents, line => line.Contains("shake"));
        }

        /// <summary>Без указывающей руки строк курсора нет и буфер курсора пуст.</summary>
        [Fact]
        public void NoPointingHand_NoCursorLines()
        {
            var host = new StubHost { Pose = GestureDemo.Stance() };
            var tracker = new CaptureGestureTracker();
            tracker.Snapshot(GestureDemo.Scene, WindowW, WindowH);
            for (var i = 0; i < 90; i++)
            {
                host.NextFrame();
                tracker.Track(host);
            }

            Assert.DoesNotContain(tracker.captureEvents, line => line.Contains("cursor"));
            Assert.Empty(tracker.captureCursorBuffer);
            Assert.All(tracker.captureCursorFrames, frame => Assert.Equal(PointingHand.None, frame.Hand));
        }

        /// <summary>Курсор пишется не чаще раза в 0,5 секунды записи: разница секунд строк
        /// курсора не меньше 0,5.</summary>
        [Fact]
        public void CursorLines_AtMostOncePerHalfSecond()
        {
            var host = new StubHost { Pose = GestureDemo.PointAt(WindowW / 2.0, WindowH / 2.0, WindowW, WindowH) };
            var tracker = new CaptureGestureTracker();
            tracker.Snapshot(GestureDemo.Scene, WindowW, WindowH);
            for (var i = 0; i < 120; i++) // четыре секунды записи шагом кадра
            {
                host.NextFrame();
                tracker.Track(host);
            }

            var secs = tracker.captureEvents
                .Where(line => line.Contains("cursor"))
                .Select(line => double.Parse(line.Split(' ')[0], CultureInfo.InvariantCulture))
                .ToList();
            Assert.NotEmpty(secs);
            for (var i = 1; i < secs.Count; i++)
            {
                Assert.True(secs[i] - secs[i - 1] >= 0.5, "шаг " + (secs[i] - secs[i - 1]).ToString("0.000", CultureInfo.InvariantCulture));
            }
        }
    }
}
