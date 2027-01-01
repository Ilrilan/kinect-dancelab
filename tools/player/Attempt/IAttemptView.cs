// T111f8p (T111f8, specs/player/architecture.md): контракт IAttemptView фичи попытки — вынесен из AttemptFeature.cs слово в слово.
// T112s-b10-a (specs/player/architecture.md:97): члены разнесены по поверхностям частей экрана
// (AttemptViewParts.cs); IAttemptView остаётся их объединением для корня сборки и заглушки тестов.
// T112s-b10-b (правка по ревью): добавлены узкие поверхности по потребителям; с T112s-c11a
// сущности попытки принимают узкие поверхности параметрами, объединение — AttemptParts и AttemptFeature.
// Правка по ревью 7a3c9b26: члены объявлены по одному разу, части IAttemptHudView (без
// потребителей типа) и IAttemptPreviewView убраны, их члены входят через узкие поверхности.

namespace DanceLab.Player
{
    /// <summary>Поверхность показа хода танца: объединение частей экрана и узких поверхностей
    /// потребителей (T112s-b10-a, T112s-b10-b). Реализует GameChrome (объявление —
    /// в GameChrome.Attempt.cs; члены вида публичные).</summary>
    internal interface IAttemptView : IAttemptGateView, IAttemptCountdownView, IAttemptPauseView,
        IAttemptFinalView, IAttemptPlayMenuView, IAttemptStopPoseView, IUserBodyView, IVideoFrameView,
        IShowHudView, IShowChromeView, IAttemptPlaybackView, IAttemptHudOpsView, IAttemptFlowCommandsView,
        IStartGateShowView, IGhostUserView
    {
    }
}
