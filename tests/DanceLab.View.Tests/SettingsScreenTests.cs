using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using DanceLab.Core.Settings;
using PlayerTrial;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Экран «Настройки» без окна (specs/player/trial-settings.md, S2, S7, T110ae3): при
    /// умолчании значение «2,5 с»; SetTuning обновляет текст («2,0 с»); «−» и «+» подают
    /// −1 и +1; кнопка «Настройки» существует в главном меню; вопроса «да» на экране нет,
    /// «нет» ведёт в главное меню; после ухода с экрана кнопки-аксессоры дают null.
    /// </summary>
    public class SettingsScreenTests
    {
        private const double RootWidth = 1280.0;

        private const double RootHeight = 720.0;

        /// <summary>Хром на сетке корневого размера: Show и перестройки работают без окна.</summary>
        private static PreGameChrome BuildChrome()
        {
            var chrome = new PreGameChrome();
            var area = new Grid { Width = RootWidth, Height = RootHeight };
            area.Children.Add(chrome.Root);
            area.Measure(new Size(RootWidth, RootHeight));
            area.Arrange(new Rect(0, 0, RootWidth, RootHeight));
            area.UpdateLayout();
            return chrome;
        }

        [Fact]
        public void SettingsScreen_ValueText_StepsAndBackToMenu()
        {
            StaRunner.Run(() =>
            {
                var chrome = BuildChrome();

                // главное меню: шестая кнопка полосы «Настройки» есть (S2, T110ae3)
                chrome.Show(PreGameScreen.Menu);
                Assert.NotNull(chrome.MenuSettingsButton);

                // экран настроек при умолчании: значение «2,5 с» (S2)
                chrome.Show(PreGameScreen.Settings);
                Assert.Equal("2,5 с", chrome.SettingsHoldValueText);
                Assert.NotNull(chrome.SettingsMinusButton);
                Assert.NotNull(chrome.SettingsPlusButton);

                // «−» и «+» несут команды Press с шагами -1 и +1 (S2, T111f5d2h): как их читает
                // PointerInput (FlowDecl.GetKind/GetTarget); границы шага решает окно
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind(chrome.SettingsMinusButton!));
                Assert.Equal(Targets.SettingsHoldStep(-1), FlowDecl.GetTarget(chrome.SettingsMinusButton!));
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind(chrome.SettingsPlusButton!));
                Assert.Equal(Targets.SettingsHoldStep(1), FlowDecl.GetTarget(chrome.SettingsPlusButton!));

                // окно подаёт новое значение: текст «2,0 с» (S2)
                chrome.SetTuning(new TuningSettings(2.0));
                Assert.Equal("2,0 с", chrome.SettingsHoldValueText);

                // вопроса «да» нет; «нет» ведёт в главное меню (S2)
                Assert.Null(chrome.HeadAnswer.Yes);
                var backToMenu = false;
                chrome.ScreenShown += s => { if (s == PreGameScreen.Menu) { backToMenu = true; } };
                chrome.HeadAnswer.No!.Invoke();
                Assert.True(backToMenu, "No — то же, что «‹ Главное»");
                Assert.Equal(PreGameScreen.Menu, chrome.CurrentScreen);
            });
        }

        /// <summary>После ухода с экрана кнопки-аксессоры дают null (замечание критика
        /// T110ac, пункт 6): и с настроек, и с настройки сцены (S2, T110ae3).</summary>
        [Fact]
        public void Accessors_GiveNullAfterLeavingScreen()
        {
            StaRunner.Run(() =>
            {
                var chrome = BuildChrome();

                chrome.Show(PreGameScreen.Settings);
                Assert.NotNull(chrome.SettingsMinusButton);
                Assert.NotNull(chrome.SettingsPlusButton);

                // уход с настроек: кнопки «−»/«+» сброшены
                chrome.Show(PreGameScreen.Menu);
                Assert.Null(chrome.SettingsMinusButton);
                Assert.Null(chrome.SettingsPlusButton);

                // уход с настройки сцены: «Готов» сброшен (T110ac, пункт 6)
                chrome.Show(PreGameScreen.SceneSetup);
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Done);
                Assert.NotNull(chrome.SceneSetupDoneButton);
                chrome.Show(PreGameScreen.Menu);
                Assert.Null(chrome.SceneSetupDoneButton);
            });
        }

        /// <summary>Кнопка шапки возврата на экране «Настройки» подписана «‹ Главное»
        /// (S2, specs/player/trial-settings.md, T110ae4: экран первого уровня, открыт из
        /// главного меню) и объявляет команду Back (specs/player/trial-architecture.md,
        /// «Виды»: кнопка несёт FlowDecl.Kind, T111f2c2). Куда ведёт нажатие, решает таблица
        /// окна: путь мыши и жеста покрыт проверками подключения окна
        /// (MainWindowFlowWiringTests, «Настройки» — жестовый путь в меню).</summary>
        [Fact]
        public void SettingsScreen_HeaderBackButton_SaysBackToMenu_AndDeclaresBack()
        {
            StaRunner.Run(() =>
            {
                var chrome = BuildChrome();
                chrome.Show(PreGameScreen.Settings);

                var backButton = FindButtonByText(chrome.Root, "‹ Главное");
                Assert.NotNull(backButton);
                Assert.Equal(CommandKind.Back, FlowDecl.GetKind(backButton!));
            });
        }

        /// <summary>Кнопка с подписью text в дереве chrome.Root (рекурсивно, по Content-TextBlock).</summary>
        private static Button? FindButtonByText(System.Windows.DependencyObject root, string text)
        {
            var children = System.Windows.Media.VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < children; i++)
            {
                var child = System.Windows.Media.VisualTreeHelper.GetChild(root, i);
                if (child is Button button && button.Content is TextBlock label && label.Text == text)
                {
                    return button;
                }

                var found = FindButtonByText(child, text);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }
    }
}
