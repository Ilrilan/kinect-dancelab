using System;
using System.IO;
using System.Text;

namespace VoiceProbe
{
    /// <summary>
    /// Разбор WAV вручную (T81): chunk «fmt » проверяется (PCM 1, каналов 1, 16000 Гц,
    /// 16 бит), звук берётся из chunk «data»; не совпадает: сообщение в error и null.
    /// Вынесено из Program (T111f8si1).
    /// </summary>
    internal static class WavReader
    {
        public static byte[]? ReadWavPcm16kMono(string path, out string? error)
        {
            error = null;
            var bytes = File.ReadAllBytes(path);
            if (bytes.Length < 12
                || Encoding.ASCII.GetString(bytes, 0, 4) != "RIFF"
                || Encoding.ASCII.GetString(bytes, 8, 4) != "WAVE")
            {
                error = "не WAV-файл: " + path;
                return null;
            }
            var pos = 12;
            var fmtOk = false;
            byte[]? data = null;
            while (pos + 8 <= bytes.Length)
            {
                var id = Encoding.ASCII.GetString(bytes, pos, 4);
                var size = BitConverter.ToInt32(bytes, pos + 4);
                var body = pos + 8;
                if (size < 0 || body + size > bytes.Length)
                {
                    error = "повреждённый WAV, chunk \"" + id + "\" выходит за файл: " + path;
                    return null;
                }
                if (id == "fmt ")
                {
                    if (size < 16)
                    {
                        error = "повреждённый WAV, короткий chunk \"fmt \": " + path;
                        return null;
                    }
                    var format = BitConverter.ToUInt16(bytes, body);
                    var channels = BitConverter.ToUInt16(bytes, body + 2);
                    var rate = BitConverter.ToInt32(bytes, body + 4);
                    var bits = BitConverter.ToUInt16(bytes, body + 14);
                    if (format != 1 || channels != 1 || rate != 16000 || bits != 16)
                    {
                        error = "неожиданный формат WAV \"" + path + "\": формат " + format
                            + ", каналов " + channels + ", частота " + rate + ", бит " + bits
                            + "; нужен PCM 1, моно, 16000 Гц, 16 бит";
                        return null;
                    }
                    fmtOk = true;
                }
                else if (id == "data" && data == null)
                {
                    data = new byte[size];
                    Buffer.BlockCopy(bytes, body, data, 0, size);
                }
                // Чанки выровнены до чётного размера.
                pos = body + size + (size & 1);
            }
            if (!fmtOk)
            {
                error = "в WAV нет chunk \"fmt \": " + path;
                return null;
            }
            if (data == null)
            {
                error = "в WAV нет chunk \"data\": " + path;
                return null;
            }
            return data;
        }
    }
}
