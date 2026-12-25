using System;
using System.Collections.Generic;
using DanceLab.Capture;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка FaceAngleReader (T111f8sd4: чтение углов лица вынесено из PlayerSession,
    /// правило чтения — S132 и T110n): пустой кадр и кадр без сцены дают ложь и нули; пометка тела
    /// игрока читает углы при любом числе людей (double, float, строка); чужая и нечисловая пометка
    /// дают ложь; без номера тела — прежнее правило одного человека; faceTracked и конечные углы
    /// обязательны. Поведение не менялось, прежние покрытия — PlayerSessionFaceAnglesTests и
    /// PlayerSessionFaceTests на старой сигнатуре PlayerSession.
    /// </summary>
    public class FaceAngleReaderTests
    {
        private const int PlayerId = 7;
        private const int OtherId = 8;

        /// <summary>Кадр с заданным числом людей (id от PlayerId подряд) и словарём сцены; other null — сцены нет.</summary>
        private static SkeletonFrame MakeFrame(int users, Dictionary<string, object>? other)
        {
            var list = new List<TrackedUser>();
            for (var i = 0; i < users; i++)
            {
                list.Add(new TrackedUser(PlayerId + i, Array.Empty<RawJoint>()));
            }

            return new SkeletonFrame(33333L, 637000000000000000L, list, other == null ? null : new SceneInfo(null, other));
        }

        /// <summary>Словарь сцены с ключами лица; null-значение — ключ не кладётся.</summary>
        private static Dictionary<string, object> FaceDict(object? tracked, object? yaw, object? pitch, object? bodyId)
        {
            var other = new Dictionary<string, object>();
            if (tracked != null)
            {
                other["faceTracked"] = tracked;
            }

            if (yaw != null)
            {
                other["faceYawDeg"] = yaw;
            }

            if (pitch != null)
            {
                other["facePitchDeg"] = pitch;
            }

            if (bodyId != null)
            {
                other["faceBodyId"] = bodyId;
            }

            return other;
        }

        [Fact]
        public void NullFrame_False_Zeros()
        {
            Assert.False(FaceAngleReader.TryReadFaceAngles(null, out var yaw, out var pitch));
            Assert.Equal(0.0, yaw);
            Assert.Equal(0.0, pitch);
        }

        [Fact]
        public void NoScene_False_Zeros()
        {
            Assert.False(FaceAngleReader.TryReadFaceAngles(MakeFrame(1, null), out var yaw, out var pitch, PlayerId));
            Assert.Equal(0.0, yaw);
            Assert.Equal(0.0, pitch);
        }

        [Fact]
        public void PlayerBodyMark_ReadsAngles_DoubleFloatString()
        {
            Assert.True(FaceAngleReader.TryReadFaceAngles(
                MakeFrame(2, FaceDict(true, -12.5, 27.25, PlayerId)), out var yaw, out var pitch, PlayerId));
            Assert.Equal(-12.5, yaw);
            Assert.Equal(27.25, pitch);

            Assert.True(FaceAngleReader.TryReadFaceAngles(
                MakeFrame(2, FaceDict(true, -12.5f, 27.25f, PlayerId)), out yaw, out pitch, PlayerId));
            Assert.Equal(-12.5, yaw);
            Assert.Equal(27.25, pitch);

            Assert.True(FaceAngleReader.TryReadFaceAngles(
                MakeFrame(2, FaceDict(true, "-12.5", "27.25", PlayerId)), out yaw, out pitch, PlayerId));
            Assert.Equal(-12.5, yaw);
            Assert.Equal(27.25, pitch);
        }

        [Fact]
        public void OtherBodyMark_False_Zeros()
        {
            Assert.False(FaceAngleReader.TryReadFaceAngles(
                MakeFrame(2, FaceDict(true, -12.5, 27.25, OtherId)), out var yaw, out var pitch, PlayerId));
            Assert.Equal(0.0, yaw);
            Assert.Equal(0.0, pitch);
        }

        [Fact]
        public void BodyMarkNotANumber_False_Zeros()
        {
            Assert.False(FaceAngleReader.TryReadFaceAngles(
                MakeFrame(2, FaceDict(true, -12.5, 27.25, "abc")), out var yaw, out var pitch, PlayerId));
            Assert.Equal(0.0, yaw);
            Assert.Equal(0.0, pitch);
        }

        [Fact]
        public void NoBodyId_SingleUser_True_TwoUsers_False()
        {
            Assert.True(FaceAngleReader.TryReadFaceAngles(
                MakeFrame(1, FaceDict(true, -12.5, 27.25, null)), out var yaw, out var pitch));
            Assert.Equal(-12.5, yaw);
            Assert.Equal(27.25, pitch);

            Assert.False(FaceAngleReader.TryReadFaceAngles(
                MakeFrame(2, FaceDict(true, -12.5, 27.25, null)), out yaw, out pitch));
            Assert.Equal(0.0, yaw);
            Assert.Equal(0.0, pitch);
        }

        [Fact]
        public void FaceTrackedMissingOrFalse_False_Zeros()
        {
            Assert.False(FaceAngleReader.TryReadFaceAngles(
                MakeFrame(1, FaceDict(false, -12.5, 27.25, PlayerId)), out var yaw, out var pitch, PlayerId));
            Assert.Equal(0.0, yaw);
            Assert.Equal(0.0, pitch);

            Assert.False(FaceAngleReader.TryReadFaceAngles(
                MakeFrame(1, FaceDict(null, -12.5, 27.25, null)), out yaw, out pitch));
            Assert.Equal(0.0, yaw);
            Assert.Equal(0.0, pitch);

            Assert.False(FaceAngleReader.TryReadFaceAngles(
                MakeFrame(1, FaceDict(true, null, null, PlayerId)), out yaw, out pitch, PlayerId));
            Assert.Equal(0.0, yaw);
            Assert.Equal(0.0, pitch);
        }

        [Fact]
        public void NonFiniteOrUnparsableAngles_False_Zeros()
        {
            Assert.False(FaceAngleReader.TryReadFaceAngles(
                MakeFrame(1, FaceDict(true, double.NaN, 27.25, PlayerId)), out var yaw, out var pitch, PlayerId));
            Assert.Equal(0.0, yaw);
            Assert.Equal(0.0, pitch);

            Assert.False(FaceAngleReader.TryReadFaceAngles(
                MakeFrame(1, FaceDict(true, "-12.5", double.PositiveInfinity, PlayerId)), out yaw, out pitch, PlayerId));
            Assert.Equal(0.0, yaw);
            Assert.Equal(0.0, pitch);

            Assert.False(FaceAngleReader.TryReadFaceAngles(
                MakeFrame(1, FaceDict(true, "abc", "27.25", PlayerId)), out yaw, out pitch, PlayerId));
            Assert.Equal(0.0, yaw);
            Assert.Equal(0.0, pitch);
        }
    }
}
