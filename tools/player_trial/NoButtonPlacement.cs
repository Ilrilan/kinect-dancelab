// NoButtonPlacement.cs — первичная укладка кнопки «Нет» в шапке. Вынесено из
// PreGameChrome.SetBreadcrumbs (T111f8sl27, specs/player/trial-architecture.md): код перенесён
// слово в слово, пересчёт отступов плашек передаётся параметром-делегатом.

using System;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>
    /// Первичная укладка кнопки «Нет» в шапке (S155, T155): место слева сверху, содержание,
    /// команда Cancel и привязки пересчёта отступов плашек (T111f8sl27). Видимость кнопки
    /// по экрану остаётся в PreGameChrome.SetBreadcrumbs.
    /// </summary>
    internal static class NoButtonPlacement
    {
        /// <summary>Ставит кнопку «Нет» в шапку один раз: пересчёт отступов плашек идёт при
        /// смене размера кнопки «Нет» и разметке «‹ Назад»; признак привязки — у хозяина.</summary>
        internal static void PlaceOnce(
            Button noButton,
            Button backButton,
            Panel header,
            ref bool layoutHooked,
            Action updatePlateOffsets)
        {
            noButton.HorizontalAlignment = HorizontalAlignment.Left;
            noButton.VerticalAlignment = VerticalAlignment.Top;
            noButton.Margin = new Thickness(8, 4, 0, 0);
            noButton.Content = GameStyle.MakeText("Нет", 15, GameStyle.Solid(GameStyle.TextColor));
            FlowDecl.SetKind(noButton, CommandKind.Cancel);
            noButton.SizeChanged += (s, e) => updatePlateOffsets(); // «‹ Назад» уходит правее (T109lb2)
            // доводка отступа «‹ Назад» в правой группе: промежуточные кнопки меняют
            // ширину после разметки, SizeChanged от смены отступа не приходит (S155)
            if (!layoutHooked)
            {
                layoutHooked = true;
                backButton.LayoutUpdated += (s, e) => updatePlateOffsets();
            }

            header.Children.Add(noButton);
        }
    }
}
