using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using Xunit;

namespace DanceLab.Capture.Tests
{

public partial class ReplayPoseSourceTests
{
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

}
}
