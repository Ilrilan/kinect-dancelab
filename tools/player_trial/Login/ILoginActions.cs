// T111f8ai (T111f8, шаг Л-1, specs/player/trial-architecture.md): контракт ILoginActions —
// перенесено слово в слово из Features/LoginFeature.cs (разбор arch-facts-login-scene-setup-split.md, Л-1).

using DanceLab.Core.Profiles;

namespace PlayerTrial
{
    /// <summary>Узкая поверхность фичи входа для чужих фич (правило 9 шаблона выноса):
    /// панель входа вдвоём и мерки после ритуала. Реализует LoginFeature; профили зовут
    /// ProfilesFeature (T111f5b3).</summary>
    internal interface ILoginActions
    {
        /// <summary>Обновляет строки мест входа вдвоём (T107c2).</summary>
        void UpdateDuoLoginPanel();

        /// <summary>Мерки входа после ритуала на входе (S61) или null.</summary>
        BodyMeasures? LoginMeasures();

        /// <summary>Калиброванная длина ноги текущего профиля, м (S67; T111f5b3-2).</summary>
        double ProfileLegM();

        /// <summary>Показ экранов до игры или игрового экрана (S13; T111f5b3-2).</summary>
        void ShowPreGame(bool on);
    }
}
