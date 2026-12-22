# T111f8u: шаг одного игрока — тело StepUserBody в статическую функцию UserBodyStep

## Ход работы

- 07:09 (метка — `date -d '2 hours ago' +%H:%M`) — задача начата, отчётный файл заведён; читаю
  `AttemptFeature.cs` и связанные типы.
- 07:09 — прочитаны `StepUserBody` (Features/AttemptFeature.cs:337-399 в HEAD), `BodyCalibration.Collect`
  (результат — `CalibrationResult`, поэтому TDone = `CalibrationResult`), `IAttemptBody`,
  `SceneFeature.CollectFloorSample`, `StubAttemptBody` (AttemptFeatureTests.cs — подходит, тесты берут его),
  построение `CanonicalTrack`/`ReconstructedPose` в тестах ядра и вида (CanonSynth, HudTextsTests).
- 07:15 — создан `tools/player_trial/Attempt/UserBodyStep.cs`; `StepUserBody` во фиче стал пересылкой,
  добавлен закрытый `FollowSoloCalibration`; создан `tests/DanceLab.View.Tests/UserBodyStepTests.cs`
  (7 фактов, заглушка `StubAttemptBody`, без окна; эталонный трек и поза — по образцу CanonSynth).
- 07:15 — пункт 3 брифа подтверждён (см. Итог, «Пункт 3»); механическая сверка тела «слово в слово»
  скриптом `.pm/wordforword.cjs`: старое тело (HEAD) с четырьмя заменами брифа и блоком призрака,
  переехавшим в `FollowSoloCalibration`, совпало с новым `UserBodyStep.Step` строка в строку (37 = 37).
- 07:15 — сборка решения в копии: ошибок 0, предупреждений 0 (`.pm/build3.log`); два прохода до этого —
  ошибки nullability в новом тесте (CS8604, `frame` → `frame!`), исправлены.
- 07:15 — все тесты решения одним вызовом: не пройдено 0 (`.pm/test1.log`, числа ниже).
- 07:15 — концы строк всех новых и изменённых файлов приведены к CRLF скриптом `.pm/crlf.cjs`
  (UTF-8 без BOM, файл заканчивается переводом строки — ok по всем четырём файлам).

## Итог

### Что сделано

1. Новый файл `C:\work\dancelab-wt\af6\tools\player_trial\Attempt\UserBodyStep.cs` —
   `internal static class UserBodyStep`, пространство имён `PlayerTrial`, один метод `Step` с
   сигнатурой из брифа; TDone = `CalibrationResult` (точный тип результата `BodyCalibration.Collect`,
   Attempt/BodyCalibration.cs:14-31,80). XML-комментарий перенесён из `StepUserBody` и дополнен
   фразой «Окружение приходит параметрами, поэтому шаг проверяется без окна».
2. `tools/player_trial/Features/AttemptFeature.cs`:
   - `StepUserBody` (строки 344-354) — пересылка с прежней сигнатурой (строки 348-350) и прежним
     XML-комментарием, дополненным фразой «Тело шага — в UserBodyStep.Step (T111f8u)»;
     вызов `UserBodyStep.Step(() => track, ..., paused, score, CollectFloorSample, () => floorYm,
     ReferenceEquals(body, soloBody) ? FollowSoloCalibration : null, out userFrame)` (строки 352-353);
   - новый закрытый метод `FollowSoloCalibration(CalibrationResult done)` (строки 355-368): три прежние
     строки про `ghostLen` и `game.SetGhostLengths(ghostLen);` слово в слово (`done.Value.X` → `done.X` —
     вынужденно: параметр не nullable) с прежним комментарием внутри блока;
   - `UpdateLive`, `ResetUserDisplay`, остальные методы и поля не менялись; других изменённых файлов
     продукта нет (`git status --porcelain`: только AttemptFeature.cs + два новых файла + этот отчёт).
