using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;

// T111f8sc6 (дробление ImageRun.cs): изолированная запись файлов прогона (каталог, бины, времена,
// run.json), отрезана от накопления кадров; internal, тестируется из DanceLab.Capture.Tests.

namespace DanceLab.Capture
{
    /// <summary>Пишет run.json, depth.bin, color.bin и файлы времён в папку. Формат: specs/capture/index.md.</summary>
    internal static class ImageRunWriter
    {
        public static void Save(string directory, RunHeader header, ImageFrame[] d, ImageFrame[] c)
        {
            Directory.CreateDirectory(directory);
            WriteBin(Path.Combine(directory, "depth.bin"), d);
            WriteBin(Path.Combine(directory, "color.bin"), c);
            WriteTimes(Path.Combine(directory, "depth.times.jsonl"), d);
            WriteTimes(Path.Combine(directory, "color.times.jsonl"), c);
            WriteRunJson(Path.Combine(directory, "run.json"), header, d, c);
        }

        private static void WriteBin(string path, ImageFrame[] frames)
        {
            using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, 1 << 20))
            {
                foreach (var f in frames)
                {
                    fs.Write(f.Data, 0, f.Data.Length);
                }
            }
        }

        private static void WriteTimes(string path, ImageFrame[] frames)
        {
            using (var w = new StreamWriter(path, false, new UTF8Encoding(false)) { NewLine = "\n" })
            {
                for (var n = 0; n < frames.Length; n++)
                {
                    w.WriteLine(string.Format(CultureInfo.InvariantCulture, "{{\"n\":{0},\"deviceTimeUs\":{1},\"hostTimeUtcTicks\":{2}}}", n, frames[n].DeviceTimeUs, frames[n].HostTimeUtcTicks));
                }
            }
        }

        private static void WriteStreamInfo(Utf8JsonWriter w, string name, ImageFrame[] frames)
        {
            w.WriteStartObject(name);
            w.WriteNumber("count", frames.Length);
            if (frames.Length > 0)
            {
                w.WriteNumber("width", frames[0].Width);
                w.WriteNumber("height", frames[0].Height);
                w.WriteNumber("frameBytes", frames[0].Data.Length);
                w.WriteString("format", frames[0].Format);
            }

            w.WriteEndObject();
        }

        private static void WriteRunJson(string path, RunHeader header, ImageFrame[] d, ImageFrame[] c)
        {
            using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write))
            using (var w = new Utf8JsonWriter(fs, new JsonWriterOptions { Indented = true }))
            {
                SkeletonRecordWriter.WriteHeaderObject(w, header, jw =>
                {
                    jw.WriteStartObject("frames");
                    WriteStreamInfo(jw, "depth", d);
                    WriteStreamInfo(jw, "color", c);
                    jw.WriteEndObject();
                });
            }
        }
    }
}
