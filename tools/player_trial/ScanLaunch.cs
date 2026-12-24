// Подготовка прогона кадрирования без окна (--scan, S49): разрешение путей от корня
// репозитория, список записей из --tour-set или одна --seq, множители --tour-zooms;
// сам прогон делает FrameScan. Вынесено из tools/player_trial/Program.cs слово в слово
// (T111f8sg6, шаг дробления Program.cs); корень репозитория передаётся параметром.
using System;
using System.Collections.Generic;
using System.IO;

namespace PlayerTrial
{
    /// <summary>
    /// Прогон кадрирования по всей длине записей без окна (--scan, S49): с --tour-set
    /// обходит список набора, без него одну --seq; множители из --tour-zooms (умолчание 1).
    /// Сводка пишет FrameScan в <каталог>/scan.tsv и scan.log; код возврата — вердикт.
    /// </summary>
    internal static class ScanLaunch
    {
        internal static int Run(string root, Options opts)
        {
            var outDir = Path.IsPathRooted(opts.Scan!) ? opts.Scan! : Path.Combine(root, opts.Scan!);
            var seqs = new List<string>();
            if (opts.TourSet != null)
            {
                var setPath = Path.IsPathRooted(opts.TourSet) ? opts.TourSet : Path.Combine(root, opts.TourSet);
                try
                {
                    seqs = TrialData.ReadSet(setPath);
                }
                catch (FileNotFoundException)
                {
                    Directory.CreateDirectory(outDir);
                    File.WriteAllLines(
                            Path.Combine(outDir, "scan.log"),
                            new[] { "RESULT: FAIL: нет файла списка " + opts.TourSet });
                    return 1;
                }
            }
            else
            {
                seqs.Add(opts.Seq);
            }

            var zooms = opts.TourZooms ?? new double[] { 1.0 };
            return FrameScan.Run(root, outDir, seqs, zooms, opts.ScanWindowW, opts.ScanWindowH);
        }
    }
}
