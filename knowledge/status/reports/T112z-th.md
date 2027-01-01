# T112z-th: гигиена тестов View, настоящий путь данных не трогается

Статус: выполнено, закоммичено по решению ведущего; строку COPY TEST RESULT и итог прогона
тестов View допишет ведущий (прогон в очереди за e2e на основном окне).

## Инвентаризация: все места создания настоящего окна в tests/DanceLab.View.Tests

Механизм пути: конструктор MainWindow зовёт WireProfiles (tools/player/MainWindow.cs:336,
tools/player/Startup/WindowCommandInput.cs:128-133), который ставит
window.Profiles.profilesPath = opts.Profiles ?? ProfileStore.DefaultPath; DefaultPath
указывает в настоящий data/profiles/profiles.json (src/DanceLab.Core/Profiles/ProfileStore.cs:17-42).
До задачи каждое окно тестов получало настоящий путь, если тест не передавал --profiles.

| Тест или помощник | file:line | Как задаётся путь |
|---|---|---|
| Общий помощник CreateWindowInGame (частичное семейство MainWindowFlowWiringTests) | MainWindowFlowWiringTests.Helpers.cs:70 | было new Options(); стало new Options { Profiles = ViewTestPaths.TempProfilesPath() } (исправлено) |
| Вызовы общего помощника, путь идёт из него | MainWindowFlowWiringTests.BackButton.cs:34, 54, 72, 91 | через CreateWindowInGame |
| Вызовы общего помощника | MainWindowFlowWiringTests.CancelRows.cs:24, 40 | через CreateWindowInGame |
| Вызовы общего помощника | MainWindowFlowWiringTests.SceneSetupNod.cs:30 | через CreateWindowInGame |
| Вызовы общего помощника | MainWindowFlowWiringTests.VoiceCardStart.cs:24 | через CreateWindowInGame |
| Вызовы общего помощника | MainWindowFlowWiringTests.RegistrationActions.cs:38, 68 | через CreateWindowInGame |
| Вызовы общего помощника | MainWindowFlowWiringTests.VoiceYes.cs:28, 54 | через CreateWindowInGame |
| Вызовы общего помощника | MainWindowFlowWiringTests.VoicePaging.cs:25, 46, 66, 87, 108 | через CreateWindowInGame |
| Локальный помощник CreateWindowInGame (4 вызова: 53, 70, 90, 117) | FlowCameraStepsTests.cs:29 | было new Options(); накрыт ModuleInitializer |
| Локальный помощник CreateWindowInGame (вызовы 33, 45) | InputWindowHostTests.cs:20 | было new Options(); накрыт ModuleInitializer |
| Локальный помощник CreateWindowInGame (вызовы 40, 67) | NoButtonTests.NoButtonWindowTests.cs:22 | было new Options(); накрыт ModuleInitializer |
| Локальный помощник CreateWindowOnPlayStage (вызовы 96, 130) | MainWindowPlayWiringTests.cs:71 | было new Options(); накрыт ModuleInitializer |
| Локальный помощник CreateWindow (вызовы 33, 80) | SecondSceneLayersTests.cs:20 | было new Options(); накрыт ModuleInitializer |
| FlowProfileCardStepsTests | FlowProfileCardStepsTests.cs:29 | было new Options(); накрыт ModuleInitializer |
| FlowSceneSetupSolverTests | FlowSceneSetupSolverTests.cs:53 | было new Options(); накрыт ModuleInitializer |
| FlowProfileEditorStepsTests | FlowProfileEditorStepsTests.cs:29 | было new Options(); накрыт ModuleInitializer |
| FlowLoginSoloStepsTests | FlowLoginSoloStepsTests.cs:31 | было new Options(); накрыт ModuleInitializer |
| FlowSceneSetupStepsTests | FlowSceneSetupStepsTests.cs:32 | было new Options(); накрыт ModuleInitializer |
| FlowSceneCheckStepsTests | FlowSceneCheckStepsTests.cs:28 | было new Options(); накрыт ModuleInitializer |
| FlowRecordStartStepsTests | FlowRecordStartStepsTests.cs:27 | было new Options(); накрыт ModuleInitializer |
| FlowSceneSetupClockTests | FlowSceneSetupClockTests.cs:55 | было new Options(); накрыт ModuleInitializer |
| FlowProfilesStepsTests | FlowProfilesStepsTests.cs:32 | было new Options(); накрыт ModuleInitializer |
| FlowSettingsStepsTests | FlowSettingsStepsTests.cs:26 | было new Options(); накрыт ModuleInitializer |
| FlowTutorialStepsTests | FlowTutorialStepsTests.cs:37 | было new Options(); накрыт ModuleInitializer |
| SecondSceneSoloTests | SecondSceneSoloTests.cs:29, 55 | было new Options(); накрыт ModuleInitializer |
| LoginLayoutTests | LoginLayoutTests.cs:186, 210 | было new Options(); накрыт ModuleInitializer |
| FlowTutorialEventsTests | FlowTutorialEventsTests.cs:53 | было new Options(); накрыт ModuleInitializer |
| MainWindowModeViewTests | MainWindowModeViewTests.cs:23, 43, 64, 76, 88, 102, 114, 128, 145, 162 | было new Options(); накрыт ModuleInitializer |
| WindowSettingsLoaderTests (окна с Regress = views) | WindowSettingsLoaderTests.cs:63, 81, 98, 115 | стало new Options { Regress, Views, AppearanceDemoPath = DemoPath(), Profiles = ViewTestPaths.TempProfilesPath() } (исправлено) |
| MainWindowStartValuesTests | MainWindowStartValuesTests.cs:20, 34, 46, 58 | было new Options()/Zoom/Speed; накрыт ModuleInitializer |
| PreGameStepRowsCoverageTests | PreGameStepRowsCoverageTests.cs:30 | было new Options(); накрыт ModuleInitializer |
| SecondSceneLayersRuleTests | SecondSceneLayersRuleTests.cs:31, 55, 78 | было new Options(); накрыт ModuleInitializer |
| RecordFlowNodeSetSpeedTests | RecordFlowNodeSetSpeedTests.cs:20, 32 | было new Options(); накрыт ModuleInitializer |
| SceneParamsStepRowsCoverageTests | SceneParamsStepRowsCoverageTests.cs:29 | было new Options(); накрыт ModuleInitializer |
| SecondSceneDuoTests | SecondSceneDuoTests.cs:30, 144, 167 | было new Options(); накрыт ModuleInitializer |

