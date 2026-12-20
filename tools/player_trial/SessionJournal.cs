using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using IoPath = System.IO.Path;

namespace PlayerTrial
{
    /// <summary>
    /// Отладочная запись сеанса (specs/player/trial-debug-journal.md, контракт «Журнал», T110ad1):
    /// одна строка JSON на событие, каждая строка сразу на диск (S6), ошибка диска выключает
    /// журнал и не трогает игру (S8). Без WPF и без сенсора: окно зовёт методы, класс пишет строки.
    /// Время вводится в класс (контракт): в тестах свои часы, по умолчанию Stopwatch.
    /// </summary>
    public sealed class SessionJournal : IDisposable
    {
        /// <summary>Сколько папок сеансов хранится (S7); остальные удаляются при старте.</summary>
        public const int KeepSessions = 30;

        // имя папки сеанса: 8 цифр, дефис, 6 цифр; чужие имена и файлы при чистке не трогаются
        private static readonly Regex SessionDirName = new Regex(@"^\d{8}-\d{6}$", RegexOptions.CultureInvariant);

        // инвариантная культура для чисел строки журнала (контракт «Журнал»)
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        private readonly Func<double> nowSeconds;
        private readonly double startSeconds;
        private readonly List<Watcher> watchers = new List<Watcher>();

        // общий замок записи: Error зовётся из любого потока (обработчики DispatcherUnhandledException,
        // AppDomain.UnhandledException, TaskScheduler.UnobservedTaskException; контракт «Потоки»),
        // StreamWriter не потокобезопасен — две ошибки из разных потоков не должны смешать строки
        private readonly object writeLock = new object();

        private StreamWriter? writer;      // null после ошибки диска или Dispose: дальше ничего не пишется
        private bool disabled;
        private int seq;                   // номер последней написанной строки, с единицы
        private string? pendingReason;     // ввод или явная пометка после прошлого BeginTick
        private double? tickStart;         // часы тика: BeginTick..EndTick
        private double? lastEndTick;       // прошлый EndTick — для промежутка между тиками
        private double? lastSensor;        // прошлый Heartbeat — пауза «не чаще раза в секунду»
        private string? lastDebug;         // подробности прошлой строки debug: подряд одинаковые не пишутся
        private int unexplained;           // сколько строк state написано с причиной «auto»

        /// <summary>Наблюдаемое состояние (контракт «Журнал»): имя, источник значения и причина,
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

        private SessionJournal(string sessionDir, Func<double>? clockSeconds)
        {
            SessionDir = sessionDir;
            Path = IoPath.Combine(sessionDir, "journal.jsonl");
            nowSeconds = clockSeconds ?? DefaultClock();
            startSeconds = nowSeconds();
            // UTF-8 без BOM, \n, AutoFlush: строка переживает падение процесса (S6)
            writer = new StreamWriter(Path, append: false, new UTF8Encoding(false))
            {
                AutoFlush = true,
                NewLine = "\n",
            };
        }

        /// <summary>Папка сеанса.</summary>
        public string SessionDir { get; }

        /// <summary>SessionDir/journal.jsonl.</summary>
        public string Path { get; }

        /// <summary>Сколько строк state написано с причиной «auto» (контракт «Журнал»).</summary>
        public int Unexplained => unexplained;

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
        internal static SessionJournal? Start(string sessionsRoot, string startDetails, Func<double>? clockSeconds)
        {
            try
            {
                var name = DateTime.Now.ToString("yyyyMMdd-HHmmss", Inv);
                var dir = IoPath.Combine(sessionsRoot, name);
                Directory.CreateDirectory(dir);
                var journal = new SessionJournal(dir, clockSeconds);
                journal.WriteLine("start", name, details: startDetails);
                CleanupOld(sessionsRoot);
                return journal;
            }
            catch (Exception)
            {
                return null; // журнал не стартовал: окно получает null и живёт без записи (S8)
            }
        }

