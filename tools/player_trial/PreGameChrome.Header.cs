// PreGameChrome.Header.cs — общая шапка: «‹ Назад», крошки и подписи, кнопки шапки (обучение, микрофон).
// Вынесено из PreGameChrome.cs (T111f5d1, specs/player/trial-architecture.md): чистый перенос
// методов, свойств с телами и вложенных типов группы «Header» в partial-класс, без изменения кода.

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

namespace PlayerTrial
{
    /// <summary>
    /// Часть класса PreGameChrome: общая шапка: «‹ Назад», крошки и подписи, кнопки шапки (обучение, микрофон) (specs/player/trial-pre-game.md,
    /// specs/player/trial-layout-gesture.md). Код перенесён из PreGameChrome.cs без изменений.
    /// </summary>
    internal sealed partial class PreGameChrome
    {
        /// <summary>Кнопка «Нет» шапки (S155, T155): первое место слева, левее «‹ Назад»;
        /// команда Cancel — нажатие идёт через PointerInput и таблицу, как покачивание.
        /// Видимость — из таблицы переходов (NoButtonShown), ставит SetBreadcrumbs при смене
        /// экрана. Цель жеста: с любым способом подтверждения нажимается как наведённая.</summary>
        private readonly Button noButton = TargetButtons.MakePlateButton();

        /// <summary>Подписка доводки отступа «‹ Назад» в правой группе ставится один раз
        /// (SetBreadcrumbs): LayoutUpdated — отступ меняется без смены размера кнопки,
        /// SizeChanged доводку не ведёт.</summary>
        private bool backLayoutHooked;

        /// <summary>Голос разрешён настройками игры (S156, T156): ложь — кнопки микрофона
        /// в шапке нет. Окно подаёт через SetTuning (TuningSettings.Voice); по умолчанию
        /// включён.</summary>
        private bool voiceAllowed = true;

        /// <summary>Кнопка микрофона видна только на экранах голоса и при включённом в
        /// настройках голосе (S156, T156): UpdatePlateOffsets идёт после расстановки
        /// видимости шапки (SetBreadcrumbs), поэтому выключенный голос скрывается в том же
        /// проходе разметки.</summary>
        private void UpdateVoiceButtonVisibility()
        {
            if (!voiceAllowed)
            {
                voiceButton.Visibility = Visibility.Collapsed; // выключен в «Настройках»: кнопки микрофона в шапке нет
            }
        }

        /// <summary>Видна ли кнопка «Нет» на экране (S155, T155): у состояния экрана в
        /// PlayerFlow.Table есть строка с ключом (Cancel, null) — тот же список, что у
        /// покачивания; второго ручного списка нет. Безоконная проверка видимости зовёт этот
        /// метод (NoButtonTests).</summary>
        internal static bool NoButtonShown(PreGameScreen screen)
        {
            return PlayerFlow.Table.TryGetValue(FlowState.PreGame(screen), out var row)
                && row.ContainsKey(new FlowKey(CommandKind.Cancel, null));
        }

