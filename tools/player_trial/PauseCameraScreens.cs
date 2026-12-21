// Экраны ракурсов на паузе (S146, S148, T109le) — подвид вида GameChrome (T111f8j,
// specs/player/trial-architecture.md, задача T111f8 «Размеры файлов», первый кандидат
// на класс-подвид): экран положений «Ракурс» и экран «Ракурсы эталона» со своим
// состоянием страниц и рядов. Элементы, состояние, построение и операции — здесь;
// вид GameChrome связывает подвид с окном тремя действиями (скрыть планшет меню паузы,
// вернуть меню по запрошенному состоянию, обновить таблетку «Пауза») и поднимает его
// события своим подписчикам — внешняя поверхность GameChrome не меняется.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Gestures;

namespace PlayerTrial
{
    /// <summary>Экраны ракурсов на паузе (S146, S148, T109le; T111f8j): те же экраны, что
    /// на карточке записи — «Ракурс» (ряды положений через общий CameraRowsBuilder) и
    /// «Ракурсы эталона» (число ракурсов). Строится по состоянию, которое передаёт окно
    /// (SetState); действия выбора уходят окну событиями.</summary>
    internal sealed class PauseCameraScreens
    {
        private const string MenuDimColor = "#990B0C10";

        /// <summary>Выбор положения основного ракурса на экране паузы (S146, S148, T109le):
        /// экран уже закрыт в меню паузы, окно меняет ракурс с сохранением времени трека.</summary>
        public event Action<int>? PauseCameraPicked;

        /// <summary>Выбор положения второго ракурса на экране паузы (S132, S146, T109le):
        /// экран остаётся открытым, окно запоминает и показывает второй вид.</summary>
        public event Action<int>? PauseSecondPicked;

        /// <summary>Число ракурсов на экране «Ракурсы эталона» паузы (S130, S134, T109le):
        /// окно применяет сразу (панель второго вида) и сохраняет.</summary>
        public event Action<int>? PauseViewsCountSelected;

        /// <summary>Экраны ракурсов паузы, вид только поднимает событие, окно подаёт команду
        /// Press через общий вход (T111f3b3): «Ракурсы ›» экрана положений (S146, S148) —
        /// PauseViewsScreenClick, «Второй ›» экрана «Ракурсы эталона» — PauseSecondRowClick,
        /// «Основной ›» ряда второго ракурса — PauseMainRowClick, щелчок по затемнению экрана
        /// положений (S148) — PauseScreensCloseClick, по затемнению «Ракурсов эталона» (S146) —
        /// PauseViewsCloseClick.</summary>
        public event EventHandler? PauseViewsScreenClick, PauseSecondRowClick, PauseMainRowClick,
            PauseScreensCloseClick, PauseViewsCloseClick;

        /// <summary>Связь с хозяином (T111f8j): скрыть планшет меню паузы при открытии
        /// экрана, вернуть его по запрошенному состоянию при закрытии, обновить таблетку
        /// «Пауза» при открытии и закрытии экранов.</summary>
        private readonly Action hidePauseMenu;
        private readonly Action restorePauseMenu;
        private readonly Action updatePill;

        /// <summary>Корень экрана положений на паузе (затемнение и планшет с рядами).</summary>
        private Grid cameraMenu = null!;

        /// <summary>Корень экрана «Ракурсы эталона» на паузе.</summary>
        private Grid viewsMenu = null!;

        /// <summary>Подложка экрана положений паузы (T110y2): заголовок, полоса, индикатор.</summary>
        private Grid cameraHost = null!;

        /// <summary>Подложка экрана «Ракурсы эталона» паузы (T110y2).</summary>
        private Grid viewsHost = null!;

        /// <summary>Полосы кнопок экранов паузы (T110y2): слоты StripMath.Slots, размеры ведёт
        /// UpdatePauseCameraLayout.</summary>
        private Grid cameraBand = null!;
        private Grid viewsBand = null!;

