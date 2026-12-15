using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using Vosk;

namespace DanceLab.Voice
{
    /// <summary>
    /// Слушатель голосовых команд (specs/player/trial-voice-menu.md, T80): офлайн-распознавание
    /// Vosk по короткому словарю на процессоре (S85). Звук приходит из микрофонного захвата
    /// WasapiCapture (Start, S86) или напрямую в Feed без микрофона (фикстуры и регрессия).
    /// События вызываются в том потоке, где шёл Feed (в захвате это поток NAudio): окно
    /// само переходит в свой поток (S88).
    /// </summary>
    public sealed class VoiceListener : IDisposable
    {
        /// <summary>Часть имени устройства записи по умолчанию: микрофонный массив сенсора (S86).</summary>
        public const string DefaultDevicePart = "Xbox NUI Sensor";

        /// <summary>Кусок звука в распознаватель: 3200 байт = 0.1 с, 16000 отсчётов по 2 байта.</summary>
        private const int FeedChunkBytes = 3200;

        /// <summary>Кусок звука из захвата в Feed, не больше.</summary>
        private const int CaptureChunkBytes = 6400;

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
                    "Модель Vosk не найдена в каталоге \"" + modelDir + "\": нужны файлы am/final.mdl и ivector/final.ie (specs/player/trial-voice-menu.md, S85).");
            _model = new Model(modelDir);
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

        /// <summary>Буфер подачи в распознаватель: ровно по 3200 байт.</summary>
        private readonly byte[] _feedBuffer = new byte[FeedChunkBytes];
        private int _feedFill;

        /// <summary>Байт, поданных в распознаватель с последнего Start (конец фразы EndSec).</summary>
        private long _bytesFed;

        /// <summary>Моно отсчёты захвата, ждущие передискретизации, вместе с последним отсчётом прежнего вызова.</summary>
        private readonly List<double> _pending = new List<double>();

        /// <summary>Позиция следующего выходного отсчёта в потоке входных отсчётов.</summary>
        private double _resamplePos;

        /// <summary>Шаг передискретизации: 16000 / частота устройства.</summary>
        private double _resampleStep = 1.0;

        private readonly byte[] _captureBuffer = new byte[CaptureChunkBytes];
        private int _captureFill;

