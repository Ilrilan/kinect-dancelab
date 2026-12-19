using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using Xunit;

namespace DanceLab.Capture.Tests
{
    public class ReplayPoseSourceTests
    {
        private static RunHeader Header() => new RunHeader(
            "nuitrack",
            "2026.1",
            "CNN_HPE",
            new SensorInfo("sensor-1", "ABC123", new FrameSize(512, 424, 30, "Depth16"), new FrameSize(1920, 1080, 30, "Bgra")),
            new DateTimeOffset(2026, 12, 19, 17, 0, 0, TimeSpan.Zero),
            "replay",
            "тестовая запись для ReplayPoseSource");

        /// <summary>Три кадра с шагом 0,4 с (0; 0,4; 0,8), суставы, сцена с полом и FloorY.</summary>
        private static List<SkeletonFrame> MakeFrames()
        {
            var frames = new List<SkeletonFrame>();
            for (var i = 0; i < 3; i++)
            {
                var joints = new List<RawJoint>
                {
                    new RawJoint("Head", 0.1 * i, 1.7, 2.5, 0.9, "tracked"),
                    new RawJoint("WristLeft", -0.3, 1.2 + (0.01 * i), 2.4, null, "inferred"),
                    new RawJoint("AnkleRight", 0.2, 0.1, 2.6, 0.5, null),
                };
                var scene = new SceneInfo(
                    new double[] { 0.0, 0.98, 0.17, -1.2 },
                    new Dictionary<string, object> { { "tilt", 10.5 }, { "src", "fake" } });
                frames.Add(new SkeletonFrame(400000L * i, 637000000000000000L + i, new[] { new TrackedUser(7, joints) }, scene, 0.95 + (0.01 * i)));
            }

            return frames;
        }

        private static string WriteRecordFile(IReadOnlyList<SkeletonFrame> frames)
        {
            var path = Path.Combine(Path.GetTempPath(), "replay-test-" + Guid.NewGuid().ToString("N") + ".jsonl");
            using (var stream = File.Create(path))
            using (var w = new SkeletonRecordWriter(stream, Header()))
            {
                foreach (var f in frames)
                {
                    w.Write(f);
                }

                w.Complete();
            }

            return path;
        }

        private static int Count(IReadOnlyList<SkeletonFrame> list, object sync)
        {
            lock (sync)
            {
                return list.Count;
            }
        }

