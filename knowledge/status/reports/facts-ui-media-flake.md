# Разведка: нестабильность проверок времени носителя в наборе ui


## Подтверждено

### 1. Три проверки и что они измеряют

Проверки 1 и 2: tools/player/Regression/UiCountdownRestartRegression.cs
- Строки 105-118: после перезапущенного отсчёта: WaitFor(!paused, 8 c), assert pos < 1.0 ("попытка стартовала с нуля"), затем фиксированная пауза Task.Delay(1500), затем assert pos > 0.5, сообщение "повторного рестарта нет: носитель ушёл с нуля за 1,5 с" (строка 117). Порог: позиция главного носителя должна превысить 0.5 с за 1.5 с при ступени 1.5 (ожидаемые 2.2-2.4 с, чистый прогон 186 дал 2.216).
- Строки 139-144: тот же узор для R в отсчёте попытки: WaitFor(!paused, 8 c), Task.Delay(1500), assert pos > 0.5, сообщение "после R в отсчёте попытки повторного рестарта нет" (строки 142-144).
- Позиция читается напрямую: window.media.Position.TotalSeconds (строки 115, 142) и window.Pos() (строка 144): MainWindow.Media.cs:39 -> MediaFeature.cs:174, то есть media.Position.TotalSeconds в формате "0.000". Часы трека для видео идут по той же позиции (TrackClock.cs:130-131).

Проверка 3: tools/player/Regression/UiGameScreensRegression.cs
- Строка 48: p0 = media.Position до нажатия F4. Строки 220-224: после сегмента экранов фиксированная пауза Task.Delay(1200), delta0 = pos - p0, assert 0.5 <= delta0 <= 5.0, сообщение "видео прошло дальше за 1.2 с" (строка 224). Ожидание при ступени 1.5 около 1.8 с; чистый 185 дал delta=2.029 (строка 31219 журнала), чистый 186 дал 2.385.

### 2. Код, способный отмотать или перезапустить носитель после старта

- RestartMedia.FromZero: media.Stop() + Position = Zero + Play() для видео (Attempt/RestartMedia.cs:48-50, media2 там же 53-55; ветка stoppedAtZero: Stop+Zero без Play, строки 27-33; музыка: Close + переоткрытие, строки 63-67). Зовётся из AttemptRestart.RestartCore (Attempt/AttemptRestart.cs:269), куда ведут CountdownEnd (AttemptRestart.cs:114-121), Restart, RestartHeld, RestartCountdown (строки 162-181).
- StartCore при «Старте»/повторном «Старте» ставит media.Pause() (AttemptRestart.cs:84).
- Тики отсчёта: countdownTimer 1 с (MainWindow.cs:65), подписка WindowChromeSetup.cs:52 -> MainWindow.Play.cs:207 (Emit CountdownTick в автомат). Перезапуск таймера: AttemptRestart.cs:65-66 и PrepareCountdown.cs:71-72; остановки: AttemptRestart.cs:117 (CountdownEnd), 275. Историческая гонка «устаревший тик звал RestartFromZero повторно посреди танца» названа в комментарии AttemptRestart.cs:208-211; проверка 1 существует именно против неё.
- Конец отсчёта «Приготовиться»: PrepareEnd -> PrepareEndCore + ResumeCarrier (Attempt/AttemptPlayback.cs:184-189); ResumeCarrier: media.Play() (Attempt/CarrierOps.cs:33-38). Пауза: PauseCore media.Pause() (CarrierOps.cs:72-92).
- Откат продолжения: media.Position = target (Attempt/PrepareCountdown.cs:48, media2: 51).
- Обработчики событий носителя (Features/CarrierEvents.cs): MediaOpened с pendingRestore: восстановление позиции + Play/Pause (строки 97-126, позиция на 102); MediaOpened без pendingRestore: ветка holdAtZero делает media.Pause() + media.Position = Zero (строки 141-145); синхронизация media2 (152, 187); позиция speedMedia (244-245).
- Смена ракурса: SwitchAngle пишет pendingRestore (ViewsFeature.cs:226) и переоткрывает носитель media.Source = new Uri(newPath) (строка 241, плюс Play при pendingResume, 242-245). В сегменте gameScreens регрессия делает два переоткрытия подряд с интервалом около 0.3 с (Regression/UiGameScreensRegression.cs:107 и 115).
- Отмотка взлётной полосы: StopPoseRunwayAsync пишет media.Position = targetSec (Regression/UiRegression.cs:100).
- Отмотка по защите часов: TrackClock.GuardRestartClock, Position = bound - 0.12 (TrackClock.cs:168-177), но только для музыки (выход при VideoOk, строка 145): к этим проверкам с видео неприменимо.
- Мелкие: media2.Position = media.Position при продолжении (CarrierOps.cs:44, SecondViewController.cs:127), speedMedia (SpeedSoundController.cs:189), тур (Shots/TourSteps.cs:92, вне набора ui).

### 3. Прогрев и сравнение журналов 185, 186, 189

Журнал проверок: data/preview/trial-regress-ui.log (RegressionLog, Regression/UiRegression.cs:71), добавляется построчно; полные журналы запусков .pm/out дают только командную строку и код выхода.

Холодный старт процесса одинаков во всех трёх: первое значение позиции после старта
- 185: [15:39:15.613] шаг=старт(R) pos=0.291 (строка 31182)
- 186: [15:45:37.334] pos=0.291 (строка 31391)
- 189: [16:12:27.407] pos=0.292 (строка 32018)
То есть первый пуск носителя после старта процесса (JIT, открытие файла) во всех прогонах нормальный; холодный старт как объяснение не подтверждается.

