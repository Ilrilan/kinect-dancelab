# T111f8j: экраны ракурсов паузы — отдельный подвид PauseCameraScreens (GameChrome.cs, тесты)

## Ход работы

- 19:16. Старт. Прочитал спеку (T111f8, перечень сущностей GameChrome.cs) и GameChrome.cs
  полностью (1991 строка). Локализовал блок экранов ракурсов паузы: поля (строки 127-201),
  свойства и события, построение в BuildOverlay (1038-1076) и BuildPauseScreenHost
  (1084-1111), операции (1620-1950). Внешних зовущих: MainWindow, ViewsFeature,
  AttemptFeature, UiRegression, GameShots, тесты — поверхность сохраняю.
- 19:20. План: PauseBandLayout.cs (чистая геометрия: BuildPauseScreenHost, PlacePauseBand,
  SizePauseBand, PauseBandSideMargin, PauseIndicatorCenterY — SizePauseBand нужна и
  UpdateFinalBandLayout в GameChrome), PauseCameraScreens.cs (элементы, состояние,
  операции, 8 событий; связь — 3 действия + Attach + Layout), пересылки в GameChrome,
  тесты PauseCameraScreensTests.cs (5 фактов, STA).
- 19:25. Файлы написаны: PauseBandLayout.cs (94 строки кода), PauseCameraScreens.cs,
  GameChrome.cs правлен (поля удалены, свойства-пересылки, конструктор с 3 действиями
  и 8 подписками, screens.Attach в BuildOverlay на прежнем месте, UpdatePausePill читает
  screens.CameraOpen/ViewsOpen, SetWindowSize зовёт screens.Layout, методы-пересылки),
  тест PauseCameraScreensTests.cs (101 строка кода).
- 19:26. Первая сборка: 14 ошибок — убрал using DanceLab.Core.Gestures из GameChrome,
  а StripMath живёт в том пространстве имён; вернул using, добавил System.Windows.Media
  двум новым файлам (SolidColorBrush/Color у перенесённого построения). CS1717
  «secondCamera = secondCamera» — поле переименовано без префикса и совпало с параметром
  SetState; исправлено на this.secondCamera (и this.viewCount). Вторая сборка: 0/0.
- 19:27. Тесты решения одним вызовом: без отказов (Voice 9/1 skip, Core 555/2 skip,
  Capture 57, View 635 — 0 не пройдено). GhostCanvasRootTests.Anchor_FirstUserFrame_
  ThenRootFollowsMovement прошёл с первого прогона — повтор не понадобился. Список тестов
  собранной DanceLab.View.Tests.dll: все 5 фактов PauseCameraScreensTests на месте.
- 19:32. Поправка первого контура: удалены четыре только пишущихся поля
  (indicatorForward, indicatorBackward, indicatorForwardProgress,
  indicatorBackwardProgress) с их XML-комментарием и четыре присваивания
  в SetPageIndicator; в GameChrome.cs перед HideAllOverlays оставлена одна пустая
  строка вместо двух. Проверка «каждое поле класса читается» — скриптом
  .pm/write-only-fields.cjs: у всех 24 оставшихся полей и константы MenuDimColor есть
  строки чтения (вызовы действий, передачи аргументами, условия, свойства поверхности),
  полей только на запись больше нет. Пересборка 0/0; тесты решения одним вызовом
  дважды: Voice 9/0 (1 skip), Core 555/0 (2 skip), Capture 57/0, View 635/0.

## Итог

### Файлы и строки кода (без комментариев и пустых строк, счётчик сверен по UiMode.cs=8, GameStyle.cs=209, CameraRowsBuilder.cs=156 — совпадает с записями спеки)

| файл | было | после выноса | после поправки первого контура |
|---|---|---|---|
| tools/player_trial/GameChrome.cs | 1331 | 1049 | 1049 (убрана одна из двух пустых строк перед HideAllOverlays) |
| tools/player_trial/PauseCameraScreens.cs | — | 279 | 271 (удалены четыре мёртвых поля и присваивания) |
| tools/player_trial/PauseBandLayout.cs | — | 94 | 94 |
| tests/DanceLab.View.Tests/PauseCameraScreensTests.cs | — | 101 | 101 |

