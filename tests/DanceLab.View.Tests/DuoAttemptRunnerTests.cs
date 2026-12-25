// Тесты сущности DuoAttemptRunner (T111f8du1): ход попытки вдвоём — игрок по стороне и по телу,
// второй игрок пары, старт попытки (закрепление по местам, сброс счёта), демо-кадр на полу,
// демо-тик двух игроков. Хост сущности — локальная заглушка; окно не запускается.
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Core.Play;
using DanceLab.Core.Reconstruction;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Заглушка окна для сущности хода попытки вдвоём (T111f8du1): ровно члены
    /// IDuoAttemptHost; сенсора нет (NoSensor), тела мест и кадры эталона подают тесты,
    /// вызовы и готовые кадры собирает списками.</summary>
    internal sealed class StubDuoAttemptHost : IDuoAttemptHost
    {
        public List<string> Calls { get; } = new List<string>();
        public List<CanonicalFrame?> ReadyFrames { get; } = new List<CanonicalFrame?>();
        public bool DuoAttemptOnValue = true;
        public PlayerSession? SessionValue = null;
        public bool NoSensorValue = true;
        public CanonicalTrack? TrackValue = null;
        public bool PreviewModeValue = false;
        public double ReferenceGroundShiftValue = 0.4;
        public double DuoDemoLagSecValue = 2.0;
        public ScoringParams ScoringParamsValue = new ScoringParams();
        public double ClockSecondsValue = 5.0;
        public List<BodySpot> AttemptBodySpotsValue = new List<BodySpot>();

        public bool DuoAttemptOn() => DuoAttemptOnValue;
        public PlayerSession? Session => SessionValue;
        public bool NoSensor => NoSensorValue;
        public CanonicalTrack? Track => TrackValue;
        public bool PreviewMode => PreviewModeValue;
        public double ReferenceGroundShift => ReferenceGroundShiftValue;
        public double DuoDemoLagSec => DuoDemoLagSecValue;
        public ScoringParams AttemptParams => ScoringParamsValue;
        public double ClockSeconds() { Calls.Add("ClockSeconds"); return ClockSecondsValue; }
        public List<BodySpot> AttemptBodySpots() { Calls.Add("AttemptBodySpots"); return AttemptBodySpotsValue; }
        public AttemptComparison? StepUserBody(UserBody body, double t, ReconstructedPose? pose,
            IReadOnlyDictionary<string, LimbLengths>? lengths, CanonicalFrame? readyFrame,
            long deviceTimeUs, double profileLegM, out CanonicalFrame? userFrame, bool score)
        {
            Calls.Add("StepUserBody");
            ReadyFrames.Add(readyFrame);
            userFrame = null;
            return null;
        }
    }

    public class DuoAttemptRunnerTests
    {
        private static (DuoAttemptRunner Runner, StubDuoAttemptHost Host) Create()
        {
            var host = new StubDuoAttemptHost();
            return (new DuoAttemptRunner(host), host);
        }

        /// <summary>Игрок по стороне места: до первого закрепления (обе стороны Left) — по
        /// индексу (0 — левый, 1 — правый запасной), после закрепления — по совпавшей стороне.</summary>
        [Fact]
        public void PlayerBySide_BeforePinningByIndex_AfterPinningBySide()
        {
            var (runner, _) = Create();
            Assert.Same(runner.DuoPlayers[0], runner.PlayerBySide(PlayerSide.Left));
            Assert.Same(runner.DuoPlayers[1], runner.PlayerBySide(PlayerSide.Right)); // Right не найден: запасной по индексу 1

            runner.DuoPlayers[1].Side = PlayerSide.Right;

            Assert.Same(runner.DuoPlayers[1], runner.PlayerBySide(PlayerSide.Right));
        }

        /// <summary>Игрок по номеру тела: совпадение по BodyId; null и неизвестное тело — не найден.</summary>
        [Fact]
        public void FindPlayerByBody_MatchesBodyId_NullOtherwise()
        {
            var (runner, _) = Create();
            runner.DuoPlayers[1].BodyId = 7;

            Assert.Same(runner.DuoPlayers[1], runner.FindPlayerByBody(7));
            Assert.Null(runner.FindPlayerByBody(null));
            Assert.Null(runner.FindPlayerByBody(9));
        }

        /// <summary>Второй игрок пары: для любого игрока — другой элемент массива.</summary>
        [Fact]
        public void OtherPlayer_ReturnsPairMate()
        {
            var (runner, _) = Create();

            Assert.Same(runner.DuoPlayers[1], runner.OtherPlayer(runner.DuoPlayers[0]));
            Assert.Same(runner.DuoPlayers[0], runner.OtherPlayer(runner.DuoPlayers[1]));
        }

        /// <summary>Старт попытки: игроки закрепляются по телам мест (левое тело — левый игрок),
        /// каждому новый скорер с теми же параметрами, счёт, покрытие и признак «попытка в ходу»
        /// обнулены, потеря и кадры сброшены.</summary>
        [Fact]
        public void StartDuoAttempt_PinsPlayersBySlotBodies_ResetsScores()
        {
            var (runner, host) = Create();
            host.TrackValue = Track(); // трек есть: скореры строятся
            host.AttemptBodySpotsValue = new List<BodySpot> { new BodySpot(3, -1.0, 2.0), new BodySpot(4, 1.0, 2.0) };
            var oldScorer = runner.DuoPlayers[0].Scorer = new AttemptScorer(host.TrackValue, host.ScoringParamsValue);
            runner.DuoPlayers[1].CoverageCount = 5;
            runner.DuoPlayers[1].LostSinceSec = 1.0;
            runner.DuoPlayers[1].AttemptOpen = true;

            runner.StartDuoAttempt();

            Assert.Equal(PlayerSide.Left, runner.DuoPlayers[0].Side);
            Assert.Equal(3, runner.DuoPlayers[0].BodyId);
            Assert.Equal(PlayerSide.Right, runner.DuoPlayers[1].Side);
            Assert.Equal(4, runner.DuoPlayers[1].BodyId);
            Assert.NotSame(oldScorer, runner.DuoPlayers[0].Scorer); // новый AttemptScorer
            Assert.NotNull(runner.DuoPlayers[1].Scorer);
            Assert.Null(runner.DuoPlayers[0].LastScore);
            Assert.Equal(double.NaN, runner.DuoPlayers[0].LastScoredT);
            Assert.Equal(0, runner.DuoPlayers[0].CoverageSum);
            Assert.Equal(0, runner.DuoPlayers[1].CoverageCount);
            Assert.False(runner.DuoPlayers[0].AttemptOpen); // «попытка в ходу» ставит первый оценённый кадр (UserBodyStep)
            Assert.False(runner.DuoPlayers[1].AttemptOpen);
            Assert.Null(runner.DuoPlayers[1].LostSinceSec);
            Assert.Null(runner.DuoPlayers[1].LastFrame);
            Assert.Null(runner.DuoPlayers[1].LastComparison);
            Assert.Contains("ClockSeconds", host.Calls);
            Assert.Contains("AttemptBodySpots", host.Calls);
        }

        /// <summary>Демо-кадр на полу: высота корня минус поправка пола, исходный кадр не изменён.</summary>
        [Fact]
        public void DemoFrameOnFloor_RootOnFloor_SourceFrameUntouched()
        {
            var frame = Frame(1.5);

            var onFloor = DuoAttemptRunner.DemoFrameOnFloor(frame, 0.4);

            Assert.Equal(1.1, onFloor.RootHeight, 6);
            Assert.Equal(1.5, frame.RootHeight, 6);
            Assert.Equal(frame.TSec, onFloor.TSec);
        }

        /// <summary>Демо-тик двух игроков: оба места заняты, каждый игрок получил тик кода
        /// игрока с готовым кадром эталона, стоящим на полу (корень минус поправка); потери нет.</summary>
        [Fact]
        public void UpdateLiveDuo_DemoMode_FeedsFloorFramesToBothPlayers()
        {
            var (runner, host) = Create();
            host.TrackValue = Track();
            host.AttemptBodySpotsValue = new List<BodySpot> { new BodySpot(3, -1.0, 2.0), new BodySpot(4, 1.0, 2.0) };

            runner.UpdateLiveDuo(2.0);

            Assert.Equal(2, host.ReadyFrames.Count);
            Assert.All(host.ReadyFrames, f => Assert.Equal(1.1, f!.RootHeight, 6));
            Assert.Null(runner.DuoPlayers[0].LostSinceSec);
            Assert.Null(runner.DuoPlayers[1].LostSinceSec);
        }

        /// <summary>Кадр эталона с корнем на высоте rootHeight в момент tSec: восемь валидных
        /// костей стойки, двойник PoseFrame из AttemptStopPoseOpsTests.</summary>
        private static CanonicalFrame Frame(double tSec, double rootHeight = 1.5)
        {
            var bones = new double[CanonicalFrame.BoneCount * 3];
            var valid = new bool[CanonicalFrame.BoneCount];
            for (var i = 0; i < valid.Length; i++)
            {
                valid[i] = true;
            }

            return new CanonicalFrame(tSec, bones, valid, 0.0, 0.0, 0.0, 0.0, 0.0, rootHeight, 0.0);
        }

        /// <summary>Эталон из двух кадров стойки (корень 1.5) на 0 и 1 с: сэмплер зажимает
        /// на крайний кадр вне диапазона.</summary>
        private static CanonicalTrack Track()
        {
            return new CanonicalTrack(25.0, 0.8, new[] { Frame(0.0), Frame(1.0) });
        }
    }
}
