// Attempt/PlayState.cs — держатель состояния хода на ступени Play (T111f8t,
// specs/player/trial-architecture.md, задача T111f8, строка T111f8t–T111f8x): восемь
// флагов хода и четыре поля показа, вынесенные из Features/AttemptFeature.cs. Фича
// читает и пишет их через закрытые свойства-пересылки с прежними именами — тела
// методов фичи не менялись. По этапу T111f3c2 (specs/player/trial-play-states.md)
// флаги станут производными от шага автомата, и переписываться будет один этот класс.
// T111f3c2b: признаки читаются из записанных данных и шага автомата, записи признаков сняты.
using System;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>Состояние хода на ступени Play: восемь флагов хода (Paused, PreviewMode,
    /// ResumeCountdown, StopPoseRollback, StartGate, CountdownRemaining, FinalShown,
    /// PauseMenuOpen) и четыре поля показа (FinalDurationSec, LastUserSeen, LivePose01,
    /// LivePoseValid). Начальные значения — как у прежних полей фичи (false, 0, null).
    /// T111f3c2b: признаки читаются из записанных данных и шага автомата, записи признаков сняты.</summary>
    internal sealed class PlayState
    {
        private readonly IAttemptFlow flow;   // шаг автомата (T111f3c2b)
        private readonly Func<bool>? onPlay;  // окно на ступени Play; null — считаем, что окно всегда на ступени (тесты)

        public PlayState(IAttemptFlow flow, Func<bool>? onPlay = null)
        {
            this.flow = flow;
            this.onPlay = onPlay;
        }

        /// <summary>Шаг с учётом ступени окна: вне ступени Play пуст (автомат догоняет окно только на следующей команде).</summary>
        private string Step => onPlay == null || onPlay() ? flow.Step : string.Empty;

        // --- записанные данные или шаг (только чтение; записи данных стоят в тех же местах, что прежние флаги) ---
        public bool PreviewMode => PreviewOn || Step == PlaySteps.Preview;
        public bool FinalShown => FinalOn || Step == PlaySteps.Final;
        public bool StartGate => Gate || Step == PlaySteps.WaitStartPose;
        public bool Paused => Held || PlaySteps.CarrierHalted(Step);

        // --- только из шага (записей нет) ---
        public bool ResumeCountdown => Step == PlaySteps.Prepare;
        public bool StopPoseRollback => PlaySteps.HasStopSuffix(Step);
        public bool PauseMenuOpen => PlaySteps.IsMenuLayer(Step);

        // --- данные попытки ---
        public int CountdownRemaining { get; set; }
        public bool Held { get; set; }       // носитель поставлен на паузу командой
        public bool Gate { get; set; }       // ожидание начальной позы запросили
        public bool PreviewOn { get; set; }  // показ включили
        public bool FinalOn { get; set; }    // итоговая карточка показана
        public double FinalDurationSec { get; set; }
        public DateTime? LastUserSeen { get; set; }
        public double LivePose01 { get; set; }
        public bool LivePoseValid { get; set; }

        /// <summary>Значения полей на сейчас (T111f3c2b): признаки держателя и открытость экранов вида.</summary>
        public PlayFlags Flags(bool pauseViewsOpen, bool pauseCameraOpen) => new PlayFlags(PreviewMode, FinalShown, StartGate,
            CountdownRemaining, ResumeCountdown, Paused, pauseViewsOpen, pauseCameraOpen, PauseMenuOpen, StopPoseRollback);
    }
}
