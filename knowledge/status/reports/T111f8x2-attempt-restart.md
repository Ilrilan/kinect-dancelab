# T111f8x2: отсчёт и рестарт: семь методов из AttemptFeature в класс AttemptRestart, контракт IRestartOwner дополняется

## Ход работы

08:04 — читаю бриф, файлы фичи и контракта.

08:10 — прочитаны AttemptFeature.cs (1287 строк), IRestartOwner.cs (17 членов), RestartMedia.cs,
AttemptPlayback.cs (образец), PlayState.cs, отчёты arch-critic wave2 (сущность 4) и факты T111f8x1.
Семь методов найдены: RestartAttemptCountdown, RestartAttemptCountdownCore, StartAttempt,
CountdownTick, RestartFromZero, RestartFromZeroCore, CountdownRestart. Внешние читатели,
которым нужны пересылки в фиче: RestartAttemptCountdown (тесты), StartAttempt (окно, карточка,
снимки, тесты), CountdownTick (MainWindow.Input, тесты), RestartFromZero (окно, тесты),
CountdownRestart (MainWindow.Input, тесты); RestartFromZeroCore остаётся private-пересылкой —
её зовут IPlaybackOwner.RestartFromZeroCore и IAttemptActions.BeginPreview.

08:12 — расхождение брифа с кодом: в списке 39 членов контракта нет RestartDiagClock и
SpeedSoundStep, но (а) таблица замен брифа сама требует owner.RestartDiagClock, и заглушка
по брифу держит настоящий Stopwatch; (б) строка диагностики «диаг R#» читает speedSoundStep,
другого источника у перенесённого тела нет — без этих членов код не соберётся. Решение:
добавить оба члена (41 вместо 39), поведение не меняется; отражу в отчёте как отклонение.
Ещё: таблица замен не упоминает viewCount и speedSoundOpened — они заменяются на owner.ViewCount
и owner.SpeedSoundOpened через уже существующие члены контракта; учтено в скрипте сверки.
Факт 11 (диагностика): строка «диаг R#» читает media.SpeedRatio — с null!-носителем упадёт,
факт строится с настоящим MediaElement (Manual), как в RestartMediaTests; отражу в отчёте.

08:30 — перенесены семь методов (AttemptRestart.cs), контракт переписан (43 члена, три группы),
в AttemptFeature: поле restart, строка конструктора, шесть пересылок с прежними сигнатурами
и XML-комментариями (RestartAttemptCountdownCore без пересылки — читателей после переноса нет,
проверено поиском), 26 явных реализаций IRestartOwner. Сборка 0 ошибок 0 предупреждений.
Сверка переноса (.pm/check-move.cjs): удалённых строк кода 150 — совпали без замен 81, после
таблицы брифа 66, после 2 дополнительных замен (viewCount, speedSoundOpened/speedSoundStep)
2; несовпавшая 1 — подпись RestartFromZeroCore, ставшая пересылкой (private → internal, как в
брифе); строки-комментарии совпали 23 из 23.
Расхождение брифа с кодом (дополнено): расширенный контракт ломает частную заглушку
RecordingOwner в существующем RestartMediaTests (реализует IRestartOwner) — в неё добавлены
только реализации новых членов (26 строк, факты не тронуты); тип SpeedSoundAppliedUtc в брифе
double, а существующий член и реализация — DateTime (бриф требует перенос существующих членов
без изменения текста) — оставлен DateTime.
Строки кода: AttemptFeature 837 → 721; AttemptRestart 180 (лимит 200); IRestartOwner 52;
RestartOwnerStub 55; AttemptRestartTests 136 (лимит 150).

08:25 — тесты решения одним вызовом: не пройдено 0 (Core 581 всего: 579 пройдено, 2 пропущено —
фикстуры владельца; View 765; Capture 57; Voice 10: 9 пройдено, 1 пропущено). Прогоны игры и
регрессий брифом запрещены — не запускались. Все изменённые и новые файлы — CRLF, UTF-8 без BOM,
финальный перевод строки (скрипт .pm/crlf.cjs, второй прогон все OK).

## Итог

### Сделано

