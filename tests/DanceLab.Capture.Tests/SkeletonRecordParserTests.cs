using System;
using System.IO;
using Xunit;

namespace DanceLab.Capture.Tests
{
    /// <summary>Тесты поверхности SkeletonRecordParser (T111f8sc2, вынесен из SkeletonRecordReader).</summary>
    public class SkeletonRecordParserTests
    {
        private const string HeaderLine = "{\"kind\":\"header\",\"formatVersion\":1," +
            "\"tracker\":{\"id\":\"nuitrack\",\"version\":\"2026.1\",\"engine\":\"CNN_HPE\"}," +
            "\"sensor\":{\"id\":\"sensor-1\",\"serial\":\"ABC123\",\"depth\":{\"width\":512,\"height\":424,\"fps\":30,\"format\":\"Depth16\"}}," +
            "\"recordedAtUtc\":\"2026-11-16T20:00:00.000Z\",\"scenario\":\"static-front\",\"note\":\"probe\"}";

        private const string FrameLine = "{\"kind\":\"frame\",\"n\":0,\"deviceTimeUs\":1000,\"hostTimeUtcTicks\":2000," +
            "\"users\":[{\"id\":7,\"joints\":[{\"name\":\"hip\",\"x\":0.1,\"y\":0.2,\"z\":2.5,\"conf\":0.9,\"state\":\"tracked\"}]}," +
            "{\"id\":8,\"joints\":[]}]}";

        private const string FrameWithFloorLine = "{\"kind\":\"frame\",\"n\":1,\"deviceTimeUs\":1001,\"hostTimeUtcTicks\":2001," +
            "\"users\":[]," +
            "\"scene\":{\"floorPlane\":[0,1,0,-1.5],\"other\":{\"h\":0.5,\"floorY\":1.25}}}";

        [Fact]
        public void ParsesEveryHeaderField()
        {
            var h = SkeletonRecordParser.ParseHeader(HeaderLine);
            Assert.Equal("nuitrack", h.TrackerId);
            Assert.Equal("2026.1", h.TrackerVersion);
            Assert.Equal("CNN_HPE", h.Engine);
            Assert.Equal("sensor-1", h.Sensor.Id);
            Assert.Equal("ABC123", h.Sensor.Serial);
            Assert.NotNull(h.Sensor.Depth);
            Assert.Equal(512, h.Sensor.Depth!.Width);
            Assert.Equal(30.0, h.Sensor.Depth.Fps);
            Assert.Equal(new DateTimeOffset(2026, 11, 16, 20, 0, 0, TimeSpan.Zero), h.RecordedAtUtc);
            Assert.Equal("static-front", h.Scenario);
            Assert.Equal("probe", h.Note);
        }

        [Fact]
        public void RejectsNonHeaderFirstLine()
        {
            Assert.Throws<InvalidDataException>(() => SkeletonRecordParser.ParseHeader("{\"kind\":\"frame\"}"));
        }

        [Fact]
        public void RejectsUnsupportedVersion()
        {
            const string line = "{\"kind\":\"header\",\"formatVersion\":2,\"tracker\":{\"id\":\"t\",\"version\":\"1\"}," +
                "\"sensor\":{\"id\":\"s\"},\"recordedAtUtc\":\"2026-11-16T20:00:00.000Z\",\"scenario\":\"x\"}";
            Assert.Throws<InvalidDataException>(() => SkeletonRecordParser.ParseHeader(line));
        }

        [Fact]
        public void ParsesFrameUsersAndJoints()
        {
            var f = SkeletonRecordParser.ParseFrame(FrameLine);
            Assert.Equal(1000, f.DeviceTimeUs);
            Assert.Equal(2000, f.HostTimeUtcTicks);
            Assert.Equal(2, f.Users.Count);
            Assert.Equal(7, f.Users[0].Id);
            var hip = f.Users[0].Joints[0];
            Assert.Equal("hip", hip.Name);
            Assert.Equal(0.9, hip.Conf);
            Assert.Equal("tracked", hip.State);
            Assert.Empty(f.Users[1].Joints);
        }

        [Fact]
        public void ReadsFloorYFromSceneOther()
        {
            var f = SkeletonRecordParser.ParseFrame(FrameWithFloorLine);
            Assert.NotNull(f.Scene);
            Assert.Equal(new[] { 0.0, 1.0, 0.0, -1.5 }, f.Scene!.FloorPlane);
            Assert.Equal(1.25, f.FloorY);
            Assert.Equal(0.5, (double)f.Scene.Other!["h"]);
        }

        [Fact]
        public void FrameWithoutSceneHasNullSceneAndFloorY()
        {
            var f = SkeletonRecordParser.ParseFrame(FrameLine);
            Assert.Null(f.Scene);
            Assert.Null(f.FloorY);
        }
    }
}
