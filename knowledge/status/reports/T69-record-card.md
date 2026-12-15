# T69: карточка записи, полоса поз, миниатюры (S65, S70)

- [x] A. GhostCanvas: ShowFloor, ReferencePoseHeightM, SetStaticView
- [x] B. PreGameChrome: миниатюры и карточки
- [x] C. PreGameChrome: экран карточки записи
- [x] D. MainWindow: OpenRecord, PoseStrip, ветка record
- [x] E. Program.cs
- [x] F. сборка и тесты
- [x] G. снимки

Заметка: строка показателей брифа 190+220+110=520 px не помещается в правую колонку
панели 860 (слева полоса 4x130=520); показатели размещены на всю ширину панели
строкой ниже двух колонок, все заданные размеры элементов соблюдены.

Заметка: seq из брифа gLO_sBM_cAll_d14_mLO5_ch02 (DefaultSeq программы) отсутствует
в specs/player/trial-set.txt — снимок по нему упал в библиотеку. Переснято по
существующей gLO_sBM_cAll_d14_mLO5_ch01.

Сборка: dotnet build DanceLab.sln — 0 предупреждений, 0 ошибок (2026-12-15).
Тесты: dotnet test tests/DanceLab.View.Tests — 56 пройдено, 0 не пройдено (было 56).
Снимки: record.png 105902, record-jb.png 104177, library.png 117151 байт.
Задача выполнена, отчёт отправлен ПМ.

## T69b: раскладка карточки записи, выбор кадров, вписывание фигуры

- [x] A. GhostCanvas.ReferencePoseWidthM
- [x] B. PreGameChrome: PickPose, SetRecord, миниатюры, раскладка
- [x] C. MainWindow: убрать PoseStrip
- [x] D. сборка и тесты
- [x] E. снимки

Сборка: dotnet build DanceLab.sln — 0 предупреждений, 0 ошибок (2026-12-15).
Тесты: dotnet test tests/DanceLab.View.Tests — 56 пройдено, 0 не пройдено.
Снимки: record.png 109764, record-jb.png 108077, library.png 117593 байт.
Задача T69b выполнена, отчёт отправлен ПМ.

## T69c: миниатюра на корне позы, порог семи костей

- [x] A. GhostCanvas.SetStaticView
- [x] B. PreGameChrome.PickPose
- [x] C. сборка, тесты, снимки

Сборка: dotnet build DanceLab.sln — 0 предупреждений, 0 ошибок (2026-12-15).
Тесты: dotnet test tests/DanceLab.View.Tests — 56 пройдено, 0 не пройдено.
Снимки: record-jb.png 118903, record.png 109313 байт.
Задача T69c выполнена, отчёт отправлен ПМ.