3. Новый файл `C:\work\dancelab-wt\af6\tests\DanceLab.View.Tests\UserBodyStepTests.cs` — 7 фактов
   брифа без окна на `StubAttemptBody` из AttemptFeatureTests.cs; эталонные кадры и поза построены
   по образцу CanonSynth (тесты ядра), сценарий закрытия калибровки — по образцу
   `HudTextsTests.LegLine_Calibrated_LegReady` (окно Collect открывается заранее на -10 с).

### Список замен (места: file:line)

| Замена брифа | Где теперь |
|---|---|
| `track == null` → `track() == null` | Attempt/UserBodyStep.cs:46 |
| `track!.Sample(t - shift)` → `track()!.Sample(t - shift)` (чтение трека в тех же двух местах) | Attempt/UserBodyStep.cs:78 |
| блок `if (done != null && ReferenceEquals(body, soloBody)) { ghostLen…; game.SetGhostLengths(ghostLen); }` → `if (done != null && soloCalibrated != null) { soloCalibrated(done.Value); }`, комментарий блока переехал в фичу | Attempt/UserBodyStep.cs:52-56; фича: Features/AttemptFeature.cs:359-368 (`FollowSoloCalibration`) |
| `CollectFloorSample(pose, deviceTimeUs);` → `collectFloorSample(pose, deviceTimeUs);` (комментарий прежний) | Attempt/UserBodyStep.cs:57 |
| `floorYm` → `floorYm()` в `Canonicalizer.ToCanonical(...)` (пол читается после сбора образца) | Attempt/UserBodyStep.cs:59 |

### Таблица «файл — строки кода» (без комментариев и пустых строк)

| Файл | Строки кода |
|---|---|
| `tools/player_trial/Features/AttemptFeature.cs` | 1048 → 1023 (ожидание «около 1015»: на 7 строк больше оценки — пересылка и `FollowSoloCalibration` заняли 15 строк кода против снятых 40) |
| `tools/player_trial/Attempt/UserBodyStep.cs` | 49 (ожидание около 45) |
| `tests/DanceLab.View.Tests/UserBodyStepTests.cs` | 150 (лимит «не больше 150» — на границе) |

Счётчик: `.pm/countcode.cjs` (строки без `//`, `///`, `/*`, `*/` и пустых).

### Проверки

- Сборка: `dotnet build C:/work/dancelab-wt/af6/DanceLab.sln -v q -nologo -p:NuitrackNet=C:/work/dancelab/data/third_party/nuitrack-sdk/Nuitrack/lib/csharp/nuitrack.net.dll` —
  ошибок 0, предупреждений 0 (`.pm/build3.log`, «Сборка успешно завершена»).
- Тесты: `dotnet test C:/work/dancelab-wt/af6/DanceLab.sln -p:NuitrackNet=...` одним вызовом —
  не пройдено 0 (exit 0):
  - DanceLab.Core.Tests: 581 всего, пройдено 579, пропущено 2 (с/fixtures владельца), не пройдено 0;
  - DanceLab.View.Tests: 740 всего (730 прежних + 3 факта `PlayStateTests` задачи T111f8t + 7 новых), не пройдено 0;
  - DanceLab.Capture.Tests: 57 всего, не пройдено 0;
  - DanceLab.Voice.Tests: 10 всего (9 пройдено, 1 пропущен), не пройдено 0.
  Совпадает с ожиданием брифа (Core 581, View 730 + новые, Capture 57, Voice 10).
- Концы строк: `UserBodyStep.cs`, `AttemptFeature.cs`, `UserBodyStepTests.cs`, этот отчёт — CRLF,
  UTF-8 без BOM, файл заканчивается переводом строки (`.pm/crlf.cjs`, все — ok).
- «Слово в слово»: механическая сверка `.pm/wordforword.cjs` — тело `StepUserBody` из HEAD с четырьмя
  заменами брифа и переехавшим блоком призрака побайтно совпало с телом `UserBodyStep.Step` (37 = 37 строк).

### Пункт 3 брифа (проверка с местами)

(а) `CollectFloorSample` не меняет `track` и `paused` — подтверждено:
- пересылка фичи: Features/AttemptFeature.cs:113 → `Scene.CollectFloorSample(pose, deviceTimeUs)`;
  `Scene` = `sceneFactory()` (AttemptFeature.cs:216, `ISceneActions`);
