// T111f5b: безоконная проверка фичи профилей (specs/player/trial-architecture.md, раздел «Фичи»,
// «Шаблон выноса фичи», п. 6): фича с подставными поверхностями — записывающие заглушки вида и
// окна; после метода фичи заглушки записали ожидаемые вызовы вида и окна с ожидаемыми
// аргументами и состояние фичи изменилось как в сегодняшнем коде. Методы, работающие с
// медиа, устройствами и таймерами, без окна не проверяются: члены окна подставлены заглушками,
// журнал null (строка журнала «профили сохранены» не пишется и не проверяется), файл хранилища —
// во временном каталоге. Окно не создаётся.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Фича профилей, без окна: создание, выбор, правка, удаление, закрытие,
    /// сохранение, места входа вдвоём (S67, S61, T107c2, T110aa).</summary>
    public class ProfilesFeatureTests : IDisposable
    {
        private readonly string root;
        private readonly RecordingView view;
        private readonly RecordingHost host;
        private readonly ProfilesCardStub card;
        private readonly ProfilesAttemptStub attempt;
        private readonly ProfilesFeature feature;

        public ProfilesFeatureTests()
        {
            root = Path.Combine(Path.GetTempPath(), "profiles-feature-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            view = new RecordingView();
            host = new RecordingHost();
            card = new ProfilesCardStub();
            attempt = new ProfilesAttemptStub();
            feature = new ProfilesFeature(host, view, null, host.TutorialActions, host.LoginActions, host.HistoryActions,
                () => card, () => attempt); // журнал null: устройство не проверяется без окна
            feature.profilesPath = Path.Combine(root, "profiles.json"); // файл хранилища во временном каталоге
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(root, recursive: true);
            }
            catch (Exception)
            {
                // занятый файл не роняет тесты: временный каталог останется до конца сессии
            }
        }

        /// <summary>Профили открываются: список в вид, история читается окном, экран профилей (S67, T103d2a).</summary>
        [Fact]
        public void OpenProfiles_ShowsProfilesAndEnsuresHistory()
        {
            var anya = NewProfile("Аня");
            feature.profiles = new ProfileStoreState(new[] { anya }, null);

            feature.OpenProfiles();

            Assert.Equal(1, host.HistoryActions.EnsureHistoryCalls);
            Assert.Single(view.SetProfilesCalls);
            Assert.Equal(feature.profiles, view.SetProfilesCalls[0]);
            Assert.Equal(new[] { PreGameScreen.Profiles }, view.ShowCalls);
            Assert.Equal(0, host.TutorialActions.OpenTutorialCalls);
        }

        /// <summary>«Сохранить» карточки без мерок входа: новый профиль становится текущим,
        /// калибровка сбрасывается, обучение не пора — открывается главное меню (S67, S80, S140).</summary>
        [Fact]
        public void CreateProfile_Solo_MakesCurrentAppliesAndOpensMenu()
        {
            host.TutorialActions.TutorialDueResult = false;

            feature.CreateProfile("Тест", "#7FD3FF");

            var store = feature.profiles;
            Assert.Single(store.Profiles);
            Assert.Equal("Тест", store.Profiles[0].Name);
            Assert.Equal("#7FD3FF", store.Profiles[0].ColorHex);
            Assert.Empty(store.Profiles[0].Versions); // мерок входа не было (S61)
            Assert.Equal(store.Profiles[0].Id, store.CurrentId);
            Assert.Equal(store.CurrentId, feature.appliedProfileId); // смена текущего применена (S67, T71)
            Assert.Equal(1, attempt.ResetBodyCalibrationCalls); // сброс калибровки — поверхность хода танца (T111f5b3-2)
            Assert.Equal(1, host.TutorialActions.TutorialDueCalls);
            Assert.Equal(0, host.TutorialActions.OpenTutorialCalls);
            Assert.Equal(new[] { PreGameScreen.Menu }, view.ShowCalls);
            Assert.Single(view.SetProfilesCalls);
            Assert.True(File.Exists(feature.profilesPath)); // хранилище записано (S68)
            Assert.Empty(card.StatusCalls); // строка состояния — поверхность карточки (T111f5b3-2)
        }

        /// <summary>После ритуала на входе мерки входа дописываются версией нового профиля (S61).</summary>
        [Fact]
        public void CreateProfile_WithLoginMeasures_AppendsVersion()
        {
            host.LoginActions.LoginMeasuresResult = new BodyMeasures(1.70, 0.40, 0.30, 0.55, 0.85, 0.55, 0);

            feature.CreateProfile("Тест", "#7FD3FF");

            var profile = feature.profiles.Profiles.Single();
            Assert.Single(profile.Versions);
            Assert.Equal(1.70, profile.Versions[0].HeightM, 9);
            Assert.Equal(1, host.LoginActions.LoginMeasuresCalls);
        }

        /// <summary>Профиль для места входа вдвоём: попадает в хранилище и закрепляется за местом,
        /// окно возвращается на вход вдвоём, текущий и appliedProfileId не меняются (T107c2, T107c3).</summary>
        [Fact]
        public void CreateProfile_DuoSlot_BindsToSlotAndReturnsLogin()
        {
            feature.duoSlotCreating = 1;
            var before = feature.profiles.CurrentId;

            feature.CreateProfile("Гость", "#FFD37F");

            Assert.Null(feature.duoSlotCreating); // режим создания снят
            Assert.Equal(new[] { false }, view.DuoCreateModeCalls);
            var duo = feature.profiles.Profiles.Single();
            Assert.Equal("Гость", duo.Name);
            Assert.NotNull(feature.duoSlotProfiles[1]);
            Assert.Equal(duo.Id, feature.duoSlotProfiles[1]!.Id);
            Assert.Null(feature.duoSlotProfiles[0]);
            Assert.False(feature.duoSoloAsked[1]); // место сменило состояние — вопрос «войти одному?» снят (T110aa, S21)
            Assert.Equal(1, host.LoginActions.UpdateDuoLoginPanelCalls);
            Assert.Equal(new[] { PreGameScreen.Login }, view.ShowCalls);
            Assert.Equal(before, feature.profiles.CurrentId); // правое место: текущим не становится (T107c2)
            Assert.Null(feature.appliedProfileId);
            Assert.Equal(0, attempt.ResetBodyCalibrationCalls);
            Assert.True(File.Exists(feature.profilesPath));
        }

        /// <summary>«Изменить»: имя и цвет правятся, список в вид, переходов и сброса калибровки нет (S67).</summary>
        [Fact]
        public void EditProfile_ChangesNameAndColorWithoutNavigation()
        {
            var anya = NewProfile("Аня");
            feature.profiles = new ProfileStoreState(new[] { anya }, anya.Id);
            feature.appliedProfileId = anya.Id;

            feature.EditProfile(anya.Id, "Аня Б", "#00FFAA");

            var profile = feature.profiles.Profiles.Single();
            Assert.Equal("Аня Б", profile.Name);
            Assert.Equal("#00FFAA", profile.ColorHex);
            Assert.Equal(anya.Id, feature.profiles.CurrentId); // текущий не менялся
            Assert.Single(view.SetProfilesCalls);
            Assert.Empty(view.ShowCalls); // openLibrary: false — переходов нет
            Assert.Equal(0, attempt.ResetBodyCalibrationCalls);
            Assert.True(File.Exists(feature.profilesPath));
        }

        /// <summary>«Выбрать»: профиль становится текущим, дата использования обновляется, библиотека
        /// открывается заново (S67); мерки входа нет — версии не добавляются (S61).</summary>
        [Fact]
        public void SelectProfile_MakesCurrentAppliesAndOpensMenu()
        {
            var anya = NewProfile("Аня");
            var guest = NewProfile("Гость");
            feature.profiles = new ProfileStoreState(new[] { anya, guest }, anya.Id);
            host.TutorialActions.TutorialDueResult = false;

            feature.SelectProfile(guest.Id);

            Assert.Equal(guest.Id, feature.profiles.CurrentId);
            Assert.True(feature.profiles.Profiles.Single(p => p.Id == guest.Id).LastUsedUtc >= guest.LastUsedUtc);
            Assert.Equal(guest.Id, feature.appliedProfileId);
            Assert.Equal(1, attempt.ResetBodyCalibrationCalls); // смена текущего сбрасывает калибровку (S67)
            Assert.Equal(1, host.LoginActions.LoginMeasuresCalls);
            Assert.Equal(1, host.TutorialActions.TutorialDueCalls);
            Assert.Equal(new[] { PreGameScreen.Menu }, view.ShowCalls);
            Assert.Single(view.SetProfilesCalls);
            Assert.Equal(2, feature.profiles.Profiles.Count); // состав не менялся
        }

        /// <summary>«Удалить»: история удаляется вместе с профилем, профиль исчезает, состав и шапка
        /// обновляются без перехода (S67, trial-history S4).</summary>
        [Fact]
        public void DeleteProfile_RemovesProfileAndDeletesHistory()
        {
            var anya = NewProfile("Аня");
            var guest = NewProfile("Гость");
            feature.profiles = new ProfileStoreState(new[] { anya, guest }, anya.Id);

            feature.DeleteProfile(guest.Id);

            Assert.Equal(new[] { guest.Id }, host.HistoryActions.DeleteHistoryFileCalls);
            Assert.Equal(new[] { anya }, feature.profiles.Profiles);
            Assert.Equal(anya.Id, feature.profiles.CurrentId); // текущий не менялся
            Assert.Single(view.SetProfilesCalls);
            Assert.Empty(view.ShowCalls);
            Assert.True(File.Exists(feature.profilesPath));
        }

        /// <summary>«Назад» на экране профиля без перезаписи мерок: возврат на экран, откуда открыты
        /// профили, режимы мест входа вдвоём сняты (S67, T107c2, T107c3).</summary>
        [Fact]
        public void CloseProfiles_ReturnsToReturnScreenAndClearsDuoState()
        {
            view.ProfileReturnScreen = PreGameScreen.Records;
            feature.duoSlotChoosing = 0;
            feature.duoSlotCreating = 1;

            feature.CloseProfiles();

            Assert.Null(feature.remeasureProfileId);
            Assert.Null(feature.duoSlotChoosing);
            Assert.Null(feature.duoSlotCreating);
            Assert.Equal(new[] { false }, view.DuoCreateModeCalls);
            Assert.Equal(new[] { PreGameScreen.Records }, view.ShowCalls); // preGame.ProfileReturnScreen
            Assert.Equal(0, host.LoginActions.UpdateDuoLoginPanelCalls);
        }

        /// <summary>«Отмена» перезаписи мерок: возврат на экран профиля без записи (S67).</summary>
        [Fact]
        public void CloseProfiles_WithRemeasure_ReturnsToProfileScreen()
        {
            view.ProfileReturnScreen = PreGameScreen.Menu;
            feature.remeasureProfileId = "abc";

            feature.CloseProfiles();

            Assert.Null(feature.remeasureProfileId);
            Assert.Equal(new[] { PreGameScreen.Profile }, view.ShowCalls);
        }

        /// <summary>Хранилище не записалось: строка статуса с путём файла, исключение не выходит наружу (S68).</summary>
        [Fact]
        public void SaveProfiles_Failure_ReportsStatus()
        {
            feature.profiles = new ProfileStoreState(new[] { NewProfile("Аня") }, null);
            // Save создаёт каталог сам, поэтому ломается на недопустимом символе пути (S68);
            // путь собирается конкатенацией, чтобы сам тест не валидировал его
            feature.profilesPath = root + Path.DirectorySeparatorChar + "bad|name" + Path.DirectorySeparatorChar + "profiles.json";

            feature.SaveProfiles();

            Assert.Single(card.StatusCalls);
            Assert.Contains("bad|name", card.StatusCalls[0]);
            Assert.False(File.Exists(feature.profilesPath));
        }

        /// <summary>Обучение пора (S80): после входа под профилем открывается обучение, а не меню.</summary>
        [Fact]
        public void ApplyProfiles_TutorialDue_OpensTutorial()
        {
            var anya = NewProfile("Аня");
            feature.profiles = new ProfileStoreState(new[] { anya }, anya.Id);
            host.TutorialActions.TutorialDueResult = true;

            feature.ApplyProfiles(openLibrary: true);

            Assert.Equal(anya.Id, feature.appliedProfileId);
            Assert.Equal(1, host.TutorialActions.OpenTutorialCalls);
            Assert.Empty(view.ShowCalls); // переход в меню не делается: открыт обучение (S80)
        }

        private static UserProfile NewProfile(string name)
        {
            return UserProfile.Create(name, "#7FD3FF", DateTime.UtcNow);
        }

        /// <summary>Записывающая заглушка вида: что фича показала.</summary>
        private sealed class RecordingView : IProfilesView
        {
            public readonly List<ProfileStoreState> SetProfilesCalls = new List<ProfileStoreState>();
            public readonly List<PreGameScreen> ShowCalls = new List<PreGameScreen>();
            public readonly List<bool> DuoCreateModeCalls = new List<bool>();

            public PreGameScreen ProfileReturnScreen { get; set; } = PreGameScreen.Records;

            public void SetProfiles(ProfileStoreState profiles)
            {
                SetProfilesCalls.Add(profiles);
            }

            public void Show(PreGameScreen screen, string? remeasureProfileId = null)
            {
                ShowCalls.Add(screen);
            }

            public void SetLoginDuoCreateMode(bool on)
            {
                DuoCreateModeCalls.Add(on);
            }
        }

        /// <summary>Записывающая заглушка окна: что фича позвала у окна; чужие фичи — заглушки
        /// узких поверхностей (правило 9, T111f5b3).</summary>
        private sealed class RecordingHost : IProfilesHost
        {
            internal readonly ProfilesHistoryStub HistoryActions = new ProfilesHistoryStub();
            internal readonly ProfilesLoginStub LoginActions = new ProfilesLoginStub();
            internal readonly ProfilesTutorialStub TutorialActions = new ProfilesTutorialStub();

            // Поверхности хода танца и карточки — заглушки ProfilesAttemptStub и ProfilesCardStub ниже.
            public int ApplyKnownBuildsCalls;

            public void ApplyKnownBuilds()
            {
                ApplyKnownBuildsCalls++;
            }
        }

        /// <summary>Заглушка фичи карточки записи (правило 9, T111f5b3-2): профили зовут строку
        /// состояния карточки на прежнем месте.</summary>
        private sealed class ProfilesCardStub : IRecordCardActions
        {
            public readonly List<string> StatusCalls = new List<string>();

            public void SetStatus(string text)
            {
                StatusCalls.Add(text);
            }

            public void BackToLibrary() { }

            public RecordEntry? TitleEntry(string seq) => null;
        }

        /// <summary>Заглушка фичи хода танца (правило 9, T111f5b3-2): профили зовут сброс
        /// калибровки тела на прежнем месте.</summary>
        private sealed class ProfilesAttemptStub : IAttemptActions
        {
            public int ResetBodyCalibrationCalls;

            public bool CarrierHalted => false;
            public void Hold() { }
            public void ResetForNewRecord() { }
            public void LeaveToPreGame() { }
            public void BeginPreview() { }
            public void PreviewEnded() { }
            public void ResumeOrHold(bool resume) { }
            public bool HoldAtZero(bool previewScreenOpen) => false;
            public bool ApplyStepToCarrier() => false;
            public void UpdatePlayButton() { }
            public void StartAttempt() { }
            public void HideFinalOverlay() { }
            public void RecomputeStopPoseIntervals() { }
            public IReadOnlyList<(double FromSec, double ToSec)> StopPoseIntervals => Array.Empty<(double FromSec, double ToSec)>(); // T111f8c
            public void SetStopPoseIntervals(IReadOnlyList<(double FromSec, double ToSec)> intervals) { }
            public void RestartFromZero() { }
            public void ClosePauseCameraScreens() { }
            public void ResetBodyCalibration() => ResetBodyCalibrationCalls++;
        }

        /// <summary>Заглушка фичи истории (правило 9, T111f5b3).</summary>
        internal sealed class ProfilesHistoryStub : IHistoryActions
        {
            public int EnsureHistoryCalls;
            public readonly List<string> DeleteHistoryFileCalls = new List<string>();

            public void EnsureHistory() => EnsureHistoryCalls++;

            public void DeleteHistoryFile(string profileId) => DeleteHistoryFileCalls.Add(profileId);

            public void AppendAttemptsForAll(bool done, double sec) { }

            public string HistoryPath(string profileId) => string.Empty;

            public void CatalogHistoryFields(out string style, out string level, out string typeNo, out string title)
            { style = ""; level = ""; typeNo = ""; title = ""; }
        }

        /// <summary>Заглушка фичи входа (правило 9, T111f5b3).</summary>
        internal sealed class ProfilesLoginStub : ILoginActions
        {
            public int UpdateDuoLoginPanelCalls;
            public int LoginMeasuresCalls;
            public BodyMeasures? LoginMeasuresResult;

            public void UpdateDuoLoginPanel() => UpdateDuoLoginPanelCalls++;

            public BodyMeasures? LoginMeasures()
            {
                LoginMeasuresCalls++;
                return LoginMeasuresResult;
            }

            public double ProfileLegM() => 0.9;

            public void ShowPreGame(bool on) { }
        }

        /// <summary>Заглушка фичи обучения (правило 9, T111f5b3).</summary>
        internal sealed class ProfilesTutorialStub : ITutorialActions
        {
            public int TutorialDueCalls;
            public bool TutorialDueResult;
            public int OpenTutorialCalls;

            public bool TutorialDue()
            {
                TutorialDueCalls++;
                return TutorialDueResult;
            }

            public void OpenTutorial() => OpenTutorialCalls++;
        }
    }
}
