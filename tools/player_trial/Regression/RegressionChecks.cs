// Regression/RegressionChecks.cs — единственные на прогон Say и Assert и список отказов
// (К16-a, нарезка водителей регрессий, specs/player/trial-architecture.md): тела из локальных
// функций RunPreGameRegression перенесены слово в слово (К16, строка T111f8y–T111f8af).
// Один экземпляр на прогон: счётчики проверок и итог RESULT не разъезжаются по водителям
// (arch-facts-regression-drivers-split.md, риск 2). Станет общим для остальных водителей
// в их задачах; других членов не добавлять.

using System.Collections.Generic;

namespace PlayerTrial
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
}
