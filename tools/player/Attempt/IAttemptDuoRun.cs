// T111f8p (T111f8, specs/player/architecture.md): контракт IAttemptDuoRun фичи попытки — вынесен из AttemptFeature.cs слово в слово.

using DanceLab.Core.Canonical;

namespace DanceLab.Player
{
    /// <summary>Игрок пары (PlayerRun — закрытый вложенный тип окна): ровно те члены, которые
    /// перенесённый код читает (замер T111f5b2; записей нет — состав и личные поля пары ведёт окно).
    /// Окно отдаёт адаптеры над вложенным классом (MainWindow.Play.cs).</summary>
    internal interface IAttemptDuoRun
    {
        string Name { get; }
        AttemptScore? LastScore { get; }
        double CoverageSum { get; }
        int CoverageCount { get; }
        CanonicalFrame? LastFrame { get; }
    }
}
