using System.Collections.Generic;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Образцы и медианы RitualMeasureSamples (T111f8sb2): пополнение, очистка счётов, терминальные мерки.</summary>
    public class RitualMeasureSamplesTests
    {
        /// <summary>Мерки, отличающиеся только ростом, чтобы медианы различались.</summary>
        private static BodyMeasures M(double heightM)
        {
            return new BodyMeasures(heightM, 0.40, 0.90, 0.54, 0.80, 0.50, 0.0);
        }

        private static List<BodyMeasures> SettleFive()
        {
            return new List<BodyMeasures> { M(1.80), M(1.81), M(1.82), M(1.83), M(1.84) };
        }

        [Fact]
        public void CompleteTimedOut_AtLeastMinMeasures_GivesMedianOfSettle()
        {
            var samples = new RitualMeasureSamples();
            foreach (var m in SettleFive())
            {
                samples.AddSettle(m);
            }

            samples.CompleteTimedOut();

            Assert.NotNull(samples.TimedOutMeasures);
            Assert.Equal(1.82, samples.TimedOutMeasures!.HeightM, 9);
        }

        [Fact]
        public void CompleteTimedOut_BelowMinMeasures_GivesNull()
        {
            var samples = new RitualMeasureSamples();
            samples.AddSettle(M(1.80));
            samples.AddSettle(M(1.81));

            samples.CompleteTimedOut();

            Assert.Null(samples.TimedOutMeasures);
        }

        [Fact]
        public void ClearCountSamples_KeepsSettleSamples()
        {
            var samples = new RitualMeasureSamples();
            foreach (var m in SettleFive())
            {
                samples.AddSettle(m);
            }

            samples.AddArmsOut(M(1.90));
            samples.AddAngle(150.0);
            samples.ClearCountSamples();
            samples.CompleteTimedOut();

            Assert.Equal(1.82, samples.TimedOutMeasures!.HeightM, 9);
        }

        [Fact]
        public void CompleteDone_UsesArmsOutMedian_AndAngleMedian()
        {
            var samples = new RitualMeasureSamples();
            samples.AddArmsOut(M(1.80));
            samples.AddArmsOut(M(1.90));
            samples.CompleteArmsOut();
            samples.AddAngle(150.0);
            samples.AddAngle(150.0);
            samples.CompleteArmsUp();
            samples.CompleteDone();

            Assert.Equal(1.85, samples.DoneMeasures!.HeightM, 9);
            Assert.Equal(150.0, samples.DoneAngle!.Value, 9);
        }

        [Fact]
        public void CompleteDone_WithoutArmsOutMedian_FallsBackToSettleMedian()
        {
            var samples = new RitualMeasureSamples();
            samples.AddSettle(M(1.80));
            samples.AddSettle(M(1.84));
            samples.AddSettle(M(1.82));
            samples.CompleteDone();

            Assert.Equal(1.82, samples.DoneMeasures!.HeightM, 9);
            Assert.Null(samples.DoneAngle);
        }

        [Fact]
        public void Reset_ClearsAllBuffersAndResults()
        {
            var samples = new RitualMeasureSamples();
            foreach (var m in SettleFive())
            {
                samples.AddSettle(m);
            }

            samples.AddAngle(150.0);
            samples.CompleteArmsOut();
            samples.CompleteArmsUp();
            samples.CompleteTimedOut();
            samples.Reset();
            samples.CompleteTimedOut();
            samples.CompleteDone();

            Assert.Null(samples.TimedOutMeasures);
            Assert.Null(samples.DoneMeasures);
            Assert.Null(samples.DoneAngle);
        }
    }
}
