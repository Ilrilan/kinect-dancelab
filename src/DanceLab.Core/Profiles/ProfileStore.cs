using System;
using System.IO;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Хранилище профилей profiles.json (specs/player/trial-pre-game.md, S68, T67): публичный фасад.
    /// Load при любой неудаче (нет файла, ошибка чтения, повреждённый JSON, другая formatVersion,
    /// неверные типы) даёт Empty. Save пишет во временный файл и заменяет целевой. Чтение и разбор
    /// вынесены в ProfileStoreReader, запись — в ProfileStoreWriter (T111f8sb1).
    /// </summary>
    public static class ProfileStore
    {
        public const int FormatVersion = 1;

        /// <summary>Путь вида корень/data/profiles/profiles.json; корень — ближайший предок каталога сборки с DanceLab.sln, иначе сам каталог сборки.</summary>
        public static string DefaultPath { get; } = ComputeDefaultPath();

        /// <summary>Читает profiles.json. Профиль без id, name, createdUtc или lastUsedUtc пропускается; версия без поля или с нечисловым значением пропускается; currentId без профиля даёт CurrentId null.</summary>
        public static ProfileStoreState Load(string path)
        {
            return ProfileStoreReader.Load(path);
        }

        /// <summary>Пишет profiles.json: каталог создаётся, JSON во временный файл path + ".tmp" (UTF-8 без BOM), затем замена целевого — File.Replace, а если целевого нет, File.Move.</summary>
        public static void Save(string path, ProfileStoreState state)
        {
            ProfileStoreWriter.Save(path, state);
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
    }
}
