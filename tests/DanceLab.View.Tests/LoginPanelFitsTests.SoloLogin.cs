using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;
using Xunit.Abstractions;

namespace DanceLab.View.Tests
{
    public partial class LoginPanelFitsTests
    {
        /// <summary>Одиночный вход (дефект B, S122): верх подписи и низ рамки каждой панели
        /// («Эталон» и «Вы») внутри экрана входа, запас не меньше нуля — подписи и рамки
        /// не обрезаны.</summary>
        [Fact]
        public void SoloLogin_LabelsAndFramesInsideScreen()
        {
            Rect screen = Rect.Empty, leaderLabel = Rect.Empty, leaderFrame = Rect.Empty;
            Rect userLabel = Rect.Empty, userFrame = Rect.Empty;
            LoginBuild.Build(1320.0, 780.0, _ => { }, (chrome, _) =>
            {
                screen = LoginScreenProbe.ScreenBounds(chrome);
                leaderLabel = LoginScreenProbe.LeaderLabelBounds(chrome);
                leaderFrame = LoginScreenProbe.LeaderFrameBounds(chrome);
                userLabel = LoginScreenProbe.UserLabelBounds(chrome);
                userFrame = LoginScreenProbe.UserFrameBounds(chrome);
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
            LoginBuild.Build(1265.0, 715.0, _ => { }, (chrome, _) =>
            {
                screen = LoginScreenProbe.ScreenBounds(chrome);
                leaderLabel = LoginScreenProbe.LeaderLabelBounds(chrome);
                leaderFrame = LoginScreenProbe.LeaderFrameBounds(chrome);
                userLabel = LoginScreenProbe.UserLabelBounds(chrome);
                userFrame = LoginScreenProbe.UserFrameBounds(chrome);
                canvasHeight = LoginScreenProbe.LeaderScene(chrome).ActualHeight;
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
            LoginBuild.Build(1920.0, 1080.0, chrome =>
                chrome.SetRitualScene(new RitualLeader(TuningSettings.DefaultHoldSec).PoseAt(0), null, 0, string.Empty), (chrome, _) =>
            {
                leaderHeight = LoginScreenProbe.LeaderScene(chrome).ActualHeight;
                userHeight = LoginScreenProbe.UserScene(chrome).ActualHeight;
                output.WriteLine($"canvas heights: leader {leaderHeight:0.0}, user {userHeight:0.0}");
            });

            Assert.Equal(520.0, leaderHeight, 0);
            Assert.Equal(520.0, userHeight, 0);
        }
    }
}
