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
using PlayerTrial;
using DanceLab.Core.Flow;
using Xunit;
using static DanceLab.View.Tests.LayoutFitsTargets;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка раскладки (T109lt2, T109lt3, specs/player/trial-layout-gesture.md, S141):
    /// экран PreGameChrome строится в корне Grid 1320 на 780 в потоке STA без создания окна,
    /// разметка Measure/Arrange/UpdateLayout, цели собираются по правилу окна
    /// CollectGestureTargets (MainWindow.cs): видимые и доступные кнопки без Tag «no-gesture»
    /// и элементы с прикреплённым Gesture.Action, границы через TransformToAncestor к корню.
    /// У элемента без показанного окна IsVisible может быть ложью, поэтому видимость тест
    /// определяет по свойству Visibility вдоль предков до корня. Правило сборки целей
    /// продублировано здесь (метод окна не трогался); позже его стоит вынести в общий
    /// помощник, чтобы тест и окно не разошлись.
    ///
    /// Проверки по брифу T109lt3:
    /// - карточка записи (S145, T109lc): состояния «несколько исполнений / одно исполнение»
    ///   и «парный режим / вне парного» (окно ставит SetPlayersSwitch: при duo видны «Один»
    ///   и «Вдвоём», вне duo они скрыты);
    /// - экран «Ракурс» (S146, T109lc): без видео — девять положений (окно зовёт
    ///   SetCameraPositions со списком положений без файлов — CardViewCameras даёт 1-9),
    ///   с видео — положений столько, сколько файлов камер (список через SetCameraPositions);
    /// - на каждом состоянии: по зонам основного поля GestureTargetsMath.Fits истинно, целей
    ///   на экране не больше 12, в одной ячейке сетки не больше одной цели (прямоугольники
    ///   целей основного поля не пересекаются), плашки шапки («‹ …» и профиль) — ширина зоны
    ///   не меньше 0,25 H, зазор до ряда 1 не меньше 0,10 H, центр не ближе 0,125 H к боковому
    ///   краю (T109lb2); высота зоны плашки меньше 0,25 H — обрезка верхним краем, допустимо;
    /// - узкое окно 990 на 780 (T109lf): экраны строятся через обёртку игровой площади
    ///   (PlayArea.Layout, как окно), площадь 990 на 600 — правило сетки проходит целиком.
    /// Итог замера 18.12.2026 (T109lt2): основное поле новых экранов проходит (меню 5 целей,
    /// «Стиль» 9/10/4, «Записи» 9 на вкладках и страницах, заглушка 0; колонки 201.6x195);
    /// после сдвига плашек от краёв в PreGameChrome (T109lb2) плашки проходят ширину, зазор
    /// и центр от края на всех экранах с шапкой: зона «‹ …» 195x121 вместо обрезанных
    /// 152.9 и 145.3, у плашки профиля прежние 195x121.5.
    /// Итог замера 18.12.2026 (T109lt3): карточка записи во всех четырёх состояниях (три
    /// исполнения/одно x парный/вне парного) и «Ракурс» без видео и с видео проходят
    /// правило сетки целиком (Fits поля, до 12 целей, одна цель в ячейке, плашки); узкое
    /// окно 990 на 780 до T109lf ловило пересечения целей поля (четыре колонки), T109lf
    /// удалило ветку и перевело тест на правило через обёртку площади.
    /// Итог замера 18.12.2026 (T109lt4): экраны профилей (S147, T109ld) проходят правило
    /// сетки целиком — «Кто играет» (одна страница из трёх; листание на десяти профилях,
    /// страницы 1 и 2), «Профиль» (тест-факт T109lt2 заменён правилом сетки), «Изменить»
    /// с полем имени, «Цвет», «Удалить», «История» и «Что потренировать» (одна страница
    /// и несколько), «Мерки» (таблица без целей, кроме шапки). Узкое окно 990 на 780
    /// дополнено четырнадцатью состояниями экранов профилей (26 всего).
    /// Экран обучения в сетке жестов (T109ze, раскладка trial-layout-gesture «Обучение»):
    /// факт старой раскладки перевёрнут — все четыре шага обучения (редакция 3, S137)
    /// проходят правило сетки; наставник в панели сцены целей не даёт, счёт времени
    /// «Держите 4 секунды» показан только на шаге остановки (T109zg: выдержка та же,
    /// что в танце — StopPoseParams.HoldSec по умолчанию).
    /// Правка T109zc2 (экран «Ракурсы эталона» и ряд второго ракурса, S146): на «Ракурсе»
    /// в пятой колонке ряда 2 кнопка «Ракурсы ›» (основной ряд) или «Основной ›» (ряд
    /// второго ракурса), строк-сегментов под кнопками больше нет; новый экран «Ракурсы
    /// эталона» — ряд 1 «Один ракурс», «Два ракурса», «Второй ›» (только при двух ракурсах),
    /// ряд 2 пуст. Числа целей: «Ракурс» девять положений 2+9+1+1=13 (граница MaxTargets:
    /// 12 плюс кнопка «Нет» в шапке, S155),
    /// «Ракурсы эталона» при двух ракурсах 2+3=5, при одном 2+2=4. Узкое окно 990 на 780
    /// для новых состояний замеряется тем же тестом правила (T109lf).
    /// Экраны сцены в сетке (T109t4, S112-S118): «Проверка сцены» — 3 цели (шапка и «Позже»),
    /// макет 16:9 — наибольший прямоугольник колонок 1-4 от ряда 1 до ряда 2, шрифты от
    /// высоты площади; «Параметры сцены» — 7 целей со сценой (таблица двумя блоками по семь
    /// строк в ряду 1 целей не даёт) и 3 без сцены («Сцена не настроена» 0,028 H, «Настроить
    /// сцену» в колонке 5 ряда 2); «Полная настройка» — макет 0,20 H, колонка текста не
    /// меньше 0,34 ширины, пара по центру площади, шрифты 0,03/0,023/0,026 H; «3D сцена» —
    /// габарит рисунка не меньше 0,7 меньшей стороны холста на старте и после поворота.
    /// Узкое окно 990 на 780 дополнено десятью состояниями экранов сцены (36 всего).
    /// </summary>

    internal static class LayoutFitsScreen
    {
        /// <summary>Размеры окна тестов (окно по умолчанию 1320 на 780, «Считалка»).</summary>
        internal const double RootWidth = 1320.0;
        internal const double RootHeight = 780.0;

        /// <summary>Ширина узкого окна (T109lf): при 990 на 780 окно уже 1,65 к 1, игровая
        /// площадь 990 на 600, по центру по вертикали (сдвиг 90).</summary>
        internal const double NarrowRootWidth = 990.0;

        internal static IEnumerable<DependencyObject> ChildrenOf(DependencyObject node)
        {
            var count = VisualTreeHelper.GetChildrenCount(node);
            for (var i = 0; i < count; i++)
            {
                yield return VisualTreeHelper.GetChild(node, i);
            }
        }

        internal static IEnumerable<FrameworkElement> Descendants(DependencyObject node)
        {
            foreach (var child in ChildrenOf(node))
            {
                if (child is FrameworkElement element)
                {
                    yield return element;
                }

                foreach (var descendant in Descendants(child))
                {
                    yield return descendant;
                }
            }
        }

        /// <summary>Строит экран без окна: как окно (T109lf) — корень окна 1320 на 780, в нём
        /// обёртка игровой площади (PlayArea.Layout: ширину, высоту, сдвиг сверху), в площади
        /// chrome.Root; Measure, Arrange, UpdateLayout, затем interact (листание, вкладка) и
        /// повторная разметка, затем сбор целей и зон. Всё внутри потока STA.</summary>
        internal static LayoutFitsLayout BuildScreen(Action<PreGameChrome> feed, Action<PreGameChrome, Grid>? interact = null)
        {
            return BuildScreen(RootWidth, feed, interact);
        }

        /// <summary>То же с явной шириной окна (узкое окно 990 на 780, T109lf: площадь 990 на 600).</summary>
        internal static LayoutFitsLayout BuildScreen(double width, Action<PreGameChrome> feed, Action<PreGameChrome, Grid>? interact)
        {
            LayoutFitsLayout? result = null;
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var chromeRoot = (Grid)chrome.Root;
                // обёртка корня, как у окна (MainWindow.cs): корень окна, в нём Grid игровой
                // площади с размерами и сдвигом сверху от PlayArea.Layout, в площади chrome.Root
                var (areaWidth, areaHeight, top) = PlayArea.Layout(width, RootHeight);
                var window = new Grid { Width = width, Height = RootHeight };
                var area = new Grid();
                window.Children.Add(area);
                area.Children.Add(chrome.Root);
                area.Width = areaWidth;
                area.Height = areaHeight;
                area.VerticalAlignment = VerticalAlignment.Top; // сдвиг сверху, полосы поровну
                area.Margin = new Thickness(0, top, 0, 0);
                feed(chrome);
                Arrange(window, width, RootHeight);
                interact?.Invoke(chrome, chromeRoot);
                Arrange(window, width, RootHeight);
                result = MeasureTargets(chrome, chromeRoot, area, areaWidth, areaHeight);
                result.CameraButtonCount = chrome.CameraButtonCount; // внутри STA: WPF-объект
                result.HeaderText = chrome.HeaderText; // внутри STA: TextBlock чужого потока читать нельзя
                result.TutorialHoldText = chrome.TutorialHoldText; // внутри STA: свойство TextBlock чужого потока
                result.TutorialHoldVisibility = chrome.TutorialHoldVisibility;
                result.TutorialPracticeVisibility = chrome.TutorialPracticeButton.Visibility;
                CaptureSceneScreens(result, chrome, chromeRoot, area); // экраны сцены (T109t4), внутри STA
            });
            return result!;
        }

        /// <summary>Снимает значения экранов сцены (S112-S118, T109t4) в объект раскладки:
        /// прямоугольники макета и колонки текста, шрифты текстов, габарит 3D. Всё внутри
        /// STA-потока: WPF-объекты и дерево чужого потока читать нельзя.</summary>
        internal static void CaptureSceneScreens(LayoutFitsLayout result, PreGameChrome chrome, Grid chromeRoot, Grid area)
        {
            result.SceneCheckMock = chrome.SceneCheckViewRect();
            var checkLater = chrome.SceneCheckLaterButton;
            result.SceneCheckLater = checkLater != null
                ? checkLater.TransformToAncestor(area).TransformBounds(new Rect(checkLater.RenderSize))
                : Rect.Empty;
            result.SceneCheckHintFontSize = FontSizeOfText(chromeRoot, PreGameChrome.SceneCheckHoldHint);
            result.SceneCheckCounterFontSize = chrome.SceneCheckCounterText.Length > 0
                ? FontSizeOfText(chromeRoot, chrome.SceneCheckCounterText) : -1;
            result.SceneCheckResultFontSize = chrome.SceneCheckResultText.Length > 0
                ? FontSizeOfText(chromeRoot, chrome.SceneCheckResultText) : -1;
            result.SceneParamsEmptyFontSize = FontSizeOfText(chromeRoot, "Сцена не настроена");
            result.SceneParamsEmptyRect = RectOfText(chromeRoot, area, "Сцена не настроена");
            result.SceneParamsFirstName = RectOfText(chromeRoot, area, "Диагональ");
            result.SceneParamsRightFirstName = RectOfText(chromeRoot, area, "Наклон сенсора");
            result.SceneParamsValueSample = RectOfText(chromeRoot, area, "65″");
            result.SceneParamsValueFontSize = FontSizeOfText(chromeRoot, "65″");
            result.SceneParamsMarkSample = RectOfText(chromeRoot, area, "внесено");
            // тексты блоков таблицы: желаемая ширина без ограничения против фактической
            // (S140, T109t5b); DesiredSize у WPF включает поля, поэтому поля исключаются
            foreach (var element in Descendants(chrome.SceneParamsTableVisual))
            {
                if (element is TextBlock text)
                {
                    text.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                    var desired = text.DesiredSize.Width - text.Margin.Left - text.Margin.Right;
                    result.SceneParamsTexts.Add((text.Text, desired, text.ActualWidth, text.FontSize));
                }
            }
            result.SceneSetupMock = chrome.SceneSetupMockRect();
            result.SceneSetupText = chrome.SceneSetupTextRect();
            result.SceneSetupHintFontSize = chrome.SceneSetupHintText.Length > 0
                ? FontSizeOfText(chromeRoot, chrome.SceneSetupHintText) : -1;
            result.SceneSetupCounterFontSize = chrome.SceneSetupCounterText.Length > 0
                ? FontSizeOfText(chromeRoot, chrome.SceneSetupCounterText) : -1;
            result.SceneSetupResultFontSize = chrome.SceneSetupResultText.Length > 0
                ? FontSizeOfText(chromeRoot, chrome.SceneSetupResultText) : -1;
            var scene3d = chrome.Scene3dCanvas;
            result.Scene3dCanvasSize = new Size(scene3d.ActualWidth, scene3d.ActualHeight);
            result.Scene3dBounds = scene3d.AxonDrawBounds();
            result.Scene3dLabelsClear = scene3d.AxonLabelsClearOfDrawing(); // подписи вне линий (T109t5b)
            result.Scene3dHintFontSize = scene3d.HintFontSize;
            result.Scene3dLabelFontSize = scene3d.LabelFontSize;
            result.CameraDirectionFontSize = FontSizeOfText(chromeRoot, "Спереди"); // «Ракурс», T109t5
            result.LoginHeadingFontSize = FontSizeOfText(chromeRoot, "Не получилось, повторим");
            result.LoginNoteFontSize = FontSizeOfText(chromeRoot, "Встаньте в кадр и повторите");
        }

        internal static void Arrange(Grid root, double width, double height)
        {
            root.Measure(new Size(width, height));
            root.Arrange(new Rect(0, 0, width, height));
            root.UpdateLayout();
        }

        /// <summary>Видимость по цепочке предков до корня: у каждого FrameworkElement на пути
        /// Visibility должен быть Visible (замена IsVisible для не показанного дерева).</summary>
        internal static bool VisibleToRoot(FrameworkElement element, DependencyObject root)
        {
            var node = (DependencyObject)element;
            while (node != null)
            {
                if (node is FrameworkElement frameworkElement && frameworkElement.Visibility != Visibility.Visible)
                {
                    return false;
                }

                if (ReferenceEquals(node, root))
                {
                    return true;
                }

                node = VisualTreeHelper.GetParent(node);
            }

            return false; // корень не достигнут: элемент вне дерева
        }

        /// <summary>Ряд цели по прямому предку в корневой сетке chrome (T110y2): поле содержания
        /// новой рамки стоит в строке 0 рядом с шапкой, поэтому различаются по ссылке — цели
        /// contentPanel считаются полем (ряд 2), цели bandPanel и рядов прежней сетки — по строке
        /// (3 — полоса, 0 — шапка, 2/4 — ряды); −1 — корень не достигнут.</summary>
        internal static int ClassifyTargetRow(FrameworkElement element, Grid chromeRoot, Panel contentPanel)
        {
            var node = (DependencyObject)element;
            while (node != null)
            {
                var parent = VisualTreeHelper.GetParent(node);
                if (ReferenceEquals(parent, chromeRoot) && node is FrameworkElement child)
                {
                    if (ReferenceEquals(child, contentPanel))
                    {
                        return 2; // ряд содержания (карточка записи, S145, T110y2)
                    }

                    return Grid.GetRow(child);
                }

                node = parent;
            }

            return -1;
        }

        /// <summary>Строка корневой сетки chrome, в поддереве прямого предка которой лежит цель:
        /// 0 — шапка, 2 — ряд 1, 4 — ряд 2; −1 — корень не достигнут.</summary>
        internal static int RootRowOf(FrameworkElement element, Grid chromeRoot)
        {
            var node = (DependencyObject)element;
            while (node != null)
            {
                var parent = VisualTreeHelper.GetParent(node);
                if (ReferenceEquals(parent, chromeRoot) && node is FrameworkElement child)
                {
                    return Grid.GetRow(child);
                }

                node = parent;
            }

            return -1;
        }
    }
}
