# К16-cat2: читатели таблицы показателей, три помощника каталога и вторая половина сценария каталога

- Копия: `C:\work\dancelab-wt\k16cat2`, ветка `k16cat2`, HEAD `be563e3`
- Время начала: 2026-12-22 15:34, окончания: 2026-12-22 16:05
- Бриф: `.pm/task.md`, план: `knowledge/status/reports/arch-facts-regression-drivers-split.md` (раздел 5.3)

## Что сделано

1. CatalogStatsTable.cs (новый, `tools/player_trial/Regression/`): `internal static class CatalogStatsTable`, три метода `public static` — `DurationFromStatsTable(string seq, string statsPath, CultureInfo inv)`, `StarsFromStatsTable(string seq, string statsPath)`, `DurationSecFromStatsTable(string seq, string statsPath)`. Тела из корня слово в слово, замены: `File.ReadAllLines(RepoPath("data/derived/trial/stats.tsv"))` → `File.ReadAllLines(statsPath)`, `double.TryParse(..., CultureInfo.InvariantCulture, ...)` не тронут.
2. Три помощника каталога переехали из `Drivers.cs` в `CatalogUi.cs`: `DismissPreviewOffer()`, `OpenStyleFromMenu(string genreName)`, `EntryTypeNo(string seq)` — `public`, с их комментариями (оба `<summary>` блока `OpenStyleFromMenu` — описания сценария и пути к записям стиля — переехали вместе с методом). Тела слово в слово: `shell` → `window.shell`, `preGame` → `window.preGame`, `catalog` → `window.CatalogForChecks`, `FindButtonByText` → `MainWindow.FindButtonByText`. Из `Drivers.cs` сняты. Проверка потребителей (grep по `tools/`): кроме сценария каталога их никто не зовёт — перенос разрешён брифом.
3. CatalogRingCardsRegression.cs (новый): `internal sealed class`, конструктор `(MainWindow window, RegressionChecks checks, CatalogUi ui, Uri? sourceBefore8, string? musicFileBefore8, string statsPath, CultureInfo inv)`, метод `public async Task Run()`. Группа: три локальные функции `RingButton`/`CenterXOf`/`CenterYOf` (остались локальными функциями `Run`, тела без изменений, кроме `window.ringButtons`) + кольцо ракурсов + шаги 9-13, включая локальную статическую функцию `StarCount` (переехала со шагом 10). 11 `Assert(`, 8 `Say(`.
4. CatalogRunsRegression.cs (новый): `internal sealed class`, конструктор `(MainWindow window, RegressionChecks checks, CatalogUi ui, CultureInfo inv)`, метод `public async Task Run()`. Шаги 14, 16, 15, 17. 4 `Assert(`, 6 `Say(`.
5. Корень `CatalogRegression.cs`: внутри try после `await browse.Run();` пять строк по брифу (`statsPath`, создание и запуск `ringCards`, создание и запуск `runs`); три читателя таблицы сняты; пересылки `OpenCard`, `IsSelected`, `FindButtonStartingWith` сняты (корень их больше не зовёт); пересылка `void Assert(...)` снята (в корне не осталось ни одного `Assert(` — иначе CS8321, сборка требует 0 предупреждений); пересылка `void Say(...)` осталась (catch и финал её зовут). Catch и финал (RESULT, SetStatus, Close) не тронуты.
6. Окно (`MainWindow.cs`, `MainWindow.Views.cs`, `MainWindow.Card.cs`, `Regression/Drivers.cs`): открыты `SwitchAngle`, `BackToLibrary`, статические `YawRad`, `FindTextBlockByText`, `VoiceFixturePath`, `ReadWavPcm16`, поля только для чтения `voice` и `ghost`, статический `RepoPath` (компилятор: его зовут тела шагов 14 и 17) — все с комментарием `// internal: Regression/CatalogRingCardsRegression, CatalogRunsRegression, CatalogUi (К16-cat2)`; добавлены три свойства только для чтения `MediaOkForChecks`, `VideoOkForChecks`, `CatalogForChecks` рядом с полями. Изменяемые поля `mediaOk`, `videoOk`, `catalog`, `cardSeq`, `stage`, `track`, `currentMusicFile` остались `private`.

Концы строк: все затронутые файлы CRLF, UTF-8 без BOM, перевод строки в конце файла (проверено скриптом `.pm/count_loc.cjs`); три новых файла нормализованы до CRLF после создания.

## Таблица замен (тела перенесены слово в слово, кроме перечисленного)

