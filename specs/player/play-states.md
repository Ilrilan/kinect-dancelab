# Player: состояния хода танца (ступень Play) в таблице переходов

> Status: done
> Parent: [architecture.md](architecture.md) (задача T111f3)

Ход танца (ожидание начальной позы, отсчёт, танец, пауза с меню и экранами ракурсов, итоги, показ записи) описан именованными шагами ступени `Play` таблицы переходов: шаг автомата является единственной правдой о ходе танца, а строки таблицы связывают шаги условиями и действиями по эффекту. Этот контракт задаёт шаги, признаки хода, команды и события, таблицу переходов и действия.

Сценарии поведения — существующие, новых нет: [dance-flow.md](dance-flow.md) (S101–S107), [player.md](player.md) (S14, S20, S28), [gesture-menu.md](gesture-menu.md) (S103, S146, S148), [layout-gesture.md](layout-gesture.md) (S145–S149), [voice-menu.md](voice-menu.md) (пауза и итоги голосом). Проект контракта составлен ведущим проекта 21.12.2026 по ночному заказу владельца (решения по умолчанию, показан владельцу) и переработан по разбору архитектурного критика того же дня (`knowledge/status/reports/arch-critic-play-states.md`, вердикт «переработать»): в редакции 2 закрыты путь событий попытки, полнота таблицы против кода и определение записи шага. Редакция 3 — по повторному разбору того же дня (`knowledge/status/reports/arch-critic-play-states-v2.md`, вердикт «принять с замечаниями»): писатель строки `flow` остаётся один — координатор, запись шага ограничена ступенью `Play`, задан режим клавиатурного переходника, добавлены исходы «носитель не открыт», уточнена строка `Preview | Start`. Редакция 4 — решения ведущего по умолчанию, показаны владельцу 21.12.2026: добавлены три строки, чтобы сохранить сегодняшнее поведение, — голосовой «ракурс N» и «два/один ракурс» на шаге `WaitStartPose` (микрофон слушает и во время ожидания позы) и отсчёт поверх показа (`Preview | CountdownTick`); действие `CountdownRestart` стало выходом из ожидания позы. Реализация идёт по ночному заказу владельца с решениями по умолчанию. Редакция 5 (24.12.2026): изменение автомата состояний ([architecture.md](architecture.md), T111f3; указания владельца 22.12.2026: фазы перехода, условия строк, идемпотентные действия): шаг автомата стал единственной правдой о ходе танца, признаки хода читаются из шага, у каждой строки таблицы ровно одна цель, выбор делают условия строк, действия названы по эффекту; клетки «тот же шаг» и цели «A или B» сняты. Реализация проверена двумя контурами, полный прогон 129 без отказов; статус `done`. Правка 29.12.2026 (T111f12): действие `Speed:` зовёт `SetSpeed(значение)` фичи карточки записи, значение скорости больше не хранит ползок отладочной панели ([architecture.md](architecture.md), раздел «Переходники»; спека изменения `values-owner-change.md` слита и удалена); поведение игрока не изменилось.

---

## Шаги ступени Play

Шаг — строка `FlowState.Step` при `Stage.Play`; в журнале состояние пишется как `Play.<шаг>`.

| Шаг | Что на экране | Признаки хода, которые читаются из шага |
|---|---|---|
| `WaitStartPose` | ожидание начальной позы (S104) | `StartGate`; `Paused` (носитель стоит) |
| `Countdown` | отсчёт попытки 3–5 с (S14) | `CountdownRemaining` больше 0; `Paused` |
| `Prepare` | «Приготовиться» и отсчёт 3 с после паузы с откатом (S102) | `ResumeCountdown`; `Paused` |
| `Playing` | танец идёт | все семь признаков ложны |
| `Paused` | трек на паузе, меню и экраны закрыты | `Paused` |
| `PauseMenu` | меню паузы (S103) | `PauseMenuOpen`; `Paused` |
| `PauseCamera` | экран положений паузы (S146, S148) | `PauseMenuOpen`; `Paused` |
| `PauseViews` | экран «Ракурсы эталона» паузы (S148) | `PauseMenuOpen`; `Paused` |
| `Final` | итоги (T20, S28) | `FinalShown`; `Paused` |
| `Preview` | показ записи (S106) | `PreviewMode` |

Пауза после позы остановки несёт отметку отката к началу позы (S102, сегодня `stopPoseRollback`) — это отдельное подсостояние паузы: к имени шага добавляется суффикс `.Stop` (`Paused.Stop`, `PauseMenu.Stop`, `PauseCamera.Stop`, `PauseViews.Stop`). Всего 14 шагов.

Шаг `Paused` (с суффиксом и без) — пауза трека с закрытыми меню и экранами. Из живого ввода он сегодня недостижим: любая пауза открывает меню (`TogglePlay`), конец трека даёт итоги, смена ракурса закрывает экраны в меню. В него приходят только водители проверок (`IGameChecks.StagePlay`) и промежуточное состояние внутри `StartAttempt` (носитель на паузе до отсчёта). Строки из него заведены, чтобы прогоны проверок через него шли по таблице, а не мимо неё.

Состояния вида, шагом не являющиеся (страница экрана положений и раскрытый ряд второго ракурса), меняются строками, цель которых тот же шаг (действие меняет только вид), и в шаг не входят.

## Признаки хода читаются из шага

Шаг автомата является единственной правдой о ходе танца: семь признаков хода нигде не хранятся и никем не пишутся, а выводятся из имени шага чистыми предикатами ядра (`PlaySteps`, `src/DanceLab.Core/Flow/PlaySteps.cs`). Прежнее правило «шаг по полям-флагам» (`PlayLens.StepOf(PlayFlags)`), запись признаков из фичи и сверка «шаг автомата = линза(поля)» с окончанием строки `flow` «; флаги разошлись» сняты 24.12.2026 (этап C изменения автомата): сверке нечему расходиться.

| Предикат `PlaySteps` | Истина для |
|---|---|
| `IsPlayStep(name)` | имени из 14 шагов ступени `Play` |
| `IsPauseStep(name)` | имён четырёх пауз (`Paused`, `PauseMenu`, `PauseCamera`, `PauseViews`), с суффиксом `.Stop` и без |
| `HasStopSuffix(name)` | имени с суффиксом `.Stop` |
| `CarrierHalted(name)` | шагов, где носитель стоит: всякий шаг ступени `Play`, кроме `Playing` и `Preview` (в показе носитель стоит или идёт по данным попытки, не по шагу) |
| `IsPreview(name)` | шага `Preview` (показ записи, S106) |
| `IsFinal(name)` | шага `Final` (итоги, T20, S28) |
| `IsWaitingStartPose(name)` | шага `WaitStartPose` (ожидание начальной позы, S104) |
| `IsPrepare(name)` | шага `Prepare` («Приготовиться» с отсчётом после отката, S102) |
| `IsMenuLayer(name)` | слоя меню паузы: `PauseMenu`, `PauseCamera`, `PauseViews`, с суффиксом `.Stop` и без |

Пустое и чужое имя для всех предикатов даёт ложь. Помощники `WithStop(name)` (имя паузы с суффиксом `.Stop`) и `BaseOf(name)` (имя без суффикса) не проверяют, а строят имя; `State(name)` даёт состояние ступени `Play` с шагом `name`.

Семь признаков фичи попытки (`AttemptFlags`, `tools/player/Attempt/AttemptFlags.cs`) только читаются:

| Признак | Как выводится |
|---|---|
| `PreviewMode` | `PlaySteps.IsPreview(шаг)` |
| `FinalShown` | `PlaySteps.IsFinal(шаг)` |
| `StartGate` | `PlaySteps.IsWaitingStartPose(шаг)` |
| `ResumeCountdown` | `PlaySteps.IsPrepare(шаг)` |
| `StopPoseRollback` | `PlaySteps.HasStopSuffix(шаг)` |
| `PauseMenuOpen` | `PlaySteps.IsMenuLayer(шаг)` |
| `Paused` | на ступени `Play` вне показа: `PlaySteps.CarrierHalted(шаг)` (носитель стоит на шагах ожидания, отсчёта, паузы, меню и итога); в показе и вне ступени `Play`: данные носителя «стоит или идёт» (`CarrierState.Halted`) |

Вне ступени `Play` шаг пуст, и шесть признаков из шага ложны. Данные, не сводимые к шагу, остаются данными: счётчик отсчёта `PlayState.CountdownRemaining` (значим только на `Countdown` и `Prepare`), длительность итога, время последнего игрока, живая поза и часы позы остановки (`PlayState`), состояние носителя (`CarrierState`: открыт, на конце, музыка кончилась, стоит или идёт). На ступени `Play` носитель приводится в соответствие шагу одной идемпотентной операцией `IAttemptActions.ApplyStepToCarrier`: её зовут действия строк и программные события (носитель открылся, сменился ракурс).

