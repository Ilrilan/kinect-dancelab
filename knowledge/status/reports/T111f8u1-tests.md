# T111f8u1: разборка длинных файлов тестов по границам сущностей

Дата: 25.12.2026
Статус: выполнено

## План

- tests/DanceLab.Core.Tests/CanonicalTests.cs (697 строк) -> группы в отдельные файлы
- tests/DanceLab.Core.Tests/SceneTests.cs (659 строк) -> группы в отдельные файлы
- Чистый перенос, тесты слово в слово, новых тестов нет.

## Перечень групп (шаг 1 брифа)

CanonicalTests.cs (26 Fact + 1 Theory = 27 атрибутов; диапазоны строк исходника):
- Helpers CanonSynth: строки 11-168, 0 атрибутов (общий помощник, читается группами Canonicalizer, TrialComparer, TrialScorer и файлами TrialScorerMotionTests, TrialScorerInvariantTests -> в Helpers-файл)
- TrialParams: 179-190, 1 Fact
- Canonicalizer: 192-371, 7 Fact
- TrialComparer: 373-405 и 817-828 (MirrorSwapWorsensDeviation), 4 Fact
- TrackLoad: TempFile 172-177 + тесты 407-562, 6 Fact (все шестеро пользуются TempFile, поэтому группа целиком в одном файле, помощник едет с ней)
- TrackSample: 564-638 (включая FindReferenceFile 623-638, читается только одной группой), 2 Fact
- TrialScorer: 640-815 (помощники StaticTrack/Swinging/SwingingTrack внутри диапазона, читаются только этой группой), 6 Fact + 1 Theory

SceneTests.cs (33 Fact, Theory нет; диапазоны строк исходника):
- Помощники класса: константы 16-30, _dir/ctor/Dispose 32-51, Truth 733-746, Noised 748-766, TargetAim 768-772, CalibrationAims 774-784, NoisyAims 786-801, Retargeted 803-817, AssertNear 819-823, Utc 825-828, AssertDate 830-836, utcSeconds 838-841
- FloorGeometry: 53-79, 2 Fact
- ScreenPlane: 81-108, 2 Fact
- ScreenSolver (восстановление): 110-208, 6 Fact; помощники только этого сценария: AssertByTargetsRecovered 317-327, ShoulderHeightM 19, Noised, NoisyAims, Retargeted
- ScreenSolverFailures (отказы и ResidualM): 210-315, 6 Fact
- SceneSettings (WithMethods + AssumedScreen): 329-354 и 633-731, 8 Fact
- SceneStore (roundtrip, версии, форматы): 356-399 и 483-631, 5 Fact + AssertDate 830-836 (читается только этой группой)
- SceneStoreRobustness (null/NaN, чужое поле, битый файл, нет файла): 401-481, 4 Fact
- Общие помощники двух и более групп (AssertNear: FloorGeometry, ScreenPlane, оба Solver, SceneStore, SceneSettings; Utc и utcSeconds: SceneSettings, SceneStore; Truth, CalibrationAims, TargetAim, константы TrueDiagonalIn/TrueYawDeg/TruePitchDeg/CalibrationTargets/TrueCenter/AimShoulder: оба Solver-файла) -> SceneTests.Helpers.cs, внутренний класс верхнего уровня SceneTestHelpers + partial-часть с ctor/_dir/Dispose (нужны обоим SceneStore-файлам)

## Разбиение групп по размеру (шаг 4 брифа)

- ScreenSolver: целиком ~270 строк кода > 200 -> два файла по сценариям: ScreenSolver.cs (восстановление экрана) и ScreenSolverFailures.cs (отказы + ResidualM)
- SceneStore: целиком ~265 строк кода > 200 -> два файла по сценариям: SceneStore.cs (запись/чтение, версии, форматы 1 и 2) и SceneStoreRobustness.cs (устойчивость к плохим файлам)

## Сделано

Исходные CanonicalTests.cs и SceneTests.cs удалены (пустыми не остались: все помощники переехали). Все новые файлы в tests/DanceLab.Core.Tests/.

CanonicalTests.cs, до: 26 Fact + 1 Theory = 27 атрибутов:

