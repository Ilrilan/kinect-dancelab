using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using IoPath = System.IO.Path;

namespace DanceLab.Player
{
    /// <summary>
    /// Отладочная запись сеанса (specs/player/debug-journal.md, контракт «Журнал», T110ad1):
    /// одна строка JSON на событие, каждая строка сразу на диск (S6), ошибка диска выключает
    /// журнал и не трогает игру (S8). Без WPF и без сенсора: окно зовёт методы, класс пишет строки.
    /// Время вводится в класс (контракт): в тестах свои часы, по умолчанию Stopwatch.
    /// Дробление длинного файла (T111f8sk2): файл и строка JSONL — JournalFile, экранирование —
    /// JournalJson, разбор строки — JournalLine, печать — JournalPrinter, чистка — SessionCleanup,
    /// наблюдатели значений — ValueWatchers.
    /// </summary>
    public sealed class SessionJournal : IDisposable
    {
        /// <summary>Сколько папок сеансов хранится (S7); остальные удаляются при старте.</summary>
        public const int KeepSessions = 30;

        // инвариантная культура для чисел строки журнала (контракт «Журнал»)
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        private readonly ValueWatchers watchers = new ValueWatchers();
        private JournalFile? lines;        // файл журнала; null после Dispose или ошибки диска

        private string? pendingReason;     // ввод или явная пометка после прошлого BeginTick
        private double? tickStart;         // часы тика: BeginTick..EndTick
        private double? lastEndTick;       // прошлый EndTick — для промежутка между тиками
        private double? lastSensor;        // прошлый Heartbeat — пауза «не чаще раза в секунду»
        private string? lastDebug;         // подробности прошлой строки debug: подряд одинаковые не пишутся

        private SessionJournal(string sessionDir, Func<double>? clockSeconds)
        {
            SessionDir = sessionDir;
            Path = IoPath.Combine(sessionDir, "journal.jsonl");
            lines = new JournalFile(Path, clockSeconds ?? JournalFile.DefaultClock());
        }

        /// <summary>Папка сеанса.</summary>
        public string SessionDir { get; }

        /// <summary>SessionDir/journal.jsonl.</summary>
        public string Path { get; }

        /// <summary>Сколько строк state написано с причиной «auto» (контракт «Журнал»).</summary>
        public int Unexplained => watchers.Unexplained;

        /// <summary>Журнал закончил писать: Dispose или ошибка диска; дальше все методы ничего не делают.</summary>
        private bool Disabled => lines == null || !lines.Active;

        /// <summary>
        /// Старт записи (S1, S9): папка &lt;sessionsRoot&gt;/&lt;yyyyMMdd-HHmmss&gt; по местным часам,
        /// первая строка start, чистка лишних папок сеансов (остаются последние KeepSessions).
        /// Ошибка диска — null: окно живёт без записи (S8).
        /// </summary>
        public static SessionJournal? Start(string sessionsRoot, string startDetails)
        {
            return Start(sessionsRoot, startDetails, null);
        }

        /// <summary>Старт с часами теста (контракт «Журнал»: время вводится в класс).</summary>
        internal static SessionJournal? Start(string sessionsRoot, string startDetails, Func<double>? clockSeconds, IClock? clock = null)
        {
            try
            {
                var name = LocalStamp.Text((clock ?? SystemClock.Instance).UtcNow, "yyyyMMdd-HHmmss");
                var dir = IoPath.Combine(sessionsRoot, name);
                Directory.CreateDirectory(dir);
                var journal = new SessionJournal(dir, clockSeconds);
                journal.WriteLine("start", name, details: startDetails);
                SessionCleanup.Run(sessionsRoot);
                return journal;
            }
            catch (Exception)
            {
                return null; // журнал не стартовал: окно получает null и живёт без записи (S8)
            }
        }

        /// <summary>
        /// Наблюдаемое состояние (контракт «Журнал»): значения вычисляются при Observe по порядку
        /// регистрации; изменение — строка state с причиной ввода/пометки или reasonWithoutInput.
        /// </summary>
        public void Watch(string name, Func<string> value, string reasonWithoutInput = "auto")
        {
            if (Disabled)
            {
                return;
            }

            watchers.Add(name, value, reasonWithoutInput);
        }

        /// <summary>Начало тика окна: наблюдает, сбрасывает причину, запускает часы тика.</summary>
        public void BeginTick()
        {
            if (Disabled)
            {
                return;
            }

            Observe();
            pendingReason = null;
            tickStart = Now();
        }

