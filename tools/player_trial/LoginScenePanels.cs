// LoginScenePanels.cs — панели сцены входа «Эталон» и «Вы»: два холста, подписи, размеры
// и статичный вид; вынесено из части PreGameChrome.Login.cs (T111f8lg2,
// specs/player/trial-architecture.md, строка T111f8sa): каждая часть становится своим
// классом, держатель оставляет тонкие переходники. Тела перенесены слово в слово,
// обращения к членам класса идут через chrome. (образец T111f8lg1: DuoLoginStateView;
// статический тип с параметром окна — образец WindowViewParts).

using System;
using System.Windows;
using System.Windows.Controls;

namespace PlayerTrial
{
    /// <summary>
    /// Панели сцены входа «Эталон» и «Вы» (S122, T110g): два холста, подписи, размеры и
    /// статичный вид обеих панелей. Статический тип: своего состояния нет, элементы класса
    /// и состояние держателя приходят параметром PreGameChrome. Держатель PreGameChrome
    /// зовёт через переходники с прежними именами.
    /// </summary>
    internal static class LoginScenePanels
    {
        /// <summary>Холст панели входа (S122, T110g): настройки прежней сцены 420 на 520
        /// (S63, T72a) — без пола, сетки, подписей и стрелки направления; вид задаёт
        /// SetRitualScene; фигура человека рисуется у корня эталона (S123).</summary>
        internal static GhostCanvas MakeLoginSceneCanvas()
        {
            var canvas = new GhostCanvas
            {
                Width = 420,
                Height = 520,
                ShowLabels = false,
                ShowFloor = false,
                ShowDirectionArrow = false,
                CameraYawRad = 0,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(24),
                UserAtReferenceRoot = true,
            };
            canvas.SetLengths(GhostLengths.FromLeg(0.85));
            canvas.SetGroundShift(0);
            return canvas;
        }
        /// <summary>Холст панели «Вы» со спокойным текстом «Встаньте перед сенсором» поверх
        /// (S122, T110g): текст виден, только когда кадра игрока нет; видимость ведёт SetRitualScene.</summary>
        internal static Grid BuildLoginUserSceneHost(PreGameChrome chrome)
        {
            var host = new Grid();
            host.Children.Add(chrome.loginUserScene);
            chrome.loginStandText = GameStyle.MakeText("Встаньте перед сенсором", 15, GameStyle.Solid(GameStyle.DimColor));
            chrome.loginStandText.HorizontalAlignment = HorizontalAlignment.Center;
            chrome.loginStandText.VerticalAlignment = VerticalAlignment.Center;
            chrome.loginStandText.TextWrapping = TextWrapping.Wrap;
            chrome.loginStandText.TextAlignment = TextAlignment.Center;
            chrome.loginStandText.Margin = new Thickness(24);
            chrome.loginStandText.IsHitTestVisible = false; // текст поверх холста, целей жеста не даёт (S74)
            host.Children.Add(chrome.loginStandText);
            return host;
        }
        /// <summary>Панель входа (S122, T110g): подпись «Эталон»/«Вы» шрифтом заголовков блока
        /// входа над рамкой; панель по центру колонки. Подпись отдаётся наружу (T110g2):
        /// высоту подписи снимает UpdateLoginPanelSizes.</summary>
        internal static StackPanel MakeLoginScenePanel(string caption, Border frame, out TextBlock label)
        {
            label = GameStyle.MakeText(caption, 24, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            label.HorizontalAlignment = HorizontalAlignment.Center;
            label.Margin = new Thickness(0, 0, 0, 6);
            var panel = new StackPanel
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };
            panel.Children.Add(label);
            panel.Children.Add(frame);
            return panel;
        }
        /// <summary>Ширина и высота панелей входа (S122, T110g, T110g2): обе панели равны друг другу
        /// и вписываются с блоком состояния не уже 440 в ширину входа; шире 420 панели не растут.
        /// Высота холстов — не больше 520 и не больше высоты строк 2-6 экрана входа (83 из 100 долей)
        /// за вычетом подписи с её отступом 6, полей холста 24 сверху и снизу, рамки 1 и полей рамки
        /// 12 сверху и снизу, чтобы подписи и обе рамки были видны целиком. Вход ещё не размечен —
        /// панели остаются 420 на 520.</summary>
        internal static void UpdateLoginPanelSizes(PreGameChrome chrome)
        {
            var total = chrome.loginScreen.ActualWidth;
            var totalHeight = chrome.loginScreen.ActualHeight;
            if (total <= 0 || totalHeight <= 0)
            {
                return;
            }

            const double panelChrome = (2 * 24) + 2 + (2 * 12); // поля холста 24, рамка 1, поля рамки 12
            const double stateChrome = 2 * 24; // поля блока состояния
            const double stateMinWidth = 440; // блок состояния не уже (S122, T110g)
            var width = Math.Floor(Math.Min(420.0,
                Math.Max(0.0, total - (stateMinWidth + stateChrome) - (2 * panelChrome)) / 2.0));
            chrome.loginLeaderScene.Width = width;
            chrome.loginUserScene.Width = width;

            // высота холстов (T110g2, S122): подписи и рамки панелей целиком в высоте строк 2-6
            const double rowsShare = 83.0 / 100.0; // строки 2-6 входа: 83 из 100 долей высоты
            const double panelHeightChrome = 6 + (2 * 24) + 2 + (2 * 12); // отступ подписи 6, поля холста 24, рамка 1, поля рамки 12
            var labelHeight = Math.Max(chrome.loginScenesView.LeaderLabel.ActualHeight, chrome.loginScenesView.UserLabel.ActualHeight);
            if (labelHeight <= 0)
            {
                labelHeight = 32; // подпись 24 пт до первой разметки: оценка высоты строки
            }

            var height = Math.Floor(Math.Min(520.0,
                Math.Max(0.0, (totalHeight * rowsShare) - labelHeight - panelHeightChrome)));
            chrome.loginLeaderScene.Height = height;
            chrome.loginUserScene.Height = height;
            if (chrome.loginRitualState.HasLeader)
            {
                ApplyLoginSceneView(chrome); // ось корня по центру новой ширины (S122, T110g)
            }
        }
        /// <summary>Статичный вид обеих панелей входа (S122, T110g): одинаковый масштаб, линия пола
        /// и ось корня по центру холста — фигуры обеих панелей одного размера и одной высоты над полом.
        /// Масштаб и пол считаются по фактической высоте холста, а не от прежней сцены 520 (T110g2).</summary>
        internal static void ApplyLoginSceneView(PreGameChrome chrome)
        {
            var sceneHeight = chrome.loginLeaderScene.Height;
            if (double.IsNaN(sceneHeight) || sceneHeight <= 0)
            {
                sceneHeight = 520; // до разметки: прежняя сцена 420 на 520 (S63, T72a)
            }

            var centerX = chrome.loginUserScene.Width / 2.0;
            chrome.loginLeaderScene.SetStaticView((sceneHeight * 0.84) / 1.9, sceneHeight * 0.92, centerX);
            chrome.loginUserScene.SetStaticView((sceneHeight * 0.84) / 1.9, sceneHeight * 0.92, centerX);
        }
    }
}
