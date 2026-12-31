# Ревью первого контура: T112z-e5-d (плашка сцены в координатах шапки, буквальные ожидания тестов полос)

Вердикт: блокирующего нет

Блокирует: ничего не найдено.

## Стоит поправить

1. Отчёт исполнителя не завершён и диффу не соответствует. C:/work/dancelab-wt/t112ze5d/knowledge/status/reports/T112z-e5-d.md в коммите 7cfdaef5 (13 строк): «Статус: в работе»; в разделе «Ход работы» три строки, из цифр только итог тестов «Passed 2650, Failed 0, Skipped 0 (COPY TEST RESULT: OK)»; перечня изменённых файлов нет, цифр правки нет (8 px, 16 px, 241,8, 0,051), раздела «что не подтверждено» нет. Рабочее дерево копии чистое (git status --short пуст), то есть более полной версии в копии нет. Нужно дописать отчёт и снять «в работе».

## Подтверждено (по вопросам 1-7)

1. ScenePlateMargin, C:/work/dancelab-wt/t112ze5d/tools/player/GameChrome.NoButton.cs.
   - Формула, строка 141: `return new Thickness(Math.Max(12.0, haloRight - headerLeft + 8.0 - plateColumnWidth), 0, 0, 0);` Это «край ореола минус левый край шапки плюс 8 минус колонка», минимум 12 px сохранён.
   - Край ореола из HaloLayout.Build, строка 140: `var haloRight = HaloLayout.Build(targets, windowWidth, height)[0].Right;`
   - Элемент «Нет» параметром: сигнатура, строки 130-132, `FrameworkElement noButtonElement`; строка 139: `new GestureTarget(noButtonElement, noButtonBounds)`. В файле (165 строк, прочитан целиком) `new Button()` больше нет; вызов в PlaceScenePlate, строки 120-122, передаёт `_noButton` и `header.Margin.Left`.
   - Отступ только при видимой «Нет», строки 134-137: `if (!noButtonVisible) { return default; }`; эти строки в диффе контекстные, не менялись. Тест GameChromeNoButtonTests.cs:52-61 требует `default(Thickness)`.
   - Одна система координат: плашка ребёнок сетки шапки, строка 73 `_scenePlate = top.Children[0] as Border`; «Нет» стоит в колонке 0 этой же сетки (строка 55 `top.ColumnDefinitions.Insert(0, ...)`, строка 65 `Grid.SetColumn(_noButton, 0)`), остальные дети сдвинуты на колонку вправо (строки 56-59). Значит левый край плашки в окне равен левый край шапки плюс колонка плюс поле. Границы «Нет» строятся в координатах окна (строки 114-118, X равен `header.Margin.Left`). Вычитание headerLeft в строке 141 приводит край ореола к системе шапки, смешения не осталось.
   - Числа для окна 1265×713 (по описанию зоны 0,25 H на центре кнопки, GameChrome.NoButton.cs:102, и прежнему комментарию теста; сам GestureTargetsMath.Build не читал): край ореола 16 + 48 + 89,125 = 153,125; поле 153,125 − 16 + 8 − 108 = 37,125 (больше 12, зажим не работает); левый край плашки 16 + 108 + 37,125 = 161,125; зазор 8. До правки поле было 53,125 и зазор 24, то есть те самые 16 px.
   - Точки вызова: grep «ScenePlateMargin» по tools/player и tests даёт продукт (строки 120, 130) и два вызова в тесте (строки 43, 57), все с новой сигнатурой из 7 аргументов; других вызовов нет.

2. Тест GameChromeNoButtonTests.cs (копия прочитана в диффе целиком, 63 строки).
   - Строки 45-46: `var plateLeft = headerLeft + column + margin.Left;` и `Assert.Equal(8.0, plateLeft - haloRight, 5);` Ожидание число, зазор 8 считается в координатах окна.
   - Если отступ снова станет на headerLeft больше, поле будет 53,125, левый край плашки 177,125, разность с краем ореола 24, а не 8: тест упадёт.
   - Подгонки под формулу продукта нет: 8,0 литерал; haloRight тест берёт из HaloLayout.Build сам (строки 41-42), границы, колонку и headerLeft из `new TopBand().Build()` и `GameButtons.MakeSecondaryButton("Нет", 96)` (строки 21-28).

