// T111f5b: фича входа без окна (specs/player/trial-architecture.md, шаблон выноса, пункт 6):
// записывающие заглушки ILoginView и ILoginHost; после вызова метода фичи заглушки показали
// ожидаемые вызовы вида и окна с ожидаемыми аргументами, состояние фичи и заглушек — как в
// сегодняшнем коде. Тела — в StaRunner: заглушки держат WPF-элементы (Root, PlayRoot), а WPF
// требует STA. Методы с сессией сенсора, часами реального времени и медиа (UpdateRitual,
// StepRitual, StepRitualDuo) без окна не проверяются — перечислены в отчёте задачи.

using System;
using System.Collections.Generic;
using System.Linq;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using PlayerTrial;
using Xunit;
using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;

namespace DanceLab.View.Tests
{
    /// <summary>Фича входа (LoginFeature) с подставными поверхностями: режимы входа, вопрос
    /// «Играем вдвоём?», кнопки и строки мест, ответы мест, вход одним, сброс входа.</summary>
    public class LoginFeatureTests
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

        /// <summary>Факт: поверхность входа (T111f5b3-2) — ShowPreGame и ProfileLegM ведут к
        /// методам фичи: ступень меняется тем же путём, длина ноги — из эталона трека.</summary>
        [Fact]
        public void LoginActions_SurfaceMembers_ForwardToFeature()
        {
            StaRunner.Run(() =>
            {
                var (feature, _, host) = Make();
                host.Track = new DanceLab.Core.Canonical.CanonicalTrack(30, 0.9,
                    new[] { new DanceLab.Core.Canonical.CanonicalFrame(0.0, new double[24], new bool[8], 0, 0, 0, 0, 0, 0, 0) });

                ILoginActions actions = feature;
                actions.ShowPreGame(true);
                Assert.Equal(Stage.PreGame, host.Stage); // ступень — как у метода фичи (S66, T70)
                Assert.Equal(0.9, actions.ProfileLegM()); // длина ноги из эталона трека (S61)
            });
        }

        [Fact]
        public void DuoLoginEngaged_FollowsViewMode()
        {
            StaRunner.Run(() =>
            {
                var view = new StubView { LoginDuoMode = false };
                var host = new StubHost();
                var feature = new LoginFeature(host, view, null, () => host.ProfilesActions, host.SceneCheckActions);
                Assert.False(feature.DuoLoginEngaged());
                view.LoginDuoMode = true;
                Assert.True(feature.DuoLoginEngaged());
            });
        }

        [Fact]
        public void DuoLoginEngaged_DemoFollowsDuoLoginDemo()
        {
            StaRunner.Run(() =>
            {
                var view = new StubView();
                var host = new StubHost { RitualDemo = true };
                var feature = new LoginFeature(host, view, null, () => host.ProfilesActions, host.SceneCheckActions);
                host.DuoLoginDemo = true;
                Assert.True(feature.DuoLoginEngaged());
                host.DuoLoginDemo = false;
                Assert.False(feature.DuoLoginEngaged());
            });
        }

        [Fact]
        public void ApplyLoginPeople_TwoPeople_ShowsQuestion()
        {
            StaRunner.Run(() =>
            {
                var (feature, view, host) = Make(last: Waiting());
                host.RemeasureProfileId = null;
                feature.ApplyLoginPeople(2);
                Assert.Contains("SetDuoJoinOffer(False)", view.Calls);
                Assert.Contains("SetDuoConfirmOffer(True)", view.Calls);
            });
        }

        [Fact]
        public void ApplyLoginPeople_SoloDone_ShowsJoinOffer()
        {
            StaRunner.Run(() =>
            {
                var (feature, view, _) = Make(last: Done());
                feature.ApplyLoginPeople(2);
                Assert.Contains("SetDuoJoinOffer(True)", view.Calls);
                Assert.Contains("SetDuoConfirmOffer(False)", view.Calls);
            });
        }

        [Fact]
        public void ApplyLoginPeople_UnderTwo_ResetsDecline()
        {
            StaRunner.Run(() =>
            {
                var (feature, view, host) = Make(last: Waiting());
                host.DuoConfirmDeclined = true;
                feature.ApplyLoginPeople(1);
                Assert.False(host.DuoConfirmDeclined); // людей меньше двух: отказ сброшен (S14)
                Assert.Contains("SetDuoJoinOffer(False)", view.Calls);
                Assert.Contains("SetDuoConfirmOffer(False)", view.Calls);
            });
        }

