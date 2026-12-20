# T110af3a окно: шаг места, инструкция и файл сцены версии 2

## Ход работы

- 17:40 — старт: создан отчёт, читаю спеку и код.
- 17:44 — прочитаны спека (S112, S113, S121, S128-S130, Contract «Окно: настройка сцены в трёх местах», «Ядро: хранилище сцены»), SceneStore.cs, SceneSettings.cs, SceneStoreState.cs, участки PreGameChrome (enum шагов, SetSceneSetupStep, RebuildSceneSetup, шапка, метрики) и тесты (SceneTests, GestureHeadTests, LayoutBandSceneTests, LayoutFitsTests).
- 17:44 — выяснено: синтетические состояния scene-setup* задаются в MainWindow.cs (switch по «scene-setup»/«scene-setup-low»/«scene-setup-done», строки 3970-4103) и список в Program.cs — по брифу не трогаю, это следующая задача. Кнопки «Повторить настройку»/«Сохранить как есть» на AccuracyLow уже цели жеста (SetBand ставит Tag «band-target»). Текст «‹ Главное» в шапке переключается по экрану (не по шагу) — правка не нужна.
- 17:47 — код написан: SceneStore.cs (FormatVersion 2, чтение v1 без экрана и ошибки), PreGameChrome.cs (член Place, панель шага места, SetSceneSetupPlaceHint + два геттера, три строки инструкции AccuracyLow, шрифты), тесты: SceneTests.cs (+3 теста, в damaged-тест добавлен файл без formatVersion), GestureHeadTests.cs (Place без вопроса), LayoutBandSceneTests.cs (новый тест шага места, расширён тест AccuracyLow), LayoutFitsTests.cs (шаг места в перечне, у «точность низка» задан результат). Быстрый прогон ядра: 430 пройдено, 0 провалено.
- 17:48 — запущена сборка всего решения: успешно, 0 предупреждений, 0 ошибок.
- 17:49 — dotnet test всего решения: Voice 9 пройдено / 1 пропущено (фикстуры голоса, пропуск был и раньше) / 0 провалено; Core 430 / 0; Capture 55 / 0; View 299 / 0.
- 17:50 — точечный прогон нового теста SceneSetupScreen_Place_NoBand_PlaceHintInField: 1 пройдено / 0 провалено. Отчёт заполнен, задача готова.
- 17:52 — правка по замечанию первого контура: из версии 1 даты калибровки/проверки тоже не читаются (CalibratedUtc и CheckedUtc null — вместе с Screen null и CheckErrorM NaN; экрана и проверки нет — дат быть не должно). SceneStore.cs: ParseSettings при legacyV1 читает обе даты как null, обновлены summary-комментарии (метода, класса и разбора корня). SceneTests.cs: тест переименован в Store_FormatVersion1_ScreenCheckErrorAndDatesNotRead, фикстура с обеими датами, assert'ы на null дат в current и в элементе списка версий, обновлены комментарии.
- 17:53 — сборка всего решения: успешно, 0 предупреждений, 0 ошибок; dotnet test DanceLab.Core.Tests: 430 пройдено / 0 провалено.

## Итог

### Сделано

Ядро — файл сцены версии 2 (`C:\work\dancelab-wt\t110ag\src\DanceLab.Core\Scene\SceneStore.cs`):
- `FormatVersion` = 2; `Parse` принимает версии 1 и 2; файл версии 1 читается без экрана, ошибки проверки и дат калибровки/проверки: `Screen` null, `CheckErrorM` NaN, `CalibratedUtc` и `CheckedUtc` null в текущей версии и во всех сохранённых версиях списка (`ParseSettings(el, legacyV1)`; даты обнулены по замечанию первого контура — «Параметры сцены» не должны показывать дату калибровки рядом с «экран не настроен»), диагональ, пол, направление корпуса, точка игрока и сенсоры — как прежде. Файл без `formatVersion` и с неизвестной версией (не 1 и не 2) — как прежде, всё даёт `Empty`. Сохранение всегда пишет версию 2; прочитанные старые версии списка переносятся с уже обнулёнными экраном, ошибкой и датами. `SceneStoreState.cs` и `SceneSettings.cs` не менялись — методов для версии не потребовалось.

