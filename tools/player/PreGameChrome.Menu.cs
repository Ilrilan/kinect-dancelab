// PreGameChrome.Menu.cs — главное меню.
// Вынесено из PreGameChrome.cs (T111f5d1, specs/player/architecture.md): чистый перенос
// методов, свойств с телами и вложенных типов группы «Menu» в partial-класс, без изменения кода.
// T111f5d2m: шесть кнопок объявляют команды таблицы (мышь и жест ведёт таблица переходов);
// обработчиков Click и действий жеста нет, вид сам экраны не показывает: «Танцевать» ведёт
// действие окна Record.Dance (ShowScreen(Styles), MainWindow.Flow.Record.cs), прочие — их
// регистрации в MainWindow.Flow.Scene.cs и MainWindow.Flow.Misc.cs.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;

namespace DanceLab.Player
{
    /// <summary>
    /// Часть класса PreGameChrome: главное меню (specs/player/pre-game.md,
    /// specs/player/layout-gesture.md). Код перенесён из PreGameChrome.cs без изменений.
    /// </summary>
    internal sealed partial class PreGameChrome
    {
        /// <summary>Кнопка «Настройки» главного меню (S2, T110ae3) — для проверок;
        /// меню не показано — null.</summary>
        public Button? MenuSettingsButton => band.FindBandButton("Настройки");
        /// <summary>Текст строки подсказки меню паузы (S148): MainWindow передаёт его в
        /// GameChrome.SetPauseMenuHint при открытии меню. Как подсказка полосы, но без
        /// «и назад»: на паузе покачивание продолжает танец (словарь
        /// specs/player/labels.md, правка первого контура T110y1b); на паузе голос слушает
        /// (S84), и строка его называет, в главном меню строки слова про голос нет
        /// (T112z-e3-a-b).</summary>
        public string MenuHintText => GestureHints.WithVoice(GestureHints.GestureHintPause, true);
        /// <summary>Главное меню (S140, T109lb; рамка редакции 3, T110y1): полоса из шести кнопок
        /// (полоса заполнена до предела шести полосных целей, specs/player/gesture-targets.md),
        /// поле содержания пустое.</summary>
        private void RebuildMenu()
        {
            contentPanel.Children.Clear();
            band.SetBand(false,
                new BandItem(CommandLabels.Dance, CommandKind.Press, Targets.RecordDance), // Styles зовёт действие окна (T111f5d2m)
                new BandItem("Обучение", CommandKind.Press, Targets.TutorialOpen),
                new BandItem("Настройка сцены", CommandKind.Press, Targets.SceneSetupRequested), // полная настройка (S112, T109t2)
                new BandItem("Параметры сцены", CommandKind.Press, Targets.SceneParamsOpen), // экран параметров (S117, T109t1)
                new BandItem("3D сцена", CommandKind.Press, Targets.Scene3dOpen), // аксонометрия (S118, T109t2)
                new BandItem("Настройки", CommandKind.Press, Targets.SettingsOpen)); // экран настроек (S2, T110ae2)
        }
    }
}
