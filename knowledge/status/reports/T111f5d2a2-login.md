# T111f5d2a2, часть login: имена целей и строки Press семейства Login

Статус: готово, отчёт финальный

## Подтверждено

Файлы (все в копии s46-login):
- `src/DanceLab.Core/Flow/Targets.PreGame.Login.cs` (48 строк кода): 7 констант имён
  и 5 строителей с приставками-ключами; строители отвергают пустой аргумент и аргумент
  с двоеточием (ArgumentException).
- `src/DanceLab.Core/Flow/PlayerFlow.PreGame.Login.cs` (39 строк кода): PreGameLoginRows,
  13 клеток Press на трёх экранах; помощник LoginRow разворачивает пары PressCell в строку
  (инициализатор словаря пару из PressCell не принимает, CS7036).
- `tests/DanceLab.Core.Tests/PlayerFlowPreGameLoginRowsTests.cs` (104 строки кода,
  5 новых фактов, без окна).

Цели: 12 (11 событий семейства из MainWindow.Flow.Login.cs плюс ряд «Новый профиль»,
раздел 3 фактов, PreGameChrome.Login.cs:786 и 793). Клеток Press 13, новых ключей
по именам 12 (Players.Count на двух экранах). DuoAnswerRequested не входит: голос без
кнопки (факты раздел 1, Login.cs:526-536). События из списка брифа кнопками не поднимаются:
таких нет, все 11 поднимаются кнопками.

| Цель | Экран(ы) | Экран после действия |
|---|---|---|
| Login.ThisIsMe | Login | мост: Login (условие в лямбде окна, MainWindow.Flow.Login.cs:14-25) |
| Login.NewProfile | Login | ProfileEdit (OpenNewProfileScreen, PreGameChrome.Profiles.cs:149) |
| Ritual.RemeasureMeasures | ProfileEdit | Login (ShowLogin, LoginFeature.cs:163) |
| Duo.Play | Login | мост: Login (EnterDuo, условие, MainWindow.Duo.cs:471-524) |
| Duo.Solo: | Login | мост: Login (EnterSolo, условие, LoginFeature.cs:607-628) |
| Duo.SlotAccept: | Login | мост: Login (AcceptDuoSlot, без Show) |
| Duo.SlotProfile: | Login | Profiles (OpenDuoSlotProfiles → OpenProfiles, ProfilesFeature.cs:145) |
| Duo.SlotNewProfile: | Login | ProfileEdit (OpenDuoSlotNewProfile → OpenNewProfileScreen, PreGameChrome.Profiles.cs:149) |
| Duo.Join | Login | мост: Login (SwitchLoginMode, без Show) |
| Duo.Confirm | Login | мост: Login (SwitchLoginMode, без Show) |
| Duo.Decline | Login | мост: Login (лямбда без Show, MainWindow.Flow.Login.cs:43-47) |
| Players.Count: | Login, Record | мост: тот же экран (SetPlayersCount, без Show) |

Мостов: 8 целей на 9 клетках. Перечень мостов для T111f4: Login.ThisIsMe, Duo.Play,
Duo.Solo:, Duo.SlotAccept:, Duo.Join, Duo.Confirm, Duo.Decline, Players.Count: (Login
и Record; основание: условие в лямбде, EnterDuo и EnterSolo с условием, остальные без
Show в подписке и вызванном методе; каждый метод просмотрен одним поиском по имени).

Проверка копии `bash /c/work/dancelab/.pm/copy_check.sh s46-login a2login`:
- сборка: 0 ошибок;
- Core: 955 всего, 952 прошло, 1 отказ, 2 пропущено (950 по ожиданию плюс мои 5 фактов,
  все прошли; отказ — старый тест, см. ниже);
- View: 1203 всего, 1202 прошло, 1 отказ (старый тест, см. ниже);
- Capture: 93 прошло; Voice: 23 всего, 22 прошло, 1 пропущено.

Размеры: все три файла меньше 200 строк кода; разделение файла по областям не требовалось.

## Неверно или неточно

- Бриф (строка 20) ожидал отказов 0: фактически два отказа, оба старые тесты, упавшие
  от роста таблицы (правка запрещена брифом, строка 31):
  1) `tests/DanceLab.Core.Tests/FlowMachineRowsFindTests.cs:215`, факт
  StageB_RealTable_VariantAndGuardCounts: `Assert.Equal(288, variants)`, фактически 301,
  ровно +13 от моих новых безусловных клеток.
  2) `tests/DanceLab.View.Tests/MainWindowFlowWiringTests.cs:145`, факт
  Window_Created_AllGuardsAndRestartFamilyActionsRegistered: «действие не зарегистрировано:
  PreGame.Login, Press, Login.ThisIsMe» — тест требует регистрации каждого действия таблицы
  в окне; регистрации семейств появляются в задачах d…h (T111f5d2d), в этой задаче их
  делать запрещено.
- Бриф (строка 16) ссылается на PauseAngleCell как образец имени действия для строителя:
  в самом PauseAngleCell имя действия «SwitchAngle» ключу не равно; образец применим к
  клетке с приставкой (ключ клетки = приставка с двоеточием), само имя действия сделано
  по правилу брифа: равно ключу цели (для строителей это приставка с двоеточием).

## Пропущено

- Нет: объём брифа выполнен целиком. Регистрация действий семейства в окне вне объёма
  (задачи T111f5d2d-e).