- `tools/player_trial/Attempt/AttemptRestart.cs` (новый, 180 строк кода): класс AttemptRestart
  с конструктором из восьми параметров (только запоминает в readonly-поля) и семью методами,
  перенесёнными слово в слово с таблицей замен: RestartAttemptCountdown, RestartAttemptCountdownCore
  (private), StartAttempt, CountdownTick, RestartFromZero, RestartFromZeroCore (internal,
  её зовёт фича для группы воспроизведения), CountdownRestart; XML- и внутренние комментарии
  дословно.
- `tools/player_trial/Attempt/IRestartOwner.cs` (52 строки кода): контракт дополнен и
  сгруппирован тремя комментариями-заголовками («состояние узла и настроек», «данные попытки»,
  «действия фичи и узла»); 17 существующих членов — без изменения текста. Итог 43 члена,
  не 39 из брифа (см. «Не подтвердил», п. 1).
- `tools/player_trial/Features/AttemptFeature.cs` (837 → 721 строк кода): поле
  `private readonly AttemptRestart restart;`, в конструкторе после playback — создание
  `new AttemptRestart(game, state, media, media2, speedMedia, countdownTimer, journal, this)`;
  шесть пересылок в одну строку с прежними сигнатурами и XML-комментариями (+ «Тело — в
  AttemptRestart (T111f8x2)»): RestartAttemptCountdown, StartAttempt, CountdownTick,
  RestartFromZero, RestartFromZeroCore (private), CountdownRestart. RestartAttemptCountdownCore
  без пересылки — читателей во фиче и вне её не осталось (поиск по репозиторию: все вызовы
  переехали в AttemptRestart.cs). 26 явных реализаций новых членов IRestartOwner после
  существующего блока — по строке на член, через существующие пересылки фичи. Остальное
  в файле не менялось; строка класса не менялась.
- `tests/DanceLab.View.Tests/RestartOwnerStub.cs` (новый, 55 строк кода):
  RecordingRestartOwner — записывающая заглушка всех членов контракта (по строке на член);
  SoloBody — StubAttemptBody; FallbackClock — счётные часы CountingClock (число Restart);
  RestartDiagClock — настоящий Stopwatch.
- `tests/DanceLab.View.Tests/AttemptRestartTests.cs` (новый, 136 строк кода): 11 фактов
  в STA через StaRunner (сущность со StubAttemptView, новым PlayState, заглушкой владельца,
  настоящим DispatcherTimer, журналом null): полный отсчёт по индексу, тик 3→2, тик до нуля
  с рестартом, тик до нуля с «Приготовиться», «Сначала» в показе, ядро при идущем таймере,
  ядро с гейтом, старт без ожидания позы, старт с ожиданием, выход из ожидания, диагностика.
- `tests/DanceLab.View.Tests/RestartMediaTests.cs` (существующий тест, +26 строк кода):
  частная заглушка RecordingOwner реализует расширенный IRestartOwner — только добавлены
  реализации новых членов, факты файла не тронуты (см. «Не подтвердил», п. 5).

### Сверка переноса (скрипт .pm/check-move.cjs)

Удалённых из фичи строк кода — 150. Совпали дословно: 81. Совпали после таблицы замен
пункта 3 брифа: 66. Совпали после 2 дополнительных замен (viewCount → owner.ViewCount,
speedSoundOpened/speedSoundStep → owner.*, таблица брифа их не перечисляет): 2 строки.
Несовпавшие — 1: `private string RestartFromZeroCore(bool viaStartGate = false)` — подпись,
ставшая пересылкой (в AttemptRestart.cs она internal, как требует бриф). Строки-комментарии:
23 из 23 совпали дословно. Строк конструктора среди несовпавших нет (строки конструктора
AttemptRestart — новые добавления, среди удалённых их нет).

### Строки кода (без комментариев и пустых)

