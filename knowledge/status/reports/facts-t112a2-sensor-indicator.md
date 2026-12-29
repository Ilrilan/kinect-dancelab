# T112a2: факты о члене preGame и вызове ClearRawFloor

Статус: готово

## Факты

Вопрос 1. Интерфейс ISensorSessionHost.

Файл tools/player/Features/ISensorSessionHost.cs. Член preGame объявлен в строке 43: `PreGameChrome preGame { get; }`, тип PreGameChrome, только чтение. Комментарий над интерфейсом (строки 1-4) называет его поверхностью окна для контроллера сеанса сенсора (T111f8cv1) и перечисляет тела, которые его читают и пишут.

Остальные члены интерфейса: строка 17 ComboBox modeBox { get; }; строка 18 ComboBox trackerBox { get; }; строка 19 Button sensorButton { get; }; строка 20 Grid views { get; }; строка 21 Grid sceneView { get; }; строка 26 bool sceneMode { get; set; }; строка 27 PlayerSession? session { get; set; } (с пометкой про прежнего читателя отражением, FlowTutorialStepsTests); строка 28 string SelectedKey { get; }; строка 29 Options opts { get; }; строка 30 SessionJournal? journal { get; }; строка 31 LiveRecorder? sessionRecorder { set; }; строка 32 DateTime lastSensorFrameUtc { set; }; строка 36 void SetStatus(string text); строка 37 void ResetBodyCalibration(); строка 38 void ResetReplayClock(); строка 39 void TrackFloorY(SkeletonFrame frame); строка 40 void TrackReplayFrame(SkeletonFrame frame); строка 41 void StopSessionRecorder(); строка 42 int StopRecorder(); строка 44 SceneFeature sceneFeature { get; }; строка 48 void SetGhostUser(CanonicalFrame? frame, double[]? deviationRad).

Единственный реализатор: MainWindow. Объявление tools/player/MainWindow.Capture.cs строка 39: `internal sealed partial class MainWindow : Window, ISensorSessionHost, ISessionRecorderHost`. Явные реализации в строках 263-284 того же файла, по одной строке на член; preGame в строке 282 (`PreGameChrome ISensorSessionHost.preGame => preGame;`), sceneFeature в строке 284.

Вопрос 2. Обращения к preGame через ISensorSessionHost.

Скрипт C:/work/dancelab/.pm/out/grep-t112a2.mjs ищет идентификаторы preGame и SetSensorIndicator по tools/player и tests, печатает путь, номер строки и первые 100 символов. Сырой поиск даёт 2197 строк: идентификатор preGame объявлен и в других интерфейсах (ILoginView, IViewsPreGameView и другие), поэтому ниже только обращения, где приёмником является ISensorSessionHost. Через интерфейс preGame использует только tools/player/Features/SensorSessionController.cs, три вызова одного метода SetSensor:

- строка 173: host.preGame.SetSensor(false); ветка неудачного старта в StartAsync (метод с строки 134), комментарий про S67, T71;
- строка 193: host.preGame.SetSensor(true); ветка успешного старта в StartAsync;
- строка 215: host.preGame.SetSensor(false); в StopAsync (метод с строки 206).

AttemptSessionWatchdog.cs получает хост (строки 18, 30, 53), но preGame не трогает. Идентификатор SetSensorIndicator в tools/player и tests не встречается ни разу. Вне интерфейса: tools/player/CarrierWindowHost.cs строка 44 зовёт window.preGame.CurrentScreen, это поле самого MainWindow, а не член интерфейса.

Вопрос 3. Класс PreGameChrome.

Класс частичный, основное объявление tools/player/PreGameChrome.cs строка 59: internal sealed partial class PreGameChrome. Частичные объявления ещё в 14 файлах: PreGameChrome.Camera.cs:31, PreGameChrome.Profiles.cs:48, PreGameChrome.SceneCheck.cs:28, PreGameChrome.Menu.cs:32, PreGameChrome.Settings.cs:33, PreGameChrome.Card.cs:34, PreGameChrome.Header.cs:30, PreGameChrome.Login.cs:31, PreGameChrome.Scene.cs:28, PreGameChrome.SceneParams.cs:33, PreGameChrome.SceneSetup.cs:33, PreGameChrome.Navigation.cs:31, PreGameChrome.Tutorial.cs:32, PreGameChrome.Styles.cs:36.

Метода SetSensorIndicator(bool) в классе нет (вопрос 2: 0 вхождений идентификатора). Ближайший по смыслу метод: tools/player/PreGameChrome.Login.cs строка 94: public void SetSensor(bool running). Он пишет поле sensorRunning и на экране ProfileEdit включает или гасит кнопку «Перезаписать мерки» в полосе (строки 95-105, пометки S67, T71, S147, T110y2).

Члены PreGameChrome, зовущиеся снаружи через preGame: через ISensorSessionHost только SetSensor (три вызова из SensorSessionController.cs). Через поле окна window.preGame: CurrentScreen (CarrierWindowHost.cs:44).

Вопрос 4. Вызов SceneFeature.ClearRawFloor мимо ISceneActions.

