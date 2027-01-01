// T111f8p (T111f8, specs/player/architecture.md): контракт IAttemptView фичи попытки — вынесен из AttemptFeature.cs слово в слово.
// T112s-b10-a (specs/player/architecture.md:97): члены разнесены по поверхностям частей экрана
// (AttemptViewParts.cs); IAttemptView остаётся их объединением для корня сборки и заглушки тестов.

namespace DanceLab.Player
{
    /// <summary>Поверхность показа хода танца: объединение семи частей экрана (T112s-b10-a).
    /// Реализует GameChrome (объявление — в GameChrome.Attempt.cs; члены вида публичные).</summary>
    internal interface IAttemptView : IAttemptGateView, IAttemptHudView, IAttemptCountdownView,
        IAttemptPauseView, IAttemptFinalView, IAttemptPreviewView, IAttemptStageView
    {
    }
}
