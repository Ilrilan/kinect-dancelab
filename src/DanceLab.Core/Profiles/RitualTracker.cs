using System;
using System.Collections.Generic;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Settings;

namespace DanceLab.Core.Profiles
{
    /// <summary>Фаза ритуала знакомства (specs/player/trial-pre-game.md, S59, S63, T67).</summary>
    public enum RitualPhase
    {
        /// <summary>Человека нет или ритуал ещё не начат.</summary>
        Waiting,

        /// <summary>Стойка с руками вдоль тела.</summary>
        Settle,

        /// <summary>Первый счёт: руки в стороны.</summary>
        ArmsOut,

        /// <summary>Второй счёт: руки вверх.</summary>
        ArmsUp,

        /// <summary>Третий счёт: руки вниз.</summary>
        ArmsDown,

        /// <summary>Ритуал завершён, состояние держится до Reset.</summary>
        Done,

        /// <summary>Таймаут без завершения, состояние держится до Reset.</summary>
        TimedOut,
    }

    /// <summary>Состояние ритуала на одном кадре (specs/player/trial-pre-game.md, S63, T67).</summary>
    public sealed class RitualState
    {
        public RitualState(RitualPhase phase, int count, double progress01, BodyMeasures? measures, double? shoulderElevDeg, bool fullyVisible)
        {
            Phase = phase;
            Count = count;
            Progress01 = progress01;
            Measures = measures;
            ShoulderElevDeg = shoulderElevDeg;
            FullyVisible = fullyVisible;
        }

        public RitualPhase Phase { get; }

        /// <summary>Число засчитанных счётов: 1 «в стороны», 2 «вверх», 3 «вниз», иначе 0.</summary>
        public int Count { get; }

        /// <summary>Доля удержания текущей фазы (в Settle доля SettleSec), 0..1.</summary>
        public double Progress01 { get; }

        /// <summary>Мерки: в Done медиана удержания «в стороны» (при отказе стойки), в TimedOut медиана стойки, иначе null.</summary>
        public BodyMeasures? Measures { get; }

        /// <summary>Медиана угла удержания «вверх», заполнено только в Done при наличии образцов.</summary>
        public double? ShoulderElevDeg { get; }

        /// <summary>Голова и обе лодыжки на месте и не с происхождением Invalid.</summary>
        public bool FullyVisible { get; }
    }

    /// <summary>
    /// Отслеживатель ритуала знакомства (specs/player/trial-pre-game.md, S59, S63, T67): стойка,
    /// три счёта «в стороны → вверх → вниз», пропуски кадров с запасом GraceSec, таймаут от
    /// первого появления человека. Кадры подаются по одному через Update.
    /// </summary>
    public sealed class RitualTracker
    {
        /// <summary>Угол «руки вдоль тела», не выше.</summary>
        public const double RestMaxDeg = 35.0;

        /// <summary>Нижняя граница удержания «в стороны».</summary>
        public const double ArmsOutMinDeg = 65.0;

        /// <summary>Верхняя граница удержания «в стороны».</summary>
        public const double ArmsOutMaxDeg = 115.0;

        /// <summary>Нижняя граница удержания «вверх».</summary>
        public const double ArmsUpMinDeg = 125.0;

        /// <summary>Допустимая разница углов сторон, не больше.</summary>
        public const double SideDiffMaxDeg = 25.0;

        /// <summary>Длительность стойки, секунды.</summary>
        public const double SettleSec = 1.0;

        /// <summary>Длительность уверенного удержания каждого счёта, секунды (правило удержаний
        /// владельца 19.12.2026, specs/player/trial-gesture-menu.md, «Удержания в игре»);
        /// без аргумента конструктора — умолчание настроек (specs/player/trial-settings.md).</summary>
        public double HoldSec { get; }

        /// <summary>Запас на пропуск кадров до полного сброса, секунды.</summary>
        public const double GraceSec = 0.5;

        /// <summary>Таймаут от первого появления человека, секунды. При умолчании настроек (2,5 с)
        /// ритуал длится 8,5 секунд (стойка 1 c и три удержания по HoldSec, плюс переходы между
        /// позами), поэтому таймаут — 30 с с запасом.</summary>
        public const double TimeoutSec = 30.0;

        /// <summary>Сколько образцов стойки нужно для мерок в TimedOut.</summary>
        public const int MinMeasures = 5;

        private const double Epsilon = 1e-9;

