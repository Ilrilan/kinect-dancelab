// Часы воспроизведения записи — вынесены из MainWindow.Capture.cs при дроблении по правилу
// размеров владельца (T111f8cv1, один тип в файле). Тела TrackReplayFrame (накопление первого
// и последнего момента) и ReplaySec перенесены слово в слово; гейт opts.Regress остаётся в окне.
using System;

namespace DanceLab.Player
{
    /// <summary>Часы воспроизведения записи (T111b, T111c): секунда записи по кадрам источника —
    /// первый кадр записи даёт минимум DeviceTimeUs, ManualTime у ReplayPoseSource на настоящих
    /// часах не идёт. Троттлинг строки отладки остаётся в окне (lastReplayDebugTicks).</summary>
    internal sealed class ReplayClock
    {
        private readonly object replayClockSync = new object();
        private double replayFirstUs = double.NaN;
        private double replayLastUs = double.NaN;

        /// <summary>Принять кадр: накапливает первый и последний момент (тело TrackReplayFrame).</summary>
        internal void TrackFrame(long deviceTimeUs)
        {
            lock (replayClockSync)
            {
                if (double.IsNaN(replayFirstUs) || deviceTimeUs < replayFirstUs)
                {
                    replayFirstUs = deviceTimeUs;
                }

                replayLastUs = deviceTimeUs;
            }
        }

        /// <summary>Секунда записи по последнему пришедшему кадру (T111b, T111c):
        /// (replayLastUs − replayFirstUs) / 1e6; кадра ещё не было — 0. Прежнее ReplaySec.</summary>
        internal double Sec
        {
            get
            {
                lock (replayClockSync)
                {
                    return double.IsNaN(replayFirstUs) || double.IsNaN(replayLastUs)
                        ? 0.0
                        : (replayLastUs - replayFirstUs) / 1e6;
                }
            }
        }

        /// <summary>Сброс первого и последнего момента: так StartAsync готовит часы к новому сеансу
        /// (прежний блок под replayClockSync: «новый запуск записи — секунда с первого кадра»).</summary>
        internal void Reset()
        {
            lock (replayClockSync)
            {
                replayFirstUs = double.NaN; // новый запуск записи — секунда с первого кадра
                replayLastUs = double.NaN;
            }
        }
    }
}
