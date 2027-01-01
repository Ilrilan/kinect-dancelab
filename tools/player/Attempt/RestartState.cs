// Attempt/RestartState.cs — держатель состояния рестарта (T111f8ab, specs/player/architecture.md,
// правило 10, строка третьей волны T111f8y–T111f8af): шесть полей restartClock*/restartDiag*,
// вынесенные из окна, и добавленный задачей T112w-d2 флаг DiagForced (прежде полем окна
// не был), всего семь; отдельно резервные часы FallbackClock.
// Держатель окно создаёт вместе с собой и передаёт фиче попытки: защита
// часов читается в начале каждого тика (GuardRestartClock), в том числе когда фича попытки
// ещё не создана (запись без видео открыта в просмотре), поэтому состояние не может жить
// в лениво создаваемом классе. Фича отдаёт его владельцам через узкие поверхности
// IRestartOwner/IPlaybackOwner — тела методов не менялись.
using System;
using System.Collections.Generic;

namespace DanceLab.Player
{
    /// <summary>Состояние рестарта (правило 10, T111f8ab): шесть полей restartClock*/restartDiag*,
    /// вынесенных из окна, — момент защиты часов и число её исправлений, момент старта
    /// часов, секундомер и строки диагностики, номер прогона; седьмой — флаг DiagForced
    /// (его ставит сегмент регрессии, T112w-d2, прежде полем окна не был); отдельно
    /// резервные часы FallbackClock. Начальные значения — как у прежних полей окна;
    /// один экземпляр на окно.</summary>
    internal sealed class RestartState
    {
        /// <summary>Резервные часы приходят снаружи (T112s-b6-a, находка D5); без параметра
        /// работает StopwatchLike, прежние построения без аргументов не меняются.
        /// Диагностический секундомер DiagClock часы не заменяет и не трогается.</summary>
        public RestartState(IMusicClock? fallbackClock = null)
        {
            FallbackClock = fallbackClock ?? new StopwatchLike();
        }

        /// <summary>Момент последнего рестарта, после которого часы трека защищаются (UtcNow; default — защиты нет).
        /// Пишется только операциями ниже (T112s-c10b, ревью: единственный писатель поля).</summary>
        public DateTime ClockGuardUtc { get; private set; }

        /// <summary>Закрытие окна защиты часов: ClockGuardUtc = DateTime.MinValue (sound.md, раздел 4);
        /// обе реализации IRestartClockGuardOps (окно и AttemptOwnerHost) пересылают сюда (T112s-c10b).</summary>
        public void ClearClockGuard() => ClockGuardUtc = DateTime.MinValue;

        /// <summary>Открытие окна защиты часов в момент nowUtc.</summary>
        public void ArmClockGuard(DateTime nowUtc) => ClockGuardUtc = nowUtc;

        /// <summary>Момент первого хода часов после рестарта; MinValue — часы ещё не пошли.</summary>
        public DateTime ClockStartUtc { get; set; } = DateTime.MinValue;

        /// <summary>Число исправлений защиты часов за текущий прогон.</summary>
        public int ClockFixes { get; set; }

        /// <summary>Секундомер диагностики рестарта: запускается заново с каждого рестарта с нуля.</summary>
        public System.Diagnostics.Stopwatch DiagClock { get; } = new System.Diagnostics.Stopwatch();

        /// <summary>Номер текущего рестарта с нуля (строки диагностики: «диаг R#N»).</summary>
        public int DiagRun { get; set; }

        /// <summary>Диагностику рестарта принудительно держит включённой сегмент регрессии,
        /// он же её снимает; при поставленном флаге часы диагностики не смотрятся.</summary>
        public bool DiagForced { get; set; }

        /// <summary>Строки диагностики рестарта; читает и очищает регрессия музыки.</summary>
        public List<string> DiagLines { get; } = new List<string>();

        public IMusicClock FallbackClock { get; }
    }
}
