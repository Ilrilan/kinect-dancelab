# T112x: путь диаг-строки в живом прогоне, факты (2026-12-29)

Бриф: .pm/briefs/audit/facts-t112x-live-path.md. Чтение кода и журнала data/preview/trial-regress-ui.log
скриптами Node (.pm/out/facts-t112x2-scan.cjs, facts-t112x2-dupcheck.cjs), код не правился, git только чтение.

## Факты

### 1. Путь строки в живом прогоне

- tools/player/Features/SpeedSoundController.cs:23: поле host имеет тип IMediaHost
  (`private readonly IMediaHost host;`); вызов строки паузы на строке 176:
  `host.RestartDiag("тик-пауза-второго", string.Empty);`. Член объявлен в интерфейсе
  tools/player/Features/MediaHost.cs:21.
- Реализация у окна: tools/player/MainWindow.Media.cs:49
  `void IMediaHost.RestartDiag(string who, string extra) => RestartDiag(who, extra);`, то есть
  вызов попадает в метод окна, а тот (tools/player/MainWindow.Startup.cs:203)
  `internal void RestartDiag(string who, string extra) => trackClock.RestartDiag(who, extra);`
  передаёт его в TrackClock.RestartDiag. Накопитель: TrackClock пишет в
  host.RestartDiagLines (tools/player/TrackClock.cs:119), за поверхностью стоит
  restartState.DiagLines окна (tools/player/MainWindow.Startup.cs:268). Отдельного накопителя
  в контроллере нет: строка каждый раз проходит весь путь до TrackClock.RestartDiag.
- Текст «диаг R#» в tools/player формируется ровно в двух местах: tools/player/TrackClock.cs:119
  (канал, через правило повтора) и tools/player/Attempt/AttemptRestart.cs:226 (строка «нажатие»,
  кладётся в накопитель напрямую, мимо правила; это записано и в спеке
  specs/player/restart-diag-dedupe-change.md, раздел Contract).
- Писатели накопителя restartState.DiagLines: только эти два места (TrackClock.cs:119 через
  ITrackClockHost.RestartDiagLines и AttemptRestart.cs:226 через IRestartOwner.RestartDiagLines,
  отображение tools/player/Features/AttemptOwnerHost.cs:181; это один и тот же список окна).
  tools/player/Regression/UiRegression.cs:275-282 накопитель только печатает в журнал и очищает.
- Все остальные зовущие идут через переходники к одному и тому же MainWindow.RestartDiag:
  MainWindow.Play.cs:225 (IAttemptHost), MainWindow.Media.cs:49 (IMediaHost), MainWindow.Views.cs:61
  (IViewsHost), CarrierWindowHost.cs:64 (ICarrierEventsHost), Features/AttemptOpsHost.cs:113 и 147,
  Features/AttemptOwnerHost.cs:144 и 166. Мимо TrackClock никто из них не пишет.

### 2. Экземпляры TrackClock у окна

- tools/player/MainWindow.Startup.cs:248: поле `private TrackClock? _trackClock;`; строка 250:
  `private TrackClock trackClock => _trackClock ??= new TrackClock(this);`: ленивое свойство,
  один экземпляр на окно, создаётся при первом обращении и дальше переиспользуется. Окно
  реализует ITrackClockHost явно (MainWindow.Startup.cs:36).
- Вызовы строк 165, 176 и 185 SpeedSoundController.cs идут через одно поле host (IMediaHost
  одного окна) и через MainWindow.RestartDiag попадают в один и тот же экземпляр TrackClock.
  Второго экземпляра в tools/player нет: new TrackClock в рабочем коде только в этом свойстве.

### 3. Условие активного канала и соседи по тику

- tools/player/MainWindow.cs:351-352:
  `opts.Regress != null && (restartState.DiagForced || (restartState.DiagClock.IsRunning && restartState.DiagClock.Elapsed.TotalSeconds <= 2.0))`.
- Порядок проверок в TrackClock.RestartDiag: сначала активность; неактивный канал очищает память
  и выходит (TrackClock.cs:102-106), затем сравнение с памятью и выход при совпадении
  (TrackClock.cs:109-113), затем запись (115-122).
- Состояние канала между соседними вызовами одного тика меняется только на границе 2 секунд
  DiagClock или при смене DiagForced сегментом регрессии. Между двумя строками паузы в журнале
  старых прогонов канал оставался активным, память сбрасывал не он: между паузами стоят строки
  других писателей, «музыка-открыта ветка=restore...» (tools/player/Features/CarrierEvents.cs:108)
  и «второй-открыт...» (CarrierEvents.cs:197), события носителя между тиками.
