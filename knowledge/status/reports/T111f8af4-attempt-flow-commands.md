# T111f8af4: фича попытки, шаг 4 (команды автомата)

Дата: 25.12.2026
Статус: в работе

## План

- Прочитать AttemptFeature.cs, образцы (AttemptStopPoseOps, AttemptStartGateOps, AttemptLiveRun), факты Г11.
- Вынести 7 явных реализаций IAttemptActions в AttemptFlowCommands (internal sealed, IAttemptCommandsHost).
- Переходники во фиче, снятие членов без читателей.
- Тесты AttemptFlowCommandsTests.cs (5-7 фактов).
- Проверка copy_check.sh af4-commands af4.

## Разбор исходного файла

`tools/player_trial/Features/AttemptFeature.cs`: 445 строк кода. Вынос по частному брифу: семь
тел явных реализаций IAttemptActions в один тип AttemptFlowCommands (Features/AttemptFlowCommands.cs,
internal sealed, поверхность IAttemptCommandsHost, вид IAttemptView).

Член | Строки файла | Обязанность | Зависит
ResetForNewRecord | 641-647 | новая запись: носитель идёт, меню закрыто, таймер и трекеры позы сброшены | carrierState.Halted, SetPauseMenuCore, countdownTimer, ResetStopPoseTrackers
LeaveToPreGame | 649-656 | уход в библиотеку: сброс удержания, показ и меню закрыты, таймер остановлен | ResetStartGateHold, game.SetPreview, SetPauseMenuCore, ClosePauseCameraScreensCore, countdownTimer
BeginPreview | 658-671 | вход в показ: программный шаг Preview, скрытие вуали и меню, отсчёт в ноль, трекеры сброшены, носитель с нуля | flow.NoteProgram, HideFinalOverlayCore, SetPauseMenuCore, countdownTimer, countdownRemaining, game (4 вызова), ResetStopPoseTrackers, RestartFromZeroCore
PreviewEnded | 673-676 | конец показа: снять режим показа на виде | game.SetPreview
ResumeOrHold | 678-687 | носитель открылся после смены ракурса: продолжить или удержать, причина в журнал | carrierState.Halted, journal.Reason
HoldAtZero | 689-698 | носитель открылся в ожидании: держать на нуле, причина в журнал | flags.StartGate, carrierState.Halted, journal.Reason
ApplyStepToCarrier | 700-705 | применить шаг автомата к носителю (C1c-2) | flags.Paused, carrierState.Halted

Остаётся в исходном файле: всё прочее (владельцы ядер playback/restart/finalOverlay/pauseScreens,
гарды, переходники, явные поверхности IPlaybackOwner/IRestartOwner/чужих сущностей); повторы
входов IAttemptActions (UpdatePlayButton, StartAttempt, HideFinalOverlay и другие из Г11) не
трогаются: их снимает следующий шаг цепочки (перевод зовущих).

Поверхность IAttemptCommandsHost (только то, что читают и пишут тела): NoteProgram (канал событий
с программной записью), CarrierHalted (чтение и запись), StartGate (флаг ожидания начальной позы),
Paused (признак паузы хода для ApplyStepToCarrier; в перечне брифа не назван, но тела его читают),
CountdownRemaining (запись), Journal (журнал с причинами), CountdownTimer (таймер отсчёта), ядра:
RestartFromZeroCore, SetPauseMenuCore, HideFinalOverlayCore, ResetStopPoseTrackers,
ResetStartGateHold, ClosePauseCameraScreensCore. Объекты-состояния конструктором не нужны: всё
состояние тел идёт через узкую поверхность (образцы AttemptStartGateOps/AttemptStopPoseOps).

## Сделано (промежуточно)

- Новый `tools/player_trial/Features/AttemptFlowCommands.cs` (89 строк кода): internal sealed
  AttemptFlowCommands + его узкий интерфейс IAttemptCommandsHost в том же файле; тела семи команд
  перенесены слово в слово, менялись только обращения к приватным членам (host.*, game.*).
- `tools/player_trial/Features/AttemptFeature.cs`: добавлен IAttemptCommandsHost к списку
  интерфейсов, поле commands (конструктор: new AttemptFlowCommands(this, game)), семь явных
  реализаций IAttemptActions стали однострочными переходниками, добавлен блок явных реализаций
  IAttemptCommandsHost (по одной строке через существующие пересылки).
- Проверка поиска перед созданием: имён AttemptFlowCommands / StubFlowCommandsHost нигде не было.
- Проверка рефлексии (пункт 5 брифа): `grep -rn "GetField(\"" ... | grep countdownTimer/carrierState`
  пусто: чтений полей по рефлексии нет.
