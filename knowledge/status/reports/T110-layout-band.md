# T110y0. Ядро: полоса кнопок и листание у края

## Ход работы

- NN:NN — задача начата: прочитан бриф, создан отчётный файл.

## Итог

(не заполнен)
- 20:57 — код написан: StripMath.cs, EdgePager.cs, BuildStrip + StripGapFrac в GestureTargetsMath.cs; тесты StripMathTests.cs, EdgePagerTests.cs, добавлены тесты BuildStrip в GestureTargetsTests.cs. Найдено расхождение чисел брифа с контрактом (48/225,6/288 — целые пиксели, контракт даёт 48,36/225,312/287,685 при m=0,062·780) и формула взвода листания влево из брифа (u > −1+0,02 = −0,98) противоречит S149; сделано по контракту, оба числа пойдут в отчёт. Запускаю тесты.
- 20:58 — быстрый прогон tests/DanceLab.Core.Tests: 368 из 368 зелёные (правка xUnit2013: Assert.Single вместо Assert.Equal(1, Count)). Запускаю полную сборку и тесты решения.
- 20:59 — полная сборка решения: 0 ошибок, 0 предупреждений. Тесты решения: Core 368, Capture 55, View 205, Voice 8 (1 пропуск — прежний, Fixtures_RecognizedAsTheirPhrases) — все зелёные. Задача готова, отчёт ниже.

## Итог

Изменённые файлы (копия C:\work\dancelab-wt\t110win2):
- src/DanceLab.Core/Gestures/StripMath.cs — новый: Slots и Row по «Считалке» (поля/зазоры долями H, минимум слота для шести с зазором-остатком не меньше StripGapFrac, шапка 0,50 H с центрированием, count вне 1..6 — ArgumentOutOfRangeException).
- src/DanceLab.Core/Gestures/EdgePager.cs — новый: EdgePageEvent, EdgePager (взвод/прогресс/зоны, Reset).
- src/DanceLab.Core/Gestures/GestureTargetsMath.cs — StripGapFrac = 0.011, BuildStrip (границы кнопки по X, высота max(0,25 H, кнопка), центр на кнопке, обрезка краями, без расталкивания); Build/Pick/Fits не тронуты.
- tests/DanceLab.Core.Tests/StripMathTests.cs — новый, 10 тестов; EdgePagerTests.cs — новый, 10 тестов; GestureTargetsTests.cs — StripGapFrac в проверке контракта и 6 тестов BuildStrip.

Прогоны: dotnet test tests/DanceLab.Core.Tests — 368/368; полная сборка — 0 ошибок, 0 предупреждений; dotnet test DanceLab.sln — Core 368, Capture 55, View 205, Voice 8 (+1 прежний пропуск), 0 провалено.

Расхождения брифа со счётом по контракту (сделано по контракту, не подгонялось):
1. Пять кнопок: бриф «X 48; 297,6; 547,2; 796,8; 1046,4, ширина 225,6» — по контракту m = 0,062·780 = 48,36, g = 0,031·780 = 24,18: X 48,36; 297,852; 547,344; 796,836; 1046,328, ширина 225,312 (числа брифа — от целых 48/24 пикселя).
2. Четыре: бриф «X 48; 360; 672; 984, ширина 288» — по контракту 48,36; 360,225; 672,09; 983,955, ширина 287,685.
3. Шесть: бриф «195,7 / 35,9 / 14,8» — контракт 195,69 / 35,88 / 14,82 (совпадает с точностью округления спеки). Узкое окно 1287: бриф «зазор 9,0» — контракт 9,048 (спека округляет до 9).
4. Взвод листания влево: бриф «u > −1 + 0,02» (= −0,98) — реализовано u > +ReenterFrac (0,02): зеркально правому краю и по S149 («после переворота нужно увести руку обратно в окно»); при −0,98 рука у края (u = −0,05) не разряжала бы листание вовсе и страница переворачивалась бы каждые 2 секунды без возврата руки. Тесты брифа по листанию влево проходят и в этой версии.
Остальные числа брифа подтверждены тестами точно: Y 603,72/230,1, высоты 127,92/240,24, три и одна кнопка — 390 по центру (X 50,82 и 465), с листанием поле 88,14 и ширина 209,4, BuildStrip (зона X 48, 570,18, 225,6 на 195, зазор 24, Fits шести и ряда пяти), событие Forward ровно на 2,0 с.

## T110y1. Окно, каркас: рамка с полосой кнопок снизу

