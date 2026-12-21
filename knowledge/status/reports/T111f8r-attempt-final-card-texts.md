# T111f8r: тексты итоговой карточки — статический класс FinalCardTexts

## Ход работы

- 22:32 — Прочитал исходники: `ShowFinalOverlayCore` (1443–1491), `ShowFinalOverlayDuoCore` (1509–1542), контракты `IAttemptBody`/`IAttemptDuoRun` (358–389), `GameChrome.DuoFinalColumn` (GameChrome.cs 1186–1195, public nested, поля Name/Title/Big/Stats). Имя `FinalCardTexts` в tools/ и tests/ свободно — беру его. Папка `tools/player_trial/Attempt/` уже есть.
- 22:32 — Подсчёт строк кода скриптом (без пустых и строк-комментариев): AttemptFeature.cs до правки — 1311, совпадает с брифом, метод подсчёта верен.
- 22:32 — Допущение проверено: `CoverageSum`/`CoverageCount` — открытые поля в `UserBody.cs` (строки 33, 35; `PlayerRun` наследует), адаптеры в `MainWindow.Play.cs` (128–129 для IAttemptBody, 142–143 для IAttemptDuoRun) — чистые проходы `get => body/run.CoverageSum/Count`. Чтение ничего не меняет — подтверждено.
- 22:32 — Пишу `tools/player_trial/Attempt/FinalCardTexts.cs`, правлю фичу, затем тесты.
- 22:33 — Файлы готовы: `FinalCardTexts.cs` (Solo + Duo, тела слово в слово, замены только по брифу; в Duo ещё выпала строка `var isGame = uiMode == UiMode.Game;` — член фичи, в сигнатуру Duo не входит), `AttemptFeature.cs` (обе группы показа вызывают FinalCardTexts, XML-комментарии дополнены), `FinalCardTextsTests.cs` (8 фактов, заглушка `StubAttemptDuoRun` из AttemptFeatureTests переиспользована — она удобна). Концы строк приведены к CRLF, UTF-8 без BOM — проверено скриптом.
- 22:33 — Строки кода (без пустых и комментариев): AttemptFeature.cs 1311 → 1260; FinalCardTexts.cs 72 (около 60 в брифе — перебор за счёт двухстрочных сигнатур и return); FinalCardTextsTests.cs 99 (лимит 150). Запускаю сборку решения.
- 22:34 — Сборка: первый прогон — 1 ошибка CS0246 (TrialScore) в FinalCardTexts.cs: пропущен `using DanceLab.Core.Canonical;`, добавил. Финальный прогон: ошибок 0, предупреждений 0.
- 22:35 — Тесты решения одним вызовом (dotnet test по sln, ключ NuitrackNet): exit 0. View 717 всего, не пройдено 0 (709 прежних + 8 новых); Core 581 всего (579 пройдено, 2 пропущены — владельческие fixture-факты Owner*, не пройдено 0); Capture 57 всего, не пройдено 0; Voice 10 всего (9 пройдено, 1 пропущен, не пройдено 0). Совпадает с ожиданием брифа.
- 22:35 — Концы строк всех новых и изменённых файлов перепроверены после правок: CRLF, UTF-8 без BOM.

## Итог

### Что сделано

1. Новый файл `tools/player_trial/Attempt/FinalCardTexts.cs` (папка Attempt уже существовала): `internal static class FinalCardTexts`, пространство имён `PlayerTrial`. Имя `FinalCardTexts` в решении свободно (grep по tools/ и tests/ до правки — 0 вхождений), `AttemptFinalCardTexts` не понадобился. Два метода:
   - `Solo(bool isGame, TrialScore? score, double coverageSum, int coverageCount, double finalDurationSec)` — тело прежнего `ShowFinalOverlayCore` от `string title, total, stats;` до конца ветки `else` слово в слово; в конце `return (title, total, stats, totalFontSize);`. Тексты, размеры 32/40/72, форматы «0» и `@"mm\:ss"`, `Environment.NewLine`, комментарий про размер 88 — без изменений.
   - `Duo(IReadOnlyList<IAttemptDuoRun> runs, double finalDurationSec)` — тело прежнего `ShowFinalOverlayDuoCore` от `var inv = CultureInfo.InvariantCulture;` до строки `var duration = …` слово в слово; в конце `return (columns, duration);`. Описание карточки вдвоём из XML-комментария фичи перенесено в комментарий метода.
