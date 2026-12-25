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

}
}
