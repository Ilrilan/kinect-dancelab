# Ревью первого контура T112s-c8

Вердикт: блокирует. Два блокирующих замечания: нет теста на операцию ShowGameRoot (требование 3), требование 1 не закрыто в области 3 (исполнитель объявил остановку по бюджету). Поведение продукта по коду во всех четырёх областях не изменилось. Остальное не блокирует. (Снято правками, см. раздел «Дополнение после правок»: итоговый вердикт не блокирует.)

Коммиты копии C:/work/dancelab-wt/t112sc8 (ветка t112sc8): 6834f081 (код, 16 файлов, все изменённые, новых файлов нет) и b4931dc3 (отчёт задачи). Незакоммичены только commit-msg-1.txt и commit-msg-2.txt, как велит бриф.

## Блокирует

1. Блокирующее. Требование 3 («Тест на каждую новую операцию вида проверяет вызов из фичи и умеет падать») не выполнено для ShowGameRoot: заглушки пишут вызовы, но ни один тест их не проверяет.
   - tools/player/Features/LoginEntryStep.cs:92 `host.ShowGameRoot(!pre); // корень игры: скрыт на экранах до трека, показан в игре (T112s-c8)`
   - В диффе tests/ по LoginEntryStepTests.cs:191-192 и LoginFeatureTests.Helpers.cs:133-134 добавлены только `public List<bool> GameRootCalls { get; } = new List<bool>();` и `public void ShowGameRoot(bool on) => GameRootCalls.Add(on);`, утверждений нет.
   - grep GameRootCalls по tests: только эти определения (LoginFeatureTests.Helpers.cs:133, :134; LoginEntryStepTests.cs:191, :192).
   - Отчёт исполнителя T112s-c8.md:47-48 утверждает обратное: «Тест на каждую новую операцию вида проверяет вызов из фичи и падает при расхождении».
   - Если `!pre` заменить на `pre`, ни один тест не упадёт.

2. Блокирующее по букве требования 1. Исполнитель объявил остановку по бюджету (T112s-c8.md:73-78); принимать частично или возвращать, решает ПМ. В интерфейсе, названном брифом c8 (GestureTargetScanner.cs:23-39), остались члены с типами окна:
   - GestureTargetScanner.cs:39 `Grid Shell { get; }`
   - GestureTargetScanner.cs:23 `Panel FinalBandRoot { get; }`, :27 `Panel PauseViewsRoot { get; }`, :31 `Panel PauseCameraRoot { get; }`, :33 `Panel PauseMenuRoot { get; }`
   - Эти пять членов не покрывает ни одна из «других задач» (сцена, носители, второй вид). Про ISensorSessionHost.cs:20-21 см. вопрос 4.

## Стоит поправить

3. Не блокирующее. Второй потребитель SetGhostCameraYaw без теста: ViewsFeature.cs:182 и :235 `host.SetGhostCameraYaw(YawRad(cam));`. FakeHost пишет GhostYawRad (ViewsFeatureTests.Helpers.cs:118-119), но grep GhostYawRad по tests находит утверждения только в AngleRingTests.cs (:50, :70, :85). Если убрать вызов из SwitchAngle, ни один тест не упадёт.

4. Не блокирующее. Мёртвые члены в заглушках (члены сняты с интерфейсов, в заглушках остались):
   - LoginFeatureTests.Helpers.cs:173 `public System.Windows.Controls.DockPanel PlayRoot { get; } = new System.Windows.Controls.DockPanel();`: мёртвый (grep PlayRoot по tools/player находит только MainWindow.Login.cs:116, MainWindow.ModeView.cs:29, HudShellView.cs:70) и сразу создаёт элемент WPF, отчего заглушка по-прежнему не безоконная. Утверждение отчёта T112s-c8.md:41 «переведены на записывающие заглушки без элементов WPF» для неё неверно. Комментарий LoginFeatureTests.Surface.cs:4 «заглушки держат WPF-элементы (Root, PlayRoot)» описывает уже мёртвый член.
   - LoginEntryStepTests.cs:228 `public System.Windows.Controls.DockPanel PlayRoot => null!;`: мёртвый.
   - ViewsFeatureTests.Helpers.cs:129 `public Canvas AngleRing { get; } = null!;` и :135 `public GhostCanvas Ghost { get; set; } = null!;`: мёртвые (IViewsHost их больше не требует). CarrierOpenRaceTests.cs:44 `host.Ghost = new GhostCanvas();` пишет, вероятно, в этот же член (не проверял), то есть создаёт элемент WPF впустую.