- Полный список зовущих RestartDiag в tools/player: тик-пуск-второго, тик-пауза-второго,
  тик-поправка (SpeedSoundController.cs:165, 176, 185); второй-вид-поправка
  (Features/SecondViewController.cs:132); музыка-открыта, второй-вид-открыт, второй-открыт
  (Features/CarrierEvents.cs:108, 137, 197); продолжение (Attempt/CarrierOps.cs:53);
  продолжить-откат (Attempt/PrepareCountdown.cs:62); музыка-закрыта, второй-закрыт
  (Attempt/RestartMedia.cs:65, 82); поза-остановки (Features/AttemptStopPoseOps.cs:141);
  защита-часов (TrackClock.cs:201, пишет только в окне 2 с после «Сначала»).

### 4. Сборка и прогоны

- Коммиты 3854bfc5, 96ea7367, 1abebf46: 2026-12-29 22:58:50 +0500 (git show -s, время автора).
- tools/player/bin/x64/Debug/net48/player.exe: время изменения 2026-12-29 23:02:57 +0500;
  C:/work/dancelab/.pm/out/_build_202.out: 23:02:59, пересобраны проекты решения списком, среди них
  «Player -> C:\work\dancelab\tools\player\bin\x64\Debug\net48\player.exe», exit 0, 5,97 с.
  То есть новая сборка сделана после слияния и содержит новый TrackClock.
- Журнал data/preview/trial-regress-ui.log: 198 прогонов (строк RESULT), диаг-блоки есть только
  у четырёх последних. Дампы в 21:00:20.661 (прогон 195), 21:32:35.978 (196), 21:50:05.218 (197),
  23:07:43.525 (198); все четыре RESULT: PASS (строки журнала 33916, 34363, 34805, 35104).
  Нумерация прогонов здесь по порядку строк RESULT в этом файле.
- Прогоны 195-197 закончились в 21:00-21:50 по часам машины, то есть до слияния (22:58:50) и до
  сборки (23:02): они работали на прежнем exe, где правила повтора ещё не было. Прогон 198
  (23:07:43) единственный шёл на новой сборке.
- Числа по прогонам (скрипты .pm/out/facts-t112x2-scan.cjs и facts-t112x2-dupcheck.cjs):
  прогон 195: 222 диаг-строк, из них 150 «тик-пауза-второго», 139 пар подряд;
  прогон 196: 234, 159, 149; прогон 197: 229, 154, 144; прогон 198: 86, 10, 0.
  Сумма по четырём: 771 диаг-строк, из них 76 «нажатие», строк канала без «нажатие» 695,
  пауз 473, пар подряд 432. Все 432 пары лежат в прогонах 195-197; в прогоне 198 пар подряд нет,
  есть 5 повторов той же тройки через другие строки, что правило разрешает (С6 спеки).
  Пара из брифа воспроизводится в точности: строки журнала
  «[21:00:20.662] диаг R#2 dt=1.030 тик-пауза-второго», затем dt=1.078, затем dt=1.125.
- Время в квадратных скобках ставит RegressionLog.Say от DateTime.Now, машинное локальное
  (tools/player/RegressionLog.cs:49), а диаг-строки сливаются одним блоком в конце прогона
  (UiRegression.cs:275-279), поэтому у всех строк блока время дампа, а не тика.

### 5. Гипотеза

Наблюдение объясняется тем, что в подсчёт «прогона 202» попали четыре прогона журнала: три из них
(дампы 21:00:20, 21:32:35, 21:50:05) закончились до слияния и до сборки и работали на старом exe
без T112x, поэтому все 432 пары подряд идут из этих трёх; единственный прогон на новой сборке
(дамп 23:07:43) не написал ни одной пары подряд, правило в живом прогоне работает.
Подтверждают: времена дампов против времени коммитов и exe (факт 4), ноль пар в прогоне 198 при
живом канале (10 строк паузы, 19 «нажатие»). Оставалось проверить: сопоставление номера «202»
с журналами (в этом файле 198 прогонов, ни один в отдельности не даёт 695/473/432) и старый exe
(перезаписан пересборкой, содержимое не смотрелось).

## Не подтвердил

- Номер «202»: в data/preview/trial-regress-ui.log 198 строк RESULT; числа 695/473/432 не
  совпадают ни с одним прогоном в отдельности, только с суммой четырёх последних (195-198).
  Откуда взят номер 202, из журнала не видно.
- Что «до изменения было 463 из 685» относится к одному прогону: 463 паузы и 685 диаг-строк
  совпадают с суммой прогонов 195-197, причём 685 включает строки «нажатие» (19 на прогон).

## Заметки

- Два подсчёта в брифе и спеке считаются по-разному: 685 (прогоны 195-197) включает строки
  «нажатие», 695 (прогоны 195-198) их исключает. При дальнейшей сверке стоит зафиксировать одно
  определение «строки канала».
- Ключевое следствие для приёмки: контроль из спеки (в журнале набора ui нет двух подряд строк
  канала с одинаковыми номером рестарта, именем и дополнением) на прогоне новой сборки
  выполнен: прогон 198, 67 строк канала, 0 пар подряд.
- Вспомогательный скрипт facts-t112x2-verify.cjs удалён (ошибка в подсчёте пар дубликатов);
  верные числа дают facts-t112x2-scan.cjs и facts-t112x2-dupcheck.cjs.
