using System;
using System.IO;
using System.Text;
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
        private static readonly object WriteLock = new object();

        private static StreamWriter? _log;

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
                    return FixtureSynthesizer.SynthesizeNewFixtures(ttsNewDir, Line);
                if (fixturesDir != null)
                    return FixtureChecker.CheckFixtures(fixturesDir, root, modelDir, Line);
                if (ttsDir != null)
                    return FixtureSynthesizer.SynthesizeFixtures(ttsDir, Line);
                if (wavPath != null)
                    return MicrophoneListener.RecognizeFile(wavPath, root, modelDir, Line);
                if (listen)
                    return MicrophoneListener.ListenMicrophone(seconds, devicePart, root, modelDir, Line);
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

        /// <summary>Каталог модели по умолчанию: data/models/vosk-model-ru-0.42 от корня (T81, T85).</summary>
        internal static string DefaultModelPath(string? root)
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
