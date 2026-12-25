using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;

namespace DanceLab.Player
{
    /// <summary>
    /// Файловая часть журнала (T111f8sk2, вынесено из SessionJournal слово в слово): StreamWriter
    /// со строками JSONL, общий замок записи, счётчик строк с единицы, выключение при ошибке
    /// диска (S8). Строку JSON строит JournalJson. Время вводится в класс (контракт): в тестах
    /// свои часы, по умолчанию Stopwatch.
    /// </summary>
    internal sealed class JournalFile
    {
        // инвариантная культура для чисел строки журнала (контракт «Журнал»)
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        private readonly Func<double> nowSeconds;
        private readonly double startSeconds;

        // общий замок записи: Write зовётся из любого потока (обработчики DispatcherUnhandledException,
        // AppDomain.UnhandledException, TaskScheduler.UnobservedTaskException; контракт «Потоки»),
        // StreamWriter не потокобезопасен — две ошибки из разных потоков не должны смешать строки
        private readonly object writeLock = new object();

        private StreamWriter? writer;      // null после ошибки диска или Close: дальше ничего не пишется
        private bool disabled;
        private int seq;                   // номер последней написанной строки, с единицы

        public JournalFile(string path, Func<double> clockSeconds)
        {
            nowSeconds = clockSeconds;
            startSeconds = nowSeconds();
            // UTF-8 без BOM, \n, AutoFlush: строка переживает падение процесса (S6)
            writer = new StreamWriter(path, append: false, new UTF8Encoding(false))
            {
                AutoFlush = true,
                NewLine = "\n",
            };
        }

        /// <summary>Журнал пишет: ошибки диска не было и Close не звался.</summary>
        public bool Active => !disabled && writer != null;

        /// <summary>Номер последней написанной строки, с единицы.</summary>
        public int Seq => seq;

        /// <summary>Секунды часов журнала.</summary>
        public double Now()
        {
            return nowSeconds();
        }

        /// <summary>Секунды сеанса: от создания файла до текущих часов.</summary>
        public double Elapsed()
        {
            return Now() - startSeconds;
        }

        /// <summary>
        /// Одна строка журнала (контракт «Журнал»): JSON-объект с ключами всегда в порядке
        /// seq, t, kind, what, from, to, reason, details; пустая строка там, где значения нет.
        /// </summary>
        public void Write(string kind, string what = "", string from = "", string to = "", string reason = "", string details = "")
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
                    line.Append(",\"kind\":").Append(JournalJson.Encode(kind));
                    line.Append(",\"what\":").Append(JournalJson.Encode(what));
                    line.Append(",\"from\":").Append(JournalJson.Encode(from));
                    line.Append(",\"to\":").Append(JournalJson.Encode(to));
                    line.Append(",\"reason\":").Append(JournalJson.Encode(reason));
                    line.Append(",\"details\":").Append(JournalJson.Encode(details));
                    line.Append("}\n");
                    w.Write(line.ToString()); // AutoFlush отдаёт строку системе сразу (S6)
                }
                catch (Exception)
                {
                    Fail(); // ошибка диска выключает журнал, исключение наружу не выходит (S8)
                }
            }
        }

        /// <summary>Flush поверх AutoFlush: ошибка обязана дойти до диска (S6); ошибка диска выключает журнал.</summary>
        public void Flush()
        {
            try
            {
                writer?.Flush();
            }
            catch (Exception)
            {
                Fail();
            }
        }

        /// <summary>Закрытие файла; повторный Close безвреден.</summary>
        public void Close()
        {
            var w = writer;
            w?.Dispose();
            writer = null;
            disabled = true;
        }

        /// <summary>Выключение журнала: поля в безопасное состояние, дальше все методы ничего не делают.</summary>
        public void Fail()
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

        /// <summary>Часы по умолчанию: монотонные секунды Stopwatch (контракт «Журнал»).</summary>
        internal static Func<double> DefaultClock()
        {
            var clock = Stopwatch.StartNew();
            return () => clock.Elapsed.TotalSeconds;
        }
    }
}
