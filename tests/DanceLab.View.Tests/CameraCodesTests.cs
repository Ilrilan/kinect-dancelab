// CameraCodesTests.cs — чистые помощники кодов камер без окна (T111f8sl1): азимут YawRad,
// номер из кода CameraNumber, подпись AngleButtonLabel по оформлению, условие AngleAvailable
// по файлам во временном каталоге. Окно не создаётся.
using System;
using System.IO;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class CameraCodesTests : IDisposable
    {
        private readonly string root;

        public CameraCodesTests()
        {
            root = Path.Combine(Path.GetTempPath(), "camera-codes-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(root, recursive: true);
            }
            catch (Exception)
            {
                // занятый файл не роняет тесты: временный каталог останется до конца сессии
            }
        }

        [Fact]
        public void YawRad_C05IsZero_StepForty_SignMinusOne()
        {
            Assert.Equal(0.0, CameraCodes.YawRad("c05"), 10);                            // c05: спина, ноль
            Assert.Equal(40.0 * Math.PI / 180.0, CameraCodes.YawRad("c04"), 10);         // шаг 40 по номеру
            Assert.Equal(160.0 * Math.PI / 180.0, CameraCodes.YawRad("c01"), 10);        // знак -1: c01 +160
            Assert.Equal(-160.0 * Math.PI / 180.0, CameraCodes.YawRad("c09"), 10);       // c09 -160
        }

        [Fact]
        public void CameraNumber_ParsesCode_OutOfRangeAndAlienDefaultToOne()
        {
            Assert.Equal(7, CameraCodes.CameraNumber("c07"));
            Assert.Equal(9, CameraCodes.CameraNumber("c09"));
            Assert.Equal(1, CameraCodes.CameraNumber("c99")); // вне 1..9 — умолчание
            Assert.Equal(1, CameraCodes.CameraNumber("x"));   // чужой код — умолчание
            Assert.Equal(1, CameraCodes.CameraNumber(null));
        }

        [Fact]
        public void AngleButtonLabel_Game_ShowsNumber_Debug_ShowsCode()
        {
            Assert.Equal("5", CameraCodes.AngleButtonLabel("c05", UiMode.Game));
            Assert.Equal("1", CameraCodes.AngleButtonLabel("c01", UiMode.Game));
            Assert.Equal("c05", CameraCodes.AngleButtonLabel("c05", UiMode.Debug));
        }

        [Fact]
        public void AngleAvailable_EmptyCodeFalse_WithoutVideoAlwaysTrue()
        {
            Assert.False(CameraCodes.AngleAvailable(string.Empty, videoOk: false, currentVideoFile: null));
            Assert.True(CameraCodes.AngleAvailable("c05", videoOk: false, currentVideoFile: null)); // запись без видео: всегда
        }

        [Fact]
        public void AngleAvailable_WithVideo_FollowsFilesNearCurrent()
        {
            var dir = Path.Combine(root, "rec");
            Directory.CreateDirectory(dir);
            var file = Path.Combine(dir, "mXX1_c05_video.mp4");
            File.WriteAllText(file, "x");

            Assert.False(CameraCodes.AngleAvailable("c05", videoOk: true, currentVideoFile: null)); // нет текущего файла: нет
            Assert.True(CameraCodes.AngleAvailable("c05", videoOk: true, currentVideoFile: file));  // текущий ракурс: да
            Assert.False(CameraCodes.AngleAvailable("c09", videoOk: true, currentVideoFile: file)); // файла другого ракурса нет: нет

            File.WriteAllText(Path.Combine(dir, "mXX1_c09_video.mp4"), "x");
            Assert.True(CameraCodes.AngleAvailable("c09", videoOk: true, currentVideoFile: file));  // файл появился: да
        }
    }
}
