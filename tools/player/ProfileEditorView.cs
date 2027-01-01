// ProfileEditorView.cs — редактор профиля: экран «Изменить» (полоса команд, доступность
// «Сохранить»), экран «Цвет» (шесть пятен палитры), действия кнопок «Сохранить», «Отмена»
// и пятна палитры. Вынесено из PreGameChrome.Profiles.cs (T111f8pr1, правило размеров
// файлов): код перенесён без изменений; поле содержания, полоса и строка состояния
// остаются в PreGameChrome и передаются параметрами конструктора; содержание «Изменить»
// (поле имени) строит BuildEditorContent, оставшийся в классе, — его данные
// (editorNameField, LayoutHeight) принадлежат классу, он приходит делегатом; идентификатор
// правимого профиля и текст поля имени остаются в классе и приходят делегатами; цвет
// правки и путь назад уезжают с экраном.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>
    /// Редактор профиля (S147, T109ld; рамка редакции 3, T110y2): шаги «Изменить» и
    /// «Цвета» и действия его кнопок. Состояние редактора (цвет, путь назад, кнопка
    /// «Сохранить») здесь; идентификатор правимого профиля, поле имени и его текст
    /// остаются в PreGameChrome и передаются делегатами (T111f8pr1).
    /// </summary>
    internal sealed class ProfileEditorView
    {
        private readonly Panel contentPanel;
        private readonly List<FrameworkElement?> contentRowElements;
        private readonly List<Button> contentRowButtons;
        private readonly Action<TextBlock?> setContentRowLabel;
        private readonly Action<bool, BandItem[]> setBand;
        private readonly Action<string> setStatusLine;
        private readonly Func<List<Button>> bandButtons;
        private readonly Func<double> layoutHeight;
        private readonly Func<bool> sensorRunning;
        private readonly Func<string, UserProfile?> profileById;
        private readonly string[] profilePalette;
        private readonly Func<string, Brush> colorBrush;
        private readonly Func<TextBox?> editorNameField;
        private readonly Func<string> editorName;
        private readonly Action<UserProfile?> buildEditorContent;
        private readonly Action<Button?> setProfileCancelButton;
        private readonly Func<string?> getEditingProfileId;
        private readonly Action<string?> setEditingProfileId;
        private readonly Func<bool> loginDuoCreateMode;
        private readonly Action<PreGameScreen> show;
        private readonly Action<string, string> profileCreated;
        private readonly Action<string, string, string> profileEdited;
        private readonly Action profileClosed;

        /// <summary>Цвет в правке: индекс палитры ProfilePalette (S67, T71).</summary>
        internal int editorColorIndex;
        /// <summary>Куда ведёт «‹ Назад» с экрана «Изменить» (S147, T109ld): «Профиль» у правки
        /// существующего, «Кто играет» у создания со списка, у создания со входа закрытие экрана.</summary>
        internal PreGameScreen editBack = PreGameScreen.Profile;
        /// <summary>Правка открыта со входа или карточки места входа вдвоём (T107c3): «Отмена» и
        /// «‹ Назад» закрывают экраны профилей, куда ведёт окно (ProfileClosed).</summary>
        internal bool editBackCloses;
        /// <summary>Кнопка «Сохранить» в панели правки (S67, T71).</summary>
        private Button? editorSaveButton;

        public ProfileEditorView(
            Panel contentPanel,
            List<FrameworkElement?> contentRowElements,
            List<Button> contentRowButtons,
            Action<TextBlock?> setContentRowLabel,
            Action<bool, BandItem[]> setBand,
            Action<string> setStatusLine,
            Func<List<Button>> bandButtons,
            Func<double> layoutHeight,
            Func<bool> sensorRunning,
            Func<string, UserProfile?> profileById,
            string[] profilePalette,
            Func<string, Brush> colorBrush,
            Func<TextBox?> editorNameField,
            Func<string> editorName,
            Action<UserProfile?> buildEditorContent,
            Action<Button?> setProfileCancelButton,
            Func<string?> getEditingProfileId,
            Action<string?> setEditingProfileId,
            Func<bool> loginDuoCreateMode,
            Action<PreGameScreen> show,
            Action<string, string> profileCreated,
            Action<string, string, string> profileEdited,
            Action profileClosed)
        {
            this.contentPanel = contentPanel;
            this.contentRowElements = contentRowElements;
            this.contentRowButtons = contentRowButtons;
            this.setContentRowLabel = setContentRowLabel;
            this.setBand = setBand;
            this.setStatusLine = setStatusLine;
            this.bandButtons = bandButtons;
            this.layoutHeight = layoutHeight;
            this.sensorRunning = sensorRunning;
            this.profileById = profileById;
            this.profilePalette = profilePalette;
            this.colorBrush = colorBrush;
            this.editorNameField = editorNameField;
            this.editorName = editorName;
            this.buildEditorContent = buildEditorContent;
            this.setProfileCancelButton = setProfileCancelButton;
            this.getEditingProfileId = getEditingProfileId;
            this.setEditingProfileId = setEditingProfileId;
            this.loginDuoCreateMode = loginDuoCreateMode;
            this.show = show;
            this.profileCreated = profileCreated;
            this.profileEdited = profileEdited;
            this.profileClosed = profileClosed;
        }

        /// <summary>Экран «Изменить» (S147, T109ld; рамка редакции 3, T110y2): полоса из
        /// четырёх «Цвет ›», «Перезаписать мерки», «Сохранить», «Отмена»; поле имени строит
        /// buildEditorContent (S100). «Сохранить» доступна, пока имя не пустое (S67, T71).
        /// Тело из PreGameChrome.Profiles.cs без изменений (T111f8pr1).</summary>
        public void RebuildProfileEdit()
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            setContentRowLabel(null);
            var editingProfileId = getEditingProfileId();
            var profile = editingProfileId == null ? null : profileById(editingProfileId);

            // Полоса «Изменить» с командами (T111f5d2f, T111f5d2z1): мышь и жест ведёт таблица
            // переходов, своих обработчиков нет; «Сохранить» одна на ProfileCreated и
            // ProfileEdited — путь решает действие окна; «Перезаписать мерки» зовёт
            // Ritual.RemeasureMeasures, «Отмена» — мост Profile.EditCancel: закрывает
            // профиль или ведёт назад, путь решает действие окна.
            setBand(false, new BandItem[]
            {
                new BandItem("Цвет ›", CommandKind.Press, Targets.ProfileColours),
                new BandItem("Перезаписать мерки", CommandKind.Press, Targets.RemeasureMeasures),
                new BandItem("Сохранить", CommandKind.Press, Targets.ProfileSave),
                new BandItem(CommandLabels.Cancel, CommandKind.Press, Targets.ProfileEditCancel)});
            editorSaveButton = bandButtons().Count > 2 ? bandButtons()[2] : null; // доступность ведёт имя (S67)
            setProfileCancelButton(bandButtons().Count > 3 ? bandButtons()[3] : null); // проверка регрессии «отмена карточки места» (T107c3)
            if (bandButtons().Count > 1)
            {
                // «Перезаписать мерки» доступна при работающем сенсоре (S67, T71)
                bandButtons()[1].IsEnabled = profile != null && sensorRunning();
                bandButtons()[1].Opacity = bandButtons()[1].IsEnabled ? 1.0 : 0.4;
            }

            buildEditorContent(profile); // поле имени и строка мерок в поле содержания (S147)

            // поле имени: текст из правки переживает перестройки
            if (editorNameField() is { } nameField)
            {
                nameField.Text = editorName();
            }

            UpdateSaveAvailability();
        }
        /// <summary>Экран «Цвет» (S147, T109ld; рамка редакции 3, T110y2): полоса из шести
        /// пятен палитры (заливка цветом, выбранное с рамкой акцента); выбор возвращает
        /// на «Изменить» (S147). Тело из PreGameChrome.Profiles.cs без изменений (T111f8pr1).</summary>
        public void RebuildProfileColours()
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            setContentRowLabel(null);
            var items = new List<BandItem>();
            for (var i = 0; i < profilePalette.Length; i++)
            {
                var index = i;
                // пятна полосы: содержимое-View у каждого (пустое), у выбранного надпись
                // «Выбран» — путь регрессии и голоса; рамку акцента ставит разметка ниже
                items.Add(new BandItem(string.Empty, CommandKind.Press, Targets.ProfileColour(index),
                    index == editorColorIndex ? SelectedSpotLabel() : new Grid(), index == editorColorIndex));
            }

            setBand(false, items.ToArray());
            for (var i = 0; i < bandButtons().Count && i < profilePalette.Length; i++)
            {
                bandButtons()[i].Background = colorBrush(profilePalette[i]); // заливка цветом (T110y2)
                if (i == editorColorIndex)
                {
                    bandButtons()[i].BorderBrush = GameStyle.Solid(GameStyle.AccentColor); // рамка акцента
                    bandButtons()[i].BorderThickness = new Thickness(3);
                }
            }

            var editingProfileId = getEditingProfileId();
            var profile = editingProfileId == null ? null : profileById(editingProfileId);
            setStatusLine(profile == null ? "Цвет профиля" : "Цвет профиля " + profile.Name);
        }
        /// <summary>Надпись «Выбран» на выбранном пятне «Цвета» (S147, T110y2): по центру кнопки.</summary>
        private static TextBlock SelectedSpotLabel()
        {
            var label = GameStyle.MakeText("Выбран", 18, GameStyle.Solid(GameStyle.AccentTextColor), semiBold: true);
            label.TextAlignment = TextAlignment.Center;
            label.VerticalAlignment = VerticalAlignment.Center;
            label.HorizontalAlignment = HorizontalAlignment.Center;
            return label;
        }
        /// <summary>«Сохранить» редактора как действие таблицы (T111f5d2f): прежнее действие
        /// кнопки — SaveEditor с профилем правки; профиль вычисляется здесь, у шага его нет.</summary>
        public void SaveEditorFromBand()
        {
            var editingProfileId = getEditingProfileId();
            SaveEditor(editingProfileId == null ? null : profileById(editingProfileId));
        }
        /// <summary>Пятно палитры экрана «Цвет» как действие таблицы (T111f5d2z1): прежнее
        /// тело кнопки — запомнить цвет и вернуться на «Изменить».</summary>
        public void PickEditorColour(int index)
        {
            editorColorIndex = index;
            show(PreGameScreen.ProfileEdit); // выбор возвращает на «Изменить» (S147)
        }
        /// <summary>«Отмена» и «‹ Назад» экрана «Изменить» (S147, T109ld): правка и создание со
        /// списка возвращают на свой уровень, создание со входа закрывает экраны профилей,
        /// карточка места входа вдвоём ведёт на вход вдвоём (duel, раздел 4, T107c3).</summary>
        public void CancelEditor()
        {
            if (editBackCloses || loginDuoCreateMode())
            {
                profileClosed(); // окно ведёт на вход или вход вдвоём (S67, T107c3)
                return;
            }

            setEditingProfileId(null);
            show(editBack);
        }
        /// <summary>«Сохранить» экрана «Изменить» (S67, T71; S147, T109ld): наружу уходят имя с
        /// обрезанными краями и выбранный цвет. У правки окно возвращает на «Профиль»; новый
        /// профиль окно ведёт само — после входа главное меню или обучение, карточка места
        /// входа вдвоём возвращает на вход вдвоём (T107c3).</summary>
        private void SaveEditor(UserProfile? profile)
        {
            var name = editorNameField()?.Text.Trim() ?? string.Empty;
            if (name.Length == 0)
            {
                return;
            }

            var colorHex = profilePalette[editorColorIndex];
            setEditingProfileId(null);
            if (profile != null)
            {
                profileEdited(profile.Id, name, colorHex);
                show(PreGameScreen.Profile); // правка сохранена, сводка обновлена (S147, T109ld)
            }
            else
            {
                profileCreated(name, colorHex); // экран ведёт окно: меню, обучение или вход вдвоём
            }
        }
        /// <summary>«Сохранить» доступна, пока имя не пустое и не из одних пробелов (S67, T71).</summary>
        public void UpdateSaveAvailability()
        {
            if (editorSaveButton != null)
            {
                var name = editorNameField()?.Text ?? string.Empty;
                editorSaveButton.IsEnabled = name.Trim().Length > 0;
            }
        }
    }
}