        /// <summary>Плашки шапки — цели жеста, кроме шага показов полной настройки (S112,
        /// T110s2, T110y3b): рука показывает на точки у верхнего края площади, цели в шапке
        /// на этом шаге не остаются; на прочих шагах и экранах шапка возвращается.</summary>
        private void UpdateHeaderTargetTags()
        {
            var hide = CurrentScreen == PreGameScreen.SceneSetup && sceneSetupStep == SceneSetupStep.Points;
            noButton.Tag = hide ? "no-gesture" : null;
            backButton.Tag = hide ? "no-gesture" : null;
            profileButton.Tag = hide ? "no-gesture" : null;
        }
        /// <summary>Текст плашки профиля в шапке (T107c): при duo — имена обоих, иначе имя текущего профиля.</summary>
        public string ProfilePlateText => profilePlateText;
        /// <summary>Кнопка «Нет» шапки для проверок (S155, T155): видимость и нажатие в безоконных тестах.</summary>
        internal Button NoButton => noButton;
        /// <summary>Видимость кнопки микрофона в шапке — для безоконных проверок S156 (T156):
        /// голос, выключенный в настройках, кнопку прячет.</summary>
        internal Visibility VoiceButtonVisibility => voiceButton.Visibility;
        /// <summary>Плашка профиля в шапке (S67, T68; T107c): при duo — имена обоих игроков
        /// («Аня и Михаил»), иначе имя текущего профиля или приглашение выбрать.</summary>
        private void RebuildProfilePlate()
        {
            if (duoHeaderOn)
            {
                profileButton.Content = GameStyle.MakeText(duoHeaderText, 15, GameStyle.Solid(GameStyle.TextColor));
                profilePlateText = duoHeaderText;
                return;
            }

            var current = profileState.Current;
            if (current == null)
            {
                profileButton.Content = GameStyle.MakeText("Выбрать профиль", 15, GameStyle.Solid(GameStyle.DimColor));
                profilePlateText = "Выбрать профиль";
                return;
            }

            var circle = new Border
            {
                Width = 26,
                Height = 26,
                CornerRadius = new CornerRadius(13),
                Background = ColorBrush(current.ColorHex),
            };
            var letter = GameStyle.MakeText(
                    current.Name.Length > 0 ? current.Name.Substring(0, 1) : "?",
                    13,
                    GameStyle.Solid(GameStyle.AccentTextColor));
            letter.HorizontalAlignment = HorizontalAlignment.Center;
            letter.VerticalAlignment = VerticalAlignment.Center;
            circle.Child = letter;

            var plate = new StackPanel { Orientation = Orientation.Horizontal };
            plate.Children.Add(circle);
            var name = GameStyle.MakeText(current.Name, 15, GameStyle.Solid(GameStyle.TextColor));
            name.Margin = new Thickness(8, 0, 0, 0);
            name.VerticalAlignment = VerticalAlignment.Center;
            plate.Children.Add(name);
            profileButton.Content = plate;
            profilePlateText = current.Name;
        }
        /// <summary>Шапка называет обоих игроков (trial-duel, S2, T107c): плашка профиля показывает
        /// «Аня и Михаил»; выключение возвращает имя текущего профиля.</summary>
        public void SetDuoHeader(bool on, string text)
        {
            duoHeaderOn = on;
            duoHeaderText = text;
            RebuildProfilePlate();
        }
        /// <summary>
        /// Индикатор голоса в шапке (specs/player/trial-voice-menu.md, S86, S88, T82; specs/player/trial-labels.md,
        /// раздел 5): причина («голос недоступен», «нет микрофона», «выключен»), последняя фраза или «слушаю»;
        /// уровень звука 0..1.
        /// </summary>
        public void SetVoice(VoiceStatus status, double level01, string lastPhrase)
        {
            string text;
            switch (status)
            {
                case VoiceStatus.NoModel:
                    text = "голос недоступен";
                    break;
                case VoiceStatus.NoDevice:
                    text = "нет микрофона";
                    break;
                case VoiceStatus.Off:
                    text = "выключен";
                    break;
                case VoiceStatus.Disabled:
                    text = lastPhrase;
                    break;
                default:
                    text = lastPhrase.Length > 0 ? lastPhrase : "слушаю";
                    break;
            }

            voiceText.Text = text;
            voiceButton.Opacity = status == VoiceStatus.Listening ? 1.0 : 0.5;
            voiceLevelFill.Width = Math.Max(0.0, Math.Min(1.0, level01)) * 60.0;
            if (!voiceAllowed)
            {
                voiceButton.Visibility = Visibility.Collapsed; // выключен в «Настройках»: кнопки микрофона в шапке нет (S156, T156)
            }
        }
        /// <summary>Плашки шапки, видимые на показанном экране («‹ Назад», заголовок, шестерёнка,
        /// профиль) — для безоконных проверок раскладки (T110y1b); голос, звук обучения и прочие
        /// скрытые плашки не входят.</summary>
        internal IReadOnlyList<FrameworkElement> HeaderPlates()
        {
            var plates = new List<FrameworkElement>();
            if (backButton.Visibility == Visibility.Visible)
            {
                plates.Add(backButton);
            }

            if (breadcrumbs.Visibility == Visibility.Visible)
            {
                plates.Add(breadcrumbs);
            }

            if (headerGearButton.Visibility == Visibility.Visible)
            {
                plates.Add(headerGearButton);
            }

            if (profileButton.Visibility == Visibility.Visible)
            {
                plates.Add(profileButton);
            }

            return plates;
        }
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
        private void UpdatePlateOffsets()
        {
            if (root.ActualHeight <= 0 || headerGearButton == null)
            {
                return; // окно ещё не разметлено или шапка не собрана
            }

            var minCenter = 0.125 * root.ActualHeight;
            noButton.Margin = new Thickness(8.0, 4, 0, 0); // «Нет» — в левом верхнем углу (S155, T155)
            UpdateVoiceButtonVisibility(); // после расстановки видимости шапки (SetBreadcrumbs): голос выключен в настройках — кнопки нет (S156, T156)
            var gearStack = headerGearButton.ActualWidth + headerGearButton.Margin.Left;
            if (noButton.Visibility == Visibility.Visible)
            {
                // «‹ Назад» — в правой группе, левее всех её кнопок (S155, дополнение T155a):
                // зоны «‹ Назад» и профиля разводятся на 0,25 H (зона) + 0,10 H (зазор) между
                // центрами, чтобы обе зоны были полными без сжатия. Разводит правое поле
                // «‹ Назад»: группа прижата вправо, левое поле первого ребёнка ширину между
                // кнопками не меняет. Пересчёт на каждом layout: промежуточные кнопки (голос,
                // индикатор) меняют ширину; формула точная, значения стабилизируются
                MoveBackToRightGroup();
                var zoneSpan = (0.25 * root.ActualHeight) + (0.10 * root.ActualHeight);
                var mid = MidWidthBetweenBackAndProfile();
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

            MoveBackToLeft();
            var backOffset = Math.Max(minCenter - backButton.ActualWidth / 2.0, 8.0);
            backButton.Margin = new Thickness(backOffset, 4, 0, 0);
            // правее плашки профиля кнопка отладки (40 + 12): панель отодвигается, только
            // когда половине зоны плашки не хватает прежнего отступа ряда
            var rightMarginDefault = Math.Max(minCenter - profileButton.ActualWidth / 2.0 - gearStack, 16.0);
            headerRightPanel.Margin = new Thickness(0, 4, rightMarginDefault, 0);
        }

        /// <summary>«‹ Назад» переезжает в правую группу шапки, первым её ребёнком (левее
        /// голоса, звука обучения и плашки профиля); элемент уже там — ничего не делает.</summary>
        private void MoveBackToRightGroup()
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
        private void MoveBackToLeft()
        {
            if (ReferenceEquals(backButton.Parent, header))
            {
                return;
            }

            (backButton.Parent as Panel)?.Children.Remove(backButton);
            backButton.HorizontalAlignment = HorizontalAlignment.Left;
            backButton.Margin = new Thickness(8.0, 4, 0, 0); // прежний отступ, точный ставит UpdatePlateOffsets
            header.Children.Add(backButton);
        }

        /// <summary>Сумма ширин и горизонтальных полей детей правой группы между «‹ Назад»
        /// (первый ребёнок) и плашкой профиля: голос, его индикатор, звук обучения — всё,
        /// что стоит между ними на текущем экране.</summary>
        private double MidWidthBetweenBackAndProfile()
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