        private RitualPhase _phase = RitualPhase.Waiting;
        private int _count;
        private readonly List<BodyMeasures> _settleSamples = new List<BodyMeasures>();
        private readonly List<BodyMeasures> _armsOutSamples = new List<BodyMeasures>();
        private readonly List<double> _angleSamples = new List<double>();
        private BodyMeasures? _armsOutMedian;
        private double? _angleMedian;
        private BodyMeasures? _doneMeasures;
        private double? _doneAngle;
        private BodyMeasures? _timedOutMeasures;
        private bool _doneVisible;
        private bool _timedOutVisible;
        private double? _firstSeenSec;
        private double? _settleStartSec;
        private double? _holdStartSec;
        private double? _lastFrameSec;
        private double? _absentSinceSec;

        /// <summary>Трекер в темпе переданного удержания; без аргумента — умолчание настроек.</summary>
        public RitualTracker(double holdSec = TuningSettings.DefaultHoldSec)
        {
            HoldSec = holdSec;
        }

        /// <summary>Полный сброс: фаза Waiting, счётчики, образцы и моменты очищаются.</summary>
        public void Reset()
        {
            _phase = RitualPhase.Waiting;
            _count = 0;
            _settleSamples.Clear();
            _armsOutSamples.Clear();
            _angleSamples.Clear();
            _armsOutMedian = null;
            _angleMedian = null;
            _doneMeasures = null;
            _doneAngle = null;
            _timedOutMeasures = null;
            _doneVisible = false;
            _timedOutVisible = false;
            _firstSeenSec = null;
            _settleStartSec = null;
            _holdStartSec = null;
            _lastFrameSec = null;
            _absentSinceSec = null;
        }

        /// <summary>Один кадр: pose null означает «человека нет». Терминальные фазы держатся до Reset.</summary>
        public RitualState Update(double tSec, ReconstructedPose? pose, double floorYm)
        {
            // Терминальные фазы держатся, ничего не меняя, до Reset.
            if (_phase == RitualPhase.Done)
            {
                return DoneState();
            }

            if (_phase == RitualPhase.TimedOut)
            {
                return TimedOutState();
            }

            // Классификация кадра: мерки, углы сторон, видимость головы и лодыжек.
            var human = false;
            var visible = false;
            BodyMeasures? measures = null;
            var left = double.NaN;
            var right = double.NaN;
            if (pose != null)
            {
                measures = BodyMeasures.FromPose(pose, floorYm);
                (left, right) = BodyMeasures.ArmElevationDeg(pose);
                var head = pose.Find("Head");
                var ankleLeft = pose.Find("AnkleLeft");
                var ankleRight = pose.Find("AnkleRight");
                visible = head != null && ankleLeft != null && ankleRight != null
                    && head.Origin != JointOrigin.Invalid
                    && ankleLeft.Origin != JointOrigin.Invalid
                    && ankleRight.Origin != JointOrigin.Invalid;
                human = measures.IsValid && visible
                    && Finite(left) && Finite(right)
                    && Math.Abs(left - right) <= SideDiffMaxDeg;
            }

            // Кадр без человека: фаза Waiting, состояние держится запас GraceSec, затем полный сброс.
            if (!human)
            {
                if (_absentSinceSec == null)
                {
                    _absentSinceSec = _lastFrameSec ?? tSec;
                }

                if (tSec - _absentSinceSec.Value > GraceSec)
                {
                    Reset();
                }

                return new RitualState(RitualPhase.Waiting, _count, 0.0, null, null, false);
            }

            // Кадр человека: уход снят, первый появления фиксирует таймаут, Waiting переходит в Settle.
            _absentSinceSec = null;
            if (_firstSeenSec == null)
            {
                _firstSeenSec = tSec;
            }

            if (_phase == RitualPhase.Waiting)
            {
                _phase = RitualPhase.Settle;
                _settleStartSec = tSec;
            }

            var dt = _lastFrameSec == null ? 0.0 : Math.Max(0.0, tSec - _lastFrameSec.Value);
            _lastFrameSec = tSec;

            // Таймаут от первого появления, пропусками кадров не сбрасывается.
            if (tSec - _firstSeenSec.Value >= TimeoutSec - Epsilon)
            {
                _phase = RitualPhase.TimedOut;
                _timedOutMeasures = _settleSamples.Count >= MinMeasures ? BodyMeasures.Median(_settleSamples) : null;
                _timedOutVisible = visible;
                return TimedOutState();
            }

            // Логика фаз; угол фазы — среднее углов сторон.
            var angle = (left + right) / 2.0;
            switch (_phase)
            {
                case RitualPhase.Settle:
                    if (angle <= RestMaxDeg)
                    {
                        _settleSamples.Add(measures!);
                        if (tSec - _settleStartSec!.Value >= SettleSec - Epsilon)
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

                    break;

                case RitualPhase.ArmsOut:
                    if (angle <= RestMaxDeg && _holdStartSec != null)
                    {
                        // Руки опущены после начала удержания: возврат в стойку, счёты и образцы обнуляются.
                        ReturnToSettle(tSec);
                    }
                    else if (angle < ArmsOutMinDeg || angle > ArmsOutMaxDeg)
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

                        _armsOutSamples.Add(measures!);
                        if (tSec - _holdStartSec.Value >= HoldSec - Epsilon)
                        {
                            _count = 1;
                            _armsOutMedian = BodyMeasures.Median(_armsOutSamples);
                            _phase = RitualPhase.ArmsUp;
                            _holdStartSec = null;
                        }
                    }

                    break;

                case RitualPhase.ArmsUp:
                    if (angle <= RestMaxDeg)
                    {
                        ReturnToSettle(tSec);
                    }
                    else if (angle < ArmsUpMinDeg)
                    {
                        Freeze(dt);
                    }
                    else
                    {
                        if (_holdStartSec == null)
                        {
                            _holdStartSec = tSec;
                        }

                        _angleSamples.Add(angle);
                        if (tSec - _holdStartSec.Value >= HoldSec - Epsilon)
                        {
                            _count = 2;
                            _angleMedian = MedianOf(_angleSamples);
                            _phase = RitualPhase.ArmsDown;
                            _holdStartSec = null;
                        }
                    }

                    break;

                case RitualPhase.ArmsDown:
                    if (angle > RestMaxDeg)
                    {
                        Freeze(dt);
                    }
                    else
                    {
                        if (_holdStartSec == null)
                        {
                            _holdStartSec = tSec;
                        }

                        if (tSec - _holdStartSec.Value >= HoldSec - Epsilon)
                        {
                            _count = 3;
                            _doneMeasures = _armsOutMedian
                                ?? (_settleSamples.Count > 0 ? BodyMeasures.Median(_settleSamples) : null);
                            _doneAngle = _angleMedian;
                            _doneVisible = visible;
                            _phase = RitualPhase.Done;
                            return DoneState();
                        }
                    }

                    break;
            }

            // Текущее состояние: прогресс фазы, мерки ещё не готовы.
            var progress = 0.0;
            if (_phase == RitualPhase.Settle && _settleStartSec != null)
            {
                progress = Clamp01((tSec - _settleStartSec.Value) / SettleSec);
            }
            else if ((_phase == RitualPhase.ArmsOut || _phase == RitualPhase.ArmsUp || _phase == RitualPhase.ArmsDown)
                && _holdStartSec != null)
            {
                progress = Clamp01((tSec - _holdStartSec.Value) / HoldSec);
            }

            return new RitualState(_phase, _count, progress, null, null, visible);
        }

