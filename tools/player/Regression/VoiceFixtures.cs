// Regression/VoiceFixtures.cs — файлы фикстур голоса (T111f8sd9, выделено из
// Regression/Drivers.cs): звук фикстуры WAV и путь файла по manifest.json.
// Окна не читает: корень репозитория передаёт вызывающий.
using System;
using System.IO;
using System.Text.Json;

namespace DanceLab.Player
{
    /// <summary>Файлы фикстур голоса (T82, T93): звук WAV и пути по manifest.json.</summary>
    internal static class VoiceFixtures
    {
        /// <summary>Звук фикстуры голоса (T82): данные chunk «data» файла WAV 16 кГц, моно, 16 бит.</summary>
        internal static byte[] ReadPcm16(string path)
        {
            var file = File.ReadAllBytes(path);
            var offset = 12;
            while (offset + 8 <= file.Length)
            {
                var id = System.Text.Encoding.ASCII.GetString(file, offset, 4);
                var size = BitConverter.ToInt32(file, offset + 4);
                if (id == "data")
                {
                    var length = Math.Min(size, file.Length - offset - 8);
                    var pcm = new byte[length];
                    Array.Copy(file, offset + 8, pcm, 0, length);
                    return pcm;
                }

                offset += 8 + size + (size & 1);
            }

            throw new InvalidDataException("В файле нет звуковых данных: " + path);
        }

        /// <summary>Путь файла фикстуры голоса по основной фразе из manifest.json (T93);
        /// манифеста или записи нет — null. repoRoot — корень репозитория (RepoRoot окна).</summary>
        internal static string? FindPath(string repoRoot, string phrase)
        {
            var manifestPath = RepoPaths.Resolve(repoRoot, "data/voice-fixtures/manifest.json");
            if (!File.Exists(manifestPath))
            {
                return null;
            }

            using var manifest = JsonDocument.Parse(File.ReadAllBytes(manifestPath));
            foreach (var item in manifest.RootElement.EnumerateArray())
            {
                if (item.TryGetProperty("phrase", out var p) && p.GetString() == phrase
                    && item.TryGetProperty("file", out var file) && file.ValueKind == JsonValueKind.String)
                {
                    return RepoPaths.Resolve(repoRoot, Path.Combine("data", "voice-fixtures", file.GetString()!));
                }
            }

            return null;
        }
    }
}
