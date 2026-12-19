using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using DanceLab.Core.Canonical;

namespace PlayerTrial
{
    /// <summary>Запись каталога (specs/player/trial-pre-game.md, S65, T64; specs/player/trial-catalog.md, раздел 5):
    /// строка набора плюс эталон с показателями.</summary>
    internal sealed class RecordEntry
    {
        private CanonicalTrack? track;
        private TrackStats? stats;
        private bool trackRead;
        private IReadOnlyList<int>? videoCameras;

        public RecordEntry(string seq, string genreCode, bool advanced, string typeNo, string source,
            bool full = false, string dancer = "", string title = "", string music = "")
        {
            Seq = seq;
            GenreCode = genreCode;
            Advanced = advanced;
            TypeNo = typeNo;
            Source = source;
            Full = full;
            Dancer = dancer;
            Title = title;
            Music = music;
            Root = RecordCatalog.RepoRoot();
        }

        public string Seq { get; }               // gLO_sBM_cAll_d14_mLO5_ch02

        public string GenreCode { get; }         // LO

        /// <summary>Русское название стиля по коду.</summary>
        public string GenreName => RecordCatalog.GenreName(GenreCode);   // Лок

        public bool Advanced { get; }            // sFM

        public string TypeNo { get; }            // 5

        public string Source { get; }            // smpl или coco

        /// <summary>Полный танец: уровень в строке full (specs/player/trial-catalog.md, раздел 1).</summary>
        public bool Full { get; }                // fd052

        /// <summary>Номер танцора из имени (цифры после _d до следующего _); чужой формат имени — пустая строка.</summary>
        public string Dancer { get; }            // 04

        /// <summary>Название песни: текст строки каталога после пятого токена без токена music=; нет — пустая строка.</summary>
        public string Title { get; }             // GoodTimesEsone

        /// <summary>Путь музыки от корня репозитория из токена music=; нет — пустая строка.</summary>
        public string Music { get; }             // data/finedance/extracted/finedance/music_wav/059.wav

        /// <summary>
        /// Номера камер 1…9, у записи которых есть файл видео (specs/player/trial-catalog.md, раздел 5):
        /// имя data/aist/video/10M/&lt;имя записи с заменой cAll на c01…c09&gt;.mp4 от Root, как у ленивого
        /// эталона. Записи не из AIST++ (имя не вида gXX_sYY_cAll_…) — пустой список. Считается один
        /// раз при первом обращении; HasVideo — «список не пуст».
        /// </summary>
        public IReadOnlyList<int> VideoCameras()
        {
            if (videoCameras == null)
            {
                var cameras = new List<int>();
                var m = Regex.Match(Seq, "^g.._s.._cAll_");
                if (m.Success)
                {
                    var start = m.Length - 5;   // позиция cAll в имени (совпадение включает замыкающее _)
                    for (var cam = 1; cam <= 9; cam++)
                    {
                        var name = Seq.Substring(0, start)
                            + "c0" + cam.ToString(CultureInfo.InvariantCulture)
                            + Seq.Substring(start + 4);
                        if (File.Exists(Path.Combine(Root, "data", "aist", "video", "10M", name + ".mp4")))
                        {
                            cameras.Add(cam);
                        }
                    }
                }

                videoCameras = cameras;
            }

            return videoCameras;
        }

        /// <summary>
        /// Есть видео (specs/player/trial-catalog.md, раздел 5): файл data/aist/video/10M/&lt;имя записи
        /// с заменой cAll на c01…c09&gt;.mp4 хотя бы для одной из девяти камер (VideoCameras не пуст).
        /// Записи не из AIST++ (имя не вида gXX_sYY_cAll_…) — ложь.
        /// </summary>
        public bool HasVideo => VideoCameras().Count > 0;

        /// <summary>Корень данных записи: откуда ленивое чтение берёт эталон и видео. Задан
        /// конструктором (RecordCatalog.RepoRoot); LoadGame с dataRoot переопределяет.
        /// Класс internal, public здесь — как у Track и Stats.</summary>
        public string Root { get; internal set; }

