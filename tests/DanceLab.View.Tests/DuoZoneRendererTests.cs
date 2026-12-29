// Тесты сущности DuoZoneRenderer (T111f8du2): отрисовка зон игрового экрана вдвоём —
// без попытки вдвоём или без трека зоны пусты и подсказки скрыты, игрок без кадра
// дольше секунды даёт подсказку «игрока не видно», игрок с кадром и оценкой подаёт
// виду строку «имя NN%». Вид и игровая подача — записывающие делегаты, призраки зон —
// настоящие GhostCanvas на STA (StaRunner), окно не создаётся.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Play;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Отрисовка зон игроков (T111f8du2): тик зон и подача вида.</summary>
    public class DuoZoneRendererTests
    {
        /// <summary>Призраки зон и записывающие делегаты: ровно то, что передаёт окно.</summary>
        private sealed class Harness
        {
            public readonly GhostCanvas ZoneGhostLeft = new GhostCanvas();
            public readonly GhostCanvas ZoneGhostRight = new GhostCanvas();
            public readonly GhostCanvas SecondUserLeft = new GhostCanvas();   // слои игроков второй сцены (S6, T109ze-b)
            public readonly GhostCanvas SecondUserRight = new GhostCanvas();
            public readonly GhostCanvas Ghost = new GhostCanvas();
            public readonly Grid MainArea = new Grid();
            public readonly List<(int Index, bool Lost)> Lost = new List<(int, bool)>();
            public readonly List<(int Index, string Name, bool HasScore, double Running01)> Scores =
                new List<(int, string, bool, double)>();
            public bool DuoOn = true;
            public bool Coverage = true;
            public CanonicalTrack? Track;
            public readonly PlayerRun LeftPlayer = new PlayerRun();
            public readonly PlayerRun RightPlayer = new PlayerRun();

            public DuoZoneRenderer Create() => new DuoZoneRenderer(
                ZoneGhostLeft, ZoneGhostRight, SecondUserLeft, SecondUserRight, Ghost, MainArea,
                ghostLen: () => GhostLengths.FromLeg(0.8), track: () => Track,
                duoAttemptOn: () => DuoOn,
                playerBySide: side => side == PlayerSide.Left ? LeftPlayer : RightPlayer,
                coverageOk: comparison => Coverage,
                setZoneLost: (index, lost) => Lost.Add((index, lost)),
                setZoneScore: (index, name, hasScore, running01) => Scores.Add((index, name, hasScore, running01)),
                duoLostHintSec: 1.0);

            /// <summary>Размеры холстов без окна: зона 200x300 (порог ширины 50),
            /// центральный призрак 300x400 (масштаб fallback 400/3.2).</summary>
            public void ArrangeCanvases()
            {
                Arrange(Ghost, 300, 400);
                Arrange(ZoneGhostLeft, 200, 300);
                Arrange(ZoneGhostRight, 200, 300);
            }

            private static void Arrange(FrameworkElement element, double width, double height)
            {
                element.Measure(new Size(width, height));
                element.Arrange(new Rect(0, 0, width, height));
            }
        }

        private static void Run(Action<Harness> body)
        {
            StaRunner.Run(() =>
            {
                var h = new Harness();
                body(h);
            });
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

                Assert.Equal(2, h.Lost.Count);
                Assert.Equal((0, false), h.Lost[0]);
                Assert.Equal((1, false), h.Lost[1]);
                Assert.Empty(h.Scores);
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
                h.ArrangeCanvases();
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
            });
        }

        /// <summary>Игрок с кадром и оценкой (duel, S5, T107e): виду подана строка
        /// «имя NN%» с именем и бегущим процентом; подсказок потерь нет.</summary>
        [Fact]
        public void PlayerWithFrameAndScore_SubmitsNameAndPercent()
        {
            Run(h =>
            {
                h.Track = Track();
                h.ArrangeCanvases();
                h.LeftPlayer.Name = "Аня";
                h.LeftPlayer.LastFrame = Frame(1.0);
                h.LeftPlayer.LastComparison = new AttemptComparison(new double[CanonicalFrame.BoneCount], 0.1, 1.0);
                h.LeftPlayer.LastScore = new AttemptScore(0.43, 0.5, 0, 1.0, 0.0);
                h.RightPlayer.Name = "Михаил";
                h.RightPlayer.LastFrame = Frame(1.0);

                h.Create().Update(2.0);

                Assert.Equal(2, h.Scores.Count);
                Assert.Equal((0, "Аня", true, 0.43), h.Scores[0]);
                Assert.Equal((1, "Михаил", false, 0.0), h.Scores[1]);
                Assert.All(h.Lost, entry => Assert.False(entry.Item2));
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
