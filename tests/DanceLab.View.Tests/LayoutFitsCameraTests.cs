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
    /// <summary>Экран «Ракурс» (S146, T109lt3, T109zc2): положения, видео, ряд второго ракурса.</summary>
    public class LayoutFitsCameraTests
    {
        /// <summary>Экран «Ракурс» без видео (S146, T109lc; T109zc2): девять положений — окно
        /// зовёт SetCameraPositions со списком положений без файлов (CardViewCameras даёт 1-9).
        /// Ряд 1 положения 1-5, ряд 2 положения 6-9 и «Ракурсы ›» пятой колонки.</summary>
        [Fact]
        public void CameraScreen_NoVideo_NinePositions_MainFieldFits()
        {
            var layout = BuildScreen(chrome => CameraScreenInto(chrome, AllNinePositions()));

            AssertFieldFits(layout, "Ракурс: девять положений (без видео)");
            Assert.Equal(9, layout.CameraButtonCount);
            Assert.Equal(5, layout.StripCount); // страница 1: положения 1-5 (S146, T110y2)
            Assert.Equal(8, layout.TotalCount); // «Нет» видна: Cancel в строках шагов Camera (T111f4b3)
            Assert.True(layout.FieldNames.Any(n => n.Contains("1 Спереди")), "подпись «1 Спереди» не найдена: "
                + string.Join(", ", layout.FieldNames));
            Assert.True(layout.FieldNames.Any(n => n.Contains("5 Сзади")), "подпись «5 Сзади» не найдена: "
                + string.Join(", ", layout.FieldNames));
            Assert.True(layout.FieldNames.All(n => !n.Contains("7 Слева")),
                "положение 7 стоит на странице 2, а показана страница 1: " + string.Join(", ", layout.FieldNames));
            // направление положения — 0,025 высоты площади («Размеры шрифтов», T109t5)
            Assert.True(Math.Abs(layout.CameraDirectionFontSize - (0.025 * layout.Height)) < 0.1,
                "направление положения не 0,025 H: " + layout.CameraDirectionFontSize.ToString(CultureInfo.InvariantCulture));
            AssertPlates(layout, "Ракурс: девять положений (без видео)");
        }

        /// <summary>Экран «Ракурс» с видео (S146, T109lc): положений столько, сколько файлов
        /// камер — список окно передаёт через SetCameraPositions (MainWindow, CardViewCameras).
        /// Проба: файлы положений 1, 3, 5, 7; «Ракурсы ›» всегда в ряду 2.</summary>
        [Fact]
        public void CameraScreen_WithVideo_AvailablePositions_MainFieldFits()
        {
            var layout = BuildScreen(chrome => CameraScreenInto(chrome, new List<int> { 1, 3, 5, 7 }));

            AssertFieldFits(layout, "Ракурс: положения 1, 3, 5, 7 (с видео)");
            Assert.Equal(4, layout.CameraButtonCount);
            Assert.Equal(5, layout.StripCount); // одна страница: четыре положения и «Ракурсы ›»
            Assert.Equal(8, layout.TotalCount); // «Нет» видна: Cancel в строках шагов Camera (T111f4b3)
            AssertPlates(layout, "Ракурс: положения 1, 3, 5, 7 (с видео)");
        }

        /// <summary>Ряд второго ракурса экрана «Ракурс» (S146, T109zc2; страницы по пять,
        /// T110y2): страница 2 несёт положения 6-9 и «Основной ›»; положение второго вида
        /// «7 Слева» на странице 2 подсвечено.</summary>
        [Fact]
        public void CameraScreen_SecondRow_NinePositions_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                CameraScreenInto(chrome, AllNinePositions());
                chrome.SetViewsState(2, "c03");
                chrome.OpenSecondRow();
                chrome.TurnPage(1); // «Основной ›» и положения 6-9 на странице 2 (S146, T110y2)
            });

            AssertFieldFits(layout, "Ракурс: ряд второго ракурса, страница 2");
            Assert.Equal(9, layout.CameraButtonCount);
            Assert.Equal(5, layout.StripCount); // положения 6-9 и «Основной ›»
            Assert.Equal(8, layout.TotalCount); // «Нет» видна: Cancel в строках шагов Camera (T111f4b3)
            Assert.True(layout.FieldNames.Any(n => n.Contains("Основной ›")), "кнопка «Основной ›» не найдена: "
                + string.Join(", ", layout.FieldNames));
            Assert.True(layout.FieldNames.Any(n => n.Contains("7 Слева")), "положение второго вида «7 Слева» не найдено: "
                + string.Join(", ", layout.FieldNames));
            AssertPlates(layout, "Ракурс: ряд второго ракурса, страница 2");
        }
    }
}
