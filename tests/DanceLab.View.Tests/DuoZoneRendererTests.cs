// Тесты сущности DuoZoneRenderer (T111f8du2): отрисовка зон игрового экрана вдвоём —
// без попытки вдвоём или без трека зоны пусты и подсказки скрыты, игрок без кадра
// дольше секунды даёт подсказку «игрока не видно», игрок с кадром и оценкой подаёт
// виду строку «имя NN%». Вид и игровая подача — записывающие делегаты, призраки зон —
// заглушки IGhostCanvasView с записью операций (T112s-c7): элементов WPF нет,
// StaRunner не нужен, окно не создаётся.

using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Core.Play;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Заглушка холста призрака (IGhostCanvasView, T112s-c7): операции показа
    /// записываются, масштаб, линия пола и размеры — поля, перевод точки — настроенный
    /// сдвиг; элемента WPF нет.</summary>
    internal sealed class StubGhostCanvas : IGhostCanvasView
    {
        public double ScaleValue = 125.0;
        public double FloorYValue = 368.0;
        public double WidthValue = 300.0;
        public double HeightValue = 400.0;
        public double TranslateTopY; // Y точки (0, 0) в системе холста отсчёта (сдвиг верха)

        public int SetLengthsCalls;
        public int SetReferenceCalls;
        public int SetStaticViewCalls;
        public int ScaleReads;
        public GhostLengths? LastLengths;
        public CanonicalFrame? LastUserFrame;
        public double[]? LastUserDeviation;
        public double LastStaticFloor = double.NaN;

        public void ResetFrame() { }
        public void SetLengths(GhostLengths newLengths) { SetLengthsCalls++; LastLengths = newLengths; }
        public void SetGroundShift(double legUnits) { }
        public void SetReference(CanonicalFrame frame) { SetReferenceCalls++; }
        public void SetUser(CanonicalFrame? frame, double[]? deviationRad) { LastUserFrame = frame; LastUserDeviation = deviationRad; }
        public void SetStaticView(double scalePxPerM, double floorScreenY, double centerScreenX)
        {
            SetStaticViewCalls++;
            LastStaticFloor = floorScreenY;
        }

        public double ScalePxPerM
        {
            get { ScaleReads++; return ScaleValue; }
        }

        public double FloorScreenY => FloorYValue;
        public double ActualWidth => WidthValue;
        public double ActualHeight => HeightValue;
        public double TranslatePointY(double x, double y, IGhostCanvasView relativeTo) => TranslateTopY;
    }

    /// <summary>Отрисовка зон игроков (T111f8du2): тик зон и подача вида.</summary>
    public class DuoZoneRendererTests
    {
        /// <summary>Призраки зон и записывающие делегаты: ровно то, что передаёт окно;
        /// размеры зон 200x300 (порог ширины 50), центральный призрак 300x400.</summary>
        private sealed class Harness
        {
            public readonly StubGhostCanvas ZoneGhostLeft = new StubGhostCanvas { WidthValue = 200, HeightValue = 300 };
            public readonly StubGhostCanvas ZoneGhostRight = new StubGhostCanvas { WidthValue = 200, HeightValue = 300 };
            public readonly StubGhostCanvas SecondUserLeft = new StubGhostCanvas();   // слои игроков второй сцены (S6, T109ze-b)
            public readonly StubGhostCanvas SecondUserRight = new StubGhostCanvas();
            public readonly StubGhostCanvas Ghost = new StubGhostCanvas();
            public readonly List<(int Index, bool Lost)> Lost = new List<(int, bool)>();
            public readonly List<(int Index, string Name, bool HasScore, double Running01)> Scores =
                new List<(int, string, bool, double)>();
            public bool DuoOn = true;
            public bool Coverage = true;
            public CanonicalTrack? Track;
            public readonly PlayerRun LeftPlayer = new PlayerRun();
            public readonly PlayerRun RightPlayer = new PlayerRun();

            public DuoZoneRenderer Create() => new DuoZoneRenderer(
                ZoneGhostLeft, ZoneGhostRight, SecondUserLeft, SecondUserRight, Ghost,
                ghostLen: () => GhostLengths.FromLeg(0.8), track: () => Track,
                duoAttemptOn: () => DuoOn,
                playerBySide: side => side == PlayerSide.Left ? LeftPlayer : RightPlayer,
                coverageOk: comparison => Coverage,
                setZoneLost: (index, lost) => Lost.Add((index, lost)),
                setZoneScore: (index, name, hasScore, running01) => Scores.Add((index, name, hasScore, running01)),
                duoLostHintSec: 1.0);
        }

        private static void Run(Action<Harness> body)
        {
            body(new Harness());
        }

        /// <summary>Без попытки вдвоём (T107e): обе зоны очищены, подсказки «игрока не видно»
        /// скрыты, счёт зон не подаётся; трек и игроки не читаются.</summary>
        [Fact]
        public void WithoutDuoAttempt_ClearsZones_AndHidesHints()
        {
            Run(h =>
            {
                h.DuoOn = false;
                h.Track = Track();
                h.Create().Update(5.0);

                Assert.Null(h.ZoneGhostLeft.LastUserFrame);
                Assert.Null(h.ZoneGhostRight.LastUserFrame);
                Assert.Null(h.SecondUserLeft.LastUserFrame);
                Assert.Null(h.SecondUserRight.LastUserFrame);
                Assert.Equal(0, h.ZoneGhostLeft.SetStaticViewCalls); // статичный вид зоны без попытки не ставится
                Assert.Equal(0, h.Ghost.ScaleReads); // масштаб центра без попытки не читается
                Assert.Equal(2, h.Lost.Count);
                Assert.Equal((0, false), h.Lost[0]);
                Assert.Equal((1, false), h.Lost[1]);
                Assert.Empty(h.Scores);
            });
        }

        /// <summary>Без трека (T107e): то же — зоны пусты, подсказки скрыты, счёт не подаётся.</summary>
        [Fact]
        public void WithoutTrack_ClearsZones_AndHidesHints()
        {
            Run(h =>
            {
                h.Create().Update(5.0);

                Assert.Null(h.ZoneGhostLeft.LastUserFrame);
                Assert.Null(h.ZoneGhostRight.LastUserFrame);
                Assert.Equal(0, h.ZoneGhostLeft.SetStaticViewCalls);
                Assert.Equal(2, h.Lost.Count);
                Assert.Equal((0, false), h.Lost[0]);
                Assert.Equal((1, false), h.Lost[1]);
                Assert.Empty(h.Scores);
            });
        }

        /// <summary>Эталон, масштаб и пол центра приходят в зоны операциями вида (T112s-c7):
        /// длины и кадр эталона — обеим зонам, масштаб и линия пола центра читаются у центра.</summary>
        [Fact]
        public void Update_FeedsZones_ReferenceLengthsAndCenterScale()
        {
            Run(h =>
            {
                h.Track = Track();
                h.Create().Update(2.0);

                Assert.Equal(1, h.ZoneGhostLeft.SetLengthsCalls);
                Assert.Equal(0.8, h.ZoneGhostLeft.LastLengths!.Value.LegLength, 10); // пропорции зон — как у центра
                Assert.Equal(1, h.ZoneGhostRight.SetLengthsCalls);
                Assert.Equal(1, h.ZoneGhostLeft.SetReferenceCalls); // кадр эталона — зоне (S26); сэмплер даёт копию кадра
                Assert.Equal(1, h.ZoneGhostRight.SetReferenceCalls);
                Assert.True(h.Ghost.ScaleReads >= 1); // масштаб и пол — от центрального холста (T107e)
            });
        }

        /// <summary>Зона ещё не разложилась (T107e): ширина меньше порога — статичный вид
        /// и кадр игрока не ставятся (фактическая ширина читается операцией вида).</summary>
        [Fact]
        public void NarrowZone_WaitsForLayout_SkipsStaticView()
        {
            Run(h =>
            {
                h.Track = Track();
                h.LeftPlayer.LastFrame = Frame(1.0);
                h.ZoneGhostLeft.WidthValue = 40; // ниже порога 50
                h.Create().Update(2.0);

                Assert.Equal(0, h.ZoneGhostLeft.SetStaticViewCalls);
                Assert.Null(h.ZoneGhostLeft.LastUserFrame);
            });
        }

        /// <summary>Игрок без кадра дольше секунды (S8, T107f2): подсказка «игрока не видно»
        /// подана виду для его зоны, у соседа с кадром подсказки нет; оба счёта без оценки.</summary>
        [Fact]
        public void PlayerWithoutFrame_ShowsLostHint_ForItsZone()
        {
            Run(h =>
            {
                h.Track = Track();
                h.LeftPlayer.Name = "Аня";
                h.LeftPlayer.LostSinceSec = 0.5;
                h.RightPlayer.Name = "Михаил";
                h.RightPlayer.LastFrame = Frame(1.0);

                h.Create().Update(2.0);

                Assert.Equal(2, h.Lost.Count);
                Assert.Equal((0, true), h.Lost[0]);  // 2.0 - 0.5 > 1.0: игрока не видно
                Assert.Equal((1, false), h.Lost[1]);
                Assert.Equal(2, h.Scores.Count);
                Assert.Equal((0, "Аня", false, 0.0), h.Scores[0]);
                Assert.Equal((1, "Михаил", false, 0.0), h.Scores[1]);
                Assert.Null(h.ZoneGhostLeft.LastUserFrame);   // кадра нет — призрак зоны пуст (T107e)
                Assert.NotNull(h.ZoneGhostRight.LastUserFrame);
                Assert.Equal(1, h.ZoneGhostLeft.SetStaticViewCalls); // вид зоны один и тот же с кадром и без (T110k)
            });
        }

        /// <summary>Игрок с кадром и оценкой (duel, S5, T107e): виду подана строка
        /// «имя NN%» с именем и бегущим процентом; подсказок потерь нет; кадр и краска
        /// отклонений приходят зоне и слою второй сцены операциями вида.</summary>
        [Fact]
        public void PlayerWithFrameAndScore_SubmitsNameAndPercent()
        {
            Run(h =>
            {
                h.Track = Track();
                var frame = Frame(1.0);
                h.LeftPlayer.Name = "Аня";
                h.LeftPlayer.LastFrame = frame;
                h.LeftPlayer.LastComparison = new AttemptComparison(new double[CanonicalFrame.BoneCount], 0.1, 1.0);
                h.LeftPlayer.LastScore = new AttemptScore(0.43, 0.5, 0, 1.0, 0.0);
                h.RightPlayer.Name = "Михаил";
                h.RightPlayer.LastFrame = Frame(1.0);
                h.ZoneGhostLeft.TranslateTopY = 10; // верх зоны на 10 px ниже верха центра

                h.Create().Update(2.0);

                Assert.Equal(2, h.Scores.Count);
                Assert.Equal((0, "Аня", true, 0.43), h.Scores[0]);
                Assert.Equal((1, "Михаил", false, 0.0), h.Scores[1]);
                Assert.All(h.Lost, entry => Assert.False(entry.Item2));
                Assert.Same(frame, h.ZoneGhostLeft.LastUserFrame);   // кадр игрока — зоне (S123)
                Assert.Same(frame, h.SecondUserLeft.LastUserFrame);  // и слою второй сцены (S6)
                Assert.Equal(CanonicalFrame.BoneCount, h.ZoneGhostLeft.LastUserDeviation!.Length); // краска отклонений
                Assert.Equal(1, h.ZoneGhostLeft.SetStaticViewCalls);
                // линия пола зоны — пол центра минус сдвиг верха зоны операцией TranslatePointY (T112s-c7)
                Assert.Equal(h.Ghost.FloorYValue - 10, h.ZoneGhostLeft.LastStaticFloor, 10);
            });
        }

        /// <summary>Кадр эталона в момент tSec: восемь валидных костей стойки, двойник
        /// PoseFrame из AttemptStopPoseOpsTests и DuoAttemptRunnerTests.</summary>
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
