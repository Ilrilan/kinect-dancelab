// T111f8sd1: одноразовый таймер выгрузки модели вынесен из AdvisorClient.cs (правило
// размеров файлов): бывшие StartUnloadTimer, CancelUnloadTimer, OnUnloadTimerTick.
// Код перенесён слово в слово; интервал, лог и колбэк остановки передаются конструктором.

using System;
using System.Windows.Threading;

namespace DanceLab.Player
{
    /// <summary>Одноразовый таймер выгрузки модели: раздел закрыт — отсчёт до остановки
    /// (пять минут), раздел открыт снова — отсчёт сбрасывается. Методы вызываются в потоке
    /// интерфейса; по истечении интервала вызывается колбэк немедленной остановки.</summary>
    internal sealed class AdvisorUnloadTimer
    {
        private readonly TimeSpan delay;
        private readonly Action<string> debugLog;
        private readonly Action onUnload;
        private DispatcherTimer? timer;

        public AdvisorUnloadTimer(TimeSpan delay, Action<string> debugLog, Action onUnload)
        {
            this.delay = delay;
            this.debugLog = debugLog;
            this.onUnload = onUnload;
        }

        /// <summary>Отсчёт до выгрузки начат или перезапущен.</summary>
        public void Start()
        {
            if (timer == null)
            {
                timer = new DispatcherTimer { Interval = delay };
                timer.Tick += OnUnloadTimerTick;
            }

            timer.Stop(); // одноразовый таймер: повторное закрытие раздела сбрасывает отсчёт
            timer.Start();
        }

        /// <summary>Отсчёт отменён: раздел открыт снова или модель уже останавливается.</summary>
        public void Cancel()
        {
            if (timer != null)
            {
                timer.Stop();
            }
        }

        private void OnUnloadTimerTick(object? sender, EventArgs e)
        {
            Cancel(); // одноразовый
            debugLog("advisor: прошло " + (int)delay.TotalMinutes + " минут после закрытия раздела, останавливаю модель");
            onUnload();
        }
    }
}
