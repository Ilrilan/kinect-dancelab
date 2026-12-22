# Player: состояния хода танца (ступень Play) в таблице переходов

> Status: scenarios
> Parent: [trial-architecture.md](trial-architecture.md) (задача T111f3)

Ход танца (ожидание начальной позы, отсчёт, танец, пауза с меню и экранами ракурсов, итоги, показ записи) сегодня описан восемью полями-флагами фичи попытки, а ступень `Play` таблицы переходов содержит одну строку-мост (`Cancel` → `LegacyShake`). Этот контракт описывает, как те же состояния становятся именованными шагами ступени `Play` и какие строки таблицы их связывают. Поведение игры не меняется (отличия перечислены явно, раздел «Отличия от сегодняшнего поведения»): каждое действие таблицы зовёт тот же код, что и сегодня.

Сценарии поведения — существующие, новых нет: [trial-dance-flow.md](trial-dance-flow.md) (S101–S107), [trial.md](trial.md) (S14, S20, S28), [trial-gesture-menu.md](trial-gesture-menu.md) (S103, S146, S148), [trial-layout-gesture.md](trial-layout-gesture.md) (S145–S149), [trial-voice-menu.md](trial-voice-menu.md) (пауза и итоги голосом). Проект контракта составлен ведущим проекта 21.12.2026 по ночному заказу владельца (решения по умолчанию, показан владельцу) и переработан по разбору архитектурного критика того же дня (`knowledge/status/reports/arch-critic-play-states.md`, вердикт «переработать»): в редакции 2 закрыты путь событий попытки, полнота таблицы против кода и определение записи шага. Редакция 3 — по повторному разбору того же дня (`knowledge/status/reports/arch-critic-play-states-v2.md`, вердикт «принять с замечаниями»): писатель строки `flow` остаётся один — координатор, запись шага ограничена ступенью `Play`, задан режим клавиатурного переходника, добавлены исходы «носитель не открыт», уточнена строка `Preview | Start`. Редакция 4 — решения ведущего по умолчанию, показаны владельцу 21.12.2026: добавлены три строки, чтобы сохранить сегодняшнее поведение, — голосовой «ракурс N» и «два/один ракурс» на шаге `WaitStartPose` (микрофон слушает и во время ожидания позы) и отсчёт поверх показа (`Preview | CountdownTick`); действие `CountdownRestart` стало выходом из ожидания позы. Реализация идёт по ночному заказу владельца с решениями по умолчанию.

---

## Шаги ступени Play

Шаг — строка `FlowState.Step` при `Stage.Play`; в журнале состояние пишется как `Play.<шаг>`.

| Шаг | Что на экране | Сегодня описано полями |
|---|---|---|
| `WaitStartPose` | ожидание начальной позы (S104) | `startGate` |
| `Countdown` | отсчёт попытки 3–5 с (S14) | `countdownRemaining > 0`, `resumeCountdown == false` |
| `Prepare` | «Приготовиться» и отсчёт 3 с после паузы с откатом (S102) | `countdownRemaining > 0`, `resumeCountdown == true` |
| `Playing` | танец идёт | `paused == false`, остальные признаки ложны |
| `Paused` | трек на паузе, меню и экраны закрыты | `paused`, меню и экраны закрыты |
| `PauseMenu` | меню паузы (S103) | `pauseMenuOpen` |
| `PauseCamera` | экран положений паузы (S146, S148) | вид: `PauseCameraOpen` |
| `PauseViews` | экран «Ракурсы эталона» паузы (S148) | вид: `PauseViewsOpen` |
| `Final` | итоги (T20, S28) | `finalShown` |
| `Preview` | показ записи (S106) | `previewMode` |

Пауза после позы остановки несёт отметку отката к началу позы (S102, сегодня `stopPoseRollback`) — это отдельное подсостояние паузы: к имени шага добавляется суффикс `.Stop` (`Paused.Stop`, `PauseMenu.Stop`, `PauseCamera.Stop`, `PauseViews.Stop`). Всего 14 шагов.

Шаг `Paused` (с суффиксом и без) — пауза трека с закрытыми меню и экранами. Из живого ввода он сегодня недостижим: любая пауза открывает меню (`TogglePlay`), конец трека даёт итоги, смена ракурса закрывает экраны в меню. В него приходят только водители проверок (`IGameChecks.SetPaused`) и промежуточное состояние внутри `StartAttempt` (носитель на паузе до отсчёта). Строки из него заведены, чтобы прогоны проверок через него шли по таблице, а не мимо неё.

Состояния вида, шагом не являющиеся, — страница экрана положений и раскрытый ряд второго ракурса: они меняются строками с исходом «тот же шаг» и в шаг не входят.

## Правило чтения шага по сегодняшним полям (линза, этапы b)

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

Для строк 7–10: `stopPoseRollback` даёт суффикс `.Stop`. Линза живёт до задачи T111f3c1: пока автомат не стал источником истины, координатор читает шаг по этому правилу. Правило — чистая функция в ядре (`PlayLens.StepOf(PlayFlags)`: запись значений флагов → имя шага, без WPF и окна); запись флагов собирает окно из свойств фичи попытки. После T111f3c1 та же функция остаётся для сверки «шаг = линза(поля)» и для вычисления шага на программных входах.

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

События попытки — новые виды команд с единственным источником `Program`: `CountdownTick` (секундный тик отсчёта), `StartPoseHeld` (начальная поза удержана), `PlaybackEnded` (конец носителя: видео, музыка или движение), `StopPoseFired` (сработала поза остановки, с номером игрока в `TargetId`). Источники ввода (`GestureInput`, `VoiceInput`, `PointerInput`, `KeyboardInput`) подать их не могут: `UserInput` принимает виды-события только с источником `Program`.

Путь события: фича попытки не знает переходников ввода (принцип 1 родительского контракта, К7: от `FlowCoordinator` и источников ввода фичи не зависят). Она подаёт событие через поверхность `IAttemptFlow`, объявленную в файле фичи и переданную окном (образец — `IAttemptActions`); реализация окна ставит источник `Program` и подаёт команду в общий вход. Фича держит состояние событий (секунды отсчёта, удержание позы, сработавший игрок), автомат — только маршрут.

Кнопки: до задачи T111f5d2 обработчики нажатий окна подают команды через общий вход `UserInput`: кнопки с видовым смыслом — своим видом команды (`Resume`, `Restart`, `Start`, `Retry`, `ToTracks`), остальные — `Press` с целью; жест по кнопке-цели зовёт тот же обработчик. После T111f5d2 то же делает `PointerInput` по объявлению на кнопке; таблица не меняется.

Внутренние переходы экранов ракурсов паузы («Ракурсы ›», «Второй ›», «Основной ›», щелчок по затемнению) сегодня меняют экран внутри `GameChrome` напрямую. По этому контракту вид только поднимает событие, окно подаёт команду, экран меняет действие через операцию фичи попытки: иначе шаг и экран разойдутся, когда автомат станет источником истины.

## Таблица переходов ступени Play

