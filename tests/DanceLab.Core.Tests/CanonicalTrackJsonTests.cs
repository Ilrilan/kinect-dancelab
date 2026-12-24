using System;
using System.IO;
using System.Text;
using DanceLab.Core.Canonical;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Тесты чтения canonical.json (T111f8sb4, дробление CanonicalTrack.cs): сущность
    /// CanonicalTrackJson — версия формата, обязательные поля кадра версии 2, пометки
    /// невалидных костей, значения по умолчанию для необязательных полей.
    /// </summary>
    public class CanonicalTrackJsonTests
    {
        private static string TempFile(string content)
        {
            var path = Path.Combine(Path.GetTempPath(), "dancelab-sb4-" + Guid.NewGuid().ToString("N") + ".json");
            File.WriteAllText(path, content, new UTF8Encoding(false));
            return path;
        }

        /// <summary>Полный кадр версии 2 без костей (все кости невалидны) с обязательными torso и head.</summary>
        private const string PlainFrame = @"
    { ""t"": 0.0,
      ""torso"": { ""lean"": 0.1, ""turn"": 0.2, ""roll"": 0.3, ""basis"": [1,0,0, 0,1,0, 0,0,1] },
      ""head"": { ""tilt"": 0.05 },
      ""root"": { ""forward"": 0.4, ""side"": -0.2, ""height"": 0.9, ""heading"": 0.7 } }";

        [Fact]
        public void LoadReadsTrackFieldsAndSortsFrames()
        {
            const string json = @"{
  ""formatVersion"": 2,
  ""sequence"": ""s"",
  ""video"": ""v.mp4"",
  ""fps"": 60,
  ""legLengthCm"": 71.3,
  ""frames"": [
    { ""t"": 0.5, ""torso"": { ""lean"": 1.0, ""turn"": 0.0, ""roll"": 0.0, ""basis"": [1,0,0, 0,1,0, 0,0,1] }, ""head"": { ""tilt"": 0.0 } }," + PlainFrame + @"
  ]
}";
            var path = TempFile(json);
            try
            {
                var track = CanonicalTrackJson.Load(path);
                Assert.Equal(60, track.Fps, 9);
                Assert.Equal(0.713, track.LegLengthM, 9);
                Assert.Equal("s", track.Sequence);
                Assert.Equal("v.mp4", track.Video);
                Assert.Equal(2, track.Frames.Count);
                // кадры отсортированы по времени независимо от порядка в файле
                Assert.Equal(0.0, track.Frames[0].TSec, 9);
                Assert.Equal(0.5, track.Frames[1].TSec, 9);
                Assert.Equal(0.7, track.Frames[0].HeadingRad, 9);
            }
            finally
            {
                File.Delete(path);
            }
        }

        /// <summary>Необязательные поля корня: fps по умолчанию 0, legLengthCm — 1 метр, sequence и video — null.</summary>
        [Fact]
        public void LoadAppliesDefaultsForMissingOptionalFields()
        {
            const string json = @"{
  ""formatVersion"": 2,
  ""frames"": [
    { ""t"": 0.0, ""torso"": { ""lean"": 0.0, ""turn"": 0.0, ""roll"": 0.0, ""basis"": [1,0,0, 0,1,0, 0,0,1] }, ""head"": { ""tilt"": 0.0 } }
  ]
}";
            var path = TempFile(json);
            try
            {
                var track = CanonicalTrackJson.Load(path);
                Assert.Equal(0, track.Fps, 9);
                Assert.Equal(1.0, track.LegLengthM, 9);
                Assert.Null(track.Sequence);
                Assert.Null(track.Video);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void LoadRejectsUnknownFormatVersion()
        {
            var path = TempFile("{ \"formatVersion\": 3, \"frames\": [] }");
            try
            {
                Assert.Throws<InvalidDataException>(() => CanonicalTrackJson.Load(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        /// <summary>Без массива frames и с пустым массивом — InvalidDataException.</summary>
        [Fact]
        public void LoadRejectsMissingOrEmptyFrames()
        {
            var missing = TempFile("{ \"formatVersion\": 2 }");
            try
            {
                Assert.Throws<InvalidDataException>(() => CanonicalTrackJson.Load(missing));
            }
            finally
            {
                File.Delete(missing);
            }

            var empty = TempFile("{ \"formatVersion\": 2, \"frames\": [] }");
            try
            {
                Assert.Throws<InvalidDataException>(() => CanonicalTrackJson.Load(empty));
            }
            finally
            {
                File.Delete(empty);
            }
        }

        /// <summary>Версия 2 требует в каждом кадре torso.roll и torso.basis (девять чисел).</summary>
        [Fact]
        public void LoadRequiresTorsoRollAndBasis()
        {
            const string noRoll = @"{
  ""formatVersion"": 2,
  ""frames"": [
    { ""t"": 0.0, ""torso"": { ""lean"": 0.0, ""turn"": 0.0, ""basis"": [1,0,0, 0,1,0, 0,0,1] }, ""head"": { ""tilt"": 0.0 } }
  ]
}";
            const string noBasis = @"{
  ""formatVersion"": 2,
  ""frames"": [
    { ""t"": 0.0, ""torso"": { ""lean"": 0.0, ""turn"": 0.0, ""roll"": 0.0 }, ""head"": { ""tilt"": 0.0 } }
  ]
}";
            const string shortBasis = @"{
  ""formatVersion"": 2,
  ""frames"": [
    { ""t"": 0.0, ""torso"": { ""lean"": 0.0, ""turn"": 0.0, ""roll"": 0.0, ""basis"": [1,0,0, 0,1,0] }, ""head"": { ""tilt"": 0.0 } }
  ]
}";
            foreach (var json in new[] { noRoll, noBasis, shortBasis })
            {
                var path = TempFile(json);
                try
                {
                    Assert.Throws<InvalidDataException>(() => CanonicalTrackJson.Load(path));
                }
                finally
                {
                    File.Delete(path);
                }
            }
        }

        /// <summary>Короткий вектор кости даёт кость с пометкой невалидной, остальные кости валидны (TryReadVec).</summary>
        [Fact]
        public void LoadMarksShortBoneVectorInvalid()
        {
            const string json = @"{
  ""formatVersion"": 2,
  ""frames"": [
    { ""t"": 0.0,
      ""bones"": { ""uArmL"": [0,0,1], ""uArmR"": [0,0] },
      ""torso"": { ""lean"": 0.0, ""turn"": 0.0, ""roll"": 0.0, ""basis"": [1,0,0, 0,1,0, 0,0,1] },
      ""head"": { ""tilt"": 0.0 } }
  ]
}";
            var path = TempFile(json);
            try
            {
                var frame = CanonicalTrackJson.Load(path).Frames[0];
                Assert.True(frame.BoneValid[0]);
                Assert.False(frame.BoneValid[1]);
                Assert.Equal(0.0, frame.Bones[0], 9);
                Assert.Equal(1.0, frame.Bones[2], 9);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
