// T111f3a2: часть таблицы PlayerFlow — строки шагов паузы с закрытыми меню и экранами
// (specs/player/trial-play-states.md, «Таблица переходов ступени Play»): Paused и
// PauseMenu — по одному описанию на оба варианта суффикса .Stop. Продолжение с паузы
// (Cancel покачиванием, кнопка и клавиша «плей/пауза», Resume) с задачи B1 — клетка-выбор
// ResumeCell: откат с отсчётом «Приготовиться», часы хвоста музыки, рестарт с нуля на конце
// носителя или продолжение с места — выбор делают условия строки, у каждого варианта одна
// цель. С этапа B, задачи B2 рестарт и старт на паузе — клетки-выбор (RestartCell, StartCell).
// С задачи B5 экраны паузы описаны одной целью на строку, выбор ракурса делают условия.

namespace DanceLab.Core.Flow
{
    using System.Collections.Generic;

    /// <summary>Часть таблицы: Paused (9 клеток), PauseMenu (9) — по списку контракта;
    /// продолжение с паузы с B1 (ResumeCell) и рестарт и старт с B2 — клетки-выбор:
    /// варианты с условиями, у каждого варианта одна цель.</summary>
    public static partial class PlayerFlow
    {
        /// <summary>Строки шагов паузы без меню и экранов — по списку контракта.</summary>
        private static void PlayPauseRows(Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> table)
        {
            AddPauseRow(table, PlaySteps.Paused,
                ResumeCell(CommandKind.Cancel, null),
                ResumeCell(CommandKind.Press, Targets.PlayPause),
                ResumeCell(CommandKind.Resume, null),
                RestartCell(),
                StartCell(CommandKind.Start),
                Choice(CommandKind.Press, Targets.PauseCameraScreen,
                    When(PlayGuards.GameUi, "PauseCameraOpen", PlaySteps.PauseCamera + "*")),
                Cell(CommandKind.Press, Targets.CameraPrefix, "SwitchAngle", PlaySteps.Paused + "*"),
                Cell(CommandKind.Press, Targets.PauseViewsCountPrefix, "PauseViewsCount", PlaySteps.Paused + "*"),
                Cell(CommandKind.ToTracks, null, "LeaveAttempt", "PreGame.Menu"));
            AddPauseRow(table, PlaySteps.PauseMenu,
                ResumeCell(CommandKind.Cancel, null),
                ResumeCell(CommandKind.Press, Targets.PlayPause),
                ResumeCell(CommandKind.Resume, null),
                RestartCell(),
                StartCell(CommandKind.Start),
                Choice(CommandKind.Press, Targets.PauseCameraScreen,
                    When(PlayGuards.GameUi, "PauseCameraOpen", PlaySteps.PauseCamera + "*")),
                Cell(CommandKind.Press, Targets.PauseViewsCountPrefix, "PauseViewsCount", PlaySteps.PauseMenu + "*"),
                Cell(CommandKind.Press, Targets.CameraPrefix, "SwitchAngle", PlaySteps.PauseMenu + "*"),
                Cell(CommandKind.ToTracks, null, "LeaveAttempt", "PreGame.Menu"));
        }
    }
}
