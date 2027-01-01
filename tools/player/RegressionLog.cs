using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;

namespace DanceLab.Player
{
    /// <summary>
    /// Журнал регрессии (specs/player/debug-journal.md, S12, T110ad5): каждая строка
    /// с отметкой [HH:mm:ss.fff] сразу дописывается в конец файла под замком экземпляра,
    /// чтобы след прогона пережил зависание окна (запись одной порцией в конце прогон
    /// зависший терял). Один экземпляр на прогон; с одним замком пишут и потоки регрессии,
    /// и таймер предела времени. Предел времени (10 минут в окне): таймер потокового пула
    /// пишет строку RESULT: FAIL: время прогона вышло, последний шаг &lt;имя&gt; и зовёт
    /// обратный вызов закрытия процесса — поток интерфейса может стоять, ждать его нельзя.
    /// Обычное завершение прогона зовёт Dispose до своей строки RESULT. Ошибка записи не
    /// бросается наружу и не роняет прогон: строка уходит в консоль.
    /// </summary>
    internal sealed class RegressionLog : IDisposable
    {
        internal IClock Clock { get; set; } = SystemClock.Instance; // часы штампов строк журнала (T112s-a7)

        private readonly object gate = new object();
        private readonly string path;
        private readonly Action? exitProcess;
        private readonly Timer? timer;

        /// <summary>Имя последнего начатого шага; локальная проверка шага Assert записывает
        /// его первым делом, чтобы предел времени назвал шаг, на котором прогон стоит.</summary>
        public string StepName { get; set; } = "нет";

        public RegressionLog(string path)
        {
            this.path = path;
        }

        public RegressionLog(string path, TimeSpan limit, Action exitProcess)
        {
            this.path = path;
            this.exitProcess = exitProcess;
            if (limit != Timeout.InfiniteTimeSpan)
            {
                // период бесконечный: срабатывание ровно один раз
                timer = new Timer(OnLimit, null, limit, Timeout.InfiniteTimeSpan);
            }
        }

        public void Say(string line)
        {
            var stamped = "[" + LocalStamp.Text(Clock.UtcNow, "HH:mm:ss.fff") + "] " + line;
            lock (gate)
            {
                try
                {
                    File.AppendAllText(path, stamped + Environment.NewLine, new UTF8Encoding(false));
                }
                catch (Exception ex)
                {
                    // след терять нельзя, но и прогон ронять нельзя: строка остаётся в консоли
                    Console.WriteLine("журнал регрессии не записан (" + path + "): " + ex.Message);
                    Console.WriteLine(stamped);
                }
            }
        }

        public void Dispose()
        {
            timer?.Dispose(); // без ожидания обратного вызова: он может звать Environment.Exit
        }

        private void OnLimit(object? state)
        {
            string stamped;
            lock (gate)
            {
                stamped = "[" + LocalStamp.Text(Clock.UtcNow, "HH:mm:ss.fff") + "] "
                    + "RESULT: FAIL: время прогона вышло, последний шаг " + (StepName ?? "нет");
                try
                {
                    File.AppendAllText(path, stamped + Environment.NewLine, new UTF8Encoding(false));
                }
                catch (Exception ex)
                {
                    Console.WriteLine("журнал регрессии не записан (" + path + "): " + ex.Message);
                    Console.WriteLine(stamped);
                }
            }

            exitProcess?.Invoke();
        }
    }
}
