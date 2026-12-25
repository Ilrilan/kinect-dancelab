// T111f5d2ze: безоконная проверка полосы высоты «Параметров сцены»: четыре кнопки
// режима высоты («− 1 см», «+ 1 см», «по сенсору», «‹ Диагональ») объявляют команды
// таблицы со своими целями (SceneParams.HeightDown, HeightUp, HeightBySensor,
// DiagonalMode); действия жеста у них нет — мышь и жест ведёт таблица. Состояние
// строится, как в GestureTargetsTree («Параметры сцены со сценой»): профили, сцена,
// экран, затем полоса высоты; поток STA (StaRunner), окно не создаётся.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;
using static DanceLab.View.Tests.LayoutFitsCatalogData;
using static DanceLab.View.Tests.LayoutFitsProfilesData;
using static DanceLab.View.Tests.LayoutFitsScreen;

namespace DanceLab.View.Tests
{
    /// <summary>Кнопки полосы высоты с командами (T111f5d2ze).</summary>
    public class FlowSceneParamsHeightButtonsTests
    {
        /// <summary>Строит полосу высоты на «Параметрах сцены» и проверяет команду одной
        /// кнопки по подписи: Press с этой целью, действия жеста нет.</summary>
        private static void AssertBandButtonDeclares(string title, string target)
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var window = new Grid { Width = RootWidth, Height = RootHeight };
                window.Children.Add(chrome.Root);
                DemoProfilesInto(chrome);
                chrome.SetScene(DemoScene());
                chrome.Show(PreGameScreen.SceneParams);
                chrome.OpenHeightBand();
                Arrange(window);
                var button = FindBandButton(chrome.Root, title);
                Assert.True(button != null, "кнопки «" + title + "» нет в полосе высоты");
                Assert.Equal((CommandKind.Press, (string?)target),
                    (FlowDecl.GetKind(button), FlowDecl.GetTarget(button)));
                Assert.Null(Gesture.GetAction(button)); // действие жеста не объявлено
            });
        }

        /// <summary>(1) «− 1 см» объявляет Press и SceneParams.HeightDown.</summary>
        [Fact]
        public void HeightDownButton_DeclaresPress()
        {
            AssertBandButtonDeclares("− 1 см", Targets.SceneParamsHeightDown);
        }

        /// <summary>(2) «+ 1 см» объявляет Press и SceneParams.HeightUp.</summary>
        [Fact]
        public void HeightUpButton_DeclaresPress()
        {
            AssertBandButtonDeclares("+ 1 см", Targets.SceneParamsHeightUp);
        }

        /// <summary>(3) «по сенсору» объявляет Press и SceneParams.HeightBySensor.</summary>
        [Fact]
        public void HeightBySensorButton_DeclaresPress()
        {
            AssertBandButtonDeclares("по сенсору", Targets.SceneParamsHeightBySensor);
        }

        /// <summary>(4) «‹ Диагональ» объявляет Press и SceneParams.DiagonalMode.</summary>
        [Fact]
        public void DiagonalModeButton_DeclaresPress()
        {
            AssertBandButtonDeclares("‹ Диагональ", Targets.SceneParamsDiagonalMode);
        }

        /// <summary>Кнопка полосы по подписи: содержимое кнопки — TextBlock с текстом
        /// подписи, как в FindBandButton вида и SceneParamsHeightScreenTests.</summary>
        private static Button? FindBandButton(DependencyObject root, string title)
        {
            for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is Button button && button.Content is TextBlock label && label.Text == title)
                {
                    return button;
                }

                var nested = FindBandButton(child, title);
                if (nested != null)
                {
                    return nested;
                }
            }

            return null;
        }

        private static void Arrange(Grid window)
        {
            window.Measure(new Size(RootWidth, RootHeight));
            window.Arrange(new Rect(0, 0, RootWidth, RootHeight));
            window.UpdateLayout();
        }
    }
}
