// Regression/UiRegression.cs — автоматическая проверка ui (RunUiRegression).
// Механический перенос из MainWindow.cs (T111f5a1, specs/player/architecture.md,
// принципы 6 и 11): класс стал partial, члены переехали слово в слово, порядок сохранён.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.View;
using DanceLab.Voice;

namespace DanceLab.Player
{
    internal sealed partial class MainWindow : Window
    {

        /// <summary>
        /// Регрессионный сценарий переключения оформлений (--regress ui, S50-S51, S57), один запуск окна
        /// без сенсора: старт (R с нуля — известное исходное состояние) → скорость 1.5 и «Кадр» x2
        /// слайдерами → F4 включает игру: панели отладки скрыты, полосы HUD и слой показаны, кольцо
        /// камер в меню ракурса, полосы HUD вне жестов (Tag no-gesture, S148), без меню паузы целей
        /// жеста нет, при открытом меню ракурса цели — только кнопки кольца, покачивание закрывает
        /// меню (S94, T108b), HUD отладки и подписи сцены скрыты, ждём первого роста позиции
        /// (предел 8 с) и держим окно 1,2 с от момента роста, скорость, «Кадр» и ракурс сохранены
        /// → снимок игрового оформления data/preview/trial-regress-ui.png, следом разовые
        /// проходы Р1 и Р4 смен ракурса не откатывают позицию (T112y-c)
        /// → T109m: поза остановки (StopPoseDemo.Pose() вместо сенсора) через HoldSec ставит паузу
        /// с меню паузы из четырёх кнопок-целей жеста и отметкой отката, «Продолжить» ставит носитель
        /// на время начала позы (±0,1 с) и идёт отсчёт «Приготовиться», пауза клавишей открывает меню
        /// без отката и «Продолжить» не перематывает, покачивание в меню продолжает танец (S76),
        /// на синтетическом эталонном интервале позы распознавание не срабатывает («Замер по каталогу»)
        /// → T109le3: «◉» во время танца ставит паузу с меню и открывает экран положений (S103),
        /// экраны живут на паузе: поза остановки при открытом экране закрывает экраны и показывает
        /// меню паузы, после экранов продолжение с места паузы (S103)
        /// → T109n: блок ожидания начальной позы идёт на записи без видео и музыки
        /// (gLO_sFM_cAll_d14_mLO1_ch09, T109zg): «Старт» при суррогате сессии (startGateSessionDemo,
        /// кадра нет) открывает ожидание начальной позы (часы трека на нуле, отсчёта нет, «Войдите
        /// в кадр целиком»), стойка StopPoseDemo за 2 секунды не запускает отсчёт, даёт подсказку
        /// по конечностям и оставляет часы на нуле, кадр track.Sample(0), удержанный
        /// время удержания из настроек (T110v, T110ae4; за секунду до него — ещё нет),
        /// запускает отсчёт и пуск с нуля; при --views 2 призрак второго вида показан с кадрами
        /// эталона и проецируется в панель (S133, T109zg); «Сначала» (R) открывает ожидание заново,
        /// «К трекам» выходит из ожидания, повторный «Старт» снова идёт через ожидание
        /// → F4 возвращает отладку: всё на месте (кольцо камер в панели управления на прежнем месте,
        /// 5-й ребёнок), видео идёт дальше, скорость и «Кадр» сохранены. Каждый шаг пишет в лог
        /// data/preview/trial-regress-ui.log позицию, оформление и скорость; утверждения дают PASS/FAIL
        /// в лог и статус. Клавиша F4 идёт по реальному пути обработки окна (RaiseEvent PreviewKeyDown),
        /// слайдеры — программно. Выход: окно закрывается, вердикт — в логе и статусе.
        /// </summary>
        internal async Task RunUiRegression() // internal: WindowStartup (T111f8st4)
        {
            var inv = CultureInfo.InvariantCulture;
            var log = new RegressionLog(RepoPath("data/preview/trial-regress-ui.log"), TimeSpan.FromMinutes(10), () => Environment.Exit(0));
            var failures = new List<string>();
            void Say(string line) => log.Say(line);
            void Assert(bool ok, string name, string detail)
            {
                log.StepName = name;
                Say("ASSERT " + name + ": " + (ok ? "PASS" : "FAIL") + " (" + detail + ")");
                if (!ok)
                {
                    failures.Add(name + " (" + detail + ")");
                }
            }

            // посадка экранов и число целей (T109t5e): помощник pregame с общим журналом,
            // его отказы сливаются в список отказа прогона ui
            var uiRegressionChecks = new RegressionChecks(log, journal: null);
            var uiChecks = new PreGameUiChecks(this, uiRegressionChecks, inv);

            // Время удержания из настроек (реальные секунды, T110ae4) должно уложиться до конца
            // видео: при ступени 1.5 видео 7 с кончается через 4,7 с, распознавание на конце
            // трека сбрасывается (S101) и пауза приходит от конца записи, а не от позы (находка
            // T109li). Перед каждой позой: ступень 1.0 и носитель на targetSec дают запас
            // не меньше 4,5 с; после срабатывания
            // ступень 1.5 возвращают (шаги после позы рассчитаны на неё). Проверки индикатора идут
            // отдельным эпизодом со своей взлётной полосой: записи не хватает на проверки и
            // срабатывание вместе
            async Task StopPoseRunwayAsync(string label, double targetSec)
            {
                debugPanel.SpeedSlider.Value = 1.0;
                media.Position = TimeSpan.FromSeconds(targetSec);
                var rewound = await WaitFor(() => ClockSeconds() <= targetSec + 0.3, TimeSpan.FromSeconds(3));
                Assert(rewound, "носитель на " + targetSec.ToString("0.00", inv) + " с перед " + label,
                    "clock=" + ClockSeconds().ToString("0.000", inv) + "s, paused=" + paused);
            }

            ApplyTuning(TuningSettings.Default); // страховка от грязного демо-файла настроек: прогон начинается с умолчания (T110ae4)
            Say("regress ui: старт (seq=" + opts.Seq + ", no-sensor=" + opts.NoSensor + ")");
            // сценарий написан из отладки (первое F4 включает игру): оформление старта от --ui сбрасывается
            if (settingsState.UiMode != UiMode.Debug)
            {
                SetUiMode(UiMode.Debug);
            }

            try
            {
                // старт: видео, рестарт R, скорость и «Кадр» — сегмент UiStartRegression (T111f8sr)
                var startSegment = new UiStartRegression(this, uiRegressionChecks, inv);
                await startSegment.Run();

                // F4 включает игру, экраны ракурсов на паузе, «Нет» шапки, сохранение и снимок —
                // сегмент UiGameScreensRegression (T111f8sr); сегмент держит диагностику рестарта
                // включённой на всё своё время и снимает её (SW8, T112w-d2)
                var gameScreens = new UiGameScreensRegression(this, uiRegressionChecks, inv);
                restartState.DiagForced = true;
                try
                {
                    await gameScreens.Run();
                }
                finally
                {
                    restartState.DiagForced = false;
                }

                // разовые проходы Р1 и Р4 (T112y-c): постоянная защита дефекта отката позиции
                // при сменах ракурса; регистрация вынесена в UiOpenRaceSinglePassRegression —
                // предел 200 строк кода на этот файл
                await UiOpenRaceSinglePassRegression.RunAfterGameScreens(this, uiRegressionChecks, inv, StopPoseRunwayAsync);

                // поза остановки и пауза: T109le3, T110p, T109m, T109le — сегмент
                // UiStopPosePauseRegression (T111f8sr)
                var stopPosePause = new UiStopPosePauseRegression(this, uiRegressionChecks, inv);
                await stopPosePause.Run(StopPoseRunwayAsync);

                // «Продолжить» с отметкой, покачивание и клавиша после паузы, пауза клавишей,
                // покачивание в меню — сегмент UiPauseContinueRegression (T111f8sr)
                var pauseContinue = new UiPauseContinueRegression(this, uiRegressionChecks, inv);
                await pauseContinue.Run(StopPoseRunwayAsync);

                // Голос числа ракурсов на паузе (S134, T109zc) и эталонный интервал позы
                // («Замер по каталогу») — сегмент UiPauseVoiceViewsRegression (T111f8sr)
                var pauseVoiceViews = new UiPauseVoiceViewsRegression(this, uiRegressionChecks, inv);
                await pauseVoiceViews.Run(StopPoseRunwayAsync);

                // «Сначала» (R) во время отсчёта (T109m5) — сегмент UiCountdownRestartRegression (T111f8sr)
                var countdownRestart = new UiCountdownRestartRegression(this, uiRegressionChecks, inv);
                await countdownRestart.Run(StopPoseRunwayAsync);

                // Ожидание начальной позы (T109n) — сегмент UiStartGateRegression (T111f8sr)
                var startGateSegment = new UiStartGateRegression(this, uiRegressionChecks, inv);
                await startGateSegment.Run();

                // T110y4: итоговая карточка с полосой из двух кнопок внизу (S151, редакция 3):
                // карточка без своих кнопок — «Старт» и «К трекам» стоят в полосе итогов;
                // целей жеста на итогах — две кнопки полосы, жесты и голос работают как на
                // паузе (S151); нижняя полоса HUD на итогах скрыта (правило
                // UpdateBottomVisibility, T110y1b), верхняя видна
                FinishPlayback(); // итог тем же путём, что конец носителя (T20): событие в автомат, шаг Final пишет его строка (C0)
                shell.UpdateLayout();
                Assert(finalShown && game.FinalShown
                        && game.Bottom.Visibility == Visibility.Collapsed
                        && game.Top.Visibility == Visibility.Visible,
                    "итог скрывает нижнюю полосу HUD, верхняя видна",
                    "final=" + finalShown + ", Bottom=" + game.Bottom.Visibility
                    + ", Top=" + game.Top.Visibility);
                var finalStartBand = FindButtonByText(game.FinalBandRoot!, "Старт");
                var finalTracksBand = FindButtonByText(game.FinalBandRoot!, "К трекам");
                Assert(finalStartBand != null && finalTracksBand != null,
                    "итог: «Старт» и «К трекам» найдены в полосе итогов",
                    "старт=" + (finalStartBand != null) + ", к-трекам=" + (finalTracksBand != null));
                var finalBandTargets = CollectPauseGestureTargets(); // реальный путь окна (S151)
                Assert(finalBandTargets.Count == 2,
                    "целей жеста на итогах — две кнопки полосы",
                    "целей=" + finalBandTargets.Count);

                // жестом (S151, T110y4): рука на центр «Старта» полосы итогов и кивок —
                // попытка повторяется, итог скрыт (так же в регрессии pregame жмут кнопку
                // полосы: наведение, пауза на кулдаун покачивания 0,8 с, кивок тремя кадрами)
                var finalAim = GestureAimAt(finalStartBand!);
                var finalPointing = GesturePointAt(finalAim.X, finalAim.Y);
                DriveGestures(finalPointing, 30); // курсор на цели: кулдаун покачивания остыл (24 тика)
                DriveGestures(WithHeadShift(finalPointing, 0.0, -0.10), 3); // кивок тремя кадрами
                shell.UpdateLayout();
                Assert(!finalShown && !game.FinalShown && game.Bottom.Visibility == Visibility.Visible,
                    "кивок на «Старте» полосы итогов повторяет попытку: итог скрыт, нижняя полоса вернулась",
                    "final=" + finalShown + ", Bottom=" + game.Bottom.Visibility);

                // голосом (S151, T110y4): «старт» на итогах повторяет попытку — тот же путь,
                // что кнопка полосы (строка Final | Retry); команда подаётся прямо в маршрутизацию,
                // как в шаге ракурсов выше (модель речи в регрессии не нужна)
                FinishPlayback(); // итог тем же путём, что конец носителя (T20): событие в автомат, шаг Final пишет его строка (C0)
                shell.UpdateLayout();
                Assert(finalShown && game.FinalShown, "итог снова показан для голосового «старта»",
                    "final=" + finalShown);
                OnVoiceCommand(new VoiceCommand("старт", 1.0, 0.0, VoiceAction.Start, null, null));
                shell.UpdateLayout();
                Assert(!finalShown && !game.FinalShown,
                    "голос «старт» на итогах повторяет попытку: итог скрыт",
                    "final=" + finalShown);

                // предложение показа и режим показа: T109o2 — сегмент UiPreviewOfferRegression (T111f8sr)
                var previewOffer = new UiPreviewOfferRegression(this, uiRegressionChecks, uiChecks, inv);
                await previewOffer.Run();

                // экран «Настройки»: T156 — сегмент UiSettingsRegression (T111f8sr)
                var settingsScreen = new UiSettingsRegression(this, uiRegressionChecks, inv);
                settingsScreen.Run();

                // F4 возвращает отладку
                var p1 = media.Position.TotalSeconds;
                SendKey(Key.F4);
                await Task.Delay(300);
                Say("шаг=F4-отладка uiMode=" + settingsState.UiMode + " pos=" + Pos() + "s paused=" + paused);
                Assert(settingsState.UiMode == UiMode.Debug, "F4 возвращает отладку", "uiMode=" + settingsState.UiMode);
                Assert(debugPanel.Bars.Visibility == Visibility.Visible, "панели отладки показаны", "bars=" + debugPanel.Bars.Visibility);
                Assert(game.Top.Visibility == Visibility.Collapsed, "полоса HUD сверху скрыта", "Top=" + game.Top.Visibility);
                Assert(game.Bottom.Visibility == Visibility.Collapsed, "полоса HUD снизу скрыта", "Bottom=" + game.Bottom.Visibility);
                Assert(game.Overlay.Visibility == Visibility.Collapsed, "слой оверлеев скрыт", "Overlay=" + game.Overlay.Visibility);
                Assert(angleRing.Parent == debugPanel.Controls,
                    "кольцо камер в панели управления отладки (T109le: из игры не уходит)",
                    "parent=" + (angleRing.Parent?.GetType().Name ?? "null"));
                Assert(hudPlate.Visibility == Visibility.Visible, "HUD отладки показан", "hudPlate=" + hudPlate.Visibility);
                Assert(ghost.ShowLabels == true, "подписи сцены показаны", "ShowLabels=" + ghost.ShowLabels);
                Assert(!paused, "видео не на паузе", "paused=" + paused);

                // видео идёт дальше, скорость и «Кадр» сохранены
                await Task.Delay(1000);
                Say("шаг=отладка-1с pos=" + Pos() + "s speedFactor=" + speedFactor.ToString("0.0", inv));
                Assert(media.Position.TotalSeconds > p1, "видео идёт дальше после возврата", "pos=" + Pos() + "s, p1=" + p1.ToString("0.000", inv));
                Assert(speedFactor == 1.5, "скорость 1.5 сохранена в отладке", "speedFactor=" + speedFactor.ToString("0.0", inv));
                Assert(Math.Round(debugPanel.ZoomSlider.Value, 1) == 2.0, "«Кадр» 2.0 сохранён в отладке", "zoom=" + Math.Round(debugPanel.ZoomSlider.Value, 1).ToString("0.0", inv));
            }
            catch (Exception ex)
            {
                Say("ASSERT сценарий упал: FAIL (" + ex.GetType().Name + ": " + ex.Message + ")");
                failures.Add("исключение: " + ex.GetType().Name + ": " + ex.Message);
            }

            // проверка «переходы без расхождений» (T111f2b3): с журналом — в нём нет строки
            // flow, в подробностях которой есть «окно осталось» (детектор ошибки таблицы,
            // правило «Временная линза» спеки architecture); без журнала нечего проверять
            if (opts.Journal)
            {
                var flowLines = ReadJournalLines(journal == null ? string.Empty : journal.Path);
                var flowTotal = 0;
                var flowMismatch = 0;
                foreach (var raw in flowLines)
                {
                    var parsed = JournalLine.Parse(raw);
                    if (parsed.Kind != "flow")
                    {
                        continue;
                    }

                    flowTotal++;
                    if (parsed.Details.Contains("окно осталось"))
                    {
                        flowMismatch++;
                    }
                }

                Assert(flowMismatch == 0, "переходы без расхождений",
                    "строк flow=" + flowTotal.ToString(inv) + ", с «окно осталось»=" + flowMismatch.ToString(inv));
            }

            ApplyTuning(TuningSettings.Default); // демо-файл настроек возвращён к умолчанию (T110ae4)

            // SW8 (T112w-d): диагностические строки рестарта, накопленные за прогон ui, —
            // в журнал набора по образцу MusicSpeedGuardRegression.cs:37-42
            Say("диаг-рестарт: строки канала RestartDiag за прогон ui:");
            foreach (var line in restartState.DiagLines)
            {
                Say(line);
            }

            restartState.DiagLines.Clear();
            failures.AddRange(uiRegressionChecks.Failures); // отказы сегментов UiStartRegression и UiGameScreensRegression (T111f8sr)
            uiRegressionChecks.Failures.Clear();
            log.Dispose();
            Say("RESULT: " + (failures.Count == 0 ? "PASS" : "FAIL: " + string.Join("; ", failures)));
            SetStatus(failures.Count == 0
                ? "Регресс ui: PASS."
                : "Регресс ui: FAIL — " + failures[0]);
            Close();
        }
    }
}
