// T111f8aj: тексты настройки сцены SceneSetupTexts (вынесены из Features/SceneSetupFeature.cs
// и MainWindow.cs, specs/player/trial-architecture.md): имена мест, строка круга, заголовки
// шага места, строки возврата в зону, остаток в сантиметрах, дословные константы. Без окна.

using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Тексты настройки сцены (T111f8aj, S113, S128, T110af3b): таблицы по трём
    /// местам, формат строки круга, округление остатка вверх до пяти сантиметров.</summary>
    public class SceneSetupTextsTests
    {
        /// <summary>Имя места круга: лево, право, центр.</summary>
        [Fact]
        public void PlaceName_ReturnsLeftRightCenter()
        {
            Assert.Equal("лево", SceneSetupTexts.PlaceName(SceneSetupPlace.Left));
            Assert.Equal("право", SceneSetupTexts.PlaceName(SceneSetupPlace.Right));
            Assert.Equal("центр", SceneSetupTexts.PlaceName(SceneSetupPlace.Center));
        }

        /// <summary>Строка круга: «Круг 1 из 2 · центр».</summary>
        [Fact]
        public void PassLine_FormatsRoundOfMaxWithPlace()
        {
            Assert.Equal("Круг 1 из 2 · центр", SceneSetupTexts.PassLine(1, 2, SceneSetupPlace.Center));
        }

        /// <summary>Заголовки шага места: куда сместиться, по трём местам.</summary>
        [Fact]
        public void PlaceTitle_ReturnsShiftTitles()
        {
            Assert.Equal("Сместитесь на шаг влево", SceneSetupTexts.PlaceTitle(SceneSetupPlace.Left));
            Assert.Equal("Сместитесь на шаг вправо", SceneSetupTexts.PlaceTitle(SceneSetupPlace.Right));
            Assert.Equal("Вернитесь в центр", SceneSetupTexts.PlaceTitle(SceneSetupPlace.Center));
        }

        /// <summary>Строки возврата в зону на шаге показов, по трём местам.</summary>
        [Fact]
        public void ZoneReturnText_ReturnsReturnLines()
        {
            Assert.Equal("Вернитесь на шаг влево", SceneSetupTexts.ZoneReturnText(SceneSetupPlace.Left));
            Assert.Equal("Вернитесь на шаг вправо", SceneSetupTexts.ZoneReturnText(SceneSetupPlace.Right));
            Assert.Equal("Вернитесь в центр", SceneSetupTexts.ZoneReturnText(SceneSetupPlace.Center));
        }

        /// <summary>Вторая строка шага места: остаток округляется вверх до пяти сантиметров.</summary>
        [Fact]
        public void PlaceRemainingText_RoundsUpToFiveCentimeters()
        {
            Assert.Equal("Осталось 25 см", SceneSetupTexts.PlaceRemainingText(0.204));
            Assert.Equal("Осталось 20 см", SceneSetupTexts.PlaceRemainingText(0.2));
            Assert.Equal("Осталось 0 см", SceneSetupTexts.PlaceRemainingText(0.0));
        }

        /// <summary>Подсказка шага показов и «Стойте на месте» — дословные строки.</summary>
        [Fact]
        public void HintPoints_AndPlaceStay_AreVerbatim()
        {
            Assert.Equal("Покажите рукой на точку и держите, пока не заполнится кольцо",
                SceneSetupTexts.SceneSetupHintPoints);
            Assert.Equal("Стойте на месте", SceneSetupTexts.SceneSetupPlaceStay);
        }
    }
}
