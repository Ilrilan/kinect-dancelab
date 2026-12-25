// T111f8sh1, шаг 2: проверка вынесенного выбора индекса трекера по имени
// (tools/sensor_view, CommandLineRunner.IndexOfTracker). Чистая функция, окно и сенсор не нужны.

using Xunit;

namespace DanceLab.View.Tests
{
    public class SensorViewCommandLineRunnerTests
    {
        [Theory]
        [InlineData("kinect", 0)]
        [InlineData("nuitrack-native", 1)]
        [InlineData("nuitrack", 2)]
        [InlineData("nuitrack-ai", 2)]
        [InlineData("unknown", 0)]
        public void IndexOfTracker_Name_ReturnsExpectedIndex(string name, int expected)
        {
            Assert.Equal(expected, SensorView.CommandLineRunner.IndexOfTracker(name));
        }
    }
}
