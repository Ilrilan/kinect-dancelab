using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Xunit;

namespace DanceLab.Capture.Tests
{
    /// <summary>Тесты поверхности SkeletonFrameJson (T111f8sc2, вынесена из SkeletonRecordWriter).</summary>
    public class SkeletonFrameJsonTests
    {
        private static JsonDocument WriteFrame(SkeletonFrame frame)
        {
            var ms = new MemoryStream();
            using (var json = new Utf8JsonWriter(ms))
            {
                SkeletonFrameJson.Write(json, frame, 3);
            }

            ms.Position = 0;
            return JsonDocument.Parse(ms);
        }

        private static SkeletonFrame Frame(SceneInfo? scene = null, double? floorY = null)
        {
            var joints = new List<RawJoint>
            {
                new RawJoint("hip", 0.1, 0.2, 2.5, 0.9, "tracked"),
                new RawJoint("knee", 0.3, 0.4, 2.6),
            };
            var users = new List<TrackedUser> { new TrackedUser(7, joints) };
            return new SkeletonFrame(1000, 2000, users, scene, floorY);
        }

        [Fact]
        public void WritesNumbersUsersAndJoints()
        {
            using var doc = WriteFrame(Frame());
            var root = doc.RootElement;
            Assert.Equal("frame", root.GetProperty("kind").GetString());
            Assert.Equal(3, root.GetProperty("n").GetInt32());
            Assert.Equal(1000, root.GetProperty("deviceTimeUs").GetInt64());
            Assert.Equal(2000, root.GetProperty("hostTimeUtcTicks").GetInt64());
            var users = root.GetProperty("users");
            Assert.Equal(1, users.GetArrayLength());
            var user = users[0];
            Assert.Equal(7, user.GetProperty("id").GetInt32());
            var joints = user.GetProperty("joints");
            Assert.Equal(2, joints.GetArrayLength());
            var hip = joints[0];
            Assert.Equal("hip", hip.GetProperty("name").GetString());
            Assert.Equal(0.1, hip.GetProperty("x").GetDouble());
            Assert.Equal(2.5, hip.GetProperty("z").GetDouble());
            Assert.Equal(0.9, hip.GetProperty("conf").GetDouble());
            Assert.Equal("tracked", hip.GetProperty("state").GetString());
        }

        [Fact]
        public void OmitsOptionalJointFields()
        {
            var joints = new List<RawJoint> { new RawJoint("knee", 1, 2, 3) };
            var users = new List<TrackedUser> { new TrackedUser(1, joints) };
            using var doc = WriteFrame(new SkeletonFrame(1, 2, users));
            var joint = doc.RootElement.GetProperty("users")[0].GetProperty("joints")[0];
            Assert.False(joint.TryGetProperty("conf", out _));
            Assert.False(joint.TryGetProperty("state", out _));
        }

        [Fact]
        public void WritesSceneFloorPlane()
        {
            var scene = new SceneInfo(new[] { 0.0, 1.0, 0.0, -1.5 });
            using var doc = WriteFrame(Frame(scene));
            var sc = doc.RootElement.GetProperty("scene");
            var fp = sc.GetProperty("floorPlane");
            Assert.Equal(4, fp.GetArrayLength());
            Assert.Equal(-1.5, fp[3].GetDouble());
        }

        [Fact]
        public void MergesFloorYIntoSceneOther()
        {
            var other = new Dictionary<string, object> { ["h"] = 0.5 };
            var scene = new SceneInfo(null, other);
            using var doc = WriteFrame(Frame(scene, floorY: 1.25));
            var otherJson = doc.RootElement.GetProperty("scene").GetProperty("other");
            Assert.Equal(0.5, otherJson.GetProperty("h").GetDouble());
            Assert.Equal(1.25, otherJson.GetProperty("floorY").GetDouble());
        }

        [Fact]
        public void OmitsSceneWhenAbsent()
        {
            using var doc = WriteFrame(Frame());
            Assert.False(doc.RootElement.TryGetProperty("scene", out _));
        }
    }
}
