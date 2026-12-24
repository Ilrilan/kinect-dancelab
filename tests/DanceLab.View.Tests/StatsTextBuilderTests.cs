// T111f8sh1: проверка вынесенного построения текста статистики просмотрщика (tools/sensor_view).
// Без окна: FaceText и AppendUser чистые помощники над готовым кадром.

using System;
using System.Collections.Generic;
using System.Text;
using DanceLab.Capture;
using SensorView;
using Xunit;

namespace DanceLab.View.Tests
{
    public class StatsTextBuilderTests
    {
        private static TrackedUser User(params RawJoint[] joints)
        {
            return new TrackedUser(1, joints);
        }

        private static SceneInfo Scene(bool withFace, bool tracked = false)
        {
            var other = new Dictionary<string, object>();
            if (withFace)
            {
                other["faceTracked"] = tracked;
                other["faceYawDeg"] = 12.0;
            }

            return new SceneInfo(null, other);
        }

        [Fact]
        public void FaceText_NullOrEmptyFrame_ReturnsNullWithoutFace()
        {
            var ok = true;
            Assert.Null(StatsTextBuilder.FaceText(null, out ok));
            Assert.False(ok);

            var empty = new SkeletonFrame(0, 0, Array.Empty<TrackedUser>(), null);
            Assert.Null(StatsTextBuilder.FaceText(empty, out ok));
            Assert.False(ok);
        }

        [Fact]
        public void FaceText_NoUsersWithFaceTrackedMark_ReportsNoHuman()
        {
            var frame = new SkeletonFrame(0, 0, Array.Empty<TrackedUser>(), Scene(withFace: true));
            var text = StatsTextBuilder.FaceText(frame, out var ok);
            Assert.Equal("человека нет", text);
            Assert.False(ok);
        }

        [Fact]
        public void FaceText_NoUsersNoScene_ReturnsNull()
        {
            var frame = new SkeletonFrame(0, 0, Array.Empty<TrackedUser>(), null);
            var text = StatsTextBuilder.FaceText(frame, out var ok);
            Assert.Null(text);
            Assert.False(ok);
        }

        [Fact]
        public void FaceText_TrackedFace_ReportsYawAndOk()
        {
            var frame = new SkeletonFrame(0, 0, new[] { User(new RawJoint("Head", 0, 1.6, 1)) }, Scene(withFace: true, tracked: true));
            var text = StatsTextBuilder.FaceText(frame, out var ok);
            Assert.True(ok);
            Assert.Equal("ЛИЦО НАЙДЕНО, поворот головы 12 град", text);
        }

        [Fact]
        public void FaceText_UntrackedFace_FaceAbsentNotOk()
        {
            var frame = new SkeletonFrame(0, 0, new[] { User(new RawJoint("Head", 0, 1.6, 1)) }, Scene(withFace: true, tracked: false));
            var text = StatsTextBuilder.FaceText(frame, out var ok);
            Assert.False(ok);
            Assert.Equal("ЛИЦА НЕТ (спиной или боком)", text);
        }

        [Fact]
        public void FaceText_UserWithoutFaceData_ReturnsNull()
        {
            var frame = new SkeletonFrame(0, 0, new[] { User(new RawJoint("Head", 0, 1.6, 1)) }, Scene(withFace: false));
            var text = StatsTextBuilder.FaceText(frame, out var ok);
            Assert.Null(text);
            Assert.False(ok);
        }

        [Fact]
        public void AppendUser_SumsJointStatesAndShoulderLines()
        {
            var user = new TrackedUser(
                3,
                new[]
                {
                    new RawJoint("ShoulderLeft", 0.30, 1.40, 1.00, 0.9),
                    new RawJoint("ShoulderRight", -0.30, 1.40, 1.00),
                    new RawJoint("SpineBase", 0.0, 1.00, 1.20, 0.5, "inferred"),
                    new RawJoint("ElbowLeft", 0.50, 1.10, 1.00, 0.8, "reconstructed"),
                    new RawJoint("WristLeft", 0.60, 0.90, 1.00, 0.9, "not-tracked"),
                });
            var sb = new StringBuilder();
            StatsTextBuilder.AppendUser(sb, "kinect-sdk-2", user, null);
            var text = sb.ToString();
            Assert.Contains("  id 3, суставов: 2 надёжных, 1 достроено трекером, 1 достроено нами, 1 нет", text);
            Assert.Contains("  расстояние до таза: 1.20 м, смещение x 0.00 м", text);
            Assert.Contains("  по меткам плеч: ", text);
            Assert.Contains("  ширина плеч: 0.60 м", text);
            Assert.DoesNotContain("голова над полом", text);
        }

        [Fact]
        public void AppendUser_HeadAndConfidenceLines()
        {
            var user = new TrackedUser(4, new[] { new RawJoint("Head", 0.0, 1.60, 1.00, 0.4) });
            var sb = new StringBuilder();
            var floor = new[] { 0.0, 1.0, 0.0, -1.0 };
            StatsTextBuilder.AppendUser(sb, "kinect-sdk-2", user, floor);
            var text = sb.ToString();
            Assert.Contains("  id 4, суставов: 1 надёжных, 0 достроено трекером, 0 достроено нами, 0 нет", text);
            Assert.Contains("  уверенность в среднем: 0.40", text);
            Assert.Contains("  голова над полом: 0.60 м", text);
        }
    }
}
