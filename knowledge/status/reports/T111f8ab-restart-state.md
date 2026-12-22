# T111f8ab: состояние рестарта в RestartState (правило 10)

- Копия репозитория: `C:\work\dancelab-wt\t111f8ab` (основная ветка, HEAD be563e3)
- Время начала: 2026-12-22 15:31
- Задача: вынос шести полей рестарта (`restartClock*`, `restartDiag*`) и `stopPoseStartClock` из окна:
  шесть первых — в новый держатель `Attempt/RestartState.cs` (окно создаёт сразу, передаёт фиче попытки),
  `stopPoseStartClock` — в `PlayState`. Поведение не меняется.

## Ход работы

- 15:31 — бриф прочитан, чекпойнт заведён, HEAD и чистота дерева подтверждены.
- 15:40 — правки кода завершены по пунктам 1–8 брифа:
  - новый `tools/player_trial/Attempt/RestartState.cs` (держатель, CRLF, UTF-8 без BOM);
  - `MainWindow.cs`: шесть полей рестарта и поле `stopPoseStartClock` сняты, на их месте
    держатель `restartState` и семь пересылок с прежними именами (+12/−7);
  - `MainWindow.Play.cs`: `restartState` вторым аргументом после `journal` в `new AttemptFeature(...)`;
    семь явных реализаций `IAttemptHost` сняты;
  - `IAttemptHost.cs`: семь членов сняты (секции-заголовки остались непустыми — не тронуты);
  - `PlayState.cs`: добавлен `StopPoseStartClock` (+4);
  - `AttemptFeature.cs`: параметр и поле `restartState`, семь закрытых пересылок сняты,
    внутреннее `StopPoseStartClock`, восемь явных реализаций пере-целены на держателя,
    два обращения в `FireStopPose` заменены на `state.StopPoseStartClock`;
  - тесты: `StubAttemptHost.cs` — семь членов и их поля-значения сняты (внешних читателей нет,
    проверено grep); в семи тестовых файлах `new RestartState()` после аргумента журнала.
- Примечание: `sed -i` не использовался (запрещён; одна попытка не прошла и не изменила файлы).
  Тестовые файлы в копии лежат с LF (как в HEAD), стиль каждого файла сохранён — дифф по
  одной строке на файл; файлы tools/ — CRLF.
- Далее: сборка решения, тесты, доказательства 9–10.
- 15:45 — сборка и тесты:
  - `dotnet build DanceLab.sln -v q -nologo -p:NuitrackNet=...` — ошибок 0, предупреждений 0;
  - `DOTNET_CLI_UI_LANGUAGE=en dotnet test DanceLab.sln --no-build -p:NuitrackNet=...` —
    View 808 всего, пройдено 808, не пройдено 0; Core 602 всего (600 пройдено, 2 пропущено);
    также Capture 57/57, Voice 10 (9 пройдено, 1 пропущено) — совпадает с ожиданием.
- 15:50 — доказательства 9–10:
  - `git diff --numstat`: 13 изменённых файлов (7 тестов по 1/1, StubAttemptHost 0/12,
    IAttemptHost 0/7, PlayState 4/0, AttemptFeature 14/17, MainWindow.Play 1/8, MainWindow 12/7)
    + новые `Attempt/RestartState.cs` и этот отчёт; `AttemptRestart.cs`, `RestartMedia.cs`,
    `AttemptPlayback.cs`, `IRestartOwner.cs`, `IPlaybackOwner.cs`, `RecordCardFeature.cs`,
    `ViewsFeature.cs`, `MainWindow.Card.cs`, `MainWindow.Views.cs`, `MainWindow.Startup.cs`,
    всё `Regression/` в диффе отсутствуют (grep — 0 вхождений);
  - объявлений полей с семью именами в `tools/player_trial` — 0 (остались семь пересылок:
    MainWindow.cs 269–274, 276; держатель 268); членов с этими именами в `IAttemptHost.cs` — 0;
    обращений `host.<имя>` к ним в `AttemptFeature.cs` — 0; `new RestartState()` — ровно одно
    (MainWindow.cs:268); `restartState` передаётся в MainWindow.Play.cs:79, в AttemptFeature.cs —
    поле 36, параметр 162, присваивание 185, читается только в явных реализациях 1066, 1096–1098,
    1113–1115; `RestartDiag` (Startup.cs:893, 12 строк), `GuardRestartClock` (Startup.cs:953,
    36 строк), `RestartDiagActive` (MainWindow.cs:1860, 2 строки) — MATCH построчно с HEAD.
- Примечание: скрипты доказательств — `.pm/compare2.cjs`, `.pm/crlf.cjs` (временные, в `.pm`).
