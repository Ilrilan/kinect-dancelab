// T111f3a2: часть таблицы PlayerFlow — строки шагов начала и конца попытки
// (specs/player/trial-play-states.md, «Таблица переходов ступени Play»): WaitStartPose,
// Countdown, Prepare, Playing, Final, Preview — в порядке списка контракта. Шаг Playing
// ведёт в этой части вместе с началом попытки: группировка брифа T111f3a2 его не называет.

namespace DanceLab.Core.Flow
{
    using System.Collections.Generic;

    /// <summary>Часть таблицы: WaitStartPose (6 клеток), Countdown (5), Prepare (5),
    /// Playing (7), Final (6), Preview (6) — по списку контракта; семейство рестарта
    /// и старта с этапа B, задачи B2 описано клетками-выбором: варианты с условиями
    /// (RestartCell, StartCell, тик отсчёта Countdown), у каждого варианта одна цель.</summary>
    public static partial class PlayerFlow
    {
        /// <summary>Строки шагов начала и конца попытки — по списку контракта.</summary>
        private static void PlayStartRows(Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> table)
        {
            AddRow(table, PlaySteps.WaitStartPose,
                RestartCell(),
                StartCell(CommandKind.Start),
                Cell(CommandKind.ToTracks, null, "LeaveAttempt", "PreGame.Menu"),
                Cell(CommandKind.StartPoseHeld, null, "CountdownRestart", PlaySteps.Countdown),
                Cell(CommandKind.Press, Targets.CameraPrefix, "SwitchAngle", SameStep), // голосовой «ракурс N» в ожидании позы (редакция 4)
                Cell(CommandKind.Press, Targets.PauseViewsCountPrefix, "PauseViewsCount", SameStep)); // «два/один ракурс» в ожидании позы (редакция 4)
            AddRow(table, PlaySteps.Countdown,
                RestartCell(),
                StartCell(CommandKind.Start),
                Cell(CommandKind.ToTracks, null, "LeaveAttempt", "PreGame.Menu"),
                Choice(CommandKind.CountdownTick, null,
                    When(PlayGuards.CountdownNotLastTick, "CountdownTickStep", PlaySteps.Countdown),
                    Plain("CountdownEnd", PlaySteps.Playing)),
                Cell(CommandKind.PlaybackEnded, null, "AttemptFinish", PlaySteps.Final));
            AddRow(table, PlaySteps.Prepare,
                RestartCell(),
                StartCell(CommandKind.Start),
                Cell(CommandKind.ToTracks, null, "LeaveAttempt", "PreGame.Menu"),
                Cell(CommandKind.CountdownTick, null, "CountdownTick", SameStep, PlaySteps.Playing, PlaySteps.Paused),
                Cell(CommandKind.PlaybackEnded, null, "AttemptFinish", PlaySteps.Final));
            AddRow(table, PlaySteps.Playing,
                Cell(CommandKind.Press, Targets.PlayPause, "AttemptPlayPause", PlaySteps.PauseMenu, PlaySteps.Playing),
                RestartCell(),
                StartCell(CommandKind.Start),
                Cell(CommandKind.Press, Targets.PauseCameraScreen, "PauseCameraOpen", PlaySteps.PauseCamera, PlaySteps.Playing),
                Cell(CommandKind.ToTracks, null, "LeaveAttempt", "PreGame.Menu"),
                Cell(CommandKind.StopPoseFired, null, "StopPosePause", PlaySteps.PauseMenu + PlaySteps.StopSuffix, PlaySteps.Playing),
                Cell(CommandKind.PlaybackEnded, null, "AttemptFinish", PlaySteps.Final));
            AddRow(table, PlaySteps.Final,
                StartCell(CommandKind.Retry),
                StartCell(CommandKind.Start),
                Cell(CommandKind.ToTracks, null, "LeaveFinal", "PreGame.Menu"),
                RestartCell(),
                Cell(CommandKind.Press, Targets.PlayPause, "AttemptPlayPause", PlaySteps.Playing, PlaySteps.Final),
                Cell(CommandKind.PlaybackEnded, null, "AttemptFinish", SameStep));
            AddRow(table, PlaySteps.Preview,
                Cell(CommandKind.PlaybackEnded, null, "AttemptFinish", "PreGame.PreviewDone"),
                Cell(CommandKind.StopPoseFired, null, "StopPosePause", "PreGame.PreviewDone"),
                Cell(CommandKind.Press, Targets.StopPreview, "PreviewEnd", "PreGame.PreviewDone"),
                Cell(CommandKind.ToTracks, null, "LeaveAttempt", "PreGame.Menu"),
                Cell(CommandKind.Start, null, "AttemptStart", SameStep),
                Cell(CommandKind.CountdownTick, null, "CountdownTick", SameStep)); // отсчёт поверх показа тикает без смены шага (редакция 4)
        }
    }
}
