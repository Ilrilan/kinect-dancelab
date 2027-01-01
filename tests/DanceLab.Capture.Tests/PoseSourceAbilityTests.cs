using System;
using System.Collections.Generic;
using System.IO;
using DanceLab.Capture.Kinect;
using Xunit;

namespace DanceLab.Capture.Tests
{
    /// <summary>
    /// Способности источника позы (T112s-a3): источник с умением отвечает на интерфейс-способность,
    /// источник без умения не отвечает. Так же их спрашивают PlayerSession (лицо) и окно (длительность записи).
    /// </summary>
    public class PoseSourceAbilityTests
    {
        [Fact]
        public void SourceWithAbility_AnswersCapabilityInterface()
        {
            // Kinect: умение лица объявлено на типе (конструктор требует живой сенсор, экземпляр не строится).
            Assert.Contains(typeof(IFaceBodyIdSource), typeof(KinectPoseSource).GetInterfaces());

            // Запись: умение длительности отвечает и на экземпляре, длительность по тестовой записи 0,8 с.
            var path = WriteRecordFile(MakeFrames());
            try
            {
                using IPoseSource source = new ReplayPoseSource(path, manualClock: true);
                var recording = Assert.IsAssignableFrom<IRecordDurationSource>(source);
                Assert.Equal(0.8, recording.DurationSec, 5);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void SourceWithoutAbility_DoesNotAnswerCapabilityInterfaces()
        {
            // Заглушка без умений: ни лицо, ни длительность (в игре так же отвечают Nuitrack и запись про лицо).
            using IPoseSource source = new FakePoseSource(new SensorInfo("fake", null, null, null));
            Assert.False(source is IFaceBodyIdSource);
            Assert.False(source is IRecordDurationSource);
        }

        /// <summary>Заголовок тестовой записи.</summary>
        private static RunHeader Header() => new RunHeader(
            "kinect-sdk-2",
            "2026.1",
            "CNN_HPE",
            new SensorInfo("sensor-1", "ABC123", new FrameSize(512, 424, 30, "Depth16"), new FrameSize(1920, 1080, 30, "Bgra")),
            new DateTimeOffset(2026, 12, 19, 17, 0, 0, TimeSpan.Zero),
            "replay",
            "запись для проверки способностей источника");

        /// <summary>Три кадра с шагом 0,4 с: длительность записи 0,8 с.</summary>
        private static List<SkeletonFrame> MakeFrames()
        {
            var frames = new List<SkeletonFrame>();
            for (var i = 0; i < 3; i++)
            {
                var joints = new List<RawJoint> { new RawJoint("Head", 0.1, 1.7, 2.5, 0.9, "tracked") };
                frames.Add(new SkeletonFrame(400000L * i, 637000000000000000L + (400000L * i), new[] { new TrackedUser(7, joints) }, null));
            }

            return frames;
        }

        private static string WriteRecordFile(List<SkeletonFrame> frames)
        {
            var path = Path.Combine(Path.GetTempPath(), "ability-test-" + Guid.NewGuid().ToString("N") + ".jsonl");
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
