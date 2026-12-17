using DanceLab.View;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Тесты перевода точки сцены игрока в пиксели его зоны (specs/player/trial-duel.md,
    /// Contract 2, S5): корень игрока в середине зоны, точка на полу на линии пола,
    /// масштаб общий (удвоение масштаба удваивает смещения), сдвиг RootX уводит точку
    /// в противоположную сторону. Ожидания буквальные.
    /// </summary>
    public class ZoneProjectionTests
    {
        [Fact]
        public void PlayerRoot_ProjectsToZoneMiddle()
        {
            var frame = new ZoneFrame(scale: 200, floorY: 500, rootX: 0.3);

            var point = ZoneProjection.Project(frame, zoneWidth: 640, x: 0.3, y: 1.0);

            Assert.Equal(320, point.X, 12);
            Assert.Equal(300, point.Y, 12);
        }

        [Fact]
        public void PointOnFloor_ProjectsToFloorLine()
        {
            var frame = new ZoneFrame(scale: 200, floorY: 500, rootX: 0.3);

            var point = ZoneProjection.Project(frame, zoneWidth: 640, x: -1.0, y: 0.0);

            Assert.Equal(500, point.Y, 12);
        }

        [Fact]
        public void DoublingScale_DoublesOffsetsFromMiddleAndFloor()
        {
            // Точка в 0.5 м правее корня и в 0.5 м над полом; зона 600, середина 300, пол 480
            var frame1 = new ZoneFrame(scale: 100, floorY: 480, rootX: 0.0);
            var point1 = ZoneProjection.Project(frame1, 600, x: 0.5, y: 0.5);
            Assert.Equal(350, point1.X, 12);
            Assert.Equal(430, point1.Y, 12);

            var frame2 = new ZoneFrame(scale: 200, floorY: 480, rootX: 0.0);
            var point2 = ZoneProjection.Project(frame2, 600, x: 0.5, y: 0.5);
            Assert.Equal(400, point2.X, 12);
            Assert.Equal(380, point2.Y, 12);
        }

        [Fact]
        public void RootShiftHalfMeter_PointShiftsOppositeByHalfMeter()
        {
            // Точка в 1.0 м правее нуля: при RootX 0 она на 100 px правее середины,
            // при RootX 0.5 — на 50 px правее, то есть ушла на 0.5 м влево
            var frame1 = new ZoneFrame(scale: 100, floorY: 500, rootX: 0.0);
            var point1 = ZoneProjection.Project(frame1, 600, x: 1.0, y: 0.0);
            Assert.Equal(400, point1.X, 12);

            var frame2 = new ZoneFrame(scale: 100, floorY: 500, rootX: 0.5);
            var point2 = ZoneProjection.Project(frame2, 600, x: 1.0, y: 0.0);
            Assert.Equal(350, point2.X, 12);
        }
    }
}
