// Regression/PreGameRecordCardGesturesRegression.cs — сегмент «жесты на карточке записи»
// прогона pregame (К16-j, нарезка водителей регрессий, specs/player/architecture.md):
// покачивание головой на карточке записи возвращает к записям стиля; наведение на «Старт»
// выбирает кнопку и не нажимает её; демо-поза наведения с углами головы видна в журнале;
// удержание курсора на «Старт» нажимает кнопку тем же путём, что кивок; первый «Старт»
// открывает предложение показа и ступень Play; снимок игрового экрана с записью. Код
// перенесён слово в слово (К16, строка T111f8y–T111f8af); обращение к членам окна — через
// window, к журналу проверок — через checks, к проверкам интерфейса — через ui.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>Сегмент «жесты на карточке записи» прогона pregame: шаги 2b, 3, 3b и 3c
    /// (S13, S72, S75, S76, S145, S154, T109o2, T110ai1, T110ah2b, T154a).</summary>
    internal sealed class PreGameRecordCardGesturesRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly PreGameUiChecks ui;
        private readonly CultureInfo inv;

        public PreGameRecordCardGesturesRegression(MainWindow window, RegressionChecks checks, PreGameUiChecks ui, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.ui = ui;
            this.inv = inv;
        }

        /// <param name="gestureActivations">счёт нажатий жестом: его завёл корень, им пользуются
        /// и жесты на экране стиля.</param>
        public async Task Run(List<FrameworkElement> gestureActivations)
        {
            // 2b: покачивание головой на карточке записи: к записям стиля (S145, gesture-menu S76)
            window.DriveGestures(GestureDemo.Stance(), 3);
            window.DriveGestures(GestureDemo.Shake(0.10), 5);
            window.DriveGestures(GestureDemo.Shake(-0.10), 15);
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Records,
                "покачивание на карточке записи возвращает к записям стиля", "screen=" + window.preGame.CurrentScreen);

            window.OpenRecord(window.opts.Seq);
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Record && window.cardSeq == window.opts.Seq, "карточка записи открыта снова",
                "screen=" + window.preGame.CurrentScreen + ", cardSeq=" + window.cardSeq);

            // 3: кивок на «Старт» при выбранном ореоле нажимает кнопку: грузится запись и открывается
            // игровой экран (S75, редакция 2); без кивка наведение кнопку не нажимает
            window.shell.UpdateLayout();
            var startButton = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Старт");
            checks.Assert(startButton != null, "кнопка «Старт» найдена для жеста", "screen=" + window.preGame.CurrentScreen);
            var startNodOk = ui.ZoneNodAim(window.CollectGestureTargets(window.preGame.GestureRoot!), startButton!, "жесты-карточка",
                    out var startAimPoint, out var startZone);
            checks.Assert(startNodOk,
                "зона «Старта» вмещает кивок", "кнопка=Старт, "
                + PreGameUiChecks.NodAimText(startZone, startAimPoint, window.shell.ActualHeight));
            if (!startNodOk)
            {
                return; // отказ помощника — конец шага: прицел NaN не подаётся, зависимые проверки шага не выполняются (T112z-e5-e-b)
            }

            var startPointing = window.GesturePointAt(startAimPoint.X, startAimPoint.Y);
            window.DriveGestures(startPointing, 10);
            gestureActivations.Clear();
            checks.Assert(ReferenceEquals(window.gestures.ActiveElement, startButton) && window.gestures.HasTarget
                    && gestureActivations.Count == 0,
                "наведение на «Старт» выбирает кнопку и не нажимает её",
                "hasTarget=" + window.gestures.HasTarget + ", нажатий=" + gestureActivations.Count.ToString(inv));

            // 3b (T110ai1, S13, только с --journal): демо-поза наведения на «Старт» с углами
            // головы лежит в gestureDemoPose не меньше 1,3 с по системным часам, пока идут
            // тики окна; по журналу, прочитанному в этот момент, — такт sensor с курсором,
            // «цель Старт» и углами лица, строка state hover со значением «Старт» (строка
            // hover появляется на первом же тике после наведения: DriveGestures тики не порождает)
            if (window.opts.Journal)
            {
                var hoverHoldUtc = DateTime.UtcNow;
                window.gestureDemoPose = startPointing.WithHeadAngles(3.0, 4.0);
                var held13 = await MainWindow.WaitFor(
                    () => (DateTime.UtcNow - hoverHoldUtc).TotalSeconds >= 1.3, TimeSpan.FromSeconds(10));
                window.gestureDemoPose = null; // после ожидания поза снята: тики окна жесты дальше не ведут

                // Пока у позы есть углы головы, трекер каждый кадр сбрасывает путь по положению
                // головы (GestureTracker, ветка hasAngles: ResetPointState) — следующий кивок
                // шага 3 идёт сдвигом головы в позе без углов, и первый кадр без углов ставил
                // бы базу уже на опущенную голову: отклонения нет, кивка нет. Десять кадров
                // позы наведения без углов возвращают базу пути на обычную высоту головы,
                // как до шага 3b.
                window.DriveGestures(startPointing, 10);
                var startLabel = ElementLabels.Label(startButton!);
                var sensorHover = false;
                var hoverToStart = false;
                foreach (var raw in MainWindow.ReadJournalLines(window.journal == null ? string.Empty : window.journal.Path))
                {
                    var parsed = JournalLine.Parse(raw);
                    sensorHover |= parsed.Kind == "sensor" && parsed.Details.Contains("курсор")
                        && parsed.Details.Contains("цель " + startLabel)
                        && parsed.Details.Contains("голова: углы лица");
                    hoverToStart |= parsed.Kind == "state" && parsed.What == "hover" && parsed.To == startLabel;
                }

                checks.Assert(held13, "наведение с углами головы продержалось 1,3 с по системным часам",
                    "held=" + held13.ToString(inv));
                checks.Assert(sensorHover, "в такте sensor есть курсор, «цель Старт» и «голова: углы лица»",
                    "sensor=" + sensorHover.ToString(inv));
                checks.Assert(hoverToStart, "есть строка state hover со значением «Старт»",
                    "hover=" + hoverToStart.ToString(inv));
                checks.Say("шаг=3b-журнал наведение=«" + startLabel + "» sensor=" + sensorHover.ToString(inv)
                    + " hover=" + hoverToStart.ToString(inv));
            }

            // 3c (T154a, S154): удержание курсора на «Старт» нажимает кнопку тем же путём,
            // что кивок — в журнале строка ввода hold и activate с суффиксом « [удержание]»
            // (S154, T110ah2b); повторного нажатия без ухода курсора нет (S154). Стойкой
            // перед удержанием сбрасываем недодержанное накопление шагов 3 и 3b
            window.DriveGestures(GestureDemo.Stance(), 3);
            var holdActivationsBefore = gestureActivations.Count;
            for (var ticks = 0; ticks < window.HoldTicks(0.5) && gestureActivations.Count == holdActivationsBefore; ticks += 10)
            {
                window.DriveGestures(startPointing, 10); // наведение и держание; выход сразу после нажатия
            }

            checks.Assert(gestureActivations.Count == holdActivationsBefore + 1
                    && ReferenceEquals(gestureActivations[gestureActivations.Count - 1], startButton),
                "удержание курсора на «Старт» нажимает кнопку тем же путём, что кивок (S154)",
                "нажатий=" + (gestureActivations.Count - holdActivationsBefore).ToString(inv)
                + ", источник=" + window.gestures.LastConfirmSource);
            var holdRecheck = gestureActivations.Count;
            window.DriveGestures(startPointing, 25); // курсор не уходил: меньше нижней границы времени удержания
            checks.Assert(gestureActivations.Count == holdRecheck,
                "повторного нажатия удержанием без ухода курсора нет (S154)",
                "нажатий=" + (gestureActivations.Count - holdRecheck).ToString(inv));
            if (window.opts.Journal)
            {
                var holdStartLabel = ElementLabels.Label(startButton!);
                var holdInput = false;
                var holdActivate = false;
                foreach (var raw in MainWindow.ReadJournalLines(window.journal == null ? string.Empty : window.journal.Path))
                {
                    var parsed = JournalLine.Parse(raw);
                    holdInput |= parsed.Kind == "input" && parsed.What == "hold"
                        && parsed.Details.Contains("удержание курсора: " + holdStartLabel);
                    holdActivate |= parsed.Kind == "input" && parsed.What == "activate"
                        && parsed.Details.Contains("нажатие цели жестом: " + holdStartLabel)
                        && parsed.Details.EndsWith(" [удержание]", StringComparison.Ordinal);
                }

                checks.Assert(holdInput, "в журнале строка ввода hold от удержания «Старта» (S154)", "hold=" + holdInput.ToString(inv));
                checks.Assert(holdActivate, "в журнале activate с суффиксом « [удержание]» (S154, T110ah2b)",
                    "activate=" + holdActivate.ToString(inv));
                checks.Say("шаг=3c-удержание наведение=«" + holdStartLabel + "» hold=" + holdInput.ToString(inv)
                    + " activate=" + holdActivate.ToString(inv));
            }

            // удержание «Старта» уже открыло предложение показа и ступень Play; прежний
            // кивок ниже и его проверки остаются как были: на ступени Play с отсчётом
            // жесты не читаются, кивок ничего не делает (S72)

            window.DriveGestures(MainWindow.WithHeadShift(startPointing, 0.0, -0.10), 3);
            ui.PreviewOfferSeen |= ui.HandlePreviewOffer("первый-старт"); // предложение показа у первого «Старта» запуска (S106, T109o2)
            checks.Assert(ui.PreviewOfferSeen, "первый «Старт» карточки открыл предложение показа",
                "экран=" + window.preGame.CurrentScreen);
            checks.Assert(window.stage == Stage.Play, "кивок на «Старт» открывает игровой экран",
                "stage=" + window.stage + ", screen=" + window.preGame.CurrentScreen);
            var opened = await MainWindow.WaitFor(() => window.carrierState.MediaOk && window.carrierState.VideoOk, TimeSpan.FromSeconds(6));
            checks.Say("шаг=старт-из-карточки stage=" + window.stage + " mediaOk=" + window.carrierState.MediaOk + " videoOk=" + window.carrierState.VideoOk
                + " seq=" + window.opts.Seq + " track=" + ui.Tr());
            checks.Assert(opened, "видео открылось", "mediaOk=" + window.carrierState.MediaOk + ", videoOk=" + window.carrierState.VideoOk);
            checks.Assert(window.stage == Stage.Play, "ступень Play после «Старта»", "stage=" + window.stage);
            checks.Assert(window.opts.Seq == window.cardSeq, "загружена запись карточки", "seq=" + window.opts.Seq + ", cardSeq=" + window.cardSeq);
            checks.Assert(window.track != null, "эталон загружен", "track=" + ui.Tr());
            checks.Assert(window.hudShell.PlayRoot.Visibility == Visibility.Visible, "игровой экран показан", "playRoot=" + window.hudShell.PlayRoot.Visibility);
            checks.Assert(window.preGame.Root.Visibility == Visibility.Collapsed, "экраны до трека скрыты", "Root=" + window.preGame.Root.Visibility);

            // 4: снимок игрового экрана с записью
            window.SavePng(MainWindow.RepoPath("data/preview/trial-regress-pregame.png"));
        }
    }
}
