// RecordCardCarrierViewTests.cs — операции ICarrierView и их потребители (T112s-c6a):
// по тесту на каждую операцию интерфейса — заглушка StubCarrierView записывает вызов;
// потребители карточки записи зовут операции на заглушке и умеют падать (исключение
// заглушки доходит наружу). Файл без элементов WPF: собственные заглушки хостов
// CarrierSpeedHost/CarrierStartHost без TextBlock и ползков, виды и команды чужих фич —
// готовые безэлементные заглушки SplitView/SplitGameView/SplitAttempt/SplitHistory/
// SplitLogin/SplitClock/SplitMedia. Прогон без окна и без STA.

using System;
using System.Collections.Generic;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class RecordCardCarrierViewTests
    {
        // --- по тесту на каждую операцию ICarrierView: заглушка записывает вызов ---

        [Fact]
        public void Open_RecordsSourceInCalls()
        {
            var carrier = new StubCarrierView();
            carrier.Open(new Uri("file:///C:/temp/v.mp4"));
            Assert.Contains("Open file:///C:/temp/v.mp4", carrier.Calls);
        }

        [Fact]
        public void Play_RecordsCall() => AssertOpRecordsCall(c => c.Play(), "Play");

        [Fact]
        public void Pause_RecordsCall() => AssertOpRecordsCall(c => c.Pause(), "Pause");

        [Fact]
        public void Stop_RecordsCall() => AssertOpRecordsCall(c => c.Stop(), "Stop");

        [Fact]
        public void Close_RecordsCall() => AssertOpRecordsCall(c => c.Close(), "Close");

        private static void AssertOpRecordsCall(Action<StubCarrierView> op, string entry)
        {
            var carrier = new StubCarrierView();
            op(carrier);
            Assert.Equal(new[] { entry }, carrier.Calls);
        }

        [Fact]
        public void Position_SetAndGet_UseTestValue()
        {
            var carrier = new StubCarrierView();
            carrier.Position = TimeSpan.FromSeconds(3.5);
            Assert.Equal(TimeSpan.FromSeconds(3.5), carrier.Position);
            Assert.Contains("Position 3.5", carrier.Calls);
        }

        [Fact]
        public void Duration_ReturnsTestValue()
        {
            var carrier = new StubCarrierView { DurationValue = TimeSpan.FromSeconds(95) };
            Assert.Equal(TimeSpan.FromSeconds(95), carrier.Duration);
        }

        [Fact]
        public void Speed_SetAndGet_UseTestValue()
        {
            var carrier = new StubCarrierView();
            carrier.Speed = 1.5;
            Assert.Equal(1.5, carrier.Speed);
            Assert.Contains("Speed 1.5", carrier.Calls);
        }

        [Fact]
        public void IsMuted_SetAndGet_UseTestValue()
        {
            var carrier = new StubCarrierView();
            carrier.IsMuted = true;
            Assert.True(carrier.IsMuted);
            Assert.Contains("IsMuted True", carrier.Calls);
        }

        [Fact]
        public void Stub_Throws_OnNextCall()
        {
            var carrier = new StubCarrierView { ErrorOnNextCall = new InvalidOperationException("носитель умер") };
            Assert.Throws<InvalidOperationException>(() => carrier.Pause());
            carrier.Play(); // флаг одноразовый: следующий вызов не падает и записывается
            Assert.Equal(new[] { "Pause", "Play" }, carrier.Calls);
        }

        // --- потребители: смена скорости зовёт Speed, старт попытки зовёт Pause ---

        /// <summary>Заглушка окна для смены скорости без элементов WPF (T112s-c6a).</summary>
        private sealed class CarrierSpeedHost : IRecordCardSpeedHost, IRestartClockGuardOps // второй интерфейс: операции владельца над окном защиты часов (T112s-c10b)
        {
            public double SpeedFactorValue = 1.0;
            public int ViewCountValue = 1;
            public bool MediaOkValue;
            public bool Media2OkValue;
            public DateTime RestartClockGuardUtcValue;
            public readonly StubCarrierView MediaValue = new StubCarrierView();
            public readonly StubCarrierView Media2Value = new StubCarrierView();
            public readonly SplitClock Fallback = new SplitClock();
            public readonly SplitClock MusicTail = new SplitClock();

            double IRecordCardSpeedHost.SpeedFactor { get => SpeedFactorValue; set => SpeedFactorValue = value; }
            int IRecordCardSpeedHost.ViewCount => ViewCountValue;
            bool IRecordCardSpeedHost.MusicEnded => false;
            ICarrierView IRecordCardSpeedHost.Media => MediaValue;
            ICarrierView IRecordCardSpeedHost.Media2 => Media2Value;
            bool IRecordCardSpeedHost.MediaOk => MediaOkValue;
            bool IRecordCardSpeedHost.Media2Ok => Media2OkValue;
            DateTime IRecordCardSpeedHost.RestartClockGuardUtc => RestartClockGuardUtcValue;
            public readonly List<string> GuardLog = new List<string>(); // вызовы операций владельца (T112s-c10b)
            void IRestartClockGuardOps.ClearRestartClockGuard() { RestartClockGuardUtcValue = DateTime.MinValue; GuardLog.Add("ClearRestartClockGuard"); }
            void IRestartClockGuardOps.ArmRestartClockGuard(DateTime nowUtc) { RestartClockGuardUtcValue = nowUtc; GuardLog.Add("ArmRestartClockGuard"); }
            public void ShowSpeed(double value, string text) { }
            IRecordCardClock IRecordCardSpeedHost.FallbackClock => Fallback;
            IRecordCardClock IRecordCardSpeedHost.MusicTailClock => MusicTail;
        }

        /// <summary>Заглушка окна для старта попытки без элементов WPF (T112s-c6a).</summary>
        private sealed class CarrierStartHost : IRecordCardStartHost
        {
            public string CardSeqValue = "";
            public bool MediaOkValue;
            public int ViewCountValue = 1;
            public bool Media2OkValue;
            public string? SpeedSoundFileValue;
            public readonly StubCarrierView MediaValue = new StubCarrierView();
            public readonly StubCarrierView Media2Value = new StubCarrierView();
            public readonly StubCarrierView SpeedMediaValue = new StubCarrierView();

            string IRecordCardStartHost.CardSeq => CardSeqValue;
            Options IRecordCardStartHost.Opts { get; set; } = new Options();
            string? IRecordCardStartHost.PreviewOfferShownSeq { get; set; }
            bool IRecordCardStartHost.MediaOk => MediaOkValue;
            ICarrierView IRecordCardStartHost.Media => MediaValue;
            int IRecordCardStartHost.ViewCount => ViewCountValue;
            bool IRecordCardStartHost.Media2Ok => Media2OkValue;
            ICarrierView IRecordCardStartHost.Media2 => Media2Value;
            string? IRecordCardStartHost.SpeedSoundFile => SpeedSoundFileValue;
            ICarrierView IRecordCardStartHost.SpeedMedia => SpeedMediaValue;
            IRecordCardDuoRun[] IRecordCardStartHost.DuoPlayers => Array.Empty<IRecordCardDuoRun>();
            IReadOnlyList<AttemptRecord> IRecordCardStartHost.History => Array.Empty<AttemptRecord>();
            bool IRecordCardStartHost.DuoAttemptOn() => false;
        }

        /// <summary>Смена скорости пишет скорость в носители операцией Speed (S17, T109zb,
        /// T112s-c6a): потребитель зовёт операцию интерфейса, а не SpeedRatio носителя.</summary>
        [Fact]
        public void SetSpeed_WritesSpeedOperation_ToCarrierStub()
        {
            var host = new CarrierSpeedHost { MediaOkValue = true, Media2OkValue = true, ViewCountValue = 2, RestartClockGuardUtcValue = DateTime.UtcNow }; // поле предустановлено: тест умеет падать (ревью, замечание 3)
            new RecordCardSpeed(host, new SplitView(), new SplitGameView(), () => new SplitAttempt(), () => new SplitMedia(), host)
                .SetSpeed(1.5);
            Assert.Contains("Speed 1.5", host.MediaValue.Calls);
            Assert.Contains("Speed 1.5", host.Media2Value.Calls);
            Assert.Equal(1.5, host.SpeedFactorValue);
            Assert.Equal(DateTime.MinValue, host.RestartClockGuardUtcValue); // окно защиты снято операцией владельца (T112s-c10b)
            Assert.Contains("ClearRestartClockGuard", host.GuardLog);
        }

        /// <summary>Потребитель умеет падать (T112s-c6a): отказ носителя доходит наружу,
        /// смена скорости его не глотает.</summary>
        [Fact]
        public void SetSpeed_DoesNotSwallowCarrierError()
        {
            var host = new CarrierSpeedHost { MediaOkValue = true };
            host.MediaValue.ErrorOnNextCall = new InvalidOperationException("носитель умер");
            Assert.Throws<InvalidOperationException>(() =>
                new RecordCardSpeed(host, new SplitView(), new SplitGameView(), () => new SplitAttempt(), () => new SplitMedia(), host)
                    .SetSpeed(1.3));
        }

        /// <summary>Старт попытки ставит носители на паузу операцией Pause (S106, T109o2,
        /// T112s-c6a): основной носитель, второй вид и носитель звука скорости.</summary>
        [Fact]
        public void OfferPreview_PausesMediaMedia2AndSpeedMedia()
        {
            var host = new CarrierStartHost
            {
                CardSeqValue = "mLO5",
                MediaOkValue = true,
                Media2OkValue = true,
                ViewCountValue = 2,
                SpeedSoundFileValue = "speed.wav",
            };
            new RecordCardStart(host, new SplitView(), () => new SplitAttempt(), () => new SplitHistory(),
                () => new SplitLogin(), _ => { }).OfferPreview();
            Assert.Contains("Pause", host.MediaValue.Calls);
            Assert.Contains("Pause", host.Media2Value.Calls);
            Assert.Contains("Pause", host.SpeedMediaValue.Calls);
        }
    }
}