Запись `A → B`: действие `A`, допустимые исходы `B` (первый — ожидаемый, остальные — также допустимые). Сверка состояния после действия допускает любой из перечисленных исходов; в журнале пишется фактический. «—» — строки нет: команда на этом шаге ничего не делает. Суффикс `*` у шага паузы означает оба варианта — без суффикса и `.Stop`; «тот же суффикс» — исход носит суффикс шага из первой колонки; «тот же шаг» — состояние не меняется (в том числе страница и раскрытый ряд). Запись «`X` / `.Stop: Y`» в колонке исходов: без суффикса исход `X`, с суффиксом — `Y`.

| Шаг | Команда | Действие | Исходы |
|---|---|---|---|
| `WaitStartPose` | `Restart` | `AttemptRestart` | `WaitStartPose`, `Playing` |
| `WaitStartPose` | `Start` | `AttemptStart` | `WaitStartPose`, `Countdown` |
| `WaitStartPose` | `ToTracks` | `LeaveAttempt` | `PreGame.Menu` |
| `WaitStartPose` | `StartPoseHeld` | `CountdownRestart` | `Countdown` |
| `WaitStartPose` | `Press: Camera:<cNN>` | `SwitchAngle` | тот же шаг |
| `WaitStartPose` | `Press: PauseViewsCount:<n>` | `PauseViewsCount` | тот же шаг |
| `Countdown` | `Restart` | `AttemptRestart` | `Countdown`, `WaitStartPose` |
| `Countdown` | `Start` | `AttemptStart` | `Countdown`, `WaitStartPose` |
| `Countdown` | `ToTracks` | `LeaveAttempt` | `PreGame.Menu` |
| `Countdown` | `CountdownTick` | `CountdownTick` | `Countdown`, `Playing` |
| `Countdown` | `PlaybackEnded` | `AttemptFinish` | `Final` |
| `Prepare` | `Restart` | `AttemptRestart` | `Countdown`, `WaitStartPose` |
| `Prepare` | `Start` | `AttemptStart` | `Countdown`, `WaitStartPose` |
| `Prepare` | `ToTracks` | `LeaveAttempt` | `PreGame.Menu` |
| `Prepare` | `CountdownTick` | `CountdownTick` | `Prepare`, `Playing`, `Paused` (без носителя — только проверки) |
| `Prepare` | `PlaybackEnded` | `AttemptFinish` | `Final` |
| `Playing` | `Press: PlayPause` | `AttemptPlayPause` | `PauseMenu`, `Playing` |
| `Playing` | `Restart` | `AttemptRestart` | `Playing`, `WaitStartPose` |
| `Playing` | `Start` | `AttemptStart` | `Countdown`, `WaitStartPose` |
| `Playing` | `Press: PauseCameraScreen` | `PauseCameraOpen` | `PauseCamera`, `Playing` |
| `Playing` | `ToTracks` | `LeaveAttempt` | `PreGame.Menu` |
| `Playing` | `StopPoseFired` | `StopPosePause` | `PauseMenu.Stop`, `Playing` (носитель не открыт: пауза не встаёт) |
| `Playing` | `PlaybackEnded` | `AttemptFinish` | `Final` |
| `Paused*` | `Cancel` | `PauseResume` | `Playing` / `.Stop: Prepare`; без суффикса — также тот же шаг (носитель не открыт) |
| `Paused*` | `Press: PlayPause` | `AttemptPlayPause` | как для `Cancel` |
| `Paused*` | `Resume` | `PauseResume` | как для `Cancel` |
| `Paused*` | `Restart` | `AttemptRestart` | `Playing`, `WaitStartPose` |
| `Paused*` | `Start` | `AttemptStart` | `Countdown`, `WaitStartPose` |
| `Paused*` | `Press: PauseCameraScreen` | `PauseCameraOpen` | `PauseCamera` (тот же суффикс) |
| `Paused*` | `Press: Camera:<cNN>` | `SwitchAngle` | тот же шаг |
| `Paused*` | `Press: PauseViewsCount:<n>` | `PauseViewsCount` | тот же шаг |
| `Paused*` | `ToTracks` | `LeaveAttempt` | `PreGame.Menu` |
| `PauseMenu*` | `Cancel` | `PauseResume` | `Playing` / `.Stop: Prepare`; без суффикса — также тот же шаг (носитель не открыт) |
| `PauseMenu*` | `Press: PlayPause` | `AttemptPlayPause` | как для `Cancel` |
| `PauseMenu*` | `Resume` | `PauseResume` | как для `Cancel` |
| `PauseMenu*` | `Restart` | `AttemptRestart` | `Playing`, `WaitStartPose` |
| `PauseMenu*` | `Start` | `AttemptStart` | `Countdown`, `WaitStartPose` |
| `PauseMenu*` | `Press: PauseCameraScreen` | `PauseCameraOpen` | `PauseCamera` (тот же суффикс) |
| `PauseMenu*` | `Press: PauseViewsCount:<n>` | `PauseViewsCount` | тот же шаг |
| `PauseMenu*` | `Press: Camera:<cNN>` | `SwitchAngle` | тот же шаг |
| `PauseMenu*` | `ToTracks` | `LeaveAttempt` | `PreGame.Menu` |
| `PauseCamera*` | `Cancel` | `PauseCameraClose` | `PauseMenu` (тот же суффикс) |
| `PauseCamera*` | `Press: PlayPause` | `AttemptPlayPause` | `Playing` / `.Stop: Prepare`; без суффикса — также тот же шаг (носитель не открыт) |
| `PauseCamera*` | `Resume` | `PauseResume` | как для `Press: PlayPause` |
| `PauseCamera*` | `Restart` | `AttemptRestart` | `Playing`, `WaitStartPose` |
| `PauseCamera*` | `Start` | `AttemptStart` | `Countdown`, `WaitStartPose` |
| `PauseCamera*` | `Press: PauseViewsScreen` | `PauseViewsOpen` | `PauseViews` (тот же суффикс) |
| `PauseCamera*` | `Press: PauseMainRow` | `PauseMainRow` | тот же шаг |
| `PauseCamera*` | `Press: PauseCamera:<cNN>` | `SwitchAngle` | `PauseMenu` (тот же суффикс) |
| `PauseCamera*` | `Press: PauseSecond:<n>` | `PauseSecondView` | тот же шаг |
| `PauseCamera*` | `Press: PauseViewsCount:<n>` | `PauseViewsCount` | тот же шаг |
| `PauseCamera*` | `Press: PauseScreensClose` | `PauseCameraClose` | `PauseMenu` (тот же суффикс) |
| `PauseCamera*` | `Press: Camera:<cNN>` | `SwitchAngle` | `PauseMenu` (тот же суффикс), тот же шаг (положение недоступно) |
| `PauseCamera*` | `PageNext`, `PagePrev` | `PauseCameraPage` | тот же шаг |
| `PauseCamera*` | `ToTracks` | `LeaveAttempt` | `PreGame.Menu` |
| `PauseViews*` | `Cancel` | `PauseViewsClose` | `PauseCamera` (тот же суффикс) |
| `PauseViews*` | `Press: PlayPause` | `AttemptPlayPause` | `Playing` / `.Stop: Prepare`; без суффикса — также тот же шаг (носитель не открыт) |
| `PauseViews*` | `Resume` | `PauseResume` | как для `Press: PlayPause` |
| `PauseViews*` | `Restart` | `AttemptRestart` | `Playing`, `WaitStartPose` |
| `PauseViews*` | `Start` | `AttemptStart` | `Countdown`, `WaitStartPose` |
| `PauseViews*` | `Press: PauseViewsCount:<n>` | `PauseViewsCount` | тот же шаг |
| `PauseViews*` | `Press: PauseSecondRow` | `PauseSecondRowOpen` | `PauseCamera` (тот же суффикс) |
| `PauseViews*` | `Press: PauseViewsClose` | `PauseViewsClose` | `PauseCamera` (тот же суффикс) |
| `PauseViews*` | `Press: Camera:<cNN>` | `SwitchAngle` | `PauseMenu` (тот же суффикс), тот же шаг (положение недоступно) |
| `PauseViews*` | `ToTracks` | `LeaveAttempt` | `PreGame.Menu` |
| `Final` | `Retry` | `AttemptStart` | `Countdown`, `WaitStartPose` |
| `Final` | `Start` | `AttemptStart` | `Countdown`, `WaitStartPose` |
| `Final` | `ToTracks` | `LeaveFinal` | `PreGame.Menu` |
| `Final` | `Restart` | `AttemptRestart` | `Playing`, `WaitStartPose` |
| `Final` | `Press: PlayPause` | `AttemptPlayPause` | `Playing`, `Final` |
| `Final` | `PlaybackEnded` | `AttemptFinish` | `Final` |
| `Preview` | `PlaybackEnded` | `AttemptFinish` | `PreGame.PreviewDone` |
| `Preview` | `StopPoseFired` | `StopPosePause` | `PreGame.PreviewDone` |
| `Preview` | `Press: StopPreview` | `PreviewEnd` | `PreGame.PreviewDone` |
| `Preview` | `ToTracks` | `LeaveAttempt` | `PreGame.Menu` |
| `Preview` | `Start` | `AttemptStart` | `Preview` |
| `Preview` | `CountdownTick` | `CountdownTick` | `Preview` |