185: проверка delta в gameScreens прошла (строка 31219, delta=2.029, 15:39:19.730), далее StopPoseRunwayAsync отмотал носитель на 0.00 при идущем треке (строка 31225, 15:39:19.809; код UiRegression.cs:100). С этого момента носитель стоит на нуле до конца прогона: [15:39:50.607] шаг=эталонный-интервал clock=0.000s paused=False (строка 31278) против [15:46:12.288] clock=4.325s в чистом 186 (строка 31487). Обе проверки рестарта в 185 дают pos=0.000 (15:39:58.538 и 15:40:03.464, .pm/out/185_ui.fails). Тот же MediaElement после Program-ной отмотки на ноль «играет, но не идёт», и RestartMedia.FromZero (Stop+Zero+Play) его не оживляет.

189: до проверки delta всё шло (pos=1.063 на 16:12:28.045, строка 32023), в окне измерения 1.2 с позиция вернулась на примерно 0 (delta=-0.552 при p0 около 0.76, строка 32055). В этом сегменте два переоткрытия носителя подряд (UiGameScreensRegression.cs:107 и 115 через ViewsFeature.cs:241). Механизм, согласующийся с числами: позднее MediaOpened от второго переоткрытия застало pendingRestore = null (съеден первым MediaOpened, CarrierEvents.cs:103) и ушло в ветку holdAtZero: Pause + Position = Zero (CarrierEvents.cs:141-145). Прямого следа события MediaOpened в журнале нет (RestartDiag пишется в другое место), точную привязку подтвердить нечем.

### 4. Как запускается набор ui

- Регистрация ключа: tools/player/OptionsRegress.cs:19-31 (--regress ui). Запуск из .pm/out: player.exe --seq gLO_sBM_cAll_d14_mLO5_ch01 --ui game --no-sensor --regress ui --journal; одно окно, запись с видео (7 с) и музыкой, сенсор выключен, оформление стартовое game, сценарий сразу переключает в Debug (UiRegression.cs:109-112).
- Состав и порядок: RunUiRegression (Regression/UiRegression.cs:68), сегменты по очереди: UiStartRegression (строки 116-118), UiGameScreensRegression (121-123), UiStopPosePauseRegression (127-128), UiPauseContinueRegression (132-133), UiPauseVoiceViewsRegression (137-138), UiCountdownRestartRegression (141-142), UiStartGateRegression (145-146), далее финальные проверки. Синхронизация везде фиксированными паузами Task.Delay(300/1200/1500) и WaitFor с таймаутами 8-15 с; перед позами скорость сбрасывается в 1.0 и носитель отматывается на targetSec (StopPoseRunwayAsync, UiRegression.cs:97-104), после поз возвращается 1.5. Лог: data/preview/trial-regress-ui.log, вердикт в exit code и RESULT-строке.

## Неверно или неточно

- Формулировка «первый запуск носителя после старта процесса» не подтверждается как причина: старт носителя во всех трёх прогонах одинаков (pos 0.291-0.292). В 185 сбой начался не на старте процесса, а в середине прогона, сразу после программной отмотки на ноль при идущем треке.
- Пороги не «слишком жёсткие» по величине: чистые прогоны дают 2.0-2.4 с против порога 0.5; запас пятикратный. Сбои дают не малую позицию, а нулевую или отмотанную.

## Пропущено

- Точная привязка MediaOpened/holdAtZero по времени для 189: событие в журнал набора не пишется, подтвердить момент нельзя без дополнительной записи события (RestoreDiag/журнал носителя).
- Журналы сессий в data/preview/sessions не читались (рамки разведки запрещают данные сессий).

## Заключение

- (а) Среда: основная версия. В 185 MediaElement после программной отмотки на ноль при идущем треке (UiRegression.cs:100) зависает на 0.000 и не оживает от Stop+Zero+Play (RestartMedia.cs:48-50); это известное семейство квирков MediaElement, задокументированное в комментариях кода: «носитель замирал на 0,021 с» после переоткрытия (RestartMedia.cs:46-47), «Stop+Play нестабилен сам по себе» (RestartMedia.cs:60-61). В 189 медленное переоткрытие при холодном декодере после пересборки уложило позднее MediaOpened в окно измерения. Совпадение сбоев с «первым прогоном после сборки» и чистота 186-188 без пересборки это подтверждают.
- (б) Реальная гонка: два быстрых переоткрытия ракурса в Regression/UiGameScreensRegression.cs:107 и 115 (механизм ViewsFeature.cs:226-245): MediaOpened первого может съесть pendingRestore второго, и второй MediaOpened уходит в ветку holdAtZero Pause+Zero (CarrierEvents.cs:141-145). Согласуется с delta=-0.552 в 189. Второй кандидат: устаревший тик отсчёта, повторный CountdownEnd -> RestartCore(Playing) (AttemptRestart.cs:114-121, исторический случай описан в комментарии AttemptRestart.cs:208-211), но остановки таймера (AttemptRestart.cs:65-66, 117) его закрывают, и pos=0.000 в 185 лучше объясняется зависшим носителем.
- (в) Жёсткость порогов: не подтвердил, пороги с большим запасом, сбои дают ноль, а не недобор.
- Самый дешёвый способ укрепить (без реализации): в проверках рестарта заменить фиксированные Task.Delay(1500) с разовым assert на WaitFor(pos > 0.5, 5-8 c) с опросом; в проверке delta перед окном убедиться, что носитель реально пошёл после последнего пуска (короткий WaitFor первого прироста позиции), и измерять delta от первого прироста; добавить в журнал набора строку о MediaOpened/holdAtZero (сейчас событие невидимо); при желании однократный повторный Stop+Play носителя перед assert как лечение известного квирка.

Статус: готово
