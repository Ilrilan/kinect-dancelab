# T111f8sa7: дробление src/DanceLab.Core/Reconstruction/PoseReconstructor.cs

Дата: 24.12.2026
Исполнитель: implementer (GLM-5.3-Flash)
Копия: C:/work/dancelab-wt/s7-poserecon

## Ход работы

Прочитан исходник (455 строк, счётчик 371 LOC). До дробления сущностей:
- фактические сущности в файле: векторная математика (V), состояние конечности (LimbState),
  геометрия локтя (Elbow + PerpComponent), проверки надёжности сырого сустава (IsMissing,
  MeasuredConfidence, BaseReliable, SpeedOk, JitterOk, Pos, MarkMeasured + history/lastMeasured),
  достройка конечности по частям тела (ProcessLimb, 94 LOC), оркестрация и публичный API (Process, Reset, BoneLengths, SetBoneLengths);
- кандидаты брифа «опора» и «достроенные углы головы» в этом файле отсутствуют: «удержание
  относительно опоры» (корень конечности) — ветка внутри ProcessLimb, отдельно не выносится без
  перекройки кода; логики углов головы в файле нет (есть только поля HeadYawDeg/HeadPitchDeg
  в ReconstructedPose, Types.cs, файл не трогается).

| Сущность | Обязанность | Члены (строки исходника) | LOC | Зависит от | Новый файл / тип |
| --- | --- | --- | --- | --- | --- |
| V | векторная математика 3D | ctor 9-14, Length 20, операторы 22-26, Dot 28, Normalized 30-34 | ~20 | System | V.cs / internal readonly struct V |
| LimbState | состояние конечности: выученные длины костей, память движения | поля 382-383, свойства 385-401, ResetMotion 403-412, Learn 414-445, Median 447-452; константа SampleWindow 44 (едет вместе с Learn) | ~55 | V, LimbLengths | LimbState.cs / internal sealed class LimbState |
| геометрия локтя | локоть по пересечению двух сфер с пределом сгиба, выбор нормали | Elbow 331-371, PerpComponent 374-378 | ~36 | V, LimbState, p.MaxFlexionDeg (параметр) | ElbowSolver.cs / internal static class ElbowSolver, метод Solve |
| JointGate | надёжность сырого сустава: IsMissing, уверенность, скорость, дрожание; история положений и последних измерений | IsMissing 168-169, MeasuredConfidence 171, Pos 173, BaseReliable 176-189, SpeedOk 191-205, JitterOk 207-216, MarkMeasured 321, поля history 49 и lastMeasured 50 | ~40 | V, RawJoint, ReconstructionParameters, trackerId | JointGate.cs / internal sealed class JointGate (+ методы Observe/Clear для истории) |
| достройка конечности | решение измерен/достроен/удержан/потерян для опоры-середины-конца | ProcessLimb 218-319, Measured 323, Invalid 325 | ~97 | LimbState, JointGate, ElbowSolver, ReconstructedJoint | LimbRebuilder.cs / internal sealed class LimbRebuilder |
| остаётся в PoseReconstructor | оркестрация и публичный API | ctor 53-61, BoneLengths 64-79, SetBoneLengths 82-91, Reset 94-103, Process 105-166, DefaultDt 43 | ~100 | все выше | PoseReconstructor.cs (публичные имена и сигнатуры прежние) |

Примечания:
- ProcessLimb (94 LOC) переносится слово в слово в LimbRebuilder: это существующий метод,
  новый не создаётся; разрезать его на части запрещает правило переноса без изменений.
- Для тестов новых internal-типов добавляется новый файл InternalsVisibleTo.cs в
  src/DanceLab.Core/Reconstruction/ по образцу существующего InternalsVisibleTo в
  DanceLab.Capture.Kinect; это новый файл, существующие файлы не меняются.
- Plan: тесты VTests (5 фактов), LimbStateTests (5), ElbowSolverTests (5), JointGateTests (6),
  LimbRebuilderTests (6) в tests/DanceLab.Core.Tests/, всего +27 фактов.

Статус: проверка copy_check (метка sa7) пройдена после одной доработки тестовой геометрии.

Прогон проверки: `bash /c/work/dancelab/.pm/copy_check.sh s7-poserecon sa7`
- сборка решения: exit 0, без ошибок и предупреждений (в проекте предупреждения считаются ошибками);
- DanceLab.Core.Tests: `Passed! - Failed: 0, Passed: 622, Skipped: 2, Total: 624`;
- DanceLab.Capture.Tests: `Passed! - Failed: 0, Passed: 57, Skipped: 0, Total: 57`;
- DanceLab.Voice.Tests: `Passed! - Failed: 0, Passed: 9, Skipped: 1, Total: 10`;
- DanceLab.View.Tests: `Passed! - Failed: 0, Passed: 901, Skipped: 0, Total: 901`.

