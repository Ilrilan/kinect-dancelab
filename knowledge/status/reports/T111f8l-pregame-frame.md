# T111f8l: PreGameChrome.cs — рамка с полосой и рядами вынесена в подвид BandFrame, геометрия — в BandFrameGeometry, текст строки состояния — в StatusTexts

## Ход работы

- 20:04 Задача начата. Чтение спеки (T111f8, перечень сущностей PreGameChrome.cs) и PreGameChrome.cs (2480 строк, 1346 строк кода).
- 20:04-20:49 Карта использований: девять методов рамки и их поля зовут партиалы вида (Navigation — UseBandFrame, HasPages; Card — SetBand/SetContentRow/SetStatusLine/FindBandButton/bandButtons/contentRow*; Camera — SetBand/bandButtons/bandPanel/contentRow*; Settings — FindBandButton/bandFrame; SceneSetup — SetStatusLine/FindBandButton/bandButtons; SceneCheck — SetBand/SetStatusLine/FindBandButton; Styles, Profiles — PlaceCardsRow/SetPageIndicator/SetStatusLine/bandTitles; Menu, Login, Scene, Tutorial — contentPanel/bandButtons/contentRowLabel) и окно (SetPageIndicator, RefreshBandFrame). Отражения к закрытым полям рамки в тестах нет — тестовые файлы не правились.
- 20:49 Классификация полей: в подвид переехали bandPanel, pageIndicator, bandButtons, bandTitles, bandItems, bandPaged, bandFrame, contentRowElements, contentRowButtons, contentRowItems, contentRowLabel, cardsRowElements, cardsRowPaged; остались у вида contentPanel (его пишут все экраны-партиалы — в перечне элементов рамки его нет), root, header, statusHint. Доступ партиалов вида к переехавшим полям сохранён частными свойствами-view теми же именами (bandPanel, bandButtons, bandTitles, bandFrame — чтение; contentRowLabel — чтение и запись; contentRowElements, contentRowButtons, cardsRowElements — чтение).
- 20:49 Решение по геометрии: четыре метода — статический BandFrameGeometry; ApplyBandFrameMetrics осталась операцией подвида (пишет строки корня, шапку и шрифт подсказки — элементы вида, зовёт UpdateRecordCardGeometry вида; чистой функцией потребовала бы около 16 параметров на пяти местах вызова).
- 20:49-21:00 Написаны BandFrame.cs, BandFrameGeometry.cs, StatusTexts.cs, BandFrameTests.cs; PreGameChrome.cs — поля заменены свойствами-view, тела методов заменены тонкими пересылками, SetStatusLine зовёт StatusTexts.Resolve, конструктор создаёт подвид и зовёт Attach. Сборка 0/0 (первый прогон поймал нехватку using System.Windows.Media в BandFrame.cs — исправлено).
- 21:00-21:02 Тесты решения одним вызовом: 0 не пройдено (View 649, Core 555+2 skip, Capture 57, Voice 9+1 skip). Механическая сверка тел скриптом .pm/compare_bodies.cjs против коммита 3c915a0 (чекпойнт 20:06, состояние до правок) — все отличия санкционированные.
- 21:02-21:06 Концы строк новых файлов приведены к CRLF; повторные сборка 0/0 и тесты одним вызовом — 0 не пройдено (те же числа).

## Итог (первый круг)



### Файлы и строки кода (без комментариев и пустых строк)

| Файл | Было | Стало |
|---|---|---|
| tools/player_trial/PreGameChrome.cs | 1346 | 992 (2052 строки полных) |
| tools/player_trial/BandFrame.cs (новый) | — | 343 |
| tools/player_trial/BandFrameGeometry.cs (новый) | — | 116 |
| tools/player_trial/StatusTexts.cs (новый) | — | 26 |
| tests/DanceLab.View.Tests/BandFrameTests.cs (новый) | — | 154 |

Ожидение по PreGameChrome.cs 950-1000 — попадание (992). Другие файлы не правились (включая партиалы PreGameChrome.*.cs, окно и регрессии).

### Поля PreGameChrome, которых касается каждый из девяти методов (до переноса)

