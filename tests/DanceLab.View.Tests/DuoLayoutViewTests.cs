// Тесты сущности DuoLayoutView (T111f8du2): перекладка панелей игрового экрана вдвоём —
// перенос панелей видео, сцены и второго вида между views и центральной колонкой,
// видимость видов и панелей, сброс зон и счёта через переданные делегаты.
// Поток STA (StaRunner), окно не создаётся — как в DuoScreenViewTests.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Перекладка панелей игрового экрана вдвоём (T111f8du2): раскладка соло и
    /// вдвоём, вид без видео, возврат из вдвоём в соло.</summary>
    public class DuoLayoutViewTests
    {
        /// <summary>Панели окна и записывающие делегаты: ровно то, что передаёт окно.</summary>
        private sealed class Harness
        {
            public readonly Grid Views = new Grid();
            public readonly Grid DuoCenter = new Grid();
            public readonly Grid DuoViews = new Grid();
            public readonly Grid VideoPanel = new Grid();
            public readonly Grid GhostPanel = new Grid();
            public readonly Grid SecondViewPanel = new Grid();
            public readonly Border HudPlate = new Border();
            public readonly Canvas DividerLayer = new Canvas();
            public readonly Rectangle LeftDivider = new Rectangle();
            public readonly Rectangle RightDivider = new Rectangle();
            public readonly List<string> Calls = new List<string>();
            public readonly List<(int Index, string Name, bool HasScore, double Running01)> Scores =
                new List<(int, string, bool, double)>();
            public int ClearLeft, ClearRight;
            public bool DuoOn;
            public bool VideoOk = true;
            public bool GameMode = true;

            public DuoLayoutView Create() => new DuoLayoutView(
                VideoPanel, GhostPanel, SecondViewPanel, DuoCenter, Views, DuoViews, HudPlate,
                DividerLayer, LeftDivider, RightDivider,
                duoAttemptOn: () => DuoOn, uiMode: () => GameMode ? UiMode.Game : UiMode.Debug,
                videoOk: () => VideoOk,
                setDuoScreen: on => Calls.Add("SetDuoScreen " + on),
                applyVideoLayout: () => Calls.Add("ApplyVideoLayout"),
                setZoneScore: (index, name, hasScore, running01) => Scores.Add((index, name, hasScore, running01)),
                clearZoneGhostLeft: () => ClearLeft++,
                clearZoneGhostRight: () => ClearRight++);

            /// <summary>Стартовое размещение панелей окна: видео и сцена в views,
            /// второй вид и подложка HUD в панели сцены.</summary>
            public void PlacePanels()
            {
                Views.Children.Add(VideoPanel);
                Views.Children.Add(GhostPanel);
                GhostPanel.Children.Add(HudPlate);
                GhostPanel.Children.Add(SecondViewPanel);
            }
        }

        private static void Run(Action<Harness> body)
        {
            StaRunner.Run(() =>
            {
                var h = new Harness();
                h.PlacePanels();
                body(h);
            });
        }

        /// <summary>Соло-игра (T107e): сетка duoViews скрыта, views видим, панели стоят
        /// как у игрового экрана одиночной игры, плашке «Совпадение» сказано «выключено»,
        /// зоны сброшены и счёт зон пуст, раскладка видео применена.</summary>
        [Fact]
        public void Solo_KeepsPanelsInViews_AndClearsZones()
        {
            Run(h =>
            {
                h.Create().Update();

                Assert.Equal(Visibility.Visible, h.Views.Visibility);
                Assert.Equal(Visibility.Collapsed, h.DuoViews.Visibility);
                Assert.Same(h.Views, h.VideoPanel.Parent);
                Assert.Same(h.Views, h.GhostPanel.Parent);
                Assert.Equal(new Thickness(0, 0, 6, 0), h.VideoPanel.Margin); // поля игрового экрана (isGame)
                Assert.Equal(new Thickness(6, 0, 0, 0), h.GhostPanel.Margin);
                Assert.Contains("SetDuoScreen False", h.Calls);
                Assert.Contains("ApplyVideoLayout", h.Calls);
                Assert.Equal(1, h.ClearLeft);
                Assert.Equal(1, h.ClearRight);
                Assert.Equal(2, h.Scores.Count);
                Assert.Equal((0, string.Empty, false, 0.0), h.Scores[0]);
                Assert.Equal((1, string.Empty, false, 0.0), h.Scores[1]);
            });
        }

        /// <summary>Игра вдвоём (T107e): панели видео, сцены и второй вид переезжают в
        /// центральную колонку, views скрыт, duoViews видим, плашке «Совпадение» сказано
        /// «вдвоём»; раскладка видео в этой ветке не применяется.</summary>
        [Fact]
        public void DuoGame_MovesPanelsIntoCenterColumn()
        {
            Run(h =>
            {
                h.DuoOn = true;
                h.Create().Update();

                Assert.Equal(Visibility.Collapsed, h.Views.Visibility);
                Assert.Equal(Visibility.Visible, h.DuoViews.Visibility);
                Assert.Same(h.DuoCenter, h.VideoPanel.Parent);
                Assert.Same(h.DuoCenter, h.GhostPanel.Parent);
                Assert.Same(h.DuoCenter, h.SecondViewPanel.Parent);
                Assert.Equal(Visibility.Visible, h.VideoPanel.Visibility);
                Assert.Equal(Visibility.Visible, h.GhostPanel.Visibility);
                Assert.Equal(new Thickness(0), h.VideoPanel.Margin); // колонки вплотную
                Assert.Contains("SetDuoScreen True", h.Calls);
                Assert.DoesNotContain("ApplyVideoLayout", h.Calls);
                Assert.Equal(0, h.ClearLeft);
                Assert.Empty(h.Scores);
            });
        }

        /// <summary>Игра вдвоём без видео (T107e): панель видео скрыта, панель сцены видна,
        /// панели остаются в центральной колонке (второй вид виден без непрозрачного видео).</summary>
        [Fact]
        public void DuoGame_WithoutVideo_VideoPanelHidden()
        {
            Run(h =>
            {
                h.DuoOn = true;
                h.VideoOk = false;
                h.Create().Update();

                Assert.Equal(Visibility.Collapsed, h.VideoPanel.Visibility);
                Assert.Equal(Visibility.Visible, h.GhostPanel.Visibility);
                Assert.Same(h.DuoCenter, h.VideoPanel.Parent);
                Assert.Same(h.DuoCenter, h.SecondViewPanel.Parent);
            });
        }

        /// <summary>Возврат из вдвоём в соло (T109zb, T109zg): панели вернулись в views,
        /// второй вид встал в панель сцены перед подложкой HUD, зоны и счёт снова сброшены.</summary>
        [Fact]
        public void DuoThenSolo_RestoresPanels_AndSecondViewBeforeHud()
        {
            Run(h =>
            {
                var view = h.Create();
                h.DuoOn = true;
                view.Update();
                h.DuoOn = false;
                view.Update();

                Assert.Same(h.Views, h.VideoPanel.Parent);
                Assert.Same(h.Views, h.GhostPanel.Parent);
                Assert.Same(h.GhostPanel, h.SecondViewPanel.Parent);
                Assert.True(h.GhostPanel.Children.IndexOf(h.SecondViewPanel)
                    < h.GhostPanel.Children.IndexOf(h.HudPlate));
                Assert.Equal(Visibility.Visible, h.Views.Visibility);
                Assert.Equal(Visibility.Collapsed, h.DuoViews.Visibility);
                Assert.Equal(1, h.ClearLeft);  // зоны сбрасывает только соло-ветка
                Assert.Equal(1, h.ClearRight);
                Assert.Equal(2, h.Scores.Count);
            });
        }
    }
}