## Команды и события ступени Play

Источники — по принципу SA1 родительского контракта: источники переводят сырой ввод в команду и больше ничего не решают.

| Команда | Откуда приходит |
|---|---|
| `Cancel` | покачивание (жест), голосовое «нет» |
| `Press` с целью `PlayPause` | кнопка «Плей/Пауза» нижней полосы, клавиша `Space` |
| `Resume` | кнопка «Продолжить» меню паузы, голосовое «продолжить» |
| `Restart` | кнопка «Сначала» нижней полосы и меню паузы, клавиша `R`, голосовое «сначала» (на паузе) |
| `Retry` | кнопка «Старт» итоговой карточки |
| `Start` | кнопка «Старт» нижней полосы, голосовое «старт» (на паузе и на итогах) |
| `ToTracks` | «К трекам» шапки (на любом шаге ступени), меню паузы и итоговой карточки, голосовое «к трекам» |
| `Press` с целью `PauseCameraScreen` | кнопка ракурса «◉» нижней полосы, «Ракурс» меню паузы |
| `Press` с целью `PauseViewsScreen` | «Ракурсы ›» экрана положений |
| `Press` с целью `PauseSecondRow` | «Второй ›» экрана «Ракурсы эталона» |
| `Press` с целью `PauseMainRow` | «Основной ›» ряда второго ракурса |
| `Press` с целями `PauseCamera:<cNN>`, `PauseSecond:<n>` | положение в основном ряду и в ряду второго ракурса |
| `Press` с целями `PauseViewsCount:<n>` | «Один ракурс»/«Два ракурса», голосовые «один ракурс»/«два ракурса» |
| `Press` с целью `Camera:<cNN>` | голосовое «ракурс N» на паузе |
| `Press` с целями `PauseScreensClose`, `PauseViewsClose` | щелчок по затемнению экрана положений и экрана «Ракурсы эталона» |
| `Press` с целью `StopPreview` | кнопка «Остановить показ» |
| `PageNext`, `PagePrev` | голосовые «дальше» и «назад» на экране положений, листание у края |
| `Confirm` | кивок (жест), голосовое «да» — на ступени Play строк нет |

В игровом оформлении нижняя полоса (`PlayPause`, `Restart`, `Start`, `PauseCameraScreen`) видна, когда меню паузы не запрошено и итоги не показаны (`GameChrome.UpdateBottomVisibility`): на `WaitStartPose`, `Countdown`, `Prepare`, `Playing`, `Preview` и `Paused` с суффиксом и без. На `PauseMenu`, `PauseCamera`, `PauseViews` и `Final` этих кнопок на экране нет; те же команды туда приходят с клавиатуры и голосом.

События попытки — новые виды команд с единственным источником `Program`: `CountdownTick` (секундный тик отсчёта), `StartPoseHeld` (начальная поза удержана), `PlaybackEnded` (конец носителя: видео, музыка или движение), `StopPoseFired` (сработала поза остановки, с номером игрока в `TargetId`), `PauseScreensClosed` (окно закрыло экраны паузы само: отказ носителя, смена оформления). Источники ввода (`GestureInput`, `VoiceInput`, `PointerInput`, `KeyboardInput`) подать их не могут: `UserInput` принимает виды-события только с источником `Program`.

Путь события: фича попытки не знает переходников ввода (принцип 1 родительского контракта, К7: от `FlowCoordinator` и источников ввода фичи не зависят). Она подаёт событие через поверхность `IAttemptFlow`, объявленную в файле фичи и переданную окном (образец — `IAttemptActions`); реализация окна ставит источник `Program` и подаёт команду в общий вход. Фича держит состояние событий (секунды отсчёта, удержание позы, сработавший игрок), автомат — только маршрут.

Кнопки: до задачи T111f5d2 обработчики нажатий окна подают команды через общий вход `UserInput`: кнопки с видовым смыслом — своим видом команды (`Resume`, `Restart`, `Start`, `Retry`, `ToTracks`), остальные — `Press` с целью; жест по кнопке-цели зовёт тот же обработчик. После T111f5d2 то же делает `PointerInput` по объявлению на кнопке; таблица не меняется.

Внутренние переходы экранов ракурсов паузы («Ракурсы ›», «Второй ›», «Основной ›», щелчок по затемнению) сегодня меняют экран внутри `GameChrome` напрямую. По этому контракту вид только поднимает событие, окно подаёт команду, экран меняет действие через операцию фичи попытки: иначе шаг и экран разойдутся, когда автомат станет источником истины.

## Таблица переходов ступени Play

Строка шага задаётся клетками: вид команды и, у `Press`, цель. Клетка состоит из упорядоченных вариантов «условие, действие, цель»; применяется первый вариант с истинным условием. Безусловный вариант (в таблице «без условия») стоит последним; клетка из одних условных вариантов при ложных всех условиях даёт строку отказа (S5 изменения автомата, [architecture.md](architecture.md)): состояние не меняется и действие не исполняется. У каждой строки ровно одна цель: клеток «тот же шаг» и целей «A или B» нет. Строки шагов паузы (`Paused`, `PauseMenu`, `PauseCamera`, `PauseViews`) заданы одним описанием на оба варианта суффикса: цель с `*` значит тот же шаг с тем же суффиксом, что у прежнего шага.

Условия строк называют имена из `PlayGuards` (единый источник, `src/DanceLab.Core/Flow/PlayGuards.cs`); окно регистрирует проверки по тем же именам в `FlowGuards` (`RegisterFlowGuards`, `tools/player/MainWindow.Input.cs`). Условие читает данные и прежний шаг, ничего не меняет.

| Условие | Что проверяет |
|---|---|
| `GateWanted` | нужна начальная поза: ожидание включено, когда есть сенсорная сессия или её суррогат (S104, T109n) |
| `CountdownRunning` | таймер отсчёта попытки идёт (T109m5) |
| `CountdownNotLastTick` | после тика отсчёт ещё не нулевой: остаток больше 1 (S14) |
| `CarrierOpen` | носитель открыт (данные носителя) |
| `CarrierClosed` | носитель не открыт |
| `CarrierAtEnd` | носитель на конце файла |
| `MusicEnded` | музыка кончилась, идёт хвост (S4, T98c) |
| `CarrierMoving` | носитель идёт (не на паузе); имеет смысл только под итоговой карточкой, где шаг не говорит о носителе |
| `Rollback` | прежний шаг несёт суффикс `.Stop` (S102): чистый предикат `PlaySteps.HasStopSuffix` |
| `GameUi` | окно в игровом оформлении: экраны ракурсов паузы существуют только в игре (S148) |
| `CameraScreensOnPlay` | игровое оформление, ступень `Play` и носитель открыт (S103, T109le3) |
| `AngleAvailable` | ракурс из команды доступен для текущей записи: есть файл другого ракурса, запись без видео или выбран текущий ракурс (S13, S55) |

Клетки-выбор, общие для нескольких шагов (в таблице строк названы по имени):

| Клетка | Команда | Варианты по порядку: условие, действие, цель |
|---|---|---|
| «Сначала» | `Restart` | `GateWanted`: `RestartHeld` → `WaitStartPose`; `CountdownRunning`: `RestartCountdown` → `Countdown`; без условия: `Restart` → `Playing` |
| «Старт» | `Start`, на итогах также `Retry` | `GateWanted`: `StartHeld` → `WaitStartPose`; без условия: `Start` → `Countdown` |
| «Плей/пауза» на танце | `Press` с целью `PlayPause` | `CarrierOpen`: `Pause` → `PauseMenu`; иначе отказ, ничего не меняется |
| «Плей/пауза» под итоговой карточкой | `Press` с целью `PlayPause` | `CarrierMoving`: `Pause` → `Final`; `CarrierAtEnd`: `RestartFromEnd` → `Playing`; `CarrierOpen`: `Resume` → `Final` |
| «Продолжение с паузы» | `Cancel`, `Press` с целью `PlayPause`, `Resume` | `Rollback`: `ResumeWithRollback` → `Prepare`; `MusicEnded`: `ResumeTail` → `Playing`; `CarrierAtEnd`: `RestartFromEnd` → `Playing`; `CarrierOpen`: `Resume` → `Playing` |
| «Тик „Приготовиться“» | `CountdownTick` | `CountdownNotLastTick`: `CountdownTickStep` → `Prepare`; `CarrierClosed`: `PrepareEndHalted` → `Paused`; `MusicEnded`: `PrepareEndTail` → `Playing`; `CarrierAtEnd`: `PrepareEndRestart` → `Playing`; без условия: `PrepareEnd` → `Playing` |
| «Поза остановки» | `StopPoseFired` | `CarrierOpen`: `PauseByStopPose` → `PauseMenu` с суффиксом `.Stop` |
| «Экран положений» на танце | `Press` с целью `PauseCameraScreen` | `CameraScreensOnPlay`: `PauseAndOpenPauseCamera` → `PauseCamera` |
| «Ракурс» на экранах паузы | `Press` с целью `Camera:<cNN>` | `AngleAvailable`: `SwitchAngle` → `PauseMenu*`; без условия: `SwitchAngle` → прежний экран (`PauseCamera*` или `PauseViews*`) |

