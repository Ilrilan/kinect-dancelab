# Критик, партия 73: второй контур карточки записи и четырёх разборов длинных файлов утилит (24.12.2026)

Смысл проверки: пять задач проверены каждая своим критиком. T111f5d2i: карточка записи объявляет команду, общий ввод учится некнопочным элементам. T111f8sh4: полотно скелета окна просмотра сенсора разбито на трёх художников. T111f8sh1: окно просмотра сенсора, шаг первый (текст статистики и картинка глубины). T111f8si1: пробник голоса, шаг первый (чтение звука, имена файлов, буфер печати). T111f8sj1: отчёт по записи скелета разбит на модули. По задачам дробления: перенос слово в слово, поверхность исходного типа прежняя, файлы в норме размеров, у новых типов свои тесты без окна.

Как проверяли: только чтение кода, диффы git, поиск по ASCII-шаблонам, пересчёт строк и сверка удалённых строк с новыми по отчёту ведущего; сборку и тесты критики не запускали. Прогон ведущего в основной ветке после слияния всей партии (2465b28): сборка 0 ошибок и 0 предупреждений, Core 984, View 1328, Capture 93, Voice 23, отказов 0; для отчёта по записи ещё проверка скриптов (npm run check, exit 0). Расход критиков: 0,99 млн токенов, 80 вызовов (от 0,11 до 0,40 млн на задачу; большая часть этого чтение кеша контекста).

Разбор различий ведущего (24.12.2026): все пять задач приняты, замечаний к поведению кода нет. Замечания к чистоте, отнесены в следующие шаги цепочек: в окне просмотра сенсора осталась неиспользуемая директива подключения пространства достройки суставов (она была мёртвой и до задачи; снимается в шаге записи), в пробнике голоса осталось мёртвое поле замка состояния (снимается в шаге синтеза проб). Неточности формулировок ведущего: в брифе про полотно сказано, что вся поверхность художника сетки принимает контекст рисования и потому не тестируется, на деле контекст принимают только три метода рисования, а кисть подписи и помощник заморозки тестируемы (тестов на художника сетки нет); в брифе про карточку сказано, что число проверок регрессии прежнее, на деле добавлена одна проверка объявления команды. Оговорка критика sh1: построение текста статистики целиком тестом не покрыто (нужен живой сеанс сенсора), покрыты его чистые части.

## Отчёт критика, партия 73, часть i

Отчёт по брифу crit-73i (партия 73, часть i, коммит ddba893)

Подтверждено:

1: подтверждено. PreGameChrome.Styles.cs:326-327: `FlowDecl.SetKind(cardBorder, CommandKind.Press)` и `FlowDecl.SetTarget(cardBorder, Targets.RecordOpen(first.Seq))`; карточка строится в MakeRecordsCard (строки 282-329) целиком просмотрена, `MouseLeftButtonDown`/`MouseDown`/`Gesture.SetAction` в файле 0 вхождений (grep).

2: подтверждено. PointerInput.cs:42 (`root.AddHandler(UIElement.MouseLeftButtonDownEvent, mouseDown, handledEventsToo: true)`), 113-114 (Dispose снимает оба обработчика), 64-88 (обход от `e.OriginalSource`: Button на пути, выход 69-72; первый FrameworkElement с командой 74-77; визуальный родитель 80, логический при null 81-84), 92-102 (Submit: Press с целью, иной вид командой, источник Pointer). Дифф: OnClick изменён только заменой inline-подачи на `Submit(kind.Value, button)`.

3: таких элементов нет. Синтетические подъёмы: CatalogUi.cs:111-115 (Source=card, Border), PointerInputElementTests.cs:43-47 и RecordCardCommandTests.cs:97-101 (Source Border/TextBlock), все Visual. Реальный клик: OriginalSource это результат хит-теста, всегда Visual (знание WPF). В окне есть Run (PreGameChrome.Card.cs:578-583 звёзды карточки, GameChrome.Attempt.cs:92-99) как FrameworkContentElement, но он не цель хит-теста: клик по звёздам даёт содержащий TextBlock; Hyperlink (контент-элемент, который мог бы стать OriginalSource) в tools/player_trial отсутствует (grep 0 вхождений). Цикл в OnMouseDown всегда получает Visual, `VisualTreeHelper.GetParent` (PointerInput.cs:80) исключения не бросит.

4: подтверждено. MainWindow.Input.cs:405-408: `FlowDecl.GetKind(element) != null` в условии цели с комментарием T111f5d2i; LayoutFitsTargets.cs:166-169: тот же дубль правила. GestureInput и GestureController в списке файлов коммита отсутствуют (git show --stat ddba893).

