# K16-r5: «Полная настройка», вход и точный круг: два файла

Задача R5 цепочки К16 (нарезка водителей регрессий). Источник: `tools/player_trial/Regression/PreGameRegression.cs`, строки 115–219 и 220–391 переносятся в два новых класса `Regression/PreGameSceneSetupEntryRegression.cs` и `Regression/PreGameSceneSetupPointsRegression.cs`.

Статус: в работе.

## Ход работы

- [старт] Прочитан бриф, заведён отчёт. Прочитаны план цепочки (arch-facts-regression-drivers-split.md, разделы 3–6) и разведка группы (exp-k16-scene-setup.md).
- Снимок «до»: .pm/r5_root_before.cs, .pm/r5_before_report.txt. Корень PreGameRegression.cs: 2357 строк кода, вызовы Assert( 348, AssertScreenFits( 23, Say( 36: совпадают с брифом.
- Созданы Regression/PreGameSceneSetupEntryRegression.cs и Regression/PreGameSceneSetupPointsRegression.cs (тела слово в слово, разрешённые замены); в корне на месте групп: создание и вызов setupEntry.Run(), setupPoints.Run().
- Корень: группы 115–219 и 221–391 удалены, вставлены вызовы двух новых классов после menu.Run().
- MainWindow.cs: константы SceneSetupHintDiagonal, SceneSetupHintReady, SceneSetupPlaceTitleLeft, SceneSetupPlaceTitleRight, SceneSetupZoneReturnLeft: private const → internal const с комментарием (К16-g); добавлены свойства SceneSetupActiveForChecks и SceneSetupZoneAskedForChecks рядом с полями sceneSetupActive и sceneSetupZoneAsked.
- MainWindow.SceneSetup.cs: ShowSceneSetupDone private → internal с комментарием (К16-g).
- Сборка №1: 16 ошибок CS0103: код задачи R6, оставшийся в корне, зовёт SetupEnterPoints/SetupPlaceWait/SetupDrivePass и читает demoCenter (объявления уехали в группу 2). По правилу 3 добавлены в корне однострочные пересылки void SetupDrivePass/SetupPlaceWait/SetupEnterPoints => setupPoints.*; поэтому три метода класса 2 сделаны internal с комментарием (private не компилируется с вызовом из корня: CS0122); demoCenter переобъявлен в корне одной строкой (чистое статическое чтение GestureDemo.Scene.Center, значение то же). Также добавлен using DanceLab.Core.Flow в оба новых файла (там живёт PreGameScreen).
- Сборка №2: 0 ошибок, 0 предупреждений.
- Доказательство переноса (.pm/r5_verify.cjs → .pm/r5_verify_report.txt): группа 1: снято 80, дословно 15, после замен 65, не найдено 0; группа 2: снято 142, дословно 52, после замен 90, не найдено 0 (три строки-пересылки 223–225 сочтены «после замен»: private/internal-префикс по брифу). Токены после (корень+2 файла): Assert( 348, AssertScreenFits( 23, Say( 36: равны снимку «до». Мультимножество строковых литералов: расхождений нет. Строки кода: корень 2357 → 2143 (минус 222 перенесённых, плюс 4 строки вызовов, плюс 3 пересылки и 1 demoCenter), файл 1: 105, файл 2: 171.
- Концы строк всех затронутых файлов нормализованы (.pm/r5_crlf.cjs): CRLF, UTF-8 без BOM, перевод строки в конце.
- Запущены тесты по решению целиком (dotnet test DanceLab.sln --no-build с ключом NuitrackNet), ожидание по брифу: View 808, Core 602 (600 пройдено, 2 пропущено), Capture 57, Voice 10; базовые числа «до» взяты из брифа.

Статус: завершена. Тесты: View «не пройдено 0, пройдено 808, всего 808»; Core «не пройдено 0, пройдено 600, пропущено 2, всего 602»; Capture «0 / 57 / всего 57»; Voice «0 / 9, пропущено 1, всего 10»: совпадают с брифом и между собой «до/после».

## Что сделано

- `tools/player_trial/Regression/PreGameSceneSetupEntryRegression.cs`: новый файл: класс `PreGameSceneSetupEntryRegression` (окно, checks, ui, inv), метод `Run`: подыстория «вход в полную настройку: диагональ и готовность» (бывшие строки 115–219).
- `tools/player_trial/Regression/PreGameSceneSetupPointsRegression.cs`: новый файл: класс `PreGameSceneSetupPointsRegression` (окно, checks, ui, demos, inv), метод `Run`: подыстория «точный круг по трём местам, итог и файл сцены» (бывшие строки 221–391); пересылки SetupDrivePass/SetupPlaceWait/SetupEnterPoints: методы класса с теми же телами.
- `tools/player_trial/Regression/PreGameRegression.cs`: группы удалены; после `menu.Run()`: создание и вызовы `setupEntry.Run()`, `setupPoints.Run()` подряд (второй продолжает открытый шаг показов, экран не переоткрывается); порядок вызовов корня сохранён.
- `tools/player_trial/MainWindow.cs`: `SceneSetupHintDiagonal`, `SceneSetupHintReady`, `SceneSetupPlaceTitleLeft`, `SceneSetupPlaceTitleRight`, `SceneSetupZoneReturnLeft`: `private const` → `internal const` с комментарием `// internal: Regression/PreGameSceneSetup*Regression (К16-g)`; рядом с полями добавлены `internal bool SceneSetupActiveForChecks => sceneSetupActive;` и `internal bool SceneSetupZoneAskedForChecks => sceneSetupZoneAsked;` с комментарием «только чтение: поле переписывает фича настройки».
- `tools/player_trial/MainWindow.SceneSetup.cs`: `ShowSceneSetupDone`: `private` → `internal`, комментарий `// internal: Regression/PreGameSceneSetupPointsRegression (К16-g)`.
- `knowledge/status/reports/K16-r5-scene-setup-entry-points.md`: этот отчёт.

## Таблица замен (те же, что в R1–R4)

`Assert(` → `checks.Assert(`; `AssertScreenFits(` → `ui.AssertScreenFits(`; `preGame.`, `shell.`, `gestures.`, `sceneSetupAims.` → через `window.`; `CollectGestureTargets(`, `DriveGestures(`, `StepSceneSetup(`, `StartSceneSetup(`, `ShowSceneSetupDone(`, `UpdateGestures(` → `window.…(`; `FindButtonByText(` → `MainWindow.FindButtonByText(`; константы `SceneSetupHintDiagonal`, `SceneSetupHintReady`, `SceneSetupPlaceTitleLeft`, `SceneSetupPlaceTitleRight`, `SceneSetupZoneReturnLeft` → `MainWindow.…`; `tuning.` → `window.TuningForChecks.`; `scenePath` → `window.ScenePathForChecks`; `sceneSetupStage` → `window.SceneSetupStageForChecks`; `sceneSetupPlace` → `window.SceneSetupPlaceForChecks`; `gestureDemoPose` → `window.GestureDemoPoseForChecks` (чтение и запись); `sceneSetupActive` → `window.SceneSetupActiveForChecks`; `sceneSetupZoneAsked` → `window.SceneSetupZoneAskedForChecks`; обращения `demos.`, `inv` и прочие имена не менялись.

## Доказательство переноса (пункт 5)

- Снимок «до» в `.pm` копии: `r5_root_before.cs`, `r5_before_report.txt`; скрипты `r5_before.cjs`, `r5_verify.cjs` (отчёт `r5_verify_report.txt`), нормализация `r5_crlf.cjs`.
- Вызовы по файлу до и после: `Assert(` 348 → 348, `AssertScreenFits(` 23 → 23, `Say(` 36 → 36 (сумма корня и двух новых файлов равна снимку корня «до»).
- Строки кода снятых тел: группа 1: снято 80, дословно 15, после замен 65, не найдено 0; группа 2: снято 142, дословно 52, после замен 90, не найдено 0 (в «после замен» входят три строки-пересылки 223–225: префикс `internal` и комментарий по правилу 4). Мультимножество строковых литералов корня до = сумма корня и двух файлов после: расхождений нет.
- Строки кода: корень 2357 → 2143 (минус 222 перенесённых, плюс 4 строки вызовов, плюс 3 пересылки и 1 `demoCenter`); новые файлы: 105 и 171 (группа плюс шапка и обвязка класса; оценка брифа «около 90/155»: счёт без части обвязки).

## Сборка и тесты

- Сборка `dotnet build DanceLab.sln -p:NuitrackNet=…`: предупреждений 0, ошибок 0 (сборка №1 до пересылок давала 16 ошибок CS0103 в коде R6: устранено, см. «Не подтвердил»).
- Тесты `dotnet test DanceLab.sln --no-build -p:NuitrackNet=…`: View 808/808 (отказов 0), Core 600 пройдено + 2 пропущено = 602 (отказов 0), Capture 57/57, Voice 9 + 1 пропущено = 10 (отказов 0). Числа «до» по брифу: View 808, Core 602, Capture 57, Voice 10: совпали. Прогон с окном не выполнялся (запрещено; делает ведущий после слияния).

## Члены окна со сменой видимости и поля по правилу 9

- Смена видимости: `ShowSceneSetupDone` (private → internal, MainWindow.SceneSetup.cs); пять констант подсказок/заголовков/строки возврата (private const → internal const, MainWindow.cs); три пересылки `SetupDrivePass`/`SetupPlaceWait`/`SetupEnterPoints` в `PreGameSceneSetupPointsRegression` (private → internal с комментарием, см. «Не подтвердил» п. 2). Наружу сборки ничего не открыто.
- Новые свойства: `SceneSetupActiveForChecks`, `SceneSetupZoneAskedForChecks`: только чтение, рядом с полями.
- Поля, которые читает перенесённый код (правило 9; поиск присваиваний по окну и фичам): `sceneSetupActive`: переписывается фичей (Features/SceneSetupFeature.cs, 3 присваивания true/false) → свойство только чтение; `sceneSetupZoneAsked`: переписывается фичей (7 присваиваний) → свойство только чтение; `sceneSetupStage`: переписывается фичей (6) → существующее `SceneSetupStageForChecks`; `sceneSetupPlace`: переписывается фичей (4) → существующее `SceneSetupPlaceForChecks`; `tuning`: переписывается `ApplyTuning` (окно, SettingsFeature, Regression/Duo, Regression/PreGameMenu) → существующее `TuningForChecks`; `scenePath`: присваивается в MainWindow.Startup.cs:45 → существующее `ScenePathForChecks`; `gestureDemoPose`: пишут сами перенесённые тела (5 записей) и Drivers.cs/PreGameSceneCheckRegression → существующее `GestureDemoPoseForChecks` (get+set); `sceneSetupAims`: внутреннее `internal readonly`-поле, фичей очищается и пополняется (Clear/Add) → прямой доступ `window.sceneSetupAims`, как в R3/R4. Копий полей в параметрах/полях новых классов нет: все читаются через окно в момент проверки.

## Не подтвердил / проблемы

1. Бриф называет «четыре локальные функции-пересылки (строки 223–225)»: на 223–225 их три (`SetupDrivePass`, `SetupPlaceWait`, `SetupEnterPoints`); четвёртая локальная функция группы, `SetupReachAccuracyLow` (строка 584), относится к части задачи R6 и осталась в корне. Перенёс три.
2. «Закрытыми методами» из брифа в буквальном виде (private) не собирается: код R6 в корне зовёт пересылки через `setupPoints.`: private даёт CS0122. Сделаны `internal` с комментарием `// internal: Regression/PreGameRegression (К16-g)` по образцу правила 4; наружу сборки не видны. Задача R6 их уберёт вместе с оставшимися вызовами.
3. Вставка в корне из брифа (четыре строки вызовов) не компилируется сама по себе: оставшийся код R6 зовёт `SetupEnterPoints`/`SetupPlaceWait`/`SetupDrivePass` (5 мест) и читает `demoCenter` (3 места, бывшая строка 364). По правилу 3 добавил в корне три однострочных пересылки в новый класс и повтор объявления `var demoCenter = GestureDemo.Scene.Center;` (чистое статическое чтение, значение то же); точки вызова в коде R6 не менялись.
4. Оба новых файла потребовали `using DanceLab.Core.Flow;` (там живёт `PreGameScreen`): в перечне замен брифа не указано, добавлено по ошибкам компилятора.
5. Числа строк кода новых файлов выше оценки брифа (105 и 171 против «около 90» и «около 155»): оценка, по-видимому, без части обвязки класса и шапки; счётчик: непустые строки без строк-комментариев.
6. Числа тестов «до» взяты из брифа (отдельный прогон до правок не выполнялся: правки сделаны сразу после снимка); совпадение «после» с ними получено. Живой прогон прегона pregame с окном: приёмка ведущего после слияния, не выполнялась.
