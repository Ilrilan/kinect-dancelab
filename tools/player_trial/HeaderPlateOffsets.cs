// HeaderPlateOffsets.cs — раскладка плашек шапки PreGameChrome: отступы плашек от боковых краёв
// окна, перенос «‹ Назад» между левой частью шапки и правой группой, ширина промежуточных кнопок
// (S155, T155a, T109lb2, specs/player/trial-layout-gesture.md). Вынесено из PreGameChrome.Header.cs
// (T111f8sl12): чистый перенос кода без изменения поведения.

using System;
using System.Windows;
using System.Windows.Controls;

namespace PlayerTrial
{
    /// <summary>
    /// Раскладка плашек шапки PreGameChrome (specs/player/trial-layout-gesture.md, T109lb2, S155):
    /// отступы плашек от боковых краёв окна и перенос «‹ Назад» при видимой «Нет». Вынесено из
    /// PreGameChrome.Header.cs (T111f8sl12) без изменения поведения.
    /// </summary>
    internal static class HeaderPlateOffsets
    {
        /// <summary>Сдвиг плашек шапки от боковых краёв (T109lb2, «Считалка»
        /// specs/player/trial-layout-gesture.md): центр зоны плашки не ближе 0,125 высоты окна
        /// к боковому краю (зона строится центрированием на кнопке, ширина 0,25 H), поэтому
        /// отступ плашки от края — 0,125 высоты окна минус половина ширины плашки, но не
        /// меньше прежнего. Кнопка «Нет» (S155, T155) стоит в левом верхнем углу (отступ 8):
        /// место делегировано владельцу («Где именно, продумай сам»), правило плашек к ней
        /// не применяется — её правило задано спекой (первое место слева). На экранах, где
        /// показаны и «Нет», и «‹ Назад», «‹ Назад» переезжает в правую группу, левее всех
        /// её кнопок, с отступом, разводящим зоны «‹ Назад» и профиля на 0,25 H + 0,10 H:
        /// правило ширины зон выполняется. Без «Нет» «‹ Назад» стоит слева, как теперь.
        /// Справа плашку от края отделяет правый ряд (прежний отступ ряда 16, правее плашки
        /// кнопка отладки 40 + 12). Обрезка зон верхним краем окна остаётся: плашки прижаты
        /// к верху шапки. Ширины плашек зависят от содержимого, поэтому пересчёт также
        /// ведут SizeChanged самих кнопок.</summary>
        public static void Apply(FrameworkElement root, Button noButton, Button backButton, Button profileButton, Button headerGearButton, Panel headerRightPanel, Panel header)
        {
            if (root.ActualHeight <= 0 || headerGearButton == null)
            {
                return; // окно ещё не разметлено или шапка не собрана
            }

            var minCenter = 0.125 * root.ActualHeight;
            noButton.Margin = new Thickness(8.0, 4, 0, 0); // «Нет» — в левом верхнем углу (S155, T155)
            var gearStack = headerGearButton.ActualWidth + headerGearButton.Margin.Left;
            if (noButton.Visibility == Visibility.Visible)
            {
                // «‹ Назад» — в правой группе, левее всех её кнопок (S155, дополнение T155a):
                // зоны «‹ Назад» и профиля разводятся на 0,25 H (зона) + 0,10 H (зазор) между
                // центрами, чтобы обе зоны были полными без сжатия. Разводит правое поле
                // «‹ Назад»: группа прижата вправо, левое поле первого ребёнка ширину между
                // кнопками не меняет. Пересчёт на каждом layout: промежуточные кнопки (голос,
                // индикатор) меняют ширину; формула точная, значения стабилизируются
                MoveBackToRightGroup(headerRightPanel, backButton);
                var zoneSpan = (0.25 * root.ActualHeight) + (0.10 * root.ActualHeight);
                var mid = MidWidthBetweenBackAndProfile(headerRightPanel, backButton, profileButton);
                var backRightMargin = Math.Max(12.0,
                    zoneSpan - (backButton.ActualWidth / 2.0) - (profileButton.ActualWidth / 2.0) - mid);
                if (Math.Abs(backButton.Margin.Right - backRightMargin) > 1.0)
                {
                    backButton.Margin = new Thickness(0, 0, backRightMargin, 0);
                }

                var rightMargin = Math.Max(minCenter - profileButton.ActualWidth / 2.0 - gearStack, 16.0);
                headerRightPanel.Margin = new Thickness(0, 4, rightMargin, 0);
                return;
            }

            MoveBackToLeft(header, backButton);
            var backOffset = Math.Max(minCenter - backButton.ActualWidth / 2.0, 8.0);
            backButton.Margin = new Thickness(backOffset, 4, 0, 0);
            // правее плашки профиля кнопка отладки (40 + 12): панель отодвигается, только
            // когда половине зоны плашки не хватает прежнего отступа ряда
            var rightMarginDefault = Math.Max(minCenter - profileButton.ActualWidth / 2.0 - gearStack, 16.0);
            headerRightPanel.Margin = new Thickness(0, 4, rightMarginDefault, 0);
        }

        /// <summary>«‹ Назад» переезжает в правую группу шапки, первым её ребёнком (левее
        /// голоса, звука обучения и плашки профиля); элемент уже там — ничего не делает.</summary>
        private static void MoveBackToRightGroup(Panel headerRightPanel, Button backButton)
        {
            if (ReferenceEquals(backButton.Parent, headerRightPanel))
            {
                return;
            }

            (backButton.Parent as Panel)?.Children.Remove(backButton);
            backButton.HorizontalAlignment = HorizontalAlignment.Left;
            headerRightPanel.Children.Insert(0, backButton); // левее всех кнопок группы (S155)
        }

        /// <summary>«‹ Назад» возвращается в шапку слева (экраны без «Нет»); элемент уже
        /// там — ничего не делает. В сетке шапки порядок детей на позицию не влияет.</summary>
        private static void MoveBackToLeft(Panel header, Button backButton)
        {
            if (ReferenceEquals(backButton.Parent, header))
            {
                return;
            }

            (backButton.Parent as Panel)?.Children.Remove(backButton);
            backButton.HorizontalAlignment = HorizontalAlignment.Left;
            backButton.Margin = new Thickness(8.0, 4, 0, 0); // прежний отступ, точный ставит Apply
            header.Children.Add(backButton);
        }

        /// <summary>Сумма ширин и горизонтальных полей детей правой группы между «‹ Назад»
        /// (первый ребёнок) и плашкой профиля: голос, его индикатор, звук обучения — всё,
        /// что стоит между ними на текущем экране.</summary>
        public static double MidWidthBetweenBackAndProfile(Panel headerRightPanel, Button backButton, Button profileButton)
        {
            var total = 0.0;
            var inBetween = false;
            foreach (var child in headerRightPanel.Children)
            {
                if (ReferenceEquals(child, backButton))
                {
                    inBetween = true;
                    continue;
                }

                if (ReferenceEquals(child, profileButton))
                {
                    break;
                }

                if (inBetween && child is FrameworkElement element)
                {
                    if (element.Visibility != Visibility.Visible)
                    {
                        continue; // скрытые кнопки места не занимают, их поля в ширину не входят
                    }

                    total += element.ActualWidth + element.Margin.Left + element.Margin.Right;
                }
            }

            return total;
        }
    }
}
