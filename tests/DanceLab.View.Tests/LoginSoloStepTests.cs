// LoginSoloStepTests.cs — факты шага счёта соло входа (T111f8lf1): тик без сенсора идёт по
// времени и по окончании подаёт событие LoginOutcome; MatchKind по данным совпадения; исход
// RitualResult показывает записанные данные виду; RitualEnter зовёт вход фичи с узнанным
// профилем; пороги статического LoginMatch. Заглушки хоста и вида — по образцу
// LoginFeatureTests.Helpers.cs; у шага настоящий руководитель и демо-поза, поэтому счёт
// доходит до исхода (путь доказан тестами RitualDemoTests).
using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;
using PlayerTrial;
using Xunit;
using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;

namespace DanceLab.View.Tests
{
    public class LoginSoloStepTests
    {
        private static RitualState Done() => new RitualState(RitualPhase.Done, 3, 1.0, null, null, false);
        private static UserProfile Profile(string name) => UserProfile.Create(name, "#224488", new DateTime(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc));
        private static ProfileMatch Match(UserProfile? profile, double similarity) => new ProfileMatch(profile, similarity);
        private static (LoginSoloStep Step, StubView View, StubHost Host, FlowRecorder Flow) Make()
        {
            var view = new StubView();
            var host = new StubHost { RitualDemo = true }; // без сенсора: счёт ведёт демо-руководитель
            return (new LoginSoloStep(host, view, host.Flow, null, () => host.ProfilesActions, host.SceneCheckActions, new RitualCountBox()), view, host, host.Flow);
        }

        private static void RunToEnd(LoginSoloStep step, FlowRecorder flow) { for (var i = 0; i < 300 && flow.Events.Count == 0; i++) { step.StepRitual(0.1); } }

        /// <summary>(1) Тик без сенсора идёт по времени демо-руководителя: сначала только
        /// показ сцены, по окончании счёта — одно событие LoginOutcome (Done), запись
        /// окончания и калибровка сцены (S63, S111, T111f8k).</summary>
        [Fact]
        public void StepRitual_CountsByTime_AndEmitsLoginOutcome()
        {
            var (step, view, host, flow) = Make();
            step.StepRitual(0.1);
            Assert.Empty(flow.Events); // счёт идёт: исхода ещё нет
            Assert.True(view.SetRitualSceneCount > 0); // сцена показывается каждый тик
            RunToEnd(step, flow);
            Assert.Equal("LoginOutcome:" + RitualOutcomes.Done, flow.Events[0]);
            Assert.Single(flow.Events); // совпадение пустое: приветствие не подаётся
            Assert.True(host.RitualFinished);
            Assert.Equal(RitualPhase.Done, host.LastRitualState.Phase);
            Assert.Contains("CalibrateSceneFromRitual", host.SceneCheckActions.Calls);
        }