Строки шагов, 81 клетка: `WaitStartPose` 6, `Countdown` 5, `Prepare` 5, `Playing` 7, `Final` 5, `Preview` 8, `Paused` 9, `PauseMenu` 9, `PauseCamera` 16, `PauseViews` 11.

| Шаг | Команда | Условие | Действие | Куда |
|---|---|---|---|---|
| `WaitStartPose` | клетка «Сначала» (`Restart`) | | | |
| `WaitStartPose` | клетка «Старт» (`Start`) | | | |
| `WaitStartPose` | `ToTracks` | без условия | `LeaveAttempt` | `PreGame.Menu` |
| `WaitStartPose` | `StartPoseHeld` | без условия | `CountdownRestart` | `Countdown` |
| `WaitStartPose` | `Press` `Camera:<cNN>` | без условия | `SwitchAngle` | `WaitStartPose` |
| `WaitStartPose` | `Press` `PauseViewsCount:<n>` | без условия | `PauseViewsCount` | `WaitStartPose` |
| `WaitStartPose` | `Press` `Speed:<значение>` | без условия | `Speed:` | `WaitStartPose` |
| `Countdown` | клетка «Сначала» (`Restart`) | | | |
| `Countdown` | клетка «Старт» (`Start`) | | | |
| `Countdown` | `ToTracks` | без условия | `LeaveAttempt` | `PreGame.Menu` |
| `Countdown` | `CountdownTick` | `CountdownNotLastTick` | `CountdownTickStep` | `Countdown` |
| `Countdown` | `CountdownTick` | без условия | `CountdownEnd` | `Playing` |
| `Countdown` | `PlaybackEnded` | без условия | `AttemptFinish` | `Final` |
| `Countdown` | `Press` `Speed:<значение>` | без условия | `Speed:` | `Countdown` |
| `Prepare` | клетка «Сначала» (`Restart`) | | | |
| `Prepare` | клетка «Старт» (`Start`) | | | |
| `Prepare` | `ToTracks` | без условия | `LeaveAttempt` | `PreGame.Menu` |
| `Prepare` | клетка «Тик „Приготовиться“» (`CountdownTick`) | | | |
| `Prepare` | `PlaybackEnded` | без условия | `AttemptFinish` | `Final` |
| `Playing` | клетка «Плей/пауза» на танце | | | |
| `Playing` | клетка «Сначала» (`Restart`) | | | |
| `Playing` | клетка «Старт» (`Start`) | | | |
| `Playing` | клетка «Экран положений» на танце | | | |
| `Playing` | `ToTracks` | без условия | `LeaveAttempt` | `PreGame.Menu` |
| `Playing` | клетка «Поза остановки» | | | |
| `Playing` | `PlaybackEnded` | без условия | `AttemptFinish` | `Final` |
| `Playing` | `Press` `Speed:<значение>` | без условия | `Speed:` | `Playing` |
| `Final` | клетка «Старт» (`Retry`) | | | |
| `Final` | клетка «Старт» (`Start`) | | | |
| `Final` | `ToTracks` | без условия | `LeaveFinal` | `PreGame.Menu` |
| `Final` | клетка «Сначала» (`Restart`) | | | |
| `Final` | клетка «Плей/пауза» под итоговой карточкой | | | |
| `Preview` | `PlaybackEnded` | без условия | `PreviewEndByCarrier` | `PreGame.PreviewDone` |
| `Preview` | `StopPoseFired` | без условия | `PreviewEndByPose` | `PreGame.PreviewDone` |
| `Preview` | `Press` `StopPreview` | без условия | `PreviewEnd` | `PreGame.PreviewDone` |
| `Preview` | `ToTracks` | без условия | `LeaveAttempt` | `PreGame.Menu` |
| `Preview` | `Start` | `GateWanted` | `StartHeld` | `Preview` |
| `Preview` | `Start` | без условия | `Start` | `Preview` |
| `Preview` | `CountdownTick` | `CountdownNotLastTick` | `CountdownTickStep` | `Preview` |
| `Preview` | `CountdownTick` | без условия | `PreviewCountdownEnd` | `Preview` |
| `Preview` | `Press` `Speed:<значение>` | без условия | `Speed:` | `Preview` |
| `Paused` | `Cancel` | клетка «Продолжение с паузы» | | |
| `Paused` | `Press` `PlayPause` | клетка «Продолжение с паузы» | | |
| `Paused` | `Resume` | клетка «Продолжение с паузы» | | |
| `Paused` | клетка «Сначала» (`Restart`) | | | |
| `Paused` | клетка «Старт» (`Start`) | | | |
| `Paused` | `Press` `PauseCameraScreen` | `GameUi` | `PauseCameraOpen` | `PauseCamera*` |
| `Paused` | `Press` `Camera:<cNN>` | без условия | `SwitchAngle` | `Paused*` |
| `Paused` | `Press` `PauseViewsCount:<n>` | без условия | `PauseViewsCount` | `Paused*` |
| `Paused` | `ToTracks` | без условия | `LeaveAttempt` | `PreGame.Menu` |
| `PauseMenu` | `Cancel` | клетка «Продолжение с паузы» | | |
| `PauseMenu` | `Press` `PlayPause` | клетка «Продолжение с паузы» | | |
| `PauseMenu` | `Resume` | клетка «Продолжение с паузы» | | |
| `PauseMenu` | клетка «Сначала» (`Restart`) | | | |
| `PauseMenu` | клетка «Старт» (`Start`) | | | |
| `PauseMenu` | `Press` `PauseCameraScreen` | `GameUi` | `PauseCameraOpen` | `PauseCamera*` |
| `PauseMenu` | `Press` `PauseViewsCount:<n>` | без условия | `PauseViewsCount` | `PauseMenu*` |
| `PauseMenu` | `Press` `Camera:<cNN>` | без условия | `SwitchAngle` | `PauseMenu*` |
| `PauseMenu` | `ToTracks` | без условия | `LeaveAttempt` | `PreGame.Menu` |
| `PauseCamera` | `Cancel` | без условия | `PauseCameraClose` | `PauseMenu*` |
| `PauseCamera` | `PauseScreensClosed` | без условия | `PauseCameraClose` | `PauseMenu*` |
| `PauseCamera` | `Press` `PlayPause` | клетка «Продолжение с паузы» | | |
| `PauseCamera` | `Resume` | клетка «Продолжение с паузы» | | |
| `PauseCamera` | клетка «Сначала» (`Restart`) | | | |
| `PauseCamera` | клетка «Старт» (`Start`) | | | |
| `PauseCamera` | `Press` `PauseViewsScreen` | без условия | `PauseViewsOpen` | `PauseViews*` |
| `PauseCamera` | `Press` `PauseMainRow` | без условия | `PauseMainRow` | `PauseCamera*` |
| `PauseCamera` | `Press` `PauseCamera:<cNN>` | клетка «Ракурс» на экранах паузы | | |
| `PauseCamera` | `Press` `PauseSecond:<n>` | без условия | `PauseSecondView` | `PauseCamera*` |
| `PauseCamera` | `Press` `PauseViewsCount:<n>` | без условия | `PauseViewsCount` | `PauseCamera*` |
| `PauseCamera` | `Press` `PauseScreensClose` | без условия | `PauseCameraClose` | `PauseMenu*` |
| `PauseCamera` | `Press` `Camera:<cNN>` | клетка «Ракурс» на экранах паузы | | |
| `PauseCamera` | `PageNext` | без условия | `PauseCameraPage` | `PauseCamera*` |
| `PauseCamera` | `PagePrev` | без условия | `PauseCameraPage` | `PauseCamera*` |
| `PauseCamera` | `ToTracks` | без условия | `LeaveAttempt` | `PreGame.Menu` |
| `PauseViews` | `Cancel` | без условия | `PauseViewsClose` | `PauseCamera*` |
| `PauseViews` | `PauseScreensClosed` | без условия | `PauseCameraClose` | `PauseMenu*` |
| `PauseViews` | `Press` `PlayPause` | клетка «Продолжение с паузы» | | |
| `PauseViews` | `Resume` | клетка «Продолжение с паузы» | | |
| `PauseViews` | клетка «Сначала» (`Restart`) | | | |
| `PauseViews` | клетка «Старт» (`Start`) | | | |
| `PauseViews` | `Press` `PauseViewsCount:<n>` | без условия | `PauseViewsCount` | `PauseViews*` |
| `PauseViews` | `Press` `PauseSecondRow` | без условия | `PauseSecondRowOpen` | `PauseCamera*` |
| `PauseViews` | `Press` `PauseViewsClose` | без условия | `PauseViewsClose` | `PauseCamera*` |
| `PauseViews` | `Press` `Camera:<cNN>` | клетка «Ракурс» на экранах паузы | | |
| `PauseViews` | `ToTracks` | без условия | `LeaveAttempt` | `PreGame.Menu` |

