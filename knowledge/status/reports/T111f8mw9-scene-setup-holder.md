# T111f8mw9: главное окно, держатели состояния, шаг 5 (настройка сцены)

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/mw9-scene-setup (ветка mw9-scene-setup)

## Ход работы

- MainWindow.cs до задачи: 226 строк кода (совпало с брифом).
- Пробный прогон token_rename: 16 файлов, 196 замен, 28 SUSPECT (27 объявлений в MainWindow.cs,
  1 в MainWindow.Solver.cs), WARN 0, MISSING 0, ERROR 0. Совпало с ожиданием брифа.
- Рабочий прогон token_rename --apply: APPLIED 16 файлов, 196 замен.
- Пробный прогон reflect_direct: 4 файла, 21 место переписано, 4 места HAND. Совпало с брифом.
- Рабочий прогон reflect_direct --apply: APPLIED 4 файла, 21 место.
- Ручные правки: MainWindow.cs (добавлено поле sceneSetupState рядом с windowLoginState; сняты
  16 полей состояния, 6 констант, статический массив Targets, 3 константы текстов и 4 пересылающие
  константы; шапки блоков «Полная настройка сцены» оставлены); MainWindow.Solver.cs (снято
  объявление sceneSetupRound с комментарием); SceneSetupState.cs создан; SceneSetupTexts.cs
  добавлены 3 константы подсказок; 4 места HAND в тестах заменены на прямое обращение
  window.sceneSetupState.Stage.
- Правка вне плана: в 4 тестах у Enum.Parse(Type, строка) добавлен явный каст (SceneSetupStage),
  без него присваивание свойству не компилируется (Parse возвращает object):
  FlowSceneSetupClockTests.cs (метод SetupAt), FlowSceneSetupSolverTests.cs (SetupAt),
  FlowSceneSetupStepsTests.cs (SetupAt), MainWindowFlowWiringTests.SceneSetupNod.cs.
- Правка вне плана: MainWindowFlowWiringTests.SceneSetupNod.cs снята строка
  `var type = typeof(MainWindow);`: после замены локальная `type` не использовалась бы
  (CS0219, предупреждение сборки); константа Private и using оставлены, как вел бриф.
- Правка вне плана (сборка): MainWindowFlowWiringTests.SceneSetupNod.cs, строка 50, было
  `stageField.SetValue(window, Enum.Parse(stageField.FieldType, "AccuracyLow")); // шаг открыт заново`
  (второе место с тем же полем, утилите отражения не совпало по шаблону), стало
  `window.sceneSetupState.Stage = (SceneSetupStage)Enum.Parse(typeof(SceneSetupStage), "AccuracyLow"); // шаг открыт заново`.
- Правка вне плана (сборка): MainWindowFlowWiringTests.SceneSetupNod.cs снята локальная
  константа `const BindingFlags Private = ...`: CS0219 «присвоено, но не использовано»
  считается ошибкой (предупреждения как ошибки); в отличие от констант уровня класса локальная
  константа даёт это предупреждение.
- Первая полная проверка: сборка ок, Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск)
  зелёные; View упала 5 тестов (NullReferenceException): в тестах остались вызовы хелперов
  SetField/FieldOf с отражением по перенесённым полям, их план отражения не покрывал (не совпал
  с его шаблоном). Правки вне плана, все по месту в разрешённых тестовых файлах:
  - FlowSceneSetupClockTests.cs: 10 вызовов SetField("sceneSetupPauseUntil"|"sceneSetupClock"|
    "sceneSetupRound", X) заменены на прямые присваивания window.sceneSetupState.SceneSetupPauseUntil |
    SceneSetupClock | SceneSetupRound = X; 4 вызова FieldOf(...) в Assert.Equal заменены на прямые
    чтения тех же членов.
  - FlowSceneSetupSolverTests.cs: 4 вызова SetField("sceneSetupClock"|"sceneSetupPauseUntil", X)
    заменены на прямые присваивания; 2 вызова FieldOf("sceneSetupPauseUntil") в Assert.Equal
    заменены на прямые чтения.
  Отражение GetProperty("sceneSetupFeature") осталось: фича, как и раньше, живёт в окне.
- Вторая полная проверка: сборка без ошибок и предупреждений (warn 0), четыре строки Passed!,
  отказов 0. Число тестов прежнее.

## Сделано

Таблица «имя окна: держатель и член» (все 16, начальные значения прежние):