| Было (корень/Drivers.cs) | Стало | Где |
|---|---|---|
| `Assert(` / `Say(` | `checks.Assert(` / `checks.Say(` | CatalogRingCards, CatalogRuns |
| `shell`, `preGame`, `game`, `media`, `videoPanel`, `ghostPanel`, `ghost`, `voice`, `ringButtons` | `window.<имя>` | CatalogRingCards, CatalogRuns, CatalogUi |
| `cardSeq`, `stage`, `track`, `currentMusicFile` | `window.CardSeqForChecks` / `StageForChecks` / `TrackForChecks` / `CurrentMusicFileForChecks` | CatalogRingCards, CatalogRuns |
| `mediaOk`, `videoOk`, `catalog` | `window.MediaOkForChecks` / `VideoOkForChecks` / `CatalogForChecks` (новые свойства) | CatalogRingCards, CatalogRuns, CatalogUi |
| `browse.SourceBefore8`, `browse.MusicFileBefore8` | параметры конструктора `sourceBefore8`, `musicFileBefore8` | CatalogRingCards |
| `OpenCard(`, `IsSelected(`, `FindButtonStartingWith(`, `DismissPreviewOffer(`, `OpenStyleFromMenu(`, `EntryTypeNo(` | `ui.<Имя>(` | CatalogRingCards, CatalogRuns |
| `FindButtonByText(`, `FindCardByTitle(`, `FindTextBlockByText(`, `WaitFor(`, `YawRad(`, `VoiceFixturePath(`, `ReadWavPcm16(`, `RepoPath(` | `MainWindow.<Имя>(` | CatalogRingCards, CatalogRuns, CatalogUi |
| `SwitchAngle(`, `BackToLibrary(` | `window.<Имя>(` | CatalogRingCards, CatalogRuns |
| `DurationSecFromStatsTable("…")`, `StarsFromStatsTable("…")`, `DurationFromStatsTable("…")` | `CatalogStatsTable.<Имя>("…", statsPath)` (у первого ещё `, inv`) | CatalogRingCards |
| `File.ReadAllLines(RepoPath("data/derived/trial/stats.tsv"))` | `File.ReadAllLines(statsPath)` | CatalogStatsTable |
| `private` (7 членов окна) | `internal` с комментарием | окно, Drivers.cs |

Точки вызова в корне: три читателя и три пересылки сняты (корень их не зовёт), остальные вызовы корня не менялись; тела шагов переехали, вызовы `browse.Run()` и финал на месте.

## Числа доказательства (правило 5, скрипты в `.pm` копии)

- (а) Вызовы `Assert(`/`Say(` (`.pm/verify_calls.cjs`, сравнение мультимножеств «до» = HEAD через `git show`, «после» = шесть файлов каталога, к «до» применены разрешённые замены): перенесённые тела 29 = 29 (Assert 15, Say 14) — совпадают имена и тексты; оставшиеся в корне+browse 40 = 40 (Assert 25, Say 15) — совпадают. Всего 69 = 69: `Assert(` 40, `Say(` с литералом 29 — те же, что после C1 (ожидание брифа). По файлам после: CatalogRegression Assert=0/Say=5 (3 с литералом: старт, catch, RESULT), CatalogBrowseRegression 25/12, CatalogRingCards 11/8, CatalogRuns 4/6, CatalogUi 0/0, CatalogStatsTable 0/0. Снимок до: `.pm/catalog_calls_before.txt`, `.pm/drivers_calls_before.txt`.
- (б) Строки снятых тел (`.pm/verify_transfer.cjs`, каждая непустая строка диапазона ищется в новом файле дословно или после разрешённых замен; замены внутри строковых литералов не делаются):
  - CatalogStatsTable (читатели, 52-96): снято 40 — дословно 34 — после замен 6 — не найдено 0;
  - CatalogUi (DismissPreviewOffer, 38-58): снято 19 — дословно 15 — после замен 4 — не найдено 0;
  - CatalogUi (OpenStyleFromMenu, 267-303): снято 35 — дословно 23 — после замен 12 — не найдено 0;
  - CatalogUi (EntryTypeNo, 306-310): снято 5 — дословно 3 — после замен 2 — не найдено 0;
  - CatalogRingCardsRegression (кольцо + шаги 9-13, 113-335): снято 212 — дословно 88 — после замен 124 — не найдено 0;
  - CatalogRunsRegression (шаги 14-17, 337-465): снято 125 — дословно 44 — после замен 81 — не найдено 0.
  - Итого: снято 436, дословно 207, после замен 229, не найдено 0.
- (в) Строки кода (`.pm/count_loc.cjs`: непустые строки без строк-комментариев):
  - `CatalogRegression.cs` 409 → 65 (бриф: около 95; меньше, потому что сняты также пересылка Assert и три пересылки помощников по указанию брифа «если не зовёт — сними»);
  - `CatalogStatsTable.cs` 47 (около 45 — совпало);
  - `CatalogUi.cs` 52 → 92 (около 100 — совпало с точностью до оценки);
  - `CatalogRingCardsRegression.cs` 234 (бриф: около 175 — не подтвердил, см. ниже);
  - `CatalogRunsRegression.cs` 139 (бриф: около 105 — не подтвердил, см. ниже);
  - `Drivers.cs` 323 → 285 (около 290 — совпало).
  - Справочно: `CatalogBrowseRegression.cs` 302 (не менялся).

## Числа сборки и тестов

