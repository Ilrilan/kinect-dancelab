using System;
using System.IO;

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
    /// Чтение — SceneFileReader, запись — SceneFileWriter, доступники JSON — SceneJson
    /// (T111f8sa4); Load и Save здесь только делегируют, публичная поверхность прежняя.
    /// </summary>
    public static class SceneStore
    {
        /// <summary>Версия 2: луч указания (S129) — прежние файлы с лучом от плеча экран не несут.</summary>
        public const int FormatVersion = 2;

        /// <summary>Путь вида корень/data/scene/scene.json; корень — ближайший предок каталога сборки с DanceLab.sln, иначе сам каталог сборки.</summary>
        public static string DefaultPath { get; } = ComputeDefaultPath();

        /// <summary>Читает scene.json. Текущие настройки без diagonalIn дают пустое состояние; NaN приходят как null.</summary>
        public static SceneStoreState Load(string path)
        {
            return SceneFileReader.Load(path);
        }

        /// <summary>Пишет scene.json: каталог создаётся, JSON во временный файл path + ".tmp" (UTF-8 без BOM), затем замена целевого — File.Replace, а если целевого нет, File.Move.</summary>
        public static void Save(string path, SceneStoreState state)
        {
            SceneFileWriter.Save(path, state);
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
    }
}
