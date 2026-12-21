# T111f3b4: события попытки идут через автомат (IAttemptFlow.Emit, строки редакции 4, тесты)

## Ход работы

- [19:16] Задача получена. Копия: C:\work\dancelab-wt\events1. Читаю спеку и файлы.
- [19:30] Разобран путь события: координатор читает линзу до действия и сверяет после; маршал в окне синхронный на потоке интерфейса. Найдено два места, где проект требует правки сверх списка файлов: регистрация действия AttemptFinish в MainWindow.Input.cs (зовёт пересылку окна — с Emit получился бы бесконечный цикл) и драйвер истории 9a в PreGameRegression.cs (зовёт FinishPlayback на ступени PreGame, где строки PlaybackEnded нет — команда молча терялась бы). Обе правки минимальные, перечислены в отчёте. Начинаю правки: ядро (часть А).
- [время по часам не зафиксировано] Готовы части А-В и Г: три строки редакции 4 в ядре и в PlayTableContract, фича подаёт StartPoseHeld/StopPoseFired через Emit, новый AttemptFlow + CountdownRestart, окно подаёт CountdownTick/PlaybackEnded, двойник и три новых тестовых файла. Запускаю сборку решения.
- [19:32] Сборка решения: 0 ошибок, 0 предупреждений. Тесты решения одним вызовом: Core 555 пройдено (2 пропущено — фикстуры владельца), View 634 пройдено, Capture 57 пройдено, Voice 9 пройдено (1 пропущено — фикстура распознавания), не пройденных 0. Точечный прогон фильтром: PlayTableTests 5/5, новые AttemptFlowTests 1, AttemptEventTests 3, MainWindowPlayWiringTests 2 — все зелёные. GhostCanvasRootTests не падал. Сверка по коду — в разделе «Итог».

## Итог

Изменения по файлам (строки кода без комментариев и пустых строк — до → после):

- `src/DanceLab.Core/Flow/PlayerFlow.PlayStart.cs`: 48 → 51 — три клетки редакции 4 (WaitStartPose: Press Camera:/PauseViewsCount:; Preview: CountdownTick), заголовок части обновлён.
- `tests/DanceLab.Core.Tests/PlayTableContract.cs`: +3 строки в Expected (итого 121), комментарии 118 → 121.
- `tools/player_trial/Features/AttemptFeature.cs`: 1216 → 1226 — интерфейс IAttemptFlow рядом с IAttemptActions (Emit, XML про Program и про Step/Jump T111f3c1), поле и параметр конструктора с проверкой на null; тик ожидания позы вместо прямого отсчёта подаёт StartPoseHeld, прежние строки места удержания переехали слово в слово в новый CountdownRestart; тик позы остановки в ветке Fired подаёт StopPoseFired с номером игрока и возвращается.
- `tools/player_trial/Flow/AttemptFlow.cs` (новый, 17 строк кода): AttemptFlow : IAttemptFlow, Emit → input.Submit(kind, targetId, Program).
- `tools/player_trial/MainWindow.Play.cs`: поле attemptFlow (readonly, заполняется в конструкторе окна), фича получает его в CreateAttemptFeature; пересылки окна FinishPlayback/CountdownTick подают PlaybackEnded/CountdownTick.
- `tools/player_trial/MainWindow.cs` (вне списка, минимальная): одна строка в конструкторе — attemptFlow = new AttemptFlow(userInput) сразу после userInput, до RegisterFlowActions.
- `tools/player_trial/MainWindow.Input.cs`: 764 → 764 — регистрация CountdownRestart зовёт attemptFeature.CountdownRestart(); регистрация AttemptFinish зовёт attemptFeature.FinishPlayback() напрямую (пересылка окна теперь подаёт событие — иначе бесконечный цикл Emit → AttemptFinish → Emit).
- `tools/player_trial/Regression/PreGameRegression.cs` (вне списка, минимальная): драйвер истории 9a зовёт attemptFeature.FinishPlayback() напрямую — событие на ступени PreGame строки не имеет и молча терялось бы (история не записалась бы, проверка «оконченная попытка записана одной строкой» падала бы).
- `tests/DanceLab.View.Tests/AttemptFeatureTests.cs`, `AttemptPauseScreensTests.cs`: только подача двойника в конструктор фичи.
- Новые тестовые файлы (лимит 150 строк кода): `StubAttemptFlow.cs` (14), `AttemptFlowTests.cs` (30), `AttemptEventTests.cs` (95).
- `tests/DanceLab.View.Tests/MainWindowPlayWiringTests.cs`: только число 118 → 121 и комментарий (77 + 42 + 2).

