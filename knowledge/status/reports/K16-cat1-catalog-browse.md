# К16-cat1 (C1): помощники каталога и сценарий просмотра каталога

Задача C1 цепочки К16. Источник: `tools/player_trial/Regression/CatalogRegression.cs`,
метод `RunCatalogRegression` (713 строк кода). План: `arch-facts-regression-drivers-split.md`, разделы 3–6.

## Сделал

1. `tools/player_trial/Regression/CatalogUi.cs` — новый, `internal sealed class CatalogUi`
   (конструктор: окно): `Tr`, `OpenCard`, `IsSelected`, `FindButtonStartingWith` — тела локальных
   функций корня слово в слово (32 строки тел; члены класса публичные, тело Tr читает
   `window.TrackForChecks` — та же замена, что в К16-b). 52 строки кода (ожидалось 25–35:
   четыре слова-в-слово тела — уже 32 строки кода, плюс каркас класса).
2. `tools/player_trial/Regression/CatalogBrowseRegression.cs` — новый,
   `internal sealed class CatalogBrowseRegression`, один метод `async Task Run()`:
   первая половина сценария «просмотр каталога» (исходные строки 147–473: каталог стилей,
   записи, карточка, «Ракурс», стрелка и словарь меток). 304 строки кода (ожидалось ~300).
   Конструктор: окно, `RegressionChecks checks`, `CatalogUi ui`, `CultureInfo inv`, `Options opts`.
3. Корень `RunCatalogRegression`: 713 → 409 строк кода. На месте стержня —
   `var checks = new RegressionChecks(log, journal: null); var failures = checks.Failures;`
   и две однострочные пересылки `Say`/`Assert`; на месте трёх помощников — однострочные
   пересылки в `ui.*`; на месте первой половины сценария — создание `CatalogBrowseRegression`
   и `await browse.Run()` на прежнем месте (порядок шагов не меняется). Три читателя таблицы
   статистики и вторая половина сценария (с `RingButton`, `CenterXOf`, `CenterYOf`) остались в
   корне без изменений.
4. Члены окна: 6 полей/членов стали `internal`, 5 новых свойств только для чтения (ниже).

### Решение по границе сегмента (отклонение от буквы брифа, по компиляции)

Бриф: сегмент «до строки перед объявлением CenterXOf» — строка перед `CenterXOf` (475) это
объявление `Button RingButton(string tag)` (474). RingButton используется только второй
половиной (строки 477–488, остаются в корне), его 8 мест вызова менять нельзя (правило 3),
у CatalogBrowseRegression один метод Run() — пересылка невозможна. Поэтому сегмент —
строки 147–473, RingButton остаётся в корне рядом с CenterXOf/CenterYOf (их уносит
следующая задача цепочки).

### Пересылка Tr в корне не оставлена

Оба вызова `Tr()` (строки 426/430) ушли в перенесённый сегмент; в корне вызывающих не
осталось. Оставленная пересылка была бы неиспользуемой локальной функцией — CS8321, а с
`TreatWarningsAsErrors` в `Directory.Build.props` это ошибка сборки и нарушение требования
«предупреждений 0».

### Сверка тела Assert со стержнем (обязательна перед заменой)

Скрипт `.pm/compare_assert.cjs`: тело `Assert` каталога совпадает с `RegressionChecks.Assert`
после снятия строки `journal?.Reason("регрессия")` и замены имени `failures.Add` на
`Failures.Add` (два отличия; проверка вторым контуром, партия 35); при `journal: null` строка
причины ничего не делает. `Say` обеих сторон — `log.Say(line)`, идентично.
Стержень подключён; `RegressionChecks.cs` задачей не менялся (нет в `git status`).

## Таблица замен в перенесённых телах

