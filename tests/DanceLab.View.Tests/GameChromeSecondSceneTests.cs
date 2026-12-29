// GameChromeSecondSceneTests.cs — канал человека во вторую сцену второго вида без окна (S135,
// S2, T109ze-a): окно при сборке передаёт второй холст (AttachSecondScene), SetGhostUser кормит
// основной холст и присоединённую вторую сцену одними аргументами, включая null; без
// присоединения — только основной холст. GhostCanvas запечатан, записывающей заглушки холста
// нет: факты читаются по якорю (UserAnchor) и габариту фигуры игрока (UserBounds) — internal
// поверхность с InternalsVisibleTo. WPF-элементы требуют STA, каждый факт идёт через StaRunner.
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Canonical;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class GameChromeSecondSceneTests
    {
        [Fact]
        public void SetGhostUser_WithAttachedSecondScene_FeedsBothCanvases()
        {
            StaRunner.Run(() =>
            {
                var (chrome, main, second) = Make(attached: true);
                var f = Frame(1.0);

                chrome.SetGhostUser(f, null); // тот же момент танца, что у основной сцены (S2)

                Assert.Same(f, main.UserAnchor); // непустой кадр стал якорем обоих холстов
                Assert.Same(f, second.UserAnchor);
                Assert.NotNull(main.UserBounds());
                Assert.NotNull(second.UserBounds()); // фигура игрока есть в обеих сценах
            });
        }

        [Fact]
        public void SetGhostUser_WithoutAttachedSecondScene_FeedsMainOnly()
        {
            StaRunner.Run(() =>
            {
                var (chrome, main, second) = Make(attached: false);
                var f = Frame(2.0);

                chrome.SetGhostUser(f, null); // второй холст не передан: поведение прежнее

                Assert.Same(f, main.UserAnchor);
                Assert.Null(second.UserAnchor); // второй холст не кормится
                Assert.Null(second.UserBounds());
            });
        }

        [Fact]
        public void SetGhostUser_Null_ReachesBothCanvases()
        {
            StaRunner.Run(() =>
            {
                var (chrome, main, second) = Make(attached: true);
                chrome.SetGhostUser(Frame(1.0), null);
                Assert.NotNull(main.UserBounds());
                Assert.NotNull(second.UserBounds());

                chrome.SetGhostUser(null, null); // потеря сессии/нет сенсора: null уходит в оба (S2)

                Assert.Null(main.UserBounds()); // фигуры игрока нет в основной сцене
                Assert.Null(second.UserBounds()); // и во второй сцене исчезла вместе с ней
            });
        }

        /// <summary>Игровой экран с холстами: основной идёт в UseAttemptElements, второй окно
        /// передаёт AttachSecondScene при сборке (S135, T109ze-a).</summary>
        private static (GameChrome Chrome, GhostCanvas Main, GhostCanvas Second) Make(bool attached)
        {
            var chrome = new GameChrome();
            var main = new GhostCanvas();
            var second = new GhostCanvas();
            chrome.UseAttemptElements(new TextBlock(), new TextBlock(), new Button(), new Border(), new TextBlock(),
                new TextBlock(), new TextBlock(), new StackPanel(), new Grid(), new TextBlock[1], new TextBlock[1],
                new TextBlock[1], new TextBlock[1], new TextBlock(), main, new Grid(), new ScaleTransform(),
                new TranslateTransform());
            if (attached)
            {
                chrome.AttachSecondScene(second);
            }

            return (chrome, main, second);
        }

        private static CanonicalFrame Frame(double tSec) => new CanonicalFrame(tSec,
            new double[CanonicalFrame.BoneCount * 3], new bool[CanonicalFrame.BoneCount], 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0);
    }
}
