# T111f8sr3: нарезка tools/player_trial/Regression/MusicRegression.cs

Дата: 25.12.2026
Статус: готово

## Таблица групп сценария (исходник: 505 строк кода, 638 всего)

| Группа | Тема | Строки исходника | Проверок (Assert) |
|---|---|---|---|
| Остаток | каркас: журнал, RegressionChecks, старт, эмпи-файлы вариантов, финал | 49-66, 82-88, 186-202, 531-542 | 1 (файл вариантов готов) |
| MusicPlaybackRegression | носитель: открытие, звук без изображения, часы от носителя, призрак, пауза, продолжение, скорость 0.5, конец движения завершает запись | 90-184 | 9 |
| MusicStageHalfRegression | подготовленный звук ступеней 0.5 и 2: файл вариантов, скорость, беззвучность, следование, пауза, продолжение, «Сначала» | 205-346 | 14 |
| MusicSpeedGuardRegression | защита часов «Сначала» на ступени 2, ползунок 0.7, ступень 1, смена скорости после «Сначала» (T106h2) | 348-437 | 8 |
| MusicShortWavRegression | музыка короче движения (S4, T98c): короткий WAV, конец файла без итога, часы растут, призрак, пауза/продолжение | 440-529 | 2 |

Сумма Assert в исходнике: 30 реальных проверок (names_ms: 31 матч Assert(, один из них строка определения обёртки void Assert). Фактический расклад: остаток 1, Playback 8, StageHalf 12, SpeedGuard 8, ShortWav 1 (в ShortWav один Assert(ok9), внутри девять подшагов Check9, как в исходнике).

## Промежуточный статус (25.12.2026, в работе)

- Новые файлы созданы, остаток переписан, видимость расширена (список ниже), eol_crlf прогнан на четырёх новых файлах.
- locfile (строки кода): MusicRegression 156, MusicPlaybackRegression 107, MusicStageHalfRegression 141, MusicSpeedGuardRegression 104, MusicShortWavRegression 111: все не больше 200.
- names_ms: before 65 (31/0/34), after 66 (32/0/34), only before 1, only after 2. Объяснения: (1) only before: Say-строка тела обёртки Assert, тело переехало в RegressionChecks (паттерн К16-a, остаток делегирует), (2) only after Say line: копия DrainDiag во втором классе (правило 4), (3) only after Assert name: однострочная обёртка remainder => checks.Assert.
- moved_check: missing 21, surplus 180. Missing объяснены: тело и определение обёрток Say/Assert (7 строк, переехали в RegressionChecks), var failures = new List (теперь checks.Failures), переименования на существующие аксессоры MediaOkForChecks / TrackForChecks / OptsForChecks / CurrentMusicFileForChecks (10 строк), комментарий на строке internal static TryWriteShortWav (1).
- Точечная сборка PlayerTrial (с -p:NuitrackNet из основной папки, так делает copy_check.sh): Build succeeded, 0 warnings, 0 errors.
- Полный прогон copy_check.sh запущен, жду результата.

## Сделано

Файл tools/player_trial/Regression/MusicRegression.cs (505 строк кода) нарезан на четыре класса-сценария и остаток. Поведение прогона не менялось: тексты и порядок строк протокола те же, 30 реальных проверок сохранены (grep -c "Assert(": до 31, после 31, включая строку определения обёртки), порядок шагов тот же.

Группы сценария:

| Группа | Тема | Строки исходника | Проверок Assert |
|---|---|---|---|
| MusicPlaybackRegression | носитель: открытие, звук без изображения, часы трека от носителя, призрак, пауза, продолжение, скорость 0.5, конец движения завершает запись (шаги 1-8) | 90-184 | 8 |
| MusicStageHalfRegression | подготовленный звук ступеней 0.5 и 2: файл вариантов, скорость, беззвучность, следование за временем трека, пауза, продолжение, «Сначала» (начало шага 10+) | 205-346 | 12 |
| MusicSpeedGuardRegression | защита часов «Сначала» на ступени 2, отладочный ползунок 0.7, ступень 1, смена скорости после «Сначала» (T106h2), возврат на ступень 1 | 348-437 | 8 |
| MusicShortWavRegression | музыка короче движения (S4, T98c): короткий WAV, конец файла без итога, часы перерастают файл, призрак, пауза и продолжение | 440-529 | 1 (Assert(ok9), внутри 9 подшагов Check9) |
| остаток RunMusicRegression | журнал, RegressionChecks, старт, проверка файлов вариантов и гейт if (variantsReady), вызовы сегментов, финал, TryWriteShortWav | 49-88, 186-203, 531-543, 546-636 | 1 (файл вариантов готов) |

Новые файлы (строки кода, locfile): MusicPlaybackRegression.cs 107, MusicStageHalfRegression.cs 141, MusicSpeedGuardRegression.cs 104, MusicShortWavRegression.cs 111. Остаток MusicRegression.cs 156. Все не больше 200.

Проверки:
- eol_crlf.cjs прогнан на четырёх новых файлах (fixed 131/164/127/128 строк).
- names_ms: before 65 (Assert 31 / Say 34), after 66 (32/34), only before 1, only after 2 (объяснения ниже).
- moved_check: missing 21, surplus 180 (объяснения ниже).
- grep -c "Assert(": до 31 = после 31.
- Точечная сборка PlayerTrial.csproj (с -p:NuitrackNet из основной папки, как в copy_check.sh): Build succeeded, 0 warnings, 0 errors.
- copy_check.sh sr3-music sr3music: build exit 0, в build-логе 0 ошибок (grep -c "error" = 0), build succeeded, 0 warnings; test exit 0, все тестовые проекты зелёные:
  - `Passed! - Failed: 0, Passed: 1075, Skipped: 2, Total: 1077 - DanceLab.Core.Tests.dll`
  - `Passed! - Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests.dll`
  - `Passed! - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll`
  - `Passed! - Failed: 0, Passed: 2000, Skipped: 0, Total: 2000 - DanceLab.View.Tests.dll`
  (базовых чисел до правки в копии не снимал: тестовые проекты PlayerTrial не покрывают, сценарий гоняет прогон с окном после слияния; новых тестов по брифу не пишется)

Правки видимости (private → internal, все с комментарием `// internal: Regression/... (T111f8sr)`, sed по номерам строк, 20 правок в 5 файлах):

- MainWindow.cs (14): speedSlider (138), speedMedia (247), speedSoundFile (252), speedSoundStep (253), speedSoundOpened (254), speedSoundFailMessage (257), speedMediaOpenedCount (260), speedMediaFailedCount (261), restartDiagClock (269), restartDiagLines (270), restartClockFixes (273), fallbackClock (714), musicEnded (791), mediaEndedCount (794).
- MainWindow.Play.cs (2): finalShown (62), HideFinalOverlay (213).
- MainWindow.Media.cs (1): Dur (40).
- MainWindow.Startup.cs (2): ClockSeconds (914), restartClockStartUtc (992).
- Regression/GameChecks.cs (1): свойство Checks (38).
- MusicRegression.cs (1): TryWriteShortWav (internal static, вызов MainWindow.TryWriteShortWav из ShortWav).

Без правок использованы уже открытые члены: media, paused, SendKey, MainWindow.WaitFor, MainWindow.RepoPath и существующие аксессоры MediaOkForChecks, TrackForChecks, OptsForChecks, CurrentMusicFileForChecks (как в образце PreGameVoiceSpeedAngleRegression).

## Неверно или неточно

- Новых классов четыре, а не «два-три» из частного брифа: блок шага 10+ (189 строк кода) вместе с каркасом и DrainDiag не влезал в лимит 200 строк, поэтому поделен на MusicStageHalfRegression (ступени 0.5 и 2) и MusicSpeedGuardRegression (защита «Сначала», ползунок 0.7, ступень 1). Жёсткое правило общих брифов (каждый файл не больше 200) соблюдено.
- Обращения к полям окна mediaOk/track/opts/currentMusicFile идут через существующие аксессоры window.MediaOkForChecks / window.TrackForChecks / window.OptsForChecks / window.CurrentMusicFileForChecks, чтобы не плодить новых internal-членов. Из-за этого moved_check даёт 10 строк missing с этими именами: замены целыми словами на существующие аксессоры, как в образце; names_ms такие переименования нормализует и счёт проверок не делит.
- Остаток: тела локальных Say/Assert заменены делегированием в RegressionChecks (void Say => checks.Say; void Assert => checks.Assert; failures = checks.Failures), паттерн К16-a образца PreGameRegression: нужен общий список отказов сегментов. Отсюда names_ms: only before 1 (строка Say тела обёртки, переехала в RegressionChecks), only after 2 (копия DrainDiag во втором классе; однострочная обёртка => checks.Assert). moved_check: из 21 missing 7 строк: тело/определение обёрток и var failures.
- Локальные функции Clock/Pos/FrameMark/DrainDiag/Check9 оставлены локальными функциями внутри Run (как CardStatus в образце), а не закрытыми методами класса, как буквальнее читается правило 4: так перенос дословный, захваты переменных сохраняются. Из этого дубли: Clock и FrameMark в Playback и ShortWav, DrainDiag в StageHalf и SpeedGuard (правило 4 разрешает копию; шаги 1-8 и шаг 9 живут в разных классах).
- Добавлен оператор ! в одной строке Playback (window.TrackForChecks!.Frames...): без него CS8602: у свойства (в отличие от поля track) компилятор не переносит not-null через вызовы. using DanceLab.Core.Flow вместо одноимённого по смыслу Core.Play в ShortWav: PlaySteps объявлен в DanceLab.Core.Flow.
- TryWriteShortWav не переносился в ShortWav (это метод класса, а не локальная функция; правило 4 его не покрывает): остался в остатке слово в слово, помечен internal, зовётся как MainWindow.TryWriteShortWav. Check9 со своими локальными step9/ok9 перенесён дословно внутри Run.
- moved_check запускался командой с исходником в списке после (движок скрипта сравнивает old против объединения after; без остатка все оставшиеся строки падали бы в missing).

## Пропущено

Нет: все пункты брифов выполнены, механические проверки и полный copy_check.sh зелёные. Прогон сценария с окном (--regress music) не запускался по запрету брифа: его делает ведущий после слияния.

## Итог ведущего (первый контур)

Перенос подтверждён сверкой строк кода после снятия обращений через окно, журнал проверок, статические помощники окна и четырёх замен полей окна на готовые свойства для проверок: из 505 строк старого файла не найдено 9, все объяснены: семь строк тела прежних локальных обёрток проверок (их роль взял общий RegressionChecks, обёртки остатка стали пересылками), строка с добавленным допуском `!` у свойства эталона и строка метода `TryWriteShortWav` со сменой закрытости на внутреннюю. Число проверок то же (31 вхождение `Assert(` до и после), тексты и порядок строк протокола прежние. Правки в файлах окна (21 строка в шести файлах) только меняют закрытость членов на внутреннюю с пометкой причины. Пустых пересылок нет (сканер по всем файлам: 0). Числа тестов в копии: Core 1075 (2 пропуска), View 2000, Capture 93, Voice 22 (1 пропуск), отказов 0; новых тестов нет, сценарий гоняет прогон с окном после слияния. Остаток 156 строк кода.
