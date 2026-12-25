using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;
using static DanceLab.View.Tests.LayoutFitsScreen;
using static DanceLab.View.Tests.LayoutFitsTargets;
using static DanceLab.View.Tests.LayoutFitsAsserts;
using static DanceLab.View.Tests.LayoutFitsProfilesData;
using static DanceLab.View.Tests.LayoutFitsCatalogData;
using static DanceLab.View.Tests.LayoutFitsPages;

namespace DanceLab.View.Tests
{
    /// <summary>3D сцена (S118, T109t4): цели, масштаб, подписи.</summary>
    public class LayoutFitsSceneTests
    {
        /// <summary>3D сцена (S118; рамка T110y3b): рисунок в поле содержания, полосы нет,
        /// целей нет, кроме шапки.</summary>
        [Fact]
        public void Scene3dScreen_MainField_Fits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Scene3d);
            });

            AssertFieldFits(layout, "3D сцена");
            Assert.Equal(0, layout.FieldCount);
            Assert.Equal(0, layout.StripCount); // полосы нет (S118, T110y3b)
            Assert.Equal(3, layout.TotalCount); // только «‹ Главное» и плашка профиля
            AssertPlates(layout, "3D сцена");
        }

        /// <summary>«3D сцена», открытая кнопкой главного меню (S118; дефект критика T109t5d,
        /// тот же класс, что «Мерки» T109ld2): живой путь «Главное меню» — «3D сцена» чистит
        /// ряды целей меню, остаются две шапки, правило сетки проходит; прямой вход без меню
        /// покрывает предыдущий факт.</summary>
        [Fact]
        public void Scene3dScreen_AfterMenu_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Menu);
                chrome.Show(PreGameScreen.Scene3d);
            });

            AssertFieldFits(layout, "3D сцена после главного меню");
            Assert.Equal(0, layout.FieldCount);
            Assert.Equal(3, layout.TotalCount); // только «‹ Главное» и плашка профиля
            AssertPlates(layout, "3D сцена после главного меню");
        }

        /// <summary>Масштаб 3D сцены (S118, T109t4): рисунок занимает не меньше 0,7 меньшей
        /// стороны холста по наибольшему измерению — при старте и после поворота вида;
        /// подсказка вращения и подписи рисунка 0,02 H (T109t5c).</summary>
        [Fact]
        public void Scene3dScreen_ScalesToCanvas()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.SetScene(DemoScene());
                chrome.Show(PreGameScreen.Scene3d);
            });

            AssertFieldFits(layout, "3D сцена");
            AssertScaleRule(layout, "3D сцена на старте");

            var rotated = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.SetScene(DemoScene());
                chrome.Show(PreGameScreen.Scene3d);
            }, (chrome, root) => chrome.Scene3dCanvas.RotateAxon(40.0, -20.0));

            AssertScaleRule(rotated, "3D сцена после поворота");
            Assert.True(Math.Abs(layout.Scene3dHintFontSize - (0.02 * layout.Height)) < 0.1,
                "подсказка вращения не 0,02 H: " + layout.Scene3dHintFontSize.ToString(CultureInfo.InvariantCulture));
            Assert.True(Math.Abs(layout.Scene3dLabelFontSize - (0.02 * layout.Height)) < 0.1,
                "шрифт подписей рисунка не 0,02 H: " + layout.Scene3dLabelFontSize.ToString(CultureInfo.InvariantCulture));
            Assert.True(Math.Abs(rotated.Scene3dLabelFontSize - (0.02 * rotated.Height)) < 0.1,
                "шрифт подписей рисунка после поворота не 0,02 H: "
                + rotated.Scene3dLabelFontSize.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>Подписи 3D сцены вне линий рисунка и не наезжают друг на друга (S118,
        /// T109t5b; T109t5c): на виде по умолчанию с демо-сценой ни одна подпись
        /// («Телевизор 65″», «Сенсор») не пересекает отрезки рисунка: прямоугольник
        /// телевизора, пирамиду сенсора, игрока, и никакие две подписи не пересекаются.</summary>
        [Fact]
        public void Scene3dScreen_LabelsClearOfDrawing()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.SetScene(DemoScene());
                chrome.Show(PreGameScreen.Scene3d);
            });

            Assert.True(layout.Scene3dLabelsClear,
                "подписи 3D сцены пересекают линии рисунка или другие подписи на виде по умолчанию");
        }
    }
}
