// Тесты сущности AttemptStartGateOps (T111f8af2): логика ожидания начальной позы фичи
// попытки — тик ожидания, условие включения, сброс удержания. Хост сущности — локальная
// заглушка, вид — существующая StubAttemptView; окно не запускается.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using DanceLab.Core.Canonical;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Записывающая заглушка фичи и окна для сущности ожидания начальной позы
    /// (T111f8af2): ровно члены IAttemptStartGateHost; событие StartPoseHeld считает счётчиком.</summary>
    internal sealed class StubStartGateOpsHost : IAttemptStartGateHost
    {
        public int HeldCount;
        public bool DuoAttemptOnValue = false;
        public StubAttemptDuoRun[] DuoPlayersValue = { new StubAttemptDuoRun(), new StubAttemptDuoRun() };
        public StubAttemptBody SoloBodyValue = new StubAttemptBody();
        public CanonicalTrack? TrackValue = null;
        public bool StartGateValue = true;
        public ScoringParams ParamsValue = new ScoringParams();
        public TuningSettings TuningValue = TuningSettings.Default;
        public bool HasPoseSourceValue = false;

        public bool DuoAttemptOn() => DuoAttemptOnValue;
        public IAttemptDuoRun[] DuoPlayers => DuoPlayersValue;
        public IAttemptBody SoloBody => SoloBodyValue;
        public CanonicalTrack? Track => TrackValue;
        public bool StartGate => StartGateValue;
        public ScoringParams AttemptParams => ParamsValue;
        public TuningSettings Tuning => TuningValue;
        public bool HasPoseSource => HasPoseSourceValue;
        public void EmitStartPoseHeld() => HeldCount++;
    }

    public class AttemptStartGateOpsTests
    {
        private static (AttemptStartGateOps Ops, StubStartGateOpsHost Host, StubAttemptView View) Create()
        {
            var host = new StubStartGateOpsHost();
            var view = new StubAttemptView();
            return (new AttemptStartGateOps(_ => true, host, view), host, view); // правило покрытия: заглушка всегда true
        }

        /// <summary>Кадр игрока для ожидания (StopPoseDemo.Pose()): единый кадр и в эталоне,
        /// и в суррогате сенсора — сравнение даёт нулевое отклонение, игрок «встал».</summary>
        private static CanonicalFrame Pose() => StopPoseDemo.Pose();

        private static CanonicalTrack TrackWithPose()
        {
            return new CanonicalTrack(25.0, 0.8, new[] { Pose() }); // Sample(0) возвращает тот же кадр (зажим на крайний)
        }

        /// <summary>Тик вне ожидания начальной позы (флаг StartGate снят): вид не трогается,
        /// событие не подаётся.</summary>
        [Fact]
        public void Tick_GateOff_NoViewCalls_NoEvent()
        {
            var (ops, host, view) = Create();
            host.StartGateValue = false; // ход не в ожидании начальной позы
            host.TrackValue = TrackWithPose();
            host.HasPoseSourceValue = true; // источник позы есть, но ход не в ожидании
            host.SoloBodyValue.LastFrame = Pose();

            ops.UpdateStartGateTick();

            Assert.Empty(view.Calls);
            Assert.Equal(0, host.HeldCount);
        }

        /// <summary>Тик без позы игрока (демо-кадра и LastFrame нет): события нет, ожидание
        /// показывается с подсказкой «Войдите в кадр целиком», полоса пустая.</summary>
        [Fact]
        public void Tick_NoPose_NoEvent_HintShown_ProgressZero()
        {
            var (ops, host, view) = Create();
            host.HasPoseSourceValue = true; // источник позы есть, кадра игрока ещё нет
            host.TrackValue = TrackWithPose();

            ops.UpdateStartGateTick();

            Assert.Equal(0, host.HeldCount);
            Assert.Contains("ShowStartGate True", view.Calls);
            Assert.Contains("SetStartGateHint Войдите в кадр целиком", view.Calls);
            Assert.Contains("SetStartGateProgress 0.0", view.Calls);
        }

        /// <summary>Удержание позы: полоса удержания ведётся видом (доля больше нуля), по
        /// достижении HoldSec подаётся StartPoseHeld; сам отсчёт сущность не открывает.</summary>
        [Fact]
        public void Tick_PoseHeld_ShowsProgress_EmitsStartPoseHeld()
        {
            var (ops, host, view) = Create();
            host.TrackValue = TrackWithPose();
            host.HasPoseSourceValue = true; // источник позы есть
            host.SoloBodyValue.LastFrame = Pose(); // кадр игрока приходит через данные игроков (T112a6-b)
            host.TuningValue = new TuningSettings(1.0); // нижняя граница удержания: тест не ждёт дольше

            ops.UpdateStartGateTick(); // первый тик: «встал», удержание с нуля
            Assert.Equal(0, host.HeldCount);
            for (var i = 0; i < 50 && host.HeldCount == 0; i++)
            {
                Thread.Sleep(30); // часы удержания наблюдателя — реальное время; 50 тиков покрывают HoldSec 1 с
                ops.UpdateStartGateTick();
            }

            Assert.Equal(1, host.HeldCount);
            Assert.DoesNotContain(view.Calls, call => call.StartsWith("ShowCountdown", StringComparison.Ordinal));
            Assert.Contains(view.Calls, call => call.StartsWith("SetStartGateProgress ", StringComparison.Ordinal)
                && double.Parse(call.Substring("SetStartGateProgress ".Length), CultureInfo.InvariantCulture) > 0);
        }

        /// <summary>Сброс ожидания снимает удержание: сразу после сброса тик не подаёт нового
        /// события, хотя поза в кадре.</summary>
        [Fact]
        public void ResetStartGateHold_ClearsHold_NoEventAfter()
        {
            var (ops, host, _) = Create();
            host.TrackValue = TrackWithPose();
            host.HasPoseSourceValue = true; // источник позы есть
            host.SoloBodyValue.LastFrame = Pose(); // кадр игрока приходит через данные игроков (T112a6-b)
            host.TuningValue = new TuningSettings(1.0);
            for (var i = 0; i < 50 && host.HeldCount == 0; i++)
            {
                Thread.Sleep(30);
                ops.UpdateStartGateTick();
            }

            Assert.Equal(1, host.HeldCount); // удержание дошло до события
            ops.ResetStartGateHold(); // удержание «встал» начинается заново у каждого игрока
            ops.UpdateStartGateTick(); // тик сразу после сброса: удержание ещё не набрано

            Assert.Equal(1, host.HeldCount); // нового события нет
        }

        /// <summary>Условие включения: источник позы включает ожидание, без него ожидания нет;
        /// кадр игрокам доставляют данные игроков (обёртки держателя).</summary>
        [Fact]
        public void StartGateWanted_HasPoseSource()
        {
            var (ops, host, _) = Create();

            Assert.False(ops.StartGateWanted()); // без источника позы ожидания нет
            host.HasPoseSourceValue = true;
            Assert.True(ops.StartGateWanted()); // источник позы есть: сеанс сенсора
            host.HasPoseSourceValue = false;
            host.HasPoseSourceValue = true; // источник позы есть: демонстрационный кадр
            Assert.True(ops.StartGateWanted());
        }
    }
}
