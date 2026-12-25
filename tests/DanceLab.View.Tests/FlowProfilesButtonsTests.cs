// T111f5d2f: безоконная проверка кнопок профилей и истории с объявленными командами
// (specs/player/architecture.md, T111f5d2d пункт f): у каждой переведённой кнопки
// объявлен Press с той же целью, что у прежнего события или Show, и действия жеста нет
// (Gesture.GetAction); своего обработчика Click нет — клик подаёт ровно одну команду
// через PointerInput (иначе действие выполнилось бы дважды). Окно не
// создаётся, поток STA (StaRunner), как в GameChromeCommandsTests.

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
    /// <summary>Кнопки профилей и истории с командами (T111f5d2f): объявления и ввод.</summary>
    public class FlowProfilesButtonsTests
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

        /// <summary>Текст кнопки (одна надпись TextBlock).</summary>
        private static string? TextOf(Button button) => (button.Content as TextBlock)?.Text;

        private static Button ByText(IEnumerable<Button> buttons, string text) =>
            Assert.Single(buttons, button => TextOf(button) == text);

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

        /// <summary>(а) Полоса «Профиля»: шесть кнопок объявляют Press с теми же целями,
        /// что прежние события и Show; действия жеста нет.</summary>
        [Fact]
        public void ProfileBand_DeclaresTableCommands()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var current = SetTwoProfiles(chrome);
                chrome.Show(PreGameScreen.Profile);
                var buttons = DescendantButtons(chrome.Root);
                var dance = ByText(buttons, "Танцевать");
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind(dance));
                Assert.Equal(Targets.ProfileSelect(current), FlowDecl.GetTarget(dance));
                var edit = ByText(buttons, "Изменить");
                Assert.Equal((CommandKind.Press, (string?)Targets.ProfileEdit), (FlowDecl.GetKind(edit), FlowDecl.GetTarget(edit)));
                var delete = ByText(buttons, "Удалить");
                Assert.Equal((CommandKind.Press, (string?)Targets.ProfileDeleteScreen), (FlowDecl.GetKind(delete), FlowDecl.GetTarget(delete)));
                Assert.Equal(Targets.ProfileHistory, FlowDecl.GetTarget(ByText(buttons, "История")));
                Assert.Equal(Targets.ProfileNextUp, FlowDecl.GetTarget(ByText(buttons, "Что потренировать")));
                Assert.Equal(Targets.ProfileMeasures, FlowDecl.GetTarget(ByText(buttons, "Мерки")));
                foreach (var button in new[] { dance, edit, delete, ByText(buttons, "История"),
                    ByText(buttons, "Что потренировать"), ByText(buttons, "Мерки") })
                {
                    Assert.Null(Gesture.GetAction(button)); // действия жеста нет: путь один, через таблицу
                }
            });
        }

        /// <summary>(б) Полоса «Изменить»: все четыре кнопки объявляют команды:
        /// «Цвет ›», «Перезаписать мерки» (Ritual.RemeasureMeasures), «Сохранить»,
        /// «Отмена» (Profile.EditCancel); действия жеста нет.</summary>
        [Fact]
        public void EditorBand_DeclaresCommandsForColoursAndSave()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                SetTwoProfiles(chrome);
                chrome.OpenProfileEdit();
                var buttons = DescendantButtons(chrome.Root);
                var colours = ByText(buttons, "Цвет ›");
                Assert.Equal((CommandKind.Press, (string?)Targets.ProfileColours), (FlowDecl.GetKind(colours), FlowDecl.GetTarget(colours)));
                var remeasure = ByText(buttons, "Перезаписать мерки");
                Assert.Equal((CommandKind.Press, (string?)Targets.RemeasureMeasures), (FlowDecl.GetKind(remeasure), FlowDecl.GetTarget(remeasure)));
                var save = ByText(buttons, "Сохранить");
                Assert.Equal((CommandKind.Press, (string?)Targets.ProfileSave), (FlowDecl.GetKind(save), FlowDecl.GetTarget(save)));
                var cancel = ByText(buttons, "Отмена");
                Assert.Equal((CommandKind.Press, (string?)Targets.ProfileEditCancel), (FlowDecl.GetKind(cancel), FlowDecl.GetTarget(cancel)));
                Assert.Null(Gesture.GetAction(colours));
                Assert.Null(Gesture.GetAction(remeasure));
                Assert.Null(Gesture.GetAction(save));
                Assert.Null(Gesture.GetAction(cancel));
            });
        }

        /// <summary>(в) Полоса подтверждения удаления: «Удалить» и «Отмена» объявляют
        /// команды Profile.Delete и Profile.DeleteCancel.</summary>
        [Fact]
        public void DeleteBand_DeclaresDeleteAndCancelCommands()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                SetTwoProfiles(chrome);
                chrome.OpenProfileDelete();
                var buttons = DescendantButtons(chrome.Root);
                var delete = ByText(buttons, "Удалить");
                Assert.Equal((CommandKind.Press, (string?)Targets.ProfileDelete), (FlowDecl.GetKind(delete), FlowDecl.GetTarget(delete)));
                var cancel = ByText(buttons, "Отмена");
                Assert.Equal((CommandKind.Press, (string?)Targets.ProfileDeleteCancel), (FlowDecl.GetKind(cancel), FlowDecl.GetTarget(cancel)));
                Assert.Null(Gesture.GetAction(delete));
                Assert.Null(Gesture.GetAction(cancel));
            });
        }

        /// <summary>(г) Плашка профиля в шапке объявляет Press Profile.Open.</summary>
        [Fact]
        public void HeaderPlate_DeclaresOpenCommand()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                SetTwoProfiles(chrome);
                chrome.Show(PreGameScreen.Profile);
                var plate = Assert.Single(DescendantButtons(chrome.Root),
                    button => FlowDecl.GetTarget(button) == Targets.ProfileOpen);
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind(plate));
                Assert.Null(Gesture.GetAction(plate));
            });
        }

        /// <summary>(д) Строка-карточка «Истории» объявляет Press Record.Open:seq.</summary>
        [Fact]
        public void HistoryRow_DeclaresRecordOpenTarget()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                SetTwoProfiles(chrome);
                var seq = "gLO_sBM_cAll_d14_mLO5_ch01";
                chrome.SetHistory(new List<AttemptRecord>
                {
                    new AttemptRecord(new DateTime(2026, 12, 20, 18, 0, 0, DateTimeKind.Utc),
                        seq, "LO", "basic", "5", "Локинг", 0.65, 2, 0.8, 90.0, 1.0, true),
                });
                chrome.Show(PreGameScreen.History);
                var card = Assert.Single(DescendantButtons(chrome.Root),
                    button => (FlowDecl.GetTarget(button) ?? string.Empty).StartsWith(Targets.RecordOpenPrefix, StringComparison.Ordinal));
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind(card));
                Assert.Equal(Targets.RecordOpen(seq), FlowDecl.GetTarget(card));
                Assert.Null(Gesture.GetAction(card));
            });
        }

        /// <summary>(е) Строка-карточка «Что потренировать» объявляет Press Recommend.Open:seq
        /// (T111f5d2zb2): то же действие, что прежнее событие RecommendationOpened;
        /// действия жеста нет.</summary>
        [Fact]
        public void NextUpRow_DeclaresRecommendOpenTarget()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var seq = "gLO_sBM_cAll_d14_mLO5_ch02";
                chrome.SetRecommendations(
                    new List<Recommendation> { new Recommendation(seq, RecommendationReason.Progress, 0.6, 3) },
                    new List<DanceRef>());
                chrome.SetAdvice("Совет по правилам: станцуйте первый вариант", null);
                chrome.Show(PreGameScreen.NextUp);
                var card = Assert.Single(DescendantButtons(chrome.Root),
                    button => (TextOf(button) ?? string.Empty).IndexOf(seq, StringComparison.Ordinal) >= 0);
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind(card));
                Assert.Equal(Targets.RecommendOpen(seq), FlowDecl.GetTarget(card));
                Assert.Null(Gesture.GetAction(card));
            });
        }

        /// <summary>(ж) Единый путь ввода: клик по «Танцевать» подаёт ровно одну команду
        /// с источником Pointer (своего обработчика нет), GestureInput.Activated — ту же
        /// команду с источником Gesture.</summary>
        [Fact]
        public void DanceButton_FeedsSameCommandOnce()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var current = SetTwoProfiles(chrome);
                chrome.Show(PreGameScreen.Profile);
                var commands = new List<FlowCommand>();
                var input = new UserInput(commands.Add, action => action(),
                    new InputOptions { Mode = UiMode.Game, Gestures = true });
                var root = new Grid { Children = { chrome.Root } };
                var pointer = new PointerInput(root, input);
                var gesture = new GestureInput(new GestureController(), input, null);
                var dance = ByText(DescendantButtons(chrome.Root), "Танцевать");

                dance.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // путь мыши
                var command = Assert.Single(commands);
                Assert.Equal(CommandKind.Press, command.Kind);
                Assert.Equal(Targets.ProfileSelect(current), command.TargetId);
                Assert.Equal(FlowSource.Pointer, command.Source);

                gesture.Activated(dance); // путь жеста: та же команда, источник Gesture
                Assert.Equal(2, commands.Count);
                Assert.Equal((CommandKind.Press, (string?)Targets.ProfileSelect(current), FlowSource.Gesture),
                    (commands[1].Kind, commands[1].TargetId, commands[1].Source));
                pointer.Dispose();
                gesture.Dispose();
            });
        }
    }
}
