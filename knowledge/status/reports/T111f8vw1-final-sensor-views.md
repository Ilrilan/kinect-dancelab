# T111f8vw1: финальный экран и панель сцены сенсора

Дата: 25.12.2026
Статус: в работе

## План

1. Прочитать диапазоны конструктора MainWindow.cs (финальный экран, панель сцены сенсора) и объявления полей.
2. Таблица читателей элементов.
3. FinalScreenView.cs, SensorPanelView.cs.
4. Переходники в MainWindow.cs.
5. Тесты FinalScreenViewTests.cs, SensorPanelViewTests.cs.
6. dead_fwd2, copy_check.

## Ход работы

Прочитаны диапазоны: финальный экран (строки 1269-1320 в копии, комментарий «финальный экран (T20)», 47 строк кода, включая построение `views`), панель сцены сенсора (1322-1341, включая `var main = mainArea; main.Children.Add(views);`).

Таблица читателей (вне диапазона секции):

| Элемент | Кто читает вне секции | Уезжает / переходник |
|---|---|---|
| finalCard | MainWindow.Play.cs (UseAttemptElements), GameChrome.Attempt.cs | уезжает, переходник `final.FinalCard` |
| finalTitle, finalTotal, finalStats | MainWindow.Play.cs, GameChrome.Attempt.cs | уезжают, переходники |
| finalRetryButton | MainWindow.cs (подписка Click, строка 1508) | уезжает, переходник |
| finalCloseButton | MainWindow.cs (подписка Click, строка 1509) | уезжает, переходник |
| finalSoloStack, finalDuoGrid, finalDuoDuration | MainWindow.Play.cs, GameChrome.Attempt.cs | уезжают, переходники |
| finalDuoNames/Titles/Bigs/Stats (TextBlock[2]) | MainWindow.Play.cs, GameChrome.Attempt.cs | уезжают, переходники TextBlock[] |
| FinalCardBrush | только finalCard внутри секции | уезжает целиком (static в FinalScreenView) |
| sceneView | MainWindow.Capture.cs:49 (Visibility), MainWindow.cs:1389 | уезжает, переходник `sensorPanel.SceneView` |
| sceneFront, sceneTop | MainWindow.Scene3d.cs (ISceneView), SceneFeature.cs | уезжают, переходники |
| sceneStats, sceneNoSensor | MainWindow.Scene3d.cs (ISceneView), SceneFeature.cs | уезжают, переходники |
| views | MainWindow.cs:1345 (duoViews.Margin), SensorPanelView | остаётся полем окна, передаётся параметром |
| videoPanel, ghostPanel | MainWindow.Duo.cs (поля), другие части | остаются полями окна, параметры FinalScreenView |
| mainArea | MainWindow.cs:1346, 1389, 1391 (локаль main) | остаётся полем окна; локаль main удаляется, три использования переписаны на mainArea |

Кисти Text и RingIdle (static MainWindow) передаются параметрами конструкторов (конвенция CountdownView/PausePillView).

## Итог (25.12.2026)

### Сделано