- dead_fwd2 по tools/player_trial: в AttemptFeature.cs unused-пересылок нет (единственная пометка
  в чужом LoginFeature.cs:123, существовала до задачи, не тронута). Закрытых членов, потерявших
  читателей, нет: SetPauseMenuCore/HideFinalOverlayCore/RestartFromZeroCore/ClosePauseCameraScreensCore
  читают IRestartOwner и IPlaybackOwner, ResetStopPoseTrackers/ResetStartGateHold: IRestartOwner.
  Список снятых: пусто.

## Итог

### Сделано

- Сущность: `tools/player_trial/Features/AttemptFlowCommands.cs`: internal sealed
  AttemptFlowCommands (89 строк кода) + интерфейс IAttemptCommandsHost в том же файле. Тела семи
  команд автомата перенесены из AttemptFeature.cs слово в слово (ResetForNewRecord,
  LeaveToPreGame, BeginPreview, PreviewEnded, ResumeOrHold, HoldAtZero, ApplyStepToCarrier), с
  их док-комментариями и пометками; менялись только обращения к приватным членам фичи на host.*
  (порядок вызовов ядер в BeginPreview сохранён). Поверхность хоста: NoteProgram,
  CarrierHalted (get/set), StartGate, Paused, CountdownRemaining (set), Journal, CountdownTimer,
  RestartFromZeroCore, SetPauseMenuCore, HideFinalOverlayCore, ResetStopPoseTrackers,
  ResetStartGateHold, ClosePauseCameraScreensCore.
- Фича: `tools/player_trial/Features/AttemptFeature.cs`: implements IAttemptCommandsHost (13
  явных однострочных реализаций через существующие пересылки), поле commands строится в
  конструкторе, семь явных реализаций IAttemptActions стали однострочными переходниками с
  прежними сигнатурами. Повторы входов (UpdatePlayButton, StartAttempt, HideFinalOverlay и
  остальные из Г11) не тронуты.
- Тесты: `tests/DanceLab.View.Tests/AttemptFlowCommandsTests.cs`, 7 фактов (StubFlowCommandsHost
  + StubAttemptView, журнал настоящий во временном каталоге): ResetForNewRecord,
  LeaveToPreGame, BeginPreview (порядок ядер и нулевой отсчёт), ResumeOrHold (два: продолжение
  с причиной и удержание), HoldAtZero (причина «носитель открыт»), ApplyStepToCarrier.
- Размеры (строк кода, счётчик locfile):

  Файл | До | После
  Features/AttemptFeature.cs | 445 | 409
  Features/AttemptFlowCommands.cs | новый | 89
  tests/DanceLab.View.Tests/AttemptFlowCommandsTests.cs | новый | 159

- Числа тестов: Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск): совпали с ожидаемыми;
  View после 2341, 0 отказов. Число тестов вида до правок в копии не прогонялось: новых фактов 7,
  расчётное до 2334 (2341 минус 7 новых). Строки проверки `Passed!` (все четыре проекта, отказов 0,
  build exit 0, test exit 0): Core Passed! 1085, Capture Passed! 93, Voice Passed! 22,
  View Passed! 2341.
- Остаток AttemptFeature.cs 409 строк кода, ответ на «необходимо ли?»: следующий шаг цепочки
  (перевод зовущих, предложение 7 в facts-attempt-members.md) снимает около 60 однострочных
  входов; сами входы и переходники править в этой задаче запрещено (частный бриф, пункт 2).

### Неверно или неточно

- Число тестов View «до правок» не измерено: копия была правится до первого прогона; записан
  расчёт (2334 = 2341 после минус 7 новых фактов). Числа Core/Capture/Voice совпали с
  ожидаемыми брифом, что подтверждает исходный состав прогона.
- Член Paused добавлен в IAttemptCommandsHost сверх перечня частного брифа: тела ApplyStepToCarrier
  читают признак паузы хода, а правило «только то, что читают и пишут эти тела» требует его
  включить (в перечне брифа назван только флаг StartGate).

### Пропущено

- нет

Статус: готово, проверка зелёная.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка af4): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2341 (2334 и 7 новых фактов), отказов 0.
- `AttemptFlowCommands.cs` прочитан целиком, добавленные строки диффа фичи прочитаны: семь тел команд перенесены слово в слово, порядок вызовов ядер во входе в показ прежний; фича реализует поверхность `IAttemptCommandsHost` явно, по одной строке на член; семь явных реализаций стали переходниками с прежними сигнатурами.
- Отступление исполнителя принято: в поверхность добавлен член `Paused` (его читает тело применения шага к носителю).
- Замечание ведущего к следующему шагу: явные реализации поверхностей владельца и вынесенных сущностей (`IPlaybackOwner`, `IRestartOwner` и шести поверхностей шагов 1-4) занимают в фиче около 119 строк; без их отдельного держателя файл до нормы не дойдёт.
- Размеры: `AttemptFeature.cs` 445 → 409 (минус 36), `AttemptFlowCommands.cs` 89.
- Расход: 42 вызова, около 1,74 миллиона токенов (один полный прогон, зелёный).