        /// <summary>
        /// Чистка хранения сеансов (S7): в корне остаются последние KeepSessions папки с именем
        /// «8 цифр, дефис, 6 цифр»; папки с другими именами и файлы не трогаются; ошибка удаления
        /// не мешает старту. Имена — метки времени, порядок по имени = порядок по возрасту.
        /// </summary>
        private static void CleanupOld(string sessionsRoot)
        {
            try
            {
                var dirs = new List<string>();
                foreach (var entry in Directory.EnumerateDirectories(sessionsRoot))
                {
                    var name = new DirectoryInfo(entry).Name;
                    if (SessionDirName.IsMatch(name))
                    {
                        dirs.Add(name);
                    }
                }

                dirs.Sort(StringComparer.Ordinal);
                var extra = dirs.Count - KeepSessions;
                for (var i = 0; i < extra; i++)
                {
                    try
                    {
                        Directory.Delete(IoPath.Combine(sessionsRoot, dirs[i]), recursive: true);
                    }
                    catch (Exception)
                    {
                        // ошибка удаления не мешает старту (контракт «Журнал»)
                    }
                }
            }
            catch (Exception)
            {
                // корень не читается — чистка пропускается, запись продолжается
            }
        }

        /// <summary>
        /// Наблюдаемое состояние (контракт «Журнал»): значения вычисляются при Observe по порядку
        /// регистрации; изменение — строка state с причиной ввода/пометки или reasonWithoutInput.
        /// </summary>
        public void Watch(string name, Func<string> value, string reasonWithoutInput = "auto")
        {
            if (disabled)
            {
                return;
            }

            watchers.Add(new Watcher(name, value, reasonWithoutInput));
        }

        /// <summary>Начало тика окна: наблюдает, сбрасывает причину, запускает часы тика.</summary>
        public void BeginTick()
        {
            if (disabled)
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
            if (disabled)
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
            if (disabled)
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
            if (disabled)
            {
                return;
            }

            Observe();
            pendingReason = text;
        }

        /// <summary>Прочая строка; вид debug подряд одинаковыми не повторяется (контракт «Журнал»).</summary>
        public void Note(string kind, string details)
        {
            if (disabled)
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
        /// с прошлой строки sensor не прошла (T110ai1, specs/player/trial-debug-journal-change.md).
        /// </summary>
        public bool Heartbeat(string details)
        {
            if (disabled)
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
            if (disabled)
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

            WriteLine("error", where, details: details);
            try
            {
                writer?.Flush(); // поверх AutoFlush: ошибка обязана дойти до диска (S6)
            }
            catch (Exception)
            {
                Fail();
            }
        }

        /// <summary>Строка exit (секунды сеанса, число строк) и закрытие файла; повторный Dispose безвреден.</summary>
        public void Dispose()
        {
            var w = writer;
            if (disabled || w == null)
            {
                return;
            }

            try
            {
                var seconds = Now() - startSeconds;
                WriteLine("exit", details: seconds.ToString("0.000", Inv) + " с; строк " + (seq).ToString(Inv));
                w.Dispose();
                writer = null;
                disabled = true;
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
            var text = new StringBuilder();
            var unexplainedCount = 0;
            foreach (var raw in lines)
            {
                if (string.IsNullOrEmpty(raw))
                {
                    continue;
                }

                var line = JournalLine.Parse(raw);
                if (line.Truncated)
                {
                    text.Append(raw).Append(" (строка оборвана)\n");
                    continue;
                }

                text.Append(line.T.ToString("0.000", Inv)).Append("  ").Append(line.Kind);
                if (line.What.Length > 0)
                {
                    text.Append("  ").Append(line.What);
                }

                if (line.From.Length > 0 || line.To.Length > 0)
                {
                    text.Append("  ").Append(line.From).Append(" → ").Append(line.To);
                }

                if (line.Reason.Length > 0)
                {
                    text.Append("  [").Append(line.Reason).Append(']');
                }

                if (line.Details.Length > 0)
                {
                    text.Append("  ").Append(line.Details);
                }

                text.Append('\n');
                if (line.Kind == "state" && line.Reason == "auto")
                {
                    unexplainedCount++;
                }
            }

            text.Append("необъяснённых смен: ").Append(unexplainedCount.ToString(Inv)).Append('\n');
            return text.ToString();
        }

        /// <summary>Наблюдение: значения по порядку регистрации, строка state каждому изменившемуся.</summary>
        private void Observe()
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
                WriteLine("state", watcher.Name, watcher.Last, value, reason);
                if (reason == "auto")
                {
                    unexplained++;
                }

                watcher.Last = value;
            }
        }

