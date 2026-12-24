# T111f5d2a4: мосты пути помечены в таблице

Брифф: .pm/briefs/task-t111f5d2a4.md. Копия: C:/work/dancelab-wt/s50-bridge (ветка s50-bridge).

## Ход работы

- Начал: читаю спеку и файлы ядра.
- Прочитаны: бриф, спека trial-architecture.md (строка 342, T111f5d2a4), спека
  trial-debug-journal.md (строка 100, правило моста «действие начинается с Legacy»),
  FlowModel.cs, PlayerFlow.PreGame.cs, пять файлов семейств, PlayerFlow.cs (Row),
  PlayerFlow.Screens.cs, FlowCoordinator.cs (Transition, строка 143: StartsWith("Legacy")),
  отчёты a2 record и login.
- Сверка перечня: все 14 Legacy-строк (литералы "Legacy…) живут в PlayerFlow.Screens.cs
  и идут через помощник Row (PlayerFlow.cs) — других мест сборки нет. В Play-файлах
  Legacy нет (PlayTableTests это и проверяет).
- Число «остальных клеток с тем же экраном»: в брифе 23; по клеткам фактически 24
  (Players.Count: стоит на двух экранах: Login и Record), по именам целей — 23.
  В тесте проверяю по клеткам, расхождение фиксирую в отчёте.
- Правки сделаны: FlowModel.cs (FlowEdge.Bridge, init-only, по умолчанию ложь,
  позиционные параметры не менялись); PlayerFlow.PreGame.cs (BridgeCell рядом с
  PressCell); 14 клеток переведены на BridgeCell (Record 3, Login 3, Profiles 5,
  Scene 2, Misc 1); Camera.Pick: получил явный экран Record через PressCell
  (PickCardViewAndClose зовёт Show(Record) — проверено по
  tools/player_trial/PreGameChrome.Camera.cs:187-191); PlayerFlow.cs Row (Legacy… несёт
  Bridge = true, +using System); FlowCoordinator.cs Transition (isBridge = edge.Bridge,
  приставка не проверяется), поправлены комментарии в начале файла и в двух тестах
  представления. Новые тесты: PlayerFlowPreGameBridgeTests.cs (6 фактов),
  FlowCoordinatorBridgeTests.cs (2 факта). Старые тесты ядра просмотрены: сравнений
  строк таблицы целыми записями нет (только по полям), править их не пришлось.
- Запущена полная проверка копии: bash /c/work/dancelab/.pm/copy_check.sh s50-bridge f5d2a4.
- Размеры (строк кода, locfile.cjs): FlowModel 65, PlayerFlow.PreGame 103, PlayerFlow 123,
  Record 48, Login 39, Profiles 65, Scene 44, Misc 31, FlowCoordinator 112,
  новый тест ядра 153, новый тест представления 93, FlowCoordinatorOutcomeTests 115 —
  все меньше 200; ни один файл задачи не стал длиннее нормы.

## Итог проверки

- Первый прогон: build 0; Core 1 отказ
  (PlayerFlowPreGameRecordRowsTests.RecordCells_OnExpectedScreens_WithTargetActionAndTo:
  ждал Camera.Pick: на Camera, стал Record — ожидание поправлено по пункту 4 брифа),
  View 1266, Capture 93, Voice 22+1.
- Финальный прогон bash /c/work/dancelab/.pm/copy_check.sh s50-bridge f5d2a4:
  build exit 0, test exit 0; Core 982 прошло, 0 отказов, 2 пропуска (984 всего: 978
  прежних плюс 6 новых фактов), View 1266 прошло, 0 отказов (1264 плюс 2 новых),
  Capture 93, Voice 23 (22 плюс 1 пропуск) — отказов 0, как в ожидании брифа.
