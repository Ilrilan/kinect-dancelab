# T111f4f (часть a), шаг 2b: новые тесты на строки шагов обучения

Статус: готово.

## Подтверждено

- Ядро: семь шагов (Point, Nod, SideArm, Foot, Hold, Shake, Stop) со строками в
  PlayerFlow.PreGame.Misc.cs; Press Tutorial.Skip, 4 варианта в порядке
  TutorialDue -> Tutorial.Point, SceneCheckNoScreen -> SceneCheck.NoScreen,
  SceneCheckWanted -> SceneCheck.Point1, без условия -> Menu, действие всех
  Tutorial.Finish; на Shake Cancel -> Tutorial.Stop с Tutorial.Step; строка
  экрана Tutorial без Cancel и Tutorial.Skip, Back (Menu, HeaderBack); клетка
  Menu Tutorial.Open целятся в Tutorial.Point.
- Константы: PreGameGuards.TutorialDue/SceneCheckNoScreen/SceneCheckWanted
  (PreGameGuards.Misc.cs), Targets.TutorialOpen/TutorialSkip/TutorialStep/
  TutorialFinish (Targets.PreGame.Misc.cs); HeaderBack — литерал, в Targets нет.
- Окно: читатель шага зарегистрирован (MainWindow.Flow.Misc.cs:48);
  TutorialFeature.TutorialDue читает uiMode, stage, session и профиль
  (TutorialDoneUtc); SceneCheckNoScreen/Wanted: session, экран Menu,
  scene.Screen null/не null (MainWindow.Flow.Misc.cs:131-132); окно даёт
  internal-доступ: profiles, SceneForChecks, coordinator, stepReaders.
- Новый тест ядра: tests/DanceLab.Core.Tests/PlayerFlowPreGameTutorialStepRowsTests.cs
  (4 теста, 83 строки кода, лимит 180).
- Новый тест окна: tests/DanceLab.View.Tests/FlowTutorialStepsTests.cs (4 теста,
  167 строк кода, лимит 200); шаг ставится полю фичи отражением, сессия, профиль
  и сцена по данным (PlayerSession с заглушкой IPoseSource, UserProfile.Create и
  WithTutorialDone, SceneSettings с WithScreen и без).
- Проверка ядра: bash /c/work/dancelab/.pm/copy_test.sh m1b a2b1 core TutorialStep:
  сборка без ошибок и предупреждений, Passed! Failed: 0, Passed: 4, Total: 4,
  exit 0.
- Проверка окна: bash /c/work/dancelab/.pm/copy_test.sh m1b a2b2 view TutorialStep:
  сборка без ошибок и предупреждений (0 Warning(s), 0 Error(s)), Passed! Failed: 0,
  Passed: 6, Total: 6 (4 моих теста плюс 2 существующих с TutorialStep в имени).
  Член заглушки в FlowPreGameActionsStubNode.Misc.cs не понадобился.

## Неверно или неточно

- В прогоне окна dotnet test вернул exit 1 при всех пройденных тестах: после
  строки Passed! хост оборвал соединение (Test Run Aborted, transport
  connection), из-за чего MSBuild печатает Build FAILED с 0 ошибок и 0
  предупреждений. На прогоне ядра такого нет (exit 0). Причина обрыва не
  установлена: мои 6 тестов по фильтру прошли, падение после печати итогов;
  в копии параллельно правит тесты другой исполнитель, влияние его правок
  исключить нельзя.

## Пропущено

- Полная проверка (copy_check) не запускалась: по брифу старые тесты в копии
  падают, их правит другой шаг.
- Причину обрыва тестового хоста в прогоне окна не выяснял: вне области задачи.

