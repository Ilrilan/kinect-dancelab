using System;
using System.IO;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Хранилище профилей profiles.json (specs/player/pre-game.md, S68, T67): публичный фасад.
    /// Load при любой неудаче (нет файла, ошибка чтения, повреждённый JSON, другая formatVersion,
    /// неверные типы) даёт Empty. Save пишет во временный файл и заменяет целевой. Чтение и разбор
    /// вынесены в ProfileStoreReader, запись — в ProfileStoreWriter (T111f8sb1).
    /// </summary>
    public static class ProfileStore
    {
        public const int FormatVersion = 1;

        /// <summary>Имя переменной окружения: непустое значение задаёт корень данных для DefaultPath.</summary>
        public const string DataRootEnvironmentVariable = "DANCELAB_DATA_ROOT";

        /// <summary>Путь вида <корень данных>/profiles/profiles.json. Корень данных: непустая DANCELAB_DATA_ROOT, иначе data ближайшего предка каталога сборки с DanceLab.sln (или data самого каталога сборки). Вычисляется на чтение.</summary>
        public static string DefaultPath
        {
            get { return ComputeDefaultPath(); }
        }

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

        /// <summary>Корень данных: непустая DANCELAB_DATA_ROOT, иначе data ближайшего предка каталога сборки с DanceLab.sln (или data самого каталога сборки). Единственное место чтения переменной.</summary>
        private static string ComputeDataRoot()
        {
            var configured = Environment.GetEnvironmentVariable(DataRootEnvironmentVariable);
            if (!string.IsNullOrEmpty(configured))
            {
                return configured;
            }

            var dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "DanceLab.sln")))
            {
                dir = dir.Parent;
            }

            var root = dir == null ? AppDomain.CurrentDomain.BaseDirectory : dir.FullName;
            return Path.Combine(root, "data");
        }

        private static string ComputeDefaultPath()
        {
            return Path.Combine(ComputeDataRoot(), "profiles", "profiles.json");
        }
    }
}
