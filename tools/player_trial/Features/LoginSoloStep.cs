// LoginSoloStep.cs — шаг счёта соло входа (T111f8lf1, specs/player/trial-architecture.md,
// перечень сущностей Features/LoginFeature.cs). Тела перенесены из Features/LoginFeature.cs
// слово в слово: тик StepRitual, исходы события LoginOutcome (RitualRestart, RitualResult,
// RitualEnter, RitualRemeasured), MatchKind и статический LoginMatch. Вызовы оставшихся
// у фичи закрытых методов (EnterAs, FinishRemeasure) приходят параметрами метода от фичи;
// счётчик ритуала — через ILoginRitualCount, её фича реализует явно. Показ — через
// ILoginView, общее состояние окна — через ILoginHost. Поведение игры не меняется.
using System;
using DanceLab.Capture;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;

namespace PlayerTrial
{
    /// <summary>Счётчик ритуала входа — общее данное фичи и шага счёта соло (T111f8lf1):
    /// шаг счёта шагает им через это свойство; сбросы фичи остаются на её поле.</summary>
    internal interface ILoginRitualCount
    {
        /// <summary>Счёт «три счёта» (LoginRitual, T111f8k): чтение и запись.</summary>
        LoginRitual RitualCount { get; set; }
    }

    /// <summary>Шаг счёта соло входа (T111f8lf1): тик счёта «три счёта», исходы события
    /// LoginOutcome без вдвоём и совпадение профиля после счёта. Показ — через ILoginView,
    /// общее состояние окна — через ILoginHost, чужие фичи — узкие поверхности из
    /// конструктора: ISceneCheckActions и ленивая фабрика Func&lt;IProfilesActions&gt;.</summary>
    internal sealed class LoginSoloStep
    {
        private readonly ILoginHost host;
        private readonly ILoginView preGame;
        private readonly IPreGameFlow flow; // раковина событий до игры: исходы счёта подают события (T111f4)
        private readonly SessionJournal? journal;
        private readonly Func<IProfilesActions> profilesFactory; // лениво: профили зовут вход в ответ (T111f5b3)
        private readonly ISceneCheckActions sceneCheck; // открытие проверки и калибровка — владелец SceneCheckFeature
        private readonly ILoginRitualCount state; // счётчик ритуала — общее данное фичи (T111f8lf1)

        /// <summary>Фича профилей: resolving в момент вызова, не в конструкторе (T111f5b3).</summary>
        private IProfilesActions Profiles => profilesFactory();

        private SceneInfo? ritualFrameScene; // кадр сцены шага-исхода: калибровку в перезаписи делает действие строки (T111f4)
        private string ritualHint = string.Empty; // подсказка текущего тика счёта, её показывает действие строки результата (T111f4m)

        public LoginSoloStep(ILoginHost host, ILoginView preGame, IPreGameFlow flow,
            SessionJournal? journal, Func<IProfilesActions> profiles, ISceneCheckActions sceneCheck,
            ILoginRitualCount state)
        {
            this.host = host;
            this.preGame = preGame;
            this.flow = flow;
            this.journal = journal;
            this.profilesFactory = profiles;
            this.sceneCheck = sceneCheck;
            this.state = state;
        }

