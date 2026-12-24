using System;
using DanceLab.Core.Reconstruction;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Фазы ритуала и переходы по кадрам: стойка, три счёта «в стороны, вверх, вниз», возврат в
    /// стойку, заморозка удержания, прогресс, счёт и терминальные состояния (вынесено из
    /// RitualTracker, specs/player/trial-pre-game.md, S59, S63, T67; задача T111f8sb2).
    /// </summary>
    internal sealed class RitualPhaseEngine
    {
        private const double Epsilon = 1e-9;

        private readonly RitualMeasureSamples _samples = new RitualMeasureSamples();

        private readonly double _holdSec;

        private RitualPhase _phase = RitualPhase.Waiting;
        private int _count;
        private double? _settleStartSec;
        private double? _holdStartSec;
        private bool _doneVisible;
        private bool _timedOutVisible;

        /// <summary>Движок фаз в темпе переданного удержания, секунды.</summary>
        public RitualPhaseEngine(double holdSec)
        {
            _holdSec = holdSec;
        }

        /// <summary>Текущая фаза.</summary>
        public RitualPhase Phase => _phase;

        /// <summary>Число засчитанных счётов: 1 «в стороны», 2 «вверх», 3 «вниз», иначе 0.</summary>
        public int Count => _count;

        /// <summary>Полный сброс: фаза Waiting, счётчики, образцы и моменты очищаются.</summary>
        public void Reset()
        {
            _phase = RitualPhase.Waiting;
            _count = 0;
            _settleStartSec = null;
            _holdStartSec = null;
            _doneVisible = false;
            _timedOutVisible = false;
            _samples.Reset();
        }

        /// <summary>Сохранённое терминальное состояние Done: держится до Reset без изменений.</summary>
        public RitualState DoneState()
        {
            return new RitualState(RitualPhase.Done, 3, 1.0, _samples.DoneMeasures, _samples.DoneAngle, _doneVisible);
        }

        /// <summary>Сохранённое терминальное состояние TimedOut: держится до Reset без изменений.</summary>
        public RitualState TimedOutState()
        {
            return new RitualState(RitualPhase.TimedOut, _count, 0.0, _samples.TimedOutMeasures, null, _timedOutVisible);
        }

        /// <summary>Кадр человека при фазе Waiting: фаза Settle, начало стойки.</summary>
        public void EnterSettle(double tSec)
        {
            _phase = RitualPhase.Settle;
            _settleStartSec = tSec;
        }

        /// <summary>Таймаут: фаза TimedOut, мерки по образцам стойки, состояние держится до Reset.</summary>
        public RitualState EnterTimedOut(bool visible)
        {
            _phase = RitualPhase.TimedOut;
            _samples.CompleteTimedOut();
            _timedOutVisible = visible;
            return TimedOutState();
        }

        /// <summary>Логика фаз по кадру человека; angle — среднее углов сторон. Возвращает состояние
        /// Done, когда ритуал завершён, иначе null.</summary>
        public RitualState? Step(double tSec, double dt, double angle, BodyMeasures measures, bool visible)
        {
            switch (_phase)
            {
                case RitualPhase.Settle:
                    StepSettle(tSec, angle, measures);
                    break;

                case RitualPhase.ArmsOut:
                    StepArmsOut(tSec, dt, angle, measures);
                    break;

                case RitualPhase.ArmsUp:
                    StepArmsUp(tSec, dt, angle);
                    break;

                case RitualPhase.ArmsDown:
                    if (StepArmsDown(tSec, dt, angle, visible))
                    {
                        return DoneState();
                    }

                    break;
            }

            return null;
        }

        /// <summary>Текущее состояние: прогресс фазы, мерки ещё не готовы.</summary>
        public RitualState CurrentState(double tSec, bool visible)
        {
            var progress = 0.0;
            if (_phase == RitualPhase.Settle && _settleStartSec != null)
            {
                progress = Clamp01((tSec - _settleStartSec.Value) / RitualTracker.SettleSec);
            }
            else if ((_phase == RitualPhase.ArmsOut || _phase == RitualPhase.ArmsUp || _phase == RitualPhase.ArmsDown)
                && _holdStartSec != null)
            {
                progress = Clamp01((tSec - _holdStartSec.Value) / _holdSec);
            }

            return new RitualState(_phase, _count, progress, null, null, visible);
        }

        private void StepSettle(double tSec, double angle, BodyMeasures measures)
        {
            if (angle <= RitualTracker.RestMaxDeg)
            {
                _samples.AddSettle(measures);
                if (tSec - _settleStartSec!.Value >= RitualTracker.SettleSec - Epsilon)
                {
                    _phase = RitualPhase.ArmsOut;
                    _holdStartSec = null;
                }
            }
            else
            {
                // Руки поднялись раньше времени: стойка начинается заново.
                _settleStartSec = tSec;
            }
        }

        private void StepArmsOut(double tSec, double dt, double angle, BodyMeasures measures)
        {
            if (angle <= RitualTracker.RestMaxDeg && _holdStartSec != null)
            {
                // Руки опущены после начала удержания: возврат в стойку, счёты и образцы обнуляются.
                ReturnToSettle(tSec);
            }
            else if (angle < RitualTracker.ArmsOutMinDeg || angle > RitualTracker.ArmsOutMaxDeg)
            {
                // До начала удержания низкий угол (человек стоит, руки ещё не поднимались)
                // ждёт подъёма: ничего не сбрасывается, начало удержания остаётся незаданным.
                Freeze(dt);
            }
            else
            {
                if (_holdStartSec == null)
                {
                    _holdStartSec = tSec;
                }

                _samples.AddArmsOut(measures);
                if (tSec - _holdStartSec.Value >= _holdSec - Epsilon)
                {
                    _count = 1;
                    _samples.CompleteArmsOut();
                    _phase = RitualPhase.ArmsUp;
                    _holdStartSec = null;
                }
            }
        }

        private void StepArmsUp(double tSec, double dt, double angle)
        {
            if (angle <= RitualTracker.RestMaxDeg)
            {
                ReturnToSettle(tSec);
            }
            else if (angle < RitualTracker.ArmsUpMinDeg)
            {
                Freeze(dt);
            }
            else
            {
                if (_holdStartSec == null)
                {
                    _holdStartSec = tSec;
                }

                _samples.AddAngle(angle);
                if (tSec - _holdStartSec.Value >= _holdSec - Epsilon)
                {
                    _count = 2;
                    _samples.CompleteArmsUp();
                    _phase = RitualPhase.ArmsDown;
                    _holdStartSec = null;
                }
            }
        }

        private bool StepArmsDown(double tSec, double dt, double angle, bool visible)
        {
            if (angle > RitualTracker.RestMaxDeg)
            {
                Freeze(dt);
            }
            else
            {
                if (_holdStartSec == null)
                {
                    _holdStartSec = tSec;
                }

                if (tSec - _holdStartSec.Value >= _holdSec - Epsilon)
                {
                    _count = 3;
                    _samples.CompleteDone();
                    _doneVisible = visible;
                    _phase = RitualPhase.Done;
                    return true;
                }
            }

            return false;
        }

        /// <summary>Возврат руки вниз раньше удержания: стойка заново, счёты и образцы счётов обнулены.</summary>
        private void ReturnToSettle(double tSec)
        {
            _phase = RitualPhase.Settle;
            _settleStartSec = tSec;
            _holdStartSec = null;
            _count = 0;
            _samples.ClearCountSamples();
        }

        /// <summary>Угол вне диапазона фазы: прогресс замораживается сдвигом начала удержания, без сброса.</summary>
        private void Freeze(double dt)
        {
            if (_holdStartSec != null)
            {
                _holdStartSec += dt;
            }
        }

        private static double Clamp01(double value)
        {
            return Math.Max(0.0, Math.Min(1.0, value));
        }
    }
}
