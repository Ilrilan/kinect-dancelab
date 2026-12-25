using System;
using System.Collections.Generic;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Наблюдатели значений (T111f8sk2): поверхность ValueWatchers. Без окна: источники —
    /// лямбды теста, строки пишет список теста вместо файла.
    /// </summary>
    public class ValueWatchersTests
    {
        private string value = "лево";   // меняется тестом, наблюдатель читает лямбдой
        private int calls;
        private int n;

        private static List<string> Observe(ValueWatchers watchers, string? pendingReason)
        {
            var written = new List<string>();
            watchers.Observe(pendingReason, (what, from, to, reason) =>
                written.Add(what + "|" + from + "->" + to + "|" + reason));
            return written;
        }

        [Fact]
        public void FirstObservationIsMemorizedWithoutLine()
        {
            var watchers = new ValueWatchers();
            watchers.Add("вес", () => value, "auto");
            Assert.Empty(Observe(watchers, null));
        }

        [Fact]
        public void ChangeWithoutInputUsesReasonWithoutInput()
        {
            var watchers = new ValueWatchers();
            watchers.Add("вес", () => value, "планировщик");
            Observe(watchers, null);
            value = "право";
            var written = Observe(watchers, null);
            Assert.Equal("вес|лево->право|планировщик", Assert.Single(written));
            Assert.Equal(0, watchers.Unexplained); // причина не «auto»
        }

        [Fact]
        public void PendingReasonWinsOverReasonWithoutInput()
        {
            var watchers = new ValueWatchers();
            watchers.Add("вес", () => value, "auto");
            Observe(watchers, null);
            value = "право";
            var written = Observe(watchers, "клик");
            Assert.Equal("вес|лево->право|клик", Assert.Single(written));
            Assert.Equal(0, watchers.Unexplained); // причина «клик», не «auto»
        }

        [Fact]
        public void AutoReasonCountsUnexplained()
        {
            var watchers = new ValueWatchers();
            watchers.Add("вес", () => value, "auto");
            Observe(watchers, null);
            value = "право";
            Observe(watchers, null);
            Assert.Equal(1, watchers.Unexplained);
            value = "центр";
            Observe(watchers, "клик");
            Assert.Equal(1, watchers.Unexplained); // вторая смена объяснена вводом
        }

        [Fact]
        public void ThrowingSourceIsReadAsEmpty()
        {
            var watchers = new ValueWatchers();
            watchers.Add("счёт", () =>
            {
                calls++;
                if (calls == 2)
                {
                    throw new InvalidOperationException();
                }

                return calls.ToString();
            }, "auto");
            Assert.Empty(Observe(watchers, null));                 // первое значение "1" запомнено без строки
            Assert.Equal("счёт|1->|auto", Assert.Single(Observe(watchers, null))); // исключение читается как пустое
            Assert.Equal(1, watchers.Unexplained);
        }

        [Fact]
        public void ObserversRunInRegistrationOrder()
        {
            var watchers = new ValueWatchers();
            watchers.Add("первый", () => n == 0 ? "a" : "b", "auto");
            watchers.Add("второй", () => n == 0 ? "c" : "d", "auto");
            Observe(watchers, null);
            n = 1;
            Assert.Equal(new[] { "первый|a->b|auto", "второй|c->d|auto" }, Observe(watchers, null));
        }
    }
}
