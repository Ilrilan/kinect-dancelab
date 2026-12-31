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
    public partial class SettingsSwitchesScreenTests
    {

        /// <summary>Подсказки по включателям (S156, T156), три случая: все включены — прежние
        /// тексты; выключен кивок — слова про кивок нет; выключены кивок и покачивание — одна
        /// строка про руку. Оба контекста: «нет и назад» на экранах рамки и «нет» в главном
        /// меню; подсказка на открытом экране пересобирается сразу.</summary>
        [Fact]
        public void Hints_AssembledBySwitches_ThreeCases()
        {
            StaRunner.Run(() =>
            {
                // сборщик — единственный источник текста; прежние константы ему равны
                Assert.Equal("Рука: наведите на кнопку", GestureHints.GestureHint(false, false, false));
                Assert.Equal("Рука: наведите на кнопку · Покачивание: нет и назад", GestureHints.GestureHint(false, false, true));
                Assert.Equal("Рука: наведите на кнопку · Кивок: да", GestureHints.GestureHint(false, true, false));
                Assert.Equal("Рука: наведите на кнопку · Кивок: да · Покачивание: нет и назад · Голос: назовите команду",
                    GestureHints.GestureHintBand); // точный литерал строки полосы (T112z-e3-a-b)
                Assert.Equal(GestureHints.GestureHintPause, GestureHints.GestureHint(true, true, true));
                Assert.Equal("Рука: наведите на кнопку · Кивок: да · Голос: назовите команду",
                    GestureHints.GestureHintFinal); // точный литерал строки итогов (T112z-e3-a-b)
                Assert.Equal(GestureHints.GestureHintMenu, GestureHints.GestureHintPause);

                var chrome = BuildChrome();

                // случай 1: все включены — прежняя подсказка
                chrome.SetConfirmMethods(ConfirmMethods.All);
                chrome.Show(PreGameScreen.Menu);
                Assert.Equal(GestureHints.GestureHintMenu, chrome.StatusLineText);

                // случай 2: кивок выключен — «Кивок: да» пропадает, покачивание остаётся
                var nodOff = new ConfirmMethods { Nod = false, Shake = true, SideArm = true, Foot = true, CursorHold = true };
                chrome.SetConfirmMethods(nodOff);
                Assert.Equal(GestureHints.GestureHint(true, false, true), chrome.StatusLineText); // пересборка без смены экрана (текущий экран — меню)
                chrome.Show(PreGameScreen.Settings);
                Assert.Equal(GestureHints.WithVoice(GestureHints.GestureHint(false, false, true), true), chrome.StatusLineText); // на «Настройках» голос слушает (ux-login 7)
                chrome.Show(PreGameScreen.Menu);
                Assert.Equal(GestureHints.GestureHint(true, false, true), chrome.StatusLineText); // в меню покачивание только «нет»

                // случай 3: выключены кивок и покачивание — одна строка про руку
                var onlyArm = new ConfirmMethods { Nod = false, Shake = false, SideArm = true, Foot = true, CursorHold = true };
                chrome.SetConfirmMethods(onlyArm);
                chrome.Show(PreGameScreen.Settings);
                Assert.Equal(GestureHints.WithVoice(GestureHints.GestureHint(false, false, false), true), chrome.StatusLineText); // на «Настройках» голос слушает (ux-login 7)
                chrome.Show(PreGameScreen.Menu);
                Assert.Equal(GestureHints.GestureHintArmOnly, chrome.StatusLineText);
            });
        }

        /// <summary>Слово про голос по S84 (T112z-e3-a-b): на паузе микрофон слушает, и строка
        /// паузы его называет; в главном меню голоса нет — слово в строке меню отсутствует.</summary>
        [Fact]
        public void MenuHintText_PauseNamesVoice_MenuDoesNot()
        {
            StaRunner.Run(() =>
            {
                var chrome = BuildChrome();
                Assert.Equal("Рука: наведите на кнопку · Кивок: да · Покачивание: нет · Голос: назовите команду",
                    chrome.MenuHintText); // строка паузы: жесты и голос (S84)
                Assert.Equal("Рука: наведите на кнопку · Кивок: да · Покачивание: нет",
                    GestureHints.GestureHintMenu); // строка главного меню — без слова про голос
            });
        }
    }
}
