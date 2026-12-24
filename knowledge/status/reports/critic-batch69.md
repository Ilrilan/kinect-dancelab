# Критик, партия 69: второй контур третьего шага цепочки точки входа программы игры

Смысл проверки: задача T111f8sg6 (второй шаг дробления `tools/player_trial/Program.cs` и `Options.cs`) проверена по восьми пунктам для задач дробления и по пяти заявленным отличиям (установщики свойств, перенос проверки `--game-state`, порядок консольных режимов, перенос старых фактов, покрытие `AdvisorCheck.Run`). Для первого шага (`Program.cs` 647 → 250) проверка была в партии 68.

Как проверяли: только чтение кода и отчётов, поиск по ASCII-шаблонам, счётчик строк кода ведущего; сборку и тесты критик не запускал. Прогон ведущего в основной ветке после слияния (31fb5b8): сборка 0 ошибок и 0 предупреждений, Core 950, View 1203, Capture 93, Voice 23, отказов 0; полный прогон с окном 133 по шести наборам: отказов 0, проходов 1143, строк переходов 184, расхождений с базелью 0. Расход критика: 0,44 млн токенов, 26 вызовов.

Разбор различий ведущего (24.12.2026): задача принята, замечаний к логике нет. Найденное критиком и принятое к следующей задаче чистки: в `Program.cs` осталась неиспользуемая директива `using DanceLab.Core.Profiles` (строка 7), в `DoubleList.cs` неиспользуемая `using System.Globalization` (строка 6). Уточнение к брифу ведущего: свойства `Options` вне самого класса пишут не только разбор аргументов и `WithSeq`, но и `ShotStates.Apply` (`ParseError`, `GameState`), это перенос прежней записи из `Parse`, поведение то же.

## Отчёт критика, партия 69, часть sg6

Проверка закончена. Отчёт.

Подтверждено

