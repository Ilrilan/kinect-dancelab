using System;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Settings;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Отслеживатель ритуала знакомства (specs/player/trial-pre-game.md, S59, S63, T67): стойка,
    /// три счёта «в стороны → вверх → вниз», пропуски кадров с запасом GraceSec, таймаут от
    /// первого появления человека. Кадры подаются по одному через Update.
    /// Сущности: фазы и переходы — RitualPhaseEngine, образцы и медианы — RitualMeasureSamples,
    /// классификация кадра — RitualFrameAnalysis, таймаут и уход — RitualTimeoutWatch (T111f8sb2).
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

        private readonly RitualPhaseEngine _engine;

        private readonly RitualTimeoutWatch _timeoutWatch = new RitualTimeoutWatch();

        private double? _lastFrameSec;

        /// <summary>Трекер в темпе переданного удержания; без аргумента — умолчание настроек.</summary>
        public RitualTracker(double holdSec = TuningSettings.DefaultHoldSec)
        {
            HoldSec = holdSec;
            _engine = new RitualPhaseEngine(holdSec);
        }

        /// <summary>Полный сброс: фаза Waiting, счётчики, образцы и моменты очищаются.</summary>
        public void Reset()
        {
            _engine.Reset();
            _timeoutWatch.Reset();
            _lastFrameSec = null;
        }

        /// <summary>Один кадр: pose null означает «человека нет». Терминальные фазы держатся до Reset.</summary>
        public RitualState Update(double tSec, ReconstructedPose? pose, double floorYm)
        {
            // Терминальные фазы держатся, ничего не меняя, до Reset.
            if (_engine.Phase == RitualPhase.Done)
            {
                return _engine.DoneState();
            }

            if (_engine.Phase == RitualPhase.TimedOut)
            {
                return _engine.TimedOutState();
            }

            // Классификация кадра: мерки, углы сторон, видимость головы и лодыжек.
            var analysis = RitualFrameAnalysis.Analyze(pose, floorYm, SideDiffMaxDeg);

            // Кадр без человека: фаза Waiting, состояние держится запас GraceSec, затем полный сброс.
            if (!analysis.Human)
            {
                _timeoutWatch.MarkAbsent(_lastFrameSec ?? tSec);
                if (_timeoutWatch.IsAbsenceExceeded(tSec))
                {
                    Reset();
                }

                return new RitualState(RitualPhase.Waiting, _engine.Count, 0.0, null, null, false);
            }

            // Кадр человека: уход снят, первый появления фиксирует таймаут, Waiting переходит в Settle.
            _timeoutWatch.MarkPresent(tSec);
            if (_engine.Phase == RitualPhase.Waiting)
            {
                _engine.EnterSettle(tSec);
            }

            var dt = _lastFrameSec == null ? 0.0 : Math.Max(0.0, tSec - _lastFrameSec.Value);
            _lastFrameSec = tSec;

            // Таймаут от первого появления, пропусками кадров не сбрасывается.
            if (_timeoutWatch.IsExpired(tSec))
            {
                return _engine.EnterTimedOut(analysis.Visible);
            }

            // Логика фаз; угол фазы — среднее углов сторон.
            var angle = (analysis.LeftDeg + analysis.RightDeg) / 2.0;
            var done = _engine.Step(tSec, dt, angle, analysis.Measures!, analysis.Visible);
            if (done != null)
            {
                return done;
            }

            // Текущее состояние: прогресс фазы, мерки ещё не готовы.
            return _engine.CurrentState(tSec, analysis.Visible);
        }
    }
}
