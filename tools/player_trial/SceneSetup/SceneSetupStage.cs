// T111f8aj (T111f8, шаг С-1, specs/player/trial-architecture.md): enum SceneSetupStage —
// перенесено слово в слово из Features/SceneSetupFeature.cs (разбор arch-facts-login-scene-setup-split.md, С-1).

namespace PlayerTrial
{
    /// <summary>Этапы полной настройки сцены (S112, S113, T110s2; шаг места S128, T110af3b).
    /// Переехал из MainWindow.cs вместе с областью настройки сцены (T111f5b): внутри окна он был
    /// private, фиче он нужен как тип состояния; на уровне namespace все файлы окна продолжают
    /// видеть имя без правки.</summary>
    internal enum SceneSetupStage
    {
        Diagonal,

        Ready,

        Place,

        Points,

        Retry,

        AccuracyLow,

        Done,
    }
}
