# T111f2b1 — ядро и вход команд, без подключения окна

## Ход работы

- 23:09 (по часам) — старт: прочитан бриф, создан отчёт. Прочитаны спеки целиком
  (specs/player/trial-architecture.md, Contract: «Ядро: автомат состояний», «Переходники:
  один вход команд», задачи T111f2b1 и T111f2b2; specs/player/trial-debug-journal.md,
  Contract, пункт про строку `flow`) и существующий код: FlowModel.cs, PlayerFlow.cs,
  FlowMachine.cs, FlowTests.cs, SessionJournal.cs, SessionJournalTests.cs,
  GestureHeadTests.cs, GameChrome.cs (UiMode).
- В ходе работы (метки ниже только по часам) сделано:
  - `src/DanceLab.Core/Flow/FlowModel.cs`: у `FlowState` свойство `public string Name` —
    части через точку, пустые пропускаются (ступень; для PreGame экран; шаг, если не пуст).
  - `src/DanceLab.Core/Flow/PlayerFlow.cs`: мосты `Legacy…` (To — то же состояние):
    Login Confirm→LegacyHeadYes, Cancel→LegacyHeadNo; Tutorial Cancel→LegacyTutorialShake
    (строка Back осталась); SceneCheck Confirm→LegacyHeadYes, Cancel→LegacyHeadNo (строки
    StartSceneSetup и SkipSceneCheck ушли, строка Back осталась); SceneParams
    Confirm→LegacyHeadYes (Cancel и Back остались); SceneSetup Confirm→LegacyHeadYes;
    корень `FlowState.Play("")`: Cancel→LegacyShake (единственная строка ступени Play);
    список `Actions` пересобирается из таблицы сам — StartSceneSetup и SkipSceneCheck в
    нём не остались; `States` дополнен `FlowState.Play("")` (24 экрана + корень Play = 25);
    комментарий таблицы исправлен (Login стал ключом); ключ PlayRoot — локальное поле
    рядом с фабрикой `S(...)`. Прочие строки не тронуты.
  - Дополнение ведущего (получено в ходе задачи, выполнено): мост SceneSetup по Cancel —
    `(Cancel, S(SceneSetup), "LegacyHeadNo")`, To — то же состояние (сегодня покачивание
    внутри настройки сцены пробует «нет» экрана-вопроса и больше ничего не делает);
    Camera по Cancel: действие переименовано `CameraRowBack` → `LegacyCameraRowBack`,
    To остался Camera (куда ведёт возврат ряда, решает ряд внутри экрана); Camera по Back
    осталась `CameraRowBack` — не тронута и закреплена тестом. Дополнение вошло и в
    список мостов теста.
  - `tests/DanceLab.Core.Tests/FlowTests.cs`: столбцы переписаны по новой таблице
    (Login Confirm+Cancel, Tutorial Cancel+Back, SceneSetup Confirm+Cancel+Back и т.д.);
    новые факты: мосты (10 строк из брифа и дополнения — все с `Legacy`, To = то же
    состояние, других Legacy-строк нет, Camera по Back без Legacy), у Play ровно одна
    строка Cancel с LegacyShake, `FlowState.Name` — четыре примера (PreGame.Styles,
    PreGame.Login.duo, Play, Play.pause), состав 25 состояний / 24 ключа; прежние факты
    (каждая строка таблицы, отсутствие строки, полнота Actions и States, Jump, равенство,
    пустая таблица) остались зелёными.
  - Новые файлы (каталоги новые, проект SDK-стиль подхватил сам):
    `tools/player_trial/Input/InputOptions.cs` (Mode/Gestures/Microphone),
    `tools/player_trial/Input/UserInput.cs` (раковина, маршалинг: ровно один вызов
    маршалера на команду, раковина звана только при исполнении переданного; Press с
    пустой целью — ArgumentException без вызова раковины; Options — тот же экземпляр),
    `tools/player_trial/Flow/FlowActions.cs` (повтор имени и незарегистрированное имя —
    InvalidOperationException),
    `tools/player_trial/Flow/FlowCoordinator.cs` (Jump(readState()) перед командой; строки
    нет — ничего; есть — Execute и строка `flow` «<From.Name> → <To.Name>; <вид>; <источник>»,
    для Press « [<цель>]» после вида; у не-мостов при расхождении окна с To дописывается
    «; окно осталось: <readState().Name>»; у мостов сверка не делается; исключения из
    действия не глотаются).
  - Новые тесты без окна: `tests/DanceLab.View.Tests/UserInputTests.cs` (5),
    `FlowActionsTests.cs` (3), `FlowCoordinatorTests.cs` (8; журнал во временном каталоге,
    стиль SessionJournalTests). Все факты брифа покрыты, включая линзу (старт Login,
    readState Styles → Cancel даёт Menu), «окно осталось», мост без «окно осталось»,
    Press [Start], журнал null.
- Две правки по замечаниям компилятора/анализатора в ходе сборки: Assert.Single вместо
  Assert.Equal(1, Count) (xUnit2013) и ожидание ArgumentException (а не
  ArgumentNullException) на пустую цель Press — по букве контракта; Cancel добавлен в
  столбец SceneSetup AllowedColumns после дополнения ведущего.

## Проверки

- Сборка решения: `dotnet build DanceLab.sln -v q -nologo -p:NuitrackNet=…nuitrack.net.dll`
  — 0 ошибок, 0 предупреждений.
- Тесты ядра `dotnet test tests/DanceLab.Core.Tests --no-build`: Passed! Failed: 0,
  Passed: 456, Skipped: 1, Total: 457. Единственный skip — существующий
  PointingRayTests (SkippableFact, пропускается без файла фикстуры на диске), к задаче
  не относится; FlowTests — 11 тестов, все прошли.
- Тесты окна `dotnet test tests/DanceLab.View.Tests --no-build`: Passed! Failed: 0,
  Passed: 318, Skipped: 0, Total: 318; новые классы входа — 16 тестов, все прошли.
- Регрессии с окном не запускались (по брифу). Окно классы не создаёт: MainWindow.cs
  не тронут.

## Итог

- 23:17 (по часам) — задача выполнена полностью: 5 новых файлов кода/тестов сверх плана
  (InputOptions, UserInput, FlowActions, FlowCoordinator + 3 тестовых файла = 7 новых,
  3 правки существующих), сборка 0/0, оба тест-проекта зелёные. Дополнение ведущего
  (мост SceneSetup по Cancel, LegacyCameraRowBack) получено и выполнено. Не
  подтверждённых пунктов нет; поведение игры не менялось, окно классы не подключает.
