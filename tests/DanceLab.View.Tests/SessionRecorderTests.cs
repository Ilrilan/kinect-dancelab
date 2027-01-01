using System;
using System.IO;
using DanceLab.Capture;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка записи сеанса кнопкой «Запись» (T111f8cv1) на заглушке хоста:
    /// без сеанса нажатие спрашивает сеанс и пишет строку состояния про незапущенный сенсор;
    /// с сеансом запись стартует в каталог под RepoRoot заглушки с текстом «Стоп записи»;
    /// повторное нажатие останавливает; остановка сеанса (та же StopRecorder, что зовёт окно)
    /// снимает запись и возвращает текст кнопки. Каталог записи временный, файлы убираются сами.
    /// </summary>
    public class SessionRecorderTests : IDisposable
    {
        private readonly string dir = Path.Combine(Path.GetTempPath(), "session-recorder-" + Guid.NewGuid().ToString("N"));
        private readonly SessionRecorder recorder = new SessionRecorder();
        private readonly SessionRecorderTests.StubHost host;

        public SessionRecorderTests()
        {
            host = new StubHost(dir);
        }

        public void Dispose()
        {
            if (Directory.Exists(dir))
            {
                Directory.Delete(dir, true);
            }
        }

        private static PlayerSession MakeSession() => new PlayerSession("kinect", new FakeSource(), () => null, () => "test");

        [Fact]
        public void ToggleWithoutSessionAsksSessionAndReports()
        {
            recorder.ToggleRecord(host); // сенсор не запущен
            Assert.Equal(1, host.sessionAsked); // запись спросила сеанс
            Assert.Equal("Запись невозможна: сенсор не запущен.", host.status);
            Assert.Equal(string.Empty, host.buttonText);
        }

        /// <summary>Факт: имя каталога записи берётся с часов класса (T112s-a9): на подставных
        /// часах каталог датирован фиксированным местным моментом, а не системным сейчас.</summary>
        [Fact]
        public void ToggleWithSession_FakeClock_DirNameFromClock()
        {
            using var session = MakeSession();
            host.session = session;
            var clock = new FakeClock(new DateTime(2027, 1, 1, 12, 0, 0, DateTimeKind.Utc));
            recorder.Clock = clock;
            recorder.ToggleRecord(host);
            var expected = clock.UtcNow.ToLocalTime().ToString("yyyyMMdd-HHmmss", System.Globalization.CultureInfo.InvariantCulture);
            Assert.StartsWith("Запись: " + dir + "\\data\\captures\\" + expected + "_", host.status);
            recorder.StopRecorder(host); // остановить запись: Dispose удаляет каталог с файлами сеанса
        }

        [Fact]
        public void ToggleWithSessionStartsRecording()
        {
            using var session = MakeSession();
            host.session = session;
            try
            {
                recorder.ToggleRecord(host);
                Assert.Equal("Стоп записи", host.buttonText);
                Assert.StartsWith("Запись: ", host.status);
                Assert.StartsWith("Запись: " + dir, host.status); // каталог записи под RepoRoot заглушки
            }
            finally
            {
                recorder.StopRecorder(host); // файл записи убираем сами
            }
        }

        [Fact]
        public void SecondToggleStopsRecording()
        {
            using var session = MakeSession();
            host.session = session;
            recorder.ToggleRecord(host);
            recorder.ToggleRecord(host); // повторное нажатие останавливает
            Assert.StartsWith("Запись остановлена: ", host.status);
            Assert.Equal("Запись", host.buttonText);
        }

        [Fact]
        public void SessionStopStopsRecordingAndResetsButton()
        {
            using var session = MakeSession();
            host.session = session;
            recorder.ToggleRecord(host);
            var frames = recorder.StopRecorder(host); // то же, что окно зовёт при остановке сеанса
            Assert.True(frames >= 0);
            Assert.Equal("Запись", host.buttonText);
            try
            {
                recorder.ToggleRecord(host); // запись остановлена: новое нажатие начинает заново
                Assert.StartsWith("Запись: ", host.status);
            }
            finally
            {
                recorder.StopRecorder(host); // файл записи убираем сами
            }
        }

        /// <summary>Фейковый источник: кадры не подаются, сенсор не нужен (как в соседних тестах).</summary>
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

        /// <summary>Заглушка окна: сеанс, RepoRoot во временной папке, строка состояния и текст кнопки.</summary>
        private sealed class StubHost : ISessionRecorderHost
        {
            private readonly string repoRoot;

            public StubHost(string repoRoot)
            {
                this.repoRoot = repoRoot;
            }

            public PlayerSession? session;
            public int sessionAsked;
            public string status = string.Empty;
            public string buttonText = string.Empty;

            PlayerSession? ISessionRecorderHost.session
            {
                get
                {
                    sessionAsked++;
                    return session;
                }
            }

            string ISessionRecorderHost.Seq => "t";

            void ISessionRecorderHost.SetStatus(string text) => status = text;

            string ISessionRecorderHost.RepoRoot() => repoRoot;

            string ISessionRecorderHost.recordButtonText
            {
                set => buttonText = value;
            }
        }
    }
}
