// IRecordCardFeatureHost.cs — поверхность окна для фичи карточки записи (T112a4-b,
// specs/player/arch-critic-t109-change.md, К6): ровно члены, которые читает и пишет
// RecordCardFeature; установщик там, где фича пишет. IRecordCardHost остаётся объединением.
// Строка состояния — операция ShowStatus (правило 9 шаблона выноса, T112s-c7):
// типы окна в показе нет.

using System.Collections.Generic;
using System.Windows.Controls;

namespace DanceLab.Player
{
    /// <summary>Поверхность окна для фичи карточки записи (RecordCardFeature, T112a4-b):
    /// члены, которые она читает; установщики у CardSeq и MediaGeneration, которые она пишет.</summary>
    internal interface IRecordCardFeatureHost
    {
        // показ
        /// <summary>Строка состояния карточки (S25): длинные сообщения обрезаются строкой,
        /// полный текст живёт в подсказке — два знания за один показ.</summary>
        void ShowStatus(string text, string toolTip);

        // состояние окна вне области, чьё значение даёт окно
        List<RecordEntry> Catalog { get; }
        string CardSeq { get; set; }
        double SpeedFactor { get; }
        int ViewCount { get; }
        int MediaGeneration { get; set; }
        ICarrierView Media { get; } // вид носителя окна (T112s-c6a)
        ICarrierView Media2 { get; } // вид второго носителя окна (T112s-c6a)
        ICarrierView SpeedMedia { get; } // вид носителя звука скорости окна (T112s-c6a)
        bool MediaOk { get; }
        bool Media2Ok { get; }
        string? SpeedSoundFile { get; }

        // методы окна вне области
        double ClockSeconds();
        string RepoRoot();
    }
}
