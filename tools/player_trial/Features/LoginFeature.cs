// LoginFeature.cs — фича входа: ритуал, места, вход вдвоём (specs/player/trial-architecture.md,
// раздел «Фичи», шаблон выноса, T111f5b). Методы и поля области перенесены из
// MainWindow.Login.cs / MainWindow.Ritual.cs / MainWindow.Duo.cs слово в слово; окно и вид
// общаются с фичей через ILoginHost и ILoginView. Поведение игры не меняется.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.View;
using DanceLab.Voice;
using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;

namespace PlayerTrial
{
    /// <summary>Поверхность показа фичи входа (шаблон выноса, T111f5b, пункт 3): ровно те члены
    /// PreGameChrome, которые перенесённый код входа зовёт сегодня. Реализует вид.</summary>
    internal interface ILoginView
    {
        System.Windows.FrameworkElement Root { get; }
        void RefreshBandFrame();
        void SetRitualScene(CanonicalFrame leader, CanonicalFrame? user, int count, string caption);
        void SetRitual(RitualState state, ProfileMatch match, string hint);
        void Show(PreGameScreen screen, string? remeasureProfileId = null);
        void SetSensor(bool running);
        void SetLoginDuoCreateMode(bool on);
        void SetDuoConfirmOffer(bool on);
        void SetLoginDuo(bool on);
        void SetDuoJoinOffer(bool on);
        PreGameScreen CurrentScreen { get; }
        bool LoginDuoMode { get; }
        void SetRitualSceneDuo(CanonicalFrame leader, CanonicalFrame? left, CanonicalFrame? right, int count, string caption);
        void SetRitualDuo(string heading, string note, string leftLine, double leftProgress01,
            DuoSlotButtons leftButtons, string rightLine, double rightProgress01,
            DuoSlotButtons rightButtons, bool playVisible);
        void SetDuoHeader(bool on, string text);
        void SetPlayersSwitch(bool duo, int playersCount);
        void OpenNewProfileScreen();
        PreGameScreen ProfileReturnScreen { get; }
    }

    /// <summary>Поверхность окна на время переноса (шаблон выноса, T111f5b, пункт 3): общее
    /// состояние приложения и члены окна вне области, которые перенесённый код входа зовёт.
    /// Реализуется окном явной реализацией интерфейса; сужается с каждым шагом.</summary>
    internal interface ILoginHost
    {
        Stage Stage { get; set; }
        RitualState LastRitualState { get; set; }
        Options Opts { get; }
        PlayerSession? Session { get; }
        UiMode UiMode { get; }
        ProfileStoreState Profiles { get; set; }
        CanonicalTrack? Track { get; }
        bool Duo { get; set; }
        int PlayersCount { get; set; }
        PlayerSlots LoginSlots { get; set; }
        RitualTracker Ritual { get; }
        double RitualT { get; set; }
        double LeaderT { get; set; }
        bool RitualFinished { get; set; }
        bool RitualFrozen { get; set; }
        DateTime RitualLastTickUtc { get; set; }
        ProfileMatch RitualMatch { get; set; }
        BodyMeasures? RitualMeasures { get; set; }
        bool RitualDemo { get; }
        bool RitualDemoStand { get; }
        string? RemeasureProfileId { get; set; }
        double FloorYm { get; }
        double RitualFacingRad { get; set; }
        DanceLab.Core.Scene.Vec3? RitualRootPos { get; set; }
        RitualTracker[] DuoRitual { get; }
        RitualState[] DuoRitualState { get; }
        ProfileMatch[] DuoRitualMatch { get; }
        bool[] DuoRitualFinished { get; }
        UserProfile?[] DuoSlotProfiles { get; }
        bool[] DuoSoloAsked { get; }
        int? DuoSlotChoosing { get; set; }
        int? DuoSlotCreating { get; set; }
        bool DuoConfirmDeclined { get; set; }
        bool DuoLoginDemo { get; }
        int? DuoDemoRightBodyId { get; set; }
        Action<string>? SaySink { get; }
        int LoginDemoPeople { get; }
        System.Windows.Controls.DockPanel PlayRoot { get; }
        RitualLeader RitualLeader { get; }
        int DuoDemoLeftId { get; }
        int DuoDemoRightId { get; }
        ProfileMatch DemoDuoMatch(int side);
        void EnterDuo();
        string DuoHeaderText();
        void FillDemoPlayer(int index, PlayerSide side, UserProfile? profile);
        void ApplyKnownBuilds();
        int? PlayerId { get; }
    }

    /// <summary>Узкая поверхность фичи входа для чужих фич (правило 9 шаблона выноса):
    /// панель входа вдвоём и мерки после ритуала. Реализует LoginFeature; профили зовут
    /// ProfilesFeature (T111f5b3).</summary>
    internal interface ILoginActions
    {
        /// <summary>Обновляет строки мест входа вдвоём (T107c2).</summary>
        void UpdateDuoLoginPanel();

        /// <summary>Мерки входа после ритуала на входе (S61) или null.</summary>
        BodyMeasures? LoginMeasures();

        /// <summary>Калиброванная длина ноги текущего профиля, м (S67; T111f5b3-2).</summary>
        double ProfileLegM();

        /// <summary>Показ экранов до игры или игрового экрана (S13; T111f5b3-2).</summary>
        void ShowPreGame(bool on);
    }

    /// <summary>Фича входа (T111f5b): состояние и методы области «вход» — ритуал, места,
    /// вход вдвоём; демо-вход. Показ — через ILoginView, общее состояние окна — через
    /// ILoginHost, чужие фичи — через узкие поверхности из конструктора: ISceneCheckActions
    /// и ленивая IProfilesActions — окно передаёт Func, потому что фича профилей зовёт вход
    /// в ответ (правило 9, T111f5b3).</summary>
    internal sealed class LoginFeature : ILoginActions
    {
        private readonly ILoginHost host;
        private readonly Func<IProfilesActions> profilesFactory; // лениво: профили зовут вход в ответ (T111f5b3)
        private readonly ISceneCheckActions sceneCheck; // открытие проверки и калибровка — владелец SceneCheckFeature

        /// <summary>Фича профилей: resolving в момент вызова, не в конструкторе (T111f5b3).</summary>
        private IProfilesActions Profiles => profilesFactory();

        /// <summary>Меры входа вдвоём: их читают оставшиеся в окне методы входа (EnterDuo, EnterSolo).</summary>
        internal BodyMeasures?[] DuoRitualMeasures => duoRitualMeasures;
        private readonly ILoginView preGame;
        private readonly SessionJournal? journal;

        // --- Состояние области (перенесено из MainWindow.cs, слово в слово) ---
        private double leaderAbsentSec;                             // человека нет, секунды (часы призрака)
        private double ritualDoneT;                                 // часы ритуала в момент завершения
        private readonly BodyMeasures?[] duoRitualMeasures = { null, null };

