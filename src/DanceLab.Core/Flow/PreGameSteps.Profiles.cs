// T111f4a: шаги семейства Profiles (specs/player/trial-pregame-states.md, «Шаги экранов»):
// происхождение списков профилей, карточки профиля и редактора.

namespace DanceLab.Core.Flow
{
    /// <summary>Часть PreGameSteps: шаги семейства Profiles (T111f4a).</summary>
    public static partial class PreGameSteps
    {
        /// <summary>Profiles: список «Кто играет» по происхождению открытия.</summary>
        internal static readonly string[] ProfilesSteps = { "Plain", "FromLogin", "DuoSlot", "Remeasure" };

        /// <summary>Profile: карточка профиля, обычная и для места входа вдвоём.</summary>
        internal static readonly string[] ProfileSteps = { "Plain", "DuoSlot" };

        /// <summary>ProfileEdit: создание со входа, для места, из списка и правка.</summary>
        internal static readonly string[] ProfileEditSteps = { "New", "DuoNew", "NewFromList", "Edit" };
    }
}
