using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DanceLab.Core.Scene
{
    /// <summary>
    /// Хранилище сцены scene.json (specs/player/trial-scene.md, Contract, S110;
    /// trial-scene-change.md, Contract, S129), по образцу ProfileStore.
    /// Load при любой неудаче (нет файла, ошибка чтения, повреждённый JSON, нет formatVersion,
    /// другая formatVersion, неверные типы) даёт Empty. Файл версии 1 читается без экрана и
    /// ошибки проверки (Screen null, CheckErrorM NaN, CalibratedUtc и CheckedUtc null —
    /// текущей версии и всех сохранённых).
    /// Save пишет во временный файл и заменяет целевой.
    /// Неизвестные поля игнорируются; NaN пишется как null.
    /// </summary>
    public static class SceneStore
    {
        /// <summary>Версия 2: луч указания (S129) — прежние файлы с лучом от плеча экран не несут.</summary>
        public const int FormatVersion = 2;

        /// <summary>Путь вида корень/data/scene/scene.json; корень — ближайший предок каталога сборки с DanceLab.sln, иначе сам каталог сборки.</summary>
        public static string DefaultPath { get; } = ComputeDefaultPath();

        /// <summary>Настройки записи: имена полей camelCase как в схеме, с отступами, даты с точностью до секунды.</summary>
        private static readonly JsonSerializerOptions SaveOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true,
            Converters = { new UtcSecondsConverter() }
        };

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
            if (fileVersion != 1 && fileVersion != FormatVersion)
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

        /// <summary>Точка {x, y, z}; поле отсутствует или null — null.</summary>
        private static Vec3? ParseVec3OrNull(JsonElement el, string name)
        {
            if (!el.TryGetProperty(name, out var prop) || prop.ValueKind == JsonValueKind.Null)
            {
                return null;
            }

            if (prop.ValueKind != JsonValueKind.Object)
            {
                throw new InvalidDataException("scene.json: поле " + name + " не объект.");
            }

            if (!TryNumber(prop, "x", out var x)
                || !TryNumber(prop, "y", out var y)
                || !TryNumber(prop, "z", out var z))
            {
                throw new InvalidDataException("scene.json: у поля " + name + " нет x, y, z.");
            }

            return new Vec3(x, y, z);
        }

        /// <summary>Число или null (null — запасное значение, для NaN); поле другого вида — исключение.</summary>
        private static double OptionalNumber(JsonElement el, string name, double fallback)
        {
            if (!el.TryGetProperty(name, out var prop) || prop.ValueKind == JsonValueKind.Null)
            {
                return fallback;
            }

            if (prop.ValueKind != JsonValueKind.Number)
            {
                throw new InvalidDataException("scene.json: поле " + name + " не число.");
            }

            return prop.GetDouble();
        }

        /// <summary>Необязательное число с «нет»: поле отсутствует или null — null (S133:
        /// внесённой высоты нет), число — значение, другой вид — исключение.</summary>
        private static double? OptionalNullableNumber(JsonElement el, string name)
        {
            if (!el.TryGetProperty(name, out var prop) || prop.ValueKind == JsonValueKind.Null)
            {
                return null;
            }

            if (prop.ValueKind != JsonValueKind.Number)
            {
                throw new InvalidDataException("scene.json: поле " + name + " не число.");
            }

            return prop.GetDouble();
        }

        /// <summary>Объектный элемент: поле отсутствует или null — null, объект — разбор, другое — исключение.</summary>
        private static T? OptionalObject<T>(JsonElement el, string name, Func<JsonElement, T> parse)
            where T : class
        {
            if (!el.TryGetProperty(name, out var prop) || prop.ValueKind == JsonValueKind.Null)
            {
                return null;
            }

            return parse(prop);
        }

        /// <summary>Дата ISO 8601 в UTC; поле отсутствует или null — null, неверный вид — исключение.</summary>
        private static DateTime? OptionalDate(JsonElement el, string name)
        {
            if (!el.TryGetProperty(name, out var prop) || prop.ValueKind == JsonValueKind.Null)
            {
                return null;
            }

            if (prop.ValueKind != JsonValueKind.String)
            {
                throw new InvalidDataException("scene.json: поле " + name + " не дата.");
            }

            return DateTime.Parse(prop.GetString()!, CultureInfo.InvariantCulture,
                DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
        }

        /// <summary>Список имён сенсоров; поле отсутствует или null — null (даст стандартный «kinect»), элемент не строка — исключение.</summary>
        private static List<string>? ParseSensors(JsonElement el)
        {
            if (!el.TryGetProperty("sensors", out var prop) || prop.ValueKind == JsonValueKind.Null)
            {
                return null;
            }

            if (prop.ValueKind != JsonValueKind.Array)
            {
                throw new InvalidDataException("scene.json: sensors не массив.");
            }

            var sensors = new List<string>();
            foreach (var sensorEl in prop.EnumerateArray())
            {
                if (sensorEl.ValueKind != JsonValueKind.String)
                {
                    throw new InvalidDataException("scene.json: имя сенсора не строка.");
                }

                sensors.Add(sensorEl.GetString()!);
            }

            return sensors;
        }

        /// <summary>Число; поле отсутствует — false, поле есть, но не число — исключение (неверный тип).</summary>
        private static bool TryNumber(JsonElement el, string name, out double value)
        {
            value = 0.0;
            if (!el.TryGetProperty(name, out var prop))
            {
                return false;
            }

            if (prop.ValueKind != JsonValueKind.Number)
            {
                throw new InvalidDataException("scene.json: поле " + name + " не число.");
            }

            value = prop.GetDouble();
            return true;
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
                FormatVersion = FormatVersion,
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

        /// <summary>Ближайший предок каталога сборки с DanceLab.sln, иначе сам каталог сборки.</summary>
        private static string ComputeDefaultPath()
        {
            var dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "DanceLab.sln")))
            {
                dir = dir.Parent;
            }

            var root = dir == null ? AppDomain.CurrentDomain.BaseDirectory : dir.FullName;
            return Path.Combine(root, "data", "scene", "scene.json");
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
