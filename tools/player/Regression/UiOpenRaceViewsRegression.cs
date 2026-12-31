// Regression/UiOpenRaceViewsRegression.cs — сегмент Р3 «число видов два-один-два» прогона
// stress (T112y-a, specs/player/arch-critic-t109-change.md): в каждом повторе два прохода.
// Проход «два-один-два»: SetViewCount(2), SetViewCount(1), SetViewCount(2) подряд при идущем
// треке (вызовы по образцу MediaRegression.cs:176 и UiPauseVoiceViewsRegression.cs:71), после
// каждого шага ожидание факта; закрытое состояние второго носителя читается обоими членами,
// как у соседа MediaRegression.cs:182: carrierState.Media2Ok ложь и media2.Source == null
// (ревью T112y-a, замечание 2). Проход «быстрое открытие-закрытие второго вида» (ревью
// T112y-a, замечание 1): при идущем треке и одном виде SetViewCount(2) и сразу, в том же
// обороте диспетчера, SetViewCount(1); затем факт роста основного носителя не меньше 0.2 с
// за окно контроля и два чтения закрытого состояния: сразу после факта и в конце окна
// контроля 1.5 с (ревью T112y-a-b, замечание 4): отложенное устаревшее Media2Opened,
// открытое уже после закрытия (CarrierEvents.cs:138-155 без проверки поколения), проявилось
// бы как Media2Ok истина при одном виде. Закрытие синхронное (SecondViewController.cs:
// 273-277). Ожидания факты (MediaPositionWait.Until, PollWait для фактов второго носителя —
// как в соседних сегментах), без фиксированных пауз; перед каждым повтором посадка на полосу
// seek без паузы (по образцу StopPoseRunwayAsync), чтобы цикл не упирался в конец записи
// (T109li).
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace DanceLab.Player
{
    /// <summary>Сегмент Р3 «число видов два-один-два» прогона stress (T112y-a): цикл
    /// 10 повторов, каждый повтор — посадка на полосу и два прохода: «два-один-два»
    /// (второй вид открыт только при двух видах) и «быстрое открытие-закрытие второго
    /// вида» (второй носитель закрыт при одном виде, основной носитель растёт); в конце
    /// число видов возвращается к исходному.</summary>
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

        // число видов, открытость второго носителя и его источник одним чтением (те же члены,
        // что читают соседи: viewsFeature.ViewCount, carrierState.Media2Ok, media2.Source)
        private (int Vc, bool Ok, Uri? Src) View2State()
        {
            return (window.viewsFeature.ViewCount, window.carrierState.Media2Ok, window.media2.Source);
        }

        private string Mark((int Vc, bool Ok, Uri? Src) state)
        {
            return state.Vc.ToString(inv) + "/" + (state.Ok ? "да" : "нет") + "/" + (state.Src == null ? "нет" : "есть");
        }

        // слив строк диагностики продукта в журнал рядом со своим повтором (ревью T112y-a, замечание 4)
        private void FlushDiagLines()
        {
            foreach (var line in window.restartState.DiagLines)
            {
                checks.Say(line);
            }

            window.restartState.DiagLines.Clear();
        }

        public async Task Run(Func<string, Task<bool>> EnsurePlayingAsync, Func<string, double, Task<bool>> StopPoseRunwayAsync)
        {
            const string checkName = "число видов два-один-два: второй вид открыт только при двух видах";
            const string quickName = "быстрое открытие-закрытие второго вида: второй носитель закрыт при одном виде";
            const string lateName = "запоздалое открытие второго вида: второй носитель открыт при одном виде";
            var viewsBefore = window.viewsFeature.ViewCount;
            var failedRepeats = 0;
            var lastRepeatFailed = false; // отказ последнего повтора: чтение в конце сегмента относит свой отказ к нему
            for (var n = 1; n <= 10; n++)
            {
                var failed = false; // повтор отказал, если отказала хотя бы одна его проверка (ревью T112y-a-b, замечание 2)
                var playing = await EnsurePlayingAsync("Р3 проход " + n.ToString(inv) + ": возвращение в идущее состояние");
                if (!playing)
                {
                    failed = true; // отказ возвращения — отказ повтора (ревью T112y-a, заметка 4)
                }

                var landed = await StopPoseRunwayAsync("смена числа видов (Р3)", 0.5);
                if (!landed)
                {
                    failed = true; // отказ посадки — отказ повтора (ревью T112y-a-c, замечание 2)
                }

                var posBefore = window.media.Position.TotalSeconds;

                // чтение без ожидания перед началом прохода: запоздалое устаревшее Media2Opened,
                // пришедшее позже окна контроля 1,5 с, видно здесь и не затирается следующим
                // SetViewCount(2) (ревью T112y-a-c, замечание 1); отказ относит к текущему повтору
                var stateCarry = View2State();
                if (stateCarry.Vc == 1 && (stateCarry.Ok || stateCarry.Src != null))
                {
                    failed = true;
                    checks.Assert(false, lateName,
                        "проход " + n.ToString(inv) + " из 10: число видов 1, второй носитель "
                        + (stateCarry.Ok ? "открыт" : "закрыт")
                        + ", источник " + (stateCarry.Src == null ? "пуст" : "непуст"));
                }

                // проход «два-один-два»
                window.SetViewCount(2);
                var opened = await MainWindow.WaitFor(() => window.viewsFeature.ViewCount == 2 && window.carrierState.Media2Ok, TimeSpan.FromSeconds(15));
                var stateA = View2State();
                window.SetViewCount(1); // второй носитель закрывается синхронно (SecondViewController.cs:273-277)
                var closed = await MainWindow.WaitFor(() => window.viewsFeature.ViewCount == 1
                    && !window.carrierState.Media2Ok && window.media2.Source == null, TimeSpan.FromSeconds(8));
                var stateB = View2State();
                window.SetViewCount(2);
                var reopened = await MainWindow.WaitFor(() => window.viewsFeature.ViewCount == 2 && window.carrierState.Media2Ok, TimeSpan.FromSeconds(15));
                var stateC = View2State();
                var growth = await MediaPositionWait.Until(window, MediaPositionFactKind.FirstGrowth, 0.0, TimeSpan.FromSeconds(8));
                var stateEnd = View2State();
                var posAfter = window.media.Position.TotalSeconds;
                var ok = opened && closed && reopened
                    && stateA.Vc == 2 && stateA.Ok && stateB.Vc == 1 && !stateB.Ok && stateB.Src == null
                    && stateC.Vc == 2 && stateC.Ok && stateEnd.Vc == 2 && stateEnd.Ok
                    && growth.Achieved && window.carrierState.MediaOk;
                if (!ok)
                {
                    failed = true;
                }

                var growthReason = growth.Achieved
                    ? string.Empty
                    : ", роста нет: макс=" + growth.PrevPosition.ToString("0.000", inv) + "s, pos=" + growth.Position.ToString("0.000", inv) + "s";
                checks.Assert(ok, checkName,
                    "проход " + n.ToString(inv) + " из 10 (два-один-два): " + Mark(stateA) + " → " + Mark(stateB)
                    + " → " + Mark(stateC) + ", в конце " + Mark(stateEnd)
                    + ", до=" + posBefore.ToString("0.000", inv) + "s, после=" + posAfter.ToString("0.000", inv)
                    + "s, прирост=" + (posAfter - posBefore).ToString("0.000", inv)
                    + "s, mediaOk=" + window.carrierState.MediaOk + ", paused=" + window.paused + growthReason);

                // проход «быстрое открытие-закрытие второго вида»: трек идёт, число видов один
                // (после прохода выше их два: закрываем и ждём факт закрытия обоими членами)
                window.SetViewCount(1);
                var closedBefore = await MainWindow.WaitFor(() => window.viewsFeature.ViewCount == 1
                    && !window.carrierState.Media2Ok && window.media2.Source == null, TimeSpan.FromSeconds(8));
                var posQuick = window.media.Position.TotalSeconds;
                window.SetViewCount(2); // обе смены в одном обороте диспетчера, без ожидания между ними (T112y)
                window.SetViewCount(1);
                var quickDeadline = DateTime.UtcNow + TimeSpan.FromSeconds(1.5); // окно контроля прохода
                var growthQuick = await MediaPositionWait.Until(window, MediaPositionFactKind.Threshold,
                    posQuick + 0.2, TimeSpan.FromSeconds(1.5), () => !window.paused);
                var stateQuick = View2State(); // первое чтение сразу после факта: раннее запоздалое открытие видно здесь
                var posQuickAfter = window.media.Position.TotalSeconds;
                // второе чтение в конце окна контроля 1.5 с: запоздалое устаревшее Media2Opened
                // может прийти позже факта (ревью T112y-a-b, замечание 4); отказ, если нарушено
                // хотя бы одно из двух чтений
                await MainWindow.WaitFor(() => DateTime.UtcNow >= quickDeadline, TimeSpan.FromSeconds(3));
                var stateQuickLate = View2State();
                var posQuickLate = window.media.Position.TotalSeconds;
                var okQuick = closedBefore && growthQuick.Achieved
                    && stateQuick.Vc == 1 && !stateQuick.Ok && stateQuick.Src == null
                    && stateQuickLate.Vc == 1 && !stateQuickLate.Ok && stateQuickLate.Src == null
                    && window.carrierState.MediaOk;
                if (!okQuick)
                {
                    failed = true;
                }

                var quickReason = string.Empty;
                if (!growthQuick.Achieved)
                {
                    quickReason = growthQuick.RolledBack
                        ? ", откат: макс=" + growthQuick.PrevPosition.ToString("0.000", inv) + "s, pos=" + growthQuick.Position.ToString("0.000", inv) + "s"
                        : (growthQuick.PausedAgain ? ", повторная пауза" : ", порог не достигнут")
                            + ": макс=" + growthQuick.PrevPosition.ToString("0.000", inv) + "s, pos=" + growthQuick.Position.ToString("0.000", inv) + "s";
                }
                else if (!closedBefore || stateQuick.Ok || stateQuick.Src != null
                    || stateQuickLate.Ok || stateQuickLate.Src != null)
                {
                    quickReason = ", второй носитель не закрыт: виды/открыт/источник="
                        + Mark(stateQuick) + " → " + Mark(stateQuickLate);
                }

                checks.Assert(okQuick, quickName,
                    "проход " + n.ToString(inv) + " из 10 (быстрое открытие-закрытие): виды/открыт/источник=" + Mark(stateQuick)
                    + " (до=" + posQuick.ToString("0.000", inv) + "s, после=" + posQuickAfter.ToString("0.000", inv)
                    + "s) → " + Mark(stateQuickLate)
                    + " (в-конце-окна=" + posQuickLate.ToString("0.000", inv) + "s)"
                    + ", прирост=" + (posQuickAfter - posQuick).ToString("0.000", inv)
                    + "s, mediaOk=" + window.carrierState.MediaOk + ", paused=" + window.paused + quickReason);
                FlushDiagLines();
                lastRepeatFailed = failed;
                if (failed)
                {
                    failedRepeats++;
                }
            }

            // чтение без ожидания в конце сегмента: открытие, пришедшее позже окна контроля
            // уже после последнего повтора, относится к последнему повтору (ревью T112y-a-c, замечание 1)
            var stateFinal = View2State();
            if (stateFinal.Vc == 1 && (stateFinal.Ok || stateFinal.Src != null))
            {
                checks.Assert(false, lateName,
                    "проход 10 из 10 (конец сегмента): число видов 1, второй носитель "
                    + (stateFinal.Ok ? "открыт" : "закрыт")
                    + ", источник " + (stateFinal.Src == null ? "пуст" : "непуст"));
                if (!lastRepeatFailed)
                {
                    failedRepeats++; // повтор считается отказавшим один раз (ревью T112y-a-b, замечание 2)
                }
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

            checks.Say("сегмент число видов два-один-два: повторов 10, отказавших повторов " + failedRepeats.ToString(inv));
        }
    }
}
