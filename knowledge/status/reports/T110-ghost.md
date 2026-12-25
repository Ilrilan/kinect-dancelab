# # T110f: окно, призрак у корня эталона

## Ход работы

- 15:37 — бриф прочитан, копия `C:\work\dancelab-wt\t110ghost` на месте, отчётный файл создан. Читаю спеки и факты по задаче.
- 15:45 — правка `tools/player_trial/GhostCanvas.cs` сделана: свойство `UserAtReferenceRoot` (по умолчанию false), чистая функция `DisplayRoot`, якорь в `SetUser` и сброс в `ResetFrame`, подстановка корня в `OnRender` через `DrawnUserFrame`, габарит `internal Rect? UserBounds()` на общем с `ReferenceBounds` расчёте `BoundsOf`. Выбор меры рендера: геометрический помощник `UserBounds` (пиксельный разбор ненадёжен: капсулы эталона рисуются синим/янтарным, сиреневый 0xB39DDB только на торсе и куполе — точные цвета покрывают не всю фигуру). Пишу тесты `tests/DanceLab.View.Tests/GhostCanvasRootTests.cs`.
- 15:53 — тесты написаны и доведены до зелёных: сборка решения 0 предупреждений / 0 ошибок; тесты решения: Core 299 пройдено, View 149 пройдено (5 новых), Capture 45 пройдено, Voice 7 пройдено + 1 пропуск (как ожидал бриф). Замер выключенного переключателя: расстояние центров фигур dx 4,9 px, dy 12,8 px — ожидание брифа «больше 100 пикселей» не подтвердилось (см. Итог).

## Итог

### Сделал

Копия `C:\work\dancelab-wt\t110ghost`; только два файла из брифа.

1. `tools/player_trial/GhostCanvas.cs`:
   - свойство `public bool UserAtReferenceRoot { get; set; }` (после `ReferenceOpacity`, ~строка 310) — по умолчанию false, прежнее поведение;
   - `internal static (double RootForward, double RootSide) DisplayRoot(user, reference, anchor)` — у `RootOf` (~строка 890): `reference.RootForward + (user.RootForward − anchor.RootForward)` и то же для `RootSide`, без состояния;
   - якорь: поле `userAnchor`; `SetUser` запоминает первый непустой кадр после `ResetFrame()`, `ResetFrame()` сбрасывает якорь;
   - `private CanonicalFrame? DrawnUserFrame()` — при включённом переключателе, когда есть якорь и эталон, копия кадра игрока открытым конструктором `CanonicalFrame` с корнем из `DisplayRoot` (`RootHeight` свой); иначе кадр как прежде; `OnRender` рисует её вместо сырого кадра;
   - `internal Rect? UserBounds()` — габарит нарисованной фигуры игрока; расчёт `ReferenceBounds` вынесен без изменений поведения в общий `private Rect BoundsOf(frame, rootShiftU, headShiftXM, headShiftYM)`, оба габарита идут по одной проекции.
2. `tests/DanceLab.View.Tests/GhostCanvasRootTests.cs` (новый, 5 тестов, без окна, через `StaRunner`, сцена входа из спеки: холст 420 на 520, статичный вид `(520·0,84)/1,9`, `520·0,92`, `210`, `FromLeg(0.85)`, эталон `RitualLeader.PoseAt(0)`, игрок та же поза с корнем −2,78/−0,04):
   - `DisplayRoot_AddsUserMovementFromAnchorToReferenceRoot` — числа брифа (0,3; −0,2), (−2,78; 0,06), (−2,60; 0,10) → (0,12; −0,24);
   - `UserAtReferenceRootOff_KeepsRealRootBehavior` (первый тест до включения) — габарит игрока отличается от эталона по всем четырём сторонам больше чем на 2 px, печатает замер в trx;
   - `UserAtReferenceRootOn_DrawsUserAtReferenceBounds` — все четыре стороны в пределах 2 px;
   - `Anchor_FirstUserFrame_ThenRootFollowsMovement` — якорь первый кадр; после сдвига игрока +0,5 длины ноги `DisplayRoot` = (0,5; 0) и габарит совпадает с холстом, которому корень (0,5; 0) задан напрямую;
   - `ResetFrame_ClearsAnchor_NextUserFrameAnchorsAgain` — после сброса сдвинутый кадр снова рисуется у корня эталона (2 px).

