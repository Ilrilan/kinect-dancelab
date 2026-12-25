using System;
using DanceLab.Core.Reconstruction;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Тесты строк журнала слоя жестов GestureJournalState (T111f8sk3, T110ai1, T111f2a):
    /// строка головы, строка и часть курсора, значение hover. Без окна и без журнала на диске.</summary>
    public class GestureJournalStateTests
    {
        /// <summary>Поза без углов головы (углы NaN, T110m).</summary>
        private static ReconstructedPose PoseNoAngles()
        {
            return new ReconstructedPose(0, Array.Empty<ReconstructedJoint>());
        }

        [Fact]
        public void HeadPartWithoutAngles()
        {
            var state = new GestureJournalState();
            state.RememberPose(null);
            Assert.Equal("голова: углов нет", state.HeadPart());
            state.RememberPose(PoseNoAngles());
            Assert.Equal("голова: углов нет", state.HeadPart());
        }

        [Fact]
        public void HeadPartWithAngles()
        {
            var state = new GestureJournalState();
            state.RememberPose(PoseNoAngles().WithHeadAngles(12.34, -5.67));
            Assert.Equal("голова наклон -5.7°, поворот 12.3°", state.HeadPart());
        }

        [Fact]
        public void CursorLineHidden()
        {
            var state = new GestureJournalState();
            state.RememberStepSize(1000.0, 500.0);
            var snapshot = new CursorJournalSnapshot(false, 123.0, 45.0, true, null, 5);
            Assert.Equal("курсор скрыт, целей 0", state.CursorLine(snapshot));
        }

        [Fact]
        public void CursorLineVisibleWithoutTarget()
        {
            var state = new GestureJournalState();
            state.RememberStepSize(1000.0, 500.0);
            var snapshot = new CursorJournalSnapshot(true, 500.0, 250.0, false, null, 3);
            Assert.Equal("курсор 500 пикс, 250 пикс (0.500; 0.500), цели нет, целей 3", state.CursorLine(snapshot));
        }

        [Fact]
        public void CursorPartVisibleWithoutTarget()
        {
            var state = new GestureJournalState();
            state.RememberStepSize(1000.0, 500.0);
            var snapshot = new CursorJournalSnapshot(true, 500.0, 250.0, false, null, 0);
            Assert.Equal(" курсор 0.500,0.500, пикс 500,250, цели нет", state.CursorPart(snapshot));
        }

        [Fact]
        public void CursorPartHiddenIsEmpty()
        {
            var state = new GestureJournalState();
            var snapshot = new CursorJournalSnapshot(false, 500.0, 250.0, false, null, 0);
            Assert.Equal(string.Empty, state.CursorPart(snapshot));
        }

        [Fact]
        public void HoverValueWithoutTarget()
        {
            var state = new GestureJournalState();
            Assert.Equal("нет", state.HoverValue(false, null));
        }

        [Fact]
        public void WriteSensorLineWithoutJournalDoesNothing()
        {
            var state = new GestureJournalState();
            state.RememberPose(PoseNoAngles().WithHeadAngles(1.0, 2.0));
            state.SampleHeadTick(true);
            var snapshot = new CursorJournalSnapshot(true, 1.0, 1.0, false, null, 0);
            // журнала нет: строка такта не пишется и исключений нет (T111f2a)
            state.WriteSensorLine(null, "кадров/с 30, людей 1", snapshot);
            Assert.Equal("голова наклон 2.0°, поворот 1.0°", state.HeadPart());
        }
    }
}
