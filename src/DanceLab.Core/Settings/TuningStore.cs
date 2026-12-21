using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DanceLab.Core.Settings
{
    /// <summary>
    /// Хранилище настройки игры tuning.json, &lt;корень&gt;/data/settings/tuning.json
    /// (specs/player/trial-settings.md, Contract), по образцу AppearanceStore. Load при любой
    /// неудаче (нет файла, ошибка чтения, повреждённый JSON, другая formatVersion, holdSec не
    /// число, NaN/бесконечность или вне границ) даёт умолчание. Save создаёт каталог, пишет
    /// JSON во временный файл и заменяет целевой. Неизвестные поля игнорируются. Включатели
    /// способов (S156, T156) читаются и пишутся в том же файле camelCase (nod, shake, sideArm,
    /// foot, cursorHold, voice); отсутствующее поле читается как включённый — старые файлы и
    /// демонстрационный tuning-demo.json дают все способы включёнными. formatVersion не меняется.
    /// </summary>
    public static class TuningStore
    {
        public const int FormatVersion = 1;

        /// <summary>Путь вида корень/data/settings/tuning.json; корень — ближайший предок каталога сборки с DanceLab.sln, иначе сам каталог сборки.</summary>
        public static string DefaultPath { get; } = ComputeDefaultPath();

        /// <summary>Настройки записи: имена полей camelCase как в схеме, с отступами.</summary>
        private static readonly JsonSerializerOptions SaveOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };

        /// <summary>Читает tuning.json. Нет файла или любая неудача чтения — умолчание.</summary>
        public static TuningSettings Load(string path)
        {
            try
            {
                using var stream = File.OpenRead(path);
                using var doc = JsonDocument.Parse(stream);
                return Parse(doc.RootElement);
            }
            catch
            {
                return TuningSettings.Default;
            }
        }

        /// <summary>Пишет tuning.json: каталог создаётся, JSON во временный файл path + ".tmp" (UTF-8 без BOM, числа в инвариантной культуре), затем замена целевого — File.Replace, а если целевого нет, File.Move.</summary>
        public static void Save(string path, TuningSettings settings)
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

        /// <summary>Разбор корня: formatVersion обязана быть числом FormatVersion; holdSec обязан быть конечным числом в границах. Вне границ файл даёт умолчание, а не прижимание к границе.</summary>
        private static TuningSettings Parse(JsonElement root)
        {
            if (root.ValueKind != JsonValueKind.Object)
            {
                throw new InvalidDataException("tuning.json: корень не объект.");
            }

            if (!root.TryGetProperty("formatVersion", out var versionEl)
                || versionEl.ValueKind != JsonValueKind.Number
                || versionEl.GetInt32() != FormatVersion)
            {
                throw new InvalidDataException("tuning.json: другая formatVersion.");
            }

            if (!root.TryGetProperty("holdSec", out var holdEl)
                || holdEl.ValueKind != JsonValueKind.Number)
            {
                throw new InvalidDataException("tuning.json: holdSec не число.");
            }

            if (!holdEl.TryGetDouble(out var holdSec)
                || double.IsNaN(holdSec)
                || double.IsInfinity(holdSec)
                || holdSec < TuningSettings.MinHoldSec
                || holdSec > TuningSettings.MaxHoldSec)
            {
                throw new InvalidDataException("tuning.json: holdSec не конечное число в границах.");
            }

            // включатели способов (S156, T156): отсутствующее поле — включён (старые файлы и
            // демонстрационный tuning-demo.json читаются как все способы включены)
            return new TuningSettings(
                holdSec,
                BoolField(root, "nod"),
                BoolField(root, "shake"),
                BoolField(root, "sideArm"),
                BoolField(root, "foot"),
                BoolField(root, "cursorHold"),
                BoolField(root, "voice"));
        }

        /// <summary>Логическое поле включателя (S156, T156): нет поля — истина (умолчание
        /// «включен»); поле не true/false — файл повреждён, Load даёт умолчание целиком
        /// (та же строгость, что у holdSec).</summary>
        private static bool BoolField(JsonElement root, string name)
        {
            if (!root.TryGetProperty(name, out var element))
            {
                return true;
            }

            if (element.ValueKind != JsonValueKind.True && element.ValueKind != JsonValueKind.False)
            {
                throw new InvalidDataException("tuning.json: " + name + " не логическое поле.");
            }

            return element.GetBoolean();
        }

        private static StoreDto ToDto(TuningSettings settings)
        {
            return new StoreDto
            {
                FormatVersion = FormatVersion,
                HoldSec = settings.HoldSec,
                Nod = settings.Nod,
                Shake = settings.Shake,
                SideArm = settings.SideArm,
                Foot = settings.Foot,
                CursorHold = settings.CursorHold,
                Voice = settings.Voice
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
            return Path.Combine(root, "data", "settings", "tuning.json");
        }

        private sealed class StoreDto
        {
            public int FormatVersion { get; set; }

            public double HoldSec { get; set; }

            // включатели способов (S156, T156): имена полей даёт CamelCase — nod, shake,
            // sideArm, foot, cursorHold, voice
            public bool Nod { get; set; }

            public bool Shake { get; set; }

            public bool SideArm { get; set; }

            public bool Foot { get; set; }

            public bool CursorHold { get; set; }

            public bool Voice { get; set; }
        }
    }
}
