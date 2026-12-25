// T111f8lg3: средства проверок раскладки входа вынесены из PreGameChrome.Login.cs
// (правило «Виды», specs/player/trial-architecture.md, T111f8): границы элементов экрана
// входа в координатах корня, число колонок, холсты панелей, видимость спокойного текста
// и поиск видимой кнопки по тексту. Это средства проверок регрессий и тестов раскладки,
// а не поведение экрана; тип статический, экран приходит параметром chrome, тела
// перенесены слово в слово (образец ChromeGridMetrics, T111f8pg6).

using System;
using System.Windows;
using System.Windows.Controls;

namespace PlayerTrial
{
    /// <summary>
    /// Средства проверок раскладки экрана входа (T111f8lg3): зовут их проверки регрессий
    /// и тесты раскладки; поведения экрана здесь нет. Элементы и подвиды класса приходят
    /// через параметр chrome.
    /// </summary>
    internal static class LoginScreenProbe
    {
        /// <summary>
        /// Видимая кнопка места входа вдвоём с таким текстом (trial-duel, раздел 4, T107c2):
        /// в ряду строки или под ним; side 0 — левое место, 1 — правое; кнопки нет — null.
        /// </summary>
        internal static Button? DuoSideButton(PreGameChrome chrome, int side, string text)
        {
            return FindDuoButton(side == 0 ? chrome.loginDuoPanelView.DuoLeftRow : chrome.loginDuoPanelView.DuoRightRow, text)
                ?? FindDuoButton(side == 0 ? chrome.loginDuoPanelView.DuoLeftExtra : chrome.loginDuoPanelView.DuoRightExtra, text);
        }
        private static Button? FindDuoButton(Panel panel, string text)
        {
            foreach (var child in panel.Children)
            {
                if (child is Button button && button.Visibility == Visibility.Visible
                    && (button.Content as string ?? (button.Content as TextBlock)?.Text) == text)
                {
                    return button;
                }
            }

            return null;
        }
        /// <summary>Кнопка ряда входа по тексту подписи (T110z4, проверки ряда): null, если такой нет.</summary>
        internal static Button? ButtonByText(PreGameChrome chrome, string text)
        {
            return FindDuoButton(chrome.loginButtons, text);
        }
        /// <summary>Рамка сцены входа вдвоём в координатах корня экранов до трека — для проверки
        /// «рамка внутри колонки» (trial-duel, раздел 4, T107c2); рамки нет — пустой прямоугольник.</summary>
        internal static Rect DuoSceneFrameBounds(PreGameChrome chrome)
        {
            if (!chrome.duoLoginView.LoginOn)
            {
                return Rect.Empty;
            }

            try
            {
                return chrome.loginScenesView.DuoSceneFrame.TransformToAncestor(chrome.root).TransformBounds(
                    new Rect(0, 0, chrome.loginScenesView.DuoSceneFrame.ActualWidth, chrome.loginScenesView.DuoSceneFrame.ActualHeight));
            }
            catch (InvalidOperationException)
            {
                // рамка ещё не в дереве (старт окна): границ нет
                return Rect.Empty;
            }
        }
        /// <summary>Ширина колонки сцены входа (экран входа делится пополам) — для проверки
        /// «рамка внутри колонки» (trial-duel, раздел 4, T107c2).</summary>
        internal static double SceneColumnWidth(PreGameChrome chrome) => chrome.loginScreen.ActualWidth / 2.0;
        /// <summary>Границы экрана входа в координатах корня экранов до трека (T110g2) — для
        /// проверок «панели целиком в площади» и «строки и кнопки внутри площади»; экрана нет
        /// в дереве — пустой прямоугольник.</summary>
        internal static Rect ScreenBounds(PreGameChrome chrome) => ElementBounds(chrome, chrome.loginScreen);
        /// <summary>Границы блока состояния входа в координатах корня (T110g2) — для проверки
        /// «блок состояния входа вдвоём правее сцены и не наезжает на неё».</summary>
        internal static Rect StateBounds(PreGameChrome chrome) => ElementBounds(chrome, chrome.loginStateBlockView.State);
        /// <summary>Границы строк мест и кнопок входа вдвоём в координатах корня (T110g2) —
        /// для проверки «строки мест и кнопки входа вдвоём внутри площади».</summary>
        internal static Rect DuoRowsBounds(PreGameChrome chrome) => ElementBounds(chrome, chrome.loginDuoPanelView.Panel);
        /// <summary>Границы подписи и рамки панели «Эталон» в координатах корня (T110g2) —
        /// для проверки «подписи и рамки не обрезаны».</summary>
        internal static Rect LeaderLabelBounds(PreGameChrome chrome) => ElementBounds(chrome, chrome.loginScenesView.LeaderLabel);
        internal static Rect LeaderFrameBounds(PreGameChrome chrome) => ElementBounds(chrome, chrome.loginScenesView.LeaderFrame);
        /// <summary>Границы подписи и рамки панели «Вы» в координатах корня (T110g2) —
        /// для проверки «подписи и рамки не обрезаны».</summary>
        internal static Rect UserLabelBounds(PreGameChrome chrome) => ElementBounds(chrome, chrome.loginScenesView.UserLabel);
        internal static Rect UserFrameBounds(PreGameChrome chrome) => ElementBounds(chrome, chrome.loginScenesView.UserFrame);
        /// <summary>Границы элемента входа в координатах корня экранов до трека (T110g2):
        /// прямоугольник фактического размера; элемент ещё не в дереве (старт окна) — пустой.</summary>
        private static Rect ElementBounds(PreGameChrome chrome, FrameworkElement element)
        {
            try
            {
                return element.TransformToAncestor(chrome.root).TransformBounds(new Rect(element.RenderSize));
            }
            catch (InvalidOperationException)
            {
                return Rect.Empty; // элемент ещё не в дереве: границ нет
            }
        }
        /// <summary>Холст панели «Эталон» входа (S122, T110g) — для проверок раскладки.</summary>
        internal static GhostCanvas LeaderScene(PreGameChrome chrome) => chrome.loginLeaderScene;
        /// <summary>Холст панели «Вы» входа (S122, T110g) — для проверок раскладки.</summary>
        internal static GhostCanvas UserScene(PreGameChrome chrome) => chrome.loginUserScene;
        /// <summary>Видимость спокойного текста «Встаньте перед сенсором» в панели «Вы»
        /// (S122, T110g) — для проверок раскладки.</summary>
        internal static Visibility StandTextVisibility(PreGameChrome chrome) => chrome.loginStandText.Visibility;
        /// <summary>Число колонок экрана входа (S122, T110g): три — «Эталон», блок состояния, «Вы».</summary>
        internal static int ColumnCount(PreGameChrome chrome) => chrome.loginScreen.ColumnDefinitions.Count;
    }
}
