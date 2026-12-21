# Player: состояния хода танца (ступень Play) в таблице переходов

> Status: scenarios
> Parent: [trial-architecture.md](trial-architecture.md) (задача T111f3)

Ход танца (ожидание начальной позы, отсчёт, танец, пауза с меню и экранами ракурсов, итоги, показ записи) сегодня описан восемью полями-флагами фичи попытки, а ступень `Play` таблицы переходов содержит одну строку-мост (`Cancel` → `LegacyShake`). Этот контракт описывает, как те же состояния становятся именованными шагами ступени `Play` и какие строки таблицы их связывают. Поведение игры не меняется: каждое действие таблицы зовёт тот же код фичи попытки, что и сегодня.

Сценарии поведения — существующие, новых нет: [trial-dance-flow.md](trial-dance-flow.md) (S101–S107), [trial.md](trial.md) (S14, S20, S28), [trial-gesture-menu.md](trial-gesture-menu.md) (S103, S146, S148), [trial-layout-gesture.md](trial-layout-gesture.md) (S145–S149). Проект контракта составлен ведущим проекта 21.12.2026 по ночному заказу владельца (решения по умолчанию, показаны владельцу); к реализации — после разбора архитектурным критиком.

---

## Шаги ступени Play

Шаг — строка `FlowState.Step` при `Stage.Play`; в журнале состояние пишется как `Play.<шаг>`.

| Шаг | Что на экране | Сегодня описано полями |
|---|---|---|
| `WaitStartPose` | ожидание начальной позы (S104) | `startGate` |
| `Countdown` | отсчёт попытки 3–5 с (S14) | `countdownRemaining > 0`, `resumeCountdown == false` |
| `Prepare` | «Приготовиться» и отсчёт 3 с после паузы с откатом (S102) | `countdownRemaining > 0`, `resumeCountdown == true` |
| `Playing` | танец идёт | `paused == false`, остальные признаки ложны |
| `Paused` | трек на паузе, ничего не открыто (планшет паузы) | `paused`, меню и экраны закрыты |
| `PauseMenu` | меню паузы (S103) | `pauseMenuOpen` |
| `PauseCamera` | экран положений паузы (S146, S148) | вид: `PauseCameraOpen` |
| `PauseViews` | экран «Ракурсы эталона» паузы (S148) | вид: `PauseViewsOpen` |
| `Final` | итоги (T20, S28) | `finalShown` |
| `Preview` | показ записи (S106) | `previewMode` |

Пауза после позы остановки несёт отметку отката к началу позы (S102, сегодня `stopPoseRollback`) — это отдельное подсостояние паузы: к имени шага добавляется суффикс `.Stop` (`Paused.Stop`, `PauseMenu.Stop`, `PauseCamera.Stop`, `PauseViews.Stop`). Всего 14 шагов.

## Правило чтения шага по сегодняшним полям (линза, этап подключения)

Порядок проверки — сверху вниз, первая подошедшая строка даёт шаг:

| № | Условие | Шаг |
|---|---|---|
| 1 | `previewMode` | `Preview` |
| 2 | `finalShown` | `Final` |
| 3 | `startGate` | `WaitStartPose` |
| 4 | `countdownRemaining > 0` и `resumeCountdown` | `Prepare` |
| 5 | `countdownRemaining > 0` | `Countdown` |
| 6 | `!paused` | `Playing` |
| 7 | вид: экран «Ракурсы эталона» открыт | `PauseViews` |
| 8 | вид: экран положений открыт | `PauseCamera` |
| 9 | `pauseMenuOpen` | `PauseMenu` |
| 10 | иначе | `Paused` |

Для строк 7–10: `stopPoseRollback` даёт суффикс `.Stop`. На этапе, когда автомат станет источником истины (задача T111f3c), линза снимается: шаг читается у автомата, а поля становятся производными от шага.

## Команды и события ступени Play

Источники — по принципу SA1 родительского контракта: источники переводят сырой ввод в команду и больше ничего не решают.

