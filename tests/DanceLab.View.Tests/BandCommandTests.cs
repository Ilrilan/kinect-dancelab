// T111f5d2b: безоконные проверки кнопки полосы с командой вместо действия
// (specs/player/trial-architecture.md, T111f5d2b): Band.SetBand объявляет на такой кнопке
// FlowDecl вид и цель и не присоединяет ни обработчика Click, ни Gesture.SetAction — мышь
// и жест ведёт таблица переходов; кнопка с действием работает как раньше. Поток STA
// (StaRunner), окно не создаётся — как в BandTests.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Кнопка полосы с командой (T111f5d2b): вид и цель через FlowDecl, без своего
    /// обработчика и жеста; кнопка с действием — команда не объявлена, действие звано по клику.</summary>
    public class BandCommandTests
    {
        /// <summary>Размеры площади тестов («Считалка», как в BandTests).</summary>
        private const double RootWidth = 1320.0;
        private const double RootHeight = 780.0;

        /// <summary>Счётчик связи с рамкой: пересчёт метрик после операций полосы.</summary>
        private sealed class Counters
        {
            public int Metrics;
            public int Clicks;
        }

        /// <summary>Полоса строится и вызывается в одном STA-потоке (владение WPF): корень
        /// измерен и разложен под заданный размер, связь с рамкой — счётчик метрик.</summary>
        private static (Band Band, RootGrid Root, Counters Counters) Build(double width, double height)
        {
            var counters = new Counters();
            var root = new RootGrid();
            root.Measure(new Size(width, height));
            root.Arrange(new Rect(0, 0, width, height));
            var band = new Band(root, () => counters.Metrics++);
            return (band, root, counters);
        }

        /// <summary>(а) Кнопка с командой: SetBand объявляет вид и цель через FlowDecl
        /// (GetKind, GetTarget), жест-действие не присоединено, Tag «band-target».</summary>
        [Fact]
        public void SetBand_CommandButton_DeclaresKindAndTarget_WithoutGestureAction()
        {
            StaRunner.Run(() =>
            {
                var (band, root, counters) = Build(RootWidth, RootHeight);
                band.SetBand(false, new BandItem("К трекам", CommandKind.ToTracks, "tracks"));
                var button = Assert.Single(band.BandButtons);
                Assert.Equal(CommandKind.ToTracks, FlowDecl.GetKind(button));
                Assert.Equal("tracks", FlowDecl.GetTarget(button));
                Assert.Null(Gesture.GetAction(button));
                Assert.Equal("band-target", button.Tag);
                Assert.Equal(1, counters.Metrics);
            });
        }

        /// <summary>(б) Кнопка с командой вне целей жеста (isTarget: false): Tag «no-gesture»,
        /// вид и цель объявлены как у цели.</summary>
        [Fact]
        public void SetBand_CommandButton_NotTarget_MarksNoGesture()
        {
            StaRunner.Run(() =>
            {
                var (band, root, counters) = Build(RootWidth, RootHeight);
                band.SetBand(false, new BandItem("Назад", CommandKind.Back, "header-back", isTarget: false));
                var button = Assert.Single(band.BandButtons);
                Assert.Equal(CommandKind.Back, FlowDecl.GetKind(button));
                Assert.Equal("header-back", FlowDecl.GetTarget(button));
                Assert.Equal("no-gesture", button.Tag);
            });
        }

        /// <summary>(в) Клик мышью по кнопке с командой: своего обработчика нет, счётчик
        /// не растёт — иначе действие выполнилось бы дважды (контракт T111f5d2b).</summary>
        [Fact]
        public void SetBand_CommandButton_Click_RaisesNoHandlers()
        {
            StaRunner.Run(() =>
            {
                var (band, root, counters) = Build(RootWidth, RootHeight);
                band.SetBand(false, new BandItem("К трекам", CommandKind.ToTracks, "tracks"));
                var button = Assert.Single(band.BandButtons);
                button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
                Assert.Equal(0, counters.Clicks);
            });
        }

        /// <summary>(г) Кнопка с действием: вид команды не объявлен (GetKind null),
        /// действие присоединено как раньше (Gesture.GetAction возвращает его).</summary>
        [Fact]
        public void SetBand_ActionButton_NoCommandKind_ActionAttached()
        {
            StaRunner.Run(() =>
            {
                var (band, root, counters) = Build(RootWidth, RootHeight);
                Action action = () => counters.Clicks++;
                band.SetBand(false, new BandItem("Стиль", action));
                var button = Assert.Single(band.BandButtons);
                Assert.Null(FlowDecl.GetKind(button));
                Assert.Null(FlowDecl.GetTarget(button));
                Assert.Same(action, Gesture.GetAction(button));
                Assert.Equal("band-target", button.Tag);
            });
        }

        /// <summary>(д) Клик мышью по кнопке с действием: обработчик зван, как раньше.</summary>
        [Fact]
        public void SetBand_ActionButton_Click_InvokesHandler()
        {
            StaRunner.Run(() =>
            {
                var (band, root, counters) = Build(RootWidth, RootHeight);
                band.SetBand(false, new BandItem("Стиль", () => counters.Clicks++));
                var button = Assert.Single(band.BandButtons);
                button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
                Assert.Equal(1, counters.Clicks);
            });
        }

        /// <summary>(е) Конструкторы BandItem: старые (с Action) оставляют Kind и Target null;
        /// новые (с командой) несут вид и цель без действия, view-вариант — цель жеста по умолчанию.</summary>
        [Fact]
        public void BandItem_Constructors_CommandAndAction()
        {
            StaRunner.Run(() =>
            {
                var actionItem = new BandItem("Стиль", null, selected: true, isTarget: false);
            Assert.Null(actionItem.Kind);
            Assert.Null(actionItem.Target);
            Assert.Null(actionItem.View);
            Assert.True(actionItem.Selected);
            Assert.False(actionItem.IsTarget);

            var viewItem = new BandItem("Стиль", (Action?)null, new TextBlock());
            Assert.Null(viewItem.Kind);
            Assert.Null(viewItem.Target);
            Assert.NotNull(viewItem.View);
            Assert.True(viewItem.IsTarget);

            var commandItem = new BandItem("К трекам", CommandKind.ToTracks, "tracks", selected: true, isTarget: false);
            Assert.Equal(CommandKind.ToTracks, commandItem.Kind);
            Assert.Equal("tracks", commandItem.Target);
            Assert.Null(commandItem.Click);
            Assert.Null(commandItem.View);
            Assert.True(commandItem.Selected);
            Assert.False(commandItem.IsTarget);

            var commandWithView = new BandItem("Ракурс", CommandKind.Press, "pose-top", new TextBlock(), selected: true);
            Assert.Equal(CommandKind.Press, commandWithView.Kind);
            Assert.Equal("pose-top", commandWithView.Target);
            Assert.Null(commandWithView.Click);
            Assert.NotNull(commandWithView.View);
            Assert.True(commandWithView.IsTarget);
            });
        }
    }
}
