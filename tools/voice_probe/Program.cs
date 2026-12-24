using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Speech.AudioFormat;
using System.Speech.Synthesis;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using DanceLab.Voice;

namespace VoiceProbe
{
    /// <summary>
    /// Инструмент пробы голоса (specs/player/trial-voice-menu.md, S91, T81): устройства
    /// записи, синтез звуковых фикстур русским голосом, распознавание звукового файла,
    /// слушание микрофона. Консоль без окна; отчёт дублируется в data/preview/voice-probe.log.
    /// </summary>
    internal static class Program
    {
        private static readonly object StateLock = new object();
        private static readonly object WriteLock = new object();

        private static StreamWriter? _log;

        // Часы уровня звука: печатать не чаще 5 раз в секунду.
        private static readonly Stopwatch LevelClock = new Stopwatch();

        private static int Main(string[] args)
        {
            Console.OutputEncoding = new UTF8Encoding(false);
            var root = FindRoot();
            OpenLog(root);
            try
            {
                Line("=== voice_probe " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ===");
                string? ttsDir = null;
                string? ttsNewDir = null;
                string? fixturesDir = null;
                string? wavPath = null;
                string? modelDir = null;
                var devicePart = VoiceListener.DefaultDevicePart;
                var list = false;
                var listen = false;
                var seconds = 15;
                for (var i = 0; i < args.Length; i++)
                {
                    switch (args[i])
                    {
                        case "--list":
                            list = true;
                            break;
                        case "--tts":
                        case "--tts-new":
                        case "--fixtures":
                        case "--wav":
                        case "--device":
                        case "--model":
                            if (i + 1 >= args.Length)
                            {
                                Line("не задано значение для " + args[i]);
                                PrintHelp();
                                return 2;
                            }
                            if (args[i] == "--tts")
                                ttsDir = args[++i];
                            else if (args[i] == "--tts-new")
                                ttsNewDir = args[++i];
                            else if (args[i] == "--fixtures")
                                fixturesDir = args[++i];
                            else if (args[i] == "--wav")
                                wavPath = args[++i];
                            else if (args[i] == "--device")
                                devicePart = args[++i];
                            else
                                modelDir = args[++i];
                            break;
                        case "--seconds":
                            listen = true;
                            // --seconds без числа: 15 секунд по умолчанию.
                            if (i + 1 < args.Length && !args[i + 1].StartsWith("--", StringComparison.Ordinal))
                            {
                                if (!int.TryParse(args[++i], out seconds) || seconds <= 0)
                                {
                                    Line("неверное число секунд: " + args[i]);
                                    return 2;
                                }
                            }
                            break;
                        default:
                            Line("неизвестный аргумент: " + args[i]);
                            PrintHelp();
                            return 2;
                    }
                }

                // Режимы не смешиваются: побеждает первый заданный по этому порядку.
                if (list)
                    return ListDevices();
                if (ttsNewDir != null)
                    return SynthesizeNewFixtures(ttsNewDir);
                if (fixturesDir != null)
                    return CheckFixtures(fixturesDir, root, modelDir);
                if (ttsDir != null)
                    return SynthesizeFixtures(ttsDir);
                if (wavPath != null)
                    return RecognizeFile(wavPath, root, modelDir);
                if (listen)
                    return ListenMicrophone(seconds, devicePart, root, modelDir);
                PrintHelp();
                return 0;
            }
            finally
            {
                lock (WriteLock)
                {
                    _log?.Dispose();
                    _log = null;
                }
            }
        }

        /// <summary>Справка по аргументам (T81).</summary>
        private static void PrintHelp()
        {
            Line("voice_probe — проба голосовых команд (specs/player/trial-voice-menu.md, S91, T81)");
            Line("  --list             список устройств записи");
            Line("  --tts <каталог>    синтезировать фразы словаря русским голосом (WAV 16 кГц моно 16 бит и manifest.json)");
            Line("  --tts-new <каталог>  синтезировать только фразы без WAV и дополнить manifest.json (существующее не трогается)");
            Line("  --fixtures <каталог>  проверить фикстуры манифеста: узнаются ли своими действиями (итог «N из M»)");
            Line("  --wav <файл>       распознать звуковой файл (WAV 16 кГц моно 16 бит)");
            Line("  --seconds N        слушать микрофон N секунд (по умолчанию 15)");
            Line("  --device <часть>   часть имени устройства записи (по умолчанию \"Xbox NUI Sensor\")");
            Line("  --model <каталог>  каталог модели Vosk (по умолчанию data/models/vosk-model-ru-0.42)");
        }

        /// <summary>Список устройств записи, по одному в строке (T81).</summary>
        private static int ListDevices()
        {
            var devices = VoiceListener.Devices();
            if (devices.Count == 0)
            {
                Line("устройств записи нет");
                return 0;
            }
            foreach (var name in devices)
                Line(name);
            return 0;
        }

        /// <summary>
        /// Синтез фикстур (T81): фразы словаря установленным русским голосом ru-RU в WAV
        /// 16 кГц моно 16 бит, рядом manifest.json с парами файл-фраза в порядке словаря.
        /// Русского голоса нет: сообщение и код 2.
        /// </summary>
        private static int SynthesizeFixtures(string dir)
        {
            Directory.CreateDirectory(dir);
            using (var synth = new SpeechSynthesizer())
            {
                var russian = synth.GetInstalledVoices().Any(v =>
                    string.Equals(v.VoiceInfo.Culture.TwoLetterISOLanguageName, "ru", StringComparison.OrdinalIgnoreCase));
                if (!russian)
                {
                    Line("русский голос синтеза не найден: нужен голос ru-RU (например, \"Microsoft Irina Desktop\")");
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
                Line("создано файлов: " + count);
                Line("манифест: " + manifestPath);
            }
            return 0;
        }

        /// <summary>Запись манифеста фикстур: файл со звуком и фраза словаря (T110x2a).</summary>
        private sealed class ManifestEntry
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
        private static int SynthesizeNewFixtures(string dir)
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
                    Line("русский голос синтеза не найден: нужен голос ru-RU (например, \"Microsoft Irina Desktop\")");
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
                    Line("создано: " + file);
                }
            }

