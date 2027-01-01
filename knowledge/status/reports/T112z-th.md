# T112z-th: гигиена тестов View, настоящий путь данных не трогается

Статус: выполнено, закоммичено по решению ведущего; строку COPY TEST RESULT и итог прогона
тестов View допишет ведущий (прогон в очереди за e2e на основном окне). Правки первого
контура внесены, раздел в конце файла.

## Инвентаризация: все места создания настоящего окна в tests/DanceLab.View.Tests

Механизм пути: конструктор MainWindow зовёт WireProfiles (tools/player/MainWindow.cs:336,
tools/player/Startup/WindowCommandInput.cs:128-133), который ставит
window.Profiles.profilesPath = opts.Profiles ?? ProfileStore.DefaultPath; DefaultPath
вычисляется на чтение (src/DanceLab.Core/Profiles/ProfileStore.cs:17-60, константа
DataRootEnvironmentVariable и закрытый расчёт корня из T112z-th-b): без переменной это
настоящий data/profiles/profiles.json, непустая DANCELAB_DATA_ROOT переносит корень данных.
Тесты Core, читающие DefaultPath, лежат в ProfileStoreDefaultPathTests.cs.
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
| Локальный помощник CreateWindowInGame (4 вызова: 53, 70, 90, 117) | FlowCameraStepsTests.cs:29 | было new Options(); накрыта точка настройки DANCELAB_DATA_ROOT |
| Локальный помощник CreateWindowInGame (вызовы 33, 45) | InputWindowHostTests.cs:20 | было new Options(); накрыта точка настройки DANCELAB_DATA_ROOT |
| Локальный помощник CreateWindowInGame (вызовы 40, 67) | NoButtonTests.NoButtonWindowTests.cs:22 | было new Options(); накрыта точка настройки DANCELAB_DATA_ROOT |
| Локальный помощник CreateWindowOnPlayStage (вызовы 96, 130) | MainWindowPlayWiringTests.cs:71 | было new Options(); накрыта точка настройки DANCELAB_DATA_ROOT |
| Локальный помощник CreateWindow (вызовы 33, 80) | SecondSceneLayersTests.cs:20 | было new Options(); накрыта точка настройки DANCELAB_DATA_ROOT |
| FlowProfileCardStepsTests | FlowProfileCardStepsTests.cs:29 | было new Options(); накрыта точка настройки DANCELAB_DATA_ROOT |
| FlowSceneSetupSolverTests | FlowSceneSetupSolverTests.cs:53 | было new Options(); накрыта точка настройки DANCELAB_DATA_ROOT |
| FlowProfileEditorStepsTests | FlowProfileEditorStepsTests.cs:29 | было new Options(); накрыта точка настройки DANCELAB_DATA_ROOT |
| FlowLoginSoloStepsTests | FlowLoginSoloStepsTests.cs:31 | было new Options(); накрыта точка настройки DANCELAB_DATA_ROOT |
| FlowSceneSetupStepsTests | FlowSceneSetupStepsTests.cs:32 | было new Options(); накрыта точка настройки DANCELAB_DATA_ROOT |
| FlowSceneCheckStepsTests | FlowSceneCheckStepsTests.cs:28 | было new Options(); накрыта точка настройки DANCELAB_DATA_ROOT |
| FlowRecordStartStepsTests | FlowRecordStartStepsTests.cs:27 | было new Options(); накрыта точка настройки DANCELAB_DATA_ROOT |
| FlowSceneSetupClockTests | FlowSceneSetupClockTests.cs:55 | было new Options(); накрыта точка настройки DANCELAB_DATA_ROOT |
| FlowProfilesStepsTests | FlowProfilesStepsTests.cs:32 | было new Options(); накрыта точка настройки DANCELAB_DATA_ROOT |
| FlowSettingsStepsTests | FlowSettingsStepsTests.cs:26 | было new Options(); накрыта точка настройки DANCELAB_DATA_ROOT |
| FlowTutorialStepsTests | FlowTutorialStepsTests.cs:37 | было new Options(); накрыта точка настройки DANCELAB_DATA_ROOT |
| SecondSceneSoloTests | SecondSceneSoloTests.cs:29, 55 | было new Options(); накрыта точка настройки DANCELAB_DATA_ROOT |
| LoginLayoutTests | LoginLayoutTests.cs:186, 210 | было new Options(); накрыта точка настройки DANCELAB_DATA_ROOT |
| FlowTutorialEventsTests | FlowTutorialEventsTests.cs:53 | было new Options(); накрыта точка настройки DANCELAB_DATA_ROOT |
| MainWindowModeViewTests | MainWindowModeViewTests.cs:23, 43, 64, 76, 88, 102, 114, 128, 145, 162 | было new Options(); накрыта точка настройки DANCELAB_DATA_ROOT |
| WindowSettingsLoaderTests (окна с Regress = views) | WindowSettingsLoaderTests.cs:63, 81, 98, 115 | стало new Options { Regress, Views, AppearanceDemoPath = DemoPath(), Profiles = ViewTestPaths.TempProfilesPath() } (исправлено) |
| MainWindowStartValuesTests | MainWindowStartValuesTests.cs:20, 34, 46, 58 | было new Options()/Zoom/Speed; накрыта точка настройки DANCELAB_DATA_ROOT |
| PreGameStepRowsCoverageTests | PreGameStepRowsCoverageTests.cs:30 | было new Options(); накрыта точка настройки DANCELAB_DATA_ROOT |
| SecondSceneLayersRuleTests | SecondSceneLayersRuleTests.cs:31, 55, 78 | было new Options(); накрыта точка настройки DANCELAB_DATA_ROOT |
| RecordFlowNodeSetSpeedTests | RecordFlowNodeSetSpeedTests.cs:20, 32 | было new Options(); накрыта точка настройки DANCELAB_DATA_ROOT |
| SceneParamsStepRowsCoverageTests | SceneParamsStepRowsCoverageTests.cs:29 | было new Options(); накрыта точка настройки DANCELAB_DATA_ROOT |
| SecondSceneDuoTests | SecondSceneDuoTests.cs:30, 144, 167 | было new Options(); накрыта точка настройки DANCELAB_DATA_ROOT |