        // --- Общее состояние окна: читается и пишется через ILoginHost (шаблон выноса, пункт 3) ---
        private RitualTracker ritual => host.Ritual;
        private RitualState lastRitualState { get => host.LastRitualState; set => host.LastRitualState = value; }
        private PlayerSession? session => host.Session;
        private ProfileStoreState profiles => host.Profiles;
        private double ritualT { get => host.RitualT; set => host.RitualT = value; }
        private double leaderT { get => host.LeaderT; set => host.LeaderT = value; }
        private bool ritualFinished { get => host.RitualFinished; set => host.RitualFinished = value; }
        private ProfileMatch ritualMatch { get => host.RitualMatch; set => host.RitualMatch = value; }
        private BodyMeasures? ritualMeasures { get => host.RitualMeasures; set => host.RitualMeasures = value; }
        private bool ritualDemo => host.RitualDemo;
        private bool ritualDemoStand => host.RitualDemoStand;
        private string? remeasureProfileId => host.RemeasureProfileId;
        private double floorYm => host.FloorYm;
        private double ritualFacingRad { get => host.RitualFacingRad; set => host.RitualFacingRad = value; }
        private DanceLab.Core.Scene.Vec3? ritualRootPos { get => host.RitualRootPos; set => host.RitualRootPos = value; }
        private Action<string>? saySink => host.SaySink;
        private int LoginDemoPeople => host.LoginDemoPeople;
        private RitualLeader ritualLeader => host.RitualLeader;
        private LoginRitual ritualCount => state.RitualCount; // счётчик ритуала — у фичи, шаг ведёт через ILoginRitualCount (T111f8lf1)
        private void CalibrateSceneFromRitual(SceneInfo? frameScene) => sceneCheck.CalibrateSceneFromRitual(frameScene);

        /// <summary>Один шаг ритуала: человек из сенсора (или демо), отслеживатель, часы руководителя, узнавание,
        /// сцена и блок состояния (S58-S63). Входные собирает фича, счёт ведёт LoginRitual,
        /// показ и действия окна — здесь (T111f8k).</summary>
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

            var step = ritualCount.Step(dt, ritual, ritualT, ritualFinished, pose, hint, floor,
                leaderT, remeasureProfileId != null, ritualMatch, profiles.Profiles);
            lastRitualState = step.State;
            ritualHint = step.Hint;
            leaderT = step.LeaderT;
            if (step.HasFacing)
            {
                ritualFacingRad = step.FacingRad;
                ritualRootPos = step.RootPos;
            }

            var (count, caption) = ritualLeader.StepAt(leaderT);
            preGame.SetRitualScene(ritualLeader.PoseAt(leaderT), step.UserFrame, count, caption);
            if (step.Outcome == LoginRitualOutcome.RemeasureFinished || step.Outcome == LoginRitualOutcome.Finished)
            {
                ritualFinished = true;
                ritualMeasures = step.State.Measures;
                if (step.Outcome == LoginRitualOutcome.RemeasureFinished)
                {
                    ritualFrameScene = frameScene; // кадр для калибровки в действии строки (T111f4)
                    flow.Emit(CommandKind.LoginOutcome, RitualOutcomes.Remeasured); // перезапись мерок окончена: путь решает строка шага Remeasure (T111f4)
                    return;
                }

                if (step.State.Phase == RitualPhase.Done)
                {
                    CalibrateSceneFromRitual(frameScene); // направление, точка игрока и пол — в сцену (S111, T109s)
                }

                // сходство больше не на экране (specs/player/trial-labels.md, S3, раздел 5): одна строка в журнал окна
                ritualMatch = step.Match;
                saySink?.Invoke(DuoLoginText.SimilarityLine(string.Empty, ritualMatch));
                journal?.Note("event", DuoLoginText.RecognitionLine("соло", ritualMatch)); // решение узнавания (T110ad2, контракт «Явные причины»)
                flow.Emit(CommandKind.LoginOutcome, step.State.Phase == RitualPhase.Done ? RitualOutcomes.Done : RitualOutcomes.TimedOut); // исход счёта: путь решает строка шага (T111f4)
                return;
            }
            else if (step.Outcome == LoginRitualOutcome.GreetReady)
            {
                journal?.Reason("часы: приветствие"); // вход выполняется сам по истечении GreetHoldSec (T110ad4); причина пишется до события (T111f4)
                flow.Emit(CommandKind.LoginOutcome, RitualOutcomes.Greet); // приветствие готово: строка шага зовёт Login.Enter (T111f4)
                return;
            }
            else if (step.Outcome == LoginRitualOutcome.RestartDue)
            {
                flow.Emit(CommandKind.LoginOutcome, RitualOutcomes.Restart); // перезапуск счёта: строка шага зовёт Login.RitualRestart (T111f4)
                return;
            }