3. Арифметика буквальных ожиданий.
   - GestureTargetsMath.cs:17 `public const double MinZoneFrac = 0.25;`, StripMath.cs:20 `BandHeightFrac = 0.164`, StripMath.cs:24 `BandGapFrac => (GestureTargetsMath.MinZoneFrac - BandHeightFrac) / 2.0 + 0.008`; (0,25 − 0,164)/2 + 0,008 = 0,043 + 0,008 = 0,051.
   - FinalResultsViewTests.cs:106 `Assert.Equal(241.8, view.BandRoot.Height, 2);` при `view.Layout(800, 780)` (строка 105). Раскладка FinalBand.cs:118 `(0.033 + StripMath.BandGapFrac + StripMath.BandHeightFrac + 0.062) * height`: сумма долей 0,310, умножить на 780 будет 241,8. Число выведено из раскладки, точность 2 прежняя.
   - PauseScreensViewTests.cs:96 `var rows = new[] { 0.05, 0.051, 0.164, 0.062 };` Раскладка PauseScreensView.cs:120 `var rows = new[] { 0.05, StripMath.BandGapFrac, StripMath.BandHeightFrac, 0.062 };` Совпадает.
   - LayoutBandFixTests.PauseCameraScreen.cs:70 `(0.05 + 0.051 + 0.082) * RootHeight`. Раскладка PauseBandLayout.cs:132 `(0.05 + StripMath.BandGapFrac + StripMath.BandHeightFrac / 2.0) * height`; 0,164/2 = 0,082. Совпадает.
   - Числа исполнителя по долям сходятся: итоги 0,033·780 = 25,74 против (0,033 + 0,008)·780 = 31,98; пауза 0,05·780 = 39 против (0,05 + 0,008)·780 = 45,24; запас 6,24 px в обоих случаях. А вот само утверждение «верх ореолов выше низа строки подсказки» (перехлёст ореола полосы на (0,25 − 0,164)/2 H) не подтвердил: тело GestureTargetsMath.BuildStrip не читал (запрос сигнатуры ничего не нашёл, бюджет), а комментарий HaloLayout.cs:15-18 говорит «зона по границам кнопки», что с перехлёстом надо сверять по коду BuildStrip. Дифф это значение не менял.

4. Только комментарии, значения и поведения не менялись.
   - StripMath.cs: в диффе −3 +2, все строки `///` (убрано «рамка экранов до трека»); строка 24 с выражением BandGapFrac контекстная, не менялась.
   - BandFrame.cs:185 добавлена одна строка `// строки рамки до трека закреплены S148; зазор над полосой здесь свой (0,008), не StripMath.BandGapFrac`; код на строке 186 (`new[] { 0.733, 0.033, 0.008, hasBand ? 0.164 : 0.0, 0.062 }`) контекстный.
   - PauseBandLayout.cs:26 заменена одна строка `///` (было «0,05/0,008/0,164/0,062 H», стало «0,05/зазор/0,164/0,062 H»).
   - GestureOverlay.cs: −1 +3, все строки `//`; `var built = HaloLayout.Build(targets, width, height);` контекстная, кэша нет, как и заявлено.

5. Убранные using и прочее в тестах.
   - GameChromeNoButtonTests.cs: убран `System.Windows.Controls`; отдельного типа Button в файле нет (grep даёт только NoButton, noButton, MakeSecondaryButton).
   - FinalResultsViewTests.cs, PauseScreensViewTests.cs, LayoutBandFixTests.PauseCameraScreen.cs: убран `DanceLab.Core.Gestures`; grep «Gesture|StripMath» по трём файлам пуст.
   - PauseMenuBandTests.cs: убран `System.Collections.Generic` (была строка 9); grep List</Dictionary</IEnumerable</KeyValuePair</HashSet< пуст.
   - Кроме using и ожиданий в этих файлах менялись только строки doc-комментариев. Удалённых `[Fact]` в диффе нет, тесты не удалялись; структура проверок в тестах итогов, подложек паузы и кольца не менялась. Исключение одно, тест плашки: число проверок было 2, стало 1 (Заметки 1).

