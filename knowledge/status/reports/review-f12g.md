# Ревью первого контура: T111f12g, доводка по отчёту review-f12f

Коммит dbbfd7ed (черри-пик 6e76fff8). Задача: закрыть «Стоит поправить» 1-2 и «Заметки» 3 и 5 отчёта knowledge/status/reports/review-f12f.md. Только чтение: сборка, тесты и окно не запускались.

Итог: блокирующего нет. Все четыре пункта предыдущего отчёта закрыты, поведение игры не изменилось. «Стоит поправить» 3 из review-f12f.md повторилось в новом отчёте исполнителя.

## Блокирует

Пусто.

## Стоит поправить

1. Отчёт исполнителя влит с рабочим статусом в шапке при готовом итоге. knowledge/status/reports/T111f12g-review-fixes.md:3 `Статус: в работе` и там же :47 `Статус: готово, ждёт влива.` Это тот же род, что «Стоит поправить» 3 в review-f12f.md:17 для отчёта T111f12f: повтор из задачи в задачу. На код не влияет.

## Заметки

1. Пункт 1 брифа подтверждён: факт проверяет названное и идёт в реальный узел окна, не слабый. tests/DanceLab.View.Tests/RecordFlowNodeSetSpeedTests.cs:28 `public void RecordFlowNode_StepSpeed_MovesToAdjacentSpeedStep()`, :32 `var window = new MainWindow(new Options());`, :34 `((IRecordFlowNode)window).StepSpeed(+1);`, :35 `Assert.Equal(1.5, window.speedFactor);`, :36 `Assert.Equal("x1.5", window.debugPanel.SpeedValue.Text);`, :37 `((IRecordFlowNode)window).StepSpeed(-1);`, :38 `Assert.Equal(1.0, window.speedFactor);`, :39 `Assert.Equal("x1.0", window.debugPanel.SpeedValue.Text);`. Окно реализует интерфейс: tools/player/MainWindow.Flow.Record.cs:84 `internal sealed partial class MainWindow : IRecordFlowNode`, реализация явная, :222 `void IRecordFlowNode.StepSpeed(int direction)`, поэтому вызов через интерфейс попадает в окно. Заглушка tests/DanceLab.View.Tests/FlowPreGameActionsStubNode.Record.cs:31 `public void StepSpeed(int direction) => Note("StepSpeed:" + direction);` в новом факте не участвует. Проверены предусловие (:33), обе проекции (поле окна и подпись панели) и оба направления. Тело метода на :222 не читал: файл диффом не тронут.

2. Охват нового факта ограничен серединой таблицы. tools/player/GameChrome.cs:28 называет ступени `Ступени скорости «0,5×», «1×», «1,5×», «2×»`, :29 `public static (string Text, double Speed)[] SpeedSteps => SpeedStepTable.All;`. На отрезке 1,0 и 1,5 шаг по таблице и линейное приращение 0,5 дают одинаковый результат, факт не заметит подмены подбора по таблице на приращение. Различает только край таблицы: от 2,0 вверх остаётся 2,0, от 0,5 вниз остаётся 0,5. Задание в сообщении коммита и в review-f12f.md:13 выполнено точно, это предложение на будущее (одна-две строки в том же теле).

3. Пункт 2 брифа подтверждён, новых неточностей не нашёл.
   - tests/DanceLab.View.Tests/VideoFrameStepTests.cs: речи про слайдер не осталось, `git grep -n -i "слайдер\|SliderZoom\|зум" dbbfd7ed -- tests/DanceLab.View.Tests/VideoFrameStepTests.cs` пуст (до правки было 5 строк, review-f12f.md:15). Новые имена на местах: :29 `public void NotReady_VideoOff_ReturnsFrameValueAndClearsView()`, :80 `public void FrameValue_ClampedToThree()`, :93 `public void FrameValue_ClampedToOne()`. Старые имена по репо остались только в историческом отчёте: `git grep -n "ReturnsSliderZoom\|SliderZoom_Clamped" dbbfd7ed` даёт одну строку, knowledge/status/reports/review-f12f.md:15.
   - tests/DanceLab.View.Tests/MainWindowStartValuesTests.cs:3 `сценарии S2, S3, S4, S5`: файл содержит факт входа игрового ползка кадра, его комментарий :61 `// отладочной панели (WindowViewParts; specs/player/values-owner-change.md, S4)`. По спеке specs/player/values-owner-change.md:22 сценарий S4 это значение кадра и его входы, `оба ползка передают своё значение аргументом одной пересылкой окна`.
   - tools/player/Features/ViewsFeature.cs:256 `ползка передают своё значение аргументом одной пересылки окна (MainWindow.Views.cs),` и :257 называют подписки `WindowViewParts и WindowChromeSetup`. Сходится с кодом: пересылка tools/player/MainWindow.Views.cs:54 `internal void OnZoomChanged(double value) => viewsFeature.OnZoomChanged(value);`, подписки tools/player/Startup/WindowChromeSetup.cs:51 `window.debugPanel.ZoomSlider.ValueChanged += (s, e) => window.OnZoomChanged(window.debugPanel.ZoomSlider.Value);` и tools/player/Startup/WindowViewParts.cs:113 `window.game.ZoomSelected += (s, v) => window.OnZoomChanged(v);`. Третий вызов tools/player/Startup/WindowChromeSetup.cs:61 `window.OnZoomChanged(window.opts.Zoom ?? 1.0);` это стартовое значение, в комментарии оно названо отдельно (:255).

4. Пункт 3 брифа подтверждён: лишнего нет, игра не изменилась. В коммите 5 файлов; в tools/player изменены только строки XML-комментария tools/player/Features/ViewsFeature.cs:256-258; в тестах один новый факт, три переименования фактов и комментарии; пятый файл это отчёт исполнителя. Суммы строк сходятся с --stat: добавлений 47 + 19 + 7 + 1 + 3 = 77, удалений 2 + 7 + 1 + 2 = 12.

5. Неточность диапазона в отчёте исполнителя: knowledge/status/reports/T111f12g-review-fixes.md:21 `tests/DanceLab.View.Tests/RecordFlowNodeSetSpeedTests.cs:28-44: второй факт`. По диффу (хунк @@ -21,6 +22,22 @@) атрибут [Fact] на :27, тело факта :28-41, файл кончается на :43. Указанная там же строка вызова (34) верна.

6. Имя поставщика в заглушке осталось со старым термином: tests/DanceLab.View.Tests/StubAttemptView.cs:21 `public double ZoomValueValue = 1.0;`, использования tests/DanceLab.View.Tests/VideoFrameStepTests.cs:25, :84, :97. Исполнитель заглушки исключил по брифу (T111f12g-review-fixes.md:38-39), в этой задаче править не нужно.

7. Прогон 2519 из 2519 не подтвердил: запуск тестов запрещён брифом, число взято из отчёта исполнителя. Арифметика сходится: 2518 плюс один новый факт.

Просмотрено: дифф dbbfd7ed по 5 файлам (tests/DanceLab.View.Tests: RecordFlowNodeSetSpeedTests.cs, VideoFrameStepTests.cs, MainWindowStartValuesTests.cs; tools/player/Features/ViewsFeature.cs; knowledge/status/reports/T111f12g-review-fixes.md); отчёт knowledge/status/reports/review-f12f.md; точечный поиск git grep по tools/player, src, tests/DanceLab.View.Tests, specs/player/values-owner-change.md (StepSpeed, SpeedStepTable, старые и новые имена фактов, ZoomValueValue, OnZoomChanged, сценарии S2-S5); вызовов инструментов: 5
