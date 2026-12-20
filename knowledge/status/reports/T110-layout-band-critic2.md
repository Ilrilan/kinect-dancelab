# Критик K6. Второй контур: чистка по замечаниям критика K5 (T110y3i)

## Ход работы

Копия `C:\work\dancelab-wt\t110gest`, HEAD 0e1f2de. Только чтение и прогоны; самостоятельные
команды: grep по дереву, git show, расчёт чисел StripMath вручную по коду ядра,
`dotnet build` и `dotnet test` решения целиком с ключом NuitrackNet.

1. **Summary UpdatePauseCameraLayout по коду — верно.**
   Summary `tools/player_trial/GameChrome.cs:2103-2107`: «подложка строками 0,05 H заголовок +
   0,008 H зазор + 0,164 H полоса + 0,062 H нижнее поле; полосы кнопок — слоты StripMath
   (SizePauseBand), индикатор листания в боковых полях полосы; Первый вызов строит ряды
   экранов, далее только пересчёт размеров». Тело: `GameChrome.cs:2129`
   `rows = { 0.05, 0.008, StripMath.BandHeightFrac, 0.062 }` (BandHeightFrac = 0,164 —
   `src/DanceLab.Core/Gestures/StripMath.cs:18`); SizePauseBand — `GameChrome.cs:2140-2141`;
   индикатор — `GameChrome.cs:2147-2148`; «первый вызов строит ряды» — `GameChrome.cs:2120-2125`
   (`if (!_pauseRowsBuilt)`). Прежнего правила в summary нет: grep «0,25 H» и «0,10 H» по
   GameChrome.cs — 0 вхождений; диф коммита показывает удаление именно старого summary
   («колонка 0,25 H, зазор 0,10 H; ряды всегда из пяти колонок»). Замечание: фраза «ряды
   экранов паузы всегда из пяти колонок» осталась в другом summary — поля `_pauseRowsBuilt`
   (`GameChrome.cs:444`), к summary метода она не относится и описывает ряды ракурсов
   (CameraRowsBuilder), не рамку.

2. **Мёртвый метод удалён — верно.**
   `grep -rn ComputeCursorMetrics src tools tests` — 0 вхождений (exit 1, пустой вывод).
   `MeanSpeedsDegPerSec` остался во вложенном `CaptureRegression` (класс с
   `MainWindow.cs:10079`): определение `MainWindow.cs:10160`. Живой вызов —
   `tests/DanceLab.View.Tests/CaptureRegressTests.cs:57`
   (`MainWindow.CaptureRegression.MeanSpeedsDegPerSec(samples)`, внутри факта
   Jump30Deg_CountsAsMovementNotCalm, строка 52); внутри самого MainWindow.cs вызовов нет —
   единственное вхождение это определение. Честный `CursorMetrics` на месте:
   `tools/player_trial/CursorMetrics.cs:121` вызывает свой `MeanSpeedsDegPerSec`
   (`CursorMetrics.cs:370`).
   Факты в CaptureRegressTests.cs — 9 `[Fact]`: CountEvents_SplitsNodIntervals,
   CountEvents_NodsTailInterval, Jump30Deg_CountsAsMovementNotCalm,
   Percentile_InterpolatesLinearly, CaptureRegress_RequiresReplayKey,
   ExpectationsOf_MovementsCatalogPathSelectsMovements,
   ExpectationsOf_PointingCatalogPathSelectsPointing, ExpectationsOf_OtherPathGivesNone,
   ExpectationsOf_IsCaseInsensitive. Проверка MeanSpeedsDegPerSec среди них есть
   (Jump30Deg_CountsAsMovementNotCalm, вызов на :57).
   Без живых вызовов остались: приватный `SampleNear` — `MainWindow.cs:10193`, 1 вхождение
   по решению (только определение, вызывающих нет); константа `StepOverPx = 10.0` —
   `MainWindow.cs:10091`, 1 вхождение по решению (только объявление). Подтверждено.

