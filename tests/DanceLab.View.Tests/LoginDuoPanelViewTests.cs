// T111f8pg4: безоконные проверки подвида панели входа вдвоём (раздел «Виды», T111f8sa):
// семь детей панели в порядке построения, панель становится ребёнком блока состояния,
// команды кнопок таблицы, скрытая панель в начале. Поток STA (StaRunner), окно не
// создаётся — как в HeaderViewTests.

using System;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид панели входа вдвоём (T111f8pg4): построение, порядок и команды.</summary>
    public class LoginDuoPanelViewTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF), окно не создаётся;
        /// блок состояния и помощники класса приходят заглушками.</summary>
        private static void Run(Action<LoginDuoPanelView, StackPanel> body)
        {
            StaRunner.Run(() =>
            {
                var loginState = new StackPanel();
                var view = new LoginDuoPanelView(loginState, BuildSideRowStub, () => new Border());
                body(view, loginState);
            });
        }

        /// <summary>Заглушка помощника рядов класса: строка и «Войти одному» в ряду,
        /// как BuildDuoSideRow.</summary>
        private static void BuildSideRowStub(StackPanel row, TextBlock line, Button solo)
        {
            line.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(line);
            row.Children.Add(solo);
        }

        /// <summary>(а) Панель содержит в порядке левый ряд, левую полосу, левое дополнение,
        /// правый ряд, правую полосу, правое дополнение и «Играть вдвоём» (T107c2).</summary>
        [Fact]
        public void Build_PanelHoldsSevenChildrenInOrder()
        {
            Run((view, loginState) =>
            {
                Assert.Equal(7, view.Panel.Children.Count);
                Assert.Same(view.DuoLeftRow, view.Panel.Children[0]);
                Assert.Same(view.DuoLeftBar, view.Panel.Children[1]);
                Assert.Same(view.DuoLeftExtra, view.Panel.Children[2]);
                Assert.Same(view.DuoRightRow, view.Panel.Children[3]);
                Assert.Same(view.DuoRightBar, view.Panel.Children[4]);
                Assert.Same(view.DuoRightExtra, view.Panel.Children[5]);
                Assert.Same(view.DuoPlayButton, view.Panel.Children[6]);
            });
        }

        /// <summary>(б) Панель становится последним ребёнком блока состояния, как в классе;
        /// в начале панель скрыта (T107c).</summary>
        [Fact]
        public void Build_PanelAddedIntoStateBlockAndHidden()
        {
            Run((view, loginState) =>
            {
                Assert.Same(view.Panel, Assert.Single(loginState.Children));
                Assert.Equal(Visibility.Collapsed, view.Panel.Visibility);
            });
        }

        /// <summary>(в) У кнопок мест, «Играть вдвоём» и вопроса — команды Press с целями
        /// таблицы, своих обработчиков нет (T111f5d2e, T110z1).</summary>
        [Fact]
        public void Build_ButtonsDeclareTableCommands()
        {
            Run((view, loginState) =>
            {
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind(view.DuoLeftSoloButton));
                Assert.Equal(Targets.DuoSolo(PlayerSide.Left.ToString()), FlowDecl.GetTarget(view.DuoLeftSoloButton));
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind(view.DuoRightSoloButton));
                Assert.Equal(Targets.DuoSolo(PlayerSide.Right.ToString()), FlowDecl.GetTarget(view.DuoRightSoloButton));
                Assert.Equal(Targets.DuoPlay, FlowDecl.GetTarget(view.DuoPlayButton));
                Assert.Equal(Targets.DuoConfirm, FlowDecl.GetTarget(view.DuoConfirmButton));
                Assert.Equal(Targets.DuoDecline, FlowDecl.GetTarget(view.DuoDeclineButton));
            });
        }
    }
}