| Команда | Откуда приходит |
|---|---|
| `Cancel` | покачивание (жест), голосовое «нет» |
| `Press` с целью `PlayPause` | кнопка «Плей/Пауза» нижней полосы, клавиша `Space` |
| `Resume` | кнопка «Продолжить» меню паузы, голосовое «продолжить» |
| `Restart` | кнопка «Сначала», клавиша `R`, голосовое «сначала» |
| `Retry` | кнопка «Старт» итогов, голосовое «старт» на итогах |
| `Start` | голосовое «старт» на паузе, кнопка «Попытка» |
| `ToTracks` | «К трекам» меню паузы и итогов, голосовое «к трекам» |
| `Press` с целями `PauseCamera`, `PauseViews`, `PauseCamera:<cNN>`, `PauseSecond:<n>`, `PauseViewsCount:<n>` | кнопки экранов ракурсов паузы |
| `Press` с целью `Camera:<cNN>` | голосовое «ракурс N» на паузе |
| `PageNext`, `PagePrev` | голосовые «дальше» и «назад» на экране положений, листание у края |
| `Confirm` | кивок (жест), голосовое «да» — на ступени Play строк нет |

События попытки — новые виды команд с единственным источником `Program` (источники ввода подать их не могут): `CountdownTick` (секундный тик отсчёта), `StartPoseHeld` (начальная поза удержана), `PlaybackEnded` (конец носителя: видео, музыка или движение), `StopPoseFired` (сработала поза остановки, с номером игрока в `TargetId`).

Кнопки: до задачи T111f5d2 (кнопки с объявленными командами) обработчики нажатий окна подают команды `Press` с источником `Pointer` через общий вход `UserInput`; после T111f5d2 то же делает `PointerInput` по объявлению на кнопке — таблица не меняется.

## Таблица переходов ступени Play

Запись `A → B`: действие `A`, допустимые исходы `B` (первый — ожидаемый, остальные — также допустимые; сверка состояния после действия допускает любой из перечисленных, в журнале пишется фактический). «—» — строки нет: команда на этом шаге ничего не делает. Суффикс `*` у шага паузы означает оба варианта — без суффикса и `.Stop`; исход сохраняет суффикс, если не сказано иное.

