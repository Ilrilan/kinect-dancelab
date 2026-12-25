// ViewCameraLabelsTests.cs — чистые помощники подписи ракурса без окна (T111f8sl6): номер из
// кода «c0N» с чужим кодом по умолчанию 1, подпись «Ракурс N» в игре и «Ракурс c05» в отладке.
using Xunit;
using DanceLab.Player;

namespace DanceLab.View.Tests
{
    /// <summary>Код положения ракурса: разбор номера и подпись, окно не создаётся.</summary>
    public class ViewCameraLabelsTests
    {
        [Fact]
        public void ViewCameraNumber_ParsesNumberAfterPrefix()
        {
            Assert.Equal(1, ViewCameraLabels.ViewCameraNumber("c01"));
            Assert.Equal(5, ViewCameraLabels.ViewCameraNumber("c05"));
            Assert.Equal(9, ViewCameraLabels.ViewCameraNumber("c09"));
        }

        [Fact]
        public void ViewCameraNumber_AlienCodeDefaultsToOne()
        {
            Assert.Equal(1, ViewCameraLabels.ViewCameraNumber("c99")); // вне 1..9 — умолчание
            Assert.Equal(1, ViewCameraLabels.ViewCameraNumber("x"));   // короткий код
            Assert.Equal(1, ViewCameraLabels.ViewCameraNumber(""));    // пустой код
            Assert.Equal(1, ViewCameraLabels.ViewCameraNumber(null));  // значения ещё нет
        }

        [Fact]
        public void ViewLabelText_GameFormShowsNumberWithoutLeadingZero()
        {
            Assert.Equal("Ракурс 5", ViewCameraLabels.ViewLabelText("c05", gameForm: true));
            Assert.Equal("Ракурс 1", ViewCameraLabels.ViewLabelText("c01", gameForm: true));
            Assert.Equal("Ракурс 9", ViewCameraLabels.ViewLabelText("c09", gameForm: true));
        }

        [Fact]
        public void ViewLabelText_DebugFormShowsCode()
        {
            Assert.Equal("Ракурс c05", ViewCameraLabels.ViewLabelText("c05", gameForm: false));
        }
    }
}
