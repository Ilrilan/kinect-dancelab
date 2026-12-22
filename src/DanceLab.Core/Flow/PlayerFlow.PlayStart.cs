// T111f3a2: часть таблицы PlayerFlow — строки шагов начала и конца попытки
// (specs/player/trial-play-states.md, «Таблица переходов ступени Play»): WaitStartPose,
// Countdown, Prepare, Playing, Final, Preview — в порядке списка контракта. Шаг Playing
// ведёт в этой части вместе с началом попытки: группировка брифа T111f3a2 его не называет.
// С задач B1 и B3 (изменение specs/player/trial-architecture-change.md) «плей/пауза» на
// Playing и Final, поза остановки и тик отсчёта «Приготовиться» — клетки-выбор: выбор
// исхода делают условия строки, у каждого варианта одна цель. С задачи B5 экраны паузы
// описаны одной целью на строку, выбор ракурса делают условия. С задачи B4 показ и конец носителя описаны одной целью на строку.

namespace DanceLab.Core.Flow
{
    using System.Collections.Generic;

    /// <summary>Часть таблицы: WaitStartPose (6 клеток), Countdown (5), Prepare (5),
    /// Playing (7), Final (5), Preview (8) — по списку контракта; рестарт и старт с B2
    /// (RestartCell, StartCell, тик Countdown) и плей/пауза, поза остановки, тик Prepare
    /// с B1 и B3 — клетки-выбор: варианты с условиями, у каждого варианта одна цель.</summary>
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
                Cell(CommandKind.Press, Targets.CameraPrefix, "SwitchAngle", PlaySteps.WaitStartPose), // голосовой «ракурс N» в ожидании позы (редакция 4)
                Cell(CommandKind.Press, Targets.PauseViewsCountPrefix, "PauseViewsCount", PlaySteps.WaitStartPose)); // «два/один ракурс» в ожидании позы (редакция 4)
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
                PrepareTickCell(),
                Cell(CommandKind.PlaybackEnded, null, "AttemptFinish", PlaySteps.Final));
            AddRow(table, PlaySteps.Playing,
                PauseCell(),
                RestartCell(),
                StartCell(CommandKind.Start),
                PlayingPauseCameraCell(),
                Cell(CommandKind.ToTracks, null, "LeaveAttempt", "PreGame.Menu"),
                StopPoseCell(),
                Cell(CommandKind.PlaybackEnded, null, "AttemptFinish", PlaySteps.Final));
            AddRow(table, PlaySteps.Final,
                StartCell(CommandKind.Retry),
                StartCell(CommandKind.Start),
                Cell(CommandKind.ToTracks, null, "LeaveFinal", "PreGame.Menu"),
                RestartCell(),
                FinalPlayPauseCell()); // строки PlaybackEnded нет (B4): повторный сигнал конца носителя на итогах ничего не делает (правило идемпотентности)
            AddRow(table, PlaySteps.Preview,
                Cell(CommandKind.PlaybackEnded, null, "PreviewEndByCarrier", "PreGame.PreviewDone"),
                Cell(CommandKind.StopPoseFired, null, "PreviewEndByPose", "PreGame.PreviewDone"),
                Cell(CommandKind.Press, Targets.StopPreview, "PreviewEnd", "PreGame.PreviewDone"),
                Cell(CommandKind.ToTracks, null, "LeaveAttempt", "PreGame.Menu"),
                Choice(CommandKind.Start, null, // «Старт» в показе (B4): с сенсором показ стоит и ждёт начальную позу, без сенсора идёт отсчёт поверх показа (S104, S106)
                    When(PlayGuards.GateWanted, "StartHeld", PlaySteps.Preview),
                    Plain("Start", PlaySteps.Preview)),
                Choice(CommandKind.CountdownTick, null, // отсчёт поверх показа тикает без смены шага (редакция 4)
                    When(PlayGuards.CountdownNotLastTick, "CountdownTickStep", PlaySteps.Preview),
                    Plain("PreviewCountdownEnd", PlaySteps.Preview)));
        }
    }
}
