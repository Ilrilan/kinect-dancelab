# T111f3b3: экраны ракурсов паузы ходят через таблицу (события вида, операции IAttemptView, тонкие методы фичи, тесты)

## Ход работы

- 18:49 старт: читаю спеку и файлы проекта (GameChrome, AttemptFeature, MainWindow.Input, MainWindow, GestureInput, тесты).
- 18:52 контекст собран: спека trial-play-states.md (редакция 3), таблица Play в PlayerFlow.PlayScreens.cs (имена действий PauseViewsOpen/PauseSecondRowOpen/PauseMainRow/PauseCameraPage), SwitchAngle в ViewsFeature закрывает экраны на всех путях переключения, координатор перед командой делает Jump(readState()).
- план правок: GameChrome (события + операции + отказ от решений), AttemptFeature (IAttemptView +5, пять тонких методов), MainWindow.Input (регистрация 4 действий, PauseViewsClose через фичу, PauseSecondView с RefreshPauseCameraScreens, листание через GestureInput.TurnPage), MainWindow (подписки — команды Press), GestureInput (TurnPage), тесты: двойник + 3 новых файла.
- 19:00 правки кода сделаны по всем шести файлам проекта; двойник StubAttemptView дополнен пятью членами; новые тесты AttemptPauseScreensTests (6 фактов), GestureInputPagingTests (3), MainWindowPlayWiringTests (2).
- 19:03 сборка решения 0 ошибок 0 предупреждений; первый прогон тестов: 3 отказа — мой тест (уголок null: окно уже передало 9 положений, «Ракурсы ›» на странице 2 — добавлено TurnPauseCameraPage(1)) и два старых layout-теста с голым GameChrome, где клик по «Ракурсы ›» ждал смены экрана самим видом (теперь вид только поднимает событие). Минимальная правка обоих: подписка game.PauseViewsScreenClick на game.OpenPauseViews() (проводка окна, +1 строка на файл) — отступление от списка файлов, в отчёт.
- 19:05 финальный прогон: View 630, Core 555 (+2 пропущенных, хозяйские фикстуры), Capture 57, Voice 9 (+1 пропущенный) — все зелёные; сборка 0/0. Сверка по таблице PlayerFlow сделана (см. Итог).

## Итог

Сделано по проекту, файлы (строки кода без комментариев и пустых строк — до → после):

- `tools/player_trial/GameChrome.cs` 1328 → 1331: пять событий (`PauseViewsScreenClick`, `PauseSecondRowClick`, `PauseMainRowClick`, `PauseScreensCloseClick`, `PauseViewsCloseClick`); операции вида `OpenPauseViews()` (переименование закрытого `OpenPauseViewsScreen`), `OpenPauseSecondRow()`, `OpenPauseMainRow()` (тела лямбд вынесены), `ClosePauseViewsToCamera()` и `TurnPauseCameraPage(int)` уже были публичными; `PickPauseMainCamera` больше не закрывает экраны (только `PauseCameraPicked`); угловые кнопки и затемнения поднимают события, `Gesture.SetAction` не менялся.
- `tools/player_trial/Features/AttemptFeature.cs` 1205 → 1215: в `IAttemptView` пять членов с XML-комментариями; пять тонких методов рядом с `ClosePauseCameraScreens` — каждый только зовёт свою операцию вида, `TurnPauseCameraPage(step)` зовёт `game.TurnPauseCameraPage(step)`.
- `tools/player_trial/MainWindow.Input.cs` 756 → 764: `PauseViewsClose` через `attemptFeature.ClosePauseViewsToCamera()`; зарегистрированы `PauseViewsOpen`, `PauseSecondRowOpen`, `PauseMainRow`, `PauseCameraPage` (+1 для PageNext, −1 для PagePrev); `PauseSecondView` дополнен `RefreshPauseCameraScreens()`; комментарий переписан (все действия ступени Play зарегистрированы); `UpdatePauseEdgePager` зовёт `gestureInput.TurnPage(±1)`, комментарии обновлены.
- `tools/player_trial/MainWindow.cs` 1199 → 1196 (−3): восемь подписок экранов паузы подают команды через `userInput` (`Press`, источник Pointer); прямые вызовы `SwitchAngle`, `PickSecondView`, `SetViewsCount`, `RefreshPauseCameraScreens` из подписок ушли.
- `tools/player_trial/Input/GestureInput.cs` 103 → 111: `TurnPage(int delta)` — проверка режима оформления, затем `PageNext`/`PagePrev` с источником Gesture; строку ввода не пишет.
- `tools/player_trial/Regression/UiRegression.cs` — без изменений: текстов, называющих старый путь («вид сам закрывает экраны»), не нашёл; проверка «выбор положения закрыл экран положений» остаётся верной (закрывает `ViewsFeature.SwitchAngle`).
- Тесты: двойник `StubAttemptView` +5 членов (`AttemptFeatureTests.cs` 603 → 608); новые `AttemptPauseScreensTests.cs` (84 строки кода, 6 фактов), `GestureInputPagingTests.cs` (49, 3 факта), `MainWindowPlayWiringTests.cs` (115, 2 факта).
- Отступление от списка файлов (минимальное, для зелёного прогона): `LayoutBandTests.cs` и `LayoutBandFixTests.cs` — по одной строке: голый `GameChrome` в двух фактах подписан на собственное событие `PauseViewsScreenClick += (s, e) => game.OpenPauseViews()` (раньше вид менял экран сам, теперь проводку делает окно).

Таблица «элемент → событие → команда → действие» (сверка с `PlayerFlow`):

