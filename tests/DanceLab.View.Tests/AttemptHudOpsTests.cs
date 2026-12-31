// Тесты сущности AttemptHudOps (T111f8af3): надписи экрана фичи попытки — строка калибровки
// ног из настройки, сессии и калибровки тела, табло «без сенсора» без сессии, игровой экран
// при открытом носителе ведётся данными трека. Хост сущности — локальная заглушка, вид —
// существующая StubAttemptView; окно не запускается, носитель и вызовы сущности — в одном
// STA-потоке (владение WPF, как в AttemptPlaybackTests).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Controls;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Reconstruction;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Записывающая заглушка фичи и окна для надписей экрана (T111f8af3): ровно
    /// члены IAttemptHudHost.</summary>
    internal sealed class StubHudOpsHost : IAttemptHudHost
    {
        public UiMode UiModeValue = UiMode.Debug;
        public PlayerSession? SessionValue = null;
        public Options OptsValue = new Options();
        public CanonicalTrack? TrackValue = null;
        public bool MediaOkValue = false;
        public bool CarrierHaltedValue = true;
        public double SpeedFactorValue = 1.0;

        public UiMode UiMode => UiModeValue;
        public PlayerSession? Session => SessionValue;
        public Options Opts => OptsValue;
        public CanonicalTrack? Track => TrackValue;
        public bool MediaOk => MediaOkValue;
        public bool CarrierHalted => CarrierHaltedValue;
        public double SpeedFactor => SpeedFactorValue;
    }

    public class AttemptHudOpsTests
    {
        /// <summary>Сущность создаётся и вызывается в одном STA-потоке (владение WPF: носитель).</summary>
        private static void Run(Action<AttemptHudOps, StubHudOpsHost, StubAttemptView, PlayState, StubAttemptBody, StubAttemptScene> body)
        {
            StaRunner.Run(() =>
            {
                var host = new StubHudOpsHost();
                var view = new StubAttemptView();
                var state = new PlayState();
                var bodyStub = new StubAttemptBody();
                var scene = new StubAttemptScene();
                var flow = new StubAttemptFlow(); // двойник потока: шаг ставит тест, как автомат до действия
                var flags = new AttemptFlags(flow, new CarrierState()); // признаки хода из шага и данных носителя (C1c)
                var media = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Manual }; // носителем управляет тело (S102)
                body(new AttemptHudOps(host, view, state, flags, bodyStub, media, () => scene), host, view, state, bodyStub, scene);
            });
        }

        /// <summary>Канонический кадр-пустышка в момент tSec: кости без валидных значений.</summary>
        private static CanonicalFrame EmptyFrame(double tSec)
        {
            return new CanonicalFrame(tSec, new double[CanonicalFrame.BoneCount * 3], new bool[CanonicalFrame.BoneCount],
                0.0, 0.0, 0.0, 0.0, 0.0, 1.14, 0.0);
        }

        /// <summary>Строка ноги складывается из настройки и сессии: без сессии и без сенсора
        /// строки нет, при сессии и видимом пользователе — счёт секунд калибровки (T18).</summary>
        [Fact]
        public void LegHudLine_FromSettingsSessionAndCalibration()
        {
            Run((ops, host, _, _, body, _) =>
            {
                var inv = CultureInfo.InvariantCulture;
                Assert.Null(ops.LegHudLine(inv, seen: true)); // сессии нет: строки нет
                host.OptsValue.NoSensor = true;
                Assert.Null(ops.LegHudLine(inv, seen: true)); // без сенсора строки нет (T18)
                host.OptsValue.NoSensor = false;
                using var session = new PlayerSession("kinect", new HudFakeSource(), () => null, () => "test");
                host.SessionValue = session;
                Assert.Null(ops.LegHudLine(inv, seen: false)); // пользователя не видно: строки нет
                body.Calibration.Collect(new Dictionary<string, LimbLengths>(), 12345L, DateTime.UtcNow); // сбор калибровки начат
                Assert.StartsWith("нога: калибрую", ops.LegHudLine(inv, seen: true)); // окно сбора: счёт секунд (T18)
            });
        }

        /// <summary>UpdateHud без сессии показывает надпись отсутствия сенсора (S30):
        /// табло паузы не ведётся.</summary>
        [Fact]
        public void UpdateHud_NoSession_ShowsSensorOffHud()
        {
            Run((ops, _, view, _, _, _) =>
            {
                ops.UpdateHud(12.0);

                Assert.Contains(view.Calls, call => call.StartsWith("SetHud без сенсора", StringComparison.Ordinal));
                Assert.DoesNotContain(view.Calls, call => call.StartsWith("SetPauseHud", StringComparison.Ordinal));
            });
        }

        /// <summary>UpdateGameChrome при открытом носителе показывает экран с данными трека:
        /// длительность без видео — последний кадр эталона (S54), оценка пуста, ход и скорость
        /// ведутся.</summary>
        [Fact]
        public void UpdateGameChrome_OpenCarrier_ShowsTrackData()
        {
            Run((ops, host, view, _, _, _) =>
            {
                host.UiModeValue = UiMode.Game;
                host.MediaOkValue = true; // носитель открыт: NaturalDuration пустого носителя без времени
                host.TrackValue = new CanonicalTrack(25.0, 0.8, new[] { EmptyFrame(2.5) });

                ops.UpdateGameChrome(7.0);

                Assert.NotNull(view.TimeArgs);
                Assert.Equal(7.0, view.TimeArgs!.Value.TSec);
                Assert.Equal(2.5, view.TimeArgs.Value.DurationSec); // длительность из трека
                Assert.False(view.ScoreArgs!.Value.HasScore); // оценки нет (скорер не дал результат)
                Assert.Contains("SetPlaying True", view.Calls);
                Assert.Contains("SetSpeed 1.0", view.Calls);
            });
        }

        /// <summary>UpdateGameChrome вне игрового оформления экран не ведёт (S53).</summary>
        [Fact]
        public void UpdateGameChrome_DebugUi_NothingShown()
        {
            Run((ops, _, view, _, _, _) =>
            {
                ops.UpdateGameChrome(7.0);

                Assert.Empty(view.Calls);
            });
        }

        /// <summary>UpdateGameChrome на идущем носителе прячет цифру отсчёта (S102, T112z-e5,
        /// ux-game-solo замечание 5): носитель пошёл — остатка отсчёта на экране нет ни в одном
        /// кадре, в том числе после принудительного показа поверх идущего трека.</summary>
        [Fact]
        public void UpdateGameChrome_CarrierRunning_HidesCountdownDigit()
        {
            Run((ops, host, view, _, _, _) =>
            {
                host.UiModeValue = UiMode.Game;
                host.MediaOkValue = true;
                host.CarrierHaltedValue = false; // носитель идёт
                view.ShowCountdown(3); // цифра осталась от отсчёта (снимок поймал переход)

                ops.UpdateGameChrome(2.0);

                Assert.Contains("ShowCountdown null", view.Calls);
            });
        }

        /// <summary>UpdateGameChrome на стоящем носителе цифру отсчёта не трогает (S102,
        /// T112z-e5): отсчёт попытки и «Приготовиться» идут при стоящем носителе.</summary>
        [Fact]
        public void UpdateGameChrome_CarrierHalted_CountdownDigitUntouched()
        {
            Run((ops, host, view, _, _, _) =>
            {
                host.UiModeValue = UiMode.Game;
                host.MediaOkValue = true;
                host.CarrierHaltedValue = true; // носитель стоит: идёт отсчёт

                ops.UpdateGameChrome(0.0);

                Assert.DoesNotContain("ShowCountdown null", view.Calls);
            });
        }

        /// <summary>Фейковый источник позы: кадры не подаются, сенсор не нужен.</summary>
        private sealed class HudFakeSource : IPoseSource
        {
            public string TrackerId => "kinect-sdk-2";

            public SensorInfo Sensor { get; } = new SensorInfo("fake", null, null, null);

            public bool IsAvailable => true;

#pragma warning disable CS0067
            public event Action<SkeletonFrame>? FrameReceived;
#pragma warning restore CS0067

            public void Start()
            {
            }

            public void Stop()
            {
            }

            public void Dispose()
            {
            }
        }
    }
}
