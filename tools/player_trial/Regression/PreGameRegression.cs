// Regression/PreGameRegression.cs — автоматическая проверка pregame (RunPreGameRegression).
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

        /// <summary>Регрессия ступеней и запуска из карточки (specs/player/trial-pre-game.md, S66, S69, T70):
        /// старт на PreGame без записи, «Старт» карточки открывает Play с записью, «К трекам» возвращает
        /// с видео на паузе и без перезапуска сенсора, отладка открывается с той же записью.</summary>
        private async Task RunPreGameRegression()
        {
            var inv = CultureInfo.InvariantCulture;
            var log = new RegressionLog(RepoPath("data/preview/trial-regress-pregame.log"), TimeSpan.FromMinutes(10), () => Environment.Exit(0));
            var checks = new RegressionChecks(log, journal);
            var ui = new PreGameUiChecks(this, checks, inv);
            var demos = new PreGameSceneDemos(this, checks, inv);
            var failures = checks.Failures;
            void Say(string line) => checks.Say(line);
            void Assert(bool ok, string name, string detail) => checks.Assert(ok, name, detail);

            ApplyTuning(TuningSettings.Default); // страховка от грязного демо-файла настроек: прогон начинается с умолчания (T110ae4)
            saySink = line => Say(line); // строки ритуала («сходство N») идут в лог регрессии (specs/player/trial-labels.md, S3)
            var previewSessionsBefore = PreviewSessionDirCount(); // число папок проверочных сеансов до прогона (T110ad2)

            // файл сцены запуска — известное исходное состояние (T109li): прежние прогоны T109t1
            // оставляют в нём экран и пол, а шаг ритуала ниже проверяет, что демо-прогон пол из
            // кадра не пишет. Курсору жеста это не мешает: в регрессии без сенсора он всегда по
            // демо-сцене (GestureScreenPlane), а шаги T109s и T109t1 дают файлу своё сами
            scene = SceneSettings.Empty;
            preGame.SetScene(scene);
            SceneStore.Save(scenePath, new SceneStoreState(scene, new List<SceneSettings>()));

            Say("regress pregame: старт (seq=" + opts.Seq + ", no-sensor=" + opts.NoSensor + ")");

            // хранилище для сценария временное (S71, T72b): файл в data/preview, рабочий файл профилей не трогается;
            // демо-хранилище в памяти: «Демо» есть, текущего нет — вход на ритуале делает его текущим
            profilesPath = Path.Combine(RepoRoot(), "data", "preview", "pre-game", "profiles-regress.json");
            if (File.Exists(profilesPath))
            {
                File.Delete(profilesPath);
            }

            profiles = DemoProfiles.Build(withDemo: true, demoCurrent: false);
            appliedProfileId = profiles.CurrentId;
            preGame.SetProfiles(profiles);
            try
            {
                var login = new PreGameLoginRegression(this, checks, ui, demos, inv);
                await login.Run();

                var sceneCheck = new PreGameSceneCheckRegression(this, checks, ui, demos, inv);
                sceneCheck.Run();

                var menu = new PreGameMenuRegression(this, checks, ui, inv);
                menu.Run();

                var setupEntry = new PreGameSceneSetupEntryRegression(this, checks, ui, inv);
                setupEntry.Run();
                var setupPoints = new PreGameSceneSetupPointsRegression(this, checks, ui, demos, inv);
                setupPoints.Run();
                var setupAccuracy = new PreGameSceneSetupAccuracyRegression(this, checks, ui, demos, inv);
                setupAccuracy.Run();
                var setupAnswers = new PreGameSceneSetupAnswersRegression(this, checks, ui, demos, inv);
                await setupAnswers.Run();


                // кивок без наведённой кнопки в главном меню ничего не нажимает (S76, S121, T110b):
                // курсора и выбора нет, вопрос на меню не задан
                var menuNodSteps = gestures.StepCount;
                DriveGestures(GestureDemo.Stance(), 30); // стойка: часы трекера идут, жеста нет
                DriveGestures(WithHeadShift(GestureDemo.Stance(), 0.0, -0.10), 3);
                Assert(preGame.CurrentScreen == PreGameScreen.Menu && !gestures.HasTarget
                        && !gestures.CursorVisible,
                    "на главном меню кивок без наведённой кнопки ничего не нажимает",
                    "screen=" + preGame.CurrentScreen + ", target=" + gestures.HasTarget
                    + ", курсор=" + gestures.CursorVisible
                    + ", StepCount+" + (gestures.StepCount - menuNodSteps).ToString(inv));

                var setupExit = new PreGameSceneSetupExitRegression(this, checks, ui, inv);
                setupExit.Run();
                var ritualProfiles = new PreGameRitualProfilesRegression(this, checks, ui, inv);
                ritualProfiles.Run();
                var profileEditor = new PreGameProfileEditorRegression(this, checks, ui, inv);
                profileEditor.Run();

                var stylesRecords = new PreGameStylesRecordsRegression(this, checks, ui, inv);
                await stylesRecords.Run();

                // 1g: жесты на экране стиля (trial-gesture-menu, редакция 2, S73-S75, S95): ореолы всех
                // целей показаны, курсор идёт строго за рукой, цель выбирается по ореолу; 2 секунды
                // курсора на цели не нажимают её, кивок нажимает по переднему фронту сигнала, отдельный
                // кивок через секунду нажимает ту же цель снова (листание); опущенная рука прячет курсор.
                // Все цели теперь в сетке: Fits истинно, у каждой цели своя зона (S141, T109lb)
                preGame.Show(PreGameScreen.Styles);
                preGame.TurnStylesPage(1); // «Локинг» на второй странице (пять стилей на странице, редакция 3)
                shell.UpdateLayout();
                var locButton = FindButtonByText(preGame.GestureRoot!, "Локинг");
                Assert(locButton != null, "кнопка «Локинг» найдена для жеста", "screen=" + preGame.CurrentScreen);
                var gestureActivations = new List<FrameworkElement>();
                gestures.Activated += element => gestureActivations.Add(element); // счёт нажатий кивком (1g, 3, 5)

                var styleGestures = new PreGameStyleGesturesRegression(this, checks, ui, inv);
                styleGestures.Run(locButton, gestureActivations);

                var tutorialSteps = new PreGameTutorialStepsRegression(this, checks, ui, inv);
                tutorialSteps.Run(profilesPath);

                var voiceSpeedAngle = new PreGameVoiceSpeedAngleRegression(this, checks, ui, inv);
                await voiceSpeedAngle.Run();

                // 2: карточка записи запоминает seq
                var sessionBefore = session;
                OpenRecord(opts.Seq);
                Say("шаг=карточка cardSeq=" + cardSeq);
                Assert(cardSeq == opts.Seq, "карточка запомнила запись", "cardSeq=" + cardSeq + ", seq=" + opts.Seq);

                var recordCardGestures = new PreGameRecordCardGesturesRegression(this, checks, ui, inv);
                await recordCardGestures.Run(gestureActivations);

                var playback = new PreGamePlaybackRegression(this, checks, ui, inv);
                await playback.Run(sessionBefore);

                // 9: история попыток (specs/player/trial-history.md, раздел 2, T103c): профиль и история —
                // во временном каталоге, рабочий profiles.json и его история не читаются и не меняются.
                // Оценка задана руками (--no-sensor: скоринга нет), часы попытки — позиция носителя.
                var savedProfilesPath = profilesPath;
                var savedProfilesState = profiles;
                var savedAppliedProfileId = appliedProfileId;
                var historyDir = Path.Combine(Path.GetTempPath(), "player_trial_regress_history");
                var historyProfilesPath = Path.Combine(historyDir, "profiles.json");

                try
                {
                    if (Directory.Exists(historyDir))
                    {
                        Directory.Delete(historyDir, true);
                    }

                    var historyProfile = UserProfile.Create("История", "#7FD3FF", DateTime.UtcNow);
                    ProfileStore.Save(historyProfilesPath,
                        new ProfileStoreState(new List<UserProfile> { historyProfile }, historyProfile.Id));
                    profilesPath = historyProfilesPath;
                    profiles = ProfileStore.Load(historyProfilesPath);
                    appliedProfileId = profiles.CurrentId;
                    preGame.SetProfiles(profiles);
                    var historyPath = Path.Combine(historyDir, "history", profiles.CurrentId + ".jsonl");
                    Say("шаг=история path=" + historyPath);
                    Assert(profiles.CurrentId != null, "временный профиль истории создан", "path=" + historyProfilesPath);

                    var historyAttempts = new PreGameHistoryAttemptsRegression(this, checks, ui, inv);
                    historyAttempts.Run(historyPath);

                    var demoHistorySteps = new PreGameDemoHistoryRegression(this, checks, ui, inv);
                    demoHistorySteps.Run(historyPath);

                    var historyTail = new PreGameHistoryTailRegression(this, checks, ui, inv);
                    await historyTail.Run(historyPath);

                }
                finally
                {
                    profilesPath = savedProfilesPath;
                    profiles = savedProfilesState;
                    appliedProfileId = savedAppliedProfileId;
                    preGame.SetProfiles(profiles);
                    try
                    {
                        Directory.Delete(historyDir, true);
                    }
                    catch (Exception)
                    {
                        // временный каталог уже удалён или занят носителем
                    }
                }

            // T131b2: возврат в начало по новичку в центре (specs/player/trial-scene-players.md,
            // «Возврат в начало»). На экране стилей с выбранным профилем (сложение пикеру задано)
            // прогон подаёт синтетических людей вместо кадра (playerPickerFeed) и двигает время
            // пикера сам: сессии нет, до шага пикер кадров не получал — время идёт от нуля.
            // (а) человек с мерками профиля — игрок за 1,2 с; (б) он пропал, в центре (X = 0) 5,5 с
            // стоит другой (рост на 15 см больше, со сложением не совпадает) — возврат: экран входа,
            // текущего профиля нет, строка flow «… → PreGame.Login; Program; …»; (в) контроль: тот же
            // другой в стороне (X = 1,2) 5,5 с — экран не меняется. Окно потери игрока (PlayerLostSec
            // 1,5 с) прогон перескакивает: человек стоит непрерывно 5,5 с — больше NewcomerSec (5,0 с).
            preGame.Show(PreGameScreen.Styles);
            var known = profiles.Profiles.First(p => p.Name == "Аня");
            SelectProfile(known.Id); // сложение пикеру задано: ApplyProfiles → ApplyKnownBuilds (S131, T131b1)
            Assert(profiles.Current != null, "возврат: сложение пикеру задано выбранным профилем",
                "current=" + (profiles.Current != null ? profiles.Current.Name : "null"));
            preGame.Show(PreGameScreen.Styles); // шаг начинается на экране стилей
            var build = known.Reference;
            var taller = new BodyMeasures(build.HeightM + 0.15, build.ShoulderM, build.HipM,
                build.ArmM, build.LegM, build.TorsoM, build.ShoulderElevDeg);
            var pickerT = 0.0;
            playerPickerFeed = new List<PersonAt> { new PersonAt(401, 2.5, 0.0, 1.0, build) };
            for (; pickerT < 1.2; pickerT += 1.0 / 30.0)
            {
                UpdatePlayerPicker(pickerT); // (а): время двигает прогон
            }

            Assert(playerPicker.PlayerId == 401, "человек с мерками профиля стал игроком за 1,2 с",
                "playerId=" + (playerPicker.PlayerId?.ToString(inv) ?? "null"));

            playerPickerFeed = new List<PersonAt> { new PersonAt(402, 2.5, 0.0, 1.0, taller) };
            pickerT += 1.6; // окно потери игрока (1,5 с) перескочено: игрок пропал
            var newcomerStart = pickerT;
            for (; pickerT < newcomerStart + 5.5; pickerT += 1.0 / 30.0)
            {
                UpdatePlayerPicker(pickerT); // (б): человек в центре 5,5 с — возврат срабатывает среди тиков
            }

            Assert(preGame.CurrentScreen == PreGameScreen.Login, "новичок в центре возвращает на экран входа",
                "screen=" + preGame.CurrentScreen);
            Assert(profiles.Current == null, "после возврата текущего профиля нет",
                "current=" + (profiles.Current != null ? profiles.Current.Name : "null"));
            if (opts.Journal)
            {
                var programFlow = ReadJournalLines(journal == null ? string.Empty : journal.Path)
                    .Select(JournalLine.Parse)
                    .Any(l => l.Kind == "flow" && l.Details.Contains("→ PreGame.Login; Program;"));
                Assert(programFlow, "возврат записан строкой flow с источником Program",
                    "есть=" + programFlow.ToString(inv));
            }

            playerPickerFeed = new List<PersonAt> { new PersonAt(402, 2.5, 1.2, 1.0, taller) };
            var sideStart = pickerT;
            for (; pickerT < sideStart + 5.5; pickerT += 1.0 / 30.0)
            {
                UpdatePlayerPicker(pickerT); // (в): контроль — тот же человек стоит в стороне
            }

            Assert(preGame.CurrentScreen == PreGameScreen.Login, "человек в стороне (X = 1,2) возврата не вызывает",
                "screen=" + preGame.CurrentScreen);
            playerPickerFeed = null; // в конце шага прогон снимает подмену кадров (T131b2)

            // последний шаг: отладочная запись сеанса (T110ad2, контракт «Регрессия»):
            // с --journal файл журнала написан и каждая строка читается; без --journal журнал
            // выключен и число папок проверочных сеансов за прогон не изменилось
            if (opts.Journal)
            {
                // писатель журнала ещё жив (журнал закрывается в StopNow при Close): общий
                // метод читает с FileShare.ReadWrite — File.ReadAllLines на net48 даёт IOException
                var journalLines = ReadJournalLines(journal == null ? string.Empty : journal.Path);

                var truncated = 0;
                var kinds = new HashSet<string>();
                var hasScreen = false;
                var hoverLines = 0; // строк state hover (T110ai1)
                var activateStart = false; // строка activate с курсором и «цель Старт» (T110ai1)
                foreach (var raw in journalLines)
                {
                    var parsed = JournalLine.Parse(raw);
                    if (parsed.Truncated)
                    {
                        truncated++;
                    }

                    kinds.Add(parsed.Kind);
                    hasScreen |= parsed.Kind == "state" && parsed.What == "screen";
                    if (parsed.Kind == "state" && parsed.What == "hover")
                    {
                        hoverLines++; // наведение — строка state с именем hover (правка первого контура)
                    }

                    activateStart |= parsed.Kind == "input" && parsed.What == "activate"
                        && parsed.Details.Contains("курсор") && parsed.Details.Contains("цель Старт");
                }

                Assert(journal != null && journalLines.Count > 0, "журнал сеанса существует и непуст",
                    "path=" + (journal?.Path ?? "нет") + ", строк=" + journalLines.Count.ToString(inv));
                Assert(truncated == 0, "каждая строка журнала читается без обрыва",
                    "строк=" + journalLines.Count.ToString(inv) + ", оборванных=" + truncated.ToString(inv));
                Assert(kinds.Contains("start") && kinds.Contains("input") && kinds.Contains("state")
                        && kinds.Contains("event"), "есть строки start, input, state, event",
                    "start=" + kinds.Contains("start") + ", input=" + kinds.Contains("input")
                        + ", state=" + kinds.Contains("state") + ", event=" + kinds.Contains("event"));
                Assert(hasScreen, "среди состояний журнала есть screen", "screen=" + hasScreen.ToString(inv));
                Assert(activateStart, "в журнале есть строка activate с курсором и «цель Старт»",
                    "activate=" + activateStart.ToString(inv));
                Assert((journal?.Unexplained ?? 0) == 0, "в журнале сеанса нет необъяснённых смен",
                    "необъяснённых=" + (journal?.Unexplained ?? 0).ToString(inv)); // строгий шаг (T110ad4)
                Say("журнал: строк " + journalLines.Count.ToString(inv)
                    + ", необъяснённых смен " + (journal?.Unexplained ?? 0).ToString(inv)
                    + ", наведений " + hoverLines.ToString(inv));
            }
            else
            {
                var previewSessionsAfter = PreviewSessionDirCount();
                Assert(journal == null && previewSessionsAfter == previewSessionsBefore,
                    "без --journal журнал выключен и папки сеансов не появились",
                    "journal=" + (journal != null ? "есть" : "null") + ", папок было="
                        + previewSessionsBefore.ToString(inv) + ", стало=" + previewSessionsAfter.ToString(inv));
            }
            } // конец try сценария регрессии pregame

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

            log.Dispose();
            Say("RESULT: " + (failures.Count == 0 ? "PASS" : "FAIL: " + string.Join("; ", failures)));
            SetStatus(failures.Count == 0
                ? "Регресс pregame: PASS."
                : "Регресс pregame: FAIL — " + failures[0]);
            saySink = null;
            Close();
        }
    }
}

