// Attempt/PlayEntries.cs — входы экранов до игры и снимков (T111f8sl10, разбор
// Attempt/AttemptPlayback.cs): тела PlayOrResume, ResumeFromPause и TogglePlay перенесены
// из AttemptPlayback.cs слово в слово. Подготовка продолжения (ResumePrep) и обновление
// кнопки приходят параметрами resumePrep и updatePlayButton; операции носителя и отсчёт
// «Приготовиться» — соседние типы CarrierOps и PrepareCountdown.
using System;
using System.Windows.Controls;

namespace DanceLab.Player
{
    /// <summary>Входы для экранов до игры и снимков (T111f8sl10): кнопка и клавиша
    /// «плей/пауза» (PlayOrResume), «Продолжить» меню паузы (ResumeFromPause) и прежний
    /// маршрут TogglePlay (Space на финале и на конце трека рестартует с нуля, T20). Шаг
    /// входы не пишут (B7d): на ступени Play идут команды автомата и его действия по эффекту.
    /// Тела перенесены из AttemptPlayback.cs слово в слово.</summary>
    internal sealed class PlayEntries
    {
        private readonly AttemptFlags flags;
        private readonly PlayState state;
        private readonly ICarrierView media; // вид носителя окна (T112s-c6d)
        private readonly IPlaybackOwner owner;
        private readonly CarrierOps carrierOps; // операции носителя «стоит или идёт» (T111f8sl10)
        private readonly PrepareCountdown countdown; // отсчёт «Приготовиться» (T111f8sl10)
        private readonly Action resumePrep; // подготовку продолжения ведёт AttemptPlayback.ResumePrep
        private readonly Action updatePlayButton; // кнопка плей/пауза остаётся на AttemptPlayback

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2).</summary>
        public PlayEntries(AttemptFlags flags, PlayState state, ICarrierView media, IPlaybackOwner owner,
            CarrierOps carrierOps, PrepareCountdown countdown, Action resumePrep, Action updatePlayButton)
        {
            this.flags = flags;
            this.state = state;
            this.media = media;
            this.owner = owner;
            this.carrierOps = carrierOps;
            this.countdown = countdown;
            this.resumePrep = resumePrep;
            this.updatePlayButton = updatePlayButton;
        }

        /// <summary>Кнопки и клавиша «плей/пауза» (S102): на паузе — продолжение, на идущем
        /// треке — пауза. Продолжение идёт одним путём с «Продолжить» меню (S102): пауза,
        /// поставленная позой остановки, — откат на момент начала позы и отсчёт «Приготовиться»
        /// (ResumeFromPause); пауза без позы — с места, без отката и без отсчёта. На финале и
        /// на конце трека прежний путь TogglePlay: Space там рестартует с нуля (T20). Вход для
        /// экранов до игры и снимков (клавиша Space и кнопка отладочной панели вне ступени Play);
        /// шаг не пишет (B7d): на ступени Play идут команды автомата и его действия по эффекту.</summary>
        internal void PlayOrResume()
        {
            if (flags.Paused && !flags.FinalShown)
            {
                ResumeFromPause();
            }
            else
            {
                TogglePlay();
            }
        }

        /// <summary>
        /// «Продолжить» в меню паузы (S102, S103): с отметкой отката — носитель ставится на момент
        /// начала позы (для видео media.Position; для музыки тем же путём, что перемотка, с
        /// закрытием окна защиты часов, specs/player/sound.md, раздел 4), затем короткий
        /// отсчёт 3 секунды «Приготовиться» и продолжение; отметка снимается. Без отметки —
        /// продолжение с места паузы, как раньше (вход TogglePlay, переход внутри него).
        /// Вход для экранов до игры и снимков: охраны и действие по эффекту (ResumeWithRollback);
        /// шаг не пишет (B7d): на ступени Play продолжение ведёт автомат по строке.
        /// </summary>
        internal void ResumeFromPause()
        {
            if (flags.StartGate)
            {
                return; // ожидание начальной позы (S104): «продолжить» не работает, трек ждёт позу
            }
            if (!flags.Paused || flags.FinalShown || state.CountdownRemaining > 0)
            {
                return; // продолжение — только с паузы трека без отсчёта и без итога
            }

            if (!flags.StopPoseRollback)
            {
                TogglePlay();
                return;
            }

            countdown.ResumeWithRollback(); // откат и отсчёт «Приготовиться»: тело действия строки (S102)
        }

        /// <summary>Кнопки и клавиша «плей/пауза» (S102): на паузе — продолжение, на идущем
        /// треке — пауза. Вход для экранов до игры и снимков (клавиша Space и кнопка отладочной
        /// панели вне ступени Play): ветки зовут ядра действий по эффекту и не дублируют тела;
        /// шаг вход не пишет (B7d), у действий таблицы шаг пишет автомат.</summary>
        internal void TogglePlay(bool fromStopPose = false)
        {
            if (!owner.MediaOk)
            {
                return;
            }

            if (flags.StartGate || flags.PreviewMode)
            {
                return; // ожидание начальной позы (S104) и показ (S106): пуск и пауза не работают
            }

            if (flags.Paused && flags.ResumeCountdown)
            {
                return; // отсчёт «Приготовиться» не перебивается паузой-продолжением (S102): по его конце TogglePlay сам продолжит
            }

            if (flags.Paused)
            {
                resumePrep();

                // конец файла музыки (S4, T98c): продолжение пускает часы трека с места конца файла;
                // сам носитель остаётся на конце — Play() с конца сразу даёт MediaEnded и сбросил бы часы.
                // Итоговый экран не трогаем: Space на итоге ведёт в ветку IsAtEnd (рестарт с нуля)
                if (owner.MusicEnded && !flags.FinalShown)
                {
                    carrierOps.ResumeTailCarrier();
                    updatePlayButton();
                    return;
                }

                // после MediaEnded Play() продолжает с конца и сразу кончается: начинаем с нуля
                // (порог и сравнение с длительностью носителя — в MediaQuirks.IsAtEnd, T23;
                // охрана HasDuration = NaturalDuration.HasTimeSpan, ревью T112s-c6d)
                if (media.HasDuration && MediaQuirks.IsAtEnd(media.Position, media.Duration))
                {
                    owner.RestartFromZeroCore(); // рестарт с нуля (T23)
                    return;
                }

                carrierOps.ResumeCarrier();
                updatePlayButton();
            }
            else
            {
                carrierOps.PauseCore(fromStopPose);
            }
        }
    }
}
