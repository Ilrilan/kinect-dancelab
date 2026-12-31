// PreGameChrome.Camera.cs — ракурсы: основной ряд, второй ряд, «Ракурсы эталона».
// Вынесено из PreGameChrome.cs (T111f5d1, specs/player/architecture.md): чистый перенос
// методов, свойств с телами и вложенных типов группы «Camera» в partial-класс, без изменения кода.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;

namespace DanceLab.Player
{
    /// <summary>
    /// Часть класса PreGameChrome: ракурсы: основной ряд, второй ряд, «Ракурсы эталона» (specs/player/pre-game.md,
    /// specs/player/layout-gesture.md). Код перенесён из PreGameChrome.cs без изменений.
    /// Часть объявляет поверхность показа IViewsPreGameView фичи ракурсов (T111f5b, шаблон выноса
    /// фичи, п. 3): интерфейс объявлен в Features/ViewsFeature.cs, члены реализуются классом целиком
    /// (SetCameraPositions, SetViewCamera, SetViewsState — в PreGameChrome.Card.cs).
    /// </summary>
    internal sealed partial class PreGameChrome : IViewsPreGameView
    {
        /// <summary>Открыть ряд второго ракурса на экране «Ракурс» (S146, T109zc2): зовут окно
        /// для снимка camera-view-second и кнопка «Второй ›» экрана «Ракурсы эталона».</summary>
        public void OpenSecondRow()
        {
            secondRowOpen = true; // титул обновляет сеттер secondRowOpen одним местом (T112z-e3-b-b)
            if (CurrentScreen == PreGameScreen.Camera)
            {
                BuildCameraPositionRows();
                UpdateRecordStatusLine();
            }
        }
        /// <summary>Признак открытого ряда второго ракурса (T111f4c): открытая поверхность
        /// вида для читателя шага экрана Camera; закрытое поле читатель шага не читает.</summary>
        public bool SecondRowOpen => secondRowOpen;
        /// <summary>«‹ Назад» и «нет» головой с экрана «Ракурс» (S146, T109zc2): из ряда второго
        /// ракурса — в основной ряд, из основного — на карточку записи.</summary>
        public void CameraRowBack()
        {
            if (secondRowOpen)
            {
                secondRowOpen = false; // возврат в основной ряд, число ракурсов не меняется; титул ведёт сеттер
                BuildCameraPositionRows();
                UpdateRecordStatusLine();
                return;
            }

            Show(PreGameScreen.Record); // из основного ряда — на карточку записи (S146)
        }
        /// <summary>Экран «Ракурс» (S146, T109lc; T109zc2; рамка редакции 3, T110y2): полоса
        /// страницами по пять — положения и «Ракурсы ›» (в ряду второго ракурса «Основной ›»);
        /// страницы строит BuildCameraPositionRows, строка состояния называет выбранные ракурсы.</summary>
        private void RebuildCamera()
        {
            BuildCameraPositionRows();
            UpdateRecordStatusLine();
        }
        /// <summary>Число страниц «Ракурса» (S146, T110y2): девять положений и «Ракурсы ›»
        /// страницами по пять (положения 1-5; положения 6-9 и «Ракурсы ›»).</summary>
        private int CountCameraPages()
        {
            return (cameraPositions.Count + 1 + CameraRowsBuilder.PerPage - 1) / CameraRowsBuilder.PerPage;
        }
        /// <summary>Индикатор страницы «Ракурса» «1 из 2» (ux-scene, замечание 8, T112z-e3-b):
        /// в строке подсказки; одна страница — пусто.</summary>
        private string CameraPageLabel()
        {
            var pages = CountCameraPages();
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            return pages > 1
                ? (cameraPage + 1).ToString(inv) + " из " + pages.ToString(inv)
                : string.Empty;
        }
        /// <summary>Листание «Ракурса» (S146, T110y2): шаг −1 или +1, за границей — ничего.</summary>
        public void TurnCameraPage(int step)
        {
            var page = cameraPage + step;
            if (page < 0 || page >= CountCameraPages())
            {
                return;
            }

            cameraPage = page;
            BuildCameraPositionRows();
            UpdateRecordStatusLine();
        }
        /// <summary>Экран «Ракурсы эталона» (S146, T109zc2; рамка редакции 3, T110y2): полоса
        /// из трёх — «Один ракурс», «Два ракурса» (выбранное подсвечено, выбор сохраняется
        /// в хранилище сразу — окно через ViewsCountSelected) и «Второй ›» (только при двух
        /// ракурсах). «‹ Назад» и «нет» головой ведут на «Ракурс» (GoBack, покачивание окна).</summary>
        private void RebuildViews()
        {
            contentPanel.Children.Clear();
            // Число ракурсов и «Второй ›» — команды таблицы (T111f5d2d, T111f5d2z1): выбор
            // исполняет зарегистрированное действие окна (Views.Count:1/2; Camera.SecondRow
            // открывает ряд второго ракурса и экран «Ракурс»; MainWindow.Flow.Record.cs)
            var items = CameraRowsBuilder.BuildViewsItems(shownViewCount,
                count => new BandItem(count == 1 ? "Один ракурс" : "Два ракурса",
                    CommandKind.Press, Targets.ViewsCount(count), shownViewCount == count),
                () => new BandItem("Второй ›", CommandKind.Press, Targets.CameraSecondRow));
            band.SetBand(false, items.ToArray());
        }
        /// <summary>
        /// Полоса экрана положений (S146, T109lc; T109zc2; рамка редакции 3, T110y2): строит
        /// CameraRowsBuilder.BuildBandItems — общий с экраном положений на паузе (T109le).
        /// Основной ряд: страница 1 — положения 1-5, страница 2 — положения 6-9 и «Ракурсы ›»;
        /// ряд второго ракурса (secondRowOpen): те же девять положений второго вида и
        /// «Основной ›». Выбор положения основного вида закрывает экран на карточку, второго
        /// вида — запоминает, экран не закрывает; состояние отдаёт окно (SetViewsState,
        /// SetCameraPositions, OpenSecondRow).
        /// </summary>
        private void BuildCameraPositionRows()
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            contentRowLabel = null;
            cameraButtons.Clear();
            cameraMainButton = null;
            cameraViewsButton = null;
            var secondRow = shownViewCount == 2 && secondRowOpen;
            var current = ViewCameraNumber(secondRow ? shownSecondCamera : shownViewCamera);
            // Положения обоих рядов и угловые кнопки — команды таблицы (T111f5d2d): мышь и жест
            // ведёт таблица переходов. Выбор положения основного ряда исполняет регистрация
            // Camera.Pick через узел (MainWindow.Flow.Record.cs): прежнее тело кнопки целиком,
            // выбор и закрытие экрана на карточку записи (S146), — PickCardViewAndClose вида;
            // положения второго ряда — Camera.Second, экран остаётся открытым (S146).
            var (pageItems, _) = CameraRowsBuilder.BuildBandItems(
                cameraPositions, current, secondRow, cameraPage,
                (position, selected) => new BandItem(
                    CameraRowsBuilder.PositionLabel(position), CommandKind.Press,
                    secondRow ? Targets.CameraSecond(position) : Targets.CameraPick(position),
                    position <= 9 ? CameraRowsBuilder.MakePositionContent(position) : null,
                    selected),
                () => new BandItem("Ракурсы ›", CommandKind.Press, Targets.CameraViews),
                () => new BandItem("Основной ›", CommandKind.Press, Targets.CameraMain));
            band.SetBand(CountCameraPages() > 1, pageItems.ToArray());
            // индикатор (S149, T110y2): «Ракурс» ходит страницами по пять
            SetPageIndicator(cameraPage < CountCameraPages() - 1, cameraPage > 0, 0.0, 0.0);
            foreach (var button in bandButtons)
            {
                if (button.Content is StackPanel column
                    && column.Children.Count > 0 && column.Children[0] is TextBlock number
                    && int.TryParse(number.Text, System.Globalization.NumberStyles.Integer,
                        System.Globalization.CultureInfo.InvariantCulture, out var position))
                {
                    cameraButtons.Add(position, button);
                }
            }

