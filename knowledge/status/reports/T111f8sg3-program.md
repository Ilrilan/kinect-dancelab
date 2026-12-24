# T111f8sg3: дробление tools/player_trial/Program.cs, шаг 1 цепочки

Дата: 24.12.2026. Исполнитель: implementer. Копия: C:/work/dancelab-wt/s40-program.

## Перечень сущностей исходного файла

Program.cs: 983 строки, 647 строк кода (locfile). Типы: internal static class Program (стр. 15-432), internal sealed class Options (стр. 434-982).

| Сущность | Строки (Read) | Зависимости | Решение |
|---|---|---|---|
| Options: разбор аргументов CLI, свойства, Parse, ParseDoubleList, WithSeq, перечни состояний снимков | 434-982 | чистая логика: Array, Regex, Culture | выносится первым, Options.cs |
| Program.Main: диспетчер режимов и кодов возврата | 17-86 | Options, Run*, Application, MainWindow | остаётся |
| Program.RunTourSet: тур по списку записей | 88-150 | Application, MainWindow, TrialData | остаётся (окно) |
| Program.RunScan: прогон кадрирования без окна | 152-185 | FrameScan, TrialData | остаётся (след. задача) |
| Program.RunSceneCheck: печать параметров сцены | 187-251 | SceneStore, Console, файл | выносится, SceneCheck.cs |
| Program.RunStats: таблица показателей | 253-266 | StatsTable | остаётся (след. задача) |
| Program.RunAdvisorCheck + RunAdvisorCheckAsync + Sec | 268-386 | AdvisorClient (локальная модель) | остаётся: Run требует модель, тест без окна невозможен |
| Program.RunJournalPrint: печать журнала сеанса | 388-419 | SessionJournal, Console, файл | выносится, JournalPrint.cs |
| Program.RepoRoot: корень репозитория | 421-431 | DirectoryInfo | остаётся (нужен диспетчеру) |

Выбор: три изолированные сущности без окна: Options (разбор CLI, чистая логика, первым), SceneCheck и JournalPrint (консольные режимы запуска с кодами возврата, зависят только от файла и Console). Схема имен следует существующему шаблону проекта (FrameScan, StatsTable, StopPoseScan: класс с методом Run).

## План

- Вынести: Options.cs, SceneCheck.cs, JournalPrint.cs в tools/player_trial/, namespace PlayerTrial (как у всех файлов папки).
- Program.cs: вызовы в Main меняются на SceneCheck.Run(RepoRoot(), opts.SceneCheckPath) и JournalPrint.Run(RepoRoot(), opts.JournalPrint!); удаляются using System.Text.RegularExpressions и using DanceLab.Core.Scene; поведение и коды возврата не меняются.
- Цель: в Program.cs осталось не больше 400 строк кода (счётчик locfile.cjs).
- Тесты: internal-типы, tests/DanceLab.View.Tests/, без окна: OptionsTests (8 фактов), SceneCheckTests (3 факта, валидный файл сцены через SceneStore.Save + SceneStoreState.Empty-подобная конструкция), JournalPrintTests (3 факта по кодам возврата; захват консоли ненадёжен: метод при перенаправленном stdout подменяет Console.Out, поэтому проверяются только коды).

## Ход работы

