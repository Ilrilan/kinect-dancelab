// T111f5d2g: безоконная проверка кнопок экранов сцены с объявленными командами
// (specs/player/trial-architecture.md, T111f5d2d пункт g): у каждой переведённой кнопки
// «Настройка сцены», «Позже», ступеней диагонали, «Высота сенсора ›», «Сохранить»,
// «Дальше ›», «Готов», «Повторить показ», «Повторить настройку», «Сохранить как есть»
// объявлен Press той же цели из Targets.PreGame.Scene, а действия жеста нет (Band.SetBand
// ставит обработчик Click и Gesture.SetAction только кнопкам с действием, поэтому пустой
// GetAction и отсутствие команды вида показывает перевод). Мышь и жест ведёт таблица:
// подъём Click на кнопке с командой даёт ровно одну команду через PointerInput. Кнопки
// полосы высоты («± 1 см», «по сенсору», «‹ Диагональ») остались действиями: команды
// не объявляют. Ответ головой на проверке без экрана ведут строки шага NoScreen
// (T111f4k3a): Confirm и Cancel ведут те же действия, что «Настроить сцену» и «Позже».
// Окно не создаётся, поток STA (как SceneParamsHeightScreenTests и GameChromeCommandsTests).
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using DanceLab.Core.Flow;
using DanceLab.Core.Scene;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    public class FlowSceneButtonsTests
    {
        /// <summary>Сцена с экраном (S117): таблица «Параметров сцены» со ступенями диагонали.</summary>
        private static SceneSettings SceneWithScreen() => SceneSettings.Empty
            .WithScreen(new ScreenPlane(new Vec3(0.0, -0.07, 2.5), 0.0, 0.0, 1.439, 0.809), DateTime.UtcNow);

        /// <summary>Кнопки-потомки элемента в порядке дерева.</summary>
        private static List<Button> DescendantButtons(DependencyObject root)
        {
            var buttons = new List<Button>();
            for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
            {
                var child = (DependencyObject)VisualTreeHelper.GetChild(root, i);
                if (child is Button button)
                {
                    buttons.Add(button);
                }

                buttons.AddRange(DescendantButtons(child));
            }

            return buttons;
        }

        /// <summary>Текст кнопки (одна надпись TextBlock).</summary>
        private static string? TextOf(Button button) => (button.Content as TextBlock)?.Text;

        /// <summary>Кнопка полосы по надписи; нет — null.</summary>
        private static Button? ButtonOf(PreGameChrome chrome, string title)
        {
            foreach (var button in DescendantButtons(chrome.Root))
            {
                if (TextOf(button) == title)
                {
                    return button;
                }
            }

            return null;
        }

        /// <summary>У переведённой кнопки объявлена команда с целью, действия жеста нет.</summary>
        private static void AssertCommand(Button button, string target)
        {
            Assert.Equal(CommandKind.Press, FlowDecl.GetKind(button));
            Assert.Equal(target, FlowDecl.GetTarget(button));
            Assert.Null(Gesture.GetAction(button)); // без действия жеста: нет и обработчика Click
            Assert.Equal("band-target", button.Tag);
        }

        /// <summary>Раковина команд и мышиный вход над корнем вида: маршалер «исполнить
        /// сразу», режим игры (как в GameChromeCommandsTests).</summary>
        private static (List<FlowCommand> Commands, PointerInput Pointer) SetupInput(PreGameChrome chrome)
        {
            var commands = new List<FlowCommand>();
            var input = new UserInput(commands.Add, action => action(),
                new InputOptions { Mode = UiMode.Game, Gestures = true });
            var root = new Grid { Width = 1320.0, Height = 780.0 };
            root.Children.Add(chrome.Root);
            root.Measure(new Size(1320.0, 780.0));
            root.Arrange(new Rect(0, 0, 1320.0, 780.0));
            return (commands, new PointerInput(root, input));
        }

        /// <summary>(а) Вопрос проверки без экрана сцены: «Настроить сцену» и «Позже»
        /// объявляют Press тех же целей, что стояли в подписках окна.</summary>
        [Fact]
        public void SceneCheckNoScreen_Buttons_DeclarePressCommands()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.Show(PreGameScreen.SceneCheck);
                chrome.SetSceneCheckNoScreen(true);
                AssertCommand(ButtonOf(chrome, "Настроить сцену")!, Targets.SceneSetupRequested);
                AssertCommand(ButtonOf(chrome, "Позже")!, Targets.SceneCheckSkipped);
            });
        }

        /// <summary>(б) Мышь и кнопка ведут одну команду: у «Позже» своего обработчика Click
        /// нет, подъём Click кормит PointerInput ровно один раз.</summary>
        [Fact]
        public void SceneCheckLater_MouseFeedsSinglePressCommand()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.Show(PreGameScreen.SceneCheck);
                var (commands, pointer) = SetupInput(chrome);
                ButtonOf(chrome, "Позже")!.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
                var command = Assert.Single(commands);
                Assert.Equal(CommandKind.Press, command.Kind);
                Assert.Equal(Targets.SceneCheckSkipped, command.TargetId);
                Assert.Equal(FlowSource.Pointer, command.Source);
                pointer.Dispose();
            });
        }

        /// <summary>(в) Ответ головой на проверке без экрана ведут строки шага NoScreen
        /// (T111f4k3a): Confirm ведёт полную настройку той же целью, что кнопка «Настроить
        /// сцену», Cancel — в меню, как «Позже».</summary>
        [Fact]
        public void SceneCheckNoScreen_RowsLeadBandActions()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.Show(PreGameScreen.SceneCheck);
                chrome.SetSceneCheckNoScreen(true);
                Assert.NotNull(chrome.SceneCheckSetupButton);
                Assert.NotNull(chrome.SceneCheckLaterButton);
                var noScreen = PlayerFlow.Table[FlowState.PreGame(PreGameScreen.SceneCheck, "NoScreen")];
                var confirm = Assert.Single(noScreen[new FlowKey(CommandKind.Confirm, null)]);
                Assert.Equal(FlowState.PreGame(PreGameScreen.SceneSetup, "Diagonal"), confirm.To);
                Assert.Equal(Targets.SceneSetupRequested, confirm.Action);
                var cancel = Assert.Single(noScreen[new FlowKey(CommandKind.Cancel, null)]);
                Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), cancel.To);
                Assert.Equal(Targets.SceneCheckSkipped, cancel.Action);
            });
        }

        /// <summary>(г) «Параметры сцены» без сцены: «Настроить сцену» объявляет Press
        /// SceneSetup.Requested, как прежде поднимала событие.</summary>
        [Fact]
        public void SceneParamsWithoutScene_SetupButton_DeclaresPress()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.SetScene(SceneSettings.Empty);
                chrome.Show(PreGameScreen.SceneParams);
                AssertCommand(ButtonOf(chrome, "Настроить сцену")!, Targets.SceneSetupRequested);
            });
        }

        /// <summary>(д) Ступени диагонали «Параметров сцены» объявляют Press строителя с той
        /// же ступенью; «Сохранить» и «Высота сенсора ›» подают команды таблицы (T111f5d2g);
        /// «‹ Диагональ» полосы высоты подаёт команду (T111f5d2ze).</summary>
        [Fact]
        public void SceneParamsDiagonalSteps_DeclareBuilders_HeightBackDeclaresCommand()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.SetScene(SceneWithScreen());
                chrome.Show(PreGameScreen.SceneParams);
                foreach (var title in new[] { "43", "50", "55", "65" })
                {
                    AssertCommand(ButtonOf(chrome, title)!, Targets.SceneParamsDiagonalStep(title));
                }

                AssertCommand(ButtonOf(chrome, "Сохранить")!, Targets.SceneParamsSave);
                AssertCommand(ButtonOf(chrome, "Высота сенсора ›")!, Targets.SceneParamsHeight);
                chrome.OpenHeightBand(); // режим высоты: возврат к диагонали подаёт команду таблицы (T111f5d2ze)
                AssertCommand(ButtonOf(chrome, "‹ Диагональ")!, Targets.SceneParamsDiagonalMode);
            });
        }

        /// <summary>(е) Ступени диагонали настройки и «Дальше ›» объявляют Press тех же
        /// целей, что стояли в подписках окна.</summary>
        [Fact]
        public void SceneSetupDiagonalSteps_DeclareBuilders()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.Show(PreGameScreen.SceneSetup);
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Diagonal);
                foreach (var title in new[] { "43", "50", "55", "65" })
                {
                    AssertCommand(ButtonOf(chrome, title)!, Targets.SceneSetupDiagonalStep(title));
                }

                AssertCommand(ButtonOf(chrome, "Дальше ›")!, Targets.SceneSetupNext);
            });
        }

        /// <summary>(ж) Полосы шагов настройки: «Готов», «Повторить показ», «Повторить
        /// настройку», «Сохранить как есть» и «Готов» итога объявляют Press целей таблицы.</summary>
        [Fact]
        public void SceneSetupStepBands_DeclareCommands()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.Show(PreGameScreen.SceneSetup);
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Ready);
                AssertCommand(ButtonOf(chrome, "Готов")!, Targets.SceneSetupReady);
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Retry);
                AssertCommand(ButtonOf(chrome, "Повторить показ")!, Targets.SceneSetupRetry);
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.AccuracyLow);
                AssertCommand(ButtonOf(chrome, "Повторить настройку")!, Targets.SceneSetupRestart);
                AssertCommand(ButtonOf(chrome, "Сохранить как есть")!, Targets.SceneSetupKeep);
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Done);
                AssertCommand(ButtonOf(chrome, "Готов")!, Targets.SceneSetupFinish);
            });
        }
    }
}
