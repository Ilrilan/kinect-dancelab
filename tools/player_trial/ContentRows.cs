// Ряды содержания рамки экранов до трека (S145, T110y2, T110y3a) — сущность подвида
// BandFrame (T111f8l, второй круг по решению ведущего: правило владельца о размерах
// файлов, specs/player/trial-architecture.md, T111f8): ряд целей над карточкой записи
// (SetContentRow, PlaceContentRowItems) и ряд карточек (PlaceCardsRow) в поле содержания,
// состояние рядов и их очистка. Тела перенесены слово в слово из BandFrame.cs; корень,
// поле содержания, высота раскладки рамки и признак «полоса видна» — связи конструктора;
// очистка состояния — строки прежнего UseBandFrame (Clear).

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;

namespace PlayerTrial
{
    /// <summary>Ряды содержания рамки (S145, T110y2, T110y3a; T111f8l, второй круг): ряд
    /// целей над карточкой записи (кнопки, подпись-не-цель, пустые слоты) и ряд карточек
    /// «Записей», «Истории» и «Что потренировать» — по слотам StripMath.Row в поле
    /// содержания. Корень, поле содержания, высота раскладки рамки (LayoutHeight) и
    /// признак «полоса видна» (верх ряда карточек ниже шапки) — связи конструктора.</summary>
    internal sealed class ContentRows
    {
        private readonly RootGrid root;
        private readonly Panel contentPanel;
        private readonly Func<double> layoutHeight;
        private readonly Func<bool> bandVisible;

        /// <summary>Ряд целей над карточкой записи (S145, T110y2): кнопки «Один», «Вдвоём»,
        /// «‹»/«›» исполнений; слоты StripMath.Row(5), высота кнопки 0,164 H, по центру ряда
        /// карточек; геометрию ведёт UpdateContentRowGeometry.</summary>
        private readonly List<Button> contentRowButtons = new List<Button>();

        /// <summary>Элементы ряда содержания в порядке слотов (кнопки, подпись-не-цель,
        /// пустые слоты — null); пересборка геометрии при смене размера окна.</summary>
        private readonly List<FrameworkElement?> contentRowElements = new List<FrameworkElement?>();

        /// <summary>Элементы ряда содержания из последнего SetContentRow: пересборка геометрии
        /// при смене размера окна.</summary>
        private BandItem[] contentRowItems = Array.Empty<BandItem>();

        /// <summary>Подпись «Исполнение N из M» ряда карточки записи (S145): не цель жеста.</summary>
        private TextBlock? contentRowLabel;

        /// <summary>Карточки ряда содержания (T110y3a): «Записи», «История», «Что потренировать»;
        /// слоты StripMath.Row(5, W, H, cardsRowPaged); пересборка геометрии при смене размера
        /// окна ведёт UpdateCardsRowGeometry.</summary>
        private readonly List<FrameworkElement> cardsRowElements = new List<FrameworkElement>();

        /// <summary>Листается ли ряд карточек из последнего PlaceCardsRow (T110y3a): страницы
        /// по пять, поля 0,113 H под индикатор; одной странице хватает 0,062 H.</summary>
        private bool cardsRowPaged;

        public ContentRows(RootGrid root, Panel contentPanel, Func<double> layoutHeight, Func<bool> bandVisible)
        {
            this.root = root;
            this.contentPanel = contentPanel;
            this.layoutHeight = layoutHeight;
            this.bandVisible = bandVisible;
        }

        /// <summary>Ряд целей над карточкой записи: кнопки и элементы ряда — рамка и партиалы
        /// вида читают напрямую (T111f8l).</summary>
        internal List<Button> ContentRowButtons => contentRowButtons;

        internal List<FrameworkElement?> ContentRowElements => contentRowElements;

        internal TextBlock? ContentRowLabel { get => contentRowLabel; set => contentRowLabel = value; }

