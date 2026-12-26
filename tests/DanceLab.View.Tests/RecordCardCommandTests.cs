// T111f5d2i: безоконные проверки карточки записи на «Записях» (specs/player/
// architecture.md, T111f5d2i): карточка объявляет команду Press Record.Open:Seq
// первого исполнения и не несёт действия жеста (Gesture.SetAction) и своего обработчика
// мыши; нажатие карточки тем же событием мыши (MouseLeftButtonDown) доходит до
// PointerInput через корень и подаёт Press с той же целью и источником Pointer.
// Экран строится в потоке STA без окна (StaRunner); каталог — RecordCatalog.LoadGame по
// спеке (LayoutFitsCatalogData.GameCatalogInto), как в проверках раскладки.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Карточка записи объявляет команду Record.Open (T111f5d2i): без обработчика
    /// мыши и действия жеста; путь мыши — общий PointerInput.</summary>
    public class RecordCardCommandTests
    {
        /// <summary>Рамки с объявленной командой: Border с FlowDecl.Kind в поддереве.</summary>
        private static IEnumerable<Border> CardsWithCommand(DependencyObject root)
        {
            var count = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is Border border && FlowDecl.GetKind(border) != null)
                {
                    yield return border;
                }

                foreach (var nested in CardsWithCommand(child))
                {
                    yield return nested;
                }
            }
        }

        /// <summary>Каталог игры и экран «Записи» (S144): вкладка базовых стиля LO.</summary>
        private static (PreGameChrome Chrome, List<RecordEntry> Catalog) RecordsScreen()
        {
            var chrome = new PreGameChrome();
            var catalog = LayoutFitsCatalogData.GameCatalogInto(chrome);
            chrome.Show(PreGameScreen.Records);
            return (chrome, catalog);
        }

        /// <summary>1. Карточка записи: команда Press Record.Open:Seq первого исполнения,
        /// Seq из каталога; действия жеста нет.</summary>
        [Fact]
        public void Card_DeclaresPressRecordOpen_WithoutGestureAction()
        {
            StaRunner.Run(() =>
            {
                var (chrome, catalog) = RecordsScreen();
                var cards = CardsWithCommand(chrome.GestureRoot!).ToList();
                Assert.True(cards.Count > 0, "карточки с командой не найдены на «Записях»");
                foreach (var card in cards)
                {
                    Assert.Equal(CommandKind.Press, FlowDecl.GetKind(card));
                    var target = FlowDecl.GetTarget(card);
                    Assert.StartsWith(Targets.RecordOpenPrefix, target);
                    var seq = target.Substring(Targets.RecordOpenPrefix.Length);
                    Assert.Contains(catalog, e => e.Seq == seq); // первое исполнение своей связки
                }
            });
        }

        /// <summary>Кнопки ступеней скорости на построенной карточке записи несут команду
        /// Press с целью Speed:<значение> (T111f11c, S5).</summary>
        [Fact]
        public void Card_SpeedSteps_DeclarePressSpeedCommands()
        {
            StaRunner.Run(() =>
            {
                var (chrome, catalog) = RecordsScreen();
                chrome.SetRecord(catalog[0]);
                chrome.Show(PreGameScreen.Record);
                var speedButtons = new List<Button>();
                CollectSpeedButtons(chrome.GestureRoot!, speedButtons);
                Assert.Equal(4, speedButtons.Count); // ступени 0,5×, 1×, 1,5×, 2×
                foreach (var button in speedButtons)
                {
                    Assert.Equal(CommandKind.Press, FlowDecl.GetKind(button));
                    Assert.StartsWith(Targets.SpeedPrefix, FlowDecl.GetTarget(button));
                }
            });
        }

        private static void CollectSpeedButtons(DependencyObject node, List<Button> buttons)
        {
            var count = VisualTreeHelper.GetChildrenCount(node);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(node, i);
                if (child is Button button && (FlowDecl.GetTarget(button) ?? string.Empty)
                    .StartsWith(Targets.SpeedPrefix, StringComparison.Ordinal))
                {
                    buttons.Add(button);
                }

                CollectSpeedButtons(child, buttons);
            }
        }

        /// <summary>2. Нажатие карточки тем же событием мыши: PointerInput на корне подаёт
        /// Press с целью карточки и источником Pointer (маршрут прямой — событие подаётся
        /// на корне, Source карточка).</summary>
        [Fact]
        public void Card_MouseDownAtRoot_SubmitsPressWithPointerSource()
        {
            StaRunner.Run(() =>
            {
                var (chrome, catalog) = RecordsScreen();
                var card = CardsWithCommand(chrome.GestureRoot!).First();
                var target = FlowDecl.GetTarget(card);
                var commands = new List<FlowCommand>();
                var input = new UserInput(
                    commands.Add,
                    action => action(),
                    new InputOptions { Mode = UiMode.Game });
                var root = new Grid();
                using var source = new PointerInput(root, input);
                root.Children.Add(chrome.GestureRoot!);

                root.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Left)
                {
                    RoutedEvent = UIElement.MouseLeftButtonDownEvent,
                    Source = card,
                });

                var command = Assert.Single(commands);
                Assert.Equal(CommandKind.Press, command.Kind);
                Assert.Equal(target, command.TargetId);
                Assert.Equal(FlowSource.Pointer, command.Source);
            });
        }
    }
}