Существующие тесты не правились: ни один не обращался к удалённым закрытым полям
через отражение (проверено grep по tests/ — совпадений, кроме новых файлов, нет).
Концы строк всех файлов — CRLF.

### Таблица «бывший член GameChrome → где теперь живёт»

| бывший член GameChrome | где теперь |
|---|---|
| `_pauseCameraMenu` / `_pauseViewsMenu` | `PauseCameraScreens.cameraMenu` / `viewsMenu`; наружу `CameraRoot` / `ViewsRoot` → пересылки `PauseCameraRoot` / `PauseViewsRoot` |
| `_pauseCameraHost` / `_pauseViewsHost` | `cameraHost` / `viewsHost` |
| `_pauseCameraBand` / `_pauseViewsBand` | `cameraBand` / `viewsBand` |
| `_pauseCameraBandButtons` / `_pauseViewsBandButtons` | `cameraBandButtons` / `viewsBandButtons` |
| `_pausePageIndicatorCamera` / `_pausePageIndicatorViews` | `pageIndicatorCamera` / `pageIndicatorViews` |
| `_pauseIndicatorLayoutWidth` / `Height` / `Margin` | `indicatorLayoutWidth` / `indicatorLayoutHeight` / `indicatorMargin` |
| `_pauseCameraPage` / `_pauseCameraPaged` | `cameraPage` / `cameraPaged`; наружу `Page` → пересылка `PauseCameraPage` |
| `_pauseIndicatorForward` / `Backward` / `ForwardProgress` / `BackwardProgress` | `indicatorForward` / `indicatorBackward` / `indicatorForwardProgress` / `indicatorBackwardProgress` |
| `_pauseCameraPositions` / `_pauseCameraCurrent` / `_pauseViewCount` / `_pauseSecondCamera` / `_pauseSecondRowOpen` | `cameraPositions` / `cameraCurrent` / `viewCount` / `secondCamera` / `secondRowOpen` |
| `_pauseRowsBuilt` | `rowsBuilt` |
| `_pauseCameraCorner` | `cameraCorner`; наружу `CornerButton` → пересылка `PauseCameraCornerButton` |
| `_windowWidth` / `_windowHeight` (для экранов) | `windowWidth` / `windowHeight` подвида — задаёт `Layout(width, height)`, который зовёт `GameChrome.SetWindowSize` |
| `MenuDimColor` (константа) | `PauseCameraScreens.MenuDimColor` — единственные пользователи были перенесённым блоком построения |
| 8 событий (`PauseCameraPicked`, `PauseSecondPicked`, `PauseViewsCountSelected`, `PauseViewsScreenClick`, `PauseSecondRowClick`, `PauseMainRowClick`, `PauseScreensCloseClick`, `PauseViewsCloseClick`) | объявлены в `PauseCameraScreens`; `GameChrome` подписывается в конструкторе и поднимает свои одноимённые события |
| блок построения из `BuildOverlay` («Экраны ракурсов на паузе…») | конструктор `PauseCameraScreens`; в слой наложений добавляет `Attach(Panel)` — `BuildOverlay` зовёт его на прежнем месте, последним (поверх меню паузы), порядок камера → эталоны сохранён |
| `BuildPauseScreenHost` | `PauseBandLayout.BuildPauseScreenHost` |
| `SetPauseCameraScreens` | `PauseCameraScreens.SetState`; пересылка в `GameChrome` |
| `OpenPauseCamera` / `ClosePauseCameraScreens` / `ClosePauseViewsToCamera` | `Open` / `Close` / `CloseViewsToCamera`; пересылки |
| `OpenPauseViews` / `OpenPauseSecondRow` / `OpenPauseMainRow` | `OpenViews` / `OpenSecondRow` / `OpenMainRow`; пересылки |
| `TurnPauseCameraPage` / `PauseCameraPagesCount` / `PauseCameraPage` / `SetPausePageIndicator` | `TurnPage` / `PagesCount` / `Page` / `SetPageIndicator`; пересылки |
| `RebuildPauseCameraRows` / `RebuildPauseViewsRow` / `PickPauseMainCamera` / `UpdatePauseIndicatorPresence` | приватные методы `PauseCameraScreens` (имена сохранены) |
| `UpdatePauseCameraLayout` | приватный `PauseCameraScreens`; зовётся `Layout()` (вместо прямого вызова из `SetWindowSize`) и операциями подвида |
| `PlacePauseBand` / `SizePauseBand` / `PauseBandSideMargin` / `PauseIndicatorCenterY` | статический `PauseBandLayout`; `SizePauseBand` зовёт и `UpdateFinalBandLayout` в `GameChrome` (полоса итогов) |

