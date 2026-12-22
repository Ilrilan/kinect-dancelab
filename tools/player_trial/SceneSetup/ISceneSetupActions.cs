// T111f8aj (T111f8, шаг С-1, specs/player/trial-architecture.md): контракт ISceneSetupActions —
// перенесено слово в слово из Features/SceneSetupFeature.cs (разбор arch-facts-login-scene-setup-split.md, С-1).

namespace PlayerTrial
{
    /// <summary>Узкая поверхность фичи настройки сцены для чужих фич (правило 9 шаблона
    /// выноса): чтение признака «настройка идёт» и выход без сохранения. Реализует
    /// SceneSetupFeature; историю зовёт HistoryFeature (T111f5b3).</summary>
    internal interface ISceneSetupActions
    {
        /// <summary>Полная настройка сцены идёт (S112, T109t2): поле области окна, им пользуются
        /// и другие области окна — фича отдаёт его чтением.</summary>
        bool SceneSetupActive { get; }

        /// <summary>Выход с полной настройки без сохранения (T109t3): флаг вниз, приём показа
        /// и пауза сброшены.</summary>
        void AbandonSceneSetup();
    }
}
