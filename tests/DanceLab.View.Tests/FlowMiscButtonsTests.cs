using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using DanceLab.Core.Settings;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Кнопки экрана «Настройки» подают команды таблицы (T111f5d2h, specs/player/
    /// trial-architecture.md:341): «−»/«+» несут Press Settings.HoldStep:±1, страницы
    /// «›»/«‹» — Press Settings.MethodsPage и Settings.HoldPage, включатели способов —
    /// Press Settings.MethodToggle:. Своего обработчика Click и действия жеста у кнопки
    /// нет (иначе мышь и жест исполнили бы действие дважды), и вид сам страницу
    /// не переключает: подъём Click без окна ничего не делает.
    /// </summary>
    public class FlowMiscButtonsTests
    {
        private const double RootWidth = 1320.0;

        private const double RootHeight = 780.0;

        /// <summary>Хром на сетке корневого размера: Show и перестройки работают без окна.</summary>
        private static PreGameChrome BuildChrome()
        {
            var chrome = new PreGameChrome();
            var area = new Grid { Width = RootWidth, Height = RootHeight };
            area.Children.Add(chrome.Root);
            area.Measure(new Size(RootWidth, RootHeight));
            area.Arrange(new Rect(0, 0, RootWidth, RootHeight));
            area.UpdateLayout();
            return chrome;
        }

        /// <summary>Нажатие кнопки мышью как в старых проверках: подъём ClickEvent.</summary>
        private static void Click(FrameworkElement button)
        {
            button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        }

        /// <summary>«−» и «+» несут Press с целями Settings.HoldStep:-1 и Settings.HoldStep:1,
        /// действия жеста нет, подъём Click события окна не поднимает.</summary>
        [Fact]
        public void StepButtons_DeclarePressCommands_NoClickNoGesture()
        {
            StaRunner.Run(() =>
            {
                var chrome = BuildChrome();
                chrome.Show(PreGameScreen.Settings);
                var steps = new List<int>();
                chrome.SettingsHoldStepRequested += steps.Add;

                var minus = chrome.SettingsMinusButton!;
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind(minus));
                Assert.Equal(Targets.SettingsHoldStep(-1), FlowDecl.GetTarget(minus));
                Assert.Null(Gesture.GetAction(minus));
                Click(minus);

                var plus = chrome.SettingsPlusButton!;
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind(plus));
                Assert.Equal(Targets.SettingsHoldStep(1), FlowDecl.GetTarget(plus));
                Assert.Null(Gesture.GetAction(plus));
                Click(plus);
                Assert.Empty(steps);
            });
        }

        /// <summary>«›» несёт Press Settings.MethodsPage, «‹» — Press Settings.HoldPage,
        /// действий жеста нет.</summary>
        [Fact]
        public void PageButtons_DeclarePressCommands_NoGesture()
        {
            StaRunner.Run(() =>
            {
                var chrome = BuildChrome();
                chrome.Show(PreGameScreen.Settings);
                var forward = chrome.SettingsMethodsForwardButton!;
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind(forward));
                Assert.Equal(Targets.SettingsMethodsPage, FlowDecl.GetTarget(forward));
                Assert.Null(Gesture.GetAction(forward));

                chrome.ShowMethodsPage(); // страница способов, как ведёт действие окна
                var back = chrome.SettingsHoldBackButton!;
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind(back));
                Assert.Equal(Targets.SettingsHoldPage, FlowDecl.GetTarget(back));
                Assert.Null(Gesture.GetAction(back));
            });
        }

        /// <summary>Подъём Click на «›» страницу не переключает: вид сам её не показывает.</summary>
        [Fact]
        public void ForwardClick_DoesNotSwitchPageByItself()
        {
            StaRunner.Run(() =>
            {
                var chrome = BuildChrome();
                chrome.Show(PreGameScreen.Settings);
                Click(chrome.SettingsMethodsForwardButton!);
                Assert.Equal(1, chrome.SettingsPage);
            });
        }

        /// <summary>Подъём Click на «‹» страницу не переключает: вид сам её не показывает.</summary>
        [Fact]
        public void BackClick_DoesNotSwitchPageByItself()
        {
            StaRunner.Run(() =>
            {
                var chrome = BuildChrome();
                chrome.Show(PreGameScreen.Settings);
                chrome.ShowMethodsPage();
                Click(chrome.SettingsHoldBackButton!);
                Assert.Equal(2, chrome.SettingsPage);
            });
        }

        /// <summary>Включатели способов несут Press Settings.MethodToggle: с методом и новым
        /// значением (все включены — цель «...Off»), действия жеста нет, подъём Click события
        /// окна не поднимает.</summary>
        [Fact]
        public void ToggleButtons_DeclarePressCommands_NoClickNoGesture()
        {
            StaRunner.Run(() =>
            {
                var chrome = BuildChrome();
                chrome.SetTuning(new TuningSettings(2.5)); // все способы включены (S156)
                chrome.Show(PreGameScreen.Settings);
                chrome.ShowMethodsPage();
                var toggles = new List<(PreGameChrome.SettingsMethod, bool)>();
                chrome.SettingsMethodToggled += (method, value) => toggles.Add((method, value));

                foreach (var (method, _) in PreGameChrome.MethodRows)
                {
                    var button = chrome.SettingsMethodButton(method)!;
                    Assert.Equal(CommandKind.Press, FlowDecl.GetKind(button));
                    Assert.Equal(Targets.SettingsMethodToggle(method + "Off"), FlowDecl.GetTarget(button));
                    Assert.Null(Gesture.GetAction(button));
                    Click(button);
                }

                Assert.Empty(toggles);
            });
        }

        /// <summary>Цель включателя следует подаче окна (как прежняя лямбда, считавшая
        /// новое значение в момент нажатия): выключенный способ получает цель «...On».</summary>
        [Fact]
        public void ToggleTargets_FollowTuningFeed()
        {
            StaRunner.Run(() =>
            {
                var chrome = BuildChrome();
                chrome.SetTuning(new TuningSettings(2.5, nod: false, shake: true, sideArm: true, foot: true, cursorHold: true, voice: false));
                chrome.Show(PreGameScreen.Settings);
                chrome.ShowMethodsPage();
                Assert.Equal(
                    Targets.SettingsMethodToggle("NodOn"),
                    FlowDecl.GetTarget(chrome.SettingsMethodButton(PreGameChrome.SettingsMethod.Nod)!));
                Assert.Equal(
                    Targets.SettingsMethodToggle("ShakeOff"),
                    FlowDecl.GetTarget(chrome.SettingsMethodButton(PreGameChrome.SettingsMethod.Shake)!));
                Assert.Equal(
                    Targets.SettingsMethodToggle("VoiceOn"),
                    FlowDecl.GetTarget(chrome.SettingsMethodButton(PreGameChrome.SettingsMethod.Voice)!));
            });
        }
    }
}
