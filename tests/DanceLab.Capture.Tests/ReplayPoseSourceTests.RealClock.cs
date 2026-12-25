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
        private static int Count(IReadOnlyList<SkeletonFrame> list, object sync)
        {
            lock (sync)
            {
                return list.Count;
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
