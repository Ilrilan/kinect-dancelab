using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;

namespace DanceLab.Capture
{
    /// <summary>
    /// Источник поз «из записи» (specs/player/replay.md, T111a): читает skeleton.jsonl целиком
    /// в конструкторе и подаёт кадры в FrameReceived в записанном темпе, как это делал бы живой
    /// сенсор. Кадры идут в исходном порядке, по одному, тот же объект кадра: HostTimeUtcTicks,
    /// Scene и FloorY остаются как записаны. Для тестов есть режим ручных часов (manualClock):
    /// Start/Stop ничего не запускают, кадры подаются вызовами Pump.
    /// </summary>
    public sealed class ReplayPoseSource : IPoseSource, IRecordDurationSource
    {
        private readonly object gate = new object();
        private readonly List<SkeletonFrame> frames;
        private readonly double[] recordSec;
        private readonly double durationSec;
        private readonly double speed;
        private readonly bool loop;
        private readonly bool manualClock;
        private Thread? worker;
        private volatile bool cancel;
        private int index;
        private long lap;
        private double manualTime;

        /// <param name="path">Путь к skeleton.jsonl.</param>
        /// <param name="speed">Скорость воспроизведения: интервалы записи делятся на speed.</param>
        /// <param name="loop">Играть по кругу; часы воспроизведения при переходе круга не сбрасываются.</param>
        /// <param name="manualClock">Ручные часы для тестов: без фонового потока, кадры подаёт Pump.</param>
        public ReplayPoseSource(string path, double speed = 1.0, bool loop = false, bool manualClock = false)
        {
            if (speed <= 0.0 || double.IsNaN(speed))
            {
                throw new ArgumentOutOfRangeException(nameof(speed), speed, "Скорость воспроизведения должна быть положительным числом.");
            }

            this.speed = speed;
            this.loop = loop;
            this.manualClock = manualClock;
            try
            {
                using var stream = File.OpenRead(path);
                using var reader = new SkeletonRecordReader(stream);
                Header = reader.Header;
                frames = reader.ReadFrames().ToList();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Не удалось прочитать запись сенсора: " + path, ex);
            }

            if (frames.Count == 0)
            {
                throw new InvalidOperationException("В записи нет ни одного кадра: " + path);
            }

            recordSec = new double[frames.Count];
            var first = frames[0].DeviceTimeUs;
            for (var i = 0; i < frames.Count; i++)
            {
                recordSec[i] = (frames[i].DeviceTimeUs - first) / 1e6;
            }

            durationSec = recordSec[frames.Count - 1];
        }

        /// <summary>Заголовок записи.</summary>
        public RunHeader Header { get; }

        public string TrackerId => Header.TrackerId;

        public SensorInfo Sensor => Header.Sensor;

        public bool IsAvailable => true;

        /// <summary>Кадров в записи.</summary>
        public int FrameCount => frames.Count;

        /// <summary>Длительность записи, с: время последнего кадра от первого.</summary>
        public double DurationSec => durationSec;

        /// <summary>Время воспроизведения последнего поданного кадра, с (0, пока ничего не подано).</summary>
        public double ManualTime => manualTime;

        public event Action<SkeletonFrame>? FrameReceived;

        public void Start()
        {
            if (manualClock)
            {
                return;
            }

            lock (gate)
            {
                StopWorker();
                index = 0;
                lap = 0;
                cancel = false;
                worker = new Thread(PlayRealTime) { IsBackground = true, Name = "replay-pose-source" };
                worker.Start();
            }
        }

        public void Stop()
        {
            if (manualClock)
            {
                return;
            }

            lock (gate)
            {
                StopWorker();
            }
        }

        /// <summary>
        /// Ручные часы: синхронно подаёт все ещё не поданные кадры с временем воспроизведения
        /// не больше toSec и возвращает число поданных кадров. Кадр с временем 0 подаётся
        /// первым Pump(0). При loop после конца записи следующий Pump продолжает с первого кадра.
        /// </summary>
        public int Pump(double toSec)
        {
            var fed = 0;
            while (index < frames.Count)
            {
                var t = PlaybackTime(index, lap);
                if (t > toSec)
                {
                    break;
                }

                manualTime = t;
                FrameReceived?.Invoke(frames[index]);
                index++;
                fed++;
            }

            if (index >= frames.Count && loop)
            {
                lap++;
                index = 0;
            }

            return fed;
        }

        public void Dispose()
        {
            Stop();
        }

        /// <summary>Время воспроизведения кадра, с: sec / speed, при loop — с целым числом кругов.</summary>
        private double PlaybackTime(int i, long lapNumber)
        {
            return (lapNumber * durationSec + recordSec[i]) / speed;
        }

        private void StopWorker()
        {
            var t = worker;
            worker = null;
            if (t == null)
            {
                return;
            }

            cancel = true;
            if (t.IsAlive && !ReferenceEquals(t, Thread.CurrentThread))
            {
                t.Join();
            }
        }

        /// <summary>Фоновый поток: по Stopwatch с шагом не больше 2 мс подаёт кадры с временем записи не больше прошедшего.</summary>
        private void PlayRealTime()
        {
            var clock = Stopwatch.StartNew();
            while (!cancel)
            {
                // Прошедшее время, переведённое в секунды записи: интервалы делятся на speed.
                var elapsed = clock.Elapsed.TotalSeconds * speed;
                while (index < frames.Count && !cancel)
                {
                    if (lap * durationSec + recordSec[index] > elapsed)
                    {
                        break;
                    }

                    FrameReceived?.Invoke(frames[index]);
                    index++;
                }

                if (cancel)
                {
                    return;
                }

                if (index >= frames.Count)
                {
                    if (!loop)
                    {
                        return;
                    }

                    lap++;
                    index = 0;
                }

                Thread.Sleep(1);
            }
        }
    }
}
