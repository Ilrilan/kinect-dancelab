using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using Vosk;

namespace DanceLab.Voice
{
    /// <summary>
    /// Слушатель голосовых команд (specs/player/voice-menu.md, T80): офлайн-распознавание
    /// Vosk по короткому словарю на процессоре (S85). Звук приходит из микрофонного захвата
    /// WasapiCapture (Start, S86) или напрямую в Feed без микрофона (фикстуры и регрессия).
    /// Обработку звука захвата делает CaptureResampler, разбор итогов распознавателя:
    /// VoskResultParser (T111f8sc4). Подача в распознаватель, живой путь куска захвата
    /// (FeedLive), создание распознавателя и повтор подачи без захвата живут в
    /// VoiceListener.Utterance.cs.
    /// События вызываются в том потоке, где шёл Feed (в захвате это поток NAudio): окно
    /// само переходит в свой поток (S88).
    /// </summary>
    public sealed partial class VoiceListener : IDisposable
    {
        /// <summary>Часть имени устройства записи по умолчанию: микрофонный массив сенсора (S86).</summary>
        public const string DefaultDevicePart = "Xbox NUI Sensor";

        /// <summary>Кусок звука в распознаватель: 3200 байт = 0.1 с, 16000 отсчётов по 2 байта.</summary>
        private const int FeedChunkBytes = 3200;

        /// <summary>Частота распознавания, Гц.</summary>
        private const int TargetRate = 16000;

        /// <summary>Байт в секунду потока распознавания: 16000 отсчётов по 2 байта.</summary>
        private const int BytesPerSec = 32000;

        static VoiceListener()
        {
            // Уровень «только предупреждения»: перечисления LogLevel в пакете Vosk нет,
            // native vosk_set_log_level принимает -1.
            Vosk.Vosk.SetLogLevel(-1);
        }

        public VoiceListener(string modelDir, VoicePhraseTable table)
        {
            _table = table ?? throw new ArgumentNullException(nameof(table));
            if (!ModelPresent(modelDir))
                throw new InvalidOperationException(
                    "Модель Vosk не найдена в каталоге \"" + modelDir + "\": нужны файлы am/final.mdl и ivector/final.ie (specs/player/voice-menu.md, S85).");
            _model = new Model(modelDir);
            _resampler = new CaptureResampler(FeedLive, level => Level?.Invoke(level));
        }

        /// <summary>Распознанная фраза из словаря: выполняется как кнопка (S87).</summary>
        public event Action<VoiceCommand>? Command;

        /// <summary>Любая итоговая фраза распознавания: текст и уверенность 0..1, в том числе не из словаря (S88).</summary>
        public event Action<string, double>? Heard;

        /// <summary>Уровень звука 0..1, не чаще 20 раз в секунду (S88).</summary>
        public event Action<double>? Level;

        private readonly VoicePhraseTable _table;

        /// <summary>Защита распознавателя и захвата: захват идёт в потоке NAudio, а Start и Stop в потоке окна.</summary>
        private readonly object _gate = new object();

        private Model? _model;
        private VoskRecognizer? _recognizer;
        private WasapiCapture? _capture;

        private readonly CaptureResampler _resampler;

        /// <summary>Буфер подачи в распознаватель: ровно по 3200 байт.</summary>
        private readonly byte[] _feedBuffer = new byte[FeedChunkBytes];
        private int _feedFill;

        /// <summary>Байт, поданных в распознаватель с последнего Start (конец фразы EndSec).</summary>
        private long _bytesFed;

        /// <summary>
        /// Слушать микрофон, чьё имя содержит devicePart без учёта регистра (S86): первое
        /// подходящее активное устройство записи; не найдено: InvalidOperationException с
        /// частью имени и списком доступных устройств. Повторный Start останавливает прежний
        /// захват; распознаватель создаётся заново.
        /// </summary>
        public void Start(string devicePart = DefaultDevicePart)
        {
            lock (_gate)
            {
                Stop();
                _resampler.Begin();
                var names = new List<string>();
                MMDevice? device = null;
                using (var enumerator = new MMDeviceEnumerator())
                {
                    foreach (var endpoint in enumerator.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active))
                    {
                        names.Add(endpoint.FriendlyName);
                        if (device == null && endpoint.FriendlyName.IndexOf(devicePart, StringComparison.OrdinalIgnoreCase) >= 0)
                            device = endpoint;
                    }
                }

                if (device == null)
                    throw new InvalidOperationException(
                        "Устройство записи с частью имени \"" + devicePart + "\" не найдено. Доступные устройства: " + string.Join("; ", names));
                EnsureRecognizer();
                var capture = new WasapiCapture(device);
                _resampler.SetStep((double)TargetRate / capture.WaveFormat.SampleRate);
                _capture = capture;
                capture.DataAvailable += OnDataAvailable;
                capture.StartRecording();
            }
        }

