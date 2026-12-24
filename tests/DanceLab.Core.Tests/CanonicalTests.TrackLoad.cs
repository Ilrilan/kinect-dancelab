using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DanceLab.Core.Canonical;
using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class CanonicalTests
    {
        private static string TempFile(string content)
        {
            var path = Path.Combine(Path.GetTempPath(), "dancelab-t2-" + Guid.NewGuid().ToString("N") + ".json");
            File.WriteAllText(path, content, new UTF8Encoding(false));
            return path;
        }

        [Fact]
        public void TrackSampleInterpolatesLinearly()
        {
            const string json = @"{
  ""formatVersion"": 2,
  ""sequence"": ""s"",
  ""video"": ""v.mp4"",
  ""fps"": 60,
  ""frameCount"": 2,
  ""legLengthCm"": 71.3,
  ""frames"": [
    { ""t"": 0.0,
      ""bones"": { ""uArmL"": [0,0,1], ""uArmR"": [0,0,1], ""lArmL"": [0,0,1], ""lArmR"": [0,0,1], ""thighL"": [0,1,0], ""thighR"": [0,1,0], ""shinL"": [0,1,0], ""shinR"": [0,1,0] },
      ""torso"": { ""lean"": 0.0, ""turn"": 0.0, ""roll"": 0, ""basis"": [1,0,0, 0,1,0, 0,0,1] }, ""head"": { ""tilt"": 0.0 },
      ""root"": { ""forward"": 0.0, ""side"": 0.0, ""height"": 0.9, ""heading"": 0.0 } },
    { ""t"": 0.5,
      ""bones"": { ""uArmL"": [1,0,0], ""uArmR"": [0,0,1], ""lArmL"": [0,0,1], ""lArmR"": [0,0,1], ""thighL"": [0,1,0], ""thighR"": [0,1,0], ""shinL"": [0,1,0], ""shinR"": [0,1,0] },
      ""torso"": { ""lean"": 0.5, ""turn"": 0.2, ""roll"": 0, ""basis"": [1,0,0, 0,1,0, 0,0,1] }, ""head"": { ""tilt"": 0.1 },
      ""root"": { ""forward"": 1.0, ""side"": -1.0, ""height"": 0.8, ""heading"": 1.0 } }
  ]
}";
            var path = TempFile(json);
            try
            {
                var track = CanonicalTrack.Load(path);
                Assert.Equal(60, track.Fps, 9);
                Assert.Equal(0.713, track.LegLengthM, 9);
                Assert.Equal(2, track.Frames.Count);
                Assert.Equal("s", track.Sequence);
                Assert.Equal("v.mp4", track.Video);

                var mid = track.Sample(0.25);
                Assert.Equal(0.25, mid.TSec, 9);
                Assert.Equal(0.25, mid.TorsoLeanRad, 9);
                Assert.Equal(0.1, mid.TorsoTurnRad, 9);
                Assert.Equal(0.05, mid.HeadTiltRad, 9);
                Assert.Equal(0.5, mid.RootForward, 9);
                Assert.Equal(-0.5, mid.RootSide, 9);
                Assert.Equal(0.85, mid.RootHeight, 9);
                Assert.Equal(0.5, mid.HeadingRad, 9);
                var b = mid.Bone("uArmL")!.Value;
                Assert.Equal(1.0 / Math.Sqrt(2), b.X, 9);
                Assert.Equal(0.0, b.Y, 9);
                Assert.Equal(1.0 / Math.Sqrt(2), b.Z, 9);
                Assert.True(mid.BoneValid[0]);

                // вне диапазона — зажим на крайние кадры
                Assert.Equal(0.0, track.Sample(-1.0).TorsoLeanRad, 9);
                Assert.Equal(0.5, track.Sample(10.0).TorsoLeanRad, 9);
                Assert.Equal(-1.0, track.Sample(10.0).RootSide, 9);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void TrackLoadRejectsUnknownFormatVersion()
        {
            var path = TempFile("{ \"formatVersion\": 3, \"frames\": [] }");
            try
            {
                Assert.Throws<InvalidDataException>(() => CanonicalTrack.Load(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        /// <summary>Формат версии 1 (без torso.roll и torso.basis) загрузчиком версии 2 отклоняется.</summary>
        [Fact]
        public void TrackLoadRejectsFormatVersion1()
        {
            var path = TempFile("{ \"formatVersion\": 1, \"frames\": [] }");
            try
            {
                Assert.Throws<InvalidDataException>(() => CanonicalTrack.Load(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        /// <summary>Версия 2 без torso.basis в кадре — InvalidDataException.</summary>
        [Fact]
        public void TrackLoadRejectsMissingTorsoBasis()
        {
            const string json = @"{
  ""formatVersion"": 2,
  ""frames"": [
    { ""t"": 0.0, ""torso"": { ""lean"": 0.0, ""turn"": 0.0, ""roll"": 0.0 }, ""head"": { ""tilt"": 0.0 } }
  ]
}";
            var path = TempFile(json);
            try
            {
                Assert.Throws<InvalidDataException>(() => CanonicalTrack.Load(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        /// <summary>Версия 2 без torso.roll в кадре — InvalidDataException.</summary>
        [Fact]
        public void TrackLoadRejectsMissingTorsoRoll()
        {
            const string json = @"{
  ""formatVersion"": 2,
  ""frames"": [
    { ""t"": 0.0, ""torso"": { ""lean"": 0.0, ""turn"": 0.0, ""basis"": [1,0,0, 0,1,0, 0,0,1] }, ""head"": { ""tilt"": 0.0 } }
  ]
}";
            var path = TempFile(json);
            try
            {
                Assert.Throws<InvalidDataException>(() => CanonicalTrack.Load(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        /// <summary>Загруженный кадр версии 2 несёт torso.roll и torso.basis (девять чисел, значения сохраняются).</summary>
        [Fact]
        public void TrackLoadKeepsTorsoRollAndBasis()
        {
            const string json = @"{
  ""formatVersion"": 2,
  ""frames"": [
    { ""t"": 0.0, ""torso"": { ""lean"": 0.1, ""turn"": 0.2, ""roll"": 0.3, ""basis"": [0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9] }, ""head"": { ""tilt"": 0.0 } }
  ]
}";
            var path = TempFile(json);
            try
            {
                var frame = CanonicalTrack.Load(path).Frames[0];
                Assert.Equal(0.3, frame.TorsoRollRad, 9);
                Assert.True(frame.HasTorsoBasis);
                Assert.NotNull(frame.TorsoBasis);
                Assert.Equal(9, frame.TorsoBasis!.Length);
                for (var i = 0; i < 9; i++)
                {
                    Assert.Equal(0.1 * (i + 1), frame.TorsoBasis[i], 9);
                }
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
