// LoginDuoStepTests.cs — факты шага счёта и панели входа вдвоём (T111f8lf2): тик в демо
// ставит сцену вдвоём и прогресс мест; ответ места доходит до фичи параметром-делегатом
// с теми же аргументами (живой путь: сессия на подставном источнике кадров, кивок по
// сдвигу головы — образец DuoNod регрессии DuoLoginHeadAnswers; суставы рук в кадре
// обязательны: GestureTracker считает человека только с локтями и запястьями); панель
// ставит заголовок и строки мест по данным мест; после сброса мест строки без данных.
// Заглушки хоста и вида — свои, по образцу LoginSoloStepTests.cs.
using System;
using System.Collections.Generic;
using DanceLab.Capture;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;
using DuoSlotButtons = DanceLab.Player.DuoSlotButtons;

namespace DanceLab.View.Tests
{
    public class LoginDuoStepTests
    {
        private static UserProfile Profile(string name) => UserProfile.Create(name, "#224488", new DateTime(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc));
        private static ProfileMatch Match(UserProfile? profile, double similarity) => new ProfileMatch(profile, similarity);
        private static (LoginDuoStep Step, StubView View, StubHost Host, DuoLogin Duo, FlowRecorder Flow) Make()
        {
            var host = new StubHost();
            var view = new StubView();
            var duo = new DuoLogin();
            return (new LoginDuoStep(host, view, host.Flow, null, duo), view, host, duo, host.Flow);
        }

        /// <summary>(1) Тик в демо-режиме ставит сцену вдвоём, включает вид входа вдвоём
        /// и ведёт прогресс мест (S12, T107c).</summary>
        [Fact]
        public void StepRitualDuo_DemoTick_ShowsDuoSceneAndProgress()
        {
            var (step, view, host, _, flow) = Make();
            host.RitualDemo = true;
            step.StepRitualDuo(0.1, (p, y) => { });
            step.StepRitualDuo(0.1, (p, y) => { });
            Assert.True(view.SetRitualSceneDuoCount > 0); // сцена вдвоём показывается каждый тик
            Assert.True(view.LoginDuoShown); // сцена и блок состояния переключены на вход вдвоём
            Assert.True(view.LastPanel!.Value.LeftProgress01 > 0); // счёт мест идёт
            Assert.Empty(flow.Events); // тела есть: исхода нет
        }

        /// <summary>(2) Ответ места доходит до фичи параметром-делегатом с теми же
        /// аргументами (T110aa, S18): кивок тела левого места — вызов (0, да).</summary>
        [Fact]
        public void StepRitualDuo_HeadNod_ReachesFeatureDelegateWithSameArgs()
        {
            var (step, view, host, _, _) = Make();
            var source = new PushSource();
            using var session = new PlayerSession("kinect-sdk-2", source, () => null, () => "test");
            host.Session = session;
            view.LoginDuoMode = true; // ответы мест исполняются только на входе вдвоём (T110aa)
            var answers = new List<(int? Place, bool Yes)>();
            source.Push(Frame(headDropped: false, n: 0));
            Assert.True(session.Latest != null && session.TryGetUser(7, out var probe, out _) && probe.Find("Head") != null, "живой кадр не дошёл до сессии");
            for (var i = 1; i <= 30; i++) Tick(step, source, false, i, answers); // база головы: секунда стойки
            Assert.Empty(answers);
            for (var i = 31; i <= 35; i++) Tick(step, source, true, i, answers); // голова на 0,1 м ниже базы: кивок
            Assert.NotEmpty(answers);
            Assert.All(answers, a => { Assert.Equal(0, a.Place); Assert.True(a.Yes); });
        }

        /// <summary>(3) Панель входа вдвоём ставит заголовок, пояснение и строки мест по
        /// данным мест: место с закреплённым профилем называет имя и «Войти одному» (T107c2).</summary>
        [Fact]
        public void UpdateDuoLoginPanel_ShowsHeadingAndLinesFromPlaceData()
        {
            var (step, view, host, _, _) = Make();
            var profile = Profile("Аня");
            host.DuoRitualFinished[0] = true;
            host.DuoSlotProfiles[0] = profile;
            host.DuoRitualMatch[0] = Match(profile, ProfileMatcher.KnownAt);
            step.UpdateDuoLoginPanel();
            var panel = view.LastPanel!.Value;
            Assert.Equal(DuoLoginText.NoSensorHeading, panel.Heading); // без сенсора причину называет сам экран (S63)
            Assert.Equal(DuoLoginText.PanelNote(noSensor: true, anyFinished: true), panel.Note); // подсказка про ответ головой (S25)
            Assert.Equal("Слева: Аня", panel.LeftLine);
            Assert.Equal(DuoSlotButtons.Solo, panel.LeftButtons);
            Assert.Equal(DuoSlotButtons.None, panel.RightButtons); // правое место счёт не закончило
            Assert.False(panel.PlayVisible); // «Играть вдвоём» — только за обоими местами профили (T107c2)
        }

