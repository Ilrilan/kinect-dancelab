// Тесты сущности DuoEntryOps (T111f8du3): вход вдвоём — узнавание демо-входа (слева «Аня»,
// справа по варианту), текст плашки шапки, заполнение демо-игрока из профиля, «Играть вдвоём»
// (признак «вдвоём», два игрока, сброс входа, плашка и переключатель, вход левого или меню).
// Хост сущности и вид до игры — локальные заглушки; окно не запускается.
using System;
using System.Collections.Generic;
using System.Linq;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;
using DuoSlotButtons = DanceLab.Player.DuoSlotButtons;

namespace DanceLab.View.Tests
{
    /// <summary>Заглушка окна для входа вдвоём (T111f8du3): ровно члены IDuoEntryHost;
    /// вызовы и записи собирает списком Calls.</summary>
    internal sealed class StubDuoEntryHost : IDuoEntryHost
    {
        public List<string> Calls { get; } = new List<string>();
        public readonly StubDuoProfiles ProfilesActions;

        public StubDuoEntryHost() => (ProfilesActions = new StubDuoProfiles()).Own(this); // операции записи ведут состояние хоста, как у окна (T112s-c5)

        public UserProfile?[] DuoSlotProfilesValue = new UserProfile?[2];
        public BodyMeasures?[] DuoRitualMeasuresValue = new BodyMeasures?[2];
        public bool DuoValue;
        public int PlayersCountValue = 1;
        public PlayerRun[] DuoPlayersValue = { new PlayerRun(), new PlayerRun() };
        public PlayerSlots LoginSlotsValue = new PlayerSlots();
        public CanonicalTrack? TrackValue = null;
        public ProfileStoreState ProfilesValue = ProfileStoreState.Empty;
        public DuoDemoMatchKind DemoMatchKindValue = DuoDemoMatchKind.Normal;
        public string? RemeasureProfileIdValue = "x";

        public UserProfile?[] DuoSlotProfiles => DuoSlotProfilesValue;
        public BodyMeasures?[] DuoRitualMeasures => DuoRitualMeasuresValue;
        public bool Duo { set { DuoValue = value; Calls.Add("Duo=true"); } }
        public int PlayersCount { get => PlayersCountValue; set { PlayersCountValue = value; Calls.Add("PlayersCount=" + value); } }
        public PlayerRun[] DuoPlayers => DuoPlayersValue;
        public PlayerSlots LoginSlots => LoginSlotsValue;
        public CanonicalTrack? Track => TrackValue;
        public ProfileStoreState Profiles { get => ProfilesValue; set => ProfilesValue = value; }
        public DuoDemoMatchKind DuoDemoMatchKind => DemoMatchKindValue;
        public string? RemeasureProfileId { set { RemeasureProfileIdValue = value; Calls.Add("RemeasureProfileId=null"); } }
        public void SaveProfiles() => Calls.Add("SaveProfiles");
        public void SetProfiles(ProfileStoreState profiles) => Calls.Add("SetProfiles");
        public void ResetDuoLogin() => Calls.Add("ResetDuoLogin");
        public void EnterAs(UserProfile profile, BodyMeasures? measures) => Calls.Add("EnterAs:" + profile.Name);
        public void ShowPreGame(bool on) => Calls.Add("ShowPreGame:" + on);
    }

    /// <summary>Записывающая заглушка вида до игры (ILoginView): шапка, переключатель игроков и показы экранов.</summary>
    internal sealed class StubDuoEntryView : ILoginView
    {
        public (bool On, string Text)? LastHeader { get; private set; }
        public void ShowGameRoot(bool on) { } // операция вида корня игры: в этих фактах не проверяется (T112s-c8a)
        public (bool Duo, int Count)? LastPlayersSwitch { get; private set; }
        public List<PreGameScreen> Shown { get; } = new List<PreGameScreen>();

        public System.Windows.FrameworkElement Root => null!;
        public void RefreshBandFrame() { }
        public PreGameScreen CurrentScreen => PreGameScreen.Login;
        public PreGameScreen ProfileReturnScreen => PreGameScreen.Records;
        public bool LoginDuoMode { get; set; }
        public void SetRitualScene(CanonicalFrame leader, CanonicalFrame? user, int count, string caption) { }
        public void SetRitual(RitualState state, ProfileMatch match, string hint) { }
        public void Show(PreGameScreen screen, string? remeasureProfileId = null) => Shown.Add(screen);
        public void SetSensor(bool running) { }
        public void SetLoginDuoCreateMode(bool on) { }
        public void SetDuoConfirmOffer(bool on) { }
        public void SetLoginDuo(bool on) { }
        public void SetDuoJoinOffer(bool on) { }
        public void SetRitualSceneDuo(CanonicalFrame leader, CanonicalFrame? left, CanonicalFrame? right, int count, string caption) { }
        public void SetRitualDuo(string heading, string note, string leftLine, double leftProgress01,
            DuoSlotButtons leftButtons, string rightLine, double rightProgress01,
            DuoSlotButtons rightButtons, bool playVisible) { }
        public void SetDuoHeader(bool on, string text) => LastHeader = (on, text);
        public void SetPlayersSwitch(bool duo, int playersCount) => LastPlayersSwitch = (duo, playersCount);
        public void OpenNewProfileScreen() { }
    }

