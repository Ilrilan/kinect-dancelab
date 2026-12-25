# T111f8st1: старт окна, шаг 1: план старта, выбор профилей, демо-лучи снимков

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/st1-startup (ветка st1-startup)
Исходный файл: tools/player_trial/MainWindow.Startup.cs (756 строк)

## План

- Прочитать исходник и разведку (facts-window-members.md, раздел MainWindow.Startup.cs).
- Вынести три типа: StartupPlan, StartupProfiles, ShotBeams.
- Тесты: StartupPlanTests.cs (5-7 фактов), StartupProfilesTests.cs (3-5 фактов).
- Полная проверка copy_check.sh st1-startup st1.

## Ход работы

### Сущности (по коду MainWindow.Startup.cs, строки сверены)

| Имя | Обязанность | Члены | Строк кода | Зависит от | Файл / тип |
|---|---|---|---|---|---|
| StartupPlan | план старта по аргументам: путь сцены, preGameState, playDirectly, demoHistory | From (фабрика), свойства ScenePath, PreGameState, PlayDirectly, DemoHistoryWanted | ~40 | Options.PreGameShotStates (static) | tools/player_trial/Startup/StartupPlan.cs, internal sealed |
| StartupProfiles | выбор хранилища профилей по плану | Load(preGameState, opts, profilesPath, duoDemoProfiles) | ~30 | Options, DemoProfiles, ProfileStore, ProfileStoreState | tools/player_trial/Startup/StartupProfiles.cs, internal static |
| ShotBeams | демо-лучи и заморозки часов снимков состояний (строки 570-655 ApplyStartup) | Apply(window, preGameState) | ~85 | окно: ShowPreGame, shotDrivers, preGame, shell, DriveGestures, GesturePointAt, gesturesFrozen, SceneCheckPoints, SceneSetupTargets, DriveSceneSetupLowShot, voiceFrozen; VoiceStatus | tools/player_trial/Shots/ShotBeams.cs, internal static |

Остаётся в MainWindow.Startup.cs: ApplyStartup (сцена, гейт игры, каталог, вызовы плана/профилей/лучей, лестница состояний снимков, регрессии, сенсор, прямой старт), OnTick/TickCore и часы. Лестница и тик: следующие шаги цепочки.

Доступность private -> internal (сверено по коду; DriveGestures, GesturePointAt, ShowPreGame, shell, preGame, SceneCheckPoints, SceneSetupTargets уже internal):

- tools/player_trial/MainWindow.Startup.cs:1013 gesturesFrozen
- tools/player_trial/MainWindow.cs:568 voiceFrozen
- tools/player_trial/MainWindow.Startup.cs:1027 shotDrivers
- tools/player_trial/MainWindow.SceneSetup.cs:81 DriveSceneSetupLowShot

ShotBeams: новых фактов не требуется, тип работает с живым окном, гоняется снимками состояний (делает ведущий).

### Правки

- MainWindow.Startup.cs: вычисления сцены/preGameState/playDirectly/demoHistory заменены чтением плана (3 строки присваиваний + var plan), выбор профилей одной строкой StartupProfiles.Load, блок 570-655 заменён строкой ShotBeams.Apply(this, preGameState).
- Тесты: StartupPlanTests.cs (6 фактов), StartupProfilesTests.cs (4 факта). Options собирается объектным инициализатором (сеттеры internal, InternalsVisibleTo DanceLab.View.Tests открыт, как в существующих тестах).
- dead_fwd2 и copy_check: (заполняется)

## Сделано

Сущности и файлы (все внутренние, namespace PlayerTrial):

- StartupPlan: tools/player_trial/Startup/StartupPlan.cs, фабрика From(opts, repoRoot), свойства ScenePath, PreGameState, PlayDirectly, DemoHistoryWanted.
- StartupProfiles: tools/player_trial/Startup/StartupProfiles.cs, Load(preGameState, opts, profilesPath, duoDemoProfiles).
- ShotBeams: tools/player_trial/Shots/ShotBeams.cs, Apply(window, preGameState), тела слово в слово с обращениями window.

Доступность private -> internal (список): MainWindow.Startup.cs:895 gesturesFrozen, MainWindow.cs:568 voiceFrozen, MainWindow.Startup.cs:909 shotDrivers, MainWindow.SceneSetup.cs:81 DriveSceneSetupLowShot. DriveGestures, GesturePointAt, ShowPreGame, shell, preGame, SceneCheckPoints, SceneSetupTargets были internal до правки.

Таблица размеров (счётчик locfile.cjs, до и после):

| Файл | До | После |
|---|---|---|
| MainWindow.Startup.cs | 756 | 674 |
| Startup/StartupPlan.cs | - | 38 |
| Startup/StartupProfiles.cs | - | 25 |
| Shots/ShotBeams.cs | - | 68 |
| tests StartupPlanTests.cs | - | 60 |
| tests StartupProfilesTests.cs | - | 42 |

MainWindow.Startup.cs остался больше 200: оставшаяся часть это лестница состояний снимков (шаг 2 цепочки) и тик окна/часы (шаг 3 цепочки), они запланированы следующими задачами; в этой задаче вынос сверх трёх типов был бы пятым и шестым типом вне брифа.

Новые тесты: tests/DanceLab.View.Tests/StartupPlanTests.cs, 6 фактов; StartupProfilesTests.cs, 4 факта. Рабочий файл профилей в тестах не читается (только демо-хранилища и переданная функция).

dead_fwd2: в MainWindow.Startup.cs и новых файлах unused-пересылок нет; скрипт показал 3 pre-existing unused в чужих файлах (Features/LoginFeature.cs:122, MainWindow.Duo.cs:71 и :74): не тронуты, вне задачи.

Проверка copy_check.sh st1-startup st1: build exit 0, test exit 0, строки Passed!:
- Core: Passed! 1088, Skipped 2
- Capture: Passed! 93
- Voice: Passed! 22, Skipped 1
- View: Passed! 2252 (база до моих фактов 2242, а не 2236 из брифа; 2242 + 10 новых фактов = 2252, написано как есть по брифу)

## Неверно или неточно

- Число тестов View до фактов было 2242, а не 2236 из частного брифа (на ветке уже лежали факты параллельных задач). Рост ровно на 10 моих фактов: 2252 - 2242 = 10.
- В списке ожидаемых закрытых членов брифа назван DriveGestures и GesturePointAt, но они уже internal (Regression/Drivers.cs:55,65); зато DriveSceneSetupLowShot был private и открыт. Сделано по коду, как разрешил бриф.

## Пропущено

- нет

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка st1): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2252 (2242 и 10 новых фактов), отказов 0.
- Три новых файла прочитаны целиком, дифф трёх файлов окна прочитан: вычисления плана старта, выбор хранилища профилей и лестница демо-лучей перенесены слово в слово, обращения к членам окна идут через параметр `window`; порядок шагов в `ApplyStartup` прежний.
- Доступность четырёх закрытых членов окна открыта с private на internal по факту кода: `gesturesFrozen`, `shotDrivers`, `voiceFrozen`, `DriveSceneSetupLowShot` (бриф называл двух других, они уже были внутренними). Список в отчёте есть.
- Прогон снимков состояний и тура выполняется ведущим после слияния волны: код демо-лучей двигался.
- Неточность брифа ведущего: база View названа 2236, в копии до правок 2242.
- Размеры: `MainWindow.Startup.cs` 756 → 674 (минус 82), `Startup/StartupPlan.cs` 38, `Startup/StartupProfiles.cs` 25, `Shots/ShotBeams.cs` 68.