Число тестов DanceLab.Core.Tests: было 597 (595 passed + 2 skipped), стало 624 (622 passed +
2 skipped): рост ровно на 27 новых фактов, прежние тесты не менялись.

Первая итерация проверки: 4 моих новых факта LimbRebuilderTests падали, потому что тестовая
геометрия ставила корень конечности в (0,0,0), а это попадает под правило вырожденных координат
IsMissing (все |x| < 0.01 = потерянный сустав). Код не менялся: корень сдвинут в (0.5, 0.5, 2.5),
длины костей и проверяемые ветви прежние. Это дефект теста, не перенесённого кода.

## Сделано

Размеры до и после (счётчик locfile.cjs):

| Файл | До, LOC | После, LOC |
| --- | --- | --- |
| src/DanceLab.Core/Reconstruction/PoseReconstructor.cs | 371 | 115 |
| src/DanceLab.Core/Reconstruction/V.cs | новый | 26 |
| src/DanceLab.Core/Reconstruction/LimbState.cs | новый | 64 |
| src/DanceLab.Core/Reconstruction/ElbowSolver.cs | новый | 48 |
| src/DanceLab.Core/Reconstruction/JointGate.cs | новый | 67 |
| src/DanceLab.Core/Reconstruction/LimbRebuilder.cs | новый | 110 |
| src/DanceLab.Core/Reconstruction/InternalsVisibleTo.cs | новый | 2 |
| tests/DanceLab.Core.Tests/VTests.cs | новый | 53 |
| tests/DanceLab.Core.Tests/LimbStateTests.cs | новый | 69 |
| tests/DanceLab.Core.Tests/ElbowSolverTests.cs | новый | 60 |
| tests/DanceLab.Core.Tests/JointGateTests.cs | новый | 75 |
| tests/DanceLab.Core.Tests/LimbRebuilderTests.cs | новый | 124 |

- Сущности PoseReconstructor.cs вынесены в файлы той же папки src/DanceLab.Core/Reconstruction/:
  V.cs (векторная математика, 26 LOC), LimbState.cs (состояние конечности и обучение длин костей,
  64), ElbowSolver.cs (геометрия локтя, Elbow+PerpComponent, 48), JointGate.cs (надёжность сырого
  сустава: IsMissing/уверенность/скорость/дрожание/история, 67), LimbRebuilder.cs (достройка
  конечности, ProcessLimb перенесён слово в слово, 110), InternalsVisibleTo.cs (2, новый файл,
  по образцу InternalsVisibleTo в DanceLab.Capture.Kinect).
- PoseReconstructor.cs: 371 -> 115 LOC; публичная поверхность прежняя (ctor, BoneLengths,
  SetBoneLengths, Reset, Process), поведение не менялось; ProcessLimb (94 LOC) остался прежним
  методом, перенесён без нарезки, потому что правило переноса запрещает менять структуру метода.
- Новые тесты в tests/DanceLab.Core.Tests/: VTests (5 фактов), LimbStateTests (5),
  ElbowSolverTests (5), JointGateTests (6), LimbRebuilderTests (6), суммарно 27 фактов,
  каждый файл меньше 200 LOC.
- Проверка copy_check зелёная: сборка exit 0 без предупреждений, все 4 тестовых проекта Passed!
  (числа выше).
- Кандидаты брифа: «достройка суставов по частям тела» = LimbRebuilder; «опора» отдельной
  сущностью не выделена (удержание относительно корня - ветка внутри ProcessLimb); «достроенные
  углы головы» в этом файле отсутствуют (есть только поля HeadYawDeg/HeadPitchDeg в
  ReconstructedPose, Types.cs не трогался).

## Неверно или неточно

- InternalsVisibleTo.cs: для тестов новых internal-типов (V, LimbState, JointGate, ElbowSolver,
  LimbRebuilder) потребовался атрибут InternalsVisibleTo("DanceLab.Core.Tests"). Это новый файл,
  существующие файлы не менялись, публичная поверхность PoseReconstructor прежняя; отмечаю,
  потому что расширяет видимость сборки для тестов.
- ProcessLimb в LimbRebuilder.cs - метод на 94 LOC (больше 80): существующий код перенесён слово
  в слово; нарезка метода запрещена правилом переноса брифа.
- До/после числа тестов "до" получены вычитанием (597 = 624 - 27), отдельный прогон до правок
  не делался ради бюджета; первая итерация подтвердила consistency (622 = 618 + 4 починенных).

## Пропущено

- Нет: все пункты брифа выполнены (сущности, тесты, размеры, проверка, таблица размеров).