| Метод | Поля вида |
|---|---|
| UseBandFrame | bandFrame (п), contentPanel, bandItems, bandTitles, bandButtons, contentRowElements, contentRowButtons, contentRowLabel, cardsRowElements, bandPanel; зовёт SetPageIndicator, SetStatusLine, ApplyBandFrameMetrics |
| SetBand | bandPaged, bandItems, bandTitles, bandButtons, bandPanel, root.ActualWidth/ActualHeight; зовёт ApplyBandFrameMetrics |
| SetBandButtons | bandPaged, bandItems, bandTitles, bandButtons, bandPanel, root.ActualWidth/ActualHeight; зовёт ApplyBandFrameMetrics |
| PlaceCardsRow | cardsRowElements, cardsRowPaged, contentPanel, bandPanel.Visibility, root.ActualWidth, LayoutHeight |
| SetContentRow | contentRowElements, contentRowButtons, contentRowLabel, contentRowItems, contentPanel; зовёт PlaceContentRowItems |
| PlaceContentRowItems | contentRowItems, contentRowElements, contentRowButtons, contentRowLabel, contentPanel, root.ActualWidth, LayoutHeight |
| SetPageIndicator | bandFrame, pageIndicator, HasPages (свойство), CurrentScreen (свойство), root.ActualWidth/ActualHeight; зовёт ApplyPageIndicatorGeometry |
| RefreshBandFrame | зовёт UpdateGridMetrics (общий пересчёт вида) |
| FrameAreaSize | root (родитель и размеры корня) |

(п) — признак «рамка показана». Пять геометрий: ApplyBandFrameMetrics — bandFrame, bandTitles, root.RowDefinitions, header.Height, statusHint.FontSize, contentPanel, bandPanel, FrameAreaSize и четыре геометрии ниже; UpdateCardsRowGeometry — cardsRowElements, cardsRowPaged, bandPanel.Visibility, contentPanel, root.ActualWidth, LayoutHeight; UpdateBandButtonsGeometry — bandButtons, bandPaged; UpdateContentRowGeometry — contentRowElements, root.ActualWidth, LayoutHeight; ApplyPageIndicatorGeometry — pageIndicator, bandButtons, CurrentScreen.

### Чужие поля вида у методов рамки — как переданы

Через конструктор BandFrame (ссылки): root (RootGrid), header, statusHint, contentPanel. Действиями конструктора: setStatusLine (SetStatusLine — зовёт UseBandFrame), updateGridMetrics (UpdateGridMetrics — зовёт RefreshBandFrame), updateRecordCardGeometry (UpdateRecordCardGeometry из PreGameChrome.Card.cs — зовёт ApplyBandFrameMetrics), currentScreen (CurrentScreen — ApplyPageIndicatorGeometry и SetPageIndicator), hasPages (HasPages — SetPageIndicator). Место в теле каждого — перечислено в таблице сверки ниже.

### Бывший член PreGameChrome → где теперь живёт

| Бывший член | Где теперь |
|---|---|
| bandPanel, pageIndicator, bandButtons, bandTitles, bandItems, bandPaged, bandFrame, contentRowElements, contentRowButtons, contentRowItems, contentRowLabel, cardsRowElements, cardsRowPaged | поля BandFrame; доступ вида — частные свойства-view теми же именами (bandTitles → IReadOnlyList) |
| UseBandFrame, SetBand, SetBandButtons, PlaceCardsRow, SetContentRow, PlaceContentRowItems, SetPageIndicator, RefreshBandFrame, FrameAreaSize | методы BandFrame (слово в слово); в PreGameChrome — тонкие пересылки с прежним XML-комментарием и пометкой «(подвид BandFrame, T111f8l)» |
| ApplyBandFrameMetrics | операция BandFrame (не чистая функция — см. «Отступления»); в PreGameChrome — пересылка для UpdateGridMetrics |
| UpdateBandButtonsGeometry, UpdateContentRowGeometry, UpdateCardsRowGeometry, ApplyPageIndicatorGeometry | BandFrameGeometry (статические, слово в тело); зовут только BandFrame |
| FindBandButton | метод BandFrame; в PreGameChrome — пересылка (зовут партиалы Scene, SceneCheck, SceneParams, Settings, Menu) |
| ResolveStatusText | StatusTexts.Resolve (статический); SetStatusLine осталась у вида и строит текст вызовом Resolve(text, CurrentScreen, sceneSetupStep, bandFrame, confirmMethods) — пять параметров, запись StatusFacts не потребовалась |
| BandTitles, BandCount, PageIndicatorVisible, PageRingForwardElement, PageRingBackwardElement | свойства PreGameChrome — пересылки к BandFrame |