### Ход работы

- 21:00 — читаю бриф, изучаю код в копии t110win3 (PreGameChrome, StripMath/EdgePager из T110y0, MainWindow, GameChrome, Program, тесты).
- 21:10 — изучил спеку (редакция 3: рамка 733/33/8/164/62, полоса, индикатор, S143/S148/S149), ядро T110y0 (StripMath, EdgePager, BuildStrip), PreGameChrome (root, Show, RebuildMenu/RebuildStyles, MakeTargetButton, UpdateGridMetrics), MainWindow (UpdateGestures, ScreenFits, регрессия pregame, ZoneAim/AssertScreenFits). Расхождение: констант GestureTracker.PageHoldSec/PageEdgeZone в ядре нет (спека их требует) — ядро менять нельзя, определю локально в MainWindow с пометкой в отчёте.
- 21:20 — план готов. Важные находки: «Локинг» (LO) в GenreOrder имеет индекс 6, при пяти на странице он на странице 2 (в регрессии выбор стиля ведётся после листания вперёд); целей на главном меню по коду 6 (плашка профиля + 5 полосы: «‹ Назад» в шапке меню нет по S142), а бриф ждёт 7 — запишу расхождение. Для still у EdgePager заводу отдельный GestureTracker в окне (как sceneCheckTracker); хало-зоны полосы строит GestureController.Step — минимальная правка по Tag «band-target» неизбежна (иначе зоны полосы сжмёт зазором 0,10 H), файл не из списка брифа, отклонение задокументирую.
- 21:45 — код каркаса готов и собирается (0 ошибок): рамка 733/33/8/164/62 (точные пиксели от площади), UseBandFrame в Show для Menu/Styles, SetBand+MakeBandButton (Tag «band-target»), ContentPanel, индикатор листания (стрелки 0,072 H, кольца 0,113 H, дуга от верха по часовой, контур PanelBorder, дуга Accent), «Стиль» по пять на странице без кнопок листания, TurnStylesPage открыт, StylesPage/StylesPageCount, меню паузы GameChrome — строка подсказки + полоса четырёх по Slots(4)+тёмная подложка, Bottom на паузе скрыт; MainWindow — EdgePager с локальными констан­тами (в GestureTracker их нет), still через отдельный GestureTracker, BuildScreenZones (BuildStrip/Build по Tag), шаги регрессии 1new переведены на листание у края, состояния styles-page4/styles-edge. Дальше: тесты LayoutFits (новая рамка) и новый LayoutBandTests, потом полный прогон.
- 21:28 — тесты View доведены до зелёного: 210 из 210 (206 прежних + 4 новых LayoutBandTests; старые тесты меню/стилей переведены на новую рамку — суммы ширин по Slots, поле 48,36 у полосы меню, «Стиль» 7 целей). Тесты решения: Core 368 из 368, Capture 55 из 55, Voice 8 (+1 прежний пропуск), 0 провалено. Финальная сборка решения: 0 ошибок, 0 предупреждений. Пишу итог.

### Итог

**Сделано (файлы, все в копии C:\work\dancelab-wt\t110win3):**

