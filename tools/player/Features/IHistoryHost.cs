// IHistoryHost — поверхность окна на время переноса (T111f8sd7): поверхность фичи
// истории по потребителю, 10 членов; члены советника вынесены в INextUpAdvisorHost
// (T112a4-c). Реализует MainWindow явными реализациями (MainWindow.Advisor.cs).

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
        void SayDebug(string line);

        List<RecordEntry> Catalog { get; }

        string ProfilesPath { get; }

        ProfileStoreState Profiles { get; }

        CanonicalTrack? Track { get; }

        UiMode UiMode { get; }

        bool DuoAttemptOn();

        /// <summary>Игроки пары: адаптеры над вложенным типом окна (IRecordCardDuoRun), тот же
        /// кешированный набор, что у карточки записи (T111f5b2).</summary>
        IRecordCardDuoRun[] DuoPlayers { get; }

        Options Opts { get; }

        double SpeedFactor { get; }
    }
}
