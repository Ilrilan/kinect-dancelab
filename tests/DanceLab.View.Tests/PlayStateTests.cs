// T111f3c2b: держатель состояния хода PlayState — признаки читаются из записанных данных
// и шага автомата (спека trial-play-states.md, этап T111f3c2b): «данные или шаг» для
// Paused/StartGate/PreviewMode/FinalShown, «только из шага» для ResumeCountdown/
// StopPoseRollback/PauseMenuOpen, пустой шаг и ступень вне Play, Flags и данные попытки.
// Без окна: шаг подаёт StubAttemptFlow (двойник IAttemptFlow).

using System;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Держатель состояния хода PlayState (T111f3c2b): признаки из данных и шага,
    /// учёт ступени окна, Flags, данные попытки, дефолты.</summary>
    public class PlayStateTests
    {
        /// <summary>Факт 1: Paused — данные или шаг: true при Held на любом шаге, true без Held
        /// на каждом шаге, где носитель стоит, false на Playing и Preview.</summary>
        [Fact]
        public void Paused_IsHeldOrCarrierHalted()
        {
            var flow = new StubAttemptFlow();
            var s = new PlayState(flow);
            foreach (var step in PlaySteps.All)
            {
                flow.Step = step;
                s.Held = true;
                Assert.True(s.Paused); // данные: носитель поставлен на паузу командой
                s.Held = false;
                Assert.Equal(PlaySteps.CarrierHalted(step), s.Paused); // шаг: носитель стоит
            }

            Assert.True(s.Paused); // последний шаг цикла — PauseViews.Stop: носитель стоит
            flow.Step = PlaySteps.Playing;
            Assert.False(s.Paused); // идущий трек
            flow.Step = PlaySteps.Preview;
            Assert.False(s.Paused); // показ
        }

        /// <summary>Факт 2: StartGate, PreviewMode и FinalShown — данные или свой шаг
        /// (WaitStartPose, Preview, Final): данные дают признак на любом шаге, без данных
        /// признак истинен только на своём шаге.</summary>
        [Fact]
        public void StartGate_PreviewMode_FinalShown_AreDataOrOwnStep()
        {
            var flow = new StubAttemptFlow();
            var s = new PlayState(flow);
            foreach (var step in PlaySteps.All)
            {
                flow.Step = step;
                s.Gate = true;
                Assert.True(s.StartGate); // данные: ожидание начальной позы запросили
                s.PreviewOn = true;
                Assert.True(s.PreviewMode); // данные: показ включили
                s.FinalOn = true;
                Assert.True(s.FinalShown); // данные: итоговая карточка показана
                s.Gate = false;
                s.PreviewOn = false;
                s.FinalOn = false;
                Assert.Equal(step == PlaySteps.WaitStartPose, s.StartGate); // свой шаг
                Assert.Equal(step == PlaySteps.Preview, s.PreviewMode);
                Assert.Equal(step == PlaySteps.Final, s.FinalShown);
            }
        }

        /// <summary>Факт 3: ResumeCountdown, StopPoseRollback и PauseMenuOpen читаются
        /// только из шага: Prepare; имена с суффиксом .Stop; слой меню паузы
        /// (PauseMenu, PauseCamera, PauseViews — с суффиксом и без).</summary>
        [Fact]
        public void StepOnly_ReadsComeFromStep()
        {
            var flow = new StubAttemptFlow();
            var s = new PlayState(flow);
            foreach (var step in PlaySteps.All)
            {
                flow.Step = step;
                Assert.Equal(step == PlaySteps.Prepare, s.ResumeCountdown);
                Assert.Equal(PlaySteps.HasStopSuffix(step), s.StopPoseRollback);
                Assert.Equal(PlaySteps.IsMenuLayer(step), s.PauseMenuOpen);
            }

            foreach (var name in new[] { PlaySteps.PauseMenu, PlaySteps.PauseCamera, PlaySteps.PauseViews })
            {
                flow.Step = name;
                Assert.True(s.PauseMenuOpen); // слой меню без суффикса
                flow.Step = name + PlaySteps.StopSuffix;
                Assert.True(s.PauseMenuOpen); // слой меню с суффиксом
            }
        }

        /// <summary>Факт 4: пустой шаг — все три признака «только из шага» ложны, Paused равен Held.</summary>
        [Fact]
        public void EmptyStep_StepOnlyFlagsFalse_PausedEqualsHeld()
        {
            var flow = new StubAttemptFlow();
            var s = new PlayState(flow);
            Assert.Empty(flow.Step);
            Assert.False(s.ResumeCountdown);
            Assert.False(s.StopPoseRollback);
            Assert.False(s.PauseMenuOpen);
            Assert.False(s.Paused);
            s.Held = true;
            Assert.True(s.Paused); // Paused равен Held
        }

        /// <summary>Факт 5: вне ступени (читатель ступени () => false) шаг не читается:
        /// все семь признаков равны данным, даже когда у двойника непустой шаг.</summary>
        [Fact]
        public void OutsideStage_StepIgnored_FlagsEqualData()
        {
            var flow = new StubAttemptFlow();
            var s = new PlayState(flow, () => false);
            flow.Step = PlaySteps.Preview; // шаг есть, но окно вне ступени: не читается
            Assert.False(s.Paused);
            Assert.False(s.StartGate);
            Assert.False(s.PreviewMode);
            Assert.False(s.FinalShown);
            Assert.False(s.ResumeCountdown);
            Assert.False(s.StopPoseRollback);
            Assert.False(s.PauseMenuOpen);
            s.Held = true;
            s.Gate = true;
            s.PreviewOn = true;
            s.FinalOn = true;
            Assert.True(s.Paused); // данные
            Assert.True(s.StartGate);
            Assert.True(s.PreviewMode);
            Assert.True(s.FinalShown);
            Assert.False(s.ResumeCountdown); // данных у них нет — признак ложен
            Assert.False(s.StopPoseRollback);
            Assert.False(s.PauseMenuOpen);
        }

        /// <summary>Факт 6: Flags переносит все десять значений в PlayFlags.</summary>
        [Fact]
        public void Flags_CarriesAllTenValues()
        {
            var flow = new StubAttemptFlow();
            var s = new PlayState(flow)
            {
                Held = true,
                Gate = true,
                PreviewOn = true,
                FinalOn = true,
                CountdownRemaining = 3,
            };
            flow.Step = PlaySteps.Prepare; // отсчёт «Приготовиться»: ResumeCountdown из шага
            var flags = s.Flags(pauseViewsOpen: true, pauseCameraOpen: false);
            Assert.True(flags.PreviewMode);
            Assert.True(flags.FinalShown);
            Assert.True(flags.StartGate);
            Assert.Equal(3, flags.CountdownRemaining);
            Assert.True(flags.ResumeCountdown); // шаг Prepare
            Assert.True(flags.Paused); // данные: Held
            Assert.True(flags.PauseViewsOpen);
            Assert.False(flags.PauseCameraOpen);
            Assert.False(flags.PauseMenuOpen); // шаг Prepare — не слой меню
            Assert.False(flags.StopPoseRollback); // без суффикса .Stop
        }

        /// <summary>Факт 7: данные попытки хранят записанное.</summary>
        [Fact]
        public void Data_RoundTrips()
        {
            var stamp = new DateTime(2026, 12, 22, 10, 0, 0, DateTimeKind.Utc);
            var s = new PlayState(new StubAttemptFlow())
            {
                CountdownRemaining = 4,
                FinalDurationSec = 125.5,
                LastUserSeen = stamp,
                LivePose01 = 0.75,
                LivePoseValid = true,
            };
            Assert.Equal(4, s.CountdownRemaining);
            Assert.Equal(125.5, s.FinalDurationSec);
            Assert.Equal(stamp, s.LastUserSeen);
            Assert.Equal(0.75, s.LivePose01);
            Assert.True(s.LivePoseValid);
            s.CountdownRemaining = 0;
            s.LivePoseValid = false;
            Assert.Equal(0, s.CountdownRemaining);
            Assert.False(s.LivePoseValid);
        }

        /// <summary>Факт 8: дефолты как у прежних полей фичи: false, 0, null.</summary>
        [Fact]
        public void Defaults_AreFalseZeroNull()
        {
            var s = new PlayState(new StubAttemptFlow());
            Assert.False(s.Paused);
            Assert.False(s.PreviewMode);
            Assert.False(s.ResumeCountdown);
            Assert.False(s.StopPoseRollback);
            Assert.False(s.StartGate);
            Assert.False(s.FinalShown);
            Assert.False(s.PauseMenuOpen);
            Assert.Equal(0, s.CountdownRemaining);
            Assert.Equal(0.0, s.FinalDurationSec);
            Assert.Null(s.LastUserSeen);
            Assert.Equal(0.0, s.LivePose01);
            Assert.False(s.LivePoseValid);
        }
    }
}