- `tools/player_trial/PreGameChrome.cs` — новая рамка (T110y1): поля contentPanel/bandPanel/строка-индикатор; UseBandFrame переключает строки корня 733/33/8/164/62 (точные пиксели от площади ставит ApplyBandFrameMetrics) против прежних 17/10/25/10/25/13; Show вызывает UseBandFrame первым действием (новая рамка для Menu и Styles, прежняя для остальных); SetBand(paged, params BandItem[]) строит кнопки по StripMath.Slots, MakeBandButton (внутренний статический, им пользуется GameChrome) — вид MakeTargetButton, шрифт 0,028 H, высота BandHeightFrac·H, Tag «band-target»/«no-gesture»; пересчёт геометрии при смене размера — UpdateGridMetrics→ApplyBandFrameMetrics; SetPageIndicator — стрелки 0,072 H и кольца 0,113 H в боковых полях полосы, дуга от верха по часовой по прогрессу, контур PanelBorder/дуга Accent, Tag «no-gesture», IsHitTestVisible=false; свойства ContentPanel, BandTitles, BandCount, IsBandFrame, PageIndicatorVisible, MenuHintText; RebuildMenu — полоса пяти кнопок, содержание пустое; RebuildStyles — страницы по пять (StylesPerPage 5), кнопки «‹»/«›» убраны, индикатор «есть страница», TurnStylesPage открыт, StylesPage/StylesPageCount; header стал полем (высота 0,154 H в новой рамке).
- `tools/player_trial/MainWindow.cs` — листание у края (пункт C): EdgePager на «Стиле», Reset при смене экрана, cursorUFrac = CursorX/ширина, still через отдельный GestureTracker (Pointing.Still), события → TurnStylesPage(±1), SetPageIndicator каждый тик, вне «Стиля» индикатор скрыт; константы PageHoldSec 2,0 / PageEdgeZone 0,03 локально (в GestureTracker их нет); BuildScreenZones (полоса BuildStrip, прочие Build) в ZoneAim, AssertScreenFits и шаге «вне ореолов»; шаги 1new переведены: «Стиль» 7 целей, меню 6, страницы 5/5/5/4, листание у края вперёд/назад/не действует на первой и последней (рука демо за краем 3 с, x = ±0,06 ширины, y = 0,856 H), выбор «Локинг» — на странице 2; OpenStyleFromMenu листает TurnStylesPage; состояния styles-page4 и styles-edge.
- `tools/player_trial/GestureController.cs` — ВНЕ СПИСКА ФАЙЛОВ БРИФА (отклонение, см. ниже): хало-зоны целей с Tag «band-target» строит GestureTargetsMath.BuildStrip, прочих — Build, группы между собой не расталкиваются. Без этого зоны полосы сжимались бы прежним зазором 0,10 H и пункт E (живой слой, ScreenFits по HaloBounds) был бы невыполним.
- `tools/player_trial/GameChrome.cs` — меню паузы в рамке снизу (пункт D): строка подсказки (SetPauseMenuHint; текст ставит окно из preGame.MenuHintText) + полоса четырёх «Продолжить», «Сначала», «Ракурс», «К трекам» по StripMath.Slots(4, W, H, false) (кнопки — PreGameChrome.MakeBandButton), тёмная подложка, панель 0,267 H по нижнему краю, размеры от игровой площади; SetPauseMenu скрывает Bottom и возвращает его при закрытии; Tag «no-gesture» у Top и Bottom сохранён; PauseCameraRoot не тронут.
- `tools/player_trial/Program.cs` — белый список --game-state: добавлены styles-page4 и styles-edge.
- `tests/DanceLab.View.Tests/LayoutFitsTests.cs` — MeasureTargets строит зоны по правилу окна (BuildStrip по Tag «band-target» + Build), в Layout добавлены StripCount/StripZones (полоса входит в поле для Fits); тесты меню и «Стиля» переведены на новую рамку (5 кнопок полосы, 7 целей на «Стиле», индикатор); TurnStylesForward* зовут TurnStylesPage; MainField_SideMargins_Menu проверяет поле полосы 48,36.
- `tests/DanceLab.View.Tests/LayoutBandTests.cs` — новый: (1) главное меню — пять кнопок, X 48,36/297,85/547,34/796,84/1046,33 (±1), ширина 225,31, верх 603,72, высота 127,92, Fits по BuildStrip, полоса не ниже 0,774 H, целей 6 (см. ниже); (2) «Стиль» страница 1 — пять кнопок шириной 209,4, поле 88,14, индикатор виден; (3) корень 1287 на 780 — Fits истинно, кнопки не уже 0,25 H; (4) меню паузы без окна — четыре кнопки шириной 287,7, верх 603,72, Bottom скрыт, Top виден.

**Прогоны:** dotnet build DanceLab.sln — 0 ошибок, 0 предупреждений; dotnet test DanceLab.sln: Core 368/368, View 210/210, Capture 55/55, Voice 8 (+1 прежний пропуск, фикстура микрофона), 0 провалено. До правок (по T110y0 и составу): Core 368, View 206.

**Подтверждено:** геометрия полосы по формулам StripMath в окне 1320 на 780 (числа выше, тестами); Fits полосы по BuildStrip на 1320 и на 1287 (0,25 H); рамка 733/33/8/164/62 с полем содержания 0,579 H и полосой 0,164 H; переключение рамок не ломает прежние экраны — все 206 прежних фактов View зелёные; меню паузы строится без окна и даёт четыре слота 287,7; индикатор листания показывается на «Стиле» и скрыт вне его (по коду окна).

