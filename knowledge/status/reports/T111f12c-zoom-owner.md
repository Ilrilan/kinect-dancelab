# T111f12c: значение кадра переходит к владельцу-фиче (ViewsFeature)

Дата: 2026-12-26
Статус: в работе

## Ход работы

- Код правлен: ViewsFeature.cs (IViewsState.ZoomValue, поле zoomFactor, OnZoomChanged(double), шимы сняты), IViewsHost.cs (ZoomValue/ZoomSlider сняты, ShowZoom добавлен), IAttemptView.cs (ZoomValue снят), GameChrome.Attempt.cs (attemptZoomSlider снят), VideoFrameStep.cs (поставщик Func<double> sliderZoomProvider), AttemptParts.cs (второй поставщик), HudTexts.cs (ShowChrome без SetZoom), MainWindow.Play.cs (аргумент снят), MainWindow.Views.cs (OnZoomChanged со значением, ShowZoom).
- Дальше: тесты.
- Тесты правлены: заглушки IViewsHost (FakeHost с фактами ShownZoomValue/ShownZoomText/ShowZoomCalls, ViewsPaneHost с пустым ShowZoom), заглушки IViewsActions (ZoomValue 1.0 в AttemptActionsStubs, RecordCardFeatureTests.Stubs, RecordCardLoaderTests.Fakes), HudTextsTests (факт ShowChrome_Zoom_RoundsToTenths снят), StubAttemptView (член ZoomValue снят, поле ZoomValueValue оставлен), VideoFrameStepTests (поставщик () => view.ZoomValueValue), Labels.cs (комментарий), новый файл ViewsFeatureTests.Zoom.cs (4 факта: округление и подпись, зажим, идемпотентность, старт 1.0 без показа).
- Фактов OnZoomChanged в Labels.cs не было (только упоминание в комментарии): «перевод» свёлся к новому файлу.
- Запуск проверки: bash /c/work/dancelab/.pm/copy_test.sh f12c f12c1 view Tests
- Первая сборка упала (CS0841 в VideoFrameStep.cs: свойство sliderZoom и локальная переменная с тем же именем); исправлено чтением sliderZoomProvider() напрямую, как в брифе.
- Вторая сборка: error lines 0, exit 0. Тесты: Passed! Failed: 0, Passed: 2511 (ожидалось 2508 минус 1 снятый факт плюс 4 новых = 2511, сходится).
- locfile.cjs: все 19 изменённых файлов в пределах 200 строк кода (максимум 185, ViewsFeature.cs).
- git status: 18 изменённых файлов плюс 2 новых (файл отчёта, ViewsFeatureTests.Zoom.cs). Файлы T111f12b и T111f12d не тронуты.

## Итог

Сделано
Значение кадра перешло к владельцу-фиче. ViewsFeature.cs: в IViewsState добавлен ZoomValue, поле zoomFactor = 1.0, метод OnZoomChanged(double) с округлением до 0,1, зажимом 1..3, выходом при равном значении, показом через host.ShowZoom и game.SetZoom; шимы zoomSlider и zoomValue сняты. IViewsHost.cs: ZoomValue и ZoomSlider сняты, добавлен ShowZoom(value, text). IAttemptView.cs: член ZoomValue снят. GameChrome.Attempt.cs: поле attemptZoomSlider, параметр конструктора и свойство ZoomValue сняты (передача дальше никуда не тянулась, цепочка закончилась на MainWindow.Play.cs). VideoFrameStep.cs: добавлен поставщик Func<double> sliderZoomProvider, строка 50 читает Math.Round(sliderZoomProvider(), 1). AttemptParts.cs: вторым поставщиком передано () => views().ZoomValue. HudTexts.cs: ShowChrome больше не читает кадр и не зовёт SetZoom. MainWindow.Views.cs: OnZoomChanged пересылает debugPanel.ZoomSlider.Value, реализация ShowZoom пишет в ползок и подпись без флагов защиты. Тесты: заглушки IViewsHost обновлены (FakeHost с фактами ShownZoomValue, ShownZoomText, ShowZoomCalls; ViewsPaneHost с пустым ShowZoom), три заглушки IViewsActions получили ZoomValue = 1.0, факт ShowChrome_Zoom_RoundsToTenths снят, StubAttemptView лишился члена ZoomValue (поле ZoomValueValue оставлен), VideoFrameStepTests передаёт () => view.ZoomValueValue, новый файл ViewsFeatureTests.Zoom.cs с 4 фактами (округление и подпись x1.2 × авто, зажим 5.0 к 3.0 и 0.5 к 1.0, идемпотентность повтора, старт 1.0 без показа). Прогон: bash /c/work/dancelab/.pm/copy_test.sh f12c f12c1 view Tests: build exit 0, ошибок 0, предупреждений нет; Passed! Failed: 0, Passed: 2511. Размеры: все файлы до 185 строк кода.

Неверно или неточно
1. В ViewsFeatureTests.Labels.cs фактов OnZoomChanged не оказалось, только упоминание в комментарии в списке непроверяемых методов; новые факты сразу созданы в ViewsFeatureTests.Zoom.cs, упоминание из комментария снято. 2. Первая сборка упала из-за моей правки VideoFrameStep.cs: ввёл свойство sliderZoom, конфликтовавшее с локальной переменной (CS0841); исправлено на прямое чтение sliderZoomProvider(), как и было предписано брифом. Других отклонений от брифа нет.

Пропущено
Ничего из брифа. Пункт 2.7 (другие падающие тесты) проверен поиском ZoomValue и ZoomSlider по tests/DanceLab.View.Tests: вне обработанных файлов и исключённых DebugPanelViewTests.cs и MainWindowModeViewTests.cs совпадений нет. Передача снятого параметра конструктора GameChrome не ушла дальше MainWindow.Play.cs, дополнительные файлы GameChrome*.cs и ChromeWiring.cs не понадобились. Файлы задач T111f12b и T111f12d не тронуты, спеки не правлены, git только для чтения.