5: подтверждено. Дифф: подписка `preGame.RecordOpened += OpenRecordFromLibrary` удалена (заменена комментарием MainWindow.Flow.Record.cs:44-46), объявление `public event Action<string>? RecordOpened` удалено из PreGameChrome.cs (район старой строки 898). Поиск RecordOpened по tools/player_trial, tests, src: только комментарии MainWindow.Flow.Record.cs:9 и :44, src/DanceLab.Core/Features/RecordCardFeature.cs:353. Регистрация RecordOpenPrefix не менялась: в диффе отсутствует (текущая MainWindow.Flow.Record.cs:96).

6: подтверждено с оговоркой по числу проверок. CatalogUi.cs:104-116: null-выход 106-109, RaiseEvent MouseLeftButtonDownEvent на window с Source=card 111-115; PreGameStylesRecordsRegression.cs:166-168 (GetKind/GetTarget) и :169 (OpenCard). Дифф: прежние проверки сохранены, но добавлена одна новая (объявление команды), то есть число выросло на 1, а не «прежнее»; ослабленных до пустой нет. Основание: MouseLeftButtonDown в WPF действительно прямое событие (RoutingStrategy.Direct, знание WPF; согласуется с комментариями PointerInput.cs:9, CatalogUi.cs:102, PointerInputElementTests.cs:6-7), поэтому подъём перенесён на корень.

7: подтверждено. PointerInputElementTests.cs: 4 факта (строки 52, 73, 96, 124), wc -l 139; RecordCardCommandTests.cs: 2 факта (строки 57, 80), wc -l 110. Окна нет: Setup строит Grid (PointerInputElementTests.cs:34-35), RecordsScreen строит PreGameChrome без окна (RecordCardCommandTests.cs:49-53), `new MainWindow` в обоих файлах отсутствует; используется StaRunner. FlowRecordButtonsTests.cs: дифф 4 строки, все в шапочном комментарии.

8: подтверждено. wc -l: PreGameChrome.Styles.cs 393, MainWindow.Input.cs 979, MainWindow.Flow.Record.cs 126, PointerInput.cs 117, все совпали. CatalogUi.cs: 142 до, 151 после, рост 9 (добавлен метод OpenCard с комментарием, CatalogUi.cs:100-116). PreGameStylesRecordsRegression.cs: 252 до, 255 после, рост 3 (новая проверка, строки 166-168). Заявка «рост регрессии на 3 строки» верна именно для PreGameStylesRecordsRegression.cs.

9: подтверждено. git show --stat ddba893: ровно 12 файлов, состав совпадает со списком брифа один к один, других нет.

Неверно или неточно:

6 (частично): «число проверок регрессии прежнее» неточно: добавлена одна новая проверка (PreGameStylesRecordsRegression.cs:166-168, дифф подтверждает, файл 252→255). Сама формулировка брифа, не код; остальные проверки не тронуты.

Пропущено:

Пункт 10 не проверялся: бриф прямо говорит «готовые строки, сверять не нужно», а запуск сборки и тестов брифом запрещён. Утверждение об OriginalSource при реальном клике в пункте 3 подтверждено знанием WPF, не машинным прогоном (прогоны запрещены брифом).

Полный прогон: не выполнялся по запрету брифа (сборка и тесты не запускать).

## Отчёт критика, партия 73, часть sh1

Все проверки выполнены. Итоговый отчёт.

## Отчёт критика, партия 73, часть sh1 (MainWindow.cs, коммит 2465b28)

### Подтверждено

1: подтверждено, locfile.cjs: MainWindow.cs 606 (больше нормы 200, как заявлено: остаток это запись и воспроизведение для следующих шагов), StatsTextBuilder.cs 168, DepthImageRenderer.cs 46, StatsTextBuilderTests.cs 110, DepthImageRendererTests.cs 105 (все в пределах 200, два новых боевых файла в идеальном коридоре 80-180).

2: подтверждено, публичная и внутренняя поверхность прежняя: класс `internal sealed class MainWindow : Window` (MainWindow.cs:16, было старый файл:16), единственный публичный член конструктор (MainWindow.cs:43). Все остальные члены private, имена и сигнатуры совпадают со старыми 1:1; изменения только: удалены поля depthBitmap/lastDepthDrawn (старый:41-42) и методы FaceText/BuildStats/AppendUser/DrawDepth (старый:689,716,795,870), добавлено поле `depthRenderer` (MainWindow.cs:41) и его инициализация (MainWindow.cs:49).

