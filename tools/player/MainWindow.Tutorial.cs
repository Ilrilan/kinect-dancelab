// MainWindow.Tutorial.cs — обучение: пересылки к TutorialFeature и поверхность окна ITutorialHost.
// Фича области переехала в Features/TutorialFeature.cs (T111f5b, specs/player/architecture.md,
// шаблон выноса фичи): окно оставило пересылки методов, которые зовутся из других областей и из
// проверок (Regression/, Shots/) — вызывающий код не менялся (принцип 11), и реализует ITutorialHost
// явным интерфейсом, чтобы закрытые члены окна остались закрытыми и чужие файлы не правились.
using System.Windows;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Settings;

namespace DanceLab.Player
{
    internal sealed partial class MainWindow : Window, ITutorialHost
    {
        private TutorialFeature? _tutorial;

        /// <summary>Фича обучения создаётся при первом обращении; конструктор окна не правился
        /// (шаблон выноса, п. 4). Чужие фичи — узкие поверхности (правило 9, T111f5b3): профили —
        /// лениво через Func, фичи профилей и обучения зовут друг друга в ответ.</summary>
        internal TutorialFeature tutorial => _tutorial ??= new TutorialFeature(
            this, preGame, journal, gestures, tutorialStopTracker,
            () => Profiles, settingsFeature, sceneCheckFeature, preGameFlow, Clock);

        // Пересылки (шаблон выноса, п. 5): зовутся из других областей окна (Profiles, Input, Startup),
        // из подписок окна и из проверок (Regression/, Shots/).
        private bool TutorialDue() => tutorial.TutorialDue();
        private double TutorialDt() => tutorial.TutorialDt();
        internal void OpenTutorial() => tutorial.OpenTutorial(); // internal: Regression/PreGameTutorialStepsRegression (К16-j)
        private void OpenTutorialFromHeader() => tutorial.OpenTutorialFromHeader();
        internal void StepTutorial(double dt) => tutorial.StepTutorial(dt); // internal: Regression/PreGameTutorialStepsRegression (К16-j)
        // Имя сохранено: обёртку зовут MainWindow.Input.cs (шаг кива, S82); тело подаёт
        // событие шага — переход ведёт строка таблицы (T111f4f, часть b; T111f4k3a:
        // мост LegacyTutorialShake снят, покачивание шага Shake ведёт строка шага).
        private void NextTutorialStep() => tutorial.StepDone();
        private void FinishTutorial() => tutorial.FinishTutorial();
        private void ToggleTutorialSpeaker() => tutorial.ToggleTutorialSpeaker();

        // ITutorialHost — реализация окна (шаблон выноса, п. 3).
        UiMode ITutorialHost.UiMode => settingsState.UiMode;
        Stage ITutorialHost.Stage => stage;
        PlayerSession? ITutorialHost.Session => session;
        ProfileStoreState ITutorialHost.Profiles { get => profiles; set => profiles = value; }
        double ITutorialHost.FloorYm => sceneFeature.FloorYm;
        Options ITutorialHost.Opts => opts;
        TuningSettings ITutorialHost.Tuning => settingsState.Tuning;
        ReconstructedPose? ITutorialHost.NearestPoseForGestures() => NearestPoseForGestures();
    }
}
