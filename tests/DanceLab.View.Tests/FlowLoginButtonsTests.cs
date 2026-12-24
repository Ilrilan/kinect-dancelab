// T111f5d2e: безоконная проверка кнопок входа и вдвоём с объявленными командами
// (specs/player/trial-architecture.md, T111f5d2d пункт e): у каждой переведённой кнопки
// объявлен Press с той же целью, что у прежнего события или вызова вида, действия жеста
// нет (Gesture.GetAction); своего обработчика Click нет — клик подаёт ровно одну команду
// через PointerInput (иначе действие выполнилось бы дважды). Кнопки, оставшиеся
// событиями («Выбрать профиль» ряда, «Отмена» перезаписи, «Один»/«Вдвоём» карточки),
// команд не объявляют. Окно не создаётся, поток STA (StaRunner), как в
// FlowProfilesButtonsTests.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Кнопки входа и вдвоём с командами (T111f5d2e): объявления и ввод.</summary>
    public class FlowLoginButtonsTests
    {
        private static UserProfile DemoProfile() =>
            DemoProfiles.Build(withDemo: true, demoCurrent: true).Profiles
                .First(p => p.Name == "Демо");

        private static void ShowDoneLogin(PreGameChrome chrome, double similarity, RitualPhase phase)
        {
            chrome.Show(PreGameScreen.Login);
            chrome.SetRitual(new RitualState(phase, 3, 1.0, null, null, true),
                new ProfileMatch(DemoProfile(), similarity), string.Empty);
        }

        private static void ShowSuggestLogin(PreGameChrome chrome) =>
            ShowDoneLogin(chrome, (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2.0, RitualPhase.Done);

        /// <summary>Кнопка объявляет Press с этой целью и не имеет действия жеста (T111f5d2e).</summary>
        private static void AssertCommand(Button button, string target)
        {
            Assert.Equal((CommandKind.Press, (string?)target), (FlowDecl.GetKind(button), FlowDecl.GetTarget(button)));
            Assert.Null(Gesture.GetAction(button));
        }

        /// <summary>(а) Ряд входа с предложением: «Это я» и «Новый профиль» объявляют
        /// команды, «Выбрать профиль» осталась событием ProfileOpened.</summary>
        [Fact]
        public void LoginRow_Suggest_DeclaresCommands()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                ShowSuggestLogin(chrome);
                AssertCommand(chrome.LoginButtonByText("Это я")!, Targets.LoginThisIsMe);
                AssertCommand(chrome.LoginButtonByText("Новый профиль")!, Targets.LoginNewProfile);
                var pick = chrome.LoginButtonByText("Выбрать профиль")!;
                Assert.Null(FlowDecl.GetKind(pick)); // событие ProfileOpened осталось
            });
        }

        /// <summary>(б) Узнавание и таймаут с узнаванием: «Это я» объявляет
        /// Login.ThisIsMe, «Выбрать профиль» осталась событием.</summary>
        [Fact]
        public void LoginRow_KnownAndTimeout_DeclareThisIsMe()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                ShowDoneLogin(chrome, 0.99, RitualPhase.Done);
                AssertCommand(chrome.LoginButtonByText("Это я")!, Targets.LoginThisIsMe);
                Assert.Null(chrome.LoginButtonByText("Новый профиль")); // при узнавании ряда «Новый профиль» нет
                ShowDoneLogin(chrome, 0.99, RitualPhase.TimedOut);
                AssertCommand(chrome.LoginButtonByText("Это я")!, Targets.LoginThisIsMe);
                Assert.Null(FlowDecl.GetKind(chrome.LoginButtonByText("Выбрать профиль")!));
            });
        }

        /// <summary>(в) Ряды мест вдвоём: слева «Это я» и «Выбрать профиль», справа
        /// «Выбрать профиль» и «Новый профиль» — цели со своей стороной места.</summary>
        [Fact]
        public void DuoSlotRows_DeclareCommands()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.Show(PreGameScreen.Login);
                chrome.SetLoginDuo(true);
                chrome.SetRitualDuo("Заголовок", "Пояснение", "Слева", 0.5,
                    PreGameChrome.DuoSlotButtons.Confirm, "Справа", 0.5,
                    PreGameChrome.DuoSlotButtons.Choose, playVisible: false);
                AssertCommand(chrome.LoginDuoSideButton(0, "Это я")!, Targets.DuoSlotAccept("Left"));
                AssertCommand(chrome.LoginDuoSideButton(0, "Выбрать профиль")!, Targets.DuoSlotProfile("Left"));
                AssertCommand(chrome.LoginDuoSideButton(1, "Выбрать профиль")!, Targets.DuoSlotProfile("Right"));
                AssertCommand(chrome.LoginDuoSideButton(1, "Новый профиль")!, Targets.DuoSlotNewProfile("Right"));
            });
        }

        /// <summary>(г) Панель входа вдвоём: «Играть вдвоём» и «Войти одному» обоих мест
        /// объявляют Duo.Play и Duo.Solo: сторон.</summary>
        [Fact]
        public void DuoPanel_DeclaresCommands()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.Show(PreGameScreen.Login);
                chrome.SetLoginDuo(true);
                chrome.SetRitualDuo("Заголовок", "Пояснение", "Слева", 0.5,
                    PreGameChrome.DuoSlotButtons.Solo, "Справа", 0.5,
                    PreGameChrome.DuoSlotButtons.Solo, playVisible: true);
                AssertCommand(chrome.LoginDuoPlayButton!, Targets.DuoPlay);
                AssertCommand(chrome.LoginDuoLeftSoloButton!, Targets.DuoSolo("Left"));
                AssertCommand(chrome.LoginDuoSideButton(1, "Войти одному")!, Targets.DuoSolo("Right"));
            });
        }

        /// <summary>(д) Кнопки вопроса «Играем вдвоём?» объявляют Duo.Confirm и
        /// Duo.Decline; сами события остаются для кивка и покачивания.</summary>
        [Fact]
        public void DuoQuestion_DeclaresConfirmDecline()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.Show(PreGameScreen.Login);
                chrome.SetDuoConfirmOffer(true);
                AssertCommand(chrome.LoginDuoConfirmButton!, Targets.DuoConfirm);
                AssertCommand(chrome.LoginDuoDeclineButton!, Targets.DuoDecline);
            });
        }

        /// <summary>(е) Кнопка «Пропустить» обучения объявляет Tutorial.Skip.</summary>
        [Fact]
        public void TutorialSkip_DeclaresTutorialSkip()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.Show(PreGameScreen.Tutorial);
                var skip = Assert.Single(DescendantButtons(chrome.Root),
                    button => FlowDecl.GetTarget(button) == Targets.TutorialSkip);
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind(skip));
                Assert.Null(Gesture.GetAction(skip));
            });
        }

        /// <summary>(ж) Действие Ritual.RemeasureMeasures берёт id редактируемого профиля
        /// из вида: EditingProfileId — тот же, что несло событие RitualRequested.</summary>
        [Fact]
        public void RemeasureAction_TakesProfileIdFromView()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var profiles = new List<UserProfile>
                {
                    UserProfile.Create("Аня", "#FFC24A", new DateTime(2026, 12, 15, 10, 40, 0, DateTimeKind.Utc)),
                    UserProfile.Create("Борис", "#7FD3FF", new DateTime(2026, 12, 16, 11, 0, 0, DateTimeKind.Utc)),
                };
                chrome.SetProfiles(new ProfileStoreState(profiles, profiles[0].Id));
                chrome.OpenProfileEdit();
                Assert.Equal(profiles[0].Id, chrome.EditingProfileId);
            });
        }

        /// <summary>(з) Единый путь ввода: клик по «Это я» подаёт ровно одну команду с
        /// источником Pointer, GestureInput.Activated — ту же с источником Gesture.</summary>
        [Fact]
        public void ItsMeButton_FeedsSameCommandOnce()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                ShowSuggestLogin(chrome);
                var commands = new List<FlowCommand>();
                var input = new UserInput(commands.Add, action => action(),
                    new InputOptions { Mode = UiMode.Game, Gestures = true });
                var root = new Grid { Children = { chrome.Root } };
                var pointer = new PointerInput(root, input);
                var gesture = new GestureInput(new GestureController(), input, null);
                var itsMe = chrome.LoginButtonByText("Это я")!;

                itsMe.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // путь мыши
                var command = Assert.Single(commands);
                Assert.Equal((CommandKind.Press, Targets.LoginThisIsMe, FlowSource.Pointer),
                    (command.Kind, command.TargetId, command.Source));

                gesture.Activated(itsMe); // путь жеста: та же команда, источник Gesture
                Assert.Equal(2, commands.Count);
                Assert.Equal((CommandKind.Press, (string?)Targets.LoginThisIsMe, FlowSource.Gesture),
                    (commands[1].Kind, commands[1].TargetId, commands[1].Source));
                pointer.Dispose();
                gesture.Dispose();
            });
        }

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
    }
}