3: подтверждено, все 14 строк из отчёта ведущего (`_mc_s51-svmain.txt:15-28`) нашли пары. 10 строк совпадают с точностью до переименований: `AppendUser(` → `StatsTextBuilder.AppendUser(` (старый:302 → MainWindow.cs:302; старый:765 → StatsTextBuilder.cs:90), `FaceText(` → `StatsTextBuilder.FaceText(` (старый:666 → MainWindow.cs:666), `lastFloor` → `floor` (старый:770,777,778 → StatsTextBuilder.cs:95,102,103), `LimitMinutes()` → `limitMinutes` (старый:732 → StatsTextBuilder.cs:57), `depthBox.IsChecked == true` → `depthEnabled` (старый:738 → StatsTextBuilder.cs:63). 4 строки это объявления методов со сменой сигнатуры по плану переноса: `private static string? FaceText` → `public static` (старый:689 → StatsTextBuilder.cs:17), `private string BuildStats(LiveSession, SkeletonFrame?)` → `public static` с тремя параметрами (старый:716 → StatsTextBuilder.cs:41), `private static void AppendUser` → `public static` (старый:795 → StatsTextBuilder.cs:120), `private void DrawDepth` → `public void Draw` (старый:870 → DepthImageRenderer.cs:26). Строк с другой логикой нет. Плюс два вызова из старого диффа: `DrawDepth(s.LatestDepth)` → `depthRenderer.Draw(s.LatestDepth)` (старый:677 → MainWindow.cs:677), `BuildStats(s, frame)` → `BuildStats(s, frame, depthBox.IsChecked == true, LimitMinutes(), lastFloor)` (старый:672 → MainWindow.cs:672).

4: подтверждено, все три пары «та же логика»:
- FaceText (старый:689-711 vs StatsTextBuilder.cs:17-39): тела совпадают построчно, включая порядок условий и строку `yaw.ToString("0", ...)`; doc-комментарий перенесён (старый:688 → StatsTextBuilder.cs:16).
- BuildStats (старый:716-793 vs StatsTextBuilder.cs:41-118): порядок вычислений и все условия совпадают; вход из полей окна идёт параметрами `depthEnabled, limitMinutes, floor` (StatsTextBuilder.cs:41), точек чтения полей в новом теле нет.
- AppendUser (старый:795-868 vs StatsTextBuilder.cs:120-193): идентично, включая счётчики и порядок строк.
- DrawDepth → Draw (старый:870-900 vs DepthImageRenderer.cs:26-56): тело совпадает слово в слово (защитное условие, перепод создание WriteableBitmap, пороги 500/4000, формула `255 - t*230`), поля depthBitmap и lastDepthDrawn переехали в рендерер (DepthImageRenderer.cs:17-18), Image приходит в конструктор (DepthImageRenderer.cs:21-24).
- Остаток окна: старый:1-687 и 713-714 против MainWindow.cs:1-689 совпадают построчно, кроме поля depthRenderer (MainWindow.cs:41), его инициализации (MainWindow.cs:49) и 4 точек вызова (MainWindow.cs:302,666,672,677); `depthImage.Source = null` в ApplyDepth остался как был (старый:616 = MainWindow.cs:616).

5: подтверждено, файлы существуют; Fact: StatsTextBuilderTests.cs:32,44,53,62,71,80,89,112 (8) и DepthImageRendererTests.cs:34,45,57,69,85,100 (6), итого 14, Theory нет; окна нет (DepthImageRendererTests использует `new Image()` на STA-потоке через StaRunner, tests/DanceLab.View.Tests/StaRunner.cs:11; LiveSession в тестах не упоминается), живого сенсора нет; LOC 110 и 105 (пункт 1); тесты вызывают публичную поверхность: `StatsTextBuilder.FaceText/AppendUser`, `new DepthImageRenderer(image).Draw(...)`; проверки содержательные: точные строки текста (StatsTextBuilderTests.cs:105-109,120-122) и значения пикселей 0 и 226 (DepthImageRendererTests.cs:80-81,96), что соответствует формуле рендера для 0 мм и 1000 мм.

7: подтверждено, BuildStats тестом не покрыт (в StatsTextBuilderTests.cs только FaceText 6 фактов и AppendUser 2 факта, теста на BuildStats нет); новые типы внутренние: `internal static class StatsTextBuilder` (StatsTextBuilder.cs:14), `internal sealed class DepthImageRenderer` (DepthImageRenderer.cs:15), их методы public: StatsTextBuilder.cs:17,41,120 и DepthImageRenderer.cs:21,26.