| Шаг | Команда | Действие | Исходы |
|---|---|---|---|
| `WaitStartPose` | `Restart` | `AttemptRestart` | `Countdown`, `WaitStartPose`, `Playing` |
| `WaitStartPose` | `Start` | `AttemptStart` | `Countdown`, `WaitStartPose` |
| `WaitStartPose` | `ToTracks` | `LeaveAttempt` | `PreGame.Menu` |
| `WaitStartPose` | `StartPoseHeld` | `CountdownRestart` | `Countdown` |
| `Countdown` | `Restart` | `AttemptRestart` | `Countdown`, `WaitStartPose` |
| `Countdown` | `ToTracks` | `LeaveAttempt` | `PreGame.Menu` |
| `Countdown` | `CountdownTick` | `CountdownTick` | `Countdown`, `Playing` |
| `Countdown` | `PlaybackEnded` | `AttemptFinish` | `Final` |
| `Prepare` | `Restart` | `AttemptRestart` | `Countdown`, `WaitStartPose` |
| `Prepare` | `ToTracks` | `LeaveAttempt` | `PreGame.Menu` |
| `Prepare` | `CountdownTick` | `CountdownTick` | `Prepare`, `Playing` |
| `Prepare` | `PlaybackEnded` | `AttemptFinish` | `Final` |
| `Playing` | `Press: PlayPause` | `AttemptPlayPause` | `PauseMenu` |
| `Playing` | `Restart` | `AttemptRestartFromZero` | `Playing` |
| `Playing` | `ToTracks` | `LeaveAttempt` | `PreGame.Menu` |
| `Playing` | `StopPoseFired` | `StopPosePause` | `PauseMenu.Stop` |
| `Playing` | `PlaybackEnded` | `AttemptFinish` | `Final` |
| `Paused*` | `Cancel` | `PauseResume` | `Playing`, `Prepare` |
| `Paused*` | `Press: PlayPause` | `AttemptPlayPause` | `Playing`, `Prepare` |
| `Paused*` | `Resume` | `PauseResume` | `Playing`, `Prepare` |
| `Paused*` | `Restart` | `AttemptRestart` | `Playing`, `Countdown`, `WaitStartPose` |
| `Paused*` | `Start` | `AttemptStart` | `Countdown`, `WaitStartPose` |
| `Paused*` | `ToTracks` | `LeaveAttempt` | `PreGame.Menu` |
| `Paused*` | `Press: PauseCamera` | `PauseCameraOpen` | `PauseCamera` (с тем же суффиксом) |
| `Paused*` | `Press: Camera:<cNN>` | `SwitchAngle` | тот же шаг, `PauseMenu` (тот же суффикс) |
| `PauseMenu*` | `Cancel` | `PauseResume` | `Playing`, `Prepare` |
| `PauseMenu*` | `Press: PlayPause` | `AttemptPlayPause` | `Playing`, `Prepare` |
| `PauseMenu*` | `Resume` | `PauseResume` | `Playing`, `Prepare` |
| `PauseMenu*` | `Restart` | `AttemptRestart` | `Playing`, `Countdown`, `WaitStartPose` |
| `PauseMenu*` | `Start` | `AttemptStart` | `Countdown`, `WaitStartPose` |
| `PauseMenu*` | `ToTracks` | `LeaveAttempt` | `PreGame.Menu` |
| `PauseMenu*` | `Press: PauseCamera` | `PauseCameraOpen` | `PauseCamera` (с тем же суффиксом) |
| `PauseMenu*` | `Press: Camera:<cNN>` | `SwitchAngle` | `PauseMenu` (тот же суффикс) |
| `PauseCamera*` | `Cancel` | `PauseCameraClose` | `PauseMenu` (тот же суффикс) |
| `PauseCamera*` | `Press: PlayPause` | `AttemptPlayPause` | `Playing`, `Prepare` |
| `PauseCamera*` | `Resume` | `PauseResume` | `Playing`, `Prepare` |
| `PauseCamera*` | `Restart` | `AttemptRestart` | `Playing`, `Countdown`, `WaitStartPose` |
| `PauseCamera*` | `Start` | `AttemptStart` | `Countdown`, `WaitStartPose` |
| `PauseCamera*` | `ToTracks` | `LeaveAttempt` | `PreGame.Menu` |
| `PauseCamera*` | `Press: PauseViews` | `PauseViewsOpen` | `PauseViews` (с тем же суффиксом) |
| `PauseCamera*` | `Press: PauseCamera:<cNN>` | `SwitchAngle` | `PauseMenu` (тот же суффикс) |
| `PauseCamera*` | `Press: PauseSecond:<n>`, `Press: PauseViewsCount:<n>` | `PauseSecondView`, `PauseViewsCount` | тот же шаг |
| `PauseCamera*` | `PageNext`, `PagePrev` | `PauseCameraPage` | тот же шаг |
| `PauseCamera*` | `Press: Camera:<cNN>` | `SwitchAngle` | `PauseMenu` (тот же суффикс) |
| `PauseViews*` | `Cancel` | `PauseViewsClose` | `PauseCamera` (тот же суффикс) |
| `PauseViews*` | `Press: PlayPause` | `AttemptPlayPause` | `Playing`, `Prepare` |
| `PauseViews*` | `Resume` | `PauseResume` | `Playing`, `Prepare` |
| `PauseViews*` | `Restart` | `AttemptRestart` | `Playing`, `Countdown`, `WaitStartPose` |
| `PauseViews*` | `Start` | `AttemptStart` | `Countdown`, `WaitStartPose` |
| `PauseViews*` | `ToTracks` | `LeaveAttempt` | `PreGame.Menu` |
| `Final` | `Retry` | `AttemptStart` | `Countdown`, `WaitStartPose` |
| `Final` | `Start` | `AttemptStart` | `Countdown`, `WaitStartPose` |
| `Final` | `ToTracks` | `LeaveFinal` | `PreGame.Menu` |
| `Final` | `Restart` | `AttemptRestart` | `Playing`, `Countdown`, `WaitStartPose` |
| `Final` | `Press: PlayPause` | `AttemptPlayPause` | `Playing`, `Final` |
| `Preview` | `PlaybackEnded` | `PreviewEnd` | `PreGame.PreviewDone` |
| `Preview` | `StopPoseFired` | `PreviewEnd` | `PreGame.PreviewDone` |
| `Preview` | `Press: StopPreview` | `PreviewEnd` | `PreGame.PreviewDone` |

