# Ревью первого контура: T111f12b, T111f12c, T111f12d

Диапазон b2d9b97b..c01575f1 (коммиты ab92d1e9, 0263468d, c01575f1). Контракт: specs/player/values-owner-change.md (S1-S7, контракт-дельта, задачи b, c, d). Только чтение: сборка, тесты и окно не запускались.

## Блокирует

## Стоит поправить

1. Смена поведения без теста: вход игрового ползка кадра. tools/player/Startup/WindowViewParts.cs:113 `window.game.ZoomSelected += (s, v) => window.OnZoomChanged(v);` (прежде эта строка писала в ползок отладочной панели). Проверка: `git grep -c -e ZoomSelected -- tests` даёт единственный файл tests/DanceLab.View.Tests/ZoomControlTests.cs:7, это уровень ZoomControl. На уровне окна путь не проверен: в tests/DanceLab.View.Tests/MainWindowStartValuesTests.cs:45 подаётся только ползок отладочной панели (`window.debugPanel.ZoomSlider.Value = 2.5;`). Хватит одного факта в MainWindowStartValuesTests: подать событие игрового ползка и сверить viewsFeature.ZoomValue и подпись отладочной панели.

2. Смена поведения без прямого теста: узел таблицы. tools/player/MainWindow.Flow.Record.cs:245 `recordCard.SetSpeed(target);` и tools/player/MainWindow.Flow.Record.cs:252 `void IRecordFlowNode.SetSpeed(double value) => recordCard.SetSpeed(value);`. Проверка: `git grep -n -e StepSpeed -e SpeedNormal -e SpeedPrefix -- tests/DanceLab.View.Tests` находит только заглушку узла (tests/DanceLab.View.Tests/FlowPreGameActionsStubNode.Record.cs:31 `public void StepSpeed(int direction) => Note("StepSpeed:" + direction);`) и проверку реестра на этой заглушке (tests/DanceLab.View.Tests/FlowPreGameActionsTests.Record.cs:75-81). Реальный узел (голосовые Speed, Speed.Down, Speed.Up, Speed.Normal) проверяется только прогонами с окном, набор «экраны до игры», а они ещё не сделаны (заметка 6).

3. Устаревший статус в отчёте исполнителя. knowledge/status/reports/T111f12c-zoom-owner.md:4 `Статус: в работе` и knowledge/status/reports/T111f12c-zoom-owner.md:9 `- Дальше: тесты.`, хотя ниже есть раздел «Итог» и задача влита коммитом 0263468d.

## Заметки

1. tools/player/MainWindow.Views.cs:54: после нового комментария остался старый хвост `// internal: WindowChromeSetup (T111f8mw3)`, строка читается как двойная.

2. tools/player/Features/ViewsFeature.cs:7 `Имена и сигнатуры членов фичи и конструктора прежние: их зовут окно,` уже неверно для OnZoomChanged(double). tools/player/Features/ViewsFeature.cs:252 описывает вход только ползком отладочной панели, а по S4 входа три (ещё игровой ползок и ключ --zoom).

3. tools/player/Features/VideoFrameStep.cs:26 `private readonly Func<double> sliderZoomProvider;` и tools/player/Features/VideoFrameStep.cs:53 `var sliderZoom = Math.Max(1.0, Math.Min(3.0, Math.Round(sliderZoomProvider(), 1)));`: имена всё ещё говорят про ползок, значение теперь даёт фича.

4. tests/DanceLab.View.Tests/MainWindowModeViewTests.cs:158 `public void RefreshModeForms_RoundsZoomAndWritesStatus()`: округления в RefreshModeForms больше нет (tools/player/MainWindow.ModeView.cs:96 `game.SetZoom(viewsFeature.ZoomValue); // значение уже округлено фичей (T111f12d)`). Тест зелёный, потому что округляет фича на входе ползка; имя факта устарело.

5. Арифметика числа тестов в отчёте T111f12d сходится: b даёт 2508+3=2511; c шла параллельно с той же базы, 2508-1+4=2511; после слияния 2514; d даёт 2514-1+3=2516. Сам прогон 2516 из 2516 не подтвердил: запуск тестов запрещён брифом, число взято из отчётов.

6. Прогоны с окном (pregame, ui, media, music) ещё не сделаны: knowledge/status/reports/T111f12d-window-wiring.md, раздел «Пропущено»: «Окно игры не запускалось (запрет брифа), прогоны с окном за ведущим». Спека требует их после влива.

7. Проверено, замечаний нет:
   - точка стартового вызова после сборки частей: tools/player/MainWindow.cs:330, сразу за SubscribeScreens (:329);
   - повторный вход: `speedFactor = v;` (tools/player/Features/RecordCardSpeed.cs:100) стоит раньше `host.ShowSpeed(...)` (:101), `zoomFactor = v;` (tools/player/Features/ViewsFeature.cs:276) раньше `host.ShowZoom(...)` (:277), эхо ползка выходит по равенству, флагов защиты в окне нет;
   - FrameFollower.Reset аргумент кадра не использует (src/DanceLab.View/FrameFollower.cs:57-61), перенос стартового вызова после смены оформления ничего не меняет;
   - ZoomControl строится один раз (tools/player/ChromeWiring.cs:154 `zoomControl = new ZoomControl();`), снятие SetZoom из тика HUD ничего не теряет;
   - opts.Zoom и opts.Speed читаются только в tools/player/Startup/WindowChromeSetup.cs:61-62, двойной подачи нет;
   - поиск снятых членов (команда из брифа): вне допустимых остатков пусто; `ZoomValue => 1.0` в трёх заглушках тестов это реализация IViewsState, не мёртвый член;
   - три обязательные правки архитектурного критика на месте: округление кадра в методе фичи, стартовый вызов после сборки частей, идемпотентность вместо флагов;
   - идемпотентность не ломает повторное применение скорости после загрузки записи: его делают отдельно от метода (tools/player/Features/CarrierEvents.cs:87 `host.media.SpeedRatio = host.speedFactor;`, tools/player/Features/RecordCardFeature.cs:159 `preGame.SetSpeed(speedFactor);`).

8. Слабых проверок не нашёл: возврат по равенству стоит раньше всех эффектов (tools/player/Features/RecordCardSpeed.cs:95-98, tools/player/Features/ViewsFeature.cs:271-274), счётчика первого эффекта в фактах повтора достаточно. В tests/DanceLab.View.Tests/MainWindowStartValuesTests.cs:18-23 не проверены игровой ползок кадра и игровая скорость, на уровне фичи они проверены (tests/DanceLab.View.Tests/ViewsFeatureTests.Zoom.cs:25 `Assert.Contains("SetZoom 1.2", game.Calls);`).

Просмотрено: specs/player/values-owner-change.md; код tools/player (RecordCardSpeed, RecordCardFeature, IRecordCardHost, ViewsFeature, IViewsHost, VideoFrameStep, AttemptParts, HudTexts, IAttemptView, GameChrome.Attempt, MainWindow.Card, MainWindow.Flow.Record, MainWindow.ModeView, MainWindow.Play, MainWindow.Views, MainWindow, Startup/WindowChromeSetup, Startup/WindowViewParts, DebugPanelView); тесты tests/DanceLab.View.Tests (18 файлов диффа и MainWindowModeViewTests); отчёты T111f12b, T111f12c, T111f12d; вызовов инструментов: 17
