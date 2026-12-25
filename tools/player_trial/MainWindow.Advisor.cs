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
        /// обращении к области (T111f5c); чужие фичи переданы ленивыми свойствами окна, как
        /// у настройки и проверки (правило 9, T111f5b3).</summary>
        internal HistoryFeature historyFeature => _historyFeature ??= new HistoryFeature(this, preGame, sceneSetupFeature, sceneCheckFeature, () => recordCard); // internal: читатели напрямую (T111f8mw7)

        private HistoryFeature? _historyFeature;

        // Пересылки области (T111f5c): тела — в HistoryFeature; пересылки остаются, пока
        // методы зовут другие области окна (конструктор: подписки и создание клиента
        // модели) и проверки (шаблон выноса фичи, п. 5).
        internal void AdvisorDebug(string line) => historyFeature.AdvisorDebug(line); // internal: WindowCommandInput (T111f8mw2)

        private void OnPreGameScreenShown(PreGameScreen screen) => historyFeature.OnPreGameScreenShown(screen);

        private void AdvisorOnSectionShown() => historyFeature.AdvisorOnSectionShown();

        internal void AdvisorOpenAndAsk() => historyFeature.AdvisorOpenAndAsk(); // internal: Regression/PreGameHistoryTailRegression (T111f8sr)

        internal static string AdvisorFailNote(string reason) => HistoryFeature.AdvisorFailNote(reason); // internal: Regression/PreGameDemoHistoryRegression (T111f8sr)

        internal DanceRef? FindDanceRef(string seq) => historyFeature.FindDanceRef(seq); // internal: Regression/PreGameDemoHistoryRegression (T111f8sr)

        // Пересылки полей области, которые зовут проверки (Regression/PreGameRegression):
        // имена и доступность прежние (шаблон выноса фичи, п. 2 и п. 5).
        internal List<DanceRef>? danceRefs => historyFeature.danceRefs; // internal: Regression/PreGameDemoHistoryRegression, PreGameHistoryTailRegression (T111f8sr)

        internal bool advisorEverOpened => historyFeature.advisorEverOpened; // internal: Regression/PreGameDemoHistoryRegression (T111f8sr)

        internal HistoryFeature.AdvisorAskOutcome? advisorLast { get => historyFeature.advisorLast; set => historyFeature.advisorLast = value; } // internal: Regression/PreGameDemoHistoryRegression, PreGameHistoryTailRegression (T111f8sr)

        // Поверхность окна IHistoryHost: явные реализации ведут к существующим членам окна.
        bool IHistoryHost.AdvisorAutoEnabled => AdvisorAutoEnabled;

        AdvisorClient? IHistoryHost.Advisor => advisor;

        System.Windows.Threading.Dispatcher IHistoryHost.Dispatcher => Dispatcher;

        void IHistoryHost.SayDebug(string line) => SayDebug(line);

        List<RecordEntry> IHistoryHost.Catalog => catalog;

        string IHistoryHost.ProfilesPath => Profiles.profilesPath;

        ProfileStoreState IHistoryHost.Profiles => profiles;

        CanonicalTrack? IHistoryHost.Track => track;

        UiMode IHistoryHost.UiMode => settingsState.UiMode;

        bool IHistoryHost.AttemptOpen { get => attemptOpen; set => attemptOpen = value; }

        TrialScore? IHistoryHost.LastScore => lastScore;

        double IHistoryHost.CoverageSum => soloBody.CoverageSum;

        int IHistoryHost.CoverageCount => soloBody.CoverageCount;

        bool IHistoryHost.DuoAttemptOn() => DuoAttemptOn();

        IRecordCardDuoRun[] IHistoryHost.DuoPlayers => duoPlayersForward; // те же кешированные адаптеры, что у карточки (T111f5b2)

        Options IHistoryHost.Opts => opts;

        double IHistoryHost.SpeedFactor => speedFactor;

        // --- T111f8mw: члены перенесены сюда из MainWindow.cs по основному месту использования, текст без изменений ---
        internal TrialScore? lastScore { get => soloBody.LastScore; set => soloBody.LastScore = value; } // internal: Regression/PreGameHistoryAttemptsRegression, PreGameDemoHistoryRegression (T111f8sr)
        /// <summary>Попытка в ходу (specs/player/trial-history.md, раздел 2, T103c): поднимается на
        /// первом оценённом кадре (где копится coverageSum); гасится после каждой записи в историю,
        /// в RestartFromZero и при загрузке записи. Состояние одного игрока — soloBody (T107d).</summary>
        internal bool attemptOpen { get => soloBody.AttemptOpen; set => soloBody.AttemptOpen = value; } // internal: Regression/PreGameHistoryAttemptsRegression, PreGameDemoHistoryRegression (T111f8sr)
        /// <summary>Модель советов запускается сама только в обычной игре: в состояниях снимков
        /// (--game-state) и в регрессиях раздел показывает шаблонную фразу без запуска модели
        /// (trial-history, S12, T103d2b); в регрессии pregame модель включает явный шаг
        /// --live-advisor (AdvisorOpenAndAsk напрямую).</summary>
        private bool AdvisorAutoEnabled => opts.GameState == null && opts.Regress == null;
    }
}
