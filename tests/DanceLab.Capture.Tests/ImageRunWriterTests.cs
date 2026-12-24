using System;
using System.IO;
using System.Linq;
using Xunit;

namespace DanceLab.Capture.Tests
{
    // T111f8sc6: тесты internal-писателя файлов прогона ImageRunWriter (вынесен из ImageRunRecorder).
    public class ImageRunWriterTests
    {
        private static RunHeader Header() =>
            new RunHeader("kinect-sdk-2", "2.0", null, new SensorInfo("s", null, null, null), DateTimeOffset.UtcNow, "depthcolor");

        private static string TempDir() => Path.Combine(Path.GetTempPath(), "capture-test-" + Guid.NewGuid().ToString("N"));

        [Fact]
        public void SaveWritesBinsTimesAndRunJson()
        {
            var d = new[] { FakePoseSource.MakeImage(0, 4, 2, "Depth16"), FakePoseSource.MakeImage(1, 4, 2, "Depth16"), FakePoseSource.MakeImage(2, 4, 2, "Depth16") };
            var c = new[] { FakePoseSource.MakeImage(0, 4, 2, "Bgra"), FakePoseSource.MakeImage(1, 4, 2, "Bgra") };
            var dir = TempDir();
            try
            {
                ImageRunWriter.Save(dir, Header(), d, c);
                Assert.Equal(3 * 4 * 2 * 2, new FileInfo(Path.Combine(dir, "depth.bin")).Length);
                Assert.Equal(2 * 4 * 2 * 4, new FileInfo(Path.Combine(dir, "color.bin")).Length);
                Assert.Equal(3, File.ReadAllLines(Path.Combine(dir, "depth.times.jsonl")).Length);
                Assert.Equal(2, File.ReadAllLines(Path.Combine(dir, "color.times.jsonl")).Length);
                Assert.True(File.Exists(Path.Combine(dir, "run.json")));
            }
            finally
            {
                if (Directory.Exists(dir))
                {
                    Directory.Delete(dir, true);
                }
            }
        }

        [Fact]
        public void BinContentIsConcatenatedFrameData()
        {
            var d = new[] { FakePoseSource.MakeImage(0, 4, 2, "Depth16"), FakePoseSource.MakeImage(1, 4, 2, "Depth16") };
            var dir = TempDir();
            try
            {
                ImageRunWriter.Save(dir, Header(), d, new ImageFrame[0]);
                var bytes = File.ReadAllBytes(Path.Combine(dir, "depth.bin"));
                Assert.Equal(d[0].Data, bytes.Take(16).ToArray());
                Assert.Equal(d[1].Data, bytes.Skip(16).Take(16).ToArray());
            }
            finally
            {
                if (Directory.Exists(dir))
                {
                    Directory.Delete(dir, true);
                }
            }
        }

        [Fact]
        public void TimesLinesCarryIndexAndTimestamps()
        {
            var d = new[] { FakePoseSource.MakeImage(0, 4, 2, "Depth16"), FakePoseSource.MakeImage(1, 4, 2, "Depth16") };
            var dir = TempDir();
            try
            {
                ImageRunWriter.Save(dir, Header(), d, new ImageFrame[0]);
                var lines = File.ReadAllLines(Path.Combine(dir, "depth.times.jsonl"));
                Assert.StartsWith("{\"n\":0,\"deviceTimeUs\":", lines[0]);
                Assert.StartsWith("{\"n\":1,\"deviceTimeUs\":", lines[1]);
                Assert.Contains("\"hostTimeUtcTicks\":", lines[0]);
            }
            finally
            {
                if (Directory.Exists(dir))
                {
                    Directory.Delete(dir, true);
                }
            }
        }

        [Fact]
        public void RunJsonCarriesFramesWithStreamInfo()
        {
            var d = new[] { FakePoseSource.MakeImage(0, 4, 2, "Depth16") };
            var c = new[] { FakePoseSource.MakeImage(0, 4, 2, "Bgra") };
            var dir = TempDir();
            try
            {
                ImageRunWriter.Save(dir, Header(), d, c);
                var run = File.ReadAllText(Path.Combine(dir, "run.json"));
                Assert.Contains("\"frames\"", run);
                Assert.Contains("\"depth\"", run);
                Assert.Contains("\"color\"", run);
                Assert.Contains("\"count\": 1", run);
                Assert.Contains("\"frameBytes\": 16", run);
                Assert.Contains("\"format\": \"Depth16\"", run);
                Assert.Contains("\"format\": \"Bgra\"", run);
            }
            finally
            {
                if (Directory.Exists(dir))
                {
                    Directory.Delete(dir, true);
                }
            }
        }

        [Fact]
        public void SaveOverwritesExistingFiles()
        {
            var dir = TempDir();
            try
            {
                ImageRunWriter.Save(dir, Header(), new[] { FakePoseSource.MakeImage(0, 4, 2, "Depth16") }, new ImageFrame[0]);
                ImageRunWriter.Save(dir, Header(), new ImageFrame[0], new ImageFrame[0]);
                Assert.Equal(0, new FileInfo(Path.Combine(dir, "depth.bin")).Length);
                Assert.Empty(File.ReadAllLines(Path.Combine(dir, "depth.times.jsonl")));
            }
            finally
            {
                if (Directory.Exists(dir))
                {
                    Directory.Delete(dir, true);
                }
            }
        }
    }
}
