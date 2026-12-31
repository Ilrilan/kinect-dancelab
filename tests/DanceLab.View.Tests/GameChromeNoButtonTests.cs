// Безоконные проверки поля плашки сцены игрового экрана (ревью T112z-e5-c, Б2): правый
// край ореола «Нет» берётся из HaloLayout.Build, не числом; при скрытой «Нет» (ход
// танца, S155) поле прежнее. Поток STA (StaRunner), окно не создаётся.

using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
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
        /// TopBand, кнопка по центру высоты шапки; окно 1265×713, как на снимке.</summary>
        private static (Rect Bounds, double Column) NoButtonFromLayout()
        {
            var header = new TopBand().Build();
            var noButton = GameButtons.MakeSecondaryButton("Нет", 96);
            var bounds = new Rect(
                header.Margin.Left,
                header.Margin.Top + (header.Height - noButton.Height) / 2.0,
                noButton.Width,
                noButton.Height);
            return (bounds, noButton.Width + noButton.Margin.Right); // колонка «Нет» перед плашкой
        }

        /// <summary>Отступ плашки: край ореола «Нет» (153,125) плюс зазор 8 px минус
        /// колонка 108 — левый край плашки 161,125 за краем ореола с зазором (Б2).</summary>
        [Fact]
        public void ScenePlateMargin_ClearsNoButtonHalo()
        {
            StaRunner.Run(() =>
            {
                var (bounds, column) = NoButtonFromLayout();
                var haloRight = HaloLayout.Build(
                    new List<GestureTarget> { new GestureTarget(new Button(), bounds) }, 1265, 713)[0].Right;
                var margin = GameChrome.ScenePlateMargin(1265, 713, bounds, column, noButtonVisible: true);
                Assert.Equal(haloRight + 8.0 - column, margin.Left, 5);
                Assert.True(column + margin.Left >= haloRight + 8.0 - 0.5, "плашка сцены накрыта ореолом «Нет»");
            });
        }

        /// <summary>«Нет» скрыта (ход танца, S155): поле прежнее — плашка не двигается.</summary>
        [Fact]
        public void ScenePlateMargin_WithoutNoButton_KeepsDefault()
        {
            StaRunner.Run(() =>
            {
                var (bounds, column) = NoButtonFromLayout();
                var margin = GameChrome.ScenePlateMargin(1265, 713, bounds, column, noButtonVisible: false);
                Assert.Equal(default(Thickness), margin);
            });
        }
    }
}
