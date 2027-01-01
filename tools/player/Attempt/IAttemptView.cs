// T111f8p (T111f8, specs/player/architecture.md): контракт IAttemptView фичи попытки — вынесен из AttemptFeature.cs слово в слово.
// T112s-b10-a (specs/player/architecture.md:97): члены разнесены по поверхностям частей экрана
// (AttemptViewParts.cs); IAttemptView остаётся их объединением для корня сборки и заглушки тестов.
// T112s-b10-b (правка по ревью): добавлены узкие поверхности по потребителям; параметры
// конструкторов потребителей остаются IAttemptView и приводятся к узким поверхностям полей.

namespace DanceLab.Player
{
    /// <summary>Поверхность показа хода танца: объединение десяти частей экрана и пяти узких
    /// поверхностей потребителей (T112s-b10-a, T112s-b10-b). Реализует GameChrome (объявление —
    /// в GameChrome.Attempt.cs; члены вида публичные).</summary>
    internal interface IAttemptView : IAttemptGateView, IAttemptHudView, IAttemptCountdownView,
        IAttemptPauseView, IAttemptFinalView, IAttemptPreviewView, IAttemptPlayMenuView,
        IAttemptStopPoseView, IUserBodyView, IVideoFrameView,
        IAttemptHudOpsView, IAttemptFlowCommandsView
    {
    }
}
