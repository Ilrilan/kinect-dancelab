// T111f8x1 (T111f8, specs/player/architecture.md): перезапуск носителей с нуля при рестарте
// попытки — блок из ядра рестарта RestartFromZeroCore (Features/AttemptFeature.cs), слово в слово.

using System;
using System.Windows.Controls;

namespace DanceLab.Player
{
    /// <summary>Статическая сущность «перезапуск носителей с нуля» (T111f8x1): без состояния —
    /// носители приходят параметрами, остальное читается и пишется через IRestartOwner; строка
    /// статуса идёт в IRecordCardActions (T112s-b11).</summary>
    internal static class RestartMedia
    {
        /// <summary>Перезапуск носителей с нуля при рестарте попытки (T111f8x1): видео — стоп и
        /// пуск, музыка — закрытие и переоткрытие; второй вид и второй носитель звука тем же
        /// путём; без открытого носителя — часы резерва и сообщение. Тело перенесено из
        /// RestartFromZeroCore слово в слово (T111f8x1).</summary>
        internal static void FromZero(IRestartOwner owner, ICarrierView media, ICarrierView media2, ICarrierView speedMedia, Func<IRecordCardActions> card, bool stoppedAtZero, IClock? clock = null)
        {
            var now = (clock ?? SystemClock.Instance).UtcNow; // показание часов на момент вызова (T112s-a6)
            if (owner.MediaOk)
            {
                if (stoppedAtZero)
                {
                    // Отсчёт перезапущен (T109m5) или началось ожидание позы (T109n): носитель
                    // на нуле и стоит, пуск одним вызовом сделает рестарт по концу отсчёта.
                    // Stop перед сбросом позиции — тот же квирк T23, что у рестарта после
                    // MediaEnded (отсчёт попытки может идти с конца)
                    media.Stop();
                    media.Position = TimeSpan.Zero;
                    if (owner.ViewCount == DanceLab.Core.Profiles.ViewModes.Max && owner.Media2Ok)
                    {
                        media2.Stop(); // второй вид на нуле и стоит до конца отсчёта (T109zb, как media)
                        media2.Position = TimeSpan.Zero;
                    }

                    if (!owner.VideoOk)
                    {
                        // установка позиции закрывает окно защиты часов (sound.md,
                        // раздел 4) — как пользовательская перемотка в ResumeFromPause
                        owner.RestartClockGuardUtc = DateTime.MinValue;
                    }
                }
                else if (owner.VideoOk)
                {
                    // Видео: Stop+Play (квирк T23: после MediaEnded рестарт требует Stop перед
                    // сбросом позиции). Переоткрытие у видео нестабильно (прогон media 06:00:
                    // носитель замирал на 0,021 с) и пере-вызывает MediaOpened, который снимает
                    // паузу гонкой с управлением; у видео Stop+Play стабилен месяцами регрессий
                    media.Stop();
                    media.Position = TimeSpan.Zero;
                    media.Play();
                    if (owner.ViewCount == DanceLab.Core.Profiles.ViewModes.Max && owner.Media2Ok)
                    {
                        media2.Stop(); // «Сначала» действует на оба вида: тот же путь Stop+Play (S131, T109zb)
                        media2.Position = TimeSpan.Zero;
                        media2.Play();
                    }
                }
                else
                {
                    // Музыка: Stop+Play нестабилен сам по себе (прогоны T106b 05:44-05:57: носитель
                    // иногда оставался на нуле при «Сначала» с подготовленным звуком и на ступени)
                    // Защита часов трека (T106h): после переоткрытия на ступени не 1 носитель в
                    // первые доли секунды уводит позицию вперёд до ~ступени секунд (скорость
                    // звукового тракта — обратная ступени, пока не применится SpeedRatio).
                    // Окно защиты 2 с: позиция не должна опережать линию от нуля больше допуска.
                    // Ставится до Close и назначения источника (T112y-b2-b): условие повторного
                    // открытия (CarrierEvents) не зависит от порядка диспетчера
                    owner.RestartClockGuardUtc = now;
                    owner.RestartClockStartUtc = DateTime.MinValue;
                    owner.RestartClockFixes = 0;
                    // закрыть и открыть заново — надёжный путь тот же, что у сторожа музыки (T91)
                    var restartSource = media.Source; // источник читается видом (T112s-c6d)
                    media.Close();
                    owner.RestartDiag("музыка-закрыта", string.Empty);
                    media.Open(restartSource);
                    media.Play();
                }

                if (owner.SpeedSoundFile != null && owner.SpeedSoundOpened)
                {
                    // «Сначала» действует на оба (T106b): второй тоже с нуля — тем же надёжным
                    // переоткрытием (Stop+Play у играющего элемента нестабилен, прогоны T106b)
                    speedMedia.Close();
                    owner.RestartDiag("второй-закрыт", string.Empty);
                    owner.SpeedSoundOpened = false;
                    owner.SpeedSoundAppliedUtc = now;
                    owner.SpeedSoundPendingSource = owner.SpeedSoundFile;
                }
            }
            else
            {
                if (owner.CurrentMusicFile != null)
                {
                    // сторож останавливается: повторное открытие посреди попытки отбросило бы часы трека на ноль
                    owner.MediaGeneration++;
                    card().SetStatus(owner.UiMode == UiMode.Game
                        ? "Музыка не открылась. Попытка пойдёт без звука."
                        : "Музыка не открылась: " + owner.CurrentMusicFile + ". Часы трека идут без музыки.");
                }

                owner.FallbackClock.Restart();
            }
        }
    }
}