В таблице 77 строк; в ядре каждая строка с `*` даёт две (без суффикса и с `.Stop`), строка листания — два вида команды: 77 + 42 + 2 = 121 строка. Вход в ступень и выход из неё вне этих строк — программные переходы окна (загрузка записи, начало показа, «Танцевать» экрана «Показ закончен», возврат в начало); они пишутся в автомат и в журнал отдельной записью (`NoteProgram`, T111f3c1) и в этом контракте не таблицируются.

Уточнения к строкам:

- Исход по суффиксу. `PauseResume` и `AttemptPlayPause` на паузе с отметкой отката ведут отсчёт «Приготовиться» (исход `Prepare`), без отметки — продолжение с места (`Playing`). Список исходов сужен по суффиксу: сверка после действия не должна пропускать исход, невозможный при данном суффиксе. Исход «тот же шаг» без суффикса — продолжение с паузы, где носитель не открыт (только проверки: из живого ввода пауза без носителя не возникает).
- `AttemptStart` (S14, T20): ожидание начальной позы включается, когда есть сенсорная сессия или суррогат (`StartGateWanted`) — исход `WaitStartPose`; иначе полный отсчёт — `Countdown`.
- `AttemptRestart`: все пользовательские «Сначала» (кнопки, `R`, голос) идут через ожидание позы (`RestartFromZero(viaStartGate: true)`). Во время отсчёта — перезапуск отсчёта (`Countdown`); при ожидании позы — ожидание (`WaitStartPose`); из танца, паузы и итогов — ожидание позы или пуск с нуля (`Playing`). Вызов `RestartFromZero()` без ожидания — внутренний, по концу отсчёта, строкой не является.
- `AttemptPlayPause` (`PlayOrResume`): на паузе — `ResumeFromPause` (как `PauseResume`); на танце и итогах — `TogglePlay`: пауза с меню (`PauseMenu`); `Space` на итогах рестартует с нуля (T20), а если носитель не на конце — продолжает под итоговой карточкой (`Final`). Танец без открытого носителя паузе не поддаётся (тот же шаг).
- `PauseCameraOpen` (`OpenPauseCameraScreens`): в танце сначала ставит паузу с меню (без отметки отката), затем открывает экран положений; в ожидании позы и во время отсчётов экран не открывается (строк нет); пауза без носителя не встаёт (тот же шаг).
- `SwitchAngle` (S55, S134): выбор положения на экране положений сначала закрывает экраны в меню, затем меняет ракурс — исход `PauseMenu` всегда. Голосовой «ракурс N» меняет ракурс тем же путём: доступное положение или текущее закрывает экраны в меню; недоступное (или запись без видеофайла) ничего не меняет. С меню без экранов и с паузей без экранов шаг не меняется. В ожидании начальной позы (микрофон слушает: носитель на паузе) голосовой «ракурс N» и «два/один ракурс» работают так же — строки на `WaitStartPose` добавлены, чтобы сохранить сегодняшнее поведение (редакция 4).
- `PauseViewsCount`, `PauseSecondView`, `PauseMainRow`, `PauseCameraPage`: шаг не меняют (число ракурсов, второй ракурс, ряд и страница — состояние вида и настроек ракурсов).
- `PlaybackEnded` (`FinishPlayback`): на `WaitStartPose` носитель стоит на нуле — события не бывает; на шагах паузы носитель стоит — события не бывает. На `Final` событие бывает, когда танец продолжили под итоговой карточкой: итоги показываются снова.
- `Start` на `Preview`: кнопка «Старт» нижней полосы в показе видна; при сенсорной сессии или демо (`StartGateWanted`) она ставит носитель показа на паузу, без сессии доходит до отсчёта поверх показа (`StartAttempt` не выходит). Оба пути оставляют шаг `Preview`; рестарт в показе выходит сразу. Поведение сохранено строкой с исходом «тот же шаг»; вопрос владельцу — в конце контракта. Отсчёт поверх показа (без сенсорной сессии) тикает по строке `Preview | CountdownTick`: по нулю отсчёта рестарт в показе выходит сразу, шаг не меняется (редакция 4: без этой строки тики не находили бы строку, и отсчёт стоял бы на месте).

## Действия

Имя действия — ключ, по которому окно (`FlowActions`) зовёт код. Все тела — существующие методы; новые методы — тонкие операции экранов паузы.

| Действие | Что зовёт |
|---|---|
| `AttemptStart` | `AttemptFeature.StartAttempt()` |
| `AttemptRestart` | `AttemptFeature.RestartFromZero(viaStartGate: true)` |
| `AttemptPlayPause` | `AttemptFeature.PlayOrResume()` |
| `PauseResume` | `AttemptFeature.ResumeFromPause()` |
| `PauseCameraOpen`, `PauseCameraClose` | `AttemptFeature.OpenPauseCameraScreens()`, `ClosePauseCameraScreens()` |
| `PauseViewsOpen`, `PauseViewsClose`, `PauseSecondRowOpen`, `PauseMainRow` | операции фичи попытки над экранами паузы: `OpenPauseViewsScreen()`, `ClosePauseViewsToCamera()`, `OpenPauseSecondRow()`, `OpenPauseMainRow()` (новые тонкие методы — вызовы вида) |
| `PauseCameraPage` | `AttemptFeature.TurnPauseCameraPage(шаг)`: `+1` для `PageNext`, `-1` для `PagePrev` (новый тонкий метод — вызов вида) |
| `SwitchAngle`, `PauseSecondView`, `PauseViewsCount` | `ViewsFeature`: `SwitchAngle(<цель>)`, `PickSecondView(<н>)`, `SetViewsCount(<н>)`; после двух последних — `AttemptFeature.RefreshPauseCameraScreens()` |
| `StopPosePause` | `AttemptFeature.FireStopPose(номер игрока)`; в показе поза остановки кончает показ тем же методом |
| `AttemptFinish` | `AttemptFeature.FinishPlayback()`; в показе конец носителя кончает показ тем же методом |
| `PreviewEnd` | `MediaFeature.StopPreviewByButton()` |
| `CountdownTick`, `CountdownRestart` | `AttemptFeature.CountdownTick()`; `AttemptFeature.CountdownRestart()` — выход из ожидания позы: снятие ожидания, скрытие подсказки, сброс удержания, пуск полного отсчёта (новый метод, тело — прежние строки места удержания в тике ожидания; редакция 4) |
| `LeaveAttempt` | `RecordCardFeature.BackToLibrary()` |
| `LeaveFinal` | `AttemptFeature.HideFinalOverlay()`, затем `RecordCardFeature.BackToLibrary()` |