### Прогнал

- `dotnet build C:/work/dancelab-wt/t110ghost/DanceLab.sln -v q -nologo -p:NuitrackNet=...` — успешно, предупреждений 0, ошибок 0 (дважды: до тестов и финально).
- `dotnet test C:/work/dancelab-wt/t110ghost/DanceLab.sln -p:NuitrackNet=...` — все зелёные: Core.Tests 299 пройдено / 0 пропущено; View.Tests 149 пройдено (из них 5 новых GhostCanvasRootTests); Capture.Tests 45 пройдено; Voice.Tests 7 пройдено, 1 пропущен (`Fixtures_RecognizedAsTheirPhrases` — как ожидал бриф: «7 и один пропуск»).
- По пути: один честный провал теста якоря (сравнительный холст строился с включённым переключателем и прижимал фигуру к корню эталона вместо (0,5; 0); расхождение left 150,03 vs 142,90) — исправлена конструкция теста, код холста не менялся.

### Как мерился рендер

Геометрический помощник `internal Rect? UserBounds()` (вариант из брифа «наподобие `ReferenceBounds()`»): тот же `Solve` и та же проекция, что у рисования (`DrawnUserFrame` → `BoundsOf`), без окна и без `RenderTargetBitmap`. Пиксельный разбор по 0xB39DDB/0xE0E0E0 отклонён: у призраков цвета сторон (trial-ghost-sides S1) — капсулы эталона голубые/янтарные (0x64B5F6/0xFFC85C), игрока 0x7CC0F4/0xFFB74D, точные сиреневый и серый покрывают только торс и центр, по ним габарит фигуры не собрать. Замеры для отчёта — trx-лог теста `UserAtReferenceRootOff_KeepsRealRootBehavior`.

### Не подтвердил / проблемы

- **«Центр фигуры игрока отстоит от центра эталона больше чем на 100 пикселей» (выключенный переключатель) — не подтвердил.** Замер на заданных брифом числах (холст 420 на 520, статичный вид, эталон `PoseAt(0)`, игрок та же поза с корнем −2,78/−0,04): расхождение центров габаритов **dx 4,9 px, dy 12,8 px**. Причина: перспектива (`CameraDistanceM` 4, игрок дальше эталона на 2,78·0,85 ≈ 2,36 м, множитель f ≈ 0,63) сжимает фигуру примерно к той же точке — камера смотрит на высоту центра сцены 0,9 м, середина фигуры близка к ней. Различие видно иначе: габарит игрока 75,4×236,2 px против эталона 119,9×375,8 px (отношение 0,63 = f), низ фигуры на 82,5 px выше линии пола, верх на 57 px ниже. Тест выключенного поведения поэтому держит утверждение «все четыре стороны различаются больше чем на 2 px» (прежнее поведение — фигура не совпадает с эталоном), а не «>100 px».
- Остальное из брифа подтверждено числами и прогонами; вне перечисленных брифом файлов примеры использования не искал, игру не запускал, окон не открывал, git не трогал.

## T110g

### Ход работы

