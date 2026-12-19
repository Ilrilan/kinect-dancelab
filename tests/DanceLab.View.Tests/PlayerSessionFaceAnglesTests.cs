using System;
using System.Collections.Generic;
using DanceLab.Capture;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка TryReadFaceAngles (T110n, specs/player/trial-replay.md, «Углы лица в игре»):
    /// истина только при одном человеке в кадре, faceTracked = true (boxing bool) и конечных
    /// faceYawDeg/facePitchDeg (значения как double, float или строка в инвариантной культуре);
    /// два человека, ноль людей, faceTracked = false, отсутствие флага или углов, NaN,
    /// null-кадр и null-сцена дают ложь и нули в выходных параметрах. Окно не создаётся.
    /// </summary>
    public class PlayerSessionFaceAnglesTests
    {
        /// <summary>Кадр с заданным числом людей (id 7, 8, ...) и словарём сцены; other null — сцены нет.</summary>
        private static SkeletonFrame MakeFrame(int users, Dictionary<string, object>? other)
        {
            var list = new List<TrackedUser>();
            for (var i = 0; i < users; i++)
            {
                list.Add(new TrackedUser(7 + i, Array.Empty<RawJoint>()));
            }

            return new SkeletonFrame(33333L, 637000000000000000L, list, other == null ? null : new SceneInfo(null, other));
        }

        /// <summary>Словарь сцены с ключами лица; null-значение — ключ не кладётся.</summary>
        private static Dictionary<string, object> FaceDict(object? tracked, object? yaw, object? pitch)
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

            return other;
        }

        [Fact]
        public void SingleUser_BoolTracked_DoubleAngles_True_SameValues()
        {
            Assert.True(PlayerSession.TryReadFaceAngles(MakeFrame(1, FaceDict(true, -12.5, 27.25)), out var yaw, out var pitch));
            Assert.Equal(-12.5, yaw);
            Assert.Equal(27.25, pitch);
        }

        [Fact]
        public void AnglesAsFloats_AndAsStrings_True_SameValues()
        {
            Assert.True(PlayerSession.TryReadFaceAngles(MakeFrame(1, FaceDict(true, -12.5f, 27.25f)), out var yaw, out var pitch));
            Assert.Equal(-12.5, yaw);
            Assert.Equal(27.25, pitch);

            Assert.True(PlayerSession.TryReadFaceAngles(MakeFrame(1, FaceDict(true, "-12.5", "27.25")), out yaw, out pitch));
            Assert.Equal(-12.5, yaw);
            Assert.Equal(27.25, pitch);
        }

        [Fact]
        public void TwoUsers_AndZeroUsers_False_Zeros()
        {
            Assert.False(PlayerSession.TryReadFaceAngles(MakeFrame(2, FaceDict(true, -12.5, 27.25)), out var yaw, out var pitch));
            Assert.Equal(0.0, yaw);
            Assert.Equal(0.0, pitch);

            Assert.False(PlayerSession.TryReadFaceAngles(MakeFrame(0, FaceDict(true, -12.5, 27.25)), out yaw, out pitch));
            Assert.Equal(0.0, yaw);
            Assert.Equal(0.0, pitch);
        }

        [Fact]
        public void TrackedFalse_NoTracked_NoAngles_False_Zeros()
        {
            Assert.False(PlayerSession.TryReadFaceAngles(MakeFrame(1, FaceDict(false, -12.5, 27.25)), out var yaw, out var pitch));
            Assert.Equal(0.0, yaw);
            Assert.Equal(0.0, pitch);

            Assert.False(PlayerSession.TryReadFaceAngles(MakeFrame(1, FaceDict(null, -12.5, 27.25)), out yaw, out pitch));
            Assert.Equal(0.0, yaw);
            Assert.Equal(0.0, pitch);

            Assert.False(PlayerSession.TryReadFaceAngles(MakeFrame(1, FaceDict(true, null, null)), out yaw, out pitch));
            Assert.Equal(0.0, yaw);
            Assert.Equal(0.0, pitch);
        }

        [Fact]
        public void NanYaw_OrNanPitch_False_Zeros()
        {
            Assert.False(PlayerSession.TryReadFaceAngles(MakeFrame(1, FaceDict(true, double.NaN, 27.25)), out var yaw, out var pitch));
            Assert.Equal(0.0, yaw);
            Assert.Equal(0.0, pitch);

            Assert.False(PlayerSession.TryReadFaceAngles(MakeFrame(1, FaceDict(true, -12.5, double.NaN)), out yaw, out pitch));
            Assert.Equal(0.0, yaw);
            Assert.Equal(0.0, pitch);
        }

        [Fact]
        public void NullFrame_AndNullScene_False_Zeros()
        {
            Assert.False(PlayerSession.TryReadFaceAngles(null, out var yaw, out var pitch));
            Assert.Equal(0.0, yaw);
            Assert.Equal(0.0, pitch);

            Assert.False(PlayerSession.TryReadFaceAngles(MakeFrame(1, null), out yaw, out pitch));
            Assert.Equal(0.0, yaw);
            Assert.Equal(0.0, pitch);
        }
    }
}
