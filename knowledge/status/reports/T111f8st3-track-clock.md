# T111f8st3: часть окна «старт», шаг 3 (часы трека, сброс часов, диагностика рестарта)

Дата: 25.12.2026. Исполнитель: implementer (ZCode). Копия: C:/work/dancelab-wt/st3-clock,
ветка st3-clock. Файлы задачи: MainWindow.Startup.cs, новый TrackClock.cs, новый
TrackClockTests.cs. Другие существующие файлы не менялись.

## Сделано

- Замер до: MainWindow.Startup.cs 346 строк кода (норма 200 превышена, вынос сделан).
- Разведка: facts-window-members.md, раздел A4 «Часы и тик» и предложение «A4. TrackClock»;
  образцы AttemptStartGateOps.cs, SensorSessionController.cs, ReplayClock.cs.
- Таблица сущностей исходника до правок:

| Члены (строки до правок) | Обязанность | Читает и пишет | Куда перенесено |
|---|---|---|---|
| SceneDt (334-344) | реальное время между тиками сцены, предел 0.1 с | sceneLastTickUtc (личное) | TrackClock.SceneDt |
| RestartDiag (347-361) | строка таймлайна рестарта | RestartDiagActive, restartDiagLines, restartDiagRun, restartDiagClock | TrackClock.RestartDiag |
| ClockSeconds (364-398) | мастер-часы носителя | startGate, mediaOk, fallbackClock, switchingCamera, musicEnded, musicEndSeconds, musicTailClock, media.Position; пишет lastVideoSeconds | TrackClock.ClockSeconds |
| GuardRestartClock (401-445) | защита часов после «Сначала» (T106h) | mediaOk, videoOk, switchingCamera, musicEnded, restartClockGuardUtc, restartClockStartUtc, speedFactor, media.Position; пишет media.Position, restartClockStartUtc, restartClockFixes | TrackClock.GuardRestartClock |
| LoadCamRoot (314-331) | словарь камер из cams.json | TrialData.LoadCameras и SetStatus (член окна) | остаётся в окне, вынос невозможен |
| ApplyStartup, OnTick, TickCore, члены | запуск и тик окна | остальное окно | остаются в MainWindow.Startup.cs |

- Создан tools/player_trial/TrackClock.cs: internal sealed TrackClock, поверхность ITrackClockHost
  в том же файле. Тела ClockSeconds, GuardRestartClock, RestartDiag, SceneDt перенесены слово
  в слово вместе с док-комментариями; менялись только обращения к членам окна (на host.X).
  Личное состояние сущности: поле sceneLastTickUtc, его вёл только SceneDt.
- Члены ITrackClockHost (18, назначение): StartGate (ожидание начальной позы), MediaOk и
  VideoOk (носитель), FallbackClock и MusicTailClock (резервные часы), SwitchingCamera (смена
  ракурса), MusicEndSeconds (конец музыки), MediaPosition (позиция носителя, чтение и запись
  защиты часов), LastVideoSeconds (последняя позиция видео, get/set), RestartClockGuardUtc,
  RestartClockStartUtc (get/set), SpeedFactor, RestartClockFixes (get/set), RestartDiagActive,
  RestartDiagLines, RestartDiagRun, RestartDiagClock (диагностика рестарта).
- MainWindow.Startup.cs: класс реализует ITrackClockHost явно (18 строк, по одной на член,
  реализация внутри класса); ленивый экземпляр trackClock по образцу shotDrivers; переходники
  с прежними именами, сигнатурами и доступностью: ClockSeconds (internal, читают регрессии),
  RestartDiag, SceneDt, GuardRestartClock (private, зовут TickCore и явные реализации
  поверхностей в других частях окна).
- Снят член окна без читателей: поле sceneLastTickUtc (Startup.cs, было 471). lastVideoSeconds
  остался в окне: его читает IRecordCardHost в MainWindow.Card.cs, остался private.
- Смена private на internal не потребовалась: явная реализация интерфейса внутри класса
  имеет доступ к закрытым членам, TrackClock ходит только через поверхность. Чужие файлы
  не менялись вовсе.
- LoadCamRoot не выносился: зовёт SetStatus (член окна), значит загрузка не чистая, по брифу
  описать и не трогать. Файл CamTrackLoader.cs не создавался.