Вход в ступень и выход из неё вне этих строк — программные переходы окна (загрузка записи, начало показа, возврат в начало), как сегодня; они пишутся в журнал отдельной записью (`NoteProgram`) и в этом контракте не таблицируются.

Уточнения к строкам:

- `PauseResume`: на шаге с суффиксом `.Stop` — продолжение с откатом к началу позы и отсчётом «Приготовиться» (исход `Prepare`); без суффикса — продолжение с места (исход `Playing`).
- `AttemptStart` (S14, T20): ожидание начальной позы включается, когда есть сенсорная сессия и задан режим входа через ожидание (`StartGateWanted`) — исход `WaitStartPose`; иначе полный отсчёт — `Countdown`.
- `AttemptRestart`: «Сначала» во время отсчёта перезапускает отсчёт (`Countdown`), при ожидании позы — остаётся в ожидании (`WaitStartPose`), из паузы и танца — пуск с нуля (`Playing`) или ожидание позы (`WaitStartPose`).
- `AttemptPlayPause` на `Final`: `Space` на итоге рестартует с нуля (T20); если носитель не на конце — продолжение под итоговой карточкой (`Final`).
- `SwitchAngle` голосом на паузе закрывает экран положений, если он был открыт (сегодня так делает смена ракурса).
- `PlaybackEnded` на шагах паузы и отсчёта переводит в `Final` тем же действием `AttemptFinish` (`FinishPlayback`); на `WaitStartPose` носитель стоит на нуле, события не бывает — строки нет.

## Действия

Имя действия — ключ, по которому окно (`FlowActions`) зовёт код. Все тела — существующие методы, новых решений о ходе танца нет.

| Действие | Что зовёт |
|---|---|
| `AttemptStart` | `AttemptFeature.StartAttempt()` |
| `AttemptRestart` | `AttemptFeature.RestartFromZero(viaStartGate: true)` |
| `AttemptRestartFromZero` | `AttemptFeature.RestartFromZero()` |
| `AttemptPlayPause` | `AttemptFeature.PlayOrResume()` |
| `PauseResume` | `AttemptFeature.ResumeFromPause()` |
| `PauseCameraOpen`, `PauseCameraClose` | `AttemptFeature.OpenPauseCameraScreens()`, `ClosePauseCameraScreens()` |
| `PauseViewsOpen`, `PauseViewsClose` | открытие и закрытие экрана «Ракурсы эталона» паузы (сегодня — у вида `GameChrome`; фича попытки получает две операции) |
| `SwitchAngle`, `PauseSecondView`, `PauseViewsCount`, `PauseCameraPage` | `ViewsFeature`: смена ракурса, второй ракурс, число ракурсов, страница экрана положений |
| `StopPosePause` | `AttemptFeature.FireStopPose(номер игрока)` |
| `AttemptFinish` | `AttemptFeature.FinishPlayback()` |
| `CountdownTick`, `CountdownRestart` | `AttemptFeature.CountdownTick()`, `RestartAttemptCountdown()` |
| `LeaveAttempt`, `LeaveFinal` | `RecordCardFeature.BackToLibrary()` (второе — после `HideFinalOverlay`) |
| `PreviewEnd` | `MediaFeature.EndPreview(…)` |

## Контракт (проект)

### Новое публичное API