| Новый файл | Строк кода | Fact + Theory |
|---|---|---|
| CanonicalTests.Helpers.cs | 148 | 0 (CanonSynth, общий помощник, был и раньше виден TrialScorerMotionTests и TrialScorerInvariantTests) |
| CanonicalTests.TrialParams.cs | 25 | 1 |
| CanonicalTests.Canonicalizer.cs | 160 | 7 |
| CanonicalTests.TrialComparer.cs | 53 | 4 |
| CanonicalTests.TrackLoad.cs | 163 | 6 (TempFile внутри, читается только этой группой) |
| CanonicalTests.TrackSample.cs | 78 | 2 (FindReferenceFile внутри) |
| CanonicalTests.TrialScorer.cs | 145 | 6 Fact + 1 Theory (StaticTrack/Swinging/SwingingTrack внутри) |

Сумма после: 26 Fact + 1 Theory = 27. Равно сумме до.

SceneTests.cs, до: 33 Fact:

| Новый файл | Строк кода | Fact + Theory |
|---|---|---|
| SceneTests.Helpers.cs | 77 | 0 (SceneTestHelpers, внутренний класс верхнего уровня + partial-часть с ctor/_dir/Dispose) |
| SceneTests.FloorGeometry.cs | 35 | 2 |
| SceneTests.ScreenPlane.cs | 36 | 2 |
| SceneTests.ScreenSolver.cs | 138 | 6 |
| SceneTests.ScreenSolverFailures.cs | 94 | 6 |
| SceneTests.SceneSettings.cs | 108 | 8 |
| SceneTests.SceneStore.cs | 182 | 5 (AssertDate внутри) |
| SceneTests.SceneStoreRobustness.cs | 82 | 4 |

Сумма после: 33 Fact. Равно сумме до.

Итог по двум файлам: до 60 атрибутов (26 Fact + 1 Theory + 33 Fact), после 60. Каждый новый файл не больше 200 строк кода (максимум 182, locfile.cjs).

Прогон (bash /c/work/dancelab/.pm/copy_check.sh u1 T111f8u1): build exit 0 (TreatWarningsAsErrors=true, предупреждений нет), test exit 0:
- Passed!  - Failed:     0, Passed:   994, Skipped:     2, Total:   996, Duration: 2 s - DanceLab.Core.Tests.dll (net48)
- Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93 - DanceLab.Capture.Tests.dll
- Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23 - DanceLab.Voice.Tests.dll
- Passed!  - Failed:     0, Passed:  1365, Skipped:     0, Total:  1365 - DanceLab.View.Tests.dll

Бриф ждал «Passed ровно 996»: фактически Total ровно 996, из них Passed 994 и Skipped 2. Оба пропуска: SkippableFact в нетронутых файлах PointingRayTests.cs:304 и SceneHeightTests.cs:140 (зависят от окружения), то есть расклад 994+2 существовал и до задачи; перенос на него не влиял. Отказов 0.

## Неверно или неточно

- Классы в групповых файлах объявлены как public partial (CanonicalTests, SceneTests): иначе同名 класс нельзя разнести по файлам, а отдельные классы на группу сменили бы полные имена тестов (namespace.Class.Method), что бриф запрещает («имена тестов не меняются»).
- Общие помощники SceneTests вынесены во внутренний класс верхнего уровня SceneTestHelpers (SceneTests.Helpers.cs); их модификаторы сменены с private на internal (частный случай шага 3 брифа «внутренние классы и методы»). Тела тестов остались слово в слово: шесть вызывающих файлов подключают одну дополнительную директиву `using static DanceLab.Core.Tests.SceneTestHelpers;`: SceneTests.FloorGeometry.cs:8, SceneTests.ScreenPlane.cs:8, SceneTests.ScreenSolver.cs:8, SceneTests.ScreenSolverFailures.cs:8, SceneTests.SceneSettings.cs:8, SceneTests.SceneStore.cs:8. В SceneStoreRobustness.cs и SceneTests.Helpers.cs она не нужна. Для CanonicalTests дополнительных директив нет: CanonSynth и раньше вызывался квалифицированно.
- Полный исходный набор using сохранён во всех новых файлах (бриф: «директивы using прежние»); часть из них в малых файлах не используется: компилятор предупреждений об этом не выдаёт (CS8019 в сборке не включён), сборка чистая.
- Порядок тестов внутри исходного класса не сохранён глобально: группы переехали целиком в свои файлы (например, MirrorSwapWorsensDeviation из конца CanonicalTests.cs: в файл TrialComparer). Текст каждого теста: слово в слово.

## Пропущено

Нет. (В более ранней записи этого отчёта была опечатка «67 Fact» вместо 26: исправлено.)
