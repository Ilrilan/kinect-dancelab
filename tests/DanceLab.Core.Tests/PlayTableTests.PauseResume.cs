using System;
using System.Collections.Generic;
using System.Linq;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
public partial class PlayTableTests
    {

        /// <summary>(л, B1) Клетки паузы и позы остановки на Playing — по одному условному
        /// варианту: (Press, PlayPause) — [CarrierOpen] Pause -> PauseMenu, (StopPoseFired, null)
        /// — [CarrierOpen] PauseByStopPose -> PauseMenu.Stop.</summary>
        [Fact]
        public void PauseCell_GuardedByCarrierOpen()
        {
            var pause = PlayerFlow.Table[PlaySteps.State(PlaySteps.Playing)][new FlowKey(CommandKind.Press, Targets.PlayPause)];
            Assert.Single(pause);
            Assert.Equal(PlayGuards.CarrierOpen, pause[0].Guard);
            Assert.Equal("Pause", pause[0].Action);
            Assert.Equal(PlaySteps.State(PlaySteps.PauseMenu), pause[0].To);

            var stopPose = PlayerFlow.Table[PlaySteps.State(PlaySteps.Playing)][new FlowKey(CommandKind.StopPoseFired, null)];
            Assert.Single(stopPose);
            Assert.Equal(PlayGuards.CarrierOpen, stopPose[0].Guard);
            Assert.Equal("PauseByStopPose", stopPose[0].Action);
            Assert.Equal(PlaySteps.State(PlaySteps.PauseMenu + PlaySteps.StopSuffix), stopPose[0].To);
        }

        /// <summary>(м, B1) Клетка продолжения с паузы (ResumeCell) в восьми состояниях паузы:
        /// для Press:PlayPause и Resume (и Cancel у Paused, Paused.Stop, PauseMenu, PauseMenu.Stop)
        /// — ровно 4 варианта по порядку: [Rollback] ResumeWithRollback -> Prepare,
        /// [MusicEnded] ResumeTail -> Playing, [CarrierAtEnd] RestartFromEnd -> Playing,
        /// [CarrierOpen] Resume -> Playing.</summary>
        [Fact]
        public void ResumeCell_FourVariantsInOrder()
        {
            var expected = new[]
            {
                (PlayGuards.Rollback, "ResumeWithRollback", PlaySteps.Prepare),
                (PlayGuards.MusicEnded, "ResumeTail", PlaySteps.Playing),
                (PlayGuards.CarrierAtEnd, "RestartFromEnd", PlaySteps.Playing),
                (PlayGuards.CarrierOpen, "Resume", PlaySteps.Playing),
            };
            var cells = new List<(string Step, CommandKind Kind, string? Target)>();
            foreach (var step in new[] { PlaySteps.Paused, PlaySteps.Paused + PlaySteps.StopSuffix, PlaySteps.PauseMenu, PlaySteps.PauseMenu + PlaySteps.StopSuffix })
            {
                cells.Add((step, CommandKind.Cancel, null));
            }

            foreach (var step in new[]
            {
                PlaySteps.Paused,
                PlaySteps.Paused + PlaySteps.StopSuffix,
                PlaySteps.PauseMenu,
                PlaySteps.PauseMenu + PlaySteps.StopSuffix,
                PlaySteps.PauseCamera,
                PlaySteps.PauseCamera + PlaySteps.StopSuffix,
                PlaySteps.PauseViews,
                PlaySteps.PauseViews + PlaySteps.StopSuffix,
            })
            {
                cells.Add((step, CommandKind.Press, Targets.PlayPause));
                cells.Add((step, CommandKind.Resume, null));
            }

            Assert.Equal(20, cells.Count);
            foreach (var (step, kind, target) in cells)
            {
                var edges = PlayerFlow.Table[PlaySteps.State(step)][new FlowKey(kind, target)];
                Assert.Equal(4, edges.Count);
                for (var i = 0; i < expected.Length; i++)
                {
                    Assert.Equal(expected[i].Item1, edges[i].Guard);
                    Assert.Equal(expected[i].Item2, edges[i].Action);
                    Assert.Equal(PlaySteps.State(expected[i].Item3), edges[i].To);
                }
            }
        }

        /// <summary>(н, B1) Тик отсчёта «Приготовиться» (Prepare, CountdownTick) — ровно 5
        /// вариантов по порядку: [CountdownNotLastTick] CountdownTickStep -> Prepare,
        /// [CarrierClosed] PrepareEndHalted -> Paused, [MusicEnded] PrepareEndTail -> Playing,
        /// [CarrierAtEnd] PrepareEndRestart -> Playing, PrepareEnd -> Playing.</summary>
        [Fact]
        public void PrepareTick_FiveVariantsInOrder()
        {
            var edges = PlayerFlow.Table[PlaySteps.State(PlaySteps.Prepare)][new FlowKey(CommandKind.CountdownTick, null)];
            Assert.Equal(5, edges.Count);
            var expected = new[]
            {
                (PlayGuards.CountdownNotLastTick, "CountdownTickStep", PlaySteps.Prepare),
                (PlayGuards.CarrierClosed, "PrepareEndHalted", PlaySteps.Paused),
                (PlayGuards.MusicEnded, "PrepareEndTail", PlaySteps.Playing),
                (PlayGuards.CarrierAtEnd, "PrepareEndRestart", PlaySteps.Playing),
                (null, "PrepareEnd", PlaySteps.Playing),
            };
            for (var i = 0; i < expected.Length; i++)
            {
                Assert.Equal(expected[i].Item1, edges[i].Guard);
                Assert.Equal(expected[i].Item2, edges[i].Action);
                Assert.Equal(PlaySteps.State(expected[i].Item3), edges[i].To);
            }
        }

        /// <summary>(о, B1) «Плей/пауза» под итоговой карточкой (Final, Press:PlayPause) —
        /// ровно 3 варианта: [CarrierMoving] Pause -> Final, [CarrierAtEnd] RestartFromEnd ->
        /// Playing, [CarrierOpen] Resume -> Final; шаг под карточкой не меняется.</summary>
        [Fact]
        public void FinalPlayPause_ThreeVariants()
        {
            var edges = PlayerFlow.Table[PlaySteps.State(PlaySteps.Final)][new FlowKey(CommandKind.Press, Targets.PlayPause)];
            Assert.Equal(3, edges.Count);
            var expected = new[]
            {
                (PlayGuards.CarrierMoving, "Pause", PlaySteps.Final),
                (PlayGuards.CarrierAtEnd, "RestartFromEnd", PlaySteps.Playing),
                (PlayGuards.CarrierOpen, "Resume", PlaySteps.Final),
            };
            for (var i = 0; i < expected.Length; i++)
            {
                Assert.Equal(expected[i].Item1, edges[i].Guard);
                Assert.Equal(expected[i].Item2, edges[i].Action);
                Assert.Equal(PlaySteps.State(expected[i].Item3), edges[i].To);
            }
        }
    }
}
