// Features/SecondViewLayout.cs — чистые функции окна второго вида: размеры (T109ze-a2) и
// видимость слоёв игроков второй сцены (T109ze-a7); без элементов WPF. Правило
// (specs/player/reference-views.md, раздел «Игра: второй вид», S131, правки приёмки
// 29.12.2026): ширина окна — 32 процента ширины панели сцены, высота части — 16:9
// от ширины содержимого (ширина окна минус 4 пикселя рамки), высота окна = части ×
// высота части + 4 пикселя рамки; окно не выше 90 процентов высоты панели сцены
// и в парной игре не выше двух третей высоты средней колонки, иначе ширина считается
// обратной формулой от предела высоты.
// Панели и носители ведёт SecondViewController.UpdateSecondView.
namespace DanceLab.Player
{
    /// <summary>Размеры окна второго вида (S131, T109ze-a2) и видимость слоёв игроков
    /// второй сцены (S137, T109ze-a7): входы размеров — ширина и высота панели сцены,
    /// число показанных частей (1 или 2), высота средней колонки (0 вне парной игры);
    /// выходы — ширина окна и высота одной части.</summary>
    internal static class SecondViewLayout
    {
        /// <summary>Рамка окна второго вида: 4 пикселя поверх частей (BorderThickness 2
        /// вокруг содержимого), входят в высоту окна и в сравнение с границей высоты.</summary>
        internal const double FrameBorderPx = 4.0;

        /// <summary>Ширина окна и высота одной части (S131, T109ze-a4). Ширина панели 0 или
        /// не число — выход нули. Часть — 16:9 от ширины содержимого (ширина окна минус
        /// рамка); если высота окна (части × высота части плюс рамка) больше 90 процентов
        /// высоты панели сцены (панель выше 0) или больше двух третей средней колонки в
        /// парной игре (колонка выше 0, даже если высота панели сцены 0), ширина считается
        /// обратной формулой от предела высоты: содержимое (предел минус рамка) делится
        /// на части и переводится в 16:9, рамка добавляется обратно; предел ниже рамки —
        /// выход нули.</summary>
        internal static (double Width, double PartHeight) Compute(
            double panelWidth, double panelHeight, int parts, double duoCenterHeight)
        {
            if (!Positive(panelWidth))
            {
                return (0, 0); // панели нет или ширина не число: размеры не назначаем
            }

            var width = panelWidth * 0.32; // ширина окна — 32 процента ширины панели сцены (S131)
            var heightLimit = double.PositiveInfinity;
            if (panelHeight > 0)
            {
                heightLimit = panelHeight * 0.9; // окно не выше 90 процентов высоты панели сцены (S131)
            }

            if (duoCenterHeight > 0)
            {
                // в парной игре окно не выше двух третей высоты средней колонки (S131, T109ze),
                // работает и когда высота панели сцены ещё не известна
                var duoLimit = duoCenterHeight * 2.0 / 3.0;
                if (duoLimit < heightLimit)
                {
                    heightLimit = duoLimit;
                }
            }

            var part = (width - FrameBorderPx) * 9.0 / 16.0; // высота части — 16:9 от содержимого (T109ze-a4)
            var content = parts * part; // части одна над другой (S131)
            if (content + FrameBorderPx > heightLimit)
            {
                // обратная формула от предела высоты (T109ze-a4): содержимое точно в границе,
                // рамка сверху; предел ниже рамки даёт неположительную часть и выход нули ниже
                width = (heightLimit - FrameBorderPx) * 16.0 / 9.0 / parts + FrameBorderPx;
                part = (width - FrameBorderPx) * 9.0 / 16.0;
            }

            if (!Positive(width) || !Positive(part))
            {
                return (0, 0); // граница ниже рамки: окна нет
            }

            return (width, part);
        }

        private static bool Positive(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value) && value > 0;
        }

        /// <summary>Видимость слоя игрока второй сцены (S137, T109ze-a7, T112a8-a): слой
        /// видим, только когда вторая сцена показана, идёт парная игра и у игрока есть кадр
        /// (T112z-e5-b), иначе скрыт — правило окна ShowSecondSceneLayers
        /// (tools/player/MainWindow.Startup.cs): пустой GhostCanvas закрашивает холст и прячет
        /// призрак эталона, а над свёрнутой сценой слоёв не остаётся. Решение одно, зовут
        /// правило тик второй сцены, отказ файла второй камеры и контроллер второго вида
        /// после смены показа. Старые два входа — слой с кадром.</summary>
        internal static bool UserLayersVisible(bool secondSceneShown, bool duoAttemptOn)
        {
            return UserLayersVisible(secondSceneShown, duoAttemptOn, playerHasFrame: true);
        }

        /// <summary>Тот же правило с третьим входом «у игрока есть кадр» (T112z-e5-b): слой
        /// игрока без кадра скрыт — пустой слой закрашивал вторую сцену непрозрачным фоном
        /// (ux-game-duo замечание 3).</summary>
        internal static bool UserLayersVisible(bool secondSceneShown, bool duoAttemptOn, bool playerHasFrame)
        {
            return secondSceneShown && duoAttemptOn && playerHasFrame;
        }
    }
}
