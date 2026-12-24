// T111f8sh2: проверка вынесенной логики записи (tools/sensor_view/RecordingController.cs).
// Без окна: WPF-элементы на STA-потоке (StaRunner). Без сенсора: LiveSession создаётся
// приватным конструктором (reflection) на заглушках источников; старт записи не тестируется.

using System;
using System.Reflection;
using System.Windows.Controls;
using DanceLab.Capture;
using DanceLab.View;
using SensorView;
using Xunit;

namespace DanceLab.View.Tests
{
    public class RecordingControllerTests
    {
        private sealed class StubSource : IPoseSource, IRawImageSource
        {
            public string TrackerId => "test";
            public SensorInfo Sensor => null!;
            public bool IsAvailable => true;
            public void Start() { }
            public void Stop() { }
            public event Action<SkeletonFrame> FrameReceived { add { } remove { } }
            public void StartImages() { }
            public void StopImages() { }
            public event Action<ImageFrame> DepthReceived { add { } remove { } }
            public event Action<ImageFrame> ColorReceived { add { } remove { } }
            public void Dispose() { }
        }

        private static LiveSession MakeSession()
        {
            var stub = new StubSource();
            return (LiveSession)Activator.CreateInstance(
                typeof(LiveSession),
                BindingFlags.Instance | BindingFlags.NonPublic,
                null,
                new object?[] { "test", stub, stub, (Func<string?>)(() => null), (Func<string>)(() => "test"), (Func<string?>)(() => null) },
                null)!;
        }

        private static (RecordingController Controller, Button Button, TextBox Seconds, TextBox Name, TextBlock Status, SkeletonCanvas Front, SkeletonCanvas Top) MakeController(LiveSession? session, bool busy = false)
        {
            var button = new Button { Content = "Старт записи" };
            var seconds = new TextBox { Text = "30" };
            var name = new TextBox { Text = "viewer" };
            var status = new TextBlock { Text = "" };
            var front = new SkeletonCanvas(ViewKind.Front, "Вид спереди");
            var top = new SkeletonCanvas(ViewKind.Top, "Вид сверху");
            var controller = new RecordingController(button, seconds, name, status, front, top, () => session, () => busy);
            return (controller, button, seconds, name, status, front, top);
        }

        private static string? Overlay(SkeletonCanvas canvas)
        {
            return (string?)typeof(SkeletonCanvas).GetField("overlay", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(canvas);
        }

        [Fact]
        public void Fresh_ControllerIsIdle()
        {
            StaRunner.Run(() =>
            {
                var (c, button, seconds, name, status, _, _) = MakeController(null);
                Assert.Equal(RecordingController.RecState.Idle, c.State);
                Assert.Equal("Старт записи", button.Content);
                Assert.True(seconds.IsEnabled && name.IsEnabled);
                Assert.Equal("", status.Text);
            });
        }

        [Fact]
        public void RecordButton_WithoutSession_ShowsHintAndStaysIdle()
        {
            StaRunner.Run(() =>
            {
                var (c, button, seconds, name, status, _, _) = MakeController(null);
                c.OnRecordButton();
                Assert.Equal(RecordingController.RecState.Idle, c.State);
                Assert.Equal("Сначала запустите просмотр (Старт), затем запись.", status.Text);
                Assert.Equal("Старт записи", button.Content);
                Assert.True(seconds.IsEnabled && name.IsEnabled);
            });
        }

        [Fact]
        public void RecordButton_BusySession_ShowsHintAndStaysIdle()
        {
            StaRunner.Run(() =>
            {
                var (c, _, _, _, status, _, _) = MakeController(MakeSession(), busy: true);
                c.OnRecordButton();
                Assert.Equal(RecordingController.RecState.Idle, c.State);
                Assert.Equal("Сначала запустите просмотр (Старт), затем запись.", status.Text);
            });
        }

        [Fact]
        public void RecordButton_WithSession_EntersCountdown()
        {
            StaRunner.Run(() =>
            {
                var session = MakeSession();
                var (c, button, seconds, name, _, _, _) = MakeController(session);
                seconds.Text = "12";
                name.Text = "My Name!";
                c.OnRecordButton();
                Assert.Equal(RecordingController.RecState.Countdown, c.State);
                Assert.Equal("Отмена (Enter)", button.Content);
                Assert.False(seconds.IsEnabled);
                Assert.False(name.IsEnabled);
            });
        }

        [Fact]
        public void CountdownTick_ShowsOverlaysAndStatusStaysCountdown()
        {
            StaRunner.Run(() =>
            {
                var session = MakeSession();
                var (c, _, _, _, status, front, top) = MakeController(session);
                c.OnRecordButton();
                c.OnRecordTick(session);
                Assert.Equal(RecordingController.RecState.Countdown, c.State);
                Assert.Equal("Запись через 5", Overlay(front));
                Assert.Equal("Отойдите от сенсора", Overlay(top));
                Assert.Equal("Запись начнётся через 5 с, Enter: отмена.", status.Text);
            });
        }

        [Fact]
        public void StopDuringCountdown_ResetsUiAndStatus()
        {
            StaRunner.Run(() =>
            {
                var session = MakeSession();
                var (c, button, seconds, name, status, front, top) = MakeController(session);
                c.OnRecordButton();
                c.StopRecordingNow("остановлена по Enter");
                Assert.Equal(RecordingController.RecState.Idle, c.State);
                Assert.Equal("Запись отменена до начала.", status.Text);
                Assert.Equal("Старт записи", button.Content);
                Assert.True(seconds.IsEnabled && name.IsEnabled);
                Assert.Null(Overlay(front));
                Assert.Null(Overlay(top));
            });
        }

        [Fact]
        public void StopFromIdle_ClearsOverlaysAndKeepsStatus()
        {
            StaRunner.Run(() =>
            {
                var (c, _, seconds, _, status, front, top) = MakeController(null);
                status.Text = "Прочий текст";
                c.StopRecordingNow("остановлена кнопкой");
                Assert.Equal(RecordingController.RecState.Idle, c.State);
                Assert.Equal("Прочий текст", status.Text);
                Assert.Null(Overlay(front));
                Assert.Null(Overlay(top));
                Assert.True(seconds.IsEnabled);
            });
        }
    }
}
