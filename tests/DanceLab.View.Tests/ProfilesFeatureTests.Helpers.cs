// T111f5b: безоконная проверка фичи профилей (specs/player/architecture.md, раздел «Фичи»,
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
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class ProfilesFeatureTests : IDisposable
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

            // --- состояние попытки (T112a4-a): чтения — поля заглушки, журнала нет ---
            public bool AttemptOpenValue;
            public AttemptScore? LastScoreValue { get; set; }
            public double CoverageSumValue { get; set; }
            public int CoverageCountValue { get; set; }

            public bool AttemptOpen => AttemptOpenValue;
            public AttemptScore? LastScore => LastScoreValue;
            public double CoverageSum => CoverageSumValue;
            public int CoverageCount => CoverageCountValue;
            public void CloseAttempt() => AttemptOpenValue = false;
            public void ResetAttemptState() { }
            public GhostLengths SetAttemptTrack(CanonicalTrack track) => GhostLengths.FromLeg(track.LegLengthM);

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

            public void AppendPreviewAttempt(AttemptRecord attempt) { }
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
