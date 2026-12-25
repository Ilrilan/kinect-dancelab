# Разведка ex16: ядро (жесты, поза остановки) и сценарии на границе нормы

## Часть 1. Ядро

### src/DanceLab.Core/Gestures/GestureTargetsMath.cs

202 строк кода, 286 строк файла. Статический класс, изменяемого состояния нет: только константы.

Константы:

| Имя | Строка | Видимость | Зовущие |
|---|---|---|---|
| MinZoneFrac | 16 | public | src: StripMath.cs (2: L85, L87); trial: 0; tests: 8 |
| GapFrac | 19 | public | внутри файла (ApplyGaps, L175); src: 0; trial: 0; tests: 3 |
| StripGapFrac | 25 | public | src: StripMath.cs L88; trial: 0; tests: 1 |
| HystFrac | 28 | public | trial: HaloLayout.cs L74; src: 0; tests: 1 |
| MaxTargets | 32 | public | src: ScreenFit.cs L19; trial: Regression/UiStopPosePauseRegression.cs L151, L156; tests: 10 |
| Eps | 35 | private | только внутри файла |
| MaxPasses | 38 | private | только внутри файла |

Методы:

| Метод | Строки файла | Строк кода | Зовущие (файл: обращений) |
|---|---|---|---|
| Build | 44-68 | 22 | src: 0; tools/player_trial: GestureOverlay.cs 2 (L86, L145), HaloLayout.cs 1 (L51), Regression/ScreenZones.cs 1 (L48); tests: 12 (GestureTargetsTests.Build.cs, .Fits.cs, .Push.cs, .Pick.cs; View.Tests LayoutBandTests.Helpers.cs L182, LayoutFitsTargets.cs L110) |
| BuildStrip | 79-103 | 22 | src: 0; trial: HaloLayout.cs 1 (L50), Regression/ScreenZones.cs 1 (L47); tests: 14 (GestureTargetsTests.BuildStrip.cs; View.Tests LayoutBand*.Helpers.cs, LayoutBandFinalTests.cs L100, LayoutFitsTargets.cs L109) |
| Pick | 109-137 | 26 | src: 0; trial: HaloLayout.cs 2 (L82, L92), Regression/PreGameStyleGesturesRegression.cs 1 (L192); tests: 8 (GestureTargetsTests.Pick.cs) |
| Fits | 143-166 | 21 | src: ScreenFit.cs 1 (L33); trial: Regression/PreGameUiChecks.cs 1 (L126); tests: 15 (GestureTargetsTests.Fits.cs, .BuildStrip.cs; View.Tests LayoutBand*.Helpers.cs, LayoutFitsTargets.cs L142-L143) |
| ApplyGaps | 173-192 | 19 | private, зовёт только Build (L66) |
| SeparatePair | 194-244 | 43 | private, зовёт только ApplyGaps (L183) |
| ShrinkLeft | 246-250 | 5 | private, зовёт только SeparatePair |
| ShrinkRight | 252-256 | 5 | private, зовёт только SeparatePair |
| ShrinkTop | 258-262 | 5 | private, зовёт только SeparatePair |
| ShrinkBottom | 264-268 | 5 | private, зовёт только SeparatePair |
| Clip | 270-284 | 14 | private, зовёт только Build (L67) |

Покрытие тестами:

| Тест-файл (tests/DanceLab.Core.Tests) | Что покрывает |
|---|---|
| GestureTargetsTests.Build.cs | Build + все публичные константы (L19-L23) |
| GestureTargetsTests.BuildStrip.cs | BuildStrip + Fits (L87, L91) |
| GestureTargetsTests.Fits.cs | Fits + Build |
| GestureTargetsTests.Pick.cs | Pick + Build |
| GestureTargetsTests.Push.cs | Build (раздвижение пар, то есть ApplyGaps/SeparatePair, косвенно) |
| GestureTargetsTests.Helpers.cs | фикстуры |
| ScreenFitTests.cs, StripMathTests.cs | через MaxTargets, MinZoneFrac, StripGapFrac |
| tests/DanceLab.View.Tests/Layout*.cs | Build/BuildStrip/Fits как источник зон в фикстурах раскладки |