- `PlaySteps` (ядро, `DanceLab.Core/Flow`): имена шагов и правило суффикса `.Stop`; `FlowState.Play(step)`.
- `CommandKind` дополняется видами-событиями: `CountdownTick`, `StartPoseHeld`, `PlaybackEnded`, `StopPoseFired`; `UserInput` принимает их только с источником `Program`.
- `FlowEdge` получает список допустимых исходов (кроме первого): сверка после действия допускает любой из них, журнал пишет фактический.
- `PlayerFlow`: строки ступени `Play` по таблице выше; строка-мост `LegacyShake` и корневой ключ с пустым шагом снимаются.
- `KeyboardInput` (переходник): `Space` → `Press: PlayPause`, `R` → `Restart`, источник `Keyboard`.

### Изменения существующего API

- `FlowCoordinator`: линза состояния на ступени `Play` возвращает именованный шаг по правилу выше; после действия сверяет фактический шаг с допустимыми исходами строки.
- `VoiceInput`: голосовые команды паузы и итогов («продолжить», «сначала», «старт», «к трекам», «ракурс N», «два ракурса», «один ракурс», «дальше», «назад» на экране положений) идут командами через общий вход; из `LegacyVoiceCommand` эти ветки удаляются. Голосовые «нет» и «назад» вне экрана положений остаются прежним маршрутом до решения владельца (заметка в задаче T111f2b2 родительского контракта).
- `GestureInput`: покачивание на ступени `Play` идёт командой `Cancel` в настоящие строки; из моста `LegacyShake` ветки удаляются.
- Обработчики нажатий окна (кнопки паузы и итогов, «Плей/Пауза», «Старт», «К трекам», «Остановить показ») подают `Press` с источником `Pointer`.
- Фича попытки подаёт события `CountdownTick`, `StartPoseHeld`, `PlaybackEnded`, `StopPoseFired` с источником `Program`.

### Этап, когда автомат становится источником истины (задача T111f3c)

- Фича попытки получает узкую поверхность хода: текущий шаг и переход `Go(step)`; каждое место, где сегодня пишутся поля-флаги, пишет шаг.
- Поля `paused`, `pauseMenuOpen`, `finalShown`, `previewMode`, `startGate`, `resumeCountdown`, `stopPoseRollback` становятся свойствами только для чтения, производными от шага; `countdownRemaining` остаётся счётчиком (данные), но значим только на `Countdown` и `Prepare`.
- `IGameChecks`: установщики `SetPaused`, `SetPreviewMode`, `SetCountdownRemaining` снимаются; водители проверок и снимков переводятся на `Jump(FlowState.Play(step))` (задача T111f5a2 родительского контракта).
- Линза на ступени `Play` снимается: координатор читает шаг у автомата.

### Интеграция

- Журнал: каждая строка таблицы — переход автомата; запись `flow` получает имена вида `Play.PauseMenu.Stop → Play.Prepare; Gesture; PauseResume`.
- Проверки: водители `ui`, `duo`, `catalog` проходят без строк `flow` с «окно осталось» — доказательство, что таблица и код согласованы на каждом шаге.

### Out of scope

- Кнопки с объявленными командами — T111f5d2; шаги экранов до игры — T111f4; программные переходы из карточки записи (загрузка записи поверх попытки) — записываются, но не таблицируются.
- Голосовые «нет» и «назад» как общая навигация — до решения владельца.
- Правила носителей (конец музыки, защита часов, второй носитель) — внутри действий, не в таблице.
- «Пауза планшета без меню» как отдельный экран: шаг `Paused` описывает состояние, новых экранов нет.

---

## Tasks

_(добавляется после разбора архитектурным критиком)_

- [ ] T111f3a Ядро: `PlaySteps`, события в `CommandKind`, допустимые исходы `FlowEdge`, таблица ступени `Play`, тесты ядра (полнота таблицы: у каждого шага ровно строки из контракта; все исходы — существующие шаги или экраны до игры).
- [ ] T111f3b Подключение окна: линза шага, регистрация действий, голос и жесты паузы и итогов — командами, `KeyboardInput`, кнопки — `Press` из обработчиков окна, события попытки; мост `LegacyShake` снят. Доказательство — прогоны `ui`, `duo`, `catalog` без расхождений.
- [ ] T111f3c Автомат — источник истины: фича пишет шаг, поля — производные, установщики `IGameChecks` заменены на `Jump`, линза снята. Доказательство — те же прогоны и полный прогон.