- Подвид `FinalScreenView` (T111f8vw1): `C:/work/dancelab-wt/vw1-finalsensor/tools/player_trial/FinalScreenView.cs`, 143 строки кода; конструктор строит карточку, соло-стек, дуальную сетку и кнопки (код перенесён слово в слово), закрытый `BuildContent` собирает карточку и сетку `views`. Конструктор 57 строк кода (лимит 80 не превышен, деление на одного построителя достаточно).
- Подвид `SensorPanelView` (S16): `C:/work/dancelab-wt/vw1-finalsensor/tools/player_trial/SensorPanelView.cs`, 67 строк кода; конструктор строит два SceneCanvas, статистику и оверлей, закрытый `BuildPanel` собирает `sceneView` и добавляет `views` в `mainArea`.
- Окно `C:/work/dancelab-wt/vw1-finalsensor/tools/player_trial/MainWindow.cs`: поля `final`/`sensorPanel` с созданием на месте бывших секций; вместо каждого перенесённого поля переходник-свойство с прежним именем, типом и доступностью. Все 18 элементов обеих секций имеют читателей вне секции, поэтому у всех переходники (см. таблицу выше). `FinalCardBrush` уехал целиком (static в FinalScreenView, читателей вне секции не имел).
- Локаль `var main = mainArea;` уехала в SensorPanelView вместе со своей секцией, поэтому четыре её использования в оставшемся коде окна переписаны на `mainArea` (`mainArea.Children.Add(duoViews)`, `Add(sceneView)`, `Add(game.Overlay)`, `playRoot.Children.Add(mainArea)`); прочий код окна не менялся, кроме этих четырёх строк.
- Тесты: `tests/DanceLab.View.Tests/FinalScreenViewTests.cs` (4 факта: скрытая отцентрованная карточка в ghostPanel и сборка views; соло-стек с заголовком и кнопками; дуальная сетка скрыта с двумя пустыми колонками; длительность в нижней строке на всю ширину) и `tests/DanceLab.View.Tests/SensorPanelViewTests.cs` (4 факта: скрытая панель и views в mainArea; раскладка канвасов и статистики; моноширинная статистика; оверлей «сенсор не запущен»). Без окна, STA через StaRunner.

Строки кода: MainWindow.cs 1037 до, 917 после (минус 120: две секции построения и блоки объявлений полей уехали, взамен 2 строки создания подвидов и 18 переходников + 2 объявления подвидов).

dead_fwd2 по `tools/player_trial/*.cs`: «classes 311; unused forwarders 0»: строк с пометкой unused нет.

Тесты DanceLab.View.Tests: 2119 до, 2127 после (ровно +8 новых фактов). Полный прогон copy_check (метка T111f8vw1): build exit 0, ошибок сборки 0, предупреждений 0:

```
Passed!  - Failed:     0, Passed:  1075, Skipped:     2, Total:  1077 - DanceLab.Core.Tests.dll
Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93  - DanceLab.Capture.Tests.dll
Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23  - DanceLab.Voice.Tests.dll
Passed!  - Failed:     0, Passed:  2127, Skipped:     0, Total:  2127 - DanceLab.View.Tests.dll
test exit 0
```

### Неверно или неточно

- Первая попытка базового прогона без `-p:NuitrackNet` упала: в копии нет `data/third_party/nuitrack-sdk` (data не в гите); базовый и все последующие прогоны сделаны с `-p:NuitrackNet` на dll основной папки, как это делает copy_check.sh.
- Два отклонения в ходе работы, исправлены на месте: не замеченное по grep «main без точки» использование `playRoot.Children.Add(main)` (поймал быстрый пробный билд) и четыре `Assert.Contains` над `UIElementCollection` в тестах, не подходящие под сигнатуру xunit (заменены на `Children.Contains` + `Assert.True`).

### Пропущено

Нет.

## Итог ведущего (первый контур)

Перенос подтверждён чтением обоих новых видов рядом с перенесёнными строками конструктора окна: построение карточки итогов, соло-стека, двух колонок вдвоём и сборки сетки видов (`FinalScreenView`) и сетки панели сцены сенсора (`SensorPanelView`) перенесены слово в слово, имена элементов внутри вида с подчёркиванием, кисти приходят параметрами конструктора. Порядок добавления элементов верхнего уровня тот же: карточка итогов в панель призраков, сетка видов в основную площадь (в конструкторе панели сцены), второй вид, панель сцены, слой наложений, основная площадь в корень игры. Каждый из 18 элементов имеет читателей вне секции, поэтому у окна остались переходники-свойства с прежними именами, типами и доступностью. Числа тестов в копии (база основной ветки 9ea7ed4): View 2127 (было 2119, рост на 8: 4 и 4 факта), Core 1075 (2 пропуска), Capture 93, Voice 22 (1 пропуск), отказов 0. Пустых пересылок нет. Главный файл окна 1037 → 917 строк кода; конструктор вида финального экрана 57 строк, в пределах нормы.

Расход: один исполнитель, 48 вызовов, около 1,64 миллиона токенов, 23 минуты.
