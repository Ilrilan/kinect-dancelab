# T111f12g: доводка по ревью коммита T111f12f

Статус: готово (влито в main, dbbfd7ed)

Бриф: .pm/briefs/audit/T111f12g.md. Отчёт ревьюера: knowledge/status/reports/review-f12f.md.

## Ход работы

- Прочитал бриф, создал файл статуса.
- Прочитал отчёт ревьюера (review-f12f.md) и целевые файлы в копии; таблица ступеней
  SpeedStepTable: 0,5 / 1,0 / 1,5 / 2,0.
- Внёс правки по пунктам 1-4 (4 файла), git grep по VideoFrameStepTests.cs старых имён
  и речи про слайдер не находит; дифф ограничен ожидаемыми файлами.
- Запускаю прогон: bash /c/work/dancelab/.pm/copy_test.sh f12g f12gv view Tests.
- Прогон прошёл: сборка без ошибок (error lines in build: 0, exit 0), тесты View
  2519 прошло, 0 отказов (было 2518 плюс один новый факт).

## Итог

Сделано:
1. tests/DanceLab.View.Tests/RecordFlowNodeSetSpeedTests.cs:27-41: второй факт
   RecordFlowNode_StepSpeed_MovesToAdjacentSpeedStep: прямой вызов
   ((IRecordFlowNode)window).StepSpeed(+1) реального узла окна от 1,0
   (строка 34); скорость встала на соседнюю ступень таблицы SpeedStepTable 1,5,
   подпись ShowSpeed «x1.5»; тем же телом StepSpeed(-1) обратно к 1,0 с подписью
   «x1.0». Заголовок файла дополнен упоминанием StepSpeed (строки 1-4).
2. tests/DanceLab.View.Tests/VideoFrameStepTests.cs:5 и :16: «зум слайдера»
   заменён на значение кадра; факты переименованы:
   NotReady_VideoOff_ReturnsFrameValueAndClearsView (:29),
   FrameValue_ClampedToThree (:80), FrameValue_ClampedToOne (:93).
3. tests/DanceLab.View.Tests/MainWindowStartValuesTests.cs:3: в заголовке к списку
   сценариев S2, S3, S5 добавлен S4.
4. tools/player/Features/ViewsFeature.cs:256-257: в комментарии пересылка названа
   по месту кода (MainWindow.Views.cs, OnZoomChanged на строке 54), подписки
   ползков названы отдельно (WindowViewParts и WindowChromeSetup).

Неверно или неточно: бриф расходится с кодом? Нет, расхождений не нашёл.
Параметры sliderZoom цепочки призрака (SetGhostFrame, FrameFollower,
SceneFollower, заглушки тестов) не трогал, как велел бриф.

Пропущено: нет.

Прогон: bash /c/work/dancelab/.pm/copy_test.sh f12g f12gv view Tests: сборка
без ошибок и предупреждений (error lines in build: 0, exit 0), тесты View
прошло 2519, отказов 0.

Статус: готово, влито в main (dbbfd7ed).
