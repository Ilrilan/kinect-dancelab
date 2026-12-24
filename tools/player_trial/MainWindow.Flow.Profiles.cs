// MainWindow.Flow.Profiles.cs — окно: подписки на события вида семейства Profiles
// (T111f5d2, specs/player/trial-architecture.md): профили (ProfilesFeature) и
// история-советчик (HistoryFeature). Строки подписок перенесены из MainWindow.cs
// слово в слово; порядок подписок прежний: вызовы методов стоят в MainWindow.cs
// на местах первых строк блока.

namespace PlayerTrial
{
    internal sealed partial class MainWindow
    {
        private void SubscribeProfilesFlow()
        {
            preGame.ProfileOpened += () => OpenProfiles();
            preGame.ProfileClosed += CloseProfiles; // «Назад» на профиле, «Отмена» в перезаписи мерок (S67)
        }

        private void SubscribeProfilesEditFlow()
        {
            preGame.ProfileCreated += (name, color) => CreateProfile(name, color);
            preGame.ProfileEdited += (id, name, color) => EditProfile(id, name, color);
            preGame.ProfileSelected += id => SelectProfile(id);
            preGame.ProfileDeleted += id => DeleteProfile(id);
        }

        private void SubscribeProfilesHistoryFlow()
        {
            preGame.RecommendSectionShown += AdvisorOnSectionShown;
            preGame.ScreenShown += OnPreGameScreenShown;
        }
    }
}