            // направление положения — 0,025 высоты площади сразу при построении («Размеры
            // шрифтов», 19.12.2026); смену размера окна ведёт UpdateGridMetrics
            CameraRowsBuilder.ApplyDirectionFonts(band.BandPanel, band.BandPanel, 0.025 * root.ActualHeight);

            var corner = bandButtons.Count > 0 ? bandButtons[bandButtons.Count - 1] : null;
            if (secondRow)
            {
                cameraMainButton = corner;
                if (cameraMainButton != null)
                {
                    cameraMainButton.ToolTip = "Положения основного ракурса";
                }
            }
            else
            {
                cameraViewsButton = corner;
                if (cameraViewsButton != null)
                {
                    cameraViewsButton.ToolTip = "Один или два ракурса эталона";
                }
            }
        }
        /// <summary>«Основной ›» (S146, T109zc2): возврат в основной ряд, число ракурсов не меняется.</summary>
        private void BackToCameraMainRow()
        {
            secondRowOpen = false; // титул ведёт сеттер secondRowOpen (T112z-e3-b-b)
            BuildCameraPositionRows();
            UpdateRecordStatusLine();
        }
        /// <summary>Выбор положения основного ряда и закрытие экрана на карточку записи (S146,
        /// T111f5d2d): прежнее тело кнопки, порядок прежний. Зовёт действие регистрации
        /// Camera.Pick через узел (MainWindow.Flow.Record.cs); мышь и жест ведёт таблица
        /// переходов. Продолжение выбора — подписка ViewCameraSelected окна (ViewsFeature).</summary>
        internal void PickCardViewAndClose(int number)
        {
            ViewCameraSelected?.Invoke(number); // выбор запоминает окно (S146)
            Show(PreGameScreen.Record); // выбор закрывает экран (S146)
        }