        private readonly Stopwatch _levelStopwatch = new Stopwatch();
        private double _levelSum;
        private long _levelCount;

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
                _levelStopwatch.Restart();
                _resamplePos = 0;
                _pending.Clear();
                _captureFill = 0;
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
                _resampleStep = (double)TargetRate / capture.WaveFormat.SampleRate;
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
        /// Звук подаётся в распознаватель ровно по 3200 байт.
        /// </summary>
        public void Feed(byte[] pcm16kMono, int length)
        {
            if (pcm16kMono == null)
                throw new ArgumentNullException(nameof(pcm16kMono));
            if (length < 0 || length > pcm16kMono.Length)
                throw new ArgumentException("length отрицательный или больше длины массива pcm16kMono.", nameof(length));
            lock (_gate)
            {
                EnsureRecognizer();
                var offset = 0;
                while (offset < length)
                {
                    var take = Math.Min(FeedChunkBytes - _feedFill, length - offset);
                    Buffer.BlockCopy(pcm16kMono, offset, _feedBuffer, _feedFill, take);
                    _feedFill += take;
                    offset += take;
                    if (_feedFill == FeedChunkBytes)
                        AcceptFeedChunk();
                }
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
                        _resamplePos = 0;
                        _pending.Clear();
                        _captureFill = 0;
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

        private void EnsureRecognizer()
        {
            if (_recognizer != null)
                return;
            // Сигнатура пакета принимает Single (частота float), литерал с суффиксом f:
            // неявного преобразования double-константы в C# 10 нет.
            // Без грамматики: пакетная обёртка маршалит строку грамматики в ANSI, на русской
            // Windows (кодовая страница 1251) слова кириллицы искажаются и libvosk не находит
            // их в словаре модели (2026-12-15, прогон: «Ignoring word missing in vocabulary»
            // на каждую фразу). Фразы словаря отбирает VoicePhraseTable.Parse по итоговому
            // тексту; SetWords включает массив result с conf в итоге.
            _recognizer = new VoskRecognizer(_model!, 16000.0f);
            _recognizer.SetWords(true);
        }

        private void AcceptFeedChunk()
        {
            _feedFill = 0;
            if (_recognizer == null)
                return;
            _bytesFed += FeedChunkBytes;
            if (_recognizer.AcceptWaveform(_feedBuffer, FeedChunkBytes))
                HandleResult(_recognizer.Result());
        }

        /// <summary>
        /// Разбор итога распознавателя (JSON): text (нет свойства: пустая строка), уверенность
        /// как среднее conf по массиву result (массива нет или пуст: 0). Пустой текст
        /// игнорируется. EndSec: байт, поданных в распознаватель, делённое на 32000. Сначала
        /// Heard, затем Command для фразы словаря.
        /// </summary>
        private void HandleResult(string json)
        {
            var text = "";
            var confidence = 0.0;
            try
            {
                using (var document = JsonDocument.Parse(json))
                {
                    var root = document.RootElement;
                    if (root.ValueKind == JsonValueKind.Object)
                    {
                        if (root.TryGetProperty("text", out var textElement) && textElement.ValueKind == JsonValueKind.String)
                            text = textElement.GetString() ?? "";
                        if (root.TryGetProperty("result", out var resultElement) && resultElement.ValueKind == JsonValueKind.Array)
                        {
                            var sum = 0.0;
                            var count = 0;
                            foreach (var item in resultElement.EnumerateArray())
                            {
                                if (item.ValueKind == JsonValueKind.Object
                                    && item.TryGetProperty("conf", out var confElement)
                                    && confElement.ValueKind == JsonValueKind.Number
                                    && confElement.TryGetDouble(out var conf))
                                {
                                    sum += conf;
                                    count++;
                                }
                            }

                            if (count > 0)
                                confidence = sum / count;
                        }
                    }
                }
            }
            catch (JsonException)
            {
                return; // итог распознавателя не разобрался: фразы нет, поток захвата не должен падать
            }

            if (string.IsNullOrEmpty(text))
                return;
            var endSec = _bytesFed / (double)BytesPerSec;
            Heard?.Invoke(text, confidence);
            var command = _table.Parse(text, confidence, endSec);
            if (command != null)
                Command?.Invoke(command);
        }

        private void OnDataAvailable(object? sender, WaveInEventArgs e)
        {
            var capture = _capture;
            if (capture == null)
                return;
            var format = capture.WaveFormat;
            var bytesPerFrame = 4 * format.Channels;
            var frames = e.BytesRecorded / bytesPerFrame;
            for (var frame = 0; frame < frames; frame++)
            {
                var sum = 0.0;
                for (var channel = 0; channel < format.Channels; channel++)
                    sum += BitConverter.ToSingle(e.Buffer, frame * bytesPerFrame + channel * 4);
                _pending.Add(sum / format.Channels);
            }
            // Линейная передискретизация в 16 кГц: выходной отсчёт на позиции _resamplePos
            // интерполируется между соседними входными, позиция растёт шагом _resampleStep.
            while (_resamplePos + 1.0 < _pending.Count)
            {
                var index = (int)_resamplePos;
                var fraction = _resamplePos - index;
                var value = _pending[index] + (_pending[index + 1] - _pending[index]) * fraction;
                _levelSum += value * value;
                _levelCount++;
                AppendCaptureSample(value);
                _resamplePos += _resampleStep;
            }
            // Потреблённые отсчёты сбрасываются, последний остаётся соседом для следующего вызова.
            var consumed = Math.Min((int)_resamplePos, _pending.Count);
            if (consumed > 0)
            {
                _pending.RemoveRange(0, consumed);
                _resamplePos -= consumed;
            }
            if (_captureFill > 0)
            {
                Feed(_captureBuffer, _captureFill);
                _captureFill = 0;
            }
            RaiseLevel();
        }

        /// <summary>Ограничить значение -1..1, округлить до Int16 и накопить в буфер подачи (куски не больше 6400 байт).</summary>
        private void AppendCaptureSample(double value)
        {
            var clamped = Math.Max(-1.0, Math.Min(1.0, value));
            var sample = (short)Math.Round(clamped * 32767.0);
            var bytes = BitConverter.GetBytes(sample);
            _captureBuffer[_captureFill] = bytes[0];
            _captureBuffer[_captureFill + 1] = bytes[1];
            _captureFill += 2;
            if (_captureFill == CaptureChunkBytes)
            {
                Feed(_captureBuffer, CaptureChunkBytes);
                _captureFill = 0;
            }
        }

        /// <summary>Уровень: корень из среднего квадрата моно отсчётов после интерполяции, на 4, граница 0..1, не чаще 20 раз в секунду.</summary>
        private void RaiseLevel()
        {
            if (_levelCount == 0)
                return;
            var level = Math.Sqrt(_levelSum / _levelCount) * 4.0;
            level = Math.Max(0.0, Math.Min(1.0, level));
            _levelSum = 0;
            _levelCount = 0;
            if (_levelStopwatch.ElapsedMilliseconds < 50)
                return;
            _levelStopwatch.Restart();
            Level?.Invoke(level);
        }
    }
}
