# T110ab настройка сцены отвечает жестам

## Ход работы

- 13:15: старт, копия `C:\work\dancelab-wt\t110ab`. Контракт прочитан (S122, S123, «Contract (дельта)», T110ab1). Оба csproj (PlayerTrial, DanceLab.View.Tests) без явных списков файлов — новые файлы подхватятся глоббингом, csproj не трогал.
- пункт 1 — в `UpdateGestures` ветка `scene.Screen ?? GestureDemo.Scene` убрана: теперь `cursorHidden ? null : sceneSetupSolved != null ? sceneSetupSolved : GestureScreenPlane()` (MainWindow.cs, строки 4971-4979); `sceneSetupScreen` оставлена, она нужна `cursorHidden`.
- пункт 2 — новый `tools/player_trial/GesturePerson.cs` (`Pick`: никого — null; удерживаемый в кадре — он; иначе ближайший >= 0, иначе null); в `MainWindow.cs` поле `gesturePersonId` и замена хвоста `NearestPoseForGestures` (строки 5291-5303: сбор id кадра, `NearestUserId`, `GesturePerson.Pick`, поза через `TryGetUser`); ветки «вопрос вдвоём», duo, вход вдвоём не тронуты, комментарий дописан (S123). Шесть фактов в новом `tests/DanceLab.View.Tests/GesturePersonTests.cs`.
- пункт 3 — в регрессию `--regress pregame` после блока «1c-назад» добавлен шаг «полная настройка без плоскости: курсор не показывается» (MainWindow.cs, строки 14627-14656): `StartSceneSetup()`, «Дальше ›», `gestureSceneSuppressed = true` (тот же способ, что у шагов T109u — прямая запись поля, строки 14019/15174), 9 тиков `DriveGestures(GesturePointAt(...))`, проверка роста `StepCount` и `!gestures.CursorVisible`, выключатель снят, выход в меню.
- 13:19: сборка решения — успешно, 0 предупреждений, 0 ошибок. Тесты всего решения — все зелёные (числа в «Итоге»).

## Итог

(не заполнено)
