# T111f8sg6: дробление tools/player_trial/Program.cs и Options.cs (второй шаг)

Дата: 24.12.2026
Копия: C:/work/dancelab-wt/s40-program (ветка s40-program)
Задача: Program.cs (250 строк кода) и Options.cs (324 строки кода) не больше 200 строк кода каждый; поведение запуска и коды возврата не меняются.

## Перечень сущностей

Program.cs (250 строк кода, замер locfile):

| Сущность | Строки (Read) | Зависимости | Решение |
|---|---|---|---|
| Main: диспетчер режимов и кодов возврата | 13-84 | Options, консольные классы, Application, MainWindow | остаётся |
| RunTourSet: тур по списку записей, окна по очереди | 86-148 | Application, MainWindow, TrialData | остаётся: подготовка и запуск окон одного приложения, часть запуска окна |
| RunScan: подготовка прогона кадрирования (--scan) | 150-183 | TrialData, FrameScan, файл | выносится, ScanLaunch.cs |
| RunStats: подготовка таблицы показателей (--stats) | 185-198 | StatsTable | выносится, StatsLaunch.cs |
| RunAdvisorCheck + RunAdvisorCheckAsync + Sec (--advisor-check) | 200-318 | AdvisorClient, AdvisorPrompts, файл | выносится, AdvisorCheck.cs |
| RepoRoot: корень репозитория | 320-330 | DirectoryInfo | остаётся (нужен Main и RunTourSet) |

Options.cs (324 строки кода, замер locfile):

| Сущность | Строки (Read) | Зависимости | Решение |
|---|---|---|---|
| Свойства ключей (39) | 50-176 | нет | остаётся (открытая поверхность Options, имена читают другие файлы) |
| Перечни состояний снимков PreGameShotStates, InGameShotStates | 16-48 | данные | выносится, ShotStates.cs, вместе с ними валидация --game-state (блок 248-300); Options.PreGameShotStates остаётся алиасом: его читает MainWindow.Startup.cs (стр. 56, 58) |
| WithSeq: копия с новой записью для окна тура | 178-217 | свойства | остаётся: opts.WithSeq зовут MainWindow.cs, Features/RecordCardFeature.cs, Regression/PreGameRegression.cs |
| Parse: разбор ключей | 219-534 | DefaultSeq, перечни, Regex, Culture | выносится, OptionsParser.cs; Options.Parse остаётся точкой входа с прежней сигнатурой (OptionsParser зовут Program.cs и тесты) |
| ParseDoubleList: список чисел через запятую | 536-558 | Culture | выносится, DoubleList.cs: сам Parse 192 строк кода, с ParseDoubleList OptionsParser превысил бы 200 |

## Ход работы

- Прочитаны оба брифа, создан файл отчёта; Program.cs, Options.cs, OptionsTests.cs, отчёт первого шага прочитаны целиком по одному разу.
- Замер счётчиком locfile: Options.cs 324, Program.cs 250, регион Parse 192, регион ParseDoubleList 17 (строк кода).
- Проверено grep-ом: Options.PreGameShotStates читают MainWindow.Startup.cs (стр. 56, 58); opts.WithSeq зовут MainWindow.cs (1034), RecordCardFeature.cs (370), PreGameRegression.cs (473, 479); Options.Parse читают Program.cs и тесты; InternalsVisibleTo.cs содержит DanceLab.View.Tests; коллизий имён новых типов нет; StatsTable.Run(root, setPath, outPath) публичный, RecordCatalog.Load бросает FileNotFoundException на отсутствующем наборе, ReadSet тоже.
- Допустимые брифом изменения: сеттеры свойств Options переведены с private на internal (внутренние члены: их пишет OptionsParser), обращения DefaultSeq, перечни и ParseDoubleList перепривязаны на Options.DefaultSeq, ShotStates.Apply, DoubleList.Parse; блок валидации --game-state перенесён в ShotStates.Apply слово в слово, на его месте вызов в 5 строк; код возврата и текст ошибок прежние.
- Созданы файлы сущностей: ShotStates.cs, DoubleList.cs, OptionsParser.cs, ScanLaunch.cs, StatsLaunch.cs, AdvisorCheck.cs; переписаны Options.cs и Program.cs (код перенесён слово в слово, менялись только шапки, usings, объявления типов и перепривязка членов).
- Тесты: OptionsTests.cs удалён и перенесён в OptionsParserTests.cs (8 фактов без изменений, имя класса заменено на OptionsParserTests по правилу файла на тип) + 4 новых факта OptionsParser.Parse; новые файлы DoubleListTests (4), ShotStatesTests (3), ScanLaunchTests (3), StatsLaunchTests (3), AdvisorCheckTests (3). Рост DanceLab.View.Tests: +20 новых, -8 перенесённых, ожидаемый итог 1148 + 12 = 1160.
- Запущена проверка копии: bash /c/work/dancelab/.pm/copy_check.sh s40-program sg6 (сборка решения + все тесты).

