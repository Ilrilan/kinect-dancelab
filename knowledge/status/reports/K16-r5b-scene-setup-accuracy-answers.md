# K16-r5b-scene-setup-accuracy-answers

Статус: выполнена

Задача R5 (К16-g, часть 2 из 2): подгруппы «точность» (строки 125–314) и «ответы»
(316–514) группы «Полная настройка» вынесены из `Regression/PreGameRegression.cs`
в два новых класса; помощник `ZoneAim` переехал в `PreGameUiChecks`; открыты члены
окна; выполнена уборка части 1.

## Сделал

- `tools/player_trial/Regression/PreGameSceneSetupAccuracyRegression.cs` (новый):
  класс `PreGameSceneSetupAccuracyRegression`, `public void Run()`: строки 125–314
  корня (неточный первый круг ±0,14 м и точный второй, «Сцена настроена», границы
  файла сцены; два круга ±0,20 и шаг «Точность низка»; кивок; вторая рука на «Готов»
  и строка журнала activate). Приватные пересылки `SetupDrivePass`, `SetupPlaceWait`,
  `SetupEnterPoints` (по две у каждой). `demoCenter` объявлен в начале `Run()`
  (`var demoCenter = GestureDemo.Scene.Center;`) по брифу.
- `tools/player_trial/Regression/PreGameSceneSetupAnswersRegression.cs` (новый):
  класс `PreGameSceneSetupAnswersRegression`, `public async Task Run()`: строки
  316–514 корня (покачивание «Сохранить как есть»; вторая рука без кнопки; голос
  «нет» и «да» на «Точность низка»; показ при движении и после остановки; шаг повтора
  показа; голос «да» на готовности). Приватные `SetupEnterPoints` и
  `SetupReachAccuracyLow` с выражением в момент вызова (текст ровно из брифа).
- `tools/player_trial/Regression/PreGameUiChecks.cs`: метод
  `public (double X, double Y) ZoneAim(List<GestureTarget>, FrameworkElement, string)`
  тело локальной функции корня слово в слово с заменами `shell.` → `window.shell.`,
  `Say(` → `checks.Say(`; комментарий-заголовок: в `<summary>`; добавлен `ZoneAim`
  в список помощников class-summary. В корне на месте локальной функции: однострочная
  пересылка `=> ui.ZoneAim(targets, element, label);` (три вызова в корне не менялись).
- `tools/player_trial/Regression/PreGameRegression.cs`: группы 125–314 и 316–514
  удалены; в корне сразу после `setupPoints.Run();`: создание и запуск двух новых
  классов; локальные пересылки `SetupDrivePass`/`SetupPlaceWait`/`SetupEnterPoints` к
  `setupPoints.` и повтор объявления `demoCenter` (бывшие строки 119–122) удалены.
- `tools/player_trial/MainWindow.cs`: `SceneSetupPlaceTitleCenter`: `internal const`
  с комментарием; новые свойства только для чтения рядом с полями:
  `SceneSetupLastMeanMForChecks => sceneSetupLastMeanM`,
  `JournalForChecks => journal` (с комментариями из брифа).
- `tools/player_trial/MainWindow.Journal.cs`: `ReadJournalLines`: `internal static`
  с комментарием из брифа.
- Уборка части 1: в `PreGameSceneSetupPointsRegression.cs` три метода возвращены в
  `private`, окончания `// internal: Regression/PreGameRegression (К16-g)` сняты;
  шапки entry/points заменены на «файл 1 из 4» и «файл 2 из 4 группы «Полная
  настройка»»; шапки новых файлов: «файл 3 из 4» и «файл 4 из 4».

## Отклонения от буквы брифа (обоснованы)

1. Класс ответов: `public async Task Run()` и в корне `await setupAnswers.Run();`
   бриф писал `public void Run()` и `setupAnswers.Run();`, но в перенесённой
   группе три `await WaitFor(...)` (строки 381, 406, 498 корня): `void`-метод с
   await не компилируется, а не-awaited Task разорвал бы порядок прогона. Прецедент
   в корне: `PreGameLoginRegression`: `public async Task Run()` + `await`.