- 16:08 — бриф T110g прочитан, копия `C:\work\dancelab-wt\t110win3` на месте (data/ в копии нет; номера строк в копии сдвинуты против фактов T110 — в копии есть правки T109lm, ориентируюсь на фактический код). Изучил: спеки (trial-pre-game S122/S123 и bullets «GhostCanvas.UserAtReferenceRoot»/«Панели входа», player.md S3, trial-labels «Ответ головой и панели экрана входа»), факты T110, отчёт T110f. Код: экран входа PreGameChrome.cs:1788-1975 (сетка 6 строк x 2 колонки, loginScene 420x520, loginSceneFrame, duo-сцены), SetRitualScene :2548, SetLoginDuo :2576, акцессоры LoginDuo* :1507-1582, UpdateLogin :2681; MainWindow: поле ghost :275, окно 1320x780 (:1154-1158), конструктор :1130-1784 без побочных запусков (AppearanceStore.Load даёт умолчания без файла, VoiceController только проверяет модель и устройство — окно без Show безопасно собрать в STA-тесте). GhostCanvas: UserAtReferenceRoot :316, ReferenceOpacity :308, UserBounds() internal :573, InternalsVisibleTo на DanceLab.View.Tests есть.
- 16:15 — правки кода сделаны: PreGameChrome.cs — сетка входа 3 колонки (Auto/1Star/Auto), loginScene/loginSceneFrame удалены (полей и использований больше нет, grep пустой), новые loginLeaderScene/loginUserScene (настройки прежней сцены 420x520, FromLeg(0.85), GroundShift 0, UserAtReferenceRoot=true, у пользовательского ReferenceOpacity=0) в рамках-панелях с подписями «Эталон»/«Вы» (шрифт 24 semiBold, как loginHeading), спокойный текст «Встаньте перед сенсором» (15, DimColor) поверх холста панели «Вы», ширина панелей ведёт UpdateLoginPanelSizes от SizeChanged входа (на 1320 → 342, блок состояния ровно 440+48 полей), duo-рамка ColumnSpan 3 и в SetLoginDuo прячутся обе панели; SetRitualScene подаёт руководителя в оба холста (SetUser(null,null) в левом), человека только вправо, вид обоим через ApplyLoginSceneView (ось корня = Width/2, переигрывается при смене ширины через поле ritualLeader); tutorialScene.UserAtReferenceRoot=true; новые акцессоры LoginLeaderScene/LoginUserScene/LoginStandTextVisibility/LoginColumnCount/TutorialScene. MainWindow.cs — ghost с UserAtReferenceRoot=true в инициализаторе поля (:275), внутренние акцессоры GameGhost/SecondGameGhost/DuoZoneGhostLeft/DuoZoneGhostRight. Новый тест tests/DanceLab.View.Tests/LoginLayoutTests.cs (3 теста). Сборка решения: 0 предупреждений, 0 ошибок (первый прогон поймал CS8618/CS0191 на loginStandText — поле переведено на `= null!` как в GameChrome; второй прогон поймал чтение WPF-свойств из чужого потока в тесте — замер перенесён внутрь STA BuildLogin). Тесты View: 156/156 (3 новых + все прежние, включая LayoutFitsTests и DuoLayoutTests).
- 16:22 — финальные прогоны: сборка решения 0 предупреждений / 0 ошибок; тесты решения: Core 306, View 156, Capture 45, Voice 8+1 пропуск (все зелёные, всего 515 пройдено, 1 пропуск, 0 провалов). Шаги регрессии входа проверены по коду: кнопки («Это я» и прочие) ищутся FindButtonByText по дереву, деревья loginButtons/loginDuoPanel не менялись; проверка «рамка входа вдвоём внутри колонки» (MainWindow.cs:14673) остаётся истинной — duo-рамка ширины 650 выровнена влево через ColumnSpan 3 при LoginSceneColumnWidth 660. Снимки login/login-count не делал (их делает ведущий проект в основной папке): их код (MainWindow ShowLogin :4597, демо-прогон :5802) не ссылался на удалённый loginScene — grep по loginScene/loginSceneFrame по всем файлам tools и tests пустой, поправлять нечего.

## T110g (итог)

### Сделал

Копия `C:\work\dancelab-wt\t110win3`; три файла из брифа, GhostCanvas.cs не тронут.

