using System;
using System.Collections.Generic;
using System.Linq;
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

    public partial class TutorialFeatureTests
    {
        /// <summary>S157: план шагов — из ядра по включателям настройки; все включены — семь шагов
        /// в порядке контракта, шаги идут по плану без пропусков.</summary>
        [Fact]
        public void OpenTutorial_AllMethodsOn_PlanInContractOrder()
        {
            var host = HostWithOpenProfile();
            host.Tuning = Tuning(nod: true, shake: true, sideArm: true, foot: true, cursorHold: true);
            var view = new TutorialViewStub();
            var feature = MakeFeature(host, view, out var flow);

            feature.OpenTutorial();

            Assert.Equal(
                new[]
                {
                    TutorialStep.Point,
                    TutorialStep.Nod,
                    TutorialStep.SideArm,
                    TutorialStep.Foot,
                    TutorialStep.Hold,
                    TutorialStep.Shake,
                    TutorialStep.Stop,
                },
                feature.tutorialPlan);
            Assert.Equal(TutorialStep.Point, feature.tutorialStep);
            Assert.Single(view.Plans); // план передан виду при открытии (S157, T157)
            Assert.Equal(feature.tutorialPlan, view.Plans[0]);

            StepByRow(feature); // Nod
            Assert.Equal(TutorialStep.Nod, feature.tutorialStep);
            StepByRow(feature); // SideArm
            Assert.Equal(TutorialStep.SideArm, feature.tutorialStep);
            StepByRow(feature); // Foot
            Assert.Equal(TutorialStep.Foot, feature.tutorialStep);
            StepByRow(feature); // Hold
            Assert.Equal(TutorialStep.Hold, feature.tutorialStep);
            StepByRow(feature); // Shake
            Assert.Equal(TutorialStep.Shake, feature.tutorialStep);
            Assert.Equal(5, flow.Events.Count); // событие на каждый засчитанный шаг
            Assert.All(flow.Events, e => Assert.Equal(CommandKind.TutorialStepDone, e.Kind));
            Assert.Equal(TutorialStep.Stop, feature.NextPlannedTutorialStep()); // после Shake строка ведёт в Stop
        }

        /// <summary>S157: шаг «да» засчитан и действие строки ведёт на следующий включённый
        /// шаг плана (T111f4f, часть b): событие подаёт StepDone, переход зовёт тест.</summary>
        private static void StepByRow(TutorialFeature feature)
        {
            feature.StepDone();
            feature.StartTutorialStep(feature.NextPlannedTutorialStep());
        }

        /// <summary>S157: кивок и нога выключены — их шагов в плане нет; порядок остальных сохранён.</summary>
        [Fact]
        public void OpenTutorial_NodAndFootOff_PlanSkipsThem()
        {
            var host = HostWithOpenProfile();
            host.Tuning = Tuning(nod: false, shake: true, sideArm: true, foot: false, cursorHold: true);
            var view = new TutorialViewStub();
            var feature = MakeFeature(host, view);

            feature.OpenTutorial();

            Assert.Equal(
                new[]
                {
                    TutorialStep.Point,
                    TutorialStep.SideArm,
                    TutorialStep.Hold,
                    TutorialStep.Shake,
                    TutorialStep.Stop,
                },
                feature.tutorialPlan);
        }

        /// <summary>S157: выключено всё, что могло бы дать шаг, кроме наведения, — обучение из
        /// Point и Stop: после шага наведения обучение завершается.</summary>
        [Fact]
        public void OpenTutorial_AllOff_PlanIsPointAndStop_AndFinishesAfterPoint()
        {
            var host = HostWithOpenProfile();
            host.Tuning = Tuning(nod: false, shake: false, sideArm: false, foot: false, cursorHold: false);
            var view = new TutorialViewStub();
            var feature = MakeFeature(host, view, out var flow);

            feature.OpenTutorial();
            Assert.Equal(new[] { TutorialStep.Point, TutorialStep.Stop }, feature.tutorialPlan);

            feature.StepDone();
            Assert.Single(flow.Events); // событие подано
            Assert.Equal(TutorialStep.Point, feature.tutorialStep); // фича шаг не меняет

            feature.StartTutorialStep(feature.NextPlannedTutorialStep()); // действие строки

            Assert.Equal(TutorialStep.Stop, feature.tutorialStep); // из шагов остался только шаг остановки танца
            Assert.True(feature.tutorialOn);

            feature.StepDone();
            Assert.Equal(2, flow.Events.Count);
            Assert.Equal(TutorialStep.Stop, feature.tutorialStep); // фича шаг не меняет

            feature.FinishTutorial(); // действие строки шага Stop

            Assert.False(feature.tutorialOn); // последний шаг плана засчитан — обучение завершено
            Assert.NotNull(host.Profiles.Current!.TutorialDoneUtc);
        }

    }
}