- 1: подтверждено, все файлы не больше 200 строк кода. locfile: Program.cs 111, Options.cs 91, OptionsParser.cs 191, ShotStates.cs 47, DoubleList.cs 26, ScanLaunch.cs 36, StatsLaunch.cs 15, AdvisorCheck.cs 109; тесты: OptionsParserTests 132, DoubleListTests 29, ShotStatesTests 35, ScanLaunchTests 65, StatsLaunchTests 67, AdvisorCheckTests 32.
- 2: подтверждено. Program: internal static class и до, и после, публичных членов нет (старый файл 13-16, новый 11-14). Options: 39 публичных свойств с теми же именами, типами и умолчаниями (старый Options.cs 50-176, новый 26-152), const DefaultSeq (13), Parse(string[]) (21), WithSeq(string) (155) прежние. Внутренние перечни переехали в ShotStates, алиас PreGameShotStates жив: MainWindow.Startup.cs:56,58.
- 3: подтверждено. В отчёте ведущего 54 несовпавших удалённых строки, все 54 имеют пары с точностью до переименований, строк с другой логикой нет: 39 строк свойств private set стал internal set; 1 DefaultSeq стал Options.DefaultSeq (старый Options.cs 228, новый OptionsParser.cs 23); 2 вызова и 1 объявление ParseDoubleList стали DoubleList.Parse (514, 522, 540 против OptionsParser.cs 261, 269 и DoubleList.cs 17); 3 диспетчерских return стали ScanLaunch.Run(RepoRoot(), opts), StatsLaunch.Run, AdvisorCheck.Run(RepoRoot()) (старый Program.cs 37, 43, 49 против Program.cs 35, 41, 47); 4 объявления RunScan, RunStats, RunAdvisorCheck, Sec переехали как internal Run/Sec (ScanLaunch.cs 18, StatsLaunch.cs 16, AdvisorCheck.cs 24, 131); 3 строки var root = RepoRoot() заменены параметром root; 1 имя класса OptionsTests стал OptionsParserTests.
- 4: подтверждено, все пары «та же логика»: Parse и ParseDoubleList совпадают дословно кроме названных перепривязок, порядок и условия не менялись (старый Options.cs 219-558 против OptionsParser.cs 14-281 и DoubleList.cs 17-35); перечни и Apply совпадают слово в слово, текст ошибки тот же (старый Options.cs 16-48 и 287-300 против ShotStates.cs 16-44 и 87-100); ScanLaunch.Run, StatsLaunch.Run, AdvisorCheck.Run с RunAdvisorCheckAsync и Sec совпадают дословно минус строка root (старый Program.cs 155-198 и 207-318); остаток Main, RunTourSet, RepoRoot совпадают дословно (старый Program.cs 16-148 и 321-330 против Program.cs 14-146 и 149-158).
- 5: подтверждено. Сумма [Fact] = 12+4+3+3+3+3 = 28, [Theory] 0; grep по MainWindow, new Application, Dispatcher, STAThread не совпал ни с одним из 6 новых тестовых файлов; размеры в п.1; тесты зовут поверхность: Options.Parse, OptionsParser.Parse (OptionsParserTests.cs 18, 113), DoubleList.Parse (DoubleListTests.cs 14), ShotStates.Apply (ShotStatesTests.cs 31), ScanLaunch.Run (ScanLaunchTests.cs 28), StatsLaunch.Run (StatsLaunchTests.cs 28), AdvisorCheck.Sec (AdvisorCheckTests.cs 16).
- 6: неверно, но частично (см. следующую секцию); поля и методы живы: Main точка входа, RunTourSet зовётся из Program.cs:75, RepoRoot из Program.cs:29, 35, 41, 47, 67, 93; в Options.cs мёртвых членов нет: алиас читают MainWindow.Startup.cs:56,58, WithSeq зовут в 4 местах, Options.Parse зовут Program.cs и 9 тестовых файлов.
- 7: приведено по брифу, сверка не требовалась: Core 950, Capture 93, Voice 23, View 1203, отказов 0 (24.12.2026, 31fb5b8, после слияния sg6); сборка 0 ошибок и 0 предупреждений.
- 8: (б) подтверждено: тело валидации слово в слово в ShotStates.Apply (старый Options.cs 287-300 против ShotStates.cs 87-100), условие вызова if (gameState != null) прежнее (OptionsParser.cs:43-47), текст ошибки дословно тот же (ShotStates.cs:92); (в) подтверждено: порядок и условия режимов в Main и коды возврата прежние, включая 2 на ParseError (старый Program.cs 16-84 против Program.cs 14-82); (г) подтверждено: 8 фактов перенесены дословно (старый OptionsTests.cs 12-105 против OptionsParserTests.cs 15-108, тела идентичны, зовут Options.Parse); (д) подтверждено: AdvisorCheckTests покрывает только Sec, 3 факта (AdvisorCheckTests.cs 14, 20, 29), Run тестом не покрыт; Parse не больше 200: весь OptionsParser.cs 191 строк кода, Parse единственный член.

Неверно или неточно

- 6: неверно в одной детали: в Program.cs:7 осталась неиспользуемая директива using DanceLab.Core.Profiles. Единственный тип из неё в файле не нужен: grep по AdvisorClient, AdvisorPrompts, AdvisorStatus, ProfileStore, AppearanceStore даёт 0 вхождений, а TrialData (Program.cs:107-108) живёт в namespace PlayerTrial (tools/player_trial/TrialData.cs). Остальное в пункте 6 чисто.
- 8(а): неточно в части списка писателей: сеттеры действительно internal, имена и типы прежние (Options.cs 26-152), new Options вне Options.cs только в OptionsParser.cs; но свойства пишут не только OptionsParser и WithSeq: ShotStates.Apply пишет o.ParseError и o.GameState (ShotStates.cs:92, 98). Совпадение inputOptions.Mode это другой тип InputOptions (MainWindow.cs:1014), не Options.

Пропущено

- Сборку и тесты не запускал, запрет брифа; пункт 7 взят как готовая строка ведущего без сверки.
- Вне чек-листа: в новом файле DoubleList.cs:6 using System.Globalization не используется (в коде типы Globalization только полностью квалифицированные, DoubleList.cs:27). Файл новый, вне области пункта 6, отметил одной строкой.

Полный прогон: не выполнялся по запрету брифа (в основной папке идёт прогон игры с окном).
