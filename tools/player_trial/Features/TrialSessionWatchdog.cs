// Сторож сессии Nuitrack-триала (T19) — вынесен из MainWindow.Capture.cs при дроблении по
// правилу размеров владельца (T111f8cv1, один тип в файле; тело WatchTrialSession перенесено
// слово в слово). Рестарт умершей сессии сторож зовёт делегатом, который ему даёт контроллер;
// состояние сеанса (busy, wantRunning, session) читает у контроллера.
using System;
using System.Threading.Tasks;

namespace PlayerTrial
{
    /// <summary>Сторож сессии Nuitrack-триала (T19, аудит P1.8): триальная лицензия убивает сессию
    /// каждые 3 минуты — скелетный поток замирает, призрак пользователя стоит. Только для
    /// nuitrack-трекеров (SelectedKey содержит «nuitrack»): сессия запущена и SkeletonFps &lt; 0.5
    /// дольше 5 с при Elapsed &gt; 20 с (грейс: нейросеть nuitrack-ai грузится несколько секунд
    /// без кадров — старт смертью не считать). Kinect не трогается.</summary>
    internal sealed class TrialSessionWatchdog
    {
        private readonly SensorSessionController controller;
        private readonly Func<ISensorSessionHost, int, Task> restart;

        internal const double TrialDeadFps = 0.5;          // поток мёртв: SkeletonFps ниже порога
        internal const double TrialDeadSeconds = 5.0;      // сколько секунд поток мёртв до рестарта
        internal const double TrialStartupGraceSec = 20.0; // грейс на загрузку нейросети nuitrack-ai (Elapsed)
        internal const int TrialRestartLimit = 10;         // перезапусков подряд, дальше — вручную

        private DateTime? trialDeadSince;  // с какого момента скелетный поток мёртв
        private int trialRestarts;         // перезапуски за запуск окна, сброс ручным Стоп/Старт
        private bool trialRestarting;      // цикл Stop->Start идёт, сторож молчит
        private bool trialRestartLimitHit; // лимит достигнут, ждём ручного включения

        internal TrialSessionWatchdog(SensorSessionController controller, Func<ISensorSessionHost, int, Task> restart)
        {
            this.controller = controller;
            this.restart = restart;
        }

        /// <summary>Сброс сторожа: ручной Стоп/Старт и смена трекера дают новый отсчёт (T19).</summary>
        internal void Reset()
        {
            trialRestarts = 0;
            trialRestartLimitHit = false;
            trialDeadSince = null;
        }

        /// <summary>Цикл Stop-&gt;Start идёт, сторож молчит; контроллер снимает в finally рестарта.</summary>
        internal bool Restarting { set => trialRestarting = value; }

        /// <summary>Лимит перезапусков достигнут, ждём ручного включения.</summary>
        internal bool LimitHit { set => trialRestartLimitHit = value; }

        /// <summary>Тик сторожа; рестарт — делегат контроллера (пауза 1 с, Stop-&gt;Start, не более
        /// TrialRestartLimit подряд). Калибровка ноги и пол не сбрасываются, видео/оценка/
        /// эталон-призрак продолжают жить.</summary>
        internal void Watch(ISensorSessionHost host)
        {
            if (trialRestarting || trialRestartLimitHit || controller.Busy || !controller.WantRunning || host.session == null ||
                    host.opts.Replay != null || // конец записи (--replay, T111b) — не смерть сенсора, без рестарта
                    host.SelectedKey.IndexOf("nuitrack", StringComparison.Ordinal) < 0)
            {
                trialDeadSince = null;
                return;
            }

            var s = host.session;
            if (s.SkeletonFps >= TrialDeadFps || s.Elapsed.TotalSeconds <= TrialStartupGraceSec)
            {
                trialDeadSince = null; // поток жив либо ещё идёт стартовый грейс
                return;
            }

            trialDeadSince ??= DateTime.UtcNow;
            if ((DateTime.UtcNow - trialDeadSince.Value).TotalSeconds < TrialDeadSeconds)
            {
                return;
            }

            trialDeadSince = null;
            trialRestarting = true;
            trialRestarts++;
            _ = restart(host, trialRestarts);
        }
    }
}
