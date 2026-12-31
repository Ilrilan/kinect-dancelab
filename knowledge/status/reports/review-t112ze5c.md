# Ревью T112z-e5-c (первый контур)

Копия: C:/work/dancelab-wt/t112ze5b, HEAD cc20f2ec, база 68b9ce99 (19 файлов, +415/-207).
Ничего не собиралось и не гонялось: все выводы по чтению диффа и файлов, grep только чтение.

Вердикт: блокирующего нет

## Стоит поправить

1. Плашка сцены сдвинута на 16 px дальше задуманного: зазор до ореола 24 px вместо 8. Причина в смешении координат.
   GameChrome.NoButton.cs:114 `header.Margin.Left,` - границы «Нет» идут в координатах окна, с полем шапки (TopBand.cs:66 `Margin = new Thickness(16, 12, 16, 6),`).
   GameChrome.NoButton.cs:118 `var column = _noButton.Width + _noButton.Margin.Right;` - а колонка «Нет» считается уже от края шапки, плашка стоит в колонке 1 (GameChrome.NoButton.cs:58 `Grid.SetColumn(child, Grid.GetColumn(child) + 1);`).
   GameChrome.NoButton.cs:135 `return new Thickness(Math.Max(12.0, haloRight + 8.0 - plateColumnWidth), 0, 0, 0);`
   Расчёт для 1265×713: haloRight = 64 + 89,125 = 153,125; отступ = 153,125 + 8 - 108 = 53,125; левый край плашки = 16 + 108 + 53,125 = 177,125; зазор = 177,125 - 153,125 = 24. В общем виде зазор = 8 + header.Margin.Left.
   Прежняя формула давала 48 + 89,125 + 8 - 108 = 37,125 и зазор ровно 8 px: её «48» это центр кнопки в координатах шапки (64 - 16), то есть по факту она была верной. Посылка брифа «центр 48 вместо фактического 64» неточна: 64 это центр в окне, а формула работала от края шапки.
   Правильно: отступ = haloRight + 8 - header.Margin.Left - column (или передавать границы «Нет» в координатах шапки).
   Тест дефекта не видит: GameChromeNoButtonTests.cs:43 `Assert.Equal(haloRight + 8.0 - column, margin.Left, 5);` повторяет формулу кода; GameChromeNoButtonTests.cs:44 `Assert.True(column + margin.Left >= haloRight + 8.0 - 0.5, ...)` сравнивает величину от края шапки (161,125) с координатой окна (153,125) и зелёная при любом поле шапки. Комментарий GameChromeNoButtonTests.cs:32-33 называет 161,125 левым краем плашки, по факту это 177,125. NoButtonFromLayout (GameChromeNoButtonTests.cs:20-30) копирует подсчёт границ из GameChrome.NoButton.cs:113-117, поэтому проводка PlaceScenePlate (первый ребёнок, сдвиг колонок, поле) тестом не покрыта. Нужно: буква 37,125 в первом утверждении и поле шапки во втором. Поправить до пересъёмки состояний, иначе снимки покажут неверный зазор.

2. Комментарий BandGapFrac обещает рамку экранов до трека, а BandFrame.cs:185 её не применяет, и объяснения там нет.
   StripMath.cs:21-22: BandGapFrac назван «единственное место для всех полос», в списке есть «рамка экранов до трека». Факт: `git grep BandGapFrac` по tools/player даёт только FinalBand.cs:118-119, PauseBandLayout.cs:132, PauseMenuBand.cs:156, PauseScreensView.cs:120.
   BandFrame.cs:185 `var heights = new[] { 0.733, 0.033, 0.008, hasBand ? 0.164 : 0.0, 0.062 };` - хвост комментария говорит только «прежний локал rows (T111f8l)», почему зазор не BandGapFrac, не сказано. BandFrame.cs:163 в описании тоже 0,008/0,164/0,062.
   Это та же величина, не копия другого смысла: строка подсказки над полосой, у кнопок полосы до игры та же метка и тот же ореол 0,25 H (tools/player/Band.cs:134 `button.Tag = item.IsTarget ? "band-target" : "no-gesture";`, Band.cs:173 `button.Tag = "band-target";`). Значит на экранах до игры строка подсказки по-прежнему заходит на ореол на 0,043 - 0,008 = 0,035 H, как было на паузе до правки. Решение ведущего оставить S148 в силе принято, но тогда: убрать «рамку экранов до трека» из StripMath.cs:21-22 и добавить у BandFrame.cs:185 одну строку, почему там свои значения (S148, поле содержания 0,733).
   Там же устаревший комментарий: PauseBandLayout.cs:26 `(0,05/0,008/0,164/0,062 H)` при том, что PauseBandLayout.cs:132 уже считает через BandGapFrac.