Соответствие параметров геометрий прежним полям: UpdateCardsRowGeometry(cardsRowElements, cardsRowPaged, width ← root.ActualWidth, height ← LayoutHeight, bandPanel, contentPanel); UpdateBandButtonsGeometry(bandButtons, bandPaged, width, height); UpdateContentRowGeometry(contentRowElements, width ← root.ActualWidth, height ← LayoutHeight); ApplyPageIndicatorGeometry(pageIndicator, bandButtons, currentScreen ← CurrentScreen, width, height). Значения root.ActualWidth/LayoutHeight считает вызывающий (BandFrame) в тот же момент — как прежнее чтение внутри метода. LayoutHeight — то же выражение от root в BandFrame (свойство, 2 строки).

### Сверка перенесённых тел (нормализованные строки без отступов, скрипт .pm/compare_bodies.cjs против 3c915a0)

| Тело | Сверено | Отличия (все санкционированные) |
|---|---|---|
| UseBandFrame | 27/27 | private → internal; SetStatusLine(...) → setStatusLine(...) |
| SetBand | 48/48 | только модификатор |
| SetBandButtons | 28/28 | только модификатор |
| PlaceCardsRow | 34/34 | только модификатор |
| SetContentRow | 15/15 | только модификатор |
| PlaceContentRowItems | 58/58 | только модификатор |
| SetPageIndicator | 12/12 | HasPages → hasPages(); вызов геометрии — BandFrameGeometry.ApplyPageIndicatorGeometry(pageIndicator, bandButtons, currentScreen(), ...) |
| RefreshBandFrame | 4/4 | UpdateGridMetrics() → updateGridMetrics() |
| FrameAreaSize | 7/7 | только модификатор |
| ApplyBandFrameMetrics | 39/39 | модификатор; пять строк хвоста — квалифицированные вызовы BandFrameGeometry с явными аргументами и updateRecordCardGeometry() (комментарии строк сохранены) |
| UpdateCardsRowGeometry | 27 → 26 | сигнатура со списком параметров (2 строки); удалены локальные var width = root.ActualWidth; var height = LayoutHeight — теперь параметры |
| UpdateBandButtonsGeometry | 22/22 | только сигнатура |
| UpdateContentRowGeometry | 39 → 37 | сигнатура; те же две локальные переменные — параметры |
| ApplyPageIndicatorGeometry | 21 → 22 | сигнатура (2 строки); switch (CurrentScreen) → switch (currentScreen) |
| FindBandButton | 11/11 | только модификатор |
| ResolveStatusText → Resolve | 22 → 23 | сигнатура (2 строки); CurrentScreen → currentScreen; SceneSetupStep → PreGameChrome.SceneSetupStep (2 места) |

Порядок добавления элементов в каркас сохранён (Attach на прежнем месте конструктора: contentPanel строка 0 → bandPanel строка 3 → pageIndicator.Canvas строка 3, далее строка состояния и экраны как было); Tag «band-target»/«no-gesture» и подписки Gesture.SetAction на месте (тела слово в слово).

### Тесты

Новый tests/DanceLab.View.Tests/BandFrameTests.cs — 5 фактов, поток STA (StaRunner), окно не создаётся: (а) порядок элементов Attach в каркасе и после SetBand/PlaceCardsRow — число кнопок полосы и карточек ряда равно переданным, карточки в поле содержания; (б) SetPageIndicator показывает и прячет индикатор по наличию страниц (hasPages); (в) смена размера переставляет кнопки полосы — X первого слота меняется с шириной (две кнопки: при 1320 слот шире 0,5 H, ряд центрируется; при 800 — от поля); (г) устойчивость к нулевому размеру: три геометрии BandFrameGeometry при ширине 0 элементы не трогают, пустые списки без действий, ApplyBandFrameMetrics без разметки окна оставляет звёздные строки; + факт чистого StatusTexts.Resolve (непустое сообщение как есть, пустое на рамке — подсказка жестов, вне рамки — пусто, шаг показов — пусто, шаг места — GestureHintArmOnly). Тесты, обращавшиеся к закрытым полям рамки через отражение, не найдены — существующие тесты не правились.