Предложение разреза: вынести кластер раздвижения пар зон в отдельный файл (внутренний статический класс, например GestureZoneSeparation): ApplyGaps (173-192), SeparatePair (194-244), ShrinkLeft/ShrinkRight/ShrinkTop/ShrinkBottom (246-268). Кластер 82 строки кода, наружу один вход ApplyGaps(Zone[], double). Остаток: константы + Build + BuildStrip + Pick + Fits + Clip = 116 строк кода. Граница естественная: входы сценария (построить/выбрать/проверить) против геометрии раздвижения; тесты Push.cs идут через Build и не меняются.

### src/DanceLab.Core/Canonical/StopPoseTracker.cs

201 строк кода, 285 строк файла. В одном файле четыре типа: StopPoseParams (L10-22, 13 строк кода, 10 публичных полей-порогов), enum StopPoseState (L25), StopPoseTracker (L34-152), internal static StopPoseCondition (L163-284, 90 строк кода).

Состояние:

- StopPoseTracker, поля экземпляра (L36-L45): _parameters (readonly), _hold, _fired, _holdStartWallSec, _holdStartTrackSec, _heldSec, _violationSinceWallSec (double?), _anchorBones (Vec3?[BoneCount]), _anchorRootForward, _anchorRootSide. Статических полей нет.
- StopPoseCondition: private const HalfLength (L166), private static readonly int[] RequiredBones = {1,0,4,5,6,7} (L169).

Методы StopPoseTracker:

| Метод | Строки файла | Строк кода | Зовущие |
|---|---|---|---|
| ctors | 47-55 | 8 | tests: new StopPoseTracker() в StopPoseTests.Firing.cs (4), .Stillness.cs (6), .DemoSearch.cs (1), View.Tests StubAttemptHost.cs, StopPoseWatcherTests.cs (2), StopPoseWatcherBufferTests.cs (2), TutorialFeatureTests.Helpers.cs, TutorialStepTickerTests.cs |
| State (свойство) | 58 | 1 | trial: StopPoseWatcher.cs, tests: StopPoseTests.Firing.cs 3, .Stillness.cs 4, View.Tests StopPoseWatcherTests.cs 4, AttemptFeatureTests.StopPose.cs 2 |
| HeldSec (свойство) | 61 | 1 | trial: Attempt/StopPoseWatcher.cs 2, Features/AttemptFeature.cs 2, Regression/UiStopPosePauseRegression.cs 5; tests: Firing 2, Stillness 1 |
| HoldStartTrackSec (свойство) | 64 | 1 | trial: StopPoseWatcher.cs 1, AttemptFeature.cs 1; tests: Firing 5, Stillness 4 |
| Reset | 67-71 | 5 | trial: StopPoseWatcher.cs 1, AttemptFeature.cs 2 |
| Update | 78-124 | 41 | trial: StopPoseWatcher.cs 1, AttemptFeature.cs 2; tests: Firing 4, Stillness 8, DemoSearch 1, View.Tests StopPoseWatcherTests 1, StopPoseWatcherBufferTests 3 |
| StartHold | 127-135 | 9 | private, зовёт Update (L94, L110) |
| BreakHold | 138-151 | 13 | private, зовут Update (L87) и Reset (L69) |

Методы StopPoseCondition (internal static; зовущие: StopPoseTracker.cs и src/DanceLab.Core/Canonical/StopPoseSearch.cs; trial и tests их напрямую не зовут):

| Метод | Строки файла | Строк кода | Зовущие |
|---|---|---|---|
| PoseHolds | 172-226 | 43 | StopPoseTracker.cs L80; StopPoseSearch.cs |
| Anchor | 229-240 | 11 | StopPoseTracker.cs L134; StopPoseSearch.cs |
| StillnessBroken | 247-267 | 19 | StopPoseTracker.cs L107; StopPoseSearch.cs |
| Bone | 269-272 | 4 | private, PoseHolds |
| LineAngle | 275-278 | 4 | private, PoseHolds |
| Clamp01 | 280-283 | 4 | private, PoseHolds |

Покрытие тестами (tests/DanceLab.Core.Tests):