        /// <summary>Смотрители головы мест входа вдвоём (T110aa, S18): по одному на место,
        /// кивок и покачивание читаются у тела своего места — чужой кивок место не переключает.</summary>
        private readonly HeadAnswerTracker[] duoHead = { new HeadAnswerTracker(), new HeadAnswerTracker() };

        /// <summary>Последние виды мест входа вдвоём (T107c2): строки и кнопки панели можно
        /// пересчитать вне тика (после закрепления профиля, смены режима).</summary>
        private SlotView[] lastDuoViews =
        {
            SlotView.Empty(PlayerSide.Left),
            SlotView.Empty(PlayerSide.Right),
        };

        private readonly Dictionary<int, ReconstructedPose> lastDuoPoses = new Dictionary<int, ReconstructedPose>();

        private double lastDuoFloor;

        private double duoLeaderAbsentSec;                          // на входе вдвоём: людей нет, секунды

        /// <summary>Приветствие узнанного держится столько секунд часов ритуала, затем вход выполняется сам (S60).</summary>
        private const double GreetHoldSec = 2.0;

        /// <summary>Через сколько секунд после таймаута ритуал начинается сам (S111, на глаз).</summary>
        private const double RitualRestartSec = 1.5;

        /// <summary>Подсказка после таймаута ритуала (S111, T109s).</summary>
        private const string RitualRestartHint = "Встаньте в кадр и повторите";

        public LoginFeature(ILoginHost host, ILoginView preGame, SessionJournal? journal,
            Func<IProfilesActions> profiles, ISceneCheckActions sceneCheck)
        {
            this.host = host;
            this.preGame = preGame;
            this.journal = journal;
            this.profilesFactory = profiles;
            this.sceneCheck = sceneCheck;
        }

        // --- Явная реализация узкой поверхности для чужих фич (правило 9, T111f5b3): методы
        // остаются internal, члены поверхности ведут к ним. ---
        void ILoginActions.UpdateDuoLoginPanel() => UpdateDuoLoginPanel();

        BodyMeasures? ILoginActions.LoginMeasures() => LoginMeasures();

        double ILoginActions.ProfileLegM() => ProfileLegM();

        void ILoginActions.ShowPreGame(bool on) => ShowPreGame(on);

        // --- Общее состояние окна: читается и пишется через ILoginHost (шаблон выноса, пункт 3) ---
        private Stage stage { get => host.Stage; set => host.Stage = value; }
        private RitualState lastRitualState { get => host.LastRitualState; set => host.LastRitualState = value; }
        private PlayerSession? session => host.Session;
        private UiMode uiMode => host.UiMode;
        private Options opts => host.Opts;
        private ProfileStoreState profiles { get => host.Profiles; set => host.Profiles = value; }
        private CanonicalTrack? track => host.Track;
        private bool duo { get => host.Duo; set => host.Duo = value; }
        private int playersCount { get => host.PlayersCount; set => host.PlayersCount = value; }
        private PlayerSlots loginSlots { get => host.LoginSlots; set => host.LoginSlots = value; }
        private RitualTracker ritual => host.Ritual;
        private double ritualT { get => host.RitualT; set => host.RitualT = value; }
        private double leaderT { get => host.LeaderT; set => host.LeaderT = value; }
        private bool ritualFinished { get => host.RitualFinished; set => host.RitualFinished = value; }
        private bool ritualFrozen { get => host.RitualFrozen; set => host.RitualFrozen = value; }
        private DateTime ritualLastTickUtc { get => host.RitualLastTickUtc; set => host.RitualLastTickUtc = value; }
        private ProfileMatch ritualMatch { get => host.RitualMatch; set => host.RitualMatch = value; }
        private BodyMeasures? ritualMeasures { get => host.RitualMeasures; set => host.RitualMeasures = value; }
        private bool ritualDemo => host.RitualDemo;
        private bool ritualDemoStand => host.RitualDemoStand;
        private string? remeasureProfileId { get => host.RemeasureProfileId; set => host.RemeasureProfileId = value; }
        private double floorYm => host.FloorYm;
        private double ritualFacingRad { get => host.RitualFacingRad; set => host.RitualFacingRad = value; }
        private DanceLab.Core.Scene.Vec3? ritualRootPos { get => host.RitualRootPos; set => host.RitualRootPos = value; }
        private RitualTracker[] duoRitual => host.DuoRitual;
        private RitualState[] duoRitualState => host.DuoRitualState;
        private ProfileMatch[] duoRitualMatch => host.DuoRitualMatch;
        private bool[] duoRitualFinished => host.DuoRitualFinished;
        private UserProfile?[] duoSlotProfiles => host.DuoSlotProfiles;
        private bool[] duoSoloAsked => host.DuoSoloAsked;
        private int? duoSlotChoosing { get => host.DuoSlotChoosing; set => host.DuoSlotChoosing = value; }
        private int? duoSlotCreating { get => host.DuoSlotCreating; set => host.DuoSlotCreating = value; }
        private bool duoConfirmDeclined { get => host.DuoConfirmDeclined; set => host.DuoConfirmDeclined = value; }
        private bool duoLoginDemo => host.DuoLoginDemo;
        private int? duoDemoRightBodyId { get => host.DuoDemoRightBodyId; set => host.DuoDemoRightBodyId = value; }
        private Action<string>? saySink => host.SaySink;
        private int LoginDemoPeople => host.LoginDemoPeople;
        private System.Windows.Controls.DockPanel playRoot => host.PlayRoot;
        private RitualLeader ritualLeader => host.RitualLeader;
        private int DuoDemoLeftId => host.DuoDemoLeftId;
        private int DuoDemoRightId => host.DuoDemoRightId;

        // --- Члены окна, оставшиеся в окне: доступны через ILoginHost ---
        private ProfileMatch DemoDuoMatch(int side) => host.DemoDuoMatch(side);
        private void EnterDuo() => host.EnterDuo();
        private string DuoHeaderText() => host.DuoHeaderText();
        private void FillDemoPlayer(int index, PlayerSide side, UserProfile? profile) => host.FillDemoPlayer(index, side, profile);
        private void OpenProfiles() => Profiles.OpenProfiles();
        private void ApplyProfiles(bool openLibrary) => Profiles.ApplyProfiles(openLibrary);
        private void OpenSceneCheckAfterLogin() => sceneCheck.OpenSceneCheckAfterLogin();
        private void CalibrateSceneFromRitual(SceneInfo? frameScene) => sceneCheck.CalibrateSceneFromRitual(frameScene);

        /// <summary>Ступень окна (specs/player/trial-pre-game.md, S69, T68): экраны до трека вместо игрового экрана.</summary>
        internal void ShowPreGame(bool on)
        {
            stage = on ? Stage.PreGame : Stage.Play; // ступень хранится отдельно: возврат в игру открывает её (S66, T70)
            ApplyStage();
        }