**Неверно или неточно (не подтвердил):**
1. GestureTracker.PageHoldSec/PageEdgeZone — в ядре отсутствуют (спека их требует, задача T110x); ядро менять нельзя — константы определены локально в MainWindow (2,0 и 0,03 по правилу спеки). Ведущему: после T110x переключить окно на константы ядра.
2. «На главном меню — 7 целей» (бриф F/H): по коду 6 — в шапке меню одна плашка профиля, «‹ Назад» нет (S142); тест держит 6, расхождение записано.
3. Константа «подсказки жестов» главного меню не существует: строка подсказки меню сегодня пустая; строка подсказки паузы получает тот же текст (пустой) через SetPauseMenuHint(preGame.MenuHintText) — формулировку даст словарь (задача ведущего).
4. BandItem — readonly struct с конструктором по умолчанию (Selected=false, IsTarget=true): record struct не компилируется на net48 (нет IsExternalInit).
5. Шаги листания у края в регрессии pregame написаны, но живой прогон не делался — окно по брифу запускать запрещено; корректность проверена только сборкой и безоконными тестами.

**Пропущено (не по брифу / ведущему):** прогоны --regress pregame/ui/duo/catalog и снимки состояний (styles-page4, styles-edge и прочие t110y-*) — сделает ведущий; скриншоты не смотрел (запрещено); экраны кроме Menu/Styles/меню паузы не переводились; ядро не менялось.

## T110y2. Окно в рамке с полосой: карточка записи, ракурс, профили

### Ход работы

- 21:31 — читаю бриф, создал раздел отчёта. Дальше: читаю спеку и код T110y1 (рамка, листание у края, тесты), затем перевожу экраны по пунктам 1-11.

## T110y1b. Окно: правки каркаса рамки по первому контуру T110y1

### Ход работы

- 21:39 — читаю бриф, дописал раздел отчёта (файл уже существовал с отчётами T110y0/y1/y2). Копия: C:\work\dancelab-wt\t110win2. Дальше: читаю код T110y1 (PreGameChrome, GameChrome), спеку и тесты LayoutBandTests, затем правлю по пунктам 1-4 брифа.

## T110y0b. Ядро: константы листания и тесты по критику K3

### Ход работы

- 21:41 — читаю бриф, дописал раздел отчёта (файл уже существовал с отчётами T110y0/y1/y2). Копия: C:\work\dancelab-wt\t110gest. Дальше: читаю GestureTracker.cs (блок T110h4), StripMathTests.cs, EdgePagerTests.cs и исходник EdgePager, затем правлю три файла по брифу и гоняю DanceLab.Core.Tests.
- 21:44 — правки внесены, прогон сделан. GestureTracker.cs: после PullExitLagDeg добавлен блок T110x (PageHoldSec = 2.0, PageEdgeZone = 0.03, комментарий по брифу, стиль соседних блоков). StripMathTests.cs: новый тест Slots_TwoButtons_CappedAndCentered (Slots(2, 1320, 780, false): ширины 390, X 257,91 и 672,09, допуск 0,02). EdgePagerTests.cs: пять новых тестов от констант ядра new EdgePager(GestureTracker.PageHoldSec, GestureTracker.PageEdgeZone) — u=1,05: одно событие Forward на 2,0 с; u=1,02: ни событий, InForwardZone ложь; возврат на 0,99 (0,3 с) — второго события нет; возврат ровно на 0,98 — второго события нет (проверено поведение double: 1 − 0,02 = 0,98, строгое «меньше» не пускает); возврат на 0,97 — взвод возвращается, второе событие на 160/30 с. Поведение границы сверено с кодом EdgePager (u < 1 − ReenterFrac) без правок кода.

### Итог

- Изменённые файлы (копия C:\work\dancelab-wt\t110gest): src/DanceLab.Core/Gestures/GestureTracker.cs, tests/DanceLab.Core.Tests/StripMathTests.cs, tests/DanceLab.Core.Tests/EdgePagerTests.cs.
- Подтверждено: константы T110x в ядре (PageHoldSec 2.0, PageEdgeZone 0.03); тест Slots(2) с числами брифа; пять тестов EdgePager от констант ядра, включая границу взвода 0,98/0,97 по факту поведения кода.
- Прогон: dotnet test tests/DanceLab.Core.Tests/DanceLab.Core.Tests.csproj — до правок 370/370 зелёные, после 376/376 зелёные (+6 тестов, 0 упавших, ~0,8 с).
- Не по брифу и не делал: существующие тесты EdgePagerTests с локальной зоной 0,02 не переводил на константы ядра (бриф ведёт от констант только новые тесты); решение не собиралось целиком и не запускалось (запрещено), Core.Tests собирает ядро и тесты.
