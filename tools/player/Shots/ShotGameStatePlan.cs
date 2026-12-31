// Shots/ShotGameStatePlan.cs — план состояния снимка в чистом типе (T112z-e2-d):
// данные состояния (шаг носителя, меню паузы, носитель идёт или стоит, тики отсчёта,
// цифра, выдержка позы) вынесены из StopPoseForShot, CountdownForShot и GameDuoLostForShot
// (Shots/GameScreenShots.cs у границы 200 строк кода): построение плана — чистая функция
// без окна, применение — ApplyPlan в GameScreenShots (Shots/GameScreenShotsCarrier.cs).
// Планы проверяют тесты tests/DanceLab.View.Tests/ShotLadderStateTests.cs: буквально и
// через предикаты продукта PlaySteps — неверный шаг в плане роняет тест. Тип — sealed
// класс с get-свойствами (не record: net48 без IsExternalInit, записей в кодовой базе нет).
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Как план состояния ведёт выдержку позы остановки (S101, S107, T112z-e2-d).</summary>
    internal enum ShotStopPoseHold
    {
        /// <summary>Трекеры сброшены: удержание начинается заново, индикатор ведёт продукт по тикам (S101) — stop-pose.</summary>
        Restart,
        /// <summary>Тик стоп-позы заморожен до снимка (T112z-e2-e): трекеры сброшены, индикатор скрыт
        /// входом SetStopPoseHold(false, 0), и подъём запрещён — остаток отсчёта больше нуля при
        /// остановленных тиках отсчёта делает running = false (AttemptStopPoseOps.cs:101), тик выходит
        /// рано (:104-107) и SetStopPoseHold не зовёт. Цифру это не возвращает: на идущем треке цифру
        /// прячет сам HUD (AttemptHudOps.cs:111-116, T112z-e5) — game-duo-lost.</summary>
        Frozen,
        /// <summary>Выдержка стоит: вне идущего трека тики позы не активны, трекеры сбросил StartAttempt (S101) — countdown.</summary>
        Idle,
    }

    /// <summary>План состояния снимка (T112z-e2-d): данные состояния игрового экрана к снимку
    /// одним значением, только для чтения. Строит Plan — чистая функция по имени --game-state;
    /// зовёт её GameScreenShots (Shots/GameScreenShots.cs), применяет его же ApplyPlan
    /// (Shots/GameScreenShotsCarrier.cs).</summary>
    internal sealed class ShotGameStatePlan
    {
        internal ShotGameStatePlan(string gameState, string playStep, bool carrierRunning, bool pauseMenuOpen, bool countdownTicks, int? countdownDigit, ShotStopPoseHold stopPoseHold)
        {
            GameState = gameState;
            PlayStep = playStep;
            CarrierRunning = carrierRunning;
            PauseMenuOpen = pauseMenuOpen;
            CountdownTicks = countdownTicks;
            CountdownDigit = countdownDigit;
            StopPoseHold = stopPoseHold;
        }

        /// <summary>Имя --game-state (Shots/ShotStates.cs).</summary>
        internal string GameState { get; }

        /// <summary>Шаг носителя: его пишет StagePlay, признаки хода выводятся из шага (C1c-1).</summary>
        internal string PlayStep { get; }

        /// <summary>Носитель идёт (false — стоит): согласовано с PlaySteps.CarrierHalted(PlayStep) (C1c-2);
        /// по нему ждёт носитель WaitCarrierRunningForShot (T112z-e2-e, замечание «а» первого контура).</summary>
        internal bool CarrierRunning { get; }

        /// <summary>Меню паузы открыто (S103): согласовано с шагом-слоем меню (C1c-1).</summary>
        internal bool PauseMenuOpen { get; }

        /// <summary>Тики отсчёта идут (false — таймер отсчёта остановлен).</summary>
        internal bool CountdownTicks { get; }

        /// <summary>Цифра отсчёта; null — цифры нет: остаток отсчёта нулевой и цифра убрана входом ShowCountdown(null).</summary>
        internal int? CountdownDigit { get; }

        /// <summary>Выдержка позы остановки (S101, S107).</summary>
        internal ShotStopPoseHold StopPoseHold { get; }

        /// <summary>План по имени --game-state (T112z-e2-d); null — состоянию план не задан.
        /// stop-pose (S107): носитель идёт, меню закрыто, цифры нет, выдержка заново —
        /// одинаково во всех восьми сочетаниях. countdown (S57): носитель стоит, цифра 3, тики
        /// остановлены — остаток задан явно и не зависит от скорости машины. game-duo-lost
        /// (duel S8): носитель идёт, цифр и выдержек нет, тик позы заморожен (Frozen).
        /// Причина прежнего расхождения p2-v1-video (T112z-e2-e): тела игроков без сенсора —
        /// демонстрационные, кадр левого тела это эталон Track.Sample(t) на текущем моменте
        /// носителя (Features/DuoAttemptRunner.cs:227); каждый тик идущего носителя кормит им
        /// трекер позы (AttemptStopPoseOps.cs:91-94, StopPoseWatcher.cs:142), и если кадр эталона
        /// в 600 мс до снимка (GameScreenShots.cs:49) удовлетворяет условию позы, Holding встаёт
        /// с первого же кадра при HeldSec = 0 (Canonical/StopPoseTracker.cs:90-95) — индикатор
        /// с числом ceil(HoldSec − 0) = 3 (StopPoseHoldView.cs:81-89, HoldSec 2.5 с,
        /// Settings/TuningSettings.cs:18). У остальных сочетаний кадр эталона в окне снимка
        /// другой — у novideo другая запись (.pm/matrix_shots.sh:19-20), у v2 носитель стартует
        /// позже из-за загрузки второй камеры (--camera2, .pm/matrix_shots.sh:81); числовая
        /// сверка по записям не велась (data не читается), решает пересъёмка. Заморозка тика
        /// остатком отсчёта делает скрытие защёлкнутым: SetStopPoseHold из тика не вернётся.
        /// Подсказки зон «игрока не видно» ведёт рендерер зон (Features/DuoZoneRenderer.cs:157)
        /// — вне плана.</summary>
        internal static ShotGameStatePlan? Plan(string gameState) => gameState switch
        {
            "stop-pose" => new ShotGameStatePlan(gameState, PlaySteps.Playing, carrierRunning: true, pauseMenuOpen: false, countdownTicks: false, countdownDigit: null, stopPoseHold: ShotStopPoseHold.Restart),
            "countdown" => new ShotGameStatePlan(gameState, PlaySteps.Countdown, carrierRunning: false, pauseMenuOpen: false, countdownTicks: false, countdownDigit: 3, stopPoseHold: ShotStopPoseHold.Idle),
            "game-duo-lost" => new ShotGameStatePlan(gameState, PlaySteps.Playing, carrierRunning: true, pauseMenuOpen: false, countdownTicks: false, countdownDigit: null, stopPoseHold: ShotStopPoseHold.Frozen),
            _ => null,
        };
    }
}
