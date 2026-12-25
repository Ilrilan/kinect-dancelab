// T111f5d2z1 (задача zb2): безоконная проверка кнопок-выборов семейства профилей,
// переведённых на команды таблицы: «Новый профиль» списка, карточка игрока, пятна
// палитры, и действий вида без окна (те же тела зовут регистрации окна). Кнопки
// выбираются по цели FlowDecl: у карточки содержимое-View, текстовой надписи нет.
// Окно не создаётся, поток STA (StaRunner), как в FlowProfilesButtonsTests.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Кнопки-выборы профилей с командами (T111f5d2z1) и действия вида без окна.</summary>
    public class FlowProfileExtraButtonsTests
    {
        /// <summary>Кнопки-потомки элемента в порядке дерева.</summary>
        private static List<Button> DescendantButtons(DependencyObject root)
        {
            var buttons = new List<Button>();
            for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
            {
                var child = (DependencyObject)VisualTreeHelper.GetChild(root, i);
                if (child is Button button)
                {
                    buttons.Add(button);
                }

                buttons.AddRange(DescendantButtons(child));
            }

            return buttons;
        }

        /// <summary>Текст кнопки (одна надпись TextBlock); у пятна «Цвета» содержимое-View
        /// стоит Content напрямую (TargetButtons.MakeBandButton).</summary>
        private static string? TextOf(Button button) => (button.Content as TextBlock)?.Text;

        private static Button ByText(IEnumerable<Button> buttons, string text) =>
            Assert.Single(buttons, button => TextOf(button) == text);

        private static Button ByTarget(IEnumerable<Button> buttons, string target) =>
            Assert.Single(buttons, button => FlowDecl.GetTarget(button) == target);

        /// <summary>Хранилище из двух профилей в chrome, текущий первый; вернул его идентификатор.</summary>
        private static string SetTwoProfiles(PreGameChrome chrome)
        {
            var profiles = new List<UserProfile>
            {
                UserProfile.Create("Аня", "#FFC24A", new DateTime(2026, 12, 15, 10, 40, 0, DateTimeKind.Utc)),
                UserProfile.Create("Борис", "#7FD3FF", new DateTime(2026, 12, 16, 11, 0, 0, DateTimeKind.Utc)),
            };
            chrome.SetProfiles(new ProfileStoreState(profiles, profiles[0].Id));
            return profiles[0].Id;
        }

        /// <summary>(а) «Кто играет»: «Новый профиль» объявляет Press Profile.New, карточка
        /// игрока — Press Profile.Card:id; действия жеста нет.</summary>
        [Fact]
        public void WhoPlaysBand_DeclaresNewAndCardTargets()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var current = SetTwoProfiles(chrome);
                chrome.Show(PreGameScreen.Profiles);
                var buttons = DescendantButtons(chrome.Root);
                var fresh = ByText(buttons, "Новый профиль");
                Assert.Equal((CommandKind.Press, (string?)Targets.ProfileNew),
                    (FlowDecl.GetKind(fresh), FlowDecl.GetTarget(fresh)));
                var card = ByTarget(buttons, Targets.ProfileCard(current));
                Assert.Equal((CommandKind.Press, (string?)Targets.ProfileCard(current)),
                    (FlowDecl.GetKind(card), FlowDecl.GetTarget(card)));
                Assert.Null(Gesture.GetAction(fresh));
                Assert.Null(Gesture.GetAction(card));
            });
        }

        /// <summary>(б) Экран «Цвет»: каждое из шести пятен объявляет Press
        /// Profile.Colour:номер; у выбранного надпись «Выбран» (содержимое прежнее).</summary>
        [Fact]
        public void ColoursBand_DeclaresColourTargets()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                SetTwoProfiles(chrome);
                chrome.OpenProfileEdit();
                chrome.OpenProfileColours();
                var buttons = DescendantButtons(chrome.Root);
                for (var i = 0; i < 6; i++) // палитра «Цвета» — шесть пятен (S147, T110y2)
                {
                    var spot = ByTarget(buttons, Targets.ProfileColour(i));
                    Assert.Equal(CommandKind.Press, FlowDecl.GetKind(spot));
                    Assert.Null(Gesture.GetAction(spot));
                }

                // правка Ани: цвет «#FFC24A» второй в палитре, надпись «Выбран» на пятне 1
                Assert.Equal("Выбран", TextOf(ByTarget(buttons, Targets.ProfileColour(1))));
                Assert.Null(TextOf(ByTarget(buttons, Targets.ProfileColour(0))));
            });
        }

        /// <summary>(в) Действия вида без окна: «Новый профиль» ведёт на «Изменить»,
        /// карточка игрока — на «Профиль», пятно цвета запоминает выбор и ведёт на
        /// «Изменить»; «Отмена» из правки ведёт назад на «Профиль», из создания со
        /// списка — на «Кто играет».</summary>
        [Fact]
        public void ViewActions_LeadToProfileScreens()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var current = SetTwoProfiles(chrome);
                chrome.OpenNewProfileFromList();
                Assert.Equal(PreGameScreen.ProfileEdit, chrome.CurrentScreen);
                chrome.CancelEditor();
                Assert.Equal(PreGameScreen.Profiles, chrome.CurrentScreen);
                chrome.SelectProfileRow(current);
                Assert.Equal(PreGameScreen.Profile, chrome.CurrentScreen);
                chrome.OpenProfileEdit();
                chrome.CancelEditor();
                Assert.Equal(PreGameScreen.Profile, chrome.CurrentScreen);
                chrome.OpenProfileEdit();
                chrome.PickEditorColour(2);
                Assert.Equal(PreGameScreen.ProfileEdit, chrome.CurrentScreen);
                chrome.OpenProfileColours();
                Assert.Equal("Выбран", TextOf(ByTarget(DescendantButtons(chrome.Root), Targets.ProfileColour(2))));
            });
        }

        /// <summary>(г) Единый путь ввода карточки игрока: клик подаёт ровно одну команду
        /// Profile.Card:id с источником Pointer, GestureInput.Activated — ту же с Gesture
        /// (своего обработчика нет).</summary>
        [Fact]
        public void PlayerCard_FeedsSameCommandOnce()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var current = SetTwoProfiles(chrome);
                chrome.Show(PreGameScreen.Profiles);
                var commands = new List<FlowCommand>();
                var input = new UserInput(commands.Add, action => action(),
                    new InputOptions { Mode = UiMode.Game, Gestures = true });
                var root = new Grid { Children = { chrome.Root } };
                var pointer = new PointerInput(root, input);
                var gesture = new GestureInput(new GestureController(), input, null);
                var card = ByTarget(DescendantButtons(chrome.Root), Targets.ProfileCard(current));

                card.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // путь мыши
                var command = Assert.Single(commands);
                Assert.Equal((CommandKind.Press, Targets.ProfileCard(current), FlowSource.Pointer),
                    (command.Kind, command.TargetId, command.Source));

                gesture.Activated(card); // путь жеста: та же команда, источник Gesture
                Assert.Equal(2, commands.Count);
                Assert.Equal((CommandKind.Press, Targets.ProfileCard(current), FlowSource.Gesture),
                    (commands[1].Kind, commands[1].TargetId, commands[1].Source));
                pointer.Dispose();
                gesture.Dispose();
            });
        }
    }
}
