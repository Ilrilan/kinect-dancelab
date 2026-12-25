// T111f8pg1: безоконные проверки подвида экрана обучения (specs/player/trial-layout-gesture.md,
// «Обучение», T109ze): панель наставника в корне, порядок детей сцены и слоя курсора, колонка
// текста шага, кнопки ряда 2. Поток STA (StaRunner), окно не создаётся — как в PausePillViewTests.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид экрана обучения (T111f8pg1): построение и размещения.</summary>
    public class TutorialViewTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF), окно не создаётся;
        /// родитель и готовые элементы приходят параметрами, точки строит счётчик-делегат.</summary>
        private static void Run(Action<TutorialView, RootGrid, StackPanel, TextBlock, int> body)
        {
            StaRunner.Run(() =>
            {
                var root = new RootGrid();
                var info = new StackPanel();
                var title = new TextBlock();
                var dotsPanel = new StackPanel();
                var dotsCalls = 0;
                var view = new TutorialView(root, info, title, dotsPanel, () => dotsCalls++);
                body(view, root, info, title, dotsCalls);
            });
        }

        /// <summary>(а) Построение: панель наставника в корне (строка 2, span 3), внутри —
        /// подмостки с сценой и текст удержания (T109ze).</summary>
        [Fact]
        public void Build_PutsMentorPanelIntoRootWithStageAndHoldText()
        {
            Run((view, root, info, title, dots) =>
            {
                var panel = view.MentorPanel;
                Assert.Single(root.Children);
                Assert.Same(panel, root.Children[0]);
                Assert.Equal(2, Grid.GetRow(panel));
                Assert.Equal(3, Grid.GetRowSpan(panel));
                var host = (Grid)panel.Child;
                Assert.Equal(2, host.Children.Count);
                var stage = (Grid)host.Children[0];
                Assert.Same(view.Scene, stage.Children[0]);
                Assert.Same(view.CursorLayer, stage.Children[1]);
                Assert.Same(view.HoldText, host.Children[1]);
            });
        }

        /// <summary>(б) Слой курсора: пунктир под кольцом (порядок детей прежний), текст
        /// удержания скрыт и прижат к низу подмостков (S137, T109ze).</summary>
        [Fact]
        public void Build_CursorLayerOrderAndHoldTextHidden()
        {
            Run((view, root, info, title, dots) =>
            {
                Assert.Equal(2, view.CursorLayer.Children.Count);
                Assert.Same(view.CursorLine, view.CursorLayer.Children[0]);
                Assert.Same(view.CursorRing, view.CursorLayer.Children[1]);
                Assert.Equal(Visibility.Collapsed, view.HoldText.Visibility);
                Assert.Equal(HorizontalAlignment.Center, view.HoldText.HorizontalAlignment);
                Assert.Equal(VerticalAlignment.Bottom, view.HoldText.VerticalAlignment);
            });
        }

        /// <summary>(в) Колонка текста шага: заголовок, пояснение (перенос строк), точки,
        /// подпись оставшихся шагов; делегат точек вызван один раз (T109ze, S157).</summary>
        [Fact]
        public void Build_StepColumnChildrenOrderAndBuildDotsCalled()
        {
            Run((view, root, info, title, dots) =>
            {
                Assert.Equal(4, info.Children.Count);
                Assert.Same(title, info.Children[0]);
                Assert.Same(view.Caption, info.Children[1]);
                Assert.Same(view.DotsPanel, info.Children[2]);
                Assert.Same(view.StepsLeft, info.Children[3]);
                Assert.Equal(1, dots);
                Assert.Equal(TextWrapping.Wrap, view.Caption.TextWrapping);
            });
        }

        /// <summary>(г) Кнопка «Пропустить»: команда Press и цель TutorialSkip (T111f5d2e).</summary>
        [Fact]
        public void Build_SkipButtonTargetsTutorialSkip()
        {
            Run((view, root, info, title, dots) =>
            {
                Assert.NotNull(view.SkipButton);
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind(view.SkipButton!));
                Assert.Equal(Targets.TutorialSkip, FlowDecl.GetTarget(view.SkipButton!));
            });
        }

        /// <summary>(д) Учебная кнопка «Нажмите жестом» скрыта до первой перестройки панели шага.</summary>
        [Fact]
        public void Build_PracticeButtonCollapsed()
        {
            Run((view, root, info, title, dots) =>
            {
                Assert.NotNull(view.PracticeButton);
                Assert.Equal(Visibility.Collapsed, view.PracticeButton!.Visibility);
            });
        }
    }
}
