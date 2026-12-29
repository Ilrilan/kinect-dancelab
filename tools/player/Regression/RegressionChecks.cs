// Regression/RegressionChecks.cs — единственные на прогон Say и Assert и список отказов
// (К16-a, нарезка водителей регрессий, specs/player/architecture.md): тела из локальных
// функций RunPreGameRegression перенесены слово в слово (К16, строка T111f8y–T111f8af).
// Один экземпляр на прогон: счётчики проверок и итог RESULT не разъезжаются по водителям
// (arch-facts-regression-drivers-split.md, риск 2). Станет общим для остальных водителей
// в их задачах; других членов не добавлять.

using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DanceLab.Player
{
    /// <summary>Журнальный стержень прогона: Say пишет строку в RegressionLog, Assert пишет
    /// «ASSERT имя: PASS/FAIL» и собирает отказы; в журнале сеанса проставляется причина
    /// «регрессия» — состояния в проверках меняет программа (T110ad2, контракт «Регрессии»).</summary>
    internal sealed class RegressionChecks
    {
        private readonly RegressionLog log;
        private readonly SessionJournal? journal;

        /// <summary>Список отказов прогона (прежняя локальная переменная failures).</summary>
        public List<string> Failures { get; } = new List<string>();

        public RegressionChecks(RegressionLog log, SessionJournal? journal)
        {
            this.log = log;
            this.journal = journal;
        }

        public void Say(string line) => log.Say(line);

        public void Assert(bool ok, string name, string detail)
        {
            log.StepName = name;
            journal?.Reason("регрессия"); // состояния в проверках меняет программа (T110ad2, контракт «Регрессии»)
            Say("ASSERT " + name + ": " + (ok ? "PASS" : "FAIL") + " (" + detail + ")");
            if (!ok)
            {
                Failures.Add(name + " (" + detail + ")");
            }
        }
    }

    /// <summary>Род ожидаемого факта о позиции главного носителя (T112w-a, смена
    /// regression-waits-change): Threshold — позиция достигла заданной секунды;
    /// FirstGrowth — первый рост: позиция при очередном опросе строго больше позиции
    /// при предыдущем опросе.</summary>
    internal enum MediaPositionFactKind
    {
        Threshold,
        FirstGrowth
    }

    /// <summary>Итог ожидания факта о позиции главного носителя (T112w-a): достигнут ли
    /// факт, позиция в момент факта, для первого роста обе позиции соседних чтений
    /// (PrevPosition — первое, Position — второе), прошедшее время ожидания.</summary>
    internal sealed class MediaPositionFact
    {
        public bool Achieved { get; }
        public double PrevPosition { get; }
        public double Position { get; }
        public TimeSpan Elapsed { get; }

        public MediaPositionFact(bool achieved, double prevPosition, double position, TimeSpan elapsed)
        {
            Achieved = achieved;
            PrevPosition = prevPosition;
            Position = position;
            Elapsed = elapsed;
        }
    }

    /// <summary>Общее ожидание факта о позиции главного носителя для сегментов набора ui
    /// (T112w-a, смена regression-waits-change; в UiRegression.cs помощник не влезает —
    /// предел 200 строк кода). Опрос построен на существующем WaitFor (шаг 100 мс, предел
    /// таймаута), своего цикла ожидания нет; позиция читается как window.media.Position,
    /// время меряется от входа в ожидание.</summary>
    internal static class MediaPositionWait
    {
        /// <summary>Ждёт факт о позиции главного носителя не дольше timeout. Для Threshold
        /// факт — позиция доросла до thresholdSec; для FirstGrowth thresholdSec не
        /// используется, факт — позиция при очередном опросе строго больше позиции при
        /// предыдущем опросе.</summary>
        internal static async Task<MediaPositionFact> Until(MainWindow window, MediaPositionFactKind kind, double thresholdSec, TimeSpan timeout)
        {
            var started = DateTime.UtcNow;
            var prev = double.NaN; // предыдущее чтение для первого роста
            var factPrev = double.NaN;
            var factPos = double.NaN;
            var achieved = await MainWindow.WaitFor(() =>
            {
                var now = window.media.Position.TotalSeconds;
                if (kind == MediaPositionFactKind.Threshold)
                {
                    if (now < thresholdSec)
                    {
                        return false;
                    }

                    factPos = now;
                    return true;
                }

                if (!double.IsNaN(prev) && now > prev)
                {
                    factPrev = prev;
                    factPos = now;
                    return true;
                }

                prev = now;
                return false;
            }, timeout);
            return new MediaPositionFact(achieved, factPrev, factPos, DateTime.UtcNow - started);
        }
    }
}
