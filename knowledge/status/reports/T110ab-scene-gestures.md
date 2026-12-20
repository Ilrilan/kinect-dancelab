# T110ab настройка сцены отвечает жестам

## Ход работы

- старт (13:15): задача получена, копия `C:\work\dancelab-wt\t110ab`. План: чтение контракта (S122, S123, T110ab1), правка `UpdateGestures` (плоскость курсора), новый `GesturePerson.cs` + использование в `NearestPoseForGestures`, тесты `GesturePersonTests.cs`, шаг регрессии `--regress pregame` (только код), сборка и тесты.
- 13:20: контракт прочитан (S122, S123, «Contract (дельта)», T110ab1). Оба csproj (PlayerTrial, DanceLab.View.Tests) без явных списков файлов — добавлять в csproj нечего.
- 13:22: пункт 1 — в `UpdateGestures` ветка `scene.Screen ?? GestureDemo.Scene` убрана: теперь `cursorHidden ? null : sceneSetupSolved != null ? sceneSetupSolved : GestureScreenPlane()`; `sceneSetupScreen` оставлена для `cursorHidden`.
- 13:24: пункт 2 — новый `tools/player_trial/GesturePerson.cs` (`Pick`: никого — null; удерживаемый в кадре — он; иначе ближайший >= 0, иначе null); в `MainWindow.cs` поле `gesturePersonId` + замена хвоста `NearestPoseForGestures` (сбор id кадра, `NearestUserId`, `GesturePerson.Pick`, поза через `TryGetUser`); ветки «вопрос вдвоём», duo, вход вдвоём не тронуты; комментарий дописан (S123). Шесть фактов в новом `tests/DanceLab.View.Tests/GesturePersonTests.cs`.
- 13:26: пункт 3 — в регрессию `--regress pregame` после блока «1c-назад» добавлен шаг «полная настройка без плоскости: курсор не показывается»: `StartSceneSetup()`, «Дальше ›», `gestureSceneSuppressed = true` (способ шагов T109u, поля напрямую — строки 14019/15174), 9 тиков `DriveGestures(GesturePointAt(...))`, проверка `!gestures.CursorVisible` и рост `StepCount`, выключатель снят, выход в меню.
- 13:28: сборка решения копии.

## Итог

(не заполнено)