2. `tools/player_trial/Features/AttemptFeature.cs`: в обоих ядрах итога построение текстов заменено деконструкцией вызова `FinalCardTexts`, показ остался без изменений (`SetFinalCard`, `SetFinalCardVisible`, ветка с двумя `ShowFinal`, `SetFinalDuoCard`, `SetFinalLayout`, `ShowFinalDuo`, `finalShown`); XML-комментарии обоих методов дополнены по одному предложению (тексты строит `FinalCardTexts`). Остальные методы и поля фичи не тронуты; `GameChrome.cs`, контракты, `.csproj` не менялись.
3. Новый файл `tests/DanceLab.View.Tests/FinalCardTextsTests.cs`: 8 фактов `[Fact]` без окна и без STA (99 строк кода, лимит 150): соло без оценки в игре (титул, подсказка про сенсор, 32, «Старт»/«К трекам»); без оценки в отладке («без оценки», 40, две строки); с оценкой («Трек пройден», «46%» — округление «0», 72, точная строка статистики с «Грубые ошибки: 3», «Покрытие: 75%», «Длительность: 02:05»); среднее покрытие по накопителям (1,5/2); нулевой счётчик — `score.Coverage` (83%); Duo — две колонки (имена, заголовки, «46%»/«72%», точные строки статистики обеих); игрок без оценки («Трек закончен», «Игрока не видели»); общая длительность («Длительность: 01:15»). Заглушка `StubAttemptDuoRun` из `AttemptFeatureTests.cs` переиспользована (она удобна: те же settable-свойства).

### Список замен в строках

- `ShowFinalOverlayCore`: удалены строки 1448–1477 прежнего файла (от `string title, total, stats;` до конца ветки `else`); вместо них строка 1449: `var (title, total, stats, totalFontSize) = FinalCardTexts.Solo(isGame, score, coverageSum, coverageCount, finalDurationSec);`. Внутри перенесённого тела замен нет: `var coverage = coverageCount > 0 ? coverageSum / coverageCount : score.Coverage;` — как есть (теперь параметры с теми же именами).
- `ShowFinalOverlayDuoCore`: удалены строки 1511–1536 (от `var inv` до `var duration`); вместо них строка 1485: `var (columns, duration) = FinalCardTexts.Duo(duoPlayers, finalDurationSec);`. Замены в перенесённом теле: одна, по брифу — `var run = duoPlayers[i];` → `var run = runs[i];`. Ещё одна строка диапазона не переносилась: `var isGame = uiMode == UiMode.Game;` — член фичи (`host.UiMode`), в сигнатуру Duo по брифу не входит и текстами не используется; она осталась во фиче.
- Остальное: добавлены `using DanceLab.Core.Canonical;` в FinalCardTexts.cs (для `TrialScore`); по одному предложению в XML-комментарии `ShowFinalOverlayCore` и `ShowFinalOverlayDuoCore`.

### Таблица «файл — строки кода» (без пустых строк и комментариев)

| Файл | Строк кода |
| --- | --- |
| tools/player_trial/Features/AttemptFeature.cs | 1311 → 1260 (ожидание около 1266) |
| tools/player_trial/Attempt/FinalCardTexts.cs | 73 (ожидание около 60; перебор — двухстрочные сигнатуры и return обоих методов) |
| tests/DanceLab.View.Tests/FinalCardTextsTests.cs | 99 (лимит 150) |

### Сборка и тесты (копия C:/work/dancelab-wt/af3, ключ NuitrackNet из основной папки)

- Сборка `dotnet build DanceLab.sln -v q -nologo -p:NuitrackNet=…`: ошибок 0, предупреждений 0 (первый прогон: 1 ошибка CS0246 — пропущенный using, исправлен, см. ход работы).
- Тесты `dotnet test DanceLab.sln -p:NuitrackNet=…` одним вызовом: не пройдено 0.
  - DanceLab.View.Tests: всего 717, пройдено 717 (709 прежних + 8 новых — совпадает с ожиданием).
  - DanceLab.Core.Tests: всего 581, пройдено 579, пропущено 2 (Owner-fixture, не пройдено 0) — ожидание 581.
  - DanceLab.Capture.Tests: всего 57, пройдено 57 — ожидание 57.
  - DanceLab.Voice.Tests: всего 10, пройдено 9, пропущено 1 (fixture), не пройдено 0 — ожидание 10.
- Концы строк: все новые и изменённые файлы — CRLF, UTF-8 без BOM (скрипт-проверка после всех правок; отчёт — тоже).

### Подтверждение допущения

Чтение `CoverageSum`/`CoverageCount` ничего не меняет — подтверждено: в окне это открытые поля (`UserBody.cs`, строки 33 и 35; `PlayerRun` наследует), адаптеры в `MainWindow.Play.cs` — чистые проходы (строки 128–129: `get => body.CoverageSum/…Count` для `IAttemptBody`; 142–143: `get => run.CoverageSum/…Count` для `IAttemptDuoRun`). Уточнение к брифу: для `soloBody` реализация в окне — тип `UserBody` (адаптер AttemptBodyAdapter), тип `PlayerRun` — это игрок пары; оба хранят те же поля, вывод не меняется. Читаются теперь и при отсутствии оценки — безопасно.

### Что не подтвердил / проблемы

- Не подтвердил только оценку «FinalCardTexts.cs около 60 строк кода» — фактически 73; на поведение и лимиты (AttemptFeature ≤ 200 — правило из спеки касается каждого файла, 73 укладываются) не влияет. Регрессии и окна не запускал — по брифу. Прочего расхождения с брифом нет.



