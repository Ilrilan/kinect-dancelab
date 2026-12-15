using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Speech.AudioFormat;
using System.Speech.Synthesis;
using System.Text;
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

        // Печать по Heard (T81): фраза запоминается; секунды конца приходят из Command сразу
        // после Heard, тогда же фраза печатается; фразы вне словаря печатаются при следующей
        // фразе или в конце прогона.
        private static string? _pendingText;
        private static double _pendingConfidence;
        private static VoiceCommand? _pendingCommand;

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
            Line("  --wav <файл>       распознать звуковой файл (WAV 16 кГц моно 16 бит)");
            Line("  --seconds N        слушать микрофон N секунд (по умолчанию 15)");
            Line("  --device <часть>   часть имени устройства записи (по умолчанию \"Xbox NUI Sensor\")");
            Line("  --model <каталог>  каталог модели Vosk (по умолчанию data/models/vosk-model-small-ru-0.22)");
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
                    var file = Transliterate(phrases[i]) + ".wav";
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
            var data = ReadWavPcm16kMono(wavPath, out var error);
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
                    listener.Heard += OnHeard;
                    listener.Command += OnCommand;
                    listener.Feed(data, data.Length);
                    listener.Stop();
                    FlushPending();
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
                    listener.Heard += OnHeard;
                    listener.Command += OnCommand;
                    listener.Level += OnLevel;
                    listener.Start(devicePart);
                    Line("слушаю микрофон " + seconds + " с, устройство: " + devicePart);
                    LevelClock.Restart();
                    Thread.Sleep(seconds * 1000);
                    listener.Stop();
                    FlushPending();
                }
            }
            catch (InvalidOperationException ex)
            {
                Line(ex.Message);
                return 2;
            }
            return 0;
        }

        private static void OnHeard(string text, double confidence)
        {
            FlushPending();
            lock (StateLock)
            {
                _pendingText = text;
                _pendingConfidence = confidence;
                _pendingCommand = null;
            }
        }

        private static void OnCommand(VoiceCommand command)
        {
            lock (StateLock)
            {
                _pendingCommand = command;
            }
            FlushPending();
        }

        /// <summary>Печать одной фразы: секунды конца (если известны), уверенность, текст, действие команды.</summary>
        private static void FlushPending()
        {
            string? text;
            double confidence;
            VoiceCommand? command;
            lock (StateLock)
            {
                text = _pendingText;
                confidence = _pendingConfidence;
                command = _pendingCommand;
                _pendingText = null;
                _pendingCommand = null;
            }
            if (text == null)
                return;
            var conf = confidence.ToString("0.00", CultureInfo.InvariantCulture);
            if (command != null)
            {
                var details = command.Action.ToString();
                if (command.GenreCode != null)
                    details += " " + command.GenreCode;
                if (command.TypeNumber != null)
                    details += " тип " + command.TypeNumber.Value;
                Line("конец " + command.EndSec.ToString("0.00", CultureInfo.InvariantCulture)
                    + " с, уверенность " + conf + ", \"" + text + "\", действие " + details);
            }
            else
            {
                Line("конец -, уверенность " + conf + ", \"" + text + "\"");
            }
        }

        /// <summary>Уровень звука: не чаще 5 раз в секунду (T81).</summary>
        private static void OnLevel(double level)
        {
            if (LevelClock.ElapsedMilliseconds < 200)
                return;
            LevelClock.Restart();
            Line("уровень " + level.ToString("0.00", CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Разбор WAV вручную (T81): chunk «fmt » проверяется (PCM 1, каналов 1, 16000 Гц,
        /// 16 бит), звук берётся из chunk «data»; не совпадает: сообщение в error и null.
        /// </summary>
        private static byte[]? ReadWavPcm16kMono(string path, out string? error)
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

        /// <summary>Имя файла из фразы: латиница, пробел в подчёркивание, прочий символ пропускается (T81).</summary>
        private static string Transliterate(string phrase)
        {
            var builder = new StringBuilder();
            foreach (var ch in phrase)
            {
                if (ch == ' ')
                {
                    builder.Append('_');
                    continue;
                }
                var latin = TransliterateLetter(ch);
                if (latin != null)
                    builder.Append(latin);
            }
            return builder.ToString();
        }

        /// <summary>Таблица транслитерации T81, строчные буквы словаря; прочий символ: null.</summary>
        private static string? TransliterateLetter(char ch)
        {
            switch (ch)
            {
                case 'а': return "a";
                case 'б': return "b";
                case 'в': return "v";
                case 'г': return "g";
                case 'д': return "d";
                case 'е': return "e";
                case 'ё': return "e";
                case 'ж': return "zh";
                case 'з': return "z";
                case 'и': return "i";
                case 'й': return "y";
                case 'к': return "k";
                case 'л': return "l";
                case 'м': return "m";
                case 'н': return "n";
                case 'о': return "o";
                case 'п': return "p";
                case 'р': return "r";
                case 'с': return "s";
                case 'т': return "t";
                case 'у': return "u";
                case 'ф': return "f";
                case 'х': return "h";
                case 'ц': return "c";
                case 'ч': return "ch";
                case 'ш': return "sh";
                case 'щ': return "sch";
                case 'ъ': return "";
                case 'ы': return "y";
                case 'ь': return "";
                case 'э': return "e";
                case 'ю': return "yu";
                case 'я': return "ya";
                default: return null;
            }
        }

        /// <summary>Каталог модели по умолчанию: data/models/vosk-model-small-ru-0.22 от корня (T81).</summary>
        private static string DefaultModelPath(string? root)
        {
            return Path.Combine(root ?? Directory.GetCurrentDirectory(), "data", "models", "vosk-model-small-ru-0.22");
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
