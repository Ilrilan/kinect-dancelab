// Безоконные проверки поля плашки сцены игрового экрана (ревью T112z-e5-c, Б2): правый
// край ореола «Нет» берётся из HaloLayout.Build, не числом; при скрытой «Нет» (ход
// танца, S155) поле прежнее. Поток STA (StaRunner), окно не создаётся.

using System.Collections.Generic;
using System.Windows;
using DanceLab.Core.Gestures;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Поле плашки сцены за правым краем ореола «Нет» (S96, S155, T112z-e5-c).</summary>
    public class GameChromeNoButtonTests
    {
        /// <summary>Границы «Нет» из раскладки шапки (ревью T112z-e5-c), не со снимка:
        /// размеры — та же фабрика, что в AttachNoButton (GameButtons), место — поле шапки
        /// TopBand (16, 12, 16, 6), кнопка по центру высоты шапки; окно 1265×713, как на снимке.</summary>
        private static (Rect Bounds, double Column, FrameworkElement Element, double HeaderLeft) NoButtonFromLayout()
        {
            var header = new TopBand().Build();
            var noButton = GameButtons.MakeSecondaryButton("Нет", 96);
            var bounds = new Rect(
                header.Margin.Left,
                header.Margin.Top + (header.Height - noButton.Height) / 2.0,
                noButton.Width,
                noButton.Height);
            return (bounds, noButton.Width + noButton.Margin.Right, noButton, header.Margin.Left); // колонка «Нет» перед плашкой
        }

        /// <summary>Зазор между правым краем ореола «Нет» и левым краем плашки — ровно
        /// 8 px при окне 1265×713 (правка T112z-e5-d, одна система координат): край ореола
        /// берётся из раскладки, левый край плашки в окне — поле шапки плюс колонка «Нет»
        /// плюс поле (Б2).</summary>
        [Fact]
        public void ScenePlateMargin_ClearsNoButtonHalo()
        {
            StaRunner.Run(() =>
            {
                var (bounds, column, element, headerLeft) = NoButtonFromLayout();
                var haloRight = HaloLayout.Build(
                    new List<GestureTarget> { new GestureTarget(element, bounds) }, 1265, 713)[0].Right;
                var margin = GameChrome.ScenePlateMargin(
                    1265, 713, bounds, element, column, headerLeft, noButtonVisible: true);
                var plateLeft = headerLeft + column + margin.Left; // левый край плашки в координатах окна
                Assert.Equal(8.0, plateLeft - haloRight, 5);
            });
        }

        /// <summary>«Нет» скрыта (ход танца, S155): поле прежнее — плашка не двигается.</summary>
        [Fact]
        public void ScenePlateMargin_WithoutNoButton_KeepsDefault()
        {
            StaRunner.Run(() =>
            {
                var (bounds, column, element, headerLeft) = NoButtonFromLayout();
                var margin = GameChrome.ScenePlateMargin(
                    1265, 713, bounds, element, column, headerLeft, noButtonVisible: false);
                Assert.Equal(default(Thickness), margin);
            });
        }
    }
}