| Элемент экрана | Событие вида | Команда окна | Действие таблицы (строки) |
|---|---|---|---|
| «Ракурсы ›» | `PauseViewsScreenClick` | `Press PauseViewsScreen`, Pointer | `PauseCamera* → PauseViewsOpen → PauseViews (тот же суффикс)` |
| «Второй ›» | `PauseSecondRowClick` | `Press PauseSecondRow`, Pointer | `PauseViews* → PauseSecondRowOpen → PauseCamera (тот же суффикс)` |
| «Основной ›» | `PauseMainRowClick` | `Press PauseMainRow`, Pointer | `PauseCamera* → PauseMainRow → тот же шаг` |
| Затемнение экрана положений | `PauseScreensCloseClick` | `Press PauseScreensClose`, Pointer | `PauseCamera* → PauseCameraClose → PauseMenu (тот же суффикс)` (обработчик общий со строкой Cancel) |
| Затемнение «Ракурсов эталона» | `PauseViewsCloseClick` | `Press PauseViewsClose`, Pointer | `PauseViews* → PauseViewsClose → PauseCamera (тот же суффикс)` |
| Положение основного ряда | `PauseCameraPicked` | `Press PauseCamera:cNN`, Pointer | `PauseCamera* → SwitchAngle → PauseMenu (тот же суффикс)` |
| Положение ряда второго | `PauseSecondPicked` | `Press PauseSecond:n`, Pointer | `PauseCamera* → PauseSecondView → тот же шаг` |
| «Один/Два ракурса» | `PauseViewsCountSelected` | `Press PauseViewsCount:n`, Pointer | `PauseCamera*/PauseViews* → PauseViewsCount → тот же шаг` |
| Листание у края | — (вызов `GestureInput.TurnPage`) | `PageNext`/`PagePrev`, Gesture | `PauseCamera* → PauseCameraPage → тот же шаг` (одно действие на два вида команды) |

Выводы сверки: на шаге, где элемент видим, строка с тем же действием и тем же исходом есть для всех девяти элементов; тела операций вида совпадают с прежними лямбдами/методами (`OpenPauseSecondRow`, `OpenPauseMainRow`, `OpenPauseViews` — слово в слово), обработчики `PauseSecondView`/`PauseViewsCount` повторяют прежние подписки окна (`PickSecondView`+`RefreshPauseCameraScreens`, `SetViewsCount`+`RefreshPauseCameraScreens`). Путь «выбор положения»: `ViewsFeature.SwitchAngle` закрывает экраны на всех путях, где переключение возможно — выбор без видео (текущее и другое положение, строки 540/547), совпадение кода открытого файла (572), успешное переключение (596). Единственный путь, где раньше экраны закрывались видом, а теперь не закрываются — «положение недоступно» (`currentVideoFile == null`, имя файла без кода, файла нет): `SwitchAngle` молча выходит, экран остаётся открытым — ровно исход «тот же шаг (положение недоступно)» из строки контракта `Press: Camera:<cNN>`; на кнопочном пути (`PauseCamera:<cNN>`) положение из списка доступных, ветка не возникает.

Тесты: сборка решения — 0 ошибок, 0 предупреждений; тесты решения одним вызовом, все зелёные: View 630 пройдено / 0 не пройдено, Core 555 / 0 (+2 пропущенных — хозяйские фикстуры, были и до задачи), Capture 57 / 0, Voice 9 / 0 (+1 пропущенный). Новые факты: AttemptPauseScreensTests 6, GestureInputPagingTests 3, MainWindowPlayWiringTests 2. Известный неустойчивый `GhostCanvasRootTests.Anchor_FirstUserFrame_ThenRootFollowsMovement` не падал ни в одном прогоне. Регрессии с окном не запускались (их гоняет ведущий).

Прочее: ветки голосового листания `game.TurnPauseCameraPage(±1)` в `LegacyVoiceCommand` (MainWindow.Input.cs, строки ~897-901) не тронуты — путь голоса снимается задачей T111f3b2. Жест по кнопке экрана зовёт тот же обработчик, что мышь (`Gesture.SetAction`), строка flow у этих нажатий появляется с источником Pointer (для листания — Gesture). Концы строк всех правленых и новых файлов — CRLF.

## Поправка ведущего проекта (первый контур, 19:09 мск)

- Состав — 12 файлов в diff: этот отчёт и 11 файлов кода и тестов. Код: `tools/player_trial/GameChrome.cs` (1328 → 1331 строки кода), `Features/AttemptFeature.cs` (1205 → 1215), `MainWindow.Input.cs` (756 → 764), `MainWindow.cs` (1199 → 1196), `Input/GestureInput.cs` (103 → 111). Тесты: `AttemptFeatureTests.cs` (двойник, пять новых членов), `LayoutBandTests.cs` и `LayoutBandFixTests.cs` (по одной строке — подписка на событие вида), новые `AttemptPauseScreensTests.cs` (84 строки кода, 6 фактов), `GestureInputPagingTests.cs` (49, 3 факта), `MainWindowPlayWiringTests.cs` (115, 2 факта). Числа исполнителя подтверждены подсчётом ведущего.
- Отступление от списка файлов принято ведущим: две прежние проверки раскладки с видом без окна подписаны на его событие — проводку делает окно, в проверке её изображает подписка.
- Таблица ступени `Play` не менялась (118 строк). Проверка `Window_Created_AllPlayStageActionsRegistered` считает строки по таблице и ждёт 118 — с тремя строками редакции 4 (T111f3b4) число станет 121.
- Ожидание после влива: View 619 → 630; Core 557, Capture 57, Voice 10 без изменений.