3. **Панель наставника ровно два слота — верно.**
   `tools/player_trial/PreGameChrome.cs:3729-3733`: единственный вызов
   `StripMath.Row(5, width, height, false)` и `return (row[0].X, row[1].Right - row[0].X)`;
   прежней формулы в методе нет (тело — три строки, без 0,10 H / 0,05 H / деления на пять).
   `PlaceTutorialColumn` `PreGameChrome.cs:3708-3722`: отступ
   `panelLeft + panelWidth + (TutorialColumnGapFrac * height)`; `TutorialColumnGapFrac = 0.15`
   — `PreGameChrome.cs:1162`.
   Числа по коду StripMath (`StripMath.cs:33` margin 0,062; `:39` gap 0,031; `:80` слот;
   cap 0,50 H не срабатывает): 1320x780 → margin 48,36, gap 24,18, слот 225,312 →
   панель 48,36 … 48,36+2·225,312+24,18 = 523,164 ≈ 523,16. 990x600 → margin 37,20,
   gap 18,60, слот 168,24 → панель 37,20 … 392,28. Совпадает с ожиданием.
   Тест `tests/DanceLab.View.Tests/LayoutBandRecordsTests.cs:324-346`
   TutorialScreen_MentorPanel_AlignedWithFirstContentSlot: MentorLeft против `slots[0].X`
   и MentorRight против `slots[1].Right` (`:339`, `:342`), корни RootWidth/RootHeight =
   1320/780 (`:33-34`) и TutorialNarrowRootWidth/Height = 990/600 (`:40-41`), Px = 1,0
   (`:44`). MentorLeft/MentorRight снимаются с реального визуала панели
   (`LayoutBandRecordsTests.cs:599-603`).

4. **Прогон решения — верно.** Сборка: ошибок 0, предупреждений 0. Тесты решения целиком
   (--no-build): Core 377 пройдено / 0 не пройдено; Capture 55 / 0; View 254 / 0;
   Voice 9 пройдено, 1 пропущен (Fixtures_RecognizedAsTheirPhrases — нет папки data), 0
   не пройдено. Совпадает с ожиданием ведущего проекта.

5. **git show --stat 0e1f2de — верно.** Ровно пять файлов: CaptureRegressTests.cs (45),
   LayoutBandRecordsTests.cs (32), GameChrome.cs (9), MainWindow.cs (60),
   PreGameChrome.cs (19); 37 insertions(+), 128 deletions(-). GameChrome.cs — только строки
   комментария (диф: −4/+5, все внутри summary-блока). MainWindow.cs — только удаления:
   0 добавленных, 60 удалённых (диф: мёртвый ComputeCursorMetrics с его summary).

## Итог

- 1: подтверждено (числа summary = числа тела; старого правила в summary нет)
- 2: подтверждено (ComputeCursorMetrics — 0 вхождений; 9 фактов, имена выше; SampleNear и
  StepOverPx остались по 1 вхождению — только определения, без вызовов; живой вызов
  MeanSpeedsDegPerSec — тест CaptureRegressTests.cs:57, в самом коде окна вызовов нет)
- 3: подтверждено (формула, числа 48,36–523,164 и 37,20–392,28, тест обоих краёв, Px=1)
- 4: подтверждено (Core 377, Capture 55, View 254, Voice 9 + 1 пропуск; падений нет)
- 5: подтверждено (5 файлов, +37/−128; GameChrome только комментарий; MainWindow только удаления)
- Полный прогон: dotnet build DanceLab.sln -p:NuitrackNet=… — успешно, 0 ошибок,
  0 предупреждений; dotnet test DanceLab.sln --no-build — 695 пройдено + 1 пропущен,
  0 не пройдено (Core 377, Capture 55, View 254, Voice 9+1).

Чек-лист: 5 из 5 подтверждено, неверных нет, неподтверждённых нет.
