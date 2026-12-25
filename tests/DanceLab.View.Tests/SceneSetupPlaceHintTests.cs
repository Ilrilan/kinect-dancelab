// T111f8sl2: безоконная проверка SceneSetupPlaceHint — заголовок и вторая строка шага
// места настройки сцены (вынесено из SceneSetupFeature: UpdateSceneSetupPlaceHint).
// Окно не создаётся.

using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>SceneSetupPlaceHint: в зоне «Стойте на месте», вне зоны «Осталось N см»,
    /// человека нет — вся дистанция места.</summary>
    public class SceneSetupPlaceHintTests
    {
        [Fact]
        public void InZoneLeft_ShowsStay()
        {
            var (title, line) = SceneSetupPlaceHint.Lines(SceneSetupPlace.Left, 0.5);

            Assert.Equal("Сместитесь на шаг влево", title);
            Assert.Equal("Стойте на месте", line);
        }

        [Fact]
        public void InZoneRight_ShowsStay()
        {
            var (title, line) = SceneSetupPlaceHint.Lines(SceneSetupPlace.Right, -0.6);

            Assert.Equal("Сместитесь на шаг вправо", title);
            Assert.Equal("Стойте на месте", line);
        }

        [Fact]
        public void InZoneCenter_ShowsStay()
        {
            var (title, line) = SceneSetupPlaceHint.Lines(SceneSetupPlace.Center, 0.0);

            Assert.Equal("Вернитесь в центр", title);
            Assert.Equal("Стойте на месте", line);
        }

        [Fact]
        public void OutOfZoneLeft_ShowsRemaining()
        {
            var (title, line) = SceneSetupPlaceHint.Lines(SceneSetupPlace.Left, 0.0);

            Assert.Equal("Сместитесь на шаг влево", title);
            Assert.Equal("Осталось 40 см", line);
        }

        [Fact]
        public void OutOfZoneRight_PastZone_ShowsZeroRemaining()
        {
            var (_, line) = SceneSetupPlaceHint.Lines(SceneSetupPlace.Right, 0.1);

            Assert.Equal("Осталось 0 см", line);
        }

        [Fact]
        public void NoPerson_ShowsFullPlaceDistance()
        {
            var (_, line) = SceneSetupPlaceHint.Lines(SceneSetupPlace.Left, null);
            Assert.Equal("Осталось 40 см", line);

            var (centerTitle, centerLine) = SceneSetupPlaceHint.Lines(SceneSetupPlace.Center, null);
            Assert.Equal("Вернитесь в центр", centerTitle);
            Assert.StartsWith("Осталось", centerLine);
        }
    }
}