| Тест-файл | Что покрывает |
|---|---|
| StopPoseTests.Firing.cs | Update, State, HeldSec, HoldStartTrackSec: срабатывание ровно на одном кадре и удержание Fired до Reset |
| StopPoseTests.Stillness.cs | Update, State: сброс удержания при уходе кости/корня (StillnessBroken через Update) |
| StopPoseTests.DemoSearch.cs | Update трекера + StopPoseSearch.Find |
| StopPoseTests.Helpers.cs | фикстуры кадров |
| View.Tests StopPoseWatcherTests.cs, StopPoseWatcherBufferTests.cs | StopPoseWatcher поверх массива трекеров (Update, State) |

Предложение разреза: вынести StopPoseCondition (строки 154-284, 90 строк кода) в отдельный файл Canonical/StopPoseCondition.cs. Комментарий класса сам называет его общим для StopPoseTracker и StopPoseSearch (L155), trial/tests его напрямую не трогают. Остаток: StopPoseParams + enum + StopPoseTracker = 110 строк кода. Второй разрез (параметры в свой файл) не нужен: оба куска сильно меньше 200.

## Часть 2. Сценарии проверок (tools/player_trial/Regression/)

Примечание по UiRegression.cs: бриф вёл читать остаток 429 строк в копии sr13-ui-three; копия была слита в основную ветку и удалена из C:/work/dancelab-wt в ходе разведки (согласовано с ведущим). Читал в основной папке: C:/work/dancelab/tools/player_trial/Regression/UiRegression.cs, 429 строк кода, 571 строка файла, тот же остаток.

### UiRegression.cs (остаток после выноса трёх групп, T111f8sr)

Класс MainWindow (partial), метод RunUiRegression, строки файла 69-569. Локальных полей класса нет, всё состояние в locals метода.

Корневые помощники:

| Помощник | Строки файла | Кто зовёт |
|---|---|---|
| inv, log, failures (locals) | 71-73 | весь метод |
| Say (локальная функция) | 74 | установка (L114), F4 (L507, L522), хвост (L529, L564), внутри Assert (L78) |
| Assert (локальная функция) | 75-83 | все группы остатка: помощники 1 (L109), итоговая карточка 6, предложение показа 35, настройки 9, F4 12, хвост 1 |
| uiRegressionChecks, uiChecks (locals) | 87-88 | AssertScreenFits, 7 конструкторов сегментов (L124-L152), хвост (L561) |
| AssertScreenFits (локальная функция) | 89-94 | только группа «предложение показа» (L314, L382) |
| StopPoseRunwayAsync (локальная функция) | 104-111 | передаётся в 4 сегмента: UiStopPosePauseRegression (L135), UiPauseContinueRegression (L140), UiPauseVoiceViewsRegression (L145), UiCountdownRestartRegression (L149) |

Установка: L113-119 (ApplyTuning по умолчанию, UiMode.Debug). Вызовы семи вынесенных сегментов: L120-154, 16 строк кода (UiStartRegression, UiGameScreensRegression, UiStopPosePauseRegression, UiPauseContinueRegression, UiPauseVoiceViewsRegression, UiCountdownRestartRegression, UiStartGateRegression).

Группы остатка:

| Группа | Строки файла | Строк кода | Assert |
|---|---|---|---|
| помощники и установка | 69-119 | 37 | 2 |
| вызовы сегментов | 120-154 | 16 | 0 |
| Итоговая карточка с полосой (T110y4) | 155-201 | 34 | 6 |
| Предложение показа и режим показа (T109o2) | 203-410 | 179 | 35 |
| Экран «Настройки» (T156) | 412-501 | 72 | 9 |
| F4 возвращает отладку | 503-525 | 20 | 12 |
| хвост: catch, проверка журнала flow, вердикт | 527-569 | 36 | 1 |

Разрез остатка на две части:

- Файл A, остаток UiRegression.cs: помощники и установка (37), вызовы сегментов (16), итоговая карточка (34), экран «Настройки» (72), F4 (20), хвост (36): 250 строк кода, 30 Assert.
- Файл B, новый сегмент в стиле вынесенных (например UiPreviewOfferRegression): «Предложение показа и режим показа» (L203-410): 179 строк кода, 35 Assert. Своя фикстура временного профиля и try/finally (L209-226, L398-410) переезжают целиком.
- Если остаток A надо прижать к 200: перенести в B ещё группу «Экран Настройки» (72): A = 178 строк кода, 21 Assert; B = 251 строка кода, 44 Assert, но тогда B несёт две разные истории. Без требования 200 рекомендация первый вариант.