1. `tools/player_trial/PreGameChrome.cs`:
   - сетка входа `loginScreen` — три колонки: Auto («Эталон»), 1 Star (блок состояния), Auto («Вы»); строки прежние 17/10/25/10/25/13 (:1817-1833);
   - прежние `loginScene`/`loginSceneFrame` удалены вместе со всеми использованиями (поля :585-590 и :615-621 заменены; использования в SetRitualScene/SetLoginDuo/конструкторе переписаны);
   - новые холсты `loginLeaderScene`/`loginUserScene` (MakeLoginSceneCanvas :2594): настройки прежней сцены 420x520, ShowLabels/Floor/DirectionArrow false, CameraYawRad 0, Margin 24, `FromLeg(0.85)`, `SetGroundShift(0)`, у обоих `UserAtReferenceRoot = true`; у loginUserScene `ReferenceOpacity = 0` (:1853);
   - рамки панелей (PanelBorder, радиус 14, отступ 12) с подписями «Эталон» и «Вы» над ними — MakeLoginScenePanel :2633; шрифт подписей 24 semiBold, как заголовок блока входа `loginHeading`; панели в колонках 0 и 2, ряд 1, RowSpan 5;
   - спокойный текст «Встаньте перед сенсором» (15, DimColor, по центру, поверх холста) в панели «Вы» — BuildLoginUserSceneHost :2616; видимость ведёт SetRitualScene (кадра нет — виден);
   - `UpdateLoginPanelSizes` :2651 от SizeChanged входа (:1876): ширина обеих панелей равна `(W − 488 − 148)/2` с потолком 420 (панельная обвязка 74 = поля холста 2x24 + рамка 2 + поля рамки 2x12; блок состояния 440 + поля 48). Выбранные размеры на корне 1320x780: панели **342x520**, средняя колонка ровно 488; высота не сжимается (статичный вид спеки держит 520);
   - `ApplyLoginSceneView` :2674 — одинаковый статичный вид обоим холстам (масштаб `(520·0,84)/1,9 ≈ 229,9` пикс/м, пол `477,6`, ось корня = Width/2 — 171 после сжатия, 210 при 420); переигрывается при смене ширины (поле `ritualLeader` :625);
   - `SetRitualScene` :2690: руководитель в оба холста (`SetReference`), в левом всегда `SetUser(null, null)`, человек только в loginUserScene; вид обоим; без кадра человека текст «Встаньте перед сенсором» виден, с кадром скрыт;
   - duo-рамка `Grid.SetColumnSpan(…, 3)` :1943 (слева, как прежде, Auto-колонки не разъезжаются); в `SetLoginDuo` вместо loginSceneFrame прячутся обе панели-хоста;
   - `tutorialScene.UserAtReferenceRoot = true` :2038;
   - новые акцессоры для тестов :1604-1617 (LoginLeaderScene, LoginUserScene, LoginStandTextVisibility, LoginColumnCount, TutorialScene).
2. `tools/player_trial/MainWindow.cs`: `ghost` создаётся с `UserAtReferenceRoot = true` (:275); внутренние акцессоры GameGhost/SecondGameGhost/DuoZoneGhostLeft/DuoZoneGhostRight (:482-487). `zoneGhostLeft/Right`, `secondGhost` не тронуты.
3. `tests/DanceLab.View.Tests/LoginLayoutTests.cs` (новый, 3 теста, без окна, через StaRunner, экран в корне 1320x780 через обёртку PlayArea.Layout как в LayoutFitsTests):
   - `LoginScreen_ThreeColumns_PanelsSeparated` — три колонки; холсты 342x520 равного размера, не пересекаются и в разных половинах экрана; подписи «Эталон»/«Вы» шрифтом 24; у обоих холстов переключатель истинен, у панели «Вы» ReferenceOpacity 0; текст «Встаньте перед сенсором» (15) виден без человека;
   - `LoginScreen_WithUser_StandTextHides_LeftCanvasHasNoUser` — после `SetRitualScene(руководитель, кадр)` текст скрыт; `UserBounds()` левого холста null (игрока в нём нет), правого не null;
   - `TutorialAndGameGhosts_UserAtReferenceRootOnlyWhereSpecified` — переключатель истинен у tutorialScene и `ghost` (MainWindow собирается в STA без Show), выключен у secondGhost и зон.

### Прогнал

- `dotnet build C:/work/dancelab-wt/t110win3/DanceLab.sln -v q -nologo -p:NuitrackNet=…` — успешно, предупреждений 0, ошибок 0.
- `dotnet test C:/work/dancelab-wt/t110win3/DanceLab.sln -p:NuitrackNet=…` — все зелёные: DanceLab.Core.Tests 306 пройдено / 0 пропущено; DanceLab.View.Tests 156 пройдено / 0 пропущено (включая 3 новых LoginLayoutTests и все прежние LayoutFitsTests, DuoLayoutTests); DanceLab.Capture.Tests 45 пройдено; DanceLab.Voice.Tests 8 пройдено, 1 пропущен (`Fixtures_RecognizedAsTheirPhrases`). Итого 515 пройдено, 1 пропуск, 0 провалов.
- Окна и player_trial.exe в копии не запускались; снимки login/login-count не делались — их делает ведущий проект в основной папке (по брифу). Код состояний снимков (`login` :3278-3295, `login-count` :3296-3321 — ShowLogin и демо-прогон через SetRitualScene) от удалённого loginScene не зависел, правок не потребовал.

