// T111f3a2: часть таблицы PlayerFlow — строки шагов паузы с закрытыми меню и экранами
// (specs/player/trial-play-states.md, «Таблица переходов ступени Play»): Paused и
// PauseMenu — по одному описанию на оба варианта суффикса .Stop. Исход «Playing|Prepare»:
// без отметки отката — продолжение с места, с отметкой — отсчёт «Приготовиться»; «=same|» —
// тот же шаг без суффикса (носитель не открыт — только проверки), с суффиксом исхода нет.

namespace DanceLab.Core.Flow
{
    using System.Collections.Generic;

    /// <summary>Часть таблицы: Paused (9 клеток), PauseMenu (9).</summary>
    public static partial class PlayerFlow
    {
        /// <summary>Строки шагов паузы без меню и экранов — по списку контракта.</summary>
        private static void PlayPauseRows(Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> table)
        {
            AddPauseRow(table, PlaySteps.Paused,
                Cell(CommandKind.Cancel, null, "PauseResume", PlaySteps.Playing + "|" + PlaySteps.Prepare, SameStep + "|"),
                Cell(CommandKind.Press, Targets.PlayPause, "AttemptPlayPause", PlaySteps.Playing + "|" + PlaySteps.Prepare, SameStep + "|"),
                Cell(CommandKind.Resume, null, "PauseResume", PlaySteps.Playing + "|" + PlaySteps.Prepare, SameStep + "|"),
                Cell(CommandKind.Restart, null, "AttemptRestart", PlaySteps.Playing, PlaySteps.WaitStartPose),
                Cell(CommandKind.Start, null, "AttemptStart", PlaySteps.Countdown, PlaySteps.WaitStartPose),
                Cell(CommandKind.Press, Targets.PauseCameraScreen, "PauseCameraOpen", PlaySteps.PauseCamera + "*"),
                Cell(CommandKind.Press, Targets.CameraPrefix, "SwitchAngle", SameStep),
                Cell(CommandKind.Press, Targets.PauseViewsCountPrefix, "PauseViewsCount", SameStep),
                Cell(CommandKind.ToTracks, null, "LeaveAttempt", "PreGame.Menu"));
            AddPauseRow(table, PlaySteps.PauseMenu,
                Cell(CommandKind.Cancel, null, "PauseResume", PlaySteps.Playing + "|" + PlaySteps.Prepare, SameStep + "|"),
                Cell(CommandKind.Press, Targets.PlayPause, "AttemptPlayPause", PlaySteps.Playing + "|" + PlaySteps.Prepare, SameStep + "|"),
                Cell(CommandKind.Resume, null, "PauseResume", PlaySteps.Playing + "|" + PlaySteps.Prepare, SameStep + "|"),
                Cell(CommandKind.Restart, null, "AttemptRestart", PlaySteps.Playing, PlaySteps.WaitStartPose),
                Cell(CommandKind.Start, null, "AttemptStart", PlaySteps.Countdown, PlaySteps.WaitStartPose),
                Cell(CommandKind.Press, Targets.PauseCameraScreen, "PauseCameraOpen", PlaySteps.PauseCamera + "*"),
                Cell(CommandKind.Press, Targets.PauseViewsCountPrefix, "PauseViewsCount", SameStep),
                Cell(CommandKind.Press, Targets.CameraPrefix, "SwitchAngle", SameStep),
                Cell(CommandKind.ToTracks, null, "LeaveAttempt", "PreGame.Menu"));
        }
    }
}