| Было (сегмент/помощники) | Стало | Основание |
|---|---|---|
| `Say(…)` / `Assert(…)` | `checks.Say(…)` / `checks.Assert(…)` | журнал через стержень |
| `shell.`, `preGame.`, `media.`, `videoPanel`, `ghostPanel`, `game.`, `ringButtons` | `window.…` | члены окна через окно |
| `CollectGestureTargets(`, `OnGestureShake(`, `RingArrowElement` | `window.…` | члены окна через окно |
| `CountCardTitles(`, `FindCardByTitle(`, `WaitFor(`, `FindButtonByText(` | `MainWindow.…` | static-члены окна |
| `RingArrowToolTip` | `MainWindow.RingArrowToolTip` | const — только по имени типа (CS0176); комментарий на месте |
| `OpenCard(`, `IsSelected(`, `Tr()` | `ui.OpenCard(`, `ui.IsSelected(`, `ui.Tr()` | четыре помощника через ui |
| `cardSeq`, `viewCount`, `secondViewCamera`, `appearancePath`, `currentMusicFile` | `window.CardSeqForChecks`, `ViewCountForChecks`, `SecondViewCameraForChecks`, `AppearancePathForChecks`, `CurrentMusicFileForChecks` | изменяемые поля состояния — private, чтение через свойства |
| `stage`, `track` | `window.StageForChecks`, `window.TrackForChecks` | свойства из задачи R1, новых не заводилось |
| `opts.Seq` | без изменений | opts — параметр конструктора (тот же объект) |
| `var sourceBefore8 = …` / `var musicFileBefore8 = …` | `sourceBefore8 = …` / `musicFileBefore8 = …` (поля класса) | переменные-полусловины читаются корнем |
| литералы проверок | без изменений ни в одном символе | защита литералов скриптом |

Замены выполнялись скриптом (`.pm/generate.cjs`) с разбором строки на код/литералы/комментарии:
строковые литералы и комментарии не трогаются (скан-контроль в генераторе — чисто).

## Захваченные переменные между половинами

Сегмент создаёт, вторая половина читает: `sourceBefore8` (тип `Uri?`, `media.Source`) и
`musicFileBefore8` (`string?`) — поля CatalogBrowseRegression со свойствами только чтения
`SourceBefore8` / `MusicFileBefore8`; корень читает их в шести местах шага 8
(бывшие строки 493–506: `media.Source == browse.SourceBefore8` и т. п.). Других общих
локальных у половин нет. `opts` переназначается (`opts = opts.WithSeq(...)`) только в
PreGameRegression.cs, в прогоне catalog поле окна не переназначается — параметр конструктора
видит тот же объект.

## Члены окна: смена видимости и новые свойства

internal (комментарий `// internal: Regression/CatalogBrowseRegression (К16-cat1)`):
- `MainWindow.cs`: `RingArrowToolTip` (const), `ringButtons`, `media`, `videoPanel`,
  `ghostPanel`, `game` (все readonly — как shell/preGame в К16-b)
- `MainWindow.Input.cs`: `OnGestureShake()`
- `Regression/Drivers.cs`: `CountCardTitles`, `FindCardByTitle`, `WaitFor` (static)

Изменяемые поля состояния остались `private`, добавлены свойства только для чтения
(по образцу `StageForChecks`/`TrackForChecks`): `ViewCountForChecks`,
`AppearancePathForChecks`, `SecondViewCameraForChecks`, `CardSeqForChecks`,
`CurrentMusicFileForChecks`. Для `stage`/`track` новые свойства не заводились.

## Доказательство переноса (скрипты в `.pm` копии)

До задачи сняты снимки: `.pm/literals_before.txt`, `.pm/bodies_before_segment.txt`,
`.pm/bodies_before_helpers.txt`, `.pm/before_metrics.txt`.

(а) Вызовы `Assert(`/`Say(` и литералы (`.pm/compare.cjs`):
- вызовы Assert: до 40 (41 токен минус объявление) — после 40 (корень 15 + browse 25;
  погашены 2 объявления и 1 внутренняя пересылка пересылок);
