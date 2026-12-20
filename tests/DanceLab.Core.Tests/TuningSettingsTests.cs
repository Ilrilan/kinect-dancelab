using System;
using DanceLab.Core.Settings;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Класс настройки игры (specs/player/trial-settings.md, Contract, раздел «Ядро»):
    /// умолчание, границы конструктора, шаг кнопок «−»/«+», WithHoldSec и StepHold.</summary>
    public class TuningSettingsTests
    {
        [Fact]
        public void Default_GivesTwoAndHalf()
        {
            Assert.Equal(2.5, TuningSettings.DefaultHoldSec, 9);
            Assert.Equal(2.5, TuningSettings.Default.HoldSec, 9);
            Assert.Equal(1.0, TuningSettings.MinHoldSec, 9);
            Assert.Equal(6.0, TuningSettings.MaxHoldSec, 9);
            Assert.Equal(0.5, TuningSettings.HoldStepSec, 9);
        }

        [Fact]
        public void Constructor_ClampsAboveMax()
        {
            Assert.Equal(TuningSettings.MaxHoldSec, new TuningSettings(10.0).HoldSec, 9);
            Assert.Equal(TuningSettings.MaxHoldSec, new TuningSettings(TuningSettings.MaxHoldSec).HoldSec, 9);
        }

        [Fact]
        public void Constructor_ClampsBelowMin()
        {
            Assert.Equal(TuningSettings.MinHoldSec, new TuningSettings(0.0).HoldSec, 9);
            Assert.Equal(TuningSettings.MinHoldSec, new TuningSettings(TuningSettings.MinHoldSec).HoldSec, 9);
        }

        [Fact]
        public void Constructor_NaN_GivesDefault()
        {
            Assert.Equal(TuningSettings.DefaultHoldSec, new TuningSettings(double.NaN).HoldSec, 9);
        }

        [Fact]
        public void WithHoldSec_SetsValueAndClamps()
        {
            var settings = new TuningSettings(TuningSettings.DefaultHoldSec);
            Assert.Equal(4.0, settings.WithHoldSec(4.0).HoldSec, 9);
            Assert.Equal(TuningSettings.MaxHoldSec, settings.WithHoldSec(100.0).HoldSec, 9);
            Assert.Equal(TuningSettings.MinHoldSec, settings.WithHoldSec(-1.0).HoldSec, 9);
        }

        [Fact]
        public void StepHold_PlusAndMinusOneStep()
        {
            var settings = new TuningSettings(TuningSettings.DefaultHoldSec);
            Assert.Equal(3.0, settings.StepHold(1).HoldSec, 9);
            Assert.Equal(2.0, settings.StepHold(-1).HoldSec, 9);
            Assert.Equal(4.0, settings.StepHold(3).HoldSec, 9);
        }

        [Fact]
        public void StepHold_StopsAtUpperBound()
        {
            var settings = new TuningSettings(TuningSettings.DefaultHoldSec).StepHold(7); // 2,5 + 3,5 = 6,0
            Assert.Equal(TuningSettings.MaxHoldSec, settings.HoldSec, 9);
            Assert.Equal(TuningSettings.MaxHoldSec, settings.StepHold(1).HoldSec, 9);
            Assert.Equal(TuningSettings.MaxHoldSec, settings.StepHold(5).HoldSec, 9);
        }

        [Fact]
        public void StepHold_StopsAtLowerBound()
        {
            var settings = new TuningSettings(TuningSettings.DefaultHoldSec).StepHold(-3); // 2,5 − 1,5 = 1,0
            Assert.Equal(TuningSettings.MinHoldSec, settings.HoldSec, 9);
            Assert.Equal(TuningSettings.MinHoldSec, settings.StepHold(-1).HoldSec, 9);
            Assert.Equal(TuningSettings.MinHoldSec, settings.StepHold(-10).HoldSec, 9);
        }

        [Fact]
        public void StepHold_ZeroKeepsSameValue()
        {
            Assert.Equal(3.25, new TuningSettings(3.25).StepHold(0).HoldSec, 9);
            Assert.Equal(TuningSettings.DefaultHoldSec, TuningSettings.Default.StepHold(0).HoldSec, 9);
        }

        [Fact]
        public void HoldWords_OneSecond_GivesAccusative()
        {
            Assert.Equal("1 секунду", TuningSettings.HoldWords(1.0));
        }

        [Fact]
        public void HoldWords_TwoToFourSeconds_GivePlural()
        {
            Assert.Equal("2 секунды", TuningSettings.HoldWords(2.0));
            Assert.Equal("3 секунды", TuningSettings.HoldWords(3.0));
            Assert.Equal("4 секунды", TuningSettings.HoldWords(4.0));
        }

        [Fact]
        public void HoldWords_FiveAndSixSeconds_GiveGenitivePlural()
        {
            Assert.Equal("5 секунд", TuningSettings.HoldWords(5.0));
            Assert.Equal("6 секунд", TuningSettings.HoldWords(6.0));
        }

        [Fact]
        public void HoldWords_FractionalSeconds_GiveCommaAndPlural()
        {
            Assert.Equal("1,5 секунды", TuningSettings.HoldWords(1.5));
            Assert.Equal("2,5 секунды", TuningSettings.HoldWords(2.5));
            Assert.Equal("3,5 секунды", TuningSettings.HoldWords(3.5));
        }
    }
}