8: подтверждено как готовые данные брифа (строка 29 брифа: Core 984, Capture 93, Voice 23, View 1328, отказов 0, сборка 0 ошибок и 0 предупреждений); согласуется с зелёным прогоном исполнителя в копии (отчёт:62-64: build exit 0, Core 984 = 982+2 skipped, Capture 93, Voice 23 = 22+1 skipped, View 1294 в копии до слияния остальных задач партии, что на 34 факта меньше 1328). Независимый прогон не делал: бриф запрещает сборку и тесты в основной папке.

### Неверно или неточно

6: неверно (частично), мёртвых полей и методов не осталось (grep DrawDepth/depthBitmap/lastDepthDrawn в MainWindow.cs: 0 вхождений, остальные три имени по 1 вхождению на вызовы), но одна неиспользуемая директива using осталась: `using DanceLab.Core.Reconstruction;` (MainWindow.cs:11). Ни один из публичных типов этого пространства (Conversion, JointOrigin, LimbLengths, PoseReconstructor, ReconstructedJoint, ReconstructedPose, ReconstructionParameters) не встречается в файле (grep по каждому: 0 вхождений), методов расширения из этого пространства тоже нет. Директива была неиспользуемой и до задачи (тот же grep по `git show 2465b28^`: 0 вхождений), то есть это не регрессия шага, а довыясненный до-дефект. Пункт брифа «не осталось неиспользуемых using» в этой части неверен.

### Пропущено

Нет: все 8 пунктов проверены. Сборка и тесты не запускались (запрещено брифом), поэтому пункт 8 принят по готовым строкам ведущего. Затрачено 11 вызовов инструментов из 34.

Полный прогон: не выполнялся по запрету брифа (сборку и тесты в основной папке прогонял ведущий; пункт 8 брифа помечен «сверять не нужно»).

Ключевые файлы: C:\work\dancelab\tools\sensor_view\MainWindow.cs, C:\work\dancelab\tools\sensor_view\StatsTextBuilder.cs, C:\work\dancelab\tools\sensor_view\DepthImageRenderer.cs, C:\work\dancelab\tests\DanceLab.View.Tests\StatsTextBuilderTests.cs, C:\work\dancelab\tests\DanceLab.View.Tests\DepthImageRendererTests.cs, C:\work\dancelab\.pm\out\c3\_mc_s51-svmain.txt, C:\work\dancelab\knowledge\status\reports\T111f8sh1-sensor-view-window.md.

Проверка завершена, дальше не ищу.

## Отчёт критика, партия 73, часть sh4

Проверка завершена. Все пункты закрыты, отчёт ниже.

Отчёт критика, партия 73, sh4: SkeletonCanvas.cs разбит на художников (коммит d08b5b8, main)

Подтверждено:

1: подтверждено, `node .pm/locfile.cjs`: SkeletonCanvas.cs 138, ViewGridPainter.cs 65, ViewFigurePainter.cs 98, ViewGhostPainter.cs 109, ViewFigurePainterTests.cs 49, ViewGhostPainterTests.cs 49 строк кода; исходный в коридоре 80-180, остальные до 200.

2: подтверждено, публичная поверхность прежняя: конструктор SkeletonCanvas(ViewKind, string) (SkeletonCanvas.cs:28, старый 37), ShowGhost (:38, старый 47), SetFace (:44, старый 53), SetOverlay (:60, старый 69), SetData (:72, старый 81), OnRender override (:85, старый 94); класс internal sealed : FrameworkElement (:17, старый 18), enum ViewKind internal в том же файле (:10). Новых public/internal членов у полотна нет; перенесённые члены были private, наружу не торчали.

3: подтверждено, все 28 несовпавших удалённых строк из отчёта ведущего (_mc_s51-svcanvas.txt:16-43) имеют пары: 28 из 28 совпадают с точностью до переименований и продевания параметров, строк с другой логикой нет (0). Переименования: Freeze → ViewGridPainter.Freeze (SkeletonCanvas.cs:19); Text/DrawFrontGrid/DrawTopGrid → ViewGridPainter.* (SkeletonCanvas.cs:124,106,113; ViewGridPainter.cs:32,39,49,63,66,68); DrawUser → ViewFigurePainter.DrawUser (ViewFigurePainter.cs:19,100,105); DrawGhost/Dist/LimbRadius → ViewGhostPainter.* (SkeletonCanvas.cs:141; ViewGhostPainter.cs:19,99,102); IsMissing → ViewFigurePainter.IsMissing (SkeletonCanvas.cs:158; ViewGhostPainter.cs:24); LabelBrush → ViewGridPainter.LabelBrush (ViewGridPainter.cs:19). Доступность перенесённых членов private → internal (необходима для вызова извне, поверхность полотна этим не расширяется).

