// Тесты текстов строк таблицы «Параметров сцены» (S117, S133): имя, значение, пометка по
// данным сцены и формат точки. Вынесено вместе с типом SceneParamRowTexts (T111f8sl22).

using System;
using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SceneParamRowTextsTests
    {
        private const string HeightRow = "Высота сенсора от пола";

        [Fact]
        public void EmptySceneGivesDashesForUnknownValues()
        {
            var rows = SceneParamRowTexts.Build(SceneSettings.Empty, double.NaN, HeightRow);
            Assert.Equal(14, rows.Count);
            Assert.Equal(("Диагональ", "65″", "внесено"), rows[0]);
            Assert.Equal((HeightRow, "—", "—"), rows[6]);
            Assert.Equal(("Наклон сенсора", "—", "—"), rows[7]);
            Assert.Equal(("Дистанция до экрана", "—", "—"), rows[8]);
            Assert.Equal(("Средняя ошибка проверки", "—", "—"), rows[9]);
            Assert.Equal(("Точка игрока", "—", "—"), rows[11]);
            Assert.Equal(("Дата проверки", "—", "—"), rows[13]);
        }

        [Fact]
        public void ManualHeightWithoutFloorShowsManualMark()
        {
            var data = new SceneSettings(50.0, null, null, double.NaN, null,
                double.NaN, null, null, null, 1.23);
            var rows = SceneParamRowTexts.Build(data, double.NaN, HeightRow);
            Assert.Equal((HeightRow, "1.23 м", "внесено руками"), rows[6]);
            Assert.Equal(("Наклон сенсора", "—", "—"), rows[7]);
        }

        [Fact]
        public void ManualHeightWithFloorAddsMeasuredNeighbour()
        {
            var data = new SceneSettings(50.0, null, new FloorInfo(1.20, 1.0, 2.0),
                double.NaN, null, double.NaN, null, null, null, 1.23);
            var rows = SceneParamRowTexts.Build(data, 1.20, HeightRow);
            Assert.Equal((HeightRow, "1.23 м (сенсор 1.20 м)", "внесено руками"), rows[6]);
            Assert.Equal(("Наклон сенсора", "тангаж 1°, крен 2°", "измерено"), rows[7]);
        }

        [Fact]
        public void DistanceRowIsPerpendicularToScreenPlane()
        {
            var screen = new ScreenPlane(new Vec3(0.0, 0.0, 2.5), 0.0, 0.0, 1.2, 0.7);
            var data = new SceneSettings(50.0, screen, null, double.NaN, new Vec3(0.3, 0.1, 0.4),
                double.NaN, null, null);
            var rows = SceneParamRowTexts.Build(data, double.NaN, HeightRow);
            Assert.Equal(("Дистанция до экрана", "2.10 м", "измерено"), rows[8]);
            Assert.Equal(("Точка игрока", "(0.30; 0.10; 0.40) м", "измерено"), rows[11]);
        }

        [Fact]
        public void PointMFormatsThreeCoordinates()
        {
            Assert.Equal("(0.00; 0.95; -1.25) м",
                SceneParamRowTexts.PointM(new Vec3(0.0, 0.95, -1.25)));
        }
    }
}
