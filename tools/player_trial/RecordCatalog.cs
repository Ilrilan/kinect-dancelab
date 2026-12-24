// T111f8sd2: фасад каталога с прежней публичной и внутренней поверхностью (правило размеров
// файлов): имена и сигнатуры членов не менялись, тела обёрток делегируют вынесенным типам
// RecordEntry, GenreLabels, RecordOrder, RecordSetReader, RecordTrackLoader.

using System;
using System.Collections.Generic;
using System.IO;
using DanceLab.Core.Canonical;

namespace PlayerTrial
{
    /// <summary>
    /// Каталог записей по файлу набора (specs/player/trial-pre-game.md, S65, T64): порядок стилей,
    /// русские названия, загрузка строк набора и подгрузка эталонов с показателями по требованию.
    /// Изолированные части вынесены в свои типы (T111f8sd2); здесь прежняя поверхность.
    /// </summary>
    internal static class RecordCatalog
    {
        /// <summary>Порядок стилей в списке фиксированный, не алфавитный (LA-стиль после Крампа;
        /// девять стилей полных танцев после Хауса, specs/player/trial-labels.md, раздел 2).</summary>
        public static readonly string[] GenreOrder = GenreLabels.Order;

        /// <summary>Название стиля по коду; неизвестный код показывается как есть.</summary>
        public static string GenreName(string genreCode)
        {
            return GenreLabels.Name(genreCode);
        }

        /// <summary>
        /// Читает файл набора (строки: имя, жанр, уровень basic/advanced/full, номер типа m0, источник
        /// smpl/coco; пустые и с # пропускаются; после источника — токен music=&lt;путь&gt; и название песни,
        /// specs/player/trial-catalog.md, раздел 1) и возвращает записи в порядке каталога: по GenreOrder,
        /// внутри стиля класс (basic, потом advanced, потом full), по номеру типа как число, по номеру
        /// танцора как число, при равенстве по имени. Файла нет — FileNotFoundException вызывающему.
        /// </summary>
        public static List<RecordEntry> Load(string setPath)
        {
            var entries = RecordSetReader.Read(setPath);
            entries.Sort(RecordOrder.Compare);
            return entries;
        }

        /// <summary>
        /// Каталог для игры (specs/player/trial-catalog.md, S1): все файлы game-catalog*.txt каталога
        /// specs/player по алфавиту, записи объединяются и сортируются порядком каталога.
        /// Ни одного файла — пустой список. Задан dataRoot — записи читают эталон и видео от него
        /// (герметичные тесты без датасета машины); не задан — как раньше, от RepoRoot.
        /// </summary>
        public static List<RecordEntry> LoadGame(string specsPlayerDir, string? dataRoot = null)
        {
            var entries = new List<RecordEntry>();
            if (!Directory.Exists(specsPlayerDir))
            {
                return entries;
            }

            var files = Directory.GetFiles(specsPlayerDir, "game-catalog*.txt");
            Array.Sort(files, StringComparer.Ordinal);
            foreach (var file in files)
            {
                entries.AddRange(Load(file));
            }

            if (dataRoot != null)
            {
                foreach (var entry in entries)
                {
                    entry.Root = dataRoot;
                }
            }

            entries.Sort(RecordOrder.Compare);
            return entries;
        }

        /// <summary>
        /// Подгружает эталоны data/derived/trial/&lt;Seq&gt;.canonical.json и считает показатели;
        /// запись с уже прочитанным эталоном пропускается. Нет файла или JSON повреждён:
        /// Track и Stats остаются null, исключение наружу не идёт.
        /// </summary>
        public static void EnsureStats(List<RecordEntry> entries)
        {
            EnsureStats(entries, RepoRoot());
        }

        internal static void EnsureStats(List<RecordEntry> entries, string root)
        {
            RecordTrackLoader.EnsureStats(entries, root);
        }

        /// <summary>
        /// Показатели из готовой таблицы (specs/player/trial-catalog.md, S6): запись со строкой
        /// таблицы получает Stats из таблицы, эталон за ней не читается; записи без строки
        /// не трогаются — с диска здесь не читается ничего, показатели посчитает ленивое
        /// свойство RecordEntry.Stats при первом обращении.
        /// </summary>
        internal static void EnsureStats(List<RecordEntry> entries, string root, IReadOnlyDictionary<string, TrackStats> table)
        {
            RecordTrackLoader.EnsureStats(entries, root, table);
        }

        /// <summary>
        /// Читает эталон одной записи (specs/player/trial-catalog.md, раздел 5): Track получает файл
        /// или null (нет файла, JSON повреждён — исключение наружу не идёт); Stats без значения
        /// считается по прочитанному эталону. Вызывается ленивыми свойствами RecordEntry.Track и Stats.
        /// </summary>
        internal static void LoadTrack(RecordEntry entry, string root)
        {
            RecordTrackLoader.LoadTrack(entry, root);
        }

        /// <summary>Корень репозитория: ближайший предок каталога бинарника с DanceLab.sln (как в Program.RepoRoot).</summary>
        internal static string RepoRoot()
        {
            var dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "DanceLab.sln")))
            {
                dir = dir.Parent;
            }

            return dir?.FullName ?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        }
    }
}
