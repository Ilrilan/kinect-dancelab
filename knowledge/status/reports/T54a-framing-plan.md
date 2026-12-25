# T54a: план кадра FramingPlan (S48)

Спека: specs/player/player.md, раздел «Кадрирование по плану трека (S48, S49)», правила 1-6.

## План
- [x] Прочитать спеку и соседние файлы (FrameFollower.cs, ScreenBox.cs, CameraRing.cs, тесты)
- [x] FramingPlan.cs — новый класс (константы, конструктор, Zoom, IsCapped, Box)
- [x] FrameFollower.cs — только TryGetFrame в CamTrack
- [x] FramingPlanTests.cs — 8 тестов
- [x] dotnet build src/DanceLab.View/DanceLab.View.csproj — 0 ошибок, 0 предупреждений
- [x] dotnet test tests/DanceLab.View.Tests — все зелёные (ожидалось 59)

## Ход работы
- Начато 2026-12-14.
- Прочитаны specs/player/player.md (правила 1-6 совпадают с брифом), FrameFollower.cs,
  ScreenBox.cs, тесты FrameFollowerTests.cs. Особенности: net48 (double.IsFinite нет —
  приватный IsFinite как в TourSchedule.cs), TreatWarningsAsErrors, ShoePadRows = 75
  берётся из FrameFollower.
- Сверил математику теста 6 (аналитически): спросы Dn = 2.2256, Dt = 1.9552,
  предвидение отдаления ровно 20 кадров (100..119), удержание держит Dt до кадра 209,
  подъём с 210 упирается в Dn к кадру 256 — все ожидания брифа сходятся.
- Пишу FramingPlan.cs, правку CamTrack.TryGetFrame и тесты.
- Файлы написаны: src/DanceLab.View/FramingPlan.cs (новый),
  src/DanceLab.View/FrameFollower.cs (только CamTrack.TryGetFrame),
  tests/DanceLab.View.Tests/FramingPlanTests.cs (новый, 8 фактов).
- Сборка: dotnet build src/DanceLab.View/DanceLab.View.csproj — успешно,
  «Предупреждений: 0, Ошибок: 0» (дословно ниже).
  MSBuild version 17.3.2+561848881 for .NET
  DanceLab.View -> ...\bin\Debug\net48\DanceLab.View.dll
  Сборка успешно завершена. Предупреждений: 0, Ошибок: 0. Прошло 00:00:02.16
- Запускаю тесты.

## Результаты проверок (дословно)
1. `dotnet build src/DanceLab.View/DanceLab.View.csproj`:

```
MSBuild version 17.3.2+561848881 for .NET
  Определение проектов для восстановления...
  Все проекты обновлены для восстановления.
  DanceLab.Capture -> C:\work\dancelab\src\DanceLab.Capture\bin\Debug\net48\DanceLab.Capture.dll
  DanceLab.Core -> C:\work\dancelab\src\DanceLab.Core\bin\Debug\net48\DanceLab.Core.dll
  DanceLab.View -> C:\work\dancelab\src\DanceLab.View\bin\Debug\net48\DanceLab.View.dll

Сборка успешно завершена.
    Предупреждений: 0
    Ошибок: 0

Прошло времени 00:00:02.16
```

2. `dotnet test tests/DanceLab.View.Tests` (без --no-build):

```
Тестовый запуск для C:\work\dancelab\tests\DanceLab.View.Tests\bin\Debug\net48\DanceLab.View.Tests.dll (.NETFramework,Version=v4.8)
Программа Microsoft (R) Test Execution Command Line Tool версии 17.3.3 (x64)
Запуск выполнения тестов; подождите...
Общее количество тестовых файлов (1), соответствующих указанному шаблону.
Пройден!   : не пройдено     0, пройдено    59, пропущено     0, всего    59, длительность 103 ms. - DanceLab.View.Tests.dll (net48)
```

Ожидалось 59 (было 51 + 8 новых) — совпало, все зелёные.

## Примечания
- Замечание по брифу: тест 4 «DegenerateBox_Capped» (bbox [900, 500, 1020, 505]) на деле
  не попадает в вырожденную ветку правила 1 — видимая рамка после запасов головы/обуви
  имеет высоту 128 px (> MinVisiblePx); спрос 4.0 достигается клампом правила 3.
  Ожидаемые значения брифа (Zoom == MaxAutoZoom, IsCapped == true) выполняются; ветка
  MinVisiblePx в коде есть, но отдельного теста на неё в брифе нет.
- Другие файлы не трогались; git не использовался.

ГОТОВО
