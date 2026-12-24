# T111f5d2a3: интеграция имён и строк пяти семейств: регистрации действий окна и счётчики тестов

Статус: готово.

## Ход работы

- Прочитан бриф, создан отчёт.
- Прочитаны факты facts-t111f5d2-raise.md (разделы 1 и 3) и пять отчётов a2 с таблицами целей:
  Record 15 целей (16 клеток), Login 12 (13 клеток), Profiles 12 (37 клеток), Scene 14 (16 клеток),
  Misc 7; всего 60 имён к регистрации.
- Изучен образец RegisterFlowActions (MainWindow.Input.cs:489-596), реестр FlowActions
  (tools/player_trial/Flow/FlowActions.cs: Register(name, handler, reason), повтор имени бросает),
  помощники Targets.AfterColon / Targets.Number (Targets.cs:80, 88).
- Клетки таблицы для строителей несут имя-приставку с двоеточием (PlayerFlow.PreGame.Record.cs:28),
  имена регистраций совпадают с ними.
- Написаны регистрации: пять файлов MainWindow.Flow.<Семейство>.cs переписаны с интерфейсами
  IRecordFlowNode (11 членов), ILoginFlowNode (10), IProfilesFlowNode (5+2 пустых тела), ISceneFlowNode (14),
  IMiscFlowNode (7); явные реализации и статические Register...FlowActions(actions, node) в тех же файлах.
  MainWindow.cs: пять вызовов Register... рядом с вызовами Subscribe (1645-1663).
- Тела подписок вынесены в именованные методы: OpenRecordFromLibrary, DancePreview (Record);
  EnterAsCurrentProfile, RemeasureMeasures, EnterDuoMode, DeclineDuoConfirm (Login);
  OpenSceneParams, FinishSceneSetupAtDone (Scene); ShowSettingsScreen, ApplyHoldStep, ParseMethodState (Misc).
- Счётчики старых тестов сведены с фактическими (прогон до правки): Table.Count 37 стал 38
  (FlowTests.cs:251, PlayTableTests.cs:62); вариантов 288 стало 377 (+89 клеток: Record 16, Login 13,
  Profiles 37, Scene 16, Misc 7), multiVariantKeys остался 58 (FlowMachineRowsFindTests.cs:215).
- Новый тест FlowPreGameActionsTests.cs: 10 фактов (5 на имена по семействам, 5 на вызовы узла;
  все 16 строителей покрыты). Profile.Delete переведён на DeleteSelectedProfile(): цель без
  аргумента, AfterColon дал бы мусор.
- Размеры (строк кода, locfile.cjs): MainWindow.Flow.Record.cs 81, Login 99, Profiles 58,
  Scene 89, Misc 77, новый тест FlowPreGameActionsTests.cs 199; все до 200, разбиение не
  потребовалось. MainWindow.cs вне лимита (1146, добавлены 5 строк вызовов).
- Первый прогон copy_check a3: сборка упала (CS0540: частичному классу окна не хватало
  объявления интерфейсов в списке баз; добавлено `: I<Семейство>FlowNode` в частях файлов
  семейств) и CS0103/CS0246 (нет using System в Login и Misc; добавлено). После правок сборка
  решения: Build succeeded, 0 предупреждений.
- Падение ядра на первом прогоне: PlayerFlowPreGameSceneRowsTests.Table_MergesSceneRows_
  WithoutDuplicateKeys (тест части a2-scene, не из списка брифа): строка SceneSetup ждала
  10 ключей, с слиянием стало 11 (клетка Profile.Open стоит на всех экранах до игры,
  T111f5d2a2-profiles). Число сведено 10 к 11 с комментарием.

## Подтверждено

Регистрации всех 60 целей до игры пяти семейств; у каждой цели файл регистрации и что зовёт:

| Семейство | Файл регистрации | Что зовёт действие |
|---|---|---|
| Record (15 целей) | tools/player_trial/MainWindow.Flow.Record.cs, RegisterRecordFlowActions | узел IRecordFlowNode: OpenRecordFromLibrary (OpenRecord(ResolveTake(seq)), общая для Record.Open: и Recommend.Open:), OpenRecordFromCard (OpenRecord), StartFromCard, StartPreview, DancePreview (общая для Preview.Dance и PreviewDone.Dance), BackToLibrary, PickCardView, PickSecondView, SetViewsCount, BackToCameraMainRow (preGame.CameraRowBack, та же ветка второго ряда, PreGameChrome.Camera.cs:46); ввидовые Show через ShowScreen: Record.Dance к Styles, Record.Camera к Camera, Camera.Views к Views |
| Login (12) | MainWindow.Flow.Login.cs, RegisterLoginFlowActions | ILoginFlowNode: EnterAsCurrentProfile, RemeasureMeasures, EnterDuo, EnterSolo и AcceptDuoSlot и OpenDuoSlotProfiles и OpenDuoSlotNewProfile (сторона из цели, Enum.Parse PlayerSide), EnterDuoMode, DeclineDuoConfirm, SetPlayersCount; Login.NewProfile через ShowScreen(ProfileEdit) |
| Profiles (12) | MainWindow.Flow.Profiles.cs, RegisterProfilesFlowActions | IProfilesFlowNode: OpenProfiles, CloseProfiles, SelectProfile, SaveProfile, DeleteSelectedProfile; семь ввидовых Show через ShowScreen: DeleteScreen, DeleteCancel, Edit, History, NextUp, Measures, Colours |
| Scene (14) | MainWindow.Flow.Scene.cs, RegisterSceneFlowActions | ISceneFlowNode: SkipSceneCheck, OpenSceneParams (SetScene + Show), ApplySceneParamsSave, StartSceneSetup, OpenScene3d, GoSceneSetupNext, GoSceneSetupReady, RestartSceneSetupShow, RestartSceneSetup, KeepSceneSetupAsIs, FinishSceneSetupAtDone (защита шага итога) |
| Misc (7) | MainWindow.Flow.Misc.cs, RegisterMiscFlowActions | IMiscFlowNode: OpenTutorialFromHeader, FinishTutorial, ShowSettingsScreen, ShowSettingsMethodsPage, ShowSettingsHoldPage, ApplyHoldStep, ToggleSettingsMethod (разбор аргумента «метод+On|Off», например NodOn, в ApplyMethodToggle) |