6. knowledge/status/reports/T112z-e5-c.md: единственная правка `−Статус: в работе` / `+Статус: сделано`, подтверждено. T112z-e5-d.md диффу не соответствует, см. «Стоит поправить» 1.

7. Общее.
   - Запрещённый ввод: grep `^+.*(Press|RaiseEvent|SendKey)` по добавленным строкам диффа пуст.
   - Длина файлов (непустые строки без строк-комментариев, верхняя оценка): BandFrame.cs 169, GestureOverlay.cs 132, PauseMenuBandTests.cs 121, LayoutBandFixTests.PauseCameraScreen.cs 118, FinalResultsViewTests.cs 102, GameChrome.NoButton.cs 102, PauseScreensViewTests.cs 104, PauseBandLayout.cs 94, StripMath.cs 77, GameChromeNoButtonTests.cs 47. Все не длиннее 200.
   - Длина методов: ScenePlateMargin, GameChrome.NoButton.cs:130-142, 13 строк; PlaceScenePlate, строки 106-123, 18 строк. Самый длинный изменённый тест PauseCameraScreen_Page1_IndicatorRing_InsideArea, LayoutBandFixTests.PauseCameraScreen.cs:24-103: 80 строк от сигнатуры до закрывающей скобки включительно (67 без пустых и комментариев). Дифф в него строк не добавил (одна строка заменена, одна using убрана).
   - Тесты View 2650 из 2650 и COPY TEST RESULT: OK подтверждены только по отчёту исполнителя (строка в T112z-e5-d.md), сам не гонял по запрету брифа.
   - Границы изменения: `git diff --stat d7583614 HEAD` ровно 12 файлов, 63 вставок, 43 удалений, список совпадает с брифом; `git status --short` пуст; HEAD 7cfdaef5.

## Заметки

1. В ScenePlateMargin_ClearsNoButtonHalo (GameChromeNoButtonTests.cs:36-48) удалена вторая проверка `Assert.True(column + margin.Left >= haloRight + 8.0 - 0.5, "плашка сцены накрыта ореолом «Нет»");`, осталась одна на строке 46. Удаление вынужденное: старая сравнивала отступ в координатах шапки с краем ореола в координатах окна и закрепляла дефект T112z-e5-c (при новой формуле 108 + 37,125 = 145,125 меньше 160,625, проверка падает). Ослаблением не считаю, но число проверок 2 против 1, бриф просил сверить.

2. Скрытая связность с Tag. HaloLayout.cs:28 ветвится по `(targets[i].Element.Tag as string) == "band-target"`. Раньше в ScenePlateMargin передавался `new Button()` без Tag, теперь реальная кнопка; у «Нет» шапки Tag не ставится (GameChrome.NoButton.cs:8, «Tag не помечен»; grep «band-target» сеттеров для неё не находит), поэтому ветка та же. Если кнопку когда-нибудь пометят, край ореола и отступ изменятся молча.

3. Тест считает левый край плашки по модели дерева (GameChromeNoButtonTests.cs:45), а не измеряет в построенном дереве; без окна так и задумано. Модель сверена с продуктом: GameChrome.NoButton.cs:55 и :73.

Просмотрено: бриф review-t112ze5d.md; полный дифф d7583614..7cfdaef5 (12 файлов); tools/player/GameChrome.NoButton.cs, tools/player/HaloLayout.cs (1-80), tests/DanceLab.View.Tests/GameChromeNoButtonTests.cs, PauseScreensViewTests.cs (84-128), LayoutBandFixTests.PauseCameraScreen.cs целиком; точечные grep по FinalBand.cs, PauseScreensView.cs, PauseBandLayout.cs, GestureTargetsMath.cs, StripMath.cs, GameButtons. Вызовов инструментов: 12