### Таблица размеров (locfile, строк кода, до и после)

| Файл | До | После |
|---|---|---|
| tools/player_trial/Program.cs | 250 | 111 |
| tools/player_trial/Options.cs | 324 | 91 |
| tools/player_trial/OptionsParser.cs | - | 191 |
| tools/player_trial/ShotStates.cs | - | 47 |
| tools/player_trial/DoubleList.cs | - | 26 |
| tools/player_trial/ScanLaunch.cs | - | 36 |
| tools/player_trial/StatsLaunch.cs | - | 15 |
| tools/player_trial/AdvisorCheck.cs | - | 109 |
| tests/DanceLab.View.Tests/OptionsTests.cs | 96 | удалён |
| tests/DanceLab.View.Tests/OptionsParserTests.cs | - | 132 |
| tests/DanceLab.View.Tests/DoubleListTests.cs | - | 29 |
| tests/DanceLab.View.Tests/ShotStatesTests.cs | - | 35 |
| tests/DanceLab.View.Tests/ScanLaunchTests.cs | - | 65 |
| tests/DanceLab.View.Tests/StatsLaunchTests.cs | - | 67 |
| tests/DanceLab.View.Tests/AdvisorCheckTests.cs | - | 32 |

- Первый прогон проверки (sg6): build exit 1, тесты отработали на старых бинарниках (View.Tests 1148, прежнее число). Причина: AdvisorCheck.cs(98,110) error CS0103 "AdvisorPrompts does not exist" — тип живёт в DanceLab.Core.Profiles, в исходном Program.cs он резолвился через using DanceLab.Core.Profiles, который при переносе в новый файл не был включён в шапку. Исправление: строка using DanceLab.Core.Profiles добавлена в AdvisorCheck.cs (тело без изменений), проверка перезапущена.

### Ответ на вопрос «необходимо ли?»

Файлы длиннее 200 строк кода после задачи: нет. Внутри OptionsParser.cs метод Parse остался ~182 строки кода: перенесён слово в слово, дробление метода потребовало бы переписать ранние выходы (return o) в протокол возврата, что выходит за пределы разрешённых изменений и рискует поведением; вопрос оставлен ПМ.

## Итог

Второй прогон проверки (после исправления using): build exit 0, test exit 0. Строки Passed!:

- Passed! - Failed: 0, Passed: 1168, Skipped: 0, Total: 1168 - DanceLab.View.Tests.dll (net48)
- Passed! - Failed: 0, Passed: 941, Skipped: 2, Total: 943 - DanceLab.Core.Tests.dll (net48)
- Passed! - Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests.dll (net48)
- Passed! - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll (net48)

DanceLab.View.Tests: было 1148 (итог первого шага), стало 1168, рост ровно 20 новых фактов: 4 в OptionsParserTests, 4 в DoubleListTests, 3 в ShotStatesTests, 3 в ScanLaunchTests, 3 в StatsLaunchTests, 3 в AdvisorCheckTests. 8 фактов OptionsTests перенесены в OptionsParserTests без изменений (число прежнее), поэтому рост равен только новым.

### Неверно или неточно

- Первый прогон копии упал (build exit 1, CS0103 AdvisorPrompts): при переносе RunAdvisorCheck в AdvisorCheck.cs не была перенесена строка using DanceLab.Core.Profiles, через которую в исходном Program.cs резолвился этот тип. Исправлено (одна строка using в шапке), перезапущено: build exit 0, все тесты зелёные.
- Блок валидации --game-state в Parse заменён вызовом ShotStates.Apply в 5 строк; тело метода перенесено слово в слово. Формально это изменение тела Parse сверх списка «шапки, usings, объявления типов», принято как перенос изолированной части к её перечням; поведение и тексты ошибок прежние, что подтверждают перенесённые факты (Parse_GameState_UnknownValue_GivesParseError без изменений).
- AdvisorCheckTests покрывает только форматтер Sec: Run требует установленной локальной модели советов, без окна его факторами не покрыть (как и в первом шаге).
- Тесты StatsLaunch и ScanLaunch опираются на документированное поведение соседних классов (FileNotFoundException у RecordCatalog.Load и TrialData.ReadSet, заголовок TSV у StatsTable); подтверждено этим прогоном.
- Базовая линия View.Tests 1148 взята из отчёта первого шага, прямой замер до правок не делался; совпадение 1148 + 20 новых = 1168 подтверждает, что прежние факты не потерялись и не задвоились.

### Пропущено

Нет.


