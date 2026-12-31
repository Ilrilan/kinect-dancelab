// IRecordCardSpeedHost.cs — поверхность окна для смены скорости карточки (T112a4-b,
// specs/player/arch-critic-t109-change.md, К6): ровно члены, которые читает и пишет
// RecordCardSpeed; установщики там, где фича пишет.

using System;
using System.Windows.Controls;

namespace DanceLab.Player
{
    /// <summary>Поверхность окна для смены скорости карточки записи (RecordCardSpeed,
    /// T112a4-b): установщики у SpeedFactor и RestartClockGuardUtc, которые она пишет.</summary>
    internal interface IRecordCardSpeedHost
    {
        double SpeedFactor { get; set; }
        int ViewCount { get; }
        bool MusicEnded { get; }
        MediaElement Media { get; }
        MediaElement Media2 { get; }
        bool MediaOk { get; }
        bool Media2Ok { get; }
        DateTime RestartClockGuardUtc { get; set; }

        /// <summary>Показ скорости (T111f12b): фича записывает значение в ползок скорости
        /// и подпись отладочной панели.</summary>
        void ShowSpeed(double value, string text);

        // часы носителя: типы остаются членами окна (закрытые вложенные типы),
        // фича зовёт их через эти поверхности
        IRecordCardClock FallbackClock { get; }
        IRecordCardClock MusicTailClock { get; }
    }
}