        // --- T111f8pg: члены перенесены сюда из PreGameChrome.cs по основному месту использования, текст без изменений ---
        /// <summary>Экран «Ракурс» (S146, T109lc): кнопки положений; ключ — номер положения 1-9.</summary>
        private readonly Dictionary<int, Button> cameraButtons = new Dictionary<int, Button>();
        /// <summary>Показан ряд второго ракурса на экране «Ракурс» (S146, T109zc2): положения
        /// второго вида и кнопка «Основной ›»; открывают «Второй ›» экрана «Ракурсы эталона»,
        /// закрывают «Основной ›» и «‹ Назад» (ведёт в основной ряд). Запись обновляет титул
        /// шапки одним местом (ревью T112z-e3-b, замечание 1): голос «один ракурс» закрывает
        /// ряд через сеттер (RecordCardState.SetViewsState), RebuildCamera титул не ведёт.</summary>
        private bool secondRowOpen
        {
            get => secondRowOpenField;
            set
            {
                if (secondRowOpenField == value)
                {
                    return;
                }

                secondRowOpenField = value;
                SetBreadcrumbs(); // титул «Второй ракурс»/«Ракурс» следует за рядом (ux-scene, замечание 9, T112z-e3-b)
            }
        }
        private bool secondRowOpenField;
        /// <summary>Страница экрана «Ракурс» (редакция 3, S146, T110y2): положения страницами
        /// по пять в полосе; первая при входе (Show).</summary>
        private int cameraPage;
        /// <summary>Кнопка «Основной ›» (S146, T109zc2): пятая колонка ряда 2 в ряду второго ракурса,
        /// возврат в основной ряд.</summary>
        private Button? cameraMainButton;
        /// <summary>Кнопка «Ракурсы ›» (S146, T109zc2): пятая колонка ряда 2 основного ряда,
        /// открывает экран «Ракурсы эталона».</summary>
        private Button? cameraViewsButton;
        /// <summary>Выбор положения на экране «Ракурс» (S146, T109lc): номер положения 1-9;
        /// выбор запоминает окно, экран закрывает панель сама.</summary>
        public event Action<int>? ViewCameraSelected;
    }
}
