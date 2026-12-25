// T111f8sl27: безоконные проверки ElementMover — перенос элемента в новую панель:
// снятие с прежнего родителя и добавление в целевую панель, повтор на ту же панель
// без действия, перенос элемента без родителя, прежние дети целевой панели на месте.
// Поток STA (StaRunner), окно не создаётся.

using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Перенос элемента в панель (T111f8sl27): по факту на правило переноса.</summary>
    public class ElementMoverTests
    {
        /// <summary>(а) Элемент снимается с прежней панели и становится ребёнком целевой.</summary>
        [Fact]
        public void Move_MovesElementToTarget_AndRemovesFromOldParent()
        {
            StaRunner.Run(() =>
            {
                var oldPanel = new Canvas();
                var target = new Canvas();
                var element = new TextBlock();
                oldPanel.Children.Add(element);

                ElementMover.Move(element, target);

                Assert.Same(target, element.Parent);
                Assert.Empty(oldPanel.Children);
                Assert.Single(target.Children);
            });
        }

        /// <summary>(б) Элемент уже в целевой панели: перенос ничего не меняет.</summary>
        [Fact]
        public void Move_SkipsElementAlreadyInTarget()
        {
            StaRunner.Run(() =>
            {
                var target = new Canvas();
                var element = new TextBlock();
                target.Children.Add(element);

                ElementMover.Move(element, target);

                Assert.Same(target, element.Parent);
                Assert.Single(target.Children);
            });
        }

        /// <summary>(в) Элемент без родителя попадает в целевую панель.</summary>
        [Fact]
        public void Move_AddsElementWithoutParent()
        {
            StaRunner.Run(() =>
            {
                var target = new Canvas();
                var element = new TextBlock();

                ElementMover.Move(element, target);

                Assert.Same(target, element.Parent);
                Assert.Single(target.Children);
            });
        }

        /// <summary>(г) Прежние дети целевой панели остаются на месте, переносимый элемент
        /// добавляется в конец.</summary>
        [Fact]
        public void Move_KeepsExistingChildrenOfTarget()
        {
            StaRunner.Run(() =>
            {
                var oldPanel = new Canvas();
                var target = new Canvas();
                var kept = new TextBlock();
                var element = new TextBlock();
                target.Children.Add(kept);
                oldPanel.Children.Add(element);

                ElementMover.Move(element, target);

                Assert.Equal(2, target.Children.Count);
                Assert.Same(kept, target.Children[0]);
                Assert.Same(element, target.Children[1]);
            });
        }
    }
}
