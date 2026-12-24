using System;
using System.Linq;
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
    /// сцены равна прежней сцене 520. В «Это вы?» ряд из трёх кнопок переносится по ширине блока
    /// состояния (T110g3): на площади 1265 на 715 «Новый профиль» на второй строке, все три
    /// кнопки целиком в блоке состояния, на 1920 на 1080 — одна строка. Экран строится в корне
    /// Grid через обёртку игровой площади (PlayArea.Layout, как окно и LoginLayoutTests);
    /// окно не создаётся и не показывается.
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

        /// <summary>Состояние «Это вы?» (T110g3): ритуал Done, совпадение с «Демо» между
        /// порогами узнавания и предложения — в ряду три кнопки («Это я», «Выбрать профиль»,
        /// «Новый профиль»), как в StateChange_RebuildsRow (LoginRowStabilityTests).</summary>
        private static void FeedSuggest(PreGameChrome chrome)
        {
            var demo = DemoProfiles.Build(withDemo: true, demoCurrent: true).Profiles
                .First(p => p.Name == "Демо");
            var suggestSimilarity = (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2.0;
            chrome.SetRitual(new RitualState(RitualPhase.Done, 3, 1.0, null, null, true),
                new ProfileMatch(demo, suggestSimilarity), string.Empty);
        }

        /// <summary>Границы кнопки ряда входа в координатах корня (T110g3); кнопки нет — пустой.</summary>
        private static Rect ButtonBounds(Grid root, Button? button)
        {
            return button != null
                ? button.TransformToAncestor(root).TransformBounds(new Rect(button.RenderSize))
                : Rect.Empty;
        }

        /// <summary>Границы целиком внутри площади с допуском 0,5 пикселя (T110g3).</summary>
        private static bool Inside(Rect bounds, Rect area)
        {
            return !bounds.IsEmpty && !area.IsEmpty
                && bounds.Left >= area.Left - 0.5 && bounds.Top >= area.Top - 0.5
                && bounds.Right <= area.Right + 0.5 && bounds.Bottom <= area.Bottom + 0.5;
        }

        /// <summary>«Это вы?» на низкой площади 1265 на 715 (T110g3, снимок t110z4-login-suggest):
        /// ряд из трёх кнопок переносится — все три целиком внутри блока состояния, «Новый
        /// профиль» на второй строке (её верх ниже низа «Это я»).</summary>
        [Fact]
        public void SuggestLogin_LowArea_RowWrapsInsideStateBlock()
        {
            Rect state = Rect.Empty, itIsMe = Rect.Empty, pick = Rect.Empty, newProfile = Rect.Empty;
            BuildLogin(1265.0, 715.0, FeedSuggest, (chrome, root) =>
            {
                state = chrome.LoginStateBounds;
                itIsMe = ButtonBounds(root, chrome.LoginButtonByText("Это я"));
                pick = ButtonBounds(root, chrome.LoginButtonByText("Выбрать профиль"));
                newProfile = ButtonBounds(root, chrome.LoginButtonByText("Новый профиль"));
                output.WriteLine($"state {state}, itIsMe {itIsMe}, pick {pick}, newProfile {newProfile}");
            });

            Assert.False(state.IsEmpty, "блок состояния не размечен");
            Assert.False(itIsMe.IsEmpty || pick.IsEmpty || newProfile.IsEmpty,
                "в «Это вы?» нет всех трёх кнопок ряда: «Это я» " + itIsMe.IsEmpty
                + ", «Выбрать профиль» " + pick.IsEmpty + ", «Новый профиль» " + newProfile.IsEmpty);
            Assert.True(Inside(itIsMe, state) && Inside(pick, state) && Inside(newProfile, state),
                "кнопка ряда входа обрезана краем блока состояния: «Это я» " + itIsMe.ToString()
                + ", «Выбрать профиль» " + pick.ToString() + ", «Новый профиль» " + newProfile.ToString()
                + ", блок " + state.ToString());
            Assert.True(newProfile.Top >= itIsMe.Bottom - 0.5,
                "«Новый профиль» не на второй строке: её верх " + newProfile.Top.ToString("0.0")
                + " против низа «Это я» " + itIsMe.Bottom.ToString("0.0"));
        }

        /// <summary>«Это вы?» на большом окне 1920 на 1080 (T110g3): вид прежний — три кнопки
        /// на одной строке (верхние края равны с точностью 0,5 пикселя) и целиком внутри
        /// блока состояния.</summary>
        [Fact]
        public void SuggestLogin_LargeWindow_SingleRowInsideStateBlock()
        {
            Rect state = Rect.Empty, itIsMe = Rect.Empty, pick = Rect.Empty, newProfile = Rect.Empty;
            BuildLogin(1920.0, 1080.0, FeedSuggest, (chrome, root) =>
            {
                state = chrome.LoginStateBounds;
                itIsMe = ButtonBounds(root, chrome.LoginButtonByText("Это я"));
                pick = ButtonBounds(root, chrome.LoginButtonByText("Выбрать профиль"));
                newProfile = ButtonBounds(root, chrome.LoginButtonByText("Новый профиль"));
                output.WriteLine($"state {state}, itIsMe {itIsMe}, pick {pick}, newProfile {newProfile}");
            });

            Assert.False(state.IsEmpty, "блок состояния не размечен");
            Assert.False(itIsMe.IsEmpty || pick.IsEmpty || newProfile.IsEmpty,
                "в «Это вы?» нет всех трёх кнопок ряда: «Это я» " + itIsMe.IsEmpty
                + ", «Выбрать профиль» " + pick.IsEmpty + ", «Новый профиль» " + newProfile.IsEmpty);
            Assert.True(Math.Abs(itIsMe.Top - pick.Top) < 0.5 && Math.Abs(itIsMe.Top - newProfile.Top) < 0.5,
                "ряд не на одной строке: верх «Это я» " + itIsMe.Top.ToString("0.0")
                + ", «Выбрать профиль» " + pick.Top.ToString("0.0")
                + ", «Новый профиль» " + newProfile.Top.ToString("0.0"));
            Assert.True(Inside(itIsMe, state) && Inside(pick, state) && Inside(newProfile, state),
                "кнопка ряда входа обрезана краем блока состояния: «Это я» " + itIsMe.ToString()
                + ", «Выбрать профиль» " + pick.ToString() + ", «Новый профиль» " + newProfile.ToString()
                + ", блок " + state.ToString());
        }
    }
}