5. Не блокирующее, решение ПМ (доложить в c8 или завести задачу). Кольцо ракурса не полностью без типов окна: детектор не видит Button и Brush.
   - IViewsHost.cs:36 `List<Button> RingButtons { get; }`
   - AngleRing.cs:111 `internal void StyleRingButton(Button button, bool selected)`, :44-47 четыре shim с Brush, :13-15 using System.Windows, System.Windows.Controls, System.Windows.Media
   - ViewsFeature.cs:147 `private List<Button> ringButtons => host.RingButtons;` и циклы подсветки после :182 и :235
   - Типы Button и Brush в список требования 1 не входят, буква выполнена. Принцип 1 эталона (architecture.md:16) и правило 9 (architecture.md:265) для подсветки выбранного ракурса не выполнены: фича красит кнопки WPF. В остатках отчёта не перечислено (T112s-c8.md:16-17 только «StyleRingButton (подсветка из ViewsFeature) не тронут»).

6. Не блокирующее, отклонение от раздела «Решение ведущего (дизайн)», поведение то же. Все пять операций вида положены в поверхности окна I*Host и реализованы в окне, а не в I<Name>View у хрома. Бриф t112s-c8.md:16 «фича получает узкую поверхность I<Name>View с операциями и не ссылается на типы окна», :18 «Реализует вид (хром), фича зовёт операции.», :23 «реализация живёт в классе хрома, которому принадлежит элемент».
   - Факт: IViewsHost.cs:45, :49, :52; ISettingsHost в SettingsFeature.cs:70-75; Login/ILoginEntryStepHost.cs:43-45; реализации MainWindow.Views.cs:84-114, MainWindow.Settings.cs:66-75, MainWindow.Login.cs:116.
   - У AngleRing и ViewsFeature поверхность вида уже есть: AngleRing.cs:25 и ViewsFeature.cs:59 `private readonly IViewsView game;`.
   - Правило 9 требует показ только через I<Name>View; I<Name>Host по architecture.md:258 временная и должна сузиться до пустой к T111f7, пять операций показа её растят.
   - По указанию ведущего вынесено в отдельную задачу, в дополнении не проверялось.

## Заметки

7. AngleRing.cs:39-40 («чтобы перенесённые тела остались слово в слово»), а также :3 и :51: после c8 тела PopulateAngles (:56-98) и AddRingButton (:104-108) уже не слово в слово. Шапка :6-9 это объясняет, строки :39-40 устарели частично.
8. Побочная правка: ViewsFeature.cs:62 комментарий «ход танца зовёт ракурсы в ответ» заменён на «ход танца зовут ракурсы в ответ» (hunk @@ -58,7 +59,7), требование 4 «Побочных правок нет». Вреда нет.
9. AngleRingTests: Left и Top записываются, но не проверяются (AngleRingTests.cs:47-48, :66-67 читают только Cam и Selected); делегат picked ни одним тестом не вызывается, связка «клик, значит SwitchAngle» (MainWindow.Views.cs:109) без теста. Слабее прежнего не стало: позиции раньше тоже не проверяли.

## Ответы на вопросы

1. Кольцо ракурса: подтверждено. IViewsHost.cs: члены Canvas AngleRing и GhostCanvas Ghost сняты, вместо них ClearAngleRing (:45), AddAngleRingButton (:49), SetGhostCameraYaw (:52); RingButtons (:36) остался. Очистка: прежнее тело (foreach с Remove по ringButtons, затем Clear) перенесено в MainWindow.Views.cs:84-92 слово в слово, AngleRing.cs:58 зовёт host.ClearAngleRing(). Кнопка: прежде AngleRing строил кнопку, красил StyleRingButton, ставил SetLeft и SetTop, подписывал клик, добавлял на холст и в список; теперь AngleRing.cs:104-108 передаёт данные, окно строит в том же порядке (MainWindow.Views.cs:94-112). Кисти те же: StyleRingButton (AngleRing.cs:111-115) берёт host.Text, RingIdle, RingActive, RingActiveText, это WindowBrushes.* (MainWindow.Views.cs:133-136); окно ставит их же (:105-106). Азимут призрака: AngleRing.cs:71 и :96 (раньше :76, :101), ViewsFeature.cs:182 и :235 (номера прежние), реализация MainWindow.Views.cs:114 `ghost.CameraYawRad = yawRad`. Типы Canvas и GhostCanvas в AngleRing.cs и ViewsFeature.cs не упоминаются; Button, Brush (AngleRing.cs) и MediaElement (ViewsFeature.cs:146) остались, см. замечание 5.

