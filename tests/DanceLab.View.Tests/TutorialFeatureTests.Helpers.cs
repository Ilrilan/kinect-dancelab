using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using DanceLab.Capture;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{

    /// <summary>Заглушка вида: записывает показы экранов, шагов обучения, состояний звука и профилей.</summary>
    internal sealed class TutorialViewStub : ITutorialView
    {
        internal readonly List<PreGameScreen> Shown = new List<PreGameScreen>();
        internal readonly List<(TutorialStep Step, CanonicalFrame Leader, CanonicalFrame? User)> Tutorials
            = new List<(TutorialStep, CanonicalFrame, CanonicalFrame?)>();
        internal readonly List<bool> SpeakerStates = new List<bool>();
        internal readonly List<ProfileStoreState> ProfilesShown = new List<ProfileStoreState>();

        /// <summary>Учебная кнопка для проверок нажатий шагов «да» (S157); по умолчанию — null.</summary>
        internal Button? PracticeButton;

        /// <summary>Планы, переданные видом фичи (S157, T157): последний — текущий план вида.</summary>
        internal List<IReadOnlyList<TutorialStep>> Plans = new List<IReadOnlyList<TutorialStep>>();

        /// <summary>Маски, переданные виду (SetConfirmMethods, правка первого контура T157b):
        /// подсказки экранов собираются по последней.</summary>
        internal List<ConfirmMethods> ConfirmMethodsCalls = new List<ConfirmMethods>();

        public PreGameScreen CurrentScreen { get; set; } = PreGameScreen.Tutorial;

        public bool IsPracticeButton(FrameworkElement element) => ReferenceEquals(element, PracticeButton); // предикат по заданному элементу (T112s-c6i)

        public void ShowTutorialPlan(IReadOnlyList<TutorialStep> plan)
        {
            Plans.Add(plan);
        }

        public void SetConfirmMethods(ConfirmMethods methods)
        {
            ConfirmMethodsCalls.Add(methods);
        }

        public void Show(PreGameScreen screen, string? remeasureProfileId = null)
        {
            Shown.Add(screen);
        }

        public void ShowTutorial(
            TutorialStep step, CanonicalFrame leader, CanonicalFrame? user, double headShiftXM, double headShiftYM, double tSec)
        {
            Tutorials.Add((step, leader, user));
        }

        public void SetTutorialSpeaker(bool on)
        {
            SpeakerStates.Add(on);
        }

        public void SetProfiles(ProfileStoreState state)
        {
            ProfilesShown.Add(state);
        }
    }

    /// <summary>Заглушка окна: члены ITutorialHost с записью вызовов процедур окна; чужие фичи —
    /// заглушки узких поверхностей (правило 9, T111f5b3).</summary>
    internal sealed class TutorialHostStub : ITutorialHost
    {
        internal readonly TutorialProfilesStub ProfilesActions;
        internal readonly TutorialSceneCheckStub SceneCheckActions = new TutorialSceneCheckStub();

        public TutorialHostStub()
        {
            ProfilesActions = new TutorialProfilesStub();
            ProfilesActions.Own(this); // операции записи профилей ведут состояние хоста, как у окна (T112s-c5)
        }

        /// <summary>Заглушка настроек собирает маску из текущих включателей хоста (S156, T156).</summary>
        internal TutorialSettingsStub SettingsActions => new TutorialSettingsStub(Tuning);

        public UiMode UiMode { get; set; } = UiMode.Game;
        public Stage Stage { get; set; } = Stage.PreGame;
        public PlayerSession? Session { get; set; }
        public ProfileStoreState Profiles { get; set; } = ProfileStoreState.Empty;
        public double FloorYm { get; set; }
        public Options Opts { get; set; } = Options.Parse(new[] { "--regress", "pregame" }); // наставник молчит (S6)
        public TuningSettings Tuning { get; set; } = TuningSettings.Default;

        public ReconstructedPose? NearestPoseForGestures()
        {
            return null;
        }
    }

    /// <summary>Заглушка фичи профилей: записи ведут состояние хоста-владельца, как у окна
    /// (T112s-c5); счёт сохранений хранилища — после зачёта обучения (S80).</summary>
    internal sealed class TutorialProfilesStub : IProfilesActions
    {
        private TutorialHostStub? owner;

        /// <summary>Привязка владельца: операции записи ведут его состояние (T112s-c5).</summary>
        internal void Own(TutorialHostStub host) => owner = host;

        internal int SaveProfilesCalls;

        public void SaveProfiles() => SaveProfilesCalls++;

        public void OpenProfiles()
        {
        }

        public void ApplyProfiles(bool openLibrary)
        {
        }

        public void ReplaceProfile(UserProfile profile)
        {
            if (owner == null)
            {
                return;
            }

            owner.Profiles = new ProfileStoreState(
                owner.Profiles.Profiles.Select(p => p.Id == profile.Id ? profile : p).ToList(),
                owner.Profiles.CurrentId);
        }

        public void SetCurrent(string id)
        {
            if (owner != null)
            {
                owner.Profiles = new ProfileStoreState(owner.Profiles.Profiles, id);
            }
        }

        public void ClearCurrent()
        {
            if (owner != null)
            {
                owner.Profiles = new ProfileStoreState(owner.Profiles.Profiles, null);
            }
        }
    }

    /// <summary>Заглушка фичи настроек: маска способов из включателей, как у окна (S156, T156).</summary>
    internal sealed class TutorialSettingsStub : ISettingsActions
    {
        private readonly TuningSettings tuning;

        public TutorialSettingsStub(TuningSettings tuning) => this.tuning = tuning;

        public ConfirmMethods MethodsMask()
        {
            return new ConfirmMethods
            {
                Nod = tuning.Nod,
                Shake = tuning.Shake,
                SideArm = tuning.SideArm,
                Foot = tuning.Foot,
                CursorHold = tuning.CursorHold
            };
        }
    }

    /// <summary>Заглушка фичи быстрой проверки: считает открытия проверки после обучения (S114, T110d).</summary>
    internal sealed class TutorialSceneCheckStub : ISceneCheckActions
    {
        internal int SceneCheckCalls;

        public bool SceneCheckActive { get; set; }

        public double SceneCheckDoneUntil { get; set; }

        public void SaveScene()
        {
        }

        public void OpenSceneCheckAfterLogin() => SceneCheckCalls++;

        public void CalibrateSceneFromRitual(SceneInfo? frameScene)
        {
        }
    }

    public partial class TutorialFeatureTests
    {
        /// <summary>Время удержания из настроек игры для тестов (TuningSettings.DefaultHoldSec).</summary>
        private const double HoldSec = 2.5;

        private static TutorialFeature MakeFeature(TutorialHostStub host, TutorialViewStub view)
        {
            return MakeFeature(host, view, new GestureController(), out _);
        }

        private static TutorialFeature MakeFeature(TutorialHostStub host, TutorialViewStub view, out RecordingPreGameFlow flow)
        {
            return MakeFeature(host, view, new GestureController(), out flow);
        }

        private static TutorialFeature MakeFeature(TutorialHostStub host, TutorialViewStub view, GestureController controller)
        {
            return MakeFeature(host, view, controller, out _);
        }

        private static TutorialFeature MakeFeature(
            TutorialHostStub host, TutorialViewStub view, GestureController controller, out RecordingPreGameFlow flow)
        {
            controller.HoldSec = HoldSec;
            flow = new RecordingPreGameFlow(); // раковина событий до игры (T111f4f, часть b)
            return new TutorialFeature(host, view, null, controller, new StopPoseTracker(new StopPoseParams()),
                () => host.ProfilesActions, host.SettingsActions, host.SceneCheckActions, flow); // правило 9, T111f5b3
        }

        /// <summary>Тики обучения до первого события (T111f4f, часть b): таймер точки и трекер
        /// позы подают события из StepTutorial; фича шаг сама не меняет, цикл до записи события
        /// (не больше 40 тиков по 0,1 с, выдержки из настроек меньше).</summary>
        private static void TickUntilEmit(TutorialFeature feature, RecordingPreGameFlow flow)
        {
            for (var i = 0; i < 40 && flow.Events.Count == 0; i++)
            {
                feature.StepTutorial(0.1);
            }
        }

        /// <summary>Курсор контроллера всегда виден: счётчик наведения фичи копит время
        /// (S80); поле читает показ шага наведения, настоящий тик контроллера не зовётся.</summary>
        private static void CursorAlwaysVisible(GestureController controller)
        {
            typeof(GestureController).GetField("cursorVisible", BindingFlags.Instance | BindingFlags.NonPublic)!
                .SetValue(controller, true);
        }

        /// <summary>Включатели настройки (полный конструктор TuningSettings, S156).</summary>
        private static TuningSettings Tuning(bool nod, bool shake, bool sideArm, bool foot, bool cursorHold)
        {
            return new TuningSettings(HoldSec, nod, shake, sideArm, foot, cursorHold, voice: true);
        }

        private static TutorialHostStub HostWithOpenProfile()
        {
            var host = new TutorialHostStub();
            var profile = UserProfile.Create("Тест", "#112233", new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc));
            host.Profiles = new ProfileStoreState(new[] { profile }, profile.Id);
            return host;
        }

    }
}
