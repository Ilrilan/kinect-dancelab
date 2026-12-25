// DuoLayoutView.cs — перекладка панелей игрового экрана вдвоём: перенос панелей видео,
// сцены и второго вида между сеткой views и центральной колонкой duoViews, видимость
// видов и панелей, позиции делителей зон. Тело UpdateDuoLayout вынесено из
// MainWindow.Duo.cs слово в слово (T111f8du2, specs/player/trial-architecture.md,
// принцип 11): панели остаются полями окна и приходят параметрами конструктора,
// данные и операции окна — делегатами; окно держит переходник UpdateDuoLayout.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using DanceLab.View;

namespace PlayerTrial
{
    /// <summary>
    /// Перекладка панелей игрового экрана вдвоём (trial-duel, S4, T107e), на каждом тике окна: при
    /// DuoAttemptOn в игровой оформлении вместо сетки views показывается duoViews — три
    /// колонки по DuoLayout.Layout по фактическим размерам области, панели видео и сцены
    /// переносятся в центральную колонку (сцена продолжает вести следящий кадр и даёт зонам
    /// масштаб и пол, видео ложится поверх); иначе всё возвращается в views, как в одиночной
    /// игре. Разделители — по LeftDividerX и RightDividerX из DuoLayout. Сущность вынесена из
    /// MainWindow.Duo.cs слово в слово (T111f8du2): панели — поля окна, данные и операции
    /// окна — делегаты.
    /// </summary>
    internal sealed class DuoLayoutView
    {
        private readonly Grid videoPanel;
        private readonly Grid ghostPanel;
        private readonly Grid secondViewPanel;
        private readonly Grid duoCenter;
        private readonly Grid views;
        private readonly Grid duoViews;
        private readonly Border hudPlate;
        private readonly Canvas duoDividerLayer;
        private readonly Rectangle duoLeftDivider;
        private readonly Rectangle duoRightDivider;
        private readonly Func<bool> duoAttemptOn;
        private readonly Func<UiMode> uiMode;
        private readonly Func<bool> videoOk;
        private readonly Action<bool> setDuoScreen;
        private readonly Action applyVideoLayout;
        private readonly Action<int, string, bool, double> setZoneScore;
        private readonly Action clearZoneGhostLeft;
        private readonly Action clearZoneGhostRight;

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2).</summary>
        public DuoLayoutView(Grid videoPanel, Grid ghostPanel, Grid secondViewPanel, Grid duoCenter,
            Grid views, Grid duoViews, Border hudPlate, Canvas duoDividerLayer, Rectangle duoLeftDivider,
            Rectangle duoRightDivider, Func<bool> duoAttemptOn, Func<UiMode> uiMode, Func<bool> videoOk,
            Action<bool> setDuoScreen, Action applyVideoLayout,
            Action<int, string, bool, double> setZoneScore, Action clearZoneGhostLeft,
            Action clearZoneGhostRight)
        {
            this.videoPanel = videoPanel;
            this.ghostPanel = ghostPanel;
            this.secondViewPanel = secondViewPanel;
            this.duoCenter = duoCenter;
            this.views = views;
            this.duoViews = duoViews;
            this.hudPlate = hudPlate;
            this.duoDividerLayer = duoDividerLayer;
            this.duoLeftDivider = duoLeftDivider;
            this.duoRightDivider = duoRightDivider;
            this.duoAttemptOn = duoAttemptOn;
            this.uiMode = uiMode;
            this.videoOk = videoOk;
            this.setDuoScreen = setDuoScreen;
            this.applyVideoLayout = applyVideoLayout;
            this.setZoneScore = setZoneScore;
            this.clearZoneGhostLeft = clearZoneGhostLeft;
            this.clearZoneGhostRight = clearZoneGhostRight;
        }

        /// <summary>Тик раскладки (тело UpdateDuoLayout, T111f8du2): см. сводку типа.</summary>
        public void Update()
        {
            var on = duoAttemptOn() && uiMode() == UiMode.Game;
            setDuoScreen(on); // плашка «Совпадение» шапки: вдвоём скрыта, проценты над зонами (S6, T107f)
            if (on)
            {
                if (videoPanel.Parent != duoCenter)
                {
                    views.Children.Remove(videoPanel);
                    views.Children.Remove(ghostPanel);
                    duoCenter.Children.Add(ghostPanel);  // сцена с призраком эталона (низ)
                    duoCenter.Children.Add(videoPanel);  // видео поверх, когда запись с видео
                }

                if (secondViewPanel.Parent != duoCenter)
                {
                    // второй вид в парной игре (S131, S132, T109zg): отдельным ребёнком средней
                    // колонки поверх панели видео — внутри ghostPanel его закрывает непрозрачное
                    // видео; отсюда второй вид виден и у записей с видео, и без
                    ghostPanel.Children.Remove(secondViewPanel);
                    duoCenter.Children.Add(secondViewPanel);
                }

                views.Visibility = Visibility.Collapsed;
                duoViews.Visibility = Visibility.Visible;
                videoPanel.Margin = new Thickness(0); // колонки вплотную, разделитель рисуется поверх
                ghostPanel.Margin = new Thickness(0);
                videoPanel.Visibility = videoOk() ? Visibility.Visible : Visibility.Collapsed;
                ghostPanel.Visibility = Visibility.Visible;
            }
            else
            {
                if (videoPanel.Parent == duoCenter)
                {
                    duoCenter.Children.Remove(videoPanel);
                    duoCenter.Children.Remove(ghostPanel);
                    if (secondViewPanel.Parent == duoCenter)
                    {
                        duoCenter.Children.Remove(secondViewPanel);
                    }

                    views.Children.Add(videoPanel);
                    views.Children.Add(ghostPanel);
                }

                if (secondViewPanel.Parent != ghostPanel)
                {
                    // возврат в панель сцены на прежнее место — перед подложкой HUD и оверлеями
                    // отсчёта и итога, чтобы они остались поверх второго вида (T109zb, T109zg)
                    duoCenter.Children.Remove(secondViewPanel); // без ребенка Remove безвреден
                    ghostPanel.Children.Insert(Math.Max(0, ghostPanel.Children.IndexOf(hudPlate)), secondViewPanel);
                }

                duoViews.Visibility = Visibility.Collapsed;
                views.Visibility = Visibility.Visible;
                // поля панелей — как у игрового экрана одиночной игры (SetUiMode)
                var isGame = uiMode() == UiMode.Game;
                videoPanel.Margin = new Thickness(isGame ? 0 : 10, 0, isGame ? 6 : 5, isGame ? 0 : 10);
                ghostPanel.Margin = new Thickness(isGame ? 6 : 5, 0, isGame ? 0 : 10, isGame ? 0 : 10);
                applyVideoLayout(); // колонки и видимость панелей по наличию видео
                setZoneScore(0, string.Empty, false, 0);
                setZoneScore(1, string.Empty, false, 0);
                clearZoneGhostLeft();
                clearZoneGhostRight();
            }

            if (duoViews.Visibility == Visibility.Visible && duoDividerLayer.ActualWidth > 0)
            {
                var rects = DuoLayout.Layout(duoViews.ActualWidth, duoViews.ActualHeight);
                Canvas.SetLeft(duoLeftDivider, rects.LeftDividerX);
                Canvas.SetLeft(duoRightDivider, rects.RightDividerX);
                duoLeftDivider.Height = duoDividerLayer.ActualHeight;
                duoRightDivider.Height = duoDividerLayer.ActualHeight;
            }
        }
    }
}