### PreGameSceneCheckRegression.cs (сегмент «Проверка сцены», К16-e)

274 строк кода, 362 строки файла. Поля: window, checks, ui, demos (PreGameSceneDemos), inv (L25-29); ctor L31-38; Run() L40-360.

| Группа (заголовок-комментарий) | Строки файла | Строк кода | Assert |
|---|---|---|---|
| (а) точные демо-лучи в пиксель кружка | 42-79 | 31 | 7 |
| (в) во время проверки курсор жеста не показывается (S114, T110s3) | 81-89 | 7 | 1 |
| (б) лучи со сдвигом 150 пикселей, «точность ниже допуска» | 91-136 | 41 | 5 |
| покачивание на экране ошибки ведёт в главное меню (S121) | 138-145 | 6 | 1 |
| кивок на экране ошибки открывает полную настройку (S121) | 147-168 | 19 | 3 |
| (г) показ не принят, пока рука двигалась (S125, T110ac) | 170-211 | 31 | 2 |
| 1c-позже: «Позже» пропускает проверку (S114, T109s) | 213-226 | 12 | 3 |
| 1c-без-экрана: предложение проверки без сцены (S114, S121, T110b) | 228-258 | 26 | 5 |
| кивок на проверке без сцены открывает настройку (S121, T110b) | 260-273 | 12 | 1 |
| покачивание на проверке без сцены ведёт в меню (S121, T110b) | 275-291 | 9 | 1 |
| голос «да» и «нет» делает то же, что кивок и покачивание (S84, S87, T110d) | 293-309 | 14 | 2 |
| экран по предположению, плоскость курсора (S120, T110d) | 311-336 | 22 | 2 |
| после «Позже» курсор идёт по экрану по предположению (S114, S120) | 338-351 | 9 | 1 |
| без направления корпуса плоскость курсора равна null (S120) | 353-359 | 5 | 1 |

Корневые помощники: локальных функций нет; все группы зовут window, checks, ui, inv. demos зовут группы: (а) L49, (в) L85-86, (б) L99 и L153, (г) L176-177 (CheckMock). MainWindow.FindButtonByText зовут группы: (б) L115-L116, 1c-позже L218, 1c-без-экрана L249.

Предложение выноса: блок «проверка без сцены и плоскость по предположению» (L228-359, семь групп) в новый файл: 97 строк кода, 13 Assert. Остаток: 177 строк кода, 22 Assert. Одной группой меньше 74 строк кода остаток к 200 не прижать (самая большая одиночная, «(б) сдвинутые лучи», 41), поэтому граница по смыслу: «со сохранённой сценой» против «без сцены и по предположению».

### PreGameStylesRecordsRegression.cs (сегмент «стиль, записи, карточка записи, кто играет», К16-j)

203 строк кода, 255 строк файла. Поля: window, checks, ui, inv (L29-32); ctor L34-40; async Run() L42-253.

| Группа (заголовок-комментарий) | Строки файла | Строк кода | Assert |
|---|---|---|---|
| 1new: путь по новому дереву (S140, S141, T110y1) | 44-71 | 22 | 5 |
| листание у края (S149) | 73-108 | 30 | 5 |
| листание голосом (T110x2, T110y3a) | 110-137 | 24 | 2 |
| «Локинг» открывает записи, вкладки (S143, S144) | 139-158 | 16 | 2 |
| карточка записи (S145, T109lc, T110y2) | 160-200 | 36 | 8 |
| «‹ Стили» и «‹ Главное» шапки (S142) | 202-212 | 10 | 4 |
| «нет» головой: записи, стиль, меню (S142) | 214-224 | 10 | 3 |
| «Кто играет» и «Профиль» (S147, T109ld) | 226-252 | 25 | 6 |

Корневые помощники: локальных функций нет; window, checks, ui, inv по всем группам; ui.AssertScreenFits зовут группы: дерево L48, стиль L61, записи L158, карточка L174, кто играет L229, профиль L244. Статические помощники окна: FindButtonByText (L54, L114-L115, L120, L126, L184-L185, L196, L203, L208, L245), FindCardByTitle (L162), VoiceFixturePath и ReadWavPcm16 (L114-L115, L120, L126), WaitFor (L122, L128), CatalogUi.OpenCard (L169).

