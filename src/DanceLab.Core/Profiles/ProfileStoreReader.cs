using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Чтение и разбор profiles.json (вынесено из ProfileStore, задача T111f8sb1). Load при любой
    /// неудаче (нет файла, ошибка чтения, повреждённый JSON, другая formatVersion, неверные типы)
    /// даёт Empty.
    /// </summary>
    internal static class ProfileStoreReader
    {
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

        /// <summary>Разбор корня: formatVersion обязана быть числом FormatVersion, profiles — массив, currentId — строка или null.</summary>
        public static ProfileStoreState Parse(JsonElement root)
        {
            if (root.ValueKind != JsonValueKind.Object)
            {
                throw new InvalidDataException("profiles.json: корень не объект.");
            }

            if (!root.TryGetProperty("formatVersion", out var versionEl)
                || versionEl.ValueKind != JsonValueKind.Number
                || versionEl.GetInt32() != ProfileStore.FormatVersion)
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
    }
}
