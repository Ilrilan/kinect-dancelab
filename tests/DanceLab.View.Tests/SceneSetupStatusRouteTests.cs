// T111f8sl30: проверка маршрута строки состояния шагов полной настройки сцены
// (SceneSetupStatusRoute, вынесен из PreGameChrome.SceneSetup.cs): на шаге показов
// в границах экрана настройки текст идёт в подпись колонки, иначе в строку подсказки.
// Без окна, чистая функция.

using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Маршрут строки состояния шагов настройки (S112, T110s2, T111f8sl30).</summary>
    public class SceneSetupStatusRouteTests
    {
        /// <summary>Экран настройки и шаг показов: текст идёт в подпись «Точка N из 5».</summary>
        [Fact]
        public void ToPointLine_OnPointsStep_True()
        {
            Assert.True(SceneSetupStatusRoute.ToPointLine(true, PreGameChrome.SceneSetupStep.Points));
        }

        /// <summary>Другой шаг настройки: текст идёт в строку подсказки.</summary>
        [Fact]
        public void ToPointLine_OnOtherStep_False()
        {
            Assert.False(SceneSetupStatusRoute.ToPointLine(true, PreGameChrome.SceneSetupStep.Diagonal));
        }

        /// <summary>Шаг показов вне экрана настройки: текст идёт в строку подсказки.</summary>
        [Fact]
        public void ToPointLine_OffScreen_False()
        {
            Assert.False(SceneSetupStatusRoute.ToPointLine(false, PreGameChrome.SceneSetupStep.Points));
        }
    }
}