            File.WriteAllText(manifestPath, JsonSerializer.Serialize(entries), new UTF8Encoding(false));
            Line("всего записей в манифесте: " + entries.Count);
            Line("манифест: " + manifestPath);
            return 0;
        }

        /// <summary>
        /// Проверка фикстур (T110x2a): каждая WAV манифеста подаётся в один слушатель (модель
        /// грузится один раз); команда должна прийти ровно одна и с действием своей фразы
        /// словаря. По строке на фикстуру и итог «N из M». Модели нет: сообщение и код 2.
        /// </summary>
        private static int CheckFixtures(string dir, string? root, string? modelDir)
        {
            var manifestPath = Path.Combine(dir, "manifest.json");
            if (!File.Exists(manifestPath))
            {
                Line("манифест не найден: " + manifestPath);
                return 2;
            }
            var entries = JsonSerializer.Deserialize<List<ManifestEntry>>(File.ReadAllBytes(manifestPath)) ?? new List<ManifestEntry>();
            if (entries.Count == 0)
            {
                Line("манифест пуст: " + manifestPath);
                return 2;
            }
            var model = modelDir ?? DefaultModelPath(root);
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
                            Line("ФАЙЛ: " + error);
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
                            Line("ok \"" + entry.Phrase + "\" → " + details
                                + ", уверенность " + commands[0].Confidence.ToString("0.00", CultureInfo.InvariantCulture));
                        }
                        else
                        {
                            var heard = commands.Count == 1 ? "действие " + commands[0].Action : "команд " + commands.Count;
                            Line("FAIL \"" + entry.Phrase + "\": " + heard);
                        }
                    }
                }
            }
            catch (InvalidOperationException ex)
            {
                Line(ex.Message);
                return 2;
            }
            Line("узнаются своими действиями: " + ok + " из " + entries.Count);
            return ok == entries.Count ? 0 : 1;
        }

        /// <summary>
        /// Распознать звуковой файл (T81): WAV 16 кГц моно 16 бит со знаком, весь массив в
        /// Feed, затем Stop; печать по Heard, секунды конца из Command. Модель грузится здесь.
        /// </summary>
        private static int RecognizeFile(string wavPath, string? root, string? modelDir)
        {
            if (!File.Exists(wavPath))
            {
                Line("файл не найден: " + wavPath);
                return 2;
            }
            var data = WavReader.ReadWavPcm16kMono(wavPath, out var error);
            if (data == null)
            {
                Line(error!);
                return 2;
            }
            var model = modelDir ?? DefaultModelPath(root);
            try
            {
                using (var listener = new VoiceListener(model, VoicePhraseTable.Default))
                {
                    var print = new PendingPrintBuffer(Line);
                    listener.Heard += print.OnHeard;
                    listener.Command += print.OnCommand;
                    listener.Feed(data, data.Length);
                    listener.Stop();
                    print.FlushPending();
                }
            }
            catch (InvalidOperationException ex)
            {
                Line(ex.Message);
                return 2;
            }
            return 0;
        }

        /// <summary>
        /// Слушать микрофон заданное число секунд и выйти (T81): уровень не чаще 5 раз в
        /// секунду, фразы как в --wav. Устройство не найдено или модели нет: текст
        /// исключения и код 2.
        /// </summary>
        private static int ListenMicrophone(int seconds, string devicePart, string? root, string? modelDir)
        {
            var model = modelDir ?? DefaultModelPath(root);
            try
            {
                using (var listener = new VoiceListener(model, VoicePhraseTable.Default))
                {
                    var print = new PendingPrintBuffer(Line);
                    listener.Heard += print.OnHeard;
                    listener.Command += print.OnCommand;
                    listener.Level += OnLevel;
                    listener.Start(devicePart);
                    Line("слушаю микрофон " + seconds + " с, устройство: " + devicePart);
                    LevelClock.Restart();
                    Thread.Sleep(seconds * 1000);
                    listener.Stop();
                    print.FlushPending();
                }
            }
            catch (InvalidOperationException ex)
            {
                Line(ex.Message);
                return 2;
            }
            return 0;
        }

        /// <summary>Уровень звука: не чаще 5 раз в секунду (T81).</summary>
        private static void OnLevel(double level)
        {
            if (LevelClock.ElapsedMilliseconds < 200)
                return;
            LevelClock.Restart();
            Line("уровень " + level.ToString("0.00", CultureInfo.InvariantCulture));
        }

        /// <summary>Каталог модели по умолчанию: data/models/vosk-model-ru-0.42 от корня (T81, T85).</summary>
        private static string DefaultModelPath(string? root)
        {
            return Path.Combine(root ?? Directory.GetCurrentDirectory(), "data", "models", "vosk-model-ru-0.42");
        }

        /// <summary>Корень репозитория: вверх от каталога программы до DanceLab.sln (T81).</summary>
        private static string? FindRoot()
        {
            var dir = AppContext.BaseDirectory;
            while (!string.IsNullOrEmpty(dir))
            {
                dir = dir.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                if (File.Exists(Path.Combine(dir, "DanceLab.sln")))
                    return dir;
                dir = Path.GetDirectoryName(dir);
            }
            return null;
        }

        /// <summary>Отчёт дублируется в data/preview/voice-probe.log, файл дополняется при каждом запуске (T81).</summary>
        private static void OpenLog(string? root)
        {
            if (root == null)
                return;
            var dir = Path.Combine(root, "data", "preview");
            Directory.CreateDirectory(dir);
            _log = new StreamWriter(Path.Combine(dir, "voice-probe.log"), true, new UTF8Encoding(false));
            _log.AutoFlush = true;
        }

        /// <summary>Строка в консоль и в лог одновременно.</summary>
        private static void Line(string text)
        {
            lock (WriteLock)
            {
                Console.WriteLine(text);
                _log?.WriteLine(text);
            }
        }
    }
}
