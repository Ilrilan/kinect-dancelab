// T111f8sd1: перечисление статусов советника вынесено из AdvisorClient.cs (правило размеров
// файлов: файл не больше 150-200 строк кода). Содержимое не менялось.

namespace PlayerTrial
{
    /// <summary>Состояние локальной модели для советов (specs/player/trial-history.md, раздел 5).</summary>
    internal enum AdvisorStatus
    {
        /// <summary>Файлов модели нет, или модель сейчас остановлена.</summary>
        NotInstalled,

        /// <summary>Процесс запущен, /health ещё не ответил 200.</summary>
        Loading,

        /// <summary>Сервер готов, можно слать запросы.</summary>
        Ready,

        /// <summary>Запуск не удался или процесс умер сам; повторный Open начинает заново.</summary>
        Failed,
    }
}