### Не подтвердил / проблемы

- **Voice.Tests: бриф ожидал «7 и один пропуск», фактически 8 пройдено и 1 пропуск.** Число тестов этой копии больше ожиданий брифа и по View (153 прежних против 149 в отчёте T110f по копии t110ghost) — в t110win3 с момента брифа добавлены тесты другими задачами; провалов нет, пропущен единственный `Fixtures_RecognizedAsTheirPhrases` — тот же, что в отчёте T110f и ожидаемый брифом.
- Пункты 1-6 брифа подтверждены сборкой и тестами; отдельной проверки «блок состояния не уже 440» в тесте нет — она гарантирована формулой UpdateLoginPanelSizes (на 1320 средняя колонка ровно 488 = 440 + 48 полей), численно это видно из замера ширины панелей 342 в trx-логе теста.

## T110j

### Ход работы

- 17:03 — бриф T110j прочитан, отчётный файл дополнен. Читаю код в копии `C:\work\dancelab-wt\t110ghost`.
- 17:10 — правки сделаны. GhostCanvas.cs: свойства `UserAnchorResetSec` (0,5) и `internal Func<DateTime> AnchorUtcNow`, поле `lastUserUtc`, акцессор `internal CanonicalFrame? UserAnchor`; `SetUser` считает `gap` от `lastUserUtc` (только на непустом кадре; часы назад → gap 0; якорь новый при `userAnchor == null || gap > UserAnchorResetSec`; на null якорь и время не трогаются); `ResetFrame` обнуляет якорь и время. Новый тест `tests/DanceLab.View.Tests/GhostCanvasAnchorResetTests.cs` — 6 тестов с подставными часами. Прогоняю тесты View.
- 17:12 — два доводочных прогона теста границы (ошибки в самом тесте, код холста не менялся: 1) третий кадр в том же холсте видел gap 0,01 с — отсчёт обновился предыдущим SetUser; граничные случаи 0,5/0,51 с разведены по двум холстам; 2) часы общие, во втором холсте нужно полные 0,51 с). Дальше все зелёные: тесты View 162/162; сборка решения 0 предупреждений / 0 ошибок; тесты решения Core 306, View 162, Capture 55, Voice 8 + 1 пропуск; прежние 5 GhostCanvasRootTests зелёные без правок; быстрый прогон Core.Tests 306.

### Итог

#### Сделал

Копия `C:\work\dancelab-wt\t110ghost`; два файла из брифа, MainWindow.cs и спеки не тронуты.

1. `tools/player_trial/GhostCanvas.cs`:
   - `public double UserAnchorResetSec { get; set; } = 0.5;` — порог перерыва (после `UserAtReferenceRoot`, строка 323);
   - поле `private DateTime? lastUserUtc;` (359) — момент последнего непустого кадра игрока;
   - `internal Func<DateTime> AnchorUtcNow { get; set; } = () => DateTime.UtcNow;` (362) — часы, тесты подставляют свои;
   - `internal CanonicalFrame? UserAnchor => userAnchor;` (365) — акцессор якоря для безоконных тестов;
   - `SetUser(CanonicalFrame? frame, double[]? deviationRad)` (397–431): на непустом кадре `gap` от `lastUserUtc`; времени ещё не было — якорь ставится; `gap < 0` (часы назад) считается нулём; `userAnchor == null || gap > UserAnchorResetSec` → `userAnchor = frame`; затем `lastUserUtc = AnchorUtcNow()`. На `SetUser(null, …)` якорь и `lastUserUtc` не меняются;
   - `ResetFrame()` (589–595): `userAnchor = null; lastUserUtc = null;` — следующий кадр ставит якорь независимо от времени.
