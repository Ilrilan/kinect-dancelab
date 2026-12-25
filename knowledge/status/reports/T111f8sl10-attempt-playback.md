# T111f8sl10: разбор tools/player_trial/Attempt/AttemptPlayback.cs

Дата: 25.12.2026. Копия: C:/work/dancelab-wt/sl10-attemptplayback (ветка sl10-attemptplayback).

## Ход работы

- Прочитан исходный файл целиком: tools/player_trial/Attempt/AttemptPlayback.cs (280 строк кода,
  счётчик locfile.cjs). В заголовке задачи путь указан как Features/Attempt/, фактическая папка
  и путь частного брифа: tools/player_trial/Attempt/. Работаю по фактической папке.
- Внутренняя поверхность читается другими файлами (AttemptFeature.cs, тесты) и не меняется:
  новые типы internal, AttemptPlayback сохраняет все имена и сигнатуры, тела переносит.

## Перечень сущностей (по коду исходного файла)

| Сущность | Члены (строки исходника) | Код, строк | Новый файл и тип |
| --- | --- | --- | --- |
| Итог попытки и конец носителя | ShowFinalCore (386-411), AttemptFinish (415-419), PreviewEndByCarrier (424-427), FinishPlayback (433-444) | 26 | Attempt/AttemptFinalizer.cs, internal sealed AttemptFinalizer |
| Операции носителя «стоит или идёт» | ResumeCarrier (137-155), ResumeTailCarrier (159-163), PauseCore (168-191) | 31 | Attempt/CarrierOps.cs, internal sealed CarrierOps |
| Отсчёт «Приготовиться» | ResumeWithRollback (245-275), PrepareEndCore (197-204) | 28 | Attempt/PrepareCountdown.cs, internal sealed PrepareCountdown |
| Входы экранов до игры | PlayOrResume (57-67), ResumeFromPause (103-121), TogglePlay (319-365) | 44 | Attempt/PlayEntries.cs, internal sealed PlayEntries |
| Остаётся в исходнике | конструктор и поля, SetPauseMenu/SetPauseMenuCore (меню паузы), ResumePrep (подготовка продолжения), UpdatePlayButton (кнопка), действия строк Pause, PauseFromStopPose, Resume, ResumeTail, PrepareEnd, PrepareEndTail, PrepareEndRestart, PrepareEndHalted, делегирование входов | | Attempt/AttemptPlayback.cs |

Перенос слово в слово; меняются только обращения к тому, что осталось на AttemptPlayback
(SetPauseMenuCore, ResumePrep, UpdatePlayButton), через параметры конструктора (Action).

## Ход: тесты

- tests/DanceLab.View.Tests/PlaybackSplitTests.Doubles.cs: SplitOwner (IPlaybackOwner),
  SplitClock (IAttemptClock), SplitCalls (счётчик обратных вызовов).
- Новые факты (по числу [Fact]): AttemptFinalizerTests 4, CarrierOpsTests 5,
  PrepareCountdownTests 4, PlayEntriesTests 5. Итого +17 фактов. Прежние тесты не менялись.
- Быстрый прогон DanceLab.View.Tests (свойство -p:NuitrackNet как в copy_check): сборка без
  ошибок, тестов 1637, все прошли (до задачи было 1620, рост ровно 17). По пути исправлено:
  двойник SplitClock переименован в SplitTailClock (коллизия с существующим типом
  RecordCardStartTests.Fakes.cs); два факта правлены на точные строки Assert.Contains
  (RestartDiag продолжение / продолжить-откат) вместо подстроки.

## Сделано

Вынесены из tools/player_trial/Attempt/AttemptPlayback.cs слово в слово, типы internal sealed,
один тип в файле, все в той же папке Attempt/:

| Сущность | Члены | Файл (тип) |
| --- | --- | --- |
| Итог попытки и конец носителя | ShowFinalCore, AttemptFinish, PreviewEndByCarrier, FinishPlayback | AttemptFinalizer.cs (AttemptFinalizer) |
| Операции носителя «стоит или идёт» | ResumeCarrier, ResumeTailCarrier, PauseCore | CarrierOps.cs (CarrierOps) |
| Отсчёт «Приготовиться» | ResumeWithRollback, PrepareEndCore | PrepareCountdown.cs (PrepareCountdown) |
| Входы экранов до игры | PlayOrResume, ResumeFromPause, TogglePlay | PlayEntries.cs (PlayEntries) |

В AttemptPlayback.cs остались: конструктор (сигнатура прежняя, собирает четыре группы), меню
паузы (SetPauseMenu, SetPauseMenuCore), подготовка продолжения (ResumePrep), кнопка
(UpdatePlayButton), девять действий строк автомата (Pause, PauseFromStopPose, Resume, ResumeTail,
ResumeWithRollback, PrepareEnd, PrepareEndTail, PrepareEndRestart, PrepareEndHalted) и
делегирование входов. Все прежние имена и сигнатуры членов не изменены, AttemptFeature.cs и
другие файлы не правились. Обратные вызовы (SetPauseMenuCore, ResumePrep, UpdatePlayButton)
переданы параметрами конструктора (Action).

### Размеры (счётчик locfile, строк кода)

| Файл | До | После |
| --- | --- | --- |
| tools/player_trial/Attempt/AttemptPlayback.cs | 280 | 138 |
| tools/player_trial/Attempt/AttemptFinalizer.cs | | 70 |
| tools/player_trial/Attempt/CarrierOps.cs | | 67 |
| tools/player_trial/Attempt/PrepareCountdown.cs | | 60 |
| tools/player_trial/Attempt/PlayEntries.cs | | 92 |
| tests/DanceLab.View.Tests/PlaybackSplitTests.Doubles.cs | | 50 |
| tests/DanceLab.View.Tests/AttemptFinalizerTests.cs | | 85 |
| tests/DanceLab.View.Tests/CarrierOpsTests.cs | | 90 |
| tests/DanceLab.View.Tests/PrepareCountdownTests.cs | | 81 |
| tests/DanceLab.View.Tests/PlayEntriesTests.cs | | 105 |

Самый длинный новый метод: TogglePlay в PlayEntries (около 30 строк кода), лимит 80 не превышен.

### Проверка

- bash copy_check.sh sl10-attemptplayback T111f8sl10: build exit 0, ошибок 0 (предупреждения
  в проекте считаются ошибками, TreatWarningsAsErrors), test exit 0. Строки Passed!:
  - Passed!  - Failed: 0, Passed: 1053, Skipped: 2, Total: 1055 - DanceLab.Core.Tests.dll
  - Passed!  - Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests.dll
  - Passed!  - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll
  - Passed!  - Failed: 0, Passed: 1637, Skipped: 0, Total: 1637 - DanceLab.View.Tests.dll
- Число тестов DanceLab.View.Tests: было 1620, стало 1637, рост ровно 17 новых фактов.
  Остальные проекты без роста. Прежние тесты не менялись.

## Неверно или неточно

- В заголовке задачи путь файла назван tools/player_trial/Features/Attempt/AttemptPlayback.cs,
  фактическая папка и путь частного брифа: tools/player_trial/Attempt/AttemptPlayback.cs.
  Работал по фактическому пути (это не правка чужого файла, расхождение только в заголовке).
- Первый двойник часов был назван SplitClock и столкнулся с существующим типом
  RecordCardStartTests.Fakes.cs (ошибка CS0101 при сборке тестов); переименован в SplitTailClock
  в моём новом файле, чужие файлы не тронуты.
- Два новых факта сначала проверяли подстроку через Assert.Contains; поправлены на точные
  строки элементов ("RestartDiag продолжение", "RestartDiag продолжить-откат").

## Пропущено

нет.
