using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using DanceLab.View;

namespace DanceLab.Player
{
    /// <summary>
    /// Разбор данных прогона (S49), общий для окна и тура: cams.json → словарь камер
    /// → CamTrack (раньше MainWindow.LoadCamRoot), файл списка набора → список записей
    /// (раньше разбор в Program.RunTourSet). Статусы не пишет и исключения не глотает —
    /// их обрабатывает вызывающий.
    /// </summary>
    internal static class RunData
    {
        /// <summary>
        /// Читает cams.json (следящий кадр, S21/T12): по камерам кадры {t, root:[u,v],
        /// bbox:[uMin,vMin,uMax,vMax]} с t в секундах → строки [t, rootU, rootV, uMin,
        /// vMin, uMax, vMax]. Кадр, где t не число, root/bbox не массив нужной длины
        /// или хотя бы одно из семи чисел не конечное (NaN или бесконечность),
        /// пропускается; камера без кадров в словарь не попадает. Нет ключа cameras —
        /// пустой словарь. Нет файла или битый JSON — исключение вызывающему.
        /// </summary>
        public static Dictionary<string, CamTrack> LoadCameras(string path)
        {
            var cameras = new Dictionary<string, CamTrack>();
            using var stream = File.OpenRead(path);
            using var doc = JsonDocument.Parse(stream);
            if (!doc.RootElement.TryGetProperty("cameras", out var cams))
            {
                return cameras;
            }

            foreach (var c in cams.EnumerateObject())
            {
                if (!c.Value.TryGetProperty("frames", out var rows) || rows.ValueKind != JsonValueKind.Array)
                {
                    continue;
                }

                var list = new List<double[]>();
                foreach (var p in rows.EnumerateArray())
                {
                    if (p.ValueKind != JsonValueKind.Object ||
                            !p.TryGetProperty("t", out var tEl) ||
                            tEl.ValueKind != JsonValueKind.Number ||
                            !p.TryGetProperty("root", out var rootEl) ||
                            rootEl.ValueKind != JsonValueKind.Array ||
                            rootEl.GetArrayLength() < 2 ||
                            !p.TryGetProperty("bbox", out var bboxEl) ||
                            bboxEl.ValueKind != JsonValueKind.Array ||
                            bboxEl.GetArrayLength() < 4)
                    {
                        continue;
                    }

                    var row = new[]
                    {
                        tEl.GetDouble(),
                        rootEl[0].GetDouble(), rootEl[1].GetDouble(),
                        bboxEl[0].GetDouble(), bboxEl[1].GetDouble(),
                        bboxEl[2].GetDouble(), bboxEl[3].GetDouble(),
                    };

                    var finite = true;
                    foreach (var v in row)
                    {
                        if (double.IsNaN(v) || double.IsInfinity(v))
                        {
                            finite = false;
                            break;
                        }
                    }

                    if (finite)
                    {
                        list.Add(row);
                    }
                }

                if (list.Count > 0)
                {
                    cameras[c.Name] = new CamTrack(list.ToArray());
                }
            }

            return cameras;
        }

        /// <summary>
        /// Файл списка набора (T42): первый токен каждой строки; пустые строки и
        /// комментарии с # пропускаются. Файла нет — FileNotFoundException.
        /// </summary>
        public static List<string> ReadSet(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("Нет файла списка набора.", path);
            }

            var seqs = new List<string>();
            foreach (var line in File.ReadAllLines(path))
            {
                var trimmed = line.Trim();
                if (trimmed.Length == 0 || trimmed.StartsWith("#", StringComparison.Ordinal))
                {
                    continue;
                }

                seqs.Add(trimmed.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)[0]);
            }

            return seqs;
        }
    }
}
