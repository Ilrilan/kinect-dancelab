# T111f8u14: разборка длинных файлов тестов по границам сущностей

Дата: 25.12.2026
Файл: tests/DanceLab.Capture.Tests/ReplayPoseSourceTests.cs

## Ход работы

## Группы (исходник 336 строк, 10 Fact, 0 Theory)
- Replay: строки 68-126, 2 Fact (RecordIsReplayedWithSameFramesAndHeader, FrameCountAndDurationMatchRecord)
- Pump: строки 128-205, 3 Fact (PumpFeedsFramesUpToRequestedTimeExactlyOnce, SpeedTwoHalvesManualTimeIntervals, LoopReplaysFromStartAndGrowsManualTime)
- Errors: строки 207-260, 4 Fact (MissingFileThrowsWithPathInMessage, RecordWithoutFramesThrows, UnreadableRecordThrowsWithInnerError, ZeroAndNaNSpeedThrow)
- RealClock: строки 60-67 и 262-334, 1 Fact (RealClockDeliversAllFramesInOrderAndStopJoins) плюс помощник Count
- Helpers: строки 13-58 (Header, MakeFrames, WriteRecordFile), читаются тремя и более группами

## Сверка переноса
Скрипт .pm/split_T111f8u14.cjs: RECONCILE OK после учёта заголовка: usings (1-7) и namespace (9) пересобраны в каждом файле; из структурных не покрыты только 10-12, 335-336 (фигуры namespace и класса, объявление класса). Непокрытых непустых строк со смыслом нет.

## Размеры и атрибуты
| файл | строк кода | Fact+Theory |
|---|---|---|
| ReplayPoseSourceTests.Replay.cs | 70 | 2 |
| ReplayPoseSourceTests.Pump.cs | 89 | 3 |
| ReplayPoseSourceTests.Errors.cs | 64 | 4 |
| ReplayPoseSourceTests.RealClock.cs | 86 | 1 |
| ReplayPoseSourceTests.Helpers.cs | 53 | 0 |
| Итого | | 10 (до задачи тоже 10) |

## Проверка
Прогон 2 (после удаления исходного файла): сборка без ошибок и предупреждений, код возврата 0.
Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93, Duration: 8 s - DanceLab.Capture.Tests.dll (net48)
Остальные проекты зелёные, отказов 0: Core.Tests 1004, Voice.Tests 23 (1 пропущен), View.Tests 1399.

## Отклонения
Помощники Header, MakeFrames, WriteRecordFile остались членами того же частичного класса ReplayPoseSourceTests в файле Helpers.cs, а не отдельными внутренними типами верхнего уровня: вынос в отдельный тип потребовал бы переписать вызовы внутри тел тестов, что запрещено правилом переноса слово в слово. Текст помощников не менялся.
Прогон 1 был красным (исходный файл не был удалён до прогона, CS0260/CS0111); после удаления всё зелёное.

## Итог
Готово: исходник удалён, 5 новых файлов, атрибутов Fact и Theory 10 до и 10 после, Total 93, отказов 0.