3. Три теста вместо букв повторяют формулу кода (ослабление против прежних букв).
   FinalResultsViewTests.cs:107 `Assert.Equal((0.033 + StripMath.BandGapFrac + StripMath.BandHeightFrac + 0.062) * 780, view.BandRoot.Height, 2);` - было `0.267 * 780`.
   PauseScreensViewTests.cs:97 `var rows = new[] { 0.05, StripMath.BandGapFrac, StripMath.BandHeightFrac, 0.062 };` - было 0.008.
   LayoutBandFixTests.PauseCameraScreen.cs:71 `var centerY = canvasRect.Top + (0.05 + StripMath.BandGapFrac + StripMath.BandHeightFrac / 2.0) * RootHeight;` - было 0.008.
   Достаточно букв: 241,80 для высоты панели при 780 и 39,78 для строки зазора.

4. T112z-e5-c.md:3 `Статус: в работе` при написанном разделе «Итог» и цифре 2622 из 2622. Поставить «сделано».

## Подтверждено

1. Метка «band-target»: PauseMenuBand.cs:124 `button.Tag = "band-target";`. Buttons_CarryBandTargetTag: PauseMenuBandTests.cs:148-157, четыре кнопки.
   Факты на настоящей полосе: PauseBandZoneFactsTests.cs (LaidOutTargets, строки около 24-57 по диффу): PauseMenuBand.Build, Layout(1265, 713), Root показан, замер в Grid, границы через TranslatePoint. Ручных меток в файле нет: `git grep band-target` по тестам находит в нём только строку комментария :2.
   Зоны: зоны 1..4 по X и Right в пределах ±1 px от границ кнопки, высота ≥ 0,25 H - 0,5 (около :70-72). Выбор: Pick по центру цели 4 даёт 4 и не 0 (около :88-89).
   Падение на прежнем Build: подтверждено по чтению. Зоны полосы строит BuildStrip (HaloLayout.cs:50), а общий GestureTargetsMath.Build расширяет каждую зону до 0,25 H (GestureTargetsMath.cs:55-56) и расталкивает пары ближе 0,10 H (GestureTargetsMath.cs:64 `ApplyGaps(zones, height);`, GapFrac = 0.10 на :20). Зазор кнопок полосы 0,011-0,031 H, значит соприкасающиеся стороны ушли бы внутрь примерно на 24-32 px при 713, и допуск ±1 px не прошёл бы. Прогоном не проверял.
   Списанных чисел нет: 1265×713 это размер снимка, ожидания считаются от замера и от 0,25 H.
2. Общий зазор: StripMath.cs:25 `public static double BandGapFrac => (GestureTargetsMath.MinZoneFrac - BandHeightFrac) / 2.0 + 0.008;` = 0,051. Один источник: GestureTargetsMath.cs:17 `MinZoneFrac = 0.25` (та же константа в BuildStrip, :84) и StripMath.BandHeightFrac = 0,164. Применён: PauseMenuBand.cs:156, FinalBand.cs:118-119, PauseScreensView.cs:120, PauseBandLayout.cs:132.
   Геометрия одинакова на паузе, итогах и экранах ракурсов: низ подсказки (0,062 + 0,164 + 0,051) H от низа окна, верх ореола (0,062 + 0,164 + 0,043) H, подсказка выше на 0,008 H.
   Тест с буквами: PauseMenuBandTests.cs:120-133, Layout(1265, 713): 221,03 / 23,53 / 36,36 / 116,93 / 44,21, `Assert.Equal(197.50, hintBottom, 1);` и `Assert.True(hintBottom >= 44.21 + 116.93 + 30.66 - 0.5, ...)`. Формулу кода не повторяет. FinalBandTests.cs:113-118 тоже буквы (241,80 / 25,74 / 39,78 / 127,92 / 48,36 / 17,94).
   Подложка: SizeHosts (PauseScreensView.cs:118-130) меняет только высоту подложки (0,284 → 0,327 H) и строки, её низ и крепление в дифф не входят, не проверял. Панель итогов выросла 0,267 → 0,310 H (FinalBand.cs:118), покрыто FinalBandTests.cs:113 и FinalResultsViewTests.cs:107.
3. BandFrame.cs:185: см. «Стоит поправить» 2. Это та же величина (зазор над полосой с ореолами), оставленная осознанно; файла-копии другого смысла нет. Комментарий рядом нужен, сейчас его нет.
4. Плашка: ScenePlateMargin internal static (GameChrome.NoButton.cs:125-136), край ореола из HaloLayout.Build (:133-134), не числом. Скрытая кнопка: `return default;` (:128-131). Одна подписка: :76 `top.Loaded += OnTopLoaded;`, OnTopLoaded (:90-97) отписывает прежнее окно и подписывает новое. UpdateNoButton (:151-156) пересчитывает поле и возвращает плашку на место; исходное поле плашки нулевое (TopBand.cs:82-85 Margin не задаёт).
   Тесты: GameChromeNoButtonTests.cs видимый случай (:35-46) и скрытый (:50-58).
   Первый ребёнок шапки: TopBand.cs:82 `var titlePlate = GameStyle.MakePlate();`, :84 `titlePlate.Child = titleStack;`, :86 `top.Children.Add(titlePlate);` - первый добавленный ребёнок, Border (свойства Padding и Child), плашка названия трека.
   Центр кнопки 64 в окне: TopBand.cs:66 поле 16 + 96/2. Но прежняя формула была верной в координатах шапки, см. «Стоит поправить» 1.
