// IHistoryView — поверхность показа фичи «история и рекомендации» (T111f8sd7): интерфейс
// перенесён из HistoryFeature.cs без изменений; реализует PreGameChrome (файл
// PreGameChrome.Profiles.cs).

using System.Collections.Generic;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Поверхность показа фичи «история и рекомендации»: ровно те члены вида
    /// (PreGameChrome), которые переносимый код зовёт сегодня (шаблон выноса, шаг 3;</summary>
    /// принцип 5).
    internal interface IHistoryView
    {
        void SetRecommendations(IReadOnlyList<Recommendation> picks, IReadOnlyList<DanceRef> catalogRef);

        void SetAdvice(string main, string? note);

        void SetHistory(IReadOnlyList<AttemptRecord> attempts);

        void SetSceneCheckOverTolerance(bool overTolerance);

        bool RecommendVisible { get; }
    }
}
