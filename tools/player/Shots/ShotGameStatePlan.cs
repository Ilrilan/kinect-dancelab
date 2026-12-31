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
        /// <summary>Трекеры сброшены и индикатор скрыт явно: тик выдержки не поставит его к снимку (S107) — game-duo-lost.</summary>
        Hidden,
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

        /// <summary>Носитель идёт (false — стоит): согласовано с PlaySteps.CarrierHalted(PlayStep) (C1c-2); подводит WaitCarrierRunningForShot.</summary>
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
        /// одинаково во всех восьми сочетаниях (факт пересъёмки 243: индикатор позы с числом 2
        /// на идущем носителе, меню закрыто). countdown (S57): носитель стоит, цифра 3, тики
        /// остановлены — остаток задан явно и не зависит от скорости машины. game-duo-lost
        /// (duel S8): носитель идёт, цифр и выдержки нет; подсказки зон «игрока не видно»
        /// ведёт рендерер зон (Features/DuoZoneRenderer.cs:157) — вне плана.</summary>
        internal static ShotGameStatePlan? Plan(string gameState) => gameState switch
        {
            "stop-pose" => new ShotGameStatePlan(gameState, PlaySteps.Playing, carrierRunning: true, pauseMenuOpen: false, countdownTicks: false, countdownDigit: null, stopPoseHold: ShotStopPoseHold.Restart),
            "countdown" => new ShotGameStatePlan(gameState, PlaySteps.Countdown, carrierRunning: false, pauseMenuOpen: false, countdownTicks: false, countdownDigit: 3, stopPoseHold: ShotStopPoseHold.Idle),
            "game-duo-lost" => new ShotGameStatePlan(gameState, PlaySteps.Playing, carrierRunning: true, pauseMenuOpen: false, countdownTicks: false, countdownDigit: null, stopPoseHold: ShotStopPoseHold.Hidden),
            _ => null,
        };
    }
}
