// Игровая площадь по «Считалке» (T109lf): отношение сторон не уже 1,65 к 1; расчёт
// используют окно (обёртка корня в MainWindow) и безоконный тест раскладки
// (LayoutFitsTests). Вынесена из PreGameChrome.cs, задача T111f8a, правило
// о размерах файлов (specs/player/trial-architecture.md, «Размеры и размещение»).

namespace PlayerTrial
{
    /// <summary>
    /// Игровая площадь по «Считалке» (specs/player/trial-layout-gesture.md, T109lf):
    /// отношение сторон не уже 1,65 к 1. Окно не уже 1,65 к 1: площадь равна окну.
    /// Окно уже: высота площади равна ширине окна, делённой на 1,65, площадь стоит
    /// по центру окна по вертикали, сверху и снизу пустые полосы цвета фона окна.
    /// Одну эту функцию используют окно (обёртка корня в MainWindow) и безоконный
    /// тест раскладки (LayoutFitsTests) — расчёт площади не расходится.
    /// </summary>
    internal static class PlayArea
    {
        /// <summary>Наименьшее отношение сторон площади (ширина к высоте), «Считалка».</summary>
        public const double MinAspect = 1.65;

        /// <summary>Ширина, высота и сдвиг сверху игровой площади для окна width на height.
        /// Сдвиг сверху равен снизу: площадь стоит по центру по вертикали.</summary>
        public static (double Width, double Height, double Top) Layout(double width, double height)
        {
            if (width <= 0 || height <= 0 || width / MinAspect >= height)
            {
                return (width, height, 0.0); // окно не уже 1,65 к 1: площадь равна окну
            }

            var areaHeight = width / MinAspect; // окно уже: высота по ширине
            return (width, areaHeight, (height - areaHeight) / 2.0);
        }
    }
}