- вызовы Say с литералом: до 30, из них 29 сценариных + 1 внутри тела Assert — после
  29 сценариных (корень 17 + browse 12) + 1 в RegressionChecks.Assert;
- мультимножество литералов: каталог до 473 — три файла после 465; разница — ровно 8 литералов
  тела локального Assert (`"ASSERT "`, `": "`, `"PASS"`, `"FAIL"`, `" ("` x2, `")"` x2), каждый
  присутствует в RegressionChecks.cs, тело которого совпадает с прежним телом каталога
  (сверка compare_assert.cjs); литералов «только после» — 0.

(б) Строки тел (снято — дословно — после замен — не найдено), сравнение без учёта ведущего
отступа (тела переиндентированы на уровень членов класса, как в К16-b):
- сегмент (browse): снято 268 — дословно 97 — после замен 171 — не найдено 0;
- помощники (CatalogUi): снято 35 — дословно 31 — после замен 4 (три объявления с префиксом
  `public`, строка Tr с заменой track → window.TrackForChecks) — не найдено 0.

(в) Строки кода (непустые, без строк-комментариев): корень 713 → 409;
CatalogBrowseRegression.cs 304; CatalogUi.cs 52.

## Сборка и тесты в копии

- `dotnet build DanceLab.sln -p:NuitrackNet=C:/work/dancelab/data/third_party/nuitrack-sdk/Nuitrack/lib/csharp/nuitrack.net.dll`
  — ошибок 0, предупреждений 0 (первый прогон дал 5 ошибок: тип `media.Source` — `Uri`, а не
  `ImageSource`, и const по ссылке на экземпляр — исправлены, финальный прогон 0/0).
- `dotnet test tests/DanceLab.View.Tests` — не пройдено 0, пройдено 792, всего 792 (ожидалось 792).
- `dotnet test tests/DanceLab.Core.Tests` — не пройдено 0, пройдено 592, пропущено 2, всего 594
  (ожидалось 594). До задачи тесты в копии не запускались: бриф задаёт ожидаемые числа
  (792/594) как базель, оба совпали; player_trial тестами не ссылается.
- Прогон с окном не выполнялся (запрещено брифом), окно игры не запускалось.

## Формат файлов

Все затронутые .cs — CRLF, UTF-8 без BOM, перевод строки в конце файла (проверено скриптом).

## Не подтвердил / проблемы

1. Ожидание «CatalogUi.cs 25–35 строк кода» не достижимо при переносе четырёх тел слово в
   слово: тела — уже 32 строки кода, файл 52. Другое разрезание не предлагаю.
2. Граница сегмента сдвинута на одну строку против буквы брифа: RingButton (474) остался в
   корне — перенос ломал бы компиляцию корня и запрет на смену точек вызова (см. выше).
3. Поведение прогона catalog числами (40 проверок протокола, ноль отказов) не подтверждено
   живым прогоном — по брифу его делает ведущий после слияния; подтверждено только
   литеральное равенство тел, счётчиков и порядка шагов.
4. Базель тестов «до задачи» в копии не снимался (рабочее дерево до правок было чистым на
   a8b278a, числа брифа 792/594 совпали с полученными после правок).

## Поправка после слияния

Копия перебазирована на 2a6b3dd (C1 поверх R2): обе задачи добавили свойство
`CardSeqForChecks` — ошибка CS0102 в main. Исправлено в копии:

1. Снято объявление задачи C1 (строка 782, после поля cardSeq); объявление от R2 (строка 851)
   оставлено.
2. Комментарий строки от R2 перечисляет обоих читателей:
   `// internal: Regression/PreGameLoginRegression (К16-d), Regression/CatalogBrowseRegression (К16-cat1), только чтение`.
