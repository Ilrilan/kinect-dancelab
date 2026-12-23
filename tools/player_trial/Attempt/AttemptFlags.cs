// C1c-1 (изменение автомата, specs/player/trial-architecture-change.md, задача C1c): признаки
// хода попытки читаются из шага автомата и никем не пишутся отдельно (S4). Шесть признаков
// выводятся из имени шага чистыми предикатами ядра (PlaySteps, C1a); вне ступени Play шаг пуст,
// и все шесть ложны. Седьмой признак, пауза, до задачи C1c-2 остаётся записанными данными
// (PlayState.Paused) и в этот класс пока не входит. Урок заметки flow-step-before-action:
// действие строки читает уже новый шаг, поэтому тела действий не решают по признакам, что делать.

namespace PlayerTrial
{
    using System;
    using DanceLab.Core.Flow;

    /// <summary>Шесть признаков хода попытки по шагу автомата (C1c-1): только чтение.</summary>
    internal sealed class AttemptFlags
    {
        private readonly IAttemptFlow flow;

        public AttemptFlags(IAttemptFlow flow)
        {
            this.flow = flow ?? throw new ArgumentNullException(nameof(flow));
        }

        /// <summary>Показ записи (S106): шаг Preview.</summary>
        public bool PreviewMode => PlaySteps.IsPreview(flow.Step);

        /// <summary>Итоги показаны (T20, S28): шаг Final.</summary>
        public bool FinalShown => PlaySteps.IsFinal(flow.Step);

        /// <summary>Ожидание начальной позы (S104): шаг WaitStartPose.</summary>
        public bool StartGate => PlaySteps.IsWaitingStartPose(flow.Step);

        /// <summary>Отсчёт после паузы с откатом, «Приготовиться» (S102): шаг Prepare.</summary>
        public bool ResumeCountdown => PlaySteps.IsPrepare(flow.Step);

        /// <summary>Отметка отката к начальной позе (S102): суффикс .Stop у шага паузы.</summary>
        public bool StopPoseRollback => PlaySteps.HasStopSuffix(flow.Step);

        /// <summary>Меню паузы открыто (S103): слой меню, то есть PauseMenu, PauseCamera или
        /// PauseViews, с суффиксом .Stop и без.</summary>
        public bool PauseMenuOpen => PlaySteps.IsMenuLayer(flow.Step);
    }
}