2. `tests/DanceLab.View.Tests/GhostCanvasAnchorResetTests.cs` (новый, 6 тестов, без окна, через `StaRunner`, время через `AnchorUtcNow`, сцена как в GhostCanvasRootTests: холст 420 на 520, статичный вид, `FromLeg(0.85)`, эталон `RitualLeader.PoseAt(0)` с корнем (0; 0)):
   - `ShortBreak_03s_KeepsAnchor_FigureShiftedFromReferenceBy04m` — якорь (−2,78; −0,04), перерыв 0,3 с, игрок вернулся на 0,4 м в сторону: якорь прежний (`Assert.Same`), габарит равен холсту без якоря с корнем (0; 0,4/0,85) в пределах 2 px, сдвиг центров от эталона ровно 0,4 м (замер: dx 91,96 px при 0,4 м = 91,96 px, допуск 2 px, dy 0);
   - `LongBreak_07s_ResetsAnchor_FigureAtReferenceRoot` — перерыв 0,7 с: якорь = кадр после перерыва, габарит = габарит эталона в пределах 2 px;
   - `Boundary_Exactly05s_KeepsAnchor_Then051s_Resets` — ровно 0,5 с: якорь прежний; 0,51 с (два холста с общими часами, от одного якорного кадра): якорь новый;
   - `ResetFrame_NewAnchor_RegardlessOfTime` — 5 с, ResetFrame, следующий кадр: якорь новый, фигура у эталона (2 px);
   - `SwitchOff_BreakChangesNothing_FigureAsBefore` — переключатель выключен: после перерыва 0,7 с габарит равен холсту с тем же кадром без перерыва (2 px) и все четыре стороны отличаются от эталона больше 2 px (прежнее поведение);
   - `Alternation_NullThenFrameThenNull_GapCountedFromLastNonNull` — null, кадр, null (0,2 с), кадр в другом месте (0,4 с от последнего непустого): якорь прежний, габарит как без перерыва (2 px).
   Мера положения — выбран вариант «оба»: якорь через акцессор `UserAnchor` (проверка «какой кадр стал якорем»), положение фигуры через `UserBounds()` (сравнение с холстом без подстановки якоря и с эталоном).

#### Прогнал

- `dotnet build C:/work/dancelab-wt/t110ghost/DanceLab.sln -v q -nologo -p:NuitrackNet=…` — успешно, предупреждений 0, ошибок 0.
- `dotnet test C:/work/dancelab-wt/t110ghost/DanceLab.sln -p:NuitrackNet=…` — все зелёные: DanceLab.Core.Tests 306 пройдено / 0 пропущено; DanceLab.View.Tests 162 пройдено (156 прежних + 6 новых GhostCanvasAnchorResetTests); DanceLab.Capture.Tests 55 пройдено; DanceLab.Voice.Tests 8 пройдено, 1 пропущен (`Fixtures_RecognizedAsTheirPhrases` — как ожидал бриф).
- `dotnet test …/tests/DanceLab.View.Tests/DanceLab.View.Tests.csproj --filter GhostCanvasRootTests` — прежние 5 тестов пройдены, файл не правился.
- `dotnet test …/tests/DanceLab.Core.Tests/DanceLab.Core.Tests.csproj` (быстрый прогон из брифа) — 306 пройдено.

#### Не подтвердил / проблемы

- Ожидание брифа «в копии без папки data ожидаемо Voice 8 и один пропуск» — подтвердилось: Voice 8 пройдено + 1 пропуск. Отклонение от отчёта T110f по этой же копии: Capture 55 против 45, Core 306 против 299, View 162 против 149 — другими задачами добавлены тесты; провалов нет.
- Замер «сдвиг фигуры от эталона 0,4 метра» дал ровно 91,96 px = 0,4 м × 229,89 px/м (перспектива не искажает: нарисованная фигура стоит на глубине эталона) — брифовское ожидание подтверждено числом с допуском 2 px.
- Отдельных прогонов игры/окон не было (запрещено брифом); поведение `MainWindow` при перерыве (вызовы `SetUser(null, null)` из `ResetUserDisplay`) проверено только чтением кода — вызовы приходят с каждым кадром сенсора, правок в MainWindow.cs не потребовалось: счётчик времени живёт внутри `GhostCanvas`.
