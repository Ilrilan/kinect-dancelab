// LoginEntryStep.cs — вход и смена режима с тиком входа (T111f8lf4, specs/player/architecture.md,
// перечень сущностей Features/LoginFeature.cs). Тела перенесены из Features/LoginFeature.cs
// слово в слово: ступень окна ShowPreGame и ApplyStage, экран входа ShowLogin, сброс входа
// вдвоём ResetDuoLogin, тик UpdateRitual, признак активного входа вдвоём DuoLoginEngaged,
// ведение вопроса по числу людей UpdateLoginMode и ApplyLoginPeople, смена режима входа
// SwitchLoginMode. Тип получает ILoginEntryStepHost, экран, журнал, счётчик ритуала
// LoginRitual (поле остаётся у фичи, общее данное с LoginSoloStep) и объект DuoLogin
// конструктором; шаги счёта приходят соседними типами (LoginSoloStep, LoginDuoStep,
// LoginDuoAnswers): фича при этом добавляет одну строку конструктора вместо поверхности
// из двух членов с двумя явными реализациями. Поведение игры не меняется.
using System;
using System.Windows;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Вход и смена режима с тиком входа (T111f8lf4): ступень окна и видимость
    /// ступеней, экран входа и его сбросы, тик счёта с выбором режима (соло или вдвоём) и
    /// вопрос «Играем вдвоём?» по числу людей. Показ — через ILoginView, общее состояние
    /// окна — через ILoginEntryStepHost; счётчики ритуала — переданный LoginRitual, вход вдвоём —
    /// переданный DuoLogin, шаги счёта — соседние типы из конструктора.</summary>
    internal sealed class LoginEntryStep
    {
        private readonly ILoginEntryStepHost host;
        private readonly ILoginView preGame;
        private readonly SessionJournal? journal;
        private readonly LoginRitual ritualCount; // счёт «три счёта» (T111f8k): поле фичи передаётся конструктором, общее данное с LoginSoloStep
        private readonly DuoLogin duoLogin; // вход вдвоём: места, счёт, ответы мест (T111f8k); поле фичи передаётся конструктором
        private readonly LoginSoloStep solo; // шаг счёта соло: тик и исходы события LoginOutcome (T111f8lf1)
        private readonly LoginDuoStep duoStep; // шаг счёта и панель вдвоём: тик и пересчёт панели (T111f8lf2)
        private readonly LoginDuoAnswers answers; // ответы мест и вход сторон: тик зовёт ApplyDuoAnswer (T111f8lf3)

        /// <summary>Часы тика ритуала (T112s-a6): единый источник времени; тесты подставляют свои.</summary>
        internal IClock Clock { get; set; } = SystemClock.Instance;

        public LoginEntryStep(ILoginEntryStepHost host, ILoginView preGame, SessionJournal? journal,
            LoginRitual ritualCount, DuoLogin duoLogin, LoginSoloStep solo, LoginDuoStep duoStep, LoginDuoAnswers answers)
        {
            this.host = host;
            this.preGame = preGame;
            this.journal = journal;
            this.ritualCount = ritualCount;
            this.duoLogin = duoLogin;
            this.solo = solo;
            this.duoStep = duoStep;
            this.answers = answers;
        }

        // --- Общее состояние окна: читается и пишется через ILoginEntryStepHost (шаблон выноса, пункт 3) ---
        private Stage stage { get => host.Stage; set => host.Stage = value; }
        private RitualState lastRitualState { get => host.LastRitualState; set => host.LastRitualState = value; }
        private PlayerSession? session => host.Session;
        private UiMode uiMode => host.UiMode;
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
        private string? remeasureProfileId => host.RemeasureProfileId;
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
        private int LoginDemoPeople => host.LoginDemoPeople;
        private RitualLeader ritualLeader => host.RitualLeader;

        /// <summary>Ступень окна (specs/player/pre-game.md, S69, T68): экраны до трека вместо игрового экрана.</summary>
        internal void ShowPreGame(bool on)
        {
            stage = on ? Stage.PreGame : Stage.Play; // ступень хранится отдельно: возврат в игру открывает её (S66, T70)
            ApplyStage();
        }

        /// <summary>Видимость ступеней по полю stage (specs/player/pre-game.md, S66, T70).</summary>
        internal void ApplyStage()
        {
            var pre = stage == Stage.PreGame;
            preGame.ShowGameRoot(!pre); // корень игры: скрыт на экранах до трека, показан в игре (T112s-c8, T112s-c8a);
            // порядок с показом корня до игры ненаблюдаем: оба показа на потоке окна, между ними нет чтения
            preGame.Root.Visibility = pre ? Visibility.Visible : Visibility.Collapsed;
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
            ritualCount.Reset(); // часы отсутствия и часы завершения — с чистого листа (T111f8k)
            ResetDuoLogin(); // вход вдвоём начинается с чистого листа (duel, раздел 4, T107c)
            preGame.SetRitualScene(ritualLeader.PoseAt(0), null, 0, string.Empty);
            preGame.SetRitual(lastRitualState, ritualMatch, string.Empty);
            preGame.Show(PreGameScreen.Login, remeasureProfileId);
            preGame.SetSensor(ritualDemo || session != null); // демо и живая сессия: плашки «Сенсор не подключён» нет (T72c)
        }

        /// <summary>Сброс входа вдвоём (duel, раздел 4, T107c): места, счёты, узнавание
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
            duoLogin.Reset(); // мерки мест, смотрители голов и часы отсутствия — с чистого листа (T111f8k)
            duoRitualFinished[0] = false;
            duoRitualFinished[1] = false;
            duoSlotProfiles[0] = null;
            duoSlotProfiles[1] = null;
            host.ApplyKnownBuilds(); // места сброшены — сложения снова по текущему профилю или правило входа (S131, T131b1)
            duoSlotChoosing = null;
            duoSlotCreating = null;
            duoSoloAsked[0] = false; // вопрос «войти одному?» не переживает сброс входа (T110aa, S21)
            duoSoloAsked[1] = false;
            preGame.SetLoginDuoCreateMode(false);
            duoConfirmDeclined = false; // отказ не переживает сброс входа (duel, T110z1)
            preGame.SetDuoConfirmOffer(false); // вопрос «Играем вдвоём?» скрыт (T110z1)
            preGame.SetLoginDuo(false);
        }

        /// <summary>Тик ритуала: шаг по реальному времени (не больше 0.1 с), только на экране входа
        /// в игре; на входе вдвоём счёт ведут два экземпляра RitualTracker по местам (duel).</summary>
        internal void UpdateRitual()
        {
            if (ritualFrozen || uiMode != UiMode.Game || stage != Stage.PreGame || preGame.CurrentScreen != PreGameScreen.Login)
            {
                return;
            }

            journal?.Reason("счёт ритуала телом игрока"); // дальше — шаг трекеров ритуала (T110ad2, контракт «Явные причины»)
            var now = Clock.UtcNow;
            var dt = ritualLastTickUtc == DateTime.MinValue ? 0.0 : Math.Min(0.1, (now - ritualLastTickUtc).TotalSeconds);
            ritualLastTickUtc = now;
            if (DuoLoginEngaged())
            {
                duoStep.StepRitualDuo(dt, answers.ApplyDuoAnswer);
            }
            else
            {
                UpdateLoginMode(dt); // смена режима входа по числу людей (duel, раздел 4, T107c2)
                solo.StepRitual(dt);
            }
        }

        /// <summary>Вход вдвоём активен (duel, раздел 4, T107c, T107c2): живой вход — когда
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

        /// <summary>Смена режима входа по числу людей (duel, раздел 4, T107c2; дельта
        /// duel, T110z1): самопереключения больше нет — при двух и больше в кадре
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

        /// <summary>Число людей на входе ведёт вопрос и «Войти вдвоём» (duel, T110z1):
        /// двое и больше при неоконченном счёте — вопрос, если «нет» ещё не отвечали; режим входа
        /// не меняется (S14). Счёт окончен — «Войти вдвоём» рядом с кнопками результата, как в
        /// Revision 1, вопрос не показывается. Меньше двух — вопрос и «Войти вдвоём» скрыты,
        /// отказ сброшен (S14). Перезапись мерок — вопроса нет.</summary>
        internal void ApplyLoginPeople(int people)
        {
            if (preGame.LoginDuoMode)
            {
                return; // вход вдвоём уже начат: число людей вопрос не ведёт (duel, T110z1)
            }

            var soloDone = lastRitualState.Phase == RitualPhase.Done || lastRitualState.Phase == RitualPhase.TimedOut;
            var offer = DuoLoginText.DuoOfferFor(people, soloDone, duoConfirmDeclined, remeasureProfileId == null);
            if (offer == null)
            {
                return; // отказ уже был, счёт не окончен: вопрос не повторяется
            }

            if (people < 2)
            {
                duoConfirmDeclined = false; // людей меньше двух: отказ сброшен, вопрос появится снова (S14)
            }

            preGame.SetDuoJoinOffer(offer.Value.JoinOffer);
            preGame.SetDuoConfirmOffer(offer.Value.ConfirmOffer);
        }

        /// <summary>Смена режима входа (duel, раздел 4, T107c2): оба счёта — одиночный и
        /// два парных — начинаются с начала, сцена и блок состояния переключаются целиком
        /// (одиночная сцена и одиночный блок против парных).</summary>
        internal void SwitchLoginMode(bool toDuo)
        {
            ritual.Reset();
            ritualFinished = false;
            ritualMatch = new ProfileMatch(null, 0.0);
            ritualMeasures = null;
            lastRitualState = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
            ritualCount.Reset(); // часы отсутствия и часы завершения — с чистого листа (T111f8k)
            ritualT = 0;
            leaderT = 0;
            ResetDuoLogin(); // парные счёты и строки мест — с чистого листа
            duoConfirmDeclined = false; // отказ не переживает смену режима (duel, T110z1)
            preGame.SetDuoConfirmOffer(false); // вопрос скрыт в обоих режимах входа (T110z1)
            preGame.SetLoginDuo(toDuo);
            if (!toDuo)
            {
                preGame.SetDuoJoinOffer(false);
            }
        }
    }
}
