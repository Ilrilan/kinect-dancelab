# T111f8in1: часть окна «ввод», шаг 1 (листание у края, цели жеста, плоскость жеста)

Дата: 25.12.2026
Исполнитель: implementer (GLM-5.3-Flash)
Копия: C:/work/dancelab-wt/in1-gesture (ветка in1-gesture)

## План работы

1. Прочитать исходный файл, составить таблицу сущностей.
2. Вынести EdgePagerDriver, GestureTargetScanner, GesturePlaneResolver.
3. Тесты на заглушках хостов.
4. Полная проверка copy_check, замер размеров.

## Ход работы

Прочитаны MainWindow.Input.cs (692 строк кода), facts-input-members.md (G1, G2), образцы
DuoAttemptRunner/DuoZoneRenderer/DuoLayoutViewTests. Рефлексия по полям _pauseCameraList,
gestures, edgePager, gesturePlaneFromScene, gestureSceneSuppressed в tests и tools не найдена
(grep GetField пуст): правок чужих тестовых файлов не требуется.

### Перечень сущностей (разведка, таблица брифа)

| Сущность | Обязанность | Члены исходного файла (строки) | LOC | Зависимости | Новый файл и тип |
|---|---|---|---|---|---|
| EdgePagerDriver | листание у края листаемых экранов до игры и экрана положений на паузе, гистерезис экрана паузы | UpdateEdgePager 178-220, UpdatePauseEdgePager 228-271, поле _pauseCameraList 996 | 84 | gestures (курсор), shell, edgePager, preGame, game, gestureInput, stage | Features/EdgePagerDriver.cs, IEdgePagerHost; EdgePager передаётся конструктором (владелец экземпляра остаётся окном) |
| GestureTargetScanner | сбор целей жеста: обход визуального дерева, корни итогов и экранов паузы, кнопка «Нет» первой | CollectPauseGestureTargets 283-308, CollectGestureTargets(root) 395-400, закрытый обход 402-432 | 58 | game (вуаль, корни, NoButton), pauseMenuOpen, shell, VisualTreeHelper, Gesture, FlowDecl | Features/GestureTargetScanner.cs, IGestureScanHost |
| GesturePlaneResolver | плоскость жеста: сцена, предположение, демо-сцена, подавление | GestureScreenPlane 854-890 | 30 | gestureSceneSuppressed, gesturePlaneFromScene, opts, scene, GestureDemo | Features/GesturePlaneResolver.cs, IGesturePlaneHost |
| остаётся в MainWindow.Input.cs | UpdateGestures (склейка), переходники прежних имён, ленивые экземпляры, явные реализации трёх хостов, NearestPoseForGestures, голос, SetUiMode, регистрации | остальное | ~530 | прочие члены окна | MainWindow.Input.cs |

Решение по доступности: переходники UpdateEdgePager и UpdatePauseEdgePager остаются private,
CollectPauseGestureTargets, CollectGestureTargets(root), GestureScreenPlane остаются internal
(регрессии). Приватные члены окна, читаемые новыми типами (pauseMenuOpen, gestureSceneSuppressed,
gesturePlaneFromScene, scene), остаются private: явные реализации поверхностей лежат в самом
partial-классе (MainWindow.Input.cs) и читают приватные члены напрямую; вне класса новые типы
никто не читает.

Вынос выполнен: три файла Features созданы, MainWindow.Input.cs сокращён
(692 -> 577 строк кода), поля _pauseCameraList больше у окна нет (переехала в EdgePagerDriver),
поле gesturePlaneFromScene осталось окну (его пишет мост MainWindow.cs:663, вне задачи).
dead_fwd2: две отметки, из них одна моя: MainWindow.Input.cs:171 UpdatePauseEdgePager unused.
Пересылку сохраняю вопреки общей правке об удалении unused: частный бриф (п. 4) требует
переходник UpdatePauseEdgePager с прежним именем и доступностью; вторая отметка чужая
(Features/LoginFeature.cs:123, не трогаю). Размеры (LOC счётчиком): MainWindow.Input.cs 577,
EdgePagerDriver 115, GestureTargetScanner 90, GesturePlaneResolver 48, тесты 142/123/60.

## Отчёт

### Сделано

Три сущности вынесены из MainWindow.Input.cs слово в слово, окно отдаёт состояние через
явно реализованные узкие поверхности:

- EdgePagerDriver (internal sealed, tools/player_trial/Features/EdgePagerDriver.cs): тела
  UpdateEdgePager(PreGameScreen? screen) и UpdatePauseEdgePager() с док-комментариями, поле
  гистерезиса _pauseCameraList; EdgePager передаётся конструктором (владелец экземпляра остаётся
  окном). Поверхность IEdgePagerHost в том же файле: Stage, CursorVisible, LastPointing,
  StepCount, CursorX, ShellWidth, CanTurnForward/Backward, TurnPage, SetPageIndicator,
  PauseCameraOpen, PauseViewsOpen, PauseCameraPage, PauseCameraPagesCount(),
  SetPausePageIndicator, TurnPausePage.
- GestureTargetScanner (internal sealed, tools/player_trial/Features/GestureTargetScanner.cs):
  CollectPauseGestureTargets(), CollectGestureTargets(root), закрытый обход (уехал без
  переходника). Поверхность IGestureScanHost: FinalShown, FinalBandRoot, PauseViewsOpen/Root,
  PauseCameraOpen/Root, PauseMenuRoot, NoButton, PauseMenuOpen, Shell.
- GesturePlaneResolver (internal sealed, tools/player_trial/Features/GesturePlaneResolver.cs):
  GestureScreenPlane(). Поверхность IGesturePlaneHost: GestureSceneSuppressed,
  GesturePlaneFromScene, NoSensor, Regress, GameState, SceneScreen, AssumedScreen().

В окне: ленивые экземпляры (edgePagerDriver, gestureTargetScanner, gesturePlaneResolver),
переходники прежних имён, сигнатур и доступности (UpdateEdgePager, UpdatePauseEdgePager: 
private; CollectPauseGestureTargets, CollectGestureTargets(root), GestureScreenPlane: internal:
регрессии), явные реализации трёх поверхностей в конце MainWindow.Input.cs. Список приватных
членов окна, читаемых новыми типами: pauseMenuOpen, gestureSceneSuppressed, gesturePlaneFromScene,
scene: открытие internal не потребовалось: явные реализации лежат в самом partial-классе и
читают приватные члены напрямую, вне класса новые типы никто не читает. Поиск по рефлексии
(grep GetField по _pauseCameraList, gestures, edgePager, gesturePlaneFromScene,
gestureSceneSuppressed в tests и tools) пуст, правок чужих тестовых файлов не требовалось.

Таблица размеров (LOC счётчиком, до -> после):

| Файл | До | После |
|---|---|---|
| tools/player_trial/MainWindow.Input.cs | 692 | 577 |
| tools/player_trial/Features/EdgePagerDriver.cs | - | 115 |
| tools/player_trial/Features/GestureTargetScanner.cs | - | 90 |
| tools/player_trial/Features/GesturePlaneResolver.cs | - | 48 |
| tests/DanceLab.View.Tests/EdgePagerDriverTests.cs | - | 142 |
| tests/DanceLab.View.Tests/GestureTargetScannerTests.cs | - | 111 |
| tests/DanceLab.View.Tests/GesturePlaneResolverTests.cs | - | 60 |

Снято 115 строк кода окна; 1 строка-пересылка dead_fwd2 пометила и сохранена сознательно (ниже).

Новые тесты (xunit, без окна, заглушки хостов): EdgePagerDriverTests 5 фактов (переворот у края
листаемого экрана, у нелистаемого индикатор скрыт без переворота, недоступная страница не
листается, переворот экрана положений жестом, гистерезис экрана паузы снимает недодержанный
прогресс по одному разу на смену), GestureTargetScannerTests 4 факта (см. «Неверно или неточно»),
GesturePlaneResolverTests 4 факта (по сцене, по предполагаемой сцене, по демо-сцене в регрессии,
подавление).

Числа тестов: Core 1085 -> 1085 (2 пропуска), Capture 93 -> 93, Voice 22 -> 22 (1 пропуск),
View.Tests 2334 -> 2347 (разность 13 = 5+4+4 новых факта; число до получено вычитанием, прогон
до правок не делался). Строки проверки copy_check (последний прогон):

Passed!  - Failed: 0, Passed: 1085, Skipped: 2, Total: 1087 - DanceLab.Core.Tests.dll
Passed!  - Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests.dll
Passed!  - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll
Passed!  - Failed: 0, Passed: 2347, Skipped: 0, Total: 2347 - DanceLab.View.Tests.dll
Сборка без ошибок и предупреждений (build exit 0), отказов 0.

### Неверно или неточно