### Сборка и тесты (копия frame1)

- dotnet build DanceLab.sln (с -p:NuitrackNet=...): 0 ошибок, 0 предупреждений (финальное состояние).
- dotnet test DanceLab.sln одним вызовом, дважды: 0 не пройдено — DanceLab.View.Tests 649 (включая BandFrameTests 5), DanceLab.Core.Tests 555 + 2 прежних пропуска (фикстуры владельца без data/), DanceLab.Capture.Tests 57, DanceLab.Voice.Tests 9 + 1 прежний пропуск; GhostCanvasRootTests.Anchor_FirstUserFrame_ThenRootFollowsMovement зелёный в обоих прогонах, повтор не потребовался.
- Концы строк: новые файлы и отчёт — CRLF; PreGameChrome.cs — CRLF сохранён.

### Отступления от проекта и на решение ведущего

1. ApplyBandFrameMetrics осталась операцией BandFrame, а не статической функцией BandFrameGeometry: пишет строки корня, header.Height и statusHint.FontSize — чужие элементы вида, зовёт UpdateRecordCardGeometry вида; чистой функцией — около 16 параметров на пяти местах вызова (право брифа «оставь в подвиде и напиши почему»).
2. BandFrame.cs — 343 строки кода при пределе 200: оставлен одним классом (не дробил механически). Состав: поля состояния и элементов 61, конструктор связи с видом 10, Attach 13, свойства-доступы 28, LayoutHeight 2, FindBandButton 11, UseBandFrame 22, ApplyBandFrameMetrics 35, SetBand 48, SetBandButtons 28, PlaceCardsRow 34, SetContentRow 15, PlaceContentRowItems 58, SetPageIndicator 12, RefreshBandFrame 4, FrameAreaSize 7 (нормализованные строки).
3. Пересылка PlaceContentRowItems у вида не имеет внешних вызовов (зовут только SetContentRow внутри BandFrame) — оставлена по брифу («девять методов тонкими пересылками»); предупреждения компилятора нет.
4. contentPanel остался полем вида (его пишут все экраны-партиалы), BandFrame получает его конструктором; в перечне элементов рамки спеки его нет.
5. Внешняя поверхность PreGameChrome не изменилась (события, свойства, методы на месте); живые регрессии с окном не запускались (их гоняет ведущий).

### Не подтвердил

- Живые прогоны pregame/duo/ui с окном — не запускал по запрету брифа; поведение подтверждено сборкой 0/0, полным зелёным прогоном тестов решения (649+555+57+9) и пословной сверкой тел.
- Чекпойнты ведущего 20:55/20:59 (6eff239) фиксировали промежуточное состояние этой копии; финальное состояние коммитом не фиксилось (коммиты не мои).

## Второй круг: деление BandFrame на сущности

- 21:13 Начато по решению ведущего: BandFrame.cs (343 строки кода) делится на три типа — Band.cs (полоса кнопок), ContentRows.cs (ряды содержания), BandFrame.cs (рамка: признак, индикатор, композиция). Тесты раскладываются по сущностям: BandTests, ContentRowsTests, StatusTextsTests, в BandFrameTests — композиция рамки. Снапшоты до деления — .pm/bandframe_presplit.cs, .pm/bandframetests_presplit.cs.
- 21:14-21:20 Написаны Band.cs, ContentRows.cs; BandFrame.cs переписан как рамка-композиция (пересылки к полосе и рядам; PreGameChrome.cs и партиалы вида не менялись). Тесты: новые BandTests, ContentRowsTests, StatusTextsTests; BandFrameTests переписан на композицию.
- 21:20-21:27 Первый прогон четырёх классов: два факта упали. Диагностика временным фактом (удалён): ActualWidth корня 1320 корректен; настоящая причина — Margin.Left кнопок полосы ставит геометрия рамки (ApplyBandFrameMetrics), а в соло-Band её заменяет делегат-счётчик, поэтому факт «слоты при смене размера» в BandTests смотрит ширину слота (Width 390 → 339,55 при 800). Второе падение — моя инверсия в ContentRowsTests: отступ карточки в координатах поля с полосой меньше (поле начинается ниже шапки, 0,295 − 0,154 против 0,295 H). Исправлено, все 9 фактов зелёные.
- 21:28-21:30 Сборка решения 0/0; тесты решения одним вызовом — 0 не пройдено (View 653 = 649 прежних + 4 новых факта, Core 555 + 2 прежних пропуска, Capture 57, Voice 9 + 1 прежний пропуск). Пословная сверка тел скриптом .pm/compare_split.cjs против снапшота до деления. Концы строк CRLF во всех затронутых файлах (PreGameChrome.cs не менялся во втором круге).

