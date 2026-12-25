# T111f8mw5: главное окно, держатели состояния, шаг 1 (носители, музыка и рестарт)

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/mw5-carriers (ветка mw5-carriers, от main)

Итог: НЕ ПОДТВЕРДИЛ частично: зелёная сборка недостижима без правки
tools/player_trial/Regression/MediaRegression.cs, который вне перечня утилиты и вне
разрешённых файлов брифа. По брифу остановился, файл не правил. Все правки внутри
разрешённых файлов сделаны и проверены сборкой проекта до единственной оставшейся ошибки.

## Сделано

Числа утилиты: пробный и рабочий прогон: 30 файлов, 220 замен (как ожидалось), SUSPECT 0,
WARN 0, MISSING/ERROR 0. Отчёты: .pm/rename_trial.txt, .pm/rename_apply.txt в копии.

Перенос «имя окна: держатель и член» (31 имя):

| Окно | Держатель и член | Как |
|---|---|---|
| speedSoundFile | carrierState.SpeedSoundFile | пересылка снята, член был |
| speedSoundStep | carrierState.SpeedSoundStep | пересылка снята, член был |
| speedSoundOpened | carrierState.SpeedSoundOpened | пересылка снята, член был |
| speedSoundAppliedUtc | carrierState.SpeedSoundAppliedUtc | пересылка снята (private), член был |
| speedSoundPendingSource | carrierState.SpeedSoundPendingSource | пересылка снята (private), член был |
| media2Ok | carrierState.Media2Ok | пересылка снята, член был |
| mediaOk | carrierState.MediaOk | пересылка снята, член был |
| videoOk | carrierState.VideoOk | пересылка снята, член был |
| currentMusicFile | carrierState.CurrentMusicFile | пересылка снята (private), член был |
| musicEnded | carrierState.MusicEnded | пересылка снята, член был |
| mediaGeneration | carrierState.MediaGeneration | пересылка снята (private), член был |
| speedSoundFailedFile | carrierState.SpeedSoundFailedFile | поле перенесено, string? |
| speedSoundFailedStep | carrierState.SpeedSoundFailedStep | поле перенесено, double |
| speedSoundFailMessage | carrierState.SpeedSoundFailMessage | поле перенесено, string? |
| speedMediaOpenedCount | carrierState.SpeedMediaOpenedCount | поле перенесено, int |
| speedMediaFailedCount | carrierState.SpeedMediaFailedCount | поле перенесено, int |
| speedSoundRetries | carrierState.SpeedSoundRetries | поле перенесено, int |
| currentVideoFile | carrierState.CurrentVideoFile | поле перенесено, string? |
| currentVideoFile2 | carrierState.CurrentVideoFile2 | поле перенесено, string? |
| musicEndSeconds | carrierState.MusicEndSeconds | поле перенесено, double |
| musicTailClock | carrierState.MusicTailClock | поле перенесено, только чтение, new StopwatchLike() |
| mediaEndedCount | carrierState.MediaEndedCount | поле перенесено, int |
| pendingRestore | carrierState.PendingRestore | поле перенесено, TimeSpan? |
| pendingResume | carrierState.PendingResume | поле перенесено, bool |
| switchingCamera | carrierState.SwitchingCamera | поле перенесено, bool |
| restartDiagClock | restartState.DiagClock | пересылка снята, член был |
| restartDiagLines | restartState.DiagLines | пересылка снята, член был |
| restartDiagRun | restartState.DiagRun | пересылка снята (private), член был |
| restartClockGuardUtc | restartState.ClockGuardUtc | пересылка снята (private), член был |
| restartClockFixes | restartState.ClockFixes | пересылка снята, член был |
| fallbackClock | restartState.FallbackClock | поле перенесено, только чтение, new StopwatchLike() |

Ручные правки:
- MainWindow.cs: сняты 11 свойств-пересылок носителей (speedSoundFile, speedSoundStep,
  speedSoundOpened, speedSoundAppliedUtc, speedSoundPendingSource, media2Ok, mediaOk, videoOk,
  currentMusicFile, musicEnded, mediaGeneration), 5 пересылок рестарта (restartDiagClock,
  restartDiagLines, restartDiagRun, restartClockGuardUtc, restartClockFixes), 14 полей носителей
  (speedSoundFailedFile, speedSoundFailedStep, speedSoundFailMessage, speedMediaOpenedCount,
  speedMediaFailedCount, speedSoundRetries, currentVideoFile, currentVideoFile2, musicEndSeconds,
  musicTailClock, mediaEndedCount, pendingRestore, pendingResume, switchingCamera) и fallbackClock;
  сняты константы SpeedSoundOpenTimeoutSec и SpeedSoundOpenRetries без переноса; carrierState и
  restartState открыты internal одной строкой каждый с пометкой «читатели держателя (T111f8mw5)»;
  гейты MediaOkForChecks, VideoOkForChecks, CurrentMusicFileForChecks и свойство RestartDiagActive
  переведены на carrierState.MediaOk / carrierState.VideoOk / carrierState.CurrentMusicFile /
  restartState.DiagClock. ViewCountForChecks не трогал: viewCount читает viewsFeature, не перенесено.
- MainWindow.Duo.cs строка 82: утилита заменила метку именованного аргумента вызова DuoLayoutView
  («videoOk: () => videoOk» стало «carrierState.VideoOk: () => carrierState.VideoOk»); метку вернул
  («videoOk: () => carrierState.VideoOk»). Других таких мест нет (grep по всем приёмникам).