        /// <summary>Видимость ступеней по полю stage (specs/player/trial-pre-game.md, S66, T70).</summary>
        internal void ApplyStage()
        {
            var pre = stage == Stage.PreGame;
            preGame.Root.Visibility = pre ? Visibility.Visible : Visibility.Collapsed;
            playRoot.Visibility = pre ? Visibility.Collapsed : Visibility.Visible;
            if (pre)
            {
                // показ свёрнутого корня (возврат из игры, из отладки F4): SizeChanged не
                // придёт, если размер корня не изменился, — рамка пересчитывается от площади (T110y3d)
                preGame.RefreshBandFrame();
            }
        }

        /// <summary>Экран входа (S58, S59): ритуал начинается заново; remeasureProfileId задан: мерки допишутся в этот профиль.</summary>
        internal void ShowLogin()
        {
            ritual.Reset();
            ritualT = 0;
            leaderT = 0;
            ritualFinished = false;
            ritualFrozen = false;
            ritualMatch = new ProfileMatch(null, 0.0);
            ritualMeasures = null;
            lastRitualState = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
            ritualLastTickUtc = DateTime.MinValue;
            leaderAbsentSec = 0;
            ritualDoneT = 0;
            ResetDuoLogin(); // вход вдвоём начинается с чистого листа (trial-duel, раздел 4, T107c)
            preGame.SetRitualScene(ritualLeader.PoseAt(0), null, 0, string.Empty);
            preGame.SetRitual(lastRitualState, ritualMatch, string.Empty);
            preGame.Show(PreGameScreen.Login, remeasureProfileId);
            preGame.SetSensor(ritualDemo || session != null); // демо и живая сессия: плашки «Сенсор не подключён» нет (T72c)
        }

        /// <summary>Сброс входа вдвоём (trial-duel, раздел 4, T107c): места, счёты, узнавание
        /// мест и закреплённые профили — с чистого листа; экран возвращается в одиночный вид
        /// до первого шага вдвоём.</summary>
        internal void ResetDuoLogin()
        {
            loginSlots = new PlayerSlots();
            duoRitual[0].Reset();
            duoRitual[1].Reset();
            duoRitualState[0] = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
            duoRitualState[1] = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
            duoRitualMatch[0] = new ProfileMatch(null, 0.0);
            duoRitualMatch[1] = new ProfileMatch(null, 0.0);
            duoRitualMeasures[0] = null;
            duoRitualMeasures[1] = null;
            duoRitualFinished[0] = false;
            duoRitualFinished[1] = false;
            duoSlotProfiles[0] = null;
            duoSlotProfiles[1] = null;
            host.ApplyKnownBuilds(); // места сброшены — сложения снова по текущему профилю или правило входа (S131, T131b1)
            duoSlotChoosing = null;
            duoSlotCreating = null;
            duoSoloAsked[0] = false; // вопрос «войти одному?» не переживает сброс входа (T110aa, S21)
            duoSoloAsked[1] = false;
            duoHead[0].Reset(); // смотрители голов мест: база и взводы — с чистого листа (T110aa)
            duoHead[1].Reset();
            preGame.SetLoginDuoCreateMode(false);
            duoLeaderAbsentSec = 0;
            duoConfirmDeclined = false; // отказ не переживает сброс входа (trial-duel-change, T110z1)
            preGame.SetDuoConfirmOffer(false); // вопрос «Играем вдвоём?» скрыт (T110z1)
            preGame.SetLoginDuo(false);
        }

        /// <summary>Тик ритуала: шаг по реальному времени (не больше 0.1 с), только на экране входа
        /// в игре; на входе вдвоём счёт ведут два экземпляра RitualTracker по местам (trial-duel).</summary>
        internal void UpdateRitual()
        {
            if (ritualFrozen || uiMode != UiMode.Game || stage != Stage.PreGame || preGame.CurrentScreen != PreGameScreen.Login)
            {
                return;
            }

            journal?.Reason("счёт ритуала телом игрока"); // дальше — шаг трекеров ритуала (T110ad2, контракт «Явные причины»)
            var now = DateTime.UtcNow;
            var dt = ritualLastTickUtc == DateTime.MinValue ? 0.0 : Math.Min(0.1, (now - ritualLastTickUtc).TotalSeconds);
            ritualLastTickUtc = now;
            if (DuoLoginEngaged())
            {
                StepRitualDuo(dt);
            }
            else
            {
                UpdateLoginMode(dt); // смена режима входа по числу людей (trial-duel, раздел 4, T107c2)
                StepRitual(dt);
            }
        }

        /// <summary>Вход вдвоём активен (trial-duel, раздел 4, T107c, T107c2): живой вход — когда
        /// режим включён (ведут UpdateLoginMode и StepRitualDuo, аргументы запуска ни при чём);
        /// перезапись мерок всегда одиночная, демо-вход вдвоём включают состояния снимков и
        /// регрессия.</summary>
        internal bool DuoLoginEngaged()
        {
            if (remeasureProfileId != null)
            {
                return false;
            }

            if (ritualDemo)
            {
                return duoLoginDemo;
            }

            return preGame.LoginDuoMode;
        }

        /// <summary>Смена режима входа по числу людей (trial-duel, раздел 4, T107c2; дельта
        /// trial-duel-change, T110z1): самопереключения больше нет — при двух и больше в кадре
        /// показывается вопрос «Играем вдвоём?», вход вдвоём начинается только явным «да».
        /// Число людей: в живой игре — число людей кадра сессии; в демо — зацепка
        /// LoginDemoPeople, когда она задана; демо без зацепки метод не ведёт.</summary>
        internal void UpdateLoginMode(double dt)
        {
            if (ritualDemo)
            {
                if (LoginDemoPeople < 0)
                {
                    return; // демо-вход без зацепки ведут состояния снимков и регрессия (T107c2)
                }

                ApplyLoginPeople(LoginDemoPeople); // зацепка проверок: число людей на входе (T110z1, S16)
                return;
            }

            ApplyLoginPeople(session?.Latest?.Users.Count ?? 0);
        }

