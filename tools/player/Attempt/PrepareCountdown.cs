// Attempt/PrepareCountdown.cs — отсчёт «Приготовиться» (T111f8sl10, разбор
// Attempt/AttemptPlayback.cs): тела ResumeWithRollback (начало отсчёта с откатом позы
// остановки) и PrepareEndCore (конец отсчёта) перенесены из AttemptPlayback.cs слово в слово.
// Закрытие меню паузы приходит параметром closePauseMenu (остаётся на AttemptPlayback).
// T112s-c10a: сброс окна защиты часов — операция владельца IRestartClockGuardOps, приходит
// параметром конструктора; AttemptPlayback передаёт своего owner.
using System;
using System.Windows.Controls;
using System.Windows.Threading;

namespace DanceLab.Player
{
    /// <summary>Отсчёт «Приготовиться» (T111f8sl10): «Продолжить» с откатом на момент начала
    /// позы остановки и короткий отсчёт 3 секунды (ResumeWithRollback), конец отсчёта
    /// (PrepareEndCore). Тела перенесены из AttemptPlayback.cs слово в слово.</summary>
    internal sealed class PrepareCountdown
    {
        private readonly IAttemptCountdownView game;
        private readonly PlayState state;
        private readonly ICarrierView media, media2; // виды носителей окна (T112s-c6d)
        private readonly DispatcherTimer countdownTimer;
        private readonly ICarrierDiagnostics owner;
        private readonly IRestartClockGuardOps guardOps; // сброс окна защиты — операция владельца (T112s-c10a)
        private readonly Action closePauseMenu; // меню паузы закрывает AttemptPlayback.SetPauseMenuCore(false)

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2).</summary>
        public PrepareCountdown(IAttemptCountdownView game, PlayState state, ICarrierView media, ICarrierView media2,
            DispatcherTimer countdownTimer, ICarrierDiagnostics owner, IRestartClockGuardOps guardOps, Action closePauseMenu)
        {
            this.game = game;
            this.state = state;
            this.media = media;
            this.media2 = media2;
            this.countdownTimer = countdownTimer;
            this.owner = owner;
            this.guardOps = guardOps;
            this.closePauseMenu = closePauseMenu;
        }

        /// <summary>
        /// Действие строки «ResumeWithRollback» (B1): продолжение с откатом паузы
        /// позы остановки — носитель на момент начала позы (для видео media.Position; для
        /// музыки тем же путём, что перемотка, с закрытием окна защиты часов,
        /// specs/player/sound.md, раздел 4) и отсчёт «Приготовиться» (S102). Шаг не
        /// пишет: его пишет автомат по строке.
        /// </summary>
        internal void ResumeWithRollback()
        {
            var target = Math.Max(0.0, owner.StopPoseStartClock);
            if (owner.MediaOk)
            {
                media.Position = TimeSpan.FromSeconds(target);
                if (owner.ViewCount == DanceLab.Core.Profiles.ViewModes.Max && owner.Media2Ok)
                {
                    media2.Position = TimeSpan.FromSeconds(target); // откат действует на оба вида (S131, T109zb)
                }

                if (!owner.VideoOk)
                {
                    // пользовательская перемотка обязана закрывать окно защиты часов (sound.md,
                    // раздел 4): иначе защита вернёт носитель с точки отката на линию от нуля
                    guardOps.ClearRestartClockGuard();
                }
            }

            owner.RestartDiag("продолжить-откат", "clock=" + owner.Pos() + "s");
            closePauseMenu(); // меню уходит, идёт отсчёт «Приготовиться» (ядро: своя группа записей, T111f3c1a): SetPauseMenuCore(false) на AttemptPlayback
            owner.ClosePauseCameraScreensCore(); // экраны ракурсов паузы тоже (T109le)
            // отметка «Приготовиться» — шаг Prepare, его ставит автомат по строке (C1c-1)
            state.CountdownRemaining = 3;
            game.SetCountdown(state.CountdownRemaining);
            game.SetCountdownOverlay(owner.UiMode != UiMode.Game); // в игре отсчёт рисует игровой слой
            game.ShowCountdown(state.CountdownRemaining);
            game.ShowPrepare("Приготовиться");
            countdownTimer.Stop(); // повторное «Продолжить» во время отсчёта перезапускает отсчёт
            countdownTimer.Start();
        }

        /// <summary>Ядро конца отсчёта «Приготовиться» (B1): последний тик — число скрыто,
        /// часы остановлены; отметку «Приготовиться» снимает шаг, куда строка ведёт автомат до
        /// действия (C1c-1). Зовут действия PrepareEnd*. Шаг не пишет: его пишет автомат по
        /// строке; причину «часы: отсчёт» ставит координатор до смены шага (C1b).</summary>
        internal void PrepareEndCore()
        {
            state.CountdownRemaining--;
            countdownTimer.Stop();
            game.SetCountdownOverlay(false); // отсчёт кончился: оверлей скрыт
            game.ShowCountdown(null);
            game.ShowPrepare(null); // текст «Приготовиться» скрыт
        }
    }
}
