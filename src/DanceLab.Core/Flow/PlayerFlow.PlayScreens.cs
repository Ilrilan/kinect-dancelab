// T111f3a2: часть таблицы PlayerFlow — строки экранов ракурсов паузы
// (specs/player/trial-play-states.md, «Таблица переходов ступени Play»): PauseCamera и
// PauseViews — по одному описанию на оба варианта суффикса .Stop; строка листания — одно
// описание на два вида команды (PageNext, PagePrev). Продолжение с паузы (кнопка и клавиша
// «плей/пауза», Resume) с задачи B1 — клетка-выбор ResumeCell, как у строк паузы: выбор
// исхода делают условия строки. С этапа B, задачи B2 рестарт и старт на экранах паузы —
// клетки-выбор (RestartCell, StartCell). С задачи B5 экраны паузы описаны одной целью
// на строку, выбор ракурса делают условия.
// С задачи B7c событие PauseScreensClosed (окно закрыло экраны паузы само: отказ носителя,
// смена оформления) ведёт с шагов экранов действием PauseCameraClose в меню паузы.

namespace DanceLab.Core.Flow
{
    using System.Collections.Generic;

    /// <summary>Часть таблицы: PauseCamera (16 клеток, две из них — листание), PauseViews (11)
    /// — по списку контракта; продолжение с паузы с B1 (ResumeCell) и рестарт и старт с B2 —
    /// клетки-выбор: варианты с условиями, у каждого варианта одна цель.</summary>
    public static partial class PlayerFlow
    {
        /// <summary>Строки экрана положений и экрана «Ракурсы эталона» — по списку контракта.</summary>
        private static void PlayScreensRows(Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> table)
        {
            AddPauseRow(table, PlaySteps.PauseCamera,
                Cell(CommandKind.Cancel, null, "PauseCameraClose", PlaySteps.PauseMenu + "*"),
                Cell(CommandKind.PauseScreensClosed, null, "PauseCameraClose", PlaySteps.PauseMenu + "*"),
                ResumeCell(CommandKind.Press, Targets.PlayPause),
                ResumeCell(CommandKind.Resume, null),
                RestartCell(),
                StartCell(CommandKind.Start),
                Cell(CommandKind.Press, Targets.PauseViewsScreen, "PauseViewsOpen", PlaySteps.PauseViews + "*"),
                Cell(CommandKind.Press, Targets.PauseMainRow, "PauseMainRow", PlaySteps.PauseCamera + "*"),
                PauseAngleCell(CommandKind.Press, Targets.PauseCameraPrefix, PlaySteps.PauseCamera),
                Cell(CommandKind.Press, Targets.PauseSecondPrefix, "PauseSecondView", PlaySteps.PauseCamera + "*"),
                Cell(CommandKind.Press, Targets.PauseViewsCountPrefix, "PauseViewsCount", PlaySteps.PauseCamera + "*"),
                Cell(CommandKind.Press, Targets.PauseScreensClose, "PauseCameraClose", PlaySteps.PauseMenu + "*"),
                PauseAngleCell(CommandKind.Press, Targets.CameraPrefix, PlaySteps.PauseCamera),
                Cell(CommandKind.PageNext, null, "PauseCameraPage", PlaySteps.PauseCamera + "*"),
                Cell(CommandKind.PagePrev, null, "PauseCameraPage", PlaySteps.PauseCamera + "*"),
                Cell(CommandKind.ToTracks, null, "LeaveAttempt", "PreGame.Menu"));
            AddPauseRow(table, PlaySteps.PauseViews,
                Cell(CommandKind.Cancel, null, "PauseViewsClose", PlaySteps.PauseCamera + "*"),
                Cell(CommandKind.PauseScreensClosed, null, "PauseCameraClose", PlaySteps.PauseMenu + "*"),
                ResumeCell(CommandKind.Press, Targets.PlayPause),
                ResumeCell(CommandKind.Resume, null),
                RestartCell(),
                StartCell(CommandKind.Start),
                Cell(CommandKind.Press, Targets.PauseViewsCountPrefix, "PauseViewsCount", PlaySteps.PauseViews + "*"),
                Cell(CommandKind.Press, Targets.PauseSecondRow, "PauseSecondRowOpen", PlaySteps.PauseCamera + "*"),
                Cell(CommandKind.Press, Targets.PauseViewsClose, "PauseViewsClose", PlaySteps.PauseCamera + "*"),
                PauseAngleCell(CommandKind.Press, Targets.CameraPrefix, PlaySteps.PauseViews),
                Cell(CommandKind.ToTracks, null, "LeaveAttempt", "PreGame.Menu"));
        }
    }
}
