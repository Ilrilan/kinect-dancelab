// Regression/RegressionChecks.cs — единственные на прогон Say и Assert и список отказов
// (К16-a, нарезка водителей регрессий, specs/player/architecture.md): тела из локальных
// функций RunPreGameRegression перенесены слово в слово (К16, строка T111f8y–T111f8af).
// Один экземпляр на прогон: счётчики проверок и итог RESULT не разъезжаются по водителям
// (arch-facts-regression-drivers-split.md, риск 2). Станет общим для остальных водителей
// в их задачах; других членов не добавлять.
// T112w-a: в этом же файле живёт помощник ожидания факта о позиции носителя
// MediaPositionWait (в UiRegression.cs не влезает по пределу 200 строк кода) с родом
// факта MediaPositionFactKind и итогом MediaPositionFact. Запрет «других членов не
// добавлять» касается членов класса RegressionChecks, а не файла.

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
    /// regression-waits-change): Threshold — позиция не меньше порога;
    /// FirstGrowth — первый рост: позиция при очередном опросе строго больше позиции
    /// при предыдущем опросе.</summary>
    internal enum MediaPositionFactKind
    {
        Threshold,
        FirstGrowth
    }

    /// <summary>Итог ожидания факта о позиции главного носителя (T112w-a): достигнут ли
    /// факт, позиция в момент факта, для первого роста обе позиции соседних чтений
    /// (PrevPosition — первое, Position — второе), прошедшее время ожидания. Отказ
    /// порога (T112w-a2, T112w-p): RolledBack — откат во время ожидания, тогда PrevPosition —
    /// максимум позиции, Position — позиция в момент отката; PausedAgain — носитель
    /// снова встал на паузу, PrevPosition — максимум позиции, Position — чтение при
    /// паузе; порог не достигнут за таймаут — PrevPosition — максимум позиции за
    /// ожидание, Position — последнее чтение, то есть позиция на момент отказа.</summary>
    internal sealed class MediaPositionFact
    {
        public bool Achieved { get; }
        public bool RolledBack { get; }
        public bool PausedAgain { get; }
        public double PrevPosition { get; }
        public double Position { get; }
        public TimeSpan Elapsed { get; }

        public MediaPositionFact(bool achieved, bool rolledBack, bool pausedAgain,
            double prevPosition, double position, TimeSpan elapsed)
        {
            Achieved = achieved;
            RolledBack = rolledBack;
            PausedAgain = pausedAgain;
            PrevPosition = prevPosition;
            Position = position;
            Elapsed = elapsed;
        }
    }

    /// <summary>Общее ожидание факта о позиции главного носителя для сегментов набора ui
    /// (T112w-a, смена regression-waits-change; в UiRegression.cs помощник не влезает —
    /// предел 200 строк кода). Опрос построен на существующем WaitFor (шаг 100 мс, предел
    /// таймаута), своего цикла ожидания нет; позиция читается как window.media.Position,
    /// время меряется от входа в ожидание. В Threshold помощник, пока порог не достигнут,
    /// следит за максимумом позиции: падение больше чем на 0,2 с от максимума — откат
    /// (RolledBack), пауза носителя во время ожидания — PausedAgain (T112w-a2).</summary>
    internal static class MediaPositionWait
    {
        /// <summary>Ждёт факт о позиции главного носителя не дольше timeout. Для Threshold
        /// факт — позиция не меньше thresholdSec (NaN порог не достигает); для FirstGrowth
        /// thresholdSec не используется, факт — позиция при очередном опросе строго больше
        /// позиции при предыдущем опросе. playing — носитель не на паузе, то же выражение,
        /// что в WaitFor «не на паузе»; ложь во время ожидания порога даёт PausedAgain.</summary>
        internal static async Task<MediaPositionFact> Until(MainWindow window, MediaPositionFactKind kind,
            double thresholdSec, TimeSpan timeout, Func<bool> playing)
        {
            var started = DateTime.UtcNow;
            var prev = double.NaN; // предыдущее чтение для первого роста
            var max = double.NaN; // максимум позиции за ожидание (Threshold: откат, пауза, таймаут)
            var last = double.NaN; // последнее чтение позиции (Threshold: таймаут)
            var factPrev = double.NaN;
            var factPos = double.NaN;
            var rolledBack = false;
            var pausedAgain = false;
            var stopped = await MainWindow.WaitFor(() =>
            {
                var now = window.media.Position.TotalSeconds;
                last = now; // последнее чтение на каждом опросе
                if (kind == MediaPositionFactKind.Threshold)
                {
                    if (double.IsNaN(max) || now > max)
                    {
                        max = now;
                    }

                    if (now >= thresholdSec) // «не меньше порога»: NaN не достигает
                    {
                        factPos = now;
                        return true;
                    }

                    if (!playing())
                    {
                        factPrev = max;
                        factPos = now;
                        pausedAgain = true;
                        return true;
                    }

                    if (!double.IsNaN(max) && max - now > 0.2)
                    {
                        factPrev = max;
                        factPos = now;
                        rolledBack = true;
                        return true;
                    }

                    return false;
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
            if (!stopped && kind == MediaPositionFactKind.Threshold)
            {
                factPrev = max; // порог не достигнут: в строке отказа максимум за ожидание
                factPos = last; // и последнее чтение — позиция на момент отказа (T112w-p)
            }

            var achieved = stopped && !rolledBack && !pausedAgain;
            return new MediaPositionFact(achieved, rolledBack, pausedAgain, factPrev, factPos,
                DateTime.UtcNow - started);
        }

        /// <summary>То же ожидание без playing (T112w-p): FirstGrowth признак паузы не
        /// читает, поэтому вызывающий его не передаёт; для Threshold бери перегрузку
        /// с playing — без него PausedAgain не возникает.</summary>
        internal static Task<MediaPositionFact> Until(MainWindow window, MediaPositionFactKind kind,
            double thresholdSec, TimeSpan timeout)
        {
            return Until(window, kind, thresholdSec, timeout, () => true);
        }
    }
}
