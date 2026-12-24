using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Запись profiles.json (вынесено из ProfileStore, задача T111f8sb1): Save пишет во временный
    /// файл и заменяет целевой.
    /// </summary>
    internal static class ProfileStoreWriter
    {
        /// <summary>Настройки записи: имена полей camelCase как в схеме, с отступами, даты с точностью до секунды.</summary>
        private static readonly JsonSerializerOptions SaveOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true,
            Converters = { new UtcSecondsConverter() }
        };

        /// <summary>Пишет profiles.json: каталог создаётся, JSON во временный файл path + ".tmp" (UTF-8 без BOM), затем замена целевого — File.Replace, а если целевого нет, File.Move.</summary>
        public static void Save(string path, ProfileStoreState state)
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

        private static StoreDto ToDto(ProfileStoreState state)
        {
            var profiles = new List<ProfileDto>(state.Profiles.Count);
            for (var i = 0; i < state.Profiles.Count; i++)
            {
                var profile = state.Profiles[i];
                var versions = new List<MeasuresDto>(profile.Versions.Count);
                for (var j = 0; j < profile.Versions.Count; j++)
                {
                    var measures = profile.Versions[j];
                    if (!measures.IsValid)
                    {
                        continue;
                    }

                    versions.Add(new MeasuresDto
                    {
                        HeightM = measures.HeightM,
                        ShoulderM = measures.ShoulderM,
                        HipM = measures.HipM,
                        ArmM = measures.ArmM,
                        LegM = measures.LegM,
                        TorsoM = measures.TorsoM,
                        ShoulderElevDeg = measures.ShoulderElevDeg
                    });
                }

                profiles.Add(new ProfileDto
                {
                    Id = profile.Id,
                    Name = profile.Name,
                    ColorHex = profile.ColorHex,
                    CreatedUtc = profile.CreatedUtc,
                    LastUsedUtc = profile.LastUsedUtc,
                    TutorialDoneUtc = profile.TutorialDoneUtc,
                    Versions = versions
                });
            }

            return new StoreDto { FormatVersion = ProfileStore.FormatVersion, CurrentId = state.CurrentId, Profiles = profiles };
        }

        private sealed class StoreDto
        {
            public int FormatVersion { get; set; }

            public string? CurrentId { get; set; }

            public List<ProfileDto> Profiles { get; set; } = new List<ProfileDto>();
        }

        private sealed class ProfileDto
        {
            public string Id { get; set; } = "";

            public string Name { get; set; } = "";

            public string ColorHex { get; set; } = "";

            public DateTime CreatedUtc { get; set; }

            public DateTime LastUsedUtc { get; set; }

            public DateTime? TutorialDoneUtc { get; set; }

            public List<MeasuresDto> Versions { get; set; } = new List<MeasuresDto>();
        }

        private sealed class MeasuresDto
        {
            public double HeightM { get; set; }

            public double ShoulderM { get; set; }

            public double HipM { get; set; }

            public double ArmM { get; set; }

            public double LegM { get; set; }

            public double TorsoM { get; set; }

            public double ShoulderElevDeg { get; set; }
        }

        /// <summary>Даты в виде yyyy-MM-ddTHH:mm:ssZ (UTC), как в схеме profiles.json.</summary>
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