        /// <summary>Число людей на входе ведёт вопрос и «Войти вдвоём» (trial-duel-change, T110z1):
        /// двое и больше при неоконченном счёте — вопрос, если «нет» ещё не отвечали; режим входа
        /// не меняется (S14). Счёт окончен — «Войти вдвоём» рядом с кнопками результата, как в
        /// Revision 1, вопрос не показывается. Меньше двух — вопрос и «Войти вдвоём» скрыты,
        /// отказ сброшен (S14). Перезапись мерок — вопроса нет.</summary>
        internal void ApplyLoginPeople(int people)
        {
            if (preGame.LoginDuoMode)
            {
                return; // вход вдвоём уже начат: число людей вопрос не ведёт (trial-duel-change, T110z1)
            }

            var soloDone = lastRitualState.Phase == RitualPhase.Done || lastRitualState.Phase == RitualPhase.TimedOut;
            if (people >= 2)
            {
                if (soloDone)
                {
                    preGame.SetDuoJoinOffer(true); // «Войти вдвоём» рядом с кнопками результата
                    preGame.SetDuoConfirmOffer(false); // вопрос не показывается (S1)
                }
                else if (!duoConfirmDeclined)
                {
                    preGame.SetDuoJoinOffer(false);
                    preGame.SetDuoConfirmOffer(remeasureProfileId == null); // вопрос без самопереключения (T110z1)
                }
            }
            else
            {
                duoConfirmDeclined = false; // людей меньше двух: отказ сброшен, вопрос появится снова (S14)
                preGame.SetDuoJoinOffer(false);
                preGame.SetDuoConfirmOffer(false);
            }
        }

        /// <summary>Смена режима входа (trial-duel, раздел 4, T107c2): оба счёта — одиночный и
        /// два парных — начинаются с начала, сцена и блок состояния переключаются целиком
        /// (одиночная сцена и одиночный блок против парных).</summary>
        internal void SwitchLoginMode(bool toDuo)
        {
            ritual.Reset();
            ritualFinished = false;
            ritualMatch = new ProfileMatch(null, 0.0);
            ritualMeasures = null;
            lastRitualState = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
            leaderAbsentSec = 0;
            ritualDoneT = 0;
            ritualT = 0;
            leaderT = 0;
            ResetDuoLogin(); // парные счёты и строки мест — с чистого листа
            duoConfirmDeclined = false; // отказ не переживает смену режима (trial-duel-change, T110z1)
            preGame.SetDuoConfirmOffer(false); // вопрос скрыт в обоих режимах входа (T110z1)
            preGame.SetLoginDuo(toDuo);
            if (!toDuo)
            {
                preGame.SetDuoJoinOffer(false);
            }
        }

        /// <summary>Один шаг ритуала: человек из сенсора (или демо), отслеживатель, часы руководителя, узнавание,
        /// сцена и блок состояния (S58-S63).</summary>
        internal void StepRitual(double dt)
        {
            ritualT += dt;
            ReconstructedPose? pose = null;
            SceneInfo? frameScene = null;
            var hint = string.Empty;
            var floor = ritualDemo ? 0.0 : floorYm;
            if (ritualDemo)
            {
                if (LoginDemoPeople > 1)
                {
                    // зацепка проверок (trial-duel-change, T110z1): двое в демо — как живая ветка
                    // при двух людях (S63): позы нет, счёт одного не идёт, окно зовёт оставить одного
                    hint = "В кадре двое, пусть останется один";
                }
                else
                {
                    pose = ritualDemoStand ? RitualDemo.PoseAt(0.0, ritualLeader) : RitualDemo.PoseAt(leaderT, ritualLeader);
                }
            }
            else
            {
                // нет сессии: причину называет сам экран (заголовок и кнопка «Выбрать профиль»), окно её не дублирует
                var s = session;
                if (s != null)
                {
                    var frame = s.Latest;
                    frameScene = frame?.Scene; // плоскость пола сенсора: ритуал калибрует по ней пол сцены (S111)
                    if (frame != null && frame.Users.Count > 0)
                    {
                        if (frame.Users.Count > 1)
                        {
                            hint = "В кадре двое, пусть останется один";
                        }
                        else
                        {
                            var userId = host.PlayerId; // игрока ведёт пикер (S131, T131b1), не «ближайший к сенсору»
                            if (userId != null && s.TryGetUser(userId.Value, out var live, out _))
                            {
                                pose = live;
                            }
                        }
                    }
                }
            }

            lastRitualState = ritual.Update(ritualT, pose, floor);
            CanonicalFrame? userFrame = null;
            if (pose != null)
            {
                try
                {
                    userFrame = Canonicalizer.ToCanonical(pose, null, 0.85, floor);
                }
                catch (Exception)
                {
                    userFrame = null;
                }
            }

            // стойка калибрует сцену (specs/player/trial-scene.md, S111, T109s): в фазе стойки и на
            // финише окно запоминает азимут корпуса (heading канонического корня) и корень; в профиль
            // по-прежнему пишутся только мерки
            if ((lastRitualState.Phase == RitualPhase.Settle || lastRitualState.Phase == RitualPhase.Done)
                && pose != null && userFrame != null)
            {
                ritualFacingRad = userFrame.HeadingRad;
                ritualRootPos = RitualRootPosition(pose);
            }

            // часы руководителя (S59, S63): идут, пока человек в кадре (фаза не Waiting);
            // человека нет дольше GraceSec — обнуляются, и счёт начнётся заново с появлением человека
            if (lastRitualState.Phase == RitualPhase.Waiting)
            {
                leaderAbsentSec += dt;
                if (leaderAbsentSec > RitualTracker.GraceSec)
                {
                    leaderT = 0;
                }
            }
            else
            {
                leaderAbsentSec = 0;
                leaderT += dt;
            }

            var (count, caption) = ritualLeader.StepAt(leaderT);
            preGame.SetRitualScene(ritualLeader.PoseAt(leaderT), userFrame, count, caption);
            if (lastRitualState.Phase == RitualPhase.Waiting && hint.Length == 0 && pose != null)
            {
                hint = LegsMissing(pose) ? "Отойдите на шаг назад" : "Войдите в кадр целиком";
            }

            if (lastRitualState.Phase == RitualPhase.TimedOut && hint.Length == 0)
            {
                hint = RitualRestartHint; // ритуал перезапустится сам (S111, T109s)
            }

            if ((lastRitualState.Phase == RitualPhase.Done || lastRitualState.Phase == RitualPhase.TimedOut) && !ritualFinished)
            {
                ritualFinished = true;
                ritualMeasures = lastRitualState.Measures;
                if (lastRitualState.Phase == RitualPhase.Done && remeasureProfileId != null)
                {
                    CalibrateSceneFromRitual(frameScene); // ритуал калибрует сцену и в перезаписи мерок (S111)
                    FinishRemeasure();
                    return;
                }

                if (lastRitualState.Phase == RitualPhase.Done)
                {
                    CalibrateSceneFromRitual(frameScene); // направление, точка игрока и пол — в сцену (S111, T109s)
                }

                // узнавание по меркам состояния: Done — медиана «в стороны», TimedOut — мерки стойки (S60, S63)
                ritualMatch = remeasureProfileId == null && lastRitualState.Measures is { IsValid: true } measures
                    ? ProfileMatcher.Match(measures, profiles.Profiles)
                    : new ProfileMatch(null, 0.0);
                // сходство больше не на экране (specs/player/trial-labels.md, S3, раздел 5): одна строка в журнал окна
                saySink?.Invoke("сходство " + ritualMatch.Similarity.ToString("0.00", CultureInfo.InvariantCulture));
                journal?.Note("event", "узнавание: соло профиль " + (ritualMatch.Profile?.Name ?? "нет")
                    + " сходство " + ritualMatch.Similarity.ToString("0.00", CultureInfo.InvariantCulture)
                    + " → " + (ritualMatch.Profile != null && ritualMatch.Similarity >= ProfileMatcher.KnownAt
                        ? "узнан" : "не узнан")); // решение узнавания (T110ad2, контракт «Явные причины»)
                ritualDoneT = ritualT;
            }

            // приветствие узнанного держится GreetHoldSec, затем вход выполняется сам (S60); «Это я» — сразу
            if (ritualFinished && lastRitualState.Phase == RitualPhase.Done && remeasureProfileId == null
                && ritualMatch.Profile != null && ritualMatch.Similarity >= ProfileMatcher.KnownAt
                && ritualT - ritualDoneT >= GreetHoldSec)
            {
                journal?.Reason("часы: приветствие"); // вход выполняется сам по истечении GreetHoldSec (T110ad4)
                EnterAs(ritualMatch.Profile, ritualMeasures);
                return;
            }

            // таймаут перезапускает ритуал сам через 1,5 секунды (specs/player/trial-scene.md, S111,
            // T109s): Reset и снова Waiting; кнопки «Повторить» на входе больше нет
            if (lastRitualState.Phase == RitualPhase.TimedOut && ritualT - ritualDoneT >= RitualRestartSec)
            {
                ritual.Reset();
                ritualFinished = false;
                ritualMeasures = null;
                ritualMatch = new ProfileMatch(null, 0.0);
                ritualFacingRad = double.NaN;
                ritualRootPos = null;
                leaderT = 0;
                leaderAbsentSec = 0;
                lastRitualState = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
            }

            preGame.SetRitual(lastRitualState, ritualMatch, hint);
        }

