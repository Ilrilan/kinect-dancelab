using System;
using System.Collections.Generic;
using System.IO;
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class SceneTests
    {
        /// <summary>Screen null и FacingDeg NaN читаются как null и NaN; NaN пишется как null.</summary>
        [Fact]
        public void Store_ScreenNullAndNan_WrittenAsNull()
        {
            var path = Path.Combine(_dir, "scene.json");

            SceneStore.Save(path, new SceneStoreState(SceneSettings.Empty, new SceneSettings[0]));
            var text = File.ReadAllText(path);
            Assert.Contains("\"facingDeg\": null", text, StringComparison.Ordinal);
            Assert.Contains("\"checkErrorM\": null", text, StringComparison.Ordinal);

            var loaded = SceneStore.Load(path);

            Assert.Null(loaded.Current.Screen);
            Assert.Null(loaded.Current.Floor);
            Assert.Null(loaded.Current.PlayerStart);
            Assert.Null(loaded.Current.CalibratedUtc);
            Assert.Null(loaded.Current.CheckedUtc);
            Assert.True(double.IsNaN(loaded.Current.FacingDeg), "FacingDeg не NaN");
            Assert.True(double.IsNaN(loaded.Current.CheckErrorM), "CheckErrorM не NaN");
            Assert.Equal(SceneSettings.DefaultDiagonalIn, loaded.Current.DiagonalIn);
            Assert.Single(loaded.Current.Sensors);
            Assert.Equal("kinect", loaded.Current.Sensors[0]);
            Assert.Empty(loaded.Versions);
        }

        [Fact]
        public void Store_UnknownField_IsIgnored()
        {
            var path = Path.Combine(_dir, "scene.json");
            File.WriteAllText(path, @"{
  ""formatVersion"": 1,
  ""extra"": true,
  ""current"": {
    ""diagonalIn"": 72,
    ""extraField"": 5
  },
  ""versions"": []
}");

            var loaded = SceneStore.Load(path);

            Assert.Equal(72.0, loaded.Current.DiagonalIn);
            Assert.Null(loaded.Current.Screen);
            Assert.Null(loaded.Current.Floor);
            Assert.True(double.IsNaN(loaded.Current.FacingDeg));
            Assert.Empty(loaded.Versions);
        }

        [Fact]
        public void Store_DamagedFile_GivesEmpty()
        {
            var empty = Path.Combine(_dir, "empty.json");
            var broken = Path.Combine(_dir, "broken.json");
            var otherVersion = Path.Combine(_dir, "version99.json");
            var noVersion = Path.Combine(_dir, "no-version.json");
            var currentNotObject = Path.Combine(_dir, "current-not-object.json");
            File.WriteAllText(empty, "");
            File.WriteAllText(broken, "{ это не json");
            File.WriteAllText(otherVersion, "{\"formatVersion\": 99, \"current\": null, \"versions\": []}");
            File.WriteAllText(noVersion, "{\"current\": {\"diagonalIn\": 70}, \"versions\": []}");
            File.WriteAllText(currentNotObject, "{\"formatVersion\": 1, \"current\": 5, \"versions\": []}");

            foreach (var path in new[] { empty, broken, otherVersion, noVersion, currentNotObject })
            {
                var loaded = SceneStore.Load(path);
                Assert.Null(loaded.Current.Screen);
                Assert.True(double.IsNaN(loaded.Current.FacingDeg));
                Assert.Empty(loaded.Versions);
            }
        }

        [Fact]
        public void Load_MissingFile_ReturnsEmpty()
        {
            var loaded = SceneStore.Load(Path.Combine(_dir, "missing.json"));

            Assert.Null(loaded.Current.Screen);
            Assert.True(double.IsNaN(loaded.Current.FacingDeg));
            Assert.Empty(loaded.Versions);
        }
    }
}
