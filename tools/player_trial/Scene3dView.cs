// T111f8pg3: экран 3D сцены — подвид PreGameChrome: построение подписи перенесено из
// конструктора класса слово в слово; экран и холст остаются полями класса и приходят
// параметрами. Подписок на события в куске нет. Спека: specs/player/trial-scene.md
// (S118, T109t2).

using System.Windows;
using System.Windows.Controls;

namespace PlayerTrial
{
    /// <summary>
    /// Экран 3D сцены (S118, T109t2) — подвид PreGameChrome (T111f8pg3): холст аксонометрии
    /// и подпись «Сцена не настроена» поверх него; сцену ставит RebuildScene3d окна.
    /// </summary>
    internal sealed class Scene3dView
    {
        /// <summary>Подпись «Сцена не настроена» поверх аксонометрии (S118, T109t2).</summary>
        private readonly TextBlock _caption = GameStyle.MakeText("Сцена не настроена", 20, GameStyle.Solid(GameStyle.DimColor));

        /// <summary>Построение подписи поверх холста: scene3dScreen — экран и scene3dCanvas —
        /// холст из других частей класса; код перенесён слово в слово, порядок тот же.</summary>
        public Scene3dView(Grid scene3dScreen, SceneCanvas scene3dCanvas)
        {
            // 3D сцена (S118, T109t2): аксонометрия комнаты, целей нет, кроме шапки; подпись
            // «Сцена не настроена» поверх холста, сцену ставит RebuildScene3d. В рамке с полосой
            // экран стоит в поле содержания — туда его пересаживает RebuildScene3d (T110y3b)
            _caption.HorizontalAlignment = HorizontalAlignment.Center;
            _caption.VerticalAlignment = VerticalAlignment.Center;
            scene3dScreen.Children.Add(scene3dCanvas);
            scene3dScreen.Children.Add(_caption);
        }

        /// <summary>Подпись «Сцена не настроена».</summary>
        public TextBlock Caption => _caption;
    }
}
