using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Тесты выбора цели GestureSelection (T111f8sk3, S74, S95): выбор по индексу
    /// ореола, ореол выбранного элемента, список ореолов. Без окна; WPF-элементы в STA.</summary>
    public class GestureSelectionTests
    {
        /// <summary>Две цели: кнопки без раскладки, границы заданы напрямую.</summary>
        private static GestureTarget[] Targets()
        {
            var left = new Button();
            var right = new Button();
            return new[]
            {
                new GestureTarget(left, new Rect(10, 10, 100, 40)),
                new GestureTarget(right, new Rect(200, 10, 100, 40)),
            };
        }

        [Fact]
        public void SelectMapsIndexToElement()
        {
            StaRunner.Run(() =>
            {
                var targets = Targets();
                var selection = new GestureSelection();
                selection.Select(1, targets);
                Assert.Same(targets[1].Element, selection.Element);
                Assert.Equal(1, selection.Index);
            });
        }

        [Fact]
        public void SelectNoneClearsElement()
        {
            StaRunner.Run(() =>
            {
                var selection = new GestureSelection();
                selection.Select(0, Targets());
                selection.SelectNone();
                Assert.Null(selection.Element);
                Assert.Equal(-1, selection.Index);
            });
        }

        [Fact]
        public void SelectOutOfRangeGivesNull()
        {
            StaRunner.Run(() =>
            {
                var selection = new GestureSelection();
                selection.Select(7, Targets());
                Assert.Null(selection.Element);
                Assert.Equal(7, selection.Index);
            });
        }

        [Fact]
        public void SetHalosConvertsZonesToRects()
        {
            StaRunner.Run(() =>
            {
                var selection = new GestureSelection();
                selection.SetHalos(new[] { new Zone(10, 20, 30, 40), new Zone(50, 60, 70, 80) });
                Assert.Equal(2, selection.HaloCount);
                Assert.Equal(new Rect(10, 20, 30, 40), selection.HaloBounds[0]);
                Assert.Equal(new Rect(50, 60, 70, 80), selection.HaloBounds[1]);
            });
        }

        [Fact]
        public void BoundsComeFromHaloOfSelectedIndex()
        {
            StaRunner.Run(() =>
            {
                var targets = Targets();
                var selection = new GestureSelection();
                selection.SetHalos(new[] { new Zone(0, 0, 50, 50), new Zone(100, 0, 60, 50) });
                selection.Select(1, targets);
                Assert.Equal(new Rect(100, 0, 60, 50), selection.Bounds);
            });
        }

        [Fact]
        public void ClearHalosEmptiesList()
        {
            StaRunner.Run(() =>
            {
                var selection = new GestureSelection();
                selection.SetHalos(new[] { new Zone(0, 0, 10, 10) });
                selection.ClearHalos();
                Assert.Equal(0, selection.HaloCount);
                Assert.Empty((IReadOnlyList<Rect>)selection.HaloBounds);
            });
        }
    }
}
