# T88 — имена и кнопки окна по словарю действий

статус: выполнено

- Читаю бриф, исходные файлы (RecordCatalog.cs, PreGameChrome.cs, GameChrome.cs, MainWindow.cs).
- Дальше: правки по пунктам 1-9, затем сборка, тесты, регрессии pregame/ui/media, снимки.

## Ход

- RecordCatalog.cs: GenreNames «Стрит-джаз», «Крамп», «Локинг»; комментарий GenreOrder переписан (порядок фиксированный, не алфавитный). GenreOrder не менялся.
- PreGameChrome.cs: «Дальше»→«Это я» (824, 842), «Другой профиль»→«Выбрать профиль» (829, 835, 856), шапка «Выбрать профиль» (630); «Готово»→«Назад» (441); карточка записи — «Базовая/Продвинутая связка N» (1580-1583), крошки «› Связка N» (1147); библиотека — «Связка N» (1797), «продвинутая/базовая» (1800). Статусы «Выберите профиль или создайте новый» (437, 1280) не тронуты.
- Дальше: GameChrome.cs (п.6), MainWindow.cs (п.7-9).
- GameChrome.cs: «Ещё раз»→«Старт», «Закрыть»→«К трекам» (617, 621); ToolTips ⏸ «Пауза (Space)» (исходный), ▶ «Продолжить (Space)»/⏸ «Пауза (Space)» в SetPlaying, ⟳ «Сначала (R)».
- MainWindow.cs: FinalCloseClick → { HideFinalOverlay(); BackToLibrary(); } — HideFinalOverlay добавлен, потому что BackToLibrary (через game.HideAllOverlays) не прячет отладочную карточку finalCard и не сбрасывает finalShown; отладочная карточка 178-179 «Старт»/«К трекам», её закрытие тем же путём; 2924 «Старт»; комментарии 33, 147, 2943; «Лок»→«Локинг» (1280, 4645); тексты проверок переведены (4635-4653, 4579, 4605).
- Дальше: dotnet build, тесты, регрессии, снимки.

## Итог (2026-12-16)

- Пункты 1-9 брифа сделаны; изменены только надписи, ToolTips и два обработчика (FinalCloseClick в игровом и отладочном оформлении).
- Сборка DanceLab.sln: 0 ошибок, 0 предупреждений.
- Тесты: Voice 7, Core 146, View 56, Capture 45 — все прошли.
- Регрессия pregame: после последней строки «regress pregame: старт» ASSERT PASS 74, FAIL 0, RESULT: PASS.
- Регрессия ui: ASSERT PASS 30, FAIL 0, RESULT: PASS (ожидалось 30).
- Регрессия media: ASSERT PASS 12, FAIL 0, RESULT: PASS (ожидалось 12).
- Снимки перезаписаны: data/preview/pre-game/{login-known,login-new,login-timeout,profile,library,record,gesture-point,final,play-pause}.png (не читались).
- Отступление по п.7: в FinalCloseClick добавлен HideFinalOverlay() перед BackToLibrary() — BackToLibrary (через game.HideAllOverlays) прячет только оверлеи игрового слоя, отладочная карточка finalCard и флаг finalShown остались бы видимыми.
- Остались упоминания старых имён в комментариях вне брифа (не правил): MainWindow 487, 680, 681, 2661, 2704-2705, 2869; GameChrome 190, 608; PreGameChrome 65, 104, 206, 212, 1061, 1125.