        /// <summary>Кнопки полос экранов паузы в порядке слотов (T110y2).</summary>
        private readonly List<Button> cameraBandButtons = new List<Button>();
        private readonly List<Button> viewsBandButtons = new List<Button>();

        /// <summary>Индикаторы листания экранов паузы (S149, T110y2): тот же класс PageIndicator,
        /// что у экранов до трека (правка первого контура T110y2f); у «Ракурсов эталона» листания нет.</summary>
        private PageIndicator pageIndicatorCamera = null!;
        private PageIndicator pageIndicatorViews = null!;

        /// <summary>Последние размеры и боковое поле полосы положений для индикатора (правка
        /// T110y2f): SetPageIndicator перекладывает индикатор без полной раскладки полосы.</summary>
        private double indicatorLayoutWidth;
        private double indicatorLayoutHeight;
        private double indicatorMargin;

        /// <summary>Страница экрана положений паузы (S146, T110y2): положения страницами по
        /// пять, первая при входе (Open).</summary>
        private int cameraPage;

        /// <summary>Листаемая ли полоса экрана положений (страниц больше одной): поля 0,113 H.</summary>
        private bool cameraPaged;

        /// <summary>Состояние экранов ракурсов паузы: доступные положения, выбранное, число
        /// ракурсов, второй ракурс, ряд второго ракурса открыт.</summary>
        private List<int> cameraPositions = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        private int cameraCurrent = 1;
        private int viewCount = 1;
        private int secondCamera = 3;
        private bool secondRowOpen;

        /// <summary>Ряды экранов паузы всегда из пяти колонок (T109lf, как на карточке записи);
        /// флаг: ряды уже построены по переданным положениям (до первого размера окна).</summary>
        private bool rowsBuilt;

        /// <summary>Размеры площади для раскладки (S148, T109le): окно передаёт по своему
        /// SizeChanged (Layout); оверлей лежит между полосами HUD и по высоте окну не равен.</summary>
        private double windowWidth;
        private double windowHeight;

        /// <summary>Кнопка пятой колонки ряда 2 экрана положений («Ракурсы ›»/«Основной ›») —
        /// для проверок регрессии.</summary>
        private Button? cameraCorner;

        /// <summary>Корень экрана положений на паузе (S148, T109le): цели жестов при открытом
        /// экране — только его кнопки.</summary>
        public Panel CameraRoot => cameraMenu;

        /// <summary>Корень экрана «Ракурсы эталона» на паузе (S134, S146, T109le).</summary>
        public Panel ViewsRoot => viewsMenu;

        /// <summary>Экран положений на паузе открыт (S148, T109le) — для проверок регрессии
        /// и «нет» головой.</summary>
        public bool CameraOpen => cameraMenu.Visibility == Visibility.Visible;

        /// <summary>Экран «Ракурсы эталона» на паузе открыт (S134, T109le).</summary>
        public bool ViewsOpen => viewsMenu.Visibility == Visibility.Visible;

        /// <summary>Угловая кнопка текущей страницы экрана положений («Ракурсы ›»/«Основной ›»,
        /// S146) — для проверок регрессии; на страницах без угла — null (правка T110y2f).</summary>
        public FrameworkElement? CornerButton => cameraCorner;

        /// <summary>Индикатор листания показан на паузе (S149, правка T110y2f) — для безоконных
        /// проверок раскладки.</summary>
        public bool IndicatorVisible => pageIndicatorCamera.IsVisible;

        /// <summary>Контур кольца «›» индикатора паузы — для безоконных проверок раскладки.</summary>
        public FrameworkElement RingForwardElement => pageIndicatorCamera.RingForwardElement;

        /// <summary>Стрелка «›» индикатора паузы — для безоконных проверок раскладки.</summary>
        public FrameworkElement ArrowForwardElement => pageIndicatorCamera.ArrowForwardElement;

