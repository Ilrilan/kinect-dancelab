// T111f8si2: режимы прослушивания вынесены из voice_probe/Program.cs, код перенесён слово в слово;
// печать идёт через делегат Action<string> (Program.Line).

using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Threading;
using DanceLab.Voice;

namespace VoiceProbe
{
    /// <summary>Режимы прослушивания (T81): распознавание звукового файла и микрофона.</summary>
    internal static class MicrophoneListener
    {
        // Часы уровня звука: печатать не чаще 5 раз в секунду.
        private static readonly Stopwatch LevelClock = new Stopwatch();

        /// <summary>
        /// Распознать звуковой файл (T81): WAV 16 кГц моно 16 бит со знаком, весь массив в
        /// Feed, затем Stop; печать по Heard, секунды конца из Command. Модель грузится здесь.
        /// </summary>
        internal static int RecognizeFile(string wavPath, string? root, string? modelDir, Action<string> line)
        {
            if (!File.Exists(wavPath))
            {
                line("файл не найден: " + wavPath);
                return 2;
            }
            var data = WavReader.ReadWavPcm16kMono(wavPath, out var error);
            if (data == null)
            {
                line(error!);
                return 2;
            }
            var model = modelDir ?? Program.DefaultModelPath(root);
            try
            {
                using (var listener = new VoiceListener(model, VoicePhraseTable.Default))
                {
                    var print = new PendingPrintBuffer(line);
                    listener.Heard += print.OnHeard;
                    listener.Command += print.OnCommand;
                    listener.Feed(data, data.Length);
                    listener.Stop();
                    print.FlushPending();
                }
            }
            catch (InvalidOperationException ex)
            {
                line(ex.Message);
                return 2;
            }
            return 0;
        }

        /// <summary>
        /// Слушать микрофон заданное число секунд и выйти (T81): уровень не чаще 5 раз в
        /// секунду, фразы как в --wav. Устройство не найдено или модели нет: текст
        /// исключения и код 2.
        /// </summary>
        internal static int ListenMicrophone(int seconds, string devicePart, string? root, string? modelDir, Action<string> line)
        {
            var model = modelDir ?? Program.DefaultModelPath(root);
            try
            {
                using (var listener = new VoiceListener(model, VoicePhraseTable.Default))
                {
                    var print = new PendingPrintBuffer(line);
                    listener.Heard += print.OnHeard;
                    listener.Command += print.OnCommand;
                    listener.Level += level => OnLevel(level, line);
                    listener.Start(devicePart);
                    line("слушаю микрофон " + seconds + " с, устройство: " + devicePart);
                    LevelClock.Restart();
                    Thread.Sleep(seconds * 1000);
                    listener.Stop();
                    print.FlushPending();
                }
            }
            catch (InvalidOperationException ex)
            {
                line(ex.Message);
                return 2;
            }
            return 0;
        }

        /// <summary>Уровень звука: не чаще 5 раз в секунду (T81).</summary>
        private static void OnLevel(double level, Action<string> line)
        {
            if (LevelClock.ElapsedMilliseconds < 200)
                return;
            LevelClock.Restart();
            line("уровень " + level.ToString("0.00", CultureInfo.InvariantCulture));
        }
    }
}
