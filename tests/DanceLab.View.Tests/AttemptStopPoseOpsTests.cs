// Тесты сущности AttemptStopPoseOps (T111f8af1): логика позы остановки фичи попытки —
// тик распознавания, пауза по позе, конец показа по позе, сброс трекеров, интервалы эталона.
// Хост сущности — локальная заглушка, вид — существующая StubAttemptView; окно не запускается.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using DanceLab.Core.Canonical;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Записывающая заглушка фичи и окна для сущности позы остановки (T111f8af1):
    /// ровно члены IAttemptStopPoseHost; срабатывания и вызовы собирает списками.</summary>
    internal sealed class StubStopPoseOpsHost : IAttemptStopPoseHost
    {
        public List<string> Calls { get; } = new List<string>();
        public List<int> FiredPlayers { get; } = new List<int>();
        public bool DuoAttemptOnValue = false;
        public CanonicalTrack? TrackValue = null;
        public bool PausedValue = false;
        public bool FinalShownValue = false;
        public int CountdownRemainingValue = 0;
        public CanonicalFrame? StopPoseDemoFrameValue = null;
        public double SpeedFactorValue = 1.0;
        public double ClockSecondsValue = 12.0;
        public double StopPoseStartClockValue = double.NaN;
        public StopPoseParams ParamsValue = new StopPoseParams();
        public StubAttemptBody SoloBodyValue = new StubAttemptBody();
        public StubAttemptDuoRun[] DuoPlayersValue = { new StubAttemptDuoRun(), new StubAttemptDuoRun() };

        public bool DuoAttemptOn() => DuoAttemptOnValue;
        public IAttemptDuoRun[] DuoPlayers => DuoPlayersValue;
        public IAttemptBody SoloBody => SoloBodyValue;
        public CanonicalTrack? Track => TrackValue;
        public bool Paused => PausedValue;
        public bool FinalShown => FinalShownValue;
        public int CountdownRemaining => CountdownRemainingValue;
        public CanonicalFrame? StopPoseDemoFrame => StopPoseDemoFrameValue;
        public double SpeedFactor => SpeedFactorValue;
        public double ClockSeconds() { Calls.Add("ClockSeconds"); return ClockSecondsValue; }
        public string Pos() { Calls.Add("Pos"); return "12.000"; }
        public void EndPreview(bool done, double sec) => Calls.Add("EndPreview " + done + " " + sec.ToString("0.000", CultureInfo.InvariantCulture));
        public void RestartDiag(string who, string extra) => Calls.Add("RestartDiag " + who);
        public void PauseFromStopPose() => Calls.Add("PauseFromStopPose");
        public double StopPoseStartClock { get => StopPoseStartClockValue; set => StopPoseStartClockValue = value; }
        public void EmitStopPoseFired(int playerIndex) => FiredPlayers.Add(playerIndex);
    }

    public class AttemptStopPoseOpsTests
    {
        private static (AttemptStopPoseOps Ops, StubStopPoseOpsHost Host, StubAttemptView View, StopPoseTracker[] Trackers) Create()
        {
            var host = new StubStopPoseOpsHost();
            var trackers = new[] { new StopPoseTracker(host.ParamsValue), new StopPoseTracker(host.ParamsValue) };
            var view = new StubAttemptView();
            return (new AttemptStopPoseOps(trackers, host.ParamsValue, host, view), host, view, trackers);
        }

        /// <summary>Тик без кадра игрока (демо-кадра и LastFrame нет): событие не подаётся,
        /// индикатор не показывается.</summary>
        [Fact]
        public void Tick_NoPose_NoEvent_NoHoldShown()
        {
            var (ops, host, view, _) = Create();
            host.TrackValue = new CanonicalTrack(25.0, 0.8, new[] { StopPoseDemo.Pose() }); // трек идёт: не пауза, не отсчёт, не финал

            ops.UpdateStopPoseTick(12.0);

            Assert.Empty(host.FiredPlayers);
            Assert.Contains("SetStopPoseHold False 0", view.Calls);
            Assert.DoesNotContain(view.Calls, call => call.StartsWith("SetStopPoseHold True", StringComparison.Ordinal));
        }

        /// <summary>Поза остановки в кадре: первый тик ставит удержание (индикатор True,
        /// число секунд минимум 1), по достижении HoldSec подаётся StopPoseFired с номером
        /// игрока; саму паузу сущность не ставит (её ставит действие PauseByStopPose).</summary>
        [Fact]
        public void Tick_PoseHeld_ShowsHold_EmitsStopPoseFired()
        {
            var (ops, host, view, _) = Create();
            host.ParamsValue.HoldSec = 0.001; // порог читается трекером на каждом шаге
            host.TrackValue = new CanonicalTrack(25.0, 0.8, new[] { StopPoseDemo.Pose() });
            host.StopPoseDemoFrameValue = StopPoseDemo.Pose(); // без сенсора: синтетический кадр игрока

            ops.UpdateStopPoseTick(12.0); // первый тик: поза взята на удержание
            Assert.Contains("SetStopPoseHold True 1", view.Calls); // StopPoseSecondsLeft: минимум 1
            for (var i = 0; i < 5 && host.FiredPlayers.Count == 0; i++)
            {
                Thread.Sleep(20); // часы удержания наблюдателя — реальное время; тик не больше 0,1 с
                ops.UpdateStopPoseTick(12.0 + (0.25 * (i + 1)));
            }

            Assert.Equal(new[] { 0 }, host.FiredPlayers);
            Assert.DoesNotContain("PauseFromStopPose", host.Calls);
        }

        /// <summary>Сброс трекеров: удержание и срабатывание сняты (состояние None),
        /// индикатор спрятан.</summary>
        [Fact]
        public void ResetTrackers_ClearsState_HidesIndicator()
        {
            var (ops, host, view, trackers) = Create();
            host.ParamsValue.HoldSec = 0.001;
            host.TrackValue = new CanonicalTrack(25.0, 0.8, new[] { StopPoseDemo.Pose() });
            host.StopPoseDemoFrameValue = StopPoseDemo.Pose();
            ops.UpdateStopPoseTick(12.0); // удержание идёт
            Assert.Contains("SetStopPoseHold True 1", view.Calls);

            ops.ResetStopPoseTrackers();

            Assert.Equal(StopPoseState.None, trackers[0].State);
            Assert.Equal(StopPoseState.None, trackers[1].State);
            Assert.Contains("SetStopPoseHold False 0", view.Calls);
        }

        /// <summary>Интервалы эталона: без трека пусты; по треку пересчитываются (синтетический
        /// эталон со стоп-позой даёт интервал); подстановка регрессий видна через
        /// StopPoseIntervals и InReferenceStopPose.</summary>
        [Fact]
        public void Intervals_RecomputeByTrack_SetByRegressions()
        {
            var (ops, host, _, _) = Create();
            host.ParamsValue.HoldSec = 0.001; // порог интервалов: HoldSec, масштабируется скоростью внутри Find

            ops.RecomputeStopPoseIntervals(); // трека нет
            Assert.Empty(ops.StopPoseIntervals);
            Assert.False(ops.InReferenceStopPose(1.0));

            host.TrackValue = TrackWithStopPose();
            ops.RecomputeStopPoseIntervals(); // по треку: стоп-поза держится по всему эталону
            Assert.NotEmpty(ops.StopPoseIntervals);
            Assert.True(ops.InReferenceStopPose(1.0));

            ops.SetStopPoseIntervals(new List<(double FromSec, double ToSec)> { (0.5, 2.0) }); // подстановка регрессий
            Assert.Single(ops.StopPoseIntervals);
            Assert.Equal((0.5, 2.0), ops.StopPoseIntervals[0]);
            Assert.True(ops.InReferenceStopPose(0.5));
            Assert.False(ops.InReferenceStopPose(2.1));
        }

        /// <summary>Действия по позе идут через хост: пауза ставит отметку отката из часов
        /// трека (трекер без позы: NaN), зовёт PauseFromStopPose и прячет индикатор сбросом;
        /// показ кончается без итога (EndPreview False).</summary>
        [Fact]
        public void PauseByStopPose_SetsRollbackClock_PausesByHost_PreviewEndsByHost()
        {
            var (ops, host, view, _) = Create();

            ops.PauseByStopPose(0); // трекер без позы: HoldStartTrackSec = NaN

            Assert.Equal(12.0, host.StopPoseStartClockValue); // часы трека окна
            Assert.Contains("PauseFromStopPose", host.Calls);
            Assert.Contains("RestartDiag поза-остановки", host.Calls);
            Assert.Contains("SetStopPoseHold False 0", view.Calls); // сброс трекеров при паузе

            ops.PreviewEndByPose();
            Assert.Contains("EndPreview False 12.000", host.Calls); // конец показа без итога (S106)
        }

        /// <summary>Синтетический эталон со стоп-позой: 0..5 с шагом 0,25 с, поза держится
        /// по всему треку (Find находит один интервал на весь эталон).</summary>
        private static CanonicalTrack TrackWithStopPose()
        {
            var frames = new List<CanonicalFrame>();
            for (var k = 0; k <= 20; k++)
            {
                frames.Add(PoseFrame(k * 0.25));
            }

            return new CanonicalTrack(4.0, 0.83, frames);
        }

        /// <summary>Кадр стоп-позы в момент tSec: правое плечо 45° от вертикали вбок, остальные
        /// руки в стойке 8°, ноги стойки, торс вертикален. Минимальный двойник PoseFrame из
        /// тестов ядра (tests/DanceLab.Core.Tests/StopPoseTests.Helpers.cs): восемь валидных костей.</summary>
        private static CanonicalFrame PoseFrame(double tSec)
        {
            var bones = new double[CanonicalFrame.BoneCount * 3];
            SetArm(bones, 0, 8.0, 1.0);                  // uArmL
            SetArm(bones, 1, StopPoseDemo.ArmDeg, -1.0); // uArmR: 45 в сторону правой руки
            SetArm(bones, 2, 8.0, 1.0);                  // lArmL
            SetArm(bones, 3, StopPoseDemo.ArmDeg, -1.0); // lArmR
            SetLeg(bones, 4, 0.01);                      // thighL
            SetLeg(bones, 5, -0.01);                     // thighR
            SetLeg(bones, 6, 0.0);                       // shinL
            SetLeg(bones, 7, 0.0);                       // shinR

            var valid = new bool[CanonicalFrame.BoneCount];
            for (var i = 0; i < valid.Length; i++)
            {
                valid[i] = true;
            }

            return new CanonicalFrame(tSec, bones, valid, 0.0, 0.0, 0.0, 0.0, 0.0, 1.14, 0.0);
        }

        /// <summary>Плечо и предплечье стороны sign на angleDeg от вертикали вниз.</summary>
        private static void SetArm(double[] bones, int index, double angleDeg, double sign)
        {
            var e = angleDeg * Math.PI / 180.0;
            bones[index * 3] = sign * Math.Sin(e);
            bones[(index * 3) + 1] = -Math.Cos(e);
            bones[(index * 3) + 2] = 0.0;
        }

        /// <summary>Кость ноги: направление (x, −1, 0), нормализованное, как бедро стойки.</summary>
        private static void SetLeg(double[] bones, int index, double x)
        {
            var length = Math.Sqrt((x * x) + 1.0);
            bones[index * 3] = x / length;
            bones[(index * 3) + 1] = -1.0 / length;
            bones[(index * 3) + 2] = 0.0;
        }
    }
}