        public PauseCameraScreens(Action hidePauseMenu, Action restorePauseMenu, Action updatePill)
        {
            this.hidePauseMenu = hidePauseMenu;
            this.restorePauseMenu = restorePauseMenu;
            this.updatePill = updatePill;

            // Экраны ракурсов на паузе (S146, S148, T109le; рамка редакции 3, T110y2): те же
            // экраны, что на карточке записи, — полоса кнопок снизу по StripMath.Slots, кнопки
            // положений строит общий CameraRowsBuilder.BuildBandItems (BuildViewsItems у числа
            // ракурсов). Затемнение на всю площадь (клик закрывает в меню паузы), поверх —
            // тёмная подложка с заголовком, полосой и индикатором листания. Добавлены
            // последними: поверх меню паузы (Attach зовёт BuildOverlay).
            var pauseCameraDim = new Border
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(MenuDimColor)),
            };
            pauseCameraDim.MouseLeftButtonDown += (sender, e) => PauseScreensCloseClick?.Invoke(this, EventArgs.Empty); // команда через окно (T111f3b3)

            cameraHost = PauseBandLayout.BuildPauseScreenHost("Ракурс", out var pauseCameraBand);
            cameraBand = pauseCameraBand;
            pageIndicatorCamera = new PageIndicator();
            Grid.SetRowSpan(pageIndicatorCamera.Canvas, 4);
            cameraHost.Children.Add(pageIndicatorCamera.Canvas);
            cameraMenu = new Grid { Tag = "pause-camera" };
            cameraMenu.Children.Add(pauseCameraDim);
            cameraMenu.Children.Add(cameraHost);
            cameraMenu.Visibility = Visibility.Collapsed;

