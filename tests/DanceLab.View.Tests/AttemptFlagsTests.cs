// C1c-1 (изменение автомата, specs/player/trial-architecture-change.md, задача C1c): безоконная
// проверка читальщика шести признаков хода. Признаки выводятся из шага автомата чистыми
// предикатами ядра (PlaySteps, C1a): каждый истинен ровно на своих шагах из списка всех
// четырнадцати, вне ступени Play (пустой шаг) и на чужом имени все ложны, при смене шага
// читальщик отвечает сразу. Шаг тест ставит двойнику IAttemptFlow. Окно не создаётся.

using System;
using System.Collections.Generic;
using System.Linq;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Читальщик признаков хода из шага автомата (C1c-1): только чтение, без записей.</summary>
    public class AttemptFlagsTests
    {
        private static readonly string[] Flags =
        {
            "PreviewMode", "FinalShown", "StartGate", "ResumeCountdown", "StopPoseRollback", "PauseMenuOpen",
        };

        /// <summary>Имена признаков для теории: по одному случаю на признак.</summary>
        public static IEnumerable<object[]> AllFlags() => Flags.Select(flag => new object[] { flag });

        /// <summary>Шаги, на которых признак истинен (выписаны прямо, не через предикаты).</summary>
        private static string[] OwnSteps(string flag)
        {
            switch (flag)
            {
                case "PreviewMode":
                    return new[] { PlaySteps.Preview };
                case "FinalShown":
                    return new[] { PlaySteps.Final };
                case "StartGate":
                    return new[] { PlaySteps.WaitStartPose };
                case "ResumeCountdown":
                    return new[] { PlaySteps.Prepare };
                case "StopPoseRollback":
                    return new[]
                    {
                        PlaySteps.Paused + PlaySteps.StopSuffix, PlaySteps.PauseMenu + PlaySteps.StopSuffix,
                        PlaySteps.PauseCamera + PlaySteps.StopSuffix, PlaySteps.PauseViews + PlaySteps.StopSuffix,
                    };
                case "PauseMenuOpen":
                    return new[]
                    {
                        PlaySteps.PauseMenu, PlaySteps.PauseCamera, PlaySteps.PauseViews,
                        PlaySteps.PauseMenu + PlaySteps.StopSuffix, PlaySteps.PauseCamera + PlaySteps.StopSuffix,
                        PlaySteps.PauseViews + PlaySteps.StopSuffix,
                    };
                default:
                    throw new ArgumentOutOfRangeException(nameof(flag), flag, "имя признака");
            }
        }

        private static bool Read(AttemptFlags flags, string name)
        {
            switch (name)
            {
                case "PreviewMode": return flags.PreviewMode;
                case "FinalShown": return flags.FinalShown;
                case "StartGate": return flags.StartGate;
                case "ResumeCountdown": return flags.ResumeCountdown;
                case "StopPoseRollback": return flags.StopPoseRollback;
                case "PauseMenuOpen": return flags.PauseMenuOpen;
                default: throw new ArgumentOutOfRangeException(nameof(name), name, "имя признака");
            }
        }

        /// <summary>Признак истинен ровно на своих шагах и ложен на остальных шагах списка всех шагов.</summary>
        [Theory]
        [MemberData(nameof(AllFlags))]
        public void Flag_TrueExactlyOnItsOwnSteps(string flag)
        {
            var flow = new StubAttemptFlow();
            var flags = new AttemptFlags(flow, new CarrierState());
            var own = OwnSteps(flag);
            foreach (var step in PlaySteps.All.Concat(own))
            {
                flow.Step = step;
                Assert.True(Read(flags, flag) == own.Contains(step), flag + " на шаге " + step);
            }
        }

        /// <summary>Вне ступени Play (пустой шаг) и на чужом имени все шесть признаков ложны.</summary>
        [Theory]
        [InlineData("")]
        [InlineData("Playing.Stop-extra")]
        [InlineData("preview")]
        public void OffStageAndForeignStep_AllSixFalse(string step)
        {
            var flow = new StubAttemptFlow();
            var flags = new AttemptFlags(flow, new CarrierState());
            flow.Step = step;
            foreach (var flag in Flags)
            {
                Assert.False(Read(flags, flag), flag + " на шаге " + step);
            }
        }

        /// <summary>Читальщик не хранит ничего своего: смена шага у автомата меняет ответ сразу.</summary>
        [Fact]
        public void StepChange_ReflectsImmediately()
        {
            var flow = new StubAttemptFlow();
            var flags = new AttemptFlags(flow, new CarrierState());
            Assert.False(flags.PreviewMode);
            flow.Step = PlaySteps.Preview;
            Assert.True(flags.PreviewMode);
            flow.Step = PlaySteps.Prepare;
            Assert.False(flags.PreviewMode);
            Assert.True(flags.ResumeCountdown);
        }

        /// <summary>Пауза (C1c-2): на ступени Play вне показа — правило шага CarrierHalted; данные
        /// носителя нарочно противоположны: на этих шагах читается шаг.</summary>
        [Theory]
        [InlineData(PlaySteps.WaitStartPose, true)]
        [InlineData(PlaySteps.Countdown, true)]
        [InlineData(PlaySteps.Prepare, true)]
        [InlineData(PlaySteps.Paused, true)]
        [InlineData(PlaySteps.PauseMenu, true)]
        [InlineData(PlaySteps.PauseMenu + PlaySteps.StopSuffix, true)]
        [InlineData(PlaySteps.PauseCamera, true)]
        [InlineData(PlaySteps.PauseViews, true)]
        [InlineData(PlaySteps.Final, true)]
        [InlineData(PlaySteps.Playing, false)]
        public void Paused_OnStageOutsidePreview_FollowsStep(string step, bool expected)
        {
            var flow = new StubAttemptFlow();
            var carrier = new CarrierState { Halted = !expected };
            var flags = new AttemptFlags(flow, carrier);
            flow.Step = step;
            Assert.Equal(expected, flags.Paused);
        }

        /// <summary>Пауза: в показе и вне ступени Play читает данные носителя «стоит или идёт».</summary>
        [Theory]
        [InlineData("")]
        [InlineData(PlaySteps.Preview)]
        public void Paused_InPreviewAndOffStage_ReadsCarrier(string step)
        {
            var flow = new StubAttemptFlow();
            var carrier = new CarrierState();
            var flags = new AttemptFlags(flow, carrier);
            flow.Step = step;
            Assert.False(flags.Paused);
            carrier.Halted = true;
            Assert.True(flags.Paused);
        }
    }
}