Предложение выноса: минимально достаточно одной маленькой группы, «‹ Стили» и «‹ Главное» шапки (L202-212, 10 строк кода, 4 Assert) или «нет» головой (L214-224, 10 строк кода, 3 Assert): остаток 193 строки кода. Рекомендация: вынести обе разом (L202-224, 20 строк кода, 7 Assert) как одну историю «выходы с записей и стиля назад по шапкам и покачиванием»: остаток 183 строки кода, 28 Assert, новый файл 20 строк кода плюс оболочка.

### PreGameVoiceSpeedAngleRegression.cs (сегмент «голос, скорость голосом и ракурс», К16-j)

203 строк кода, 256 строк файла. Поля: window, checks, ui, inv (L27-30); ctor L32-38; async Run() L40-254.

| Группа (заголовок-комментарий) | Строки файла | Строк кода | Assert |
|---|---|---|---|
| 1g-голос: фикстура «связка пять» открывает карточку (T87, T82) | 42-60 | 15 | 1 |
| 1g-скорость: голос меняет скорость на карточке (S92, T93) | 62-109 | 41 | 4 |
| 1g-ракурс: карточка записи и экран «Ракурс» (S145, S146, T109lc, T108e) | 111-253 | 118 | 19 |

Корневые помощники: локальных функций в корне нет; window, checks, ui, inv по всем группам. Локальные функции внутри группы ракурса: CardStatus (L122) и PositionButtonLabel (L123-130), зовутся только в этой же группе (CardStatus: L133, L134, L136, L179, L181, L182, L208, L209, L213, L214, L236, L238, L242, L243). Статические помощники окна: VoiceFixturePath (L47, L71-L73, L201-L202), ReadWavPcm16 (L50, L79, L92, L97, L101, L206, L211), WaitFor (L52, L81, L94, L98, L103, L208, L213, L221), FindButtonByText (L83, L139, L146, L160, L171, L185, L216), OpenRecord (L67, L235), BackToLibrary (L234).

Предложение выноса: группу «1g-голос» (L42-60, 15 строк кода, 1 Assert, 1 Say) в новый файл: связная история «фраза из фикстуры открывает карточку записи, без модели шаг пропускается». Остаток: 188 строк кода, 23 Assert. Большая группа «1g-ракурс» (118) остаётся целой: её локальные функции и вложенные пропуски шагов не рвутся.

### PreGameMenuRegression.cs (сегмент «Меню, настройки, параметры сцены», К16-f)

202 строк кода, 235 строк файла. Поля: window, checks, ui, inv (L26-29); ctor L31-37; Run() L39-233.

| Группа (заголовок-комментарий) | Строки файла | Строк кода | Assert |
|---|---|---|---|
| 1c-параметры: шесть кнопок главного меню (S116, S117, T109t1) | 41-52 | 8 | 1 |
| настройки игры: удержание, «−» и «+», граница 6,0 с, шапка, покачивание (T110ae4) | 54-135 | 77 | 13 |
| файл с известными числами: экран «Параметры сцены» (S117, T109t1, T109t2) | 137-199 | 60 | 14 |
| 1c-пусто: «Параметры сцены» без сцены (S117, T109t1, T109t4) | 201-232 | 28 | 6 |

Корневые помощники: локальных функций нет; window, checks, ui, inv по всем группам. Статические помощники окна: FindButtonByText (L87, L105, L109, L147, L177, L186, L219), SceneSetupTargets (L114), GestureDemo (L96-L98, L117, L141), ApplyTuning, DriveGestures, CollectGestureTargets, StartSceneSetup, StepSceneSetup, SaveScene.

Предложение выноса: группу «1c-пусто» (L201-232, 28 строк кода, 6 Assert) в новый файл: связная история «экран параметров без сцены: „Сцена не настроена“, „Настроить сцену“ открывает полную настройку». Остаток: 174 строки кода, 28 Assert. Формально остаток к 200 прижимает даже вынос группы «меню» (8 строк кода, остаток 194), но одна проверка шести кнопок не образует историю.