### Второй круг: файлы и строки кода

| Файл | Было | Стало |
|---|---|---|
| tools/player_trial/BandFrame.cs | 343 | 169 |
| tools/player_trial/Band.cs (новый) | — | 121 |
| tools/player_trial/ContentRows.cs (новый) | — | 140 |
| tests/DanceLab.View.Tests/BandFrameTests.cs | 154 | 117 |
| tests/DanceLab.View.Tests/BandTests.cs (новый) | — | 72 |
| tests/DanceLab.View.Tests/ContentRowsTests.cs (новый) | — | 76 |
| tests/DanceLab.View.Tests/StatusTextsTests.cs (новый) | — | 25 |

PreGameChrome.cs и партиалы вида во втором круге не менялись. Ожидания ведущего: Band 110-120 (121 — попадание), ContentRows 140-150 (140 — попадание), BandFrame 130-150 — 169, превышение на 19: состав ниже и почему.

### Второй круг: сверка тел (нормализованные строки, скрипт .pm/compare_split.cjs против снапшота до деления)

| Тело | Сверено | Отличия (все санкционированные) |
|---|---|---|
| Band.SetBand | 48/48 | ApplyBandFrameMetrics() → applyMetrics() в двух местах (комментарии строк сохранены) |
| Band.SetBandButtons | 28/28 | то же, одно место |
| Band.FindBandButton | 11/11 | идентично |
| ContentRows.SetContentRow | 15/15 | идентично |
| ContentRows.PlaceContentRowItems | 58/58 | LayoutHeight → layoutHeight() |
| ContentRows.PlaceCardsRow | 34/34 | LayoutHeight → layoutHeight(); bandPanel.Visibility == Visible → bandVisible() |
| BandFrame.UseBandFrame | 27 → 20 | 9 строк очистки ушли в band.Clear() / rows.Clear() (см. ниже); остальное без изменений |
| BandFrame.ApplyBandFrameMetrics | 39/39 | bandTitles.Count → band.BandCount; локал rows → heights (коллизия с полем рядов); bandPanel → band.BandPanel; состояние полосы и рядов → band.*/rows.* в четырёх вызовах BandFrameGeometry |
| BandFrame.SetPageIndicator | 12/12 | bandButtons → band.BandButtons |
| BandFrame.RefreshBandFrame | 4/4 | идентично |
| BandFrame.FrameAreaSize | 7/7 | идентично |
| BandFrame.Attach | 9/9 | bandPanel → band.BandPanel (2 строки) |

Очистка (9 строк прежнего UseBandFrame, проверены скриптом слово в слово): Band.Clear — bandItems = Array.Empty<BandItem>(); bandTitles.Clear(); bandButtons.Clear(); bandPanel.Children.Clear(); bandPanel.Visibility = Visibility.Collapsed. ContentRows.Clear — contentRowElements.Clear(); contentRowButtons.Clear(); contentRowLabel = null; cardsRowElements.Clear(). Порядок UseBandFrame(false): contentPanel → полоса (band.Clear) → ряды (rows.Clear) → индикатор → строка состояния → метрики — как задал ведущий; очистки независимых списков друг на друга не влияют.

Связи конструкторов: Band(RootGrid root, Action applyMetrics) — applyMetrics заменяет вызовы ApplyBandFrameMetrics в SetBand/SetBandButtons; ContentRows(RootGrid root, Panel contentPanel, Func<double> layoutHeight, Func<bool> bandVisible) — layoutHeight = LayoutHeight рамки, bandVisible = полоса видна (band.BandPanel.Visibility == Visible). Доступы: Band — BandPanel, BandButtons, BandTitles, BandCount, IsPaged; ContentRows — ContentRowButtons, ContentRowElements, ContentRowLabel (чтение и запись), CardsRowElements, CardsRowPaged (его читает геометрия ряда карточек рамки). На BandFrame сохранены все прежние свойства-доступы пересылками (BandPanel, BandButtons, BandTitles, BandCount, ContentRowButtons, ContentRowElements, ContentRowLabel, CardsRowElements, IsBandFrame, PageIndicatorVisible, PageRingForwardElement, PageRingBackwardElement) и шесть пересылок операций (SetBand, SetBandButtons, FindBandButton → band; SetContentRow, PlaceContentRowItems, PlaceCardsRow → rows) — PreGameChrome.cs и партиалы вида не правились.

