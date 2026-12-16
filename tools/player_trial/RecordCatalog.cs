using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using DanceLab.Core.Canonical;

namespace PlayerTrial
{
    /// <summary>Запись каталога (specs/player/trial-pre-game.md, S65, T64): строка набора плюс эталон с показателями.</summary>
    internal sealed class RecordEntry
    {
        public RecordEntry(string seq, string genreCode, bool advanced, string typeNo, string source)
        {
            Seq = seq;
            GenreCode = genreCode;
            Advanced = advanced;
            TypeNo = typeNo;
            Source = source;
        }

        public string Seq { get; }               // gLO_sBM_cAll_d14_mLO5_ch02

        public string GenreCode { get; }         // LO

        /// <summary>Русское название стиля по коду.</summary>
        public string GenreName => RecordCatalog.GenreName(GenreCode);   // Лок

        public bool Advanced { get; }            // sFM

        public string TypeNo { get; }            // 5

        public string Source { get; }            // smpl или coco

        /// <summary>Эталон, подгруженный по требованию (EnsureStats); нет файла или повреждён — null.</summary>
        public CanonicalTrack? Track { get; internal set; }

        public TrackStats? Stats { get; internal set; }
    }

    /// <summary>
    /// Каталог записей по файлу набора (specs/player/trial-pre-game.md, S65, T64): порядок стилей,
    /// русские названия, загрузка строк набора и подгрузка эталонов с показателями по требованию.
    /// </summary>
    internal static class RecordCatalog
    {
        /// <summary>Порядок стилей в списке фиксированный, не алфавитный (LA-стиль после Крампа).</summary>
        public static readonly string[] GenreOrder = { "JB", "BR", "WA", "JS", "KR", "LH", "LO", "PO", "MH", "HO" };

        private static readonly Dictionary<string, string> GenreNames = new Dictionary<string, string>
        {
            ["JB"] = "Балетный джаз",
            ["BR"] = "Брейк",
            ["WA"] = "Ваак",
            ["JS"] = "Стрит-джаз",
            ["KR"] = "Крамп",
            ["LH"] = "LA-стиль",
            ["LO"] = "Локинг",
            ["PO"] = "Поп",
            ["MH"] = "Средний хип-хоп",
            ["HO"] = "Хаус",
        };

        /// <summary>Название стиля по коду; неизвестный код показывается как есть.</summary>
        public static string GenreName(string genreCode)
        {
            return GenreNames.TryGetValue(genreCode, out var name) ? name : genreCode;
        }

        /// <summary>
        /// Читает файл набора (строки: имя, жанр, уровень basic/advanced, номер типа m0, источник
        /// smpl/coco; пустые и с # пропускаются) и возвращает записи в порядке каталога:
        /// по GenreOrder, внутри стиля сначала basic, потом advanced, по номеру типа как число,
        /// при равенстве по имени. Файла нет — FileNotFoundException вызывающему.
        /// </summary>
        public static List<RecordEntry> Load(string setPath)
        {
            if (!File.Exists(setPath))
            {
                throw new FileNotFoundException("Нет файла списка набора.", setPath);
            }

            var entries = new List<RecordEntry>();
            foreach (var line in File.ReadAllLines(setPath))
            {
                var trimmed = line.Trim();
                if (trimmed.Length == 0 || trimmed.StartsWith("#", StringComparison.Ordinal))
                {
                    continue;
                }

                // Недостающие поля: пустые строки, уровень не advanced.
                var tokens = trimmed.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                var genre = tokens.Length > 1 ? tokens[1] : string.Empty;
                var advanced = tokens.Length > 2 && tokens[2] == "advanced";
                var typeNo = tokens.Length > 3 ? tokens[3] : string.Empty;
                if (typeNo.StartsWith("m", StringComparison.Ordinal))
                {
                    typeNo = typeNo.Substring(1);
                }

                var source = tokens.Length > 4 ? tokens[4] : string.Empty;
                entries.Add(new RecordEntry(tokens[0], genre, advanced, typeNo, source));
            }

            entries.Sort(Compare);
            return entries;
        }

        private static int Compare(RecordEntry a, RecordEntry b)
        {
            var ga = Array.IndexOf(GenreOrder, a.GenreCode);
            var gb = Array.IndexOf(GenreOrder, b.GenreCode);
            if (ga != gb)
            {
                return ga.CompareTo(gb);
            }

            if (a.Advanced != b.Advanced)
            {
                return a.Advanced ? 1 : -1;     // сначала basic, потом advanced
            }

            // Номер типа как число; непарсящиеся — по строке.
            var na = int.TryParse(a.TypeNo, NumberStyles.Integer, CultureInfo.InvariantCulture, out var va);
            var nb = int.TryParse(b.TypeNo, NumberStyles.Integer, CultureInfo.InvariantCulture, out var vb);
            if (na && nb && va != vb)
            {
                return va.CompareTo(vb);
            }

            var byType = string.CompareOrdinal(a.TypeNo, b.TypeNo);
            if (byType != 0)
            {
                return byType;
            }

            return string.CompareOrdinal(a.Seq, b.Seq);
        }

        /// <summary>
        /// Подгружает эталоны data/derived/trial/&lt;Seq&gt;.canonical.json и считает показатели;
        /// запись с уже подгруженным эталоном пропускается. Нет файла или JSON повреждён:
        /// Track и Stats остаются null, исключение наружу не идёт.
        /// </summary>
        public static void EnsureStats(List<RecordEntry> entries)
        {
            EnsureStats(entries, RepoRoot());
        }

        internal static void EnsureStats(List<RecordEntry> entries, string root)
        {
            foreach (var entry in entries)
            {
                if (entry.Track != null)
                {
                    continue;                       // эталон считается один раз
                }

                var path = Path.Combine(root, "data", "derived", "trial", entry.Seq + ".canonical.json");
                CanonicalTrack? track = null;
                if (File.Exists(path))
                {
                    try
                    {
                        track = CanonicalTrack.Load(path);
                    }
                    catch (Exception)
                    {
                        track = null;               // повреждённый JSON: без эталона и показателей
                    }
                }

                if (track == null)
                {
                    continue;
                }

                entry.Track = track;
                entry.Stats = TrackStats.Compute(track);
            }
        }

        /// <summary>Корень репозитория: ближайший предок каталога бинарника с DanceLab.sln (как в Program.RepoRoot).</summary>
        private static string RepoRoot()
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