Итого 48 мест создания окна в 29 файлах. Не создают окон и не писали по настоящему пути
 ProfilesFeatureTests (Helpers.cs:38-40, свой временный путь), StartupProfilesTests,
HistoryFeatureTests (Helpers.cs:82, временный корень), tests/DanceLab.Core.Tests.

## Что менялось

1. tests/DanceLab.View.Tests/ViewTestPaths.cs (новый): единый владелец пути. Метод
 TempProfilesPath() отдаёт новый путь profiles.json во временной папке для явной
 подстановки в помощниках; каркас тестов ViewTestFramework до любых окон задаёт
 DANCELAB_DATA_ROOT на временный каталог прогона, поэтому окна, созданные мимо
 помощников, тоже не пишут data репозитория.
2. MainWindowFlowWiringTests.Helpers.cs: общий помощник создаёт окно с
 new Options { Profiles = ViewTestPaths.TempProfilesPath() }; защитный тест
 CreateWindowInGame_PointsProfilesToTempDirectory выполняет тело в потоке STA
 (StaRunner.Run, как остальные тесты с окном): путь профилей окна начинается с
 Path.GetTempPath и не содержит data корня репозитория; ProfileStore.DefaultPath
 лежит под временным корнем данных прогона.
3. WindowSettingsLoaderTests.cs: DemoPath() возвращает appearance-demo.json во
 временной папке прогона; механика «записал и вернул прежнее» сохранена; окна получают
 путь через новую опцию AppearanceDemoPath и временные профили. Сценарии В6/В7 не менялись.
4. Минимальная настройка продукта (пункт 3 брифа): tools/player/Options.cs: новый
 член AppearanceDemoPath (null по умолчанию); tools/player/Startup/WindowSettingsLoader.cs
 ApplyAppearance: window.opts.AppearanceDemoPath ?? прежний выбор. Поведение по
 умолчанию прежнее.

## Отклонение от пункта 2 (объявлено)

Бриф требовал перевести тесты мимо помощника на помощник или явный путь в каждом месте.
Файлов с прямыми созданиями 24 (43 места), при бюджете 24 вызова на Read+Edit каждого
не хватило: их накрывает явная точка настройки продукта DANCELAB_DATA_ROOT, которую
каркас тестов задаёт до любых окон; инвариант «все окна во временной папке» выполняется
и проверяется защитным тестом CreateWindowInGame_PointsProfilesToTempDirectory.
Явно переведены общий помощник (покрывает всё частичное семейство) и WindowSettingsLoaderTests.

