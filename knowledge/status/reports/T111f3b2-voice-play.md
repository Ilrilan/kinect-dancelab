# T111f3b2: голосовые команды паузы и итогов идут через автомат (VoiceInput, удаление веток LegacyVoiceCommand, тесты)

## Ход работы

- 19:20 — задача начата: читаю спеку и код (VoiceInput, MainWindow, MainWindow.Input, тесты).
- 19:23 — прочитаны: спека trial-play-states.md (таблица Play, разделы «Команды и события», «Контракт» → VoiceInput), VoiceInput.cs, MainWindow.cs (место создания, 1687), MainWindow.Input.cs (LegacyVoiceCommand, 817-918), VoiceInputTests.cs, Targets/FlowModel/UserInput. Регрессии: упоминаний LegacyVoiceCommand и «прежнего маршрута» в текстах нет — правки текстов не потребуются (проверю ещё раз перед отчётом). Начинаю правки: VoiceInput.cs.
- 19:26 — правки кода сделаны: VoiceInput.cs (пятый параметр onPlayStage, таблица PlayCommandOf, подача в Command), MainWindow.cs (пятый аргумент `() => stage == Stage.Play`), MainWindow.Input.cs (удалены 8 веток onPause/onFinal/pauseCameraList, переменные сняты, ветки ViewAngle/ViewsTwo/ViewsOne оставлены только для карточки записи, комментарий переписан), VoiceInputTests.cs (только аргумент конструктора), новый VoiceInputPlayTests.cs (5 фактов). Регрессии UiRegression/DuoRegression — текстов про прежний маршрут нет, код и тексты не тронуты.
- 19:28 — сборка решения: 0 ошибок, 0 предупреждений. Тесты решения одним вызовом: 0 отказов — Voice 9 (+1 пропуск), Core 555 (+2 пропуска), Capture 57, View 635; неустойчивый GhostCanvasRootTests не падал. Новый файл теста был в LF — переведён в CRLF, пересборка 0/0 и повторный прогон тестов тем же результатом; фильтрованный прогон VoiceInputPlayTests — 5/5.
- 19:36 — сверка по коду закончена, пишу отчёт.

## Итог

### Сделал (изменения по файлам; строки кода без комментариев и пустых — до → после)

- `tools/player_trial/Input/VoiceInput.cs` (55 → 103): конструктор получил пятый параметр `Func<bool> onPlayStage` с проверкой на null, как у соседних; новая статическая таблица `internal static bool PlayCommandOf(VoiceCommand, out FlowCommand)` — Resume/Restart/Start/ToTracks/PageNext/PagePrev → одноимённые команды, ViewAngle (TypeNumber задан) → `Press` с целью `Targets.Camera("c" + N.ToString("00", InvariantCulture))`, ViewsTwo/ViewsOne → `Press` с целями `Targets.PauseViewsCount(2/1)`, прочее — false; источник всех — `FlowSource.Voice`. В `Command` после веток «да» и «нет»: если `onPlayStage()` и таблица дала команду — `input.Submit(flowCommand)` и выход, иначе прежний `legacyRouter(command)`. Шапка и XML-комментарии обновлены (T111f3b2).
- `tools/player_trial/MainWindow.cs` (1196 → 1196): в создании переходника пятым аргументом добавлено `() => stage == Stage.Play`; комментарий у строки обновлён.
- `tools/player_trial/MainWindow.Input.cs` (764 → 734): из `LegacyVoiceCommand` удалены 8 веток — `Resume when onPause`, `Restart when onPause`, `Start when onPause`, `ToTracks when onPause`, `Start when onFinal`, `ToTracks when onFinal`, `PageNext when pauseCameraList`, `PagePrev when pauseCameraList` — и переменные `onPause`, `onFinal`, `pauseCameraList`; в общих ветках осталась карточка записи: `ViewAngle when TypeNumber != null && record` зовёт `VoiceViewAngle(command.TypeNumber.Value, onPause: false)`, `ViewsTwo when record` и `ViewsOne when record` — только `SetViewsCount(...)` без `RefreshPauseCameraScreens()` (на карточке экраны паузы закрыты). Комментарий над методом переписан (остались «назад» — до решения владельца, T111f2b2 — и команды экранов до игры — до T111f4; команды ступени Play переводит VoiceInput).
- `tests/DanceLab.View.Tests/VoiceInputTests.cs` (102 → 102): только новый аргумент конструктора `() => false` во всех создании переходника (один сайт, Setup).
- `tests/DanceLab.View.Tests/VoiceInputPlayTests.cs` (новый, 136 строк кода, лимит 150 соблюдён): 5 фактов, стиль как у VoiceInputTests.
- `tools/player_trial/Regression/UiRegression.cs` и `DuoRegression.cs`: не менялись — упоминаний прежнего маршрута («голос — прежний маршрут окна», `LegacyVoiceCommand`) в текстах нет; единственное вхождение «маршрутизация» (UiRegression, строка 933) — общий путь OnVoiceCommand, остаётся верным.
- Других мест создания `VoiceInput` в решении нет (grep: только переходник, окно и два тестовых файла) — правок сверх списка брифа не потребовалось.

