using System;
using System.Collections.Generic;
using System.Linq;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;
using DuoSlotButtons = DanceLab.Player.DuoSlotButtons;

namespace DanceLab.View.Tests
{
    public partial class LoginFeatureTests
    {
        private static RitualState Waiting()
        {
            return new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
        }

        private static RitualState Done()
        {
            return new RitualState(RitualPhase.Done, 3, 1.0, null, null, false);
        }

        private static UserProfile Profile(string name)
        {
            return UserProfile.Create(name, "#224488", new DateTime(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc));
        }

        private static (LoginFeature, StubView, StubHost) Make(
            RitualState? last = null,
            bool loginDuoMode = false,
            bool ritualDemo = false)
        {
            var view = new StubView { LoginDuoMode = loginDuoMode };
            var host = new StubHost { RitualDemo = ritualDemo, LastRitualState = last ?? Waiting() };
            var feature = new LoginFeature(host, view, null, () => host.ProfilesActions, host.SceneCheckActions, host.Flow);
            return (feature, view, host);
        }

        /// <summary>Записывающая заглушка вида входа (ILoginView): собирает вызовы показа.</summary>
        private sealed class StubView : ILoginView
        {
            public List<string> Calls { get; } = new List<string>();
            public int SetRitualDuoCount;
            public bool LoginDuoMode { get; set; }

            /// <summary>Операция вида «показать или скрыть корень игры» (T112s-c8a): вызовы записываются.</summary>
            public List<bool> GameRootCalls { get; } = new List<bool>();
            public void ShowGameRoot(bool on) => GameRootCalls.Add(on);

            // Контракт Root — FrameworkElement, поэтому «без WPF» элемент невозможен: ленивая
            // заглушка создаёт Grid только на StaRunner-тестах (после восстановления среды
            // ApplyStage не падает с NRE), безоконные факты ShowGameRoot пишутся до него
            // (дополнение ревью T112s-c8).
            private System.Windows.Controls.Grid? root;
            public System.Windows.FrameworkElement Root => root ??= new System.Windows.Controls.Grid();
            public void RefreshBandFrame() { }
            public PreGameScreen CurrentScreen => PreGameScreen.Login;
            public PreGameScreen ProfileReturnScreen => PreGameScreen.Records;

            public void SetRitualScene(DanceLab.Core.Canonical.CanonicalFrame leader, DanceLab.Core.Canonical.CanonicalFrame? user, int count, string caption)
            {
                Calls.Add("SetRitualScene");
            }

            public void SetRitual(RitualState state, ProfileMatch match, string hint)
            {
                Calls.Add("SetRitual");
            }

            public void Show(PreGameScreen screen, string? remeasureProfileId = null)
            {
                Calls.Add("Show(" + screen + (remeasureProfileId == null ? "" : ", " + remeasureProfileId) + ")");
            }

            public void SetSensor(bool running)
            {
                Calls.Add("SetSensor(" + running + ")");
            }

            public void SetLoginDuoCreateMode(bool on)
            {
                Calls.Add("SetLoginDuoCreateMode(" + on + ")");
            }

            public void SetDuoConfirmOffer(bool on)
            {
                Calls.Add("SetDuoConfirmOffer(" + on + ")");
            }

            public void SetLoginDuo(bool on)
            {
                Calls.Add("SetLoginDuo(" + on + ")");
            }

            public void SetDuoJoinOffer(bool on)
            {
                Calls.Add("SetDuoJoinOffer(" + on + ")");
            }

            public void SetRitualSceneDuo(DanceLab.Core.Canonical.CanonicalFrame leader, DanceLab.Core.Canonical.CanonicalFrame? left,
                DanceLab.Core.Canonical.CanonicalFrame? right, int count, string caption)
            {
                Calls.Add("SetRitualSceneDuo");
            }

            public void SetRitualDuo(string heading, string note, string leftLine, double leftProgress01,
                DuoSlotButtons leftButtons, string rightLine, double rightProgress01,
                DuoSlotButtons rightButtons, bool playVisible)
            {
                SetRitualDuoCount++;
                Calls.Add("SetRitualDuo");
            }