        /// <summary>Возврат руки вниз раньше удержания: стойка заново, счёты и образцы счётов обнулены.</summary>
        private void ReturnToSettle(double tSec)
        {
            _phase = RitualPhase.Settle;
            _settleStartSec = tSec;
            _holdStartSec = null;
            _count = 0;
            _armsOutSamples.Clear();
            _angleSamples.Clear();
        }

        /// <summary>Угол вне диапазона фазы: прогресс замораживается сдвигом начала удержания, без сброса.</summary>
        private void Freeze(double dt)
        {
            if (_holdStartSec != null)
            {
                _holdStartSec += dt;
            }
        }

        /// <summary>Сохранённое терминальное состояние Done: держится до Reset без изменений.</summary>
        private RitualState DoneState()
        {
            return new RitualState(RitualPhase.Done, 3, 1.0, _doneMeasures, _doneAngle, _doneVisible);
        }

        /// <summary>Сохранённое терминальное состояние TimedOut: держится до Reset без изменений.</summary>
        private RitualState TimedOutState()
        {
            return new RitualState(RitualPhase.TimedOut, _count, 0.0, _timedOutMeasures, null, _timedOutVisible);
        }

        private static bool Finite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }

        private static double Clamp01(double value)
        {
            return Math.Max(0.0, Math.Min(1.0, value));
        }

        /// <summary>Медиана по необработанным углам (список непустой).</summary>
        private static double MedianOf(List<double> values)
        {
            values.Sort();
            var count = values.Count;
            return count % 2 == 1
                ? values[count / 2]
                : (values[(count / 2) - 1] + values[count / 2]) / 2.0;
        }
    }
}