            var pauseViewsDim = new Border
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(MenuDimColor)),
            };
            pauseViewsDim.MouseLeftButtonDown += (sender, e) => PauseViewsCloseClick?.Invoke(this, EventArgs.Empty); // команда через окно (T111f3b3)

            viewsHost = PauseBandLayout.BuildPauseScreenHost("Ракурсы эталона", out var pauseViewsBand);
            viewsBand = pauseViewsBand;
            pageIndicatorViews = new PageIndicator();
            Grid.SetRowSpan(pageIndicatorViews.Canvas, 4);
            viewsHost.Children.Add(pageIndicatorViews.Canvas);
            viewsMenu = new Grid { Tag = "pause-views" };
            viewsMenu.Children.Add(pauseViewsDim);
            viewsMenu.Children.Add(viewsHost);
            viewsMenu.Visibility = Visibility.Collapsed;
        }

        /// <summary>Добавить два экрана в слой наложений (T111f8j): зовёт BuildOverlay на
        /// прежнем месте построения — экраны добавлены последними, поверх меню паузы.</summary>
        public void Attach(Panel overlay)
        {
            overlay.Children.Add(cameraMenu);
            overlay.Children.Add(viewsMenu);
        }

        /// <summary>Размеры площади для раскладки (S148, T109le; T111f8j): окно передаёт
        /// свои размеры по SizeChanged (GameChrome.SetWindowSize); подвид хранит их и сам
        /// зовёт раскладку — прежде размеры жили полями окна GameChrome.</summary>
        public void Layout(double width, double height)
        {
            windowWidth = width;
            windowHeight = height;
            UpdatePauseCameraLayout();
        }

        /// <summary>
        /// Состояние экранов ракурсов паузы (S146, S148, T109le): окно отдаёт доступные
        /// положения, выбранное положение, число ракурсов и второй ракурс — экраны
        /// перестраиваются. Зовёт окно при открытии и после каждой смены (выбор положения,
        /// второй ракурс, число ракурсов, голос).
        /// </summary>
        public void SetState(IReadOnlyList<int> positions, int currentCamera, int viewCount, int secondCamera)
        {
            cameraPositions = new List<int>(positions);
            cameraCurrent = currentCamera;
            this.viewCount = viewCount == 2 ? 2 : 1;
            this.secondCamera = secondCamera;
            if (!rowsBuilt)
            {
                return; // окно ещё не передало размер: ряды построит UpdatePauseCameraLayout
            }

            RebuildPauseCameraRows();
            RebuildPauseViewsRow();
            UpdatePauseCameraLayout();
        }

        /// <summary>Открыть экран положений на паузе (S148, T109le): основной ряд, планшет
        /// меню паузы спрятан — цели жестов только у кнопок экрана.</summary>
        public void Open()
        {
            secondRowOpen = false;
            cameraPage = 0; // вход на экран — первая страница (S146, контракт «Листание», T110y2)
            if (!rowsBuilt)
            {
                UpdatePauseCameraLayout(); // построить ряды до первого показа
            }
            else
            {
                RebuildPauseCameraRows();
            }

            UpdatePauseCameraLayout();
            viewsMenu.Visibility = Visibility.Collapsed;
            cameraMenu.Visibility = Visibility.Visible;
            hidePauseMenu(); // открытый экран заменяет меню (S148)
            updatePill();
            UpdatePauseIndicatorPresence(); // стрелки по странице сразу при входе (S149, T110y2f)
        }

        /// <summary>Закрыть экраны ракурсов паузы (S148, T109le): возврат в меню паузы, если
        /// оно было открыто; зовут окно («нет» головой, продолжение, уход из записи) и
        /// затемнение экрана по клику.</summary>
        public void Close()
        {
            cameraMenu.Visibility = Visibility.Collapsed;
            viewsMenu.Visibility = Visibility.Collapsed;
            restorePauseMenu();
            updatePill();
            UpdatePauseIndicatorPresence(); // экран закрыт — индикатор скрыт (S149, T110y2f)
        }

        /// <summary>С экрана «Ракурсы эталона» на экран положений (S146, T109le): ряд
        /// второго ракурса не трогается — как «‹ Назад» и «нет» головой на карточке.</summary>
        public void CloseViewsToCamera()
        {
            viewsMenu.Visibility = Visibility.Collapsed;
            cameraMenu.Visibility = Visibility.Visible;
            updatePill();
            UpdatePauseIndicatorPresence(); // возврат на листаемый экран — стрелки по странице
        }

        /// <summary>Полоса положений экрана паузы: тот же построитель, что на карточке записи
        /// (S146, T109le; рамка редакции 3, T110y2) — страницы по пять, «Ракурсы ›» на последней
        /// странице (в ряду второго ракурса «Основной ›»). Вид только поднимает события
        /// (T111f3b3): PauseCameraPicked (экран закрывает действие SwitchAngle в ViewsFeature),
        /// PauseSecondPicked (экран остаётся), PauseViewsScreenClick и PauseMainRowClick.</summary>
        private void RebuildPauseCameraRows()
        {
            cameraBand.Children.Clear();
            cameraBandButtons.Clear();
            cameraCorner = null;
            var secondRow = viewCount == 2 && secondRowOpen;
            var (pageItems, cornerIndex) = CameraRowsBuilder.BuildBandItems(
                cameraPositions, secondRow ? secondCamera : cameraCurrent, secondRow,
                cameraPage,
                PickPauseMainCamera, position => PauseSecondPicked?.Invoke(position),
                () => PauseViewsScreenClick?.Invoke(this, EventArgs.Empty), // «Ракурсы ›» (S146, T111f3b3)
                () => PauseMainRowClick?.Invoke(this, EventArgs.Empty)); // «Основной ›» (S146, T111f3b3)
            cameraPaged = PagesCount() > 1;
            PauseBandLayout.PlacePauseBand(cameraBand, pageItems, cameraBandButtons, windowWidth, windowHeight);
            // угловая кнопка текущей страницы (правка T110y2f): «Ракурсы ›»/«Основной ›» стоит
            // только на последней странице. Построитель отдаёт индекс углового элемента, ссылку
            // берём у созданной кнопки: все элементы построителя имеют надпись, поэтому кнопки
            // в placed стоят в порядке items; на остальных страницах null
            // (T111f2c3: подпись кнопки значением не служит)
            cameraCorner = cornerIndex >= 0 && cornerIndex < cameraBandButtons.Count
                ? cameraBandButtons[cornerIndex]
                : null;
            // направление положения — 0,025 высоты площади сразу при построении
            // («Размеры шрифтов», 19.12.2026); смену размера ведёт UpdatePauseCameraLayout
            CameraRowsBuilder.ApplyDirectionFonts(cameraBand, cameraBand, 0.025 * windowHeight);
            UpdatePauseIndicatorPresence(); // стрелка видна без руки, пока есть страница (S149, T110y2f)
        }

        /// <summary>Показ индикатора положений без руки (S149, правка T110y2f): при открытом
        /// экране положений стрелка с кольцом видна, пока есть страница в ту сторону; при
        /// закрытом экране и на «Ракурсах эталона» индикатор скрыт. Прогресс колец ведёт окно
        /// каждый тик листания.</summary>
        private void UpdatePauseIndicatorPresence()
        {
            if (cameraMenu.Visibility == Visibility.Visible)
            {
                SetPageIndicator(cameraPage < PagesCount() - 1, cameraPage > 0, 0.0, 0.0);
            }
            else
            {
                SetPageIndicator(false, false, 0.0, 0.0);
            }
        }

        /// <summary>Число страниц экрана положений паузы (S146, T110y2): положения и «Ракурсы ›»
        /// страницами по пять.</summary>
        public int PagesCount()
        {
            return (cameraPositions.Count + 1 + CameraRowsBuilder.PerPage - 1) / CameraRowsBuilder.PerPage;
        }

        /// <summary>Листание экрана положений паузы (S146, T110y2): шаг −1 или +1, за границей —
        /// ничего; событие переворота от листания у края (S149).</summary>
        public void TurnPage(int delta)
        {
            var page = cameraPage + delta;
            if (page < 0 || page >= PagesCount())
            {
                return;
            }

            cameraPage = page;
            RebuildPauseCameraRows();
            UpdatePauseCameraLayout();
        }

        /// <summary>Страница экрана положений паузы с нуля (T110y2) — для проверок регрессии.</summary>
        public int Page => cameraPage;

        /// <summary>Индикатор листания экрана положений паузы (S149, T110y2): «›» есть следующая
        /// страница, «‹» — предыдущая; прогресс колец ведёт окно. Зовёт каждый тик листания и
        /// UpdatePauseIndicatorPresence; полной раскладки полосы не делает (правка T110y2f:
        /// тик жестов идёт 30 раз в секунду).</summary>
        public void SetPageIndicator(bool showForward, bool showBackward, double forwardProgress, double backwardProgress)
        {
            pageIndicatorCamera.Set(showForward, showBackward, forwardProgress, backwardProgress);
            pageIndicatorCamera.Layout(indicatorLayoutWidth, indicatorLayoutHeight,
                indicatorMargin, PauseBandLayout.PauseIndicatorCenterY(indicatorLayoutHeight));
        }

        /// <summary>Выбор основного положения (S146, S148): вид только зовёт PauseCameraPicked
        /// (T111f3b3); экраны закрывает действие SwitchAngle — ViewsFeature.SwitchAngle.</summary>
        private void PickPauseMainCamera(int position)
        {
            PauseCameraPicked?.Invoke(position);
        }

        /// <summary>Операция вида: «Ракурсы ›» (S146) — экран «Ракурсы эталона» поверх
        /// (T111f3b3: зовёт тонкий метод фичи попытки через IAttemptView).</summary>
        public void OpenViews()
        {
            if (rowsBuilt)
            {
                RebuildPauseViewsRow();
                UpdatePauseCameraLayout();
            }

            cameraMenu.Visibility = Visibility.Collapsed;
            viewsMenu.Visibility = Visibility.Visible;
            updatePill();
            UpdatePauseIndicatorPresence(); // «Ракурсы эталона» не листаются — индикатор скрыт
        }

        /// <summary>Операция вида: «Второй ›» (S146) — ряд второго ракурса (T111f3b3).</summary>
        public void OpenSecondRow()
        {
            secondRowOpen = true; // «Второй ›»: ряд второго ракурса (S146)
            RebuildPauseCameraRows();
            viewsMenu.Visibility = Visibility.Collapsed;
            cameraMenu.Visibility = Visibility.Visible;
            UpdatePauseCameraLayout();
        }

        /// <summary>Операция вида: «Основной ›» (S146) — возврат в основной ряд (T111f3b3).</summary>
        public void OpenMainRow()
        {
            secondRowOpen = false; // «Основной ›»: возврат в основной ряд (S146)
            RebuildPauseCameraRows();
            UpdatePauseCameraLayout();
        }

        /// <summary>Ряд числа ракурсов экрана «Ракурсы эталона» паузы — тот же построитель,
        /// что на карточке записи (S146, T109le).</summary>
        private void RebuildPauseViewsRow()
        {
            viewsBand.Children.Clear();
            viewsBandButtons.Clear();
            var items = CameraRowsBuilder.BuildViewsItems(viewCount,
                count => PauseViewsCountSelected?.Invoke(count), // сохранение сразу в окне (S130, S134)
                () => PauseSecondRowClick?.Invoke(this, EventArgs.Empty)); // «Второй ›» (S146, T111f3b3)
            PauseBandLayout.PlacePauseBand(viewsBand, items, viewsBandButtons, windowWidth, windowHeight);
        }

        /// <summary>Размеры экрана положений паузы в рамке снизу (S148, T110y2): подложка
        /// строками 0,05 H заголовок + 0,008 H зазор + 0,164 H полоса + 0,062 H нижнее поле;
        /// полосы кнопок — слоты StripMath (SizePauseBand), индикатор листания в боковых
        /// полях полосы (S149, правило T110y1b). Первый вызов строит ряды экранов, далее
        /// только пересчёт размеров.</summary>
        private void UpdatePauseCameraLayout()
        {
            var width = windowWidth;
            var height = windowHeight;
            if (width <= 0 || height <= 0)
            {
                return; // окно ещё не передало размер
            }

            // направление положения экрана «Ракурс» — 0,025 высоты площади («Размеры
            // шрифтов», 19.12.2026, T109t5): пересчёт при смене размера окна
            CameraRowsBuilder.ApplyDirectionFonts(cameraBand, cameraBand, 0.025 * height);
            if (!rowsBuilt)
            {
                rowsBuilt = true;
                RebuildPauseCameraRows();
                RebuildPauseViewsRow();
            }

            // подложки экранов в рамке снизу (S148, T110y2): заголовок 0,05 H, зазор 0,008 H,
            // полоса 0,164 H, нижнее поле 0,062 H
            var rows = new[] { 0.05, 0.008, StripMath.BandHeightFrac, 0.062 };
            var hostHeight = rows[0] + rows[1] + rows[2] + rows[3];
            foreach (var host in new[] { cameraHost, viewsHost })
            {
                host.Height = hostHeight * height;
                for (var i = 0; i < rows.Length && i < host.RowDefinitions.Count; i++)
                {
                    host.RowDefinitions[i].Height = new GridLength(rows[i] * height);
                }
            }

            PauseBandLayout.SizePauseBand(cameraBand, cameraBandButtons, cameraPaged, width, height);
            PauseBandLayout.SizePauseBand(viewsBand, viewsBandButtons, false, width, height);
            // индикатор листания в боковых полях полосы (S149; правило T110y1b — кольцо
            // min(0,113 H; поле − 12)): поле — отступ первого слота полосы, центр по высоте
            // полосы (0,05 заголовка + 0,008 зазор + половина полосы от верха подложки)
            indicatorLayoutWidth = width;
            indicatorLayoutHeight = height;
            indicatorMargin = PauseBandLayout.PauseBandSideMargin(cameraBandButtons.Count, cameraPaged, width, height);
            pageIndicatorCamera.Layout(width, height, indicatorMargin, PauseBandLayout.PauseIndicatorCenterY(height));
            pageIndicatorViews.Set(false, false, 0.0, 0.0); // «Ракурсы эталона» не листаются
        }
    }
}