5. PauseMenuBandTests.cs:89 и FinalBandTests.cs:81 `Assert.Same(... .Root, plate.Parent);` - родитель плашки подсказки сама полоса.
6. Класс GesturePauseZoneFacts с ручными Tag и Rect(16,22,96,44) удалён (дифф PauseMenuBandTests.cs). `git grep` по src, tools, tests: имени и числа нет, осталась историческая строка knowledge/status/reports/T112z-e5-b.md:32.
7. SecondViewLayout.cs:88 осталась одна трёхвходовая перегрузка. Вызовы MainWindow.Startup.cs:172 и :174 с тремя аргументами. Тест SecondViewLayoutTests.cs:90-94, пять сочетаний, включая `playerHasFrame: false`.
8. GestureOverlay.cs:143-144 `var built = HaloLayout.Build(targets, width, height);` и `var zone = built[index];` по всем целям; index найден среди targets (:125-132) и отсечён при < 0 (:135-139), выхода за границы нет.
   ScreenZones.cs: `return new List<Zone>(HaloLayout.Build(targets, width, height));`. Убранный код совпадал с HaloLayout.Build построчно: разбиение по Tag, BuildStrip + Build, сборка в исходном порядке. Те же входы дают тот же результат, для экранов до игры зоны регрессии не изменились (пустой список и null ведут себя так же).
   Остатков нет: BuildStrip в tools/player только HaloLayout.cs (и комментарии GestureController.cs:250, ContentRows.cs:215), `GestureTargetsMath.Build(` только HaloLayout.cs:51.
9. T112z-e5-b.md:3 `Статус: сделано.`, :39 «2619 из 2619». В порядке.
10. Запрещённого ввода нет: grep диффа src и tools по KeyDown, Keyboard, TextInput, TextBox, PreviewKey, .Focus(, MessageBox пуст.
    Строки кода без пустых и комментариев (grep): GestureOverlay.cs 132, PauseMenuBandTests.cs 122, PauseScreensView.cs 109, GameChrome.NoButton.cs 99, FinalBandTests.cs 98, остальные меньше; все ≤ 200. Цифру 174 отчёта не подтвердил, счётчик code_size не запускал.
    Методы по чтению: AttachNoButton 53-78 (26 строк), OnTopLoaded 82-99 (18), PlaceScenePlate 105-120 (16), ScenePlateMargin 125-136 (12), NoButtonFromLayout 20-30 (11), LaidOutTargets около 34, Layout-тест PauseMenuBandTests.cs:115-145 (31); все ≤ 80.
    Новые файлы в коммите: `git ls-files` показывает оба, `git status --porcelain` в копии пуст.
    Тесты 2622 из 2622: по отчёту T112z-e5-c.md, сам не гонял. Сходится с 2619 + 3 (метка 1, плашка 2, факты 3 → 3).
    TreatWarningsAsErrors и Nullable включены (Directory.Build.props:4, :8), `Border?` и `Window?` согласованы с `null!` в том же файле.

## Заметки

1. GameChrome.NoButton.cs:133 `new Button()` создаётся на каждый вызов, то есть на каждый SizeChanged; можно кэшировать.
2. GestureOverlay.cs:143 SetHold строит зоны всех целей на каждом тике удержания (до 13 целей) вместо одной; дёшево, но лишняя работа.
3. PauseMenuBandTests.cs:9 `using System.Collections.Generic;`, похоже, остался от удалённого класса: grep по файлу не находит List<, IReadOnlyList<, Dictionary<. Полностью не подтвердил.
4. Комментарии вызывающих сторон регрессии (CatalogBrowseRegression.cs:73, PreGameUiChecks.cs:91, :116, PreGameStyleGesturesRegression.cs:185) по смыслу остаются верными: полоса по BuildStrip, прочие по Build, теперь внутри HaloLayout.

Просмотрено: дифф 68b9ce99..cc20f2ec целиком (19 файлов), GestureTargetsMath.cs, HaloLayout.cs, GameChrome.NoButton.cs, TopBand.cs и BandFrame.cs:170-205 (grep), GestureOverlay.cs:120-146, PauseScreensView.cs:118-130, отчёты T112z-e5-b.md и T112z-e5-c.md, Directory.Build.props (grep) - Вызовов инструментов: 12
