// CameraRowsTileNineTests.cs — подпись плитки 9 экрана «Ракурс» (ux-scene, замечание 7,
// T112z-e3-b): у девятого положения направления нет, вторая строка подписи «Ракурс 9»
// вместо пустого места (CameraRowsBuilder).

using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Плитка 9 ряда положений получает подпись «Ракурс 9» (T112z-e3-b).</summary>
    public class CameraRowsTileNineTests
    {
        /// <summary>Подпись положения 9 в однострочном тексте кнопки — «Ракурс 9».</summary>
        [Fact]
        public void PositionDirection_Nine_IsCameraNine()
        {
            Assert.Equal("Ракурс 9", CameraRowsBuilder.PositionDirection(9));
            Assert.Equal("Спереди", CameraRowsBuilder.PositionDirection(1)); // прежние подписи на месте
        }

        /// <summary>Содержимое плитки 9: номер крупно и вторая строка «Ракурс 9»,
        /// пустого места, как прежде у девятой плитки, нет.</summary>
        [Fact]
        public void MakePositionContent_Nine_ShowsNumberAndLabel()
        {
            StaRunner.Run(() =>
            {
                var content = Assert.IsType<StackPanel>(CameraRowsBuilder.MakePositionContent(9));
                Assert.Equal(2, content.Children.Count);
                var number = Assert.IsType<TextBlock>(content.Children[0]);
                Assert.Equal("9", number.Text);
                var label = Assert.IsType<TextBlock>(content.Children[1]);
                Assert.Equal("Ракурс 9", label.Text);
            });
        }
    }
}
