// T111f8si2: синтез фикстур вынесен из voice_probe/Program.cs, код перенесён слово в слово;
// печать идёт через делегат Action<string> (Program.Line).

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Speech.AudioFormat;
using System.Speech.Synthesis;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using DanceLab.Voice;

namespace VoiceProbe
{
    /// <summary>
    /// Синтез фикстур (T81, T110x2a): фразы словаря установленным русским голосом ru-RU
    /// в WAV 16 кГц моно 16 бит и manifest.json с парами файл-фраза.
    /// </summary>
    internal static class FixtureSynthesizer
    {
        /// <summary>
        /// Синтез фикстур (T81): фразы словаря установленным русским голосом ru-RU в WAV
        /// 16 кГц моно 16 бит, рядом manifest.json с парами файл-фраза в порядке словаря.
        /// Русского голоса нет: сообщение и код 2.
        /// </summary>
        internal static int SynthesizeFixtures(string dir, Action<string> line)
        {
            Directory.CreateDirectory(dir);
            using (var synth = new SpeechSynthesizer())
            {
                var russian = synth.GetInstalledVoices().Any(v =>
                    string.Equals(v.VoiceInfo.Culture.TwoLetterISOLanguageName, "ru", StringComparison.OrdinalIgnoreCase));
                if (!russian)
                {
                    line("русский голос синтеза не найден: нужен голос ru-RU (например, \"Microsoft Irina Desktop\")");
                    return 2;
                }
                synth.SelectVoiceByHints(VoiceGender.NotSet, VoiceAge.NotSet, 0, new CultureInfo("ru-RU"));
                var phrases = VoicePhraseTable.Default.Phrases;
                var manifest = new StringBuilder("[");
                var count = 0;
                for (var i = 0; i < phrases.Count; i++)
                {
                    var file = PhraseTransliterator.Transliterate(phrases[i]) + ".wav";
                    synth.SetOutputToWaveFile(
                        Path.Combine(dir, file),
                        new SpeechAudioFormatInfo(16000, AudioBitsPerSample.Sixteen, AudioChannel.Mono));
                    // В System.Speech текстовый метод называется Speak (SpeakText — это Microsoft.Speech).
                    synth.Speak(phrases[i]);
                    synth.SetOutputToNull();
                    count++;
                    if (i > 0)
                        manifest.Append(',');
                    manifest.Append("{\"file\":\"").Append(file).Append("\",\"phrase\":\"").Append(phrases[i]).Append("\"}");
                }
                manifest.Append(']');
                var manifestPath = Path.Combine(dir, "manifest.json");
                File.WriteAllText(manifestPath, manifest.ToString(), new UTF8Encoding(false));
                line("создано файлов: " + count);
                line("манифест: " + manifestPath);
            }
            return 0;
        }

        /// <summary>Запись манифеста фикстур: файл со звуком и фраза словаря (T110x2a).</summary>
        internal sealed class ManifestEntry
        {
            [JsonPropertyName("file")]
            public string File { get; set; } = "";

            [JsonPropertyName("phrase")]
            public string Phrase { get; set; } = "";
        }

        /// <summary>
        /// Дополнение фикстур (T110x2a): синтез только тех фраз словаря, для которых WAV ещё нет;
        /// существующие файлы не перезаписываются, новые записи добавляются в конец манифеста.
        /// Русского голоса нет: сообщение и код 2.
        /// </summary>
        internal static int SynthesizeNewFixtures(string dir, Action<string> line)
        {
            Directory.CreateDirectory(dir);
            var manifestPath = Path.Combine(dir, "manifest.json");
            var entries = new List<ManifestEntry>();
            if (File.Exists(manifestPath))
                entries = JsonSerializer.Deserialize<List<ManifestEntry>>(File.ReadAllBytes(manifestPath)) ?? new List<ManifestEntry>();
            var known = new HashSet<string>(entries.Select(e => e.File));
            using (var synth = new SpeechSynthesizer())
            {
                var russian = synth.GetInstalledVoices().Any(v =>
                    string.Equals(v.VoiceInfo.Culture.TwoLetterISOLanguageName, "ru", StringComparison.OrdinalIgnoreCase));
                if (!russian)
                {
                    line("русский голос синтеза не найден: нужен голос ru-RU (например, \"Microsoft Irina Desktop\")");
                    return 2;
                }
                synth.SelectVoiceByHints(VoiceGender.NotSet, VoiceAge.NotSet, 0, new CultureInfo("ru-RU"));
                foreach (var phrase in VoicePhraseTable.Default.Phrases)
                {
                    var file = PhraseTransliterator.Transliterate(phrase) + ".wav";
                    if (File.Exists(Path.Combine(dir, file)) || !known.Add(file))
                        continue;
                    synth.SetOutputToWaveFile(
                        Path.Combine(dir, file),
                        new SpeechAudioFormatInfo(16000, AudioBitsPerSample.Sixteen, AudioChannel.Mono));
                    // В System.Speech текстовый метод называется Speak (SpeakText — это Microsoft.Speech).
                    synth.Speak(phrase);
                    synth.SetOutputToNull();
                    entries.Add(new ManifestEntry { File = file, Phrase = phrase });
                    line("создано: " + file);
                }
            }

            File.WriteAllText(manifestPath, JsonSerializer.Serialize(entries), new UTF8Encoding(false));
            line("всего записей в манифесте: " + entries.Count);
            line("манифест: " + manifestPath);
            return 0;
        }
    }
}