### Тесты

- Новый `VoiceInputPlayTests`: (а) на ступени Play «продолжить»/«сначала»/«старт»/«к трекам»/«дальше» подают Resume/Restart/Start/ToTracks/PageNext с источником Voice, маршрут не зван; (б) «ракурс 3» → `Press` с целью `Camera:c03`, «два ракурса» → `PauseViewsCount:2`, «один ракурс» → `PauseViewsCount:1`; (в) вне ступени Play те же 8 команд уходят прежнему маршруту, раковина пуста; (г) «назад» и на ступени Play уходит прежнему маршруту; (д) в отладочном оформлении ни раковины, ни маршрута, строка ввода есть. Итого 5 фактов.
- Существующий `VoiceInputTests` (3 факта) без изменений логики: вне ступени Play поведение прежнее.

### Сверка «голосовая команда — прежняя ветка — строка таблицы» (по коду)

| Команда | Прежняя ветка `LegacyVoiceCommand` | Строки таблицы Play |
|---|---|---|
| «продолжить» (Resume) | `Resume when onPause` → `ResumeFromPause()` | `Paused*/PauseMenu*/PauseCamera*/PauseViews*` → `PauseResume` (исход `Playing` / `.Stop: Prepare`, без носителя — тот же шаг); на `WaitStartPose` и `Preview` строк нет |
| «сначала» (Restart) | `Restart when onPause` → `RestartFromZero(viaStartGate: true)` | `WaitStartPose, Countdown, Prepare, Playing, Paused*, PauseMenu*, PauseCamera*, PauseViews*, Final` → `AttemptRestart`; на `Preview` строк нет |
| «старт» (Start) | `Start when onPause` → `StartAttempt()`; `Start when onFinal` → `FinalRetry()` (тело — `StartAttempt()`) | `WaitStartPose, Countdown, Prepare, Playing, Paused*, PauseMenu*, PauseCamera*, PauseViews*, Final` → `AttemptStart`; `Preview` → `AttemptStart`, исход тот же шаг |
| «к трекам» (ToTracks) | `ToTracks when onPause` → `BackToLibrary()`; `ToTracks when onFinal` → `FinalToTracks()` (= `HideFinalOverlay()` + `BackToLibrary()`) | все шаги Play: `LeaveAttempt` (`Final` — `LeaveFinal` = `HideFinalOverlay` + `BackToLibrary`, ровно тело `FinalToTracks`) |
| «ракурс N» (ViewAngle, TypeNumber задан) | `ViewAngle when TypeNumber != null && (record || onPause)` → `VoiceViewAngle(n, onPause)`; на паузе это `SwitchAngle(cam)` | `WaitStartPose` → `SwitchAngle`, тот же шаг; `Paused*, PauseMenu*, PauseCamera*, PauseViews*` → `SwitchAngle` (в меню — исход `PauseMenu`); на `Preview` строк нет |
| «два ракурса» (ViewsTwo) | `ViewsTwo when record || onPause` → `SetViewsCount(2)` + `RefreshPauseCameraScreens()` | `WaitStartPose, Paused*, PauseMenu*, PauseCamera*, PauseViews*` → `PauseViewsCount` (действие окна: `SetViewsCount` + `RefreshPauseCameraScreens` — тот же набор, что в прежней ветке), тот же шаг; на `Preview` строк нет |
| «один ракурс» (ViewsOne) | то же с 1 | те же строки |
| «дальше» / «предыдущая страница» (PageNext/PagePrev) | `PageNext/PagePrev when pauseCameraList` (Play ∧ onPause ∧ экран положений открыт ∧ «Ракурсы эталона» закрыт) → `game.TurnPauseCameraPage(±1)` | `PauseCamera*` → `PauseCameraPage` (`attemptFeature.TurnPauseCameraPage(±1)` — тот же вызов вида), тот же шаг; на прочих шагах строк нет |
| прочее («назад», «стиль», фильтры, «тип N», «профиль», скорость) | остаются в `LegacyVoiceCommand` | `PlayCommandOf` даёт false — прежний маршрут (вне ступени Play так же) |

Проверки трёх мест:

- (а) Ожидание начальной позы: микрофон слушает (носитель на паузе: `StartAttempt` ставит `paused` до ожидания), сегодня «ракурс N» и «два/один ракурс» работают (`onPause` истинно); по таблице строки `Press: Camera:<cNN>` и `Press: PauseViewsCount:<n>` на `WaitStartPose` есть (редакция 4) — работают. Подтверждено.
- (б) «Продолжить» в ожидании позы: сегодня ветка срабатывает, но `ResumeFromPause` выходит по `startGate` (AttemptFeature.cs, строки 1012-1015) — ничего не делает; строки Resume на `WaitStartPose` нет — тоже ничего. Поведение одинаково. Подтверждено.
- (в) Показ записи, поставленный на паузу кнопкой «Старт» (`paused=true`, `previewMode=true`): сегодня «ракурс N» и «два/один ракурс» работают (ветки `record || onPause`); строк `Press: Camera:<cNN>` / `PauseViewsCount:<n>` на шаге `Preview` нет — будут молчать. Подтверждено; это описанное в контракте отличие (вопрос владельцу). «Продолжить» в паузе показа и сегодня ничего не делает (`TogglePlay` выходит по `previewMode`, AttemptFeature.cs, строки 1066-1068) — по таблице тоже ничего.

