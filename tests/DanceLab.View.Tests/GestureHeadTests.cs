using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using PlayerTrial;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка ответа головой (T110b, specs/player/trial-scene.md, S115, S121):
    /// GestureController.Step с пустой плоскостью экрана (null) считает кивок и покачивание,
    /// не показывает курсор, ореолы и выбор, а кивок без выбранного элемента зовёт FreeNod
    /// ровно по переднему фронту; со сценой и наведённой целью кивок нажимает цель, и
    /// FreeNod не зовётся; пропажа плоскости с показанным курсором прячет курсор, пустит
    /// выбор и ореолы и зовёт PointingChanged один раз (T110d). PreGameChrome.HeadAnswer
    /// по экранам-вопросам: вход до ритуала без действий, после ритуала «Это я» и «Выбрать
    /// профиль», известный профиль без запасного, главное меню и стили без действий,
    /// «Параметры сцены» без сцены с одним кивком, шаги полной настройки (диагональ,
    /// готовность, повтор, низкая точность, углы и проверка), быстрая проверка обычная и
    /// без экрана сцены. Позы кивка и покачивания строит GestureDemo.Nod и
    /// GestureDemo.Shake, как в ядре (tests/DanceLab.Core.Tests/GestureTests.cs). Окно
    /// не создаётся (StaRunner).
    /// </summary>
    public class GestureHeadTests
    {
        /// <summary>Размер окна тестов: как в раскладке (окно по умолчанию 1320 на 780).</summary>
        private const double RootWidth = 1320.0;

        private const double RootHeight = 780.0;

        /// <summary>Тик жестов окна: 1/30 секунды.</summary>
        private const double Step = 1.0 / 30.0;

        [Fact]
        public void Step_WithoutScreen_NodFiresFreeNodOnFrontEdge_ShakeFires_NoCursor()
        {
            StaRunner.Run(() =>
            {
                var controller = new GestureController();
                var freeNods = 0;
                var shakes = 0;
                var activations = 0;
                controller.FreeNod += () => freeNods++;
                controller.Shake += () => shakes++;
                controller.Activated += _ => activations++;
                var noTargets = Array.Empty<GestureTarget>();

                // стойка: часы трекера идут, кивка и покачивания нет
                for (var i = 0; i < 30; i++)
                {
                    controller.Step(Step, GestureDemo.Stance(), noTargets, RootWidth, RootHeight, null);
                }

                Assert.Equal(0, freeNods);
                Assert.Equal(0, shakes);

                // кивок держится 2 секунды: ровно один FreeNod на переднем фронте (S121)
                for (var i = 0; i < 60; i++)
                {
                    controller.Step(Step, GestureDemo.Nod(-0.10), noTargets, RootWidth, RootHeight, null);
                }

                Assert.Equal(1, freeNods);
                Assert.Equal(0, activations);
                Assert.False(controller.CursorVisible, "без плоскости курсора нет");
                Assert.False(controller.HasTarget, "без плоскости выбора нет");
                Assert.Empty(controller.HaloBounds);

                // подъём головы и второй кивок после восстановления: снова ровно один
                for (var i = 0; i < 30; i++)
                {
                    controller.Step(Step, GestureDemo.Stance(), noTargets, RootWidth, RootHeight, null);
                }

                for (var i = 0; i < 60; i++)
                {
                    controller.Step(Step, GestureDemo.Nod(-0.10), noTargets, RootWidth, RootHeight, null);
                }

                Assert.Equal(2, freeNods);
                Assert.Equal(0, activations);

                // покачивание зовётся и без плоскости: две стороны в окне — один сигнал (S76)
                for (var i = 0; i < 30; i++)
                {
                    controller.Step(Step, GestureDemo.Stance(), noTargets, RootWidth, RootHeight, null);
                }

                for (var i = 0; i < 9; i++)
                {
                    controller.Step(Step, GestureDemo.Shake(0.10), noTargets, RootWidth, RootHeight, null);
                }

                for (var i = 0; i < 9; i++)
                {
                    controller.Step(Step, GestureDemo.Shake(-0.10), noTargets, RootWidth, RootHeight, null);
                }

                Assert.Equal(1, shakes);
                Assert.Equal(2, freeNods); // кивков больше не было
                Assert.False(controller.CursorVisible);
                Assert.Empty(controller.HaloBounds);
            });
        }

        [Fact]
        public void Step_WithScreen_HoveredTarget_NodActivates_FreeNodSilent()
        {
            StaRunner.Run(() =>
            {
                var controller = new GestureController();
                var freeNods = 0;
                var activations = 0;
                FrameworkElement? activated = null;
                controller.FreeNod += () => freeNods++;
                controller.Activated += element =>
                {
                    activations++;
                    activated = element;
                };

                var root = new Grid { Width = RootWidth, Height = RootHeight };
                var button = new Button { Width = 220, Height = 64, Content = "Цель" };
                root.Children.Add(button);
                root.Measure(new Size(RootWidth, RootHeight));
                root.Arrange(new Rect(0, 0, RootWidth, RootHeight));
                root.UpdateLayout();
                var bounds = button.TransformToAncestor(root).TransformBounds(new Rect(button.RenderSize));
                var targets = new GestureTarget[] { new(button, bounds) };
                var aimX = bounds.Left + (bounds.Width / 2.0);
                var aimY = bounds.Top + (bounds.Height / 2.0);

                // наведение на цель по лучу руки на плоскость демо-сцены (S115)
                var aim = GestureDemo.PointAt(aimX, aimY, RootWidth, RootHeight);
                for (var i = 0; i < 10; i++)
                {
                    controller.Step(Step, aim, targets, RootWidth, RootHeight, GestureDemo.Scene);
                }

                Assert.True(controller.CursorVisible, "со сценой курсор показан");
                Assert.Equal(button, controller.ActiveElement);

                // кивок с выбранной целью нажимает её (S76), FreeNod не зовётся (S121)
                for (var i = 0; i < 3; i++)
                {
                    controller.Step(Step, WithHeadShift(aim, 0.0, -0.10), targets, RootWidth, RootHeight, GestureDemo.Scene);
                }

                Assert.Equal(1, activations);
                Assert.Equal(button, activated);
                Assert.Equal(0, freeNods);
            });
        }

        [Fact]
        public void HeadAnswer_ByScreens_QuestionsGetButtonActions()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var area = new Grid { Width = RootWidth, Height = RootHeight };
                area.Children.Add(chrome.Root);
                area.Measure(new Size(RootWidth, RootHeight));
                area.Arrange(new Rect(0, 0, RootWidth, RootHeight));
                area.UpdateLayout();
                var demo = DemoProfiles.Build(withDemo: true, demoCurrent: true).Profiles
                    .First(p => p.Name == "Демо");
                var suggestSimilarity = (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2.0;

                // вход, ритуал не окончен: вопроса нет (S121)
                chrome.Show(PreGameScreen.Login);
                chrome.SetRitual(new RitualState(RitualPhase.ArmsOut, 1, 0.5, null, null, true),
                    new ProfileMatch(null, 0.0), string.Empty);
                Assert.False(chrome.HasHeadAnswer);
                Assert.Equal((null, null), chrome.HeadAnswer);

                // вход, предложение «Это вы, Имя?»: кивок «Это я», покачивание «Выбрать профиль» (S121)
                var accepted = false;
                var profileOpened = false;
                chrome.LoginAccepted += () => accepted = true;
                chrome.ProfileOpened += () => profileOpened = true;
                chrome.SetRitual(new RitualState(RitualPhase.Done, 3, 1.0, null, null, true),
                    new ProfileMatch(demo, suggestSimilarity), string.Empty);
                Assert.True(chrome.HasHeadAnswer);
                chrome.HeadAnswer.Yes!.Invoke();
                chrome.HeadAnswer.No!.Invoke();
                Assert.True(accepted, "Yes — то же, что кнопка «Это я»");
                Assert.True(profileOpened, "No — то же, что «Выбрать профиль»");

                // вход, известный профиль: кивок входит сразу, запасного нет (S121)
                chrome.SetRitual(new RitualState(RitualPhase.Done, 3, 1.0, null, null, true),
                    new ProfileMatch(demo, 0.99), string.Empty);
                Assert.True(chrome.HasHeadAnswer);
                Assert.NotNull(chrome.HeadAnswer.Yes);
                Assert.Null(chrome.HeadAnswer.No);

                // главное меню и стили: вопроса нет
                chrome.Show(PreGameScreen.Menu);
                Assert.False(chrome.HasHeadAnswer);
                chrome.Show(PreGameScreen.Styles);
                Assert.False(chrome.HasHeadAnswer);

                // «Параметры сцены» без сцены: кивок «Настроить сцену», запасного нет (S121)
                var setupRequested = false;
                chrome.SceneSetupRequested += () => setupRequested = true;
                chrome.SetScene(SceneSettings.Empty);
                chrome.Show(PreGameScreen.SceneParams);
                Assert.True(chrome.HasHeadAnswer);
                chrome.HeadAnswer.Yes!.Invoke();
                Assert.True(setupRequested, "Yes — то же, что кнопка «Настроить сцену»");
                Assert.Null(chrome.HeadAnswer.No);

                // «Параметры сцены» со сценой: вопроса нет
                chrome.SetScene(SceneSettings.Empty.WithScreen(GestureDemo.Scene, DateTime.UtcNow));
                chrome.Show(PreGameScreen.SceneParams);
                Assert.False(chrome.HasHeadAnswer);

                // «Настройки» (specs/player/trial-settings.md, S2, T110ae3): вопроса «да» нет,
                // «нет» ведёт в главное меню
                var settingsBack = false;
                chrome.ScreenShown += s => { if (s == PreGameScreen.Menu) { settingsBack = true; } };
                chrome.Show(PreGameScreen.Settings);
                Assert.Null(chrome.HeadAnswer.Yes);
                chrome.HeadAnswer.No!.Invoke();
                Assert.True(settingsBack, "No — то же, что «‹ Главное»");

                // полная настройка по шагам (S121)
                var next = false;
                var ready = false;
                var retry = false;
                var restart = false;
                var keep = false;
                var finished = false;
                chrome.SceneSetupNext += () => next = true;
                chrome.SceneSetupReady += () => ready = true;
                chrome.SceneSetupRetry += () => retry = true;
                chrome.SceneSetupRestart += () => restart = true;
                chrome.SceneSetupKeep += () => keep = true;
                chrome.SceneSetupFinishRequested += () => finished = true;
                chrome.Show(PreGameScreen.SceneSetup);
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Diagonal);
                Assert.True(chrome.HasHeadAnswer);
                chrome.HeadAnswer.Yes!.Invoke();
                Assert.True(next, "диагональ: кивок «Дальше ›»");
                Assert.Null(chrome.HeadAnswer.No);
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Ready);
                chrome.HeadAnswer.Yes!.Invoke();
                Assert.True(ready, "готовность: кивок «Готов»");
                Assert.Null(chrome.HeadAnswer.No);
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Place);
                Assert.False(chrome.HasHeadAnswer, "шаг места: кивок и покачивание ничего не делают (S128, T110af3a)");
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Retry);
                chrome.HeadAnswer.Yes!.Invoke();
                Assert.True(retry, "повтор решателя: кивок «Повторить показ»");
                Assert.Null(chrome.HeadAnswer.No);
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.AccuracyLow);
                chrome.HeadAnswer.Yes!.Invoke();
                chrome.HeadAnswer.No!.Invoke();
                Assert.True(restart, "низкая точность: кивок «Повторить настройку»");
                Assert.True(keep, "низкая точность: покачивание «Сохранить как есть»");
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Points);
                Assert.False(chrome.HasHeadAnswer, "показы точек: вопроса нет");
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Done);
                Assert.True(chrome.HasHeadAnswer);
                chrome.HeadAnswer.Yes!.Invoke();
                Assert.True(finished, "итог настройки: кивок «Готов» (S126, T110ac)");
                Assert.Null(chrome.HeadAnswer.No);

                // быстрая проверка: обычная без вопроса, без экрана сцены — «да» и «нет» (S114, S121)
                var checkSkipped = false;
                chrome.SceneCheckSkipped += () => checkSkipped = true;
                chrome.Show(PreGameScreen.SceneCheck);
                Assert.False(chrome.HasHeadAnswer);
                chrome.SetSceneCheckNoScreen(true);
                Assert.True(chrome.SceneCheckNoScreen);
                Assert.True(chrome.HasHeadAnswer);
                chrome.HeadAnswer.No!.Invoke();
                Assert.True(checkSkipped, "без экрана: покачивание «Позже»");
                Assert.True(chrome.HeadAnswer.Yes != null, "без экрана: кивок «Настроить сцену»");
                chrome.SetSceneCheckNoScreen(false);
                Assert.False(chrome.HasHeadAnswer);
            });
        }

        [Fact]
        public void Step_PlaneDisappears_AfterCursor_HidesCursor_ClearsSelection_FiresPointingChanged()
        {
            StaRunner.Run(() =>
            {
                var controller = new GestureController();
                var pointingChanges = 0;
                controller.PointingChanged += () => pointingChanges++;
                var root = new Grid { Width = RootWidth, Height = RootHeight };
                var button = new Button { Width = 220, Height = 64, Content = "Цель" };
                root.Children.Add(button);
                root.Measure(new Size(RootWidth, RootHeight));
                root.Arrange(new Rect(0, 0, RootWidth, RootHeight));
                root.UpdateLayout();
                var bounds = button.TransformToAncestor(root).TransformBounds(new Rect(button.RenderSize));
                var targets = new GestureTarget[] { new(button, bounds) };
                var aimX = bounds.Left + (bounds.Width / 2.0);
                var aimY = bounds.Top + (bounds.Height / 2.0);

                // курсор показан и цель выбрана на плоскости демо-сцены (S115)
                var aim = GestureDemo.PointAt(aimX, aimY, RootWidth, RootHeight);
                for (var i = 0; i < 10; i++)
                {
                    controller.Step(Step, aim, targets, RootWidth, RootHeight, GestureDemo.Scene);
                }

                Assert.True(controller.CursorVisible, "наведению нужен видимый курсор");
                Assert.Equal(button, controller.ActiveElement);
                var changesWithCursor = pointingChanges;

                // плоскость пропала (S115, S120, T110d): нарисованный курсор не остаётся —
                // курсор скрыт, выбор и ореолы пусты, PointingChanged ровно один раз
                for (var i = 0; i < 5; i++)
                {
                    controller.Step(Step, aim, targets, RootWidth, RootHeight, null);
                }

                Assert.False(controller.CursorVisible, "после пропажи плоскости курсора нет");
                Assert.False(controller.HasTarget, "после пропажи плоскости выбора нет");
                Assert.Null(controller.ActiveElement);
                Assert.Empty(controller.HaloBounds);
                Assert.Equal(changesWithCursor + 1, pointingChanges);
            });
        }

        /// <summary>Поза с головой, сдвинутой на dxM и dyM: кивок или покачивание, не отпуская наведения.</summary>
        private static ReconstructedPose WithHeadShift(ReconstructedPose pose, double dxM, double dyM)
        {
            var joints = pose.Joints
                .Select(joint => joint.Name == "Head"
                    ? new ReconstructedJoint(joint.Name, joint.X + dxM, joint.Y + dyM, joint.Z, joint.Origin, joint.Confidence)
                    : joint)
                .ToList();
            return new ReconstructedPose(0, joints);
        }
    }
}
