// Regression/UiRegression.cs — автоматическая проверка ui (RunUiRegression).
// Механический перенос из MainWindow.cs (T111f5a1, specs/player/trial-architecture.md,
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
using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window
    {

        /// <summary>
        /// Регрессионный сценарий переключения оформлений (--regress ui, S50-S51, S57), один запуск окна
        /// без сенсора: старт (R с нуля — известное исходное состояние) → скорость 1.5 и «Кадр» x2
        /// слайдерами → F4 включает игру: панели отладки скрыты, полосы HUD и слой показаны, кольцо
        /// камер в меню ракурса, полосы HUD вне жестов (Tag no-gesture, S148), без меню паузы целей
        /// жеста нет, при открытом меню ракурса цели — только кнопки кольца, покачивание закрывает
        /// меню (S94, T108b), HUD отладки и подписи сцены скрыты, за 1.2 с видео прошло дальше,
        /// скорость, «Кадр» и ракурс сохранены → снимок игрового оформления data/preview/trial-regress-ui.png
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
        private async Task RunUiRegression()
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
            void AssertScreenFits(string label, int? expectedTargets = null)
            {
                uiChecks.AssertScreenFits(label, expectedTargets: expectedTargets);
                failures.AddRange(uiRegressionChecks.Failures);
                uiRegressionChecks.Failures.Clear();
            }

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
                speedSlider.Value = 1.0;
                media.Position = TimeSpan.FromSeconds(targetSec);
                var rewound = await WaitFor(() => ClockSeconds() <= targetSec + 0.3, TimeSpan.FromSeconds(3));
                Assert(rewound, "носитель на " + targetSec.ToString("0.00", inv) + " с перед " + label,
                    "clock=" + ClockSeconds().ToString("0.000", inv) + "s, paused=" + paused);
            }

            ApplyTuning(TuningSettings.Default); // страховка от грязного демо-файла настроек: прогон начинается с умолчания (T110ae4)
            Say("regress ui: старт (seq=" + opts.Seq + ", no-sensor=" + opts.NoSensor + ")");
            // сценарий написан из отладки (первое F4 включает игру): оформление старта от --ui сбрасывается
            if (uiMode != UiMode.Debug)
            {
                SetUiMode(UiMode.Debug);
            }

            try
            {
                // старт: открыть видео и рестарт с нуля — известное исходное состояние (позиция 0, идёт)
                var opened = await WaitFor(() => mediaOk, TimeSpan.FromSeconds(15));
                Assert(opened, "видео открылось", opened ? "mediaOk=True, duration=" + Dur() : "таймаут 15 с, mediaOk=False");
                if (viewCount == 2)
                {
                    // два ракурса (T109zb): носитель второго вида открыт до шагов отката и отсчёта
                    var openedUi2 = await WaitFor(() => media2Ok, TimeSpan.FromSeconds(15));
                    Assert(openedUi2, "второй носитель открылся (--views 2)", openedUi2
                        ? "media2Ok=True, файл=" + Path.GetFileName(currentVideoFile2 ?? string.Empty)
                        : "таймаут 15 с, media2Ok=False, source=" + media2.Source);
                }

                SendKey(Key.R);
                await Task.Delay(300);
                Say("шаг=старт(R) pos=" + Pos() + "s paused=" + paused
                    + (viewCount == 2 && media2Ok ? " pos2=" + media2.Position.TotalSeconds.ToString("0.000", inv) : string.Empty));
                Assert(media.Position.TotalSeconds < 1.0, "после старт-R позиция<1с", "pos=" + Pos() + "s");

                // скорость 1.5 и «Кадр» x2 слайдерами
                speedSlider.Value = 1.5;
                zoomSlider.Value = 2.0;
                await Task.Delay(300);
                Say("шаг=скорость1.5-кадр2.0 speedFactor=" + speedFactor.ToString("0.0", inv)
                    + " zoom=" + Math.Round(zoomSlider.Value, 1).ToString("0.0", inv));
                Assert(speedFactor == 1.5, "скорость 1.5 задана слайдером", "speedFactor=" + speedFactor.ToString("0.0", inv));
                Assert(Math.Round(zoomSlider.Value, 1) == 2.0, "«Кадр» 2.0 задан слайдером", "zoom=" + Math.Round(zoomSlider.Value, 1).ToString("0.0", inv));

                // F4 включает игру (по реальному пути обработки окна)
                var cam = currentCamera;
                var p0 = media.Position.TotalSeconds;
                SendKey(Key.F4);
                await Task.Delay(300);
                Say("шаг=F4-игра uiMode=" + uiMode + " pos=" + Pos() + "s paused=" + paused);
                Assert(uiMode == UiMode.Game, "F4 включает игру", "uiMode=" + uiMode);
                Assert(bars.Visibility == Visibility.Collapsed, "панели отладки скрыты", "bars=" + bars.Visibility);
                Assert(game.Top.Visibility == Visibility.Visible, "полоса HUD сверху показана", "Top=" + game.Top.Visibility);
                Assert(game.Bottom.Visibility == Visibility.Visible, "полоса HUD снизу показана", "Bottom=" + game.Bottom.Visibility);
                Assert(game.Overlay.Visibility == Visibility.Visible, "слой оверлеев показан", "Overlay=" + game.Overlay.Visibility);
                Assert(angleRing.Parent == controls,
                    "кольцо камер осталось в панели отладки (T109le: в игре — экраны крупных кнопок)",
                    "parent=" + (angleRing.Parent?.GetType().Name ?? "null"));

                // Полосы HUD вне жестов (S148 trial-layout-gesture.md, T109m): цели паузы — только
                // кнопки меню паузы и открытых экранов ракурсов; у записи регрессии все девять
                // файлов камер есть (data/aist/video/10M, gLO_sBM_d14_mLO5_ch01)
                Assert((game.Top.Tag as string) == "no-gesture",
                    "верхняя полоса HUD помечена no-gesture",
                    "tag=" + (game.Top.Tag ?? "null"));
                Assert((game.Bottom.Tag as string) == "no-gesture",
                    "нижняя полоса HUD помечена no-gesture",
                    "tag=" + (game.Bottom.Tag ?? "null"));
                Assert((game.CameraButtonElement.Tag as string) == "no-gesture",
                    "кнопка ракурса в полосе — не цель жеста",
                    "tag=" + (game.CameraButtonElement.Tag ?? "null"));
                var playingTargets = CollectPauseGestureTargets();
                Assert(playingTargets.Count == 0,
                    "без меню паузы целей жеста нет (трек идёт)",
                    "целей=" + playingTargets.Count.ToString(inv));

                // T109le/T109le3: «◉» нижней полосы во время танца ставит паузу с меню и открывает
                // экран положений тем же путём, что «Ракурс» меню паузы (S103) — крупные кнопки вместо
                // прежнего кольца (S148); при открытом экране цели жеста — только его кнопки
                var camBeforeScreens = currentCamera;
                ((Button)game.CameraButtonElement).RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // тот же путь, что клик мышью
                shell.UpdateLayout();
                Assert(paused && pauseMenuOpen && game.PauseCameraOpen && !game.PauseViewsOpen
                        && game.PauseMenuRoot.Visibility == Visibility.Collapsed,
                    "«◉» во время танца поставил паузу с меню и открыл экран положений",
                    "paused=" + paused + ", menu=" + pauseMenuOpen
                    + ", camera=" + game.PauseCameraOpen + ", views=" + game.PauseViewsOpen
                    + ", Root=" + game.PauseMenuRoot.Visibility);
                var pauseCamTargets = CollectPauseGestureTargets();
                Assert(pauseCamTargets.Count == 6 && pauseCamTargets.All(t => t.Element is Button),
                    "цели экрана положений на паузе, страница 1 — пять положений и «Нет» шапки (S146, T110y2; S155)",
                    "целей=" + pauseCamTargets.Count.ToString(inv));
                Assert(FindButtonByText(game.PauseCameraRoot!, "Ракурсы ›") == null
                        && game.PauseCameraPage == 0 && game.PauseCameraPagesCount() == 2,
                    "страница 1 экрана положений без «Ракурсы ›», страниц две",
                    "страница=" + game.PauseCameraPage.ToString(inv)
                    + ", страниц=" + game.PauseCameraPagesCount().ToString(inv));

                // выбор положения тем же путём, что кнопка ракурса: экран закрывается, ракурс
                // меняется с сохранением времени трека (S146, S148); положение берём не текущее
                var camBefore = camBeforeScreens ?? "c01";
                var pickNumber = camBefore == "c03" ? 5 : 3;
                var pickButton = FindButtonByText(game.PauseCameraRoot!, pickNumber == 3 ? "3 Справа" : "5 Сзади");
                Assert(pickButton != null, "кнопка положения на экране найдена",
                    "положение=" + pickNumber.ToString(inv) + ", кнопка=" + (pickButton != null));
                pickButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(300);
                Assert(!game.PauseCameraOpen && !game.PauseViewsOpen,
                    "выбор положения закрыл экран положений",
                    "camera=" + game.PauseCameraOpen + ", views=" + game.PauseViewsOpen);
                Assert(currentCamera == "c" + pickNumber.ToString("00", inv),
                    "выбор положения сменил ракурс тем же путём, что кнопка ракурса",
                    "cam=" + (currentCamera ?? "null") + ", было=" + camBefore);
                SwitchAngle(camBefore); // прежний ракурс для шагов ниже (позиция сохраняется)
                await Task.Delay(300);

                // «Ракурсы ›» открывает экран «Ракурсы эталона» (S146): при открытом экране цели
                // жеста — только его кнопки, ровно 2 при одном ракурсе, ровно 3 при двух.
                // Листание у края на паузе (S148, S149, T110y2): рука за правым краем на высоте
                // полосы время удержания из настроек (T110ae4) — страница 2 (четыре положения
                // и «Ракурсы ›»)
                userInput.Press(Targets.PauseCameraScreen, FlowSource.Pointer); // тот же путь, что кнопка «◉» (B7c: совместимый вход снят)
                shell.UpdateLayout();
                // состояние листалки в подробностях отказов листания (T110ae4): кольца, зоны,
                // доля курсора — следующий отказ читается по журналу
                string PagerState() => "кольцо›=" + edgePager.ForwardProgress.ToString("0.00", inv)
                    + ", кольцо‹=" + edgePager.BackwardProgress.ToString("0.00", inv)
                    + ", зона›=" + edgePager.InForwardZone.ToString(inv)
                    + ", зона‹=" + edgePager.InBackwardZone.ToString(inv)
                    + ", u=" + (gestures.CursorX / shell.ActualWidth).ToString("0.000", inv);
                var pauseBandCenterY = 0.86 * shell.ActualHeight; // центр полосы подложки экрана
                DriveGestures(GesturePointAt(shell.ActualWidth / 2.0, shell.ActualHeight / 2.0), 5);
                DriveGestures(GesturePointAt(1.06 * shell.ActualWidth, pauseBandCenterY), HoldTicks(1.5));
                shell.UpdateLayout();
                Assert(game.PauseCameraPage == 1 && game.PauseCameraCornerButton != null
                        && FindButtonByText(game.PauseCameraRoot!, "Ракурсы ›") == game.PauseCameraCornerButton,
                    "листание у края на паузе переворачивает на страницу 2 с «Ракурсы ›»",
                    "страница=" + game.PauseCameraPage.ToString(inv)
                    + ", corner=" + (game.PauseCameraCornerButton != null)
                    + ", " + PagerState());
                var cornerViews = FindButtonByText(game.PauseCameraRoot!, "Ракурсы ›");
                cornerViews!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                Assert(game.PauseViewsOpen && !game.PauseCameraOpen,
                    "«Ракурсы ›» открыл экран «Ракурсы эталона»",
                    "views=" + game.PauseViewsOpen + ", camera=" + game.PauseCameraOpen);
                var viewsTargets = CollectPauseGestureTargets();
                var expectedViewsButtons = (viewCount == 2 ? 3 : 2) + 1; // «Второй ›» только при двух ракурсах (S146); плюс «Нет» шапки (S155)
                Assert(viewsTargets.Count == expectedViewsButtons
                        && FindButtonByText(game.PauseViewsRoot!, "Один ракурс") != null
                        && FindButtonByText(game.PauseViewsRoot!, "Два ракурса") != null,
                    "экран «Ракурсы эталона»: кнопки числа ракурсов и «Нет» (3 при одном ракурсе, 4 при двух)",
                    "целей=" + viewsTargets.Count.ToString(inv)
                    + ", ожидалось=" + expectedViewsButtons.ToString(inv));

                // выбор числа ракурсов применяется сразу: панель второго вида показывается или
                // прячется (S130, S134); настройка сохраняется — этот путь проверяет раздел голоса
                // ниже, здесь экран и возврат
                var viewsBefore = viewCount;
                var flipViewsButton = FindButtonByText(game.PauseViewsRoot!, viewsBefore == 2 ? "Один ракурс" : "Два ракурса");
                flipViewsButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(300);
                Assert(viewCount != viewsBefore
                        && secondViewPanel.Visibility == (viewCount == 2 ? Visibility.Visible : Visibility.Collapsed),
                    "число ракурсов с экрана «Ракурсы эталона» применяется сразу",
                    "viewCount=" + viewCount.ToString(inv) + ", было=" + viewsBefore.ToString(inv)
                    + ", панель=" + secondViewPanel.Visibility);
                if (viewCount == 2)
                {
                    var openedFlip2 = await WaitFor(() => media2Ok, TimeSpan.FromSeconds(15));
                    Assert(openedFlip2, "второй носитель открылся после «Два ракурса»", "media2Ok=" + media2Ok);
                }

                var restoreViewsButton = FindButtonByText(game.PauseViewsRoot!, viewsBefore == 2 ? "Два ракурса" : "Один ракурс");
                restoreViewsButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(300);
                Assert(viewCount == viewsBefore, "число видов возвращено к исходному",
                    "viewCount=" + viewCount.ToString(inv) + ", было=" + viewsBefore.ToString(inv));
                if (viewsBefore == 2)
                {
                    var openedRestore2 = await WaitFor(() => media2Ok, TimeSpan.FromSeconds(15));
                    Assert(openedRestore2, "второй носитель открылся после возврата числа видов", "media2Ok=" + media2Ok);
                }

                // «нет» головой: с «Ракурсов эталона» — на «Ракурс» (S146), с экрана положений —
                // закрытие в прежнее состояние (S148)
                OnGestureShake();
                Assert(game.PauseCameraOpen && !game.PauseViewsOpen,
                    "«нет» с «Ракурсов эталона» ведёт на экран положений (S146)",
                    "camera=" + game.PauseCameraOpen + ", views=" + game.PauseViewsOpen);
                OnGestureShake();
                Assert(!game.PauseCameraOpen && !game.PauseViewsOpen,
                    "«нет» закрывает экран положений",
                    "camera=" + game.PauseCameraOpen + ", views=" + game.PauseViewsOpen);
                // T109le3: экраны открывались на паузе — продолжаем танец, дальнейшие шаги
                // рассчитаны на идущий трек (S103: продолжение убирает меню и экраны)
                SendKey(Key.Space); // продолжение с места паузы, пауза от «◉» без отката (S102)
                await Task.Delay(300);
                Assert(!paused && !pauseMenuOpen && !game.PauseCameraOpen && !game.PauseViewsOpen,
                    "после экранов продолжение с места паузы убрало меню и экраны",
                    "paused=" + paused + ", menu=" + pauseMenuOpen
                    + ", camera=" + game.PauseCameraOpen + ", views=" + game.PauseViewsOpen);
                Assert(hudPlate.Visibility == Visibility.Collapsed, "HUD отладки скрыт", "hudPlate=" + hudPlate.Visibility);
                Assert(ghost.ShowLabels == false, "подписи сцены скрыты", "ShowLabels=" + ghost.ShowLabels);
                Assert(!paused, "видео не на паузе", "paused=" + paused);

                // «Нет» шапки игрового экрана (S155, T155b): пауза ставится заново, кнопка
                // видима и объявляет Cancel; нажатие мышью идёт через PointerInput и таблицу —
                // строка Cancel шага Play.PauseMenu (покачивание с источником Gesture идёт по
                // той же строке) ведёт действие PauseResume — продолжение с места паузы
                SendKey(Key.Space); // пауза заново, с меню паузы (S103)
                await Task.Delay(300);
                Assert(paused && pauseMenuOpen, "пауза поставлена заново для шага «Нет» шапки",
                    "paused=" + paused + ", menu=" + pauseMenuOpen);
                var playNoButton = game.NoButton;
                Assert(playNoButton.Visibility == Visibility.Visible
                        && FlowDecl.GetKind(playNoButton) == CommandKind.Cancel,
                    "«Нет» шапки видима на паузе и объявляет Cancel (S155)",
                    "видимость=" + playNoButton.Visibility + ", команда=" + FlowDecl.GetKind(playNoButton));
                playNoButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // путь мыши: PointerInput → таблица
                await Task.Delay(300);
                Assert(!paused && !pauseMenuOpen,
                    "«Нет» на паузе продолжила танец: Cancel → Play.PauseMenu, действие PauseResume (S155)",
                    "paused=" + paused + ", menu=" + pauseMenuOpen);

                // за 1.2 с видео прошло дальше, скорость, «Кадр» и ракурс сохранены
                await Task.Delay(1200);
                var delta0 = media.Position.TotalSeconds - p0;
                Say("шаг=игра-1.2с delta=" + delta0.ToString("0.000", inv) + "s speedFactor=" + speedFactor.ToString("0.0", inv));
                Assert(delta0 >= 0.5 && delta0 <= 5.0, "видео прошло дальше за 1.2 с", "delta=" + delta0.ToString("0.000", inv) + "s");
                Assert(speedFactor == 1.5, "скорость 1.5 сохранена в игре", "speedFactor=" + speedFactor.ToString("0.0", inv));
                Assert(Math.Round(zoomSlider.Value, 1) == 2.0, "«Кадр» 2.0 сохранён в игре", "zoom=" + Math.Round(zoomSlider.Value, 1).ToString("0.0", inv));
                Assert(media.SpeedRatio == 1.5, "SpeedRatio=1.5 в игре", "SpeedRatio=" + media.SpeedRatio.ToString("0.000", inv));
                Assert(currentCamera == cam, "ракурс сохранён", "cam=" + (currentCamera ?? "null") + ", было " + (cam ?? "null"));

                // снимок игрового оформления
                SavePng(RepoPath("data/preview/trial-regress-ui.png"));

                // T109le3: при открытом экране положений поза остановки ставит паузу с меню
                // и закрывает экраны (S103): экран открыт поверх идущего трека — состояние
                // дефекта второго контура T109le, постановка паузы обязана его убрать
                await StopPoseRunwayAsync("позой при открытом экране", 0.0);
                game.OpenPauseCamera(); // хром-состояние дефекта: экран при идущем треке
                shell.UpdateLayout();
                Assert(game.PauseCameraOpen && !game.PauseViewsOpen && !paused,
                    "экран положений открыт при идущем треке (состояние дефекта T109le)",
                    "camera=" + game.PauseCameraOpen + ", views=" + game.PauseViewsOpen
                    + ", paused=" + paused);
                stopPoseDemoFrame = StopPoseDemo.Pose();
                var poseScreensFired = await WaitFor(() => paused && stopPoseRollback, TimeSpan.FromSeconds(10));
                speedSlider.Value = 1.5; // ступень для шагов после позы (см. StopPoseRunwayAsync)
                Assert(poseScreensFired, "поза остановки при открытом экране ставит паузу с откатом",
                    "paused=" + paused + ", откат=" + stopPoseRollback);
                Assert(!game.PauseCameraOpen && !game.PauseViewsOpen,
                    "поза остановки при открытом экране закрыла экраны ракурсов (S103)",
                    "camera=" + game.PauseCameraOpen + ", views=" + game.PauseViewsOpen);
                Assert(pauseMenuOpen && game.PauseMenuRoot.Visibility == Visibility.Visible,
                    "поза остановки при открытом экране оставила меню паузы видимым",
                    "menu=" + pauseMenuOpen + ", Root=" + game.PauseMenuRoot.Visibility);
                stopPoseDemoFrame = null;
                SendKey(Key.Space); // продолжение с откатом — тот же путь, что «Продолжить» (S102)
                await Task.Delay(300);
                Assert(resumeCountdown && countdownRemaining > 0,
                    "после позы при открытом экране идёт отсчёт «Приготовиться»",
                    "осталось=" + countdownRemaining.ToString(inv) + "s");
                var poseScreensResumed = await WaitFor(() => !paused, TimeSpan.FromSeconds(8));
                Assert(poseScreensResumed, "после отсчёта трек продолжился (поза при открытом экране)",
                    "paused=" + paused);

                // T110p: индикатор позы остановки — отдельный эпизод со своей взлётной полосой,
                // проверки не должны съедать запись у срабатывания ниже (блок T109m)
                await StopPoseRunwayAsync("индикатором позы остановки", 0.0);
                var stopClock0 = ClockSeconds();
                Assert(stopPoseIntervals.Count == 0,
                    "у записи регрессии нет эталонных интервалов позы (T109l)",
                    "интервалов=" + stopPoseIntervals.Count.ToString(inv) + ", clock=" + stopClock0.ToString("0.000", inv));
                stopPoseDemoFrame = StopPoseDemo.Pose();
                // T110p: во время удержания индикатор виден, число — оставшиеся до удержания
                // из настроек секунды (округление вверх); два момента удержания — числа
                // разные и убывают (T110ae4)
                var holdFirstMark = Math.Max(0.5, stopPoseParams.HoldSec - 2.0);
                var holdSecondMark = Math.Max(1.0, stopPoseParams.HoldSec - 1.0);
                var holdAt1 = await WaitFor(() => stopPoseTrackers[0].HeldSec >= holdFirstMark, TimeSpan.FromSeconds(3));
                Assert(holdAt1 && game.StopPoseHoldVisible
                        && game.StopPoseHoldSeconds == GameChrome.StopPoseSecondsLeft(holdFirstMark, stopPoseParams.HoldSec),
                    "во время удержания индикатор виден, осталось до удержания из настроек",
                    "виден=" + game.StopPoseHoldVisible + ", осталось=" + game.StopPoseHoldSeconds.ToString(inv)
                    + ", держится=" + stopPoseTrackers[0].HeldSec.ToString("0.00", inv) + "s");
                var holdAt2 = await WaitFor(() => stopPoseTrackers[0].HeldSec >= holdSecondMark, TimeSpan.FromSeconds(3));
                Assert(holdAt2 && game.StopPoseHoldVisible
                        && game.StopPoseHoldSeconds == GameChrome.StopPoseSecondsLeft(holdSecondMark, stopPoseParams.HoldSec)
                        && game.StopPoseHoldSeconds < GameChrome.StopPoseSecondsLeft(holdFirstMark, stopPoseParams.HoldSec),
                    "во время удержания число убывает к удержанию из настроек",
                    "виден=" + game.StopPoseHoldVisible + ", осталось=" + game.StopPoseHoldSeconds.ToString(inv)
                    + ", держится=" + stopPoseTrackers[0].HeldSec.ToString("0.00", inv) + "s");
                // T110p: рука ушла (кадр не в позе) — индикатор скрыт, танец продолжается
                stopPoseDemoFrame = null;
                var armAwayHidden = await WaitFor(() => !game.StopPoseHoldVisible, TimeSpan.FromSeconds(2));
                Assert(armAwayHidden && !paused, "рука ушла — индикатор скрыт",
                    "виден=" + game.StopPoseHoldVisible + ", paused=" + paused
                    + ", держится=" + stopPoseTrackers[0].HeldSec.ToString("0.00", inv) + "s");
                // за весь эпизод удержания поза не сработала (HoldSec не истекли)
                Assert(!stopPoseRollback, "за эпизод индикатора поза остановки не сработала",
                    "откат=" + stopPoseRollback + ", paused=" + paused);

                // T109m: поза остановки ведёт в паузу с меню паузы и откатом (S101-S103):
                // синтетический кадр StopPoseDemo.Pose() вместо сенсора
                await StopPoseRunwayAsync("позой остановки", 0.0);
                stopPoseDemoFrame = StopPoseDemo.Pose();
                var stopFired = await WaitFor(() => paused && stopPoseRollback, TimeSpan.FromSeconds(10));
                speedSlider.Value = 1.5; // ступень для шагов после позы (см. StopPoseRunwayAsync)
                Assert(stopFired, "поза остановки через HoldSec ставит паузу с откатом",
                    "paused=" + paused + ", откат=" + stopPoseRollback
                    + ", начало=" + stopPoseStartClock.ToString("0.000", inv));
                Assert(pauseMenuOpen && game.PauseMenuRoot.Visibility == Visibility.Visible,
                    "меню паузы открыто", "pauseMenuOpen=" + pauseMenuOpen
                    + ", Root=" + game.PauseMenuRoot.Visibility);
                Assert(!game.StopPoseHoldVisible,
                    "после срабатывания позы (пауза с меню) индикатор скрыт",
                    "виден=" + game.StopPoseHoldVisible + ", paused=" + paused);
                shell.UpdateLayout();
                var pauseMenuTargets = CollectPauseGestureTargets();
                Assert(pauseMenuTargets.Count == 5 && pauseMenuTargets.All(t => t.Element is Button)
                        && ReferenceEquals(pauseMenuTargets[0].Element, game.NoButton),
                    "в меню паузы целей пять: «Нет» шапки первой и четыре кнопки меню (S155)",
                    "целей=" + pauseMenuTargets.Count.ToString(inv));
                Assert(FindButtonByText(game.PauseMenuRoot!, "Продолжить") != null
                    && FindButtonByText(game.PauseMenuRoot!, "Сначала") != null
                    && FindButtonByText(game.PauseMenuRoot!, "Ракурс") != null
                    && FindButtonByText(game.PauseMenuRoot!, "К трекам") != null,
                    "кнопки меню паузы: Продолжить, Сначала, Ракурс, К трекам",
                    "тексты сверены по словарю (trial-labels.md)");
                Assert(Math.Abs(stopPoseStartClock - stopClock0) <= 0.5,
                    "отметка отката — часы трека на начало позы",
                    "начало=" + stopPoseStartClock.ToString("0.000", inv) + ", старт=" + stopClock0.ToString("0.000", inv));

                // T109le: «Ракурс» меню паузы на паузе открывает экран положений (S148): планшет
                // меню спрятан, цели жеста — только кнопки экрана; «нет» закрывает экран в меню
                // паузы, танец остаётся на паузе
                var menuCameraButton = FindButtonByText(game.PauseMenuRoot!, "Ракурс");
                menuCameraButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // тот же путь, что клик мышью
                shell.UpdateLayout();
                Assert(game.PauseCameraOpen && !game.PauseViewsOpen
                        && game.PauseMenuRoot.Visibility == Visibility.Collapsed,
                    "«Ракурс» меню паузы открыл экран положений поверх паузы",
                    "camera=" + game.PauseCameraOpen + ", views=" + game.PauseViewsOpen
                    + ", Root=" + game.PauseMenuRoot.Visibility);
                var pauseCamMenuTargets = CollectPauseGestureTargets();
                Assert(pauseCamMenuTargets.Count <= GestureTargetsMath.MaxTargets
                        && pauseCamMenuTargets.All(t => t.Element is Button
                            || ReferenceEquals(t.Element, game.NoButton)),
                    "на экране положений целей жеста не больше предела 13: его кнопки и «Нет» шапки (S155)",
                    "целей=" + pauseCamMenuTargets.Count.ToString(inv)
                    + ", предел=" + GestureTargetsMath.MaxTargets.ToString(inv));
                Assert(!menuCameraButton.IsVisible,
                    "кнопка «Ракурс» меню паузы вне целей открытого экрана",
                    "видимость=" + menuCameraButton.Visibility + ", IsVisible=" + menuCameraButton.IsVisible);
                OnGestureShake();
                Assert(!game.PauseCameraOpen && pauseMenuOpen
                        && game.PauseMenuRoot.Visibility == Visibility.Visible && paused,
                    "«нет» закрывает экран положений в меню паузы, танец на паузе (S148)",
                    "camera=" + game.PauseCameraOpen + ", menu=" + pauseMenuOpen
                    + ", Root=" + game.PauseMenuRoot.Visibility + ", paused=" + paused);
                shell.UpdateLayout();
                var menuTargetsBack = CollectPauseGestureTargets();
                Assert(menuTargetsBack.Count == 5,
                    "после закрытия экрана цели паузы — снова «Нет» и четыре кнопки меню (S155)",
                    "целей=" + menuTargetsBack.Count.ToString(inv));

                // «Продолжить» с отметкой: носитель на время начала позы, отсчёт «Приготовиться» (S102)
                var stopResumeButton = FindButtonByText(game.PauseMenuRoot!, "Продолжить");
                stopResumeButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // тот же путь, что клик мышью
                await Task.Delay(300);
                Say("шаг=продолжить-откат pos=" + Pos() + "s отметка=" + stopPoseStartClock.ToString("0.000", inv)
                    + " отсчёт=" + countdownRemaining.ToString(inv) + "s");
                Assert(Math.Abs(media.Position.TotalSeconds - stopPoseStartClock) <= 0.1,
                    "«Продолжить» ставит носитель на время начала позы",
                    "pos=" + Pos() + "s, отметка=" + stopPoseStartClock.ToString("0.000", inv));
                if (viewCount == 2 && media2Ok)
                {
                    // откат носителя действует на оба вида (S131, T109zb): media2 тоже на момент позы
                    Assert(Math.Abs(media2.Position.TotalSeconds - stopPoseStartClock) <= 0.1,
                        "«Продолжить» откатывает оба вида на момент начала позы",
                        "pos2=" + media2.Position.TotalSeconds.ToString("0.000", inv)
                        + "s, отметка=" + stopPoseStartClock.ToString("0.000", inv));
                }
                Assert(resumeCountdown && countdownRemaining > 0,
                    "после отката идёт отсчёт «Приготовиться»",
                    "осталось=" + countdownRemaining.ToString(inv)
                    + "s, надпись=" + game.PrepareTextElement.Visibility);
                Assert(!game.StopPoseHoldVisible,
                    "в «Продолжить» после отката (отсчёт «Приготовиться») индикатор скрыт",
                    "виден=" + game.StopPoseHoldVisible + ", пригот=" + resumeCountdown);
                Assert(game.PauseMenuRoot.Visibility == Visibility.Collapsed,
                    "меню паузы закрыто на время отсчёта", "Root=" + game.PauseMenuRoot.Visibility);
                var stopResumed = await WaitFor(() => !paused, TimeSpan.FromSeconds(8));
                Assert(stopResumed, "после отсчёта «Приготовиться» трек продолжился", "paused=" + paused);
                Assert(!stopPoseRollback, "отметка отката снята после продолжения", "откат=" + stopPoseRollback);
                stopPoseDemoFrame = null;

                // Покачивание головой после паузы позой идёт тем же путём (S102): откат на
                // момент начала позы и отсчёт «Приготовиться»
                await StopPoseRunwayAsync("повторной позой остановки", 0.0);
                stopPoseDemoFrame = StopPoseDemo.Pose();
                var shakePoseFired = await WaitFor(() => paused && stopPoseRollback, TimeSpan.FromSeconds(10));
                speedSlider.Value = 1.5; // ступень для шагов после позы (см. StopPoseRunwayAsync)
                Assert(shakePoseFired, "поза остановки снова ставит паузу с откатом",
                    "paused=" + paused + ", откат=" + stopPoseRollback
                    + ", начало=" + stopPoseStartClock.ToString("0.000", inv));
                var shakePoseClock = stopPoseStartClock;
                OnGestureShake(); // продолжение покачиванием — тот же путь, что «Продолжить» (S102)
                await Task.Delay(300);
                Assert(Math.Abs(media.Position.TotalSeconds - shakePoseClock) <= 0.1,
                    "покачивание после паузы позой откатывает носитель на момент начала позы",
                    "pos=" + Pos() + "s, начало=" + shakePoseClock.ToString("0.000", inv));
                Assert(resumeCountdown && countdownRemaining > 0,
                    "покачивание после паузы позой даёт отсчёт «Приготовиться»",
                    "осталось=" + countdownRemaining.ToString(inv) + "s");
                stopPoseDemoFrame = null;
                var shakeResumed = await WaitFor(() => !paused, TimeSpan.FromSeconds(8));
                Assert(shakeResumed, "после отсчёта трек продолжился после покачивания", "paused=" + paused);

                // Клавиша продолжения после паузы позой делает то же (S102)
                await StopPoseRunwayAsync("позой перед клавишей", 0.0);
                stopPoseDemoFrame = StopPoseDemo.Pose();
                var keyPoseFired = await WaitFor(() => paused && stopPoseRollback, TimeSpan.FromSeconds(10));
                speedSlider.Value = 1.5; // ступень для шагов после позы (см. StopPoseRunwayAsync)
                Assert(keyPoseFired, "поза остановки ставит паузу с откатом перед клавишей",
                    "paused=" + paused + ", откат=" + stopPoseRollback
                    + ", начало=" + stopPoseStartClock.ToString("0.000", inv));
                var keyPoseClock = stopPoseStartClock;
                SendKey(Key.Space); // клавиша продолжения — тот же путь, что «Продолжить» (S102)
                await Task.Delay(300);
                Assert(Math.Abs(media.Position.TotalSeconds - keyPoseClock) <= 0.1,
                    "клавиша продолжения после паузы позой откатывает носитель на момент начала позы",
                    "pos=" + Pos() + "s, начало=" + keyPoseClock.ToString("0.000", inv));
                Assert(resumeCountdown && countdownRemaining > 0,
                    "клавиша продолжения после паузы позой даёт отсчёт «Приготовиться»",
                    "осталось=" + countdownRemaining.ToString(inv) + "s");
                stopPoseDemoFrame = null;
                var keyResumed = await WaitFor(() => !paused, TimeSpan.FromSeconds(8));
                Assert(keyResumed, "после отсчёта трек продолжился после клавиши", "paused=" + paused);

                // Пауза клавишей без позы: то же меню паузы, но без отметки отката (S103).
                // Точку паузы читаем ПОСЛЕ паузы (T109li): чтение позиции у играющего носителя
                // сразу после продолжения отдаёт устаревший ноль, на паузе позиция достоверна
                SendKey(Key.Space);
                await Task.Delay(300);
                Assert(paused && pauseMenuOpen && !stopPoseRollback,
                    "пауза клавишей открывает меню без отметки отката",
                    "paused=" + paused + ", menu=" + pauseMenuOpen + ", откат=" + stopPoseRollback);
                var posBeforeKeyPause = media.Position.TotalSeconds;
                // T110p3: между чтениями позиции меряем реально прошедшее стенное время. Задержка
                // Task.Delay(50) не ограничивает фактический интервал: очередь диспетчера добавляет
                // ~0,2 с, при скорости 1.5 носитель уходит на 0,3 с и фиксированный допуск 0,2 ловил
                // бы не перемотку, а дрейф (прогон 2026-12-19: интервал 0,234 с, носитель +0,333 с).
                var plainResumeClock = System.Diagnostics.Stopwatch.StartNew();
                var plainResumeButton = FindButtonByText(game.PauseMenuRoot!, "Продолжить");
                plainResumeButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(50);
                var plainResumeElapsed = plainResumeClock.Elapsed.TotalSeconds;
                // до клика трек стоит на паузе: ожидаемая позиция = позиция паузы + время после
                // пуска, умноженное на скорость; откат к началу позы (0.000) даёт отклонение в
                // величину всей позиции и проверка его ловит
                var plainResumeExpected = posBeforeKeyPause
                    + Math.Max(0.0, plainResumeElapsed - 0.01) * speedFactor; // 0,01 с — чтение позиции и клик до пуска
                Assert(Math.Abs(media.Position.TotalSeconds - plainResumeExpected) <= 0.15,
                    "«Продолжить» без отметки не перематывает",
                    "pos=" + Pos() + "s, было=" + posBeforeKeyPause.ToString("0.000", inv)
                    + ", ждали=" + plainResumeExpected.ToString("0.000", inv)
                    + ", прошло=" + plainResumeElapsed.ToString("0.000", inv) + "s");
                var plainResumed = await WaitFor(() => !paused, TimeSpan.FromSeconds(8));
                Assert(plainResumed, "продолжение без отката идёт с места паузы", "paused=" + paused);

                // Покачивание головой в меню паузы продолжает танец (S76, S148)
                SendKey(Key.Space);
                await Task.Delay(300);
                Assert(paused && pauseMenuOpen, "меню паузы снова открыто",
                    "paused=" + paused + ", menu=" + pauseMenuOpen);
                OnGestureShake();
                Assert(!paused && !pauseMenuOpen, "покачивание в меню паузы продолжает танец (S76)",
                    "paused=" + paused + ", menu=" + pauseMenuOpen);

                // Голос числа ракурсов на паузе (S134, T109zc): «один ракурс» и «два ракурса» идут
                // тем же путём OnVoiceCommand, что кнопки экрана «Ракурсы эталона» на карточке;
                // настройка сохраняется сразу (в регрессиях демонстрационный файл
                // data/preview/appearance-demo.json, рабочий appearance.json не пишется), панель и
                // носитель второго вида закрываются и открываются (S131, S136)
                var viewsCountBeforeUi = viewCount;
                SendKey(Key.Space);
                await Task.Delay(300);
                Assert(paused && pauseMenuOpen, "пауза перед голосом числа ракурсов",
                    "paused=" + paused + ", menu=" + pauseMenuOpen);
                OnVoiceCommand(new VoiceCommand("один ракурс", 1.0, 0.0, VoiceAction.ViewsOne, null, null));
                await Task.Delay(300);
                var voiceOneSaved = AppearanceStore.Load(appearancePath);
                Assert(viewCount == 1 && voiceOneSaved.ViewCount == 1
                    && secondViewPanel.Visibility == Visibility.Collapsed
                    && currentVideoFile2 == null && media2.Source == null,
                    "голос «один ракурс» на паузе прячет второй вид (S136) и сохраняет настройку",
                    "viewCount=" + viewCount.ToString(inv) + ", файл=" + voiceOneSaved.ViewCount.ToString(inv)
                    + ", панель=" + secondViewPanel.Visibility
                    + ", source=" + (media2.Source == null ? "нет" : "есть"));
                OnVoiceCommand(new VoiceCommand("два ракурса", 1.0, 0.0, VoiceAction.ViewsTwo, null, null));
                await Task.Delay(300);
                var voiceTwoSaved = AppearanceStore.Load(appearancePath);
                var voiceTwoOpened = await WaitFor(() => viewCount == 2 && media2Ok, TimeSpan.FromSeconds(15));
                Assert(viewCount == 2 && voiceTwoSaved.ViewCount == 2
                    && secondViewPanel.Visibility == Visibility.Visible && voiceTwoOpened,
                    "голос «два ракурса» на паузе показывает второй вид с носителем (S131) и сохраняет настройку",
                    "viewCount=" + viewCount.ToString(inv) + ", файл=" + voiceTwoSaved.ViewCount.ToString(inv)
                    + ", панель=" + secondViewPanel.Visibility + ", media2Ok=" + media2Ok);
                if (viewsCountBeforeUi == 1)
                {
                    SetViewsCount(1); // шаги ниже рассчитаны на исходное число видов
                    await Task.Delay(300);
                }

                Assert(viewCount == viewsCountBeforeUi, "число видов возвращено к исходному",
                    "viewCount=" + viewCount.ToString(inv) + ", было=" + viewsCountBeforeUi.ToString(inv));
                // демонстрационный файл настройки оставляем с одним ракурсом: известное исходное
                // состояние для следующих регрессий (pregame и catalog идут без --views и читают файл)
                AppearanceStore.Save(appearancePath, new AppearanceSettings(1, secondViewCamera));
                SendKey(Key.Space); // продолжить после проверки: трек идёт, как до раздела
                var voiceResumed = await WaitFor(() => !paused && !pauseMenuOpen, TimeSpan.FromSeconds(8));
                Assert(voiceResumed, "после голоса числа ракурсов танец продолжился",
                    "paused=" + paused + ", menu=" + pauseMenuOpen);

                // Эталонный интервал позы (контракт «Замер по каталогу», trial-dance-flow.md): на
                // отрезке, где позу держит сам эталон, распознавание не срабатывает. Интервалы записи
                // подменяются синтетическим (у записи регрессии их нет — T109l) вокруг текущих часов.
                // Задержка 5,5 с требует идущего носителя: ступень 1.0 и носитель с нуля дают 7 с
                // (при 1.5 видео кончается через 4,7 с и пауза приходит от конца записи, находка T109li);
                // интервалы задаются ПОСЛЕ смены скорости: смена скорости пересчитывает интервалы записи
                await StopPoseRunwayAsync("эталонным интервалом позы", 0.0);
                stopPoseIntervals = new List<(double FromSec, double ToSec)> { (0.0, ClockSeconds() + 30.0) };
                stopPoseDemoFrame = StopPoseDemo.Pose();
                await Task.Delay((int)Math.Ceiling((tuning.HoldSec + 1.5) * 1000.0)); // дольше HoldSec из настроек
                Say("шаг=эталонный-интервал clock=" + Pos() + "s paused=" + paused);
                Assert(!paused && !pauseMenuOpen,
                    "на эталонном интервале позы распознавание не срабатывает",
                    "paused=" + paused + ", menu=" + pauseMenuOpen + ", clock=" + Pos() + "s");
                stopPoseDemoFrame = null;
                ResetStopPoseTrackers();
                speedSlider.Value = 1.5; // ступень для шагов после позы (см. StopPoseRunwayAsync)
                RecomputeStopPoseIntervals(); // вернуть интервалы записи
                Assert(stopPoseIntervals.Count == 0,
                    "интервалы записи восстановлены",
                    "интервалов=" + stopPoseIntervals.Count.ToString(inv));

                // T109m5: «Сначала» (R) во время отсчёта «Приготовиться» перезапускает отсчёт
                // попытки: трек стоит на нуле, идёт полный отсчёт 3-2-1 (ступень «Отсчёт» — 3),
                // по конце — пуск с нуля ровно один; тики прежнего отсчёта не долетают, попытка
                // в истории дописывается одной строкой. Профиль и оценка временные — как в
                // шаге 9 pregame (T103c): без сенсора попытку в ходу поднимает только регрессия
                var savedProfilesPathUi = profilesPath;
                var savedProfilesUi = profiles;
                var savedAppliedProfileIdUi = appliedProfileId;
                var uiHistoryDir = Path.Combine(Path.GetTempPath(), "player_trial_regress_ui_history");
                var uiProfilesPath = Path.Combine(uiHistoryDir, "profiles.json");
                if (Directory.Exists(uiHistoryDir))
                {
                    Directory.Delete(uiHistoryDir, true);
                }

                var uiProfile = UserProfile.Create("ИсторияUi", "#7FD3FF", DateTime.UtcNow);
                ProfileStore.Save(uiProfilesPath, new ProfileStoreState(new List<UserProfile> { uiProfile }, uiProfile.Id));
                profilesPath = uiProfilesPath;
                profiles = ProfileStore.Load(uiProfilesPath);
                appliedProfileId = profiles.CurrentId;
                preGame.SetProfiles(profiles);
                var uiHistoryPath = Path.Combine(uiHistoryDir, "history", profiles.CurrentId + ".jsonl");
                countdownBox.SelectedIndex = 0; // полный отсчёт попытки 3-2-1
                // попытка с трети танка плюс 0,1 (T109li): прерванная пишется только с трети танца
                // (trial-history, раздел 2), а с половины при 1.5 у удержания из настройки нет
                // запаса до конца видео; на ступени 1.0 от трети поза срабатывает к 6,4 с —
                // до конца записи 7 с
                await StopPoseRunwayAsync("R в отсчёте", TrackDurationSec() / 3.0 + 0.1);
                attemptOpen = true;
                lastScore = new TrialScore(0.75, 0.72, 3, 0.8, 0.0); // оценка задана руками (--no-sensor)
                coverageSum = 24.0;
                coverageCount = 30;
                stopPoseDemoFrame = StopPoseDemo.Pose();
                var uiPoseFired = await WaitFor(() => paused && stopPoseRollback, TimeSpan.FromSeconds(10));
                speedSlider.Value = 1.5; // ступень для шагов после позы (см. StopPoseRunwayAsync)
                Assert(uiPoseFired, "поза остановки ставит паузу с откатом перед R в отсчёте",
                    "paused=" + paused + ", откат=" + stopPoseRollback);
                var uiPoseClock = stopPoseStartClock;
                var resumeButtonUi = FindButtonByText(game.PauseMenuRoot!, "Продолжить");
                resumeButtonUi!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // отсчёт «Приготовиться»
                await Task.Delay(300);
                Assert(resumeCountdown && countdownRemaining > 0,
                    "идёт отсчёт «Приготовиться» перед R",
                    "осталось=" + countdownRemaining.ToString(inv) + ", пригот=" + resumeCountdown);
                SendKey(Key.R); // «Сначала» во время отсчёта «Приготовиться» (T109m5)
                stopPoseDemoFrame = null;
                await Task.Delay(300);
                Assert(!resumeCountdown && countdownRemaining == 3,
                    "R во время отсчёта «Приготовиться» даёт отсчёт попытки с трёх",
                    "осталось=" + countdownRemaining.ToString(inv) + ", пригот=" + resumeCountdown);
                Assert(game.PrepareTextElement.Visibility == Visibility.Collapsed,
                    "надпись «Приготовиться» снята после R",
                    "видимость=" + game.PrepareTextElement.Visibility);
                Assert(paused && media.Position.TotalSeconds <= 0.5,
                    "трек стоит на нуле во время перезапущенного отсчёта",
                    "paused=" + paused + ", pos=" + Pos() + "s");
                if (viewCount == 2 && media2Ok)
                {
                    // «Сначала» во время отсчёта ведёт оба носителя (T109zb): второй тоже на нуле и стоит
                    Assert(paused && media2.Position.TotalSeconds <= 0.5,
                        "второй вид стоит на нуле во время перезапущенного отсчёта",
                        "paused=" + paused + ", pos2=" + media2.Position.TotalSeconds.ToString("0.000", inv) + "s");
                }

                var uiRestarted = await WaitFor(() => !paused, TimeSpan.FromSeconds(8));
                Assert(uiRestarted, "после перезапущенного отсчёта попытка стартовала", "paused=" + paused);
                Assert(media.Position.TotalSeconds < 1.0, "попытка стартовала с нуля", "pos=" + Pos() + "s");
                if (viewCount == 2 && media2Ok)
                {
                    Assert(media2.Position.TotalSeconds < 1.0,
                        "после отсчёта оба вида стартовали с нуля",
                        "pos2=" + media2.Position.TotalSeconds.ToString("0.000", inv) + "s");
                }
                await Task.Delay(1500);
                var uiPosAfterStart = media.Position.TotalSeconds;
                Assert(uiPosAfterStart > 0.5,
                    "повторного рестарта нет: носитель ушёл с нуля за 1,5 с",
                    "pos=" + uiPosAfterStart.ToString("0.000", inv));
                var uiHistoryLines = TrialHistory.Load(uiHistoryPath).Count;
                Assert(uiHistoryLines == 1,
                    "в истории одна новая попытка (устаревший тик не дописал вторую)",
                    "строк=" + uiHistoryLines.ToString(inv)
                    + ", clock прерванной=" + uiPoseClock.ToString("0.000", inv));

                // T109m5: R во время отсчёта попытки перезапускает отсчёт с трёх
                var startButtonUi = FindButtonByText(game.Bottom, "Старт");
                Assert(startButtonUi != null, "кнопка «Старт» попытки в нижней полосе найдена",
                    "кнопка=" + (startButtonUi != null));
                startButtonUi!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // отсчёт попытки (S14)
                await Task.Delay(300);
                Assert(paused && countdownRemaining == 3 && !resumeCountdown,
                    "«Старт» дал отсчёт попытки с трёх",
                    "paused=" + paused + ", осталось=" + countdownRemaining.ToString(inv));
                SendKey(Key.R); // «Сначала» во время отсчёта попытки (T109m5)
                await Task.Delay(300);
                Assert(countdownRemaining == 3 && !resumeCountdown,
                    "R во время отсчёта попытки перезапускает отсчёт с трёх",
                    "осталось=" + countdownRemaining.ToString(inv) + ", пригот=" + resumeCountdown);
                var uiRestarted2 = await WaitFor(() => !paused, TimeSpan.FromSeconds(8));
                Assert(uiRestarted2, "после R в отсчёте попытки попытка стартовала с нуля", "paused=" + paused);
                await Task.Delay(1500);
                Assert(media.Position.TotalSeconds > 0.5,
                    "после R в отсчёте попытки повторного рестарта нет",
                    "pos=" + Pos() + "s");
                Assert(TrialHistory.Load(uiHistoryPath).Count == 1,
                    "история не дополнена рестартом в отсчёте попытки",
                    "строк=" + TrialHistory.Load(uiHistoryPath).Count.ToString(inv));
                profilesPath = savedProfilesPathUi; // восстановление профиля и ступени «Отсчёт»
                profiles = savedProfilesUi;
                appliedProfileId = savedAppliedProfileIdUi;
                preGame.SetProfiles(profiles);
                countdownBox.SelectedIndex = 2;

                // T109n: ожидание начальной позы (S104, S105): «Старт» при сенсорной сессии
                // открывает ожидание вместо отсчёта; кадр, равный track.Sample(0), удержанный
                // время удержания из настроек (T110v, T110ae4), запускает отсчёт, а за полсекунды
                // до него — ещё нет; стойка не-начальной позы за 2 секунды не запускает;
                // «К трекам» выходит из ожидания. Сенсора в регрессии нет: суррогат сессии и кадр игрока —
                // startGateDemoFrame, как stopPoseDemoFrame у позы остановки.
                // Блок идёт на записи без видео и музыки (T109zg): носитель — резервные часы,
                // тот случай, где ожидание раньше позволяло часам идти и призраку танцевать;
                // дальше по сценарию запись opts.Seq открывается заново (блок показа)
                LoadRecord("gLO_sFM_cAll_d14_mLO1_ch09");
                await Task.Delay(300);
                Assert(!videoOk, "запись блока ожидания без видео",
                    "videoOk=" + videoOk + ", mediaOk=" + mediaOk);
                countdownBox.SelectedIndex = 0; // полный отсчёт попытки 3-2-1 после выхода из ожидания
                var gateStartButton = FindButtonByText(game.Bottom, "Старт");
                Assert(gateStartButton != null, "кнопка «Старт» найдена перед ожиданием позы",
                    "кнопка=" + (gateStartButton != null));
                startGateSessionDemo = true; // суррогат сессии: ожидание открывается без сенсора (T109zg)
                startGateDemoFrame = null; // человека в кадре нет: StartGateWanted держит суррогат сессии
                                           // (основание ожидания), подсказку «Войдите в кадр целиком» ставит тик;
                                           // фикстура «не начальной позы» ниже — кадр эталона из середины
                                           // танца (T109lk), стойка StopPoseDemo в мёртвой зоне не годится
                gateStartButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(300);
                Assert(startGate && paused && media.Position.TotalSeconds <= 0.5,
                    "«Старт» при суррогате сессии открывает ожидание начальной позы",
                    "gate=" + startGate + ", paused=" + paused + ", pos=" + Pos() + "s");
                Assert(!game.StopPoseHoldVisible,
                    "в ожидании начальной позы индикатор скрыт",
                    "виден=" + game.StopPoseHoldVisible + ", gate=" + startGate);
                Assert(game.StartGateRoot.Visibility == Visibility.Visible,
                    "экран ожидания начальной позы показан", "Root=" + game.StartGateRoot.Visibility);
                startGateDemoFrame = null; // человека в кадре нет: подсказку ставит тик ожидания
                await Task.Delay(300);
                Assert(game.StartGateHintText == "Войдите в кадр целиком",
                    "без человека в кадре подсказка «Войдите в кадр целиком»",
                    "подсказка=" + game.StartGateHintText);
                Assert(countdownRemaining == 0,
                    "отсчёт во время ожидания не идёт", "осталось=" + countdownRemaining.ToString(inv));

                // поза из середины танца — не начальная: среднее отклонение больше мёртвой зоны,
                // за 2 секунды отсчёт не запускается. Стойка StopPoseDemo не годится: её среднее
                // в мёртвой зоне, правило «встал» (S104: среднее и покрытие) честно закрывает
                // ожидание отсчётом, несовпадение подсказкой отдельной конечности не мешает
                // (находка T109lk: gate=False, осталось=2 на прогоне 03:03)
                startGateDemoFrame = track!.Sample(TrackDurationSec() * 0.5);
                await Task.Delay(2000);
                Assert(startGate && countdownRemaining == 0,
                    "поза не в начальной стойке за 2 секунды не запускает отсчёт",
                    "gate=" + startGate + ", осталось=" + countdownRemaining.ToString(inv));
                Assert(game.StartGateHintText.Length > 0 && game.StartGateHintText != "Войдите в кадр целиком",
                    "подсказка ожидания называет несовпадающие конечности",
                    "подсказка=" + game.StartGateHintText);
                Assert(ClockSeconds() == 0,
                    "часы трека в ожидании стоят на нуле при носителе-резерве (S104, T109zg)",
                    "clock=" + ClockSeconds().ToString("0.000", inv) + ", gate=" + startGate);
                if (viewCount == 2)
                {
                    // призрак второго вида у записи без видео (S133, T109zg): показан, кадры
                    // эталона на месте, проекция внутри холста — раньше кадр замерал на запасном
                    // виде, посчитанном для панели 0x0 первого рендера, и рисовал мимо холста
                    shell.UpdateLayout();
                    Assert(secondGhost.Visibility == Visibility.Visible
                            && secondViewPanel.Visibility == Visibility.Visible
                            && track != null && track.Frames.Count > 0,
                        "без видео при двух ракурсах призрак второго вида показан с кадрами эталона",
                        "призрак=" + secondGhost.Visibility + ", панель=" + secondViewPanel.Visibility
                        + ", кадров=" + (track?.Frames.Count ?? 0).ToString(inv));
                    var secondBounds = secondGhost.ReferenceBounds();
                    Assert(!secondBounds.IsEmpty && secondBounds.Left >= -2.0 && secondBounds.Top >= -2.0
                            && secondBounds.Right <= secondGhost.ActualWidth + 2.0
                            && secondBounds.Bottom <= secondGhost.ActualHeight + 2.0,
                        "призрак второго вида проецируется в панель, а не мимо холста",
                        "bounds=" + secondBounds.ToString(inv) + ", холст="
                        + secondGhost.ActualWidth.ToString("0", inv)
                        + "x" + secondGhost.ActualHeight.ToString("0", inv));
                }

                // кадр, равный track.Sample(0): за секунду до времени удержания из настроек —
                // ещё нет (T110v, T110ae4), удержанное время удержания — обычный отсчёт
                // попытки. Удержание идёт по настоящим часам: предел ожидания
                // не меньше 8 секунд (правило T110v)
                startGateDemoFrame = track!.Sample(0);
                await Task.Delay(Math.Max(0, (int)(tuning.HoldSec * 1000.0) - 1000)); // HoldSec из настроек минус секунда
                Assert(startGate && countdownRemaining == 0,
                    "кадр Sample(0) за секунду до времени удержания из настроек отсчёт не запускает",
                    "gate=" + startGate + ", осталось=" + countdownRemaining.ToString(inv));
                var gateCountdown = await WaitFor(() => countdownRemaining > 0, TimeSpan.FromSeconds(8));
                Assert(gateCountdown && !startGate,
                    "кадр Sample(0), удержанный время удержания из настроек, запускает отсчёт",
                    "осталось=" + countdownRemaining.ToString(inv) + ", gate=" + startGate);
                Assert(game.StartGateRoot.Visibility == Visibility.Collapsed,
                    "экран ожидания закрыт с началом отсчёта", "Root=" + game.StartGateRoot.Visibility);
                var gateStarted = await WaitFor(() => !paused, TimeSpan.FromSeconds(8));
                Assert(gateStarted && media.Position.TotalSeconds < 1.0,
                    "после отсчёта попытка стартовала с нуля", "paused=" + paused + ", pos=" + Pos() + "s");

                // «Сначала» (R) посреди танца открывает ожидание заново: носитель на нуле,
                // отсчёта нет (S104: ожидание и отсчёт идут с начала)
                startGateDemoFrame = StopPoseDemo.Pose();
                SendKey(Key.R);
                await Task.Delay(300);
                Assert(startGate && paused && media.Position.TotalSeconds <= 0.5 && countdownRemaining == 0,
                    "«Сначала» посреди танца открывает ожидание начальной позы",
                    "gate=" + startGate + ", paused=" + paused + ", pos=" + Pos()
                    + "s, осталось=" + countdownRemaining.ToString(inv));

                // «К трекам» (кнопка шапки) — выход из ожидания (S104)
                var gateTracksButton = FindButtonByText(game.Top, "К трекам");
                Assert(gateTracksButton != null, "кнопка «К трекам» в шапке найдена",
                    "кнопка=" + (gateTracksButton != null));
                gateTracksButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(300);
                Assert(!startGate && stage == Stage.PreGame && game.StartGateRoot.Visibility == Visibility.Collapsed,
                    "«К трекам» выходит из ожидания начальной позы",
                    "gate=" + startGate + ", stage=" + stage + ", Root=" + game.StartGateRoot.Visibility);

                // возврат в игру тем же путём, что карточка записи: «Старт» → ожидание → отсчёт → пуск
                ShowPreGame(false);
                startGateDemoFrame = track!.Sample(0);
                StartAttempt(); // программный вход попытки, как у «Старта» карточки: шаг и строку flow пишет автомат (C0)
                var gateCountdown2 = await WaitFor(() => countdownRemaining > 0, TimeSpan.FromSeconds(8)); // удержание из настроек (T110v, T110ae4)
                Assert(gateCountdown2 && !startGate,
                    "после «К трекам» «Старт» снова идёт через ожидание",
                    "осталось=" + countdownRemaining.ToString(inv) + ", gate=" + startGate);
                var gateStarted2 = await WaitFor(() => !paused, TimeSpan.FromSeconds(8));
                Assert(gateStarted2 && media.Position.TotalSeconds < 1.0,
                    "повторный пуск после ожидания идёт с нуля", "paused=" + paused + ", pos=" + Pos() + "s");
                startGateDemoFrame = null; // суррогат сессии снят: дальше ожидания нет
                startGateSessionDemo = false;
                Assert(!startGate, "ожидание закрыто после пуска", "gate=" + startGate);
                countdownBox.SelectedIndex = 2; // ступень «Отсчёт» возвращена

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

                // T109o2: предложение показа и режим показа (S106, trial-dance-flow.md): временный
                // профиль с пустой историей — первый «Старт» карточки открывает предложение;
                // «Посмотреть» играет носитель без оценки; показ останавливают кнопка и поза
                // остановки; «Показ закончен»: «Танцевать» без сенсора даёт отсчёт; показ записан
                // строкой с preview и итогом 0; повторный «Старт» предложения не открывает
                countdownBox.SelectedIndex = 0; // полный отсчёт попытки 3-2-1 после «Танцевать»
                var savedProfilesPathO2 = profilesPath;
                var savedProfilesO2 = profiles;
                var savedAppliedProfileIdO2 = appliedProfileId;
                var previewHistoryDir = Path.Combine(Path.GetTempPath(), "player_trial_regress_preview_history");
                var previewProfilesPath = Path.Combine(previewHistoryDir, "profiles.json");
                if (Directory.Exists(previewHistoryDir))
                {
                    Directory.Delete(previewHistoryDir, true);
                }

                var previewProfile = UserProfile.Create("ПоказUi", "#7FD3FF", DateTime.UtcNow);
                ProfileStore.Save(previewProfilesPath, new ProfileStoreState(new List<UserProfile> { previewProfile }, previewProfile.Id));
                profilesPath = previewProfilesPath;
                profiles = ProfileStore.Load(previewProfilesPath);
                appliedProfileId = profiles.CurrentId;
                preGame.SetProfiles(profiles);
                historyOwner = string.Empty; // EnsureHistory при показе карточки читает историю нового профиля
                previewOfferShownSeq = null; // предложение ещё не показывали (поля окна от прежних шагов)
                if (catalog.Count == 0)
                {
                    // регрессия ui идёт без --ui game: каталог игры при старте окна не загружался,
                    // OpenRecord по пустому каталогу молча не открывает карточку (находка T109lk)
                    catalog = RecordCatalog.LoadGame(Path.Combine(RepoRoot(), "specs", "player"));
                }
                var previewHistoryPath = Path.Combine(previewHistoryDir, "history", profiles.CurrentId + ".jsonl");
                try
                {
                    userInput.Submit(new FlowCommand(CommandKind.ToTracks, null, FlowSource.Pointer)); // из игры в библиотеку командой «К трекам» (C0): автомат уходит на экраны до игры, прерванной попытки нет
                    OpenRecord(opts.Seq);
                    shell.UpdateLayout();
                    Assert(preGame.CurrentScreen == PreGameScreen.Record, "карточка записи открыта для показа",
                        "screen=" + preGame.CurrentScreen);
                    // носитель открыт до «Старта» карточки (долг доказательства A3, B7e): паузу за экраном
                    // показа ставит обработчик нажатия, и журнал шага не зависит от времени открытия носителя
                    var offerOpened = await WaitFor(() => mediaOk, TimeSpan.FromSeconds(15));
                    Assert(offerOpened, "носитель открыт до первого «Старта» карточки",
                        offerOpened ? "mediaOk=True" : "таймаут 15 с, mediaOk=False");
                    var offerStartButton = FindButtonByText(preGame.GestureRoot!, "Старт");
                    Assert(offerStartButton != null, "«Старт» карточки найден перед предложением показа",
                        "кнопка=" + (offerStartButton != null));
                    if (offerStartButton != null) // без кнопки сценарий падал NullReferenceException (T109lk)
                    {
                        offerStartButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    }
                    shell.UpdateLayout();
                    Assert(preGame.CurrentScreen == PreGameScreen.PreviewOffer && preGame.PreviewOfferRoot != null,
                        "первый «Старт» карточки открывает предложение показа",
                        "screen=" + preGame.CurrentScreen + ", Root=" + (preGame.PreviewOfferRoot != null));
                    Assert(FindButtonByText(preGame.GestureRoot!, "Посмотреть") != null
                            && FindButtonByText(preGame.GestureRoot!, "Сразу танцевать") != null,
                        "ряд 2 предложения: «Посмотреть» и «Сразу танцевать»",
                        "screen=" + preGame.CurrentScreen);
                    Assert(preGame.HeaderText == "Показ", "шапка предложения называет экран",
                        "header=" + preGame.HeaderText);

                    // покачивание головы («нет») с предложения ведёт на карточку записи, как
                    // «‹ Назад» (S106, T109zg); уход с экрана закрывает предложение за запуск
                    // окна — для «Посмотреть» ниже предложение открывают повторным «Стартом»
                    OnGestureShake();
                    Assert(preGame.CurrentScreen == PreGameScreen.Record && stage == Stage.PreGame,
                        "покачивание на предложении ведёт на карточку записи",
                        "screen=" + preGame.CurrentScreen + ", stage=" + stage);
                    previewOfferShownSeq = null;
                    var offerOpenedAgain = await WaitFor(() => mediaOk, TimeSpan.FromSeconds(15)); // первый «Старт» перезагрузил носитель (B7e)
                    Assert(offerOpenedAgain, "носитель открыт до повторного «Старта» после покачивания",
                        offerOpenedAgain ? "mediaOk=True" : "таймаут 15 с, mediaOk=False");
                    var offerStartButtonAgain = FindButtonByText(preGame.GestureRoot!, "Старт");
                    Assert(offerStartButtonAgain != null, "«Старт» карточки найден после возврата с предложения",
                        "кнопка=" + (offerStartButtonAgain != null));
                    offerStartButtonAgain!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    shell.UpdateLayout();
                    Assert(preGame.CurrentScreen == PreGameScreen.PreviewOffer,
                        "повторный «Старт» после покачивания снова открывает предложение",
                        "screen=" + preGame.CurrentScreen);

                    // «Посмотреть»: ступень Play в режиме показа — носитель с нуля, надпись и кнопка
                    var watchButton = FindButtonByText(preGame.GestureRoot!, "Посмотреть");
                    Assert(watchButton != null, "кнопка «Посмотреть» найдена на предложении",
                        "кнопка=" + (watchButton != null));
                    watchButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    var previewPlaying = await WaitFor(() => stage == Stage.Play && previewMode && !paused, TimeSpan.FromSeconds(8));
                    Assert(previewPlaying, "«Посмотреть» открыл режим показа: носитель идёт",
                        "stage=" + stage + ", показ=" + previewMode + ", paused=" + paused);
                    Assert(game.PreviewRoot.Visibility == Visibility.Visible, "надпись «Показ» показана",
                        "Root=" + game.PreviewRoot.Visibility);
                    var previewStopButton = FindButtonByText(game.Bottom, "Остановить показ");
                    Assert(previewStopButton != null, "кнопка «Остановить показ» в нижней полосе HUD",
                        "кнопка=" + (previewStopButton != null));
                    Assert(lastScore == null, "оценка в показе не считается", "score=" + (lastScore != null));
                    await Task.Delay(1200);
                    Assert(!paused && media.Position.TotalSeconds > 0.5,
                        "показ идёт с нуля и уходит с нуля", "paused=" + paused + ", pos=" + Pos() + "s");

                    // кнопка «Остановить показ» — конец показа
                    previewStopButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    shell.UpdateLayout();
                    Assert(!previewMode && preGame.CurrentScreen == PreGameScreen.PreviewDone && stage == Stage.PreGame,
                        "кнопка остановила показ: открыт экран «Показ закончен»",
                        "показ=" + previewMode + ", screen=" + preGame.CurrentScreen + ", stage=" + stage);
                    Assert(game.PreviewRoot.Visibility == Visibility.Collapsed, "надпись «Показ» скрыта после конца показа",
                        "Root=" + game.PreviewRoot.Visibility);
                    Assert(FindButtonByText(preGame.GestureRoot!, "Танцевать") != null
                            && FindButtonByText(preGame.GestureRoot!, "К трекам") != null,
                        "ряд 2 «Показа закончен»: «Танцевать» и «К трекам»",
                        "screen=" + preGame.CurrentScreen);
                    AssertScreenFits("показ закончен", expectedTargets: 5); // шапка и «Танцевать», «К трекам» (T109t5e)
                    var previewRows = TrialHistory.Load(previewHistoryPath);
                    Assert(previewRows.Count == 1 && previewRows[0].Preview && previewRows[0].Total01 == 0.0,
                        "показ записан строкой preview с итогом 0",
                        "строк=" + previewRows.Count + (previewRows.Count > 0
                            ? ", preview=" + previewRows[0].Preview
                                + ", total=" + previewRows[0].Total01.ToString("0.###", inv)
                            : string.Empty));

                    // «Танцевать» с «Показа закончен»: без сенсора — сразу отсчёт попытки (S106)
                    var danceNowButton = FindButtonByText(preGame.GestureRoot!, "Танцевать");
                    Assert(danceNowButton != null, "кнопка «Танцевать» найдена на «Показе закончен»",
                        "кнопка=" + (danceNowButton != null));
                    danceNowButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert(stage == Stage.Play && countdownRemaining > 0 && !previewMode,
                        "«Танцевать» начал попытку с отсчётом (без сенсора ожидания нет)",
                        "stage=" + stage + ", осталось=" + countdownRemaining.ToString(inv)
                        + ", показ=" + previewMode);
                    var attemptStarted = await WaitFor(() => !paused, TimeSpan.FromSeconds(8));
                    Assert(attemptStarted && media.Position.TotalSeconds < 1.0,
                        "попытка после «Танцевать» стартовала с нуля", "paused=" + paused + ", pos=" + Pos() + "s");

                    // уход до трети танца строки попытки не пишет: история только с показом
                    userInput.Submit(new FlowCommand(CommandKind.ToTracks, null, FlowSource.Pointer)); // уход из попытки командой «К трекам» (C0)
                    Assert(TrialHistory.Load(previewHistoryPath).Count == 1,
                        "прерванная до трети попытка строки не добавила",
                        "строк=" + TrialHistory.Load(previewHistoryPath).Count);

                    // повторный «Старт» предложения не открывает (строка с preview в истории)
                    OpenRecord(opts.Seq);
                    var repeatOpened = await WaitFor(() => mediaOk, TimeSpan.FromSeconds(15)); // B7e
                    Assert(repeatOpened, "носитель открыт до повторного «Старта» без предложения",
                        repeatOpened ? "mediaOk=True" : "таймаут 15 с, mediaOk=False");
                    var repeatStartButton = FindButtonByText(preGame.GestureRoot!, "Старт");
                    Assert(repeatStartButton != null, "«Старт» карточки найден для повтора",
                        "кнопка=" + (repeatStartButton != null));
                    repeatStartButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    await Task.Delay(300);
                    Assert(preGame.CurrentScreen != PreGameScreen.PreviewOffer && stage == Stage.Play && countdownRemaining > 0,
                        "повторный «Старт» предложения не открывает",
                        "screen=" + preGame.CurrentScreen + ", осталось=" + countdownRemaining.ToString(inv));

                    // поза остановки останавливает показ: фикстура — файл истории временного
                    // профиля очищается и отметка предложения снимается, показ доступен снова
                    File.Delete(previewHistoryPath);
                    historyOwner = string.Empty;
                    previewOfferShownSeq = null;
                    BackToLibrary();
                    OpenRecord(opts.Seq);
                    shell.UpdateLayout();
                    var offerOpened2 = await WaitFor(() => mediaOk, TimeSpan.FromSeconds(15)); // B7e
                    Assert(offerOpened2, "носитель открыт до «Старта» перед вторым показом",
                        offerOpened2 ? "mediaOk=True" : "таймаут 15 с, mediaOk=False");
                    var offerStartButton2 = FindButtonByText(preGame.GestureRoot!, "Старт");
                    Assert(offerStartButton2 != null, "«Старт» карточки найден перед вторым показом",
                        "кнопка=" + (offerStartButton2 != null));
                    offerStartButton2!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    shell.UpdateLayout();
                    Assert(preGame.CurrentScreen == PreGameScreen.PreviewOffer,
                        "после очистки фикстуры предложение снова открыто", "screen=" + preGame.CurrentScreen);
                    FindButtonByText(preGame.GestureRoot!, "Посмотреть")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    var previewPlaying2 = await WaitFor(() => stage == Stage.Play && previewMode && !paused, TimeSpan.FromSeconds(8));
                    Assert(previewPlaying2, "второй показ пошёл", "stage=" + stage + ", paused=" + paused);
                    stopPoseDemoFrame = StopPoseDemo.Pose();
                    var poseEndedPreview = await WaitFor(() => !previewMode && preGame.CurrentScreen == PreGameScreen.PreviewDone,
                        TimeSpan.FromSeconds(12)); // HoldSec позы из настройки с запасом (S101, T110ae4)
                    Assert(poseEndedPreview, "поза остановки остановила показ: «Показ закончен»",
                        "показ=" + previewMode + ", screen=" + preGame.CurrentScreen);
                    AssertScreenFits("показ закончен", expectedTargets: 5); // шапка и «Танцевать», «К трекам» (T109t5e)
                    stopPoseDemoFrame = null;
                    var previewRows2 = TrialHistory.Load(previewHistoryPath);
                    Assert(previewRows2.Count == 1 && previewRows2[0].Preview,
                        "показ, остановленный позой, записан строкой preview",
                        "строк=" + previewRows2.Count);

                    // «К трекам» с «Показа закончен» ведёт в главное меню
                    FindButtonByText(preGame.GestureRoot!, "К трекам")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert(preGame.CurrentScreen == PreGameScreen.Menu && stage == Stage.PreGame,
                        "«К трекам» с «Показа закончен» ведёт в главное меню",
                        "screen=" + preGame.CurrentScreen + ", stage=" + stage);
                    Assert(TrialHistory.Load(previewHistoryPath).Count == 1,
                        "уход с «Показа закончен» новых строк не пишет",
                        "строк=" + TrialHistory.Load(previewHistoryPath).Count);
                }
                finally
                {
                    profilesPath = savedProfilesPathO2;
                    profiles = savedProfilesO2;
                    appliedProfileId = savedAppliedProfileIdO2;
                    preGame.SetProfiles(profiles);
                    historyOwner = string.Empty;
                    countdownBox.SelectedIndex = 2; // ступень «Отсчёт» возвращена
                    if (mediaOk && paused)
                    {
                        TogglePlay(); // блок ушёл с паузой («К трекам» и концы показа): вернуть игру для шага F4
                    }
                }

                // T156 (S156): экран «Настройки» — включатели способов: шесть строк на второй
                // странице с кнопками «‹»/«›»; нажатие выключает кивок — маска контроллера и
                // подсказка меняются сразу, обратное нажатие возвращает; попытка выключить
                // все способы «да» (кивок, вторая рука, нога, удержание, голос) — на последнем
                // экран показывает ошибку контракта и в настройках остаётся прежний набор;
                // демонстрационный файл настроек (без новых полей) читается как все включены —
                // покрыто тестом ядра TuningSwitchesTests
                Assert(Math.Abs(tuning.HoldSec - TuningSettings.DefaultHoldSec) < 1e-9,
                    "перед проверкой включателей время удержания по умолчанию",
                    "holdSec=" + tuning.HoldSec.ToString("0.0", inv));
                preGame.Show(PreGameScreen.Settings);
                shell.UpdateLayout();
                Assert(preGame.SettingsPage == 1
                        && preGame.SettingsMethodButton(PreGameChrome.SettingsMethod.Nod) == null
                        && preGame.SettingsMethodsForwardButton != null,
                    "экран «Настройки» открыт на странице удержания, «›» ведёт к способам",
                    "страница=" + preGame.SettingsPage + ", «›»=" + (preGame.SettingsMethodsForwardButton != null));
                preGame.SettingsMethodsForwardButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                Assert(preGame.SettingsPage == 2
                        && PreGameChrome.MethodRows.All(row => preGame.SettingsMethodButton(row.Method) != null
                            && (preGame.SettingsMethodButton(row.Method)!.Content is TextBlock onLabel && onLabel.Text == "вкл"))
                        && preGame.StatusLineText == GestureHints.GestureHintBand,
                    "страница способов: шесть строк-переключателей «вкл», подсказка прежняя",
                    "страница=" + preGame.SettingsPage + ", подсказка=" + preGame.StatusLineText);

                // нажатие выключает кивок: маска контроллера ложь, файл настройки пишет nod:false,
                // подсказка без «Кивок: да» (S156, T156)
                preGame.SettingsMethodButton(PreGameChrome.SettingsMethod.Nod)!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                Assert(!gestures.Methods.Nod && gestures.Methods.Shake && gestures.Methods.SideArm
                        && gestures.Methods.Foot && gestures.Methods.CursorHold
                        && Math.Abs(tuning.HoldSec - TuningSettings.DefaultHoldSec) < 1e-9
                        && !TuningStore.Load(tuningPath).Nod,
                    "нажатие выключило кивок: маска и демо-файл настроек",
                    "Methods.Nod=" + gestures.Methods.Nod
                    + ", файл.Nod=" + TuningStore.Load(tuningPath).Nod
                    + ", holdSec=" + tuning.HoldSec.ToString("0.0", inv));
                Assert(preGame.StatusLineText == GestureHints.GestureHint(pause: false, nod: false, shake: true),
                    "подсказка после выключения кивка без «Кивок: да»",
                    "подсказка=" + preGame.StatusLineText);

                // обратное нажатие возвращает кивок (S156, T156)
                preGame.SettingsMethodButton(PreGameChrome.SettingsMethod.Nod)!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                Assert(gestures.Methods.Nod && preGame.StatusLineText == GestureHints.GestureHintBand,
                    "обратное нажатие включило кивок: маска и подсказка прежние",
                    "Methods.Nod=" + gestures.Methods.Nod + ", подсказка=" + preGame.StatusLineText);

                // попытка выключить все способы «да»: кивок, вторая рука, нога, удержание
                // применяются, на последнем (голос) экран показывает ошибку и настройки
                // не меняются — голос остаётся включённым (S156, T156)
                preGame.SettingsMethodButton(PreGameChrome.SettingsMethod.Nod)!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                preGame.SettingsMethodButton(PreGameChrome.SettingsMethod.SideArm)!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                preGame.SettingsMethodButton(PreGameChrome.SettingsMethod.Foot)!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                preGame.SettingsMethodButton(PreGameChrome.SettingsMethod.CursorHold)!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                Assert(!gestures.Methods.Nod && !gestures.Methods.SideArm && !gestures.Methods.Foot
                        && !gestures.Methods.CursorHold && gestures.Methods.Shake
                        && string.IsNullOrEmpty(preGame.SettingsErrorText),
                    "четыре способа «да» выключаются по одному",
                    "Nod=" + gestures.Methods.Nod + ", SideArm=" + gestures.Methods.SideArm
                    + ", Foot=" + gestures.Methods.Foot + ", CursorHold=" + gestures.Methods.CursorHold
                    + ", ошибка=" + preGame.SettingsErrorText);
                preGame.SettingsMethodButton(PreGameChrome.SettingsMethod.Voice)!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                Assert(preGame.SettingsErrorText == PreGameChrome.SettingsConfirmMethodsError
                        && tuning.Voice // голос остаётся включённым: прежний набор в настройках
                        && !gestures.Methods.Nod && !gestures.Methods.SideArm && !gestures.Methods.Foot
                        && !gestures.Methods.CursorHold
                        && TuningStore.Load(tuningPath).Voice,
                    "выключение последнего способа «да»: ошибка на экране, настройки не меняются",
                    "ошибка=" + (preGame.SettingsErrorText.Length == 0 ? "нет" : preGame.SettingsErrorText)
                    + ", голос=" + tuning.Voice + ", файл.голос=" + TuningStore.Load(tuningPath).Voice);

                // включатели возвращаются: кивок, вторая рука, нога, удержание; ошибка сброшена
                preGame.SettingsMethodButton(PreGameChrome.SettingsMethod.SideArm)!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                preGame.SettingsMethodButton(PreGameChrome.SettingsMethod.Foot)!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                preGame.SettingsMethodButton(PreGameChrome.SettingsMethod.CursorHold)!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                preGame.SettingsMethodButton(PreGameChrome.SettingsMethod.Nod)!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                Assert(gestures.Methods.Nod && gestures.Methods.SideArm && gestures.Methods.Foot
                        && gestures.Methods.CursorHold && gestures.Methods.Shake && tuning.Voice
                        && string.IsNullOrEmpty(preGame.SettingsErrorText),
                    "включатели возвращены: все способы «да» включены, ошибки нет",
                    "Nod=" + gestures.Methods.Nod + ", SideArm=" + gestures.Methods.SideArm
                    + ", Foot=" + gestures.Methods.Foot + ", CursorHold=" + gestures.Methods.CursorHold
                    + ", голос=" + tuning.Voice + ", ошибка=" + preGame.SettingsErrorText);
                preGame.Show(PreGameScreen.Menu);
                shell.UpdateLayout();

                // F4 возвращает отладку
                var p1 = media.Position.TotalSeconds;
                SendKey(Key.F4);
                await Task.Delay(300);
                Say("шаг=F4-отладка uiMode=" + uiMode + " pos=" + Pos() + "s paused=" + paused);
                Assert(uiMode == UiMode.Debug, "F4 возвращает отладку", "uiMode=" + uiMode);
                Assert(bars.Visibility == Visibility.Visible, "панели отладки показаны", "bars=" + bars.Visibility);
                Assert(game.Top.Visibility == Visibility.Collapsed, "полоса HUD сверху скрыта", "Top=" + game.Top.Visibility);
                Assert(game.Bottom.Visibility == Visibility.Collapsed, "полоса HUD снизу скрыта", "Bottom=" + game.Bottom.Visibility);
                Assert(game.Overlay.Visibility == Visibility.Collapsed, "слой оверлеев скрыт", "Overlay=" + game.Overlay.Visibility);
                Assert(angleRing.Parent == controls,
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
                Assert(Math.Round(zoomSlider.Value, 1) == 2.0, "«Кадр» 2.0 сохранён в отладке", "zoom=" + Math.Round(zoomSlider.Value, 1).ToString("0.0", inv));
            }
            catch (Exception ex)
            {
                Say("ASSERT сценарий упал: FAIL (" + ex.GetType().Name + ": " + ex.Message + ")");
                failures.Add("исключение: " + ex.GetType().Name + ": " + ex.Message);
            }

            // проверка «переходы без расхождений» (T111f2b3): с журналом — в нём нет строки
            // flow, в подробностях которой есть «окно осталось» (детектор ошибки таблицы,
            // правило «Временная линза» спеки trial-architecture); без журнала нечего проверять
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
            log.Dispose();
            Say("RESULT: " + (failures.Count == 0 ? "PASS" : "FAIL: " + string.Join("; ", failures)));
            SetStatus(failures.Count == 0
                ? "Регресс ui: PASS."
                : "Регресс ui: FAIL — " + failures[0]);
            Close();
        }
    }
}
