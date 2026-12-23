// T111f3a: тесты ядра — имена целей нажатия ступени Play (specs/player/trial-play-states.md,
// «Контракт» → «Новое публичное API»): простые константы, составные цели вида
// «имя:аргумент», префиксы составных целей.

using System;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f3a): единый источник имён целей нажатия.</summary>
    public class TargetsTests
    {
        /// <summary>(1) Простые цели — точные строки.</summary>
        [Fact]
        public void SimpleTargets_ExactStrings()
        {
            Assert.Equal("PlayPause", Targets.PlayPause);
            Assert.Equal("PauseCameraScreen", Targets.PauseCameraScreen);
            Assert.Equal("PauseViewsScreen", Targets.PauseViewsScreen);
            Assert.Equal("PauseSecondRow", Targets.PauseSecondRow);
            Assert.Equal("PauseMainRow", Targets.PauseMainRow);
            Assert.Equal("PauseScreensClose", Targets.PauseScreensClose);
            Assert.Equal("PauseViewsClose", Targets.PauseViewsClose);
            Assert.Equal("StopPreview", Targets.StopPreview);
        }

        /// <summary>(2) Составные цели — вид «имя:аргумент»; число инвариантной культурой.</summary>
        [Fact]
        public void CompoundTargets_NameColonArgument()
        {
            Assert.Equal("PauseCamera:c03", Targets.PauseCamera("c03"));
            Assert.Equal("PauseSecond:2", Targets.PauseSecond(2));
            Assert.Equal("PauseSecond:12", Targets.PauseSecond(12));
            Assert.Equal("PauseViewsCount:1", Targets.PauseViewsCount(1));
            Assert.Equal("PauseViewsCount:2", Targets.PauseViewsCount(2));
            Assert.Equal("Camera:c01", Targets.Camera("c01"));
        }

        /// <summary>(3) Каждая составная цель начинается со своего префикса.</summary>
        [Fact]
        public void CompoundTargets_StartWithOwnPrefix()
        {
            Assert.StartsWith(Targets.PauseCameraPrefix, Targets.PauseCamera("c03"), StringComparison.Ordinal);
            Assert.StartsWith(Targets.PauseSecondPrefix, Targets.PauseSecond(2), StringComparison.Ordinal);
            Assert.StartsWith(Targets.PauseViewsCountPrefix, Targets.PauseViewsCount(1), StringComparison.Ordinal);
            Assert.StartsWith(Targets.CameraPrefix, Targets.Camera("c01"), StringComparison.Ordinal);
        }

        /// <summary>(4) Аргумент составной цели после двоеточия (T111f8o): «Camera:c03» → «c03».</summary>
        [Fact]
        public void AfterColon_VoiceCameraTarget()
        {
            var step = new FlowStep(
                FlowState.PreGame(PreGameScreen.Menu),
                new FlowCommand(CommandKind.Press, "Camera:c03", FlowSource.Voice),
                FlowState.Play("dance"),
                "SwitchAngle",
                null);
            Assert.Equal("c03", Targets.AfterColon(step));
        }

        /// <summary>(5) Аргумент после двоеточия (T111f8o): «PauseCamera:c03» → «c03».</summary>
        [Fact]
        public void AfterColon_PauseCameraTarget()
        {
            var step = new FlowStep(
                FlowState.Play("pause"),
                new FlowCommand(CommandKind.Press, "PauseCamera:c03", FlowSource.Pointer),
                FlowState.Play("pause"),
                "PauseCamera",
                null);
            Assert.Equal("c03", Targets.AfterColon(step));
        }

        /// <summary>(6) Число составной цели (T111f8o): «PauseViewsCount:2» → 2.</summary>
        [Fact]
        public void Number_PauseViewsCount()
        {
            var step = new FlowStep(
                FlowState.Play("pause"),
                new FlowCommand(CommandKind.Press, "PauseViewsCount:2", FlowSource.Pointer),
                FlowState.Play("pause"),
                "PauseViewsCount",
                null);
            Assert.Equal(2, Targets.Number(step));
        }

        /// <summary>(7) Число составной цели (T111f8o): «PauseSecond:12» → 12 (двузначное).</summary>
        [Fact]
        public void Number_PauseSecond_TwoDigits()
        {
            var step = new FlowStep(
                FlowState.Play("pause"),
                new FlowCommand(CommandKind.Press, "PauseSecond:12", FlowSource.Gesture),
                FlowState.Play("pause"),
                "PauseSecond",
                null);
            Assert.Equal(12, Targets.Number(step));
        }
    }
}