        /// <summary>Эталон уже читался (успешно или попытка с пустым результатом).</summary>
        internal bool TrackRead => trackRead;

        /// <summary>
        /// Эталон, ленивый (specs/player/trial-catalog.md, S6): ещё не читался — читается при первом
        /// обращении (RecordCatalog.LoadTrack); нет файла или JSON повреждён — null, исключение наружу
        /// не идёт. ReleaseTrack освобождает эталон до следующего обращения, Stats остаётся.
        /// </summary>
        public CanonicalTrack? Track
        {
            get
            {
                if (!trackRead)
                {
                    RecordCatalog.LoadTrack(this, Root);
                }

                return track;
            }
            internal set
            {
                track = value;
                trackRead = true;
            }
        }

        /// <summary>
        /// Показатели, ленивые (specs/player/trial-catalog.md, S6): строка таблицы раздаётся
        /// EnsureStats с таблицей, эталон за ней не читается; иначе при первом обращении читается
        /// эталон этой записи (LoadTrack считает и Track, и Stats); нет файла или JSON повреждён —
        /// null, исключение наружу не идёт. ReleaseTrack показатели не трогает.
        /// </summary>
        public TrackStats? Stats
        {
            get
            {
                if (stats == null && !trackRead)
                {
                    RecordCatalog.LoadTrack(this, Root);
                }

                return stats;
            }
            internal set
            {
                stats = value;
            }
        }

        /// <summary>Освобождает эталон (длинные танцы, T98); при следующем обращении читается заново.</summary>
        internal void ReleaseTrack()
        {
            track = null;
            trackRead = false;
        }
    }

    /// <summary>
    /// Каталог записей по файлу набора (specs/player/trial-pre-game.md, S65, T64): порядок стилей,
    /// русские названия, загрузка строк набора и подгрузка эталонов с показателями по требованию.
    /// </summary>
    internal static class RecordCatalog
    {
        /// <summary>Порядок стилей в списке фиксированный, не алфавитный (LA-стиль после Крампа;
        /// девять стилей полных танцев после Хауса, specs/player/trial-labels.md, раздел 2).</summary>
        public static readonly string[] GenreOrder =
        {
            "JB", "BR", "WA", "JS", "KR", "LH", "LO", "PO", "MH", "HO",
            "UR", "KP", "MX", "CC", "CF", "JZ", "CH", "TP", "CA",
        };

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
            ["UR"] = "Урбан",
            ["KP"] = "Корейский поп",
            ["MX"] = "Микс",
            ["CC"] = "Китайский классический",
            ["CF"] = "Китайский народный",
            ["JZ"] = "Классический джаз",
            ["CH"] = "Чарльстон",
            ["TP"] = "Тэп",
            ["CA"] = "Свободный стиль",
        };

        /// <summary>Название стиля по коду; неизвестный код показывается как есть.</summary>
        public static string GenreName(string genreCode)
        {
            return GenreNames.TryGetValue(genreCode, out var name) ? name : genreCode;
        }

        /// <summary>
        /// Читает файл набора (строки: имя, жанр, уровень basic/advanced/full, номер типа m0, источник
        /// smpl/coco; пустые и с # пропускаются; после источника — токен music=<путь> и название песни,
        /// specs/player/trial-catalog.md, раздел 1) и возвращает записи в порядке каталога: по GenreOrder,
        /// внутри стиля класс (basic, потом advanced, потом full), по номеру типа как число, по номеру
        /// танцора как число, при равенстве по имени. Файла нет — FileNotFoundException вызывающему.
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

                // Недостающие поля: пустые строки, уровень не advanced/full.
                var tokens = trimmed.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                var genre = tokens.Length > 1 ? tokens[1] : string.Empty;
                var advanced = tokens.Length > 2 && tokens[2] == "advanced";
                var full = tokens.Length > 2 && tokens[2] == "full";
                var typeNo = tokens.Length > 3 ? tokens[3] : string.Empty;
                if (typeNo.StartsWith("m", StringComparison.Ordinal))
                {
                    typeNo = typeNo.Substring(1);
                }