| Имя в окне | Член sceneSetupState | Тип, начальное значение |
|---|---|---|
| sceneSetupActive | SceneSetupActive | bool, false |
| sceneSetupStage | Stage | SceneSetupStage, SceneSetupStage.Diagonal |
| sceneSetupDiagonal | SceneSetupDiagonal | double?, null |
| sceneSetupPlace | Place | SceneSetupPlace, SceneSetupPlace.Center |
| sceneSetupPoint | SceneSetupPoint | int, 0 |
| sceneSetupSolved | SceneSetupSolved | ScreenPlane?, null |
| sceneSetupLastMeanM | SceneSetupLastMeanM | double, double.NaN |
| sceneSetupCenterX | SceneSetupCenterX | double, double.NaN |
| sceneSetupCenterZ | SceneSetupCenterZ | double, double.NaN |
| sceneSetupCenterSamples | SceneSetupCenterSamples | List<(double X, double Z)>, только чтение, new() |
| sceneSetupZoneAsked | SceneSetupZoneAsked | bool, false |
| sceneSetupAccuracyLowOpenedAt | SceneSetupAccuracyLowOpenedAt | double, double.NaN |
| sceneSetupPauseUntil | SceneSetupPauseUntil | double, -1.0 |
| sceneSetupClock | SceneSetupClock | double, 0 |
| sceneSetupRound | SceneSetupRound | int, 1 (был в MainWindow.Solver.cs) |
| sceneSetupAccept | SceneSetupAccept | SceneSetupShowAccept, только чтение, new(TuningSettings.DefaultHoldSec, SceneSetupHoldDriftDeg) |

Константы (public const, те же имена и значения, док-комментарии переехали):
SceneSetupHoldDriftDeg 3.0, SetupPlaceSettleSec 1.0, SetupMaxRounds 2, AccuracyLowNodDelaySec 1.5,
SceneSetupPauseSec 4.0, SceneSetupDoneSec 4.0. Статический SceneSetupTargets стал
public static readonly (double U, double V)[] Targets, инициализатор слово в слово.
Тексты SceneSetupHintDiagonal, SceneSetupHintReady, SceneSetupHintRetry переехали в
SceneSetupTexts (public const, те же значения и док-комментарий); четыре пересылающие константы
SceneSetupPlaceTitleLeft/Right/Center и SceneSetupZoneReturnLeft сняты, читатели идут к
SceneSetupTexts.Имя. Поле окна: `internal readonly SceneSetupState sceneSetupState = new SceneSetupState();`
рядом с windowLoginState, пометка `// internal: читатели держателя (T111f8mw9)`.

Утилиты: token_rename 16 файлов, 196 замен (SUSPECT 28 по ожиданию, WARN/MISSING/ERROR нет);
reflect_direct 4 файла, 21 место, 4 HAND.

Правки руками: см. журнал выше (поле держателя; снятые объявления MainWindow.cs и MainWindow.Solver.cs;
SceneSetupState.cs создан; SceneSetupTexts.cs дополнен; 4 места HAND; касты (SceneSetupStage) в 4
тестах; снятые `var type` и локальная `Private` в MainWindowFlowWiringTests.SceneSetupNod.cs;
второе место stageField в строке 50 того же файла; 14 вызовов SetField/FieldOf в ClockTests и
SolverTests переведены на прямые обращения).

Размеры (строки кода, locfile; до замерял только там, где указано):

| Файл | До | После |
|---|---|---|
| tools/player_trial/MainWindow.cs | 226 | 194 |
| tools/player_trial/MainWindow.Solver.cs | не мерил | 55 |
| tools/player_trial/SceneSetup/SceneSetupState.cs | новый | 35 (строк кода; физических около 90) |
| tools/player_trial/SceneSetup/SceneSetupTexts.cs | не мерил | 58 |
| MainWindow.Flow.Scene.cs / Journal.cs / SceneSetup.cs / Settings.cs | не мерил | 173 / 165 / 70 / 49 |
| Regression: PreGameMenu, Demos, Accuracy, Answers, Entry, Points | не мерил | 176 / 114 / 193 / 191 / 105 / 169 |
| Shots/ShotBeams.cs, Startup/StartupProfileShots.cs, WindowGestureTick.cs, WindowSettingsLoader.cs | не мерил | 68 / 193 / 107 / 61 |
| Tests: Clock, Solver, Steps, SceneSetupNod | не мерил | 186 / 170 / 166 / 46 |

Самопроверка отступов (pairs_norm, wsonly должен быть 0): wsonly 0 во всех 21 изменённых файлах;
полные строки: ClockTests pairs 4 wsonly 0; SolverTests pairs 4 wsonly 0; StepsTests pairs 12 wsonly 0;
SceneSetupNod pairs 14 wsonly 0; MainWindow.cs pairs 102 wsonly 0; Solver.cs pairs 11 wsonly 0;
SceneSetupTexts pairs 8 wsonly 0; SceneSetup.cs pairs 25 wsonly 0; Flow.Scene pairs 2 wsonly 0;
Journal pairs 5 wsonly 0; Settings pairs 1 wsonly 0; PreGameMenu pairs 1 wsonly 0; Demos pairs 18
wsonly 0; Accuracy pairs 35 wsonly 0; Answers pairs 22 wsonly 0; Entry pairs 6 wsonly 0; Points
pairs 30 wsonly 0; ShotBeams pairs 1 wsonly 0; StartupProfileShots pairs 2 wsonly 0;
WindowGestureTick pairs 3 wsonly 0; WindowSettingsLoader pairs 1 wsonly 0.

