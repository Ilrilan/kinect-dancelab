// T111f8sl16: меню паузы — подвид вида GameChrome
// (specs/player/architecture.md, задача T111f8 «Размеры файлов»): тёмная подложка,
// строка подсказки и полоса из четырёх кнопок «Продолжить», «Сначала», «Ракурс»,
// «К трекам» (S103, S148, редакция 3, T110y1). Построение (бывший кусок
// GameChrome.BuildOverlay) и раскладка от игровой площади (бывший
// GameChrome.UpdatePauseMenuLayout) — здесь; открытие и закрытие меню ведёт SetOpen (T111f8gc1).

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>Меню паузы (S103, dance-flow.md; раскладка S148 layout-gesture.md,
    /// редакция 3, T110y1): та же рамка снизу, что у экранов до трека — строка подсказки
    /// над полосой из четырёх кнопок «Продолжить», «Сначала», «Ракурс», «К трекам» по
    /// StripMath.Slots(4, W, H, false), под ними тёмная подложка. Кнопки — цели жестов
    /// на паузе (ореолы рисует слой жестов, S95), полосы HUD вне жестов; команду
    /// объявляет кнопка (T111f5d2p).</summary>
    internal sealed class PauseMenuBand
    {
        private readonly Button[] _pauseMenuButtons = new Button[4];
        private TextBlock _pauseMenuHint = null!;

        /// <summary>Меню паузы открыто (SetOpen, бывшее _pauseMenuRequested вида): экран
        /// положений прячет его планшет, закрытие экрана возвращает (T111f8gc1).</summary>
        private bool _pauseMenuRequested;

        /// <summary>Планшет меню паузы: корень целей жестов на паузе — открытие и
        /// закрытие ведёт вид (SetPauseMenu).</summary>
        public Grid Root { get; private set; } = null!;

        /// <summary>Строка подсказки меню паузы: текст ставит вид при открытии меню —
        /// тот же, что в строке подсказки главного меню.</summary>
        public TextBlock Hint => _pauseMenuHint;

        /// <summary>Кнопки меню в порядке «Продолжить», «Сначала», «Ракурс», «К трекам» —
        /// для безоконных тестов подвида.</summary>
        internal IReadOnlyList<Button> Buttons => _pauseMenuButtons;

        /// <summary>Меню паузы открыто — читают экраны ракурсов паузы и правило нижней полосы
        /// HUD (T111f8gc1).</summary>
        public bool MenuRequested => _pauseMenuRequested;

        /// <summary>Открыть или закрыть меню паузы (бывшее тело GameChrome.SetPauseMenu,
        /// T111f8gc1): запрошенное состояние помнится: экран положений прячет планшет меню,
        /// закрытие экрана возвращает (T109le). Обновление таблетки «Пауза» остаётся за видом,
        /// правило нижней полосы HUD зовётся через onChanged только при смене состояния.</summary>
        public void SetOpen(bool open, Action onChanged)
        {
            var changed = _pauseMenuRequested != open;
            _pauseMenuRequested = open;
            Root.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
            if (changed)
            {
                // нижняя полоса HUD меняется только при смене состояния меню (правка первого
                // контура T110y1b): окно зовёт SetPauseMenu(false) вне паузы при каждом
                // обновлении игры и не должен возвращать полосу, скрытую отладкой
                onChanged();
            }
        }

        /// <summary>Построение меню паузы (бывший кусок GameChrome.BuildOverlay).</summary>
        public FrameworkElement Build()
        {
            var pauseMenuGrid = new Grid
            {
                VerticalAlignment = VerticalAlignment.Bottom,
            };
            Root = pauseMenuGrid;
            for (var i = 0; i < 4; i++)
            {
                pauseMenuGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            }

            // тёмная подложка под строкой подсказки и полосой (S148): кадр игры над ней виден
            var pauseBackdrop = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(0xD9, 0x0A, 0x0E, 0x14)),
                Tag = BandItem.NoGestureTag, // подложка не цель жеста
            };
            Grid.SetRowSpan(pauseBackdrop, 4);
            pauseMenuGrid.Children.Add(pauseBackdrop);

            _pauseMenuHint = GameStyle.MakeText(string.Empty, 18, GameStyle.Solid(GameStyle.DimColor));
            _pauseMenuHint.VerticalAlignment = VerticalAlignment.Center;
            _pauseMenuHint.Tag = BandItem.NoGestureTag; // строка подсказки целей не даёт («Считалка»)
            // тёмная подложка строки подсказки (правка первого контура T110y3f): плашка цветом
            // панели (alpha 0xE6 ≈ 0,9) со скруглением плашек, шириной по строке текста с
            // полями 12 px; текст и его положение не меняются (строка 0, слева, отступ 16)
            var pauseHintPlate = GameStyle.MakePlate();
            pauseHintPlate.Padding = new Thickness(12, 0, 12, 0);
            pauseHintPlate.HorizontalAlignment = HorizontalAlignment.Left;
            pauseHintPlate.VerticalAlignment = VerticalAlignment.Center;
            pauseHintPlate.Margin = new Thickness(16, 0, 0, 0);
            pauseHintPlate.Tag = BandItem.NoGestureTag; // подложка целей не даёт
            pauseHintPlate.Child = _pauseMenuHint;
            Grid.SetRow(pauseHintPlate, 0);
            pauseMenuGrid.Children.Add(pauseHintPlate);

            var pauseMenuBand = new Grid();
            Grid.SetRow(pauseMenuBand, 2);
            pauseMenuGrid.Children.Add(pauseMenuBand);

            var pauseHandlers = new[]
            {
                (Text: "Продолжить", Kind: CommandKind.Resume, Target: (string?)null),
                (Text: "Сначала", Kind: CommandKind.Restart, Target: (string?)null),
                (Text: "Ракурс", Kind: CommandKind.Press, Target: Targets.PauseCameraScreen),
                (Text: "К трекам", Kind: CommandKind.ToTracks, Target: (string?)null),
            };
            for (var i = 0; i < pauseHandlers.Length; i++)
            {
                // кнопка полосы: тот же вид, что у кнопок экранов до трека (T110y1); размер ведёт
                // UpdatePauseMenuLayout по слотам StripMath.Slots(4, W, H, false). Команду объявляет
                // кнопка (T111f5d2p): Press несёт цель, Submit — только вид (T111f5d2p); мышь и
                // жест ведёт таблица переходов, своего обработчика нет
                var button = TargetButtons.MakeBandButton(
                    pauseHandlers[i].Text, 287.7, StripMath.BandHeightFrac * 780.0);
                button.Tag = BandItem.BandTargetTag; // цель жеста с ореолом по границам кнопки (S100, ревью T112z-e5-c)
                FlowDecl.SetKind(button, pauseHandlers[i].Kind);
                if (pauseHandlers[i].Target != null)
                {
                    FlowDecl.SetTarget(button, pauseHandlers[i].Target!);
                }

                _pauseMenuButtons[i] = button;
                pauseMenuBand.Children.Add(button);
            }

            pauseMenuGrid.Visibility = Visibility.Collapsed;
            return pauseMenuGrid;
        }

        /// <summary>Размеры меню паузы от игровой площади (S148 layout-gesture.md,
        /// редакция 3, T110y1; бывший GameChrome.UpdatePauseMenuLayout): строки —
        /// строка подсказки 0,033 H, зазор от полного размера зон (T112z-e5-b: ореол кнопки
        /// полосы выше кнопки на (0,25 − 0,164)/2 H, S96/S100, плюс запас 0,008 H — строка
        /// подсказки целиком выше ореолов полосы), полоса, нижнее поле; панель по нижнему
        /// краю; кнопки полосы по StripMath.Slots(4, W, H, false), высота кнопки
        /// BandHeightFrac · H, шрифт 0,028 H.</summary>
        public void Layout(double width, double height)
        {
            if (width <= 0 || height <= 0)
            {
                return; // окно ещё не передало размер
            }

            var root = Root;
            // зазор над полосой из одного места (S148, ревью T112z-e5-c): от полного размера
            // зон — строка подсказки целиком выше ореолов полосы (S96, снимок gesture-pause)
            var gap = StripMath.BandGapFrac;
            root.Height = (0.033 + gap + StripMath.BandHeightFrac + 0.062) * height;
            var rows = new[] { 0.033, gap, StripMath.BandHeightFrac, 0.062 };
            for (var i = 0; i < rows.Length && i < root.RowDefinitions.Count; i++)
            {
                root.RowDefinitions[i].Height = new GridLength(rows[i] * height);
            }

            _pauseMenuHint.FontSize = 0.023 * height;
            var slots = StripMath.Slots(4, width, height, false);
            var font = 0.028 * height;
            for (var i = 0; i < _pauseMenuButtons.Length && i < slots.Count; i++)
            {
                var button = _pauseMenuButtons[i];
                button.Width = slots[i].Width;
                button.Height = StripMath.BandHeightFrac * height;
                button.HorizontalAlignment = HorizontalAlignment.Left;
                button.VerticalAlignment = VerticalAlignment.Top;
                button.Margin = new Thickness(slots[i].X, 0, 0, 0);
                if (button.Content is TextBlock label)
                {
                    label.FontSize = font;
                }
            }
        }
    }
}
