# T110ab настройка сцены отвечает жестам

## Ход работы

- 13:15: старт, копия `C:\work\dancelab-wt\t110ab`. Контракт прочитан (S122, S123, «Contract (дельта)», T110ab1). Оба csproj (PlayerTrial, DanceLab.View.Tests) без явных списков файлов — новые файлы подхватятся глоббингом, csproj не трогал.
- пункт 1 — в `UpdateGestures` ветка `scene.Screen ?? GestureDemo.Scene` убрана: теперь `cursorHidden ? null : sceneSetupSolved != null ? sceneSetupSolved : GestureScreenPlane()` (MainWindow.cs, строки 4971-4979); `sceneSetupScreen` оставлена, она нужна `cursorHidden`.
- пункт 2 — новый `tools/player_trial/GesturePerson.cs` (`Pick`: никого — null; удерживаемый в кадре — он; иначе ближайший >= 0, иначе null); в `MainWindow.cs` поле `gesturePersonId` и замена хвоста `NearestPoseForGestures` (строки 5291-5303: сбор id кадра, `NearestUserId`, `GesturePerson.Pick`, поза через `TryGetUser`); ветки «вопрос вдвоём», duo, вход вдвоём не тронуты, комментарий дописан (S123). Шесть фактов в новом `tests/DanceLab.View.Tests/GesturePersonTests.cs`.
- пункт 3 — в регрессию `--regress pregame` после блока «1c-назад» добавлен шаг «полная настройка без плоскости: курсор не показывается» (MainWindow.cs, строки 14627-14656): `StartSceneSetup()`, «Дальше ›», `gestureSceneSuppressed = true` (тот же способ, что у шагов T109u — прямая запись поля, строки 14019/15174), 9 тиков `DriveGestures(GesturePointAt(...))`, проверка роста `StepCount` и `!gestures.CursorVisible`, выключатель снят, выход в меню.
- 13:19: сборка решения — успешно, 0 предупреждений, 0 ошибок. Тесты всего решения — все зелёные (числа в «Итоге»).
- 13:21: замечание ведущего проекта (его ошибка в брифе): решённый экран настройки применялся ко всем экранам, а после «‹ Назад» без сохранения поле `sceneSetupSolved` остаётся заполненным. Условие сужено: `sceneSetupScreen && sceneSetupSolved != null ? sceneSetupSolved : GestureScreenPlane()` — приоритет решённого экрана только на экране полной настройки (S122); комментарий дописан. Только MainWindow.cs.
- 13:21: перепроверка после правки: сборка успешно (0 предупреждений, 0 ошибок), тесты всего решения — Core 377, Capture 55, View 272, Voice 9 и 1 пропуск, не пройдено 0.

## Итог

- Готово: пункты 1-3 брифа T110ab1 сделаны в копии `C:\work\dancelab-wt\t110ab`; src/ не тронут; спеки, git, основная папка (кроме этого отчёта) не тронуты.
- Сборка: успешно, 0 предупреждений, 0 ошибок.
- Тесты после: Core 377 (было 377), Capture 55 (было 55), View 272 (было 266, +6 новых GesturePersonTests), Voice 9 и 1 пропуск (как было). Не пройдено 0.
- Регрессии `--regress pregame` не запускал (запрещено брифом): шаг добавлен только кодом, прогон делает ведущий проекта.