        /// <summary>(2) MatchKind по данным совпадения после оконченного счёта:
        /// профиль узнан — Known, предложен — Suggest, совпадения нет — None.</summary>
        [Fact]
        public void MatchKind_FollowsMatchData()
        {
            var host = new StubHost { LastRitualState = Done(), RitualMatch = Match(Profile("Аня"), 1.0) };
            var step = new LoginSoloStep(host, new StubView(), host.Flow, null, () => host.ProfilesActions, host.SceneCheckActions, new RitualCountBox());
            Assert.Equal("Known", step.MatchKind());
            host.RitualMatch = Match(Profile("Боря"), (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2);
            Assert.Equal("Suggest", step.MatchKind());
            host.RitualMatch = Match(null, 0.0);
            Assert.Equal("None", step.MatchKind());
        }

        /// <summary>(3) Исход RitualResult показывает записанные данные результата виду:
        /// состояние и совпадение последнего тика счёта (T111f4m).</summary>
        [Fact]
        public void RitualResult_ShowsRecordedOutcome()
        {
            var (step, view, host, flow) = Make();
            RunToEnd(step, flow);
            var stateBefore = host.LastRitualState;
            var matchBefore = host.RitualMatch;
            step.RitualResult();
            var shown = view.LastSetRitual!.Value;
            Assert.Same(stateBefore, shown.State);
            Assert.Same(matchBefore.Profile, shown.Match.Profile);
            Assert.Equal(matchBefore.Similarity, shown.Match.Similarity);
        }

        /// <summary>(4) Исход RitualEnter зовёт вход фичи с узнанным профилем и мерками
        /// счёта (S60, S61).</summary>
        [Fact]
        public void RitualEnter_EntersMatchedProfile()
        {
            var (step, _, host, _) = Make();
            var profile = Profile("Аня");
            host.LastRitualState = Done();
            host.RitualMatch = Match(profile, 1.0);
            host.RitualMeasures = RitualDemo.StanceMeasures();
            UserProfile? entered = null;
            BodyMeasures? enteredMeasures = null;
            step.RitualEnter((p, m) => { entered = p; enteredMeasures = m; });
            Assert.Same(profile, entered);
            Assert.Same(host.RitualMeasures, enteredMeasures);
        }

        /// <summary>(5) Пороги LoginMatch — пороги рядов кнопок вида: на KnownAt профиль
        /// узнан, ниже KnownAt и не ниже SuggestAt — предложен, ниже SuggestAt или без
        /// профиля — совпадения нет; в перезаписи мерок финальной фазы нет.</summary>
        [Fact]
        public void LoginMatch_UsesMatcherThresholds()
        {
            var state = Done();
            var profile = Profile("Аня");
            var known = LoginSoloStep.LoginMatch(state, Match(profile, ProfileMatcher.KnownAt), false);
            Assert.True(known.Final);
            Assert.True(known.Known);
            Assert.True(known.Suggest);
            var between = LoginSoloStep.LoginMatch(
                state, Match(profile, (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2), false);
            Assert.False(between.Known);
            Assert.True(between.Suggest);
            Assert.False(LoginSoloStep.LoginMatch(state, Match(profile, ProfileMatcher.SuggestAt / 2), false).Suggest);
            Assert.False(LoginSoloStep.LoginMatch(state, Match(null, 1.0), false).Known);
            var remeasure = LoginSoloStep.LoginMatch(state, Match(profile, 1.0), true);
            Assert.False(remeasure.Final);
            Assert.False(remeasure.Known);
        }

        /// <summary>Ящик счётчика ритуала: поверхность ILoginRitualCount для шага (T111f8lf1).</summary>
        private sealed class RitualCountBox : ILoginRitualCount
        {
            public LoginRitual RitualCount { get; set; } = new LoginRitual();
        }

        /// <summary>Записывающая заглушка вида входа (ILoginView): счёт показов сцены и последний показ счёта.</summary>
        private sealed class StubView : ILoginView
        {
            public int SetRitualSceneCount { get; private set; }
            public (RitualState State, ProfileMatch Match, string Hint)? LastSetRitual { get; private set; }

            public System.Windows.FrameworkElement Root => null!;
            public void RefreshBandFrame() { }
            public PreGameScreen CurrentScreen => PreGameScreen.Login;
            public PreGameScreen ProfileReturnScreen => PreGameScreen.Records;
            public bool LoginDuoMode { get; set; }

            public void SetRitualScene(DanceLab.Core.Canonical.CanonicalFrame leader, DanceLab.Core.Canonical.CanonicalFrame? user, int count, string caption) => SetRitualSceneCount++;
            public void SetRitual(RitualState state, ProfileMatch match, string hint) => LastSetRitual = (state, match, hint);
            public void Show(PreGameScreen screen, string? remeasureProfileId = null) { }
            public void SetSensor(bool running) { }
            public void SetLoginDuoCreateMode(bool on) { }
            public void SetDuoConfirmOffer(bool on) { }
            public void SetLoginDuo(bool on) { }
            public void SetDuoJoinOffer(bool on) { }
            public void SetRitualSceneDuo(DanceLab.Core.Canonical.CanonicalFrame leader, DanceLab.Core.Canonical.CanonicalFrame? left, DanceLab.Core.Canonical.CanonicalFrame? right, int count, string caption) { }
            public void SetRitualDuo(string heading, string note, string leftLine, double leftProgress01, DuoSlotButtons leftButtons, string rightLine, double rightProgress01, DuoSlotButtons rightButtons, bool playVisible) { }
            public void SetDuoHeader(bool on, string text) { }
            public void SetPlayersSwitch(bool duo, int playersCount) { }
            public void OpenNewProfileScreen() { }
        }

        /// <summary>Заглушка окна (ILoginHost): общее состояние — простые поля, счёт и руководитель —
        /// настоящие типы ядра (тик доходит до исхода, как в RitualDemoTests).</summary>
        private sealed class StubHost : ILoginHost
        {
            internal readonly FlowRecorder Flow = new FlowRecorder();
            internal readonly StubProfiles ProfilesActions = new StubProfiles();
            internal readonly StubSceneCheck SceneCheckActions = new StubSceneCheck();

            public Stage Stage { get; set; } = Stage.Play;
            public RitualState LastRitualState { get; set; } = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
            public Options Opts => null!;
            public PlayerSession? Session => null;
            public UiMode UiMode => UiMode.Debug;
            public ProfileStoreState Profiles { get; set; } = ProfileStoreState.Empty;
            public DanceLab.Core.Canonical.CanonicalTrack? Track { get; set; }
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
            public int? DuoDemoRightBodyId { get; set; }
            public Action<string>? SaySink => null;
            public int LoginDemoPeople => -1;
            public System.Windows.Controls.DockPanel PlayRoot => null!;
            public RitualLeader RitualLeader { get; } = new RitualLeader(TuningSettings.DefaultHoldSec);
            public int DuoDemoLeftId => 9001;
            public int DuoDemoRightId => 9002;
            public int? PlayerId { get; set; }

            public ProfileMatch DemoDuoMatch(int side) => new ProfileMatch(null, 0.0);
            public void EnterDuo() { }
            public string DuoHeaderText() => string.Empty;
            public void FillDemoPlayer(int index, PlayerSide side, UserProfile? profile) { }
            public void ApplyKnownBuilds() { }
        }

        /// <summary>Записывающая раковина событий до игры: состав подаваемых исходов проверяют факты (T111f4).</summary>
        private sealed class FlowRecorder : IPreGameFlow
        {
            public List<string> Events { get; } = new List<string>();
            public void Emit(CommandKind kind, string? targetId) => Events.Add(kind + ":" + targetId);
        }

        /// <summary>Заглушка фичи профилей: фабрика передаётся лениво, шаг счёта её не зовёт (T111f8lf1).</summary>
        internal sealed class StubProfiles : IProfilesActions
        {
            public void SaveProfiles() { }
            public void OpenProfiles() { }
            public void ApplyProfiles(bool openLibrary) { }
        }

        /// <summary>Заглушка фичи быстрой проверки: калибровку по окончании счёта записывает (S111).</summary>
        internal sealed class StubSceneCheck : ISceneCheckActions
        {
            public List<string> Calls { get; } = new List<string>();
            public bool SceneCheckActive { get; set; }
            public double SceneCheckDoneUntil { get; set; }
            public void SaveScene() { }
            public void OpenSceneCheckAfterLogin() { }
            public void CalibrateSceneFromRitual(DanceLab.Capture.SceneInfo? frameScene) => Calls.Add("CalibrateSceneFromRitual");
        }
    }
}