## Контракт (проект)

### Новое публичное API

- `PlaySteps` (ядро, `DanceLab.Core/Flow`): имена шагов и правило суффикса `.Stop`; `FlowState.Play(step)`.
- `Targets` (ядро, `DanceLab.Core/Flow`): единый список имён целей нажатия (принцип 7 родительского контракта): `PlayPause`, `PauseCameraScreen`, `PauseViewsScreen`, `PauseSecondRow`, `PauseMainRow`, `PauseScreensClose`, `PauseViewsClose`, `StopPreview`; составные цели строятся функциями с аргументом: `PauseCamera(cNN)`, `PauseSecond(n)`, `PauseViewsCount(n)`, `Camera(cNN)` — вид `имя:аргумент`.
- Составные цели в таблице: строка задаётся ключом с префиксом `имя:`; машина ищет точный ключ, затем (для `Press`) ключ по префиксу до последнего двоеточия включительно; действие получает полный `TargetId` (имя и аргумент). Цели без двоеточия работают как раньше.
- `CommandKind` дополняется видами-событиями: `CountdownTick`, `StartPoseHeld`, `PlaybackEnded`, `StopPoseFired`; `UserInput` принимает их только с источником `Program`.
- `FlowEdge` получает список допустимых исходов (кроме первого): сверка после действия допускает любой из них, журнал пишет фактический.
- `PlayerFlow`: строки ступени `Play` по таблице выше; строки с `*` задаются одним описанием на оба варианта суффикса; строка-мост `LegacyShake` и корневой ключ с пустым шагом снимаются задачей T111f3b0 (до неё мост остаётся: без него покачивание на ступени `Play` молчит).
- `KeyboardInput` (переходник): `Space` → `Press: PlayPause`, `R` → `Restart`, источник `Keyboard`; строку ввода `key` командных клавиш пишет он сам (принцип 3 родительского контракта: строку ввода пишет источник), окно оставляет себе некомандные клавиши (`F4`, `F11`, `G`, `V`) и их строку `key`. Переходник подаёт команды, только когда автомат на ступени `Play`; вне её окно сохраняет сегодняшние обработчики `Space` и `R` (S12: клавиши дублируют кнопки окна, которые работают и в библиотеке, — пауза носителя и «Сначала»), пока шаги экранов до игры не войдут в таблицу (T111f4). Режим оформления переходник не проверяет: как сегодня, клавиши работают и в отладочном, и в игровом.

### Поверхность хода фичи попытки

`IAttemptFlow` — внутренний интерфейс, объявленный в файле фичи попытки рядом с `IAttemptActions`; реализует окно и передаёт фиче в конструкторе (новый параметр конструктора; зависимость направлена от окна к фиче, как у `IAttemptActions`).

| Член | Этап | Что делает |
|---|---|---|
| `void Emit(CommandKind kind, string targetId)` | T111f3b4 | подаёт событие попытки в автомат с источником `Program` |
| `string Step { get; }` | T111f3c1 | текущий шаг ступени `Play` у автомата (имя без `Play.`); вне ступени `Play` — пустая строка |
| `void Jump(string step)` | T111f3c1 | запись шага автомата: тот же единственный метод записи `FlowMachine.Jump`, что у водителей проверок; строку журнала не пишет |

Фича поля шага не держит: шаг хранит только автомат, `Jump` — единственная запись. Строку перехода `flow` пишет координатор после действия таблицы; программные переходы окна пишет `NoteProgram` (образец `MainWindow.Login.cs`). Второго писателя строки `flow` нет.

### Изменения существующего API

- `FlowCoordinator`: линза состояния на ступени `Play` возвращает именованный шаг по правилу выше (T111f3b0); после действия сверяет фактический шаг с допустимыми исходами строки. На T111f3c1 линза снимается: перед командой координатор не пересинхронизирует автомат по окну, фактический шаг читается у автомата; `NoteProgram` кроме строки журнала пишет переход в автомат тем же `Jump`.
- `IAttemptView` (фича попытки → вид): добавляются операции экранов паузы `OpenPauseViews`, `ClosePauseViewsToCamera`, `OpenPauseSecondRow`, `OpenPauseMainRow`, `TurnPauseCameraPage`.
- `GameChrome`: кнопки и затемнения экранов ракурсов паузы перестают звать свои методы экрана напрямую и поднимают события (`PauseViewsScreenClick`, `PauseSecondRowClick`, `PauseMainRowClick`, `PauseScreensCloseClick`, `PauseViewsCloseClick`, `PauseCameraPicked`, `PauseSecondPicked`, `PauseViewsCountSelected`); окно подаёт по ним команды `Press`.
- `VoiceInput`: голосовые команды паузы и итогов («продолжить», «сначала», «старт», «к трекам», «ракурс N», «два ракурса», «один ракурс», «дальше», «назад» на экране положений) идут командами через общий вход; из `LegacyVoiceCommand` эти ветки удаляются. Голосовые «нет» и «назад» остаются прежним маршрутом до решения владельца (заметка в задаче T111f2b2 родительского контракта).
- `GestureInput`: покачивание на ступени `Play` идёт командой `Cancel` в настоящие строки; листание у края на экране положений — командами `PageNext`/`PagePrev`; мост `LegacyShake` снимается.
- Обработчики нажатий окна (полоса, меню паузы, итоги, «Остановить показ», «К трекам» шапки, экраны паузы) подают команды через общий вход вместо прямых вызовов фич.

### Этап T111f3c1: автомат — источник истины, фича пишет шаг

