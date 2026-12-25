// IHistoryHost — поверхность окна на время переноса (T111f8sd7): интерфейс перенесён из
// HistoryFeature.cs без изменений; реализует MainWindow явными реализациями
// (MainWindow.Advisor.cs).

using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Поверхность окна на время переноса: члены окна вне области, которые
    /// переносимый код зовёт сегодня (шаблон выноса, шаг 3); сужается с каждым шагом,
    /// к T111f7 — пустая. Реализует MainWindow явными реализациями.</summary>
    internal interface IHistoryHost
    {
        bool AdvisorAutoEnabled { get; }

        AdvisorClient? Advisor { get; }

        System.Windows.Threading.Dispatcher Dispatcher { get; }

        void SayDebug(string line);

        List<RecordEntry> Catalog { get; }

        string ProfilesPath { get; }

        ProfileStoreState Profiles { get; }

        CanonicalTrack? Track { get; }

        UiMode UiMode { get; }

        bool AttemptOpen { get; set; }

        AttemptScore? LastScore { get; }

        double CoverageSum { get; }

        int CoverageCount { get; }

        bool DuoAttemptOn();

        /// <summary>Игроки пары: адаптеры над вложенным типом окна (IRecordCardDuoRun), тот же
        /// кешированный набор, что у карточки записи (T111f5b2).</summary>
        IRecordCardDuoRun[] DuoPlayers { get; }

        Options Opts { get; }

        double SpeedFactor { get; }
    }
}