Тела вынесены из подписок в именованные методы, подписка и регистрация зовут один метод; подписки и события не сняты. Вызовы регистраций в MainWindow.cs: пять строк Register...FlowActions(actions, this) рядом с SubscribeMiscTutorialFlow, SubscribeSceneCheckFlow, SubscribeRecordFlow, SubscribeProfilesFlow, SubscribeLoginFlow. Повторов имён нет: реестр запрещает, окна создаются без исключений.

Новые числа старых тестов (каждое с комментарием «за счёт чего» рядом):
- tests/DanceLab.Core.Tests/FlowTests.cs:251: ключи таблицы 37 стало 38 (строка Menu);
- tests/DanceLab.Core.Tests/PlayTableTests.cs:62: то же, 37 стало 38;
- tests/DanceLab.Core.Tests/FlowMachineRowsFindTests.cs:215: варианты строк 288 стало 377, плюс 89 клеток (Record 16, Login 13, Profiles 37, Scene 16, Misc 7); multiVariantKeys остался 58;
- tests/DanceLab.View.Tests/MainWindowFlowWiringTests.cs: списков имён нет, не правил; тест проверки регистраций теперь проходит;
- tests/DanceLab.Core.Tests/PlayerFlowPreGameSceneRowsTests.cs:108: см. секцию «Неверно или неточно».

Новые факты: 10, tests/DanceLab.View.Tests/FlowPreGameActionsTests.cs (199 строк кода): пять фактов на имена всех 60 целей по семействам, пять на вызовы узла; все 16 строителей зовут метод узла с тем же аргументом, по константе каждого семейства проверена, настоящий реестр FlowActions и заглушка узла, окно не создаётся.

Размеры файлов (строк кода, locfile.cjs): MainWindow.Flow.Record.cs 81, MainWindow.Flow.Login.cs 101, MainWindow.Flow.Profiles.cs 58, MainWindow.Flow.Scene.cs 89, MainWindow.Flow.Misc.cs 79, тест 199; все до 200, разбиение не потребовалось.

Итоги проверки копии (bash /c/work/dancelab/.pm/copy_check.sh s48-integ a3, второй прогон):
- build exit 0, ошибок 0, предупреждений 0;
- Core: 978 всего, 976 прошло, отказов 0, пропущено 2 (владельческие фикстуры SceneHeightTests и PointingRayTests, были и до задачи);
- View: 1213 всего (1203 прежних плюс 10 новых), отказов 0;
- Capture: 93, отказов 0; Voice: 23 всего, 22 прошло, 1 пропущен.

## Неверно или неточно

- Список счётчиков брифа не полон: пятый счётчик упал от слияния таблиц пяти семейств. tests/DanceLab.Core.Tests/PlayerFlowPreGameSceneRowsTests.cs:108 (тест части a2-scene, в брифе не назван): строка SceneSetup ждала 10 ключей, фактических 11: клетка Profile.Open стоит на всех экранах до игры (T111f5d2a2-profiles). Число сведено 10 к 11 с комментарием; «другие старые тесты не менять» прочитал как запрет на правки вне счётчиков роста таблицы, приёмка за ПМ.
- Бриф («для переходов внутри вида действие зовёт preGame.Show(тот же экран)») покрывает кнопки, звавшие Show; для видовых действий без Show и без наружного метода тела выбраны так: Settings.MethodsPage, Settings.HoldPage, SceneParams.Height, SceneParams.DiagonalStep:, SceneSetup.DiagonalStep: зовут preGame.Show(того же экрана). Для HoldPage это равноценно (экран строится на странице удержания, PreGameChrome.Settings.cs:121); для MethodsPage расходится (вид показывал страницу способов, Show строит страницу удержания); для полосы высоты и выбора диагонали перестройка сбрасывает локальное состояние вида. Реальные тела принесут задачи перевода видов (T111f5d2c), на этом шаге регистрации никто не зовёт.
- Profile.Save и Profile.Delete зарегистрированы с пустыми телами и комментарием: сохранение и удаление решает вид (SaveEditor приватен, PreGameChrome.Profiles.cs:991; id удаляемого профиля знает вид, PreGameChrome.Profiles.cs:905), у шага аргументов кнопки нет. Ritual.RemeasureMeasures зовёт RemeasureMeasures(null): id редактируемого профиля знает вид (editingProfileId, PreGameChrome.cs:534).
- Профиль открытых вопросов a2 закрыт: отказов 0 достигнуто, тест MainWindowFlowWiringTests проходит без правки.

## Пропущено

Нет.
