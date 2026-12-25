// PreGameChrome.Scene.cs — сцена: параметры сцены (SetScene), 3D сцена, вложенный SceneSetupStep.
// Вынесено из PreGameChrome.cs (T111f5d1, specs/player/trial-architecture.md): чистый перенос
// методов, свойств с телами и вложенных типов группы «Scene» в partial-класс, без изменения кода.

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

namespace PlayerTrial
{
    /// <summary>
    /// Часть класса PreGameChrome: сцена: параметры сцены (SetScene), 3D сцена, вложенный SceneSetupStep (specs/player/trial-pre-game.md,
    /// specs/player/trial-layout-gesture.md). Код перенесён из PreGameChrome.cs без изменений.
    /// </summary>
    internal sealed partial class PreGameChrome
    {
        /// <summary>Шаг полной настройки сцены (S112, S113, T110s2): что стоит в ряду 2 и что
        /// подсвечено на площади. Ведёт окно через SetSceneSetupStep.</summary>
        public enum SceneSetupStep
        {
            /// <summary>Ступени диагонали и «Дальше ›».</summary>
            Diagonal,

            /// <summary>Подсказка встать на своё место и «Готов».</summary>
            Ready,

            /// <summary>Игра ждёт смещения игрока в зону места (S128, T110af3a): заголовок
            /// («Сместитесь на шаг влево» и т. п.) и вторая строка («Осталось N см» /
            /// «Стойте на месте») в поле содержания; полосы кнопок нет, кивок и покачивание
            /// ничего не делают.</summary>
            Place,

            /// <summary>Показы по пяти точкам: целей ряда 2 нет, точка подсвечена на площади,
            /// курсор жеста спрятан.</summary>
            Points,

            /// <summary>Решатель не сошёлся: «Повторить показ».</summary>
            Retry,

            /// <summary>Точность низка: «Повторить настройку» и «Сохранить как есть».</summary>
            AccuracyLow,

            /// <summary>Настройка закончена («Сцена настроена», «Сохранить как есть»):
            /// целей ряда 2 нет, окно ведёт в главное меню.</summary>
            Done,
        }
        /// <summary>Сцена из последнего SetScene (S110, T109t1): таблицу параметров строит окно.</summary>
        public void SetScene(SceneSettings scene)
        {
            sceneData = scene ?? SceneSettings.Empty;
            if (CurrentScreen == PreGameScreen.SceneParams)
            {
                RebuildSceneParams(); // сцена изменилась при открытом экране — перестроить
            }

            if (CurrentScreen == PreGameScreen.Scene3d)
            {
                RebuildScene3d(); // сцена изменилась при открытом экране — перестроить
            }
        }
        /// <summary>Холст аксонометрии 3D сцены (S118, T109t2): окно подаёт живых людей,
        /// регрессия читает сводку нарисованного.</summary>
        public SceneCanvas Scene3dCanvas => scene3dCanvas;
        /// <summary>Видимость подписи «Сцена не настроена» на 3D сцене — для проверок регрессии (T109t2).</summary>
        public Visibility Scene3dCaptionVisibility => scene3dView.Caption.Visibility;
        /// <summary>Экран 3D сцены (S118, T109t2; рамка редакции 3, T110y3b): сцена из последнего
        /// SetScene — телевизор, сенсоры, пол, игрок; рисунок и подписи в поле содержания,
        /// полосы нет; сцены нет — холст рисует пол и скелеты, подпись «Сцена не настроена»;
        /// целей нет, кроме шапки.</summary>
        private void RebuildScene3d()
        {
            // экран в поле содержания рамки (T110y3b): холст растягивается на поле,
            // масштаб рисунка и подписи ведёт сам холст от его размеров
            contentPanel.Children.Clear();
            if (!ReferenceEquals(scene3dScreen.Parent, contentPanel))
            {
                (scene3dScreen.Parent as Panel)?.Children.Remove(scene3dScreen);
            }

            contentPanel.Children.Add(scene3dScreen);
            // полосы нет (S118): поле содержания занимает и место полосы, но тянется от верха
            // строки 0 — экран отступает на шапку 0,154 H, подсказка вращения остаётся в левом
            // верхнем углу поля содержания (T110y3b)
            scene3dScreen.Margin = new Thickness(0, 0.154 * LayoutHeight, 0, 0);
            band.SetBand(false);
            scene3dCanvas.SetAxonScene(
                sceneData.Screen, sceneData.Floor, sceneData.PlayerStart, sceneData.FacingDeg, sceneData.Sensors);
            scene3dView.Caption.Visibility = sceneData.Screen == null ? Visibility.Visible : Visibility.Collapsed;
        }

        // --- T111f8pg: члены перенесены сюда из PreGameChrome.cs по основному месту использования, текст без изменений ---
        /// <summary>Экран 3D сцены (S118, T109t2): аксонометрия комнаты на SceneCanvas в строках
        /// 2-4, целей нет, кроме шапки; подпись «Сцена не настроена» без экрана в сцене.</summary>
        private readonly Grid scene3dScreen = new Grid { Visibility = Visibility.Collapsed };
    }
}