### Отличия перенесённого кода (сверка слово в слово)

1. Имена полей без префикса `_pause` (таблица выше); размеры окна — поля `windowWidth`/
   `windowHeight` подвида вместо `_windowWidth`/`_windowHeight` GameChrome.
2. Прямые обращения к `_pauseMenu` заменены действиями конструктора: `hidePauseMenu()`
   (было `_pauseMenu.Visibility = Collapsed` в `OpenPauseCamera`), `restorePauseMenu()`
   (было `_pauseMenu.Visibility = _pauseMenuRequested ? …` в `ClosePauseCameraScreens`);
   `UpdatePausePill()` → `updatePill()` (в `Open`, `Close`, `CloseViewsToCamera`, `OpenViews`).
3. Геометрия зовётся через `PauseBandLayout.` с явными параметрами: `PlacePauseBand(…,
   windowWidth, windowHeight)`, `PauseBandSideMargin(cameraBandButtons.Count, cameraPaged,
   width, height)`, `SizePauseBand(…, width, height)`, `PauseIndicatorCenterY(…)`;
   `BuildPauseScreenHost` → `PauseBandLayout.BuildPauseScreenHost`.
4. Внутренние вызовы переименованных операций: `PauseCameraPagesCount()` → `PagesCount()`,
   `SetPausePageIndicator(...)` → `SetPageIndicator(...)` в `UpdatePauseIndicatorPresence`.
5. Присваивания полям, совпавшим с параметрами `SetState` после снятия префикса — через
   `this.` (`this.viewCount = viewCount == 2 ? 2 : 1;`, `this.secondCamera = secondCamera;`).
6. Единственное намеренное отличие от «слово в слово» — удалено мёртвое состояние по
   решению первого контура: поля `indicatorForward`, `indicatorBackward`,
   `indicatorForwardProgress`, `indicatorBackwardProgress` (в прежнем `GameChrome` —
   `_pauseIndicator*`) только писались в `SetPageIndicator` и нигде не читались ни в
   tools/, ни в tests/; удалены четыре поля, их XML-комментарий и четыре присваивания.
   Проверка после удаления: у каждого оставшегося поля класса (24 поля и константа
   `MenuDimColor`) есть строки чтения — скрипт `.pm/write-only-fields.cjs` перечисляет
   использование каждого поля; полей только на запись не осталось.
7. Больше никаких отличий: тела операций, комментарии со ссылками на сценарии
   (S146, S148, S149, T109le, T110y2, T110y2f, T111f3b3, T111f2c3), `Tag` («pause-camera»,
   «pause-views», «no-gesture», «band-target») и `Gesture.SetAction` перенесены как есть;
   порядок добавления двух сеток в слой наложений прежний.

### Тесты

Новый `tests/DanceLab.View.Tests/PauseCameraScreensTests.cs` — 5 фактов, STA через
`StaRunner` (окно не создаётся), 101 строка кода (лимит 150):
1. `Open_ShowsCameraScreen_HidesViews_AndPauseMenu` — после `Attach` и `Open` экран
   положений виден, «Ракурсы эталона» скрыт, действие «скрыть меню» звано (а);
2. `OpenViews_ShowsViewsScreen_HidesCamera` — наоборот (б);
3. `CloseViewsToCamera_ReturnsCameraScreen` (в);
4. `Close_RestoresPauseMenu_AndUpdatesPill` — действие «вернуть меню» и обновление
   таблетки (г);