Окно (`C:\work\dancelab-wt\t110ag\tools\player_trial\PreGameChrome.cs`):
- В `SceneSetupStep` добавлен член `Place` между `Ready` и `Points`; на нём `SetBand(false)` (полосы нет), `HeadAnswer` остаётся `(null, null)`, пара «макет + колонка» скрыта (ApplySceneSetupStepVisuals), плашки шапки остаются целями (UpdateHeaderTargetTags прячет их только на Points); заголовок экрана «Настройка сцены» и «‹ Главное» переключаются по экрану — на шаге места выглядят как на других шагах, правки не потребовали.
- Новая панель шага места в поле содержания (заголовок 0,03 H полужирным + вторая строка 0,026 H, по центру поля, как пара на шаге готовности); `RebuildSceneSetup` пересаживает в поле содержания панель места на этом шаге и пару на прочих.
- Шаг `AccuracyLow`: в колонке текста под строкой результата (текст ведёт окно прежним `SetSceneSetupResult`) три строки постоянным текстом: «Кивок — повторить настройку», «Покачивание головой — сохранить как есть», «Можно голосом: „да“ или „нет“» (видимость ведёт ApplySceneSetupStepVisuals, шрифты 0,026 H — UpdateSceneSetupMetrics). Кнопки «Повторить настройку»/«Сохранить как есть» уже были целями жеста (BandItem по умолчанию IsTarget, SetBand ставит Tag «band-target», ореолы и наведение работают) — отдельной доработки по образцу шага диагонали не потребовало.

Тесты: `tests/DanceLab.Core.Tests/SceneTests.cs` (+3: v1 без экрана/ошибки/дат, v2 целиком, запись после v1 даёт v2 с переносом версий; в Store_DamagedFile_GivesEmpty добавлен файл без formatVersion), `tests/DanceLab.View.Tests/GestureHeadTests.cs` (Place: вопроса «да/нет» нет), `LayoutBandSceneTests.cs` (новый SceneSetupScreen_Place_NoBand_PlaceHintInField: целей 2 — только шапка, полосы нет, тексты в поле, макет не рисуется; тест AccuracyLow расширен: результат + три строки инструкции по порядку, шрифт не меньше 0,026 H), `LayoutFitsTests.cs` (в перечень шагов добавлен «Полная настройка: шаг места», у «точность низка» задана строка результата).

### Точные сигнатуры добавленных членов

- `SceneStore.FormatVersion`: `public const int FormatVersion = 2` (было 1).
- `SceneStore.ParseSettings(JsonElement el, bool legacyV1)` — private static, прежний без параметра bool.
- `PreGameChrome.SceneSetupStep.Place` — новый член enum между `Ready` и `Points`.
- `public void SetSceneSetupPlaceHint(string title, string remaining)`
- `public string SceneSetupPlaceTitleText` и `public string SceneSetupPlaceRemainingText` — геттеры для проверок регрессии (добавлены сверх брифа по образцу соседних SceneSetupHintText и др.; не нужны — следующая задача может их игнорировать).
- Приватные поля: `sceneSetupPlacePanel`, `sceneSetupPlaceTitle`, `sceneSetupPlaceRemaining`, `sceneSetupPlaceTitleText`, `sceneSetupPlaceRemainingText`, `sceneSetupLowInstructions`, `sceneSetupLowInstructionLines` (TextBlock[3]).

### Прогнано

- Сборка (после правки по замечанию): `dotnet build C:/work/dancelab-wt/t110ag/DanceLab.sln -v q -nologo -p:NuitrackNet=...` — успешно, предупреждений 0, ошибок 0.
- Тесты после правки: `dotnet test tests/DanceLab.Core.Tests/DanceLab.Core.Tests.csproj` — 430 пройдено / 0 провалено.
- До правки, весь прогон: `dotnet test C:/work/dancelab-wt/t110ag/DanceLab.sln -p:NuitrackNet=...` — 0 провалено: Core.Tests 430 / 0, View.Tests 299 / 0, Capture.Tests 55 / 0, Voice.Tests 9 / 1 пропущено (голосовые фикстуры, был до правок) / 0.
- Точечно: новый тест шага места — 1 пройдено / 0 провалено.

### Не подтвердил / следующий задаче

- Синтетическое состояние `scene-setup-place` НЕ добавлено: состояния `scene-setup*` задаются в `tools/player_trial/MainWindow.cs` (switch по «scene-setup»/«scene-setup-low»/«scene-setup-done», строки 3970-4103, плюс список в `Program.cs`, Options.PreGameShotStates) — по брифу их не трогаю; добавить `scene-setup-place` (заголовок «Сместитесь на шаг влево», строка «Осталось 40 см») — следующей задаче.
- Регрессия в MainWindow.cs не трогалась. Из-за нового внешнего вида следующие её шаги потребуют обновления следующей задаче: снимки/шаги «scene-setup-low» (появились три строки инструкции в поле содержания) и шаги настройки сцены в `--regress pregame` (новый шаг Place: сейчас окно его не ставит и не показывает подсказку места — переходы Ready → Points идут как прежде, ломаться нечему, но перечень шагов и журнал места — зона следующей задачи).
- Подтверждено числами: кнопки «Повторить настройку»/«Сохранить как есть» — цели жеста и до этой правки (BandItem.IsTarget по умолчанию → Tag «band-target», тест SceneSetupScreen_AccuracyLow_TwoBandButtons считает их в BandBounds), поэтому «сделать по образцу шага диагонали» не потребовалось.
