# T111f8sg2: разбиение src/DanceLab.Core/Canonical/TrialScorer.cs

Дата: 24.12.2026
Копия: C:/work/dancelab-wt/s39-trialscorer
Исходный файл: src/DanceLab.Core/Canonical/TrialScorer.cs (219 строк кода)

## Ход работы

- 24.12.2026: брифы прочитаны, файл отчёта создан, исходник прочитан целиком (317 строк, счётчик: 219 LOC).
- Имена SpeedTrack / PairSpeed / BoneVec / TrialScoreAccumulator / TrialFrameScore в src и tests вне
  TrialScorer.cs не встречаются (grep -rl; совпадения в тестах это BoneVector), коллизий нет.
  InternalsVisibleTo("DanceLab.Core.Tests") подтверждён в src/DanceLab.Core/CoreTestsVisibility.cs.

## Перечень сущностей исходника (строки по Read)

| Сущность | Обязанность | Члены в исходнике (строки) | LOC | Зависимости | Новый файл / тип |
|---|---|---|---|---|---|
| SpeedTrack | окно последних кадров одного источника: сглаживание направлений костей, угловая скорость | вложенный класс 202-293 (поля 204-209, Update 212-280, WindowFpsBelowMin 283-292), PairSpeed 296-312, BoneVec 314-315, константы SmoothFrames 37, MinSmoothFps 40, MaxSmoothGapSec 43 | ~85 | CanonicalFrame.BoneCount, Vec3 | src/DanceLab.Core/Canonical/SpeedTrack.cs, internal sealed class SpeedTrack |
| TrialScoreAccumulator | накопление показателей по кадрам: бегущее окно баллов, накопленный итог, доля кадров с движением эталона, дебаунс грубых ошибок | поля history 47, totalSum 56, totalN 57, motionFrames 58, errors 60, errorEpisode 61; в Update: накопление 150-161, дебаунс ошибок 166-177, бегущее среднее 179-183, агрегаты в return 186-191 | ~50 | TrialParams | src/DanceLab.Core/Canonical/TrialScoreAccumulator.cs, internal sealed class TrialScoreAccumulator |
| TrialFrameScore | итоговая оценка кадра: кривая мёртвой зоны/насыщения и умножение на вес доли движения | в Update: кривая 118-120, умножение 142 | ~15 | TrialParams | src/DanceLab.Core/Canonical/TrialFrameScore.cs, internal static class TrialFrameScore |
| остаётся в TrialScorer | состояние попытки: сдвиг, его сеточный поиск и ограничение скорости (ShiftRate), доля движения с кредитом удержания, гейт покрытия, сборка TrialScore | ShiftSteps 34; поля reference, p, userSpeeds, refSpeeds 45-53, shift 55, holdCredit 59, lastT 62; конструктор 64-68; Update 70-192 (остальное) | ~95 | CanonicalTrack, TrialComparer, SpeedTrack, TrialScoreAccumulator, TrialFrameScore | src/DanceLab.Core/Canonical/TrialScorer.cs, public поверхность прежняя |

Сдвиг и кредит удержания остаются в скорере: это его собственное состояние на занятие; вынос потребовал бы
дополнительных out-параметров (referenceMoves нужен и в накопитель), то есть правок сверх переноса слово в слово.

## Размеры (счётчик locfile.cjs, до и после)

| Файл | До | После |
|---|---|---|
| src/DanceLab.Core/Canonical/TrialScorer.cs | 219 | 87 |
| src/DanceLab.Core/Canonical/SpeedTrack.cs | - | 104 |
| src/DanceLab.Core/Canonical/TrialScoreAccumulator.cs | - | 59 |
| src/DanceLab.Core/Canonical/TrialFrameScore.cs | - | 18 |
| tests/DanceLab.Core.Tests/SpeedTrackTests.cs | - | 101 |
| tests/DanceLab.Core.Tests/TrialScoreAccumulatorTests.cs | - | 67 |
| tests/DanceLab.Core.Tests/TrialFrameScoreTests.cs | - | 42 |

Промежуточная сборка tests/DanceLab.Core.Tests: успешно, 0 предупреждений, 0 ошибок.
Каждый затронутый файл не больше 200 LOC; TrialScorer 87 — в идеальном диапазоне 80-180.
Публичная поверхность TrialScorer прежняя (конструктор и Update без изменений сигнатур); другие файлы не правились.

## Проверка copy_check

Первый запуск с полным путём копии упал (скрипт склеивает путь: ждёт имя копии относительно
/c/work/dancelab-wt), до сборки; повторный запуск с аргументом s39-trialscorer:

- build exit 0, строк с "error" в журнале сборки: 0 (предупреждения в проекте считаются ошибками).
- test exit 0. Строки Passed! из журнала:
  - `Passed!  - Failed:     0, Passed:   941, Skipped:     2, Total:   943, Duration: 2 s - DanceLab.Core.Tests.dll (net48)`
  - `Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93, Duration: 8 s - DanceLab.Capture.Tests.dll (net48)`
  - `Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23, Duration: 938 ms - DanceLab.Voice.Tests.dll (net48)`
  - `Passed!  - Failed:     0, Passed:  1133, Skipped:     0, Total:  1133, Duration: 13 s - DanceLab.View.Tests.dll (net48)`

Число тестов DanceLab.Core.Tests: до 924 (922 passed + 2 skipped), после 943, рост ровно 19 = новые факты
(SpeedTrackTests 7 + TrialScoreAccumulatorTests 6 + TrialFrameScoreTests 6, все обычные [Fact], без [Theory]).
Базовые 924 получены арифметически (943 - 19): отдельного прогона до правок нет, первый запуск copy_check
упал на формате аргумента до сборки. Прежние тесты не менялись (созданы только три новых файла тестов).

## Итог

- Поведение не менялось: переносы слово в слово, публичные и внутренние имена и сигнатуры TrialScorer
  прежние (конструктор, Update), другие файлы не правились, спеки не тронуты.
- Все затронутые файлы не больше 200 LOC, TrialScorer 87 в идеальном диапазоне.
- Задача выполнена полностью.
