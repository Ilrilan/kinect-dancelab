using System.Collections.Generic;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Образцы мерок и углов ритуала с медианами и терминальными мерками: стойка, счёт «в стороны»,
    /// счёт «вверх», мерки Done и TimedOut (вынесено из RitualTracker,
    /// specs/player/trial-pre-game.md, S59, S63, T67; задача T111f8sb2).
    /// </summary>
    internal sealed class RitualMeasureSamples
    {
        private readonly List<BodyMeasures> _settleSamples = new List<BodyMeasures>();
        private readonly List<BodyMeasures> _armsOutSamples = new List<BodyMeasures>();
        private readonly List<double> _angleSamples = new List<double>();
        private BodyMeasures? _armsOutMedian;
        private double? _angleMedian;
        private BodyMeasures? _doneMeasures;
        private double? _doneAngle;
        private BodyMeasures? _timedOutMeasures;

        /// <summary>Образец стойки.</summary>
        public void AddSettle(BodyMeasures measures)
        {
            _settleSamples.Add(measures);
        }

        /// <summary>Образец удержания «в стороны».</summary>
        public void AddArmsOut(BodyMeasures measures)
        {
            _armsOutSamples.Add(measures);
        }

        /// <summary>Необработанный угол удержания «вверх».</summary>
        public void AddAngle(double angle)
        {
            _angleSamples.Add(angle);
        }

        /// <summary>Образцы счётов обнуляются, образцы стойки остаются.</summary>
        public void ClearCountSamples()
        {
            _armsOutSamples.Clear();
            _angleSamples.Clear();
        }

        /// <summary>Счёт 1 засчитан: медиана образцов «в стороны».</summary>
        public void CompleteArmsOut()
        {
            _armsOutMedian = BodyMeasures.Median(_armsOutSamples);
        }

        /// <summary>Счёт 2 засчитан: медиана необработанных углов «вверх».</summary>
        public void CompleteArmsUp()
        {
            _angleMedian = MedianOf(_angleSamples);
        }

        /// <summary>Счёт 3 засчитан: мерки Done из медианы «в стороны» либо из образцов стойки.</summary>
        public void CompleteDone()
        {
            _doneMeasures = _armsOutMedian
                ?? (_settleSamples.Count > 0 ? BodyMeasures.Median(_settleSamples) : null);
            _doneAngle = _angleMedian;
        }

        /// <summary>Таймаут: мерки по образцам стойки, если их не меньше RitualTracker.MinMeasures.</summary>
        public void CompleteTimedOut()
        {
            _timedOutMeasures = _settleSamples.Count >= RitualTracker.MinMeasures ? BodyMeasures.Median(_settleSamples) : null;
        }

        /// <summary>Мерки Done, до CompleteDone null.</summary>
        public BodyMeasures? DoneMeasures => _doneMeasures;

        /// <summary>Медиана угла «вверх», до CompleteArmsUp null.</summary>
        public double? DoneAngle => _doneAngle;

        /// <summary>Мерки TimedOut, до CompleteTimedOut null.</summary>
        public BodyMeasures? TimedOutMeasures => _timedOutMeasures;

        /// <summary>Все образцы, медианы и терминальные мерки очищаются.</summary>
        public void Reset()
        {
            _settleSamples.Clear();
            _armsOutSamples.Clear();
            _angleSamples.Clear();
            _armsOutMedian = null;
            _angleMedian = null;
            _doneMeasures = null;
            _doneAngle = null;
            _timedOutMeasures = null;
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