Сверка «событие — где возникает — строка — действие» (по коду):

| Событие | Где возникает | Строка таблицы | Действие |
|---|---|---|---|
| CountdownTick | таймер отсчёта окна (MainWindow.cs, countdownTimer.Tick) | Countdown → CountdownTick; Prepare → CountdownTick; Preview → CountdownTick (редакция 4) | CountdownTick |
| StartPoseHeld | тик ожидания позы фичи, ветка удержания (UpdateStartGateTick) | WaitStartPose → StartPoseHeld | CountdownRestart |
| PlaybackEnded | MediaEnded у видео (MainWindow.cs) и конец движения у музыки (MainWindow.Startup.cs, только Playing: пауза/итог отсекают) | Countdown, Prepare, Playing, Final, Preview → AttemptFinish | AttemptFinish |
| StopPoseFired | тик позы остановки, ветка Fired (UpdateStopPoseTick): вне паузы/отсчёта/итога — Playing, в показе — Preview | Playing → StopPoseFired (PauseMenu.Stop + Playing); Preview → StopPoseFired (PreGame.PreviewDone) | StopPosePause → FireStopPose(номер из цели) |

Каждое место возникновения имеет строку с тем же действием; исключение — драйвер истории 9a (PreGameRegression, ступень PreGame): строк нет, зовёт метод фичи напрямую (внутренний путь, не событие). Порядок чтения шага и записи флагов в тике ожидания позы: маршал в окне синхронный на потоке интерфейса, поэтому при чтении линзы startGate ещё истинный (шаг WaitStartPose читается), а при сверке исхода после действия CountdownRestart отсчёт уже идёт (CountdownRemaining ≥ 3) — совпадает с исходом строки Countdown.

Прямые внутренние вызовы сохранены: RestartAttemptCountdown из StartAttempt и RestartFromZero, FireStopPose из ветки действия StopPosePause, FinishPlayback из регистрации AttemptFinish и драйвера истории, CountdownTick из регистрации CountdownTick.

Сборка: dotnet build решения — 0 ошибок, 0 предупреждений. Тесты: dotnet test решения одним вызовом — Core.Tests 555 пройдено / 2 пропущено (фикстуры владельца), View.Tests 634 / 0, Capture.Tests 57 / 0, Voice.Tests 9 / 1 пропущено; не пройденных 0. GhostCanvasRootTests не падал (повтор не понадобился). Фильтр по новым и обновлённым тестам: PlayTableTests 5, AttemptFlowTests 1, AttemptEventTests 3, MainWindowPlayWiringTests 2 — все зелёные.

Не подтвердил / не сделано:

- Регрессии с окном (ui, duo, pregame) не запускал — по брифу их гоняет ведущий в основной папке. Поведение драйвера истории 9a проверено только чтением кода.
- Комментарий в `tests/DanceLab.Core.Tests/PlayTableTests.cs` (строка 7) остался «118 строк» — файл не входит в список правок, на тест не влияет (список Expected — единственный источник ожидаемых строк).
- Член `Step` и `Jump` поверхности IAttemptFlow — T111f3c1, не делал (по брифу).

### Поправка ведущего проекта

- Задача завершена, влита в основную ветку (5e2a9b9) и принята: первый контур ведущего и критик партии 19 (`knowledge/status/reports/critic-night19.md`, 21 из 21 пункта); после влива прогон 71 (duo 124, ui 189, catalog 40) без отказов, строк переходов 96, расхождений 0.
- Состав по числам diff: пятнадцать файлов кода и тестов и отчёт (шестнадцать позиций).
- Строки кода по счётчику ведущего: `AttemptFeature.cs` 1215 → 1226 (выше записано 1216 → 1226: «до» завышено на единицу); `MainWindow.cs` 1196 → 1197; `MainWindow.Input.cs` 764 → 764.
- По первому контуру исправлены тексты: опечатки в двух комментариях (`AttemptFeature.cs`), устаревшее число в комментарии `PlayTableTests.cs` (118 → 121).

