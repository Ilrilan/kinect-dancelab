// tests/DanceLab.View.Tests/TourStepsTests.cs — чистая логика тура ракурсов (T111f8sl35):
// имя файла видео камеры — код камеры cNN в имени track.Video заменяется на новый,
// MainWindow.TourSteps.BuildCameraVideoName (Shots/TourSteps.cs).
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Имя файла видео камеры для тура ракурсов (T111f8sl35): первый код камеры
    /// cNN в имени файла записи заменяется на код новой камеры, остальное имя не меняется.</summary>
    public class TourStepsTests
    {
        [Fact]
        public void CameraCodeReplaced_InAistVideoName()
        {
            Assert.Equal(
                "gPO_sFM_c09_d04_Mikoshi.mp4",
                MainWindow.TourSteps.BuildCameraVideoName("gPO_sFM_c01_d04_Mikoshi.mp4", "c09"));
        }

        [Fact]
        public void CameraCodeReplaced_AtNameStart()
        {
            Assert.Equal(
                "c07_video.mp4",
                MainWindow.TourSteps.BuildCameraVideoName("c01_video.mp4", "c07"));
        }

        [Fact]
        public void OnlyFirstCameraCodeReplaced()
        {
            Assert.Equal(
                "c02_a_c01.mp4",
                MainWindow.TourSteps.BuildCameraVideoName("c01_a_c01.mp4", "c02"));
        }

        [Fact]
        public void PathPrefixAndExtension_Unchanged()
        {
            Assert.Equal(
                "data/record/gKR_sFM_c06_d12_Sato.mp4",
                MainWindow.TourSteps.BuildCameraVideoName("data/record/gKR_sFM_c01_d12_Sato.mp4", "c06"));
        }
    }
}
