using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Настройка вида «Ракурсы эталона» (specs/player/trial-reference-views.md, Contract,
    /// S130): только для чтения, значение вне диапазона даёт умолчание.
    /// </summary>
    public sealed class AppearanceSettings
    {
        /// <summary>1 или 2 ракурса эталона (S130); другое число даёт 1.</summary>
        public int ViewCount { get; } = 1;

        /// <summary>Второй ракурс, код камеры «c01»..«c09»; другой код или null даёт «c03».</summary>
        public string SecondCamera { get; } = "c03";

        /// <summary>Умолчания: один ракурс, камера «c03».</summary>
        public AppearanceSettings() : this(1, "c03")
        {
        }

        /// <summary>Значения вне диапазона (viewCount не 1..2, secondCamera не «c01»..«c09») заменяются умолчаниями.</summary>
        public AppearanceSettings(int viewCount, string? secondCamera)
        {
            ViewCount = viewCount == 1 || viewCount == 2 ? viewCount : 1;
            SecondCamera = IsKnownCamera(secondCamera) ? secondCamera! : "c03";
        }

        /// <summary>Код камеры «c01»..«c09»: строчная «c» и двузначное число 01..09.</summary>
        private static bool IsKnownCamera(string? code)
        {
            return code != null
                && code.Length == 3
                && code[0] == 'c'
                && code[1] == '0'
                && code[2] >= '1'
                && code[2] <= '9';
        }
    }

    /// <summary>
    /// Хранилище настройки вида appearance.json, &lt;корень&gt;/data/settings/appearance.json
    /// (specs/player/trial-reference-views.md, Contract), по образцу SceneStore. Load при любой
    /// неудаче (нет файла, ошибка чтения, повреждённый JSON, другая formatVersion, неверные типы)
    /// даёт умолчания. Save пишет во временный файл и заменяет целевой. Неизвестные поля игнорируются.
    /// </summary>
    public static class AppearanceStore
    {
        public const int FormatVersion = 1;

        /// <summary>Путь вида корень/data/settings/appearance.json; корень — ближайший предок каталога сборки с DanceLab.sln, иначе сам каталог сборки.</summary>
        public static string DefaultPath { get; } = ComputeDefaultPath();

        /// <summary>Настройки записи: имена полей camelCase как в схеме, с отступами.</summary>
        private static readonly JsonSerializerOptions SaveOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };

        /// <summary>Читает appearance.json. Нет файла или любая неудача чтения — умолчания.</summary>
        public static AppearanceSettings Load(string path)
        {
            try
            {
                using var stream = File.OpenRead(path);
                using var doc = JsonDocument.Parse(stream);
                return Parse(doc.RootElement);
            }
            catch
            {
                return new AppearanceSettings();
            }
        }

        /// <summary>Пишет appearance.json: каталог создаётся, JSON во временный файл path + ".tmp" (UTF-8 без BOM), затем замена целевого — File.Replace, а если целевого нет, File.Move.</summary>
        public static void Save(string path, AppearanceSettings settings)
        {
            if (path == null)
            {
                throw new ArgumentNullException(nameof(path));
            }

            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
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
                JsonSerializer.Serialize(stream, ToDto(settings), SaveOptions);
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

        /// <summary>Разбор корня: formatVersion обязана быть числом FormatVersion, иначе файл даёт умолчания.</summary>
        private static AppearanceSettings Parse(JsonElement root)
        {
            if (root.ValueKind != JsonValueKind.Object)
            {
                throw new InvalidDataException("appearance.json: корень не объект.");
            }

            if (!root.TryGetProperty("formatVersion", out var versionEl)
                || versionEl.ValueKind != JsonValueKind.Number
                || versionEl.GetInt32() != FormatVersion)
            {
                throw new InvalidDataException("appearance.json: другая formatVersion.");
            }

            // Поля необязательны; неверный тип поля — исключение (весь файл даёт умолчания),
            // значение вне диапазона нормализует конструктор AppearanceSettings.
            int viewCount = 1;
            if (root.TryGetProperty("viewCount", out var viewEl))
            {
                if (viewEl.ValueKind != JsonValueKind.Number)
                {
                    throw new InvalidDataException("appearance.json: поле viewCount не число.");
                }

                viewCount = viewEl.GetInt32();
            }

            string? secondCamera = null;
            if (root.TryGetProperty("secondCamera", out var cameraEl))
            {
                if (cameraEl.ValueKind != JsonValueKind.String)
                {
                    throw new InvalidDataException("appearance.json: поле secondCamera не строка.");
                }

                secondCamera = cameraEl.GetString();
            }

            return new AppearanceSettings(viewCount, secondCamera);
        }

        private static StoreDto ToDto(AppearanceSettings settings)
        {
            return new StoreDto
            {
                FormatVersion = FormatVersion,
                ViewCount = settings.ViewCount,
                SecondCamera = settings.SecondCamera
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
            return Path.Combine(root, "data", "settings", "appearance.json");
        }

        private sealed class StoreDto
        {
            public int FormatVersion { get; set; }

            public int ViewCount { get; set; }

            public string SecondCamera { get; set; } = "";
        }
    }
}
