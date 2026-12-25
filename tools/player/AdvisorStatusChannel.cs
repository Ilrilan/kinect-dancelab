// T111f8sd1: статусная машина советника вынесена из AdvisorClient.cs (правило размеров
// файлов): хранение текущего статуса, дедупликация повторных установок, защита после
// Dispose и доставка события смены статуса в поток интерфейса. Код SetStatus перенесён
// слово в слово; блокировка по общему объекту sync AdvisorClient, как в исходнике.

using System;
using System.Windows.Threading;

namespace DanceLab.Player
{
    /// <summary>Статус локальной модели и событие его смены: значение меняется под общей
    /// блокировкой, событие вызывается в потоке интерфейса (Dispatcher); после Dispose
    /// меняется только сброс в NotInstalled.</summary>
    internal sealed class AdvisorStatusChannel
    {
        private readonly object sync;
        private readonly Func<bool> isDisposed;
        private readonly Action<string> debugLog;
        private readonly Dispatcher dispatcher;
        private AdvisorStatus status = AdvisorStatus.NotInstalled;

        public AdvisorStatusChannel(object sync, Func<bool> isDisposed, Action<string> debugLog)
        {
            this.sync = sync;
            this.isDisposed = isDisposed;
            this.debugLog = debugLog;
            dispatcher = Dispatcher.CurrentDispatcher;
        }

        /// <summary>Текущее состояние модели.</summary>
        public AdvisorStatus Status => status;

        /// <summary>Событие смены статуса; вызывается в потоке интерфейса (Dispatcher).</summary>
        public event Action? StatusChanged;

        /// <summary>Установка статуса (бывшая AdvisorClient.SetStatus): дедупликация и защита
        /// после закрытия, смена из фона — в поток интерфейса.</summary>
        public void Set(AdvisorStatus value)
        {
            lock (sync)
            {
                if (isDisposed() && value != AdvisorStatus.NotInstalled)
                {
                    return;
                }

                if (Status == value)
                {
                    return;
                }

                status = value;
            }

            debugLog("advisor: статус -> " + value);
            var handler = StatusChanged;
            if (handler == null)
            {
                return;
            }

            if (dispatcher.CheckAccess())
            {
                handler();
            }
            else
            {
                dispatcher.InvokeAsync(handler); // смена статуса из фона — в поток интерфейса
            }
        }
    }
}