        /// <summary>
        /// Один шаг входа вдвоём (specs/player/trial-duel.md, раздел 4, T107c): тела кадра собирает
        /// CollectBodySpots и раскладывает PlayerSlots; поза тела места идёт в свой RitualTracker,
        /// мерки и узнавание считаются для каждого отдельно. Часы руководителя общие, идут, пока
        /// есть хоть одно тело на местах. Строки «Слева/Справа», прогресс мест и кнопки ведёт
        /// PreGameChrome.SetRitualDuo.
        /// </summary>
        internal void StepRitualDuo(double dt)
        {
            preGame.SetLoginDuo(true); // сцена и блок состояния переключаются на вход вдвоём
            ritualT += dt;
            var floor = ritualDemo ? 0.0 : floorYm;
            var spots = new List<BodySpot>();
            var poses = new Dictionary<int, ReconstructedPose>();
            if (ritualDemo)
            {
                // демо: два человека повторяют руководителя (тот же призрак), по одному на сторону
                var demoPose = ritualDemoStand ? RitualDemo.PoseAt(0.0, ritualLeader) : RitualDemo.PoseAt(leaderT, ritualLeader);
                spots.Add(new BodySpot(DuoDemoLeftId, -0.9, 2.5));
                spots.Add(new BodySpot(DuoDemoRightId, 0.9, 2.5));
                poses[DuoDemoLeftId] = demoPose;
                poses[DuoDemoRightId] = demoPose;
            }
            else
            {
                var s = session;
                var frame = s?.Latest;
                if (s != null && frame != null)
                {
                    spots = CollectBodySpots(frame, s.TrackerId);
                    foreach (var u in frame.Users)
                    {
                        if (s.TryGetUser(u.Id, out var live, out _))
                        {
                            poses[u.Id] = live;
                        }
                    }
                }
            }

            var views = loginSlots.Update(spots, ritualT);

            // часы руководителя: идут, пока есть хоть одно тело на местах. В живом входе тел нет
            // дольше GraceSec — вход вдвоём выключается (режим выберется по числу людей, T107c2);
            // в демо людей всегда двое, просто обнуляются часы
            if (!views[0].IsOccupied && !views[1].IsOccupied)
            {
                duoLeaderAbsentSec += dt;
                if (ritualDemo)
                {
                    if (duoLeaderAbsentSec > RitualTracker.GraceSec)
                    {
                        leaderT = 0;
                    }
                }
                else if (duoLeaderAbsentSec > RitualTracker.GraceSec)
                {
                    SwitchLoginMode(toDuo: false);
                    return;
                }
            }
            else
            {
                duoLeaderAbsentSec = 0;
                leaderT += dt;
            }

            var duoHeadNod = new bool[2]; // сработавшие кивки и покачивания мест этого тика (T110aa)
            var duoHeadShake = new bool[2];
            for (var i = 0; i < 2; i++)
            {
                ReconstructedPose? pose = null;
                if (views[i].Id is int bodyId)
                {
                    poses.TryGetValue(bodyId, out pose);
                }

                // голова места отвечает за своё место (T110aa, S18): поза тела места — в
                // смотритель места, чужой кивок место не переключает
                var (nod, shake) = duoHead[i].Step(dt, pose);
                duoHeadNod[i] = nod;
                duoHeadShake[i] = shake;

                duoRitualState[i] = duoRitual[i].Update(ritualT, pose, floor);
                if ((duoRitualState[i].Phase == RitualPhase.Done || duoRitualState[i].Phase == RitualPhase.TimedOut)
                    && !duoRitualFinished[i])
                {
                    duoRitualFinished[i] = true;
                    duoRitualMeasures[i] = duoRitualState[i].Measures;
                    duoRitualMatch[i] = ritualDemo
                        ? DemoDuoMatch(i)
                        : duoRitualState[i].Measures is { IsValid: true } measures
                            ? ProfileMatcher.Match(measures, profiles.Profiles)
                            : new ProfileMatch(null, 0.0);
                    if (duoRitualMatch[i].Profile != null && duoRitualMatch[i].Similarity >= ProfileMatcher.KnownAt)
                    {
                        // узнан: профиль закрепляется за местом сам, строка называет имя (T107c2);
                        // место сменило состояние — вопрос «войти одному?» снят (T110aa, S21)
                        duoSlotProfiles[i] = duoRitualMatch[i].Profile;
                        duoSoloAsked[i] = false;
                    }

                    saySink?.Invoke("сходство " + (i == 0 ? "слева " : "справа ")
                        + duoRitualMatch[i].Similarity.ToString("0.00", CultureInfo.InvariantCulture));
                    journal?.Note("event", "узнавание: " + (i == 0 ? "слева" : "справа")
                        + " профиль " + (duoRitualMatch[i].Profile?.Name ?? "нет")
                        + " сходство " + duoRitualMatch[i].Similarity.ToString("0.00", CultureInfo.InvariantCulture)
                        + " → " + (duoRitualMatch[i].Profile != null && duoRitualMatch[i].Similarity >= ProfileMatcher.KnownAt
                            ? "узнан" : "не узнан")); // решение узнавания места (T110ad2, контракт «Явные причины»)
                }
            }

            // ответы мест исполняются после счёта обоих: действие может переключить экран
            // (EnterDuo, EnterSolo), счёт и панель этого тика уже записаны (T110aa). Если ответ
            // первого места переключил экран или режим (вход выполнен, открыты экраны профилей
            // или карточка создания), ответ второго места в этом же тике исполнять нельзя —
            // иначе двойной EnterDuo или действие по уже сменённому состоянию
            for (var i = 0; i < 2; i++)
            {
                if (preGame.CurrentScreen != PreGameScreen.Login || !preGame.LoginDuoMode)
                {
                    break; // вход уже сменился ответом первого места: второе в этом тике не отвечает
                }

                if (duoHeadNod[i])
                {
                    ApplyDuoAnswer(i, yes: true);
                }

                if (duoHeadShake[i])
                {
                    ApplyDuoAnswer(i, yes: false);
                }
            }

            var (count, caption) = ritualLeader.StepAt(leaderT);
            preGame.SetRitualSceneDuo(
                ritualLeader.PoseAt(leaderT),
                SlotUserFrame(views[0], poses, floor),
                SlotUserFrame(views[1], poses, floor),
                count, caption);

            lastDuoViews = new[] { views[0], views[1] };
            lastDuoPoses.Clear();
            foreach (var pair in poses)
            {
                lastDuoPoses[pair.Key] = pair.Value;
            }

            lastDuoFloor = floor;
            UpdateDuoLoginPanel();
        }

