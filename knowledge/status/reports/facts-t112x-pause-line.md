# T112x: факты о строке тик-пауза-второго

Статус: готов (2026-12-29)

## Факты

### 1. Строка, метод, условие, цепочка вызовов

Запись выполняет tools/player/Features/SpeedSoundController.cs:176: `host.RestartDiag("тик-пауза-второго", string.Empty);`. Метод RestartDiag, сигнатура `void RestartDiag(string who, string extra)`; для SpeedSoundController это член интерфейса IMediaHost (объявление tools/player/Features/MediaHost.cs:21, реализация окна в tools/player/MainWindow.Media.cs:49). Текст строки собирает TrackClock.RestartDiag (tools/player/TrackClock.cs:85-96): «диаг R#» + номер прогона + « dt=» + секунды секундомера + имя + extra; у этой строки extra пустой, готовый вид «диаг R#2 dt=0.979 тик-пауза-второго».

Условие: внутри TrackSpeedSound (объявление SpeedSoundController.cs:155) после раннего выхода, когда подготовленный звук не активен или ещё не открылся (строки 169-172), строка пишется при условии строки 174 `if (!host.MediaOk || Attempt.CarrierHalted || host.MusicEnded)`, следом второй носитель ставится на паузу (строка 177).

Цепочка вызовов на каждом тике: таймер окна (tools/player/MainWindow.cs:342, `timer.Tick += (s, e) => OnTick();`) → OnTick (tools/player/MainWindow.Startup.cs:44, TickCore на строке 49) → TickCore (MainWindow.Startup.cs:58) → TrackSpeedSound окна (MainWindow.Startup.cs:74) → tools/player/MainWindow.Media.cs:37 (`private void TrackSpeedSound() => mediaFeature.TrackSpeedSound();`) → tools/player/Features/MediaFeature.cs:156 (`internal void TrackSpeedSound() => speed.TrackSpeedSound();`) → SpeedSoundController.TrackSpeedSound, строка 176.

В журнал строка попадает только при активном канале диагностики: RestartDiagActive (tools/player/MainWindow.cs:351-352) требует режима регрессии и флага DiagForced либо секундомер рестарта не старше 2 секунд; при неактивном канале TrackClock.RestartDiag сразу возвращается (TrackClock.cs:87-90). Флаг DiagForced хранится в RestartState.DiagForced (tools/player/Attempt/RestartState.cs:40), ставит и снимает его сегмент UiGameScreensRegression (tools/player/Regression/UiRegression.cs:125 и 132).

### 2. Состояние паузы второго носителя

Состояние, по которому второй носитель ставится на паузу, это данные носителя CarrierState.Halted: поле `public bool Halted { get; set; }` типа bool в tools/player/Features/CarrierState.cs:40. В SpeedSoundController оно читается через Attempt.CarrierHalted: интерфейс IAttemptActions.CarrierHalted (tools/player/Attempt/IAttemptActions.cs:17), реализация tools/player/Features/AttemptFeature.cs:507 (`bool IAttemptActions.CarrierHalted => carrierState.Halted;`). Пишут поле: сеттер IAttemptCommandsHost.CarrierHalted (tools/player/Features/AttemptOpsHost.cs:190), через который пишут AttemptFlowCommands.ResetForNewRecord (tools/player/Features/AttemptFlowCommands.cs:71), ResumeOrHold (там же строка 126), HoldAtZero (строка 141), ApplyStepToCarrier (строка 155); метод IAttemptActions.Hold (tools/player/Features/AttemptFeature.cs:508, ставит true); tools/player/Features/AttemptStageOps.cs:74 (значение по шагу автомата). События или метода «пауза сменилась» нет: поиск HaltedChanged, PauseChanged, OnPauseChanged и «смена паузы» по tools/player не дал совпадений. В tools/player/Features/CarrierEvents.cs только обработчики открытия носителей с диагностикой (строки 108, 137, 197), событий паузы там нет. Ближайший след смены: ResumeOrHold и HoldAtZero перед записью поля ставят причину журнала (AttemptFlowCommands.cs:123 и 139), но причины «смена ракурса» и «носитель открыт», отдельного уведомления о смене паузы они не дают.

### 3. Кто читает или ищет строку

Литерал «тик-пауза-второго» в коде tools/player и tests встречается один раз, только в месте записи (SpeedSoundController.cs:176); поиск вёл скрипт C:/work/dancelab/.pm/out/t112x-search.cjs (печатает путь, номер строки и первые 80 символов). Читателей этой строки в коде нет.