        private double Now()
        {
            return nowSeconds();
        }

        /// <summary>Часы по умолчанию: монотонные секунды Stopwatch (контракт «Журнал»).</summary>
        private static Func<double> DefaultClock()
        {
            var clock = Stopwatch.StartNew();
            return () => clock.Elapsed.TotalSeconds;
        }

        /// <summary>
        /// Одна строка журнала (контракт «Журнал»): JSON-объект с ключами всегда в порядке
        /// seq, t, kind, what, from, to, reason, details; пустая строка там, где значения нет.
        /// </summary>
        private void WriteLine(string kind, string what = "", string from = "", string to = "", string reason = "", string details = "")
        {
            lock (writeLock) // строка целиком под общим замком: seq++ и запись не перемешаются
            {
                var w = writer;
                if (disabled || w == null)
                {
                    return;
                }

                try
                {
                    seq++;
                    var t = Now() - startSeconds;
                    var line = new StringBuilder(160);
                    line.Append("{\"seq\":").Append(seq.ToString(Inv));
                    line.Append(",\"t\":").Append(t.ToString("0.000", Inv));
                    line.Append(",\"kind\":").Append(Json(kind));
                    line.Append(",\"what\":").Append(Json(what));
                    line.Append(",\"from\":").Append(Json(from));
                    line.Append(",\"to\":").Append(Json(to));
                    line.Append(",\"reason\":").Append(Json(reason));
                    line.Append(",\"details\":").Append(Json(details));
                    line.Append("}\n");
                    w.Write(line.ToString()); // AutoFlush отдаёт строку системе сразу (S6)
                }
                catch (Exception)
                {
                    Fail(); // ошибка диска выключает журнал, исключение наружу не выходит (S8)
                }
            }
        }

        /// <summary>Выключение журнала: поля в безопасное состояние, дальше все методы ничего не делают.</summary>
        private void Fail()
        {
            disabled = true;
            try
            {
                writer?.Dispose();
            }
            catch (Exception)
            {
                // повторная ошибка диска при закрытии — уже ничего не изменить
            }

            writer = null;
        }

        /// <summary>Строка JSON: кавычки, слэш и управляющие символы; кириллица остаётся как есть.</summary>
        private static string Json(string text)
        {
            var sb = new StringBuilder(text.Length + 2);
            sb.Append('"');
            foreach (var c in text)
            {
                switch (c)
                {
                    case '"':
                        sb.Append("\\\"");
                        break;
                    case '\\':
                        sb.Append("\\\\");
                        break;
                    case '\b':
                        sb.Append("\\b");
                        break;
                    case '\f':
                        sb.Append("\\f");
                        break;
                    case '\n':
                        sb.Append("\\n");
                        break;
                    case '\r':
                        sb.Append("\\r");
                        break;
                    case '\t':
                        sb.Append("\\t");
                        break;
                    default:
                        if (c < ' ')
                        {
                            sb.Append("\\u").Append(((int)c).ToString("x4", Inv));
                        }
                        else
                        {
                            sb.Append(c);
                        }

                        break;
                }
            }

            sb.Append('"');
            return sb.ToString();
        }
    }

    /// <summary>
    /// Одна строка журнала, прочитанная назад (контракт «Журнал»): неполная строка после падения
    /// читается до оборванного поля, дальше — Truncated (пометка «(строка оборвана)» в Print, S10).
    /// </summary>
    public sealed class JournalLine
    {
        public int Seq;
        public double T;
        public string Kind = "";
        public string What = "";
        public string From = "";
        public string To = "";
        public string Reason = "";
        public string Details = "";

        /// <summary>Строка не дочитана до конца (нет очередного ключа или значения).</summary>
        public bool Truncated;

