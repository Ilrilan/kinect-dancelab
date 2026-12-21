# T111f8q: тексты показа попытки — статический класс HudTexts

## Ход работы

- 22:30 — Начал: читаю AttemptFeature.cs и контекст.
- 22:31 — Пункт 3 подтверждён: SceneFeature.FloorHudLine (строки 257-268) — чистое чтение
  (switch по floorSource, формат floorYm, записей нет); IAttemptHost.SpeedFactor
  (MainWindow.Play.cs:238) => speedFactor — чтение простого поля (MainWindow.cs:947).
- 22:31 — Имя HudTexts в проекте свободно (grep по tools/player_trial — 0 вхождений).
- 22:35 — AttemptFeature.cs до правки: 1311 строк кода (без пустых и комментариев), CRLF, без BOM —
  совпадает с брифом. Создаю Attempt/HudTexts.cs.
- 22:37 — HudTexts.cs создан (74 строки кода, CRLF, без BOM); AttemptFeature.cs правлен:
  UpdateHud — пересылка, UpdateGameChrome — один вызов ShowChrome, LegHudLine — пересылка
  выражением, XML-комментарий LegHudLine перенесён в LegLine (дубль в фиче удалён).
  Дальше: заглушка тестов и HudTextsTests.cs.
- 22:44 — StubAttemptView дополнен: полная запись аргументов SetTime/SetScore/SetSpeed/SetZoom
  (поля TimeArgs, ScoreArgs, LastSpeed, LastZoom; строки Calls не менялись), плюс ZoomValue
  читается из поля ZoomValueValue (по умолчанию 1.0, поведение прежнее) — иначе обязательный
  факт «зум округляется до одной десятой» на значениях вроде 1,26 не проверить: ZoomValue был
  жёстко 1.0. Подробно в «Не подтвердил».
- 22:45 — HudTextsTests.cs создан (14 фактов, потом 13 после объединения зума). Сборка решения:
  0 ошибок, 0 предупреждений.
- 22:47 — Прогон тестов: 2 падения в новых тестах. (1) Пример брифа «1,26 → 1,2» не
  соответствует Math.Round: Math.Round(1.26, 1) = 1,3 (тело продукта слово в слово, менять
  нельзя) — тест переписан на фактическое поведение: 1,25 → 1,2 (середина к чётной),
  1,26 → 1,3, 1,8 → 1,8. (2) EndsWith не учитывал, что заглушка заменяет NewLine на « | ».
- 22:48 — Повторный прогон всех тестов решения: не пройдено 0.
- 22:39 — Финальная проверка CRLF/UTF-8 без BOM всех затронутых файлов — пройдена; отчёт
  приведён к CRLF. Готово.

## Итог

### Что сделано

- Новый файл `tools/player_trial/Attempt/HudTexts.cs` — `internal static class HudTexts`,
  пространство имён `PlayerTrial` (имя HudTexts в проекте было свободно). Три метода:
  - `ShowHud(IAttemptView game, double t, bool sensorOff, bool seen, string floorLine,
    string? legLine, TrialScore? score, bool paused, bool livePoseValid, double livePose01)` —
    тело прежнего UpdateHud слово в слово, замены только из брифа: удалены строки
    floorLine/seen/legLine/score (стали параметрами), их комментарии перенесены в
    XML-комментарий метода, условие `if (opts.NoSensor || session == null)` → `if (sensorOff)`.
  - `ShowChrome(IAttemptView game, double t, double duration, TrialScore? score, bool hasScore,
    bool paused, double speed)` — семь вызовов вида прежнего UpdateGameChrome слово в слово
    (первый аргумент SetScore — параметр hasScore, SetSpeed — параметр speed).
  - `LegLine(CultureInfo inv, bool sensorOff, bool seen, BodyCalibration calibration)` — тело
    прежнего LegHudLine слово в слово (`soloBody.Calibration` → `calibration`, условие —
    `if (sensorOff || !seen)`), XML-комментарий перенесён целиком.
- `tools/player_trial/Features/AttemptFeature.cs` — три метода стали пересылками:
  - UpdateHud: `var inv`, вычисление `seen`, затем `HudTexts.ShowHud(game, t,
    opts.NoSensor || session == null, seen, FloorHudLine(inv), LegHudLine(inv, seen),
    lastScore, paused, livePoseValid, livePose01)` — порядок параметров из брифа.
  - UpdateGameChrome: первые строки без изменений (охрана uiMode, расчёт duration,
    `var score = lastScore;`), вместо семи вызовов — один `HudTexts.ShowChrome(game, t,
    duration, score, !opts.NoSensor && session != null && score != null, paused, speedFactor)`.
    XML-комментарий метода остался.
  - LegHudLine: `internal string? LegHudLine(CultureInfo inv, bool seen) =>
    HudTexts.LegLine(inv, opts.NoSensor || session == null, seen, soloBody.Calibration);`
    (компилятор принял выражение). XML-комментарий удалён из фичи — перенесён в LegLine,
    параллельной копии нет.
