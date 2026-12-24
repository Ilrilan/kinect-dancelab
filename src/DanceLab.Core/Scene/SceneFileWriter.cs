using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DanceLab.Core.Scene
{
    /// <summary>
    /// Запись scene.json (задача T111f8sa4, выделено из SceneStore): каталог создаётся,
    /// JSON во временный файл path + ".tmp" (UTF-8 без BOM), затем замена целевого —
    /// File.Replace, а если целевого нет, File.Move. Неизвестные поля игнорируются;
    /// NaN пишется как null.
    /// </summary>
    internal static class SceneFileWriter
    {
        /// <summary>Настройки записи: имена полей camelCase как в схеме, с отступами, даты с точностью до секунды.</summary>
        private static readonly JsonSerializerOptions SaveOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true,
            Converters = { new UtcSecondsConverter() }
        };

        /// <summary>Пишет scene.json: каталог создаётся, JSON во временный файл path + ".tmp" (UTF-8 без BOM), затем замена целевого — File.Replace, а если целевого нет, File.Move.</summary>
        public static void Save(string path, SceneStoreState state)
        {
            if (path == null)
            {
                throw new ArgumentNullException(nameof(path));
            }

            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            var full = Path.GetFullPath(path);
            var directory = Path.GetDirectoryName(full);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var tmp = full + ".tmp";
            using (var stream = File.Create(tmp))
            {
                JsonSerializer.Serialize(stream, ToDto(state), SaveOptions);
            }

            if (File.Exists(full))
            {
                File.Replace(tmp, full, null);
            }
            else
            {
                File.Move(tmp, full);
            }
        }

        private static StoreDto ToDto(SceneStoreState state)
        {
            var versions = new List<SettingsDto>(state.Versions.Count);
            for (var i = 0; i < state.Versions.Count; i++)
            {
                versions.Add(SettingsDtoOf(state.Versions[i]));
            }

            return new StoreDto
            {
                FormatVersion = SceneStore.FormatVersion,
                Current = SettingsDtoOf(state.Current),
                Versions = versions
            };
        }

        private static SettingsDto SettingsDtoOf(SceneSettings settings)
        {
            return new SettingsDto
            {
                DiagonalIn = settings.DiagonalIn,
                Screen = settings.Screen == null
                    ? null
                    : new ScreenDto
                    {
                        CenterX = settings.Screen.Center.X,
                        CenterY = settings.Screen.Center.Y,
                        CenterZ = settings.Screen.Center.Z,
                        YawDeg = settings.Screen.YawDeg,
                        PitchDeg = settings.Screen.PitchDeg,
                        WidthM = settings.Screen.WidthM,
                        HeightM = settings.Screen.HeightM
                    },
                Floor = settings.Floor == null
                    ? null
                    : new FloorDto
                    {
                        SensorHeightM = settings.Floor.SensorHeightM,
                        PitchDeg = settings.Floor.PitchDeg,
                        RollDeg = settings.Floor.RollDeg
                    },
                FacingDeg = double.IsNaN(settings.FacingDeg) ? (double?)null : settings.FacingDeg,
                PlayerStart = settings.PlayerStart == null
                    ? null
                    : new VecDto { X = settings.PlayerStart.Value.X, Y = settings.PlayerStart.Value.Y, Z = settings.PlayerStart.Value.Z },
                CheckErrorM = double.IsNaN(settings.CheckErrorM) ? (double?)null : settings.CheckErrorM,
                CalibratedUtc = settings.CalibratedUtc,
                CheckedUtc = settings.CheckedUtc,
                Sensors = new List<string>(settings.Sensors),
                SensorHeightManualM = settings.SensorHeightManualM
            };
        }

        private sealed class StoreDto
        {
            public int FormatVersion { get; set; }

            public SettingsDto? Current { get; set; }

            public List<SettingsDto> Versions { get; set; } = new List<SettingsDto>();
        }

        private sealed class SettingsDto
        {
            public double DiagonalIn { get; set; }

            public ScreenDto? Screen { get; set; }

            public FloorDto? Floor { get; set; }

            public double? FacingDeg { get; set; }

            public VecDto? PlayerStart { get; set; }

            public double? CheckErrorM { get; set; }

            public DateTime? CalibratedUtc { get; set; }

            public DateTime? CheckedUtc { get; set; }

            public List<string> Sensors { get; set; } = new List<string>();

            public double? SensorHeightManualM { get; set; }
        }

        private sealed class ScreenDto
        {
            public double CenterX { get; set; }

            public double CenterY { get; set; }

            public double CenterZ { get; set; }

            public double YawDeg { get; set; }

            public double PitchDeg { get; set; }

            public double WidthM { get; set; }

            public double HeightM { get; set; }
        }

        private sealed class FloorDto
        {
            public double SensorHeightM { get; set; }

            public double PitchDeg { get; set; }

            public double RollDeg { get; set; }
        }

        private sealed class VecDto
        {
            public double X { get; set; }

            public double Y { get; set; }

            public double Z { get; set; }
        }

        /// <summary>Даты в виде yyyy-MM-ddTHH:mm:ssZ (UTC), как в scene.json.</summary>
        private sealed class UtcSecondsConverter : JsonConverter<DateTime>
        {
            public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                throw new NotSupportedException("Чтение идёт вручную через JsonDocument, конвертер нужен только для записи.");
            }

            public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
            {
                var utc = value.Kind == DateTimeKind.Utc ? value : value.ToUniversalTime();
                writer.WriteStringValue(utc.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture));
            }
        }
    }
}