Пояснения к отдельным строкам: «Старт» в показе (с сенсором показ стоит и ждёт начальную позу, без сенсора идёт отсчёт поверх показа, S104, S106); отсчёт поверх показа тикает без смены шага (редакция 4); голосовой «ракурс N» и «два или один ракурс» в ожидании начальной позы слушаются (редакция 4); на шаге `Final` строки `PlaybackEnded` нет: повторный сигнал конца носителя на итогах ничего не делает (правило идемпотентности); событие `PauseScreensClosed` (окно закрыло экраны паузы само: отказ носителя, смена оформления) ведёт с шагов экранов действием `PauseCameraClose` в меню паузы.

## Действия

Имя действия это ключ, по которому координатор (`FlowActions`) зовёт код окна. Действия названы по эффекту, а не по кнопке. Тело действия не читает признаки хода, чтобы выбрать ветку, и не пишет шаг: какой эффект наступит, решает строка таблицы; ветка по данным, не сводимым к шагу (носитель открыт, на конце, идёт ли отсчёт), делается вариантами строки с условиями. Повтор действия в состоянии после перехода либо отбрасывается условием, либо ничего не меняет. Прежние имена `AttemptStart`, `AttemptRestart`, `AttemptPlayPause`, `PauseResume` и `StopPosePause` сняты.

Все действия ступени `Play` зарегистрированы в `RegisterFlowActions` (`tools/player/MainWindow.Input.cs`). Третий аргумент регистрации (`FlowActions.Register(action, handler, reason = null)`) задаёт причину журнала для смен не от ввода (часы, поза остановки, конец носителя): её ставит координатор до смены шага, тела действий причин не пишут.

| Группа | Действие | Что зовёт | Причина журнала |
|---|---|---|---|
| Пуск и рестарт | `Start` | `AttemptFeature.Start()` | |
| | `StartHeld` | `AttemptFeature.StartHeld(<прежний шаг>)` | |
| | `Restart` | `AttemptFeature.Restart(<прежний шаг>)` | |
| | `RestartHeld` | `AttemptFeature.RestartHeld(<прежний шаг>)` | |
| | `RestartCountdown` | `AttemptFeature.RestartCountdown(<прежний шаг>)` | |
| | `RestartFromEnd` | `AttemptFeature.RestartFromEnd(<прежний шаг>)` через `ResumeRow` | |
| Отсчёт | `CountdownTickStep` | `AttemptFeature.CountdownTickStep()` | |
| | `CountdownEnd` | `AttemptFeature.CountdownEnd(<прежний шаг>)` | часы: отсчёт |
| | `CountdownRestart` | `AttemptFeature.CountdownRestart()`: выход из ожидания позы (снятие ожидания, скрытие подсказки, сброс удержания, пуск полного отсчёта) | |
| | `PrepareEnd` | `AttemptFeature.PrepareEnd()` | часы: отсчёт |
| | `PrepareEndTail` | `AttemptFeature.PrepareEndTail()` | часы: отсчёт |
| | `PrepareEndRestart` | `AttemptFeature.PrepareEndRestart(<прежний шаг>)` | часы: отсчёт |
| | `PrepareEndHalted` | `AttemptFeature.PrepareEndHalted()` | часы: отсчёт |
| Пауза и продолжение | `Pause` | `AttemptFeature.Pause()` | |
| | `PauseByStopPose` | `AttemptFeature.PauseByStopPose(<номер игрока>)` | поза остановки танца |
| | `Resume` | `AttemptFeature.Resume()` через `ResumeRow` | |
| | `ResumeTail` | `AttemptFeature.ResumeTail()` через `ResumeRow` | |
| | `ResumeWithRollback` | `AttemptFeature.ResumeWithRollback()` через `ResumeRow` | |
| Показ | `PreviewCountdownEnd` | `AttemptFeature.PreviewCountdownEnd()`: конец отсчёта поверх показа | часы: отсчёт |
| | `PreviewEnd` | `StopPreviewByButton()` | |
| | `PreviewEndByCarrier` | `AttemptFeature.PreviewEndByCarrier()` | конец трека |
| | `PreviewEndByPose` | `AttemptFeature.PreviewEndByPose()` | поза остановки танца |
| Конец носителя | `AttemptFinish` | `AttemptFeature.AttemptFinish()` | конец трека |
| Экраны ракурсов паузы | `PauseCameraOpen` | `AttemptFeature.PauseCameraOpen()` | |
| | `PauseAndOpenPauseCamera` | `AttemptFeature.PauseAndOpenPauseCamera()` | |
| | `PauseCameraClose` | `AttemptFeature.PauseCameraClose()` через `CancelRow` | |
| | `PauseViewsOpen` | `AttemptFeature.OpenPauseViewsScreen()` | |
| | `PauseViewsClose` | `AttemptFeature.ClosePauseViewsToCamera()` через `CancelRow` | |
| | `PauseSecondRowOpen` | `AttemptFeature.OpenPauseSecondRow()` | |
| | `PauseMainRow` | `AttemptFeature.OpenPauseMainRow()` | |
| | `PauseCameraPage` | `AttemptFeature.TurnPauseCameraPage(+1 для PageNext, -1 для PagePrev)` | |
| Ракурс | `SwitchAngle` | `SwitchAngle(<аргумент цели после двоеточия>)` | |
| | `PauseSecondView` | `PickSecondView(<номер>)`, затем `RefreshPauseCameraScreens()` | |
| | `PauseViewsCount` | `SetViewsCount(<номер>)`, затем `RefreshPauseCameraScreens()` | |
| Скорость | `Speed:` | зовёт `SetSpeed(значение)` фичи карточки записи (`RecordCardSpeed`, T111f12): округление до 0,1, зажим 0,2 … 2,0, при равном текущему значению метод ничего не делает; значение хранится в состоянии носителей, ползок скорости отладочной панели остаётся входом и показом (T111f11b, T111f12) | |
| Выход | `LeaveAttempt` | `BackToLibrary()` | |
| | `LeaveFinal` | `FinalToTracks()`: снятие карточки итогов и выход без записи шага | |

В показе клетки «Старт» и отсчёт поверх показа зовут те же `AttemptFeature.Start()`, `AttemptFeature.StartHeld` и `AttemptFeature.CountdownTickStep()`. «Прежний шаг» это `FlowStep.From.Name`: аргумент действий рестарта для диагностики. `ResumeRow` и `CancelRow` держат прежний порядок ответа головой на «нет»: сначала «нет» экрана-вопроса (ответ обрабатывает `AnswerHead(false)`), потом действие строки.

## Контракт

Контракт подтверждён владельцем 22.12.2026 в составе изменения автомата состояний (дословно: «Контракт посмотрел , выглядит нормальным. Можешь брать в очередь на реализацию и делать, перевозить на него все»), реализован 21-24.12.2026 (задачи T111f3a-T111f3d и этапы A, B, C изменения автомата, [architecture.md](architecture.md)) и проверен двумя контурами. Полный прогон 129 на итоговом коде: Core 597, View 899, Capture 57, Voice 10; шесть сценариев с окном и две записи владельца без отказов.

### Ядро (`DanceLab.Core/Flow`)