        /// <summary>(3а) Итоговый заголовок входа вдвоём по итогам мест (ux-login 5, T112z-e3-a-b):
        /// таймаут хотя бы одного места — «Не получилось, повторим», оба закончили — «Счёт
        /// окончен», пока счёт идёт — прежний заголовок. Проверка через публичный вход,
        /// которым заголовок ставит продукт (UpdateDuoLoginPanel).</summary>
        [Fact]
        public void UpdateDuoLoginPanel_FinalHeadingByPlacesOutcome()
        {
            var (step, view, host, _, _) = Make();
            var source = new PushSource();
            using var session = new PlayerSession("kinect-sdk-2", source, () => null, () => "test");
            host.Session = session; // с сенсором заголовок ведёт DuoFinalHeading (без сенсора — тест (3))
            host.DuoRitualFinished[0] = true;
            host.DuoRitualFinished[1] = true;
            host.DuoRitualState[0] = new RitualState(RitualPhase.Done, 3, 1.0, null, null, true);
            host.DuoRitualState[1] = new RitualState(RitualPhase.Done, 3, 1.0, null, null, true);
            step.UpdateDuoLoginPanel();
            Assert.Equal("Счёт окончен", view.LastPanel!.Value.Heading); // оба места закончили без таймаута
            host.DuoRitualState[1] = new RitualState(RitualPhase.TimedOut, 3, 0.0, null, null, true);
            step.UpdateDuoLoginPanel();
            Assert.Equal("Не получилось, повторим", view.LastPanel!.Value.Heading); // таймаут одного места
            host.DuoRitualFinished[1] = false;
            host.DuoRitualState[1] = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
            step.UpdateDuoLoginPanel();
            Assert.Equal(DuoLoginText.DuoHeading, view.LastPanel!.Value.Heading); // счёт второго места ещё идёт
        }

        /// <summary>(4) После сброса мест панель показывает строки без данных мест и без
        /// «Играть вдвоём» (duel, раздел 4, T107c).</summary>
        [Fact]
        public void UpdateDuoLoginPanel_AfterPlacesReset_ShowsLinesWithoutData()
        {
            var (step, view, host, duo, _) = Make();
            host.DuoRitualFinished[0] = true;
            host.DuoSlotProfiles[1] = Profile("Гость");
            step.UpdateDuoLoginPanel();
            Assert.NotEqual("Слева: встаньте на место", view.LastPanel!.Value.LeftLine); // до сброса строка места с данными
            duo.Reset(); // счёт мест сбрасывает фича (ResetDuoLogin)
            host.DuoRitualFinished[0] = false;
            host.DuoSlotProfiles[1] = null;
            step.UpdateDuoLoginPanel();
            var panel = view.LastPanel!.Value;
            Assert.Equal("Слева: встаньте на место", panel.LeftLine);
            Assert.Equal("Справа: встаньте на место", panel.RightLine);
            Assert.Equal(0.0, panel.LeftProgress01);
            Assert.False(panel.PlayVisible);
        }

        private static void Tick(LoginDuoStep step, PushSource source, bool headDropped, int n, List<(int? Place, bool Yes)> answers) { source.Push(Frame(headDropped, n)); step.StepRitualDuo(1.0 / 30.0, (p, y) => answers.Add((p, y))); }

        /// <summary>Кадр сенсора с двумя телами: для kinect экранное X зеркалится (Topology.ScreenXSign
        /// -1), поэтому левое место — сырое X -0,9, правое — +0,9; headDropped — голова левого тела
        /// на 0,1 м ниже (кивок, T110m); n — номер кадра для растущих меток времени.</summary>
        private static SkeletonFrame Frame(bool headDropped, long n) => new SkeletonFrame(
            33333L * (n + 1), 637000000000000000L + n, new[] { Body(7, -0.9, headDropped ? 1.5 : 1.6), Body(8, 0.9, 1.6) });

        private static TrackedUser Body(int id, double cx, double headY) => new TrackedUser(id, new[]
        {
            new RawJoint("Head", cx, headY, 2.5, 0.9, "tracked"),
            new RawJoint("ShoulderLeft", cx - 0.2, 1.2, 2.5, 0.9, "tracked"),
            new RawJoint("ShoulderRight", cx + 0.2, 1.2, 2.5, 0.9, "tracked"),
            new RawJoint("ElbowLeft", cx - 0.25, 0.95, 2.5, 0.9, "tracked"),
            new RawJoint("ElbowRight", cx + 0.25, 0.95, 2.5, 0.9, "tracked"),
            new RawJoint("WristLeft", cx - 0.25, 0.75, 2.5, 0.9, "tracked"),
            new RawJoint("WristRight", cx + 0.25, 0.75, 2.5, 0.9, "tracked"),
            new RawJoint("SpineBase", cx, 1.0, 2.5, 0.9, "tracked"),
        });