- В каждом месте, где сегодня пишутся поля-флаги хода, фича пишет шаг: `flow.Jump(<шаг>)`. Группы записей одного метода заменяются одним переходом: например, `RestartFromZero` пишет один шаг по своим условиям — ожидание позы, отсчёт или танец. Промежуточные состояния, которые сегодня читаются внутри метода (носитель на паузе до отсчёта в `StartAttempt`), — тоже шаг (`Paused`). Правило для всех методов: группа записей флагов одного метода схлопывается в один переход по условиям метода. Граница: шаг пишется, только пока автомат на ступени `Play`. Методы `IAttemptActions`, которые зовутся и вне её (`ResetForNewRecord`, `Hold`, `HoldAtZero`, `ResumeOrHold`, `PreviewEnded`, вход `BeginPreview`), вне ступени пишут только данные о носителе — пауза носителя в библиотеке и на экранах показа не шаг хода танца (T111f3c2); вход на ступень `Play` и выход из неё остаются за программными переходами окна (`NoteProgram`) и водителями проверок.
- Поля-флаги на этом этапе остаются полями, но пишутся только рядом с переходом и только в фиче (уточнение 22.12.2026 по разбору архитектурного критика `arch-critic-attempt-feature-wave2.md`: после выноса сущностей «управление воспроизведением» и «отсчёт и рестарт», который этап T111f3c2 ставит раньше себя, писателями флагов остаются методы этих сущностей, рядом со своим переходом, через держатель `PlayState`; файл фичи держит границу: `StepTo`, `StepByFlags`, `StagePlay`; сверка «шаг автомата = линза(поля)» в `AttemptFlow.Jump` остаётся). Сверка на каждом переходе: правило линзы (десять строк выше) остаётся чистой функцией; реализация `Jump` в окне после записи сверяет «шаг автомата = линза(поля)» (всегда, не только в прогонах); при расхождении окно сообщает его координатору (`FlowCoordinator.NoteFlagMismatch(<шаг линзы>)`), и строку `flow` с окончанием «; флаги разошлись: <шаг>» пишет координатор — писатель строки `flow` остаётся один.
- `IGameChecks`: установщики `SetPaused`, `SetPreviewMode`, `SetCountdownRemaining` снимаются; водители проверок и снимков переводятся на `Jump(FlowState.Play(step))` (задача T111f5a2 родительского контракта).
- Линза на ступени `Play` снимается как пересинхронизация: координатор больше не выравнивает автомат по окну перед командой и читает шаг у автомата. Чистая функция правила остаётся (сверка и программные входы): на программном входе (`NoteProgram`) окно вычисляет шаг входа последним вызовом функции по уже записанным флагам.

### Этап T111f3c2: поля — производные

- Поля `paused`, `pauseMenuOpen`, `finalShown`, `previewMode`, `startGate`, `resumeCountdown`, `stopPoseRollback` становятся свойствами только для чтения, производными от шага; `countdownRemaining` остаётся счётчиком (данные), но значим только на `Countdown` и `Prepare`.
- Пауза носителя вне ступени `Play` (носитель стоит или идёт в библиотеке) — не шаг хода танца: остаётся данным о носителе и в этом этапе отделяется от флага `paused`.
- Задача режется на части после T111f3c1 и выноса сущностей «отсчёт и рестарт» и «управление воспроизведением» (перечень сущностей `AttemptFeature.cs` в родительском контракте): их методы переписываются один раз — сразу с переходами и без полей-флагов. Замечание критика о пределе метода в 80 строк (`RestartFromZero` — 166 строк, `TogglePlay` — 84) закрывается этим выносом: T111f3c1 методов не удлиняет (группы записей схлопываются в переходы).

### Интеграция

- Журнал: каждая строка таблицы — переход автомата; запись `flow` получает имена вида `Play.PauseMenu.Stop → Play.Prepare; Gesture; PauseResume`; при исходе, отличном от ожидаемого, пишется фактический.
- Проверки: водители `ui`, `duo`, `catalog` проходят без строк `flow` с «окно осталось» и «флаги разошлись» — доказательство, что таблица и код согласованы на каждом шаге.

### Отличия от сегодняшнего поведения

- «К трекам» шапки на итогах сегодня зовёт `BackToLibrary` напрямую и не снимает отметку итогов; по таблице обе кнопки («К трекам» карточки и шапки) ведут действие `LeaveFinal`, которое отметку снимает. Видимой разницы нет: отметка снимается на любом следующем пуске.
- Строка `flow` для жеста по кнопке-цели до T111f5d2 пишется с источником `Pointer` (жест и щелчок зовут один обработчик окна); строку ввода `gesture` пишет `GestureInput` как сегодня.
- Голосовые «ракурс N» и «два/один ракурс» сегодня работают и в показе записи, поставленном на паузу кнопкой «Старт» (микрофон там слушает). По таблице на шаге `Preview` этих строк нет — голос молчит: шаг `Preview` не делится на паузу и показ, а строки на весь шаг значили бы смену ракурса голосом во время идущего показа, чего сегодня нет. Вопрос владельцу — в конце контракта.
- Голосовое «сначала» на итоговой карточке сегодня молчит (прежняя ветка требовала паузы трека без итога). По таблице строка `Final | Restart` → `AttemptRestart` есть — голос повторяет попытку, как клавиша R и кнопка «Сначала» (T111f3b2). Сохранено по таблице; на остальных шагах без прослушивания (отсчёты, танец, идущий показ) поведение то же, что было: микрофон на ступени `Play` слушает только на паузе без отсчёта.

### Out of scope

- Кнопки с объявленными командами — T111f5d2; шаги экранов до игры — T111f4; программные переходы из карточки записи (загрузка записи поверх попытки) — записываются, но не таблицируются.
- Голосовые «нет» и «назад» как общая навигация — до решения владельца.
- Правила носителей (конец музыки, защита часов, второй носитель) — внутри действий, не в таблице.
- «Пауза планшета без меню» как отдельный экран: шаг `Paused` описывает состояние, новых экранов нет.

### Вопросы владельцу (не блокируют: принято «сохранить как есть»)

- Кнопка «Старт» нижней полосы во время показа сегодня при сенсорной сессии или демо ставит показ на паузу (продолжить показ нельзя, только «Остановить показ»), а без сессии запускает отсчёт поверх показа (по чтению кода, прогоном не подтверждено). Сохранено. Нужно ли, чтобы в показе кнопка ничего не делала?
- `Space` на итогах, если носитель не на конце, продолжает танец под итоговой карточкой; дойдя до конца, танец показывает итоги снова (и, судя по коду, записывает их в историю ещё раз — не подтверждено). Сохранено. Нужно ли иное?
- Голосовой «ракурс N» и «два/один ракурс» в показе записи, поставленном на паузу кнопкой «Старт»: сегодня работают, по таблице молчат (строк на шаге `Preview` нет). Сохранено молчание. Нужно ли, чтобы голос менял ракурс и число ракурсов в показе (тогда строки добавляются на весь шаг `Preview`)?

---

## Tasks

