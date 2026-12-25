// T111f8pr1: проверка вынесенного редактора профиля (ProfileEditorView) без окна:
// полоса «Изменить» с «Сохранить» и поле имени в поле содержания, доступность
// «Сохранить» по имени, палитра «Цвета» с рамкой акцента, выбор цвета, отмена
// редактора (закрытие и возврат). Поток STA (StaRunner), как в MeasuresScreenTests;
// факт 1 идёт через PreGameChrome без окна, как в FlowProfileExtraButtonsTests.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Редактор профиля (T111f8pr1): полоса «Изменить», доступность «Сохранить»,
    /// палитра «Цвета», выбор цвета, отмена редактора.</summary>
    public class ProfileEditorViewTests
    {
        /// <summary>Запись вызовов рамки и делегатов класса.</summary>
        private sealed class Recorder
        {
            public BandItem[] BandItems = Array.Empty<BandItem>();
            public int StatusCalls;
            public string StatusText = string.Empty;
            public readonly List<PreGameScreen> Shown = new List<PreGameScreen>();
            public bool Closed;
            public string? CreatedName;
            public string? CreatedColor;
            public string? EditedId;
            public string? EditingProfileId;
            public UserProfile? EditorContentProfile;
            public Button? CancelButton;
        }

        private static readonly string[] Palette =
            { "#7FD3FF", "#FFC24A", "#9BDA8A", "#F28BB4", "#C6A9F5", "#F2F3F5" };

        /// <summary>Потомки элемента заданного типа в порядке дерева.</summary>
        private static List<T> Descendants<T>(DependencyObject root) where T : DependencyObject
        {
            var items = new List<T>();
            for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
            {
                var child = (DependencyObject)VisualTreeHelper.GetChild(root, i);
                if (child is T item)
                {
                    items.Add(item);
                }

                items.AddRange(Descendants<T>(child));
            }

            return items;
        }

        private static string? TextOf(Button button) => (button.Content as TextBlock)?.Text;

        private static Button ByText(IEnumerable<Button> buttons, string text) =>
            Assert.Single(buttons, button => TextOf(button) == text);

        private static ProfileEditorView Make(
            Recorder rec,
            ProfileStoreState state,
            TextBox? nameField,
            string editorName,
            string? editingProfileId,
            out List<Button> bandButtons,
            bool duoMode = false)
        {
            var buttons = new List<Button>();
            bandButtons = buttons;
            rec.EditingProfileId = editingProfileId;
            return new ProfileEditorView(
                new Grid(),
                new List<FrameworkElement?>(),
                new List<Button>(),
                _ => { },
                (_, items) =>
                {
                    rec.BandItems = items;
                    buttons.Clear();
                    foreach (var item in items)
                    {
                        buttons.Add(new Button { Content = new TextBlock { Text = item.Text } });
                    }
                },
                text => { rec.StatusCalls++; rec.StatusText = text; },
                () => buttons,
                () => 780.0,
                () => false,
                id => state.Profiles.FirstOrDefault(p => p.Id == id),
                Palette,
                PlayerCardFactory.ColorBrush,
                () => nameField,
                () => editorName,
                profile => rec.EditorContentProfile = profile,
                button => rec.CancelButton = button,
                () => rec.EditingProfileId,
                value => rec.EditingProfileId = value,
                () => duoMode,
                target => rec.Shown.Add(target),
                (name, color) => { rec.CreatedName = name; rec.CreatedColor = color; },
                (id, name, color) => rec.EditedId = id,
                () => rec.Closed = true);
        }

        /// <summary>Экран «Изменить» через вид без окна: поле имени стоит в поле содержания
        /// с текстом профиля, полоса объявляет «Сохранить» и «Отмена» (S147, T110y2).</summary>
        [Fact]
        public void RebuildEdit_BuildsNameFieldAndSaveBand()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var profile = UserProfile.Create("Аня", "#7FD3FF",
                    new DateTime(2026, 12, 15, 10, 40, 0, DateTimeKind.Utc));
                chrome.SetProfiles(new ProfileStoreState(new[] { profile }, profile.Id));
                chrome.OpenProfileEdit();
                var field = Assert.Single(Descendants<TextBox>(chrome.ContentPanel));
                Assert.Equal("Аня", field.Text);
                var save = ByText(Descendants<Button>(chrome.Root), "Сохранить");
                Assert.Equal("Сохранить", TextOf(save));
                Assert.Equal(Targets.ProfileSave, FlowDecl.GetTarget(save));
                Assert.Equal("Отмена", TextOf(ByText(Descendants<Button>(chrome.Root), "Отмена")));
            });
        }

        /// <summary>«Сохранить» недоступна при пустом имени и имени из одних пробелов,
        /// доступна при непустом; доступность ведёт UpdateSaveAvailability (S67, T71).</summary>
        [Fact]
        public void UpdateSave_RequiresNonEmptyName()
        {
            StaRunner.Run(() =>
            {
                var rec = new Recorder();
                var nameField = new TextBox();
                var screen = Make(rec, ProfileStoreState.Empty, nameField, string.Empty, null, out var bandButtons);

                screen.RebuildProfileEdit();
                Assert.Single(rec.BandItems, item => item.Text == "Сохранить");
                Assert.False(bandButtons[2].IsEnabled); // пустое имя
                nameField.Text = "   ";
                screen.UpdateSaveAvailability();
                Assert.False(bandButtons[2].IsEnabled); // одни пробелы
                nameField.Text = "Оля";
                screen.UpdateSaveAvailability();
                Assert.True(bandButtons[2].IsEnabled);
            });
        }

        /// <summary>Экран «Цвет» красит кнопки рамки шестью цветами палитры, у выбранного
        /// рамка акцента; строка состояния называет правимый профиль (S147, T110y2).</summary>
        [Fact]
        public void RebuildColours_PaintsBandWithPalette()
        {
            StaRunner.Run(() =>
            {
                var rec = new Recorder();
                var profile = UserProfile.Create("Аня", "#7FD3FF",
                    new DateTime(2026, 12, 15, 10, 40, 0, DateTimeKind.Utc));
                var state = new ProfileStoreState(new[] { profile }, profile.Id);
                var screen = Make(rec, state, null, string.Empty, profile.Id, out var bandButtons);
                screen.RebuildProfileColours();
                Assert.Equal(6, rec.BandItems.Length);
                Assert.Equal(6, bandButtons.Count);
                for (var i = 0; i < Palette.Length; i++)
                {
                    var brush = Assert.IsType<SolidColorBrush>(bandButtons[i].Background);
                    Assert.Equal((Color)ColorConverter.ConvertFromString(Palette[i]), brush.Color);
                }

                Assert.Equal(3, bandButtons[0].BorderThickness.Left); // у первого пятна рамка акцента
                Assert.Equal("Цвет профиля Аня", rec.StatusText);
            });
        }

        /// <summary>Выбор пятна запоминает индекс и возвращает на «Изменить»; после
        /// перестройки рамка акцента стоит на новом пятне (T111f5d2z1, S147).</summary>
        [Fact]
        public void PickEditorColour_ChangesSelectionAndShowsEdit()
        {
            StaRunner.Run(() =>
            {
                var rec = new Recorder();
                var screen = Make(rec, ProfileStoreState.Empty, null, string.Empty, null, out var bandButtons);
                screen.RebuildProfileColours();
                Assert.Equal(3, bandButtons[0].BorderThickness.Left);
                screen.PickEditorColour(2);
                Assert.Equal(new[] { PreGameScreen.ProfileEdit }, rec.Shown);
                screen.RebuildProfileColours();
                Assert.NotEqual(3, bandButtons[0].BorderThickness.Left);
                Assert.Equal(3, bandButtons[2].BorderThickness.Left);
            });
        }

        /// <summary>«Отмена» при создании со входа (editBackCloses) зовёт закрытие экранов
        /// профилей и не показывает экран (S67, T107c3).</summary>
        [Fact]
        public void CancelEditor_FromEntranceClosesWithoutShow()
        {
            StaRunner.Run(() =>
            {
                var rec = new Recorder();
                var screen = Make(rec, ProfileStoreState.Empty, null, string.Empty, null, out _);
                screen.editBackCloses = true; // правка открыта со входа (T107c3)
                screen.CancelEditor();
                Assert.True(rec.Closed);
                Assert.Empty(rec.Shown);
                Assert.Null(rec.EditingProfileId); // правка не сбрасывается: закрытие ведёт окно
            });
        }

        /// <summary>«Отмена» правки возвращает на путь назад («Профиль») и сбрасывает
        /// идентификатор правимого профиля (S147, T109ld).</summary>
        [Fact]
        public void CancelEditor_FromEditReturnsToBackScreen()
        {
            StaRunner.Run(() =>
            {
                var rec = new Recorder();
                var screen = Make(rec, ProfileStoreState.Empty, null, string.Empty, "id-1", out _);
                screen.CancelEditor();
                Assert.False(rec.Closed);
                Assert.Equal(new[] { PreGameScreen.Profile }, rec.Shown); // editBack по умолчанию «Профиль»
                Assert.Null(rec.EditingProfileId);
            });
        }
    }
}