- `tests/DanceLab.View.Tests/AttemptFeatureTests.cs` — только разрешённое дополнение в
  StubAttemptView: запись полных аргументов SetTime/SetScore/SetSpeed/SetZoom в поля
  TimeArgs/ScoreArgs/LastSpeed/LastZoom (строки Calls байт в байт прежние), ZoomValue
  читается из поля ZoomValueValue (по умолчанию 1.0). Прочие тесты не тронуты.
- Новый файл `tests/DanceLab.View.Tests/HudTextsTests.cs` — 13 фактов на StubAttemptView:
  без сенсора («без сенсора» + строка времени, SetPauseHud не зовётся); не виден («не вижу»,
  строка ноги пустая и подставленная); пауза («поза: —» и «поза: 46%» при 0,456, «Итог: 75%»
  и «Грубые: 2» отдельными аргументами SetPauseHud вместе с временем, полом и ногой); ход
  («Бегущий: 50%   Итог: 75%», «Грубые: 2   Покрытие: 80%», «Сдвиг: 0.12 с», нога в конце);
  ShowChrome (SetTime(12.5, 180), SetScore с числами, SetPlaying/SetPaused по паузе,
  SetSpeed(1.5), нули при score = null, зум); LegLine (без сенсора null, без видимого null,
  без CalibStart null, «нога: калибрую 2 с», потолок окна «нога: калибрую 5 с»,
  «нога: 0.95 м, готово» после Collect).

### Какие строки заменены (AttemptFeature.cs)

- Бывшие строки 807-847 (тело UpdateHud, 41 строка) → пересылка из 7 строк.
- Бывшие строки 872-879 (семь вызовов вида в UpdateGameChrome) → один вызов ShowChrome
  (3 строки); строки 857-870 (охрана, duration) и XML-комментарий 850-854 — без изменений.
- Бывшие строки 888-917 (тело LegHudLine, 30 строк) → пересылка выражением из 2 строк.
- Бывшие строки 883-887 (XML-комментарий LegHudLine) → перенесены в HudTexts.LegLine.

### Таблица «файл — строки кода» (без пустых строк и комментариев)

| Файл | Строк кода |
| --- | --- |
| tools/player_trial/Features/AttemptFeature.cs | было 1311 → стало 1256 (ожидание «около 1262») |
| tools/player_trial/Attempt/HudTexts.cs | 75 (ожидание «около 75») |
| tests/DanceLab.View.Tests/HudTextsTests.cs | 145 (лимит 150) |
| tests/DanceLab.View.Tests/AttemptFeatureTests.cs | 631 (было 626, разрешённое дополнение заглушки) |

### Числа сборки и тестов

- Сборка: `dotnet build C:/work/dancelab-wt/af2/DanceLab.sln -v q -nologo -p:NuitrackNet=...` —
  ошибок 0, предупреждений 0.
- Тесты: `dotnet test C:/work/dancelab-wt/af2/DanceLab.sln -p:NuitrackNet=...` — одним вызовом:
  - DanceLab.Core.Tests: не пройдено 0, пройдено 579, пропущено 2, всего 581 (ожидание 581);
  - DanceLab.View.Tests: не пройдено 0, пройдено 722, всего 722 (ожидание 709 + 13 новых);
  - DanceLab.Capture.Tests: не пройдено 0, пройдено 57, всего 57 (ожидание 57);
  - DanceLab.Voice.Tests: не пройдено 0, пройдено 9, пропущено 1, всего 10 (ожидание 10).
- Первым прогоном было 2 падения в новых тестах (см. ход работы) — оба исправлены в тестах,
  продукт не менялся.

### Пункт 3 (допущения)

- (а) Подтверждено: `Scene.FloorHudLine(CultureInfo)` (Features/SceneFeature.cs, строки
  257-268) — чистое чтение: switch по полю floorSource и формат floorYm, ни одной записи.
- (б) Подтверждено: `SpeedFactor` узла окна — `double IAttemptHost.SpeedFactor => speedFactor;`
  (MainWindow.Play.cs:238), speedFactor — простое приватное поле (MainWindow.cs:947,
  `private double speedFactor = 1.0;`), при чтении ничего не меняет. Оба допущения верны,
  преждевременное вычисление FloorHudLine/LegHudLine в пересылках безопасно.

### Что не подтвердил

- Пример брифа «зум 1,26 → 1,2» не подтвердил: `Math.Round(1.26, 1)` = 1,3 (1,26 ближе к
  1,3; середина 1,25 при банковском округлении даёт 1,2). Тело ShowChrome — слово в слово,
  `Math.Round(game.ZoomValue, 1)` не менялось, поэтому тесты проверяют фактическое поведение:
  1,25 → 1,2; 1,26 → 1,3; 1,8 → 1,8. Продукт по этому пункту не правился.
- Отступление от буквы разрешения по заглушке (сверх записи аргументов): поле ZoomValue в
  StubAttemptView было жёстко `=> 1.0`, обязательный факт «округление зума до одной десятой»
  на других значениях было не проверить; ZoomValue стал `=> ZoomValueValue` (поле, по
  умолчанию 1.0) — поведение существующих тестов не изменилось (все проходят), вызовы вида
  записываются как раньше.
