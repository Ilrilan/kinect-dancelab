// Regression/UiPauseVoiceViewsRegression.cs — сегменты «голос числа ракурсов на паузе»
// и «эталонный интервал позы» прогона ui (T111f8sr, нарезка сценария прогона ui на
// сегменты, specs/player/trial-architecture.md): «один ракурс» и «два ракурса» голосом
// на паузе идут тем же путём OnVoiceCommand, что кнопки экрана «Ракурсы эталона»
// (S134, T109zc, S131, S136); на эталонном интервале позы («Замер по каталогу»)
// распознавание не срабатывает. Код перенесён слово в слово из UiRegression.cs
// (T111f5a1); обращение к членам окна — через window, к журналу проверок — через
// checks, к статическим помощникам окна — через MainWindow.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using DanceLab.Core.Canonical;
using DanceLab.Core.Profiles;
using DanceLab.Voice;

namespace PlayerTrial
{
    /// <summary>Сегменты «голос числа ракурсов на паузе» (S134, T109zc) и
    /// «эталонный интервал позы» («Замер по каталогу») прогона ui.</summary>
    internal sealed class UiPauseVoiceViewsRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public UiPauseVoiceViewsRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        // посадка носителя перед позой (ступень 1.0 и носитель на targetSec, T110ae4) — локальная
        // функция корня прогона, её зовут и остаток: приходит делегатом параметром Run
        public async Task Run(Func<string, double, Task> StopPoseRunwayAsync)
        {
            // Голос числа ракурсов на паузе (S134, T109zc): «один ракурс» и «два ракурса» идут
            // тем же путём OnVoiceCommand, что кнопки экрана «Ракурсы эталона» на карточке;
            // настройка сохраняется сразу (в регрессиях демонстрационный файл
            // data/preview/appearance-demo.json, рабочий appearance.json не пишется), панель и
            // носитель второго вида закрываются и открываются (S131, S136)
            var viewsCountBeforeUi = window.viewsFeature.ViewCount;
            window.SendKey(Key.Space);
            await Task.Delay(300);
            checks.Assert(window.paused && window.pauseMenuOpen, "пауза перед голосом числа ракурсов",
                "paused=" + window.paused + ", menu=" + window.pauseMenuOpen);
            window.OnVoiceCommand(new VoiceCommand("один ракурс", 1.0, 0.0, VoiceAction.ViewsOne, null, null));
            await Task.Delay(300);
            var voiceOneSaved = AppearanceStore.Load(window.settingsState.AppearancePath);
            checks.Assert(window.viewsFeature.ViewCount == 1 && voiceOneSaved.ViewCount == 1
                && window.secondViewPanel.Visibility == Visibility.Collapsed
                && window.carrierState.CurrentVideoFile2 == null && window.media2.Source == null,
                "голос «один ракурс» на паузе прячет второй вид (S136) и сохраняет настройку",
                "viewCount=" + window.viewsFeature.ViewCount.ToString(inv) + ", файл=" + voiceOneSaved.ViewCount.ToString(inv)
                + ", панель=" + window.secondViewPanel.Visibility
                + ", source=" + (window.media2.Source == null ? "нет" : "есть"));
            window.OnVoiceCommand(new VoiceCommand("два ракурса", 1.0, 0.0, VoiceAction.ViewsTwo, null, null));
            await Task.Delay(300);
            var voiceTwoSaved = AppearanceStore.Load(window.settingsState.AppearancePath);
            var voiceTwoOpened = await MainWindow.WaitFor(() => window.viewsFeature.ViewCount == 2 && window.carrierState.Media2Ok, TimeSpan.FromSeconds(15));
            checks.Assert(window.viewsFeature.ViewCount == 2 && voiceTwoSaved.ViewCount == 2
                && window.secondViewPanel.Visibility == Visibility.Visible && voiceTwoOpened,
                "голос «два ракурса» на паузе показывает второй вид с носителем (S131) и сохраняет настройку",
                "viewCount=" + window.viewsFeature.ViewCount.ToString(inv) + ", файл=" + voiceTwoSaved.ViewCount.ToString(inv)
                + ", панель=" + window.secondViewPanel.Visibility + ", media2Ok=" + window.carrierState.Media2Ok);
            if (viewsCountBeforeUi == 1)
            {
                window.SetViewsCount(1); // шаги ниже рассчитаны на исходное число видов
                await Task.Delay(300);
            }

            checks.Assert(window.viewsFeature.ViewCount == viewsCountBeforeUi, "число видов возвращено к исходному",
                "viewCount=" + window.viewsFeature.ViewCount.ToString(inv) + ", было=" + viewsCountBeforeUi.ToString(inv));
            // демонстрационный файл настройки оставляем с одним ракурсом: известное исходное
            // состояние для следующих регрессий (pregame и catalog идут без --views и читают файл)
            AppearanceStore.Save(window.settingsState.AppearancePath, new AppearanceSettings(1, window.viewsFeature.SecondViewCamera));
            window.SendKey(Key.Space); // продолжить после проверки: трек идёт, как до раздела
            var voiceResumed = await MainWindow.WaitFor(() => !window.paused && !window.pauseMenuOpen, TimeSpan.FromSeconds(8));
            checks.Assert(voiceResumed, "после голоса числа ракурсов танец продолжился",
                "paused=" + window.paused + ", menu=" + window.pauseMenuOpen);

            // Эталонный интервал позы (контракт «Замер по каталогу», trial-dance-flow.md): на
            // отрезке, где позу держит сам эталон, распознавание не срабатывает. Интервалы записи
            // подменяются синтетическим (у записи регрессии их нет — T109l) вокруг текущих часов.
            // Задержка 5,5 с требует идущего носителя: ступень 1.0 и носитель с нуля дают 7 с
            // (при 1.5 видео кончается через 4,7 с и пауза приходит от конца записи, находка T109li);
            // интервалы задаются ПОСЛЕ смены скорости: смена скорости пересчитывает интервалы записи
            await StopPoseRunwayAsync("эталонным интервалом позы", 0.0);
            window.stopPoseIntervals = new List<(double FromSec, double ToSec)> { (0.0, window.ClockSeconds() + 30.0) };
            window.stopPoseDemoFrame = StopPoseDemo.Pose();
            await Task.Delay((int)Math.Ceiling((window.settingsState.Tuning.HoldSec + 1.5) * 1000.0)); // дольше HoldSec из настроек
            checks.Say("шаг=эталонный-интервал clock=" + window.Pos() + "s paused=" + window.paused);
            checks.Assert(!window.paused && !window.pauseMenuOpen,
                "на эталонном интервале позы распознавание не срабатывает",
                "paused=" + window.paused + ", menu=" + window.pauseMenuOpen + ", clock=" + window.Pos() + "s");
            window.stopPoseDemoFrame = null;
            window.ResetStopPoseTrackers();
            window.debugPanel.SpeedSlider.Value = 1.5; // ступень для шагов после позы (см. StopPoseRunwayAsync)
            window.RecomputeStopPoseIntervals(); // вернуть интервалы записи
            checks.Assert(window.stopPoseIntervals.Count == 0,
                "интервалы записи восстановлены",
                "интервалов=" + window.stopPoseIntervals.Count.ToString(inv));
        }
    }
}
