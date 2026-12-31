// T111f8s (T111f8, specs/player/architecture.md): заглушки тестов фичи попытки — вынесены из AttemptFeatureTests.cs слово в слово.

using DanceLab.Core.Canonical;
using DanceLab.Player;

namespace DanceLab.View.Tests
{
    /// <summary>Заглушка личного состояния человека (T111f5b2): узкая поверхность IAttemptBody
    /// вместо вложенного типа окна UserBody.</summary>
    internal sealed class StubAttemptBody : IAttemptBody
    {
        public HeadingUnwrapper Heading { get; } = new HeadingUnwrapper();

        /// <summary>Сущность «калибровка тела» одним членом (T111f8i), как в UserBody окна.</summary>
        public BodyCalibration Calibration { get; } = new BodyCalibration();
        public AttemptScorer? Scorer { get; set; }
        public AttemptScore? LastScore { get; set; }
        public double LastScoredT { get; set; } = double.NaN;
        public bool AttemptOpen { get; set; }
        public double CoverageSum { get; set; }
        public int CoverageCount { get; set; }
        public CanonicalFrame? LastFrame { get; set; }
    }

    /// <summary>Заглушка игрока пары (T111f5b2): узкая поверхность IAttemptDuoRun вместо
    /// вложенного типа окна PlayerRun.</summary>
    internal sealed class StubAttemptDuoRun : IAttemptDuoRun
    {
        public string Name { get; set; } = string.Empty;
        public AttemptScore? LastScore { get; set; }
        public double CoverageSum { get; set; }
        public int CoverageCount { get; set; }
        public CanonicalFrame? LastFrame { get; set; }
    }

    /// <summary>Заглушка часов (T111f5b2): узкая поверхность IAttemptClock вместо вложенного
    /// типа окна StopwatchLike.</summary>
    internal sealed class StubAttemptClock : IAttemptClock
    {
        public void SetRate(double rate) { }

        public void Restart() { }
    }
}