- Мёртвые пересылки (dead_fwd2 по всем файлам player_trial): в моём исходном файле unused 0,
  удалять нечего. Скрипт показал 3 чужие unused вне задачи (MainWindow.Input.cs:171,
  PreGameChrome.Card.cs:188 и 190), не тронуты.
- Рефлексия: grep GetField по restartClockStartUtc, lastVideoSeconds, tick пусто, правок
  рефлексии не нужно.
- Тесты: tests/DanceLab.View.Tests/TrackClockTests.cs, 7 фактов на заглушке хоста: часы берут
  позицию носителя и запоминают её; при закрытом носителе резервные часы; ноль в ожидании
  начальной позы, держание позиции при смене ракурса, конец музыки плюс резервный ход;
  возврат скачка часов на линию после «Сначала» со строкой диагностики и счётчиком исправлений;
  молчание защиты после простоя больше 2 с; строка диагностики с номером, именем и добавкой,
  и молчание при неактивной диагностике; шаг сцены 0 до первого тика и предел 0.1 сверху.
- Самопроверка отступов (pairs_norm по диффу MainWindow.Startup.cs): pairs 135, same 3,
  wsonly 0, differs 7, unpaired 125. Требование wsonly 0 выполнено.
- Размеры (строки кода, до и после): MainWindow.Startup.cs 346 и 299; TrackClock.cs новый,
  106; TrackClockTests.cs новый, 122.
- Проверка bash /c/work/dancelab/.pm/copy_check.sh st3-clock st3: сборка без ошибок и
  предупреждений (ошибок 0), четыре строки Passed!:
  - DanceLab.Core.Tests: Passed! 1085, пропущено 2 (было 1085)
  - DanceLab.Capture.Tests: Passed! 93 (было 93)
  - DanceLab.Voice.Tests: Passed! 22, пропущено 1 (было 22)
  - DanceLab.View.Tests: Passed! 2402 (было 2395, разность 7 равна числу новых фактов)
- Первый прогон падал на двух моих фактах: StopwatchLike.SetRate(0) замораживает уже
  накопленное с создания время, а не обнуляет часы. Сравнение исправлено на значение самих
  часов заглушки, после правки все четыре проекта зелёные.

## Неверно или неточно

- Бриф называл образец tools/player_trial/ReplayClock.cs, фактически файл лежит в
  tools/player_trial/Features/ReplayClock.cs.
- MainWindow.Startup.cs после задачи 299 строк кода, норма 200 не достигнута. Осталось
  вынести около 99 строк: ApplyStartup (около 170 строк, по facts-window-members это
  предложения A1-A3, шаги старта как типы) и TickCore (около 80 строк). В границы этой
  задачи (частный бриф называет только часы, сброс часов, диагностику и LoadCamRoot) они
  не входят, это следующий шаг цепочки.
- Ожидаемая брифом смена private на internal не понадобилась (см. Сделано), потому что
  окно реализует поверхность явно внутри класса; это разрешённый брифом вариант, а не
  нарушение.

## Пропущено

- CamTrackLoader.cs не создавался: LoadCamRoot читает член окна SetStatus, условие чистой
  загрузки не выполнено. Если вынос нужен, сначала нужна подача статуса параметром или
  делегатом (отдельное решение).
- Прочего нет: тесты, проверки, замеры и отчёт выполнены полностью.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка st3): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2402 (2395 и 7 новых фактов), отказов 0.
- `TrackClock.cs` прочитан целиком. Сверка строк (split_norm.cjs, префикс `host.`): 24 строки старого файла, которых нет в новых, это объявление класса, четыре заголовка методов и строки тел, где обращения к членам окна прошли через поверхность под другими именами (`mediaOk` к `host.MediaOk`, `media.Position` к `host.MediaPosition` и так далее). Первая сверка показала ещё четыре лишние строки про призраков: ложное срабатывание скрипта (префикс `host.` выедал хвост имени `ghost.`); скрипт поправлен (префикс снимается только в начале имени), строки на месте.
- Отступления исполнителя приняты: CamTrackLoader не создан (загрузка треков камеры зовёт строку состояния окна, не чистая); открытие членов окна не понадобилось.
- Остаток файла запуска 299 строк кода: в нём остались ApplyStartup и TickCore; файлу нужен следующий шаг цепочки.
- Расход: 43 вызова, около 1,46 миллиона токенов.