### Второй круг: тесты (смысл прежних пяти фактов сохранён)

- BandTests (2 факта): (а) число кнопок и надписей равно переданным SetBand, пустая полоса сворачивается, пересчёт метрик зван; (в) слоты при смене размера — ширина первого слота меняется с шириной (390 = 0,5 H при 1320 — ряд центрируется, 339,55 при 800). Позиция слота (Margin.Left) — слой геометрии рамки, в соло-Band её нет (диагностика 21:20).
- ContentRowsTests (2 факта): (а) ряд карточек в поле содержания, отступ с полосой меньше, чем без неё (поле ниже шапки, 0,154 H); ряд целей SetContentRow — кнопки и подпись-не-цель, повторный вызов не копит кнопки (T110y2f), Clear освобождает ряды.
- BandFrameTests (4 факта, 117 строк кода): (а) порядок Attach в каркасе (поле содержания → полоса → холст индикатора); UseBandFrame(false) — очистка полосы и рядов, сброс строки состояния; (б) индикатор листания по наличию страниц; (г) метрики при нулевом размере — звёздные строки сохраняются, геометрия при нулевой ширине кнопки не трогает.
- StatusTextsTests (1 факт): таблица StatusTexts.Resolve (непустое как есть, пустое на рамке — подсказка жестов, вне рамки — пусто, шаг показов — пусто, шаг места — GestureHintArmOnly).

### Второй круг: сборка и тесты

- dotnet build DanceLab.sln (с -p:NuitrackNet=...): 0 ошибок, 0 предупреждений.
- dotnet test DanceLab.sln одним вызовом: 0 не пройдено — DanceLab.View.Tests 653 (649 прежних + 4 новых факта; прежние 5 фактов переложены в 9 по сущностям), DanceLab.Core.Tests 555 + 2 прежних пропуска, DanceLab.Capture.Tests 57, DanceLab.Voice.Tests 9 + 1 прежний пропуск.
- Концы строк CRLF во всех новых и правленых файлах.

### Второй круг: состав BandFrame.cs (169 строк кода — выше 150; решение ведущему)

Связь с видом (9 полей) 9, полоса и ряды (2 поля) 2, индикатор 1, признак bandFrame 1, конструктор 17, Attach 9, свойства-доступы (12, требование — партиалы вида не меняются) 17, LayoutHeight 1, UseBandFrame 20, ApplyBandFrameMetrics 39 (оркестратор: строки корня, шапка, шрифт подсказки, четыре вызова геометрии, геометрия карточки записи вида), пересылки операций к полосе и рядам (6 методов) 14, SetPageIndicator 12, RefreshBandFrame 4, FrameAreaSize 7, объявления и скобки около 14. Почему больше 150: рамка обязана держать всю поверхность для PreGameChrome (12 свойств + 6 пересылок + Attach) и полный оркестратор метрик — резать дальше значит дробить механически.

Поправка ведущего после приёмки (21:33): факт (г) ZeroSize_MetricsStayStable в BandFrameTests.cs дополнен до покрытия первого круга — после PlaceCardsRow с одной карточкой вызов BandFrameGeometry.UpdateCardsRowGeometry(frame.CardsRowElements, false, 0, RootHeight, frame.BandPanel, content) с проверкой, что ширина и верхний отступ карточки не изменились; плюс три вызова геометрий (UpdateBandButtonsGeometry, UpdateContentRowGeometry, UpdateCardsRowGeometry) с пустыми списками — без действий и без исключений. Смысл остальных фактов не менялся. BandFrameTests.cs 117 → 127 строк кода (предел 150). Сборка решения 0/0; тесты решения одним вызовом — 0 не пройдено (View 653, Core 555 + 2 прежних пропуска, Capture 57; Voice без изменений). CRLF в правленом файле подтверждён.