    /// <summary>Заглушка фичи профилей: операции записи ведут состояние хоста-владельца (T112s-c5).</summary>
    internal sealed class StubDuoProfiles : IProfilesActions
    {
        private StubDuoEntryHost? owner;

        internal void Own(StubDuoEntryHost host) => owner = host;

        public void SaveProfiles() { }
        public void OpenProfiles() { }
        public void ApplyProfiles(bool openLibrary) { }

        public void ReplaceProfile(UserProfile profile) => owner!.ProfilesValue = new ProfileStoreState(
            owner.ProfilesValue.Profiles.Select(p => p.Id == profile.Id ? profile : p).ToList(), owner.ProfilesValue.CurrentId);

        public void SetCurrent(string id) => owner!.ProfilesValue = new ProfileStoreState(owner.ProfilesValue.Profiles, id);

        public void ClearCurrent() => owner!.ProfilesValue = new ProfileStoreState(owner.ProfilesValue.Profiles, null);
    }

    public class DuoEntryOpsTests
    {
        private static BodyMeasures Measures() => new BodyMeasures(1.70, 0.40, 0.30, 0.55, 0.85, 0.55, 10.0);
        private static UserProfile Profile(string name) => UserProfile.Create(name, "#224488", new DateTime(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc));
        private static UserProfile WithReference(UserProfile profile) => profile.WithVersion(Measures());
        private static ProfileStoreState Store(params UserProfile[] profiles) => new ProfileStoreState(profiles, null);
        private static (DuoEntryOps Ops, StubDuoEntryHost Host, StubDuoEntryView View) Make()
        {
            var host = new StubDuoEntryHost();
            var view = new StubDuoEntryView();
            return (new DuoEntryOps(host, view, () => host.ProfilesActions), host, view);
        }

        /// <summary>(1) Демо-вход слева всегда даёт «Аню» с высокой похожестью, даже если
        /// в хранилище есть и другие профили.</summary>
        [Fact]
        public void DemoDuoMatch_LeftSideIsAnya()
        {
            var (ops, host, _) = Make();
            host.ProfilesValue = Store(Profile("Аня"), Profile("Боря"));

            var match = ops.DemoDuoMatch(0);

            Assert.Equal("Аня", match.Profile!.Name);
            Assert.Equal(0.99, match.Similarity, 6);
        }

