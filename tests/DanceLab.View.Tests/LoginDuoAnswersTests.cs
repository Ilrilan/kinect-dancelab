// LoginDuoAnswersTests.cs — факты ответов мест и входа сторон (T111f8lf3): «Это я» закрепляет
// предложенный профиль за местом и пересчитывает панель; «да» на место с предложением подаёт
// команду закрепления, «да» при двух готовых местах подаёт «Играть вдвоём»; «нет» на месте
// с профилем подаёт запрос «войти одному?», повторное «нет» снимает вопрос; «войти одному»
// с закреплённым профилем входит одним и сбрасывает вход вдвоём, без профиля открывает меню;
// кивок головы места подаёт тот же ответ, что и кнопка. Заглушки хоста, вида и поверхности
// фичи — свои, по образцу LoginDuoStepTests.cs.
using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class LoginDuoAnswersTests
    {
        private static UserProfile Profile(string name) => UserProfile.Create(name, "#224488", new DateTime(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc));
        private static ProfileMatch Match(UserProfile? profile, double similarity) => new ProfileMatch(profile, similarity);

        private static (LoginDuoAnswers Answers, StubView View, StubHost Host, StubFeature Feature, StubHost Flow) Make()
        {
            var host = new StubHost();
            var view = new StubView();
            var feature = new StubFeature();
            return (new LoginDuoAnswers(host, view, host, null, new DuoLogin(), feature), view, host, feature, host);
        }

        /// <summary>(1) «Это я» на месте с предложением закрепляет профиль за местом,
        /// снимает вопрос «войти одному?» и пересчитывает панель (T107c2, S21).</summary>
        [Fact]
        public void AcceptDuoSlot_SuggestedProfile_PinsAndUpdatesPanel()
        {
            var (answers, _, host, feature, _) = Make();
            var profile = Profile("Аня");
            host.DuoRitualFinished[0] = true;
            host.DuoRitualMatch[0] = Match(profile, ProfileMatcher.SuggestAt);
            answers.AcceptDuoSlot(PlayerSide.Left);
            Assert.Same(profile, host.DuoSlotProfiles[0]); // профиль закреплён за местом
            Assert.Equal(1, feature.UpdateDuoLoginPanelCount); // панель пересчитана
        }

        /// <summary>(2) Ответ «да» на место с предложением подаёт команду закрепления
        /// профиля за местом (T110aa, S19, T111f4).</summary>
        [Fact]
        public void ApplyDuoAnswer_YesOnSuggest_EmitsSlotAccept()
        {
            var (answers, _, host, _, flow) = Make();
            host.DuoRitualFinished[0] = true;
            host.DuoRitualMatch[0] = Match(Profile("Аня"), ProfileMatcher.SuggestAt);
            answers.ApplyDuoAnswer(0, yes: true);
            Assert.Equal(new[] { "Press:" + Targets.DuoSlotAccept("Left") }, flow.Events);
        }

        /// <summary>(3) Ответ «нет» на месте с закреплённым профилем подаёт запрос
        /// «войти одному?»; повторное «нет» снимает вопрос и пересчитывает панель без
        /// новых команд (S21).</summary>
        [Fact]
        public void ApplyDuoAnswer_NoOnProfilePlace_AsksSoloThenClearsQuestion()
        {
            var (answers, _, host, feature, flow) = Make();
            host.DuoRitualFinished[0] = true;
            host.DuoRitualMatch[0] = Match(null, 0.0);
            host.DuoSlotProfiles[0] = Profile("Аня");
            answers.ApplyDuoAnswer(0, yes: false);
            Assert.Equal(new[] { "Press:" + Targets.DuoAskSolo("Left") }, flow.Events);
            answers.AskSolo(PlayerSide.Left); // исполнение команды узлом потока
            Assert.True(host.DuoSoloAsked[0]); // вопрос показан в строке места
            answers.ApplyDuoAnswer(0, yes: false);
            Assert.False(host.DuoSoloAsked[0]); // повторное «нет» снимает вопрос (S21)
            Assert.Equal(2, feature.UpdateDuoLoginPanelCount); // панель пересчитана после снятия
        }

        /// <summary>(4) «Войти одному» с закреплённым профилем: ставит соло (вдвоём выключен,
        /// один игрок), сбрасывает вход вдвоём и входит профилем места (T107c2, S140).</summary>
        [Fact]
        public void EnterSolo_WithPinnedProfile_ResetsDuoAndEntersAs()
        {
            var (answers, _, host, feature, flow) = Make();
            var profile = Profile("Аня");
            host.Duo = true;
            host.PlayersCount = 2;
            host.DuoSlotProfiles[0] = profile;
            answers.EnterSolo(PlayerSide.Left);
            Assert.False(host.Duo);
            Assert.Equal(1, host.PlayersCount);
            Assert.Equal(1, feature.ResetDuoLoginCount); // вход вдвоём сброшен
            Assert.Single(feature.EnterAsCalls);
            Assert.Same(profile, feature.EnterAsCalls[0].Profile); // вход профилем места
            Assert.Empty(flow.Events); // вход идёт вызовом EnterAs, командой Press
        }

        /// <summary>(5) «Войти одному» без закреплённого профиля: главное меню и ступень
        /// до игры, входа нет (S140).</summary>
        [Fact]
        public void EnterSolo_WithoutProfile_ShowsMenuAndPreGame()
        {
            var (answers, view, host, feature, _) = Make();
            answers.EnterSolo(PlayerSide.Right);
            Assert.Empty(feature.EnterAsCalls); // входа нет
            Assert.Null(host.RemeasureProfileId); // режим перезаписи мерок снят
            Assert.Equal(new[] { PreGameScreen.Menu }, view.ShowCalls); // главное меню
            Assert.Equal(new[] { true }, feature.ShowPreGameCalls); // ступень до игры
        }

        /// <summary>(6) Кивок головы места подаёт тот же ответ, что и кнопка: место
        /// с предложением отвечает «да» командой закрепления (T110aa; живой путь —
        /// образец DuoNod регрессии DuoLoginHeadAnswers).</summary>
        [Fact]
        public void StepDuoHead_Nod_AnswersYesOnSuggest()
        {
            var (answers, _, host, _, flow) = Make();
            host.DuoRitualFinished[0] = true;
            host.DuoRitualMatch[0] = Match(Profile("Аня"), ProfileMatcher.SuggestAt);
            for (var n = 1; n <= 30; n++) answers.StepDuoHead(0, 1.0 / 30.0, Pose(1.6, n)); // база головы: секунда стойки
            Assert.Empty(flow.Events);
            for (var n = 31; n <= 35; n++) answers.StepDuoHead(0, 1.0 / 30.0, Pose(1.5, n)); // голова на 0,1 м ниже базы: кивок
            Assert.NotEmpty(flow.Events); // кивок дошёл до ответа места
            Assert.All(flow.Events, e => Assert.Equal("Press:" + Targets.DuoSlotAccept("Left"), e));
        }

        /// <summary>Поза тела места: та же геометрия, что в LoginDuoStepTests (суставы рук
        /// обязательны: GestureTracker считает человека только с локтями и запястьями).</summary>
        private static ReconstructedPose Pose(double headY, long n) => new ReconstructedPose(33333L * (n + 1), new[]
        {
            new ReconstructedJoint("Head", -0.9, headY, 2.5, JointOrigin.Measured, 0.9),
            new ReconstructedJoint("ShoulderLeft", -1.1, 1.2, 2.5, JointOrigin.Measured, 0.9),
            new ReconstructedJoint("ShoulderRight", -0.7, 1.2, 2.5, JointOrigin.Measured, 0.9),
            new ReconstructedJoint("ElbowLeft", -1.15, 0.95, 2.5, JointOrigin.Measured, 0.9),
            new ReconstructedJoint("ElbowRight", -0.65, 0.95, 2.5, JointOrigin.Measured, 0.9),
            new ReconstructedJoint("WristLeft", -1.15, 0.75, 2.5, JointOrigin.Measured, 0.9),
            new ReconstructedJoint("WristRight", -0.65, 0.75, 2.5, JointOrigin.Measured, 0.9),
            new ReconstructedJoint("SpineBase", -0.9, 1.0, 2.5, JointOrigin.Measured, 0.9),
        });

        /// <summary>Заглушка поверхности фичи (IDuoAnswersActions): считает вызовы, записывает аргументы.</summary>
        private sealed class StubFeature : IDuoAnswersActions
        {
            public int UpdateDuoLoginPanelCount { get; private set; }
            public int ResetDuoLoginCount { get; private set; }
            public List<(UserProfile Profile, BodyMeasures? Measures)> EnterAsCalls { get; } = new List<(UserProfile, BodyMeasures?)>();
            public List<bool> ShowPreGameCalls { get; } = new List<bool>();

            public void UpdateDuoLoginPanel() => UpdateDuoLoginPanelCount++;
            public void ResetDuoLogin() => ResetDuoLoginCount++;
            public void EnterAs(UserProfile profile, BodyMeasures? measures) => EnterAsCalls.Add((profile, measures));
            public void ShowPreGame(bool on) => ShowPreGameCalls.Add(on);
            public void SwitchLoginMode(bool toDuo) { }
            public void OpenProfiles() { }
        }

        /// <summary>Записывающая заглушка вида входа (ILoginView): показы экранов.</summary>
        private sealed class StubView : ILoginView
        {
            public List<PreGameScreen> ShowCalls { get; } = new List<PreGameScreen>();

            public System.Windows.FrameworkElement Root => null!;
            public void RefreshBandFrame() { }
            public PreGameScreen CurrentScreen => PreGameScreen.Login;
            public PreGameScreen ProfileReturnScreen => PreGameScreen.Records;
            public bool LoginDuoMode { get; set; }

            public void SetRitualScene(DanceLab.Core.Canonical.CanonicalFrame leader, DanceLab.Core.Canonical.CanonicalFrame? user, int count, string caption) { }
            public void SetRitual(RitualState state, ProfileMatch match, string hint) { }
            public void Show(PreGameScreen screen, string? remeasureProfileId = null) => ShowCalls.Add(screen);
            public void SetSensor(bool running) { }
            public void SetLoginDuoCreateMode(bool on) { }
            public void SetDuoConfirmOffer(bool on) { }
            public void SetLoginDuo(bool on) { }
            public void SetDuoJoinOffer(bool on) { }
            public void SetRitualSceneDuo(DanceLab.Core.Canonical.CanonicalFrame leader, DanceLab.Core.Canonical.CanonicalFrame? left, DanceLab.Core.Canonical.CanonicalFrame? right, int count, string caption) { }
            public void SetRitualDuo(string heading, string note, string leftLine, double leftProgress01, PreGameChrome.DuoSlotButtons leftButtons, string rightLine, double rightProgress01, PreGameChrome.DuoSlotButtons rightButtons, bool playVisible) { }
            public void SetDuoHeader(bool on, string text) { }
            public void SetPlayersSwitch(bool duo, int playersCount) { }
            public void OpenNewProfileScreen() { }
        }

        /// <summary>Заглушка окна (ILoginHost) и раковины событий (IPreGameFlow): общее состояние —
        /// простые поля, счёт и руководитель — настоящие типы ядра, подаваемые события записываются.</summary>
        private sealed class StubHost : ILoginHost, IPreGameFlow
        {
            public List<string> Events { get; } = new List<string>();

            public Stage Stage { get; set; } = Stage.Play;
            public RitualState LastRitualState { get; set; } = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
            public Options Opts => null!;
            public PlayerSession? Session { get; set; }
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

            public void Emit(CommandKind kind, string? targetId) => Events.Add(kind + ":" + targetId);
        }
    }
}
