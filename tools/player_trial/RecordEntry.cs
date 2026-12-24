// T111f8sd2: строка каталога вынесена из RecordCatalog.cs в свой файл (правило размеров
// файлов): поля строки, ленивое чтение эталона с показателями, список камер видео.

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
}