        [Fact]
        public void ApplyLoginPeople_DuoModeOn_DoesNotLead()
        {
            StaRunner.Run(() =>
            {
                var (feature, view, _) = Make(loginDuoMode: true);
                feature.ApplyLoginPeople(2);
                Assert.Empty(view.Calls);
            });
        }

        [Fact]
        public void DuoSlotButtonsFor_ByPlaceStates()
        {
            StaRunner.Run(() =>
            {
                var (_, _, host) = Make();

                Assert.Equal(DuoSlotButtons.None, DuoLoginText.DuoSlotButtonsFor(host.DuoRitualFinished[0], host.DuoSlotProfiles[0], host.DuoRitualMatch[0])); // счёт не окончен

                host.DuoRitualFinished[0] = true;
                Assert.Equal(DuoSlotButtons.Choose, DuoLoginText.DuoSlotButtonsFor(host.DuoRitualFinished[0], host.DuoSlotProfiles[0], host.DuoRitualMatch[0])); // без совпадения

                host.DuoRitualMatch[0] = new ProfileMatch(null, ProfileMatcher.SuggestAt);
                Assert.Equal(DuoSlotButtons.Choose, DuoLoginText.DuoSlotButtonsFor(host.DuoRitualFinished[0], host.DuoSlotProfiles[0], host.DuoRitualMatch[0]));

                host.DuoRitualMatch[0] = new ProfileMatch(Profile("Гость"), (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2.0);
                Assert.Equal(DuoSlotButtons.Confirm, DuoLoginText.DuoSlotButtonsFor(host.DuoRitualFinished[0], host.DuoSlotProfiles[0], host.DuoRitualMatch[0])); // предложение «Это я»

                host.DuoSlotProfiles[0] = Profile("Аня");
                Assert.Equal(DuoSlotButtons.Solo, DuoLoginText.DuoSlotButtonsFor(host.DuoRitualFinished[0], host.DuoSlotProfiles[0], host.DuoRitualMatch[0])); // закреплён — «Войти одному»
            });
        }

        [Fact]
        public void DuoPlaceKindFor_ByPlaceStates()
        {
            StaRunner.Run(() =>
            {
                var (_, _, host) = Make();

                Assert.Equal(DuoPlaceKind.Counting, DuoLoginText.DuoPlaceKindFor(host.DuoRitualFinished[1], host.DuoSlotProfiles[1], host.DuoRitualMatch[1]));

                host.DuoRitualFinished[1] = true;
                Assert.Equal(DuoPlaceKind.NoMatch, DuoLoginText.DuoPlaceKindFor(host.DuoRitualFinished[1], host.DuoSlotProfiles[1], host.DuoRitualMatch[1]));

                host.DuoRitualMatch[1] = new ProfileMatch(Profile("Гость"), (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2.0);
                Assert.Equal(DuoPlaceKind.Suggest, DuoLoginText.DuoPlaceKindFor(host.DuoRitualFinished[1], host.DuoSlotProfiles[1], host.DuoRitualMatch[1]));

                host.DuoSlotProfiles[1] = Profile("Гость");
                Assert.Equal(DuoPlaceKind.Profile, DuoLoginText.DuoPlaceKindFor(host.DuoRitualFinished[1], host.DuoSlotProfiles[1], host.DuoRitualMatch[1]));
            });
        }

        [Fact]
        public void DuoLineText_WaitingPlace()
        {
            StaRunner.Run(() =>
            {
                var (_, _, host) = Make();
                var duo = new DuoLogin(); // последние виды мест: до тика оба места пустые (T111f8k)
                Assert.Equal("Слева: встаньте на место", DuoLoginText.DuoLineText(0,
                    host.DuoRitualState[0], host.DuoRitualFinished[0], host.DuoSoloAsked[0],
                    host.DuoSlotProfiles[0], host.DuoRitualMatch[0], duo.LastView(0), duo.LastPoses));
                Assert.Equal("Справа: встаньте на место", DuoLoginText.DuoLineText(1,
                    host.DuoRitualState[1], host.DuoRitualFinished[1], host.DuoSoloAsked[1],
                    host.DuoSlotProfiles[1], host.DuoRitualMatch[1], duo.LastView(1), duo.LastPoses));
            });
        }

        [Fact]
        public void DuoLineText_AskedSolo()
        {
            StaRunner.Run(() =>
            {
                var (_, _, host) = Make();
                var duo = new DuoLogin();
                host.DuoRitualFinished[0] = true;
                host.DuoSoloAsked[0] = true;
                Assert.Equal("Слева: войти одному? Кивните — да, покачайте — нет", DuoLoginText.DuoLineText(0,
                    host.DuoRitualState[0], host.DuoRitualFinished[0], host.DuoSoloAsked[0],
                    host.DuoSlotProfiles[0], host.DuoRitualMatch[0], duo.LastView(0), duo.LastPoses));

                host.DuoSoloAsked[0] = false;
                host.DuoSlotProfiles[0] = Profile("Аня");
                Assert.Equal("Слева: Аня", DuoLoginText.DuoLineText(0,
                    host.DuoRitualState[0], host.DuoRitualFinished[0], host.DuoSoloAsked[0],
                    host.DuoSlotProfiles[0], host.DuoRitualMatch[0], duo.LastView(0), duo.LastPoses));
            });
        }

        [Fact]
        public void ApplyDuoAnswer_NodAtPinnedPlace_EntersDuo()
        {
            StaRunner.Run(() =>
            {
                var (feature, view, host) = Make();
                for (var i = 0; i < 2; i++)
                {
                    host.DuoRitualFinished[i] = true;
                    host.DuoSlotProfiles[i] = Profile(i == 0 ? "Аня" : "Гость");
                }

                feature.ApplyDuoAnswer(0, yes: true);
                Assert.Contains("EnterDuo", host.Calls); // оба места готовы: кивок места начинает игру вдвоём
                Assert.Equal(0, view.SetRitualDuoCount); // панель в этом ответе не пересчитывается
            });
        }

        [Fact]
        public void ApplyDuoAnswer_ShakeAtSuggest_OpensProfileChooser()
        {
            StaRunner.Run(() =>
            {
                var (feature, view, host) = Make();
                host.DuoRitualFinished[1] = true;
                host.DuoRitualMatch[1] = new ProfileMatch(Profile("Гость"), (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2.0);

                feature.ApplyDuoAnswer(1, yes: false); // покачивание места с предложением — «Выбрать профиль» (S19)
                Assert.Contains("OpenProfiles", host.ProfilesActions.Calls); // фича входа зовёт фичу профилей напрямую (правило 9, T111f5b3)
                Assert.Equal(1, host.DuoSlotChoosing); // выбор профиля — для правого места (T107c2)
                Assert.Equal(0, view.SetRitualDuoCount);
            });
        }

        [Fact]
        public void AcceptDuoSlot_PinsProfileAndRefreshesPanel()
        {
            StaRunner.Run(() =>
            {
                var guest = Profile("Гость");
                var (feature, view, host) = Make();
                host.DuoRitualMatch[1] = new ProfileMatch(guest, 0.99);

                feature.AcceptDuoSlot(PlayerSide.Right);
                Assert.Same(guest, host.DuoSlotProfiles[1]);
                Assert.False(host.DuoSoloAsked[1]);
                Assert.Equal(1, view.SetRitualDuoCount);
            });
        }

        [Fact]
        public void EnterSolo_WithoutProfile_OpensMenu()
        {
            StaRunner.Run(() =>
            {
                var (feature, view, host) = Make();
                host.PlayersCount = 2;
                host.Duo = true;

                feature.EnterSolo(PlayerSide.Left);
                Assert.False(host.Duo);
                Assert.Equal(1, host.PlayersCount);
                Assert.Contains("SetDuoHeader(False, )", view.Calls);
                Assert.Contains("SetPlayersSwitch(False, 1)", view.Calls);
                Assert.Contains("Show(Menu)", view.Calls);
                Assert.Equal(Stage.PreGame, host.Stage); // после входа открывается главное меню (S140)
                Assert.Null(host.RemeasureProfileId);
            });
        }

        [Fact]
        public void SwitchLoginMode_ToDuo_SetsViewAndResets()
        {
            StaRunner.Run(() =>
            {
                var (feature, view, host) = Make();
                host.DuoConfirmDeclined = true;

                feature.SwitchLoginMode(toDuo: true);
                Assert.Contains("SetLoginDuo(True)", view.Calls);
                Assert.Contains("SetDuoConfirmOffer(False)", view.Calls);
                Assert.False(host.DuoConfirmDeclined); // отказ не переживает смену режима (T110z1)
                Assert.False(host.RitualFinished);
                Assert.Equal(RitualPhase.Waiting, host.LastRitualState.Phase);
            });
        }

        [Fact]
        public void ResetDuoLogin_ClearsPlacesAndShowsSoloView()
        {
            StaRunner.Run(() =>
            {
                var (feature, view, host) = Make();
                host.DuoSlotProfiles[0] = Profile("Аня");
                host.DuoSlotChoosing = 1;
                host.DuoSlotCreating = 0;
                host.DuoConfirmDeclined = true;

                feature.ResetDuoLogin();
                Assert.Null(host.DuoSlotProfiles[0]);
                Assert.Null(host.DuoSlotChoosing);
                Assert.Null(host.DuoSlotCreating);
                Assert.False(host.DuoConfirmDeclined);
                Assert.False(host.DuoSoloAsked[0]);
                Assert.Contains("SetLoginDuoCreateMode(False)", view.Calls);
                Assert.Contains("SetDuoConfirmOffer(False)", view.Calls);
                Assert.Contains("SetLoginDuo(False)", view.Calls);
            });
        }

        [Fact]
        public void ResetDuoLogin_RecalculatesKnownBuilds()
        {
            StaRunner.Run(() =>
            {
                var (feature, _, host) = Make();
                feature.ResetDuoLogin();
                Assert.Equal(1, host.Calls.Count(c => c == "ApplyKnownBuilds")); // места сброшены — сложения снова по текущему профилю (S131, T131b1)
            });
        }

        [Fact]
        public void HostSurface_PlayerIdInsteadOfNearestUserId()
        {
            // Поверхность фичи: тело игрока приходит от пикера (PlayerId); «ближайший к сенсору»
            // из поверхности убран (живую ветку ритуала без сессии не проверить — прогон pregame).
            Assert.Null(typeof(ILoginHost).GetMethod("NearestUserId"));
            Assert.NotNull(typeof(ILoginHost).GetProperty("PlayerId"));
        }

        private static (LoginFeature, StubView, StubHost) Make(
            RitualState? last = null,
            bool loginDuoMode = false,
            bool ritualDemo = false)
        {
            var view = new StubView { LoginDuoMode = loginDuoMode };
            var host = new StubHost { RitualDemo = ritualDemo, LastRitualState = last ?? Waiting() };
            var feature = new LoginFeature(host, view, null, () => host.ProfilesActions, host.SceneCheckActions);
            return (feature, view, host);
        }

        /// <summary>Записывающая заглушка вида входа (ILoginView): собирает вызовы показа.</summary>
        private sealed class StubView : ILoginView
        {
            public List<string> Calls { get; } = new List<string>();
            public int SetRitualDuoCount;
            public bool LoginDuoMode { get; set; }

            public System.Windows.FrameworkElement Root { get; } = new System.Windows.Controls.Grid();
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
            public List<string> Calls { get; } = new List<string>();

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
            public System.Windows.Controls.DockPanel PlayRoot { get; } = new System.Windows.Controls.DockPanel();
            public RitualLeader RitualLeader => null!;
            public int DuoDemoLeftId => 9001;
            public int DuoDemoRightId => 9002;

            public ProfileMatch DemoDuoMatch(int side) => new ProfileMatch(null, 0.0);

            public void EnterDuo()
            {
                Calls.Add("EnterDuo");
            }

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

        /// <summary>Заглушка фичи профилей: зовётся фичей входа (правило 9, T111f5b3).</summary>
        internal sealed class LoginProfilesStub : IProfilesActions
        {
            public List<string> Calls { get; } = new List<string>();

            public void SaveProfiles()
            {
            }

            public void OpenProfiles() => Calls.Add("OpenProfiles");

            public void ApplyProfiles(bool openLibrary) => Calls.Add("ApplyProfiles(" + openLibrary + ")");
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