- CarrierState.cs: 14 новых членов в конце типа, комментарии переехали из окна слово в слово.
- RestartState.cs: FallbackClock в конце типа, комментарий переехал.

Размеры (locfile, строки кода), до -> после:
- MainWindow.cs: 399 -> 366 (ожидание брифа 365-370: в норме)
- Features/CarrierState.cs: 20 -> 34 (бриф ждал около 90; счётчик считает только код, физически 72 строки)
- Attempt/RestartState.cs: 14 -> 15 (бриф ждал около 45; физически 38 строк)
- MainWindow.Duo.cs: 126 -> 126 (правлена одна строка по месту, размер не изменился)
- Regression/MediaRegression.cs: не правлен (вне разрешения), 153 строки кода

Оба держателя заметно короче нормы 200.

Самопроверка отступов (pairs_norm, требование wsonly 0):
- MainWindow.cs: pairs 40, same 0, wsonly 0, differs 7, unpaired 33
- MainWindow.Duo.cs: pairs 1, same 0, wsonly 0, differs 1, unpaired 0
- Features/CarrierState.cs: pairs 15, same 0, wsonly 0, differs 0, unpaired 15
- Attempt/RestartState.cs: pairs 2, same 0, wsonly 0, differs 0, unpaired 2

## Неверно или неточно

1. БЛОКИРУЮЩЕЕ: сборка проекта падает с 42 ошибками CS0103 в
   tools/player_trial/Regression/MediaRegression.cs (строки 74-180): файл является partial class
   MainWindow и читает перенесённые имена голыми именами (mediaOk, media2Ok, currentVideoFile2,
   speedSoundFile, speedSoundOpened, speedSoundFailMessage). Файл не входит в перечень 30 файлов
   утилиты (план покрывает голые имена только в MainWindow.*.cs) и не входит в разрешённые файлы
   брифа, поэтому по брифу я его не правил. Нужное лечение: то же механическое переименование
   (голое имя -> carrierState.MediaOk / Media2Ok / CurrentVideoFile2 / SpeedSoundFile /
   SpeedSoundOpened / SpeedSoundFailMessage); имена в строковых литералах сообщения Assert/Say
   менять не надо. Остальная сборка после этого чистая (ошибок больше нет).
2. Полная проверка copy_check.sh не запускалась: сборка решения падает на пункте 1, требование
   брифа (4 строки Passed!, отказов 0) невыполнимо. Числа тестов до/после не сняты.
3. Размеры держателей по счётчику кода меньше ожиданий брифа (34 и 15 вместо «около 90» и
   «около 45»): бриф, по-видимому, мерил физические строки; отклонение не дефект.
4. Утилита в отчёте пишет «files 30», различимых файлов с заменами в её логе 29 (вероятно,
   счётчик включает исключённый MainWindow.cs). Замены при этом ровно 220.
5. Прогон окна и регрессий не делался: по брифу их гоняет ведущий после слияния.

## Пропущено

- Правка tools/player_trial/Regression/MediaRegression.cs (вне разрешённых файлов; после её
  внесения планом или отдельным указанием сборка должна пройти с первого раза).
- Полная проверка copy_check.sh и снятие чисел тестов (заблокированы пунктом 1).


## Первый контур ведущего (20:51 мск)

Проверено по копии mw5-carriers против базы 680cd1c9. Задачу делали два исполнителя: первый остановился на части класса окна вне перечня плана, второй довёл (T111f8mw5b).

- Порог по журналам копии: сборка без ошибок и предупреждений, четыре строки прохождений, отказов 0, вида 2475.
- Дифф: 33 файла, 213 добавленных и 229 снятых строк; пары строк 246, изменившихся только пробелами 0.
- Перевод читателей объяснён механической заменой имён по плану: 194 пары строк, из них 18 строк регрессий, где текстовая подпись внутри строкового литерала осталась прежней, а поменялось только выражение (сверка с равенством литералов).
- Остальные две пары и 50 непарных строк прочитаны: 33 снятых объявления в MainWindow.cs (шестнадцать пересылок, пятнадцать полей, две константы), два поля держателей открыты internal с пометкой, пятнадцать новых членов держателей с прежними комментариями и начальными значениями, четыре гейта читают держатель.
- Размеры: MainWindow.cs 399 -> 366, CarrierState.cs 20 -> 34, RestartState.cs 14 -> 15, MediaRegression.cs 153 -> 153. Все в норме, кроме главного окна (цепочка продолжается).

Принятые отклонения

- Утилита замен в первом прогоне не видела части класса окна в папке Regression (файлы без имени MainWindow в названии) и переименовала метку именованного аргумента в MainWindow.Duo.cs (строка 82, исполнитель вернул). Утилита исправлена ведущим до второго прогона: сама находит все части класса, метки пропускает. Причина: план и утилиту писал ведущий, пробный прогон был только на основной ветке.
- Пометки «internal: читатель» у пятнадцати перенесённых полей уехали вместе с комментариями в публичные члены держателей, где они не имеют смысла. Снимаются зачисткой T111f8cl4.
- Две шапки блоков носителей и рестарта в MainWindow.cs всё ещё говорят «имена прежние, чтобы код окна, регрессий и снимков не менялся». Исправляются в следующем шаге цепочки (T111f8mw6), файл и так правится.
- Ожидание брифа «около 90 и 45 строк держателей» было счётом физических строк; счётчик кода даёт 34 и 15. Ожидание в брифе неточное, код верен.

Расход: первый исполнитель 46 вызовов и около 1,71 миллиона токенов (свою проверку не завершил), второй 16 вызовов и около 0,23 миллиона.
