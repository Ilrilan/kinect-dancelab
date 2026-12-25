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

}
}
