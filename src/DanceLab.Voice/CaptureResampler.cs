// T111f8sc4 (дробление VoiceListener.cs): обработка звука захвата NAudio вынесена
// в отдельную сущность; тестируется без микрофона из DanceLab.Voice.Tests.

using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace DanceLab.Voice
{
    /// <summary>
    /// Звук захвата NAudio перед распознавателем: микс каналов в моно, линейная
    /// передискретизация к 16 кГц, кламп и округление до Int16, куски не больше 6400 байт.
    /// Куски уходят в подачу распознавателя через feed (VoiceListener.Feed), уровень звука
    /// через onLevel (событие VoiceListener.Level). Код перенесён из VoiceListener
    /// (OnDataAvailable, AppendCaptureSample, RaiseLevel) слово в слово.
    /// </summary>
    internal sealed class CaptureResampler
    {
        /// <summary>Кусок звука из захвата в Feed, не больше.</summary>
        private const int CaptureChunkBytes = 6400;

        private readonly Action<byte[], int> _feed;
        private readonly Action<double> _onLevel;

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

        internal CaptureResampler(Action<byte[], int> feed, Action<double> onLevel)
        {
            _feed = feed;
            _onLevel = onLevel;
        }

        /// <summary>Начало прослушивания (VoiceListener.Start): счётчики и буферы с нуля, секундомер уровня заново.</summary>
        internal void Begin()
        {
            _levelStopwatch.Restart();
            _resamplePos = 0;
            _pending.Clear();
            _captureFill = 0;
        }

        /// <summary>Остановка захвата (VoiceListener.Stop): отсчёты и буфер сбрасываются, секундомер уровня не трогается.</summary>
        internal void Reset()
        {
            _resamplePos = 0;
            _pending.Clear();
            _captureFill = 0;
        }

        /// <summary>Шаг передискретизации: 16000 / частота устройства захвата (VoiceListener.Start).</summary>
        internal void SetStep(double step)
        {
            _resampleStep = step;
        }

        /// <summary>
        /// Кусок звука захвата (формат устройства: float, чередование каналов): микс в моно,
        /// передискретизация к 16 кГц, уровень, порции в feed. Вызывается в потоке NAudio.
        /// </summary>
        internal void Process(byte[] buffer, int bytesRecorded, int channels)
        {
            var bytesPerFrame = 4 * channels;
            var frames = bytesRecorded / bytesPerFrame;
            for (var frame = 0; frame < frames; frame++)
            {
                var sum = 0.0;
                for (var channel = 0; channel < channels; channel++)
                    sum += BitConverter.ToSingle(buffer, frame * bytesPerFrame + channel * 4);
                _pending.Add(sum / channels);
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
                _feed(_captureBuffer, _captureFill);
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
                _feed(_captureBuffer, CaptureChunkBytes);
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
            _onLevel(level);
        }
    }
}
