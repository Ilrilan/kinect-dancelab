using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DanceLab.Core.Canonical;
using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class CanonicalTests
    {
        [Fact]
        public void ScoringParamsHaveBriefDefaults()
        {
            var p = new ScoringParams();
            Assert.Equal(0.35, p.DeadZone, 10);
            Assert.Equal(1.0, p.Saturation, 10);
            Assert.Equal(0.8, p.ErrorThreshold, 10);
            Assert.Equal(0.35, p.ShiftWindow, 10);
            Assert.Equal(0.1, p.ShiftRate, 10);
            Assert.Equal(3.0, p.RunningWindow, 10);
            Assert.Equal(4, p.MinCoverageBones);
        }
    }
}
