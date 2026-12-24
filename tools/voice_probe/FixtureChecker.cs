// T111f8si2: проверка фикстур вынесена из voice_probe/Program.cs, код перенесён слово в слово;
// печать идёт через делегат Action<string> (Program.Line).

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using DanceLab.Voice;

namespace VoiceProbe
{
    /// <summary>
    /// Проверка фикстур (T110x2a): WAV из манифеста подаются в один слушатель,
    /// команда должна прийти ровно одна и с действием своей фразы словаря.
    /// </summary>
    internal static class FixtureChecker
    {
        /// <summary>
        /// Проверка фикстур (T110x2a): каждая WAV манифеста подаётся в один слушатель (модель
        /// грузится один раз); команда должна прийти ровно одна и с действием своей фразы
        /// словаря. По строке на фикстуру и итог «N из M». Модели нет: сообщение и код 2.
        /// </summary>
        internal static int CheckFixtures(string dir, string? root, string? modelDir, Action<string> line)
        {
            var manifestPath = Path.Combine(dir, "manifest.json");
            if (!File.Exists(manifestPath))
            {
                line("манифест не найден: " + manifestPath);
                return 2;
            }
            var entries = JsonSerializer.Deserialize<List<FixtureSynthesizer.ManifestEntry>>(File.ReadAllBytes(manifestPath)) ?? new List<FixtureSynthesizer.ManifestEntry>();
            if (entries.Count == 0)
            {
                line("манифест пуст: " + manifestPath);
                return 2;
            }
            var model = modelDir ?? Program.DefaultModelPath(root);
            var ok = 0;
            try
            {
                using (var listener = new VoiceListener(model, VoicePhraseTable.Default))
                {
                    var commands = new List<VoiceCommand>();
                    listener.Command += commands.Add;
                    foreach (var entry in entries)
                    {
                        var wavPath = Path.Combine(dir, entry.File);
                        var data = WavReader.ReadWavPcm16kMono(wavPath, out var error);
                        if (data == null)
                        {
                            line("ФАЙЛ: " + error);
                            continue;
                        }
                        commands.Clear();
                        listener.Feed(data, data.Length);
                        listener.Stop();
                        var expected = VoicePhraseTable.Default.Parse(entry.Phrase, 1.0, 0.0);
                        if (expected != null && commands.Count == 1
                            && commands[0].Action == expected.Action
                            && string.Equals(commands[0].GenreCode, expected.GenreCode, StringComparison.Ordinal)
                            && commands[0].TypeNumber == expected.TypeNumber)
                        {
                            ok++;
                            var details = expected.Action.ToString();
                            if (expected.GenreCode != null)
                                details += " " + expected.GenreCode;
                            if (expected.TypeNumber != null)
                                details += " тип " + expected.TypeNumber.Value;
                            line("ok \"" + entry.Phrase + "\" → " + details
                                + ", уверенность " + commands[0].Confidence.ToString("0.00", CultureInfo.InvariantCulture));
                        }
                        else
                        {
                            var heard = commands.Count == 1 ? "действие " + commands[0].Action : "команд " + commands.Count;
                            line("FAIL \"" + entry.Phrase + "\": " + heard);
                        }
                    }
                }
            }
            catch (InvalidOperationException ex)
            {
                line(ex.Message);
                return 2;
            }
            line("узнаются своими действиями: " + ok + " из " + entries.Count);
            return ok == entries.Count ? 0 : 1;
        }
    }
}
