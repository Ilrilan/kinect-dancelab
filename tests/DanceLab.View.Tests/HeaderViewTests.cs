// T111f8pg2: безоконные проверки подвида шапки экранов до игры (specs/player/architecture.md,
// раздел «Виды», T111f8sa): «‹ Назад» и хлебные крошки в шапке, правый ряд и порядок пяти
// элементов, блок голоса с полосой уровня, начальные видимости, команды, ряд 0 корневой
// сетки. Поток STA (StaRunner), окно не создаётся — как в TutorialViewTests.

using System;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид шапки экранов до игры (T111f8pg2): построение и размещения.</summary>
    public class HeaderViewTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF), окно не создаётся;
        /// родители root и header приходят параметрами.</summary>
        private static void Run(Action<HeaderView, RootGrid, Grid> body)
        {
            StaRunner.Run(() =>
            {
                var root = new RootGrid();
                var header = new Grid();
                var view = new HeaderView(root, header);
                body(view, root, header);
            });
        }

        /// <summary>(а) «‹ Назад», хлебные крошки, правый ряд и крупная строка услышанной
        /// фразы стоят в шапке в этом порядке (S142; ux-login 7, T112z-e3-b).</summary>
        [Fact]
        public void Build_PutsBackButtonAndBreadcrumbsIntoHeaderInOrder()
        {
            Run((view, root, header) =>
            {
                Assert.Equal(4, header.Children.Count);
                Assert.Same(view.BackButton, header.Children[0]);
                Assert.Same(view.Breadcrumbs, header.Children[1]);
                Assert.Same(view.RightPanel, header.Children[2]);
                Assert.Same(view.HeardPhrase, header.Children[3]);
            });
        }

        /// <summary>(б) Правый ряд содержит пять элементов в порядке: микрофон, блок голоса,
        /// звук обучения, плашка профиля, отладка (S142).</summary>
        [Fact]
        public void Build_RightPanelHoldsFiveElementsInOrder()
        {
            Run((view, root, header) =>
            {
                Assert.Equal(5, view.RightPanel.Children.Count);
                Assert.Same(view.VoiceButton, view.RightPanel.Children[0]);
                Assert.Same(view.VoiceBox, view.RightPanel.Children[1]);
                Assert.Same(view.TutorialSoundButton, view.RightPanel.Children[2]);
                Assert.Same(view.ProfileButton, view.RightPanel.Children[3]);
                Assert.Same(view.GearButton, view.RightPanel.Children[4]);
            });
        }

        /// <summary>(в) Блок голоса содержит текст и полосу уровня, полоса уровня держит
        /// заполнение (S88).</summary>
        [Fact]
        public void Build_VoiceBoxHoldsTextAndTrackWithFill()
        {
            Run((view, root, header) =>
            {
                Assert.Equal(2, view.VoiceBox.Children.Count);
                Assert.Same(view.VoiceText, view.VoiceBox.Children[0]);
                var track = Assert.IsType<Border>(view.VoiceBox.Children[1]);
                Assert.Same(view.VoiceLevelFill, track.Child);
            });
        }

        /// <summary>(г) Начальные видимости: микрофон, блок голоса и звук обучения скрыты
        /// (до первого Show экранов).</summary>
        [Fact]
        public void Build_VoiceAndTutorialSoundHiddenInitially()
        {
            Run((view, root, header) =>
            {
                Assert.Equal(Visibility.Collapsed, view.VoiceButton.Visibility);
                Assert.Equal(Visibility.Collapsed, view.VoiceBox.Visibility);
                Assert.Equal(Visibility.Collapsed, view.TutorialSoundButton.Visibility);
            });
        }

        /// <summary>(д) Команда «назад» — Back; у плашки профиля команда Press и цель
        /// ProfileOpen, своего обработчика нет (T111f2c2, T111f5d2f).</summary>
        [Fact]
        public void Build_BackCommandAndProfilePlateTargets()
        {
            Run((view, root, header) =>
            {
                Assert.Equal(CommandKind.Back, FlowDecl.GetKind(view.BackButton));
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind(view.ProfileButton));
                Assert.Equal(Targets.ProfileOpen, FlowDecl.GetTarget(view.ProfileButton));
            });
        }

        /// <summary>(е) Шапка стоит в ряду 0 корневой сетки и единственная в корне (S142).</summary>
        [Fact]
        public void Build_HeaderSitsInRowZeroOfRoot()
        {
            Run((view, root, header) =>
            {
                Assert.Single(root.Children);
                Assert.Same(header, root.Children[0]);
                Assert.Equal(0, Grid.GetRow(header));
            });
        }
    }
}