| Файл | Строк кода | Ожидание брифа |
|---|---|---|
| tools/player_trial/Features/AttemptFeature.cs | 837 → 721 (удалено 150, чистое −116) | на 130–140 меньше (см. п. 7) |
| tools/player_trial/Attempt/AttemptRestart.cs | 180 | около 150, не больше 200 |
| tools/player_trial/Attempt/IRestartOwner.cs | 52 | около 40 (см. п. 1) |
| tests/DanceLab.View.Tests/RestartOwnerStub.cs | 55 | не больше 150 |
| tests/DanceLab.View.Tests/AttemptRestartTests.cs | 136 | не больше 150 |

### Сборка и тесты

- Сборка решения в копии: 0 ошибок, 0 предупреждений (ключ -p:NuitrackNet=... как в брифе).
- Тесты решения одним вызовом: не пройдено 0. Core 581 всего (579 пройдено, 2 пропущено —
  фикстуры владельца, ожидание 581 совпало); View 765 (ожидание: 748 + 6 фактов T111f8x1 +
  11 новых = 765, совпало); Capture 57 (совпало); Voice 10 (9 пройдено, 1 пропущено —
  фикстура, совпало).
- Игра, окна и регрессии не запускались (запрещены брифом).
- Концы строк: все 7 затронутых файлов CRLF, UTF-8 без BOM, заканчиваются переводом строки
  (скрипт .pm/crlf.cjs, повторный прогон — все OK).

### Не подтвердил / проблемы

1. Контракт — 43 члена, не 39 из брифа. Список брифа не содержит SpeedSoundStep,
   RestartDiagClock, RestartDiagRun, RestartDiagLines, но собственная таблица замен брифа
   требует `owner.RestartDiagClock/RestartDiagRun/RestartDiagLines`, строка диагностики
   «диаг R#» читает speedSoundStep, а факт 11 и заглушка (настоящий Stopwatch) требуют
   RestartDiagClock. Без этих четырёх членов перенесённые тела не собираются. Добавлены
   все четыре с типами по пересылкам фичи (Stopwatch, int { get; set; }, List<string>),
   поведение не меняется.
2. Тип SpeedSoundAppliedUtc в списке брифа — double, но существующий член контракта и его
   явная реализация во фиче — DateTime; бриф требует переносить существующие члены без
   изменения текста. Оставлен DateTime (сборка с double не проходила: CS0539/CS0535).
3. Таблица замен брифа не перечисляет viewCount, speedSoundOpened, speedSoundStep, но тела
   их читают. Первые два заменены на owner.ViewCount / owner.SpeedSoundOpened (члены уже
   были в контракте), третий — на owner.SpeedSoundStep (новый член, п. 1). В скрипте сверки
   учтены как «дополнительные замены» — 2 строки.
4. Факт 11 (диагностика) с null!-носителями не собирается: строка «диаг R#» читает
   media.SpeedRatio безусловно при Regress != null, охраны MediaOk её не прикрывают.
   Утверждение брифа «во всех фактах охраны гарантируют, что носители не тронуты» для
   факта 11 не подтвердилось; факт построен с настоящим MediaElement (LoadedBehavior Manual),
   как в RestartMediaTests, — доступ только на чтение SpeedRatio.
5. Граница «существующие тесты не менять» столкнулась с «контракт дополняется»: частная
   заглушка RecordingOwner в RestartMediaTests реализует IRestartOwner и обязана реализовать
   новые члены. Добавлены только строки реализаций (26), факты не менялись. Альтернативы
   без правки существующего теста нет (default interface members на net48 недоступны,
   AttemptRestart принимает ровно IRestartOwner).
6. Свойство заглушки названо StartGateWantedValue: контракт содержит метод StartGateWanted(),
   одноимённое свойство в одном классе запрещено (CS0102).
7. Чистое уменьшение AttemptFeature.cs — 116 строк кода, не 130–140 из ожидания брифа:
   удалено 150 (верх ожидания), но добавлены назад 26 явных реализаций IRestartOwner
   (22 по брифу + 4 из п. 1), 6 пересылок и 2 строки поля/конструктора. С брифовыми 22
   членами было бы −120; числа приведены, оценка брифа не подтвердилась буквально.
8. Заголовочные комментарии IRestartOwner.cs и XML-комментарий интерфейса дополнены
   упоминанием T111f8x2 (файл теперь обслуживает и RestartMedia, и AttemptRestart);
   тексты членов не менялись.