        /// <summary>Карточки ряда содержания (T110y3a) — рамка и партиалы вида читают напрямую.</summary>
        internal List<FrameworkElement> CardsRowElements => cardsRowElements;

        /// <summary>Листается ли ряд карточек из последнего PlaceCardsRow (T110y3a): по нему
        /// геометрия рамки строит слоты ряда карточек (T111f8l).</summary>
        internal bool CardsRowPaged => cardsRowPaged;

        /// <summary>Очистка рядов содержания (T111f8l): строки прежнего UseBandFrame — рамка
        /// зовёт при уходе с рамки: ряды не просвечивают сквозь панель входа (T110y1b).</summary>
        internal void Clear()
        {
            contentRowElements.Clear();
            contentRowButtons.Clear();
            contentRowLabel = null;
            cardsRowElements.Clear();
        }

        /// <summary>
        /// Ряд целей в поле содержания над карточкой записи (S145, T110y2): слоты
        /// StripMath.Row(5, W, H, false); кнопка ряда высотой 0,164 H (не высота карточки ряда),
        /// по центру вертикали ряда карточек (0,295-0,603 H); Tag «band-target», пустая надпись
        /// слот пропускает; подпись-не-цель (View без действия) стоит в своём слоте.
        /// </summary>
        internal void SetContentRow(params BandItem[] items)
        {
            foreach (var element in contentRowElements)
            {
                if (element != null)
                {
                    contentPanel.Children.Remove(element);
                }
            }

            contentRowElements.Clear();
            contentRowButtons.Clear(); // повторный вызов без перестройки не копит кнопки (T110y2f)
            contentRowLabel = null;
            contentRowItems = items ?? Array.Empty<BandItem>();
            PlaceContentRowItems();
        }

        /// <summary>Раскладка ряда содержания (S145, T110y2; правка T110y2f — ряд над карточкой):
        /// слоты StripMath.Row(5), ширины и X от слота, высота 0,164 H; верх зоны жеста ряда
        /// (0,25 H по центру кнопки) — верх ряда карточек по «Считалке» 0,295 H, поэтому верх
        /// кнопок 0,338 H, низ 0,502 H (0,184 H внутри поля содержания 0,154-0,733 H). Зовут
        /// SetContentRow и ApplyBandFrameMetrics.</summary>
        internal void PlaceContentRowItems()
        {
            var width = root.ActualWidth;
            var height = layoutHeight(); // высота раскладки рамки (T111f8l)
            // до первой разметки окна площадь нулевая: элементы ряда создаются с запасной
            // геометрией одной кнопки, точные слоты ведёт UpdateContentRowGeometry (T110y2)
            var slots = width > 0
                ? StripMath.Row(5, width, height, false)
                : TargetButtons.RepeatSlot(StripMath.BandHeightFrac * height);
            var buttonHeight = StripMath.BandHeightFrac * height;
            // центр кнопок: верх зоны ряда — верх ряда карточек по «Считалке», зазор до плашек
            // шапки как у прежнего ряда карточек; 0,125 — полвысоты зоны 0,25 H (MinZoneFrac/2)
            var rowCenter = (StripMath.RowTopFrac + 0.125 - 0.154) * height;
            var font = 0.028 * height;
            var slotIndex = 0;
            foreach (var item in contentRowItems)
            {
                if (slotIndex >= slots.Count)
                {
                    break;
                }

                var slot = slots[slotIndex];
                slotIndex++;
                if (item.View is TextBlock label)
                {
                    // подпись-не-цель («Исполнение N из M», S145): TextBlock в слоте ряда
                    label.FontSize = font;
                    label.Width = slot.Width;
                    label.Height = buttonHeight;
                    label.TextAlignment = TextAlignment.Center;
                    label.Margin = new Thickness(slot.X, rowCenter - buttonHeight / 2.0, 0, 0);
                    label.VerticalAlignment = VerticalAlignment.Top;
                    label.HorizontalAlignment = HorizontalAlignment.Left;
                    contentPanel.Children.Add(label);
                    contentRowElements.Add(label);
                    contentRowLabel = label;
                    continue;
                }

                if (string.IsNullOrEmpty(item.Text) && item.View == null)
                {
                    contentRowElements.Add(null); // пустой слот: места держит, элемента нет (S145)
                    continue;
                }

                var button = TargetButtons.MakeBandButton(item.Text, slot.Width, buttonHeight, item.View);
                button.Tag = item.IsTarget ? "band-target" : "no-gesture";
                if (item.Kind is CommandKind kind)
                {
                    // кнопка с командой (T111f5d2d): мышь и жест ведёт таблица переходов по
                    // объявленным FlowDecl виду и цели; своего обработчика нет — иначе действие
                    // выполнилось бы дважды (образец: Band.SetBand, T111f5d2b;
                    // PauseBandLayout.PlacePauseBand, T111f5d2p)
                    FlowDecl.SetKind(button, kind);
                    FlowDecl.SetTarget(button, item.Target!); // конструктор команды несёт цель
                }
                else
                {
                    var click = item.Click;
                    if (click != null)
                    {
                        button.Click += (s, e) => click();
                        Gesture.SetAction(button, click); // клик мышью и жест зовут одно действие (S74)
                    }
                }

                TargetButtons.MarkTargetSelected(button, item.Selected);
                button.Margin = new Thickness(slot.X, rowCenter - buttonHeight / 2.0, 0, 0);
                contentPanel.Children.Add(button);
                contentRowElements.Add(button);
                contentRowButtons.Add(button);
            }
        }

