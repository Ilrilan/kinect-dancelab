// Экраны ракурсов на паузе (S146, S148, T109le) — подвид вида GameChrome (T111f8j,
// specs/player/trial-architecture.md, задача T111f8 «Размеры файлов»): экран положений
// «Ракурс» и экран «Ракурсы эталона» со своим состоянием страниц и рядов. Элементы,
// состояние, построение и операции — здесь; вид GameChrome связывает подвид с окном
// тремя действиями (скрыть планшет меню паузы, вернуть меню по запрошенному состоянию,
// обновить таблетку «Пауза») и поднимает его события своим подписчикам — внешняя
// поверхность GameChrome не меняется. Визуальное дерево экранов вынесено в
// PauseScreensView, состояние листания — в PauseCameraPager (T111f8sd6).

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
    /// (SetState); действия выбора уходят окну событиями. Дерево элементов — подвид
    /// PauseScreensView, листание — PauseCameraPager (T111f8sd6).</summary>
    internal sealed class PauseCameraScreens
    {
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

        /// <summary>Визуальное дерево двух экранов (T111f8sd6): корни, подложки, полосы,
        /// кнопки и индикаторы — PauseScreensView; строится в конструкторе с командами
        /// закрытия от затемнений.</summary>
        private readonly PauseScreensView view;

        /// <summary>Состояние листания экрана положений (T111f8sd6): страница, «листаемая»,
        /// счёт страниц — PauseCameraPager.</summary>
        private readonly PauseCameraPager pager = new PauseCameraPager();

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
        public Panel CameraRoot => view.CameraMenu;

        /// <summary>Корень экрана «Ракурсы эталона» на паузе (S134, S146, T109le).</summary>
        public Panel ViewsRoot => view.ViewsMenu;

        /// <summary>Экран положений на паузе открыт (S148, T109le) — для проверок регрессии
        /// и «нет» головой.</summary>
        public bool CameraOpen => view.CameraMenu.Visibility == Visibility.Visible;

        /// <summary>Экран «Ракурсы эталона» на паузе открыт (S134, T109le).</summary>
        public bool ViewsOpen => view.ViewsMenu.Visibility == Visibility.Visible;

        /// <summary>Угловая кнопка текущей страницы экрана положений («Ракурсы ›»/«Основной ›»,
        /// S146) — для проверок регрессии; на страницах без угла — null (правка T110y2f).</summary>
        public FrameworkElement? CornerButton => cameraCorner;

        /// <summary>Индикатор листания показан на паузе (S149, правка T110y2f) — для безоконных
        /// проверок раскладки.</summary>
        public bool IndicatorVisible => view.PageIndicatorCamera.IsVisible;

        /// <summary>Контур кольца «›» индикатора паузы — для безоконных проверок раскладки.</summary>
        public FrameworkElement RingForwardElement => view.PageIndicatorCamera.RingForwardElement;

        /// <summary>Стрелка «›» индикатора паузы — для безоконных проверок раскладки.</summary>
        public FrameworkElement ArrowForwardElement => view.PageIndicatorCamera.ArrowForwardElement;

        public PauseCameraScreens(Action hidePauseMenu, Action restorePauseMenu, Action updatePill)
        {
            this.hidePauseMenu = hidePauseMenu;
            this.restorePauseMenu = restorePauseMenu;
            this.updatePill = updatePill;

            // Затемнения экранов зовут команды закрытия — события поднимает подвид
            // (T111f3b3): экран положений — PauseScreensCloseClick, «Ракурсы эталона» —
            // PauseViewsCloseClick (дерево строит PauseScreensView, T111f8sd6).
            view = new PauseScreensView(
                cameraDimClick: () => PauseScreensCloseClick?.Invoke(this, EventArgs.Empty),
                viewsDimClick: () => PauseViewsCloseClick?.Invoke(this, EventArgs.Empty));
        }

        /// <summary>Добавить два экрана в слой наложений (T111f8j): на прежнем месте
        /// построения — экраны добавлены последними, поверх меню паузы.</summary>
        public void Attach(Panel overlay)
        {
            view.AttachTo(overlay);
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
            pager.ResetToFirst(); // вход на экран — первая страница (S146, контракт «Листание», T110y2)
            if (!rowsBuilt)
            {
                UpdatePauseCameraLayout(); // построить ряды до первого показа
            }
            else
            {
                RebuildPauseCameraRows();
            }

            UpdatePauseCameraLayout();
            view.ViewsMenu.Visibility = Visibility.Collapsed;
            view.CameraMenu.Visibility = Visibility.Visible;
            hidePauseMenu(); // открытый экран заменяет меню (S148)
            updatePill();
            view.UpdateIndicatorPresence(CameraOpen, pager.Page, PagesCount()); // стрелки по странице сразу при входе (S149, T110y2f)
        }

        /// <summary>Закрыть экраны ракурсов паузы (S148, T109le): возврат в меню паузы, если
        /// оно было открыто; зовут окно («нет» головой, продолжение, уход из записи) и
        /// затемнение экрана по клику.</summary>
        public void Close()
        {
            view.CameraMenu.Visibility = Visibility.Collapsed;
            view.ViewsMenu.Visibility = Visibility.Collapsed;
            restorePauseMenu();
            updatePill();
            view.UpdateIndicatorPresence(CameraOpen, pager.Page, PagesCount()); // экран закрыт — индикатор скрыт (S149, T110y2f)
        }

        /// <summary>С экрана «Ракурсы эталона» на экран положений (S146, T109le): ряд
        /// второго ракурса не трогается — как «‹ Назад» и «нет» головой на карточке.</summary>
        public void CloseViewsToCamera()
        {
            view.ViewsMenu.Visibility = Visibility.Collapsed;
            view.CameraMenu.Visibility = Visibility.Visible;
            updatePill();
            view.UpdateIndicatorPresence(CameraOpen, pager.Page, PagesCount()); // возврат на листаемый экран — стрелки по странице
        }

        /// <summary>Полоса положений экрана паузы: тот же построитель, что на карточке записи
        /// (S146, T109le; рамка редакции 3, T110y2) — страницы по пять, «Ракурсы ›» на последней
        /// странице (в ряду второго ракурса «Основной ›»). Вид только поднимает события
        /// (T111f3b3): PauseCameraPicked (экран закрывает действие SwitchAngle в ViewsFeature),
        /// PauseSecondPicked (экран остаётся), PauseViewsScreenClick и PauseMainRowClick.</summary>
        private void RebuildPauseCameraRows()
        {
            view.CameraBand.Children.Clear();
            view.CameraBandButtons.Clear();
            cameraCorner = null;
            var secondRow = viewCount == 2 && secondRowOpen;
            var (pageItems, cornerIndex) = CameraRowsBuilder.BuildBandItems(
                cameraPositions, secondRow ? secondCamera : cameraCurrent, secondRow,
                pager.Page,
                PickPauseMainCamera, position => PauseSecondPicked?.Invoke(position),
                () => PauseViewsScreenClick?.Invoke(this, EventArgs.Empty), // «Ракурсы ›» (S146, T111f3b3)
                () => PauseMainRowClick?.Invoke(this, EventArgs.Empty)); // «Основной ›» (S146, T111f3b3)
            pager.UpdatePaged(PagesCount());
            PauseBandLayout.PlacePauseBand(view.CameraBand, pageItems, view.CameraBandButtons, windowWidth, windowHeight);
            // угловая кнопка текущей страницы (правка T110y2f): «Ракурсы ›»/«Основной ›» стоит
            // только на последней странице. Построитель отдаёт индекс углового элемента, ссылку
            // берём у созданной кнопки: все элементы построителя имеют надпись, поэтому кнопки
            // в placed стоят в порядке items; на остальных страницах null
            // (T111f2c3: подпись кнопки значением не служит)
            cameraCorner = cornerIndex >= 0 && cornerIndex < view.CameraBandButtons.Count
                ? view.CameraBandButtons[cornerIndex]
                : null;
            // направление положения — 0,025 высоты площади сразу при построении
            // («Размеры шрифтов», 19.12.2026); смену размера ведёт UpdatePauseCameraLayout
            CameraRowsBuilder.ApplyDirectionFonts(view.CameraBand, view.CameraBand, 0.025 * windowHeight);
            view.UpdateIndicatorPresence(CameraOpen, pager.Page, PagesCount()); // стрелка видна без руки, пока есть страница (S149, T110y2f)
        }

        /// <summary>Число страниц экрана положений паузы (S146, T110y2): положения и «Ракурсы ›»
        /// страницами по пять; счёт ведёт PauseCameraPager (T111f8sd6).</summary>
        public int PagesCount()
        {
            return pager.PagesCount(cameraPositions.Count);
        }

        /// <summary>Листание экрана положений паузы (S146, T110y2): шаг −1 или +1, за границей —
        /// ничего; событие переворота от листания у края (S149).</summary>
        public void TurnPage(int delta)
        {
            if (pager.TryTurn(delta, PagesCount()))
            {
                RebuildPauseCameraRows();
                UpdatePauseCameraLayout();
            }
        }

        /// <summary>Страница экрана положений паузы с нуля (T110y2) — для проверок регрессии.</summary>
        public int Page => pager.Page;

        /// <summary>Индикатор листания экрана положений паузы (S149, T110y2): «›» есть следующая
        /// страница, «‹» — предыдущая; прогресс колец ведёт окно. Зовёт каждый тик листания и
        /// UpdatePauseIndicatorPresence; полной раскладки полосы не делает (правка T110y2f:
        /// тик жестов идёт 30 раз в секунду). Дерево — PauseScreensView (T111f8sd6).</summary>
        public void SetPageIndicator(bool showForward, bool showBackward, double forwardProgress, double backwardProgress)
        {
            view.SetIndicator(showForward, showBackward, forwardProgress, backwardProgress);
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

            view.CameraMenu.Visibility = Visibility.Collapsed;
            view.ViewsMenu.Visibility = Visibility.Visible;
            updatePill();
            view.UpdateIndicatorPresence(CameraOpen, pager.Page, PagesCount()); // «Ракурсы эталона» не листаются — индикатор скрыт
        }

        /// <summary>Операция вида: «Второй ›» (S146) — ряд второго ракурса (T111f3b3).</summary>
        public void OpenSecondRow()
        {
            secondRowOpen = true; // «Второй ›»: ряд второго ракурса (S146)
            RebuildPauseCameraRows();
            view.ViewsMenu.Visibility = Visibility.Collapsed;
            view.CameraMenu.Visibility = Visibility.Visible;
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
            view.ViewsBand.Children.Clear();
            view.ViewsBandButtons.Clear();
            var items = CameraRowsBuilder.BuildViewsItems(viewCount,
                count => PauseViewsCountSelected?.Invoke(count), // сохранение сразу в окне (S130, S134)
                () => PauseSecondRowClick?.Invoke(this, EventArgs.Empty)); // «Второй ›» (S146, T111f3b3)
            PauseBandLayout.PlacePauseBand(view.ViewsBand, items, view.ViewsBandButtons, windowWidth, windowHeight);
        }

        /// <summary>Размеры экрана положений паузы (S148, T110y2): первый вызов строит
        /// ряды экранов, далее только пересчёт размеров; дерево размеров ведёт
        /// PauseScreensView.ApplySizes (T111f8sd6).</summary>
        private void UpdatePauseCameraLayout()
        {
            if (windowWidth <= 0 || windowHeight <= 0)
            {
                return; // окно ещё не передало размер
            }

            if (!rowsBuilt)
            {
                rowsBuilt = true;
                RebuildPauseCameraRows();
                RebuildPauseViewsRow();
            }

            view.ApplySizes(windowWidth, windowHeight, pager.Paged);
        }
    }
}