2. `using System;` и `using System.Collections.Generic;` добавлены в
   `PreGameUiChecks.cs` (ZoneAim требует `Math` и `List<GestureTarget>`; в перечне
   брифа их не было). Прочие usings новых файлов: из перечня части 1
   (`DanceLab.Core.Flow` понадобился обоим: `PreGameScreen` из DanceLab.Core.Flow).
3. В класс-суммари `PreGameUiChecks` добавлен `ZoneAim` (синхронизация документации
   файла, код не менялся).

## Таблица замен перенесённых тел

| было (в корне) | стало (в новых файлах / UiChecks) |
|---|---|
| `Assert(` | `checks.Assert(` |
| `AssertScreenFits(` | `ui.AssertScreenFits(` |
| `Say(` | `checks.Say(` |
| `ZoneAim(` (в классе точности) | `ui.ZoneAim(` |
| `sceneSetupActive` | `window.SceneSetupActiveForChecks` |
| `sceneSetupStage` / `sceneSetupPlace` / `sceneSetupRound` / `sceneSetupPauseUntil` | `window.SceneSetupStageForChecks` / `...PlaceForChecks` / `...RoundForChecks` / `...PauseUntilForChecks` |
| `sceneSetupLastMeanM` | `window.SceneSetupLastMeanMForChecks` (новое, только чтение) |
| `sceneSetupAims` | `window.sceneSetupAims` |
| `scenePath` | `window.ScenePathForChecks` |
| `scene.` | `window.SceneForChecks.` |
| `gestureDemoPose` | `window.GestureDemoPoseForChecks` (чтение и запись) |
| `opts.` | `window.OptsForChecks.` |
| `tuning.` | `window.TuningForChecks.` (как в части 1) |
| `journal == null ? string.Empty : journal.Path` | `window.JournalForChecks == null ? string.Empty : window.JournalForChecks.Path` (новое свойство) |
| `preGame.` / `shell.` / `gestures.` / `voice.` | `window.preGame.` / `window.shell.` / `window.gestures.` / `window.voice.` |
| `CollectGestureTargets(` / `DriveGestures(` / `StepSceneSetup(` / `StartSceneSetup(` / `SceneSetupDemoShiftM(` / `GesturePointAt(` | через `window.` |
| `FindButtonByText(` / `FindTextBlockByText(` / `WaitFor(` / `VoiceFixturePath(` / `ReadWavPcm16(` / `ReadJournalLines(` | через `MainWindow.` |
| константы `SceneSetupHintReady`, `SceneSetupPlaceTitleCenter`, `SceneSetupTargets`, `SetupMaxRounds`, `SceneCheckTolM` | через `MainWindow.` |
| `void SetupReachAccuracyLow() => demos.SetupReachAccuracyLow(setupShiftPx);` | `private void SetupReachAccuracyLow() => demos.SetupReachAccuracyLow(0.20 / GestureDemo.Scene.WidthM * window.shell.ActualWidth);` (единственная содержательная замена, из брифа) |

Остальные имена (`inv`, `demos.`, `GestureDemo`, `SceneStore`, `PreGameScreen`,
`SceneSetupStage`, `PreGameChrome`, `Math`, `JournalLine` и др.) не менялись;
литералы проверок не менялись ни в одном символе.

## Поля окна, которые читает перенесённый код (правило 9)

Переписываются по ходу прогона (читаются через окно в момент проверки):
`sceneSetupStage`, `sceneSetupPlace`, `sceneSetupRound`, `sceneSetupPauseUntil`,
`sceneSetupActive`, `sceneSetupAims`, `sceneSetupLastMeanM`: присваивания в
`MainWindow.SceneSetup.cs` и `Features/SceneSetupFeature.cs`; `scenePath`, `scene` —
`MainWindow.cs`/`MainWindow.Startup.cs`; `gestureDemoPose`: `MainWindow.cs`
(SceneCheck/Solver); `opts`: парсинг аргументов в старте; `journal` —
`MainWindow.Capture.cs` (старт/стоп записи); `tuning`: `ApplyTuning`
(`MainWindow.Settings.cs`/Startup). Не переписываются после создания:
`preGame`, `shell`, `gestures` (readonly-поля), `voice` (одно присваивание на старте).

