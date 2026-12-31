// Визуальное дерево экранов ракурсов паузы (S146, S148, T109le, T111f8j) — сущность,
// вынесенная из PauseCameraScreens задачей T111f8sd6 («Размеры файлов», specs/player/
// architecture.md): затемнения с командой закрытия, подложки PauseBandLayout
// с полосами и индикаторами PageIndicator, присоединение к слою наложений, размеры
// подложек и индикатора. Предметное состояние экранов и листание живут в
// PauseCameraScreens и PauseCameraPager.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>Визуальное дерево экранов ракурсов паузы (S146, S148, T109le; T111f8j,
    /// T111f8sd6): экран положений «Ракурс» и экран «Ракурсы эталона» — затемнение на всю
    /// площадь (клик закрывает в меню паузы), поверх тёмная подложка с заголовком, полосой
    /// и индикатором листания (PauseBandLayout.BuildPauseScreenHost, PageIndicator).
    /// Кнопки полос строит CameraRowsBuilder у подвида PauseCameraScreens; размеры
    /// подложек и индикатора применяют SizeHosts и LayoutIndicator.</summary>
    internal sealed class PauseScreensView
    {
        /// <summary>Цвет затемнения экранов паузы.</summary>
        internal const string MenuDimColor = "#990B0C10";

        /// <summary>Корень экрана положений на паузе (затемнение и планшет с рядами).</summary>
        internal readonly Grid CameraMenu;

        /// <summary>Корень экрана «Ракурсы эталона» на паузе.</summary>
        internal readonly Grid ViewsMenu;

        /// <summary>Подложка экрана положений паузы (T110y2): заголовок, полоса, индикатор.</summary>
        internal readonly Grid CameraHost;

        /// <summary>Подложка экрана «Ракурсы эталона» паузы (T110y2).</summary>
        internal readonly Grid ViewsHost;

        /// <summary>Полосы кнопок экранов паузы (T110y2): слоты StripMath.Slots, размеры
        /// ведёт UpdatePauseCameraLayout подвида.</summary>
        internal readonly Grid CameraBand;
        internal readonly Grid ViewsBand;

        /// <summary>Затемнения экранов: клик закрывает (команда через окно, T111f3b3) —
        /// для проверок регрессии.</summary>
        internal readonly Border CameraDim;
        internal readonly Border ViewsDim;

        /// <summary>Кнопки полос экранов паузы в порядке слотов (T110y2).</summary>
        internal readonly List<Button> CameraBandButtons = new List<Button>();
        internal readonly List<Button> ViewsBandButtons = new List<Button>();

        /// <summary>Индикаторы листания экранов паузы (S149, T110y2): тот же класс
        /// PageIndicator, что у экранов до трека (правка первого контура T110y2f);
        /// у «Ракурсов эталона» листания нет.</summary>
        internal readonly PageIndicator PageIndicatorCamera = new PageIndicator();
        internal readonly PageIndicator PageIndicatorViews = new PageIndicator();

        /// <summary>Последние размеры и боковое поле полосы положений для индикатора
        /// (правка T110y2f): SetIndicator перекладывает индикатор без полной раскладки
        /// полосы.</summary>
        private double indicatorLayoutWidth;
        private double indicatorLayoutHeight;
        private double indicatorMargin;

        /// <summary>Построить дерево экранов (S146, S148, T109le; рамка редакции 3, T110y2):
        /// полоса кнопок снизу по StripMath.Slots, кнопки положений и числа ракурсов строит
        /// общий построитель CameraRowsBuilder у подвида. Затемнение на всю площадь (клик
        /// зовёт переданное действие закрытия), поверх — тёмная подложка с заголовком,
        /// полосой и индикатором листания. Добавлены последними: поверх меню паузы
        /// (AttachTo зовут на прежнем месте построения).</summary>
        public PauseScreensView(Action cameraDimClick, Action viewsDimClick)
        {
            CameraDim = new Border
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(MenuDimColor)),
            };
            CameraDim.MouseLeftButtonDown += (sender, e) => cameraDimClick(); // команда через окно (T111f3b3)

            CameraHost = PauseBandLayout.BuildPauseScreenHost("Ракурс", out var cameraBand);
            CameraBand = cameraBand;
            Grid.SetRowSpan(PageIndicatorCamera.Canvas, 4);
            CameraHost.Children.Add(PageIndicatorCamera.Canvas);
            CameraMenu = new Grid { Tag = "pause-camera" };
            CameraMenu.Children.Add(CameraDim);
            CameraMenu.Children.Add(CameraHost);
            CameraMenu.Visibility = Visibility.Collapsed;

            ViewsDim = new Border
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(MenuDimColor)),
            };
            ViewsDim.MouseLeftButtonDown += (sender, e) => viewsDimClick(); // команда через окно (T111f3b3)

            ViewsHost = PauseBandLayout.BuildPauseScreenHost("Ракурсы эталона", out var viewsBand);
            ViewsBand = viewsBand;
            Grid.SetRowSpan(PageIndicatorViews.Canvas, 4);
            ViewsHost.Children.Add(PageIndicatorViews.Canvas);
            ViewsMenu = new Grid { Tag = "pause-views" };
            ViewsMenu.Children.Add(ViewsDim);
            ViewsMenu.Children.Add(ViewsHost);
            ViewsMenu.Visibility = Visibility.Collapsed;
        }

        /// <summary>Добавить два экрана в слой наложений (T111f8j): экраны добавлены
        /// последними, поверх меню паузы.</summary>
        public void AttachTo(Panel overlay)
        {
            overlay.Children.Add(CameraMenu);
            overlay.Children.Add(ViewsMenu);
        }

        /// <summary>Размеры подложек экранов в рамке снизу (S148, T110y2): заголовок
        /// 0,05 H, зазор из одного места StripMath.BandGapFrac (S148, ревью T112z-e5-c —
        /// заголовок целиком выше ореолов полосы), полоса 0,164 H (StripMath), нижнее
        /// поле 0,062 H.</summary>
        public void SizeHosts(double height)
        {
            var rows = new[] { 0.05, StripMath.BandGapFrac, StripMath.BandHeightFrac, 0.062 };
            var hostHeight = rows[0] + rows[1] + rows[2] + rows[3];
            foreach (var host in new[] { CameraHost, ViewsHost })
            {
                host.Height = hostHeight * height;
                for (var i = 0; i < rows.Length && i < host.RowDefinitions.Count; i++)
                {
                    host.RowDefinitions[i].Height = new GridLength(rows[i] * height);
                }
            }
        }

        /// <summary>Индикатор листания в боковых полях полосы (S149; правило T110y1b —
        /// кольцо min(0,113 H; поле − 12)): запомнить размеры и поле, переложить индикатор
        /// экрана положений; «Ракурсы эталона» не листаются (Set(false, false)).</summary>
        public void LayoutIndicator(double width, double height, double sideMargin)
        {
            indicatorLayoutWidth = width;
            indicatorLayoutHeight = height;
            indicatorMargin = sideMargin;
            PageIndicatorCamera.Layout(width, height, indicatorMargin, PauseBandLayout.PauseIndicatorCenterY(height));
            PageIndicatorViews.Set(false, false, 0.0, 0.0); // «Ракурсы эталона» не листаются
        }

        /// <summary>Размеры экранов при смене размера площади (S148, T110y2): направление
        /// положения 0,025 H («Размеры шрифтов», 19.12.2026, T109t5), подложки в рамке
        /// снизу, полосы кнопок по слотам StripMath, индикатор листания в боковых полях
        /// полосы (S149, правило T110y1b).</summary>
        public void ApplySizes(double width, double height, bool cameraPaged)
        {
            CameraRowsBuilder.ApplyDirectionFonts(CameraBand, CameraBand, 0.025 * height);
            SizeHosts(height);
            PauseBandLayout.SizePauseBand(CameraBand, CameraBandButtons, cameraPaged, width, height);
            PauseBandLayout.SizePauseBand(ViewsBand, ViewsBandButtons, false, width, height);
            LayoutIndicator(width, height,
                PauseBandLayout.PauseBandSideMargin(CameraBandButtons.Count, cameraPaged, width, height));
        }

        /// <summary>Показ индикатора положений без руки (S149, правка T110y2f): при открытом
        /// экране положений стрелка с кольцом видна, пока есть страница в ту сторону; при
        /// закрытом экране индикатор скрыт. Прогресс колец ведёт окно каждый тик листания.</summary>
        public void UpdateIndicatorPresence(bool cameraVisible, int page, int pagesCount)
        {
            if (cameraVisible)
            {
                SetIndicator(page < pagesCount - 1, page > 0, 0.0, 0.0);
            }
            else
            {
                SetIndicator(false, false, 0.0, 0.0);
            }
        }

        /// <summary>Показ индикатора положений (S149, T110y2): «›» есть следующая страница,
        /// «‹» — предыдущая; полной раскладки полосы не делает (правка T110y2f: тик жестов
        /// идёт 30 раз в секунду).</summary>
        public void SetIndicator(bool showForward, bool showBackward, double forwardProgress, double backwardProgress)
        {
            PageIndicatorCamera.Set(showForward, showBackward, forwardProgress, backwardProgress);
            PageIndicatorCamera.Layout(indicatorLayoutWidth, indicatorLayoutHeight,
                indicatorMargin, PauseBandLayout.PauseIndicatorCenterY(indicatorLayoutHeight));
        }
    }
}
