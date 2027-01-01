// MainWindow.Advisor.cs — пересылки области «история, рекомендации и советчик» в фичу
// HistoryFeature (T111f5c, specs/player/architecture.md, шаблон выноса фичи). Тела
// методов и поля области переехали в Features/HistoryFeature.cs слово в слово. Здесь
// остались: свойство создания фичи, пересылки для вызывающих из других областей окна и
// из проверок (Regression/, Shots/), явные реализации поверхностей окна IHistoryHost и INextUpAdvisorHost —
// члены окна живут в файлах других областей и остаются приватными, поэтому реализация явная.
// Советчик (T112s-b8): окно зовёт его напрямую через единственного владельца — свойство
// Advisor фичи; состояние советчика (advisorEverOpened/advisorLast) — в NextUpAdvisor,
// историю и танцы каталога окно передаёт из полей фичи параметрами.
using System.Collections.Generic;
using System.Windows;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    internal sealed partial class MainWindow : Window, IHistoryHost, INextUpAdvisorHost
    {
        /// <summary>Фича истории попыток, рекомендаций и советчика: создаётся при первом
        /// обращении к области (T111f5c); чужие фичи переданы ленивыми свойствами окна, как
        /// у настройки и проверки (правило 9, T111f5b3).</summary>
        internal HistoryFeature historyFeature => _historyFeature ??= new HistoryFeature(this, preGame, sceneSetupFeature, sceneCheckFeature, () => attemptFeature, () => recordCard, this, Clock); // internal: читатели напрямую (T111f8mw7), часы окна (T112s-a9)

        private HistoryFeature? _historyFeature;

        // Пересылки области (T111f5c): тела — в HistoryFeature и NextUpAdvisor; пересылки
        // остаются, пока методы зовут другие области окна (конструктор: подписки и создание
        // клиента модели) и проверки (шаблон выноса фичи, п. 5). Методы советчика окно зовёт
        // напрямую через свойство Advisor фичи (T112s-b8), данные — из полей фичи.
        internal void AdvisorDebug(string line) => historyFeature.Advisor.AdvisorDebug(line); // internal: WindowCommandInput (T111f8mw2)

        private void OnPreGameScreenShown(PreGameScreen screen)
        {
            coordinator.WindowMoved(); // строка перехода, если экран сменился вне действия строки (T111f6b)
            historyFeature.OnPreGameScreenShown(screen);
        }

        private void AdvisorOnSectionShown() => historyFeature.Advisor.AdvisorOnSectionShown(historyFeature.history, historyFeature.danceRefs, historyFeature.FindDanceRef);

        internal void AdvisorOpenAndAsk() => historyFeature.Advisor.AdvisorOpenAndAsk(historyFeature.history, historyFeature.danceRefs, historyFeature.FindDanceRef); // internal: Regression/PreGameHistoryTailRegression (T111f8sr)


        internal DanceRef? FindDanceRef(string seq) => historyFeature.FindDanceRef(seq); // internal: Regression/PreGameDemoHistoryRegression (T111f8sr)

        // Пересылки полей области, которые зовут проверки (Regression/PreGameRegression):
        // танцы каталога — поле фичи, состояние советчика — поля советчика (T112s-b8);
        // имена и доступность прежние (шаблон выноса фичи, п. 2 и п. 5).
        internal List<DanceRef>? danceRefs => historyFeature.danceRefs; // internal: Regression/PreGameDemoHistoryRegression, PreGameHistoryTailRegression (T111f8sr)

        internal bool advisorEverOpened => historyFeature.Advisor.advisorEverOpened; // internal: Regression/PreGameDemoHistoryRegression (T111f8sr)

        internal NextUpAdvisor.AdvisorAskOutcome? advisorLast { get => historyFeature.Advisor.advisorLast; set => historyFeature.Advisor.advisorLast = value; } // internal: Regression/PreGameDemoHistoryRegression, PreGameHistoryTailRegression (T111f8sr)

        // Поверхности окна IHistoryHost и INextUpAdvisorHost: явные реализации ведут
        // к существующим членам окна.
        bool INextUpAdvisorHost.AdvisorAutoEnabled => AdvisorAutoEnabled;

        AdvisorClient? INextUpAdvisorHost.Advisor => advisor;

        void INextUpAdvisorHost.RunOnUi(System.Action action) // тот же порядок, что был в NextUpAdvisor.AdvisorDebug (T112s-c6i): проверка доступа, прямой вызов или InvokeAsync
        {
            if (Dispatcher.CheckAccess())
            {
                action();
            }
            else
            {
                Dispatcher.InvokeAsync(action);
            }
        }

        void IHistoryHost.SayDebug(string line) => SayDebug(line);

        void INextUpAdvisorHost.SayDebug(string line) => ((IHistoryHost)this).SayDebug(line);

        List<RecordEntry> IHistoryHost.Catalog => catalog;

        string IHistoryHost.ProfilesPath => Profiles.profilesPath;

        ProfileStoreState IHistoryHost.Profiles => profiles;

        CanonicalTrack? IHistoryHost.Track => track;

        UiMode IHistoryHost.UiMode => settingsState.UiMode;

        bool IHistoryHost.DuoAttemptOn() => DuoAttemptOn();

        IRecordCardDuoRun[] IHistoryHost.DuoPlayers => duoPlayersForward; // те же кешированные адаптеры, что у карточки (T111f5b2)

        Options IHistoryHost.Opts => opts;

        double IHistoryHost.SpeedFactor => speedFactor;

        // --- T111f8mw: члены перенесены сюда из MainWindow.cs по основному месту использования, текст без изменений ---
        internal AttemptScore? lastScore { get => soloBody.LastScore; set => soloBody.LastScore = value; } // internal: Regression/PreGameHistoryAttemptsRegression, PreGameDemoHistoryRegression (T111f8sr)
        /// <summary>Попытка в ходу (specs/player/history.md, раздел 2, T103c): поднимается на
        /// первом оценённом кадре (где копится coverageSum); гасится после каждой записи в историю,
        /// в RestartFromZero и при загрузке записи. Состояние одного игрока — soloBody (T107d).</summary>
        internal bool attemptOpen { get => soloBody.AttemptOpen; set => soloBody.AttemptOpen = value; } // internal: Regression/PreGameHistoryAttemptsRegression, PreGameDemoHistoryRegression (T111f8sr)
        /// <summary>Модель советов запускается сама только в обычной игре: в состояниях снимков
        /// (--game-state) и в регрессиях раздел показывает шаблонную фразу без запуска модели
        /// (history, S12, T103d2b); в регрессии pregame модель включает явный шаг
        /// --live-advisor (AdvisorOpenAndAsk напрямую).</summary>
        private bool AdvisorAutoEnabled => opts.GameState == null && opts.Regress == null;
    }
}
