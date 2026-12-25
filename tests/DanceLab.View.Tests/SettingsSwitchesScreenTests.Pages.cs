using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using DanceLab.Core.Gestures;
using DanceLab.Core.Settings;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Включатели способов на экране «Настройки» без окна (specs/player/
    /// trial-gesture-menu-confirmation.md, S156, T156): блок «Способы подтверждения» — шесть
    /// строк «подпись + кнопка-переключатель „вкл“/„выкл“» на второй странице (кнопки «‹»
    /// и «›», экран открывается на первой — удержание); включатели несут команды Press
    /// с методом и новым значением (T111f5d2h); SetTuning обновляет тексты кнопок на открытой странице;
    /// ошибка последнего нажатия (ShowSettingsError) показывается и сбрасывается следующим
    /// нажатием; компоновка обеих страниц проходит поле содержания и предел целей; подсказки
    /// собираются по включателям (один сборщик GestureHint, три случая). Окно не создаётся
    /// (StaRunner), как в SettingsScreenTests.
    /// </summary>
    public partial class SettingsSwitchesScreenTests
    {
        /// <summary>Надпись кнопки: Content-TextBlock или пусто.</summary>
        private static string ButtonText(Button button)
        {
            return button.Content is TextBlock label ? label.Text : string.Empty;
        }

        /// <summary>Нажатие кнопки мышью (тот же путь, что жест: Gesture.SetAction зовёт одно).</summary>
        private static void Click(FrameworkElement button)
        {
            button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        }


        [Fact]
        public void SettingsMethodsPage_SixRows_Values_ToggleCommands_AndBack()
        {
            StaRunner.Run(() =>
            {
                var chrome = BuildChrome();
                chrome.SetTuning(new TuningSettings(2.5)); // все способы включены по умолчанию (S156)

                // экран открывается на первой странице: удержание, включателей нет (S156, T156)
                chrome.Show(PreGameScreen.Settings);
                Assert.Equal(1, chrome.SettingsPage);
                Assert.Null(chrome.SettingsMethodButton(PreGameChrome.SettingsMethod.Nod));
                Assert.NotNull(chrome.SettingsMinusButton);
                Assert.NotNull(chrome.SettingsPlusButton);

                // «›» открывает страницу способов: шесть строк-переключателей, все «вкл»
                Assert.NotNull(chrome.SettingsMethodsForwardButton);
                chrome.ShowMethodsPage(); // действие таблицы: страница способов (T111f5d2h)
                Assert.Equal(2, chrome.SettingsPage);
                Assert.Null(chrome.SettingsMinusButton);
                Assert.Null(chrome.SettingsPlusButton);
                Assert.NotNull(chrome.SettingsHoldBackButton);
                foreach (var (method, _) in PreGameChrome.MethodRows)
                {
                    var button = chrome.SettingsMethodButton(method);
                    Assert.NotNull(button);
                    Assert.Equal("вкл", ButtonText(button!));
                }

                // включатели несут команды Press с методом и новым значением (S156, T156,
                // T111f5d2h): как их читает PointerInput (FlowDecl.GetKind/GetTarget); все
                // способы включены, обе цели «Off»
                Assert.Equal(CommandKind.Press,
                    FlowDecl.GetKind(chrome.SettingsMethodButton(PreGameChrome.SettingsMethod.Nod)!));
                Assert.Equal(Targets.SettingsMethodToggle("NodOff"),
                    FlowDecl.GetTarget(chrome.SettingsMethodButton(PreGameChrome.SettingsMethod.Nod)!));
                Assert.Equal(CommandKind.Press,
                    FlowDecl.GetKind(chrome.SettingsMethodButton(PreGameChrome.SettingsMethod.Voice)!));
                Assert.Equal(Targets.SettingsMethodToggle("VoiceOff"),
                    FlowDecl.GetTarget(chrome.SettingsMethodButton(PreGameChrome.SettingsMethod.Voice)!));

                // окно применяет (SetTuning): тексты кнопок обновляются, страница сохраняется
                chrome.SetTuning(new TuningSettings(2.5, nod: false, shake: true, sideArm: true, foot: true, cursorHold: true, voice: false));
                Assert.Equal(2, chrome.SettingsPage);
                Assert.Equal("выкл", ButtonText(chrome.SettingsMethodButton(PreGameChrome.SettingsMethod.Nod)!));
                Assert.Equal("вкл", ButtonText(chrome.SettingsMethodButton(PreGameChrome.SettingsMethod.Shake)!));
                Assert.Equal("выкл", ButtonText(chrome.SettingsMethodButton(PreGameChrome.SettingsMethod.Voice)!));

                // «‹» возвращает страницу удержания: включателей нет, «−»/«+» на месте
                chrome.ShowHoldPage(); // действие таблицы: страница удержания (T111f5d2h)
                Assert.Equal(1, chrome.SettingsPage);
                Assert.Null(chrome.SettingsMethodButton(PreGameChrome.SettingsMethod.Nod));
                Assert.NotNull(chrome.SettingsMinusButton);
                Assert.NotNull(chrome.SettingsPlusButton);

                // повторное открытие экрана начинается с первой страницы (S156, T156)
                chrome.Show(PreGameScreen.Settings);
                Assert.Equal(1, chrome.SettingsPage);
            });
        }

        /// <summary>Ошибка последнего нажатия (S156, T156): показывается на экране настроек
        /// вместо сообщения о сохранении и сбрасывается следующим успешным нажатием
        /// (перестройкой экрана).</summary>
        [Fact]
        public void SettingsError_ShownUntilNextPress()
        {
            StaRunner.Run(() =>
            {
                var chrome = BuildChrome();
                chrome.Show(PreGameScreen.Settings);
                Click(chrome.SettingsMethodsForwardButton!);
                Assert.Equal(string.Empty, chrome.SettingsErrorText);

                chrome.ShowSettingsError(PreGameChrome.SettingsConfirmMethodsError);
                Assert.Equal(PreGameChrome.SettingsConfirmMethodsError, chrome.SettingsErrorText);
                Assert.Equal(PreGameChrome.SettingsConfirmMethodsError, chrome.SettingsErrorText); // держится до следующего нажатия

                // успешное нажатие (окно применило): ошибка сброшена
                chrome.SetTuning(new TuningSettings(2.5));
                Assert.Equal(string.Empty, chrome.SettingsErrorText);
            });
        }
    }
}
