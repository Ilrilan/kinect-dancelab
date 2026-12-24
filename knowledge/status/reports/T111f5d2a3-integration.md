# T111f5d2a3: интеграция имён и строк пяти семейств: регистрации действий окна и счётчики тестов

Статус: в работе.

Ход работы:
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
- Дальше: сборка и тесты, затем copy_check s48-integ a3.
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
  T111f5d2a2-profiles). Число сведено 10 к 11 с комментарием; отмечу в отчёте как счётчик,
  которого не было в списке брифа.
- Второй прогон copy_check a3 запущен.