            public void SetDuoHeader(bool on, string text)
            {
                Calls.Add("SetDuoHeader(" + on + ", " + text + ")");
            }

            public void SetPlayersSwitch(bool duo, int playersCount)
            {
                Calls.Add("SetPlayersSwitch(" + duo + ", " + playersCount + ")");
            }

            public void OpenNewProfileScreen()
            {
                Calls.Add("OpenNewProfileScreen");
            }
        }

        /// <summary>Записывающая заглушка окна (ILoginHost): общее состояние — простые поля,
        /// места входа — настоящие массивы ядра, действия окна — записи в Calls.</summary>
        private sealed class StubHost : ILoginHost
        {
            public StubHost() => ProfilesActions.Own(this); // операции записи профилей ведут состояние хоста (T112s-c5)

            public List<string> Calls { get; } = new List<string>();

            /// <summary>Раковина событий до игры: подаваемые команды проверяют тесты ответов.</summary>
            internal readonly FlowRecorder Flow = new FlowRecorder();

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
            public RitualLeader RitualLeader => null!;
            public int DuoDemoLeftId => 9001;
            public int DuoDemoRightId => 9002;

            public ProfileMatch DemoDuoMatch(int side) => new ProfileMatch(null, 0.0);

            public string DuoHeaderText() => "Аня и Гость";

            public void FillDemoPlayer(int index, PlayerSide side, UserProfile? profile)
            {
                Calls.Add("FillDemoPlayer(" + index + ")");
            }

            public int? PlayerId { get; set; }

            public void ApplyKnownBuilds()
            {
                Calls.Add("ApplyKnownBuilds");
            }

            // Чужие фичи — заглушки узких поверхностей (правило 9, T111f5b3).
            internal readonly LoginProfilesStub ProfilesActions = new LoginProfilesStub();
            internal readonly LoginSceneCheckStub SceneCheckActions = new LoginSceneCheckStub();
        }

        /// <summary>Записывающая раковина событий до игры (T111f4, шаг второй): собирает
        /// Emit фичи входа; состав подаваемых исходов проверяет машина окна.</summary>
        private sealed class FlowRecorder : IPreGameFlow
        {
            public List<string> Events { get; } = new List<string>();

            public void Emit(CommandKind kind, string? targetId)
            {
                Events.Add(kind + ":" + targetId);
            }
        }

        /// <summary>Заглушка фичи профилей: записи ведут состояние хоста-владельца (T112s-c5);
        /// зовётся фичей входа (правило 9, T111f5b3).</summary>
        private sealed class LoginProfilesStub : IProfilesActions
        {
            private StubHost? owner;

            /// <summary>Привязка владельца: операции записи ведут его состояние (T112s-c5).</summary>
            internal void Own(StubHost host) => owner = host;

            public List<string> Calls { get; } = new List<string>();

            public void SaveProfiles()
            {
            }

            public void OpenProfiles() => Calls.Add("OpenProfiles");

            public void ApplyProfiles(bool openLibrary) => Calls.Add("ApplyProfiles(" + openLibrary + ")");

            public void ReplaceProfile(UserProfile profile) => owner!.Profiles = new ProfileStoreState(
                owner.Profiles.Profiles.Select(p => p.Id == profile.Id ? profile : p).ToList(), owner.Profiles.CurrentId);

            public void SetCurrent(string id) => Calls.Add("SetCurrent " + id);

            public void ClearCurrent() => Calls.Add("ClearCurrent");
        }

        /// <summary>Заглушка фичи быстрой проверки: зовётся фичей входа (правило 9, T111f5b3).</summary>
        internal sealed class LoginSceneCheckStub : ISceneCheckActions
        {
            public List<string> Calls { get; } = new List<string>();

            public bool SceneCheckActive { get; set; }

            public double SceneCheckDoneUntil { get; set; }

            public void SaveScene()
            {
            }

            public void OpenSceneCheckAfterLogin() => Calls.Add("OpenSceneCheckAfterLogin");

            public void CalibrateSceneFromRitual(DanceLab.Capture.SceneInfo? frameScene) => Calls.Add("CalibrateSceneFromRitual");
        }
    }




}