        [Fact]
        public void RecordIsReplayedWithSameFramesAndHeader()
        {
            var frames = MakeFrames();
            var path = WriteRecordFile(frames);
            try
            {
                using var src = new ReplayPoseSource(path, manualClock: true);
                Assert.Equal(Header().TrackerId, src.TrackerId);
                Assert.True(src.IsAvailable);
                Assert.Equal("sensor-1", src.Sensor.Id);
                var got = new List<SkeletonFrame>();
                src.FrameReceived += f => got.Add(f);
                Assert.Equal(3, src.Pump(10.0));
                for (var i = 0; i < 3; i++)
                {
                    Assert.Equal(frames[i].DeviceTimeUs, got[i].DeviceTimeUs);
                    Assert.Equal(frames[i].HostTimeUtcTicks, got[i].HostTimeUtcTicks);
                    var e = frames[i].Users[0];
                    var a = got[i].Users[0];
                    Assert.Equal(e.Id, a.Id);
                    Assert.Equal(e.Joints.Count, a.Joints.Count);
                    for (var j = 0; j < e.Joints.Count; j++)
                    {
                        Assert.Equal(e.Joints[j].Name, a.Joints[j].Name);
                        Assert.Equal(e.Joints[j].X, a.Joints[j].X);
                        Assert.Equal(e.Joints[j].Y, a.Joints[j].Y);
                        Assert.Equal(e.Joints[j].Z, a.Joints[j].Z);
                        Assert.Equal(e.Joints[j].Conf, a.Joints[j].Conf);
                        Assert.Equal(e.Joints[j].State, a.Joints[j].State);
                    }

                    Assert.Equal(frames[i].Scene!.FloorPlane, got[i].Scene!.FloorPlane);
                    Assert.Equal(10.5, got[i].Scene!.Other!["tilt"]);
                    Assert.Equal("fake", got[i].Scene!.Other!["src"]);
                    Assert.Equal(frames[i].FloorY, got[i].FloorY);
                }
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void FrameCountAndDurationMatchRecord()
        {
            var path = WriteRecordFile(MakeFrames());
            try
            {
                using var src = new ReplayPoseSource(path);
                Assert.Equal(3, src.FrameCount);
                Assert.Equal(0.8, src.DurationSec, 10);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void PumpFeedsFramesUpToRequestedTimeExactlyOnce()
        {
            var path = WriteRecordFile(MakeFrames());
            try
            {
                using var src = new ReplayPoseSource(path, manualClock: true);
                var got = new List<SkeletonFrame>();
                src.FrameReceived += f => got.Add(f);
                src.Start();
                Assert.Empty(got);
                Assert.Equal(0.0, src.ManualTime, 10);
                Assert.Equal(2, src.Pump(0.4));
                Assert.Equal(new long[] { 0L, 400000L }, got.Select(f => f.DeviceTimeUs));
                Assert.Equal(0.4, src.ManualTime, 10);
                Assert.Equal(0, src.Pump(0.4));
                Assert.Equal(2, got.Count);
                using var fresh = new ReplayPoseSource(path, manualClock: true);
                var first = new List<SkeletonFrame>();
                fresh.FrameReceived += f => first.Add(f);
                Assert.Equal(1, fresh.Pump(0.0));
                Assert.Equal(0L, first.Single().DeviceTimeUs);
                Assert.Equal(0.0, fresh.ManualTime, 10);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void SpeedTwoHalvesManualTimeIntervals()
        {
            var path = WriteRecordFile(MakeFrames());
            try
            {
                using var src = new ReplayPoseSource(path, speed: 2.0, manualClock: true);
                var marks = new List<double>();
                src.FrameReceived += _ => marks.Add(src.ManualTime);
                Assert.Equal(1, src.Pump(0.05));
                Assert.Equal(0.0, src.ManualTime, 10);
                Assert.Equal(1, src.Pump(0.25));
                Assert.Equal(0.2, src.ManualTime, 10);
                Assert.Equal(1, src.Pump(0.5));
                Assert.Equal(0.4, src.ManualTime, 10);
                Assert.Equal(0.8 / 2, src.ManualTime, 10);
                Assert.Equal(3, marks.Count);
                Assert.Equal(0.2, marks[1] - marks[0], 10);
                Assert.Equal(0.2, marks[2] - marks[1], 10);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void LoopReplaysFromStartAndGrowsManualTime()
        {
            var path = WriteRecordFile(MakeFrames());
            try
            {
                using var src = new ReplayPoseSource(path, loop: true, manualClock: true);
                var got = new List<SkeletonFrame>();
                src.FrameReceived += f => got.Add(f);
                Assert.Equal(3, src.Pump(100.0));
                Assert.Equal(new long[] { 0L, 400000L, 800000L }, got.Select(f => f.DeviceTimeUs));
                Assert.Equal(0.8, src.ManualTime, 10);
                Assert.Equal(3, src.Pump(100.0));
                Assert.Equal(new long[] { 0L, 400000L, 800000L, 0L, 400000L, 800000L }, got.Select(f => f.DeviceTimeUs));
                Assert.True(src.ManualTime > 0.8);
                Assert.Equal(1.6, src.ManualTime, 9);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void MissingFileThrowsWithPathInMessage()
        {
            var path = Path.Combine(Path.GetTempPath(), "replay-missing-" + Guid.NewGuid().ToString("N") + ".jsonl");
            var ex = Assert.Throws<InvalidOperationException>(() => _ = new ReplayPoseSource(path));
            Assert.Contains(path, ex.Message);
            Assert.NotNull(ex.InnerException);
        }

        [Fact]
        public void RecordWithoutFramesThrows()
        {
            var path = WriteRecordFile(new List<SkeletonFrame>());
            try
            {
                Assert.Throws<InvalidOperationException>(() => _ = new ReplayPoseSource(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void UnreadableRecordThrowsWithInnerError()
        {
            var path = Path.Combine(Path.GetTempPath(), "replay-garbage-" + Guid.NewGuid().ToString("N") + ".jsonl");
            File.WriteAllText(path, "{\"kind\":\"frame\"}\n");
            try
            {
                var ex = Assert.Throws<InvalidOperationException>(() => _ = new ReplayPoseSource(path));
                Assert.Contains(path, ex.Message);
                Assert.NotNull(ex.InnerException);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void ZeroAndNaNSpeedThrow()
        {
            var path = WriteRecordFile(MakeFrames());
            try
            {
                Assert.Throws<ArgumentOutOfRangeException>(() => _ = new ReplayPoseSource(path, speed: 0.0));
                Assert.Throws<ArgumentOutOfRangeException>(() => _ = new ReplayPoseSource(path, speed: double.NaN));
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void RealClockDeliversAllFramesInOrderAndStopJoins()
        {
            var frames = new List<SkeletonFrame>();
            for (var i = 0; i < 31; i++)
            {
                frames.Add(new SkeletonFrame(33333L * i, 0L, Array.Empty<TrackedUser>()));
            }

            var path = WriteRecordFile(frames);
            try
            {
                using var src = new ReplayPoseSource(path, speed: 4.0);
                var sync = new object();
                var got = new List<SkeletonFrame>();
                src.FrameReceived += f => { lock (sync) got.Add(f); };
                var sw = Stopwatch.StartNew();
                src.Start();
                while (Count(got, sync) < 31 && sw.ElapsedMilliseconds < 5000)
                {
                    Thread.Sleep(5);
                }

                Assert.Equal(31, Count(got, sync));
                Assert.True(sw.ElapsedMilliseconds <= 1500, "31 кадр не пришли за 1,5 с: " + sw.ElapsedMilliseconds + " мс");
                List<SkeletonFrame> snapshot;
                lock (sync)
                {
                    snapshot = got.ToList();
                }

                for (var i = 0; i < snapshot.Count; i++)
                {
                    Assert.Equal(33333L * i, snapshot[i].DeviceTimeUs);
                }

                var stopWatch = Stopwatch.StartNew();
                src.Stop();
                stopWatch.Stop();
                Assert.True(stopWatch.ElapsedMilliseconds <= 1000, "Stop не вернулся за секунду: " + stopWatch.ElapsedMilliseconds + " мс");
                lock (sync)
                {
                    got.Clear();
                }

                src.Start();
                SkeletonFrame? first = null;
                var sw2 = Stopwatch.StartNew();
                while (first == null && sw2.ElapsedMilliseconds < 2000)
                {
                    lock (sync)
                    {
                        if (got.Count > 0)
                        {
                            first = got[0];
                        }
                    }

                    if (first == null)
                    {
                        Thread.Sleep(5);
                    }
                }

                src.Stop();
                Assert.NotNull(first);
                Assert.Equal(0L, first!.DeviceTimeUs);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