## Что не тронуто

- Папка data не читалась и не создавалась; настоящий data/profiles/profiles.json и
 data/preview/appearance-demo.json не трогались.
- Продукт, кроме двух добавлений пункта 3 и правок ProfileStore из T112z-th-b
 (константа DataRootEnvironmentVariable, DefaultPath только для чтения, закрытый
 расчёт корня с переменной), не менялся; ProfilesFeature, WireProfiles без правок.
- Временные папки тестов не удаляются после прогона (как у существующих тестов).

## Правки первого контура (T112z-th-b, по review-t112zth.md)

1. Рефлексия в закрытое поле продукта убрана (замечание ревьюера 2). Явная точка
 настройки в продукте: src/DanceLab.Core/Profiles/ProfileStore.cs:17 константа
 DataRootEnvironmentVariable = "DANCELAB_DATA_ROOT"; :20-23 DefaultPath вычисляется
 на чтение (иначе переменная, заданная после инициализации типа, не действовала бы);
 :37-54 закрытый статический помощник ComputeDataRoot, единственное место чтения
 переменной: непустая DANCELAB_DATA_ROOT задаёт корень данных, иначе прежний расчёт
 (подъём до корня репозитория и data корня); :57-60 DefaultPath =
 <корень данных>/profiles/profiles.json. Поведение без переменной прежнее.
2. tests/DanceLab.View.Tests/ViewTestPaths.cs: каркас при запуске задаёт
 DANCELAB_DATA_ROOT на временный каталог прогона: :22-23, 32-37 DataRoot (один каталог
 на прогон, под Path.GetTempPath), :49-52 RedirectDefaultProfilesPath ставит переменную
 без рефлексии, :55-63 ViewTestFramework зовёт его в конструкторе до любых тестов.
 Мёртвый член DefaultProfilesPath() удалён (замечание ревьюера 1).
3. tests/DanceLab.View.Tests/MainWindowFlowWiringTests.Helpers.cs:80-95: защитный тест
 CreateWindowInGame_PointsProfilesToTempDirectory выполняет тело в потоке STA
 (StaRunner.Run, как остальные тесты с окном) и проверяет путь профилей окна
 (StartsWith Path.GetTempPath, DoesNotContain data репозитория) и ProfileStore.DefaultPath
 под DataRoot прогона.
4. tests/DanceLab.Core.Tests/ProfileStoreDefaultPathTests.cs (новый): тесты
 DefaultPath_WithConfiguredDataRoot_LiesUnderIt (задать переменную, DefaultPath под
 корнем, снять в finally) и DefaultPath_WithoutVariable_EndsWithProfilesProfilesJson;
 класс сериализован с ProfileStoreTests через [Collection], чтобы параллельные тесты
 не читали DefaultPath при заданной переменной.

## Правка th-c (01.01.2027)

Тесты Core, читающие корень данных, собраны в одну коллекцию xunit
"DanceLab.Core.Tests.ProfileStoreTests" (имя из ProfileStoreDefaultPathTests.cs:13):

| Класс | file:line | Что сделано |
|---|---|---|
| ProfileStoreDefaultPathTests | tests/DanceLab.Core.Tests/ProfileStoreDefaultPathTests.cs:13-14 | атрибут [Collection] был, не менялся |
| ProfileStoreTests (partial) | tests/DanceLab.Core.Tests/ProfileStoreTests.State.cs:9-10 | атрибут [Collection] добавлен на одно объявление |

Поиск по ProfileStore.DefaultPath, DANCELAB_DATA_ROOT, DataRootEnvironmentVariable
в tests/DanceLab.Core.Tests других классов не нашёл. DefaultPath читается только
в ProfileStoreTests.State.cs:51-52 (утверждения) и в ProfileStoreDefaultPathTests.cs.
Теста, которому переменная мешает иным путём (не через DefaultPath), не найдено,
пункт 2 брифа пустой. Поведение и утверждения тестов не менялись, код продукта
не менялся.
