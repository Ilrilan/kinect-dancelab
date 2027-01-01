// Features/CarrierFiles.cs — адаптер файлов ракурсов и носителей (S1, D3, S5, T112s-b1):
// единственный владелец знаний (specs/player/architecture.md, принцип 7): правило
// подмены кода камеры в имени файла, существование файла ракурса в каталоге текущего
// видео, пути видео, музыки и эталонов от корня репозитория, путь и удаление файла
// истории профиля (T112s-b8). Сам корень адаптер не ищет: его передаёт вызывающий
// (host.RepoRoot()); путь файла профилей тоже приходит параметром.
using System.IO;
using System.Text.RegularExpressions;

namespace DanceLab.Player
{
    /// <summary>Чистый адаптер файлов ракурсов и носителей (T112s-b1): ничего не помнит и
    /// не трогает окно; корень репозитория приходит параметром.</summary>
    internal static class CarrierFiles
    {
        /// <summary>Шаблон кода камеры в имени файла: единственное объявление знания (принцип 7).</summary>
        private const string CameraCodePattern = "c\\d\\d";

        /// <summary>Код камеры в имени файла по шаблону «c\d\d»; совпадения нет — null.</summary>
        internal static string? CameraCode(string fileName)
        {
            var m = Regex.Match(fileName, CameraCodePattern);
            return m.Success ? m.Value : null;
        }

        /// <summary>Имя файла с кодом камеры, заменённым на заданный код только в позиции
        /// совпадения; совпадения нет — имя возвращается без изменений.</summary>
        internal static string WithCameraCode(string fileName, string cameraCode)
        {
            var m = Regex.Match(fileName, CameraCodePattern);
            if (!m.Success)
            {
                return fileName;
            }

            return fileName.Remove(m.Index, m.Length).Insert(m.Index, cameraCode);
        }

        /// <summary>Файл ракурса существует: ищется в каталоге текущего видео;
        /// каталога у текущего файла нет — false.</summary>
        internal static bool ViewFileExists(string currentVideoFile, string fileName)
        {
            var dir = Path.GetDirectoryName(currentVideoFile);
            return !string.IsNullOrEmpty(dir) && File.Exists(Path.Combine(dir, fileName));
        }

        /// <summary>Каталог видео AIST++ от корня репозитория: база поиска записи по подкаталогам.</summary>
        internal static string VideoRoot(string repoRoot)
        {
            return Path.Combine(repoRoot, "data", "aist", "video");
        }

        /// <summary>Файл видео записи в data/aist/video/10M от корня репозитория.</summary>
        internal static string VideoPath(string repoRoot, string fileName)
        {
            return Path.Combine(VideoRoot(repoRoot), "10M", fileName);
        }

        /// <summary>Файл музыки записи data/aist/audio/wav/&lt;код&gt;.wav от корня репозитория.</summary>
        internal static string MusicWavPath(string repoRoot, string code)
        {
            return Path.Combine(repoRoot, "data", "aist", "audio", "wav", code + ".wav");
        }

        /// <summary>Каталог проб data/derived/trial от корня репозитория: единственное объявление знания.</summary>
        private static string TrialRoot(string repoRoot)
        {
            return Path.Combine(repoRoot, "data", "derived", "trial");
        }

        /// <summary>Эталон записи data/derived/trial/&lt;seq&gt;.canonical.json от корня репозитория.</summary>
        internal static string TrialJsonPath(string repoRoot, string seq)
        {
            return Path.Combine(TrialRoot(repoRoot), seq + ".canonical.json");
        }

        /// <summary>Следящий кадр data/derived/trial/&lt;seq&gt;.cams.json от корня репозитория.</summary>
        internal static string TrialCamsPath(string repoRoot, string seq)
        {
            return Path.Combine(TrialRoot(repoRoot), seq + ".cams.json");
        }

        /// <summary>Файл истории профиля (specs/player/history.md, раздел 1, T103c):
        /// history/&lt;id профиля&gt;.jsonl в каталоге файла профилей (T112s-b8).</summary>
        internal static string HistoryPath(string profilesPath, string profileId)
        {
            return Path.Combine(Path.GetDirectoryName(profilesPath) ?? string.Empty, "history", profileId + ".jsonl");
        }

        /// <summary>Удаление файла истории (history, S4): файла нет — делать нечего (T112s-b8).</summary>
        internal static void DeleteHistoryFile(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
