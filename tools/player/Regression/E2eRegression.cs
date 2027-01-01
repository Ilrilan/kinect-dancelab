// Regression/E2eRegression.cs — корень набора e2e (--regress e2e, T112z-b1,
// specs/player/arch-critic-t109-change.md, секция T112z): один запуск окна без сенсора,
// часть «до игры» — от входа (демо-ритуал соло или вдвоём по --players) до каждого экрана
// PreGameScreen, кроме Stub, только жестами и голосом; часть «игра» (T112z-b2, E2eGame.cs; вдвоём T112z-b2-b, E2eGameDuo.cs, по --players)
// идёт следом: от карточки записи через попытку и паузу до показа, итогов и возврата.
// Итог набора «e2e всего: шагов N, отказов K, пропусков S», часть «игра» печатает свой
// итог «e2e игра: ...» (E2eGame.cs); лог data/preview/trial-regress-e2e.log. Ввод:
// DriveGestures и FeedFixture, клавиши и внутренние нажатия запрещены (бриф T112z-b1, пункт 2).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;

namespace DanceLab.Player
{
    internal sealed partial class MainWindow : Window
    {
        /// <summary>Регрессионный сценарий e2e (T112z-b1): вход и часть «до игры»
        /// жестами и голосом в одном запуске окна; окно закрывается, вердикт в логе и статусе.</summary>
        internal async Task RunE2eRegression()
        {
            var inv = CultureInfo.InvariantCulture;
            var log = new RegressionLog(RepoPath("data/preview/trial-regress-e2e.log"), TimeSpan.FromMinutes(10), () => Environment.Exit(0));
            var checks = new RegressionChecks(log, journal);
            var failures = new List<string>(); // независимый список: псевдоним checks.Failures копировал список сам в себя и очищал (facts-e2e-login.md)
            void Say(string line) => checks.Say(line);

            PrepareE2eRun();
            Say("regress e2e: старт (seq=" + opts.Seq + ", no-sensor=" + opts.NoSensor
                + ", players=" + opts.Players.ToString(inv)
                + ", views=" + (opts.Views.HasValue ? opts.Views.Value.ToString(inv) : "нет") + ")");
            var walk = new E2eWalk(this, checks, inv);
            try
            {
                await RunE2eSegments(walk, Say);
            }
            catch (Exception ex)
            {
                Say("ASSERT сценарий упал: FAIL (" + ex.GetType().Name + ": " + ex.Message + ")");
                foreach (var line in ExceptionHead(ex)) // стек в журнал: место падения без отладчика (T112z-b1-d)
                {
                    Say("STACK: " + line);
                }

                failures.Add("исключение: " + ex.GetType().Name + ": " + ex.Message);
            }

            CheckE2eFlowJournal(checks, inv); // отказ журнала попадает и в строку итогов (заметка 6 review-t112zb1c)
            Say("e2e всего: шагов " + walk.Steps.ToString(inv) + ", отказов " + walk.Fails.ToString(inv)
                + ", пропусков " + walk.Skips.ToString(inv));
            ApplyTuning(TuningSettings.Default);
            failures.AddRange(checks.Failures);
            checks.Failures.Clear();
            // RESULT до Dispose: строка попадает в файл журнала (заметка 7 review-t112zb1c)
            Say("RESULT: " + (failures.Count == 0 ? "PASS" : "FAIL: " + string.Join("; ", failures)));
            SetStatus(failures.Count == 0
                ? "Регресс e2e: PASS."
                : "Регресс e2e: FAIL — " + failures[0]);
            log.Dispose();
            Close();
        }

        /// <summary>Сегменты части «до игры» (бриф T112z-b1-b, пункт 3): отказ сегмента не
        /// останавливает набор, следующий начинается с ближайшего достижимого экрана.</summary>
        private async Task RunE2eSegments(E2eWalk walk, Action<string> say)
        {
            // Ступень PreGame для входа и всех экранов части до игры: на ней открыт затвор
            // тика входа (LoginEntryStep.cs:151), слой жестов (WindowGestureTick.cs:40) и голос
            // (VoiceGate.cs:70), по ней же ходит EnsureMenu (E2eWalk.cs:232). Возврат
            // ShowPreGame(false) сразу после входа разорвал бы следующие сегменты: ступень
            // игры ставит сам продукт на «Старте» карточки (RecordCardStart.cs:99).
            ShowPreGame(true);
            var entered = opts.Players == 2
                ? await new E2ePreGameDuoLogin(this, walk, CultureInfo.InvariantCulture).Run()
                : await new E2ePreGameLogin(this, walk).Run();
            if (!entered)
            {
                say("e2e: вход не выполнен, часть до игры остановлена");
                SkipE2eSegmentsAfterEntry(walk); // SKIP на каждый сегмент: обрыв не молчаливый (пункт В)
                return;
            }

            // Отказ сегмента не строкит «остановлен» (T112z-b1-d, прогон 235): следующий
            // сегмент сам пробует возврат в меню (EnsureMenu, реальный ввод) и печатает
            // SKIP «нет пути в меню», если меню недостижимо.
            await new E2ePreGameStyles(this, walk, CultureInfo.InvariantCulture).Run();
            await new E2ePreGameProfiles(this, walk, CultureInfo.InvariantCulture).Run();
            await new E2ePreGameScene(this, walk).Run();
            await new E2ePreGameCard(this, walk, CultureInfo.InvariantCulture).Run();
            // часть «игра» по числу игроков: путь соло (E2eGame) или вдвоём (E2eGameDuo,
            // T112z-b2-b); итог «e2e игра: ...» печатает сама часть
            await (opts.Players == 2
                ? new E2eGameDuo(this, walk, CultureInfo.InvariantCulture).Run()
                : new E2eGame(this, walk, CultureInfo.InvariantCulture).Run());
        }