2. Окно настроек: подтверждено. ISettingsHost (SettingsFeature.cs:70-71, :75): PlayAreaHostWidth, PlayAreaHostHeight и SetPlayAreaSize(width, height, left, top, right, bottom), только double. SettingsWindowChrome.cs:46-47: Layout по двум double, затем SetPlayAreaSize(width, height, 0, top, 0, 0). Окно (MainWindow.Settings.cs:70-75) применяет ширину, высоту и Margin(left, top, right, bottom) в прежнем порядке. Thickness и Size в сигнатуры не попали: Thickness строится внутри окна (:74).

3. Корень игры: подтверждено. Login/ILoginEntryStepHost.cs:45 `void ShowGameRoot(bool on);`, член DockPanel PlayRoot снят; LoginEntryStep.cs:91-92 сначала показывает корень до игры, затем host.ShowGameRoot(!pre); MainWindow.Login.cs:116 ставит Visible или Collapsed, как прежде. Размер корня: по коду EdgePagerDriver.cs:30-31 читает `double ShellWidth { get; }` из IEdgePagerHost (комментарий: shell.ActualWidth); CaptureGestureTracker.cs:39-40 держит captureWidth и captureHeight (комментарий: снимок shell.ActualWidth и shell.ActualHeight), значения приходят параметрами Snapshot(plane, width, height) (:55-60). Оба файла в диффе отсутствуют, код не менялся. Grid Shell они не читают, исполнитель прав. Читает его сам GestureTargetScanner.cs:80 и :112 (TransformToAncestor(host.Shell)), то есть член нужен для координат, а не для размера. Посылка области 3 брифа (заменить чтение двух чисел) кодом не подтверждается, нужна другая операция.

4. Полнота против требования 1. Осталось в коде внутри строк, названных брифом c8 (область 3): GestureTargetScanner.cs:23, :27, :31, :33 (Panel-корни), :39 (Grid Shell), ISensorSessionHost.cs:20 (Grid Views), :21 (Grid SceneView). По принадлежности: Panel-корни и Grid Shell входят в c8, их не покрывает ни задача сцены, ни носители, ни второй вид. ISensorSessionHost.cs:20-21 названы в брифе c8, но по содержанию это зона «сцена»: их читатель SensorSessionController.cs:50-51 переключает видимость панелей по режиму сцены. В трёх других областях (кольцо и призрак, окно настроек, корень игры) требование 1 выполнено по списку типов брифа.