- `PlaySteps`: имена десяти шагов, суффикс `.Stop` (`StopSuffix`), список всех 14 имён, предикаты (раздел «Признаки хода читаются из шага»), `State(name)` даёт `FlowState.Play(step)`.
- `Targets`: единый список имён целей нажатия (принцип 7 родительского контракта): `PlayPause`, `PauseCameraScreen`, `PauseViewsScreen`, `PauseSecondRow`, `PauseMainRow`, `PauseScreensClose`, `PauseViewsClose`, `StopPreview`; префиксы составных целей `PauseCamera:`, `PauseSecond:`, `PauseViewsCount:`, `Camera:` (вид `имя:аргумент`); `AfterColon(step)` и `Number(step)` достают аргумент.
- `PlayGuards`: двенадцать имён условий строк (таблица в разделе «Таблица переходов»).
- `CommandKind` дополнен видами-событиями `CountdownTick`, `StartPoseHeld`, `PlaybackEnded`, `StopPoseFired`, `PauseScreensClosed`; `UserInput` принимает их только с источником `Program`.
- `FlowEdge(Guard, To, Action)`: условие (имя из `PlayGuards` или `null`), ровно одна цель, действие. На каждый ключ таблицы идёт упорядоченный список вариантов; применяется первый с истинным условием; безусловный вариант последний. Клетка из одних условных вариантов при ложных всех условиях даёт строку отказа.
- Составные цели в таблице: строка задаётся ключом с префиксом `имя:`; машина ищет точный ключ, затем (для `Press`) ключ по префиксу до последнего двоеточия включительно (`FlowMachine.Rows`); действие получает полный `TargetId`. Цели без двоеточия работают как раньше.
- `FlowMachine`: `Rows(command)` (варианты строк; пусто, значит строки нет), `Find(command, pass)` (первый вариант с истинным условием; состояние не меняет), `Jump(state)` (единственная запись состояния: смена по строке, программный переход, съёмки, водители проверок). Прежних `Send`, `AlsoTo`, составных целей и клеток «тот же шаг» в ядре нет.
- `PlayerFlow`: строки ступени `Play` по таблице выше, по одному описанию на оба варианта суффикса у шагов паузы (части `PlayerFlow.PlayStart.cs`, `PlayerFlow.PlayPause.cs`, `PlayerFlow.PlayScreens.cs`, помощники клеток `PlayerFlow.Play.cs`); строк-мостов на ступени `Play` нет (мост `LegacyShake` и корневой ключ с пустым шагом сняты задачей T111f3b0). Сборка таблицы проверяет порядок вариантов (условный вариант после безусловного: ошибка) и токены целей (пустой или неизвестный токен: ошибка сборки таблицы).

### Окно (`tools/player`)

- Реестры и координатор: `FlowActions.Register(action, handler, reason = null)`, `ReasonOf(action)`, `Execute(step)`, `IsRegistered(action)`; `FlowGuards.Register(guard, condition)`, `Pass(step)`, `IsRegistered(guard)`; `FlowCoordinator(machine, actions, guards, journal, readState)` с членами `Handle` (фазы перехода и очередь) и `NoteProgram(from, to, причина)`. Фазы перехода описаны в родительском контракте ([architecture.md](architecture.md), «Переходники: один вход команд»).
- `IAttemptFlow`: внутренний интерфейс, объявленный в файле фичи попытки рядом с `IAttemptActions`; реализует окно (`AttemptFlow`) и передаёт фиче в конструкторе.

| Член | Что делает |
|---|---|
| `void Emit(CommandKind kind, string targetId)` | подаёт событие попытки в общий вход с источником `Program` |
| `string Step { get; }` | текущий шаг ступени `Play` у автомата (имя без `Play.`); вне ступени `Play` пустая строка |

- Фича поля шага не держит: шаг хранит только автомат. Программные пути пишут шаг двумя способами, и оба через автомат: путь, которому нужно выбрать шаг по условию и данным, подаёт строку таблицы событием (источник `Program`); путь, который всегда ведёт в один известный шаг, зовёт `NoteProgram(from, to, причина)` (программный переход пишет автомату той же записью `Jump` и строку `flow`). Прежние `AttemptFeature.StepTo`, `StepByFlags`, `Outcome` и `IAttemptFlow.Jump` сняты.
- Методы `IAttemptActions`, которые зовутся и вне ступени `Play` (`ResetForNewRecord`, `Hold`, `HoldAtZero`, `ResumeOrHold`, `PreviewEnded`, вход `BeginPreview`), вне ступени пишут только данные носителя: пауза носителя в библиотеке и на экранах показа не шаг хода танца. На ступени `Play` носитель приводится в соответствие шагу одной идемпотентной операцией `ApplyStepToCarrier` (действия строк и программные события: носитель открылся, сменился ракурс).
- `IGameChecks` (водители проверок и снимков): `StagePlay(step)` ставит шаг попытке, а на ступени `Play` пишет тот же шаг автомату напрямую (`FlowMachine.Jump`); данные попытки ставятся членами `SetMediaOk`, `SetMusicEnded`, `SetGesturesFrozen`. Установщики признаков хода сняты.
- Признаки хода: `AttemptFlags`, только чтение (раздел «Признаки хода читаются из шага»). Записи признаков в `AttemptFeature.StagePlay`, в `ResumeOrHold`, `Hold`, `HoldAtZero` и держатель `PlayState` (`Held`, `Gate`, `PreviewOn`, `FinalOn`) сняты; `PlayState` держит только данные (`CountdownRemaining`, `FinalDurationSec`, `LastUserSeen`, `LivePose01`, `LivePoseValid`, `StopPoseStartClock`).
- `IAttemptView` (фича попытки к виду): операции экранов паузы `OpenPauseViews`, `ClosePauseViewsToCamera`, `OpenPauseSecondRow`, `OpenPauseMainRow`, `TurnPauseCameraPage`.
- `GameChrome`: кнопки и затемнения экранов ракурсов паузы поднимают события, окно подаёт по ним команды `Press`.
- `KeyboardInput`: `Space` даёт `Press` с целью `PlayPause`, `R` даёт `Restart`, источник `Keyboard`; строку ввода `key` командных клавиш пишет он сам (принцип 3 родительского контракта: строку ввода пишет источник), окно оставляет себе некомандные клавиши (`F4`, `F11`, `G`, `V`) и их строку `key`. Переходник подаёт команды, только когда автомат на ступени `Play`; вне её окно сохраняет прежние обработчики `Space` и `R` (S12: клавиши дублируют кнопки окна, которые работают и в библиотеке: пауза носителя и «Сначала»), пока шаги экранов до игры не войдут в таблицу (T111f4). Режим оформления переходник не проверяет: клавиши работают и в отладочном, и в игровом. Событие с `IsRepeat` окно отбрасывает: зажатая клавиша даёт одну команду (S7 изменения автомата).
- `VoiceInput`: все голосовые команды идут через общий вход одной таблицей соответствия (`Translate`, источник не читает экран и ступень окна, T111f11b): команды паузы и итогов («продолжить», «сначала», «старт», «к трекам», «ракурс N», «два ракурса», «один ракурс», «дальше», «назад» на экране положений) и команды экранов до игры ([voice-menu.md](voice-menu.md)). `GestureInput`: покачивание на ступени `Play` идёт командой `Cancel` в настоящие строки; листание у края идёт командами `PageNext` и `PagePrev` на экране положений и на листаемых экранах до игры (T111f11b).
- Обработчики нажатий окна (нижняя полоса, меню паузы, итоги, «Остановить показ», «К трекам» шапки, экраны паузы) подают команды через общий вход вместо прямых вызовов фич; до задачи T111f5d2 это делают обработчики окна, после неё то же делает `PointerInput` по объявлению на кнопке, таблица не меняется.

### Интеграция

- Журнал: каждая строка таблицы даёт переход автомата; запись `flow` получает имена вида `Play.PauseMenu.Stop → Play.Prepare; Cancel; Gesture`; строка отказа и причина действия описаны в [debug-journal.md](debug-journal.md), «Строка flow».
- Проверки: водители `ui`, `duo`, `catalog` проходят без строк `flow` с «окно осталось» (прогон 129: отказов 0), это доказательство, что таблица и код согласованы на каждом шаге. Тесты ядра: `PlayStepsTests`, `PlayStepPredicatesTests`, `PlayTableTests`, `PlayTableContract`, `FlowEdgeTests`, `FlowMachineTargetsTests`, `PlayerFlowCommandsChangeRowsTests`; тесты окна: семейства координатора (`FlowCoordinatorTests`, `FlowCoordinatorBoundaryTests`, `FlowCoordinatorDenyTests`, `FlowCoordinatorOutcomeTests`, `FlowCoordinatorQueueTests`, `FlowCoordinatorReasonTests`, `FlowCoordinatorPlayPauseFamilyTests`, `FlowCoordinatorRestartFamilyTests`, `FlowCoordinatorPauseScreensFamilyTests`, `FlowCoordinatorPreviewCarrierFamilyTests`), `AttemptStepTests`, `AttemptProgramStepTests`, `AttemptPauseScreensTests`.

