// MainWindow.Profiles.cs — пересылки области профилей в фичу ProfilesFeature (T111f5b).
// Тела методов и поля области переехали в Features/ProfilesFeature.cs слово в слово
// (шаблон выноса фичи, specs/player/architecture.md, раздел «Фичи»). Здесь остались:
// свойство создания фичи, пересылки для вызывающих из других областей окна и из проверок
// (Regression/, Shots/), явные реализации поверхности окна IProfilesHost — члены окна живут
// в файлах других областей и остаются приватными, поэтому реализация явная.
using System.Windows;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    internal sealed partial class MainWindow : Window, IProfilesHost
    {
        /// <summary>Фича профилей: создаётся при первом обращении к области (T111f5b). Имя
        /// в единственном числе занято пересылкой хранилища <see cref="profiles"/>, поэтому
        /// свойство фичи названо во множественном числе. Чужие фичи — узкие поверхности
        /// (правило 9, T111f5b3): обучение, вход и история.</summary>
        internal ProfilesFeature Profiles => _profiles ??= new ProfilesFeature(this, preGame, journal, tutorial, login, historyFeature, // internal: читатели напрямую (T111f8mw7)
            () => recordCard, () => attemptFeature, Clock);

        private ProfilesFeature? _profiles;

        // Пересылки области профилей (T111f5b): тела — в ProfilesFeature; пересылки остаются,
        // пока методы зовут другие области окна и проверки (шаблон выноса фичи, п. 5).
        internal void OpenProfiles() => Profiles.OpenProfiles(); // internal: Regression/PreGameStylesRecordsRegression (К16-j)

        internal void CreateProfile(string name, string colorHex) => Profiles.CreateProfile(name, colorHex); // internal: Regression/PreGameRitualProfilesRegression (К16-i)

        private void EditProfile(string id, string name, string colorHex) => Profiles.EditProfile(id, name, colorHex);

        internal void SelectProfile(string id) => Profiles.SelectProfile(id); // internal: Regression/PreGameRitualProfilesRegression (К16-i)

        private void DeleteProfile(string id) => Profiles.DeleteProfile(id);

        private void ApplyProfiles(bool openLibrary) => Profiles.ApplyProfiles(openLibrary);

        private void SaveProfiles() => Profiles.SaveProfiles();

        internal void CloseProfiles() => Profiles.CloseProfiles(); // internal: Regression/PreGameProfileEditorRegression (К16-i)

        // Поверхность окна IProfilesHost: явные реализации ведут к существующим членам окна.
        void IProfilesHost.ApplyKnownBuilds() => ApplyKnownBuilds();
    }
}
