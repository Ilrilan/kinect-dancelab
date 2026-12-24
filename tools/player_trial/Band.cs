// Полоса кнопок рамки экранов до трека (T110y1, «Считалка») — сущность подвида
// BandFrame (T111f8l, второй круг по решению ведущего: правило владельца о размерах
// файлов, specs/player/trial-architecture.md, T111f8): панель полосы, её кнопки и
// надписи, состояние последнего SetBand, поиск кнопки по надписи. Тела перенесены
// слово в слово из BandFrame.cs; корень с размерами площади и пересчёт метрик рамки —
// связи конструктора; очистка состояния — строки прежнего UseBandFrame (Clear).

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;

namespace PlayerTrial
{
    /// <summary>Полоса кнопок рамки (T110y1, «Считалка»; T111f8l, второй круг): панель,
    /// кнопки в порядке SetBand и их надписи, состояние последнего SetBand; поиск кнопки
    /// по надписи для свойств кнопок экранов сцены (T110y3b). Корень (размеры площади для
    /// слотов) и пересчёт метрик рамки (ApplyBandFrameMetrics) — связи конструктора.</summary>
    internal sealed class Band
    {
        private readonly RootGrid root;
        private readonly Action applyMetrics;

        /// <summary>Полоса кнопок новой рамки (T110y1, «Считалка»: 0,774-0,938 H): кнопки по
        /// StripMath.Slots; пустой полосы нет — строка свёрнута, поле содержания растянуто.</summary>
        private readonly Grid bandPanel = new Grid { Visibility = Visibility.Collapsed };

        /// <summary>Кнопки полосы в порядке SetBand (T110y1); пересчёт геометрии ведёт
        /// UpdateBandButtonsGeometry.</summary>
        private readonly List<Button> bandButtons = new List<Button>();

        /// <summary>Надписи кнопок полосы в порядке (T110y1); перестраивает SetBand.</summary>
        private readonly List<string> bandTitles = new List<string>();

        /// <summary>Элементы последнего SetBand (T110y1): пересборка полосы при смене размера
        /// окна ведёт UpdateGridMetrics.</summary>
        private BandItem[] bandItems = Array.Empty<BandItem>();

        /// <summary>Листаемая ли полоса последнего SetBand (T110y1): поля 0,113 H под индикатор.</summary>
        private bool bandPaged;

        public Band(RootGrid root, Action applyMetrics)
        {
            this.root = root;
            this.applyMetrics = applyMetrics;
        }

        /// <summary>Полоса кнопок новой рамки: панель и её кнопки — рамка и партиалы вида
        /// читают напрямую (T111f8l).</summary>
        internal Grid BandPanel => bandPanel;

        internal List<Button> BandButtons => bandButtons;

        /// <summary>Надписи кнопок полосы в порядке (T110y1); полосы нет — пусто.</summary>
        internal IReadOnlyList<string> BandTitles => bandTitles;

        /// <summary>Число кнопок полосы (T110y1).</summary>
        internal int BandCount => bandTitles.Count;

        /// <summary>Листаемая ли полоса последнего SetBand (T110y1): поля 0,113 H под индикатор.</summary>
        internal bool IsPaged => bandPaged;

        /// <summary>Очистка состояния полосы (T111f8l): строки прежнего UseBandFrame — рамка
        /// зовёт при уходе с рамки: полоса не просвечивает сквозь панель входа (T110y1b).</summary>
        internal void Clear()
        {
            bandItems = Array.Empty<BandItem>();
            bandTitles.Clear();
            bandButtons.Clear();
            bandPanel.Children.Clear();
            bandPanel.Visibility = Visibility.Collapsed;
        }

        /// <summary>Кнопка полосы по надписи из последнего SetBand; нет — null (T110y3b):
        /// свойства кнопок экранов сцены для проверок регрессии.</summary>
        internal Button? FindBandButton(string title)
        {
            for (var i = 0; i < bandButtons.Count && i < bandTitles.Count; i++)
            {
                if (bandTitles[i] == title)
                {
                    return bandButtons[i];
                }
            }

            return null;
        }