Отличия вне трёх проверенных мест (сверка по коду; источник решает только вид команды, куда идти — таблица, принцип SA1):

- «сначала» (Restart): на `Countdown`, `Prepare`, `Playing` и `Final` прежний маршрут молчал (условие `onPause` ложно), а строки таблицы есть — голос теперь перезапускает попытку, как уже делают клавиша R и кнопки «Сначала» (подача `Restart` с T111f3b1).
- «старт» (Start): на `Countdown`, `Prepare`, `Playing` и в идущем показе (шаг `Preview`, `paused=false`) прежний маршрут молчал — теперь `AttemptStart`, как уже делает кнопка «Старт» полосы (строка `Preview | Start` сохраняет сегодняшнее поведение кнопки: пауза показа при сессии/демо, иначе отсчёт поверх показа).
- «к трекам» (ToTracks): на `Countdown`, `Prepare`, `Playing` и в идущем показе прежний маршрут молчал — теперь `LeaveAttempt`, как уже делает «К трекам» шапки и финала (подача `ToTracks` с T111f3b1).
- На паузе, меню, экранах, итогах, ожидании позы — прежняя ветка и строка таблицы зовут ровно один и тот же код окна/фичи (см. таблицу); разницы нет.

### Прогнал

- Сборка: `dotnet build C:/work/dancelab-wt/voice1/DanceLab.sln -v q -nologo -p:NuitrackNet=...` — 0 ошибок, 0 предупреждений (дважды: до и после перевода нового файла в CRLF).
- Тесты: `dotnet test C:/work/dancelab-wt/voice1/DanceLab.sln -p:NuitrackNet=...` (одним вызовом, два прогона) — 0 отказов: DanceLab.View.Tests 635/635, DanceLab.Core.Tests 555 (+2 пропуска), DanceLab.Capture.Tests 57/57, DanceLab.Voice.Tests 9 (+1 пропуск). Неустойчивый `GhostCanvasRootTests.Anchor_FirstUserFrame_ThenRootFollowsMovement` не падал ни в одном прогоне — повтора не требовалось.
- Фильтрованный прогон `--filter FullyQualifiedName~VoiceInputPlayTests` по решению — 5/5 (подтверждение, что новые факты собираются и проходят; полный прогон остаётся основным).
- Регрессии с окном не запускались (их гоняет ведущий).

### Не подтвердил / проблемы

- Не запускал прогоны `ui`/`duo`/`catalog` (запрещено брифом): согласованность таблицы с окном на живых шагах не подтверждена прогоном, подтверждена только сверкой по коду.
- Отличия поведения на `Countdown`/`Prepare`/`Playing`/`Preview` для «сначала»/«старт»/«к трекам» (перечислены выше) — прямое следствие строк подтверждённой таблицы и подачи этих же команд кнопками с T111f3b1; в «Отличиях от сегодняшнего поведения» контракта они не перечислены — оставляю на усмотрение ведущего (видимое поведение меняется только там, где прежний маршрут молчал).


## Итог

- Задача завершена, влита в основную ветку (e7c2c1e) и принята: первый контур ведущего и критик партии 19 (`knowledge/status/reports/critic-night19.md`, 21 из 21 пункта); после влива прогон 71 (duo 124, ui 189, catalog 40) без отказов, строк переходов 96, расхождений 0.

### Поправка ведущего проекта

- Строки кода по счётчику ведущего: `VoiceInput.cs` 56 → 103 (выше записано 55 → 103: «до» занижено на единицу); `MainWindow.Input.cs` 764 → 734; `MainWindow.cs` 1197 (задача не меняла); в основной ветке после трёх слияний (T111f8j, T111f3b4, T111f3b2) тесты вида — View 644 (635 — число копии до слияний).
- Об отличиях в разделе «Ход работы»: на ступени `Play` микрофон слушает только при `paused && countdownRemaining <= 0` (`UpdateVoice`), поэтому на `Countdown`, `Prepare`, `Playing` и в идущем показе голосовых команд не бывает — перечисленные там отличия на этих шагах на практике не возникают. Реальное отличие одно: голосовое «сначала» на итоговой карточке (шаг `Final`, микрофон слушает) прежде молчало, теперь строка `Final | Restart` → `AttemptRestart` повторяет попытку, как клавиша R и кнопка «Сначала». Внесено в «Отличия от сегодняшнего поведения» контракта; проверено критиком партии 19 независимо по коду.