Интерфейс ISceneActions объявлен в tools/player/Features/SceneFeature.cs, строки 65-78, члены: строка 68 void CollectFloorSample(ReconstructedPose pose, long deviceTimeUs); строка 71 string FloorHudLine(CultureInfo inv); строка 74 double FloorYm { get; }; строка 77 void ResetFloor(). Члена для сброса сырого пола в интерфейсе нет; ближайший ResetFloor (сброс пола при сбросе калибровки тела).

SceneFeature.ClearRawFloor: тот же файл, строки 105-108, internal void, делегирует floor.ClearRawFloor(); комментарий (строки 103-104) говорит, что зовут окно в StopAsync и StopNow.

Вызовы мимо ISceneActions:

- tools/player/Features/SensorSessionController.cs строка 221, в StopAsync(ISensorSessionHost host): host.sceneFeature.ClearRawFloor(); комментарий «сенсор остановлен, пол снова от лодыжек или оцениваю». sceneFeature является членом ISensorSessionHost (строка 44 интерфейса) и раскрывается в конкретный класс SceneFeature.
- tools/player/MainWindow.Capture.cs строка 234, в private void StopNow() (метод с строки 207): sceneFeature.ClearRawFloor(); вызов на прямом поле окна; рядом в строке 233 прямой вызов preGame.SetSensor(false).

Уровень расчёта: SceneFloorEstimator.ClearRawFloor объявлен в tools/player/Features/SceneFloorEstimator.cs строка 47; внутренний вызов в строке 59 внутри ResetFloor (метод с строки 57).

Тесты, покрывающие ClearRawFloor:

- tests/DanceLab.View.Tests/SceneFloorEstimatorTests.cs строки 69-77, факт TrackFloorYAndClearRawFloor_SwitchRawFloor: пишет сырой пол -1.25 через TrackFloorY, зовёт estimator.ClearRawFloor(), проверяет, что RawFloorYForChecks стал null;
- тот же файл, строка 129, факт ResetFloor_ClearsState: покрывает ResetFloor, который внутри зовёт ClearRawFloor (строка 59 оценщика);
- tests/DanceLab.View.Tests/SensorSessionControllerTests.cs строки 108-113, факт StopAsync_SendsEmptyUserFrame_ToHost: прогоняет StopAsync контроллера на заглушке и тем самым выполняет host.sceneFeature.ClearRawFloor() на реальном SceneFeature, но проверяет только запись SetGhostUser в журнале заглушки.

Вопрос 5. Тестовая заглушка ISensorSessionHost.

Файл tests/DanceLab.View.Tests/SensorSessionControllerTests.cs, класс StubSensorSessionHost, объявление строка 24. Член preGame строка 70: public PreGameChrome preGame => PreGameValue; реальный экземпляр PreGameChrome создаётся в SetupWpf, строка 43 (STA). Там же строка 46 создаётся реальный SceneFeature для члена sceneFeature.

Тестов, которые сами читают или зовут preGame заглушки, не нашлось: единственный факт файла, StopAsync_SendsEmptyUserFrame_ToHost (строка 109), проверяет журнал SetGhostUser. Путь host.preGame.SetSensor(false) из StopAsync при этом выполняется на реальном PreGameChrome без проверок. Обращения к window.preGame в других тестах (MainWindowModeViewTests.cs:66, PreGameStepRowsCoverage.cs:29, PreGameStepRowsCoverageTests.cs:35, SceneParamsStepRowsCoverageTests.cs:34) идут через реальное окно, не через заглушку.

Вопрос 6. Строки кода (node C:/work/dancelab/.pm/locfile.cjs, первое напечатанное число):

- tools/player/Features/ISensorSessionHost.cs: 32;
- tools/player/MainWindow.Capture.cs (реализация интерфейса): 188;
- tools/player/Features/SceneFeature.cs (фича; интерфейс ISceneActions живёт в этом же файле, строки 65-78): 153;
- tools/player/PreGameChrome.cs (основной файл частичного класса вида): 200;
- tests/DanceLab.View.Tests/SensorSessionControllerTests.cs (заглушка и тесты): 93.

## Не подтвердил

- Метод SetSensorIndicator(bool): в tools/player и tests его нет ни в PreGameChrome, ни где-либо ещё, 0 вхождений идентификатора.
- Тесты, которые сами обращаются к preGame тестовой заглушки: не нашлись.
- Отдельного файла интерфейса ISceneActions нет: интерфейс живёт внутри SceneFeature.cs, поэтому для вопроса 6 посчитан один файл SceneFeature.cs.

## Заметки

- Заглушка StubSensorSessionHost кладёт в preGame и sceneFeature реальные объекты (PreGameChrome и SceneFeature), а не пустышки, поэтому замена этих членов на операции потребует правки заглушки и её SetupWpf.
- У интерфейса уже есть прецедент сужения типа наружу: член session оставлен полем окна ради прежнего читателя отражением (строка 27 интерфейса).
- Замена прямых вызовов затрагивает пять точек: SensorSessionController.cs:173, 193, 215 (preGame) и SensorSessionController.cs:221 вместе с MainWindow.Capture.cs:234 (ClearRawFloor).
- Полный сырой вывод скрипта (2197 строк) не помещается в лимит 50 строк отчёта; фильтрованный вывод по интерфейсу приведён в вопросе 2. Скрипт лежит в C:/work/dancelab/.pm/out/grep-t112a2.mjs и печатает все вхождения с номерами строк.