        /// <summary>
        /// Полоса кнопок (T110y1, контракт «Окно»): слоты по StripMath.Slots(count, W, H, paged),
        /// кнопки вид вида MakeTargetButton; пустая надпись кнопку не создаёт, целей-кнопок полоса
        /// помечает Tag «band-target», прочие — «no-gesture». Кнопка с командой (T111f5d2b) получает
        /// FlowDecl.SetKind и FlowDecl.SetTarget без обработчика Click и Gesture.SetAction — мышь и
        /// жест ведёт таблица переходов; кнопка с действием — как раньше. Полоса без кнопок не рисуется.
        /// </summary>
        internal void SetBand(bool paged, params BandItem[] items)
        {
            bandPaged = paged;
            bandItems = items ?? Array.Empty<BandItem>();
            bandTitles.Clear();
            bandButtons.Clear();
            bandPanel.Children.Clear();
            var visible = new List<BandItem>();
            foreach (var item in bandItems)
            {
                // кнопка без надписи строится, если у неё своё содержимое (пятна «Цвета»,
                // S147, T110y2); пустая надпись без содержимого слот не занимает
                if (!string.IsNullOrEmpty(item.Text) || item.View != null)
                {
                    visible.Add(item);
                }
            }

            if (visible.Count == 0)
            {
                bandPanel.Visibility = Visibility.Collapsed;
                applyMetrics(); // строка 3 свёрнута, содержание растянуто
                return;
            }

            var width = root.ActualWidth;
            var height = root.ActualHeight;
            IReadOnlyList<Zone>? slots = width > 0 && height > 0
                ? StripMath.Slots(visible.Count, width, height, paged)
                : null;
            for (var i = 0; i < visible.Count; i++)
            {
                var item = visible[i];
                var slotWidth = slots != null ? slots[i].Width : StripMath.BandHeightFrac * Math.Max(1.0, height);
                var button = TargetButtons.MakeBandButton(item.Text, slotWidth, StripMath.BandHeightFrac * Math.Max(1.0, height), item.View);
                button.Tag = item.IsTarget ? "band-target" : "no-gesture";
                if (item.Kind is CommandKind kind)
                {
                    // кнопка с командой (T111f5d2b): мышь и жест ведёт таблица переходов по
                    // объявленным FlowDecl виду и цели; своего обработчика нет — иначе действие
                    // выполнилось бы дважды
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
                bandTitles.Add(item.Text);
                bandButtons.Add(button);
                bandPanel.Children.Add(button);
            }

            bandPanel.Visibility = Visibility.Visible;
            applyMetrics(); // строка 3 развёрнута, содержание поджато, геометрия по слотам
        }

        /// <summary>Полоса из готовых кнопок (T110y3a, обучение): «Пропустить» и «Нажмите
        /// жестом» уже построены в конструкторе и держатся ссылками окна и проверками жестов,
        /// поэтому их нельзя пересоздавать, как делает SetBand; размещение тех же кнопок по
        /// слотам StripMath.Slots ведёт этот метод — та же полоса, без пересоздания.</summary>
        internal void SetBandButtons(params Button[] buttons)
        {
            bandPaged = false;
            bandItems = Array.Empty<BandItem>();
            bandTitles.Clear();
            bandButtons.Clear();
            bandPanel.Children.Clear();
            var width = root.ActualWidth;
            var height = root.ActualHeight;
            IReadOnlyList<Zone>? slots = width > 0 && height > 0 && buttons.Length > 0
                ? StripMath.Slots(buttons.Length, width, height, false)
                : null;
            foreach (var button in buttons)
            {
                TargetButtons.DetachFromParent(button); // ряд 2 прежней рамки, если был (правило перевоза)
                button.Tag = "band-target";
                button.Width = slots != null ? slots[bandButtons.Count].Width : StripMath.BandHeightFrac * Math.Max(1.0, height);
                button.Height = StripMath.BandHeightFrac * Math.Max(1.0, height);
                button.HorizontalAlignment = HorizontalAlignment.Left;
                button.VerticalAlignment = VerticalAlignment.Top;
                button.Margin = slots != null ? new Thickness(slots[bandButtons.Count].X, 0, 0, 0) : new Thickness(0);
                bandTitles.Add(button.Content is TextBlock label ? label.Text : string.Empty);
                bandButtons.Add(button);
                bandPanel.Children.Add(button);
            }

            bandPanel.Visibility = Visibility.Visible;
            applyMetrics();
        }
    }
}
