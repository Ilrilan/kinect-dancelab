# T111f8w: управление воспроизведением — семь методов из AttemptFeature в класс AttemptPlayback

## Ход работы

07:18 — начато: читаю AttemptFeature.cs, PlayState.cs, образец IRecordCardClock.

07:24 — прочитаны AttemptFeature.cs (1510 строк), PlayState.cs, IAttemptHost.cs, IAttemptView.cs, PlaySteps.cs, UiMode.cs, StubAttemptView.cs, тесты AttemptFeatureTests; InternalsVisibleTo подтверждён. Пишу Attempt/AttemptPlayback.cs.

07:33 — написаны Attempt/AttemptPlayback.cs (два типа: IPlaybackOwner, AttemptPlayback), правки AttemptFeature.cs (поле playback, конструктор, семь пересылок, явная реализация IPlaybackOwner на 24 члена), тесты AttemptPlaybackTests.cs (8 фактов). Сверка переноса скриптом: 178 строк кода в перенесённых телах, 114 совпали дословно, 63 после таблицы замен, 1 несовпавшая — подпись SetPauseMenuCore (private стал internal, ожидаемо). CRLF/UTF-8 без BOM подтверждены скриптом. Запускаю сборку.

07:34 — сборка: первый прогон упал — CS8625 в тесте на null для MediaElement (всё решение собирается с Nullable=enable и TreatWarningsAsErrors через Directory.Build.props); исправлено на null! для трёх носителей. Повторная сборка: ошибок 0, предупреждений 0.

07:35 — тесты: первый прогон — 1 падение, моя ошибка в факте 3 (SetPauseMenu_StepsViaOwner): сверял owner.Steps (имена шагов без префикса StepTo) со строкой «StepTo PauseMenu»; исправлено. Повторный прогон всего решения: не пройдено 0 (View 748, Core 581, Capture 57, Voice 10). Финальные проверки CRLF/счётчиков — пройдены.

## Итог

### Сделано

- `tools/player_trial/Attempt/AttemptPlayback.cs` — новый файл, два типа:
  - `internal interface IPlaybackOwner` — узкая поверхность владельца, 24 члена ровно по списку задачи;
  - `internal sealed class AttemptPlayback` — конструктор только запоминает переданное (game, state, media, media2, speedMedia, countdownTimer, journal, owner); семь методов internal с прежними сигнатурами, XML-комментариями и внутренними комментариями: `PlayOrResume`, `SetPauseMenu`, `SetPauseMenuCore`, `ResumeFromPause`, `TogglePlay`, `UpdatePlayButton`, `FinishPlayback`. Тела перенесены слово в слово с таблицей замен: флаги хода → `state.*` (держатель PlayState), члены узла и чужие группы → `owner.*`; вызовы методов своей группы (`SetPauseMenuCore`, `ResumeFromPause`, `TogglePlay`, `UpdatePlayButton`), `game`, `media`, `media2`, `speedMedia`, `countdownTimer`, `journal`, `MediaQuirks`, `Math`, `TimeSpan`, `CultureInfo`, `PlaySteps` — без замен; шаг автомата — только `owner.StepTo` фичи (в `TogglePlay` внутри `StepTo` — `owner.StepTo(owner.RestartFromZeroCore())`).
- `tools/player_trial/Features/AttemptFeature.cs`:
  - класс объявлен `internal sealed class AttemptFeature : IAttemptActions, IPlaybackOwner`;
  - поле `private readonly AttemptPlayback playback;`, в конструкторе после запоминания переданного — `playback = new AttemptPlayback(game, state, media, media2, speedMedia, countdownTimer, journal, this);`;
  - семь пересылок в одну строку с прежними сигнатурами и прежними XML-комментариями, дополненными фразой «Тело — в AttemptPlayback (T111f8w)»; `SetPauseMenuCore` стал `internal`, потому что его зовут чужие группы фичи;
  - явная реализация `IPlaybackOwner` — 24 члена, каждый одной строкой через существующие пересылки фичи (`bool IPlaybackOwner.MediaOk => mediaOk;` … `string IPlaybackOwner.RestartFromZeroCore(bool viaStartGate) => RestartFromZeroCore(viaStartGate);`);
  - остальное (поля, пересылки, остальные методы) не менялось, пересылки фичи, оставшиеся без читателей, не убирались.