- реализация: Features/SceneFeature.cs:149 (явная реализация `ISceneActions`) → 154-192; метод пишет
  только `lastFloorSampleUs` (SceneFeature.cs:161, свойство `host.LastFloorSampleUs`, строка 106) и
  `floorAnkleHeights` (SceneFeature.cs:186-191, `host.FloorAnkleHeights`, строка 107). Записей в
  `Paused`/`Track` в SceneFeature.cs нет (поиск «Paused =» и «Track =» — 0 вхождений);
- `track` во фиче — свойство только для чтения (`private CanonicalTrack? track => host.Track;`,
  AttemptFeature.cs:65), присвоить его невозможно; владелец `paused` — поле фичи (AttemptFeature.cs:66).

(б) `paused` от начала `StepUserBody` до условия скоринга не меняется — подтверждено: в перенесённом
теле (`UserBodyStep.Step`, строки 41-69) записей в `paused` нет, условие скоринга — строка 69
(единственное чтение). Все вызовы между входом и условием: `body.Calibration.Collect` (BodyCalibration.cs:80-146
— пишет только своё состояние), `soloCalibrated` = `FollowSoloCalibration` (AttemptFeature.cs:359-368 —
пишет `ghostLen` и зовёт `game.SetGhostLengths`; `paused` — закрытое поле AttemptFeature.cs:66, извне
не присваивается), `collectFloorSample` (см. а), `Canonicalizer.ToCanonical` (Canonicalizer.cs:56-218 —
чистая функция, читает позу и числа, stateful только `body.Heading`). Все записи `paused` во фиче —
в других методах (AttemptFeature.cs:591-592, 733, 748, 770, 841, 891, 1111, 1115, 1423, 1426, 1473, 1478),
в путь `StepUserBody` не входящих. Замечание по порядку: теперь `paused` читается при вычислении
аргументов пересылки (AttemptFeature.cs:352), а не в точке условия — обе точки внутри одного
синхронного вызова, между ними значений никто не пишет, наблюдаемый порядок действий не меняется
(это ожидаемое следствие переноса, отмечено в брифе).

### Что не подтвердил / проблемы

- Не подтвердил отклонение от «около» в счётчике строк: `AttemptFeature.cs` после — 1023 строки кода
  против ожидания «около 1015» (разница 7 строк: у пересылки и `FollowSoloCalibration` 15 строк кода
  против снятого тела в 40; по подсчёту брифа выходило ~1015 — расхождение в толковании «около», по
  факту строк больше, потому что новый метод несёт прежний блок слово в слово плюс скобки/сигнатуру).
- `UserBodyStepTests.cs` — ровно 150 строк кода (лимит «не больше 150» соблюдён на границе).
- Всё остальное из брифа подтверждено: сборка 0/0, тесты не пройдено 0, пункт 3 подтверждён,
  «слово в слово» сверено скриптом.

## Поправки ведущего (после второго контура, критик партии 28, 07:33 мск)

- Число тестов вида в разделе «Проверки» исправлено: 740, а не 737. В копии задачи уже лежали три факта `PlayStateTests` задачи T111f8t (слита раньше): 730 прежних + 3 + 7 новых. Совпадает с прогоном ведущего в основной папке (прогон 80) и с независимым прогоном критика.
- Число строк кода `AttemptFeature.cs` после задачи исправлено в таблице и в разделе «Что не подтвердил»: 1023, а не 1022. По правилу счёта (без пустых строк и строк целиком из комментариев) 1023 дают счётчик ведущего и счётчик критика; счётчик исполнителя дал на единицу меньше.
- Замечание критика к шапке-комментарию нового теста (не к коду): в `tests/DanceLab.View.Tests/UserBodyStepTests.cs`, строка 5, осталось «StubAttemptBody из AttemptFeatureTests.cs»; после задачи T111f8s заглушка лежит в `AttemptBodyStubs.cs`. Правится отдельной задачей.
