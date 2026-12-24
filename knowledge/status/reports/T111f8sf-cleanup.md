# T111f8sf: cleanup dead members and Nuitrack timestamp order

Status: in progress

Progress log:

All five edits applied (Utf8NoBom + using System.Text in SkeletonRecord.cs, sensorId field and assignment in KinectPoseSource.cs, limbJoints in PoseReconstructor.cs, LambdaCeiling in ScreenNewtonSolver.cs, host timestamp order in NuitrackPoseSource.cs OnDepth/OnColor). Grep confirmed before each removal: members not read anywhere in src/tools/tests. Running copy_check.sh sf.

Result: done

- Сделано:
| файл | что удалено или возвращено | чем подтверждено |
| src/DanceLab.Capture/SkeletonRecord.cs | удалено поле Utf8NoBom и ставшая ненужной using System.Text; | grep: UTF8Encoding был только в удалённой строке; сборка exit 0 |
| src/DanceLab.Capture.Kinect/KinectPoseSource.cs | удалено поле sensorId и его присваивание в конструкторе (параметр конструктора сохранён, идёт в SensorInfo) | grep по src/tools/tests: других чтений нет |
| src/DanceLab.Core/Reconstruction/PoseReconstructor.cs | удалены локальная limbJoints и три limbJoints.Add(...); using System.Collections.Generic; оставлена (Dictionary и List остались в файле) | grep: limbJoints только в этих строках |
| src/DanceLab.Core/Scene/ScreenNewtonSolver.cs | удалена константа LambdaCeiling (отдельного комментария у неё не было) | grep: одно вхождение, объявление |
| src/DanceLab.Capture.Nuitrack/NuitrackPoseSource.cs | в OnDepth и OnColor возвращён прежний порядок: var host = DateTime.UtcNow.Ticks; до Marshal.Copy внутри ToImage, в ToImage передаётся host | grep: оба вызова ToImage заменены |

Проверка: bash /c/work/dancelab/.pm/copy_check.sh s37-cleanup sf; build exit 0, test exit 0.
sf_test.out:Passed!  - Failed:     0, Passed:   922, Skipped:     2, Total:   924, Duration: 3 s - DanceLab.Core.Tests.dll (net48)
sf_test.out:Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93, Duration: 8 s - DanceLab.Capture.Tests.dll (net48)
sf_test.out:Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23, Duration: 1 s - DanceLab.Voice.Tests.dll (net48)
sf_test.out:Passed!  - Failed:     0, Passed:   996, Skipped:     0, Total:   996, Duration: 18 s - DanceLab.View.Tests.dll (net48)
Числа тестов совпадают с брифом (Core 924, View 996, Capture 93, Voice 23; пропуски от фикстур).

- Неверно или неточно: нет.
- Пропущено: нет.
