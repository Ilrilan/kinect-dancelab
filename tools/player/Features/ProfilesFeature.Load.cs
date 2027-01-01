// Features/ProfilesFeature.Load.cs — стартовая загрузка хранилища профилей (T112s-c5,
// правка по ревью): состояние пишет владелец, путь записи один. Частичный файл: основной
// ProfilesFeature.cs стоит на пределе 200 строк кода.

using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Стартовая загрузка фичи профилей: состояние хранилища и appliedProfileId
    /// ставятся одной операцией владельца (T112s-c5).</summary>
    internal sealed partial class ProfilesFeature
    {
        /// <summary>Заменяет состояние хранилища и appliedProfileId его текущим профилем —
        /// как делали две строки старта (Startup/WindowStartupGame.cs :47-48 до правки):
        /// запись хранилища вне ApplyProfiles минует сброс калибровки тела (S67).</summary>
        internal void LoadAtStart(ProfileStoreState state)
        {
            profiles = state;
            appliedProfileId = state.CurrentId;
        }
    }
}
