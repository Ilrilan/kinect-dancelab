using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using DanceLab.View;

namespace DanceLab.Player
{
    /// <summary>
    /// Прогон кадрирования по всей длине записей без окна (--scan, S49): на каждую тройку
    /// (запись, камера, множитель) свежий <see cref="FrameFollower"/>, тики с шагом 1/30 с
    /// от 0 до конца трека; на каждом тике Update, затем истина — рамка момента, линейно
    /// интерполированная между соседними обнаружениями (тур run3, с 2026-12-14): bbox с
    /// запасами HeadPadRows и ShoePadRows, обрезанный по исходному кадру, отображается тем
    /// же преобразованием, что и окно: x = windowW / 2 + (u − videoW / 2) · s · z + PanX.
    /// Выход: scan.tsv (строка на запись-камеру-множитель) и scan.log (параметры, строка
    /// на запись, итог RESULT). Код возврата: 0 — PASS (на множителе 1 нет строк с
    /// cut &gt; 0 и все cams.json разобрались), 1 — FAIL.
    /// </summary>
    internal static class FrameScan
    {
        private const double VideoW = 1920.0;
        private const double VideoH = 1080.0;
        private const double TickSec = 1.0 / 30.0;

        public static int Run(
                string root, string outDir, IReadOnlyList<string> seqs,
                IReadOnlyList<double> zooms, double winW, double winH)
        {
            Directory.CreateDirectory(outDir);
            var tsvPath = Path.Combine(outDir, "scan.tsv");
            var logPath = Path.Combine(outDir, "scan.log");

            var tsv = new List<string>
            {
                string.Join("\t", "seq", "cam", "zoom", "frames", "noData", "cut",
                        "minMarginPx", "fillP10", "fillP50", "rootOut", "capped"),
            };
            var log = new List<string>
            {
                "scan: window " + Exact(winW) + "x" + Exact(winH) + ", video " + Exact(VideoW) + "x" + Exact(VideoH)
                        + ", zooms " + NumList(zooms) + ", records " + seqs.Count,
                "params: HeadPadRows " + Exact(FramingPlan.HeadPadRows)
                        + ", HandPadPx " + Exact(FramingPlan.HandPadPx)
                        + ", PadFraction " + Exact(FramingPlan.PadFraction)
                        + ", HoldSec " + Exact(FramingPlan.HoldSec)
                        + ", ZoomInPerSec " + Exact(FramingPlan.ZoomInPerSec)
                        + ", ZoomOutPerSec " + Exact(FramingPlan.ZoomOutPerSec)
                        + ", MaxAutoZoom " + Exact(FramingPlan.MaxAutoZoom)
                        + ", истина: рамка, интерполированная между обнаружениями",
            };

            var failed = new List<string>(); // записи без cams.json или с битым JSON
            var cutOne = new List<string>(); // seq/cam с cut > 0 на множителе 1
            foreach (var seq in seqs)
            {
                var camsPath = Path.Combine(root, "data", "derived", "trial", seq + ".cams.json");
                Dictionary<string, CamTrack> cams;
                if (!File.Exists(camsPath))
                {
                    log.Add(seq + ": FAIL: нет cams.json");
                    failed.Add(seq);
                    continue;
                }

                try
                {
                    cams = RunData.LoadCameras(camsPath);
                }
                catch (Exception ex)
                {
                    log.Add(seq + ": FAIL: " + ex.Message);
                    failed.Add(seq);
                    continue;
                }

                // камеры по алфавиту ключей
                var camKeys = new List<string>(cams.Keys);
                camKeys.Sort(StringComparer.Ordinal);

                // строка лога на запись — по первому множителю
                var firstZoomTicks = 0;
                var firstZoomCut = 0;
                var firstZoomFillP50 = new List<double>(); // fillP50 каждой камеры

                foreach (var cam in camKeys)
                {
                    var track = cams[cam];
                    for (var zi = 0; zi < zooms.Count; zi++)
                    {
                        var z0 = zooms[zi];
                        var follower = new FrameFollower(cams); // свежий на пару камера-множитель
                        var hasLast = track.TryGetFrame(track.Count - 1, out var lastT, out _, out _, out _, out _);
                        var frames = 0;
                        var noData = 0;
                        var cut = 0;
                        var rootOut = 0;
                        var capped = 0;
                        var minMargin = double.PositiveInfinity;
                        var fills = new List<double>();
                        var s = Math.Min(winW / VideoW, winH / VideoH);
                        if (hasLast)
                        {
                            for (var t = 0.0; t <= lastT + 1e-9; t += TickSec)
                            {
                                var r = follower.Update(t, cam, winW, winH, VideoW, VideoH, z0);

                                // условие пропуска то же: ближайшее обнаружение дальше BboxWindowSec
                                var iNear = track.IndexOfNearest(t);
                                track.TryGetFrame(iNear, out var tNear, out _, out _, out _, out _);
                                if (Math.Abs(t - tNear) > FrameFollower.BboxWindowSec)
                                {
                                    noData++; // кадра ближе 0.7 с нет
                                    continue;
                                }

                                // истина (тур run3, с 2026-12-14): рамка момента, линейно
                                // интерполированная между соседними обнаружениями; корень — из
                                // того же вызова (интерполяция конечных корней соседей)
                                track.TryGetMoment(t, out var uMin, out var vMin, out var uMax, out var vMax, out var rootU);

                                // видимая интерполированная рамка и её положение в окне тем же
                                // преобразованием, что применяет окно к видео
                                var vl = Math.Max(uMin, 0.0);
                                var vt = Math.Max(vMin - FramingPlan.HeadPadRows, 0.0);
                                var vr = Math.Min(uMax, VideoW);
                                var vb = Math.Min(vMax + FrameFollower.ShoePadRows, VideoH);
                                var xl = winW / 2.0 + (vl - VideoW / 2.0) * s * r.Zoom + r.PanX;
                                var xr = winW / 2.0 + (vr - VideoW / 2.0) * s * r.Zoom + r.PanX;
                                var yt = winH / 2.0 + (vt - VideoH / 2.0) * s * r.Zoom + r.PanY;
                                var yb = winH / 2.0 + (vb - VideoH / 2.0) * s * r.Zoom + r.PanY;
                                var margin = Math.Min(Math.Min(xl, yt), Math.Min(winW - xr, winH - yb));
                                minMargin = Math.Min(minMargin, margin);
                                if (margin < -0.5)
                                {
                                    cut++; // окно срезает танцора
                                }

                                fills.Add((yb - yt) / winH * 100.0);

                                // корень момента: NaN (корни соседей не конечные) — центр видимой рамки
                                if (double.IsNaN(rootU))
                                {
                                    rootU = (vl + vr) / 2.0;
                                }

                                var rx = winW / 2.0 + (rootU - VideoW / 2.0) * s * r.Zoom + r.PanX;
                                var ry = winH / 2.0 + ((vt + vb) / 2.0 - VideoH / 2.0) * s * r.Zoom + r.PanY;
                                if (rx < 0.0 || rx > winW || ry < 0.0 || ry > winH)
                                {
                                    rootOut++;
                                }

                                if (Math.Abs(follower.LastTarget.ZAutoTarget - FramingPlan.MaxAutoZoom) < 1e-12)
                                {
                                    capped++; // спрос зума упёрся в предел
                                }

                                frames++;
                            }
                        }

                        tsv.Add(string.Join("\t", seq, cam, Num(z0), frames, noData, cut,
                                Num(minMargin), Num(Percentile(fills, 0.1)), Num(Percentile(fills, 0.5)),
                                rootOut, capped));

                        if (zi == 0)
                        {
                            firstZoomTicks += frames + noData;
                            firstZoomCut += cut;
                            firstZoomFillP50.Add(Percentile(fills, 0.5));
                        }

                        if (Math.Abs(z0 - 1.0) < 1e-9 && cut > 0)
                        {
                            cutOne.Add(seq + "/" + cam + " cut=" + cut);
                        }
                    }
                }

                log.Add(seq + ": cameras " + camKeys.Count + ", ticks " + firstZoomTicks
                        + " (zoom " + Num(zooms[0]) + "), cut " + firstZoomCut
                        + ", fillP50-median " + Num(Percentile(firstZoomFillP50, 0.5)) + "%");
            }

            var code = 0;
            if (failed.Count > 0)
            {
                log.Add("RESULT: FAIL: не разобрались cams.json: " + string.Join(", ", failed));
                code = 1;
            }

            if (cutOne.Count > 0)
            {
                log.Add("RESULT: FAIL: срезы танцора окном на множителе 1:");
                var n = Math.Min(20, cutOne.Count);
                for (var i = 0; i < n; i++)
                {
                    log.Add(cutOne[i]);
                }

                code = 1;
            }

            if (code == 0)
            {
                log.Add("RESULT: PASS");
            }

            File.WriteAllLines(tsvPath, tsv);
            File.WriteAllLines(logPath, log);
            return code;
        }

        /// <summary>Персентиль отсортированного списка: индекс (int)Math.Round(p · (n − 1)); пустой список → 0.</summary>
        private static double Percentile(List<double> values, double p)
        {
            if (values.Count == 0)
            {
                return 0.0;
            }

            var sorted = new List<double>(values);
            sorted.Sort();
            return sorted[(int)Math.Round(p * (sorted.Count - 1))];
        }

        /// <summary>Число в InvariantCulture, формат «0.#».</summary>
        private static string Num(double value)
        {
            return value.ToString("0.#", CultureInfo.InvariantCulture);
        }

        /// <summary>Точное число в InvariantCulture (кратчайшая запись double) — параметры скана и окна.</summary>
        private static string Exact(double value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>Список чисел через запятую, формат «0.#».</summary>
        private static string NumList(IReadOnlyList<double> values)
        {
            var parts = new string[values.Count];
            for (var i = 0; i < values.Count; i++)
            {
                parts[i] = Num(values[i]);
            }

            return string.Join(",", parts);
        }
    }
}