        /// <summary>Разбор строки журнала: ключи ищутся по порядку контракта, значения терпимо к обрыву.</summary>
        public static JournalLine Parse(string json)
        {
            var line = new JournalLine();
            if (json == null)
            {
                line.Truncated = true;
                return line;
            }

            var pos = 0;
            var seq = 0.0;
            var t = 0.0;
            string kind = "", what = "", from = "", to = "", reason = "", details = "";
            var ok =
                ReadKey(json, ref pos, "seq") && ReadNumber(json, ref pos, out seq)
                && ReadKey(json, ref pos, "t") && ReadNumber(json, ref pos, out t)
                && ReadKey(json, ref pos, "kind") && ReadString(json, ref pos, out kind)
                && ReadKey(json, ref pos, "what") && ReadString(json, ref pos, out what)
                && ReadKey(json, ref pos, "from") && ReadString(json, ref pos, out from)
                && ReadKey(json, ref pos, "to") && ReadString(json, ref pos, out to)
                && ReadKey(json, ref pos, "reason") && ReadString(json, ref pos, out reason)
                && ReadKey(json, ref pos, "details") && ReadString(json, ref pos, out details);
            line.Seq = (int)seq;
            line.T = t;
            line.Kind = kind;
            line.What = what;
            line.From = from;
            line.To = to;
            line.Reason = reason;
            line.Details = details;
            line.Truncated = !ok;
            return line;
        }

        /// <summary>Поиск «"ключ"» от позиции, дальше двоеточие; ключа нет — строка оборвана.</summary>
        private static bool ReadKey(string json, ref int pos, string key)
        {
            var at = json.IndexOf("\"" + key + "\"", pos, StringComparison.Ordinal);
            if (at < 0)
            {
                return false;
            }

            pos = at + key.Length + 2;
            return SkipTo(json, ref pos, ':');
        }

        /// <summary>Пропуск пробелов до символа; символ сдвигает позицию дальше.</summary>
        private static bool SkipTo(string json, ref int pos, char expected)
        {
            while (pos < json.Length && (json[pos] == ' ' || json[pos] == '\t'))
            {
                pos++;
            }

            if (pos >= json.Length || json[pos] != expected)
            {
                return false;
            }

            pos++;
            while (pos < json.Length && (json[pos] == ' ' || json[pos] == '\t'))
            {
                pos++;
            }

            return true;
        }

        /// <summary>Число до запятой или конца объекта, инвариантная культура.</summary>
        private static bool ReadNumber(string json, ref int pos, out double value)
        {
            value = 0;
            var end = pos;
            while (end < json.Length && json[end] != ',' && json[end] != '}')
            {
                end++;
            }

            var text = json.Substring(pos, end - pos).Trim();
            pos = end;
            if (text.Length == 0)
            {
                return false;
            }

            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        /// <summary>Строка JSON в кавычках с расшифровкой \\- escapes; обрыв до кавычки — не читается.</summary>
        private static bool ReadString(string json, ref int pos, out string value)
        {
            value = "";
            if (pos >= json.Length || json[pos] != '"')
            {
                return false;
            }

            pos++;
            var sb = new StringBuilder();
            while (pos < json.Length)
            {
                var c = json[pos++];
                if (c == '"')
                {
                    value = sb.ToString();
                    return true;
                }

                if (c != '\\')
                {
                    sb.Append(c);
                    continue;
                }

                if (pos >= json.Length)
                {
                    return false;
                }

                var e = json[pos++];
                switch (e)
                {
                    case '"':
                        sb.Append('"');
                        break;
                    case '\\':
                        sb.Append('\\');
                        break;
                    case '/':
                        sb.Append('/');
                        break;
                    case 'b':
                        sb.Append('\b');
                        break;
                    case 'f':
                        sb.Append('\f');
                        break;
                    case 'n':
                        sb.Append('\n');
                        break;
                    case 'r':
                        sb.Append('\r');
                        break;
                    case 't':
                        sb.Append('\t');
                        break;
                    case 'u':
                        if (pos + 4 > json.Length
                            || !int.TryParse(json.Substring(pos, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var code))
                        {
                            return false;
                        }

                        sb.Append((char)code);
                        pos += 4;
                        break;
                    default:
                        return false;
                }
            }

            return false; // конец строки до закрывающей кавычки — оборвана
        }
    }
}