- [x] T111f3a1 Ядро, подготовка: `PlaySteps`, `Targets` и составные цели, события в `CommandKind`, допустимые исходы `FlowEdge`, подбор строки по префиксу цели, тесты ядра. Строк таблицы не добавляет; строка-мост `LegacyShake` и корневой ключ остаются до T111f3b0. Сделано 21.12.2026 (f9e8a4f): `src/DanceLab.Core/Flow/PlaySteps.cs` (76 строк кода), `Targets.cs` (35), `FlowModel.cs` 56 → 61, `FlowMachine.cs` 32 → 53; тесты ядра — `PlayStepsTests` (8 фактов), `TargetsTests` (3), `FlowMachineTargetsTests` (5), `FlowEdgeTests` (3); Core 515 → 534; сборка 0/0; после влива прогоны ui 189, duo 124 без отказов. Принято первым контуром и критиком партии 14 (`knowledge/status/reports/critic-night14.md`).
- [x] T111f3a2 Ядро, таблица: строки ступени `Play` (строки с `*` — одним описанием на оба варианта суффикса; 118 строк ядра), тесты полноты (у каждого шага ровно строки из контракта, все исходы — существующие шаги или экраны до игры; составные цели; суффикс `.Stop`); в окне регистрируются действия строк `Cancel` ступени `Play` (`PauseResume`, `PauseCameraClose`, `PauseViewsClose`), чтобы проверка проводки «действия строк `Confirm` и `Cancel` зарегистрированы» оставалась верной. Сделано 21.12.2026 (e92d301): в `PlayerFlow.Play.cs` — помощники строк (клетка, токены исходов, `AddRow` и `AddPauseRow` — строка с `*` одним описанием на оба варианта суффикса; 124 строки кода); части `PlayerFlow.PlayStart.cs` (48), `PlayerFlow.PlayPause.cs` (30), `PlayerFlow.PlayScreens.cs` (37) — 75 описаний, 118 строк ядра; сверка первым контуром ведущего (независимый разбор кода против машинного списка контракта: 118 из 118) и критиком (таблица контракта и таблица в коде — недостающих 0, лишних 0); тесты ядра: `PlayTableTests` (4 факта: полнота против буквального списка `PlayTableContract` — 118 строк, числа 39 и 38, все исходы — существующие состояния, `AlsoTo` без ожидаемого исхода), `FlowTests` — числа 39 и 38, `FlowMachineTargetsTests` — факт точного ключа с двоеточием против префикса; в окне зарегистрированы три действия строк `Cancel`; Core 534 → 539; сборка 0/0; после влива прогоны ui 189, duo 124 без отказов. Принято первым контуром и критиком партии 15 (`knowledge/status/reports/critic-night15.md`).
- [x] T111f3b0 Координатор: линза именованных шагов (`PlayLens` — чистая функция правила в ядре с записью значений флагов `PlayFlags`; запись собирает окно), регистрация остальных действий ступени `Play` существующими методами (тонкие методы экранов паузы с операциями `IAttemptView` — T111f3b3), сверка с допустимыми исходами, `UserInput` пропускает виды-события только от `Program`; мост `LegacyShake` снят (все его ветки покрыты настоящими строками `Cancel`). Доказательство — прогоны `ui`, `duo` без расхождений. Сделано 21.12.2026 в двух частях. 15d5d7b — ядро: `src/DanceLab.Core/Flow/PlayLens.cs` (62 строки кода): запись `PlayFlags` из десяти флагов и `PlayLens.StepOf` — десять строк правила по порядку, суффикс `.Stop` на четырёх шагах паузы по отметке отката; тесты ядра `PlayLensTests` (11 фактов, 87 строк кода) и `PlayLensOrderTests` (7 фактов, 141); Core 539 → 557. 54071ed — окно: `MainWindow.Input.cs` читает шаг линзой и регистрирует 14 действий ступени `Play` существующими методами (тонкие методы экранов паузы `PauseViewsOpen`, `PauseSecondRowOpen`, `PauseMainRow`, `PauseCameraPage` — T111f3b3); координатор сверяет фактическое состояние окна с ожидаемым или одним из допустимых исходов строки — для этого `FlowStep` получил член `AlsoTo`, а `FlowMachine.Send` передаёт его из строки; `UserInput` принимает виды-события только от `Program`; строка-мост и корневой ключ сняты: 38 состояний, 37 ключей, таблица ступени `Play` не менялась (118 строк); тесты: `FlowTests` — 14 фактов, `PlayTableTests` — 5, новый `FlowCoordinatorOutcomeTests` — 4, `UserInputTests` — 7; View 609 → 615, Core 557; в diff 14 файлов. Принято первым контуром и критиком партии 16 (`knowledge/status/reports/critic-night16.md`); после влива прогоны 68 (duo 124, ui 189, catalog 40) без отказов и без расхождений.
- [x] T111f3b1 Клавиатура и кнопки окна: `KeyboardInput` (`Space`, `R`, строка `key`), обработчики полосы, меню паузы, итогов, показа и шапки подают команды; `PreviewKeyDown` окна оставляет некомандные клавиши. Сделано 21.12.2026 (5fc60e3): новый переходник `tools/player_trial/Input/KeyboardInput.cs` (31 строка кода); в `MainWindow.cs` (1189 → 1199) 12 подписок кнопок подают команды с источником `Pointer` (нижняя полоса, меню паузы, итоги, «Остановить показ», «К трекам» шапки), `PreviewKeyDown` оставляет себе `F4`, `F11`, `G`, `V`, а `Space` и `R` на ступени `Play` идут через переходник и таблицу, вне её окно сохраняет прежние обработчики (S12); тесты вида — новый `KeyboardInputTests` (4 факта: строка `key` и команда от `Space` и от `R`, строка без команды, маршалер ровно один раз); View 615 → 619; экраны ракурсов паузы не тронуты (T111f3b3). Принято первым контуром и критиком партии 17 (`knowledge/status/reports/critic-night17.md`, 12 из 12 пунктов); после влива прогон 69 (duo 124, ui 189, catalog 40) без отказов и без расхождений.
- [x] T111f3b2 Голос: команды паузы и итогов через `VoiceInput`, ветки `LegacyVoiceCommand` удалены; голосовые «ракурс N», «два/один ракурс» и листание идут по строкам пауз и ожидания позы (редакция 4). Сделано 21.12.2026 (e7c2c1e): `Input/VoiceInput.cs` (56 → 103 строки кода) — пятый параметр конструктора `Func<bool> onPlayStage` и таблица `PlayCommandOf` («продолжить» → `Resume`, «сначала» → `Restart`, «старт» → `Start`, «к трекам» → `ToTracks`, листание → `PageNext` и `PagePrev`, «ракурс N» → `Press: Camera:<cNN>`, «два ракурса» и «один ракурс» → `Press: PauseViewsCount:<n>`; источник каждой команды — `Voice`); в `MainWindow.Input.cs` (764 → 734) из `LegacyVoiceCommand` удалены восемь веток, остались голосовое «назад» и команды экранов до игры; тесты вида — новый `VoiceInputPlayTests` (5 фактов, 136 строк кода); View 639 → 644. Принято первым контуром и критиком партии 19 (`knowledge/status/reports/critic-night19.md`, 21 из 21 пункта); после влива прогон 71 (duo 124, ui 189, catalog 40) без отказов и без расхождений.
- [x] T111f3b3 Экраны ракурсов паузы: кнопки и затемнения поднимают события, операции `IAttemptView`, тонкие методы фичи попытки, листание у края командами. Сделано 21.12.2026 (6642f7f): `GameChrome.cs` (1328 → 1331) — пять новых событий (`PauseViewsScreenClick`, `PauseSecondRowClick`, `PauseMainRowClick`, `PauseScreensCloseClick`, `PauseViewsCloseClick`), выбор положения больше не закрывает экран сам; `AttemptFeature.cs` (1205 → 1215) — пять членов `IAttemptView` (`OpenPauseViews`, `ClosePauseViewsToCamera`, `OpenPauseSecondRow`, `OpenPauseMainRow`, `TurnPauseCameraPage`) и пять тонких методов; окно — восемь подписок экранов подают команды `Press` с источником `Pointer`, зарегистрированы последние четыре действия ступени `Play` (`PauseViewsOpen`, `PauseSecondRowOpen`, `PauseMainRow`, `PauseCameraPage`); `Input/GestureInput.cs` (103 → 111) — `TurnPage(int delta)` командами `PageNext` и `PagePrev`; `MainWindow.Input.cs` 756 → 764, `MainWindow.cs` 1199 → 1196; тесты вида — новые `AttemptPauseScreensTests` (6 фактов), `GestureInputPagingTests` (3), `MainWindowPlayWiringTests` (2: после создания окна зарегистрированы все 118 строк ступени `Play`; нажатие «Ракурсы ›» даёт строку `flow` с `Press [PauseViewsScreen]` от `Pointer`); View 619 → 630; в diff 12 файлов. Принято первым контуром и критиком партии 18 (`knowledge/status/reports/critic-night18.md`: 11 пунктов подтверждены, неточность в формулировке одного пункта чек-листа ведущего — код и таблица согласованы); после влива прогон 70 (duo 124, ui 189, catalog 40) без отказов и без расхождений.
- [x] T111f3b4 События попытки: `IAttemptFlow` (объявление в файле фичи, реализация окна, параметр конструктора фичи); `CountdownTick`, `StartPoseHeld`, `PlaybackEnded`, `StopPoseFired` подаются через `IAttemptFlow.Emit` вместо прямых вызовов. Вместе с ними — три строки редакции 4 в ядре (121 строка) и действие `CountdownRestart` как выход из ожидания позы. Сделано 21.12.2026 (5e2a9b9): в `AttemptFeature.cs` (1215 → 1226) объявлен `IAttemptFlow` (`Emit`, последний параметр конструктора), тик ожидания позы подаёт `StartPoseHeld`, тик позы остановки — `StopPoseFired` с номером игрока в цели, прежние строки места удержания перенесены слово в слово в `CountdownRestart()`; окно — новый `Flow/AttemptFlow.cs` (17 строк кода), пересылки `CountdownTick()` и `FinishPlayback()` подают события `CountdownTick` и `PlaybackEnded`, регистрация `AttemptFinish` зовёт метод фичи напрямую (пересылка окна теперь подаёт событие — иначе цикл), драйвер истории 9a — тоже (ступень до игры, строки нет); ядро — три строки редакции 4 в `PlayerFlow.PlayStart.cs` (48 → 51), буквальный список `PlayTableContract` — 121 строка; тесты — новые `StubAttemptFlow` (14 строк кода), `AttemptFlowTests` (1 факт), `AttemptEventTests` (3 факта), `MainWindowPlayWiringTests` — 121 строка; View 635 → 639; в diff пятнадцать файлов кода и тестов и отчёт. Принято первым контуром и критиком партии 19 (`knowledge/status/reports/critic-night19.md`); после влива прогон 71 (duo 124, ui 189, catalog 40) без отказов и без расхождений.
- [ ] T111f3c1 Фича пишет шаг: `Jump` в точках записи флагов, стекло сверки «шаг = линза(поля)», установщики `IGameChecks` заменены на `Jump`, линза снята, `NoteProgram` пишет переход в автомат. Доказательство — те же прогоны и полный прогон. Сделано 21.12.2026 в трёх частях (93f4536 и поправка 8318346; 958bb15; 1da602a) — записи по частям ниже. Принято первым контуром и критиками партий 21, 22 и 24; прогоны с окном 73, 74 и 75 (duo 124, ui 189, catalog 40, pregame 724) без отказов и без окончаний «флаги разошлись» и «окно осталось»; строка flow 145 в прогонах 74 и 75 одна и та же — снятие пересинхронизации журнал не изменило. Полный прогон — в конце этапа.
  - [x] T111f3c1a, часть 1 — фича пишет шаг. Сделано 21.12.2026 (93f4536; поправка ведущего после прогона с окном — 8318346): `IAttemptFlow` получил `Step` (шаг автомата на ступени `Play`, вне ступени — пусто) и `Jump` (единственная запись шага); в фиче методы разделены на ядра без перехода и входы с одним переходом в конце группы записей (`StepTo` — шаг по условиям метода, `StepByFlags` — шаг по полям); шаг пишется, только пока автомат на ступени `Play`; окно — `Flow/AttemptFlow.cs` (17 → 33 строки кода) пишет шаг и сверяет его с линзой; `FlowCoordinator` (54 → 65) дописывает к следующей строке `flow` окончание «; флаги разошлись: <шаг>»; тесты — новые `AttemptStepTests` (9 фактов), `FlowCoordinatorMismatchTests` (2), `AttemptFlowTests` +4 факта, `AttemptFinalModeTests` (1: итог по режиму игры); `AttemptFeature.cs` 1226 → 1297; View 644 → 660. Ошибка задания ведущего, найденная прогоном с окном (duo — 3 отказа): в конце носителя итог показывался только в одиночном виде; исправлено ядром `ShowFinalOverlayByMode`. Принято первым контуром и критиком партии 21 (`knowledge/status/reports/critic-night21.md`); прогоны 72 и 73: ui 189, catalog 40, duo 124 (в прогоне 72 — три отказа до исправления), строк «флаги разошлись» и «окно осталось» — 0. Установщики `IGameChecks` заменены на постановку шага — T111f3c1b, часть 1 (ниже). Осталось во второй части: пересинхронизация линзой внутри ступени `Play` снята, `NoteProgram` пишет переход, программные входы записи пишут шаг.
  - [x] T111f3c1b, часть 1 — проверки ставят шаг, сверка перед командой. Сделано 21.12.2026 (958bb15): у `IGameChecks` сняты три установщика флагов и добавлен один член `StagePlay(step)`; в фиче `AttemptFeature.StagePlay` ставит ровно то, что писали установщики (шаг автомата не пишет); окно на ступени `Play` тем же вызовом пишет шаг автомата, вне ступени — только данные о носителе; шестнадцать мест водителей переведены (`GameShots` 10, `PreGameRegression` 4, `UiRegression` 1, `MusicRegression` 1); `FlowCoordinator.Handle` перед командой сверяет автомат с линзой без выравнивания (оба на ступени `Play` и шаги разные — окончание «; флаги разошлись: <шаг>»); тесты — новый `AttemptStageTests` (5 фактов), `FlowCoordinatorMismatchTests` +2 факта (4 всего), `AttemptFlowTests` (5 фактов), `GameChecksTests` — карта из четырёх членов; `AttemptFeature.cs` 1297 → 1308, `FlowCoordinator.cs` 65 → 70, `MainWindow.Play.cs` 181 → 186, `GameChecks.cs` 16 → 14; View 660 → 667. После влива прогон 74 (duo 124, ui 189, catalog 40, pregame 724) без отказов и без окончаний «флаги разошлись» и «окно осталось» (145 строк flow): сверка перед командой на живых прогонах расхождений не нашла. Принято первым контуром и критиком партии 22 (`knowledge/status/reports/critic-night22.md`).
  - [x] T111f3c1b, часть 2 — автомат стал источником истины на ступени `Play`. Сделано 21.12.2026 (1da602a): в `FlowCoordinator.Handle` пересинхронизация линзой снята — правило границы (автомат или линза вне ступени `Play` — автомат следует за окном; оба на `Play` — записи нет, при неравенстве замечание, команда ищется по шагу автомата); `NoteProgram` пишет переход в автомат тем же методом записи (единственный вызывающий — возврат в начало, туда передаётся состояние экрана входа); писатели шага автомата — ровно пять мест: фича (`StepTo`), водители (`StagePlay`), единая точка записи `AttemptFlow.Jump`, `NoteProgram`, граница ступени; программные входы фичи пишут шаг (`ResetForNewRecord` и `PreviewEnded` — по полям, `BeginPreview` — `Preview`; из библиотеки шаг не пишет — автомат ещё вне ступени; `LeaveToPreGame` — без записи); `FlowCoordinator.cs` 70 → 77, `AttemptFeature.cs` 1308 → 1311, `MainWindow.Input.cs` — только комментарий линзы; тесты — новые `FlowCoordinatorBoundaryTests` (3 факта), `AttemptProgramStepTests` (7), `AttemptFlowMismatchTests` (1, вынесен), обновлены `FlowCoordinatorMismatchTests`, `PlayerReturnTests` (NoteProgram пишет автомат); View 675 → 694 (вместе с T111f8l); сборка 0/0. Принято первым контуром и критиком партии 24 (`knowledge/status/reports/critic-night24.md`: все 12 пунктов). Остаток: линза (`ReadFlowState`) остаётся сверкой «шаг автомата = линза(поля)» на ступени `Play` и вычислением шага на границе — снимается в T111f5d вместе с последним писателем экранов до игры; `ResumeOrHold` и `HoldAtZero` (обработчик открытия носителя) пишут флаг паузы вне фичи — на живых прогонах расхождений не дают, закрываются этапом T111f3c2 (поля — производные от шага).
