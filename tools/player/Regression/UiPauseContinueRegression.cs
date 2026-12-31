// Regression/UiPauseContinueRegression.cs — сегмент «продолжения после паузы» прогона ui
// (T111f8sr, нарезка сценария прогона ui на сегменты, specs/player/architecture.md):
// «Продолжить» с отметкой ставит носитель на время начала позы и даёт отсчёт «Приготовиться»
// (S102), покачивание и клавиша продолжения после паузы позой идут тем же путём (S102),
// пауза клавишей открывает меню без отметки отката и «Продолжить» не перематывает (S103,
// точка паузы читается после паузы, T109li), покачивание в меню паузы продолжает танец
// (S76). Код перенесён слово в слово из UiRegression.cs (T111f5a1); обращение к членам
// окна — через window, к журналу проверок — через checks, к статическим помощникам
// окна — через MainWindow.
using System;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DanceLab.Core.Canonical;

namespace DanceLab.Player
{
    /// <summary>Сегмент «продолжения после паузы» прогона ui: «Продолжить» с отметкой
    /// и отсчётом «Приготовиться» (S102), покачивание и клавиша после паузы позой (S102),
    /// пауза клавишей без отметки отката (S103), покачивание в меню паузы (S76).</summary>
    internal sealed class UiPauseContinueRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public UiPauseContinueRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        // посадка носителя перед позой (ступень 1.0 и носитель на targetSec, T110ae4) — локальная
        // функция корня прогона, её зовут и остаток: приходит делегатом параметром Run
        public async Task Run(Func<string, double, Task> StopPoseRunwayAsync)
        {
            // «Продолжить» с отметкой: носитель на время начала позы, отсчёт «Приготовиться» (S102)
            var stopResumeButton = MainWindow.FindButtonByText(window.game.PauseMenuRoot!, "Продолжить");
            stopResumeButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // тот же путь, что клик мышью
            await Task.Delay(300);
            checks.Say("шаг=продолжить-откат pos=" + window.Pos() + "s отметка=" + window.attemptFeature.StopPoseStartClock.ToString("0.000", inv)
                + " отсчёт=" + window.countdownRemaining.ToString(inv) + "s");
            checks.Assert(Math.Abs(window.media.Position.TotalSeconds - window.attemptFeature.StopPoseStartClock) <= 0.1,
                "«Продолжить» ставит носитель на время начала позы",
                "pos=" + window.Pos() + "s, отметка=" + window.attemptFeature.StopPoseStartClock.ToString("0.000", inv));
            if (window.viewsFeature.ViewCount == 2 && window.carrierState.Media2Ok)
            {
                // откат носителя действует на оба вида (S131, T109zb): media2 тоже на момент позы
                checks.Assert(Math.Abs(window.media2.Position.TotalSeconds - window.attemptFeature.StopPoseStartClock) <= 0.1,
                    "«Продолжить» откатывает оба вида на момент начала позы",
                    "pos2=" + window.media2.Position.TotalSeconds.ToString("0.000", inv)
                    + "s, отметка=" + window.attemptFeature.StopPoseStartClock.ToString("0.000", inv));
            }
            checks.Assert(window.resumeCountdown && window.countdownRemaining > 0,
                "после отката идёт отсчёт «Приготовиться»",
                "осталось=" + window.countdownRemaining.ToString(inv)
                + "s, надпись=" + window.game.PrepareTextElement.Visibility);
            checks.Assert(!window.game.StopPoseHoldVisible,
                "в «Продолжить» после отката (отсчёт «Приготовиться») индикатор скрыт",
                "виден=" + window.game.StopPoseHoldVisible + ", пригот=" + window.resumeCountdown);
            checks.Assert(window.game.PauseMenuRoot.Visibility == Visibility.Collapsed,
                "меню паузы закрыто на время отсчёта", "Root=" + window.game.PauseMenuRoot.Visibility);
            var stopResumed = await MainWindow.WaitFor(() => !window.paused, TimeSpan.FromSeconds(8));
            checks.Assert(stopResumed, "после отсчёта «Приготовиться» трек продолжился", "paused=" + window.paused);
            checks.Assert(!window.stopPoseRollback, "отметка отката снята после продолжения", "откат=" + window.stopPoseRollback);
            window.stopPoseDemoFrame = null;

            // Покачивание головой после паузы позой идёт тем же путём (S102): откат на
            // момент начала позы и отсчёт «Приготовиться»
            await StopPoseRunwayAsync("повторной позой остановки", 0.0);
            window.stopPoseDemoFrame = StopPoseDemo.Pose();
            var shakePoseFired = await MainWindow.WaitFor(() => window.paused && window.stopPoseRollback, TimeSpan.FromSeconds(10));
            window.debugPanel.SpeedSlider.Value = 1.5; // ступень для шагов после позы (см. StopPoseRunwayAsync)
            checks.Assert(shakePoseFired, "поза остановки снова ставит паузу с откатом",
                "paused=" + window.paused + ", откат=" + window.stopPoseRollback
                + ", начало=" + window.attemptFeature.StopPoseStartClock.ToString("0.000", inv));
            var shakePoseClock = window.attemptFeature.StopPoseStartClock;
            window.OnGestureShake(); // продолжение покачиванием — тот же путь, что «Продолжить» (S102)
            await Task.Delay(300);
            checks.Assert(Math.Abs(window.media.Position.TotalSeconds - shakePoseClock) <= 0.1,
                "покачивание после паузы позой откатывает носитель на момент начала позы",
                "pos=" + window.Pos() + "s, начало=" + shakePoseClock.ToString("0.000", inv));
            checks.Assert(window.resumeCountdown && window.countdownRemaining > 0,
                "покачивание после паузы позой даёт отсчёт «Приготовиться»",
                "осталось=" + window.countdownRemaining.ToString(inv) + "s");
            window.stopPoseDemoFrame = null;
            var shakeResumed = await MainWindow.WaitFor(() => !window.paused, TimeSpan.FromSeconds(8));
            checks.Assert(shakeResumed, "после отсчёта трек продолжился после покачивания", "paused=" + window.paused);

            // Клавиша продолжения после паузы позой делает то же (S102)
            await StopPoseRunwayAsync("позой перед клавишей", 0.0);
            window.stopPoseDemoFrame = StopPoseDemo.Pose();
            var keyPoseFired = await MainWindow.WaitFor(() => window.paused && window.stopPoseRollback, TimeSpan.FromSeconds(10));
            window.debugPanel.SpeedSlider.Value = 1.5; // ступень для шагов после позы (см. StopPoseRunwayAsync)
            checks.Assert(keyPoseFired, "поза остановки ставит паузу с откатом перед клавишей",
                "paused=" + window.paused + ", откат=" + window.stopPoseRollback
                + ", начало=" + window.attemptFeature.StopPoseStartClock.ToString("0.000", inv));
            var keyPoseClock = window.attemptFeature.StopPoseStartClock;
            window.SendKey(Key.Space); // клавиша продолжения — тот же путь, что «Продолжить» (S102)
            await Task.Delay(300);
            checks.Assert(Math.Abs(window.media.Position.TotalSeconds - keyPoseClock) <= 0.1,
                "клавиша продолжения после паузы позой откатывает носитель на момент начала позы",
                "pos=" + window.Pos() + "s, начало=" + keyPoseClock.ToString("0.000", inv));
            checks.Assert(window.resumeCountdown && window.countdownRemaining > 0,
                "клавиша продолжения после паузы позой даёт отсчёт «Приготовиться»",
                "осталось=" + window.countdownRemaining.ToString(inv) + "s");
            window.stopPoseDemoFrame = null;
            var keyResumed = await MainWindow.WaitFor(() => !window.paused, TimeSpan.FromSeconds(8));
            checks.Assert(keyResumed, "после отсчёта трек продолжился после клавиши", "paused=" + window.paused);

            // Пауза клавишей без позы: то же меню паузы, но без отметки отката (S103).
            // Точку паузы читаем ПОСЛЕ паузы (T109li): чтение позиции у играющего носителя
            // сразу после продолжения отдаёт устаревший ноль, а свойство позиции догоняет
            // с запозданием даже на паузе, поэтому читаем позицию после стабилизации
            window.SendKey(Key.Space);
            await Task.Delay(300);
            checks.Assert(window.paused && window.pauseMenuOpen && !window.stopPoseRollback,
                "пауза клавишей открывает меню без отметки отката",
                "paused=" + window.paused + ", menu=" + window.pauseMenuOpen + ", откат=" + window.stopPoseRollback);
            // T112y-a2: даже на паузе свойство позиции догоняет с запозданием (прогон 216r:
            // чтение отдало 0.000 при истинных 0.491), поэтому позиция паузы читается после
            // стабилизации: повторные чтения до совпадения двух соседних при значении больше
            // нуля — нулевое чтение стабилизацией не считается (предел 8 с и способ как у
            // соседних ожиданий файла: MainWindow.WaitFor = опрос раз в 100 мс)
            var prevPosRead = double.NaN;
            var pausePosReads = 0;
            var pausePosSettled = await MainWindow.WaitFor(() =>
            {
                var read = window.media.Position.TotalSeconds;
                pausePosReads++;
                var settled = !double.IsNaN(prevPosRead) && Math.Abs(read - prevPosRead) <= 0.001 && read > 0.0;
                prevPosRead = read;
                return settled;
            }, TimeSpan.FromSeconds(8));
            var posBeforeKeyPause = prevPosRead; // стабилизированная позиция паузы (последнее чтение)
            // T112y-a2-b: результат ожидания стабилизации утверждается: без совпадения за
            // предел — отказ с числами (сколько чтений, последнее значение), при нуле в конце
            // предела отказ «позиция на паузе не отстабилизировалась»
            checks.Assert(pausePosSettled,
                prevPosRead > 0.0
                    ? "позиция на паузе стабилизировалась за 8 с"
                    : "позиция на паузе не отстабилизировалась",
                "чтений=" + pausePosReads + ", последнее=" + prevPosRead.ToString("0.000", inv) + "s");
            // T110p3: между чтениями позиции меряем реально прошедшее стенное время. Задержка
            // Task.Delay(50) не ограничивает фактический интервал: очередь диспетчера добавляет
            // ~0,2 с, при скорости 1.5 носитель уходит на 0,3 с и фиксированный допуск 0,2 ловил
            // бы не перемотку, а дрейф (прогон 2026-12-19: интервал 0,234 с, носитель +0,333 с).
            var plainResumeClock = System.Diagnostics.Stopwatch.StartNew();
            var plainResumeButton = MainWindow.FindButtonByText(window.game.PauseMenuRoot!, "Продолжить");
            plainResumeButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Task.Delay(50);
            var plainResumeElapsed = plainResumeClock.Elapsed.TotalSeconds;
            // до клика трек стоит на паузе: ожидаемая позиция = позиция паузы + время после
            // пуска, умноженное на скорость; откат к началу позы (0.000) даёт отклонение в
            // величину всей позиции и проверка его ловит
            var plainResumeExpected = posBeforeKeyPause
                + Math.Max(0.0, plainResumeElapsed - 0.01) * window.speedFactor; // 0,01 с — чтение позиции и клик до пуска
            checks.Assert(Math.Abs(window.media.Position.TotalSeconds - plainResumeExpected) <= 0.15,
                "«Продолжить» без отметки не перематывает",
                "pos=" + window.Pos() + "s, было=" + posBeforeKeyPause.ToString("0.000", inv)
                + ", ждали=" + plainResumeExpected.ToString("0.000", inv)
                + ", прошло=" + plainResumeElapsed.ToString("0.000", inv) + "s");
            var plainResumed = await MainWindow.WaitFor(() => !window.paused, TimeSpan.FromSeconds(8));
            checks.Assert(plainResumed, "продолжение без отката идёт с места паузы", "paused=" + window.paused);

            // Покачивание головой в меню паузы продолжает танец (S76, S148)
            window.SendKey(Key.Space);
            await Task.Delay(300);
            checks.Assert(window.paused && window.pauseMenuOpen, "меню паузы снова открыто",
                "paused=" + window.paused + ", menu=" + window.pauseMenuOpen);
            window.OnGestureShake();
            checks.Assert(!window.paused && !window.pauseMenuOpen, "покачивание в меню паузы продолжает танец (S76)",
                "paused=" + window.paused + ", menu=" + window.pauseMenuOpen);
        }
    }
}
