// T111f3b0: тесты ядра — линза шага ступени Play (specs/player/trial-play-states.md,
// «Правило чтения шага по сегодняшним полям (линза, этапы b)»): по факту на каждую строку
// правила и значения по умолчанию — «отсчёта нет». Порядок перекрытий, суффикс .Stop
// и полнота имён PlaySteps.All — PlayLensOrderTests.

using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, PlayLens (T111f3b0): записи флагов хода, дающие шаг каждой строки правила.</summary>
    public class PlayLensTests
    {
        /// <summary>(1) Строка 1 Preview: показ записи один, остальные флаги ложны.</summary>
        [Fact]
        public void PreviewRow_PreviewModeAlone_GivesPreview()
        {
            Assert.Equal(
                PlaySteps.Preview,
                PlayLens.StepOf(new PlayFlags { PreviewMode = true }));
        }

        /// <summary>(2) Строка 2 Final: итоги показаны, показа нет.</summary>
        [Fact]
        public void FinalRow_FinalShownAlone_GivesFinal()
        {
            Assert.Equal(
                PlaySteps.Final,
                PlayLens.StepOf(new PlayFlags { FinalShown = true }));
        }

        /// <summary>(3) Строка 3 WaitStartPose: ожидание начальной позы, прочее ложно.</summary>
        [Fact]
        public void StartGateRow_StartGateAlone_GivesWaitStartPose()
        {
            Assert.Equal(
                PlaySteps.WaitStartPose,
                PlayLens.StepOf(new PlayFlags { StartGate = true }));
        }

        /// <summary>(4) Строка 4 Prepare: отсчёт больше нуля и отсчёт после паузы с откатом.</summary>
        [Fact]
        public void PrepareRow_ResumeCountdownWithTime_GivesPrepare()
        {
            Assert.Equal(
                PlaySteps.Prepare,
                PlayLens.StepOf(new PlayFlags { CountdownRemaining = 3, ResumeCountdown = true }));
        }

        /// <summary>(5) Строка 5 Countdown: отсчёт больше нуля без отсчёта после паузы.</summary>
        [Fact]
        public void CountdownRow_CountdownWithoutResume_GivesCountdown()
        {
            Assert.Equal(
                PlaySteps.Countdown,
                PlayLens.StepOf(new PlayFlags { CountdownRemaining = 3 }));
        }

        /// <summary>(6) Строка 6 Playing: паузы нет — даже с открытыми экранами паузы.</summary>
        [Fact]
        public void PlayingRow_NoPause_GivesPlaying()
        {
            Assert.Equal(PlaySteps.Playing, PlayLens.StepOf(default));
            Assert.Equal(
                PlaySteps.Playing,
                PlayLens.StepOf(new PlayFlags { PauseViewsOpen = true, PauseMenuOpen = true }));
        }

        /// <summary>(7) Строка 7 PauseViews: носитель на паузе, экран «Ракурсы эталона» открыт.</summary>
        [Fact]
        public void PauseViewsRow_ViewsOpenWhilePaused_GivesPauseViews()
        {
            Assert.Equal(
                PlaySteps.PauseViews,
                PlayLens.StepOf(new PlayFlags { Paused = true, PauseViewsOpen = true }));
        }

        /// <summary>(8) Строка 8 PauseCamera: носитель на паузе, экран положений открыт.</summary>
        [Fact]
        public void PauseCameraRow_CameraOpenWhilePaused_GivesPauseCamera()
        {
            Assert.Equal(
                PlaySteps.PauseCamera,
                PlayLens.StepOf(new PlayFlags { Paused = true, PauseCameraOpen = true }));
        }

        /// <summary>(9) Строка 9 PauseMenu: носитель на паузе, меню открыто, экраны закрыты, отсчёта нет.</summary>
        [Fact]
        public void PauseMenuRow_MenuOpenWhilePaused_GivesPauseMenu()
        {
            Assert.Equal(
                PlaySteps.PauseMenu,
                PlayLens.StepOf(new PlayFlags { Paused = true, PauseMenuOpen = true }));
        }

        /// <summary>(10) Строка 10 Paused: носитель на паузе, меню и экраны закрыты.</summary>
        [Fact]
        public void PausedRow_PausedWithAllClosed_GivesPaused()
        {
            Assert.Equal(
                PlaySteps.Paused,
                PlayLens.StepOf(new PlayFlags { Paused = true }));
        }

        /// <summary>(17) Значения по умолчанию: все флаги ложны, нулевой и отрицательный
        /// отсчёт — «отсчёта нет», шаг Playing.</summary>
        [Fact]
        public void Defaults_NoFlags_GivePlaying()
        {
            Assert.Equal(PlaySteps.Playing, PlayLens.StepOf(default));
            Assert.Equal(PlaySteps.Playing, PlayLens.StepOf(new PlayFlags { CountdownRemaining = 0 }));
            Assert.Equal(PlaySteps.Playing, PlayLens.StepOf(new PlayFlags { CountdownRemaining = -1 }));
            Assert.Equal(PlaySteps.Playing, PlayLens.StepOf(new PlayFlags { CountdownRemaining = -0.5 }));
        }
    }
}
