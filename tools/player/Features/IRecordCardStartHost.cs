// IRecordCardStartHost.cs — поверхность окна для старта попытки с карточки (T112a4-b,
// specs/player/arch-critic-t109-change.md, К6): ровно члены, которые читает и пишет
// RecordCardStart; установщики там, где фича пишет.

using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Поверхность окна для старта попытки с карточки записи (RecordCardStart,
    /// T112a4-b): установщики у Opts и PreviewOfferShownSeq, которые она пишет.</summary>
    internal interface IRecordCardStartHost
    {
        string CardSeq { get; }
        Options Opts { get; set; }
        string? PreviewOfferShownSeq { get; set; }
        bool MediaOk { get; }
        ICarrierView Media { get; } // вид носителя окна (T112s-c6a)
        int ViewCount { get; }
        bool Media2Ok { get; }
        ICarrierView Media2 { get; } // вид второго носителя окна (T112s-c6a)
        string? SpeedSoundFile { get; }
        ICarrierView SpeedMedia { get; } // вид носителя звука скорости окна (T112s-c6a)
        IRecordCardDuoRun[] DuoPlayers { get; }
        IReadOnlyList<AttemptRecord> History { get; }
        bool DuoAttemptOn();
    }
}
