// T111f8sl30: проверка формата счётчика точек полной настройки сцены (SceneSetupCounterFormat,
// вынесен из PreGameChrome.SceneSetup.cs): «N из M» при положительном shown, пусто при 0
// и при отрицательном. Без окна, чистая функция.

using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Формат счётчика точек полной настройки (S112, T110s2, T111f8sl30).</summary>
    public class SceneSetupCounterFormatTests
    {
        /// <summary>Положительный shown: текст «N из M» инвариантно.</summary>
        [Fact]
        public void Of_PositiveShown_FormatsPair()
        {
            Assert.Equal("2 из 5", SceneSetupCounterFormat.Of(2, 5));
        }

        /// <summary>shown 0: пустая строка (счётчик скрыт).</summary>
        [Fact]
        public void Of_ZeroShown_ReturnsEmpty()
        {
            Assert.Equal(string.Empty, SceneSetupCounterFormat.Of(0, 5));
        }

        /// <summary>Отрицательный shown счётчиком не показывается: пустая строка.</summary>
        [Fact]
        public void Of_NegativeShown_ReturnsEmpty()
        {
            Assert.Equal(string.Empty, SceneSetupCounterFormat.Of(-1, 5));
        }
    }
}
