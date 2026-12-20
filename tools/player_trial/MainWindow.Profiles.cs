// MainWindow.Profiles.cs — пересылки области профилей в фичу ProfilesFeature (T111f5b).
// Тела методов и поля области переехали в Features/ProfilesFeature.cs слово в слово
// (шаблон выноса фичи, specs/player/trial-architecture.md, раздел «Фичи»). Здесь остались:
// свойство создания фичи, пересылки для вызывающих из других областей окна и из проверок
// (Regression/, Shots/), явные реализации поверхности окна IProfilesHost — члены окна живут
// в файлах других областей и остаются приватными, поэтому реализация явная.
using System.Windows;
using DanceLab.Core.Profiles;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window, IProfilesHost
    {
        /// <summary>Фича профилей: создаётся при первом обращении к области (T111f5b). Имя
        /// в единственном числе занято пересылкой хранилища <see cref="profiles"/>, поэтому
        /// свойство фичи названо во множественном числе.</summary>
        private ProfilesFeature Profiles => _profiles ??= new ProfilesFeature(this, preGame, journal);

        private ProfilesFeature? _profiles;

        // Пересылки области профилей (T111f5b): тела — в ProfilesFeature; пересылки остаются,
        // пока методы зовут другие области окна и проверки (шаблон выноса фичи, п. 5).
        private void OpenProfiles() => Profiles.OpenProfiles();

        private void CreateProfile(string name, string colorHex) => Profiles.CreateProfile(name, colorHex);

        private void EditProfile(string id, string name, string colorHex) => Profiles.EditProfile(id, name, colorHex);

        private void SelectProfile(string id) => Profiles.SelectProfile(id);

        private void DeleteProfile(string id) => Profiles.DeleteProfile(id);

        private void ApplyProfiles(bool openLibrary) => Profiles.ApplyProfiles(openLibrary);

        private void SaveProfiles() => Profiles.SaveProfiles();

        private void CloseProfiles() => Profiles.CloseProfiles();

        // Поверхность окна IProfilesHost: явные реализации ведут к существующим членам окна.
        void IProfilesHost.EnsureHistory() => EnsureHistory();

        void IProfilesHost.UpdateDuoLoginPanel() => UpdateDuoLoginPanel();

        BodyMeasures? IProfilesHost.LoginMeasures() => LoginMeasures();

        void IProfilesHost.DeleteHistoryFile(string profileId) => DeleteHistoryFile(profileId);

        void IProfilesHost.ResetBodyCalibration() => ResetBodyCalibration();

        void IProfilesHost.ApplyKnownBuilds() => ApplyKnownBuilds();

        bool IProfilesHost.TutorialDue() => TutorialDue();

        void IProfilesHost.OpenTutorial() => OpenTutorial();

        void IProfilesHost.SetStatus(string text) => SetStatus(text);
    }
}
