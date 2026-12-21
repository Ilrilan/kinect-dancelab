// T111f3a: тесты ядра — имена шагов ступени Play (specs/player/trial-play-states.md,
// «Шаги ступени Play», «Контракт» → «Новое публичное API»): состав All, распознавание
// шагов и пауз, суффикс .Stop, сборка/снятие суффикса, состояние FlowState.Play.

using System;
using System.Linq;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f3a): имена шагов ступени Play и правило суффикса .Stop.</summary>
    public class PlayStepsTests
    {
        /// <summary>(1) All — ровно 14 имён: десять шагов подряд, затем четыре паузы с суффиксом.</summary>
        [Fact]
        public void All_Exactly14Names_TenStepsThenFourStops()
        {
            var expected = new[]
            {
                "WaitStartPose", "Countdown", "Prepare", "Playing", "Paused",
                "PauseMenu", "PauseCamera", "PauseViews", "Final", "Preview",
                "Paused.Stop", "PauseMenu.Stop", "PauseCamera.Stop", "PauseViews.Stop",
            };

            Assert.Equal(14, PlaySteps.All.Count);
            Assert.Equal(expected, PlaySteps.All);
            Assert.Equal(4, PlaySteps.All.Count(PlaySteps.HasStopSuffix));
            Assert.Equal(10, PlaySteps.All.Count(name => !PlaySteps.HasStopSuffix(name)));
        }

        /// <summary>(2) IsPlayStep — истина для всех 14 имён All, ложь для прочих строк.</summary>
        [Fact]
        public void IsPlayStep_TrueForAll14_FalseForOthers()
        {
            foreach (var name in PlaySteps.All)
            {
                Assert.True(PlaySteps.IsPlayStep(name), name);
            }

            foreach (var name in new string?[] { "", null, "Menu", "PauseMenu.Stopx" })
            {
                Assert.False(PlaySteps.IsPlayStep(name), name ?? "null");
            }
        }

        /// <summary>(3) IsPauseStep — истина для восьми имён (четыре паузы с суффиксом и без),
        /// ложь для Playing, Final и прочих строк.</summary>
        [Fact]
        public void IsPauseStep_TrueForEightPauseNames_FalseForOthers()
        {
            foreach (var name in new string?[]
            {
                "Paused", "Paused.Stop",
                "PauseMenu", "PauseMenu.Stop",
                "PauseCamera", "PauseCamera.Stop",
                "PauseViews", "PauseViews.Stop",
            })
            {
                Assert.True(PlaySteps.IsPauseStep(name), name ?? "null");
            }

            foreach (var name in new string?[]
            {
                PlaySteps.Playing, PlaySteps.Final, "", null, "Menu", "PauseMenu.Stopx",
            })
            {
                Assert.False(PlaySteps.IsPauseStep(name), name ?? "null");
            }
        }

        /// <summary>(4) HasStopSuffix — истина только для имён с суффиксом .Stop.</summary>
        [Fact]
        public void HasStopSuffix_TrueOnlyWithStopSuffix()
        {
            Assert.True(PlaySteps.HasStopSuffix("Paused.Stop"));
            Assert.True(PlaySteps.HasStopSuffix("PauseMenu.Stop"));
            Assert.True(PlaySteps.HasStopSuffix("PauseCamera.Stop"));
            Assert.True(PlaySteps.HasStopSuffix("PauseViews.Stop"));

            Assert.False(PlaySteps.HasStopSuffix("Paused"));
            Assert.False(PlaySteps.HasStopSuffix("Playing"));
            Assert.False(PlaySteps.HasStopSuffix("PauseMenu.Stopx"));
            Assert.False(PlaySteps.HasStopSuffix("Stop"));
            Assert.False(PlaySteps.HasStopSuffix(""));
            Assert.False(PlaySteps.HasStopSuffix(null));
        }

        /// <summary>(5) WithStop ставит суффикс; повторный вызов не удваивает его.</summary>
        [Fact]
        public void WithStop_AppendsSuffixOnce_RepeatDoesNotDouble()
        {
            Assert.Equal("PauseMenu.Stop", PlaySteps.WithStop("PauseMenu"));
            Assert.Equal("Paused.Stop", PlaySteps.WithStop("Paused"));
            Assert.Equal("PauseCamera.Stop", PlaySteps.WithStop("PauseCamera"));
            Assert.Equal("PauseViews.Stop", PlaySteps.WithStop("PauseViews"));

            Assert.Equal("PauseMenu.Stop", PlaySteps.WithStop("PauseMenu.Stop"));
            Assert.Equal("Paused.Stop", PlaySteps.WithStop("Paused.Stop"));
        }

        /// <summary>(6) BaseOf снимает суффикс; чужие имена (и отсутствие имени) остаются как есть.</summary>
        [Fact]
        public void BaseOf_RemovesSuffix_KeepsOtherNamesAsIs()
        {
            Assert.Equal("PauseMenu", PlaySteps.BaseOf("PauseMenu.Stop"));
            Assert.Equal("Paused", PlaySteps.BaseOf("Paused.Stop"));
            Assert.Equal("PauseCamera", PlaySteps.BaseOf("PauseCamera.Stop"));
            Assert.Equal("PauseViews", PlaySteps.BaseOf("PauseViews.Stop"));

            Assert.Equal("Playing", PlaySteps.BaseOf("Playing"));
            Assert.Equal("Menu", PlaySteps.BaseOf("Menu"));
            Assert.Equal("PauseMenu.Stopx", PlaySteps.BaseOf("PauseMenu.Stopx"));
            Assert.Equal(string.Empty, PlaySteps.BaseOf(string.Empty));
            Assert.Null(PlaySteps.BaseOf(null));
        }

        /// <summary>(7) WithStop и BaseOf — обратные операции.</summary>
        [Fact]
        public void WithStopThenBaseOf_RoundTrip_ReturnsOriginal()
        {
            foreach (var name in new[] { "PauseMenu", "Paused", "PauseCamera", "PauseViews", "Playing" })
            {
                Assert.Equal(name, PlaySteps.BaseOf(PlaySteps.WithStop(name)));
            }
        }

        /// <summary>(8) State строит состояние ступени Play с шагом; в журнале — Play.<шаг>.</summary>
        [Fact]
        public void State_BuildsPlayStateWithStep()
        {
            var playing = PlaySteps.State("Playing");
            Assert.Equal(Stage.Play, playing.Stage);
            Assert.Equal("Playing", playing.Step);
            Assert.Equal("Play.Playing", playing.Name);

            var pauseMenuStop = PlaySteps.State("PauseMenu.Stop");
            Assert.Equal(Stage.Play, pauseMenuStop.Stage);
            Assert.Equal("PauseMenu.Stop", pauseMenuStop.Step);
            Assert.Equal("Play.PauseMenu.Stop", pauseMenuStop.Name);
        }
    }
}
