// PreGameChrome.Header.cs — общая шапка: «‹ Назад», крошки и подписи, кнопки шапки (обучение, микрофон).
// Вынесено из PreGameChrome.cs (T111f5d1, specs/player/architecture.md): чистый перенос
// методов, свойств с телами и вложенных типов группы «Header» в partial-класс, без изменения кода.
// Раскладка плашек шапки, содержимое плашки профиля и текст голосового индикатора вынесены в типы
// HeaderPlateOffsets, ProfilePlateContent и VoiceHeaderText (T111f8sl12).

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
    /// Часть класса PreGameChrome: общая шапка: «‹ Назад», крошки и подписи, кнопки шапки (обучение, микрофон) (specs/player/pre-game.md,
    /// specs/player/layout-gesture.md). Код перенесён из PreGameChrome.cs без изменений.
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
                headerView.VoiceButton.Visibility = Visibility.Collapsed; // выключен в «Настройках»: кнопки микрофона в шапке нет
            }
        }

        /// <summary>Видна ли кнопка «Нет» на экране (S155, T155): клетка ответа «нет» есть
        /// в строке экрана или в строке его шага (ScreenHasCancel, T111f4b3) — тот же список,
        /// что у покачивания; второго ручного списка нет. Безоконная проверка видимости зовёт
        /// этот метод (NoButtonTests).</summary>
        internal static bool NoButtonShown(PreGameScreen screen)
        {
            return PlayerFlow.ScreenHasCancel(screen);
        }

        /// <summary>Плашки шапки — цели жеста, кроме шага показов полной настройки (S112,
        /// T110s2, T110y3b): рука показывает на точки у верхнего края площади, цели в шапке
        /// на этом шаге не остаются; на прочих шагах и экранах шапка возвращается.</summary>
        private void UpdateHeaderTargetTags()
        {
            var hide = CurrentScreen == PreGameScreen.SceneSetup && sceneSetupStep == SceneSetupStep.Points;
            noButton.Tag = hide ? BandItem.NoGestureTag : null;
            backButton.Tag = hide ? BandItem.NoGestureTag : null;
            headerView.ProfileButton.Tag = hide ? BandItem.NoGestureTag : null;
        }
        /// <summary>Текст плашки профиля в шапке (T107c): при duo — имена обоих, иначе имя текущего профиля.</summary>
        public string ProfilePlateText => profilePlateText;
        /// <summary>Кнопка «Нет» шапки для проверок (S155, T155): видимость и нажатие в безоконных тестах.</summary>
        internal Button NoButton => noButton;
        /// <summary>Видимость кнопки микрофона в шапке — для безоконных проверок S156 (T156):
        /// голос, выключенный в настройках, кнопку прячет.</summary>
        internal Visibility VoiceButtonVisibility => headerView.VoiceButton.Visibility;
        /// <summary>Видимость блока индикатора микрофона в шапке
        /// для безоконных проверок (T111f11c2): блок виден на тех же экранах до игры, что и кнопка, кроме входа и главного меню.</summary>
        internal Visibility VoiceBoxVisibility => headerView.VoiceBox.Visibility;
        /// <summary>Плашка профиля в шапке (S67, T68; T107c): содержимое и подпись строит
        /// ProfilePlateContent (T111f8sl12); при duo — имена обоих игроков («Аня и Михаил»),
        /// иначе имя текущего профиля или приглашение выбрать.</summary>
        private void RebuildProfilePlate()
        {
            var plate = ProfilePlateContent.Build(duoHeaderOn, duoHeaderText, profileState.Current, ColorBrush);
            headerView.ProfileButton.Content = plate.Content;
            profilePlateText = plate.Text;
        }
        /// <summary>Шапка называет обоих игроков (duel, S2, T107c): плашка профиля показывает
        /// «Аня и Михаил»; выключение возвращает имя текущего профиля.</summary>
        public void SetDuoHeader(bool on, string text)
        {
            duoHeaderOn = on;
            duoHeaderText = text;
            RebuildProfilePlate();
        }
        /// <summary>
        /// Индикатор голоса в шапке (specs/player/voice-menu.md, S86, S88, T82; specs/player/labels.md,
        /// раздел 5): текст статуса и ширину уровня считает VoiceHeaderText (T111f8sl12); причина
        /// («голос недоступен», «нет микрофона», «выключен»), последняя фраза или «слушаю»;
        /// уровень звука 0..1.
        /// </summary>
        public void SetVoice(VoiceStatus status, double level01, string lastPhrase)
        {
            headerView.VoiceText.Text = VoiceHeaderText.For(status, lastPhrase);
            headerView.VoiceButton.Opacity = status == VoiceStatus.Listening ? 1.0 : 0.5;
            headerView.VoiceLevelFill.Width = VoiceHeaderText.LevelWidth(level01);
            // услышанная фраза крупно у верха по центру (ux-login, замечание 7, T112z-e3-b):
            // в шапке остаётся прежний мелкий индикатор, фраза дублируется крупно
            var heard = lastPhrase ?? string.Empty;
            headerView.HeardPhrase.Text = heard;
            headerView.HeardPhrase.Visibility = heard.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
            if (!voiceAllowed)
            {
                headerView.VoiceButton.Visibility = Visibility.Collapsed; // выключен в «Настройках»: кнопки микрофона в шапке нет (S156, T156)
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

            if (headerView.Breadcrumbs.Visibility == Visibility.Visible)
            {
                plates.Add(headerView.Breadcrumbs);
            }

            if (headerView.GearButton.Visibility == Visibility.Visible)
            {
                plates.Add(headerView.GearButton);
            }

            if (headerView.ProfileButton.Visibility == Visibility.Visible)
            {
                plates.Add(headerView.ProfileButton);
            }

            return plates;
        }
        /// <summary>Сдвиг плашек шапки от боковых краёв (T109lb2, «Считалка»
        /// specs/player/layout-gesture.md): раскладку ведёт HeaderPlateOffsets
        /// (T111f8sl12). Голос, выключенный в настройках, скрывается в том же проходе
        /// разметки: проход идёт после расстановки видимости шапки (SetBreadcrumbs).</summary>
        internal void UpdatePlateOffsets() // internal: ChromeGridMetrics (T111f8pg6)
        {
            if (root.ActualHeight <= 0 || headerView.GearButton == null)
            {
                return; // окно ещё не разметлено или шапка не собрана
            }

            UpdateVoiceButtonVisibility(); // после расстановки видимости шапки (SetBreadcrumbs): голос выключен в настройках — кнопки нет (S156, T156)
            HeaderPlateOffsets.Apply(root, noButton, backButton, headerView.ProfileButton, headerView.GearButton, headerView.RightPanel, header, headerView.VoiceBox);
        }


        // --- T111f8pg: члены перенесены сюда из PreGameChrome.cs по основному месту использования, текст без изменений ---
        // Шапка называет обоих игроков (specs/player/duel.md, S2, T107c): текст плашки
        // профиля — «Аня и Михаил» вместо имени текущего профиля.
        private bool duoHeaderOn;
        private string duoHeaderText = string.Empty;
        private string profilePlateText = string.Empty;
    }
}
