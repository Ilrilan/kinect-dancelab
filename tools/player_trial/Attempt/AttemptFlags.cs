// C1c-1 и C1c-2 (изменение автомата, specs/player/trial-architecture-change.md, задача C1c):
// признаки хода попытки читаются из шага автомата и никем не пишутся отдельно (S4). Шесть
// признаков выводятся из имени шага чистыми предикатами ядра (PlaySteps, C1a); вне ступени Play
// шаг пуст, и все шесть ложны. Седьмой, пауза (C1c-2), на ступени Play вне показа равен правилу
// шага CarrierHalted, в показе и вне ступени Play — данным носителя «стоит или идёт»
// (CarrierState.Halted): в показе носитель может стоять (ожидание позы через StartHeld) или идти
// при одном шаге. Урок заметки flow-step-before-action: действие строки читает уже новый шаг,
// поэтому тела действий не решают по признакам, что делать.

namespace PlayerTrial
{
    using System;
    using DanceLab.Core.Flow;

    /// <summary>Семь признаков хода попытки по шагу автомата и данным носителя (C1c-1, C1c-2): только чтение.</summary>
    internal sealed class AttemptFlags
    {
        private readonly IAttemptFlow flow;
        private readonly CarrierState carrier;

        public AttemptFlags(IAttemptFlow flow, CarrierState carrier)
        {
            this.flow = flow ?? throw new ArgumentNullException(nameof(flow));
            this.carrier = carrier ?? throw new ArgumentNullException(nameof(carrier));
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

        /// <summary>Пауза (S102): на ступени Play вне показа — правило шага CarrierHalted (носитель
        /// стоит на шагах ожидания, отсчёта, паузы, меню и итога); в показе и вне ступени Play —
        /// данные носителя «стоит или идёт» (C1c-2).</summary>
        public bool Paused
        {
            get
            {
                var step = flow.Step;
                return step.Length > 0 && !PlaySteps.IsPreview(step) ? PlaySteps.CarrierHalted(step) : carrier.Halted;
            }
        }
    }
}