        /// <summary>Блок состояния входа вдвоём (trial-duel, раздел 4, T107c): заголовок, пояснение,
        /// строки мест, кнопки мест по результату счёта и «Играть вдвоём» — только когда за обоими
        /// местами закреплены профили (T107c2). Пересчитывается и вне тика: после закрепления
        /// профиля, смены режима.</summary>
        internal void UpdateDuoLoginPanel()
        {
            string heading;
            string note;
            if (!ritualDemo && session == null)
            {
                // без сенсора причину называет сам экран (как в одиночном входе)
                heading = "Сенсор не подключён";
                note = "Выберите профиль, чтобы смотреть треки без оценки. Для оценки подключите сенсор и запустите окно заново";
            }
            else
            {
                heading = "Вход вдвоём: повторяйте за призраком оба";
                // подсказка про ответ головой (T110aa, S25): когда хоть одно место закончило счёт
                note = duoRitualFinished[0] || duoRitualFinished[1]
                    ? "Отвечайте головой за своё место. Кивок — да: это вы, новый профиль, играть вдвоём. Покачивание — нет: выбрать профиль, спросить „войти одному“"
                    : string.Empty;
            }

            preGame.SetRitualDuo(heading, note,
                DuoLineText(0), duoRitualState[0].Progress01, DuoSlotButtonsFor(0),
                DuoLineText(1), duoRitualState[1].Progress01, DuoSlotButtonsFor(1),
                duoSlotProfiles[0] != null && duoSlotProfiles[1] != null);
        }

        /// <summary>Кнопки места по результату счёта (trial-duel, раздел 4, T107c2): до конца счёта
        /// кнопок нет; с закреплённым или узнанным профилем — «Войти одному»; предложение —
        /// «Это я» и «Выбрать профиль»; без узнавания — «Выбрать профиль» и «Новый профиль».</summary>
        internal DuoSlotButtons DuoSlotButtonsFor(int side)
        {
            if (!duoRitualFinished[side])
            {
                return DuoSlotButtons.None;
            }

            if (duoSlotProfiles[side] != null)
            {
                return DuoSlotButtons.Solo;
            }

            var match = duoRitualMatch[side];
            if (match.Profile == null)
            {
                return DuoSlotButtons.Choose;
            }

            return match.Similarity >= ProfileMatcher.KnownAt ? DuoSlotButtons.Solo : DuoSlotButtons.Confirm;
        }

        /// <summary>Вид места для правила ответов (T110aa): те же состояния, что у кнопок места
        /// (DuoSlotButtonsFor) — счёт, профиль, предложение, без совпадения.</summary>
        internal DuoPlaceKind DuoPlaceKindFor(int side)
        {
            if (!duoRitualFinished[side])
            {
                return DuoPlaceKind.Counting;
            }

            if (duoSlotProfiles[side] != null)
            {
                return DuoPlaceKind.Profile;
            }

            var match = duoRitualMatch[side];
            if (match.Profile == null)
            {
                return DuoPlaceKind.NoMatch;
            }

            return match.Similarity >= ProfileMatcher.KnownAt ? DuoPlaceKind.Profile : DuoPlaceKind.Suggest;
        }

        /// <summary>
        /// Корень позы в системе сенсора, м (S111, T109s): SpineBase/Waist напрямую, иначе середина
        /// бёдер — как считает корень Canonicalizer; суставов корня нет — null.
        /// </summary>
        private static DanceLab.Core.Scene.Vec3? RitualRootPosition(ReconstructedPose pose)
        {
            foreach (var name in new[] { "SpineBase", "Waist", "root" })
            {
                var joint = pose.Find(name);
                if (joint is { Origin: not JointOrigin.Invalid })
                {
                    return new DanceLab.Core.Scene.Vec3(joint.X, joint.Y, joint.Z);
                }
            }

            var hipLeft = pose.Find("HipLeft") ?? pose.Find("LeftHip");
            var hipRight = pose.Find("HipRight") ?? pose.Find("RightHip");
            if (hipLeft is { Origin: not JointOrigin.Invalid } && hipRight is { Origin: not JointOrigin.Invalid })
            {
                return new DanceLab.Core.Scene.Vec3(
                    (hipLeft.X + hipRight.X) / 2.0,
                    (hipLeft.Y + hipRight.Y) / 2.0,
                    (hipLeft.Z + hipRight.Z) / 2.0);
            }

            return null;
        }

