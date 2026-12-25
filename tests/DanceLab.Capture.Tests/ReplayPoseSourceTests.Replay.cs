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

}
}