        /// <summary>SKIP «вход не выполнен» для каждого сегмента, который вход обрывает
        /// (T112z-b1-e, пункт В, прогон 236: обрыв молча, шагов без SKIP и FAIL): сумма
        /// шагов, отказов и пропусков полная; отдельный род «вход не выполнен».</summary>
        private void SkipE2eSegmentsAfterEntry(E2eWalk walk)
        {
            walk.SkipFact(PreGameScreen.Menu, "жест", "вход не выполнен", "сегмент «обучение, стиль и записи»");
            walk.SkipFact(PreGameScreen.Menu, "жест", "вход не выполнен", "сегмент «профили»");
            walk.SkipFact(PreGameScreen.Menu, "жест", "вход не выполнен", "сегмент «сцена»");
            walk.SkipFact(PreGameScreen.Menu, "жест", "вход не выполнен", "сегмент «карточка и показ»");
            walk.SkipFact(PreGameScreen.Menu, "жест", "вход не выполнен",
                "сегмент «игра» (" + (opts.Players == 2 ? "вдвоём" : "соло") + ")");
        }

        /// <summary>Среда набора: тюнинг по умолчанию (страховка от грязного демо-файла
        /// настроек, T110ae4), сцена без экрана (T109li), каталог записей сочетания тем же
        /// входом, каким его даёт игровая ветвь (WindowStartupGame.cs:40-51: LoadGame по
        /// specs/player, показатели из таблицы, preGame.SetRecords со стилем записи —
        /// класс «Базовые», вкладку класса записи ставит помощник карточки E2eComboCard,
        /// T112z-b1-e-h, пункт 2), временное хранилище профилей без истории прошлых
        /// прогонов (S71, T72b) и демо-профили.</summary>
        private void PrepareE2eRun()
        {
            ApplyTuning(TuningSettings.Default);
            scene = SceneSettings.Empty; // сцена без экрана: после входа сразу меню (как в прогоне pregame, T109li)
            preGame.SetScene(scene);
            SaveScene();
            catalog = RecordCatalog.LoadGame(Path.Combine(RepoRoot(), "specs", "player"));
            RecordCatalog.EnsureStats(catalog, RepoRoot(),
                StatsTable.Load(Path.Combine(RepoRoot(), "data", "derived", "trial", "stats.tsv")));
            var entry = catalog.FirstOrDefault(e => e.Seq == opts.Seq);
            preGame.SetRecords(catalog, entry?.GenreCode ?? "LO"); // класс «Базовые» стиля записи открывает SetRecords (RecordsLibrary.cs:67-79); вкладку класса записи ставит помощник карточки (E2eComboCard)
            // история профилей живёт в history/ рядом с файлом профилей (HistoryFeature.cs:118-120)
            // и переживает прогон: строка показа или попытки прошлого прогона делает
            // PreviewOfferWanted ложью (RecordCardStart.cs:107-133), «старт» карточки ведёт
            // попытку вместо предложения показа. Каталог у каждого прогона свой (замечание 3
            // review-t112zb1eh: чистка %TEMP%/player_e2e_regress целиком удаляла бы каталог
            // параллельного прогона посреди работы), герметичность та же (как T72b)
            var runDir = "run-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff", CultureInfo.InvariantCulture);
            Profiles.profilesPath = Path.Combine(Path.GetTempPath(), "player_e2e_regress", runDir, "profiles.json");
            var profilesDir = Path.GetDirectoryName(Profiles.profilesPath)!;
            if (Directory.Exists(profilesDir))
            {
                Directory.Delete(profilesDir, true);
            }

            Directory.CreateDirectory(profilesDir);

            profiles = DemoProfiles.Build(withDemo: true, demoCurrent: false);
            Profiles.appliedProfileId = profiles.CurrentId;
            preGame.SetProfiles(profiles);
        }

        /// <summary>Первые строки исключения с стеком (T112z-b1-d): ToString несёт сообщение
        /// и кадры; не меньше шести строк (бриф T112z-b1-d, пункт 1), длинный стек режется
        /// на двенадцати.</summary>
        private static IEnumerable<string> ExceptionHead(Exception ex)
        {
            var lines = ex.ToString().Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            for (var i = 0; i < lines.Length && i < 12; i++)
            {
                yield return lines[i];
            }
        }

        /// <summary>Проверка «переходы без расхождений» (T111f2b3): в журнале нет строки flow
        /// с «окно осталось» (образец UiRegression.cs:247-269).</summary>
        private void CheckE2eFlowJournal(RegressionChecks checks, CultureInfo inv)
        {
            if (!opts.Journal)
            {
                return;
            }

            var flowMismatch = 0;
            var flowTotal = 0;
            foreach (var raw in ReadJournalLines(journal == null ? string.Empty : journal.Path))
            {
                var parsed = JournalLine.Parse(raw);
                if (parsed.Kind == "flow")
                {
                    flowTotal++;
                    if (parsed.Details.Contains("окно осталось"))
                    {
                        flowMismatch++;
                    }
                }
            }

            checks.Assert(flowMismatch == 0, "переходы без расхождений",
                "строк flow=" + flowTotal.ToString(inv) + ", с «окно осталось»=" + flowMismatch.ToString(inv));
        }
    }
}
