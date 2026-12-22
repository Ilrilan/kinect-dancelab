// T111f3a2: часть таблицы PlayerFlow — строки экранов ракурсов паузы
// (specs/player/trial-play-states.md, «Таблица переходов ступени Play»): PauseCamera и
// PauseViews — по одному описанию на оба варианта суффикса .Stop; строка листания — одно
// описание на два вида команды (PageNext, PagePrev). Исход «Playing|Prepare» — как у
// строк паузы: продолжение с места или отсчёт «Приготовиться» после отката; «=same|» —
// тот же шаг без суффикса (носитель не открыт), с суффиксом исхода нет.

namespace DanceLab.Core.Flow
{
    using System.Collections.Generic;

    /// <summary>Часть таблицы: PauseCamera (15 клеток, две из них — листание), PauseViews (10).</summary>
    public static partial class PlayerFlow
    {
        /// <summary>Строки экрана положений и экрана «Ракурсы эталона» — по списку контракта.</summary>
        private static void PlayScreensRows(Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> table)
        {
            AddPauseRow(table, PlaySteps.PauseCamera,
                Cell(CommandKind.Cancel, null, "PauseCameraClose", PlaySteps.PauseMenu + "*"),
                Cell(CommandKind.Press, Targets.PlayPause, "AttemptPlayPause", PlaySteps.Playing + "|" + PlaySteps.Prepare, SameStep + "|"),
                Cell(CommandKind.Resume, null, "PauseResume", PlaySteps.Playing + "|" + PlaySteps.Prepare, SameStep + "|"),
                Cell(CommandKind.Restart, null, "AttemptRestart", PlaySteps.Playing, PlaySteps.WaitStartPose),
                Cell(CommandKind.Start, null, "AttemptStart", PlaySteps.Countdown, PlaySteps.WaitStartPose),
                Cell(CommandKind.Press, Targets.PauseViewsScreen, "PauseViewsOpen", PlaySteps.PauseViews + "*"),
                Cell(CommandKind.Press, Targets.PauseMainRow, "PauseMainRow", SameStep),
                Cell(CommandKind.Press, Targets.PauseCameraPrefix, "SwitchAngle", PlaySteps.PauseMenu + "*"),
                Cell(CommandKind.Press, Targets.PauseSecondPrefix, "PauseSecondView", SameStep),
                Cell(CommandKind.Press, Targets.PauseViewsCountPrefix, "PauseViewsCount", SameStep),
                Cell(CommandKind.Press, Targets.PauseScreensClose, "PauseCameraClose", PlaySteps.PauseMenu + "*"),
                Cell(CommandKind.Press, Targets.CameraPrefix, "SwitchAngle", PlaySteps.PauseMenu + "*", SameStep),
                Cell(CommandKind.PageNext, null, "PauseCameraPage", SameStep),
                Cell(CommandKind.PagePrev, null, "PauseCameraPage", SameStep),
                Cell(CommandKind.ToTracks, null, "LeaveAttempt", "PreGame.Menu"));
            AddPauseRow(table, PlaySteps.PauseViews,
                Cell(CommandKind.Cancel, null, "PauseViewsClose", PlaySteps.PauseCamera + "*"),
                Cell(CommandKind.Press, Targets.PlayPause, "AttemptPlayPause", PlaySteps.Playing + "|" + PlaySteps.Prepare, SameStep + "|"),
                Cell(CommandKind.Resume, null, "PauseResume", PlaySteps.Playing + "|" + PlaySteps.Prepare, SameStep + "|"),
                Cell(CommandKind.Restart, null, "AttemptRestart", PlaySteps.Playing, PlaySteps.WaitStartPose),
                Cell(CommandKind.Start, null, "AttemptStart", PlaySteps.Countdown, PlaySteps.WaitStartPose),
                Cell(CommandKind.Press, Targets.PauseViewsCountPrefix, "PauseViewsCount", SameStep),
                Cell(CommandKind.Press, Targets.PauseSecondRow, "PauseSecondRowOpen", PlaySteps.PauseCamera + "*"),
                Cell(CommandKind.Press, Targets.PauseViewsClose, "PauseViewsClose", PlaySteps.PauseCamera + "*"),
                Cell(CommandKind.Press, Targets.CameraPrefix, "SwitchAngle", PlaySteps.PauseMenu + "*", SameStep),
                Cell(CommandKind.ToTracks, null, "LeaveAttempt", "PreGame.Menu"));
        }
    }
}
