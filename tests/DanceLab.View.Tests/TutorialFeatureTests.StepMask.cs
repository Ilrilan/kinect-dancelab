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
        /// <summary>S157, T157: на время шага маска способов контроллеру сужается до
        /// показываемого (наведение остаётся); шаг наведения не сужает; при выходе из
        /// обучения («назад» — вид ушёл с экрана) маска возвращается к настройкам тем же
        /// методом окна, которым раздаются включатели (T156).</summary>
        [Fact]
        public void StepMethods_NarrowsPerStep_RestoresSettingsOnExit()
        {
            var host = HostWithOpenProfile();
            host.Tuning = Tuning(nod: true, shake: true, sideArm: false, foot: true, cursorHold: true);
            var view = new TutorialViewStub();
            var controller = new GestureController();
            var feature = MakeFeature(host, view, controller);

            feature.OpenTutorial();

            // шаг наведения: маска — из настроек, любое включённое нажатие (удержание в том числе)
            AssertMask(controller.Methods, host.SettingsActions.MethodsMask(), "шаг наведения");

            StepByRow(feature); // шаг кивка

            // шаг кивка: только кивок, хотя покачивание и удержание включены в настройках
            Assert.True(controller.Methods.Nod, "шаг кивка: кивок включён");
            Assert.False(controller.Methods.Shake, "шаг кивка: покачивание выключено");
            Assert.False(controller.Methods.SideArm, "шаг кивка: вторая рука выключена");
            Assert.False(controller.Methods.Foot, "шаг кивка: нога выключена");
            Assert.False(controller.Methods.CursorHold, "шаг кивка: удержание выключено");

            view.CurrentScreen = PreGameScreen.Menu; // «назад»: вид покинул экран обучения
            feature.StepTutorial(0.1);

            Assert.False(feature.tutorialOn);
            AssertMask(controller.Methods, host.SettingsActions.MethodsMask(), "после выхода");
        }

        /// <summary>Правка первого контура T157b: подсказка экрана обучения собирается по маске
        /// шага — фича передаёт виду маску шага тем же путём, каким окно передаёт включатели
        /// (SetConfirmMethods, T156): шаг наведения — маска настроек, шаг кивка — только кивок,
        /// шаг второй руки — только вторая рука; при обрыве обучения виду возвращается маска
        /// настроек.</summary>
        [Fact]
        public void StepHint_FeaturePassesStepMaskToView_RestoresSettingsOnAbort()
        {
            var host = HostWithOpenProfile();
            host.Tuning = Tuning(nod: true, shake: true, sideArm: true, foot: true, cursorHold: true);
            var view = new TutorialViewStub();
            var feature = MakeFeature(host, view);
            var settingsMask = host.SettingsActions.MethodsMask();

            feature.OpenTutorial(); // шаг наведения: маска не сужена, подсказка как раньше
            StepByRow(feature); // шаг кивка
            StepByRow(feature); // шаг второй руки

            Assert.Equal(3, view.ConfirmMethodsCalls.Count);
            AssertMask(view.ConfirmMethodsCalls[0], settingsMask, "шаг наведения: вид");
            AssertMask(view.ConfirmMethodsCalls[1], new ConfirmMethods { Nod = true }, "шаг кивка: вид");
            AssertMask(view.ConfirmMethodsCalls[2], new ConfirmMethods { SideArm = true }, "шаг второй руки: вид");

            view.CurrentScreen = PreGameScreen.Menu; // «назад»: вид покинул экран обучения
            feature.StepTutorial(0.1);

            Assert.Equal(4, view.ConfirmMethodsCalls.Count);
            AssertMask(view.ConfirmMethodsCalls[3], settingsMask, "после обрыва: вид");
        }

        /// <summary>Правка первого контура T157b: завершение обучения возвращает виду маску
        /// настроек (SetConfirmMethods) — подсказки после обучения собраны по включателям.</summary>
        [Fact]
        public void FinishTutorial_ViewGetsSettingsMaskBack()
        {
            var host = HostWithOpenProfile();
            host.Tuning = Tuning(nod: true, shake: true, sideArm: true, foot: true, cursorHold: true);
            var view = new TutorialViewStub();
            var feature = MakeFeature(host, view, out var flow);
            feature.OpenTutorial();
            feature.tutorialStep = TutorialStep.Stop;
            feature.tutorialDemoFrame = StopPoseDemo.Pose(); // кадр вместо сенсора (T109ze)

            TickUntilEmit(feature, flow); // трекер позы досчитал HoldSec: событие StopPoseFired
            Assert.Equal(TutorialStep.Stop, feature.tutorialStep); // фича шаг не меняет

            feature.FinishTutorial(); // действие строки шага Stop: последний шаг — обучение завершено

            Assert.False(feature.tutorialOn);
            Assert.Equal(2, view.ConfirmMethodsCalls.Count);
            AssertMask(view.ConfirmMethodsCalls[1], host.SettingsActions.MethodsMask(), "после обучения: вид");
        }

        /// <summary>Сверка всех включателей маски контроллера с ожидаемой (S157, T157).</summary>
        private static void AssertMask(ConfirmMethods actual, ConfirmMethods expected, string at)
        {
            Assert.True(actual.Nod == expected.Nod, at + ": кивок");
            Assert.True(actual.Shake == expected.Shake, at + ": покачивание");
            Assert.True(actual.SideArm == expected.SideArm, at + ": вторая рука");
            Assert.True(actual.Foot == expected.Foot, at + ": нога");
            Assert.True(actual.CursorHold == expected.CursorHold, at + ": удержание");
        }

    }
}