        /// <summary>Ответ «да»/«нет» места входа вдвоём или без места — голос (T110aa, S18-S23):
        /// состояния мест собирает окно, решение принимает DuoLoginAnswers.Decide, действие
        /// исполняют те же методы, что и кнопки места. None при показанном вопросе снимает
        /// вопрос (S21).</summary>
        internal void ApplyDuoAnswer(int? place, bool yes)
        {
            journal?.Input(yes ? "nod" : "shake", place == 0 ? "место: слева"
                : place == 1 ? "место: справа" : "место: не указано"); // ответ места головой (T110ad2, контракт «Ввод»)
            var places = new[]
            {
                new DuoPlaceState(DuoPlaceKindFor(0), duoSoloAsked[0]),
                new DuoPlaceState(DuoPlaceKindFor(1), duoSoloAsked[1]),
            };
            var side = place == 0 ? PlayerSide.Left : place == 1 ? PlayerSide.Right : (PlayerSide?)null;
            var action = DuoLoginAnswers.Decide(places, side, yes);
            switch (action.Kind)
            {
                case DuoLoginActionKind.PlayDuo:
                    EnterDuo();
                    break;
                case DuoLoginActionKind.EnterSolo:
                    EnterSolo(action.Place!.Value);
                    break;
                case DuoLoginActionKind.AskSolo:
                    duoSoloAsked[action.Place!.Value == PlayerSide.Left ? 0 : 1] = true;
                    UpdateDuoLoginPanel(); // строка места получает текст «войти одному? …» (S21)
                    break;
                case DuoLoginActionKind.AcceptSuggested:
                    AcceptDuoSlot(action.Place!.Value);
                    break;
                case DuoLoginActionKind.ChooseProfile:
                    OpenDuoSlotProfiles(action.Place!.Value);
                    break;
                case DuoLoginActionKind.NewProfile:
                    OpenDuoSlotNewProfile(action.Place!.Value);
                    break;
                default:
                    // «нет» при вопросе снимает вопрос (S21): None несёт место в действии
                    if (action.Place is PlayerSide askedSide && duoSoloAsked[askedSide == PlayerSide.Left ? 0 : 1])
                    {
                        duoSoloAsked[askedSide == PlayerSide.Left ? 0 : 1] = false;
                        UpdateDuoLoginPanel();
                    }

                    break;
            }
        }

        /// <summary>Один тик смотрителя головы места (T110aa): сработавший кивок — «да» места,
        /// покачивание — «нет».</summary>
        internal void StepDuoHead(int side, double dtSec, ReconstructedPose? pose)
        {
            var (nod, shake) = duoHead[side].Step(dtSec, pose);
            if (nod)
            {
                ApplyDuoAnswer(side, yes: true);
            }

            if (shake)
            {
                ApplyDuoAnswer(side, yes: false);
            }
        }

        /// <summary>Строка места входа вдвоём (trial-duel, раздел 4, T107c, T107c2): «Слева:/Справа:»,
        /// далее состояние счёта и результат узнавания — имя профиля (закреплённого или узнанного),
        /// «похоже, вы Имя» или просьба выбрать.</summary>
        internal string DuoLineText(int side)
        {
            var prefix = side == 0 ? "Слева: " : "Справа: ";
            var state = duoRitualState[side];
            if (duoRitualFinished[side])
            {
                // вопрос «войти одному?» показан в строке места (T110aa, S21): кивок этого места
                // входит одним, повторное покачивание снимает вопрос
                if (duoSoloAsked[side])
                {
                    return prefix + "войти одному? Кивните — да, покачайте — нет";
                }

                var pinned = duoSlotProfiles[side];
                if (pinned != null)
                {
                    return prefix + pinned.Name;
                }

                var match = duoRitualMatch[side];
                if (match.Profile == null)
                {
                    return prefix + "выберите профиль";
                }

                return match.Similarity >= ProfileMatcher.KnownAt
                    ? prefix + match.Profile.Name
                    : prefix + "похоже, вы " + match.Profile.Name;
            }

            var slot = lastDuoViews[side];
            ReconstructedPose? pose = null;
            if (slot.Id is int bodyId)
            {
                lastDuoPoses.TryGetValue(bodyId, out pose);
            }

            if (pose == null)
            {
                return prefix + "встаньте на место";
            }

            if (state.Phase == RitualPhase.Settle)
            {
                return prefix + (LegsMissing(pose) ? "отойдите на шаг назад" : "повторяйте за призраком");
            }

            if (state.Count > 0)
            {
                return prefix + "счёт " + state.Count.ToString(CultureInfo.InvariantCulture) + " из 3";
            }

            return prefix + "повторяйте за призраком";
        }

