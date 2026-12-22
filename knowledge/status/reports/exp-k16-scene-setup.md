# Разведка К16: группа «Полная настройка» (PreGameRegression.cs, строки 115-795)

Дата: 2026-12-22. HEAD: 8c6ee70 (main). Файл: tools/player_trial/Regression/PreGameRegression.cs (2908 строк).
Пути без префикса — от корня копии. Счёты строк — скриптами .pm/scan.cjs, .pm/q7.cjs, .pm/decl.cjs.

## 1. Границы группы

- Начало: строка 115 включительно (комментарий «// 1c-настройка (specs/player/trial-scene.md, S112, S113, T110s2)»); первая строка кода 120 (AssertScreenFits «главное меню»). Группа лежит внутри try, открытого на 104, сразу после menu.Run() (113).
- Конец: строка 795 включительно; последний непустой оператор оканчивается на 794, 795 — пустая. Строка 796 — комментарий «// 1c-назад …» следующей группы, её первый код — StartSceneSetup() на 800.
- Объём 115-795: 681 строка = 548 кода + 88 комментариев + 45 пустых (у ведущего 549/88/46 для 113-795; расхождение — строки 113-114).

Строки 784-795 (комментарий «кивок без наведённой кнопки в главном меню ничего не нажимает», 784-785):
- По состоянию экрана к полной настройке НЕ относятся: настройка уже закрыта. Предыдущая подыстория заканчивается выходом в главное меню: preGame.GoBack() (774) и assert CurrentScreen == Menu и !sceneSetupActive (775-777); в ветке пропуска голоса (780-782) состояние — меню из более раннего выхода с шага повтора (745-748).
- Сам шаг требует CurrentScreen == Menu, !gestures.HasTarget, !CursorVisible (789-790): суть — жест «кивок» на главном меню (S76, S121, T110b, 784), открытая настройка не упоминается.
- Вывод: в историю полной настройки не включать. По состоянию экрана совместим со следующей группой «1c-назад» (обе живут на меню; «1c-назад» начинает с StartSceneSetup() на 800) — отдать ей или выделить в блок «жесты главного меню». К «выходам настройки» по смыслу тоже не тянет: сами выходы из настройки — 730-733, 745-748, 774-777 — остаются в предыдущих подысториях.

## 2. Подыстории по комментариям-заголовкам и предложенный разрез

| диапазон | код | шаг экрана (кратко) |
|---|---|---|
| 115-119 | 0 | заголовок группы (только комментарий) |
| 120-157 | 36 | вход «Настройка сцены» из меню (121-124); шаг диагонали: 8 целей (130), подсказка (135), ступень 50 по умолчанию (138-140), покачивание не выходит (141-151), выбор ступени 65 (152-157) |
| 158-219 | 44 | «Дальше» к шагу готовности (158-172), 4 цели (168); покачивание на готовности ничего не делает (174-181); кивок нажимает «Готов» — шаг показов «1 из 5», целей нет (183-206); покачивание на показах не выходит (208-219) |
| 220-391 | 142 | помощники показов (221-225); (1) пять показов центра — шаг места лево (226-240); (2) вне зоны шаг держится (242-255); (3) вход в зону 1,1 с — показы (257-280); (4) показ вне зоны не принят, возврат (282-322); (5) точки левого места (324-334); (6) правое место — Done «Сцена настроена» (336-359), файл: центр <0,05 м, средняя <0,02 м (364-378); автоуход в меню 4 с (380-391) |
| 393-470 | 66 | (7б) первый круг неточный ±0,14 + второй точный — «Сцена настроена» (393-456); файл: центр <0,20 м, средняя < допуска (457-470) |
| 472-527 | 48 | (7) два круга ±0,20 — шаг «Точность низка» с тремя строками инструкции (472-522), 5 целей и AssertScreenFits (523-527) |
| 529-552 | 20 | (8) кивок на «Точность низка»: до 1,5 с ничего (529-541), позже «Повторить настройку» — готовность (542-552) |
| 554-583 | 24 | (8b) вторая рука на наведённом «Готов» — шаг показов (554-567); журнал: activate с суффиксом «[вторая рука в сторону]» (568-582) |
| 584-605 | 21 | покачивание на «Точность низка» — Done «Сцена сохранена как есть» (584-596); файл = последний экран и последнее среднее (597-605) |
| 607-638 | 22 | (9b) вторая рука без кнопки на «Точность низка»: до 1,5 с ничего (607-626), позже — готовность (627-638) |
| 640-663 | 21 | голос «нет» на «Точность низка» — Done «Сохранить как есть» (640-655), «Готов» — меню (656-658); пропуск без модели или фикстуры (662) |
| 665-688 | 21 | голос «да» на «Точность низка» — повтор, шаг готовности (665-679), выход в меню (680-683); пропуск (687) |
| 690-733 | 33 | (д) показ при движении руки не принят (690-715); после остановки принят не раньше HoldSec (716-729); выход в меню (730-733) |
| 735-748 | 12 | шаг повтора показа Retry: 4 цели (735-744); выход в меню (745-748) |
| 750-782 | 29 | голос «да» на шаге готовности: фикстура нажимает «Готов» — показы, круг 1 (750-773); выход в меню (774-777); пропуск (781) |
| 784-795 | 9 | кивок в главном меню ничего не делает (к вопросу 1 — не история настройки) |

Сумма кода: 548. Предложенный разрез на 5 частей (границы по началу подыстории; объявления помощников 221-225 отнесены к части 2, их первые использования — 228 и дальше):

| часть | диапазон | код | содержание |
|---|---|---|---|
| 1 | 115-219 | 80 | вход, диагональ, готовность, вход в показы центра |
| 2 | 220-391 | 142 | первый точный круг: центр и два места, итог, файл сцены, автоуход |
| 3 | 393-527 | 114 | неточные круги (7б) и (7), шаг «Точность низка» |
| 4 | 529-748 | 174 | жесты и голоса на «Точность низка» и готовности, показ при движении, шаг повтора |
| 5 | 750-795 | 38 | голос «да» на готовности; 784-795 (9 кода) вероятно уйдёт в следующую группу — тогда 750-782, код 29 |

Примечания: части 1 и 5 ниже полосы 110-200; вариант слияния 1+2 — 115-391, код 217 (выше 200 на 17). Граница части 2 на строке 220, а не на комментарии (1) 226: иначе объявления 221-225 остаются в части 1 при использовании в частях 2-4.

## 3. Переменные группы (115-795)

| имя | тип | объявление | использования |
|---|---|---|---|
| setupButton | Button? (var) | 121 | 121, 122, 124 |
| setupStep65 | Button? (var) | 152 | 152, 153, 154 |
| setupNext | Button? (var) | 160 | 160, 161, 162 |
| setupReady | Button? (var) | 171 | 171, 172 |
| readySteps | int | 191 | 191, 197, 202 |
| setupPassTicks | int | 221 | 221, 222, 312 |
| zoneAimsBefore | int | 285 | 285, 294, 312, 318 |
| demoCenter | var (центр GestureDemo.Scene) | 364 | 364, 367-369, 459-461 |
| setupSavedScene | var (результат SceneStore.Load) | 365 | 365-370, 373, 375-376, 378 |
| savedCenterError | double | 366 | 366, 370, 372 |
| setupShiftPx | double | 401 | 401, 481, 584 |
| setupSoftShiftPx | double | 402 | 402, 408 |
| roundOneMeanM | double | 403 | 403, 412, 422, 435, 451 |
| mixedSavedScene | var (результат SceneStore.Load) | 457 | 457-462, 467, 469 |
| mixedCenterError | double | 458 | 458, 462, 466 |
| readySideArmButton | Button? (var) | 559 | 559, 560, 562 |
| readySideAim | (double X, double Y) | 562 | 562, 563 |
| keptAsIsScene | var (результат SceneStore.Load) | 597 | 597-599, 602-603 |
| keptAsIsDiff | double | 598 | 598, 600, 605 |
| accuracyNetFixture | string? | 643 | 643, 644, 647 |
| net | byte[] | 647 | 647, 648 |
| kept | bool | 649 | 649, 651 |
| accuracyDaFixture | string? | 668 | 668, 669, 672 |
| da | byte[] (два одноимённых локала) | 672 и 764 | 672-673, 764-765 |
| voiceRestart | bool | 674 | 674, 676 |
| moveU, moveV | double (распаковка SceneSetupTargets[0]) | 694 | 694-695; 694, 696 |
| moveX | double | 695 | 695, 708, 716 |
| moveY | double | 696 | 696, 708, 716 |
| moveTri | double | 706 | 706, 708 |
| moveAims | int | 717 | 717, 719, 726 |
| ticksToAccept | int | 718 | 718, 721, 726, 729 |
| menuNodSteps | int | 786 | 786, 794 |
| sideArmActivate | bool | 570 | 570, 574, 579-581 |

Цикловые: ticks (int) в 18 циклах — 247, 262, 270, 289, 303, 312, 341, 384, 423, 439, 492, 507, 531, 542, 616, 627, 701, 719; pass (404); moveT (703); raw (571) и parsed (573) в foreach журнала.

Переменные, объявленные в одной части разреза (п. 2), а используемые в другой:
- SetupDrivePass: объявлена 223 (часть 2), вызовы 228, 326, 349 (часть 2) и 407, 481 (часть 3);
- SetupPlaceWait: 224 (часть 2) — 406, 480 (часть 3);
- SetupEnterPoints: 225 (часть 2) — 400, 477 (часть 3), 693 (часть 4);
- demoCenter: 364 (часть 2) — 459-461 (часть 3);
- setupShiftPx: 401 (часть 3) — 481 (часть 3) и 584 (часть 4, захват в SetupReachAccuracyLow).

Остальные — внутри своей части. При разрезе эти пять переезжают в общий хелпер или передаются параметрами: SetupReachAccuracyLow без setupShiftPx не собирается (584).

## 4. Локальные функции и лямбды группы

| имя | объявление | вызовы | захваты |
|---|---|---|---|
| SetupDrivePass(double,double) | 223 | 228, 326, 349, 407, 481 | demos (корень, 47) |
| SetupPlaceWait() | 224 | 406, 480 | demos |
| SetupEnterPoints() | 225 | 400, 477, 693 | demos |
| SetupReachAccuracyLow() | 584 | 586, 615, 646, 671 | demos (47) и setupShiftPx (401) |

Лямбды-аргументы WaitFor: 649 (захват поля sceneSetupStage), 674-675 и 766-767 (захват поля preGame). ZoneAim — локальная функция корня (69-85), в группе один вызов (562); внутри группы не объявлена.

## 5. Обращения к объектам, созданным в корне до группы (30-112)

| объект | обращений | первые строки |
|---|---|---|
| demos | 5 | 222, 223, 224 (создан: 47) |
| inv | 36 | 132, 140, 157 (создан: 43) |
| opts | 1 | 568 (opts.Journal) |
| checks, ui, log, failures, login, sceneCheck, previewSessionsBefore | 0 | — |

checks, ui, log, failures не упоминаются: группа ходит через локальные функции корня Say и Assert (49-50) и AssertScreenFits (87). Поправка к постановке: opts не создаётся в прологе — это поле окна private Options opts (MainWindow.cs:74), присваивается в конструкторе (MainWindow.cs:1041); journal тоже поле окна (MainWindow.cs:1010), не пролога.

## 6. Члены окна, к которым группа обращается напрямую

Drivers.cs — это partial MainWindow (Drivers.cs:33-35), поэтому его static-члены вызываются без префикса.

Поля:

| член | объявление | доступ в группе | чтение/запись | ForChecks | другие писатели |
|---|---|---|---|---|---|
| preGame | internal readonly PreGameChrome — MainWindow.cs:371 | 150 (121, 123, 125) | чтение свойств; вызовы GoBack (680, 730, 745, 774), SetSceneSetupStep (739) | нет (сам internal) | — |
| shell | internal readonly Grid — MainWindow.cs:802 | 25 (128, 167, 203) | чтение ActualWidth/Height, UpdateLayout() | нет (internal) | — |
| gestures | internal readonly GestureController — MainWindow.cs:580 | 11 (191, 197, 202) | чтение StepCount/CursorVisible/HasTarget | нет (internal) | состояние ведут DriveGestures — Drivers.cs:174-182 |
| tuning | private TuningSettings — MainWindow.cs:305 | 2 (221, 726) | чтение HoldSec | TuningForChecks, get-only — MainWindow.cs:883 | ApplyTuning — вызов вне группы 52 |
| voice | internal readonly VoiceController — MainWindow.cs:778 | 6 (644, 648, 669) | чтение ModelPresent; FeedFixture меняет контроллер (648, 673, 765) | нет (internal) | FeedFixture из группы |
| scene | private SceneSettings — MainWindow.cs:601 | 2 (593, 596; 115 — комментарий) | чтение CheckErrorM | SceneForChecks, get+set — MainWindow.cs:880 | присваивание вне группы 62; PreGameSceneCheckRegression через SceneForChecks (комментарий 880); фича через host.Scene — SceneSetupFeature.cs:93 |
| scenePath | private string — MainWindow.cs:604 | 3 (365, 457, 597) | чтение | ScenePathForChecks, get-only — MainWindow.cs:869 | MainWindow.Startup.cs:45 |
| journal | private SessionJournal? — MainWindow.cs:1010 | 1 (571) | чтение (journal.Path) | нет | конструктор окна — MainWindow.cs:1035-1041 |
| sceneSetupActive | private bool — MainWindow.cs:675 | 23 (148, 151, 216) | только чтение | нет (не нашёл grep-ом) | SceneSetupFeature.cs:136 (true), 643, 658 (false) |
| sceneSetupAims | internal readonly List — MainWindow.cs:683 | 20 (229, 235, 252) | чтение Count | нет (internal) | SceneSetupFeature.cs:140, 222, 434 (Clear); Add — 602 |
| sceneSetupStage | private SceneSetupStage — MainWindow.cs:677 | 36 (230, 236, 252) | только чтение | SceneSetupStageForChecks, get-only — MainWindow.cs:875 | SceneSetupFeature.cs:137, 190, 239, 260, 449, 483 |
| sceneSetupPlace | private SceneSetupPlace — MainWindow.cs:693 | 14 (231, 236, 276) | чтение (409, 481 — аргумент SceneSetupDemoShiftM) | SceneSetupPlaceForChecks, get-only — MainWindow.cs:878 | SceneSetupFeature.cs:143, 225, 259, 437 |
| sceneSetupRound | private int — MainWindow.cs:689 | 4 (429, 432, 498) | чтение | SceneSetupRoundForChecks, get-only — MainWindow.cs:877 | SceneSetupFeature.cs:142, 224, 436 |
| sceneSetupPauseUntil | private double — MainWindow.cs:728 | 6 (416, 423, 439) | чтение | SceneSetupPauseUntilForChecks, get-only — MainWindow.cs:879 | SceneSetupFeature.cs:154, 243, 447, 536 |
| sceneSetupLastMeanM | private double — MainWindow.cs:705 | 4 (412, 452, 598) | чтение | нет (не нашёл) | значение: MainWindow.Solver.cs:112; сброс NaN: SceneSetupFeature.cs:153, 446 |
| sceneSetupZoneAsked | private bool — MainWindow.cs:720 | 5 (294, 298, 303) | чтение | нет (не нашёл) | SceneSetupFeature.cs:148, 230, 241, 263, 578 |
| gestureDemoPose | private ReconstructedPose? — MainWindow.cs:756 | 8 (244, 259, 286) | ЗАПИСЬ (244, 259, 286, 300, 338, 707, 716; null — 725) | GestureDemoPoseForChecks, get+set — MainWindow.cs:872 | Regression/Drivers.cs:176, 182; Regression/PreGameSceneCheckRegression.cs:188, 197, 205 |

Константы и константные свойства (только чтение; ForChecks не существуют — код в том же классе): SceneSetupHintDiagonal — MainWindow.cs:1849 private const (группа: 135); SceneSetupHintReady — MainWindow.cs:1851 (164, 550, 636, 677); SceneSetupPlaceTitleLeft — MainWindow.cs:1858 (233); SceneSetupPlaceTitleRight — MainWindow.cs:1860 (330); SceneSetupPlaceTitleCenter — MainWindow.cs:1862 (430, 499); SceneSetupZoneReturnLeft — MainWindow.cs:1864 (295); SceneSetupTargets — MainWindow.cs:645 internal static (694); SetupMaxRounds — MainWindow.cs:661 internal const (404, 478); SceneCheckTolM — MainWindow.cs:620 internal static, источник SceneCheckFeature.cs:182 (399 — комментарий, 467, 470).

Методы окна (вызовы): FindButtonByText — Drivers.cs:89 internal static (121, 152, 160, 171, 559, 758); CollectGestureTargets — MainWindow.Input.cs:392 internal (130, 132, 168, 170, 204, 206, 525, 527, 562, 742, 744); DriveGestures — Drivers.cs:174 internal, 23 вызова (143-145, 176-177, 192-193, 211-213, 536-537, 547-548, 563, 587-589, 621, 632-633, 787-788); StepSceneSetup — MainWindow.SceneSetup.cs:82 internal, переадресует SceneSetupFeature.cs:496, 18 вызовов (249, 264, 272, 291, 305, 315, 343, 386, 425, 441, 494, 509, 533, 544, 618, 629, 710, 722); StartSceneSetup — MainWindow.SceneSetup.cs:66 internal (382, 737, 757); ShowSceneSetupDone — MainWindow.SceneSetup.cs:81 private (383); UpdateGestures — MainWindow.Input.cs:42 internal (314); WaitFor — Drivers.cs:308 internal static (649, 674, 766); WithHeadShift — Drivers.cs:187 internal static (788); GesturePointAt — Drivers.cs:164 internal (563, 622, 634); VoiceFixturePath — Drivers.cs:64 internal static (643, 668, 754); ReadWavPcm16 — Drivers.cs:39 internal static (647, 672, 764); ReadJournalLines — MainWindow.Journal.cs:139 private static (571); FindTextBlockByText — Drivers.cs:268 internal static (517-519).

## 7. Assert / AssertScreenFits / Say по подысториям

| диапазон | код | Assert | AssertScreenFits | Say |
|---|---|---|---|---|
| 120-157 | 36 | 9 | 2 | 0 |
| 158-219 | 44 | 8 | 0 | 0 |
| 220-391 | 142 | 16 | 0 | 0 |
| 393-470 | 66 | 6 | 0 | 0 |
| 472-527 | 48 | 4 | 1 | 0 |
| 529-552 | 20 | 2 | 0 | 0 |
| 554-583 | 24 | 3 | 0 | 1 |
| 584-605 | 21 | 2 | 0 | 0 |
| 607-638 | 22 | 2 | 0 | 0 |
| 640-663 | 21 | 2 | 0 | 1 |
| 665-688 | 21 | 2 | 0 | 1 |
| 690-733 | 33 | 3 | 0 | 0 |
| 735-748 | 12 | 2 | 1 | 0 |
| 750-782 | 29 | 4 | 0 | 1 |
| 784-795 | 9 | 1 | 0 | 0 |
| вся группа 115-795 | 548 | 66 | 4 | 4 |

Say — строки в журнал (581, 662, 687, 781; 662, 687 и 781 — ветки пропуска). Подсчёт по коду строк, части комментариев не считались (скрипт .pm/q7.cjs).

## 8. Состояние экрана между частями предложенного разреза

| часть | начинает на | заканчивает на |
|---|---|---|
| 1 (115-219) | главное меню (AssertScreenFits «главное меню» 120; click «Настройка сцены» 124) | шаг показов Points «1 из 5», круг 1, центр (194-202), целей нет (204-206) |
| 2 (220-391) | продолжает шаг показов из части 1 (221-228 не переоткрывают настройку) | главное меню: «Готов» на Done (360-363) и автоуход 4 с (389-391), sceneSetupActive=false |
| 3 (393-527) | переоткрывает сама: SetupEnterPoints() (400) | шаг «Точность низка» открыт (513-522), 5 целей (525-527) |
| 4 (529-748) | продолжает открытый «Точность низка» из части 3: сегмент (8) 529-552 НЕ переоткрывает; дальнейшие сегменты сами переоткрывают (586, 615, 646, 671, 693, 737) | главное меню (745-748) |
| 5 (750-795) | главное меню (после 745-748) | главное меню (789) |

Связности через границу файла: 1→2 (открытый шаг показов) и 3→4 (открытый шаг «Точность низка»). Если резать по этим границам, принимающий файл должен сам выйти на нужный экран: для 3→4 первый сегмент части 4 заменить на переоткрытие SetupReachAccuracyLow() (образцы вызова: 586, 615, 646) или перенести границу после сегмента (8). Границы 2→3 и 4→5 чистые (обе стороны начинают с меню или самооткрытия).

## Не нашёл / не проверено

- Точный тип demoCenter не определял: GestureDemo не объявлен в tools/player_trial (grep «class GestureDemo» — 0 вхождений), за пределы разрешённых файлов не выходил; это var = GestureDemo.Scene.Center.
- Типы setupSavedScene / mixedSavedScene / keptAsIsScene не раскрывал (var, результат SceneStore.Load(scenePath); используются только Screen, DiagonalIn, CheckErrorM: 366-378, 458-470, 598-604).
- Свойства-пересылки ForChecks для sceneSetupActive, sceneSetupAims, sceneSetupLastMeanM, sceneSetupZoneAsked: не нашёл (grep по именам с ForChecks — пусто); sceneSetupAims — само internal-поле (MainWindow.cs:683), остальные три private.