### Отличия от поведения до таблицы (21.12.2026; сохранены)

- «К трекам» шапки на итогах прежде звал `BackToLibrary` напрямую и не снимал отметку итогов; по таблице обе кнопки («К трекам» карточки и шапки) ведут действие `LeaveFinal`, которое отметку снимает. Видимой разницы нет: отметка снимается на любом следующем пуске.
- Строка `flow` для жеста по кнопке-цели до задачи T111f5d2 пишется с источником `Pointer` (жест и щелчок зовут один обработчик окна); строку ввода `gesture` пишет `GestureInput`.
- Голосовые «ракурс N» и «два/один ракурс» прежде работали и в показе записи, поставленном на паузу кнопкой «Старт» (микрофон там слушает). На шаге `Preview` строк для них нет: голос молчит, потому что шаг `Preview` не делится на паузу и показ, а строки на весь шаг значили бы смену ракурса голосом во время идущего показа, чего прежде не было. С редакции 4 те же голосовые команды слушаются в ожидании начальной позы (шаг `WaitStartPose`).
- Голосовое «сначала» на итоговой карточке прежде молчало (прежняя ветка требовала паузы трека без итога). По таблице на итогах есть клетка «Сначала»: голос повторяет попытку, как клавиша `R` и кнопка «Сначала» (T111f3b2). На остальных шагах без прослушивания (отсчёты, танец, идущий показ) поведение то же, что было: микрофон на ступени `Play` слушает только на паузе без отсчёта.

### Out of scope

- Кнопки с объявленными командами (T111f5d2); шаги экранов до игры (T111f4); программные переходы из карточки записи (загрузка записи поверх попытки) записываются, но не таблицируются.
- Голосовое «назад» как общая навигация было вне объёма до решения владельца; с 26.12.2026 (T111f11b) идёт командой `Back` через общий вход на всех экранах до игры, где есть переход назад (голосовое «нет» с T155 идёт командой `Cancel` через общий вход).
- Правила носителей (конец музыки, защита часов, второй носитель): внутри действий, не в таблице.
- «Пауза планшета без меню» как отдельный экран: шаг `Paused` описывает состояние, новых экранов нет.

### Вопросы владельцу (не блокируют: принято «сохранить как есть»)

- Кнопка «Старт» нижней полосы во время показа сегодня при сенсорной сессии или демо ставит показ на паузу (продолжить показ нельзя, только «Остановить показ»), а без сессии запускает отсчёт поверх показа (по чтению кода, прогоном не подтверждено). Сохранено. Нужно ли, чтобы в показе кнопка ничего не делала?
- `Space` на итогах, если носитель не на конце, продолжает танец под итоговой карточкой; дойдя до конца, танец показывает итоги снова (и, судя по коду, записывает их в историю ещё раз; не подтверждено). Сохранено. Нужно ли иное?
- Голосовой «ракурс N» и «два/один ракурс» в показе записи, поставленном на паузу кнопкой «Старт»: сегодня работают, по таблице молчат (строк на шаге `Preview` нет). Сохранено молчание. Нужно ли, чтобы голос менял ракурс и число ракурсов в показе (тогда строки добавляются на весь шаг `Preview`)?

---

## Tasks

