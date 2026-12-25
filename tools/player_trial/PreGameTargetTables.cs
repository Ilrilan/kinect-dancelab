// PreGameTargetTables.cs — статические таблицы целей экранов до трека: ступени диагонали и
// готовности сцены, ступени скорости карточки записи, палитра профилей, промежуток колонки
// обучения. Вынесено из PreGameChrome.cs (T111f8pg5a, правило размеров файлов): значения
// перенесены слово в слово, читатели в частях класса PreGameChrome и в ProfileScreens
// обращаются PreGameTargetTables.X.

namespace PlayerTrial
{
    /// <summary>
    /// Статические таблицы целей экранов до трека (T111f8pg5a): данные без логики.
    /// </summary>
    internal static class PreGameTargetTables
    {
        /// <summary>Ступени диагонали ряда 2 (S117, T109t1). Бриф ведущего проекта называет пять
        /// ступеней 43/50/55/65/75 в четырёх колонках и «Сохранить» в пятой: шесть целей ряда не
        /// помещаются (зоны 0,25 H с зазором 0,10 H — Fits ложь), поэтому ступеней четыре, «75»
        /// отложено до решения ведущего проекта (расхождение — в отчёте T109t1).</summary>
        internal static readonly double[] DiagonalSteps = { 43, 50, 55, 65 };

        /// <summary>Точки калибровки в долях игровой площади в порядке показа (S112, T110s2):
        /// центр, левая верхняя, правая верхняя, правая нижняя, левая нижняя — те же числа, что
        /// у окна (MainWindow.SceneSetupTargets).</summary>
        internal static readonly (double U, double V)[] SceneSetupTargetFractions =
        {
            (0.5, 0.5), (0.15, 0.85), (0.85, 0.85), (0.85, 0.15), (0.15, 0.15)
        };

        /// <summary>Ступени скорости карточки записи (S145, T109lc): ряд 1, подписи с запятой
        /// по словарю меток (trial-labels.md раздел 1; тексты те же, что у GameChrome.SpeedSteps
        /// игрового экрана, T109le). Значения те же, что у ступеней игрового экрана.</summary>
        internal static readonly (string Text, double Speed)[] RecordSpeedSteps =
        {
            ("0,5×", 0.5),
            ("1×", 1.0),
            ("1,5×", 1.5),
            ("2×", 2.0),
        };

        /// <summary>Палитра цветов профиля (S67, T71).</summary>
        internal static readonly string[] ProfilePalette = { "#7FD3FF", "#FFC24A", "#9BDA8A", "#F28BB4", "#C6A9F5", "#F2F3F5" }; // internal: ProfileScreens (T111f8pr5)

        /// <summary>Промежуток панель наставника → колонка текста шага, доля H (T110y3e):
        /// числа шага кивка из снимка tutorial-nod не меняются (586 − 478 ≈ 108 px при 713).</summary>
        internal const double TutorialColumnGapFrac = 0.15;
    }
}
