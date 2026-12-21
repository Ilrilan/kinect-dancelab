// T111f3b0: тесты ядра — линза шага ступени Play (specs/player/trial-play-states.md,
// «Правило чтения шага по сегодняшним полям (линза, этапы b)»): порядок перекрытий строк,
// суффикс .Stop на строках паузы и полнота имён PlaySteps.All. Строки правила и значения
// по умолчанию — PlayLensTests.

using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, PlayLens (T111f3b0): порядок строк правила, суффикс .Stop, имена из All.</summary>
    public class PlayLensOrderTests
    {
        /// <summary>Набор комбинаций: базовые нули, по одному флагу, паузы с суффиксом и все флаги разом.</summary>
        private static readonly PlayFlags[] Combinations =
        {
            default,
            new PlayFlags { PreviewMode = true },
            new PlayFlags { FinalShown = true },
            new PlayFlags { StartGate = true },
            new PlayFlags { CountdownRemaining = 4 },
            new PlayFlags { CountdownRemaining = 4, ResumeCountdown = true },
            new PlayFlags { ResumeCountdown = true },
            new PlayFlags { Paused = true },
            new PlayFlags { PauseViewsOpen = true },
            new PlayFlags { PauseCameraOpen = true },
            new PlayFlags { PauseMenuOpen = true },
            new PlayFlags { StopPoseRollback = true },
            new PlayFlags { Paused = true, PauseViewsOpen = true, StopPoseRollback = true },
            new PlayFlags { Paused = true, PauseCameraOpen = true, StopPoseRollback = true },
            new PlayFlags { Paused = true, PauseMenuOpen = true, StopPoseRollback = true },
            new PlayFlags { PreviewMode = true, FinalShown = true, StartGate = true, CountdownRemaining = 2, ResumeCountdown = true, Paused = true, PauseViewsOpen = true, PauseCameraOpen = true, PauseMenuOpen = true, StopPoseRollback = true },
        };

        /// <summary>(11) Порядок: показ записи перекрывает все остальные флаги, даже если все
        /// выставлены; .Stop на непаузе не появляется.</summary>
        [Fact]
        public void Order_PreviewOverridesAllFlags_GivesPreviewWithoutStop()
        {
            var all = new PlayFlags
            {
                PreviewMode = true,
                FinalShown = true,
                StartGate = true,
                CountdownRemaining = 2,
                ResumeCountdown = true,
                Paused = true,
                PauseViewsOpen = true,
                PauseCameraOpen = true,
                PauseMenuOpen = true,
                StopPoseRollback = true,
            };

            Assert.Equal(PlaySteps.Preview, PlayLens.StepOf(all));
        }

        /// <summary>(12) Порядок: итоги перекрывают всё, кроме показа записи; .Stop не появляется.</summary>
        [Fact]
        public void Order_FinalOverridesAllButPreview_GivesFinalWithoutStop()
        {
            Assert.Equal(
                PlaySteps.Final,
                PlayLens.StepOf(new PlayFlags
                {
                    FinalShown = true,
                    StartGate = true,
                    CountdownRemaining = 2,
                    ResumeCountdown = true,
                    Paused = true,
                    PauseViewsOpen = true,
                    PauseCameraOpen = true,
                    PauseMenuOpen = true,
                    StopPoseRollback = true,
                }));
        }

        /// <summary>(13) Порядок: ожидание начальной позы перекрывает отсчёт, танец и паузу;
        /// .Stop не появляется.</summary>
        [Fact]
        public void Order_StartGateOverridesCountdownDancePause_GivesWaitStartPose()
        {
            Assert.Equal(
                PlaySteps.WaitStartPose,
                PlayLens.StepOf(new PlayFlags
                {
                    StartGate = true,
                    CountdownRemaining = 2,
                    ResumeCountdown = true,
                    Paused = true,
                    PauseViewsOpen = true,
                    PauseCameraOpen = true,
                    PauseMenuOpen = true,
                    StopPoseRollback = true,
                }));
        }

        /// <summary>(14) Порядок: отсчёт больше нуля с отсчётом после паузы даёт Prepare,
        /// без него — Countdown; обе строки перекрывают паузу с открытыми экранами.</summary>
        [Fact]
        public void Order_CountdownTime_SplitsPrepareAndCountdown()
        {
            var pauseWithScreens = new PlayFlags
            {
                CountdownRemaining = 2.5,
                Paused = true,
                PauseViewsOpen = true,
                PauseCameraOpen = true,
                PauseMenuOpen = true,
            };

            Assert.Equal(
                PlaySteps.Prepare,
                PlayLens.StepOf(new PlayFlags { CountdownRemaining = 2.5, ResumeCountdown = true, Paused = true, PauseViewsOpen = true, PauseCameraOpen = true, PauseMenuOpen = true }));
            Assert.Equal(PlaySteps.Countdown, PlayLens.StepOf(pauseWithScreens));
        }

        /// <summary>(15) Суффикс: отметка отката даёт .Stop на каждой из четырёх пауз.</summary>
        [Fact]
        public void StopSuffix_AppendedOnEachOfFourPauses()
        {
            Assert.Equal(
                PlaySteps.Paused + PlaySteps.StopSuffix,
                PlayLens.StepOf(new PlayFlags { Paused = true, StopPoseRollback = true }));
            Assert.Equal(
                PlaySteps.PauseViews + PlaySteps.StopSuffix,
                PlayLens.StepOf(new PlayFlags { Paused = true, PauseViewsOpen = true, StopPoseRollback = true }));
            Assert.Equal(
                PlaySteps.PauseCamera + PlaySteps.StopSuffix,
                PlayLens.StepOf(new PlayFlags { Paused = true, PauseCameraOpen = true, StopPoseRollback = true }));
            Assert.Equal(
                PlaySteps.PauseMenu + PlaySteps.StopSuffix,
                PlayLens.StepOf(new PlayFlags { Paused = true, PauseMenuOpen = true, StopPoseRollback = true }));
        }

        /// <summary>(16) Суффикс: отметка отката не действует на Playing, Countdown и Final
        /// (а также Preview, WaitStartPose, Prepare).</summary>
        [Fact]
        public void StopSuffix_AbsentOnNonPauseSteps()
        {
            Assert.Equal(PlaySteps.Playing, PlayLens.StepOf(new PlayFlags { StopPoseRollback = true }));
            Assert.Equal(
                PlaySteps.Countdown,
                PlayLens.StepOf(new PlayFlags { CountdownRemaining = 3, StopPoseRollback = true }));
            Assert.Equal(
                PlaySteps.Final,
                PlayLens.StepOf(new PlayFlags { FinalShown = true, StopPoseRollback = true }));
            Assert.Equal(
                PlaySteps.Preview,
                PlayLens.StepOf(new PlayFlags { PreviewMode = true, StopPoseRollback = true }));
            Assert.Equal(
                PlaySteps.WaitStartPose,
                PlayLens.StepOf(new PlayFlags { StartGate = true, StopPoseRollback = true }));
            Assert.Equal(
                PlaySteps.Prepare,
                PlayLens.StepOf(new PlayFlags { CountdownRemaining = 3, ResumeCountdown = true, StopPoseRollback = true }));
        }

        /// <summary>(18) Полнота: на наборе комбинаций (базовые нули и по одному флагу,
        /// паузы с отметкой отката, все флаги разом) каждый возвращённый шаг — имя из
        /// PlaySteps.All.</summary>
        [Fact]
        public void StepOf_Combinations_AlwaysReturnsNameFromAll()
        {
            foreach (var flags in Combinations)
            {
                Assert.Contains(PlayLens.StepOf(flags), (IEnumerable<string>)PlaySteps.All);
            }
        }
    }
}
