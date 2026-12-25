using System;
using System.Collections.Generic;

namespace DanceLab.Player
{
    /// <summary>
    /// Наблюдатели значений (контракт «Журнал», T111f8sk2, вынесено из SessionJournal слово в
    /// слово): значения вычисляются при Observe по порядку регистрации; изменение — строка state
    /// с причиной ввода/пометки или reasonWithoutInput; здесь же счётчик строк с причиной «auto».
    /// Строку пишет журнал через делегат writeState(what, from, to, reason).
    /// </summary>
    internal sealed class ValueWatchers
    {
        /// <summary>Наблюдаемое значение (контракт «Журнал»): имя, источник значения и причина,
        /// которой строка_state объясняется без ввода. Last — значение с прошлой записи.</summary>
        private sealed class Watcher
        {
            public Watcher(string name, Func<string> value, string reasonWithoutInput)
            {
                Name = name;
                Value = value;
                ReasonWithoutInput = reasonWithoutInput;
            }

            public string Name { get; }
            public Func<string> Value { get; }
            public string ReasonWithoutInput { get; }
            public string Last = "";
            public bool Has;           // первое наблюдение значения запоминается без строки
        }

        private readonly List<Watcher> watchers = new List<Watcher>();
        private int unexplained;           // сколько строк state написано с причиной «auto»

        /// <summary>Сколько строк state написано с причиной «auto» (контракт «Журнал»).</summary>
        public int Unexplained => unexplained;

        public void Add(string name, Func<string> value, string reasonWithoutInput)
        {
            watchers.Add(new Watcher(name, value, reasonWithoutInput));
        }

        /// <summary>Наблюдение: значения по порядку регистрации, строка state каждому изменившемуся.
        /// pendingReason — вид ввода или явная пометка после прошлого BeginTick; без него —
        /// reasonWithoutInput наблюдателя.</summary>
        public void Observe(string? pendingReason, Action<string, string, string, string> writeState)
        {
            foreach (var watcher in watchers)
            {
                string value;
                try
                {
                    value = watcher.Value();
                }
                catch (Exception)
                {
                    value = ""; // источник наблюдателя не должен ронять игру (S8): читаем как пустое
                }

                if (!watcher.Has)
                {
                    watcher.Last = value; // первое наблюдение значения — без строки (контракт «Журнал»)
                    watcher.Has = true;
                    continue;
                }

                if (value == watcher.Last)
                {
                    continue;
                }

                var reason = pendingReason ?? watcher.ReasonWithoutInput;
                writeState(watcher.Name, watcher.Last, value, reason);
                if (reason == "auto")
                {
                    unexplained++;
                }

                watcher.Last = value;
            }
        }
    }
}
