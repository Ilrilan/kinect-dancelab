// Определения состояний лестницы снимков после T112z-e5 (T112z-e2-c): шаг-предикат
// «носитель стоит» и «слой меню» для stop-pose и countdown, число секунд выдержки,
// валидность duo-состояний ветки StartupRecordShots. С T112z-e2-d — планы состояний
// ShotGameStatePlan (Shots/ShotGameStatePlan.cs): план каждого состояния проверен
// буквально и через предикаты продукта PlaySteps — неверный шаг в плане роняет тест.
// Чистая логика, без окна.
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class ShotLadderStateTests
    {
        // stop-pose (S107): лестница ставит шаг Playing — выдержка на идущем танце.
        // Определения: Playing — единственный не «стоящий» шаг танца (C1c-2) и не слой меню
        // (C1c-1), значит индикатор позы не подавлен ни признаком паузы, ни открытым меню
        // (правило GameChrome.SetStopPoseHold, T112z-e5).
        [Fact]
        public void StopPose_PlayingStep_IsRunningDanceWithClosedMenu()
        {
            Assert.False(PlaySteps.CarrierHalted(PlaySteps.Playing)); // носитель идёт
            Assert.False(PlaySteps.IsMenuLayer(PlaySteps.Playing)); // меню паузы закрыто
        }

        // Состояние до правки (пауза по позе доиграла до снимка): шаг PauseMenu — слой меню,
        // носитель стоит. На нём индикатор не показывается (S107, T112z-e5) — лестница не
        // должна оставлять снимок на этом шаге.
        [Fact]
        public void StopPose_PauseMenuStep_IsMenuLayerWithHaltedCarrier()
        {
            Assert.True(PlaySteps.CarrierHalted(PlaySteps.PauseMenu)); // носитель стоит
            Assert.True(PlaySteps.IsMenuLayer(PlaySteps.PauseMenu)); // меню открыто
        }

        // countdown (S57, T112z-e5): цифра рисуется, пока носитель стоит; шаг отсчёта —
        // «стоящий» шаг, поэтому правило AttemptHudOps (прячет цифру на идущем носителе)
        // её не снимает. Шаг Playing — единственный идущий: на нём цифры быть не должно.
        [Fact]
        public void Countdown_CountdownStepHaltsCarrier_PlayingDoesNot()
        {
            Assert.True(PlaySteps.CarrierHalted(PlaySteps.Countdown)); // цифра на стоящем носителе
            Assert.False(PlaySteps.CarrierHalted(PlaySteps.Playing));
        }

        // Число на индикаторе выдержки (S107): остаток до паузы — округлённый вверх
        // holdSec − heldSec, минимум 1; неположительный holdSec даёт 1.
        [Fact]
        public void StopPoseHold_SecondsLeft_IsCeilOfRemainder_MinOne()
        {
            Assert.Equal(3, GameChrome.StopPoseSecondsLeft(1.2, 4)); // середина выдержки
            Assert.Equal(2, GameChrome.StopPoseSecondsLeft(2.0, 4)); // ровно на границе секунды
            Assert.Equal(1, GameChrome.StopPoseSecondsLeft(3.9, 4)); // последняя секунда
            Assert.Equal(1, GameChrome.StopPoseSecondsLeft(0.5, 0)); // неположительный holdSec
        }

        // Ветка duo лестницы (StartupRecordShots) обслуживает пять состояний одним путём:
        // все значения --game-state валидны, набор сочетаний вдвоём входит целиком
        // (T112z-e2-c, пункт 3: путь лестницы для game-duo-lost одинаков у всех четырёх).
        [Theory]
        [InlineData("game-duo")]
        [InlineData("game-duo-lost")]
        [InlineData("two-views-duo")]
        [InlineData("pause-duo")]
        [InlineData("final-duo")]
        public void DuoShotStates_AreAcceptedByValidation(string gameState)
        {
            var options = new Options();
            ShotStates.Apply(options, gameState);
            Assert.Null(options.ParseError);
            Assert.Equal(gameState, options.GameState);
        }

        // game-duo-lost (duel S8, T107f; T112z-e2-c): носитель при потере игрока продукт
        // не останавливает (Features/DuoAttemptRunner.cs:214 — только LostSinceSec) — носитель
        // идёт, шаг Playing: правило «цифра на идущем треке не рисуется» (AttemptHudOps,
        // T112z-e5) прячет цифру во всех сочетаниях, отсчёта нет (шаг не «Приготовиться»,
        // тики остановлены в лестнице), слой меню закрыт. Состояние одно для всех четырёх
        // сочетаний вдвоём — p2-v1-video, p2-v2-video, p2-v1-novideo, p2-v2-novideo.
        [Fact]
        public void GameDuoLost_PlayingStep_RunningCarrierNoCountdownNoMenu()
        {
            Assert.False(PlaySteps.CarrierHalted(PlaySteps.Playing)); // носитель идёт
            Assert.False(PlaySteps.IsMenuLayer(PlaySteps.Playing)); // слой меню закрыт
            Assert.False(PlaySteps.IsPrepare(PlaySteps.Playing)); // отсчёта «Приготовиться» нет
        }

        // План состояния stop-pose (T112z-e2-d): буквально — шаг Playing, носитель идёт,
        // меню закрыто, тиков и цифры нет, выдержка заново; через предикаты продукта —
        // Playing не «стоящий» шаг и не слой меню (C1c-2, C1c-1).
        [Fact]
        public void Plan_StopPose_IsPlayingStepRunningCarrierNoDigit()
        {
            var plan = ShotGameStatePlan.Plan("stop-pose");
            Assert.NotNull(plan);
            Assert.Equal("stop-pose", plan!.GameState);
            Assert.Equal(PlaySteps.Playing, plan.PlayStep); // буквально: шаг идущего танца
            Assert.False(PlaySteps.CarrierHalted(plan.PlayStep)); // предикат: носитель идёт
            Assert.False(PlaySteps.IsMenuLayer(plan.PlayStep)); // предикат: меню паузы закрыто
            Assert.True(plan.CarrierRunning);
            Assert.False(plan.PauseMenuOpen);
            Assert.False(plan.CountdownTicks); // тики отсчёта остановлены
            Assert.Null(plan.CountdownDigit); // цифра задаётся явно ShowCountdown(null)
            Assert.Equal(ShotStopPoseHold.Restart, plan.StopPoseHold); // выдержка заново (S101)
        }

        // План состояния countdown (T112z-e2-d): буквально — шаг Countdown, носитель стоит,
        // цифра 3, тики остановлены; через предикат — Countdown «стоящий» шаг (цифра на
        // стоящем носителе, T112z-e5).
        [Fact]
        public void Plan_Countdown_IsCountdownStepHaltedCarrierWithDigitThree()
        {
            var plan = ShotGameStatePlan.Plan("countdown");
            Assert.NotNull(plan);
            Assert.Equal("countdown", plan!.GameState);
            Assert.Equal(PlaySteps.Countdown, plan.PlayStep); // буквально: шаг отсчёта
            Assert.True(PlaySteps.CarrierHalted(plan.PlayStep)); // предикат: носитель стоит
            Assert.False(plan.CarrierRunning);
            Assert.False(plan.PauseMenuOpen);
            Assert.False(plan.CountdownTicks); // тики остановлены: остаток не зависит от машины
            Assert.Equal(3, plan.CountdownDigit); // цифра задана явно
            Assert.Equal(ShotStopPoseHold.Idle, plan.StopPoseHold); // выдержка стоит (S101)
        }

        // План состояния game-duo-lost (T112z-e2-d; T112z-e2-e — тик заморожен): буквально —
        // шаг Playing, носитель идёт, меню закрыто, тиков и цифры нет, тик позы заморожен;
        // через предикаты — Playing не «стоящий» шаг, не слой меню, не «Приготовиться».
        // Заморозка (Frozen) опирается на стоящие тики отсчёта: остаток 1 при остановленном
        // таймере не тикает вниз и делает running = false (AttemptStopPoseOps.cs:101) —
        // обе части плана проверены рядом.
        [Fact]
        public void Plan_GameDuoLost_IsPlayingStepRunningCarrierNoDigitHoldFrozen()
        {
            var plan = ShotGameStatePlan.Plan("game-duo-lost");
            Assert.NotNull(plan);
            Assert.Equal("game-duo-lost", plan!.GameState);
            Assert.Equal(PlaySteps.Playing, plan.PlayStep); // буквально: шаг идущего танца
            Assert.False(PlaySteps.CarrierHalted(plan.PlayStep)); // предикат: носитель идёт
            Assert.False(PlaySteps.IsMenuLayer(plan.PlayStep)); // предикат: слой меню закрыт
            Assert.False(PlaySteps.IsPrepare(plan.PlayStep)); // предикат: «Приготовиться» нет
            Assert.True(plan.CarrierRunning);
            Assert.False(plan.PauseMenuOpen);
            Assert.False(plan.CountdownTicks); // тики отсчёта стоят: остаток заморозки не тикает вниз
            Assert.Null(plan.CountdownDigit);
            Assert.Equal(ShotStopPoseHold.Frozen, plan.StopPoseHold); // тик позы заморожен остатком отсчёта
        }

        // Согласованность планов с шагом (T112z-e2-d): «идёт или стоит» и слой меню в плане
        // совпадают с предикатами продукта по шагу плана — план и предикат не расходятся.
        [Theory]
        [InlineData("stop-pose")]
        [InlineData("countdown")]
        [InlineData("game-duo-lost")]
        public void Plan_AgreesWithPlayStepPredicates(string gameState)
        {
            var plan = ShotGameStatePlan.Plan(gameState);
            Assert.NotNull(plan);
            Assert.Equal(!PlaySteps.CarrierHalted(plan!.PlayStep), plan.CarrierRunning); // C1c-2
            Assert.Equal(PlaySteps.IsMenuLayer(plan.PlayStep), plan.PauseMenuOpen); // C1c-1
        }
    }
}