4: подтверждено, все три пары «та же логика»:
- сетка: DrawFrontGrid (старый 151-171 → ViewGridPainter.cs:21-41), DrawTopGrid (старый 173-194 → ViewGridPainter.cs:43-64), Text (старый 436-440 → ViewGridPainter.cs:66-70), Freeze (старый 442-447 → ViewGridPainter.cs:72-77), LabelBrush (старый 24 → ViewGridPainter.cs:19, значение 0x9a,0xa0,0xaa то же); отличия только параметры floor/hfovRad/pixelsPerDip и замена VisualTreeHelper.GetDpi(this) на параметр (ViewGridPainter.cs:68), вызовы передают то же значение (SkeletonCanvas.cs:106,113,124);
- фигура: DrawUser (старый 196-289 → ViewFigurePainter.cs:19-107), SideColor (старый 426 → :109), IsMissing/IsRebuilt/IsWeak (старый 429-434 → :112-117), цвета (старый 26-28 → :15-17); отличия: поля trackerId/kind стали параметрами, вызов призрака убран из тела (перенесён к вызывающему, порядок сохранён), Text зовётся через ViewGridPainter (:100,105);
- призрак: DrawGhost (старый 346-424 → ViewGhostPainter.cs:19-97), LimbRadius (старый 315-343 → :102-130), Dist (старый 312 → :99), GhostColor (старый 310 → :17); отличия только поля → параметры (trackerId, kind, scalePx) и квалификатор IsMissing (:24).

5: подтверждено, файлы существуют; [Fact] 6 + 6 = 12, [Theory] 0 (ViewFigurePainterTests.cs:15,23,31,40,48,56; ViewGhostPainterTests.cs:12,22,29,39,49,56); окна и живого сенсора нет: только чистые статические методы и RawJoint; по 49 строк кода, до 200; обращаются к поверхности типов, не к копии кода; проверки содержательные, не пустые (например ViewGhostPainterTests.cs:44-45: ноль для HandLeft и HandRight; ViewFigurePainterTests.cs:59-61: все три цвета).

6: подтверждено, в текущем SkeletonCanvas.cs неиспользуемых членов нет: Background :19→:89, kind :21→:99,141,144, frame :22→:131,136,150, trackerId :23→:95,141,144,155, floor :24→:106, hfovRad :25→:113, title :26→:124, scalePx :35→:116,141, faceText/faceOk :40-41→:117-119, overlay/overlayRed :56-57→:125-127, ShowGhost :38→:139, FirstUserRootX :148→:102; все 6 using нужны: Topology и Side лежат в DanceLab.View (src/DanceLab.View/Topology.cs:4,7), Topology используется в :95,:155.

7a: подтверждено, призрак рисуется в цикле OnRender перед фигурой и только при ShowGhost (SkeletonCanvas.cs:139-144); в старом DrawUser он был первым действием (старый 198-201), порядок «сначала призрак, потом фигура» сохранён.
7b: подтверждено, старая сигнатура DrawUser имела w, h (старый 196), тело их не использовало; новая сигнатура без w, h (ViewFigurePainter.cs:19).
7c: подтверждено, Text (:66), Freeze (:72), LabelBrush (:19) живут в ViewGridPainter.cs; полотно зовёт ViewGridPainter.Freeze (SkeletonCanvas.cs:19) и ViewGridPainter.Text с ViewGridPainter.LabelBrush (:124); фигура зовёт ViewGridPainter.Text (ViewFigurePainter.cs:100,105).
7d: неточно (см. вторую секцию): тестов на ViewGridPainter действительно нет (grep ViewGridPainter по tests пуст, оба тестовых файла его не касаются), но «вся его поверхность принимает DrawingContext» не соответствует коду.
7e: подтверждено, условие endJoint == "Hand" || EndsWith("Hand") идентично в старом (332-335) и новом (ViewGhostPainter.cs:119-122); "HandLeft"/"HandRight" под суффикс не подпадают и дают 0 (далее Foot/Neck не совпадают, :124-129); поведение зафиксировано фактом теста (ViewGhostPainterTests.cs:39-46, Assert.Equal(0, ... "HandLeft"... и "HandRight")).

