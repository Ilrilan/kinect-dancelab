// MediaFiles — сущность «поиск файлов записи» (trial-sound, trial-catalog), вынесенная из
// MediaFeature.cs при дроблении по правилу размеров владельца (T111f8sd8): видео записи в
// каталоге AIST++, музыка по токену mXXN, музыка из строки каталога игры. Код перенесён
// слово в слово; корень репозитория и каталог записей фича читает через IMediaHost.
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace PlayerTrial
{
    /// <summary>Сущность поиска файлов записи (T111f8sd8): видео AIST++, музыка по токену
    /// mXXN от корня репозитория, музыка из строки каталога игры.</summary>
    internal sealed class MediaFiles
    {
        private readonly IMediaHost host;

        internal MediaFiles(IMediaHost host)
        {
            this.host = host;
        }

        internal string? FindVideo(string? fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return null;
            }

            var root = host.RepoRoot();
            var direct = Path.Combine(root, "data", "aist", "video", "10M", fileName);
            if (File.Exists(direct))
            {
                return direct;
            }

            var dir = Path.Combine(root, "data", "aist", "video");
            if (Directory.Exists(dir))
            {
                foreach (var f in Directory.EnumerateFiles(dir, fileName, SearchOption.AllDirectories))
                {
                    return f;
                }
            }

            return null;
        }

        /// <summary>Музыка записи (specs/player/trial-sound.md, раздел 1, T91): часть имени записи
        /// вида mXXN (например, mLO1) даёт файл data/aist/audio/wav/mXXN.wav от корня репозитория;
        /// токена в имени или файла нет — null.</summary>
        internal string? FindMusic(string seq)
        {
            var m = Regex.Match(seq, "(?:^|_)(m[A-Z]{2}\\d)(?:_|$)");
            if (!m.Success)
            {
                return null;
            }

            var path = Path.Combine(host.RepoRoot(), "data", "aist", "audio", "wav", m.Groups[1].Value + ".wav");
            return File.Exists(path) ? path : null;
        }

        /// <summary>Музыка записи из строки каталога игры (specs/player/trial-catalog.md, раздел 1,
        /// токен music=): путь от корня репозитория у записи с этим именем, когда файл существует;
        /// записи нет в каталоге, токена нет или файла нет — null.</summary>
        internal string? MusicFromCatalog(string seq)
        {
            var entry = host.Catalog.FirstOrDefault(e => e.Seq == seq);
            if (entry == null || string.IsNullOrEmpty(entry.Music))
            {
                return null;
            }

            var path = Path.Combine(host.RepoRoot(), entry.Music);
            return File.Exists(path) ? path : null;
        }
    }
}
