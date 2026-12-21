// MainWindow.Advisor.cs — пересылки области «история, рекомендации и советчик» в фичу
// HistoryFeature (T111f5c, specs/player/trial-architecture.md, шаблон выноса фичи). Тела
// методов и поля области переехали в Features/HistoryFeature.cs слово в слово. Здесь
// остались: свойство создания фичи, пересылки для вызывающих из других областей окна и
// из проверок (Regression/, Shots/), явные реализации поверхности окна IHistoryHost —
// члены окна живут в файлах других областей и остаются приватными, поэтому реализация явная.
using System.Collections.Generic;
using System.Windows;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window, IHistoryHost
    {
        /// <summary>Фича истории попыток, рекомендаций и советчика: создаётся при первом
        /// обращении к области (T111f5c).</summary>
        private HistoryFeature historyFeature => _historyFeature ??= new HistoryFeature(this, preGame);

        private HistoryFeature? _historyFeature;

        // Пересылки области (T111f5c): тела — в HistoryFeature; пересылки остаются, пока
        // методы зовут другие области окна (конструктор: подписки и создание клиента
        // модели) и проверки (шаблон выноса фичи, п. 5).
        private void AdvisorDebug(string line) => historyFeature.AdvisorDebug(line);

        private void OnPreGameScreenShown(PreGameScreen screen) => historyFeature.OnPreGameScreenShown(screen);

        private void AdvisorOnSectionShown() => historyFeature.AdvisorOnSectionShown();

        private void AdvisorOpenAndAsk() => historyFeature.AdvisorOpenAndAsk();

        private static string AdvisorFailNote(string reason) => HistoryFeature.AdvisorFailNote(reason);

        private DanceRef? FindDanceRef(string seq) => historyFeature.FindDanceRef(seq);

        // Пересылки полей области, которые зовут проверки (Regression/PreGameRegression):
        // имена и доступность прежние (шаблон выноса фичи, п. 2 и п. 5).
        private List<DanceRef>? danceRefs => historyFeature.danceRefs;

        private bool advisorEverOpened => historyFeature.advisorEverOpened;

        private HistoryFeature.AdvisorAskOutcome? advisorLast { get => historyFeature.advisorLast; set => historyFeature.advisorLast = value; }

        // Поверхность окна IHistoryHost: явные реализации ведут к существующим членам окна.
        bool IHistoryHost.AdvisorAutoEnabled => AdvisorAutoEnabled;

        AdvisorClient? IHistoryHost.Advisor => advisor;

        System.Windows.Threading.Dispatcher IHistoryHost.Dispatcher => Dispatcher;

        void IHistoryHost.SayDebug(string line) => SayDebug(line);

        bool IHistoryHost.SceneSetupActive => sceneSetupActive;

        void IHistoryHost.AbandonSceneSetup() => AbandonSceneSetup();

        bool IHistoryHost.SceneCheckActive { get => sceneCheckActive; set => sceneCheckActive = value; }

        double IHistoryHost.SceneCheckDoneUntil { get => sceneCheckDoneUntil; set => sceneCheckDoneUntil = value; }

        List<RecordEntry> IHistoryHost.Catalog => catalog;

        string IHistoryHost.ProfilesPath => profilesPath;

        ProfileStoreState IHistoryHost.Profiles => profiles;

        CanonicalTrack? IHistoryHost.Track => track;

        UiMode IHistoryHost.UiMode => uiMode;

        bool IHistoryHost.AttemptOpen { get => attemptOpen; set => attemptOpen = value; }

        TrialScore? IHistoryHost.LastScore => lastScore;

        double IHistoryHost.CoverageSum => coverageSum;

        int IHistoryHost.CoverageCount => coverageCount;

        bool IHistoryHost.DuoAttemptOn() => DuoAttemptOn();

        IRecordCardDuoRun[] IHistoryHost.DuoPlayers => duoPlayersForward; // те же кешированные адаптеры, что у карточки (T111f5b2)

        RecordEntry? IHistoryHost.TitleEntry(string seq) => TitleEntry(seq);

        Options IHistoryHost.Opts => opts;

        double IHistoryHost.SpeedFactor => speedFactor;
    }
}