Тесты до и после: Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2480: не изменились.
Строки Passed! второй полной проверки: Core Passed! Failed 0, Passed 1085, Skipped 2, Total 1087;
Capture Passed! Failed 0, Passed 93, Total 93; Voice Passed! Failed 0, Passed 22, Skipped 1, Total 23;
View Passed! Failed 0, Passed 2480, Total 2480. Сборка: exit 0, предупреждений 0.

## Неверно или неточно

- План отражения не покрывал все места: в тестах остались 20 вызовов хелперов
  SetField/FieldOf по перенесённым полям (шаблону утилиты не совпали). Первая полная проверка
  упала 5 тестами (NullReferenceException), переведены на прямые обращения; вторая полная
  проверка зелёная. Ожидание ведущего «4 файла, 21 место, 4 HAND» выполнено утилитой,
  но доводка потребовала ручных правок сверх HAND.
- MainWindow.cs после задачи 194 строки кода вместо ожидаемых около 185 (я не ужимал дальше:
  всё лишнее снято, остаток это члены, не входящие в задачу).
- SceneSetupState.cs 35 строк кода (около 90 физических) вместо ожидаемых около 70: счётчик
  locfile не считает док-комментарии; по физическим строкам близко к ожиданию.
- Бриф говорил «неиспользуемые объявления не являются предупреждением сборки»: для локальной
  константы это неверно (CS0219 как ошибка), снята строка `const BindingFlags Private` в
  MainWindowFlowWiringTests.SceneSetupNod.cs.
- В четырёх тестах добавлен явный каст (SceneSetupStage) к Enum.Parse(Type, строка): без него
  присваивание свойству не компилируется (Parse возвращает object).
- Размеры «до» замерены только для MainWindow.cs (226) и чисел тестов; остальных изменённых
  файлов замеров «до» нет, для таблицы даны только значения «после».

## Пропущено

Нет. Регрессии с окном в копии не гонялись (по брифу их гоняет ведущий после слияния);
git, кроме git diff/git status самопроверки, не трогался, коммитов нет.


## Первый контур ведущего (22:03 мск)

Проверено по копии mw9-scene-setup против базы bcc2c20f.

- Порог по журналам копии: сборка без ошибок и предупреждений, четыре строки прохождений, отказов 0, вида 2480.
- Дифф кода: 21 файл, 218 добавленных и 318 снятых строк; пары строк 327, изменившихся только пробелами 0.
- Перевод читателей объяснён механической заменой имён по плану: 167 пар строк.
- Остальные строки прочитаны: 97 снятых строк объявлений в MainWindow.cs и MainWindow.Solver.cs с док-комментариями; 54 строки отражения в четырёх файлах тестов, переписанные руками на прямое обращение к держателю (сверено построчно: каждое присваивание и чтение поля по имени стало присваиванием и чтением того же члена, приведения типа сняты, так как член держателя уже имеет нужный тип); поле держателя в окне; три константы текстов в SceneSetupTexts.cs.
- Держатель прочитан целиком: 16 членов с прежними типами, начальными значениями и док-комментариями, шесть констант и массив точек с прежними значениями.
- Сверка списком имён: в MainWindow.cs не осталось ни одного объявленного имени плана; в MainWindow.Solver.cs одно совпадение, реализация члена поверхности решателя SetupMaxRounds, она читает константу держателя.

Принятые отклонения

- План ведущего покрыл не всё отражение в тестах: помощники SetField и FieldOf с именами полей строками (20 вызовов в двух файлах) и второе место stageField остались за планом. Из-за них первая полная проверка упала пятью тестами; исполнитель перевёл вызовы на прямые обращения, вторая проверка зелёная. Ошибка ведущего: перед задачей искал только прямую форму GetField.
- Ожидание «около 185 строк» оказалось заниженным: по счётчику 194. Оценка сделана на глаз, без замера.
- Утверждение брифа «неиспользуемые объявления не являются предупреждением сборки» неверно для неиспользуемой локальной константы (CS0219): исполнитель снял локальную Private в одном тесте.
- После задачи в двух файлах тестов остались без читателей помощники SetField и FieldOf, в третьем мёртвый параметр stageField и тривиальный помощник TypeOfStage: вынесено в задачу зачистки.
- В MainWindow.Solver.cs остались рабочие поля решателя настройки (sceneSetupAims, sceneSetupPassAims, sceneSetupActing): в план шага не входили, отмечено для аудита архитектуры.
- Утилита ведущего plan_subs для секции с двумя приёмниками (window и MainWindow) строила неработающий шаблон: первая такая секция в этой задаче. Утилита поправлена, повторная сверка дала 167 пар вместо 148.

Размеры: MainWindow.cs 226 -> 194, MainWindow.Solver.cs 56 -> 55, SceneSetupState.cs 35 (новый), SceneSetupTexts.cs 54 -> 58 строк кода.

Расход: один исполнитель, 78 вызовов и около 2,52 миллиона токенов, 10 минут.