- Сборка `dotnet build DanceLab.sln -v q -nologo -p:NuitrackNet=…`: ошибок 0, предупреждений 0 (дважды: после правок и после нормализации концов строк).
- Тесты `DOTNET_CLI_UI_LANGUAGE=en dotnet test DanceLab.sln --no-build -p:NuitrackNet=…`: View 808 (не пройдено 0), Core 602 всего (600 пройдено, 2 пропущено) — ожидания брифа совпали; попутно зелёные Capture 57/57 и Voice 9+1 пропуск.

## Поля окна, которые читают перенесённые группы (правило 9)

| Поле | Читается через | Переписывается ли по ходу прогона |
|---|---|---|
| `catalog` | `window.CatalogForChecks` (новое) | да: `MainWindow.Startup.cs:72,79` (загрузка), `UiRegression.cs:973`, сеттер `IRecordCardHost.Catalog` (`MainWindow.Card.cs`) |
| `cardSeq` | `window.CardSeqForChecks` (есть с R1) | да: `Features/RecordCardFeature.cs:320` |
| `stage` | `window.StageForChecks` (есть с R1) | да: `Features/LoginFeature.cs:129` |
| `track` | `window.TrackForChecks` (есть с R1) | да: `Features/RecordCardFeature.cs:453,474` |
| `currentMusicFile` | `window.CurrentMusicFileForChecks` (есть с cat1) | да: `Features/RecordCardFeature.cs:451,565` |
| `mediaOk` | `window.MediaOkForChecks` (новое) | да: `MainWindow.cs:1246`, `Features/RecordCardFeature.cs:448` |
| `videoOk` | `window.VideoOkForChecks` (новое) | да: `Features/RecordCardFeature.cs:523,531` |
| `opts` | `window.OptsForChecks` (корень, строка «старт») | переписывается в сценариях через WithSeq; в каталоге только читается |

Ни одно из этих значений не скопировано в поле нового класса: снимки шага 8 (`sourceBefore8`, `musicFileBefore8`) — единственные, что по брифу фиксируются в конструкторе класса; корень передаёт значения `browse.SourceBefore8` и `browse.MusicFileBefore8` на момент создания, дальше они не меняются.

## Открытые члены окна (правило 4)

- `SwitchAngle` (MainWindow.Views.cs), `BackToLibrary` (MainWindow.Card.cs), статические `YawRad` (MainWindow.Views.cs), `FindTextBlockByText`, `VoiceFixturePath`, `ReadWavPcm16`, `RepoPath` (Drivers.cs) — `internal` с комментарием `// internal: Regression/CatalogRingCardsRegression, CatalogRunsRegression, CatalogUi (К16-cat2)`;
- поля только для чтения `voice`, `ghost` (MainWindow.cs) — `internal readonly`, тот же комментарий;
- новые свойства только для чтения: `MediaOkForChecks`, `VideoOkForChecks`, `CatalogForChecks` (рядом с полями `mediaOk`, `videoOk`, `catalog`);
- уже открытые раньше, не менялись: `shell`, `preGame`, `game`, `media`, `videoPanel`, `ghostPanel`, `ringButtons`, `FindCardByTitle`, `WaitFor`, `FindButtonByText`, `CountCardTitles`, `StageForChecks`, `TrackForChecks`, `CardSeqForChecks`, `CurrentMusicFileForChecks`.
- Изменяемые поля остались `private`: `mediaOk`, `videoOk`, `catalog`, `cardSeq`, `stage`, `track`, `currentMusicFile`.

## Что не подтвердил

- Строки кода двух новых сценарных файлов: бриф ожидал около 175 (`CatalogRingCardsRegression.cs`) и около 105 (`CatalogRunsRegression.cs`), счётчик даёт 234 и 139. Перенесённые тела составляют 212 и 125 строк кода (замер по диапазонам 113-335 и 337-465 корня на HEAD) — то есть ожидание плана меньше фактического объёма перенесённых тел; в предел вложиться без правки тел нельзя. Оценки остальных четырёх файлов совпали.
- Корень 65 вместо «около 95»: вместе с телами по брифу сняты пересылка `Assert` и три пересылки помощников, которые корень после переноса не зовёт (иначе — предупреждение CS8321 при требовании «предупреждений 0»).
- Живой прогон catalog с окном не делался (запрещено брифом); совпадение журнала подтверждается сверкой мультимножеств вызовов и строк тел — поведенческая приёмка за ведущим после слияния.

## Скрипты доказательства (в `.pm` копии, воспроизводимы)

- `.pm/catalog_calls_before.txt`, `.pm/drivers_calls_before.txt` — снимки вызовов до задачи;
- `.pm/before/` — версии файлов на HEAD (`git show`, только чтение);
- `.pm/extract_calls.cjs`, `.pm/verify_calls.cjs` — сверка мультимножеств `Assert(`/`Say(`;
- `.pm/verify_transfer.cjs` — сверка строк тел «дословно / после замен / не найдено»;
- `.pm/count_loc.cjs` — счётчик строк кода, CRLF/BOM/конечный перевод строки.