        /// <summary>Поза тела места в каноническом виде для силуэта сцены (T107c); тела нет — null.</summary>
        private CanonicalFrame? SlotUserFrame(SlotView slot, Dictionary<int, ReconstructedPose> poses, double floor)
        {
            if (!(slot.Id is int bodyId) || !poses.TryGetValue(bodyId, out var pose))
            {
                return null;
            }

            try
            {
                return Canonicalizer.ToCanonical(pose, null, 0.85, floor);
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// Тела кадра для PlayerSlots (specs/player/trial-duel.md, раздел 4, T107c): единственное
        /// место окна со знаком горизонтали. X = -Topology.ScreenXSign(trackerId) * x корня — игра
        /// рисует вид от сенсора без зеркала, так что игрок, стоящий слева от напарника, если
        /// смотреть на экран, даёт X меньше; Z — расстояние корня от сенсора.
        /// </summary>
        internal static List<BodySpot> CollectBodySpots(SkeletonFrame frame, string trackerId)
        {
            var rootJoint = Topology.Root(trackerId);
            var sign = Topology.ScreenXSign(trackerId);
            var spots = new List<BodySpot>(frame.Users.Count);
            foreach (var u in frame.Users)
            {
                foreach (var j in u.Joints)
                {
                    if (j.Name == rootJoint && !double.IsNaN(j.X) && !double.IsNaN(j.Z))
                    {
                        spots.Add(new BodySpot(u.Id, -sign * j.X, Math.Abs(j.Z)));
                        break;
                    }
                }
            }

            return spots;
        }

        /// <summary>«Войти одному» под именем места (trial-duel, раздел 4, T107c, T107c2): вход
        /// одного, как сегодня — закреплённый профиль места входит со своими мерками, без
        /// профиля окно открывает главное меню (S140).</summary>
        internal void EnterSolo(PlayerSide side)
        {
            var i = side == PlayerSide.Left ? 0 : 1;
            // закрепление и мерки читаются до ResetDuoLogin: сброс входа их обнуляет
            var profile = duoSlotProfiles[i];
            var measures = duoRitualMeasures[i];
            duo = false;
            playersCount = 1;
            ResetDuoLogin();
            preGame.SetDuoHeader(false, string.Empty);
            preGame.SetPlayersSwitch(false, playersCount);
            if (profile != null)
            {
                EnterAs(profile, measures);
            }
            else
            {
                remeasureProfileId = null;
                preGame.Show(PreGameScreen.Menu); // после входа открывается главное меню (S140)
                ShowPreGame(true);
            }
        }

        /// <summary>«Это я» под строкой места (trial-duel, раздел 4, T107c2): предложенный
        /// профиль закрепляется за местом, кнопки сменяются на «Войти одному».</summary>
        internal void AcceptDuoSlot(PlayerSide side)
        {
            var i = side == PlayerSide.Left ? 0 : 1;
            var match = duoRitualMatch[i];
            if (match.Profile == null)
            {
                return;
            }

            duoSlotProfiles[i] = match.Profile;
            duoSoloAsked[i] = false; // место сменило состояние — вопрос «войти одному?» снят (T110aa, S21)
            UpdateDuoLoginPanel();
        }

        /// <summary>«Выбрать профиль» под строкой места (trial-duel, раздел 4, T107c2): экран
        /// профилей, как одноимённая кнопка одиночного входа; выбранный профиль закрепляется
        /// за этим местом (SelectProfile), «Назад» возвращает на вход вдвоём без изменений.</summary>
        internal void OpenDuoSlotProfiles(PlayerSide side)
        {
            duoSlotChoosing = side == PlayerSide.Left ? 0 : 1;
            OpenProfiles();
        }

        /// <summary>«Новый профиль» под строкой места (trial-duel, раздел 4, T107c2): карточка
        /// нового профиля, как в одиночном входе; сохранённый профиль закрепляется за местом
        /// (CreateProfile), «Отмена» карточки и возврат — на вход вдвоём (T107c3).</summary>
        internal void OpenDuoSlotNewProfile(PlayerSide side)
        {
            duoSlotCreating = side == PlayerSide.Left ? 0 : 1;
            preGame.SetLoginDuoCreateMode(true);
            preGame.OpenNewProfileScreen();
        }

        /// <summary>Выбор числа игроков на карточке записи (trial-duel, раздел 4, T107c): действует
        /// на запуск попытки — 2 попытка вдвоём (экран — T107d), 1 одиночная попытка, как сегодня.</summary>
        internal void SetPlayersCount(int count)
        {
            playersCount = count == 2 ? 2 : 1;
            preGame.SetPlayersSwitch(duo, playersCount);
        }

        /// <summary>Демонстрация вдвоём без сенсора (--players 2, trial-duel, S12, T107c): duo
        /// включён, игроки — «Аня» (слева) и «Гость» (справа) из DemoProfiles, без входа.</summary>
        internal void StartDuoDemo()
        {
            duo = true;
            playersCount = 2;
            FillDemoPlayer(0, PlayerSide.Left, profiles.Profiles.FirstOrDefault(p => p.Name == "Аня"));
            FillDemoPlayer(1, PlayerSide.Right, profiles.Profiles.FirstOrDefault(p => p.Name == "Гость"));
            preGame.SetDuoHeader(true, DuoHeaderText());
            preGame.SetPlayersSwitch(true, playersCount);
            preGame.Show(PreGameScreen.Menu); // демо вдвоём стартует в главном меню (S140)
        }

        /// <summary>Тела кадра для попытки (trial-duel, раздел 4, T107d): сенсор — CollectBodySpots;
        /// без сенсора — демонстрационные тела: левое всегда (идентификатор DuoDemoLeftId, X минус
        /// 0,6 м, Z 2,5 м), правое (X плюс 0,6 м) — когда не убрано, с идентификатором
        /// duoDemoRightBodyId (S12, T107d; управляемость — T107f).</summary>
        internal List<BodySpot> AttemptBodySpots()
        {
            var s = session;
            var frame = s?.Latest;
            if (!opts.NoSensor && s != null && frame != null)
            {
                return CollectBodySpots(frame, s.TrackerId);
            }

            var spots = new List<BodySpot> { new BodySpot(DuoDemoLeftId, -0.6, 2.5) };
            if (duoDemoRightBodyId != null)
            {
                spots.Add(new BodySpot(duoDemoRightBodyId.Value, 0.6, 2.5));
            }

            return spots;
        }

        /// <summary>Управление правым демонстрационным телом (trial-duel, S8/S12, T107f): null —
        /// тело убрано (место правого пустеет, подсказка «игрока не видно» через секунду), число —
        /// тело вернулось с этим идентификатором (прежним или новым). Для регрессии потери и
        /// состояния снимка game-duo-lost.</summary>
        internal void SetDuoDemoRightBody(int? bodyId)
        {
            duoDemoRightBodyId = bodyId;
        }

        /// <summary>Демо-хранилище для снимка record-duo (T107c): текущий — «Аня», левый игрок.</summary>
        internal static ProfileStoreState DuoDemoProfiles()
        {
            var demo = DemoProfiles.Build(withDemo: false, demoCurrent: false);
            foreach (var p in demo.Profiles)
            {
                if (p.Name == "Аня")
                {
                    return new ProfileStoreState(demo.Profiles, p.Id);
                }
            }

            return demo;
        }

        /// <summary>Вход выполнен (S60, S61): мерки дописываются версией, профиль становится текущим, библиотека открывается.</summary>
        internal void EnterAs(UserProfile profile, BodyMeasures? measures)
        {
            var updated = profile.WithLastUsed(DateTime.UtcNow);
            if (measures is { IsValid: true })
            {
                updated = updated.WithVersion(measures);
            }

            var list = profiles.Profiles.Select(p => p.Id == updated.Id ? updated : p).ToList();
            profiles = new ProfileStoreState(list, updated.Id);
            remeasureProfileId = null;
            ApplyProfiles(openLibrary: true);
            OpenSceneCheckAfterLogin(); // быстрая проверка сцены после входа (S114, T109s)
        }

        /// <summary>Перезапись мерок профиля (S67): версия дописывается, возврат на экран профиля.</summary>
        private void FinishRemeasure()
        {
            var id = remeasureProfileId;
            var measures = ritualMeasures;
            remeasureProfileId = null;
            if (id != null && measures is { IsValid: true })
            {
                var list = profiles.Profiles.Select(p => p.Id == id ? p.WithVersion(measures) : p).ToList();
                profiles = new ProfileStoreState(list, profiles.CurrentId);
                ApplyProfiles(openLibrary: false);
            }

            preGame.Show(PreGameScreen.Profile);
        }

        /// <summary>Длина ноги до собственной калибровки (S61): из текущего профиля, иначе из эталона.</summary>
        internal double ProfileLegM()
        {
            var reference = profiles.Current?.Reference;
            return reference is { IsValid: true } && reference.LegM > 0 ? reference.LegM : track!.LegLengthM;
        }

        /// <summary>Мерки входа для профиля, созданного или выбранного из списка со входа после ритуала (S61); иначе null.</summary>
        internal BodyMeasures? LoginMeasures()
        {
            return preGame.ProfileReturnScreen == PreGameScreen.Login && ritualFinished && ritualMeasures is { IsValid: true }
                ? ritualMeasures
                : null;
        }

        /// <summary>Голова на месте, а лодыжки нет: человек стоит слишком близко, ног не видно (S63).</summary>
        private static bool LegsMissing(ReconstructedPose pose)
        {
            var head = pose.Find("Head");
            var ankleLeft = pose.Find("AnkleLeft");
            var ankleRight = pose.Find("AnkleRight");
            return head != null && head.Origin != JointOrigin.Invalid
                && (ankleLeft == null || ankleRight == null
                    || ankleLeft.Origin == JointOrigin.Invalid || ankleRight.Origin == JointOrigin.Invalid);
        }

    }
}