5. Тесты. Мой прогон без сборки: dotnet test --no-build --filter "FullyQualifiedName~AngleRingTests|FullyQualifiedName~SettingsWindowChromeTests", итог «Passed! Failed: 0, Passed: 8, Skipped: 0, Total: 8». Заглушки без WPF проверяют вызовы и умеют падать: SettingsWindowChromeTests.cs:23-24 и :37-38 сравнивают весь кортеж шести double; AngleRingTests.cs:45-50 и :65-70 проверяют число, код, выбранность и азимут, :85 азимут остался NaN без вызова, :97-99 порядок (очистка перед добавлением). Исключения: ShowGameRoot и SwitchAngle без утверждений (замечания 1 и 3). Ожидания не ослаблены: прежде проверялись счётчики и Tag, теперь те же данные плюс азимут и порядок. Длина: по моему счёту (непустые строки, не начинающиеся с //) все изменённые файлы не длиннее 200: LoginEntryStep.cs 199 (на main 200), LoginEntryStepTests.cs 194, LoginFeatureTests.Helpers.cs 192, ViewsFeatureTests.Helpers.cs 182, ViewsFeature.cs 180, SettingsFeature.cs 169, AngleRingTests.cs 157. История копии здорова: два коммита, новых файлов нет, незакоммичены только commit-msg-*.txt. Комментарии правдивы, кроме двух мест (замечания 4 и 7). Совпадение упавших до и после не подтвердил, см. ниже.

6. Детектор (регэксп из вопроса, tools/player/Features копии): 73 строки, 74 члена (в ICarrierEventsHost.cs:17 два члена на строке). По зонам (зону назначал по файлу): кольцо ракурса и призрак 0; окно настроек 0; корень игры 0; сканер жестов 5; сцена 11; носители 8; карточка записи 30; второй вид 19. Полный список (пути от tools/player/Features/):
   - Сканер жестов (5, зона c8): GestureTargetScanner.cs:23, :27, :31, :33, :39.
   - Сцена (11): SceneFeature.cs:29, :32, :35, :38, :138, :139, :140, :141; SceneSetupFeature.cs:108; ISensorSessionHost.cs:20, :21.
   - Носители (8): ICarrierEventsHost.cs:17, :18; MediaHost.cs:49, :50, :51, :52, :53; ViewsFeature.cs:146.
   - Карточка записи (30): IRecordCardStartHost.cs:19, :22, :24; IRecordCardSpeedHost.cs:17, :18; IRecordCardFeatureHost.cs:15, :23, :24, :25; IRecordCardLoaderHost.cs:20, :36, :37, :38, :43, :44; RecordCardHostBridge.cs:38, :52, :53, :54, :56, :57; RecordCardSpeed.cs:69, :70; RecordCardStart.cs:51, :54, :56; RecordCardFeature.cs:108, :116, :117, :118.
   - Второй вид (19): IViewsHost.cs:30, :31, :32, :33, :34, :35, :37, :38, :39; SecondViewController.cs:49, :50, :51, :52, :53, :54, :55, :56, :57; ICarrierEventsHost.cs:19.
   - Пересечения: MediaHost.cs:51-53 (Grid VideoPanel, GhostPanel, SecondViewPanel) отчёт исполнителя относит ко второму виду; MediaElement в карточке записи и во втором виде одновременно входят в зону носителей.
   - После переноса сканера (дополнение): 68 строк, сканер 0.

## Не подтверждено

- Сборка 0 ошибок и 0 предупреждений: билды запрещены. Косвенно: прогон без сборки поднялся на имеющихся бинарниках; соответствуют ли они коммиту 6834f081, не проверял.
- node tools/code_size/code_size.ts 200 не гонял; мой счёт грубее (строки с комментарием в конце считаются кодом), перелимита нет по этой верхней оценке.
- Упавшие до и после совпадают по средовой причине: отчёт даёт только числа (75 всего; 51 прошло и 24 упало до; 49 и 26 после; LoginFeatureTests 12 и 20). Смещение на 8 тестов объяснено средой, по именам не проверено; базовой линии на main у меня нет (сборка запрещена). Заглушка LoginFeatureTests из-за мёртвого new DockPanel() (замечание 4) всё равно остаётся с элементом WPF. Стоит поручить критику сравнить имена упавших.
- Поведение живого окна: player не запускался (запрет).
- CarrierOpenRaceTests.cs:44: тот ли это FakeHost из ViewsFeatureTests.Helpers, не проверял.

## Дополнение после правок (коммиты 4cff4161 и ce6113ce, дифф b4931dc3..t112sc8)

Вердикт дополнения: не блокирует. Оба блокировавших замечания сняты, новые замечания не блокирующие. Дифф: два новых файла тестов (LoginFeatureTests.GameRoot.cs, ViewsFeatureTests.GhostYaw.cs), перенос R095 GestureTargetScanner.cs из Features/ в корень tools/player, правки LoginEntryStep.cs, LoginEntryStepTests.cs, LoginFeatureTests.Helpers.cs, ViewsFeatureTests.Helpers.cs и отчёта.

1. Блокировавшее 1 (нет теста на ShowGameRoot): снято.
   - tests/DanceLab.View.Tests/LoginEntryStepTests.cs:61-72, факт ShowPreGame_GameRootHiddenPreGame_ShownInPlay: после ShowPreGame(true) `Assert.Equal(new[] { false }, host.GameRootCalls);`, после ShowPreGame(false) `Assert.Equal(new[] { false, true }, host.GameRootCalls);`. Тот же факт через второй вход, LoginFeatureTests.GameRoot.cs:12-24 (класс LoginFeatureTests). Вход в игру даёт true, уход даёт false.
   - Умеет падать: без вызова список пуст, при замене `!pre` на `pre` первым идёт true, при возврате прежнего порядка вызов не доходит до записи. Мой прогон без сборки (AngleRingTests, SettingsWindowChromeTests, LoginEntryStepTests, ViewsFeatureGhostYawTests, LoginFeatureTests.ShowPreGame_GameRootHiddenPreGame_ShownInPlay): «Passed! Failed: 0, Passed: 17, Total: 17». Потребитель операции в коде один: LoginEntryStep.cs:91 (объявление Login/ILoginEntryStepHost.cs:45, реализация MainWindow.Login.cs:116).
   - Оценка решения. ShowGameRoot перенесён первой строкой ApplyStage (LoginEntryStep.cs:91-93), прежде он шёл второй. Это отход от буквы требования 2 («тот же порядок эффектов»), сделанный ради теста: при прежнем порядке NRE от Root заглушки случается раньше вызова. По существу порядок ненаблюдаем: два присваивания Visibility на потоке окна, подписок на смену видимости в tools/player нет (grep IsVisibleChanged|RegisterPropertyChangedCallback: 0), регрессии проверяют конечное состояние (PreGameLoginRegression.cs:48, PreGamePlaybackRegression.cs:148). Допустимо. Побочный эффект решения в замечании 11.
   - Оба факта пишут вызовы через Record.Exception (LoginEntryStepTests.cs:65, :69; LoginFeatureTests.GameRoot.cs:17, :21): глотают любое исключение из ShowPreGame, поэтому всё после второй строки ApplyStage им не видно. Для проверки операции достаточно.

2. Блокировавшее 2 (типизированные члены сканера): снято по букве требования 1 решением ведущего, с оговоркой по существу.
   - Перенос: R095, tools/player/Features/GestureTargetScanner.cs в tools/player/GestureTargetScanner.cs; в диффе только шапка-комментарий (2 строки добавлены, 1 заменена), похожесть 95%. Пространство имён то же, DanceLab.Player (GestureTargetScanner.cs:16), правок using нет. Поведение не меняется: код не менялся.
   - Вызовы на месте: MainWindow.Input.cs:190-191 (поле и `new GestureTargetScanner(inputHost)`), InputWindowHost.cs:21 и :46-56 (явная реализация IGestureScanHost), tests/DanceLab.View.Tests/GestureTargetScannerTests.cs:21-52 (заглушка), :87, :109, :125, :143 (создания).
   - Детектор по tools/player/Features: 68 строк (было 73), сканер 0. По зонам теперь: кольцо ракурса 0, окно настроек 0, корень игры 0, сцена 11, носители 8, карточка записи 30, второй вид 19.
   - Оговорка: члены с типами окна никуда не делись, GestureTargetScanner.cs:25, :29, :33, :35 (Panel-корни) и :41 (Grid Shell), они лишь вышли из зоны детектора. Основание «переходник слоя окна, не фича» верно отчасти: соседние помощники ввода с тем же хостом (EdgePagerDriver.cs, а по шапке InputWindowHost.cs:5 ещё GesturePlaneResolver и GesturePosePicker) остаются в Features/. Как разграничивать, решает ведущий.

3. Мёртвые члены и новые тесты.
   - Сняты по диффу: DockPanel PlayRoot в LoginEntryStepTests.cs и LoginFeatureTests.Helpers.cs, Canvas AngleRing в ViewsFeatureTests.Helpers.cs.
   - GhostCanvas Ghost у FakeHost оставлен (теперь ViewsFeatureTests.Helpers.cs:134); исполнитель пишет, что он живой. Факт: grep `\.Ghost\b` по tests находит одну запись, CarrierOpenRaceTests.cs:44 `host.Ghost = new GhostCanvas();`, и ни одного чтения (две остальных встречи это явные реализации IRecordCardLoaderHost.Ghost в других заглушках); в tools/player чтений host.Ghost нет (первый проход). Член только пишется: тест создаёт элемент WPF, который никто не читает. Формально не мёртвый, по сути бесполезный; снимать вместе со строкой :44 в задаче носителей (T112y-b2). В первом проходе я не был уверен, тот ли это FakeHost: подтверждено, тот.
   - Тест на SwitchAngle: ViewsFeatureTests.GhostYaw.cs:11-26, ViewsFeatureGhostYawTests.SwitchAngle_WithoutVideo_SetsGhostCameraYawThroughView: `Assert.Equal(ViewsFeature.YawRad("c03"), host.GhostYawRad);`, без элементов WPF, уронить может (без вызова остаётся NaN), в моем прогоне зелёный. Покрыт один из двух узлов, без видео; узел с видео (ViewsFeature.cs:235) безоконного утверждения по-прежнему не имеет. Замечание 3 первого прохода снято наполовину.
   - AddAngleRingButton: расхождения с первым проходом нет. Операция и в первом проходе была только с данными: IViewsHost.cs:49 `void AddAngleRingButton(string cam, string label, double left, double top, bool selected, Action<string> picked);`, файл в этой правке не менялся. Замечание 5 первого прохода было про другое: список кнопок `List<Button> RingButtons` (IViewsHost.cs:36), StyleRingButton(Button, bool) и shim с Brush (AngleRing.cs:44-47, :111), то есть подсветку выбранного ракурса; заметка 9 про непроверяемые Left и Top. Отчёт исполнителя (T112s-c8.md:55-58) излагает это верно.

4. Отчёт задачи: в целом правдив (факты тестов по факту, непоправленное названо), с двумя неточностями.
   - Упавшие «после» по именам не выписаны: только числа (26 всего, LoginFeatureTests 20) и «ещё 8 того же класса» в базовой линии (T112s-c8.md:68-82). Совпадение упавших до и после по-прежнему не подтверждено.
   - Раздел детектора (T112s-c8.md:90-97) не сходится: 11 + 8 + 16 + 19 = 54 против 68 строк; по моему счёту карточка записи 30 (не 16), IViewsHost 9 и SecondViewController 9 (не 8 и 8).

Новые замечания (все не блокирующие):

11. Стоит поправить, решение ПМ. Root заглушки LoginFeatureTests сделан null! (LoginFeatureTests.Helpers.cs:48 `public System.Windows.FrameworkElement Root => null!;`, прежде `new Grid()`), чтобы факт GameRoot шёл без окна. Прямых чтений `.Root` в файлах LoginFeatureTests*.cs нет (grep), но любой StaRunner-тест класса, доходящий до ApplyStage, после восстановления среды получит NRE на preGame.Root вместо зелёного; комментарий «StaRunner-тесты этого класса и так падают средой» описывает временное состояние машины и устареет. Вариант: ленивый Root (`root ??= new Grid()`, как у ViewsPaneHost, AngleRingTests.cs:168), но тогда факты GameRoot в сбойной среде не будут зелёными. Число задетых тестов не проверял.
12. Стоит поправить. Устаревший путь в комментарии MainWindow.Input.cs:185 «тела ушли в Features/EdgePagerDriver.cs, Features/GestureTargetScanner.cs и» после переноса. Тот же старый путь стоит в датированной записи specs/player/architecture.md:364 (история закрытой задачи, править необязательно). Комментарий LoginFeatureTests.Surface.cs:4 (Root, PlayRoot) исполнителем признан и не правлен.
13. Заметки. Два члена заглушки на одной строке (LoginEntryStepTests.cs:208) и атрибут с методом в одну строку (:61): ужатие под лимит, по моему счёту файл ровно 200 строк кода (прочие изменённые файлы 191 и меньше). История: отчёт 4cff4161 описывает тесты, закоммиченные только следующим коммитом ce6113ce. Незакоммичены commit-msg-1..4.txt, как велит бриф.

Не подтверждено в дополнении: сборка 0/0 после правок (билды запрещены, мой прогон без сборки шёл на имеющихся бинарниках); code_size не гонял; число StaRunner-тестов LoginFeatureTests, которых коснётся Root => null!.

Просмотрено: первый проход: брифы review-t112s-c8.md и t112s-c8.md; дифф main...t112sc8 (16 файлов); AngleRing.cs целиком; GestureTargetScanner.cs:1-45; ISensorSessionHost.cs; EdgePagerDriver.cs:1-50; CaptureGestureTracker.cs:1-60; IViewsHost.cs, MainWindow.Views.cs, MainWindow.Settings.cs, MainWindow.Login.cs, SettingsFeature.cs, SettingsWindowChrome.cs, LoginEntryStep.cs, ViewsFeature.cs, ILoginEntryStepHost.cs (дифф и grep); тесты AngleRingTests.cs, SettingsWindowChromeTests.cs, SettingsFeatureTests.Helpers.cs, ViewsFeatureTests.Helpers.cs, LoginEntryStepTests.cs, LoginFeatureTests.Helpers.cs (дифф и grep); отчёт T112s-c8.md; solid2-d.md:1-12; architecture.md:258-271; explore-wpf-views.md. Дополнение: git log и diff b4931dc3..t112sc8 (8 записей); отчёт T112s-c8.md; grep по ShowGameRoot, .Root, .Ghost, Features/GestureTargetScanner, подпискам видимости; два прогона без сборки — 22 вызова (первый проход), 7 вызовов (дополнение), всего 29.