        /// <summary>Имена активных устройств записи, в порядке перечисления (S86).</summary>
        public static IReadOnlyList<string> Devices()
        {
            using (var enumerator = new MMDeviceEnumerator())
            {
                return enumerator
                    .EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active)
                    .Select(d => d.FriendlyName)
                    .ToList();
            }
        }

        /// <summary>Модель в каталоге: есть файлы am/final.mdl и ivector/final.ie (S85).</summary>
        public static bool ModelPresent(string modelDir)
        {
            return File.Exists(Path.Combine(modelDir, "am", "final.mdl"))
                && File.Exists(Path.Combine(modelDir, "ivector", "final.ie"));
        }

        /// <summary>
        /// Подать 16 кГц моно 16 бит со знаком; length не больше длины массива. Работает и
        /// без Start (фикстуры, регрессия): распознаватель создаётся при первой подаче.
        /// Звук подаётся в распознаватель ровно по 3200 байт. Без захвата подача всегда
        /// завершается Stop, поэтому следующий вызов идёт в новый распознаватель, а файл
        /// подаётся целиком одним вызовом: известные вызывающие так и делают
        /// (FeedFixture игры и тесты фикстур). С переключателем FixtureFeedRetry (по
        /// умолчанию выключен, ставят только FeedFixture игры и тесты) подача повторяется
        /// до команды словаря (FeedUtteranceCore), Heard зовётся один раз за принятый
        /// результат; возвращается итог подачи: команда словаря или число попыток.
        /// При активном захвате живой путь с микрофона не меняется.
        /// </summary>
        public UtteranceFeedResult Feed(byte[] pcm16kMono, int length)
        {
            if (pcm16kMono == null)
                throw new ArgumentNullException(nameof(pcm16kMono));
            if (length < 0 || length > pcm16kMono.Length)
                throw new ArgumentException("length отрицательный или больше длины массива pcm16kMono.", nameof(length));
            lock (_gate)
            {
                if (_capture == null)
                {
                    return FeedUtteranceCore(pcm16kMono, length);
                }

                Pump(pcm16kMono, length);
                return UtteranceFeedResult.Live;
            }
        }

        /// <summary>
        /// Остановить захват, дораспознать остаток буфера (FinalResult), освободить
        /// распознаватель и обнулить счётчик байт. Повторный Stop безвреден.
        /// </summary>
        public void Stop()
        {
            lock (_gate)
            {
                if (_capture != null)
                {
                    _capture.DataAvailable -= OnDataAvailable;
                    try
                    {
                        _capture.StopRecording();
                    }
                    finally
                    {
                        _capture.Dispose();
                        _capture = null;
                        _resampler.Reset();
                    }
                }

                if (_recognizer != null)
                {
                    if (_feedFill > 0)
                    {
                        _bytesFed += _feedFill;
                        _recognizer.AcceptWaveform(_feedBuffer, _feedFill);
                        _feedFill = 0;
                    }

                    HandleResult(_recognizer.FinalResult());
                    _recognizer.Dispose();
                    _recognizer = null;
                    _bytesFed = 0;
                }
            }
        }

        /// <summary>Остановить и освободить модель и распознаватель. Повторный вызов безвреден.</summary>
        public void Dispose()
        {
            Stop();
            if (_model != null)
            {
                _model.Dispose();
                _model = null;
            }
        }

        /// <summary>
        /// Разбор итога распознавателя (JSON) делает VoskResultParser: пустой текст
        /// игнорируется, битый JSON — фразы нет. EndSec: байт, поданных в распознаватель,
        /// делённое на 32000. Сначала Heard, затем Command для фразы словаря; в ветке
        /// повторов фикстуры Heard не зовётся, а откладывается до принятого результата:
        /// один вызов на подачу делает FeedUtteranceCore.
        /// </summary>
        private void HandleResult(string json)
        {
            var parsed = VoskResultParser.TryParse(json);
            if (parsed == null)
                return;
            if (string.IsNullOrEmpty(parsed.Value.Text))
                return;
            var endSec = _bytesFed / (double)BytesPerSec;
            if (_utteranceRetryActive)
            {
                // ветка повторов фикстуры: Heard откладывается до принятого результата,
                // подписчики получают одну строку на подачу, а не на каждом итоге попытки
                _utteranceHeardText = parsed.Value.Text;
                _utteranceHeardConf = parsed.Value.Confidence;
            }
            else
            {
                Heard?.Invoke(parsed.Value.Text, parsed.Value.Confidence);
            }

            var command = _table.Parse(parsed.Value.Text, parsed.Value.Confidence, endSec);
            if (command != null)
            {
                _utteranceMatched = true;
                _utteranceCommand = command;
                Command?.Invoke(command);
            }
        }

        private void OnDataAvailable(object? sender, WaveInEventArgs e)
        {
            var capture = _capture;
            if (capture == null)
                return;
            var format = capture.WaveFormat;
            _resampler.Process(e.Buffer, e.BytesRecorded, format.Channels);
        }
    }
}
