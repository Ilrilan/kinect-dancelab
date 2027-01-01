// Features/CarrierState.cs — держатель состояния носителей (T111f8y, specs/player/architecture.md,
// правило 10, строка третьей волны T111f8y–T111f8af): тринадцать полей носителей, скорости и звука
// скорости, вынесенные из окна. Держатель окно создаёт вместе с собой и передаёт фиче попытки:
// флаги пишут обработчики носителей окна (media.MediaOpened и соседние) и читает тик
// (TickCore, ClockSeconds, GuardRestartClock), в том числе когда лениво создаваемая фича носителей
// ещё не создана, поэтому состояние не может жить в MediaFeature. Имя MediaState занято
// перечислением WPF (System.Windows.Media.MediaState).
using System;

namespace DanceLab.Player
{
    internal sealed class CarrierState
    {
        /// <summary>Часы носителя приходят снаружи (T112s-b6-a, находка D5): состояние не строит
        /// конкретные часы само. Без параметра работает StopwatchLike, прежние построения
        /// без аргументов не меняются.</summary>
        public CarrierState(IMusicClock? musicTailClock = null)
        {
            MusicTailClock = musicTailClock ?? new StopwatchLike();
        }

        /// <summary>Открытый файл вариантов скорости; null — подготовленный звук не активен.</summary>
        public string? SpeedSoundFile { get; set; }

        /// <summary>Ступень, на которой открыт файл вариантов.</summary>
        public double SpeedSoundStep { get; set; } = 1.0;

        /// <summary>speedMedia сообщил открытие текущего файла.</summary>
        public bool SpeedSoundOpened { get; set; }

        /// <summary>Момент начала открытия текущей цели (для таймаута).</summary>
        public DateTime SpeedSoundAppliedUtc { get; set; }

        /// <summary>Файл, чьё открытие отложено до следующего тика (квирк смены носителя).</summary>
        public string? SpeedSoundPendingSource { get; set; }

        /// <summary>Носитель второго вида открыл свой файл.</summary>
        public bool Media2Ok { get; set; }

        /// <summary>В средстве воспроизведения открыт файл: видео или музыка (specs/player/sound.md, раздел 2).</summary>
        public bool MediaOk { get; set; }

        /// <summary>Носитель стоит: данные носителя «стоит или идёт» (C1c-2,
        /// specs/player/architecture-change.md, пункт C1c). Пишут только операции носителя —
        /// остановить, пустить, рестарт с нуля, держать — на обеих ступенях; читает AttemptFlags там,
        /// где пауза не выводится из шага (показ, экраны до игры), и охраны носителя чужих фич
        /// (IAttemptActions.CarrierHalted).</summary>
        public bool Halted { get; set; }

        /// <summary>Есть видео танцора: рисование видео, размер кадра, следящий кадр (кольцо ракурсов есть и без видео, T108b).</summary>
        public bool VideoOk { get; set; }

        /// <summary>Музыкальный файл записи без видео (specs/player/sound.md, раздел 1).</summary>
        public string? CurrentMusicFile { get; set; }

        /// <summary>Конец файла музыки пришёл: часы трека идут по musicTailClock.</summary>
        public bool MusicEnded { get; set; }

        /// <summary>Счётчик загрузок записи: сторож музыки не путает записи.</summary>
        public int MediaGeneration { get; set; }

        /// <summary>Скорость воспроизведения (ряд «Скорость» карточки записи); 1.0 — обычная.</summary>
        public double SpeedFactor { get; set; } = 1.0;

        public string? SpeedSoundFailedFile { get; set; }                    // цель, чьё открытие не удалось: MediaFailed или таймаут (S10)
        public double SpeedSoundFailedStep { get; set; }                     // повторное применение той же цели не предпринимается
        public string? SpeedSoundFailMessage { get; set; }                   // причина последней неудачи открытия (диагностика регрессий)
        public int SpeedMediaOpenedCount { get; set; }                       // счётчик MediaOpened speedMedia (диагностика регрессий)
        public int SpeedMediaFailedCount { get; set; }                       // счётчик MediaFailed speedMedia (диагностика регрессий)
        public int SpeedSoundRetries { get; set; }                           // переоткрытия текущей цели без события открытия
        public string? CurrentVideoFile { get; set; }
        public string? CurrentVideoFile2 { get; set; }                       // открытый файл второй камеры; null — режим призрака (S133)
        public double MusicEndSeconds { get; set; }                          // позиция носителя в момент конца файла музыки
        public IMusicClock MusicTailClock { get; }                           // часы от конца файла: остановка — SetRate(0), пуск — SetRate(скорость)
        public int MediaEndedCount { get; set; }                             // счётчик событий конца носителя: регрессия музыки ждёт конец файла (T98c)
        public TimeSpan? PendingRestore { get; set; }
        public bool PendingResume { get; set; }
        public bool SwitchingCamera { get; set; }
    }
}