        /// <summary>Записывающая заглушка вида входа (ILoginView): показы сцены вдвоём и последняя панель.</summary>
        private sealed class StubView : ILoginView
        {
            public int SetRitualSceneDuoCount { get; private set; }
            public void ShowGameRoot(bool on) { } // операция вида корня игры: в этих фактах не проверяется (T112s-c8a)
            public bool LoginDuoShown { get; private set; }
            public (string Heading, string Note, string LeftLine, double LeftProgress01, DuoSlotButtons LeftButtons,
                string RightLine, double RightProgress01, DuoSlotButtons RightButtons, bool PlayVisible)? LastPanel { get; private set; }

            public System.Windows.FrameworkElement Root => null!;
            public void RefreshBandFrame() { }
            public PreGameScreen CurrentScreen => PreGameScreen.Login;
            public PreGameScreen ProfileReturnScreen => PreGameScreen.Records;
            public bool LoginDuoMode { get; set; }

            public void SetRitualScene(DanceLab.Core.Canonical.CanonicalFrame leader, DanceLab.Core.Canonical.CanonicalFrame? user, int count, string caption) { }
            public void SetRitual(RitualState state, ProfileMatch match, string hint) { }
            public void Show(PreGameScreen screen, string? remeasureProfileId = null) { }
            public void SetSensor(bool running) { }
            public void SetLoginDuoCreateMode(bool on) { }
            public void SetDuoConfirmOffer(bool on) { }
            public void SetLoginDuo(bool on) => LoginDuoShown = on;
            public void SetDuoJoinOffer(bool on) { }
            public void SetRitualSceneDuo(DanceLab.Core.Canonical.CanonicalFrame leader, DanceLab.Core.Canonical.CanonicalFrame? left, DanceLab.Core.Canonical.CanonicalFrame? right, int count, string caption) => SetRitualSceneDuoCount++;
            public void SetRitualDuo(string heading, string note, string leftLine, double leftProgress01, DuoSlotButtons leftButtons, string rightLine, double rightProgress01, DuoSlotButtons rightButtons, bool playVisible) => LastPanel = (heading, note, leftLine, leftProgress01, leftButtons, rightLine, rightProgress01, rightButtons, playVisible);
            public void SetDuoHeader(bool on, string text) { }
            public void SetPlayersSwitch(bool duo, int playersCount) { }
            public void OpenNewProfileScreen() { }
        }

        /// <summary>Заглушка окна (ILoginDuoStepHost): общее состояние — простые поля, счёт и руководитель — настоящие типы ядра.</summary>
        private sealed class StubHost : ILoginDuoStepHost
        {
            internal readonly FlowRecorder Flow = new FlowRecorder();

            public PlayerSession? Session { get; set; }
            public ProfileStoreState Profiles { get; set; } = ProfileStoreState.Empty;
            public PlayerSlots LoginSlots { get; set; } = new PlayerSlots();
            public double RitualT { get; set; }
            public double LeaderT { get; set; }
            public bool RitualDemo { get; set; }
            public bool RitualDemoStand { get; set; }
            public double FloorYm => 0.0;
            public RitualTracker[] DuoRitual { get; set; } = new[] { new RitualTracker(), new RitualTracker() };
            public RitualState[] DuoRitualState { get; } = new[] { new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false), new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false) };
            public ProfileMatch[] DuoRitualMatch { get; } = new[] { new ProfileMatch(null, 0.0), new ProfileMatch(null, 0.0) };
            public bool[] DuoRitualFinished { get; } = new[] { false, false };
            public UserProfile?[] DuoSlotProfiles { get; } = new UserProfile?[2];
            public bool[] DuoSoloAsked { get; } = new[] { false, false };
            public Action<string>? SaySink => null;
            public RitualLeader RitualLeader { get; } = new RitualLeader(TuningSettings.DefaultHoldSec);
            public int DuoDemoLeftId => 9001;
            public int DuoDemoRightId => 9002;

            public ProfileMatch DemoDuoMatch(int side) => new ProfileMatch(null, 0.0);
        }

        /// <summary>Записывающая раковина событий до игры: состав подаваемых исходов проверяют факты (T111f4).</summary>
        private sealed class FlowRecorder : IPreGameFlow
        {
            public List<string> Events { get; } = new List<string>();
            public void Emit(CommandKind kind, string? targetId) => Events.Add(kind + ":" + targetId);
        }

        /// <summary>Подставной источник позы: кадры подаёт тест вручную (образец — FakeSource Scene3dUserFeedTests).</summary>
        private sealed class PushSource : IPoseSource
        {
            public string TrackerId => "kinect-sdk-2";
            public SensorInfo Sensor { get; } = new SensorInfo("fake", null, null, null);
            public bool IsAvailable => true;
#pragma warning disable CS0067
            public event Action<SkeletonFrame>? FrameReceived;
#pragma warning restore CS0067
            public void Push(SkeletonFrame frame) => FrameReceived?.Invoke(frame);
            public void Start() { }
            public void Stop() { }
            public void Dispose() { }
        }
    }
}
