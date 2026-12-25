using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using DanceLab.Core.Canonical;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>
    /// Измерение «неподвижный игрок по всему каталогу» (--scan-still,
    /// specs/player/scoring-motion.md, раздел «Проба: измерение по каталогу»):
    /// без окна, до создания Application. Для каждой записи игрового каталога
    /// (specs/player/game-catalog*.txt, эталоны data/derived/trial, обход общий с
    /// --scan-stop-pose через CatalogScan, T109x2) скорер гоняется дважды на всю
    /// длительность эталона с неподвижным игроком (кадры стойки RitualDemo,
    /// приведённые канонизатором, шаг 1/30 секунды, как в AttemptScorerMotionTests):
    /// прежний итог — тот же AttemptScorer с MotionWeight 0 (балл формы без доли
    /// движения), новый итог — тот же скорер с MotionWeight 1 (как в игре).
    /// Данные только читаются; таблица и итоги пишутся в UTF-8-лог
    /// %TEMP%\pg_longdance\scan-still.log (вне data) и дублируются на консоль.
    /// </summary>
    internal static class StillScan
    {
        /// <summary>Шаг времени кадров неподвижного игрока, секунды (AttemptScorerMotionTests, fps 30).</summary>
        private const double StepSec = 1.0 / 30.0;

        /// <summary>Запись владельца (specs/player/scoring-motion.md): печатается отдельной строкой.</summary>
        private const string OwnerSeq = "gPO_sBM_cAll_d10_mPO0_ch01";

        /// <summary>Одна строка таблицы: seq, длина, MotionShare, прежний и новый итог.</summary>
        private sealed class Row
        {
            public Row(string seq, double duration, double motionShare, double before, double after)
            {
                Seq = seq;
                Duration = duration;
                MotionShare = motionShare;
                Before = before;
                After = after;
            }

            public string Seq { get; }

            public double Duration { get; }

            public double MotionShare { get; }

            public double Before { get; }

            public double After { get; }
        }

        public static int Run()
        {
            var root = RecordCatalog.RepoRoot();
            var logDir = Path.Combine(Path.GetTempPath(), "pg_longdance");
            Directory.CreateDirectory(logDir);
            var logPath = Path.Combine(logDir, "scan-still.log");

            var rows = new List<Row>();
            var failures = new List<string>();

            using (var log = new StreamWriter(logPath, false, new UTF8Encoding(false)))
            {
                log.AutoFlush = true;
                void Out(string line)
                {
                    log.WriteLine(line);
                    Console.WriteLine(line);
                }

                Out("=== T109x --scan-still: неподвижный игрок по игровому каталогу ===");
                Out("лог: " + logPath);
                Out("корень: " + root);

                // Кадры стойки (AttemptScorerMotionTests.StanceFrame): поза RitualDemo в нуле,
                // канонизатор, мерки 0.83; от времени меняется только метка кадра.
                var stance = Canonicalizer.ToCanonical(RitualDemo.PoseAt(0), null, 0.83);
                CanonicalFrame FrameAt(double t)
                {
                    return new CanonicalFrame(t, stance.Bones, stance.BoneValid, stance.TorsoLeanRad,
                        stance.TorsoTurnRad, stance.HeadTiltRad, stance.RootForward, stance.RootSide,
                        stance.RootHeight, stance.HeadingRad, stance.TorsoRollRad, stance.TorsoBasis);
                }

                var entries = CatalogScan.Load(root);
                Out("записей в каталоге: " + entries.Count);
                Out(string.Empty);
                Out("seq\tдлина_с\tMotionShare\tTotal01_прежде\tTotal01_теперь");

                var noTrack = CatalogScan.Walk(entries, Out,
                    e => e.Seq + "\tнет эталона",
                    (done, total) => "--- обработано " + CatalogScan.Inv(done) + " из " + CatalogScan.Inv(total) + " ---",
                    (entry, track) =>
                    {
                        try
                        {
                            var m = Measure(track, FrameAt);
                            var row = new Row(entry.Seq, m.Duration, m.MotionShare, m.Before, m.After);
                            rows.Add(row);
                            Out(entry.Seq + "\t" + Num(row.Duration, "0.0") + "\t" + Num(row.MotionShare, "0.000")
                                + "\t" + Num(row.Before, "0.000") + "\t" + Num(row.After, "0.000"));
                        }
                        catch (Exception ex)
                        {
                            failures.Add(entry.Seq + ": " + ex.Message);
                            Out(entry.Seq + "\tОШИБКА: " + ex.Message);
                        }
                    });

                // Запись владельца отдельной строкой; если её нет в каталоге — сообщение об этом.
                Out(string.Empty);
                var inCatalog = entries.Exists(e => e.Seq == OwnerSeq);
                var ownerRow = rows.Find(r => r.Seq == OwnerSeq);
                if (ownerRow == null && !inCatalog)
                {
                    var owner = new RecordEntry(OwnerSeq, "PO", false, "0", "smpl");
                    var ownerTrack = owner.Track;
                    if (ownerTrack == null)
                    {
                        Out(OwnerSeq + ": в каталоге нет, эталона data/derived/trial тоже нет");
                    }
                    else
                    {
                        var m = Measure(ownerTrack, FrameAt);
                        ownerRow = new Row(OwnerSeq, m.Duration, m.MotionShare, m.Before, m.After);
                        owner.ReleaseTrack();
                    }
                }

                if (ownerRow != null)
                {
                    Out("запись владельца " + OwnerSeq + " (в каталоге: " + (inCatalog ? "да" : "НЕТ") + "): "
                        + Num(ownerRow.Duration, "0.0") + " с, MotionShare " + Num(ownerRow.MotionShare, "0.000")
                        + ", Total01_прежде " + Num(ownerRow.Before, "0.000")
                        + ", Total01_теперь " + Num(ownerRow.After, "0.000"));
                }
                else if (inCatalog)
                {
                    Out(OwnerSeq + ": есть в каталоге, но не измерена (нет эталона или ошибка)");
                }

                // Итоги по каталогу.
                Out(string.Empty);
                var before = rows.Select(r => r.Before).ToList();
                var after = rows.Select(r => r.After).ToList();
                Out("записей с эталоном: " + rows.Count + ", без эталона: " + noTrack.Count
                    + (failures.Count > 0 ? ", с ошибкой: " + failures.Count : string.Empty));
                Out("новый итог выше 0,05: " + after.Count(v => v > 0.05));
                Out("максимум нового итога: " + Num(after.Count > 0 ? after.Max() : 0.0, "0.000"));
                Out("медиана прежнего итога: " + Num(Median(before), "0.000"));
                Out("максимум прежнего итога: " + Num(before.Count > 0 ? before.Max() : 0.0, "0.000"));
                Out("RESULT: " + (failures.Count == 0 ? "OK" : "ОШИБКИ: " + failures.Count));
            }

            return 0;
        }

        /// <summary>
        /// Двойная прогонка одного эталона с неподвижным игроком на всю длительность трека
        /// (кадры через 1/30 секунды, как в AttemptScorerMotionTests.Feed): один и тот же
        /// скорер ядра дважды — MotionWeight 0 даёт прежний итог (балл формы без доли
        /// движения), MotionWeight 1 — новый (как в игре). Доля движения от веса не
        /// зависит, поэтому MotionShare у обоих прогонов одинаковый.
        /// </summary>
        private static (double Duration, double MotionShare, double Before, double After) Measure(
            CanonicalTrack track, Func<double, CanonicalFrame> frameAt)
        {
            var duration = track.Frames[track.Frames.Count - 1].TSec;
            var updates = (int)Math.Round(duration / StepSec);
            var formOnly = new AttemptScorer(track, new ScoringParams { MotionWeight = 0.0 });
            var withMotion = new AttemptScorer(track, new ScoringParams { MotionWeight = 1.0 });

            AttemptScore before = null!;
            AttemptScore after = null!;
            for (var k = 0; k <= updates; k++)
            {
                var t = k * StepSec;
                var frame = frameAt(t);
                before = formOnly.Update(t, frame);
                after = withMotion.Update(t, frame);
            }

            return (duration, after.MotionShare, before.Total01, after.Total01);
        }

        /// <summary>Медиана: чётная длина — среднее двух средних.</summary>
        private static double Median(List<double> values)
        {
            if (values.Count == 0)
            {
                return 0.0;
            }

            var sorted = values.OrderBy(v => v).ToList();
            var mid = sorted.Count / 2;
            return sorted.Count % 2 == 1 ? sorted[mid] : (sorted[mid - 1] + sorted[mid]) / 2.0;
        }

        /// <summary>Число в инвариантной культуре для таблицы и лога.</summary>
        private static string Num(double value, string format)
        {
            return value.ToString(format, CultureInfo.InvariantCulture);
        }
    }
}