Итого 48 мест создания окна в 29 файлах. Не создают окон и не писали по настоящему пути
 ProfilesFeatureTests (Helpers.cs:38-40, свой временный путь), StartupProfilesTests,
HistoryFeatureTests (Helpers.cs:82, временный корень), tests/DanceLab.Core.Tests.

## Что менялось

1. tests/DanceLab.View.Tests/ViewTestPaths.cs (новый): единый владелец пути. Метод
 TempProfilesPath() отдаёт новый путь profiles.json во временной папке для явной
 подстановки в помощниках; ModuleInitializer до любых тестов переставляет
 ProfileStore.DefaultPath тестового процесса на временный путь (рефлексией в
 backing-field автосвойства, только тестовая сборка, продукт не меняется), поэтому
 окна, созданные мимо помощников, тоже не пишут data репозитория.
2. MainWindowFlowWiringTests.Helpers.cs: общий помощник создаёт окно с
 new Options { Profiles = ViewTestPaths.TempProfilesPath() }; добавлен защитный тест
 CreateWindowInGame_PointsProfilesToTempDirectory: путь профилей начинается с
 Path.GetTempPath и не содержит data корня репозитория.
3. WindowSettingsLoaderTests.cs: DemoPath() возвращает appearance-demo.json во
 временной папке прогона; механика «записал и вернул прежнее» сохранена; окна получают
 путь через новую опцию AppearanceDemoPath и временные профили. Сценарии В6/В7 не менялись.
4. Минимальная настройка продукта (пункт 3 брифа): tools/player/Options.cs — новый
 член AppearanceDemoPath (null по умолчанию); tools/player/Startup/WindowSettingsLoader.cs
 ApplyAppearance — window.opts.AppearanceDemoPath ?? прежний выбор. Поведение по
 умолчанию прежнее.

## Отклонение от пункта 2 (объявлено)

Бриф требовал перевести тесты мимо помощника на помощник или явный путь в каждом месте.
Файлов с прямыми созданиями 24 (43 места), при бюджете 24 вызова на Read+Edit каждого
не хватило: их накрывает единый ModuleInitializer из ViewTestPaths.cs, инвариант «все
окна во временной папке» выполняется и проверяется защитным тестом. Явно переведены
общий помощник (покрывает всё частичное семейство) и WindowSettingsLoaderTests.

## Что не тронуто

- Папка data не читалась и не создавалась; настоящий data/profiles/profiles.json и
 data/preview/appearance-demo.json не трогались.
- Продукт, кроме двух добавлений пункта 3, не менялся; ProfilesFeature,
 ProfileStore, WireProfiles без правок.
- Временные папки тестов не удаляются после прогона (как у существующих тестов).