        /// <summary>
        /// Конец тика окна: наблюдает; slow при тике дольше 1,0 с или промежутке от прошлого
        /// EndTick дольше 1,0 с (S6); у первого тика промежуток не проверяется.
        /// </summary>
        public void EndTick()
        {
            if (Disabled)
            {
                return;
            }

            Observe();
            var now = Now();
            if (tickStart.HasValue && now - tickStart.Value > 1.0)
            {
                WriteLine("slow", "tick", details: "длительность " + (now - tickStart.Value).ToString("0.000", Inv) + " с");
            }

            if (lastEndTick.HasValue && now - lastEndTick.Value > 1.0)
            {
                WriteLine("slow", "interval", details: "промежуток " + (now - lastEndTick.Value).ToString("0.000", Inv) + " с");
            }

            lastEndTick = now;
            tickStart = null;
        }

        /// <summary>
        /// Ввод (контракт «Журнал»): сначала наблюдает (смены от прежнего ввода получают его
        /// причину), пишет строку input, ставит вид ввода причиной следующих смен.
        /// </summary>
        public void Input(string what, string details)
        {
            if (Disabled)
            {
                return;
            }

            Observe();
            WriteLine("input", what, details: details);
            pendingReason = what;
        }

        /// <summary>Явная причина смены, которую делает не ввод: сначала наблюдает, строки не пишет.</summary>
        public void Reason(string text)
        {
            if (Disabled)
            {
                return;
            }

            Observe();
            pendingReason = text;
        }

        /// <summary>Прочая строка; вид debug подряд одинаковыми не повторяется (контракт «Журнал»).</summary>
        public void Note(string kind, string details)
        {
            if (Disabled)
            {
                return;
            }

            if (kind == "debug")
            {
                if (lastDebug == details)
                {
                    return;
                }

                lastDebug = details;
            }

            WriteLine(kind, details: details);
        }

        /// <summary>
        /// Строка sensor не чаще раза в секунду (S5). true — строка написана; false — секунда
        /// с прошлой строки sensor не прошла (T110ai1, specs/player/debug-journal-change.md).
        /// </summary>
        public bool Heartbeat(string details)
        {
            if (Disabled)
            {
                return false;
            }

            var now = Now();
            if (lastSensor.HasValue && now - lastSensor.Value < 1.0)
            {
                return false;
            }

            lastSensor = now;
            WriteLine("sensor", details: details);
            return true;
        }

        /// <summary>Строка error с местом, типом, сообщением и первыми пятью строками стека; сразу на диск (S6).</summary>
        public void Error(string where, Exception error)
        {
            if (Disabled)
            {
                return;
            }

            var details = error.GetType().FullName + ": " + error.Message;
            var stack = error.StackTrace;
            if (!string.IsNullOrEmpty(stack))
            {
                var frames = stack.Split('\n');
                var take = Math.Min(5, frames.Length);
                for (var i = 0; i < take; i++)
                {
                    details += "\n" + frames[i].TrimEnd('\r');
                }
            }

            lines!.Write("error", where, details: details);
            lines.Flush(); // поверх AutoFlush: ошибка обязана дойти до диска (S6)
        }

        /// <summary>Строка exit (секунды сеанса, число строк) и закрытие файла; повторный Dispose безвреден.</summary>
        public void Dispose()
        {
            var file = lines;
            if (file == null || !file.Active)
            {
                return;
            }

            try
            {
                var seconds = file.Elapsed();
                var written = file.Seq; // число строк до exit: как прежнее чтение seq в детали
                file.Write("exit", details: seconds.ToString("0.000", Inv) + " с; строк " + written.ToString(Inv));
                file.Close();
                lines = null;
            }
            catch (Exception)
            {
                Fail();
            }
        }

        /// <summary>
        /// Читаемый текст журнала (S10): «секунды, вид строки, что, откуда → куда, [причина],
        /// подробности», пустые части опущены; непрочитанная до конца строка — как есть с пометкой
        /// «(строка оборвана)»; последняя строка — итог необъяснённых смен (правила как Unexplained).
        /// </summary>
        public static string Print(IEnumerable<string> lines)
        {
            return JournalPrinter.Render(lines);
        }

        /// <summary>Наблюдение: значения по порядку регистрации, строка state каждому изменившемуся.</summary>
        private void Observe()
        {
            watchers.Observe(pendingReason, (what, from, to, reason) => WriteLine("state", what, from, to, reason));
        }

        private double Now()
        {
            return lines!.Now();
        }

        /// <summary>
        /// Запись одной строки журнала (контракт «Журнал») в файл JournalFile; замок и счётчик
        /// строк там же.
        /// </summary>
        private void WriteLine(string kind, string what = "", string from = "", string to = "", string reason = "", string details = "")
        {
            lines?.Write(kind, what, from, to, reason, details);
        }

        /// <summary>Выключение журнала: файл закрывается, дальше все методы ничего не делают.</summary>
        private void Fail()
        {
            lines?.Fail();
            lines = null;
        }
    }
}
