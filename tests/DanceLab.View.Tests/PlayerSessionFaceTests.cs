using System;
using System.Collections.Generic;
using DanceLab.Capture;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка лица игрока (S132, specs/player/scene.md, «Углы лица (S132)»):
    /// TryReadFaceAngles с заданным номером тела игрока читает углы при любом числе людей в кадре, когда
    /// сцена помечает лицо этим телом (ключ faceBodyId рядом с углами); чужая пометка и нечисловая
    /// пометка дают ложь; кадр без пометки тела (записи до S132) и незаданный номер — прежнее правило
    /// T110n (ровно один человек). TryGetUser подмешивает углы только телу игрока; старая запись
    /// с двумя людьми в кадре остаётся без углов (грубый способ чтения головы). Окно не создаётся,
    /// сенсор не нужен.
    /// </summary>
    public class PlayerSessionFaceTests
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

        /// <summary>Сессия на фейковом источнике: кадры подаются вручную, сенсор не нужен.</summary>
        private static PlayerSession MakeSession(FakeSource source)
        {
            return new PlayerSession("kinect", source, () => null, () => "test");
        }

        [Fact]
        public void TwoUsers_FaceMarkedPlayer_True_SameValues()
        {
            Assert.True(PlayerSession.TryReadFaceAngles(
                MakeFrame(2, FaceDict(true, -12.5, 27.25, PlayerId)), out var yaw, out var pitch, PlayerId));
            Assert.Equal(-12.5, yaw);
            Assert.Equal(27.25, pitch);

            Assert.True(PlayerSession.TryReadFaceAngles(
                MakeFrame(2, FaceDict(true, -12.5f, 27.25f, PlayerId)), out yaw, out pitch, PlayerId));
            Assert.Equal(-12.5, yaw);
            Assert.Equal(27.25, pitch);
        }

        [Fact]
        public void FaceMarkedOtherBody_False_Zeros()
        {
            Assert.False(PlayerSession.TryReadFaceAngles(
                MakeFrame(2, FaceDict(true, -12.5, 27.25, OtherId)), out var yaw, out var pitch, PlayerId));
            Assert.Equal(0.0, yaw);
            Assert.Equal(0.0, pitch);
        }

        [Fact]
        public void RecordingWithoutBodyMark_SingleUser_True_SameValues()
        {
            // старая запись: углы лица есть, пометки тела лица нет; номер игрока задан, в кадре один
            // человек — прежнее правило T110n читает углы.
            Assert.True(PlayerSession.TryReadFaceAngles(
                MakeFrame(1, FaceDict(true, -12.5, 27.25, null)), out var yaw, out var pitch, PlayerId));
            Assert.Equal(-12.5, yaw);
            Assert.Equal(27.25, pitch);
        }

        [Fact]
        public void BodyMarkNotANumber_False_Zeros()
        {
            Assert.False(PlayerSession.TryReadFaceAngles(
                MakeFrame(2, FaceDict(true, -12.5, 27.25, "abc")), out var yaw, out var pitch, PlayerId));
            Assert.Equal(0.0, yaw);
            Assert.Equal(0.0, pitch);
        }

        [Fact]
        public void NoBodyId_KeepsOneUserRule()
        {
            // прежнее правило: номер не задан — один человек с лицом истинно, двое ложь.
            Assert.True(PlayerSession.TryReadFaceAngles(
                MakeFrame(1, FaceDict(true, -12.5, 27.25, null)), out var yaw, out var pitch));
            Assert.Equal(-12.5, yaw);
            Assert.Equal(27.25, pitch);

            Assert.False(PlayerSession.TryReadFaceAngles(
                MakeFrame(2, FaceDict(true, -12.5, 27.25, null)), out yaw, out pitch));
            Assert.Equal(0.0, yaw);
            Assert.Equal(0.0, pitch);
        }

        [Fact]
        public void TryGetUser_MixesAnglesOnlyIntoPlayerBody()
        {
            var source = new FakeSource();
            using var session = MakeSession(source);
            session.FaceBodyId = PlayerId;
            source.Push(MakeFrame(2, FaceDict(true, -12.5, 27.25, PlayerId)));

            Assert.True(session.TryGetUser(PlayerId, out var player, out _));
            Assert.Equal(-12.5, player.HeadYawDeg);
            Assert.Equal(27.25, player.HeadPitchDeg);

            Assert.True(session.TryGetUser(OtherId, out var other, out _));
            Assert.True(double.IsNaN(other.HeadYawDeg));
            Assert.True(double.IsNaN(other.HeadPitchDeg));
        }

        [Fact]
        public void TryGetUser_NoBodyId_SingleUserKeepsAngles()
        {
            var source = new FakeSource();
            using var session = MakeSession(source);
            source.Push(MakeFrame(1, FaceDict(true, -12.5, 27.25, null)));

            Assert.True(session.TryGetUser(PlayerId, out var user, out _));
            Assert.Equal(-12.5, user.HeadYawDeg);
            Assert.Equal(27.25, user.HeadPitchDeg);
        }

        [Fact]
        public void Replay_OldRecordingWithoutMark_SingleUser_True_SameValues()
        {
            // воспроизведение старой записи: в кадрах пометки тела лица нет, окно номер игрока ставит —
            // при одном человеке в кадре углы читаются прежним правилом T110n и подмешиваются телу игрока.
            var source = new FakeSource();
            using var session = MakeSession(source);
            session.FaceBodyId = PlayerId;
            source.Push(MakeFrame(1, FaceDict(true, -12.5, 27.25, null)));

            Assert.True(session.TryGetUser(PlayerId, out var user, out _));
            Assert.Equal(-12.5, user.HeadYawDeg);
            Assert.Equal(27.25, user.HeadPitchDeg);
        }

        [Fact]
        public void Replay_OldRecordingWithoutMark_TwoUsers_False_Zeros()
        {
            // воспроизведение старой записи: пометки тела лица нет, номер игрока задан, в кадре двое —
            // углов нет, остаётся грубый способ чтения головы (по положению головы).
            Assert.False(PlayerSession.TryReadFaceAngles(
                MakeFrame(2, FaceDict(true, -12.5, 27.25, null)), out var yaw, out var pitch, PlayerId));
            Assert.Equal(0.0, yaw);
            Assert.Equal(0.0, pitch);

            var source = new FakeSource();
            using var session = MakeSession(source);
            session.FaceBodyId = PlayerId;
            source.Push(MakeFrame(2, FaceDict(true, -12.5, 27.25, null)));

            Assert.True(session.TryGetUser(PlayerId, out var player, out _));
            Assert.True(double.IsNaN(player.HeadYawDeg));
            Assert.True(double.IsNaN(player.HeadPitchDeg));
        }

        [Fact]
        public void FaceBodyId_SourceWithoutSetting_DoesNotThrow()
        {
            // источник без настройки лица (в игре это Nuitrack и запись) номер не получает — как соседняя EnableFace.
            var source = new FakeSource();
            using var session = MakeSession(source);
            session.FaceBodyId = PlayerId;
            Assert.Equal(PlayerId, session.FaceBodyId);
        }

        [Fact]
        public void FaceBodyId_SetterWritesCapabilitySource_AndSkipsSourceWithoutAbility()
        {
            // заглушка с умением: сеттер сессии пишет номер в источник через IFaceBodyIdSource (T112s-a3).
            var capable = new FaceCapableSource();
            using var session = new PlayerSession("kinect", capable, () => null, () => "test");
            session.FaceBodyId = PlayerId;
            Assert.Equal(PlayerId, capable.FaceBodyId);

            // заглушка без умения: FakeSource запечатан и способность не реализует, сеттер не пишет
            // никуда и не бросает (как Nuitrack и запись); само отсутствие умения гарантирует компилятор.
            var plain = new FakeSource();
            using var session2 = new PlayerSession("kinect", plain, () => null, () => "test");
            session2.FaceBodyId = PlayerId;
            Assert.Equal(PlayerId, session2.FaceBodyId);
        }

        /// <summary>Заглушка с умением лица (IFaceBodyIdSource): сеттер сессии пишет номер сюда.</summary>
        private sealed class FaceCapableSource : IPoseSource, IFaceBodyIdSource
        {
            public string TrackerId => "kinect-sdk-2";

            public SensorInfo Sensor { get; } = new SensorInfo("fake", null, null, null);

            public bool IsAvailable => true;

            public int? FaceBodyId { get; set; }

            public event Action<SkeletonFrame>? FrameReceived;

            public void Start()
            {
            }

            public void Stop()
            {
            }

            public void Dispose()
            {
            }

            public void Push(SkeletonFrame frame)
            {
                FrameReceived?.Invoke(frame);
            }
        }

        /// <summary>Фейковый источник: кадры подаются вручную, сенсор не нужен.</summary>
        private sealed class FakeSource : IPoseSource
        {
            public string TrackerId => "kinect-sdk-2";

            public SensorInfo Sensor { get; } = new SensorInfo("fake", null, null, null);

            public bool IsAvailable => true;

            public event Action<SkeletonFrame>? FrameReceived;

            public void Start()
            {
            }

            public void Stop()
            {
            }

            public void Dispose()
            {
            }

            public void Push(SkeletonFrame frame)
            {
                FrameReceived?.Invoke(frame);
            }
        }
    }
}
