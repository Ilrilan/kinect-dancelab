// IRecordCardSpeedHost.cs — поверхность окна для смены скорости карточки (T112a4-b,
// specs/player/arch-critic-t109-change.md, К6): ровно члены, которые читает и пишет
// RecordCardSpeed; установщики там, где фича пишет.

using System;
using System.Windows.Controls;

namespace DanceLab.Player
{
    /// <summary>Поверхность окна для смены скорости карточки записи (RecordCardSpeed,
    /// T112a4-b): установщик у SpeedFactor, который она пишет; часы защиты рестарта
    /// читаются здесь, запись — операцией владельца IRestartClockGuardOps (T112s-c10b).</summary>
    internal interface IRecordCardSpeedHost
    {
        double SpeedFactor { get; set; }
        int ViewCount { get; }
        bool MusicEnded { get; }
        ICarrierView Media { get; } // вид носителя окна (T112s-c6a)
        ICarrierView Media2 { get; } // вид второго носителя окна (T112s-c6a)
        bool MediaOk { get; }
        bool Media2Ok { get; }
        DateTime RestartClockGuardUtc { get; } // T112s-c10b: запись — операцией владельца IRestartClockGuardOps

        /// <summary>Показ скорости (T111f12b): фича записывает значение в ползок скорости
        /// и подпись отладочной панели.</summary>
        void ShowSpeed(double value, string text);

        // часы носителя: типы остаются членами окна (закрытые вложенные типы),
        // фича зовёт их через эти поверхности
        IRecordCardClock FallbackClock { get; }
        IRecordCardClock MusicTailClock { get; }
    }
}