        /// <summary>Ряд карточек в поле содержания (T110y3a, «Записи», «История», «Что
        /// потренировать»): слоты StripMath.Row(5, W, H, paged), верх ряда 0,295 H и высота
        /// 0,308 H по «Считалке»; paged — страницы по пять с листанием у края (поля 0,113 H
        /// под индикатор), одной странице хватает полей 0,062 H. Поле содержания стоит в
        /// строке 0: с полосой его верх 0,154 H, без полосы — 0, поэтому вертикальный отступ
        /// карточки в поле различается. Геометрию при смене размера ведёт
        /// UpdateCardsRowGeometry.</summary>
        internal void PlaceCardsRow(IReadOnlyList<FrameworkElement> cards, bool paged)
        {
            foreach (var element in cardsRowElements)
            {
                if (element != null)
                {
                    contentPanel.Children.Remove(element);
                }
            }

            cardsRowElements.Clear();
            cardsRowPaged = paged;
            var width = root.ActualWidth;
            var height = layoutHeight(); // высота раскладки рамки (T111f8l)
            // до первой разметки окна площадь нулевая: карточки создаются с запасной
            // геометрией, точные слоты ведёт UpdateCardsRowGeometry (T110y2)
            var slots = width > 0
                ? StripMath.Row(5, width, height, paged)
                : TargetButtons.RepeatSlot(StripMath.BandHeightFrac * height);
            var topOffset = bandVisible() ? 0.154 * height : 0.0; // с полосой верх поля ниже шапки (T111f8l)
            var rowHeight = StripMath.RowHeightFrac * height;
            for (var i = 0; i < cards.Count && i < slots.Count; i++)
            {
                var card = cards[i];
                TargetButtons.DetachFromParent(card); // карточка прежнего экрана, если была (правило перевоза)
                card.Tag = "band-target"; // зона ряда — BuildStrip, как у полосы (T110y1)
                card.Width = slots[i].Width;
                card.Height = rowHeight;
                card.HorizontalAlignment = HorizontalAlignment.Left;
                card.VerticalAlignment = VerticalAlignment.Top;
                card.Margin = new Thickness(slots[i].X, StripMath.RowTopFrac * height - topOffset, 0, 0);
                contentPanel.Children.Add(card);
                cardsRowElements.Add(card);
            }
        }
    }
}
