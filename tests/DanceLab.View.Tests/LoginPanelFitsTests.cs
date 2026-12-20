using System;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;
using PlayerTrial;
using DanceLab.Core.Flow;
using Xunit;
using Xunit.Abstractions;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка доводки экрана входа (T110g2, specs/player/trial-pre-game.md, S122):
    /// во входе вдвоём блок состояния стоит правее рамки сцены и не наезжает на неё (дефект A:
    /// прежде рамка сцены простиралась на все три колонки, боковые панели были скрыты, и блок
    /// состояния занимал всю ширину поверх сцены); в одиночном входе подписи «Эталон»/«Вы» и
    /// обе рамки целиком в экране входа — верх подписи и низ рамки с запасом не меньше нуля
    /// (дефект B: на площади 715 высоты панели обрезались сверху и снизу, высота холстов
    /// считается от доступной высоты строк 2-6); на большом окне (1920 на 1080) высота холстов
    /// сцены равна прежней сцене 520. Экран строится в корне Grid через обёртку игровой площади
    /// (PlayArea.Layout, как окно и LoginLayoutTests); окно не создаётся и не показывается.
    /// </summary>
    public class LoginPanelFitsTests
    {
        private readonly ITestOutputHelper output;

        public LoginPanelFitsTests(ITestOutputHelper output)
        {
            this.output = output;
        }

        /// <summary>Строит экран входа без окна: корень окна rootWidth на rootHeight, обёртка
        /// игровой площади (PlayArea.Layout, как окно и LoginLayoutTests), в площади chrome.Root;
        /// экран показан до подачи, два прохода разметки — второй догоняет ширины и высоты панелей
        /// от SizeChanged входа. Замер выполняется в том же STA-потоке: свойства WPF чужого
        /// потока читать нельзя.</summary>
        private static void BuildLogin(double rootWidth, double rootHeight,
            Action<PreGameChrome> feed, Action<PreGameChrome, Grid> measure)
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var chromeRoot = (Grid)chrome.Root;
                var (areaWidth, areaHeight, top) = PlayArea.Layout(rootWidth, rootHeight);
                var window = new Grid { Width = rootWidth, Height = rootHeight };
                var area = new Grid();
                window.Children.Add(area);
                area.Children.Add(chrome.Root);
                area.Width = areaWidth;
                area.Height = areaHeight;
                area.VerticalAlignment = VerticalAlignment.Top; // сдвиг сверху, полосы поровну
                area.Margin = new Thickness(0, top, 0, 0);
                chrome.Show(PreGameScreen.Login);
                feed(chrome);
                Arrange(window, rootWidth, rootHeight);
                Arrange(window, rootWidth, rootHeight); // второй проход: размеры панелей от SizeChanged
                measure(chrome, chromeRoot);
            });
        }

        private static void Arrange(Grid root, double width, double height)
        {
            root.Measure(new Size(width, height));
            root.Arrange(new Rect(0, 0, width, height));
            root.UpdateLayout();
        }

        /// <summary>Вход вдвоём (дефект A, S122): блок состояния правее рамки сцены — левый край
        /// блока не меньше правого края рамки, наложение нулевое.</summary>
        [Fact]
        public void DuoLogin_StateBlockRightOfSceneFrame()
        {
            Rect stateBounds = Rect.Empty, frameBounds = Rect.Empty;
            BuildLogin(1320.0, 780.0, chrome => chrome.SetLoginDuo(true), (chrome, _) =>
            {
                stateBounds = chrome.LoginStateBounds;
                frameBounds = chrome.LoginDuoSceneFrameBounds;
                output.WriteLine($"state {stateBounds}, duo frame {frameBounds}");
            });

            Assert.False(stateBounds.IsEmpty, "блок состояния не размечен");
            Assert.False(frameBounds.IsEmpty, "рамка сцены входа вдвоём не размечена");
            Assert.True(stateBounds.Left >= frameBounds.Right - 0.5,
                "блок состояния наезжает на сцену: блок " + stateBounds.ToString()
                + ", рамка " + frameBounds.ToString());
        }

        /// <summary>Одиночный вход (дефект B, S122): верх подписи и низ рамки каждой панели
        /// («Эталон» и «Вы») внутри экрана входа, запас не меньше нуля — подписи и рамки
        /// не обрезаны.</summary>
        [Fact]
        public void SoloLogin_LabelsAndFramesInsideScreen()
        {
            Rect screen = Rect.Empty, leaderLabel = Rect.Empty, leaderFrame = Rect.Empty;
            Rect userLabel = Rect.Empty, userFrame = Rect.Empty;
            BuildLogin(1320.0, 780.0, _ => { }, (chrome, _) =>
            {
                screen = chrome.LoginScreenBounds;
                leaderLabel = chrome.LoginLeaderLabelBounds;
                leaderFrame = chrome.LoginLeaderFrameBounds;
                userLabel = chrome.LoginUserLabelBounds;
                userFrame = chrome.LoginUserFrameBounds;
                output.WriteLine($"screen {screen}, leader label {leaderLabel}, leader frame {leaderFrame}, "
                    + $"user label {userLabel}, user frame {userFrame}");
            });

            Assert.False(screen.IsEmpty, "экран входа не размечен");
            Assert.False(leaderLabel.IsEmpty && userLabel.IsEmpty, "подписи панелей не размечены");
            Assert.False(leaderFrame.IsEmpty && userFrame.IsEmpty, "рамки панелей не размечены");
            Assert.True(leaderLabel.Top >= screen.Top - 0.5 && userLabel.Top >= screen.Top - 0.5,
                "подпись панели обрезана сверху: «Эталон» " + leaderLabel.ToString() + ", «Вы» "
                + userLabel.ToString() + ", экран " + screen.ToString());
            Assert.True(leaderFrame.Bottom <= screen.Bottom + 0.5 && userFrame.Bottom <= screen.Bottom + 0.5,
                "рамка панели обрезана снизу: «Эталон» " + leaderFrame.ToString() + ", «Вы» "
                + userFrame.ToString() + ", экран " + screen.ToString());
        }

        /// <summary>Одиночный вход на низкой площади 1265 на 715 (дефект B, снимки T110g2):
        /// высота холста сжимается под высоту строк 2-6, подписи и рамки не обрезаны — прежде
        /// холст стоял 520, панель была выше строк, и подписи обрезались сверху, рамки снизу.</summary>
        [Fact]
        public void SoloLogin_LowArea_LabelsAndFramesInsideScreen()
        {
            Rect screen = Rect.Empty, leaderLabel = Rect.Empty, leaderFrame = Rect.Empty;
            Rect userLabel = Rect.Empty, userFrame = Rect.Empty;
            double canvasHeight = -1;
            BuildLogin(1265.0, 715.0, _ => { }, (chrome, _) =>
            {
                screen = chrome.LoginScreenBounds;
                leaderLabel = chrome.LoginLeaderLabelBounds;
                leaderFrame = chrome.LoginLeaderFrameBounds;
                userLabel = chrome.LoginUserLabelBounds;
                userFrame = chrome.LoginUserFrameBounds;
                canvasHeight = chrome.LoginLeaderScene.ActualHeight;
                output.WriteLine($"screen {screen}, canvas {canvasHeight:0.0}, leader label {leaderLabel}, "
                    + $"leader frame {leaderFrame}, user label {userLabel}, user frame {userFrame}");
            });

            Assert.False(screen.IsEmpty, "экран входа не размечен");
            Assert.True(canvasHeight > 0 && canvasHeight < 520.0,
                "высота холста не сжалась под высоту строк: " + canvasHeight.ToString("0.0"));
            Assert.True(leaderLabel.Top >= screen.Top - 0.5 && userLabel.Top >= screen.Top - 0.5,
                "подпись панели обрезана сверху: «Эталон» " + leaderLabel.ToString() + ", «Вы» "
                + userLabel.ToString() + ", экран " + screen.ToString());
            Assert.True(leaderFrame.Bottom <= screen.Bottom + 0.5 && userFrame.Bottom <= screen.Bottom + 0.5,
                "рамка панели обрезана снизу: «Эталон» " + leaderFrame.ToString() + ", «Вы» "
                + userFrame.ToString() + ", экран " + screen.ToString());
        }

        /// <summary>Одиночный вход на большом окне 1920 на 1080 (S122, T110g2): доступной высоты
        /// строк хватает — высота холста сцены равна прежней сцене 520, вид (масштаб и пол)
        /// считается по фактической высоте холста.</summary>
        [Fact]
        public void SoloLogin_LargeWindow_CanvasHeightIs520()
        {
            double leaderHeight = -1, userHeight = -1;
            BuildLogin(1920.0, 1080.0, chrome =>
                chrome.SetRitualScene(new RitualLeader(TuningSettings.DefaultHoldSec).PoseAt(0), null, 0, string.Empty), (chrome, _) =>
            {
                leaderHeight = chrome.LoginLeaderScene.ActualHeight;
                userHeight = chrome.LoginUserScene.ActualHeight;
                output.WriteLine($"canvas heights: leader {leaderHeight:0.0}, user {userHeight:0.0}");
            });

            Assert.Equal(520.0, leaderHeight, 0);
            Assert.Equal(520.0, userHeight, 0);
        }
    }
}
