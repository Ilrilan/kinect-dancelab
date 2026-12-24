// T111f8sh3: проверка вынесенной логики воспроизведения записи (tools/sensor_view/ReplayController.cs).
// Без окна: WPF-элементы на STA-потоке (StaRunner). Без сенсора: запись пишется синтетическая,
// самой библиотекой захвата, во временный каталог; настоящие записи не используются.

using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Controls;
using DanceLab.Capture;
using DanceLab.View;
using SensorView;
using Xunit;

namespace DanceLab.View.Tests
{
    public class ReplayControllerTests
    {
        private static SkeletonFrame MakeFrame(int i)
        {
            var joints = new List<RawJoint>
            {
                new RawJoint("Head", 0.1 * i, 1.7, 2.5, 0.9, "tracked"),
                new RawJoint("WristLeft", -0.3, 1.2 + (0.001 * i), 2.4, null, "inferred"),
                new RawJoint("AnkleRight", 0.2, 0.1, 2.6, 0.5, null),
            };
            var scene = new SceneInfo(new double[] { 0, 0.98, 0.17, -1.2 }, new Dictionary<string, object> { { "tilt", 10.5 } });
            return new SkeletonFrame(1_000_000L * i, 637000000000000000L + (1_000_000L * i), new[] { new TrackedUser(7, joints) }, scene);
        }

        private static List<SkeletonFrame> Frames(params int[] indexes)
        {
            var frames = new List<SkeletonFrame>();
            foreach (var i in indexes)
            {
                frames.Add(MakeFrame(i));
            }

            return frames;
        }

        private static string WriteRecord(int frames)
        {
            var path = Path.Combine(Path.GetTempPath(), "svplay-replay-" + Guid.NewGuid().ToString("N") + ".jsonl");
            var header = new RunHeader(Topology.Kinect, "test", null, new SensorInfo("sensor-1", null, null, null), new DateTimeOffset(2026, 12, 24, 12, 0, 0, TimeSpan.Zero), "static-front", null);
            using (var fs = File.Create(path))
            using (var w = new SkeletonRecordWriter(fs, header))
            {
                for (var i = 0; i < frames; i++)
                {
                    w.Write(MakeFrame(i));
                }

                w.Complete();
            }

            return path;
        }

        private static (ReplayController Controller, TextBlock Status, TextBlock Stats, Button Start, ComboBox Tracker, List<double[]> Floors) MakeController(int tickStart)
        {
            var status = new TextBlock { Text = "" };
            var stats = new TextBlock { Text = "" };
            var start = new Button();
            var tracker = new ComboBox();
            var front = new SkeletonCanvas(ViewKind.Front, "Вид спереди");
            var top = new SkeletonCanvas(ViewKind.Top, "Вид сверху");
            var floors = new List<double[]>();
            var tick = tickStart;
            var controller = new ReplayController(front, top, status, stats, start, tracker, () => true, () => floors.Count > 0 ? floors[floors.Count - 1] : null, f => floors.Add(f), () => tick++);
            return (controller, status, stats, start, tracker, floors);
        }

        [Fact]
        public void FrameIndexAt_BeforeFirstBoundary_ReturnsZero()
        {
            var frames = Frames(0, 1, 2);
            Assert.Equal(0, ReplayController.FrameIndexAt(frames, 0.0));
            Assert.Equal(0, ReplayController.FrameIndexAt(frames, 0.5));
            Assert.Equal(0, ReplayController.FrameIndexAt(frames, 0.999));
        }

        [Fact]
        public void FrameIndexAt_AtBoundariesAndBeyond_ReturnsExactFrame()
        {
            var frames = Frames(0, 1, 2);
            Assert.Equal(1, ReplayController.FrameIndexAt(frames, 1.0));
            Assert.Equal(2, ReplayController.FrameIndexAt(frames, 2.0));
            Assert.Equal(2, ReplayController.FrameIndexAt(frames, 5.0));
            Assert.Equal(0, ReplayController.FrameIndexAt(Frames(0), 10.0));
        }

        [Fact]
        public void DurationSeconds_EqualsLastMinusFirst()
        {
            Assert.Equal(2.0, ReplayController.DurationSeconds(Frames(0, 1, 2)), 6);
            Assert.Equal(0.0, ReplayController.DurationSeconds(Frames(0)), 6);
        }

        [Fact]
        public void Load_ReadsSyntheticRecord_AndLocksUi()
        {
            StaRunner.Run(() =>
            {
                var path = WriteRecord(4);
                try
                {
                    var (c, status, _, start, tracker, _) = MakeController(0);
                    Assert.False(c.Active);
                    c.Load(path, 0);
                    Assert.True(c.Active);
                    Assert.False(start.IsEnabled);
                    Assert.False(tracker.IsEnabled);
                    Assert.StartsWith("Воспроизведение записи: ", status.Text);
                    Assert.Contains("(static-front)", status.Text);
                }
                finally
                {
                    File.Delete(path);
                }
            });
        }

        [Fact]
        public void Tick_ShowsStatsAndPublishesFloor()
        {
            StaRunner.Run(() =>
            {
                var path = WriteRecord(4);
                try
                {
                    var (c, _, stats, _, _, floors) = MakeController(0);
                    c.Load(path, 0);
                    c.Tick();
                    Assert.Single(floors);
                    var expected = new double[] { 0, 0.98, 0.17, -1.2 };
                    Assert.Equal(expected.Length, floors[0].Length);
                    for (var k = 0; k < expected.Length; k++)
                    {
                        Assert.True(Math.Abs(expected[k] - floors[0][k]) < 1e-9, "плоскость пола искажена");
                    }
                    Assert.Contains("ЗАПИСЬ: ", stats.Text);
                    Assert.Contains("Трекер: kinect-sdk-2", stats.Text);
                }
                finally
                {
                    File.Delete(path);
                }
            });
        }

        [Fact]
        public void Tick_SkipsStatsWhenTickNotMultipleOfThree()
        {
            StaRunner.Run(() =>
            {
                var path = WriteRecord(4);
                try
                {
                    var (c, _, stats, _, _, _) = MakeController(1);
                    c.Load(path, 0);
                    stats.Text = "нет";
                    c.Tick();
                    Assert.Equal("нет", stats.Text);
                }
                finally
                {
                    File.Delete(path);
                }
            });
        }
    }
}
