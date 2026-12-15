using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Хранилище профилей profiles.json (specs/player/trial-pre-game.md, S68, T67). Load при любой
    /// неудаче (нет файла, ошибка чтения, повреждённый JSON, другая formatVersion, неверные типы)
    /// даёт Empty. Save пишет во временный файл и заменяет целевой.
    /// </summary>
    public static class ProfileStore
    {
        public const int FormatVersion = 1;

        /// <summary>Путь вида корень/data/profiles/profiles.json; корень — ближайший предок каталога сборки с DanceLab.sln, иначе сам каталог сборки.</summary>
        public static string DefaultPath { get; } = ComputeDefaultPath();

        /// <summary>Настройки записи: имена полей camelCase как в схеме, с отступами, даты с точностью до секунды.</summary>
        private static readonly JsonSerializerOptions SaveOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true,
            Converters = { new UtcSecondsConverter() }
        };

        /// <summary>Читает profiles.json. Профиль без id, name, createdUtc или lastUsedUtc пропускается; версия без поля или с нечисловым значением пропускается; currentId без профиля даёт CurrentId null.</summary>
        public static ProfileStoreState Load(string path)
        {
            try
            {
                using var stream = File.OpenRead(path);
                using var doc = JsonDocument.Parse(stream);
                return Parse(doc.RootElement);
            }
            catch
            {
                return ProfileStoreState.Empty;
            }
        }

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

        /// <summary>Разбор корня: formatVersion обязана быть числом FormatVersion, profiles — массив, currentId — строка или null.</summary>
        private static ProfileStoreState Parse(JsonElement root)
        {
            if (root.ValueKind != JsonValueKind.Object)
            {
                throw new InvalidDataException("profiles.json: корень не объект.");
            }

            if (!root.TryGetProperty("formatVersion", out var versionEl)
                || versionEl.ValueKind != JsonValueKind.Number
                || versionEl.GetInt32() != FormatVersion)
            {
                throw new InvalidDataException("profiles.json: другая formatVersion.");
            }

            var profiles = new List<UserProfile>();
            if (root.TryGetProperty("profiles", out var profilesEl))
            {
                if (profilesEl.ValueKind != JsonValueKind.Array)
                {
                    throw new InvalidDataException("profiles.json: profiles не массив.");
                }

                foreach (var profileEl in profilesEl.EnumerateArray())
                {
                    var profile = ParseProfile(profileEl);
                    if (profile != null)
                    {
                        profiles.Add(profile);
                    }
                }
            }

            return new ProfileStoreState(profiles, CurrentIdOf(root));
        }

        private static string? CurrentIdOf(JsonElement root)
        {
            if (!root.TryGetProperty("currentId", out var el))
            {
                return null;
            }

            if (el.ValueKind == JsonValueKind.Null)
            {
                return null;
            }

            if (el.ValueKind != JsonValueKind.String)
            {
                throw new InvalidDataException("profiles.json: currentId не строка.");
            }

            return el.GetString();
        }

        /// <summary>Профиль из JSON: нет обязательного поля — null (пропускается), неверный тип поля — исключение (весь файл даёт Empty).</summary>
        private static UserProfile? ParseProfile(JsonElement el)
        {
            if (el.ValueKind != JsonValueKind.Object)
            {
                throw new InvalidDataException("profiles.json: элемент profiles не объект.");
            }

            if (!TryString(el, "id", out var id)
                || !TryString(el, "name", out var name)
                || !TryDate(el, "createdUtc", out var createdUtc)
                || !TryDate(el, "lastUsedUtc", out var lastUsedUtc))
            {
                return null;
            }

            var colorHex = TryString(el, "colorHex", out var color) ? color : "";

            DateTime? tutorialDoneUtc = null;
            if (el.TryGetProperty("tutorialDoneUtc", out var doneEl))
            {
                if (doneEl.ValueKind == JsonValueKind.Null)
                {
                    tutorialDoneUtc = null;
                }
                else if (doneEl.ValueKind == JsonValueKind.String)
                {
                    // Неверный формат: TryDate бросает исключение, Load гасит его в Empty.
                    TryDate(el, "tutorialDoneUtc", out var done);
                    tutorialDoneUtc = done;
                }
                else
                {
                    throw new InvalidDataException("profiles.json: tutorialDoneUtc не дата.");
                }
            }

            var versions = new List<BodyMeasures>();
            if (el.TryGetProperty("versions", out var versionsEl))
            {
                if (versionsEl.ValueKind != JsonValueKind.Array)
                {
                    throw new InvalidDataException("profiles.json: versions не массив.");
                }

                foreach (var versionEl in versionsEl.EnumerateArray())
                {
                    var measures = ParseVersion(versionEl);
                    if (measures != null)
                    {
                        versions.Add(measures);
                    }
                }
            }

            return RestoreProfile(id, name, colorHex, createdUtc, lastUsedUtc, versions, tutorialDoneUtc);
        }

        /// <summary>Семь чисел; поле отсутствует или с нечисловым значением — null (версия пропускается).</summary>
        private static BodyMeasures? ParseVersion(JsonElement el)
        {
            if (el.ValueKind != JsonValueKind.Object)
            {
                return null;
            }

            if (!TryNumber(el, "heightM", out var height)
                || !TryNumber(el, "shoulderM", out var shoulder)
                || !TryNumber(el, "hipM", out var hip)
                || !TryNumber(el, "armM", out var arm)
                || !TryNumber(el, "legM", out var leg)
                || !TryNumber(el, "torsoM", out var torso)
                || !TryNumber(el, "shoulderElevDeg", out var elevation))
            {
                return null;
            }

            return new BodyMeasures(height, shoulder, hip, arm, leg, torso, elevation);
        }

        /// <summary>Собирает профиль через публичную фабрику UserProfile.Restore: id из файла обязан переживать круг Save → Load; версии с невалидными мерками пропускаются.</summary>
        private static UserProfile RestoreProfile(string id, string name, string colorHex, DateTime createdUtc, DateTime lastUsedUtc, IReadOnlyList<BodyMeasures> versions, DateTime? tutorialDoneUtc)
        {
            var valid = new List<BodyMeasures>(versions.Count);
            for (var i = 0; i < versions.Count; i++)
            {
                if (versions[i].IsValid)
                {
                    valid.Add(versions[i]);
                }
            }

            return UserProfile.Restore(id, name, colorHex, createdUtc, lastUsedUtc, valid, tutorialDoneUtc);
        }

        /// <summary>Строка; поле отсутствует — false, поле не строка — исключение (неверные типы).</summary>
        private static bool TryString(JsonElement el, string name, out string value)
        {
            value = "";
            if (!el.TryGetProperty(name, out var prop))
            {
                return false;
            }

            if (prop.ValueKind != JsonValueKind.String)
            {
                throw new InvalidDataException("profiles.json: поле " + name + " не строка.");
            }

            value = prop.GetString()!;
            return true;
        }

        /// <summary>Дата ISO 8601, читается как UTC; поле отсутствует — false, неверный формат — исключение.</summary>
        private static bool TryDate(JsonElement el, string name, out DateTime value)
        {
            value = default;
            if (!TryString(el, name, out var raw))
            {
                return false;
            }

            value = DateTime.Parse(raw, CultureInfo.InvariantCulture,
                DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
            return true;
        }

        private static bool TryNumber(JsonElement el, string name, out double value)
        {
            value = 0.0;
            if (!el.TryGetProperty(name, out var prop))
            {
                return false;
            }

            if (prop.ValueKind != JsonValueKind.Number)
            {
                return false;
            }

            value = prop.GetDouble();
            return true;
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

            return new StoreDto { FormatVersion = FormatVersion, CurrentId = state.CurrentId, Profiles = profiles };
        }

        /// <summary>Ближайший предок каталога сборки с DanceLab.sln, иначе сам каталог сборки.</summary>
        private static string ComputeDefaultPath()
        {
            var dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "DanceLab.sln")))
            {
                dir = dir.Parent;
            }

            var root = dir == null ? AppDomain.CurrentDomain.BaseDirectory : dir.FullName;
            return Path.Combine(root, "data", "profiles", "profiles.json");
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
