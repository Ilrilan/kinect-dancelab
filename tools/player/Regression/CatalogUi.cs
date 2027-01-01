// Regression/CatalogUi.cs — помощники каталога (К16-cat1, нарезка водителей регрессий,
// specs/player/architecture.md): Tr, OpenCard, IsSelected, FindButtonStartingWith;
// с К16-cat2 ещё закрытие предложения показа, вход в стиль из меню и связка записи по Seq
// (тела из Drivers.cs, их единственный потребитель — сценарий каталога).
// Тела перенесены слово в слово (раздел 5.3
// arch-facts-regression-drivers-split.md); их зовут обе половины сценария — просмотр
// каталога (CatalogBrowseRegression) и кольцо ракурсов с запуском танца (корень).

using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Помощники чтения каталога: строка загрузки трека, клик по карточке
    /// библиотеки, подсветка выбранной вкладки, поиск кнопки по началу текста,
    /// закрытие предложения показа, вход в стиль из главного меню, связка записи.</summary>
    internal sealed class CatalogUi
    {
        private readonly MainWindow window;

        public CatalogUi(MainWindow window)
        {
            this.window = window;
        }

        public string Tr() => window.track == null ? "null" : "загружен";

        /// <summary>Общий помощник регрессий (S106, T109o2, T109lk): у профиля запуска истории записи
        /// нет — первый «Старт» карточки открывает предложение показа вместо попытки. Помощник
        /// закрывает его кнопкой «Сразу танцевать»: попытка идёт тем же путём, что «Старт».
        /// true — экран предложения был открыт и закрыт.</summary>
        public bool DismissPreviewOffer()
        {
            window.shell.UpdateLayout();
            if (window.preGame.CurrentScreen != PreGameScreen.PreviewOffer)
            {
                return false;
            }

            var danceNow = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Сразу танцевать");
            if (danceNow == null)
            {
                return false;
            }

            danceNow.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            return true;
        }

        /// <summary>
        /// Регрессионный сценарий каталога (specs/player/catalog.md, разделы 8-11, T96,
        /// --regress catalog), один запуск окна: окно стартует сразу на библиотеке, вкладка «Базовые»
        /// (сетка из шести карточек, колонка стилей, шапка), вкладка «Продвинутые», карточка «Связка 1»
        /// с рядом из трёх исполнений, смена исполнения на запись без видео (раскладка сцены без
        /// видео, кнопка и подпись ракурса видны, кольцо из девяти положений, выбор положения 1
        /// поворачивает сцену — T108b), запуск, запись с видео (раскладка в две колонки, ракурсы
        /// видны), карточка связки по строке таблицы показателей, голос («связка N» и вкладки класса).
        /// Каждый шаг пишет в лог data/preview/trial-regress-catalog.log; клики идут по реальным
        /// событиям кнопок и карточек, звук — FeedFixture по manifest.json. Выход: окно закрывается,
        /// вердикт — в логе и статусе.
        /// </summary>
        /// <summary>Путь регрессии к записям стиля по новому дереву (S140, T109lb): из главного меню
        /// «Танцевать» открывает стиль, кнопка стиля (с листанием «›», если стиль не на первой
        /// странице) открывает его записи.</summary>
        public void OpenStyleFromMenu(string genreName)
        {
            if (window.preGame.CurrentScreen != PreGameScreen.Menu)
            {
                window.preGame.Show(PreGameScreen.Menu);
            }

            window.shell.UpdateLayout();
            MainWindow.FindButtonByText(window.preGame.Root, "Танцевать")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.shell.UpdateLayout();
            var styleButton = MainWindow.FindButtonByText(window.preGame.Root, genreName);
            // листание страницами по пять (редакция 3): стиль ищем по страницам, пока не найдём
            while (styleButton == null && window.preGame.StylesPage + 1 < window.preGame.StylesPageCount)
            {
                window.preGame.TurnStylesPage(1);
                window.shell.UpdateLayout();
                styleButton = MainWindow.FindButtonByText(window.preGame.Root, genreName);
            }

            styleButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.shell.UpdateLayout();
        }

        /// <summary>Связка (номер типа) записи по Seq из каталога; записи нет — прочерк (T96).</summary>
        public string EntryTypeNo(string seq)
        {
            return window.catalog.FirstOrDefault(e => e.Seq == seq)?.TypeNo ?? "—";
        }

        // клик по карточке библиотеки тем же событием мыши (T96; T111f5d2i): своего
        // обработчика у карточки нет — событие подаётся на корень окна, где его ловит
        // PointerInput; Source карточка: маршрут прямой, у события Source и OriginalSource —
        // карточка, как у реального клика по ней
        public void OpenCard(Border? card)
        {
            if (card == null)
            {
                return;
            }

            window.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Left)
            {
                RoutedEvent = UIElement.MouseLeftButtonDownEvent,
                Source = card,
            });
        }

        public bool IsSelected(Button? button) => button != null
            && button.Background is SolidColorBrush brush && brush.Color == GameStyle.AccentColor;

        // кнопка возврата шапки («‹ Назад», T112z-r2): в корне ищется кнопка с командой
        // Back (FlowDecl.Kind); команду Back ставит только шапка (HeaderView.cs:109), у
        // кнопок карточек её нет. Шапки на экране нет: null, вызывающий ищет по префиксу,
        // как раньше (жест возврата в меню вёл на первую кнопку «‹ …» — прогон 255,
        // после смены текстов стрелок (b3a8ade9) под префикс попала кнопка исполнений).
        public Button? FindBackButton(DependencyObject root)
        {
            var count = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is Button button && FlowDecl.GetKind(button) == CommandKind.Back)
                {
                    return button;
                }

                if (child is Visual || child is Visual3D)
                {
                    var nested = FindBackButton(child);
                    if (nested != null)
                    {
                        return nested;
                    }
                }
            }

            return null;
        }

        // первая кнопка с текстом на таком начале: вкладка «Полные N» — число танцев своё
        // у каждого стиля, по точному тексту вкладку не найти (T101d)
        public Button? FindButtonStartingWith(DependencyObject root, string prefix)
        {
            var count = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is Button button)
                {
                    var text = button.Content as string ?? (button.Content as TextBlock)?.Text;
                    if (text != null && text.StartsWith(prefix, StringComparison.Ordinal))
                    {
                        return button;
                    }
                }

                if (child is Visual || child is Visual3D)
                {
                    var nested = FindButtonStartingWith(child, prefix);
                    if (nested != null)
                    {
                        return nested;
                    }
                }
            }

            return null;
        }
    }
}