8: подтверждено в проверяемой части, main HEAD = 2465b28, d08b5b8 в истории (git log --oneline: 2465b28, ddba893 карточка записи, 5f1b8f6 capture_report, a790dd3 voice_probe, d08b5b8); сами числа прогона (Core 984, Capture 93, Voice 23, View 1328, 0 отказов, сборка 0/0) по условию брифа сверять не требуется, сборку и тесты не запускал.

Неверно или неточно:

7d: неточно, формулировка «вся его поверхность принимает DrawingContext» неверна: internal static readonly Brush LabelBrush (ViewGridPainter.cs:19) и internal static T Freeze<T> (ViewGridPainter.cs:72) DrawingContext не принимают и в принципе тестируемы без окна; DrawingContext принимают только три метода рисования (ViewGridPainter.cs:21 DrawFrontGrid, :43 DrawTopGrid, :66 Text). Часть «тестов нет» верна.

Пропущено: нет. (Отчёт исполнителя knowledge/status/reports/T111f8sh4-sensor-view-canvas.md не читал: в пункты чек-листа не входит; сверка шла по коду и отчёту ведущего.)

## Отчёт критика, партия 73, часть si1

Все проверки выполнены: код старого и нового Program.cs сопоставлен, три новых файла и три тестовых файла прочитаны, StateLock и счётчики фактов проверены поиском. Отчёт.

Отчёт критика, партия 73, часть si1: tools/voice_probe, коммит a790dd3, ветка main

Подтверждено

1: подтверждено, node .pm/locfile.cjs: Program.cs 382 (длиннее нормы 200, как заявлено), WavReader.cs 72, PhraseTransliterator.cs 63, PendingPrintBuffer.cs 67, тесты PhraseTransliteratorTests 41, PendingPrintBufferTests 69, WavReaderTests 131 (все <= 200). Числа совпали с брифом байт в байт.

2: подтверждено, старый файл (git show a790dd3^) и текущий C:\work\dancelab\tools\voice_probe\Program.cs: тип прежний internal static class Program (старый:22, новый:22), все оставшиеся члены без изменений имён, сигнатур и доступности: Main (старый:39, новый:32), PrintHelp, ListDevices, SynthesizeFixtures, SynthesizeNewFixtures, CheckFixtures, RecognizeFile, ListenMicrophone, OnLevel, DefaultModelPath, FindRoot, OpenLog, Line, вложенный private sealed class ManifestEntry (старый:206-213, новый:199-206), поля WriteLock, _log, LevelClock. Из типа ушли только перенесённые члены (_pendingText, _pendingConfidence, _pendingCommand, OnHeard, OnCommand, FlushPending, ReadWavPcm16kMono, Transliterate, TransliterateLetter), плюс осталось необновлённое объявление StateLock (см. пункт 6).

