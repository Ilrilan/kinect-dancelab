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
    using System.Linq;
    using System.Windows;
    using System.Windows.Controls;
    using DanceLab.Core.Flow;

    /// <summary>Часть класса GameChrome: кнопка «Нет» верхней полосы HUD (S155, T155b).</summary>
    internal sealed partial class GameChrome
    {
        /// <summary>Кнопка «Нет» шапки игрового экрана (S155, T155b).</summary>
        private Button _noButton = null!;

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
            // плашка сцены уходит за правый край ореола «Нет» (T112z-e5-b, снимок gesture-pause):
            // зона «Нет» — 0,25 H на центре кнопки (S96, GestureTargetsMath.MinZoneFrac), правый
            // край на 0,125 H правее центра, и на ширину окна 1265×713 доходил до x=153, накрывая
            // плашку сцены с x=125. Отступ плашки = центр кнопки + 0,125 H + зазор 8 px минус
            // колонка «Нет» (96 px, отступ справа 12 px); высота окна меняется — пересчёт на
            // SizeChanged. Только игровая шапка (пауза); шапки до игры ведёт NoButtonPlacement
            var scenePlate = top.Children.Count > 0 ? top.Children[0] as Border : null; // плашка сцены — первый ребёнок BuildTop
            if (scenePlate != null)
            {
                void PlacePlate(double height) => scenePlate.Margin = new Thickness(
                    Math.Max(12.0, 48.0 + 0.25 * height / 2.0 + 8.0 - 96.0 - 12.0), 0, 0, 0);
                top.Loaded += (s, e) =>
                {
                    var window = Window.GetWindow(top);
                    if (window != null)
                    {
                        window.SizeChanged += (s2, e2) => PlacePlate(e2.NewSize.Height);
                        PlacePlate(window.ActualHeight);
                    }
                };
            }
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
        }
    }
}
