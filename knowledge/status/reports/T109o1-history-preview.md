# T109o1 — история: пометка показа

## Ход работы

- 19:49 — Начало: прочитан бриф, создан отчётный файл. Копия `C:\work\dancelab-wt\t109o1` на месте.
- 19:51 — Код готов: `TrialAttempt.Preview` (необязательный параметр конструктора), `TrialHistory` читает/пишет поле `preview` (false не пишется), `DanceMetrics`/`Summary`/`StylesDancedOn` показы игнорируют, новый метод `TrialHistory.HasRowWithSeq` (в ядре запроса «танцевал впервые» не было — добавлен простой поиск строки по seq). Новый тест `TrialHistoryPreviewTests.cs` (6 тестов). Дальше — сборка решения и тесты.
- 19:52 — Сборка решения: 0 предупреждений, 0 ошибок (первый прогон поймал CS8625 в новом тесте, исправлено). Тесты решения: Core 279, View 87, Capture 45, Voice 6+1 пропущен (готовый skip по фикстурам) — все пройдены, 0 не пройдено. Отдельно фильтром: новые 6 тестов пройдены. Задача выполнена.

## Итог

Добавлено:

- `C:\work\dancelab-wt\t109o1\src\DanceLab.Core\Profiles\TrialAttempt.cs` — свойство
  `public bool Preview { get; }` (показ, не попытка, S106); конструктор получил необязательный
  13-й параметр `bool preview = false`, прежние вызовы не сломаны (tools/player_trial собирается).
- `C:\work\dancelab-wt\t109o1\src\DanceLab.Core\Profiles\TrialHistory.cs`:
  - `ParseLine` читает необязательное поле `"preview"` (нет поля или false — попытка);
  - в `AttemptDto` поле `Preview` с `[JsonIgnore(Condition = WhenWritingDefault)]` — при записи
    false не пишется, старые строки формата не меняют, true пишется как `"preview":true`;
  - `DanceMetrics` считает только оконченные строки без `preview`; `Summary` исключает показы
    целиком (TotalCount, стили, средний/последний итог), `StylesDancedOn` работает по списку
    сводки, поэтому показы не добавляют стили;
  - новый метод `public static bool HasRowWithSeq(IEnumerable<TrialAttempt> attempts, string seq)`:
    true, если есть любая строка с этим seq — попытка или показ (S106: предложение показа
    открывается, пока записи в истории нет вовсе). Запроса «танцевал впервые» в ядре не было
    (`Recommendations` считает оконченные попытки для правил рекомендаций — другой запрос),
    поэтому по брифу добавлен этот простой метод.
- `C:\work\dancelab-wt\t109o1\tests\DanceLab.Core.Tests\TrialHistoryPreviewTests.cs` — 6 новых
  тестов: поле пишется и читается обратно; отсутствие поля даёт false (строка старого формата);
  `DanceMetrics` игнорирует показ (число попыток, лучший/последний итог); `Summary` игнорирует
  показ даже с done true; `StylesDancedOn` не видит день, где был только показ; `HasRowWithSeq`
  истинен после показа и после попытки, ложен для другого seq и пустой истории.

Числа:

- Сборка `dotnet build C:/work/dancelab-wt/t109o1/DanceLab.sln -p:NuitrackNet=...`: 0 предупреждений, 0 ошибок.
- Тесты `dotnet test C:/work/dancelab-wt/t109o1/DanceLab.sln -p:NuitrackNet=...`: не пройдено 0.
  По проектам: Core.Tests 279 пройдено (в том числе 6 новых), View.Tests 87, Capture.Tests 45,
  Voice.Tests 6 пройдено + 1 пропущен (готовый skip `Fixtures_RecognizedAsTheirPhrases` по
  фикстурам, не связан с задачей).
- Фильтр по новому классу: 6 из 6 пройдены.

Расхождения со спекой: нет. Часть S106 про окно (панель предложения показа, режим показа,
регрессия `--regress ui`) — задача T109o «Окно и история», в брифе T109o1 не входит.