3: подтверждено, отчёт .pm/out/c3/_mc_s51-voice.txt: "unmatched removed: 23", в разделе выведены все 23 строки; каждой найдена пара в новых файлах с точностью до переименований: Transliterate -> PhraseTransliterator.Transliterate (новый Program.cs:177, 233), ReadWavPcm16kMono -> WavReader.ReadWavPcm16kMono (Program.cs:283, 335), OnHeard/OnCommand/FlushPending -> print.OnHeard/print.OnCommand/print.FlushPending (Program.cs:347-348, 351, 375-376, 383) с добавленными строками создания буфера var print = new PendingPrintBuffer(Line); (Program.cs:346, 374), lock (StateLock) -> lock (_stateLock) (PendingPrintBuffer.cs:30, 40, 53), private static -> public instance (PendingPrintBuffer.cs:27, 38, 48; WavReader.cs:14; PhraseTransliterator.cs:11), Line( -> _line( (PendingPrintBuffer.cs:71, 76), static поля -> instance поля (PendingPrintBuffer.cs:18-20). Итог: 23 из 23 совпали, строк с другой логикой: 0. Единственный косметический дефект: сбившийся отступ двух строк Program.cs:282-283 на логику не влияет.

4: подтверждено, по каждой паре та же логика:
- ReadWavPcm16kMono: старый:465-528 vs WavReader.cs:14-77, тела идентичны слово в слово (те же проверки RIFF/WAVE, fmt, выравнивание чанков, те же тексты ошибок), сменилась только доступность private->public.
- Transliterate / TransliterateLetter: старый:531-546 и 549-588 vs PhraseTransliterator.cs:11-26 и 29-68, идентичны, все 33 отображения таблицы в том же порядке.
- Буфер печати: OnHeard старый:399-408 vs PendingPrintBuffer.cs:27-36 (сначала FlushPending предыдущей фразы, затем запоминание под замком, тот же порядок); OnCommand старый:410-417 vs 38-45 (сначала запоминание под замком, затем FlushPending); FlushPending старый:420-450 vs 48-78 (чтение и обнуление под замком, те же строки вывода, Line заменён на делегат _line). Замок стал полем экземпляра _stateLock (PendingPrintBuffer.cs:16), печать через делегат из конструктора (PendingPrintBuffer.cs:15, 22-25).
- Остаток Program.cs: Main (старый:39-131 vs новый:32-124), PrintHelp, ListDevices, OnLevel, DefaultModelPath, FindRoot, OpenLog, Line идентичны; в SynthesizeFixtures/SynthesizeNewFixtures/CheckFixtures отличия только квалификаторы PhraseTransliterator/WavReader (новый:177, 233, 283); RecognizeFile и ListenMicrophone отличаются ровно заявленной заменой статических обработчиков на буфер (новый:346-351, 374-383).

5: подтверждено, три файла существуют в tests/DanceLab.View.Tests, сумма [Fact]+[Theory] = 16 (grep -c: PhraseTransliteratorTests 6, PendingPrintBufferTests 5, WavReaderTests 5, все Fact, Theory нет), размеры 41/69/131 <= 200. Окна и живого сенсора нет: ни WPF, ни VoiceListener в тестах не упоминаются, WAV собирается в памяти и пишется во временный файл (WavReaderTests.cs:105-144, удаление в finally). Тесты бьют по публичной поверхности (PhraseTransliterator.Transliterate, new PendingPrintBuffer(lines.Add) + OnHeard/OnCommand/FlushPending, WavReader.ReadWavPcm16kMono) и содержат содержательные проверки, включая негативные сценарии с текстами ошибок (WavReaderTests.cs:62, 79) и проверку порядка "Heard ждёт Command" (PendingPrintBufferTests.cs:16-43, 65-78).

7a: подтверждено, RecognizeFile: Program.cs:346-348 (new PendingPrintBuffer(Line), Heard += print.OnHeard, Command += print.OnCommand); ListenMicrophone: Program.cs:374-376, подписка Level += OnLevel сохранена (377).
7b: подтверждено, порядок прежний: OnHeard запоминает фразу (PendingPrintBuffer.cs:27-36), OnCommand печатает её сразу с секундами и действием (38-45), хвост печатается вызовом print.FlushPending() после listener.Stop() в обоих режимах (Program.cs:351, 383).
7c: подтверждено, grep "StateLock" по tools/, tests/, src/: единственное вхождение Program.cs:24 (объявление), ни одного чтения или lock по нему нигде не осталось.

8: подтверждено по условиям брифа ("готовые строки, сверять не нужно"), ветка main, коммит 2465b28 присутствует в истории (git log --oneline, первая строка). Сборку и тесты не запускал (запрещено брифом), числа прогонов приняты как готовые строки.

Неверно или неточно

6: неверно (частично), в Program.cs остался мёртвый член: private static readonly object StateLock = new object(); (Program.cs:24). После переноса буфера печати это поле нигде не читается (grep по tools/, tests/, src/ даёт только строку объявления), т.е. неиспользуемое поле осталось в исходном файле, что противоречит формулировке пункта. Остальное чисто: все 13 директив using используются (System.Collections.Generic через List/HashSet в SynthesizeNewFixtures и CheckFixtures, System.Linq через Any/Select, остальные проверены по вызовам), все остальные поля, методы и вложенный ManifestEntry достижимы из Main или рантайма.

Пропущено

Нет. Пункт 8 принят без перепрогона по прямому условию брифа; собственный прогон build/test не выполнялся (запрещено брифом). Вне чек-листа замечаний нет, кроме косметического отступа Program.cs:282-283, отражённого в пункте 3.

## Отчёт критика, партия 73, часть sj1

Проверка завершена. Все данные собраны: старый файл (283 строки), дифф коммита, текущее состояние файлов в main (коммитов после 5f1b8f6, трогающих эти файлы, нет, поэтому дифф совпадает с рабочим деревом), скрипт-сверка удалённых строк, размеры и читатели.

Отчёт по брифу crit-73sj1 (коммит 5f1b8f6, tools/capture_report):

Подтверждено

1: подтверждено. Числа (node C:/work/dancelab/.pm/locfile.cjs): report.ts 95, parse.ts 28, metrics.ts 12, anatomy.ts 106, format.ts 40, metrics.test.ts 23, anatomy.test.ts 66, format.test.ts 50. Все не больше 200; в коридор 80-180 попадают report (95) и anatomy (106), мелкие модули ниже коридора, что для осколков допустимо (верхний предел соблюдён). Все заявленные в брифе числа совпали точно.

2: подтверждено. Старые экспорты: Joint 7-14, Frame 15-21, Header 22-27, parse 29-35, Report 80-98, isMissing 100-101, analyze 103-230, format 235-272 (старый файл). Текущий report.ts экспортирует те же 8: parse (стр. 12), типы Frame/Header/Joint (13), isMissing (14), format (15), Report (17-35, тело без изменений), analyze (37, сигнатура (header: Header, frames: Frame[]): Report прежняя). Сигнатуры parse (parse.ts:24), isMissing (anatomy.ts:6), format (format.ts:5) слово в слово. Скрытые члены (mean, std, dist, f1, f2, BONES, SHOULDERS, WRISTS) остались вне поверхности report.ts.

3: подтверждено. Скрипт-сверка по диффу `git show 5f1b8f6 -- tools/capture_report/report.ts`: удалено 185 строк (176 непустых, 9 пустых); все 176 непустых строк нашли пару в новых файлах (parse.ts, metrics.ts, anatomy.ts, format.ts, report.ts), несовпавших 0. Переименований идентификаторов нет: единственное текстовое отличие при переносе, добавление слова export у переносимых членов (mean, std, dist, f1, f2, BONES, SHOULDERS, WRISTS). Строк с иной логикой нет.

4: подтверждено по всем парам. parse.ts:2-30 против старого 7-35: идентично. metrics.ts:4 mean (старый 37), 5-9 std (38-42), 11-13 dist (76-78), 15-16 f1/f2 (232-233): идентично. anatomy.ts: isMissing 6 (старый 100-101), BONES/SHOULDERS/WRISTS 8-38 (старые 44-74) идентичны; boneLengths 40-52 равен старому куску analyze 125-134 плюс return; shoulderSignChanges 54-70 равен старому 153-166 плюс return; armRepeatability 72-116 равен старому 168-209 плюс return; порядок вычислений и условия внутри сохранены. format.ts:5-42 равен старому 235-272. report.ts: analyze сохранил dt/durationS/hostS (39-42), people/byJoint/шум (45-57), состояния (60-70), плоскость (72-75), возврат (80-98); вызовы вставлены на тех же позициях (58 после шума, 77-78 после плоскости); CLI-блок 101-110 равен старому 274-283.

5: подтверждено. Файлы существуют; тестов: metrics 4, anatomy 8, format 4, сумма 16 (grep -c "^test("); окно (timeout/only) не используется ни в одном вызове (0 вхождений); размеры 23/66/50, все не больше 200. Тесты импортируют поверхность (metrics.test.ts:4 из './metrics.ts', anatomy.test.ts:3-4 из './anatomy.ts' и './parse.ts', format.test.ts:3-4 из './format.ts' и './report.ts'), копий кода в тестах нет; проверки содержательные (числовые равенства, assert.match по реальному выводу format), пустых нет.

6: подтверждено. В report.ts все импорты используются: readFileSync 107, mean 74/88/94, std 56/74/88, armRepeatability 78, boneLengths 58, isMissing 49, shoulderSignChanges 77, format 109, parse 107, типы Frame/Header/Joint в analyze 37 и byJoint 46. Все 17 полей Report заполняются в возврате 81-97; неиспользуемых методов и полей нет.

7: подтверждено все четыре подпункта. Перепоручение: report.ts:12-14 (parse, Frame/Header/Joint из './parse.ts', isMissing из './anatomy.ts'), report.ts:15 (format); читатели не менялись: arms.ts:4 `import { parse, type Frame, type Joint } from './report.ts'`, report.test.ts:3 `import { analyze, format, parse } from './report.ts'`. Четвёртый модуль parse.ts существует (28 строк), добавлен сверх трёх, как заявлено. package.json: в коммите изменена только строка test (добавлены metrics.test.ts, anatomy.test.ts, format.test.ts в конец), коммитов после 5f1b8f6 для package.json нет. Переводы строки: git ls-files --eol по всей папке tools/capture_report даёт i/lf w/lf для всех .ts, включая новые.

Неверно или неточно

Не найдено. Единственная оговорка: проверка форматирования prettier в п.7 не повторялась мной (прогон запрещён брифом), принята по прогону ведущего; LF подтверждён независимо.

Пропущено

Пункт 8 не сверял: бриф прямо помечает его «готовые строки, сверять не нужно». Полный прогон (dotnet build, npm run check) не выполнял по запрету брифа; все проверки выполнены чтением, git-чтением и скриптом-сверкой строк. Других пропусков нет.
