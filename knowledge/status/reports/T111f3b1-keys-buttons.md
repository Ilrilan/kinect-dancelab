# T111f3b1: клавиатура и кнопки окна подают команды через общий вход (переходник KeyboardInput, MainWindow.cs, тесты)

## Ход работы

18:31 — начал: читаю спеку specs/player/trial-play-states.md (ред. 3), переходники папки Input, MainWindow.cs, тесты View.Tests.

18:37 — код написан по проекту и сверка (пункт 4) сделана:
- новый `tools/player_trial/Input/KeyboardInput.cs` (31 строка кода без комментариев и пустых строк): `PlayPause` → `Press(PlayPause, Keyboard)`, `Restart` → `Submit(Restart, Keyboard)`, строку ввода `key` = Space/R пишет переходник; проверка null обеих зависимостей, как у соседей; подписок на события нет.
- `tools/player_trial/MainWindow.cs` (1189 → 1199 строк кода): поле `keyboardInput`, создание в конструкторе сразу после `pointerInput`; в `PreviewKeyDown` строка `key` Space/R убрана из общего условия окна (остались F4, F11, G, V), ветки Space и R зовут переходник с `stage == Stage.Play`, вне Play — прежние `PlayOrResume()` / `RestartFromZero(viaStartGate: true)`; 11 подписок кнопок переведены на команды с источником Pointer (PlayClick → Press:PlayPause, RestartClick → Restart, AttemptClick → Start, CameraMenuClick и PauseCameraClick → Press:PauseCameraScreen, PauseResumeClick → Resume, PauseRestartClick → Restart, PauseBackClick и BackClick → ToTracks, FinalRetryClick → Retry, FinalCloseClick → ToTracks, PreviewStopClick → Press:StopPreview); DebugClick, кнопки экранов ракурсов паузы и кнопки отладочной панели не тронуты.
- новый `tests/DanceLab.View.Tests/KeyboardInputTests.cs` (126 строк кода): 4 факта — (а) PlayPause(true): Press/PlayPause/Keyboard + строка key=Space; (б) Restart(true): Restart/Keyboard + строка key=R; (в) false: строки пишутся, раковина и маршалер молчат; (г) маршалер зван ровно один раз на команду. Журнал — SessionJournal.Start во временной папке, приём GestureInputTests.
- концы строк новых файлов и отчёта — CRLF.

18:37 — сборка решения: 0 ошибок, 0 предупреждений. Тесты решения одним вызовом: View.Tests 619/0, Core.Tests 555+2 skip/0, Capture.Tests 57/0, Voice.Tests 9+1 skip/0 — все зелёные; GhostCanvasRootTests.Anchor_FirstUserFrame_ThenRootFollowsMovement не падал. Точечный прогон по фильтру KeyboardInputTests: 4/4.

## Итог

Сделано: KeyboardInput.cs (новый, 31 строка кода), MainWindow.cs (1189 → 1199 строк кода: поле, конструктор, PreviewKeyDown, подписки кнопок), KeyboardInputTests.cs (новый, 126 строк кода, 4 факта).

Сверка «кнопка/клавиша → команда» по таблице PlayerFlow (пункт 4) — совпадение по всем элементам: на шагах, где сегодня нажатие что-то делает, строка с тем же действием есть; где молчит — строки нет (гвардии: startGate и previewMode в TogglePlay, countdownRemaining>0 в ResumeFromPause, ранний return в RestartFromZero и OpenPauseCameraScreens; координатор: «строки нет — команда ничего не делает»). Две строки таблицы отдельно:
- `Final | Retry → AttemptStart`: подтверждено — `FinalRetry()` есть только вызов `StartAttempt()`, действие `AttemptStart` = `StartAttempt()`; идентично.
- `Preview | Start → AttemptStart` (исход «тот же шаг»): подтверждено по коду — `StartAttempt()` в показе не выходит (носитель показа ставится на паузу при mediaOk, отсчёт поверх показа); прогоном не подтверждено (окно не запускал — запрещено брифом).

Задокументированное отличие спеки: «К трекам» шапки на итогах идёт в `LeaveFinal` (снимает отметку итогов), сегодня звала `BackToLibrary` напрямую — в спеке («Отличия от сегодняшнего поведения») описано, видимой разницы нет.

Отступлений от проекта нет: поле объявлено `private`, как в брифе (соседние внутренние — internal для проверок окна, этому поле проверка не нужна). Правок других файлов не потребовалось. Сборка 0/0, тесты всех проектов зелёные (числа выше).

## Поправка ведущего проекта (первый контур, 18:40 мск)

- Опечатка исправлена ведущим: «носит-ель» → «носитель».
- Состав — 4 файла: этот отчёт; новый `tools/player_trial/Input/KeyboardInput.cs` (31 строка кода без комментариев и пустых строк); `tools/player_trial/MainWindow.cs` (1189 → 1199); новый `tests/DanceLab.View.Tests/KeyboardInputTests.cs` (126, 4 факта). Числа исполнителя подтверждены подсчётом ведущего.
- Подписки кнопок: в записи 18:37 сказано «11 подписок», а перечислено и сделано 12 обработчиков — `PlayClick`, `RestartClick`, `AttemptClick`, `CameraMenuClick`, `PauseResumeClick`, `PauseRestartClick`, `PauseCameraClick`, `PauseBackClick`, `BackClick`, `FinalRetryClick`, `FinalCloseClick`, `PreviewStopClick`; все подают команды с источником `Pointer`.
- Путь «показ записи, поставленный на паузу кнопкой «Старт»» сверен ведущим по коду: покачивание, клавиша `Space` и кнопка «Плей/Пауза» и сегодня ничего не делают — `ResumeFromPause` и `PlayOrResume` приходят в `TogglePlay`, который выходит по охране `previewMode` (S106). По таблице на шаге `Preview` строк `Cancel` и `Press: PlayPause` нет. Расхождения с сегодняшним поведением нет; в раздел «Отличия» контракта ничего не добавляется.
- Ожидание после влива: View 615 → 619; Core 557, Capture 57, Voice 10 без изменений. Раздел дописан в основную ветку при приёмке (в копии правка отчёта не применилась из-за неточного совпадения строки и ушла в заливку без него).
