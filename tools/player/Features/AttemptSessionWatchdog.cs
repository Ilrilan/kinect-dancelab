// Сторож сессии Nuitrack-триала (T19) — вынесен из MainWindow.Capture.cs при дроблении по
// правилу размеров владельца (T111f8cv1, один тип в файле; тело WatchAttemptSession перенесено
// слово в слово). Рестарт умершей сессии сторож зовёт делегатом, который ему даёт контроллер;
// состояние сеанса (busy, wantRunning, Session) читает у контроллера.
using System;
using System.Threading.Tasks;

namespace DanceLab.Player
{
    /// <summary>Сторож сессии Nuitrack-триала (T19, аудит P1.8): триальная лицензия убивает сессию
    /// каждые 3 минуты — скелетный поток замирает, призрак пользователя стоит. Только для
    /// nuitrack-трекеров (SelectedKey содержит «nuitrack»): сессия запущена и SkeletonFps &lt; 0.5
    /// дольше 5 с при Elapsed &gt; 20 с (грейс: нейросеть nuitrack-ai грузится несколько секунд
    /// без кадров — старт смертью не считать). Kinect не трогается.</summary>
    internal sealed class AttemptSessionWatchdog
    {
        private readonly SensorSessionController controller;
        private readonly Func<ISensorSessionHost, int, Task> restart;

        internal const double AttemptDeadFps = 0.5;          // поток мёртв: SkeletonFps ниже порога
        internal const double AttemptDeadSeconds = 5.0;      // сколько секунд поток мёртв до рестарта
        internal const double AttemptStartupGraceSec = 20.0; // грейс на загрузку нейросети nuitrack-ai (Elapsed)
        internal const int AttemptRestartLimit = 10;         // перезапусков подряд, дальше — вручную

        private DateTime? attemptDeadSince;  // с какого момента скелетный поток мёртв
        private int attemptRestarts;         // перезапуски за запуск окна, сброс ручным Стоп/Старт
        private bool attemptRestarting;      // цикл Stop->Start идёт, сторож молчит
        private bool attemptRestartLimitHit; // лимит достигнут, ждём ручного включения

        /// <summary>Часы сторожа (T112s-a6): единый источник времени; тесты подставляют свои.</summary>
        internal IClock Clock { get; set; } = SystemClock.Instance;

        internal AttemptSessionWatchdog(SensorSessionController controller, Func<ISensorSessionHost, int, Task> restart)
        {
            this.controller = controller;
            this.restart = restart;
        }

        /// <summary>Сброс сторожа: ручной Стоп/Старт и смена трекера дают новый отсчёт (T19).</summary>
        internal void Reset()
        {
            attemptRestarts = 0;
            attemptRestartLimitHit = false;
            attemptDeadSince = null;
        }

        /// <summary>Цикл Stop-&gt;Start идёт, сторож молчит; контроллер снимает в finally рестарта.</summary>
        internal bool Restarting { set => attemptRestarting = value; }

        /// <summary>Лимит перезапусков достигнут, ждём ручного включения.</summary>
        internal bool LimitHit { set => attemptRestartLimitHit = value; }

        /// <summary>Тик сторожа; рестарт — делегат контроллера (пауза 1 с, Stop-&gt;Start, не более
        /// AttemptRestartLimit подряд). Калибровка ноги и пол не сбрасываются, видео/оценка/
        /// эталон-призрак продолжают жить.</summary>
        internal void Watch(ISensorSessionHost host)
        {
            if (attemptRestarting || attemptRestartLimitHit || controller.Busy || !controller.WantRunning || host.Session == null ||
                    host.Opts.Replay != null || // конец записи (--replay, T111b) — не смерть сенсора, без рестарта
                    host.SelectedKey.IndexOf("nuitrack", StringComparison.Ordinal) < 0)
            {
                attemptDeadSince = null;
                return;
            }

            var s = host.Session;
            if (s.SkeletonFps >= AttemptDeadFps || s.Elapsed.TotalSeconds <= AttemptStartupGraceSec)
            {
                attemptDeadSince = null; // поток жив либо ещё идёт стартовый грейс
                return;
            }

            attemptDeadSince ??= Clock.UtcNow;
            if ((Clock.UtcNow - attemptDeadSince.Value).TotalSeconds < AttemptDeadSeconds)
            {
                return;
            }

            attemptDeadSince = null;
            attemptRestarting = true;
            attemptRestarts++;
            _ = restart(host, attemptRestarts);
        }
    }
}