По идентификатору RestartDiag канал пишут: SpeedSoundController.cs:165, 176, 185; CarrierEvents.cs:108, 137, 197; Attempt/CarrierOps.cs:53; Attempt/RestartMedia.cs:65 и 82; Attempt/AttemptRestart.cs:226; Attempt/PrepareCountdown.cs:62; Features/AttemptStopPoseOps.cs:141; TrackClock.cs:174; Features/SecondViewController.cs:132; накопитель и формат строки в TrackClock.cs:85-96; пробросы хостов CarrierWindowHost.cs:64, MainWindow.Media.cs:49, MainWindow.Views.cs:61, MainWindow.Play.cs:225, MainWindow.Startup.cs:203, Features/AttemptOwnerHost.cs:104, 144, 166, Features/AttemptOpsHost.cs:113 и 147. Накопитель RestartDiagLines читает только регрессия: UiRegression.cs:275-279 печатает все строки канала в журнал набора ui со словом «диаг-рестарт: строки канала RestartDiag за прогон ui». Тесты работают с каналом через заглушки и проверки: TrackClockTests.cs:118-129, AttemptRestartTests.cs:144-160 (проверка префикса «диаг R#» на строке 145), CarrierEventsTests.cs:81-83, CarrierEventsDiagTests.cs, RestartOwnerStub.cs:40, AttemptStopPoseOpsTests.cs:45; ни один тест не ищет «тик-пауза-второго».

### 4. Счёт в журнале прогона ui

Файл C:/work/dancelab/data/preview/trial-regress-ui.log, скрипт C:/work/dancelab/.pm/out/t112x-log.cjs. Строк с «тик-пауза-второго»: 463. Примеры:
[21:00:20.661] диаг R#2 dt=0.979 тик-пауза-второго
[21:00:20.662] диаг R#2 dt=1.030 тик-пауза-второго
[21:00:20.662] диаг R#2 dt=1.078 тик-пауза-второго
Диагностических строк рестарта с «диаг R#» в том же файле: 685, из них 463 несут этот текст. Замечание к формулировке брифа: в начале сырой строки стоит префикс времени вида [21:00:20.661], поэтому буквальное «начинаются с» выполняется только после снятия этого префикса.

### 5. Спека журнала

В specs/player/debug-journal.md строка «тик-пауза-второго» и канал RestartDiag не упоминаются: это канал диагностики регрессии, а не строки SessionJournal, и контракта на него в спеке журнала нет. Правила о строках, которые пишутся каждый тик: не-цель «Положение курсора каждым тиком без события: тридцать строк в секунду» (строка 45 спеки); наблюдатель Watch пишет строку state только тому, кто изменился с прошлой записи (строка 95); строка debug не повторяется подряд (строка 99); sensor не чаще раза в секунду (строка 105, также S5 на строке 22). Правила в точной формулировке «строка пишется по смене состояния» как отдельного пункта нет, его суть распределена по строкам 95 и 45; про паузу прямо сказано на строке 138: наблюдатели paused и final сняты, смены паузы пишутся строками flow.

### 6. Размер и границы метода

node C:/work/dancelab/.pm/locfile.cjs на этом файле печатает первое число 182 (код без комментариев и пустых строк; сырых строк в файле 259). Метод вокруг строки 176: TrackSpeedSound, объявление на строке 155, открывающая скобка 156, закрывающая 197. Ближайший if-блок: открывающая строка 174, закрывающая 179.

## Не подтвердил

- Событие или метод, вызываемый при смене паузы второго носителя, не нашёл: ни в Features/CarrierEvents.cs, ни в контроллере носителя такого нет (вторая половина вопроса 2).
- Правила спеки с точной формулировкой «строка пишется по смене состояния» в specs/player/debug-journal.md нет; ближайшие формулировки перечислены в факте 5 (вопрос 5).

## Заметки

- Примеры из факта 4 показывают dt=0.979, 1.030 и 1.078 в строках, записанных в пределах одной миллисекунды: во время паузы строка пишется каждым тиком подряд, и значения dt в примерах относятся к разным рестартам канала, а не к одним суткам секундомера.
- Соседние строки того же канала в TrackSpeedSound: «тик-пуск-второго» (SpeedSoundController.cs:165) и «тик-поправка» (строка 185), они тоже пишутся через RestartDiag при своём условии на каждом тике.
- Флаг DiagForced включён только на время сегмента UiGameScreensRegression (UiRegression.cs:121-133), поэтому все 463 строки относятся к этому сегменту прогона.