                var source = tokens.Length > 4 ? tokens[4] : string.Empty;

                // Хвост строки: музыка из токена music=, остальное — название песни (раздел 1, T98);
                // прочерк «-» — названия нет (T98, раздел 12)
                string music = string.Empty;
                var titleWords = new List<string>();
                for (var i = 5; i < tokens.Length; i++)
                {
                    if (tokens[i].StartsWith("music=", StringComparison.Ordinal))
                    {
                        music = tokens[i].Substring("music=".Length);
                    }
                    else if (tokens[i] != "-")
                    {
                        titleWords.Add(tokens[i]);
                    }
                }

                entries.Add(new RecordEntry(tokens[0], genre, advanced, typeNo, source, full,
                    Dancer(tokens[0]), string.Join(" ", titleWords), music));
            }

            entries.Sort(Compare);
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

            entries.Sort(Compare);
            return entries;
        }

        /// <summary>Номер танцора из имени записи: цифры после _d до следующего _; чужой формат — пустая строка.</summary>
        private static string Dancer(string seq)
        {
            var m = Regex.Match(seq, "(?:^|_)d(\\d+)(?:_|$)");
            return m.Success ? m.Groups[1].Value : string.Empty;
        }

        private static int Compare(RecordEntry a, RecordEntry b)
        {
            var ga = Array.IndexOf(GenreOrder, a.GenreCode);
            var gb = Array.IndexOf(GenreOrder, b.GenreCode);
            if (ga != gb)
            {
                return ga.CompareTo(gb);
            }

            var ca = a.Full ? 2 : a.Advanced ? 1 : 0;   // класс: сначала basic, потом advanced, потом full
            var cb = b.Full ? 2 : b.Advanced ? 1 : 0;
            if (ca != cb)
            {
                return ca.CompareTo(cb);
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

            // Номер танцора как число; непарсящиеся — по строке.
            var da = int.TryParse(a.Dancer, NumberStyles.Integer, CultureInfo.InvariantCulture, out var va2);
            var db = int.TryParse(b.Dancer, NumberStyles.Integer, CultureInfo.InvariantCulture, out var vb2);
            if (da && db && va2 != vb2)
            {
                return va2.CompareTo(vb2);
            }

            var byDancer = string.CompareOrdinal(a.Dancer, b.Dancer);
            if (byDancer != 0)
            {
                return byDancer;
            }

            return string.CompareOrdinal(a.Seq, b.Seq);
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
            foreach (var entry in entries)
            {
                if (entry.TrackRead)
                {
                    continue;                       // эталон считается один раз
                }

                LoadTrack(entry, root);
            }
        }

        /// <summary>
        /// Показатели из готовой таблицы (specs/player/trial-catalog.md, S6): запись со строкой
        /// таблицы получает Stats из таблицы, эталон за ней не читается; записи без строки
        /// не трогаются — с диска здесь не читается ничего, показатели посчитает ленивое
        /// свойство RecordEntry.Stats при первом обращении.
        /// </summary>
        internal static void EnsureStats(List<RecordEntry> entries, string root, IReadOnlyDictionary<string, TrackStats> table)
        {
            foreach (var entry in entries)
            {
                if (table != null && table.TryGetValue(entry.Seq, out var stats))
                {
                    entry.Stats = stats;            // строка таблицы есть: эталон не читается
                }
            }
        }

        /// <summary>
        /// Читает эталон одной записи (specs/player/trial-catalog.md, раздел 5): Track получает файл
        /// или null (нет файла, JSON повреждён — исключение наружу не идёт); Stats без значения
        /// считается по прочитанному эталону. Вызывается ленивыми свойствами RecordEntry.Track и Stats.
        /// </summary>
        internal static void LoadTrack(RecordEntry entry, string root)
        {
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
                    track = null;                   // повреждённый JSON: без эталона
                }
            }

            entry.Track = track;                    // попытка чтения зафиксирована, повторов нет
            if (entry.Stats == null && track != null)
            {
                entry.Stats = TrackStats.Compute(track);
            }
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
