// Regression/UiOpenRaceViewsRegression.cs — сегмент Р3 «число видов два-один-два» прогона
// stress (T112y-a, specs/player/arch-critic-t109-change.md): SetViewCount(2), SetViewCount(1),
// SetViewCount(2) подряд при идущем треке (вызовы по образцу MediaRegression.cs:176 и
// UiPauseVoiceViewsRegression.cs:71), после каждого шага ожидание факта. Проверка: носитель
// второго вида открыт тогда и только тогда, когда число видов равно двум (состояние второго
// вида читается как у соседних сегментов: carrierState.Media2Ok, media2.Source), основной
// носитель растёт (факт первого роста). Гонка (факты-t112y, окно 2): Media2Opened не
// проверяет поколение и может открыть уже закрытый носитель второго вида после
// SetViewCount(1) (SecondViewController.cs:273-277, CarrierEvents.cs:138-155); отложенное
// устаревшее открытие читается повторным чтением состояния после факта роста. Ожидания
// факты (MediaPositionWait.Until, PollWait для фактов второго носителя — как в соседних
// сегментах), без фиксированных пауз; перед каждым повтором посадка на полосу seek без
// паузы (по образцу StopPoseRunwayAsync), чтобы цикл не упирался в конец записи (T109li).
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace DanceLab.Player
{
    /// <summary>Сегмент Р3 «число видов два-один-два» прогона stress (T112y-a): цикл
    /// 10 повторов, каждый повтор — посадка на полосу, число видов два-один-два с фактом
    /// после каждого шага, второй вид открыт только при двух видах, основной носитель растёт;
    /// в конце число видов возвращается к исходному.</summary>
    internal sealed class UiOpenRaceViewsRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public UiOpenRaceViewsRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        // число видов и открытость второго носителя одним чтением (как читают соседние
        // сегменты: viewsFeature.ViewCount, carrierState.Media2Ok)
        private (int Vc, bool Ok) View2State() => (window.viewsFeature.ViewCount, window.carrierState.Media2Ok);

        private string Mark((int Vc, bool Ok) state)
        {
            return state.Vc.ToString(inv) + "/" + (state.Ok ? "да" : "нет");
        }

        public async Task Run(Func<string, Task> EnsurePlayingAsync, Func<string, double, Task> StopPoseRunwayAsync)
        {
            const string checkName = "число видов два-один-два: второй вид открыт только при двух видах";
            var viewsBefore = window.viewsFeature.ViewCount;
            var failures = 0;
            for (var n = 1; n <= 10; n++)
            {
                await EnsurePlayingAsync("Р3 проход " + n.ToString(inv) + ": возвращение в идущее состояние");
                await StopPoseRunwayAsync("смена числа видов (Р3)", 0.5);
                var posBefore = window.media.Position.TotalSeconds;
                window.SetViewCount(2);
                var opened = await MainWindow.WaitFor(() => window.viewsFeature.ViewCount == 2 && window.carrierState.Media2Ok, TimeSpan.FromSeconds(15));
                var stateA = View2State();
                window.SetViewCount(1); // второй носитель закрывается (SecondViewController.cs:273-277)
                var closed = await MainWindow.WaitFor(() => window.viewsFeature.ViewCount == 1 && !window.carrierState.Media2Ok, TimeSpan.FromSeconds(8));
                var stateB = View2State();
                window.SetViewCount(2);
                var reopened = await MainWindow.WaitFor(() => window.viewsFeature.ViewCount == 2 && window.carrierState.Media2Ok, TimeSpan.FromSeconds(15));
                var stateC = View2State();
                var growth = await MediaPositionWait.Until(window, MediaPositionFactKind.FirstGrowth, 0.0, TimeSpan.FromSeconds(8));
                var stateEnd = View2State(); // отложенное устаревшее Media2Opened проявилось бы здесь (T112y)
                var posAfter = window.media.Position.TotalSeconds;
                var ok = opened && closed && reopened
                    && stateA.Vc == 2 && stateA.Ok && stateB.Vc == 1 && !stateB.Ok
                    && stateC.Vc == 2 && stateC.Ok && stateEnd.Vc == 2 && stateEnd.Ok
                    && growth.Achieved && window.carrierState.MediaOk;
                if (!ok)
                {
                    failures++;
                }

                var growthReason = growth.Achieved
                    ? string.Empty
                    : ", роста нет: макс=" + growth.PrevPosition.ToString("0.000", inv) + "s, pos=" + growth.Position.ToString("0.000", inv) + "s";
                checks.Assert(ok, checkName,
                    "проход " + n.ToString(inv) + " из 10: " + Mark(stateA) + " → " + Mark(stateB) + " → " + Mark(stateC)
                    + ", в конце " + Mark(stateEnd)
                    + ", файл2=" + (window.media2.Source == null ? "нет" : "есть")
                    + ", до=" + posBefore.ToString("0.000", inv) + "s, после=" + posAfter.ToString("0.000", inv)
                    + "s, прирост=" + (posAfter - posBefore).ToString("0.000", inv)
                    + "s, mediaOk=" + window.carrierState.MediaOk + ", paused=" + window.paused + growthReason);
            }

            // возврат числа видов к исходному (образец UiPauseVoiceViewsRegression.cs:71)
            if (window.viewsFeature.ViewCount != viewsBefore)
            {
                window.SetViewsCount(viewsBefore);
                if (viewsBefore == 2)
                {
                    await MainWindow.WaitFor(() => window.carrierState.Media2Ok, TimeSpan.FromSeconds(15));
                }
            }

            checks.Say("сегмент число видов два-один-два: повторов 10, отказов " + failures.ToString(inv));
        }
    }
}