1. MainWindow.Input.cs после задачи 577 строк кода против оценки брифа 530-560 и выше нормы 200.
   Ответ на вопрос «необходимо ли?»: остальное не выносится в этой задаче: лимит задачи не более
   четырёх новых типов (использованы три: EdgePagerDriver, GestureTargetScanner,
   GesturePlaneResolver). Остаток и его дальнейшие шаги: склейка UpdateGestures (~120 строк),
   пикер позы NearestPoseForGestures и GestureDuoSlotViews (~65, G1 п.2 разведки), автомат и
   голова: RegisterFlowActions, RegisterFlowGuards, CancelRow, ResumeRow, AnswerHead,
   ReadFlowState, OnGestureActivated (~145, G3: по разведке делается после T111f4k), голос:
   UpdateVoice, OnVoiceStatusChanged, ToggleVoice, OnVoiceCommand, LegacyVoiceCommand,
   StepSpeedVoice (~147, G4), режим экрана SetUiMode (~65, G5), блок членов и явные реализации
   (~80). Частный бриф прямо относит их к следующим шагам цепочки.
2. dead_fwd2 пометил мой переходник «MainWindow.Input.cs:171 private void UpdatePauseEdgePager()
   => edgePagerDriver.UpdatePauseEdgePager();» как unused. Сохранён вопреки общей правке об
   удалении unused-строк: частный бриф (п. 4) требует переходник UpdatePauseEdgePager с прежним
   именем, сигнатурой и доступностью. Вторая отметка скрипта чужая (Features/LoginFeature.cs:123,
   вне задачи, не тронута).
3. Факты брифа для сканера «обход собирает кнопки с объявленными командами, пропускает
   невидимые» не проверимы на настоящем сканере без показанного окна: в неприкоренном дереве
   WPF IsVisible ложь у всех элементов; пробником в .pm подтверждено (measure/arrange/updateLayout
   и явные сеттеры Visibility кэш видимости не взводят). Прецедент проекта: 
   GestureTargetsHaveCommandsTests: правило обхода в тестах проверяется дублем
   (LayoutFitsTargets.CollectTargets) с видимостью по Visibility вдоль предков. Сбор целей
   сканером покрыт регрессиями окна; здесь оставлены 4 факта окно-независимой части: ветка
   итогов с «Нет» шапки первой и границами в координатах корня (S155, S74), ветка экрана
   положений паузы, «Нет» вне визуального дерева корня перехватывается без падения, пустой
   выбор без меню паузы и скрытой «Нет» (S148). «Цели паузы берутся из корней экранов паузы»
   видно в тестах только через «Нет»: какой корень выбран, без сбора целей различить нельзя.
4. Три прогона copy_check: два первых падали по моим ошибкам компиляции тестов (CS0649 на
   никогда не присваиваемых полях заглушек, xUnit2013 на Assert.Equal для размера коллекции в
   одно целевое), третий зелёный. Первый прогон дополнительно показал IsVisible-отказы (п. 3).

### Пропущено

В пределах брифа: нет. Вынос пикера позы (G1 п. 2), склейки UpdateGestures, голоса, режима
экрана и регистраций: следующие шаги цепочки, в эту задачу не входят.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка in1): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2347 (2334 и 13 новых фактов), отказов 0.
- Три типа прочитаны целиком. Сверка строк (split_norm.cjs, префикс `host.` снят): 54 строки старого файла, которых нет в новых, это объявление класса (добавлены три поверхности), заголовки трёх методов (стали переходниками) и строки тел, где обращения к членам окна прошли через поверхность (`gestures.`, `preGame.`, `game.`, `opts.`, `scene.`, `shell`); две строки про призрака нашлись в новом файле на прежних местах (ложное срабатывание счётчика по числу повторов). Сверка отступов (pairs_norm.cjs): 0 пар, изменившихся только пробелами.
- Отступления исполнителя приняты: переходник `UpdatePauseEdgePager` оставлен вопреки пометке сканера пустых пересылок (бриф требует прежнего имени); факты про обход дерева заменены на проверяемые без показанного окна (видимость элементов вне корня всегда ложь); закрытые члены окна не открывались (поверхности реализованы в самом классе).
- Число тестов вида до правок получено вычитанием, прогоном не замерено (взято как есть).
- Расход: 92 вызова, около 6,83 миллиона токенов; дорого, два первых прогона красные по ошибкам в тестах (CS0649, xUnit2013).
