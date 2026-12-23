// Attempt/PlayState.cs — держатель данных попытки на ступени Play (T111f8t,
// specs/player/trial-architecture.md, задача T111f8, строка T111f8t–T111f8x): вынесен из
// Features/AttemptFeature.cs; фича читает и пишет его поля через закрытые свойства-пересылки
// с прежними именами. С задач C1c изменения автомата (specs/player/trial-architecture-change.md)
// семь признаков хода выводятся из шага автомата классом Attempt/AttemptFlags.cs и здесь
// не хранятся; пауза вне правила шага — данные носителя (CarrierState.Halted).
using System;

namespace PlayerTrial
{
    /// <summary>Данные попытки: остаток отсчёта и поля показа (FinalDurationSec, LastUserSeen,
    /// LivePose01, LivePoseValid). Начальные значения — как у прежних полей фичи (false, 0, null).</summary>
    internal sealed class PlayState
    {
        public int CountdownRemaining { get; set; }
        public double FinalDurationSec { get; set; }
        public DateTime? LastUserSeen { get; set; }
        public double LivePose01 { get; set; }
        public bool LivePoseValid { get; set; }

        /// <summary>Часы трека на начало позы остановки (HoldStartTrackSec сработавшего трекера);
        /// ходовое состояние попытки (T111f8ab: прежде было поле окна).</summary>
        public double StopPoseStartClock { get; set; }
    }
}
