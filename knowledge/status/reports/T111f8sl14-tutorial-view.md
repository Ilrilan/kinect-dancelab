# T111f8sl14: разбор tools/player_trial/PreGameChrome.Tutorial.cs

Статус: в работе
Дата: 2026-12-25

## Прогресс


## Перечень сущностей по коду (исходник: tools/player_trial/PreGameChrome.Tutorial.cs, 208 строк кода)

| Сущность | Обязанность | Члены (строки исходника) | Строк кода | Зависимости | Новый путь и тип |
| --- | --- | --- | --- | --- | --- |
| Логика шагов и плана | маска шагов «да», позиция шага в плане, равенство планов | IsYesStep 240-244, IndexInPlan 226-237, SamePlan 246-262 | 26 | TutorialStep (DanceLab.Core.Gestures), без WPF | tools/player_trial/TutorialPlanSteps.cs, internal static |
| Точки шагов (полоса прогресса) | построение точек по числу шагов плана, раскраска пройдено-текущая-будущее | BuildTutorialDots 209-224, цикл раскраски в RebuildTutorialPanel 185-195 | 22 | Panel, List of Ellipse, GameStyle, TutorialStep | tools/player_trial/TutorialDotsTrack.cs, internal sealed |
| Учебный курсор | видимость слоя и положение кольца с линией по шагу и времени | блок курсора в ShowTutorial 116-130 | 15 | Canvas, Ellipse, Line, GestureLeader.PointPeriodSec, TutorialPlanSteps | tools/player_trial/TutorialCursorAnimator.cs, internal sealed |
| Колонка текста и геометрия панели наставника | общий источник формулы StripMath.Row для панели и колонки | PlaceTutorialColumn 268-282, MentorPanelGeometry 288-292 | 18 | FrameworkElement root/infoPanel, StripMath, TutorialColumnGapFrac | tools/player_trial/TutorialColumnPlacer.cs, internal sealed |
| Остаётся в исходном файле | поверхность для проверок и экран обучения | свойства 34-65, ShowTutorialPlan 71-89, ShowTutorial 95-131, SetTutorialSpeaker 133-136, RebuildTutorial 142-158, PlaceTutorialBand 163-174, RebuildTutorialPanel 178-206, SetTutorialHoldText 295-298; обёртки BuildTutorialDots, PlaceTutorialColumn, MentorPanelGeometry (их вызывают PreGameChrome.cs и PreGameChrome.Navigation.cs) | | поля класса из PreGameChrome.cs, ITutorialView, GameStyle, GestureLeader, StripMath | не выносится: публичная/частная поверхность частичного класса, читается другими файлами |

Счёт до: DanceLab.View.Tests = 1701 тестов. Имена новых типов проверены поиском, свободны.

## Проверка и размеры

Проверка: bash /c/work/dancelab/.pm/copy_check.sh sl14-tutorialview sl14tut, один прогон:
build exit 0, ошибок 0; test exit 0; строки Passed! по всем проектам:
- Passed! - DanceLab.Core.Tests: Passed 1065, Skipped 2
- Passed! - DanceLab.Capture.Tests: Passed 93
- Passed! - DanceLab.Voice.Tests: Passed 22, Skipped 1
- Passed! - DanceLab.View.Tests: Passed 1714, Failed 0

Число тестов DanceLab.View.Tests: до 1700, после 1714, рост 14 = число новых фактов.

| Файл | Строк кода до | Строк кода после |
| --- | --- | --- |
| tools/player_trial/PreGameChrome.Tutorial.cs | 208 | 138 |
| tools/player_trial/TutorialPlanSteps.cs | - | 39 |
| tools/player_trial/TutorialDotsTrack.cs | - | 46 |
| tools/player_trial/TutorialCursorAnimator.cs | - | 38 |
| tools/player_trial/TutorialColumnPlacer.cs | - | 36 |
| tests/DanceLab.View.Tests/TutorialPlanStepsTests.cs | - | 40 |
| tests/DanceLab.View.Tests/TutorialDotsTrackTests.cs | - | 88 |
| tests/DanceLab.View.Tests/TutorialCursorAnimatorTests.cs | - | 72 |
| tests/DanceLab.View.Tests/TutorialColumnPlacerTests.cs | - | 57 |

Новые тесты: 4 файла, 14 фактов (TutorialPlanSteps 3, TutorialDotsTrack 4, TutorialCursorAnimator 4,
TutorialColumnPlacer 3); xunit без окна, WPF-факты через StaRunner. Прежние тесты не менялись.

Примечание: Directory.Build.props задаёт Platforms x64, решение собирает и тестирует
bin/x64/Debug/net48; в bin/Debug/net48 осталась устаревшая dll разведочного прогона до правок,
на проверку не влияет.

## Неверно или неточно

- Первичный счёт тестов 1701 включал служебную строку пути dll в выводе list; точный счёт:
  до 1700, после 1714. Расхождение чисел первого прогона (1714) с предварительным списком
  объяснено тем же и устаревшей dll в bin/Debug; подтверждено точным списком x64-сборки (1714).
- Файл TutorialCursorAnimatorTests.cs первый раз был записан с обрывом по ошибке набора,
  сразу перезаписан корректной версией до сборки; на результат не повлиял.

## Пропущено

нет
