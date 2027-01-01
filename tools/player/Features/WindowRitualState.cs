// Features/WindowRitualState.cs — держатель состояния ритуала до трека (T111f8mw8): наставник
// и часы ритуала и руководителя, совпадение с профилем и измерения тела, признак завершения,
// время последнего тика, поза в стойке, итог последнего ритуала и демо-флаги. Вынесено из
// MainWindow.cs и MainWindow.Startup.cs; окно создаёт держатель вместе с собой, читатели
// обращаются к держателю напрямую.
using System;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;

namespace DanceLab.Player
{
    internal sealed class WindowRitualState
    {
        /// <summary>Наставник ритуала в темпе настройки (S3): один экземпляр на ритуал,
        /// пересоздаётся в ApplyTuning. Умолчание темпа приходит при сборке параметром
        /// конструктора (T112s-b6-b).</summary>
        public RitualLeader RitualLeader { get; set; }

        public WindowRitualState(double ritualHoldSec = TuningSettings.DefaultHoldSec)
        {
            RitualLeader = new RitualLeader(ritualHoldSec);
        }

        public RitualTracker Ritual { get; set; } = null!; // создаёт WindowSettingsLoader.ApplyTuning в темпе настройки (T110ae2, T111f8mw3)
        public double RitualT { get; set; }               // часы ритуала, секунды
        public double LeaderT { get; set; }               // часы призрака-руководителя, секунды
        public ProfileMatch RitualMatch { get; set; } = new ProfileMatch(null, 0.0);
        public BodyMeasures? RitualMeasures { get; set; }
        public bool RitualFinished { get; set; }          // Done обработан
        public DateTime RitualLastTickUtc { get; set; } = DateTime.MinValue;

        /// <summary>Верхняя граница прогона демо-ритуала до таймаута (секунды ритуала, T110v):
        /// TimeoutSec с запасом на перестановку часов призрака; цикл выходит по TimedOut.</summary>
        public const double RitualTimeoutLimitSec = RitualTracker.TimeoutSec + RitualTracker.GraceSec + 2.0;

        /// <summary>Азимут корпуса игрока в стойке (S111, T109s): heading канонического корня, радианы;
        /// NaN — стойки ещё не было.</summary>
        public double RitualFacingRad { get; set; } = double.NaN;

        /// <summary>Корень игрока в стойке (S111, T109s), м; null — стойки ещё не было.</summary>
        public DanceLab.Core.Scene.Vec3? RitualRootPos { get; set; }

        public RitualState LastRitualState { get; set; } = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
        public bool RitualDemo { get; set; }              // демо-человек вместо сенсора
        public bool RitualDemoStand { get; set; }         // демо-человек стоит неподвижно (таймаут)
    }
}