- `tests/DanceLab.View.Tests/AttemptPlaybackTests.cs` — новый файл, 8 фактов, все без обращения к носителям: сущность строится со `StubAttemptView`, новым `PlayState`, `RecordingOwner : IPlaybackOwner` (записывает StepTo, StepByFlags, EndPreview, AppendAttemptsForAll, ClosePauseCameraScreensCore, ShowFinalOverlayByMode и читаемые флаги), `null` для трёх носителей и журнала (охраны тел гарантируют, что носители не тронуты: MediaOk=false либо Paused на входе FinishPlayback), настоящий `DispatcherTimer`, всё в одном STA-потоке (StaRunner). Факты: (1) UpdatePlayButton при паузе и без; (2) SetPauseMenuCore(true/false) — флаг, подсказка текстом владельца, меню; (3) SetPauseMenu — шаги PauseMenu/StepByFlags через владельца; (4) четыре охраны TogglePlay — ни вызовов, ни записи флагов; (5) PlayOrResume — StartGate без вызовов, откат → Prepare, пауза с итогом → тихо; (6) ResumeFromPause без отката при MediaOk=false — тихо; (7) FinishPlayback в показе — EndPreview(true, часы владельца), без итога и без StepTo; (8) FinishPlayback на паузе — FinalDurationSec = часы владельца, AppendAttemptsForAll(true, те же часы), StepTo(Final) один раз, экраны через владельца.
- Отчётный файл вёл по ходу; скрипты проверки — в `.pm` копии (`verify-transfer.cjs`, `count-loc.cjs`, `check-crlf.cjs`, `fix-crlf.cjs`).

### Перенос (скрипт .pm/verify-transfer.cjs против оригинала HEAD dad9ad8)

- Регион семи методов оригинала (строки 601–850 файла до правки): **178 строк кода** (без комментариев и пустых).
- Совпали дословно: **114**; совпали после таблицы замен: **63**; не совпали: **1** — подпись `private void SetPauseMenuCore(bool open)` (в AttemptPlayback стала `internal`; ожидаемое по задаче расхождение — «подпись, ставшая пересылкой»). Строк конструктора в перенесённом коде нет.
- Хвостовые комментарии на строках кода проверены в составе строк — перенесены дословно.

### Таблица «файл — строки кода» (непустые строки без комментариев)

| Файл | Было | Стало |
|---|---|---|
| tools/player_trial/Features/AttemptFeature.cs | 1023 | 878 (−145) |
| tools/player_trial/Attempt/AttemptPlayback.cs | — | 235 |
| tests/DanceLab.View.Tests/AttemptPlaybackTests.cs | — | 150 |

Пояснение: в этих числах считаются строки-скобки (`{`, `}`, `});`) и using-директивы. Без строк-скобок (D2): AttemptPlayback.cs — 161, AttemptPlaybackTests.cs — 122, дельта фичи — −79. Ограничения задачи «не больше 200» и «не больше 150» выполнены в подсчёте D2; по прямому подсчёту со строками-скобками AttemptPlayback.cs — 235 (см. «Не подтвердил», п. 1).

### Сборка и тесты (числа)

- `dotnet build C:/work/dancelab-wt/af7/DanceLab.sln -v q -nologo -p:NuitrackNet=C:/work/dancelab/data/third_party/nuitrack-sdk/Nuitrack/lib/csharp/nuitrack.net.dll`: **ошибок 0, предупреждений 0**.
- `dotnet test C:/work/dancelab-wt/af7/DanceLab.sln -p:NuitrackNet=…` одним вызовом: **не пройдено 0**, выходной код 0:
  - DanceLab.View.Tests: пройдено 748, не пройдено 0, всего 748 (740 прежних + 8 новых);
  - DanceLab.Core.Tests: пройдено 579, пропущено 2 (фикстуры владельца), всего 581;
  - DanceLab.Capture.Tests: пройдено 57, всего 57;
  - DanceLab.Voice.Tests: пройдено 9, пропущено 1 (нет речевых фикстур), всего 10.
- Концы строк: все четыре файла — CRLF, UTF-8 без BOM, заканчиваются переводом строки (скрипт .pm/check-crlf.cjs: BOM нет, одиночных LF/CR 0, UTF-8 валиден).

### Не подтвердил / проблемы

1. **«AttemptPlayback.cs не больше 200 строк кода» — не подтвердил по прямому подсчёту**: 235 строк (непустые без комментариев, включая строки-скобки и using). Причина арифметическая: тела семи методов слово в слово — 178 строк кода, плюс интерфейс IPlaybackOwner (24 члена), конструктор, поля, using — меньше структурно нельзя без нарушения «слово в слово». В подсчёте без строк-скобок (D2) файл — 161 ≤ 200.
2. Первая сборка упала (3 ошибки CS8625 в тестовом файле): всё решение собирается с `Nullable=enable` + `TreatWarningsAsErrors` через `Directory.Build.props`, поэтому `null` для MediaElement в тесте — ошибка. Исправлено: `null!` для трёх носителей в конструкторе теста (носители реально не трогаются — это гарантировано охранами тел и проверено фактами).
3. Первый прогон тестов: 1 падение — `AttemptPlaybackTests.SetPauseMenu_StepsViaOwner`: тест сверял `owner.Steps` (там имена шагов без префикса) со строкой «StepTo PauseMenu». Ошибка теста, не продукта; исправлено (сверка `Steps` по имени шага и `Calls` по полной записи). Повторный прогон — 0 падений.
4. В логах обоих прогонов тестов есть шум «журнал регрессии не записан … journal.log: Не удалось найти часть пути» — мои тесты журнал не пишут, сообщение идёт от существующей тестовой инфраструктуры регрессий; на результат (0 не пройдено) не влияет, в пределах задачи не разбирался.
