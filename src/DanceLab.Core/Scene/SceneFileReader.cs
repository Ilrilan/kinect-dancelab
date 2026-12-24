using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using static DanceLab.Core.Scene.SceneJson;

namespace DanceLab.Core.Scene
{
    /// <summary>
    /// Чтение scene.json (задача T111f8sa4, выделено из SceneStore). Load при любой неудаче
    /// (нет файла, ошибка чтения, повреждённый JSON, нет formatVersion, другая formatVersion,
    /// неверные типы) даёт Empty. Файл версии 1 читается без экрана и ошибки проверки
    /// (Screen null, CheckErrorM NaN, CalibratedUtc и CheckedUtc null — текущей версии и всех
    /// сохранённых).
    /// </summary>
    internal static class SceneFileReader
    {
        /// <summary>Читает scene.json. Текущие настройки без diagonalIn дают пустое состояние; NaN приходят как null.</summary>
        public static SceneStoreState Load(string path)
        {
            try
            {
                using var stream = File.OpenRead(path);
                using var doc = JsonDocument.Parse(stream);
                return Parse(doc.RootElement);
            }
            catch
            {
                return SceneStoreState.Empty;
            }
        }

        /// <summary>Разбор корня: formatVersion — число 1 или FormatVersion (2), current — объект или null, versions — массив.</summary>
        private static SceneStoreState Parse(JsonElement root)
        {
            if (root.ValueKind != JsonValueKind.Object)
            {
                throw new InvalidDataException("scene.json: корень не объект.");
            }

            if (!root.TryGetProperty("formatVersion", out var versionEl)
                || versionEl.ValueKind != JsonValueKind.Number)
            {
                throw new InvalidDataException("scene.json: нет formatVersion или не число.");
            }

            var fileVersion = versionEl.GetInt32();
            if (fileVersion != 1 && fileVersion != SceneStore.FormatVersion)
            {
                throw new InvalidDataException("scene.json: другая formatVersion.");
            }

            // Файл версии 1 (луч от плеча, S129): экран и ошибка проверки не читаются —
            // Screen null и CheckErrorM NaN в текущей версии и во всех сохранённых; дат
            // калибровки и проверки нет вместе с ними (замечание первого контура T110af3a).
            var legacyV1 = fileVersion == 1;

            var current = SceneSettings.Empty;
            if (root.TryGetProperty("current", out var currentEl)
                && currentEl.ValueKind != JsonValueKind.Null)
            {
                current = ParseSettings(currentEl, legacyV1);
            }

            var versions = new List<SceneSettings>();
            if (root.TryGetProperty("versions", out var versionsEl)
                && versionsEl.ValueKind != JsonValueKind.Null)
            {
                if (versionsEl.ValueKind != JsonValueKind.Array)
                {
                    throw new InvalidDataException("scene.json: versions не массив.");
                }

                foreach (var versionSettingsEl in versionsEl.EnumerateArray())
                {
                    versions.Add(ParseSettings(versionSettingsEl, legacyV1));
                }
            }

            return new SceneStoreState(current, versions);
        }

        /// <summary>Настройки из JSON: diagonalIn обязана быть числом, остальное необязательно; неверный тип поля — исключение (весь файл даёт Empty). legacyV1 — файл версии 1: экран, ошибка проверки и даты калибровки/проверки не читаются (экрана и проверки нет — дат быть не должно).</summary>
        private static SceneSettings ParseSettings(JsonElement el, bool legacyV1)
        {
            if (el.ValueKind != JsonValueKind.Object)
            {
                throw new InvalidDataException("scene.json: настройки не объект.");
            }

            if (!TryNumber(el, "diagonalIn", out var diagonalIn))
            {
                throw new InvalidDataException("scene.json: нет diagonalIn.");
            }

            var screen = legacyV1 ? null : OptionalObject(el, "screen", ParseScreen);
            var floor = OptionalObject(el, "floor", ParseFloor);
            var playerStart = ParseVec3OrNull(el, "playerStart");
            return new SceneSettings(
                diagonalIn,
                screen,
                floor,
                OptionalNumber(el, "facingDeg", double.NaN),
                playerStart,
                legacyV1 ? double.NaN : OptionalNumber(el, "checkErrorM", double.NaN),
                legacyV1 ? null : OptionalDate(el, "calibratedUtc"),
                legacyV1 ? null : OptionalDate(el, "checkedUtc"),
                ParseSensors(el),
                OptionalNullableNumber(el, "sensorHeightManualM"));
        }

        private static ScreenPlane ParseScreen(JsonElement el)
        {
            if (el.ValueKind != JsonValueKind.Object)
            {
                throw new InvalidDataException("scene.json: screen не объект.");
            }

            if (!TryNumber(el, "centerX", out var centerX)
                || !TryNumber(el, "centerY", out var centerY)
                || !TryNumber(el, "centerZ", out var centerZ)
                || !TryNumber(el, "yawDeg", out var yawDeg)
                || !TryNumber(el, "pitchDeg", out var pitchDeg)
                || !TryNumber(el, "widthM", out var widthM)
                || !TryNumber(el, "heightM", out var heightM))
            {
                throw new InvalidDataException("scene.json: у screen нет центра, углов или сторон.");
            }

            return new ScreenPlane(new Vec3(centerX, centerY, centerZ), yawDeg, pitchDeg, widthM, heightM);
        }

        private static FloorInfo ParseFloor(JsonElement el)
        {
            if (el.ValueKind != JsonValueKind.Object)
            {
                throw new InvalidDataException("scene.json: floor не объект.");
            }

            if (!TryNumber(el, "sensorHeightM", out var height)
                || !TryNumber(el, "pitchDeg", out var pitchDeg)
                || !TryNumber(el, "rollDeg", out var rollDeg))
            {
                throw new InvalidDataException("scene.json: у floor нет высоты или наклонов.");
            }

            return new FloorInfo(height, pitchDeg, rollDeg);
        }
    }
}