            preGame.SetRitual(lastRitualState, ritualMatch, step.Hint);
        }

        // --- Действия строк события исхода счёта (T111f4, вход без вдвоём): тела — прежние
        // ветки StepRitual слово в слово; данные исхода шаг пишет до события, строки шагов
        // зовут эти методы через действия таблицы (specs/player/trial-pregame-states.md,
        // «Вход (экран Login)», поправка 25.12.2026 08:45). ---

        /// <summary>Действие Login.RitualRestart строки события LoginOutcome: перезапуск
        /// счёта — то, что делала ветка RestartDue (S63). Действие показывает экрану
        /// счёт заново (T111f4m).</summary>
        internal void RitualRestart()
        {
            ritual.Reset();
            ritualFinished = false;
            ritualMeasures = null;
            ritualMatch = new ProfileMatch(null, 0.0);
            ritualFacingRad = double.NaN;
            ritualRootPos = null;
            leaderT = 0;
            lastRitualState = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
            preGame.SetRitual(lastRitualState, ritualMatch, string.Empty); // перезапуск показывает счёт заново (T111f4m)
        }

        /// <summary>Действие Login.RitualResult строк события LoginOutcome показывает
        /// результат счёта экрану (окно переходит на шаг цели строки, T111f4m); данные
        /// исхода (мерки, совпадение, журнал, калибровка сцены) шаг записал до события.</summary>
        internal void RitualResult()
        {
            preGame.SetRitual(lastRitualState, ritualMatch, ritualHint);
        }

        /// <summary>Действие Login.Enter строк события LoginOutcome: вход узнанного профиля —
        /// то, что делала ветка GreetReady (S60, S61). Вход (EnterAs) остаётся у фичи до
        /// шага входа цепочки (T111f8lf1): фича передаёт его параметром.</summary>
        internal void RitualEnter(Action<UserProfile, BodyMeasures?> enterAs)
        {
            enterAs(ritualMatch.Profile!, ritualMeasures); // профиль узнан в счёте (GreetReady) — не null
        }

        /// <summary>Действие Login.RemeasureDone строки события LoginOutcome шага Remeasure:
        /// то, что делала ветка RemeasureFinished после записи данных (S67, S111).
        /// Перезапись мерок остаётся у фичи до шага входа цепочки (T111f8lf1): фича
        /// передаёт её параметром.</summary>
        internal void RitualRemeasured(Action finishRemeasure)
        {
            CalibrateSceneFromRitual(ritualFrameScene); // ритуал калибрует сцену и в перезаписи мерок (S111)
            finishRemeasure();
        }

        /// <summary>Совпадение профиля после счёта: Known, Suggest или None — те же пороги,
        /// что решают ряд кнопок входа (PreGameChrome.Login.cs, UpdateLoginState); условия
        /// строк события LoginOutcome читают его по данным (T111f4).</summary>
        internal string MatchKind()
        {
            var (_, known, suggest) = LoginMatch(lastRitualState, ritualMatch, remeasureProfileId != null);
            return known ? "Known" : suggest ? "Suggest" : "None";
        }

        /// <summary>Вычисление совпадения профиля после счёта — одно на фичу и вид (T111f4):
        /// вид зовёт с полями ряда входа (UpdateLoginState), фича — с данными окна.</summary>
        internal static (bool Final, bool Known, bool Suggest) LoginMatch(RitualState state, ProfileMatch match, bool remeasureMode)
        {
            var final = !remeasureMode && (state.Phase == RitualPhase.Done || state.Phase == RitualPhase.TimedOut);
            var known = final && match.Profile != null && match.Similarity >= ProfileMatcher.KnownAt;
            var suggest = final && match.Profile != null && match.Similarity >= ProfileMatcher.SuggestAt;
            return (final, known, suggest);
        }
    }
}
