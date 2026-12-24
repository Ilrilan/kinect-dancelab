// Подготовка таблицы показателей по набору без окна (--stats, S65/T64): разрешение путей
// набора и TSV от корня репозитория; саму таблицу пишет StatsTable. Вынесено из
// tools/player_trial/Program.cs слово в слово (T111f8sg6, шаг дробления Program.cs);
// корень репозитория передаётся параметром.
using System.IO;

namespace PlayerTrial
{
    /// <summary>
    /// Таблица показателей по набору (--stats, S65/T64): записи из --tour-set (без него
    /// specs/player/trial-set.txt), эталоны из data/derived/trial, TSV в файл --stats;
    /// относительные пути — от корня репозитория.
    /// </summary>
    internal static class StatsLaunch
    {
        internal static int Run(string root, Options opts)
        {
            var setFile = opts.TourSet ?? "specs/player/trial-set.txt";
            var setPath = Path.IsPathRooted(setFile) ? setFile : Path.Combine(root, setFile);
            var outFile = opts.Stats!;
            var outPath = Path.IsPathRooted(outFile) ? outFile : Path.Combine(root, outFile);
            return StatsTable.Run(root, setPath, outPath);
        }
    }
}
