// Тесты сущности GesturePosePicker (T111f8in2): без сессии позы нет; на вопросе «Играем вдвоём?»
// берётся ближайший человек (подставной NearestUserId хоста); с выбором места — тело этого места,
// без тела места — null; вход вдвоём без выбора мест — null (главный слой головы не читает);
// счётчик часов мест меню растёт на тик и виден через EmptySinceSec мест. Сессия настоящая
// на подставном источнике кадров (образец LoginDuoStepTests), окно не создаётся.
// T112s-b11: пятна мест приходят фабрикой-швом конструктора, тест подставляет пустые пятна.
using System;
using System.Collections.Generic;
using DanceLab.Capture;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Выбор позы для жестов (T111f8in2): ветки NearestPoseForGestures и часы мест меню.</summary>
    public class GesturePosePickerTests
    {
        /// <summary>Заглушка поверхности окна: состояние простыми полями, места — настоящие PlayerSlots.</summary>
        private sealed class HostStub : IGesturePoseHost
        {
            public PlayerSession? Session;
            public PreGameScreen Screen = PreGameScreen.Menu;
            public bool ConfirmOffer;
            public bool DuoLogin;
            public int? Choosing;
            public int? Creating;
            public PlayerSlots LoginSlotsValue = new PlayerSlots();
            public PlayerSlots AttemptSlotsValue = new PlayerSlots();
            public PlayerSlots GestureMenuSlotsValue = new PlayerSlots();
            public bool Duo = false;
            public int? PersonId = null;
            public Stage StageValue = Stage.PreGame;
            public int NearestUserIdValue = -1;

            PlayerSession? IGesturePoseHost.Session => Session;
            PreGameScreen IGesturePoseHost.CurrentScreen => Screen;
            bool IGesturePoseHost.LoginDuoConfirmOffer => ConfirmOffer;
            bool IGesturePoseHost.LoginDuoMode => DuoLogin;
            int? IGesturePoseHost.DuoSlotChoosing => Choosing;
            int? IGesturePoseHost.DuoSlotCreating => Creating;
            PlayerSlots IGesturePoseHost.LoginSlots => LoginSlotsValue;
            PlayerSlots IGesturePoseHost.AttemptSlots => AttemptSlotsValue;
            PlayerSlots IGesturePoseHost.GestureMenuSlots => GestureMenuSlotsValue;
            bool IGesturePoseHost.Duo => Duo;
            int? IGesturePoseHost.GesturePersonId => PersonId;
            Stage IGesturePoseHost.Stage => StageValue;
            int IGesturePoseHost.NearestUserId(SkeletonFrame frame, string trackerId) => NearestUserIdValue;
        }

        /// <summary>Подставной источник позы: кадры подаёт тест вручную (образец LoginDuoStepTests).</summary>
        private sealed class PushSource : IPoseSource
        {
            public string TrackerId => "kinect-sdk-2";
            public SensorInfo Sensor { get; } = new SensorInfo("fake", null, null, null);
            public bool IsAvailable => true;
#pragma warning disable CS0067
            public event Action<SkeletonFrame>? FrameReceived;
#pragma warning restore CS0067
            public void Push(SkeletonFrame frame) => FrameReceived?.Invoke(frame);
            public void Start() { }
            public void Stop() { }
            public void Dispose() { }
        }

        /// <summary>Кадр сенсора с двумя телами (образец DuoNod регрессии DuoLoginHeadAnswers):
        /// суставы рук обязательны, человек без локтей и запястий не считается.</summary>
        private static SkeletonFrame Frame(long n) => new SkeletonFrame(
            33333L * (n + 1), 637000000000000000L + n, new[] { Body(7, -0.9, 1.6), Body(8, 0.9, 1.6) });

        private static TrackedUser Body(int id, double cx, double headY) => new TrackedUser(id, new[]
        {
            new RawJoint("Head", cx, headY, 2.5, 0.9, "tracked"),
            new RawJoint("ShoulderLeft", cx - 0.2, 1.2, 2.5, 0.9, "tracked"),
            new RawJoint("ShoulderRight", cx + 0.2, 1.2, 2.5, 0.9, "tracked"),
            new RawJoint("ElbowLeft", cx - 0.25, 0.95, 2.5, 0.9, "tracked"),
            new RawJoint("ElbowRight", cx + 0.25, 0.95, 2.5, 0.9, "tracked"),
            new RawJoint("WristLeft", cx - 0.25, 0.75, 2.5, 0.9, "tracked"),
            new RawJoint("WristRight", cx + 0.25, 0.75, 2.5, 0.9, "tracked"),
            new RawJoint("SpineBase", cx, 1.0, 2.5, 0.9, "tracked"),
        });

        /// <summary>Сессия на подставном источнике с одним поданным кадром.</summary>
        private static (PlayerSession Session, PushSource Source) MakeSession()
        {
            var source = new PushSource();
            var session = new PlayerSession("kinect-sdk-2", source, () => null, () => "test");
            source.Push(Frame(0));
            return (session, source);
        }

        /// <summary>Без сессии позы нет (S10): пикер отвечает null, сенсор не читается.</summary>
        [Fact]
        public void NoSession_GivesNullPose()
        {
            var picker = new GesturePosePicker(new HostStub());

            Assert.Null(picker.NearestPoseForGestures());
        }

        /// <summary>Вопрос «Играем вдвоём?» (T110z1, S15): ближайший человек — тот, кого
        /// назвал NearestUserId; поза достроена (голова на месте).</summary>
        [Fact]
        public void ConfirmOffer_TakesNearestBodyPose()
        {
            var host = new HostStub { Screen = PreGameScreen.Login, ConfirmOffer = true, NearestUserIdValue = 7 };
            var (session, _) = MakeSession();
            host.Session = session;
            var picker = new GesturePosePicker(host);

            var pose = picker.NearestPoseForGestures();

            Assert.True(session.TryGetUser(7, out var expected, out _));
            Assert.NotNull(pose);
            Assert.NotNull(pose!.Find("Head"));
            Assert.Same(expected, pose);
        }

        /// <summary>Экраны профилей для места (T110aa, S24): выбор места 0 — тело левого места
        /// (место держит тело своего идентификатора после PlayerSlots.Update).</summary>
        [Fact]
        public void SlotChoosing_TakesSlotBodyPose()
        {
            var host = new HostStub { Screen = PreGameScreen.Profiles, DuoLogin = true, Choosing = 0 };
            var (session, _) = MakeSession();
            host.Session = session;
            host.LoginSlotsValue.Update(new List<BodySpot> { new BodySpot(7, -0.5, 2.0) }, 0.0);
            var picker = new GesturePosePicker(host);

            var pose = picker.NearestPoseForGestures();

            Assert.Equal(7, host.LoginSlotsValue.Slots[0].Id);
            Assert.NotNull(pose);
            Assert.True(session.TryGetUser(7, out _, out _));
        }

        /// <summary>Тела места в кадре нет (T110aa, S24): место пустое, позы нет.</summary>
        [Fact]
        public void SlotWithoutBody_GivesNullPose()
        {
            var host = new HostStub { Screen = PreGameScreen.Profiles, DuoLogin = true, Creating = 0 };
            var (session, _) = MakeSession();
            host.Session = session; // места не обновлены: Id обоих мест null
            var picker = new GesturePosePicker(host);

            Assert.Null(picker.NearestPoseForGestures());
        }

        /// <summary>Вход вдвоём без выбора мест (T110aa, S18): null — кивок и покачивание мест
        /// ведут смотрители голов, главный слой головы не читает.</summary>
        [Fact]
        public void DuoLoginWithoutSlots_GivesNullPose()
        {
            var host = new HostStub { Screen = PreGameScreen.Profiles, DuoLogin = true };
            var (session, _) = MakeSession();
            host.Session = session;
            var picker = new GesturePosePicker(host);

            Assert.Null(picker.NearestPoseForGestures());
        }

        /// <summary>Часы мест меню (S10, T107f): тик растит счётчик на 1/30 с и виден через
        /// EmptySinceSec пустых мест; на ступени Play места берутся из попытки без счёта.
        /// Пятна мест заглушены пустыми (шов T112s-b11): факт прежний, про пустые места.</summary>
        [Fact]
        public void GestureMenuClock_TicksAndPlayTakesAttemptSlots()
        {
            var host = new HostStub { StageValue = Stage.PreGame };
            var (session, _) = MakeSession();
            host.Session = session;
            var picker = new GesturePosePicker(host, (frame, trackerId) => new List<BodySpot>());

            var views = picker.GestureDuoSlotViews();

            Assert.Equal(2, views.Count); // места левое и правое, оба пустые
            Assert.Equal(1.0 / 30.0, host.GestureMenuSlotsValue.Slots[0].EmptySinceSec); // первый тик: 1/30 с

            host.StageValue = Stage.Play;
            Assert.Same(host.AttemptSlotsValue.Slots, picker.GestureDuoSlotViews()); // пауза попытки: места попытки
        }
    }
}
