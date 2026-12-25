using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Поверхность TrackerKeys (T111f8sl5): значения параметра --tracker в индексы
    /// списка сенсоров: kinect, nuitrack-native, nuitrack-ai (nuitrack то же, что nuitrack-ai).
    /// Вынесено из MainWindow.Capture.cs (IndexOfTracker).</summary>
    public class TrackerKeysTests
    {
        [Fact]
        public void IndexOf_Kinect_IsZero()
        {
            Assert.Equal(0, TrackerKeys.IndexOf("kinect"));
        }

        [Fact]
        public void IndexOf_NuitrackNative_IsOne()
        {
            Assert.Equal(1, TrackerKeys.IndexOf("nuitrack-native"));
        }

        [Fact]
        public void IndexOf_NuitrackAndAi_AreTwo()
        {
            Assert.Equal(2, TrackerKeys.IndexOf("nuitrack"));
            Assert.Equal(2, TrackerKeys.IndexOf("nuitrack-ai"));
        }

        [Fact]
        public void IndexOf_UnknownName_IsZero()
        {
            Assert.Equal(0, TrackerKeys.IndexOf("openni"));
        }
    }
}
