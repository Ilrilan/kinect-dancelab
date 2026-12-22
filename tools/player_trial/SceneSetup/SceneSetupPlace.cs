// T111f8aj (T111f8, шаг С-1, specs/player/trial-architecture.md): enum SceneSetupPlace —
// перенесено слово в слово из Features/SceneSetupFeature.cs (разбор arch-facts-login-scene-setup-split.md, С-1).

namespace PlayerTrial
{
    /// <summary>Места круга настройки (S113, S128, T110af3b): центр — где игрок показывал
    /// первое место, лево и право — шаг в сторону от центра. Переехал из MainWindow.cs вместе
    /// с областью настройки сцены (T111f5b).</summary>
    internal enum SceneSetupPlace
    {
        Center,

        Left,

        Right,
    }
}
