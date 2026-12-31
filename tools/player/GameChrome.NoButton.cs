// T155 (дополнение ведущего): кнопка «Нет» шапки игрового экрана — только там, где
// покачивание что-то делает: пауза без отсчёта, включая открытые с паузы экраны положений
// и «Ракурсы эталона» (ветки LegacyShake: PauseViewsOpen, PauseCameraOpen, paused &&
// !finalShown). На итоговой карточке покачивание ничего не делает — кнопки нет.
// Та же команда Cancel, что у покачивания и кнопки «Нет» на экранах до игры; нажатие
// идёт через PointerInput и таблицу переходов (своя подписка Click не нужна). Видимость —
// из таблицы (PlayNoButtonShown) и состояния паузы: на ходу танца кнопки нет.
// Кнопка — цель жеста (Tag не помечен). Кнопка и её раскладка живут здесь; общий файл
// GameChrome.cs получает только две вставки-вызова (BuildTop и UpdatePausePill).

namespace DanceLab.Player
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Windows;
    using System.Windows.Controls;
    using DanceLab.Core.Flow;
    using DanceLab.Core.Gestures;

    /// <summary>Часть класса GameChrome: кнопка «Нет» верхней полосы HUD (S155, T155b).</summary>
    internal sealed partial class GameChrome
    {
        /// <summary>Кнопка «Нет» шапки игрового экрана (S155, T155b).</summary>
        private Button _noButton = null!;

        /// <summary>Плашка сцены шапки (T112z-e5-c): первый ребёнок BuildTop — плашка
        /// названия трека (TopBand.Build); поле ставит PlaceScenePlate.</summary>
        private Border? _scenePlate;

        /// <summary>Окно с подпиской SizeChanged (ревью T112z-e5-c): без полей повторный
        /// Loaded копил бы подписки.</summary>
        private Window? _scenePlateWindow;
        private SizeChangedEventHandler? _scenePlateSizeChanged;

        /// <summary>Кнопка «Нет» для проверок (S155): видимость, команда, нажатие.</summary>
        internal Button NoButton => _noButton;

        /// <summary>Видна ли «Нет» на ступени Play (S155): хоть у одного шага ступени Play в
        /// PlayerFlow.Table есть строка Cancel — тот же источник списка, что на экранах до
        /// игры, без второго ручного списка (корня у ступени Play больше нет, T111f3b0).</summary>
        internal static bool PlayNoButtonShown()
        {
            return PlaySteps.All.Any(step =>
                PlayerFlow.Table.TryGetValue(PlaySteps.State(step), out var row)
                && row.ContainsKey(new FlowKey(CommandKind.Cancel, null)));
        }

        /// <summary>Кнопка «Нет» в шапке (S155, T155b): первое место слева, новой колонкой 0 —
        /// существующие элементы шапки (название, оценка, «К трекам», отладка) сдвигаются на
        /// одну колонку вправо; колонка auto схлопывается, когда кнопка скрыта. Кнопка — цель
        /// жеста (Tag не помечен); команда Cancel ведёт таблица. Зовёт BuildTop.</summary>
        private void AttachNoButton(Grid top)
        {
            top.ColumnDefinitions.Insert(0, new ColumnDefinition { Width = GridLength.Auto });
            foreach (var child in top.Children.Cast<UIElement>().ToList())
            {
                Grid.SetColumn(child, Grid.GetColumn(child) + 1);
            }

            _noButton = GameButtons.MakeSecondaryButton("Нет", 96);
            _noButton.VerticalAlignment = VerticalAlignment.Center;
            _noButton.Margin = new Thickness(0, 0, 12, 0);
            _noButton.ToolTip = "Нет (пауза и итоги): как покачивание головой";
            Grid.SetColumn(_noButton, 0);
            FlowDecl.SetKind(_noButton, CommandKind.Cancel);
            _noButton.Visibility = Visibility.Collapsed; // видимость ведёт UpdateNoButton (S155)
            top.Children.Add(_noButton);
            // плашка сцены — первый ребёнок BuildTop (TopBand.Build ставит плашку названия
            // трека первой; ревью T112z-e5-c, подтверждено); отступ ведёт PlaceScenePlate,
            // пересчёт при смене размера окна — одна подписка на Loaded (ревью T112z-e5-c).
            // Только игровая шапка (пауза); шапки до игры ведёт NoButtonPlacement
            _scenePlate = top.Children.Count > 0 ? top.Children[0] as Border : null;
            if (_scenePlate != null)
            {
                top.Loaded += OnTopLoaded;
            }
        }

        /// <summary>Подписка на смену размера окна для плашки сцены (ревью T112z-e5-c):
        /// прежнее окно отписывается — повторный Loaded подписку не копит.</summary>
        private void OnTopLoaded(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow((DependencyObject)sender);
            if (window == null)
            {
                return;
            }

            if (_scenePlateWindow != null && _scenePlateSizeChanged != null)
            {
                _scenePlateWindow.SizeChanged -= _scenePlateSizeChanged;
            }

            _scenePlateWindow = window;
            _scenePlateSizeChanged = (s2, e2) => PlaceScenePlate(e2.NewSize.Width, e2.NewSize.Height);
            window.SizeChanged += _scenePlateSizeChanged;
            PlaceScenePlate(window.ActualWidth, window.ActualHeight);
        }

        /// <summary>Отступ плашки сцены (T112z-e5-b, ревью T112z-e5-c и T112z-e5-d): правый
        /// край ореола «Нет» из HaloLayout.Build (зона 0,25 H на центре кнопки, S96) плюс
        /// зазор 8 px, минус колонка «Нет» перед плашкой — всё в одной системе координат.
        /// Границы «Нет» — из раскладки шапки (поле TopBand, кнопка GameButtons), не со
        /// снимка; минимум 12 px.</summary>
        private void PlaceScenePlate(double width, double height)
        {
            var plate = _scenePlate;
            if (plate == null || _scenePlateWindow == null || _noButton.Parent is not FrameworkElement header)
            {
                return;
            }

            var bounds = new Rect(
                header.Margin.Left,
                header.Margin.Top + (header.Height - _noButton.Height) / 2.0,
                _noButton.Width,
                _noButton.Height);
            var column = _noButton.Width + _noButton.Margin.Right; // колонка «Нет» перед плашкой
            plate.Margin = ScenePlateMargin(
                width, height, bounds, _noButton, column, header.Margin.Left,
                _noButton.Visibility == Visibility.Visible);
        }

        /// <summary>Поле плашки сцены (S96, ревью T112z-e5-c): край ореола «Нет» из
        /// HaloLayout.Build плюс 8 px минус колонка «Нет» — в координатах шапки (правка
        /// T112z-e5-d): ореол строится в координатах окна, поле плашки отсчитывается от
        /// края шапки, поэтому поле шапки вычитается. Кнопка «Нет» скрыта — поле
        /// прежнее (умолчание): на ходу танца плашка не двигается (S155).</summary>
        internal static Thickness ScenePlateMargin(
            double windowWidth, double height, Rect noButtonBounds, FrameworkElement noButtonElement,
            double plateColumnWidth, double headerLeft, bool noButtonVisible)
        {
            if (!noButtonVisible)
            {
                return default;
            }

            var targets = new List<GestureTarget> { new GestureTarget(noButtonElement, noButtonBounds) };
            var haloRight = HaloLayout.Build(targets, windowWidth, height)[0].Right;
            return new Thickness(Math.Max(12.0, haloRight - headerLeft + 8.0 - plateColumnWidth), 0, 0, 0);
        }

        /// <summary>Видимость «Нет» (S155, T155b): пауза без отсчёта — включая открытые с
        /// паузы экраны положений и «Ракурсы эталона» (там покачивание действует), — и у
        /// состояния Play есть строка Cancel в таблице. Итоговая карточка прячет кнопку даже
        /// при активной паузе (ветка LegacyShake требует paused && !finalShown — на итогах
        /// покачивание ничего не делает); на ходу танца кнопки тоже нет. Зовёт UpdatePausePill
        /// (общий файл) — она вызывается при всех сменах паузы и итогов.</summary>
        private void UpdateNoButton()
        {
            var onPause = pausePill.Paused && _countdown.Visibility != Visibility.Visible
                && _finalCard.Visibility != Visibility.Visible;
            _noButton.Visibility = PlayNoButtonShown() && onPause
                ? Visibility.Visible
                : Visibility.Collapsed;
            if (_scenePlateWindow != null)
            {
                // отступ плашки только при видимой «Нет» (ревью T112z-e5-c): на ходу танца
                // плашка возвращается на прежнее место
                PlaceScenePlate(_scenePlateWindow.ActualWidth, _scenePlateWindow.ActualHeight);
            }
        }
    }
}
