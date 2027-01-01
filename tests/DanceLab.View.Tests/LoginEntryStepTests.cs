// LoginEntryStepTests.cs — факты входа и смены режима с тиком входа (T111f8lf4): показ входа
// сбрасывает счётчики ритуала, час последнего тика и совпадение и открывает экран входа;
// сброс входа вдвоём обнуляет места, флаги и закреплённые профили, зовёт ApplyKnownBuilds
// и прячет вопрос; вход вдвоём не активен при перезаписи мерок; тик входа стоит при
// замороженных часах и вне ступени «до игры»; смена режима на одиночный прячет предложение
// и вопрос; двое в кадре при неоконченном счёте показывают вопрос. Заглушки хоста и вида —
// по образцу LoginDuoAnswersTests.cs.
using System;
using System.Collections.Generic;
using DanceLab.Capture;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class LoginEntryStepTests
    {
        private static UserProfile Profile(string name) => UserProfile.Create(name, "#224488", new DateTime(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc));
        private static ProfileMatch Match(UserProfile? profile, double similarity) => new ProfileMatch(profile, similarity);

        private static (LoginEntryStep Entry, StubView View, StubHost Host, LoginRitual Count) Make()
        {
            var host = new StubHost();
            var view = new StubView();
            var count = new LoginRitual();
            var duoLogin = new DuoLogin();
            var solo = new LoginSoloStep(host, view, host, null, new StubSceneCheck(), new RitualBox());
            var duoStep = new LoginDuoStep(host, view, host, null, duoLogin);
            var answers = new LoginDuoAnswers(host, view, host, null, duoLogin, new StubFeature());
            var entry = new LoginEntryStep(host, view, null, count, duoLogin, solo, duoStep, answers);
            return (entry, view, host, count);
        }

        /// <summary>(1) Показ входа сбрасывает счётчики ритуала (часы отсутствия — чистый лист),
        /// час последнего тика и совпадение, открывает экран входа (S58, S59).</summary>
        [Fact]
        public void ShowLogin_ResetsRitualCountersAndClock_OpensLoginScreen()
        {
            var (entry, view, host, count) = Make();
            host.RitualLastTickUtc = DateTime.UtcNow;
            host.RitualMatch = Match(Profile("Аня"), 0.9);
            count.Step(10.0, new RitualTracker(), 1.0, false, null, string.Empty, 0.0, 1.0, false, Match(null, 0.0), Array.Empty<UserProfile>()); // часы отсутствия: 10 c больше GraceSec
            entry.ShowLogin();
            Assert.Equal(DateTime.MinValue, host.RitualLastTickUtc); // час последнего тика сброшен
            Assert.Null(host.RitualMatch.Profile); // совпадение с чистого листа
            Assert.Equal(0.0, host.RitualMatch.Similarity);
            var step = count.Step(0.1, new RitualTracker(), 1.0, false, null, string.Empty, 0.0, 1.0, false, Match(null, 0.0), Array.Empty<UserProfile>());
            Assert.Equal(1.0, step.LeaderT); // часы отсутствия с чистого листа: без сброса вернулся бы 0
            Assert.Equal(new[] { PreGameScreen.Login }, view.ShowCalls); // экран входа открыт
        }

        /// <summary>Операция вида «показать или скрыть корень игры» (ревью T112s-c8, замечание 1):
        /// уход из игры скрывает корень, вход в игру показывает; факт записывается до NRE
        /// от Root безоконной заглушки, поэтому вызов ShowPreGame идёт через Record.Exception.
        /// Падает, если операция не вызывается или получает не тот признак.</summary>
        [Fact] public void ShowPreGame_GameRootHiddenPreGame_ShownInPlay()
        {
            var (entry, view, host, _) = Make();

            Record.Exception(() => entry.ShowPreGame(true));

            Assert.Equal(new[] { false }, view.GameRootCalls); // уход из игры: корень скрыт

            Record.Exception(() => entry.ShowPreGame(false));

            Assert.Equal(new[] { false, true }, view.GameRootCalls); // вход в игру: корень показан
        }

        /// <summary>(2) Сброс входа вдвоём: слоты пересозданы, флаги и закреплённые профили
        /// обнулены, ApplyKnownBuilds зовётся, вопрос «Играем вдвоём?» скрыт (T107c).</summary>
        [Fact]
        public void ResetDuoLogin_ClearsFlagsAndProfiles_CallsKnownBuilds()
        {
            var (entry, view, host, _) = Make();
            var oldSlots = host.LoginSlots;
            host.DuoSlotProfiles[0] = Profile("Аня");
            host.DuoSlotChoosing = 1;
            host.DuoSlotCreating = 0;
            host.DuoConfirmDeclined = true;
            host.DuoSoloAsked[0] = true;
            entry.ResetDuoLogin();
            Assert.NotSame(oldSlots, host.LoginSlots); // слоты пересозданы
            Assert.Null(host.DuoSlotProfiles[0]); // закреплённые профили обнулены
            Assert.Null(host.DuoSlotProfiles[1]);
            Assert.Null(host.DuoSlotChoosing);
            Assert.Null(host.DuoSlotCreating);
            Assert.False(host.DuoConfirmDeclined);
            Assert.False(host.DuoSoloAsked[0]);
            Assert.Equal(1, host.KnownBuildsCount); // ApplyKnownBuilds зовётся (S131, T131b1)
            Assert.All(view.ConfirmOfferCalls, b => Assert.False(b)); // вопрос «Играем вдвоём?» скрыт
            Assert.All(view.LoginDuoCalls, b => Assert.False(b));
            Assert.All(view.LoginDuoCreateModeCalls, b => Assert.False(b));
        }

        /// <summary>(3) Вход вдвоём не активен при перезаписи мерок, даже если режим
        /// включён: перезапись всегда одиночная (T107c2).</summary>
        [Fact]
        public void DuoLoginEngaged_OffDuringRemeasure()
        {
            var (entry, view, host, _) = Make();
            host.RemeasureProfileId = "p1";
            view.LoginDuoMode = true;
            Assert.False(entry.DuoLoginEngaged());
        }

        /// <summary>(4) Тик входа стоит, когда часы заморожены или ступень не «до игры»:
        /// час последнего тика не трогается (S66, T70).</summary>
        [Fact]
        public void UpdateRitual_StandsWhenFrozenOrOffPreGameStage()
        {
            var (entry, view, host, _) = Make();
            host.Stage = Stage.PreGame;
            view.CurrentScreen = PreGameScreen.Login;
            host.RitualFrozen = true;
            entry.UpdateRitual();
            Assert.Equal(DateTime.MinValue, host.RitualLastTickUtc); // часы заморожены: тика нет
            host.RitualFrozen = false;
            host.Stage = Stage.Play;
            entry.UpdateRitual();
            Assert.Equal(DateTime.MinValue, host.RitualLastTickUtc); // ступень не «до игры»: тика нет
        }

        /// <summary>(5) Смена режима на одиночный прячет предложение «Войти вдвоём» и
        /// вопрос «Играем вдвоём?» (duel, раздел 4, T107c2, T110z1).</summary>
        [Fact]
        public void SwitchLoginMode_ToSolo_HidesJoinOfferAndQuestion()
        {
            var (entry, view, host, _) = Make();
            entry.SwitchLoginMode(toDuo: false);
            Assert.Equal(new[] { false }, view.JoinOfferCalls); // предложение скрыто
            Assert.All(view.ConfirmOfferCalls, b => Assert.False(b)); // вопрос скрыт в обоих режимах
            Assert.All(view.LoginDuoCalls, b => Assert.False(b));
        }

        /// <summary>(6) Двое в кадре при неоконченном счёте показывают вопрос «Играем
        /// вдвоём?» без самопереключения (duel, T110z1, S16).</summary>
        [Fact]
        public void UpdateLoginMode_TwoPeopleBeforeDone_ShowsQuestion()
        {
            var (entry, view, host, _) = Make();
            host.RitualDemo = true;
            host.LoginDemoPeople = 2; // зацепка проверок: число людей на входе
            entry.UpdateLoginMode(0.0);
            Assert.Equal(new[] { false }, view.JoinOfferCalls); // самопереключения нет
            Assert.Equal(new[] { true }, view.ConfirmOfferCalls); // вопрос показан
        }

        /// <summary>Ящик счётчика ритуала: поверхность ILoginRitualCount для шага счёта соло.</summary>
        private sealed class RitualBox : ILoginRitualCount { public LoginRitual RitualCount { get; set; } = new LoginRitual(); }

        /// <summary>Заглушка поверхности фичи быстрой проверки (ISceneCheckActions): ничего не делает.</summary>
        private sealed class StubSceneCheck : ISceneCheckActions { public void SaveScene() { } public bool SceneCheckActive { get; set; } public double SceneCheckDoneUntil { get; set; } public void OpenSceneCheckAfterLogin() { } public void CalibrateSceneFromRitual(SceneInfo? frameScene) { } }

        /// <summary>Заглушка поверхности фичи для ответов мест (IDuoAnswersActions): ничего не делает.</summary>
        private sealed class StubFeature : IDuoAnswersActions
        {
            public void UpdateDuoLoginPanel() { }
            public void ResetDuoLogin() { }
            public void EnterAs(UserProfile profile, BodyMeasures? measures) { }
            public void ShowPreGame(bool on) { }
            public void SwitchLoginMode(bool toDuo) { }
            public void OpenProfiles() { }
        }

        /// <summary>Записывающая заглушка вида входа (ILoginView): показы экранов, вопросы и режимы.</summary>
        private sealed class StubView : ILoginView
        {
            public List<PreGameScreen> ShowCalls { get; } = new List<PreGameScreen>();
            public List<bool> JoinOfferCalls { get; } = new List<bool>();
            public List<bool> ConfirmOfferCalls { get; } = new List<bool>();
            public List<bool> LoginDuoCalls { get; } = new List<bool>();
            public List<bool> LoginDuoCreateModeCalls { get; } = new List<bool>();

            /// <summary>Операция вида «показать или скрыть корень игры» (T112s-c8a): вызовы записываются.</summary>
            public List<bool> GameRootCalls { get; } = new List<bool>(); public void ShowGameRoot(bool on) => GameRootCalls.Add(on);

            public System.Windows.FrameworkElement Root => null!;
            public void RefreshBandFrame() { }
            public PreGameScreen CurrentScreen { get; set; } = PreGameScreen.Login;
            public PreGameScreen ProfileReturnScreen => PreGameScreen.Records;
            public bool LoginDuoMode { get; set; }

            public void SetRitualScene(DanceLab.Core.Canonical.CanonicalFrame leader, DanceLab.Core.Canonical.CanonicalFrame? user, int count, string caption) { }
            public void SetRitual(RitualState state, ProfileMatch match, string hint) { }
            public void Show(PreGameScreen screen, string? remeasureProfileId = null) => ShowCalls.Add(screen);
            public void SetSensor(bool running) { }
            public void SetLoginDuoCreateMode(bool on) => LoginDuoCreateModeCalls.Add(on);
            public void SetDuoConfirmOffer(bool on) => ConfirmOfferCalls.Add(on);
            public void SetLoginDuo(bool on) => LoginDuoCalls.Add(on);
            public void SetDuoJoinOffer(bool on) => JoinOfferCalls.Add(on);
            public void SetRitualSceneDuo(DanceLab.Core.Canonical.CanonicalFrame leader, DanceLab.Core.Canonical.CanonicalFrame? left, DanceLab.Core.Canonical.CanonicalFrame? right, int count, string caption) { }
            public void SetRitualDuo(string heading, string note, string leftLine, double leftProgress01, DuoSlotButtons leftButtons, string rightLine, double rightProgress01, DuoSlotButtons rightButtons, bool playVisible) { }
            public void SetDuoHeader(bool on, string text) { }
            public void SetPlayersSwitch(bool duo, int playersCount) { }
            public void OpenNewProfileScreen() { }
        }

        /// <summary>Заглушка окна для четырёх потребителей Make (ILoginEntryStepHost,
        /// ILoginSoloStepHost, ILoginDuoStepHost, ILoginDuoAnswersHost) и раковины событий
        /// (IPreGameFlow): общее состояние — простые поля, подаваемые события записываются.</summary>
        private sealed class StubHost : ILoginEntryStepHost, ILoginSoloStepHost, ILoginDuoStepHost, ILoginDuoAnswersHost, IPreGameFlow
        {
            public int KnownBuildsCount { get; private set; }

            public Stage Stage { get; set; } = Stage.Play;
            public RitualState LastRitualState { get; set; } = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
            public PlayerSession? Session { get; set; }
            public UiMode UiMode { get; set; } = UiMode.Game;
            public ProfileStoreState Profiles { get; set; } = ProfileStoreState.Empty;
            public bool Duo { get; set; }
            public int PlayersCount { get; set; }
            public PlayerSlots LoginSlots { get; set; } = new PlayerSlots();
            public RitualTracker Ritual { get; set; } = new RitualTracker();
            public double RitualT { get; set; }
            public double LeaderT { get; set; }
            public bool RitualFinished { get; set; }
            public bool RitualFrozen { get; set; }
            public DateTime RitualLastTickUtc { get; set; }
            public ProfileMatch RitualMatch { get; set; } = new ProfileMatch(null, 0.0);
            public BodyMeasures? RitualMeasures { get; set; }
            public bool RitualDemo { get; set; }
            public bool RitualDemoStand { get; set; }
            public string? RemeasureProfileId { get; set; }
            public double FloorYm => 0.0;
            public double RitualFacingRad { get; set; } = double.NaN;
            public DanceLab.Core.Scene.Vec3? RitualRootPos { get; set; }
            public RitualTracker[] DuoRitual { get; set; } = new[] { new RitualTracker(), new RitualTracker() };
            public RitualState[] DuoRitualState { get; } = new[] { new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false), new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false) };
            public ProfileMatch[] DuoRitualMatch { get; } = new[] { new ProfileMatch(null, 0.0), new ProfileMatch(null, 0.0) };
            public bool[] DuoRitualFinished { get; } = new[] { false, false };
            public UserProfile?[] DuoSlotProfiles { get; } = new UserProfile?[2];
            public bool[] DuoSoloAsked { get; } = new[] { false, false };
            public int? DuoSlotChoosing { get; set; }
            public int? DuoSlotCreating { get; set; }
            public bool DuoConfirmDeclined { get; set; }
            public bool DuoLoginDemo { get; set; }
            public Action<string>? SaySink => null;
            public int LoginDemoPeople { get; set; } = -1;
            public RitualLeader RitualLeader { get; } = new RitualLeader(TuningSettings.DefaultHoldSec);
            public int DuoDemoLeftId => 9001;
            public int DuoDemoRightId => 9002;
            public int? PlayerId { get; set; }

            public ProfileMatch DemoDuoMatch(int side) => new ProfileMatch(null, 0.0);
            public void ApplyKnownBuilds() => KnownBuildsCount++;

            public void Emit(CommandKind kind, string? targetId) { }
        }
    }
}