        /// <summary>(2) Демо-вход справа по варианту: без совпадения — совпадения нет,
        /// с предложением — узнан с похожестью между SuggestAt и KnownAt, обычный — как слева.</summary>
        [Fact]
        public void DemoDuoMatch_RightSideFollowsMatchKind()
        {
            var (ops, host, _) = Make();
            host.ProfilesValue = Store(Profile("Гость"));

            host.DemoMatchKindValue = DuoDemoMatchKind.RightNoMatch;
            Assert.Null(ops.DemoDuoMatch(1).Profile);

            host.DemoMatchKindValue = DuoDemoMatchKind.RightSuggest;
            Assert.Equal((ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2.0, ops.DemoDuoMatch(1).Similarity, 6);
            Assert.Equal("Гость", ops.DemoDuoMatch(1).Profile!.Name);

            host.DemoMatchKindValue = DuoDemoMatchKind.Normal;
            Assert.Equal(0.99, ops.DemoDuoMatch(1).Similarity, 6);
        }

        /// <summary>(3) Текст плашки шапки: оба имени через «и», одна пустая сторона — одно имя.</summary>
        [Fact]
        public void DuoHeaderText_JoinsBothNames_OrSingleName()
        {
            var (ops, host, _) = Make();
            host.DuoPlayersValue[0].Name = "Аня";
            host.DuoPlayersValue[1].Name = "Гость";
            Assert.Equal("Аня и Гость", ops.DuoHeaderText());

            host.DuoPlayersValue[1].Name = string.Empty;
            Assert.Equal("Аня", ops.DuoHeaderText());
        }

        /// <summary>(4) Заполнение демо-игрока берёт сторону, профиль и мерки профиля,
        /// счёт и покрытие попытки обнуляет.</summary>
        [Fact]
        public void FillDemoPlayer_TakesProfileMeasures_ZeroesScore()
        {
            var (ops, host, _) = Make();
            var profile = WithReference(Profile("Аня"));

            ops.FillDemoPlayer(0, PlayerSide.Left, profile);

            var run = host.DuoPlayersValue[0];
            Assert.Equal(PlayerSide.Left, run.Side);
            Assert.Equal(profile.Id, run.ProfileId);
            Assert.Equal("Аня", run.Name);
            Assert.Null(run.BodyId);
            Assert.True(run.Measures!.IsValid);
            Assert.Equal(0.85, run.LegM, 6);
            Assert.Null(run.Scorer);
            Assert.Null(run.LastScore);
            Assert.Equal(0, run.CoverageSum);
            Assert.Equal(0, run.CoverageCount);
            Assert.Null(run.LostSinceSec);
            Assert.Null(run.LastFrame);
            Assert.Null(run.LastComparison);
        }

        /// <summary>(5) «Играть вдвоём»: признак «вдвоём», два игрока (стороны, профиль и мерки
        /// своего места), сброс входа, плашка и переключатель игроков, левый игрок входит.</summary>
        [Fact]
        public void EnterDuo_SetsDuoAndBothPlayers_EntersLeft()
        {
            var (ops, host, view) = Make();
            var left = Profile("Аня");
            var leftMeasures = Measures();
            host.DuoSlotProfilesValue = new[] { left, (UserProfile?)null };
            host.DuoRitualMeasuresValue = new[] { (BodyMeasures?)leftMeasures, null };

            ops.EnterDuo();

            Assert.True(host.DuoValue);
            Assert.Equal(2, host.PlayersCountValue);
            Assert.Equal(PlayerSide.Left, host.DuoPlayersValue[0].Side);
            Assert.Equal(left.Id, host.DuoPlayersValue[0].ProfileId);
            Assert.Same(leftMeasures, host.DuoPlayersValue[0].Measures);
            Assert.Equal(PlayerSide.Right, host.DuoPlayersValue[1].Side);
            Assert.Null(host.DuoPlayersValue[1].ProfileId);
            Assert.Contains("ResetDuoLogin", host.Calls);
            Assert.Equal((true, "Аня"), view.LastHeader);
            Assert.Equal((true, 2), view.LastPlayersSwitch);
            Assert.Contains("EnterAs:Аня", host.Calls);
            Assert.DoesNotContain("SaveProfiles", host.Calls);
            Assert.DoesNotContain("ShowPreGame:True", host.Calls);
            Assert.Empty(view.Shown);
        }

        /// <summary>(6) «Играть вдвоём» без профиля на левом месте: вход левого не зовётся,
        /// идентификатор перезаписи сбрасывается, открываются главное меню и показ до игры.</summary>
        [Fact]
        public void EnterDuo_WithoutLeftProfile_OpensMenu()
        {
            var (ops, host, view) = Make();

            ops.EnterDuo();

            Assert.DoesNotContain(host.Calls, c => c.StartsWith("EnterAs:", StringComparison.Ordinal));
            Assert.Contains("RemeasureProfileId=null", host.Calls);
            Assert.Contains(PreGameScreen.Menu, view.Shown);
            Assert.Contains("ShowPreGame:True", host.Calls);
        }

        /// <summary>(7) «Играть вдвоём» с мерками правого места: профиль правого заменён
        /// версией в хранилище владельца (ReplaceProfile), текущим правый не становится,
        /// список сохранён (duel, раздел 4, T107c3).</summary>
        [Fact]
        public void EnterDuo_RightMeasures_ReplacesRightProfileInStore()
        {
            var (ops, host, view) = Make();
            var left = Profile("Аня");
            var right = Profile("Гость");
            var rightMeasures = Measures();
            host.ProfilesValue = new ProfileStoreState(new[] { left, right }, left.Id);
            host.DuoSlotProfilesValue = new[] { left, (UserProfile?)right };
            host.DuoRitualMeasuresValue = new[] { (BodyMeasures?)null, rightMeasures };

            ops.EnterDuo();

            var updated = host.ProfilesValue.Profiles.Single(p => p.Id == right.Id);
            Assert.Equal(0.85, updated.Reference!.LegM, 6); // мерки правого места дописаны версией
            Assert.Equal(left.Id, host.ProfilesValue.CurrentId); // текущим правый не становится
            Assert.Equal(2, host.ProfilesValue.Profiles.Count); // список сохранён
        }
    }
}