- [x] T111f3a1 Ядро, подготовка: `PlaySteps`, `Targets` и составные цели, события в `CommandKind`, допустимые исходы `FlowEdge`, подбор строки по префиксу цели, тесты ядра. Строк таблицы не добавляет; строка-мост `LegacyShake` и корневой ключ остаются до T111f3b0. Сделано 21.12.2026 (f9e8a4f): `src/DanceLab.Core/Flow/PlaySteps.cs` (76 строк кода), `Targets.cs` (35), `FlowModel.cs` 56 → 61, `FlowMachine.cs` 32 → 53; тесты ядра — `PlayStepsTests` (8 фактов), `TargetsTests` (3), `FlowMachineTargetsTests` (5), `FlowEdgeTests` (3); Core 515 → 534; сборка 0/0; после влива прогоны ui 189, duo 124 без отказов. Принято первым контуром и критиком партии 14 (`knowledge/status/reports/critic-night14.md`).
- [x] T111f3a2 Ядро, таблица: строки ступени `Play` (строки с `*` — одним описанием на оба варианта суффикса; 118 строк ядра), тесты полноты (у каждого шага ровно строки из контракта, все исходы — существующие шаги или экраны до игры; составные цели; суффикс `.Stop`); в окне регистрируются действия строк `Cancel` ступени `Play` (`PauseResume`, `PauseCameraClose`, `PauseViewsClose`), чтобы проверка проводки «действия строк `Confirm` и `Cancel` зарегистрированы» оставалась верной. Сделано 21.12.2026 (e92d301): в `PlayerFlow.Play.cs` — помощники строк (клетка, токены исходов, `AddRow` и `AddPauseRow` — строка с `*` одним описанием на оба варианта суффикса; 124 строки кода); части `PlayerFlow.PlayStart.cs` (48), `PlayerFlow.PlayPause.cs` (30), `PlayerFlow.PlayScreens.cs` (37) — 75 описаний, 118 строк ядра; сверка первым контуром ведущего (независимый разбор кода против машинного списка контракта: 118 из 118) и критиком (таблица контракта и таблица в коде — недостающих 0, лишних 0); тесты ядра: `PlayTableTests` (4 факта: полнота против буквального списка `PlayTableContract` — 118 строк, числа 39 и 38, все исходы — существующие состояния, `AlsoTo` без ожидаемого исхода), `FlowTests` — числа 39 и 38, `FlowMachineTargetsTests` — факт точного ключа с двоеточием против префикса; в окне зарегистрированы три действия строк `Cancel`; Core 534 → 539; сборка 0/0; после влива прогоны ui 189, duo 124 без отказов. Принято первым контуром и критиком партии 15 (`knowledge/status/reports/critic-night15.md`).
- [x] T111f3b0 Координатор: линза именованных шагов (`PlayLens` — чистая функция правила в ядре с записью значений флагов `PlayFlags`; запись собирает окно), регистрация остальных действий ступени `Play` существующими методами (тонкие методы экранов паузы с операциями `IAttemptView` — T111f3b3), сверка с допустимыми исходами, `UserInput` пропускает виды-события только от `Program`; мост `LegacyShake` снят (все его ветки покрыты настоящими строками `Cancel`). Доказательство — прогоны `ui`, `duo` без расхождений. Сделано 21.12.2026 в двух частях. 15d5d7b — ядро: `src/DanceLab.Core/Flow/PlayLens.cs` (62 строки кода): запись `PlayFlags` из десяти флагов и `PlayLens.StepOf` — десять строк правила по порядку, суффикс `.Stop` на четырёх шагах паузы по отметке отката; тесты ядра `PlayLensTests` (11 фактов, 87 строк кода) и `PlayLensOrderTests` (7 фактов, 141); Core 539 → 557. 54071ed — окно: `MainWindow.Input.cs` читает шаг линзой и регистрирует 14 действий ступени `Play` существующими методами (тонкие методы экранов паузы `PauseViewsOpen`, `PauseSecondRowOpen`, `PauseMainRow`, `PauseCameraPage` — T111f3b3); координатор сверяет фактическое состояние окна с ожидаемым или одним из допустимых исходов строки — для этого `FlowStep` получил член `AlsoTo`, а `FlowMachine.Send` передаёт его из строки; `UserInput` принимает виды-события только от `Program`; строка-мост и корневой ключ сняты: 38 состояний, 37 ключей, таблица ступени `Play` не менялась (118 строк); тесты: `FlowTests` — 14 фактов, `PlayTableTests` — 5, новый `FlowCoordinatorOutcomeTests` — 4, `UserInputTests` — 7; View 609 → 615, Core 557; в diff 14 файлов. Принято первым контуром и критиком партии 16 (`knowledge/status/reports/critic-night16.md`); после влива прогоны 68 (duo 124, ui 189, catalog 40) без отказов и без расхождений.
- [x] T111f3b1 Клавиатура и кнопки окна: `KeyboardInput` (`Space`, `R`, строка `key`), обработчики полосы, меню паузы, итогов, показа и шапки подают команды; `PreviewKeyDown` окна оставляет некомандные клавиши. Сделано 21.12.2026 (5fc60e3): новый переходник `tools/player/Input/KeyboardInput.cs` (31 строка кода); в `MainWindow.cs` (1189 → 1199) 12 подписок кнопок подают команды с источником `Pointer` (нижняя полоса, меню паузы, итоги, «Остановить показ», «К трекам» шапки), `PreviewKeyDown` оставляет себе `F4`, `F11`, `G`, `V`, а `Space` и `R` на ступени `Play` идут через переходник и таблицу, вне её окно сохраняет прежние обработчики (S12); тесты вида — новый `KeyboardInputTests` (4 факта: строка `key` и команда от `Space` и от `R`, строка без команды, маршалер ровно один раз); View 615 → 619; экраны ракурсов паузы не тронуты (T111f3b3). Принято первым контуром и критиком партии 17 (`knowledge/status/reports/critic-night17.md`, 12 из 12 пунктов); после влива прогон 69 (duo 124, ui 189, catalog 40) без отказов и без расхождений.
- [x] T111f3b2 Голос: команды паузы и итогов через `VoiceInput`, ветки `LegacyVoiceCommand` удалены; голосовые «ракурс N», «два/один ракурс» и листание идут по строкам пауз и ожидания позы (редакция 4). Сделано 21.12.2026 (e7c2c1e): `Input/VoiceInput.cs` (56 → 103 строки кода) — пятый параметр конструктора `Func<bool> onPlayStage` и таблица `PlayCommandOf` («продолжить» → `Resume`, «сначала» → `Restart`, «старт» → `Start`, «к трекам» → `ToTracks`, листание → `PageNext` и `PagePrev`, «ракурс N» → `Press: Camera:<cNN>`, «два ракурса» и «один ракурс» → `Press: PauseViewsCount:<n>`; источник каждой команды — `Voice`); в `MainWindow.Input.cs` (764 → 734) из `LegacyVoiceCommand` удалены восемь веток, остались голосовое «назад» и команды экранов до игры; тесты вида — новый `VoiceInputPlayTests` (5 фактов, 136 строк кода); View 639 → 644. Принято первым контуром и критиком партии 19 (`knowledge/status/reports/critic-night19.md`, 21 из 21 пункта); после влива прогон 71 (duo 124, ui 189, catalog 40) без отказов и без расхождений. Обновление 26.12.2026 (T111f11b): пятый параметр конструктора и таблица `PlayCommandOf` сняты, все голосовые команды переводит одна таблица `Translate`, состояние окна источник не читает; оставшиеся ветки `LegacyVoiceCommand` сняты.
- [x] T111f3b3 Экраны ракурсов паузы: кнопки и затемнения поднимают события, операции `IAttemptView`, тонкие методы фичи попытки, листание у края командами. Сделано 21.12.2026 (6642f7f): `GameChrome.cs` (1328 → 1331) — пять новых событий (`PauseViewsScreenClick`, `PauseSecondRowClick`, `PauseMainRowClick`, `PauseScreensCloseClick`, `PauseViewsCloseClick`), выбор положения больше не закрывает экран сам; `AttemptFeature.cs` (1205 → 1215) — пять членов `IAttemptView` (`OpenPauseViews`, `ClosePauseViewsToCamera`, `OpenPauseSecondRow`, `OpenPauseMainRow`, `TurnPauseCameraPage`) и пять тонких методов; окно — восемь подписок экранов подают команды `Press` с источником `Pointer`, зарегистрированы последние четыре действия ступени `Play` (`PauseViewsOpen`, `PauseSecondRowOpen`, `PauseMainRow`, `PauseCameraPage`); `Input/GestureInput.cs` (103 → 111) — `TurnPage(int delta)` командами `PageNext` и `PagePrev`; `MainWindow.Input.cs` 756 → 764, `MainWindow.cs` 1199 → 1196; тесты вида — новые `AttemptPauseScreensTests` (6 фактов), `GestureInputPagingTests` (3), `MainWindowPlayWiringTests` (2: после создания окна зарегистрированы все 118 строк ступени `Play`; нажатие «Ракурсы ›» даёт строку `flow` с `Press [PauseViewsScreen]` от `Pointer`); View 619 → 630; в diff 12 файлов. Принято первым контуром и критиком партии 18 (`knowledge/status/reports/critic-night18.md`: 11 пунктов подтверждены, неточность в формулировке одного пункта чек-листа ведущего — код и таблица согласованы); после влива прогон 70 (duo 124, ui 189, catalog 40) без отказов и без расхождений.
- [x] T111f3b4 События попытки: `IAttemptFlow` (объявление в файле фичи, реализация окна, параметр конструктора фичи); `CountdownTick`, `StartPoseHeld`, `PlaybackEnded`, `StopPoseFired` подаются через `IAttemptFlow.Emit` вместо прямых вызовов. Вместе с ними — три строки редакции 4 в ядре (121 строка) и действие `CountdownRestart` как выход из ожидания позы. Сделано 21.12.2026 (5e2a9b9): в `AttemptFeature.cs` (1215 → 1226) объявлен `IAttemptFlow` (`Emit`, последний параметр конструктора), тик ожидания позы подаёт `StartPoseHeld`, тик позы остановки — `StopPoseFired` с номером игрока в цели, прежние строки места удержания перенесены слово в слово в `CountdownRestart()`; окно — новый `Flow/AttemptFlow.cs` (17 строк кода), пересылки `CountdownTick()` и `FinishPlayback()` подают события `CountdownTick` и `PlaybackEnded`, регистрация `AttemptFinish` зовёт метод фичи напрямую (пересылка окна теперь подаёт событие — иначе цикл), драйвер истории 9a — тоже (ступень до игры, строки нет); ядро — три строки редакции 4 в `PlayerFlow.PlayStart.cs` (48 → 51), буквальный список `PlayTableContract` — 121 строка; тесты — новые `StubAttemptFlow` (14 строк кода), `AttemptFlowTests` (1 факт), `AttemptEventTests` (3 факта), `MainWindowPlayWiringTests` — 121 строка; View 635 → 639; в diff пятнадцать файлов кода и тестов и отчёт. Принято первым контуром и критиком партии 19 (`knowledge/status/reports/critic-night19.md`); после влива прогон 71 (duo 124, ui 189, catalog 40) без отказов и без расхождений.
- [x] T111f3c1 Фича пишет шаг: `Jump` в точках записи флагов, стекло сверки «шаг = линза(поля)», установщики `IGameChecks` заменены на `Jump`, линза снята, `NoteProgram` пишет переход в автомат. Доказательство — те же прогоны и полный прогон. Сделано 21.12.2026 в трёх частях (93f4536 и поправка 8318346; 958bb15; 1da602a) — записи по частям ниже. Принято первым контуром и критиками партий 21, 22 и 24; прогоны с окном 73, 74 и 75 (duo 124, ui 189, catalog 40, pregame 724) без отказов и без окончаний «флаги разошлись» и «окно осталось»; строка flow 145 в прогонах 74 и 75 одна и та же — снятие пересинхронизации журнал не изменило. Полный прогон — в конце этапа. (сделано 22-24.12.2026: фича больше не пишет шаг, запись шага по строке делает только автомат в фазе смены состояния, программные пути идут строками таблицы с событием или программным переходом NoteProgram, водители проверок ставят шаг через IGameChecks.StagePlay; вторые контуры: ночные критики и критики партий 50-53; полный прогон 129 без отказов)
  - [x] T111f3c1a, часть 1 — фича пишет шаг. Сделано 21.12.2026 (93f4536; поправка ведущего после прогона с окном — 8318346): `IAttemptFlow` получил `Step` (шаг автомата на ступени `Play`, вне ступени — пусто) и `Jump` (единственная запись шага); в фиче методы разделены на ядра без перехода и входы с одним переходом в конце группы записей (`StepTo` — шаг по условиям метода, `StepByFlags` — шаг по полям); шаг пишется, только пока автомат на ступени `Play`; окно — `Flow/AttemptFlow.cs` (17 → 33 строки кода) пишет шаг и сверяет его с линзой; `FlowCoordinator` (54 → 65) дописывает к следующей строке `flow` окончание «; флаги разошлись: <шаг>»; тесты — новые `AttemptStepTests` (9 фактов), `FlowCoordinatorMismatchTests` (2), `AttemptFlowTests` +4 факта, `AttemptFinalModeTests` (1: итог по режиму игры); `AttemptFeature.cs` 1226 → 1297; View 644 → 660. Ошибка задания ведущего, найденная прогоном с окном (duo — 3 отказа): в конце носителя итог показывался только в одиночном виде; исправлено ядром `ShowFinalOverlayByMode`. Принято первым контуром и критиком партии 21 (`knowledge/status/reports/critic-night21.md`); прогоны 72 и 73: ui 189, catalog 40, duo 124 (в прогоне 72 — три отказа до исправления), строк «флаги разошлись» и «окно осталось» — 0. Установщики `IGameChecks` заменены на постановку шага — T111f3c1b, часть 1 (ниже). Осталось во второй части: пересинхронизация линзой внутри ступени `Play` снята, `NoteProgram` пишет переход, программные входы записи пишут шаг.
  - [x] T111f3c1b, часть 1 — проверки ставят шаг, сверка перед командой. Сделано 21.12.2026 (958bb15): у `IGameChecks` сняты три установщика флагов и добавлен один член `StagePlay(step)`; в фиче `AttemptFeature.StagePlay` ставит ровно то, что писали установщики (шаг автомата не пишет); окно на ступени `Play` тем же вызовом пишет шаг автомата, вне ступени — только данные о носителе; шестнадцать мест водителей переведены (`GameShots` 10, `PreGameRegression` 4, `UiRegression` 1, `MusicRegression` 1); `FlowCoordinator.Handle` перед командой сверяет автомат с линзой без выравнивания (оба на ступени `Play` и шаги разные — окончание «; флаги разошлись: <шаг>»); тесты — новый `AttemptStageTests` (5 фактов), `FlowCoordinatorMismatchTests` +2 факта (4 всего), `AttemptFlowTests` (5 фактов), `GameChecksTests` — карта из четырёх членов; `AttemptFeature.cs` 1297 → 1308, `FlowCoordinator.cs` 65 → 70, `MainWindow.Play.cs` 181 → 186, `GameChecks.cs` 16 → 14; View 660 → 667. После влива прогон 74 (duo 124, ui 189, catalog 40, pregame 724) без отказов и без окончаний «флаги разошлись» и «окно осталось» (145 строк flow): сверка перед командой на живых прогонах расхождений не нашла. Принято первым контуром и критиком партии 22 (`knowledge/status/reports/critic-night22.md`).
  - [x] T111f3c1b, часть 2 — автомат стал источником истины на ступени `Play`. Сделано 21.12.2026 (1da602a): в `FlowCoordinator.Handle` пересинхронизация линзой снята — правило границы (автомат или линза вне ступени `Play` — автомат следует за окном; оба на `Play` — записи нет, при неравенстве замечание, команда ищется по шагу автомата); `NoteProgram` пишет переход в автомат тем же методом записи (единственный вызывающий — возврат в начало, туда передаётся состояние экрана входа); писатели шага автомата — ровно пять мест: фича (`StepTo`), водители (`StagePlay`), единая точка записи `AttemptFlow.Jump`, `NoteProgram`, граница ступени; программные входы фичи пишут шаг (`ResetForNewRecord` и `PreviewEnded` — по полям, `BeginPreview` — `Preview`; из библиотеки шаг не пишет — автомат ещё вне ступени; `LeaveToPreGame` — без записи); `FlowCoordinator.cs` 70 → 77, `AttemptFeature.cs` 1308 → 1311, `MainWindow.Input.cs` — только комментарий линзы; тесты — новые `FlowCoordinatorBoundaryTests` (3 факта), `AttemptProgramStepTests` (7), `AttemptFlowMismatchTests` (1, вынесен), обновлены `FlowCoordinatorMismatchTests`, `PlayerReturnTests` (NoteProgram пишет автомат); View 675 → 694 (вместе с T111f8l); сборка 0/0. Принято первым контуром и критиком партии 24 (`knowledge/status/reports/critic-night24.md`: все 12 пунктов). Остаток: линза (`ReadFlowState`) остаётся сверкой «шаг автомата = линза(поля)» на ступени `Play` и вычислением шага на границе — снимается в T111f5d вместе с последним писателем экранов до игры; `ResumeOrHold` и `HoldAtZero` (обработчик открытия носителя) пишут флаг паузы вне фичи — на живых прогонах расхождений не дают; этап T111f3c2b (вывод полей из шага) снят 22.12.2026, эти две записи остаются командами `IAttemptActions` и ловятся сверкой «шаг = линза(поля)».
