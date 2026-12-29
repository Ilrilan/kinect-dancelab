// SecondSceneDuoTests.cs — слои игроков второй сцены парной игры без окна (S6, S7,
// T109ze-b): оба слоя в строке 1 рамки второго вида рядом с secondGhost, без эталона
// (ReferenceOpacity 0) и без пола, подписей и стрелки; тик зон кормит слои теми же кадрами
// и отклонениями, что боковые зоны, выключение попытки вдвоём пустит слои вместе с зонами;
// одиночная игра кормит только вторую сцену каналом SetGhostUser, слои не кормятся.
// GhostCanvas запечатан: факты читаются по якорю (UserAnchor) и габариту фигуры игрока
// (UserBounds), как в GameChromeSecondSceneTests; зоны — настоящий DuoZoneRenderer на STA
// (StaRunner); настоящее окно без Show — раскладка, одиночный тик сессии и выключение
// парного вида (как в LoginLayoutTests).
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Canonical;
using DanceLab.Core.Play;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SecondSceneDuoTests
    {
        /// <summary>Раскладка слоёв (S6, T109ze-b): оба слоя в строке 1 рамки второго вида,
        /// общий родитель со второй сценой и поверх неё, без своей высоты; эталона у слоя нет
        /// (ReferenceOpacity 0), у корня эталона, без пола, подписей и стрелки.</summary>
        [Fact]
        public void SecondSceneUserLayers_Row1SameParent_NoReference_NoFlags()
        {
            StaRunner.Run(() =>
            {
                var window = new MainWindow(new Options()); // без Show: второй вид собирается в конструкторе
                var left = window.secondUserLeft;
                var right = window.secondUserRight;

                Assert.Equal(1, Grid.GetRow(left));
                Assert.Equal(1, Grid.GetRow(right));
                Assert.Equal(1, Grid.GetRow(window.secondGhost)); // все три холста в одной строке (S6)
                Assert.Same(window.secondGhost.Parent, left.Parent);
                Assert.Same(window.secondGhost.Parent, right.Parent);
                var host = (Grid)window.secondGhost.Parent; // secondViewHost (WindowViewParts): порядок наложения
                Assert.True(host.Children.IndexOf(left) > host.Children.IndexOf(window.secondGhost)
                    && host.Children.IndexOf(right) > host.Children.IndexOf(window.secondGhost),
                    "слои идут перед secondGhost в secondViewHost: должны быть после него, поверх");
                Assert.True(double.IsNaN(left.Height) && double.IsNaN(right.Height),
                    "у слоёв задана своя высота: они должны растягиваться по строке");
                Assert.Equal(0, left.ReferenceOpacity); // эталона у слоя нет: он рисуется в secondGhost
                Assert.Equal(0, right.ReferenceOpacity);
                Assert.True(left.UserAtReferenceRoot && right.UserAtReferenceRoot,
                    "у слоёв выключен UserAtReferenceRoot");
                Assert.False(left.ShowFloor || right.ShowFloor, "у слоёв включён пол");
                Assert.False(left.ShowLabels || right.ShowLabels, "у слоёв включены подписи");
                Assert.False(left.ShowDirectionArrow || right.ShowDirectionArrow, "у слоёв включена стрелка");
            });
        }

        /// <summary>Тик парной игры (S6, T109ze-b): оба слоя получили кадры игроков с теми же
        /// отклонениями, что боковые зоны.</summary>
        [Fact]
        public void DuoTick_FeedsBothUserLayers_WithZoneFrames()
        {
            StaRunner.Run(() =>
            {
                var h = new ZoneHarness();
                h.Track = Track();
                h.ArrangeCanvases();
                var frame = Frame(1.0);
                h.LeftPlayer.LastFrame = frame;
                h.LeftPlayer.LastComparison = new AttemptComparison(new double[CanonicalFrame.BoneCount], 0.1, 1.0);
                h.RightPlayer.LastFrame = frame;

                h.Create().Update(2.0);

                Assert.Same(frame, h.ZoneGhostLeft.UserAnchor);   // зоны получили кадры, как прежде
                Assert.Same(frame, h.ZoneGhostRight.UserAnchor);
                Assert.Same(frame, h.SecondUserLeft.UserAnchor);  // слои — те же кадры игроков (S6)
                Assert.Same(frame, h.SecondUserRight.UserAnchor);
                Assert.NotNull(h.SecondUserLeft.UserBounds());
                Assert.NotNull(h.SecondUserRight.UserBounds());   // фигуры игроков есть в обоих слоях
            });
        }

        /// <summary>Очистка зон (S6, T109ze-b): выключение попытки вдвоём пустит и слои.</summary>
        [Fact]
        public void DuoOff_ClearsZones_AndUserLayers()
        {
            StaRunner.Run(() =>
            {
                var h = new ZoneHarness();
                h.Track = Track();
                h.ArrangeCanvases();
                h.LeftPlayer.LastFrame = Frame(1.0);
                h.RightPlayer.LastFrame = Frame(1.0);
                h.Create().Update(2.0);
                Assert.NotNull(h.SecondUserLeft.UserBounds());
                Assert.NotNull(h.SecondUserRight.UserBounds());

                h.DuoOn = false; // попытка вдвоём кончилась: зоны пустеют, слои вместе с ними
                h.Create().Update(3.0);

                Assert.Null(h.ZoneGhostLeft.UserBounds());
                Assert.Null(h.ZoneGhostRight.UserBounds());
                Assert.Null(h.SecondUserLeft.UserBounds());
                Assert.Null(h.SecondUserRight.UserBounds());
            });
        }

        /// <summary>Кадра игрока одной стороны нет (S6, T109ze-b2): у ушедшего игрока зона и
        /// слой очищены, у оставшегося зона и слой с кадром (ветка «кадра игрока нет»
        /// DuoZoneRenderer.UpdateZoneSide). Сначала тик с кадрами обоих игроков, затем кадр
        /// слева убран: без очистки левые холсты остались бы с предыдущего тика.</summary>
        [Fact]
        public void PlayerLost_ClearsHisZoneAndLayer_KeepsOther()
        {
            StaRunner.Run(() =>
            {
                var h = new ZoneHarness();
                h.Track = Track();
                h.ArrangeCanvases();
                h.LeftPlayer.LastFrame = Frame(1.0);
                h.RightPlayer.LastFrame = Frame(1.0);

                h.Create().Update(2.0);
                Assert.NotNull(h.ZoneGhostLeft.UserBounds());    // до потери оба игрока накормлены
                Assert.NotNull(h.SecondUserLeft.UserBounds());

                h.LeftPlayer.LastFrame = null; // слева кадра нет: игрок пропал, справа на месте

                h.Create().Update(3.0);

                Assert.Null(h.ZoneGhostLeft.UserBounds());     // ушедший: зона и слой очищены
                Assert.Null(h.SecondUserLeft.UserBounds());
                Assert.NotNull(h.ZoneGhostRight.UserBounds()); // оставшийся: зона и слой с кадром
                Assert.NotNull(h.SecondUserRight.UserBounds());
            });
        }

        /// <summary>Одиночная игра (S7, T109ze-b2): одиночный тик сессии с кадром игрока через
        /// SetGhostUser кормит вторую сцену на настоящем окне, слои парной игры не кормятся
        /// и пусты.</summary>
        [Fact]
        public void SoloSetGhostUser_FeedsSecondGhost_NotUserLayers()
        {
            StaRunner.Run(() =>
            {
                var window = new MainWindow(new Options()); // без Show: канал сессии и второй холст собраны
                _ = window.attemptFeature; // сборка игрового экрана: AttachSecondScene подключил вторую сцену
                var f = Frame(1.0);

                ((ISensorSessionHost)window).SetGhostUser(f, null); // одиночная игра: канал SetGhostUser

                Assert.Same(f, window.secondGhost.UserAnchor); // вторая сцена накормлена, как прежде
                Assert.NotNull(window.secondGhost.UserBounds());
                Assert.Null(window.secondUserLeft.UserAnchor);   // слои парной игры не кормятся (S7)
                Assert.Null(window.secondUserRight.UserAnchor);
                Assert.Null(window.secondUserLeft.UserBounds());
                Assert.Null(window.secondUserRight.UserBounds());
            });
        }

        /// <summary>Выключение парного вида (S6, T109ze-b2): тик настоящего окна без пары
        /// зовёт делегаты очистки (MainWindow.Duo, DuoLayoutView.Update), зоны и слои
        /// пусты.</summary>
        [Fact]
        public void DuoLayoutOff_ClearsWindowZones_AndUserLayers()
        {
            StaRunner.Run(() =>
            {
                var window = new MainWindow(new Options()); // без Show: делегаты очистки живут в окне
                var f = Frame(1.0);
                window.duoScreen.ZoneGhostLeft.SetUser(f, null); // имитация прежних тиков вдвоём
                window.duoScreen.ZoneGhostRight.SetUser(f, null);
                window.secondUserLeft.SetUser(f, null);
                window.secondUserRight.SetUser(f, null);
                Assert.NotNull(window.duoScreen.ZoneGhostLeft.UserBounds());  // до выключения все четыре холста не пусты
                Assert.NotNull(window.duoScreen.ZoneGhostRight.UserBounds());
                Assert.NotNull(window.secondUserLeft.UserBounds());
                Assert.NotNull(window.secondUserRight.UserBounds());

                window.OnTick(); // DuoAttemptOn ложь: ветка соло зовёт clearZoneGhostLeft/Right окна

                Assert.Null(window.duoScreen.ZoneGhostLeft.UserBounds());
                Assert.Null(window.duoScreen.ZoneGhostRight.UserBounds());
                Assert.Null(window.secondUserLeft.UserBounds());
                Assert.Null(window.secondUserRight.UserBounds());
            });
        }

        /// <summary>Зоны и слои: ровно то, что передаёт окно (MainWindow.Duo, T109ze-b).</summary>
        private sealed class ZoneHarness
        {
            public readonly GhostCanvas ZoneGhostLeft = new GhostCanvas();
            public readonly GhostCanvas ZoneGhostRight = new GhostCanvas();
            public readonly GhostCanvas SecondUserLeft = new GhostCanvas();
            public readonly GhostCanvas SecondUserRight = new GhostCanvas();
            public readonly GhostCanvas Ghost = new GhostCanvas();
            public readonly Grid MainArea = new Grid();
            public CanonicalTrack? Track;
            public bool DuoOn = true;
            public bool Coverage = true;
            public readonly PlayerRun LeftPlayer = new PlayerRun();
            public readonly PlayerRun RightPlayer = new PlayerRun();

            public DuoZoneRenderer Create() => new DuoZoneRenderer(
                ZoneGhostLeft, ZoneGhostRight, SecondUserLeft, SecondUserRight, Ghost, MainArea,
                ghostLen: () => GhostLengths.FromLeg(0.8), track: () => Track,
                duoAttemptOn: () => DuoOn,
                playerBySide: side => side == PlayerSide.Left ? LeftPlayer : RightPlayer,
                coverageOk: comparison => Coverage,
                setZoneLost: (index, lost) => { },
                setZoneScore: (index, name, hasScore, running01) => { },
                duoLostHintSec: 1.0);

            /// <summary>Размеры холстов без окна: зоны 200x300 (порог ширины 50),
            /// центральный призрак 300x400, слои второй сцены 120x68.</summary>
            public void ArrangeCanvases()
            {
                Arrange(Ghost, 300, 400);
                Arrange(ZoneGhostLeft, 200, 300);
                Arrange(ZoneGhostRight, 200, 300);
                Arrange(SecondUserLeft, 120, 68);
                Arrange(SecondUserRight, 120, 68);
            }

            private static void Arrange(FrameworkElement element, double width, double height)
            {
                element.Measure(new Size(width, height));
                element.Arrange(new Rect(0, 0, width, height));
            }
        }

        /// <summary>Кадр эталона в момент tSec: восемь валидных костей стойки, двойник
        /// DuoZoneRendererTests.</summary>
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

        /// <summary>Эталон из двух кадров стойки на 0 и 1 с: сэмплер зажимает на крайний кадр.</summary>
        private static CanonicalTrack Track()
        {
            return new CanonicalTrack(25.0, 0.8, new[] { Frame(0.0), Frame(1.0) });
        }
    }
}
