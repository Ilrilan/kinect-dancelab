// MainWindow.Tutorial.cs — обучение: пересылки к TutorialFeature и поверхность окна ITutorialHost.
// Фича области переехала в Features/TutorialFeature.cs (T111f5b, specs/player/trial-architecture.md,
// шаблон выноса фичи): окно оставило пересылки методов, которые зовутся из других областей и из
// проверок (Regression/, Shots/) — вызывающий код не менялся (принцип 11), и реализует ITutorialHost
// явным интерфейсом, чтобы закрытые члены окна остались закрытыми и чужие файлы не правились.
using System.Windows;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Settings;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window, ITutorialHost
    {
        private TutorialFeature? _tutorial;

        /// <summary>Фича обучения создаётся при первом обращении; конструктор окна не правился (шаблон выноса, п. 4).</summary>
        private TutorialFeature tutorial => _tutorial ??= new TutorialFeature(
            this, preGame, journal, gestures, tutorialStopTracker);

        // Пересылки (шаблон выноса, п. 5): зовутся из других областей окна (Profiles, Input, Startup),
        // из подписок окна и из проверок (Regression/, Shots/).
        private bool TutorialDue() => tutorial.TutorialDue();
        private double TutorialDt() => tutorial.TutorialDt();
        private void OpenTutorial() => tutorial.OpenTutorial();
        private void OpenTutorialFromHeader() => tutorial.OpenTutorialFromHeader();
        private void StepTutorial(double dt) => tutorial.StepTutorial(dt);
        private void NextTutorialStep() => tutorial.NextTutorialStep();
        private void FinishTutorial() => tutorial.FinishTutorial();
        private void ToggleTutorialSpeaker() => tutorial.ToggleTutorialSpeaker();

        // ITutorialHost — реализация окна (шаблон выноса, п. 3).
        UiMode ITutorialHost.UiMode => uiMode;
        Stage ITutorialHost.Stage => stage;
        PlayerSession? ITutorialHost.Session => session;
        ProfileStoreState ITutorialHost.Profiles { get => profiles; set => profiles = value; }
        double ITutorialHost.FloorYm => floorYm;
        Options ITutorialHost.Opts => opts;
        TuningSettings ITutorialHost.Tuning => tuning;
        ConfirmMethods ITutorialHost.MethodsMask() => MethodsMask(); // тот же метод окна, что раздаёт включатели (S156, T156)
        ReconstructedPose? ITutorialHost.NearestPoseForGestures() => NearestPoseForGestures();
        void ITutorialHost.SaveProfiles() => SaveProfiles();
        void ITutorialHost.OpenSceneCheckAfterLogin() => OpenSceneCheckAfterLogin();
    }
}
