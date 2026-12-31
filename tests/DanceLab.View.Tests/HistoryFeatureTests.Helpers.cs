// T111f5c: безоконная проверка фичи «история попыток, рекомендации и советчик»
// (specs/player/architecture.md, раздел «Фичи», «Шаблон выноса фичи», п. 6): фича с
// подставными поверхностями — записывающие заглушки IHistoryView и IHistoryHost; после метода
// фичи заглушки записали ожидаемые вызовы вида и окна с ожидаемыми аргументами, состояние
// фичи изменилось как в сегодняшнем коде, файл истории пишется и читается во временном
// каталоге. Методы, работающие с моделью советчика по сети и таймерами, без окна не
// проверяются: AdvisorAskAsync (запрос к модели и применение ответа), AdvisorOpenAndAsk после
// ранних возвратов (запуск процесса модели), AdvisorOnSectionShown при включённом
// авто-советчике. Окно и WPF-видео не создаются; Dispatcher подставляется заглушкой.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Threading;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Записывающая заглушка вида: ровно вызовы, которые фича делает сегодня.</summary>
    internal sealed class StubHistoryView : IHistoryView
    {
        public List<string> Calls { get; } = new List<string>();

        public List<IReadOnlyList<AttemptRecord>> SetHistoryArgs { get; } = new List<IReadOnlyList<AttemptRecord>>();

        public List<(IReadOnlyList<Recommendation> Picks, IReadOnlyList<DanceRef> Refs)> SetRecommendationsArgs { get; }
            = new List<(IReadOnlyList<Recommendation>, IReadOnlyList<DanceRef>)>();

        public List<(string Main, string? Note)> SetAdviceArgs { get; } = new List<(string, string?)>();

        public bool RecommendVisibleValue;

        public void SetHistory(IReadOnlyList<AttemptRecord> attempts)
        {
            SetHistoryArgs.Add(attempts);
            Calls.Add("SetHistory " + attempts.Count);
        }

        public void SetRecommendations(IReadOnlyList<Recommendation> picks, IReadOnlyList<DanceRef> catalogRef)
        {
            SetRecommendationsArgs.Add((picks, catalogRef));
            Calls.Add("SetRecommendations " + picks.Count);
        }

        public void SetAdvice(string main, string? note)
        {
            SetAdviceArgs.Add((main, note));
            Calls.Add("SetAdvice " + main);
        }

        public void SetSceneCheckOverTolerance(bool overTolerance) => Calls.Add("SetSceneCheckOverTolerance " + overTolerance);

        public bool RecommendVisible => RecommendVisibleValue;
    }

    /// <summary>Записывающая заглушка окна: члены IHistoryHost и INextUpAdvisorHost
    /// с их аргументами; общее состояние приложения — простые поля, файл истории —
    /// во временном каталоге.</summary>
    internal sealed class StubHistoryHost : IHistoryHost, INextUpAdvisorHost
    {
        public List<string> Calls { get; } = new List<string>();

        // общее состояние приложения
        public Options OptsValue = new Options(); // Seq по умолчанию: gLO_sBM_cAll_d14_mLO5_ch02
        public UiMode UiModeValue = UiMode.Debug;
        public ProfileStoreState ProfilesValue = ProfileStoreState.Empty;
        public List<RecordEntry> CatalogValue = new List<RecordEntry>();
        public string ProfilesPathValue;
        public CanonicalTrack? TrackValue;
        public double SpeedFactorValue = 1.0;
        public bool AdvisorAutoEnabledValue;
        public AdvisorClient? AdvisorValue = null;
        public bool DuoAttemptOnValue;
        public StubHistoryDuoRun[] DuoPlayersValue = { new StubHistoryDuoRun(), new StubHistoryDuoRun() };
        public Dispatcher DispatcherValue = Dispatcher.CurrentDispatcher;

        public StubHistoryHost(string tempRoot) => ProfilesPathValue = Path.Combine(tempRoot, "profiles.json");

        public string TempHistoryDir => Path.Combine(Path.GetDirectoryName(ProfilesPathValue)!, "history");

        public string HistoryFile(string profileId) => Path.Combine(TempHistoryDir, profileId + ".jsonl");

        public void SayDebug(string line) => Calls.Add("SayDebug " + line);

        public bool DuoAttemptOn() => DuoAttemptOnValue;
        // Поверхность карточки записи — заглушка StubHistoryCard ниже.

        // --- Общее состояние приложения (живёт в окне) ---
        public Options Opts => OptsValue;
        public UiMode UiMode => UiModeValue;
        public ProfileStoreState Profiles => ProfilesValue;
        public List<RecordEntry> Catalog => CatalogValue;
        public string ProfilesPath => ProfilesPathValue;
        public CanonicalTrack? Track => TrackValue;
        public double SpeedFactor => SpeedFactorValue;
        public bool AdvisorAutoEnabled => AdvisorAutoEnabledValue;
        public AdvisorClient? Advisor => AdvisorValue;
        public IRecordCardDuoRun[] DuoPlayers => DuoPlayersValue;
        public Dispatcher Dispatcher => DispatcherValue;
    }

    /// <summary>Заглушка фичи настройки сцены (правило 9, T111f5b3): признак «настройка идёт»
    /// и запись вызова выхода без сохранения.</summary>
    internal sealed class StubHistorySceneSetupActions : ISceneSetupActions
    {
        public List<string> Calls { get; } = new List<string>();

        public bool SceneSetupActiveValue;

        public bool SceneSetupActive => SceneSetupActiveValue;

        public void AbandonSceneSetup() => Calls.Add("AbandonSceneSetup");
    }

    /// <summary>Заглушка фичи быстрой проверки сцены (правило 9, T111f5b3): признаки проверки
    /// и итога — простые поля.</summary>
    internal sealed class StubHistorySceneCheckActions : ISceneCheckActions
    {
        public bool SceneCheckActive { get; set; }

        public double SceneCheckDoneUntil { get; set; }

        public void SaveScene()
        {
        }

        public void OpenSceneCheckAfterLogin()
        {
        }

        public void CalibrateSceneFromRitual(DanceLab.Capture.SceneInfo? frameScene)
        {
        }
    }

    /// <summary>Заглушка игрока пары (T111f5b2): поверхность IRecordCardDuoRun вместо вложенного
    /// типа окна PlayerRun.</summary>
    internal sealed class StubHistoryDuoRun : IRecordCardDuoRun
    {
        public string? ProfileId { get; set; }

        public bool AttemptOpen { get; set; }

        public AttemptScore? LastScore { get; set; }

        public double CoverageSum { get; set; }

        public int CoverageCount { get; set; }
    }

    /// <summary>Заглушка фичи попытки для фичи истории (T112a4-a): состояние попытки — простые
    /// поля, CloseAttempt гасит попытку и пишет вызов в журнал.</summary>
    internal sealed class StubHistoryAttempt : IAttemptActions
    {
        public List<string> Calls { get; } = new List<string>();
        public bool AttemptOpenValue;
        public AttemptScore? LastScoreValue;
        public double CoverageSumValue;
        public int CoverageCountValue;

        public bool AttemptOpen => AttemptOpenValue;
        public AttemptScore? LastScore => LastScoreValue;
        public double CoverageSum => CoverageSumValue;
        public int CoverageCount => CoverageCountValue;
        public void CloseAttempt() { AttemptOpenValue = false; Calls.Add("CloseAttempt"); }
        public void ResetAttemptState() => Calls.Add("ResetAttemptState");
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
        public IReadOnlyList<(double FromSec, double ToSec)> StopPoseIntervals => Array.Empty<(double FromSec, double ToSec)>();
        public void SetStopPoseIntervals(IReadOnlyList<(double FromSec, double ToSec)> intervals) { }
        public void RestartFromZero() { }
        public void ClosePauseCameraScreens() { }
        public void ResetBodyCalibration() { }
    }

    /// <summary>Заглушка фичи карточки записи (правило 9, T111f5b3-2): запись для заголовка
    /// строки истории.</summary>
    internal sealed class StubHistoryCard : IRecordCardActions
    {
        public RecordEntry? TitleEntryValue;

        public void SetStatus(string text) { }

        public void BackToLibrary() { }

        public RecordEntry? TitleEntry(string seq) => TitleEntryValue;
    }

    /// <summary>Фича «история попыток, рекомендации и советчик» без окна (T111f5c): запись и
    /// чтение истории профиля, пересчёт вариантов, названия карточки танца.</summary>
    public partial class HistoryFeatureTests : IDisposable
    {
        private readonly string root;
        private readonly StubHistoryView view;
        private readonly StubHistoryHost host;
        private readonly StubHistorySceneSetupActions sceneSetup;
        private readonly StubHistorySceneCheckActions sceneCheck;
        private readonly StubHistoryCard card;
        private readonly StubHistoryAttempt attempt;
        private readonly HistoryFeature feature;

        public HistoryFeatureTests()
        {
            root = Path.Combine(Path.GetTempPath(), "history-feature-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            view = new StubHistoryView();
            host = new StubHistoryHost(root);
            sceneSetup = new StubHistorySceneSetupActions();
            sceneCheck = new StubHistorySceneCheckActions();
            card = new StubHistoryCard();
            attempt = new StubHistoryAttempt();
            feature = new HistoryFeature(host, view, sceneSetup, sceneCheck, () => attempt, () => card, host); // правило 9, T111f5b3 (+ T111f5b3-2)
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

        private static AttemptRecord Attempt(double sec = 60.0, bool done = true)
        {
            return new AttemptRecord(DateTime.UtcNow, "gLO_sBM_cAll_d14_mLO5_ch02", "LO", "basic", string.Empty,
                string.Empty, 0.5, 1, 0.6, sec, 1.0, done);
        }

        /// <summary>Профиль делается текущим; возвращает его идентификатор — им назван файл
        /// истории (HistoryPath по id профиля, specs/player/history.md, раздел 1).</summary>
        private string SetCurrentProfile(string name)
        {
            var profile = UserProfile.Create(name, "#7FD3FF", DateTime.UtcNow);
            host.ProfilesValue = new ProfileStoreState(new[] { profile }, profile.Id);
            return profile.Id;
        }
    }
}