5. `NinePositions_TwoPages_TurnForward_SecondPageWithCornerButton` — девять положений →
   две страницы, `TurnPage(1)` — страница 1 и угловая «Ракурсы ›», за границей страница
   не меняется (д).
Помощник `Run` дополнительно проверяет порядок `Attach` (две сетки, камера первой).
Существующие тесты прошли без изменений — зовут внешнюю поверхность `GameChrome`.

### Сборка и тесты

- До поправки (19:26–19:27): сборка 0/0 (вторая; первая — 14 ошибок, см. ход работы);
  тесты решения одним вызовом без отказов (View 635, Core 555/2 skip, Capture 57,
  Voice 9/1 skip).
- После поправки первого контура (19:32): `dotnet build … -p:NuitrackNet=…` — 0 ошибок,
  0 предупреждений; `dotnet test … -p:NuitrackNet=…` одним вызовом — DanceLab.View.Tests
  635 / 0, DanceLab.Core.Tests 555 / 0 (2 skip), DanceLab.Capture.Tests 57 / 0,
  DanceLab.Voice.Tests 9 / 0 (1 skip). Известно неустойчивый
  `GhostCanvasRootTests.Anchor_FirstUserFrame_ThenRootFollowsMovement` прошёл и в первом
  прогоне, и в прогоне после поправки. Регрессии с окном не запускались (их гоняет
  ведущий в основной папке).

### Отступления от проекта

1. **Правило размеров: `PauseCameraScreens.cs` — 279 строк кода при лимите 200.**
   Раздел, разрешённый брифом, применён полностью (чистая геометрия — 94 строки кода —
   вынесена в `PauseBandLayout.cs`), но не хватает: сущность целиком (поля 28,
   8 событий, построение, операции, свойства-поверхность подвида) оказалась
   не ~265–300 строк кода, как в оценке спеки/брифа, а 373 (279 + 94). Ответ на вопрос
   «необходимо ли?» — дальнейшее дробление возможно (например, перестройку рядов —
   в отдельный построитель по образцу `CameraRowsBuilder`), но это третья сущность
   вне списка файлов брифа, поэтому не делал; нужно отдельное решение владельца.
   Решение ведущего: оставить одним классом, вопрос владельцу записан в спеку.
2. **GameChrome.cs 1331 → 1049 строк кода** — ниже ожидания брифа (1090–1110) по той же
   причине: перенесено больше, чем оценка «около 300 строк» (включая геометрию).
3. Добавлены using-строки: `System.Windows.Media` двум новым файлам и сохранён
   `DanceLab.Core.Gestures` в GameChrome (StripMath) — требование компилятора, поведение
   не трогает.
4. Что не получилось / не проверялось: правок других файлов не потребовалось
   (`AttemptFeature`, окно, регрессии зовут сохранённую поверхность); прогон регрессий
   с окном — вне задачи, не запускался по брифу.

### Поправка ведущего проекта

- Задача завершена, влита в основную ветку (fbfa706) и принята: первый контур ведущего и критик партии 20 (`knowledge/status/reports/critic-night20.md`, 13 из 13 пунктов); после влива прогон 71 (duo 124, ui 189, catalog 40) без отказов, расхождений 0.
- Строки кода после поправки первого контура (удалены четыре только писавшихся поля индикатора): `PauseCameraScreens.cs` 271 (в пункте 1 раздела «Отступления» выше осталось число до поправки — 279), `PauseBandLayout.cs` 94, `GameChrome.cs` 1049, `PauseCameraScreensTests.cs` 101; в основной ветке после трёх слияний тесты вида — View 644.
- Состав полей: двадцать семь объявлений полей (двадцать четыре состояния и элементов плюс три делегата связи с видом: `hidePauseMenu`, `restorePauseMenu`, `updatePill`) и одна константа; выше и в таблице — «двадцать восемь полей» и «двадцать четыре» по разным правилам счёта; у всех двадцати семи есть чтение (проверено критиком партии 20 скриптом).
- Решение о размере записано в спеку (`specs/player/trial-architecture.md`, задача T111f8j): исключение из правила 150–200 с вопросом владельцу.
