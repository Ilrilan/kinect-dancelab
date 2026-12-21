// Attempt/FinalCardTexts.cs — тексты итоговой карточки (одиночная и вдвоём) как чистые функции:
// вынесены из Features/AttemptFeature.cs (T111f8r, задача T111f8 «Размеры файлов»,
// specs/player/trial-architecture.md, правило о размерах файлов). Построение текстов можно
// проверять без окна (FinalCardTextsTests); показ на экране остаётся во фиче (AttemptFeature).

using System;
using System.Collections.Generic;
using System.Globalization;
using DanceLab.Core.Canonical;

namespace PlayerTrial
{
    /// <summary>Тексты итоговой карточки (T111f8r, словарь specs/player/trial-labels.md, раздел 5):
    /// чистые функции — оценка, накопители покрытия и длительность приходят параметрами; тексты,
    /// размеры шрифтов (32, 40, 72) и форматы — прежние, слово в слово.</summary>
    internal static class FinalCardTexts
    {
        /// <summary>Карточка итога одиночной игры (T111f3c1a): без оценки — «Трек закончен»; в игре
        /// «Подключите сенсор, чтобы получить оценку» (размер 32) и пояснение про «Старт» и
        /// «К трекам», в отладке «без оценки» (размер 40) и прежние две строки. С оценкой —
        /// «Трек пройден», итог в процентах (размер 72), грубые ошибки, среднее покрытие за трек
        /// (TrialScore.Coverage — последний кадр, поэтому среднее копится по оценённым кадрам:
        /// накопителей нет — берётся Coverage) и длительность.</summary>
        internal static (string Title, string Total, string Stats, double TotalFontSize) Solo(
            bool isGame, TrialScore? score, double coverageSum, int coverageCount, double finalDurationSec)
        {
            string title, total, stats;
            double totalFontSize;
            if (score == null)
            {
                title = "Трек закончен";
                if (isGame)
                {
                    total = "Подключите сенсор, чтобы получить оценку";
                    totalFontSize = 32; // длинное пояснение: размер итога 88 не влезает в экран
                    stats = "«Старт» запускает попытку с отсчётом, «К трекам» ведёт в библиотеку.";
                }
                else
                {
                    total = "без оценки";
                    totalFontSize = 40;
                    stats = "Сенсор не видел танцора, итог не накоплен." + Environment.NewLine
                        + "«Старт» или Space: попытка заново.";
                }
            }
            else
            {
                title = "Трек пройден";
                totalFontSize = 72;
                var inv = CultureInfo.InvariantCulture;
                total = (score.Total01 * 100).ToString("0", inv) + "%";
                var coverage = coverageCount > 0 ? coverageSum / coverageCount : score.Coverage;
                stats = "Грубые ошибки: " + score.Errors.ToString(inv) + Environment.NewLine
                    + "Покрытие: " + (coverage * 100).ToString("0", inv) + "%" + Environment.NewLine
                    + "Длительность: " + TimeSpan.FromSeconds(finalDurationSec).ToString(@"mm\:ss", inv);
            }

            return (title, total, stats, totalFontSize);
        }

        /// <summary>Карточка итога игры вдвоём (trial-duel, раздел 4 «Итог», T107d): две колонки —
        /// в каждой имя игрока, «Трек пройден» (или «Трек закончен»), итог в процентах, грубые
        /// ошибки и покрытие (среднее по накопителям игрока); у игрока без оценки «Игрока
        /// не видели»; длительность общая. Отладочная карточка показывает те же две колонки.
        /// Шрифты и отступы — те же, что у карточки итога одиночной игры.</summary>
        internal static (List<GameChrome.DuoFinalColumn> Columns, string Duration) Duo(
            IReadOnlyList<IAttemptDuoRun> runs, double finalDurationSec)
        {
            var inv = CultureInfo.InvariantCulture;
            var columns = new List<GameChrome.DuoFinalColumn>(2);
            for (var i = 0; i < 2; i++)
            {
                var run = runs[i];
                var score = run.LastScore;
                var column = new GameChrome.DuoFinalColumn { Name = run.Name };
                if (score == null)
                {
                    column.Title = "Трек закончен";
                    column.Big = "Игрока не видели";
                }
                else
                {
                    column.Title = "Трек пройден";
                    column.Big = (score.Total01 * 100).ToString("0", inv) + "%";
                    var coverage = run.CoverageCount > 0 ? run.CoverageSum / run.CoverageCount : score.Coverage;
                    column.Stats = "Грубые ошибки: " + score.Errors.ToString(inv) + Environment.NewLine
                        + "Покрытие: " + (coverage * 100).ToString("0", inv) + "%";
                }

                columns.Add(column);
            }

            var duration = "Длительность: " + TimeSpan.FromSeconds(finalDurationSec).ToString(@"mm\:ss", inv);
            return (columns, duration);
        }
    }
}