3. Проверка дублей имён ForChecks по `tools/player_trial/MainWindow*.cs` (grep + uniq -c):
   20 имён, каждое объявлено ровно один раз — StageForChecks, TrackForChecks, CardSeqForChecks,
   ViewCountForChecks, AppearancePathForChecks, SecondViewCameraForChecks,
   CurrentMusicFileForChecks (R1/C1), RitualTForChecks, LeaderTForChecks, RitualMatchForChecks,
   LastRitualStateForChecks, ScenePathForChecks, SceneSetupStageForChecks,
   SceneSetupRoundForChecks, SceneSetupPointForChecks, SceneSetupPlaceForChecks,
   SceneSetupPauseUntilForChecks, RitualDemoForChecks, RitualLastTickUtcForChecks,
   GestureDemoPoseForChecks (R1/R2). Дублей нет.
4. Пересборка с ключом NuitrackNet: ошибок 0, предупреждений 0; тесты View — не пройдено 0,
   пройдено 792; Core — не пройдено 0, пройдено 592, пропущено 2, всего 594.



## Поправка после прогона с окном

Живой прогон каталога (после поправки слияния, сборка чистая) дал отказ шага 7 «Старт»
запускает выбранное исполнение: FAIL (stage=Play, seq=gLO_sBM_cAll_d14_mLO5_ch01,
cardSeq=gLO_sFM_cAll_d14_mLO1_ch09, track=загружен). Причина — ошибка переноса C1: 'opts'
в исходнике был полем окна, которое код карточки переписывает ('opts = opts.WithSeq(...)'),
к моменту проверки; в CatalogBrowseRegression он был параметром конструктора — класс навсегда
получил стартовую запись командной строки, и сравнение с 'gLO_sFM_cAll_d14_mLO1_ch09'
стало проверять устаревшую копию. Текст перенесён слово в слово, но смысл чтения изменился:
читалась копия, а не текущее поле окна.

Исправлено (копия на 687b45f, не коммитилось):

1. MainWindow.cs у поля opts (строка 74) добавлено свойство только чтения
   'internal Options OptsForChecks => opts;' с комментарием '// internal: Regression/CatalogBrowseRegression (К16-cat1), только чтение: поле окна переписывается при смене записи'.
2. CatalogBrowseRegression.cs: сняты параметр 'Options opts' конструктора, поле 'opts'
   и 'this.opts = opts;'; три чтения 'opts.Seq' (Say шага 7 и Assert с его деталями)
   заменены на 'window.OptsForChecks.Seq' — чтение в момент проверки, как прежде
   читалось поле окна. Вхождений 'opts.' в файле: 0; упоминаний 'opts' вообще: 0 (grep).
3. CatalogRegression.cs: из создания CatalogBrowseRegression убран аргумент opts;
   в корне чтения 'opts.' остались только в строке старта (opts.Seq, opts.NoSensor —
   как в исходнике до C1, прежняя строка 55), больше нигде.
4. Проверка остальных параметров конструктора (window, checks, ui, inv) поиском по
   MainWindow*.cs: полей окна с именами checks/ui/inv нет (grep объявлений пуст);
   вхождения 'ui =' — только метод-локаль UiMode в MainWindow.Input.cs (строки 861, 868),
   'inv =' — метод-локали CultureInfo.InvariantCulture (MainWindow.Journal.cs 42/79/121,
   MainWindow.Capture.cs 435, MainWindow.Solver.cs 211); присваиваний 'checks =' в коде окна нет.
   В корне прогона checks/ui/inv — метод-локали, созданные один раз до создания browse
   (inv — неизменяемый CultureInfo.InvariantCulture), переприсваиваний после создания нет:
   класс держит те же ссылки.
5. Сборка с ключом NuitrackNet: ошибок 0, предупреждений 0; тесты View — не пройдено 0,
   пройдено 792; Core — не пройдено 0, пройдено 592, пропущено 2, всего 594.

Живой прогон каталога с окном по-прежнему делает ведущий после слияния — из копии не подтверждён.