- [ ] T111f3c2 Поля — производные от шага (проект частей и решения ведущего 22.12.2026 — в подстроках); режется на части после T111f3c1 и выноса сущностей «отсчёт и рестарт» и «управление воспроизведением».
  - [x] T111f3c2a, ядро: признаки шага `PlaySteps.CarrierHalted` (носитель стоит: всякий шаг, кроме `Playing` и `Preview`) и `PlaySteps.IsMenuLayer` (шаг слоя меню паузы: `PauseMenu`, `PauseCamera`, `PauseViews`, с суффиксом и без). Сделано 22.12.2026 (80f509c): только добавление, `PlaySteps.cs` 76 → 85 строк кода, тесты `PlayStepPredicatesTests` (2 факта); принята по второму контуру 22.12.2026 (критик партии 30, critic-night30.md, пункт 6; Core 590).
  - [ ] T111f3c2b, держатель и код. Проект ведущего 22.12.2026 переработан по разбору архитектурного критика (`knowledge/status/reports/arch-critic-play-states-c2.md`: вердикт «принять с замечаниями»; четыре замечания к чистому выводу всех семи признаков из шага закрываются проектом ниже). Одна задача: продукт и правки тестов вместе, потому что смена держателя ломает компиляцию тестов. Инвентаризация читателей и писателей (22.12.2026): прямых записей вне фичи нет, все записи идут командами `IAttemptActions`, методом проверок `IGameChecks.StagePlay` и методами фичи и двух сущностей:
    - Шаг для признаков читается с учётом ступени окна: на ступени `Play` это имя шага автомата, вне её пустая строка. Шага автомата одного недостаточно: после смены ступени окном автомат догоняет только на следующей команде, и после выхода из показа признак «показ» ещё на миг читался бы истинным.
    - Четыре признака читаются как «записанные данные или шаг» (только чтение). Записи данных стоят в тех же местах, что сегодняшний флаг, поэтому значения на всех сегодняшних путях совпадают: `Paused` (`Held`: носитель поставлен на паузу командой; либо шаг, на котором носитель стоит по `PlaySteps.CarrierHalted`: всякий шаг ступени, кроме `Playing` и `Preview`), `StartGate` (`Gate`: ожидание начальной позы запросили; либо шаг `WaitStartPose`), `PreviewMode` (`PreviewOn`: показ включили; либо шаг `Preview`), `FinalShown` (`FinalOn`: итоговая карточка показана; либо шаг `Final`). Член «или шаг» закрывает класс рассинхронизаций: признак не может сброситься на шаге, где носитель стоит (остаток, записанный в T111f3c1b, часть 2: `ResumeOrHold` и `HoldAtZero` при открытии носителя на шаге паузы).
    - Три признака читаются только из шага, их записи снимаются: `ResumeCountdown` (шаг `Prepare`), `StopPoseRollback` (суффикс `.Stop` у шага), `PauseMenuOpen` (шаг слоя меню по `PlaySteps.IsMenuLayer`). Снятые записи заменены явными значениями в переходах: пауза позой остановки пишет шаг `PauseMenu.Stop` явно; промежуточный шаг старта попытки и шаг загрузки записи помечают откат и меню закрытыми; закрытие меню помечает меню закрытым. Правило пометок: в `StepByFlags(PlayFlags)` помечаются только те члены, которые группа в том же методе задала операцией вида.
    - Продолжение по концу отсчёта «Приготовиться» получает свой вход `ResumeAfterPrepareCountdown` (то же ядро, что `TogglePlay`, без охраны «отсчёт не перебивается»). Отметка отсчёта теперь читается из шага `Prepare`, который в этот момент ещё не сменён, и прежний внутренний вызов `TogglePlay` возвращался бы по охране (замечание 1 разбора, блокирующее).
    - `Outcome` остаётся без изменений: правила «показ и итог сильнее заданного шага» читают признаки держателя и дают прежний шаг на всех сегодняшних состояниях (в том числе шаг `Final` остаётся, когда танец пущен под итоговой карточкой). Порядок обновления кнопки и чтения часов внутри ядра рестарта не меняется (замечания 2–4 разбора к чистому проекту снимаются).
    - Данные попытки в держателе: `CountdownRemaining` (счётчик), `Held`, `Gate`, `PreviewOn`, `FinalOn` и прежние `FinalDurationSec`, `LastUserSeen`, `LivePose01`, `LivePoseValid`. Владелец данных: держатель `PlayState` фичи попытки (группа флагов хода по правилу 10 шаблона выноса); переноса в `MediaFeature` не требуется.
    - Отличия от сегодняшнего поведения (вид игроку не меняют): (1) `Paused` на шаге, где носитель стоит, читается истинным и в тех состояниях, где сегодняшний флаг сброшен против шага (сегодня такие состояния дают окончание «флаги разошлись» до следующего перехода); других отличий нет: целевые шаги переходов и порядок чтений те же, что сегодня.
    - Тесты: записи трёх снятых признаков в тестах заменяются установкой шага у заглушки `StubAttemptFlow` (заглушка, как настоящий автомат, запоминает шаг при `Jump`); записи четырёх данных идут в данные держателя; `PlayStateTests` переписываются под признаки, данные, учёт ступени и `Flags`. Проверки: тесты затронутых частей, прогоны с окном по влиянию (`ui`: путь «Приготовиться», меню, поза остановки; `duo`: рестарт вдвоём; `media`: конец показа и старт в показе; `pregame`: открытие носителя, загрузка записи, «К трекам»; `music`: продолжение после конца файла), отсутствие окончаний «флаги разошлись» и «окно осталось»; полный прогон в конце этапа.