- Прочитаны оба брифа, создан файл отчёта.
- Program.cs прочитан целиком (один раз), таблица сущностей составлена.
- Факты проекта подтверждены: InternalsVisibleTo("DanceLab.View.Tests"), тестовый проект ссылается на PlayerTrial.csproj, имена SceneCheck/JournalPrint свободны, все файлы папки в namespace PlayerTrial, SceneStore.Save/Load и SessionJournal.Print публичные, базовый LOC Program.cs = 647.
- Созданы файлы: tools/player_trial/Options.cs, tools/player_trial/SceneCheck.cs, tools/player_trial/JournalPrint.cs. Код перенесён слово в слово; изменения только оговорённые брифом: шапка-комментарий, usings, сигнатуры Run(string root, ...) вместо приватных методов Program с RepoRoot() внутри, вызовы в Main: SceneCheck.Run(RepoRoot(), opts.SceneCheckPath), JournalPrint.Run(RepoRoot(), opts.JournalPrint!). Из Program.cs удалены using System.Text.RegularExpressions и using DanceLab.Core.Scene. BOM в файлах проекта нет, новые файлы согласованы.
- Созданы тесты: tests/DanceLab.View.Tests/OptionsTests.cs (8 фактов), SceneCheckTests.cs (3 факта: коды возврата 1/1/0, разрешение пути, вывод через перехват Console.Out, валидный файл сцены через SceneStore.Save), JournalPrintTests.cs (4 факта по кодам возврата и разрешению пути от корня; вывод не перехватывается, потому что метод при перенаправленном stdout подменяет Console.Out). Обе консольные классы в одной коллекции player-trial-console для последовательного запуска.
- Промежуточные размеры (locfile, строк кода): Program.cs 250 (было 647, цель ≤400 выполнена), Options.cs 324, SceneCheck.cs 66, JournalPrint.cs 29.
- Запущена проверка копии: bash /c/work/dancelab/.pm/copy_check.sh s40-program T111f8sg3 (сборка решения + все тесты).

## Итог

Сборка: build exit 0, ошибок 0 (grep error = 0). Строки Passed! из проверки:

- Passed! - Failed: 0, Passed: 1148, Skipped: 0, Total: 1148 - DanceLab.View.Tests.dll (net48)
- Passed! - Failed: 0, Passed: 922, Skipped: 2, Total: 924 - DanceLab.Core.Tests.dll (net48)
- Passed! - Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests.dll (net48)
- Passed! - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll (net48)
- test exit 0, build exit 0

DanceLab.View.Tests: было 1133 тестов, стало 1148, рост ровно 15 = 8 (OptionsTests) + 3 (SceneCheckTests) + 4 (JournalPrintTests). Прежние тесты не менялись (ни один существующий файл тестов не редактировался); прямой замер базовой линии до правок не выполнялся, 1133 выводится как 1148 - 15.

### Таблица размеров (locfile, строк кода, до и после)

| Файл | До | После |
|---|---|---|
| tools/player_trial/Program.cs | 647 | 250 |
| tools/player_trial/Options.cs | - | 324 |
| tools/player_trial/SceneCheck.cs | - | 66 |
| tools/player_trial/JournalPrint.cs | - | 29 |
| tests/DanceLab.View.Tests/OptionsTests.cs | - | 96 |
| tests/DanceLab.View.Tests/SceneCheckTests.cs | - | 62 |
| tests/DanceLab.View.Tests/JournalPrintTests.cs | - | 56 |

### Ответ на вопрос «необходимо ли?» для файлов длиннее 200

- Program.cs 250 (частный бриф задаёт предел ≤400 для этого шага): остались Main с диспетчерской цепочкой и кодами возврата (43), RunTourSet (63 с доком), RunScan (34), RunStats (14), RunAdvisorCheck + RunAdvisorCheckAsync + Sec (119), RepoRoot (11). Не вынесено сейчас: RunAdvisorCheck требует установленной локальной модели (тест без окна невозможен, фактами покрыть нельзя), остальное по плану выносят следующие задачи цепочки в этой же копии; дробить дальше в этой задаче значило бы выйти за её контракт.
- Options.cs 324: это одна сущность (тип-контейнер ключей + Parse); дальнейшее дробление было бы разрезанием одного класса по порядку файла, что правилом владельца не считается дроблением на сущности. Перечень соответствий: свойства и перечни состояний (139), WithSeq (40), Parse (316 строк исходника, ~200 LOC), ParseDoubleList (23). Вопрос оставлен ПМ.

### Неверно или неточно

- Прямого замера числа тестов DanceLab.View.Tests до правок нет (базовая линия 1133 получена вычитанием 15 новых фактов из итога 1148; все 15 фактов зелёные, Failed: 0, Skipped: 0).
- В JournalPrintTests вывод метода не проверяется (только коды возврата): при перенаправленном stdout RunJournalPrint подменяет Console.Out на UTF-8 поверх стандартного дескриптора (перенесено слово в слово, менять поведение нельзя), поэтому перехват вывода в тесте ненадёжен; текст печати покрывают существующие SessionJournalTests.

### Пропущено

Нет.
