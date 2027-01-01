// Индикатор листания у края (S149): стрелки «›»/«‹» с кольцами заполнения в боковых
// полях листаемой полосы или ряда. Один класс для экранов до трека (PreGameChrome)
// и экранов паузы (GameChrome) — правка первого контура T110y2f: у паузы была копия
// со старой геометрией T110y1 (кольцо 0,113 H без ограничения полем, центр в радиусе
// от края, стрелка 0,072 H); правило проекта — каждое знание живёт в одном месте.
// Спека: specs/player/layout-gesture.md, S149 и контракт «Индикатор листания».

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace DanceLab.Player
{
    /// <summary>Индикатор листания у края (S149, правка первого контура T110y1b): стрелка
    /// «›» есть, когда есть следующая страница, «‹» — когда есть предыдущая; кольца
    /// заполняются по прогрессу 0..1. Целью жеста не является.</summary>
    internal sealed class PageIndicator
    {
        /// <summary>Наружный диаметр кольца в долях высоты площади (S149).</summary>
        private const double RingFrac = 0.113;

        /// <summary>На столько пикселей кольцо меньше бокового поля (T110y1b: кольцо целиком
        /// внутри окна — от края не меньше 6 пикселей).</summary>
        private const double InsetPx = 12.0;

        /// <summary>Шрифт стрелки в долях высоты площади (T110y1b: масштабируется под кольцо).</summary>
        private const double ArrowFrac = 0.06;

        /// <summary>Холст индикатора: хозяин кладёт его в своё дерево и задаёт строку или
        /// диапазон строк; целей жеста не даёт.</summary>
        public Canvas Canvas { get; } = new Canvas
        {
            IsHitTestVisible = false,
            Tag = BandItem.NoGestureTag,
            Visibility = Visibility.Collapsed,
        };

        /// <summary>Индикатор показан (S149): есть стрелка вперёд или назад.</summary>
        public bool IsVisible => Canvas.Visibility == Visibility.Visible;

        /// <summary>Контур кольца «›» — для безоконных проверок раскладки (T110y1b).</summary>
        public FrameworkElement RingForwardElement => ringForwardTrack;

        /// <summary>Контур кольца «‹» — для безоконных проверок раскладки (T110y1b).</summary>
        internal FrameworkElement RingBackwardElement => ringBackwardTrack;

        /// <summary>Стрелка «›» — для безоконных проверок раскладки (T110y2f).</summary>
        internal FrameworkElement ArrowForwardElement => arrowForward;

        private readonly TextBlock arrowForward = GameStyle.MakeText("›", 47, GameStyle.Solid(GameStyle.TextColor));

        private readonly TextBlock arrowBackward = GameStyle.MakeText("‹", 47, GameStyle.Solid(GameStyle.TextColor));

        /// <summary>Контур кольца «›» (S149): цвет рамки панели; наружный диаметр — меньшее из
        /// 0,113 H и (боковое поле − 12 пикселей), кольцо целиком внутри окна (T110y1b).</summary>
        private readonly Ellipse ringForwardTrack = new Ellipse
        {
            Stroke = GameStyle.Solid(GameStyle.PanelBorder),
            Visibility = Visibility.Hidden,
        };

        /// <summary>Контур кольца «‹» (S149).</summary>
        private readonly Ellipse ringBackwardTrack = new Ellipse
        {
            Stroke = GameStyle.Solid(GameStyle.PanelBorder),
            Visibility = Visibility.Hidden,
        };

        /// <summary>Дуга заполнения кольца «›» (S149): акцент, от верха по часовой; геометрию
        /// строит Layout.</summary>
        private readonly Path arcForward = new Path
        {
            Stroke = GameStyle.Solid(GameStyle.AccentColor),
            Visibility = Visibility.Hidden,
        };

        /// <summary>Дуга заполнения кольца «‹» (S149).</summary>
        private readonly Path arcBackward = new Path
        {
            Stroke = GameStyle.Solid(GameStyle.AccentColor),
            Visibility = Visibility.Hidden,
        };

        /// <summary>Прогресс колец из последнего Set (S149).</summary>
        private double forwardProgress;

        private double backwardProgress;

        /// <summary>Показывать ли стрелки: «›» — есть следующая страница, «‹» — предыдущая.</summary>
        private bool showForward;

        private bool showBackward;

        /// <summary>Последние аргументы Layout: Set перекладывает геометрию с ними, чтобы
        /// показ и прогресс не теряли размеры и позицию (T110y2f).</summary>
        private double layoutWidth;

        private double layoutHeight;

        private double layoutSideMargin;

        private double layoutCenterY;

        private bool layoutCalled;

        public PageIndicator()
        {
            Canvas.Children.Add(ringForwardTrack);
            Canvas.Children.Add(ringBackwardTrack);
            Canvas.Children.Add(arcForward);
            Canvas.Children.Add(arcBackward);
            Canvas.Children.Add(arrowForward);
            Canvas.Children.Add(arrowBackward);
        }

        /// <summary>Показ и прогресс (S149): холст виден, когда есть хотя бы одна сторона;
        /// геометрию пересчитывает Layout с последними размерами и полем.</summary>
        public void Set(bool showForward, bool showBackward, double forwardProgress, double backwardProgress)
        {
            this.showForward = showForward;
            this.showBackward = showBackward;
            this.forwardProgress = Math.Max(0.0, Math.Min(1.0, forwardProgress));
            this.backwardProgress = Math.Max(0.0, Math.Min(1.0, backwardProgress));
            Canvas.Visibility = showForward || showBackward ? Visibility.Visible : Visibility.Collapsed;
            arrowForward.Visibility = showForward ? Visibility.Visible : Visibility.Collapsed;
            arrowBackward.Visibility = showBackward ? Visibility.Visible : Visibility.Collapsed;
            ringForwardTrack.Visibility = showForward ? Visibility.Visible : Visibility.Hidden;
            ringBackwardTrack.Visibility = showBackward ? Visibility.Visible : Visibility.Hidden;
            if (layoutCalled)
            {
                Layout(layoutWidth, layoutHeight, layoutSideMargin, layoutCenterY);
            }
        }

        /// <summary>Геометрия индикатора (S149; правка первого контура T110y1b): наружный
        /// диаметр кольца — меньшее из 0,113 H и (боковое поле листаемой полосы − 12 пикселей),
        /// центр — в середине бокового поля по горизонтали и в центре полосы по вертикали;
        /// кольцо целиком внутри окна с отступом не меньше 6 пикселей от края. Стрелки 0,06 H,
        /// дуги от верха по часовой по прогрессу; контур кольца — цвет рамки панели, дуга —
        /// акцент. Холст скрыт или размеры не положительны — ничего.</summary>
        public void Layout(double width, double height, double sideMarginPx, double centerY)
        {
            layoutWidth = width;
            layoutHeight = height;
            layoutSideMargin = sideMarginPx;
            layoutCenterY = centerY;
            layoutCalled = true;
            if (Canvas.Visibility != Visibility.Visible || height <= 0 || width <= 0)
            {
                return;
            }

            // кольцо целиком внутри окна (T110y1b): диаметр — меньшее из 0,113 H и (поле − 12),
            // тогда поле/2 − диаметр/2 ≥ 6 пикселей от края
            var diameter = Math.Min(RingFrac * height, sideMarginPx - InsetPx);
            if (diameter <= 0)
            {
                // узкое боковое поле (T110y3f): кольцо не влезает — индикатор не рисуется;
                // отрицательная ширина бросила бы исключение в WPF
                Canvas.Visibility = Visibility.Collapsed;
                arrowForward.Visibility = Visibility.Collapsed;
                arrowBackward.Visibility = Visibility.Collapsed;
                ringForwardTrack.Visibility = Visibility.Hidden;
                ringBackwardTrack.Visibility = Visibility.Hidden;
                arcForward.Visibility = Visibility.Hidden;
                arcBackward.Visibility = Visibility.Hidden;
                return;
            }

            var radius = diameter / 2.0;
            var thickness = diameter / 8.0; // та же пропорция контура, что у кольца SetSceneSetupHold
            var leftX = sideMarginPx / 2.0;
            var rightX = width - sideMarginPx / 2.0;
            var font = ArrowFrac * height; // стрелка масштабируется под кольцо (T110y1b)
            foreach (var (track, arc, arrow, cx, progress, visible, mirrored) in new[]
            {
                (ringForwardTrack, arcForward, arrowForward, rightX, forwardProgress, showForward, false),
                (ringBackwardTrack, arcBackward, arrowBackward, leftX, backwardProgress, showBackward, true),
            })
            {
                track.Width = diameter;
                track.Height = diameter;
                track.StrokeThickness = thickness;
                Canvas.SetLeft(track, cx - radius);
                Canvas.SetTop(track, centerY - radius);
                arrow.FontSize = font;
                arrow.Width = diameter;
                arrow.TextAlignment = TextAlignment.Center;
                Canvas.SetLeft(arrow, cx - radius);
                Canvas.SetTop(arrow, centerY - font / 2.0);
                if (!visible)
                {
                    arc.Visibility = Visibility.Hidden;
                    continue;
                }

                if (progress <= 0.0)
                {
                    arc.Visibility = Visibility.Hidden;
                    continue;
                }

                arc.Visibility = Visibility.Visible;
                arc.StrokeThickness = thickness;
                arc.StrokeStartLineCap = PenLineCap.Round;
                arc.StrokeEndLineCap = PenLineCap.Round;
                var sweep = 2.0 * Math.PI * Math.Min(progress, 1.0);
                // дуга от верха по часовой; у «‹» заполнение зеркально — от верха против часовой
                var direction = mirrored ? SweepDirection.Counterclockwise : SweepDirection.Clockwise;
                var endX = cx + (radius * Math.Sin(sweep) * (mirrored ? -1.0 : 1.0));
                var endY = centerY - (radius * Math.Cos(sweep));
                var figure = new PathFigure
                {
                    StartPoint = new Point(cx, centerY - radius),
                    IsClosed = progress >= 1.0,
                };
                figure.Segments.Add(new ArcSegment
                {
                    Point = new Point(endX, endY),
                    Size = new Size(radius, radius),
                    IsLargeArc = progress > 0.5,
                    SweepDirection = direction,
                });
                arc.Data = new PathGeometry(new[] { figure });
            }
        }
    }
}