- [x] T111f3c2 Поля — производные от шага (проект частей и решения ведущего 22.12.2026 — в подстроках); режется на части после T111f3c1 и выноса сущностей «отсчёт и рестарт» и «управление воспроизведением». Итог 22.12.2026: часть a сделана и принята; часть b снята по прогону с окном (переход автомата раньше действия, `knowledge/zettel/flow-step-before-action.md`); признаки хода остаются данными держателя `PlayState`. (сделано 22-24.12.2026 изменением автомата, этап C: семь признаков хода читаются из шага чистыми предикатами ядра, записи признаков и держатель PlayState сняты; вторые контуры: критики партий 51-53; полный прогон 129 без отказов)
  - [x] T111f3c2a, ядро: признаки шага `PlaySteps.CarrierHalted` (носитель стоит: всякий шаг, кроме `Playing` и `Preview`) и `PlaySteps.IsMenuLayer` (шаг слоя меню паузы: `PauseMenu`, `PauseCamera`, `PauseViews`, с суффиксом и без). Сделано 22.12.2026 (80f509c): только добавление, `PlaySteps.cs` 76 → 85 строк кода, тесты `PlayStepPredicatesTests` (2 факта); принята по второму контуру 22.12.2026 (критик партии 30, critic-night30.md, пункт 6; Core 590).
  - [x] T111f3c2b, держатель и код: закрыта без реализации, снята 22.12.2026 (решение ведущего по прогону 84 с окном, показано владельцу в отчёте 09:49 мск). Была сделана и слита (0905015: держатель `PlayState` читал семь признаков из записанных данных и текущего шага автомата), затем откачена обратным коммитом 5cfa1c9: файлы хода вернулись к состоянию 43f02c6, на сервер задача не уходила.
    - Причина: `FlowMachine.Send` переводит автомат на целевой шаг строки до выполнения её действия, а действие читало признаки уже нового шага. У команды «пауза» (`Space`, поза остановки) цель `PauseMenu`, поэтому признак `Paused` в теле действия был уже истинен, и действие шло по ветке «продолжить» вместо «поставить паузу»; так же сбивались отметка отката и охрана отсчёта «Приготовиться». Тесты без окна этого не видели: там шаг выставляет двойник, который команду не подаёт.
    - Доказательство: прогон 84 на 0905015 (сборка 0/0, тесты Core 594, View 778, Capture 57, Voice 10) с окном дал отказы: ui 31, duo 3, media 3, pregame 9, music 4 (каталог 0); в журнале прогона `media` после `Space` автомат возвращается на `Playing`, носитель идёт дальше. Прогон 85 после отката: сборка 0/0, Core 594, View 787, Capture 57, Voice 10; с окном ui 189, duo 124, media 19, pregame 724, music 30, catalog 40 без отказов, строк flow 167, расхождений 0.
    - Что остаётся: восемь признаков хода остаются записанными данными держателя `PlayState` (как с T111f8t); шаг автомата и признаки пишут одни и те же группы методов, рассогласование ловит сверка «шаг = линза(поля)» с окончанием «; флаги разошлись» в строке `flow`. `PlaySteps.CarrierHalted` и `PlaySteps.IsMenuLayer` (T111f3c2a) остались в ядре без читателей в коде: снять их или дать читателя, решает чистка T111f8ae.
    - Условие возвращения к выводу полей из шага (вопрос этапов T111f4 и T111f5d, проект отдельный, с разбором архитектурного критика до реализации): действие строки читает прежний шаг (`From`), а не текущий, либо автомат переходит на целевой шаг после действия. И то и другое меняет контракт ядра `FlowMachine` и координатора.
    - Проект ведущего от 22.12.2026 (четыре признака «данные или шаг», три только из шага, отдельный вход продолжения по концу отсчёта, пометки в переходах) и разбор архитектурного критика (`knowledge/status/reports/arch-critic-play-states-c2.md`) не проверили порядок «переход раньше действия»; урок в базе знаний: `knowledge/zettel/flow-step-before-action.md`. Отчёт исполнителя снятой задачи удалён обратным коммитом, читается как `git show 0905015:knowledge/status/reports/T111f3c2b-play-state-derived.md`.
- [x] T111f11 Скорость командой таблицы на ступени `Play`: `Press` с целью `Speed:<значение>` на WaitStartPose, Countdown, Prepare, Playing и Preview, действие `Speed:` (с 29.12.2026, T111f12, зовёт `SetSpeed(значение)` фичи карточки записи; до этого писало значение в ползок скорости отладочной панели); сегменты скорости нижней полосы объявляют команду (T111f11c); голосовые команды паузы и итогов идут одной таблицей соответствия `VoiceInput.Translate` без чтения состояния окна (T111f11b). Сделано 26.12.2026 (6d0797c0, 96012df8, fbf3707b). Прогон с окном 177: интерфейс 197, вдвоём 124, медиа 19, музыка 30 без отказов.