## Числа доказательства (пункт 5)

- Снимки вызовов: `.pm/baseline-calls.json` (до), `.pm/after-calls.json` (после);
  скрипт `.pm/proof.cjs` (commands: calls / summarize / groupcmp / moved).
- (а) Мультимножество (имя вызова + литералы) «корень+UiChecks до» против
  «корень+UiChecks+два новых после»: 383 = 383 записей, `MULTISET OK`, ноль
  расхождений. Группа (корень+entry+points+accuracy+answers): Assert 283+17+16+15+17
  = 348, AssertScreenFits 19+2+0+1+1 = 23, Say 31+0+0+1+3 = 35 плюс Say из ZoneAim
  в UiChecks (3→4) = 36: совпадает с брифом; корень после: 283/19/31: точно.
- (б) Перенос строк: всего снято 333 строки кода (точность 157, ответы 159,
  ZoneAim 17): дословно 194, после разрешённых замен 139, не найдено 0.
- (в) Строки кода (непустые, без строк-комментариев): корень 2143 → 1810
  (бриф: около 1815); accuracy 191; answers 191; `PreGameUiChecks.cs` 135 → 154
  (бриф: около 152; +17 тело ZoneAim, +2 usings); points 171 (не изменилась);
  entry 105 (не изменилась).
- Кодировки: все 8 затронутых файлов: UTF-8 без BOM, только CRLF, перевод строки
  в конце файла.

## Члены окна со сменой видимости

- `MainWindow.Journal.cs`: `ReadJournalLines` `private static` → `internal static`
  (`// internal: Regression/PreGameSceneSetupAccuracyRegression (К16-g)`).
- `MainWindow.cs`: `SceneSetupPlaceTitleCenter` `private const` → `internal const`
  (комментарий из брифа).
- `MainWindow.cs`: новые свойства `internal double SceneSetupLastMeanMForChecks`
  и `internal SessionJournal? JournalForChecks` (только чтение, комментарии из
  брифа), размещены рядом с полями `sceneSetupLastMeanM` и `journal`.
- Изменяемые поля состояния окна остались `private`; новых свойств записи, кроме
  существовавших `SceneForChecks`/`GestureDemoPoseForChecks`, не добавлено.

## Прогнал

- `dotnet build DanceLab.sln -p:NuitrackNet=C:/work/dancelab/data/third_party/
  nuitrack-sdk/Nuitrack/lib/csharp/nuitrack.net.dll`: сборка успешна,
  предупреждений 0, ошибок 0 (первый прогон).
- `dotnet test DanceLab.sln --no-build` с тем же ключом: exit 0:
  View 808 (пройдено 808, сбоев 0), Core 602 (600 пройдено, 2 пропущено),
  Capture 57, Voice 10 (9+1 пропущен): ровно числа брифа.
- Прогон с окном не выполнялся (по брифу делает ведущий после слияния).

## Не подтвердил / проблемы

- Абсолютные числа брифа «Assert 348 / AssertScreenFits 23 / Say 36» для группы
  выполняются для набора «корень+4 файла группы» и для «+UiChecks после задачи» с
  учётом того, что собственные вызовы помощников UiChecks (6/2/3 до задачи) в
  число 348 не входили и до, и после: инвариант «до = после» соблюдается точно
  (проверено мультимножеством).
- Поведенческих расхождений между «сниппетом брифа» (`void Run()` без await) и
  реализацией (`async Task Run()` + await) быть не может: без await порядок
  прогона нарушился бы; отмечено как отклонение №1 выше.
