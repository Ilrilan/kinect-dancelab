# Критик, партия 67: второй контур задач дробления файлов окна и задачи-поправки

Смысл проверки: правило размеров владельца (T111f8) применён к коротким файлам окна (CursorMetrics (sd3), PlayerSession (sd4), GameStyle (sd5), PauseCameraScreens (sd6)), к клиенту советчика (sd1), к фичам истории и медиа (sd7, sd8), к драйверам проверок (sd9) и к первым шагам цепочек большого полотна (GhostCanvas (ea1), SceneCanvas (ea4)); отдельно проверена задача-поправка T111f8sf (снята мёртвая память, найденная партиями 65 и 66, возвращён порядок метки времени кадра Nuitrack). Каждую задачу проверял свой критик: восемь пунктов для задач дробления (размеры, поверхность исходного типа, перенос по отчёту ведущего о несовпавших строках, логика по парам методов, новые тесты, мёртвый код, прогон основной ветки, особый пункт задачи) и семь пунктов для sf. Для ea1 и ea4 пункт размеров к исходному файлу не применялся: это первые шаги цепочек, остаток файла заявлен.

Как проверяли: только чтение кода и отчётов, поиск по ASCII-шаблонам, счётчик строк кода ведущего; сборку и тесты критики не запускали. Прогон ведущего в основной ветке после слияния (8c9cd0d): сборка 0 ошибок и 0 предупреждений, Core 924, View 1133, Capture 93, Voice 23, отказов 0; полный прогон с окном 132 по шести наборам: отказов 0, строк переходов 184, расхождений с базелью 0. Расход критиков: 3,82 млн токенов, 203 вызова (от 0,08 до 0,92 млн на задачу).

Разбор различий ведущего (24.12.2026): замечаний к переносу кода нет, все одиннадцать задач приняты. Найденное критиками и снятое задачей T111f8sg5: sd6, в PauseCameraScreens.cs осталась мёртвая директива using System.Windows.Media после выноса дерева экранов; sd9, в Regression/Drivers.cs после выноса помощников осталось 20 мёртвых директив using и псевдоним DuoSlotButtons; sd1, заголовочные комментарии помощников тестов и комментарий AdvisorHttpTests.cs устарели после переноса помощников в тесты (задача T111f8sg1). Отмечено для следующего разбора архитектуры, поведение прежнее: sd1, внутренние поля процесса (process, externalProcess, stopping) общие у фасада AdvisorClient и AdvisorServer. Эквивалентные перестановки, найденные критиками: sd3, счётчик честных пар (`HonestPairs++`) заменён подсчётом флагов с тем же итогом, присваивание `RawLagP90Deg` стало возвратом из помощника (при пустом списке ноль, как раньше); sd8, из MediaFeature.cs ушли три директивы using, мёртвые ещё до задачи; sd6, метод `TurnPage` (void с возвратом) стал `pager.TryTurn` с логическим результатом, условие присутствия индикатора стало параметром на местах вызова, порядок применения шрифтов сместился внутри того же построения рядов. Неточность в отчёте исполнителя ea1 (и в сообщении коммита ведущего 4ea9e06, куда число попало из отчёта): указан 31 новый тест, по файлам их 30 (в GhostPoseSolverTests 7 фактов, а не 8). Урок ведущему: число фактов в сообщение коммита брать подсчётом атрибутов по файлам, а не из отчёта исполнителя. Неточность брифа: пункт 8 для sd1 был написан до слияния T111f8sg1 и называл прежнее расположение помощников; критик проверил по текущему состоянию.

## Отчёт критика, партия 67, часть sd3

Все данные собраны. Отчёт по пунктам брифа.

Подтверждено:

1: подтверждено, `node C:/work/dancelab/.pm/locfile.cjs`: CursorMetrics.cs 132, CursorFrameSample.cs 34, CursorRayGeometry.cs 38, CursorCalmSpeed.cs 38, CursorHonestPairs.cs 40, CursorRawLag.cs 51, CursorPercentile.cs 21; тесты: FrameSample 42, RayGeometry 63, CalmSpeed 80, HonestPairs 90, RawLag 84, Percentile 40. Все не больше 200.

2: подтверждено, публичная поверхность прежняя: 7 констант с теми же именами и значениями (CursorMetrics.cs:26-44 против старых строк 84-102), конструктор `CursorMetrics(IReadOnlyList<CursorFrameSample>)` (CursorMetrics.cs:47), 8 свойств CalmCount…RawLagP90Deg (CursorMetrics.cs:173-196), LogLine() (CursorMetrics.cs:201); CursorFrameSample переехал как internal readonly struct с теми же 9 свойствами и Pointing (CursorFrameSample.cs:13-61 против старых 15-63). Private-хелперы стали internal-членами новых типов, это и есть задача.

3: подтверждено, отчёт `_mc_s28-cursormetrics.txt`: несовпавших удалённых строк 27. 25 из 27 совпадают с точностью до переименования вызываемого члена (AzimuthDeg/ElevationDeg/AngleBetweenDeg/WrapDegrees → CursorRayGeometry.*, MeanSpeedsDegPerSec → CursorCalmSpeed.*, Percentile → CursorPercentile.*, MeanWindowHalfSec/RawLagSpeedDegPerSec/PairMaxGapSec → CursorMetrics.*) и private → internal у 6 сигнатур хелперов (CursorRayGeometry.cs:14,24,33,47; CursorCalmSpeed.cs:15; CursorPercentile.cs:13). Оставшиеся 2 строки структурные, семантика та же: `HonestPairs++` заменён подсчётом флагов (CursorHonestPairs.cs:41 ставит honest[i]=true, счёт в CursorMetrics.cs:83-91) и `RawLagP90Deg = Percentile(lags, 0.90);` стал `return CursorPercentile.Percentile(lags, 0.90);` (CursorRawLag.cs:61, при пустом списке Percentile даёт 0.0, CursorPercentile.cs:15-18). Строк с отличающейся логикой: 0.

4: подтверждено, по парам «та же логика»:
- выборка кадра: тело структуры слово в слово (старые 17-63 против CursorFrameSample.cs:15-61);
- геометрия луча: 4 метода идентичны, порог 1e-9 и проверка Length < 0.5 на месте (старые 335-365, 432-436 против CursorRayGeometry.cs:14-51);
- скорость при покое: идентично, окно через CursorMetrics.MeanWindowHalfSec (старые 370-405 против CursorCalmSpeed.cs:15-50);
- честные пары: все 4 условия в том же порядке, включая `i < 2 || !frames[i - 2].Pointing || frames[i - 2].Hand != prev.Hand` (старые 139-167, 409-412 против CursorHonestPairs.cs:16-52);
- задержка по сырому курсору: идентично, включая NaN-проверку четырёх углов и формулу скорости sqrt(dAz^2 + dEl^2)/gap (старые 247-288 против CursorRawLag.cs:20-61);
- перцентиль: идентично (старые 416-429 против CursorPercentile.cs:13-26);
- остаток: блоки (а),(в),(г) совпадают слово в слово с префиксами типов (CursorMetrics.cs:56-162 против старых 113-238), (б) через Mark с эквивалентным подсчётом, (д) делегирован, LogLine идентична (CursorMetrics.cs:201-212 против старых 320-331).

5: подтверждено, 6 файлов существуют, Fact+Theory = 3+6+3+5+5+5 = 27, Theory = 0 (grep по файлам); grep на GameWindow|NativeWindow|new Thread|.Start(, пусто (NO_WINDOW_THREAD); тесты зовут поверхность новых типов (CursorCalmSpeed.MeanSpeedsDegPerSec, CursorHonestPairs.Mark, CursorRawLag.P90Deg, CursorRayGeometry.*, CursorPercentile.Percentile, конструктор и свойства CursorFrameSample), копий алгоритмов в тестах нет; размеры в п.1.

6: подтверждено, в CursorMetrics.cs мёртвого кода нет: все 3 using заняты (Math/double, List, CultureInfo), все 7 констант используются (CalmSpeed на стр. 67, MoveSpeed 72, StepOverDeg 111, SpreadWindowHalfSec 136; MeanWindowHalfSec, PairMaxGapSec, RawLagSpeedDegPerSec используются в CursorCalmSpeed.cs:21,25, CursorHonestPairs.cs:26, CursorRawLag.cs:31,48, grep подтвердил ровно 4 файла), все 8 свойств присваиваются в конструкторе и читаются в LogLine, приватных хелперов не осталось (CursorInside переехал в CursorHonestPairs.cs:49-52 и используется на стр. 36).

7: подтверждено как готовые строки ведущего (сам не прогонял, по брифу сверка не требуется): Core 924, Capture 93, Voice 23, View 1133, отказов 0 (24.12.2026, после слияния); сборка 0 ошибок, 0 предупреждений; полный прогон с окном 132 по шести наборам: отказов 0, строк переходов 184, расхождений с базелью 0.

Неверно или неточно: нет.

Пропущено: нет.

Полный прогон: сборка и тесты по брифу не запускались (запрет), приведены готовые строки ведущего из п.7, отказов 0 везде, 27 фактов новых тестов в счёте атрибутов подтверждены grep'ом.

## Отчёт критика, партия 67, часть sd4

Проверка завершена, бюджет не исчерпан (8 вызовов). Отчёт.

Подтверждено:

1: подтверждено, строк кода: PlayerSession.cs 154, FaceAngleReader.cs 84, FaceAngleReaderTests.cs 133 (node .pm/locfile.cjs по трём файлам); все не больше 200.
2: подтверждено: публичная поверхность прежняя, сравнил старый (git show c06db93^) и текущий файл построчно: Key, Source, FaceBodyId, TrackerId, Version, LastError, Elapsed, SkeletonFps, Create, CreateReplay, Start, Latest, TryGetUser, Dispose, internal-конструктор и internal static TryReadFaceAngles с теми же именами и сигнатурами (старый:38-195, новый:37-190); вложенных типов нет в обоих.
3: подтверждено: отчёт ведущего C:/work/dancelab/.pm/out/c3/_mc_s29-playersession.txt, строка 9: «unmatched removed: 0», раздел «removed lines with no matching added line» пуст; все 72 удалённые строки кода имеют пары среди добавленных (до переименований). Логических расхождений в переносе нет; единственная новая строка логики в PlayerSession.cs, строка 192: `return FaceAngleReader.TryReadFaceAngles(frame, out yawDeg, out pitchDeg, faceBodyId);`, делегат вместо вынесенного тела.
4: подтверждено: пара «чтение углов лица»: старый PlayerSession.cs:195-284 (TryReadFaceAngles, TryReadFaceBodyId, TryReadAngle) против FaceAngleReader.cs:24-113 тела совпадают построчно, порядок условий и вычислений тот же (null-кадр, сцена, ветка faceBodyId, faceTracked, чтение углов с обнулением при отказе); данные, которые читатель берёт (SkeletonFrame.Scene.Other, Users.Count), не переносились, в задаче не менялись (в списке изменённых файлов только 4 файла). Пара «фабрика и насос»: Create старый:105-117 против нового:104-116, CreateReplay старый:127-132 против нового:126-131, Start старый:134-138 против нового:133-137, OnSkeleton старый:286-304 против нового:195-213, всё идентично; в OnSkeleton вызов TryReadFaceAngles идёт через делегат с теми же аргументами и out-параметрами.
5: подтверждено: FaceAngleReaderTests.cs существует, [Fact] ровно 8 (строки 61, 69, 77, 96, 105, 114, 128, 147), [Theory] нет, сумма 8; окна, потоков интерфейса и их создания в файле нет (только SkeletonFrame, TrackedUser, SceneInfo, Dictionary, Assert); 133 строки кода; все вызовы идут к FaceAngleReader.TryReadFaceAngles (строки 64, 72, 80-160), код читателя в тестах не скопирован.
6: подтверждено: в PlayerSession.cs мёртвого кода нет: все 9 using заняты (System: Func/TimeSpan/IDisposable/Exception; Collections.Generic: IReadOnlyDictionary:152; Diagnostics: Stopwatch:24; IO: Path:130; Capture: IPoseSource/SkeletonFrame/StreamStats; Kinect: KinectPoseSource:76,114; Nuitrack: NuitrackPoseSource:109; Core.Reconstruction: MultiUserReconstructor/ReconstructedPose/LimbLengths; View: ReplayPoseSource/Topology); ставший лишним using System.Globalization удалён вместе с переехавшим кодом (в старом:4 был, в новом нет); все поля и методы файла имеют использование (sync, pose, lastError:87, version:85, clock:89,136, reconstructor:44,156,200,204, latest:147,209, skeleton:97,210, faceValid:163,211, faceYaw/facePitch:165,211, faceBodyId:73,163,211).
7: подтверждено по готовым строкам ведущего (без прогона, как предписано брифом): Core 924, Capture 93, Voice 23, View 1133, отказов 0, 24.12.2026 после слияния; сборка 0 ошибок и 0 предупреждений; полный прогон с окном 132 по шести наборам: отказов 0, строк переходов 184, расхождений с базелью 0.
8: подтверждено: делегат на месте, PlayerSession.cs:190-193, сигнатура прежняя включая default `int? faceBodyId = null`; читатели не правились: в списке изменённых файлов задачи их нет, grep находит обращения только в tests/DanceLab.View.Tests/PlayerSessionFaceAnglesTests.cs (строки 55-119) и PlayerSessionFaceTests.cs (строки 71-175) через PlayerSession.TryReadFaceAngles и в самом OnSkeleton (PlayerSession.cs:211).

Неверно или неточно:

Нет.

Пропущено:

Нет. Сборку и тесты не запускал (запрет брифа), пункт 7 принят по готовым строкам ведущего без сверки.

Файлы: C:\work\dancelab\tools\player_trial\PlayerSession.cs, C:\work\dancelab\tools\player_trial\FaceAngleReader.cs, C:\work\dancelab\tests\DanceLab.View.Tests\FaceAngleReaderTests.cs, C:\work\dancelab\.pm\out\c3\_mc_s29-playersession.txt.

## Отчёт критика, партия 67, часть sd5

Все пункты проверены. Отчёт.

Подтверждено:

1: подтверждено, locfile (.pm/locfile.cjs): tools/player_trial/GameStyle.cs 87 строк кода, tools/player_trial/GameButtons.cs 150, tests/DanceLab.View.Tests/GameButtonsTests.cs 99; все не больше 200 (исходник до задачи был 209).
2: подтверждено, поверхность прежняя: Radius и 15 цветов с теми же значениями (старый файл строки 16-32, новый GameStyle.cs 18-34), Solid(Color) (старый 35, новый 37), StageBrush() (43/45), MakePlate() (57/59), MakeText(string, double, Brush, bool = false) (69/71), пять членов кнопок с теми же сигнатурами (86/88, 133/94, 178/100, 225/106, 253/112). Вложенных типов нет ни там, ни там.
3: подтверждено, по отчёту ведущего (.pm/out/c3/_mc_s30-gamestyle.txt, "unmatched removed: 17") все 17 несовпавших удалённых строк найдены в GameButtons.cs с точностью до одного систематического переименования: Solid(X) стало GameStyle.Solid(GameStyle.X). Пары: строки 13-29 отчёта против GameButtons.cs 22 и 115, 27 и 120, 28 и 121, 39 и 132, 40, 44 и 136, 70, 75, 85, 89, 185, 188. Итого 17 из 17 совпали с точностью до переименования (Solid и имена цветов получили квалификатор GameStyle), строк с отличающейся логикой: 0.
4: подтверждено, по каждой паре та же логика, тот же порядок вычислений и условий: MakeRoundButton (старый 86-130 против GameButtons.cs 16-60), MakePrimaryButton (133-175 против 63-105), MakeSecondaryButton (178-222 против 108-152), MakeSegmentButton (225-250 против 155-180), SetSegmentSelected (253-260 против 183-190); палитра и примитивы в GameStyle.cs без изменений (Solid 37-42, StageBrush 45-56, MakePlate 59-68, MakeText 71-85). Единственное отличие тел: квалификатор GameStyle. в обращениях к перенесённым членам.
5: подтверждено, тест существует, grep: [Fact] 6, [Theory] 0, итого ровно 6; окна нет: только StaRunner.Run, grep по "Window(" в файле пуст, StaRunner.cs (tests/DanceLab.View.Tests/StaRunner.cs:11-35) это готовый помощник без оконных тестов, поток STA без создания Window/Application; 99 строк кода; тесты обращаются к поверхности GameButtons (фабрики, SetSegmentSelected) и делегатам GameStyle (GameButtonsTests.cs 117-121), код фабрик в тестах не копируется.
6: подтверждено, мёртвого кода нет: все три using используются (System.Windows: Point/Thickness/CornerRadius/FontWeights на GameStyle.cs 49-50, 65-66, 81; Controls: Border/TextBlock/Button; Media: Color/SolidColorBrush/Brush/RadialGradientBrush), лишний using System.Windows.Input из старого файла удалён; каждый из 16 членов палитры и все методы имеют использование вне объявления (grep по tools/player_trial: StageCenter и StageEdge по 2 вхождения, определение плюс StageBrush.cs:47... точнее GameStyle.cs:47; AccentHover 2: GameStyle.cs:33 и GameButtons.cs:85; остальные от 4 и выше).
7: приведено (готовые строки, сверять не требовалось): Core 924, Capture 93, Voice 23, View 1133, отказов 0 (24.12.2026, после слияния всех задач партии); сборка 0 ошибок и 0 предупреждений; полный прогон с окном 132 по шести наборам: отказов 0, строк переходов 184, расхождений с базелью 0.
8: подтверждено, пять членов кнопок в GameStyle.cs (88-91, 94-97, 100-103, 106-109, 112-115) делегируют в GameButtons с прежними именами и сигнатурами, совпадающими со старым файлом (86, 133, 178, 225, 253); тела новые (одна строка return/вызов), что и заявлено задачей дробления.

Неверно или неточно: нет.

Пропущено: нет.

Замечание вне чек-листа (одной строкой): отчёт исполнителя (knowledge/status/reports/T111f8sd5-game-style.md) называет числа своей копии (Core 922, View 948), они отличаются от прогонов ведущего после слияния всех задач партии (Core 924, View 1133), противоречия в этом нет.

Полный прогон: не запускался, брифом запрещено (сборку и тесты не запускать); проверка выполнена чтением файлов, git show f65d114^ и счётчиком .pm/locfile.cjs.

Остановился, дальше не проверяю.

## Отчёт критика, партия 67, часть sd6

Проверка завершена. Отчёт по брифу crit-sd6.

Подтверждено: пункты 1, 2, 3, 4, 5, 7, 8.

1: подтверждено. `node .pm/locfile.cjs`: PauseCameraScreens.cs 196, PauseScreensView.cs 109, PauseCameraPager.cs 30, PauseCameraPagerTests.cs 61, PauseScreensViewTests.cs 105. Лимит 200 выдержан всеми пятью файлами.

2: подтверждено. Публичная поверхность совпадает: 8 событий (старый файл 28-45 = новый 28-45 дословно), 8 свойств CameraRoot, ViewsRoot, CameraOpen, ViewsOpen, CornerButton, IndicatorVisible, RingForwardElement, ArrowForwardElement (старый 116-140 = новый 86-110, те же имена, типы и доступ), конструктор (старый 142 = новый 112), 13 публичных методов и свойства Page: Attach, Layout, SetState, Open, Close, CloseViewsToCamera, PagesCount, TurnPage, Page, SetPageIndicator, OpenViews, OpenSecondRow, OpenMainRow (старый 189-391 = новый 128-307). Вложенных типов и публичных констант нет ни в старом, ни в новом (MenuDimColor был private, старый:24).

3: подтверждено. Все 93 несовпавшие удалённые строки из отчёта ведущего (.pm/out/c3/_mc_s31-pausecamerascreens.txt, строки 15-107) нашли пару в новых файлах: 93 из 93 совпадают с точностью до переименований. Переименования: private к internal (члены PauseScreensView), camelCase к PascalCase (cameraMenu к CameraMenu, cameraBand к CameraBand и т.д.), cameraX к view.CameraX, cameraPage к pager.Page, cameraPaged к pager.Paged, SetPageIndicator к SetIndicator, локальные width/height к windowWidth/windowHeight, 5 вызовов UpdatePauseIndicatorPresence() к view.UpdateIndicatorPresence(CameraOpen, pager.Page, PagesCount()). Мест, где расстановка отличается (поведение то же), три: TurnPage, старый 330-341 (void с return) стал pager.TryTurn c bool, PauseCameraPager.cs:30-40 плюс PauseCameraScreens.cs:252-259; условие присутствия индикатора из тела UpdatePauseIndicatorPresence (старый 309-319) стало параметром cameraVisible на местах вызова (PauseScreensView.cs:159-169, аргумент CameraOpen это то же выражение, новый:93); ApplyDirectionFonts сместился с «до блока rowsBuilt» (старый 426) на «после блока» внутри ApplySizes (PauseScreensView.cs:148), финальное состояние то же: RebuildPauseCameraRows сам применяет те же шрифты (старый 301 = новый 239).

4: подтверждено, по всем трём парам «та же логика». Дерево экранов: PauseScreensView.cs:75-103 повторяет старый конструктор 154-185 (те же Border, BuildPauseScreenHost, Tag «pause-camera»/«pause-views», порядок детей), SizeHosts 116-128 = старый 436-445, LayoutIndicator 133-140 = старый 452-456, SetIndicator 174-179 = старый 350-355. Состояние листания: pager.Page/Paged = cameraPage/cameraPaged, формула страниц PauseCameraPager.cs:25 = старый 325, TryTurn = старый 332-338, ResetToFirst = старый:232, UpdatePaged = старый:289. Сам PauseCameraScreens: тела SetState, Open, Close, CloseViewsToCamera, RebuildPauseCameraRows, RebuildPauseViewsRow, OpenViews, OpenSecondRow, OpenMainRow, PickPauseMainCamera сохранены дословно, отличия только в обращениях к view./pager. (детали в п. 3).

5: подтверждено. Файлы существуют; grep -c: Fact 8 (PauseCameraPagerTests) и 5 (PauseScreensViewTests), Theory 0, ровно 13; размеры 61 и 105 (см. п. 1). Окна игры нет: PauseCameraPagerTests чистый без WPF; PauseScreensViewTests строит дерево через существующий помощник StaRunner (StaRunner.cs:16-28, комментарий «Окно не создаётся и не показывается»), тот же безоконный паттерн, что в прежних PauseCameraScreensTests. Оговорка: STA-поток при этом создаётся (StaRunner.cs:16-27), это штатный паттерн проекта, а не поток интерфейса приложения. Тесты обращаются к поверхности новых типов (pager.PagesCount/TryTurn/Page/Paged/UpdatePaged/ResetToFirst; view.CameraMenu, ViewsMenu, CameraDim, ViewsDim, AttachTo, CameraHost, ViewsHost, SizeHosts, SetIndicator, PageIndicatorCamera, PageIndicatorViews, RingForwardElement, ArrowForwardElement), копии кода типа в тестах нет.

7: подтверждено (готовые строки). knowledge/status/STATUS.md:55, запись 24.12, 18:26: Core 924, View 1133 (было 996), Capture 93, Voice 23, отказов 0; сборка 0 ошибок и 0 предупреждений; полный прогон с окном (прогон 132, шесть наборов): отказов 0, строк переходов 184, расхождений с базелью 0; там же указано, что этот прогон покрывает T111f8sd3-sd6, слитые раньше без прогона с окном.

8: подтверждено. Старый:142 и новый:112 идентичны: `public PauseCameraScreens(Action hidePauseMenu, Action restorePauseMenu, Action updatePill)`, имена и порядок прежние.

Неверно или неточно:

6: неверно, частично. В текущем PauseCameraScreens.cs осталась мёртвая директива using System.Windows.Media (PauseCameraScreens.cs:14): grep по ASCII-шаблонам SolidColorBrush, ColorConverter, FontFamily, Brush, Colors., Color даёт 0 вхождений в файле; в старом файле типы использовались (старый:156 и 172, SolidColorBrush/ColorConverter), после выноса дерева в PauseScreensView директива ничего не делает. Остальные using живы: System (Action, новый:50-52, 112), Collections.Generic (List:65, IReadOnlyList:149), System.Windows (Visibility:93, 96), Controls (Button:82, Panel:86, 128), Core.Gestures (CameraRowsBuilder:221, 239; PauseBandLayout:228, 323). Неиспользуемых полей и методов нет. На поведение и сборку (0 предупреждений) директива не влияет.

Пропущено: нет.

Полный прогон: dotnet build / dotnet test не запускались, запрет брифа; приведены готовые строки ведущего (STATUS.md:55). Свои команды: locfile.cjs (числа в п. 1), grep -c Fact/Theory, grep по Media-типам.

## Отчёт критика, партия 67, часть ea1

Все проверки завершены. Итоговый отчёт.

## Подтверждено

1: подтверждено. locfile.cjs: GhostVec 41, GhostLengths 42, GhostPoseSolver 176, GhostSkin 77, GhostUserAnchor 58; тесты: GhostVecTests 57, GhostLengthsTests 33, GhostPoseSolverTests 75, GhostSkinTests 54, GhostUserAnchorTests 105; все не больше 200. GhostCanvas.cs 595, для него лимит 200 не применяется (пункт 8).

2: подтверждено. Публичные и internal члены GhostCanvas совпадают с 4ea9e06^ по именам, сигнатурам и доступности: CameraYawRad, ShowLabels, ShowFloor, ShowDirectionArrow, ScalePxPerM, FloorScreenY, ReferenceOpacity, UserAtReferenceRoot, UserAnchorResetSec, HeadShiftXM/YM, SetLengths, SetReference, SetUser, SetFrame, SetStaticView, ReferencePoseHeightM, ReferencePoseWidthM, SetGroundShift, ResetFrame, ReferenceBounds, ReferenceRootX/Y, ComputeGroundShift (public static), AnchorUtcNow, UserAnchor, RootOf, DisplayRoot, UserBounds (C:\work\dancelab\tools\player_trial\GhostCanvas.cs:60-471, 614-636). Прежние private вложенные типы SideSkin/GhostSkin/GhostJoints частью публичной поверхности не были, вынесены. UserAnchorResetSec и AnchorUtcNow стали делегирующими свойствами, значения по умолчанию (0.5 и UtcNow-часы) переехали в GhostUserAnchor.cs:23,30, поведение то же.

3: подтверждено. Все 43 удалённые строки из раздела «removed lines with no matching added line» нашли пару. 40 строк совпадают с точностью до переименований: Fade -> GhostSkin.Fade (GhostSkin.cs:115), DeviationColor -> GhostSkin.DeviationColor (GhostSkin.cs:122), RotateY -> GhostVec.RotateY (GhostVec.cs:52), CapBrimForwardFrac и StageFrontOffsetRad -> GhostPoseSolver.* (GhostPoseSolver.cs:53,56), ReferenceColor/UserBaseColor/ErrorColor/ReferenceSkin/UserSkin -> GhostSkin.* (GhostSkin.cs:16-47), поле userAnchor -> экземпляр GhostUserAnchor (GhostCanvas.cs:150, GhostUserAnchor.cs:17,37-67), AnchorUtcNow() -> UtcNow() (GhostUserAnchor.cs:39), private -> internal у перенесённых деклараций. 3 строки отчёт пометил тривиальными дублями, пары и для них на месте (userAnchor = frame: GhostUserAnchor.cs:50,55; var brush = Fade: GhostCanvas.cs:663,753). Логика не отличается ни в одной строке: перечень расхождений пуст.

4: подтверждено, все шесть пар «та же логика», порядок вычислений и условия 1:1: GhostVec + RotateY (старый 59-103, 1332-1338 против GhostVec.cs:6-57), GhostLengths (старый 10-56 против GhostLengths.cs:4-49), RootOf/Solve/PoseSize/ComputeGroundShift (старый 939-945, 1019-1067, 502-578, 766-796 против GhostPoseSolver.cs:60-66, 74-122, 131-207, 215-245; в PoseSize поля заменены параметрами, тело то же), палитры/DeviationColor/Fade (старый 127-136, 158-227, 1326-1354 против GhostSkin.cs:16-47, 115-135; все значения цветов и порогов те же), Observe/Reset/DisplayRoot/DrawnFrame (старый 403-425, 592-593, 951-955, 962-977 против GhostUserAnchor.cs:37-99), остаток холста SetUser/ResetFrame/OnRender (старый 399-429, 588-594, 798-847 против GhostCanvas.cs:194-205, 291-296, 473-522; порядок отрисовки не изменился).

5: подтверждено. Файлы существуют; grep по [Fact]: 6+3+7+6+8 = ровно 30, [Theory] 0; окон и потоков интерфейса нет (в пяти файлах только GhostUserAnchor с подставными часами, GhostVec, GhostLengths, CanonicalFrame/CanonicalTrack, Color); размеры 57/33/75/54/105 не больше 200; тесты зовут поверхность новых типов, а не копии кода: GhostPoseSolver.RootOf/Solve/PoseSize/ComputeGroundShift (GhostPoseSolverTests.cs:26-91), GhostSkin.ReferenceSkin/UserSkin/UserBaseColor/DeviationColor/Fade (GhostSkinTests.cs:18-62), GhostUserAnchor Observe/Reset/Anchor/ResetSec/DisplayRoot/DrawnFrame (GhostUserAnchorTests.cs:29-121), GhostVec и GhostLengths аналогично.

6: подтверждено. В GhostCanvas.cs все 5 using заняты (System для Func<DateTime> :153, System.Windows, System.Windows.Media, DanceLab.Core.Canonical, DanceLab.View для SceneFollower :163); все поля имеют обращения; все приватные методы вызываются внутри файла (ReferencePoseSize :228/257/267, BoundsOf :305/316, ReferenceRootPoint :448/458, DrawnUserFrame :315/514/633, Solve :339/437/655, UpdateCameraTarget :247/326/425/486, остальные в DrawGhost/OnRender). Обёртки не мёртвые: RootOf зовёт MainWindow.Duo.cs:352, ComputeGroundShift зовёт Features/RecordCardFeature.cs:481, DisplayRoot зовут GhostCanvasRootTests.cs:98,167, AnchorUtcNow и UserAnchor зовёт GhostCanvasAnchorResetTests.cs:16, UserBounds зовут три файла тестов.

7: подтверждено. Строка Core из C:\work\dancelab\.pm\out\c3\_main_test.out (24.12.2026 20:31, после слияния): «Passed!  - Failed:     0, Passed:   924, Skipped:     0, Total:   924 - DanceLab.Core.Tests.dll (net48)»; там же Capture 93, View 1133, Voice 23, везде Failed: 0. C:\work\dancelab\.pm\out\c3\_main_build.out: «Build succeeded. 0 Warning(s) 0 Error(s)», build exit 0.

8: подтверждено. GhostCanvas.cs 595 строк кода (locfile.cjs). Девять обёрток с прежними сигнатурами, тело каждой один вызов (или пара get/set): RootOf :614-617, ComputeGroundShift :468-471, DisplayRoot :623-626, AnchorUtcNow :153-157, UserAnchor :160, UserAnchorResetSec :114-118, Solve :639-642, ReferencePoseSize :278-281, DrawnUserFrame :633-636.

## Неверно или неточно

- Отчёт исполнителя C:\work\dancelab\knowledge\status\reports\T111f8ea1-ghost-canvas.md:48,52: заявлено «75 (8 фактов)» для GhostPoseSolverTests и «рост ровно на 31 новый факт»; фактически в файле 7 [Fact] (grep), сумма новых фактов 30, не 31. На код не влияет, требование чек-листа «ровно 30» сходится.

## Пропущено

- Пункт 7, часть «полный прогон с окном 132 по шести наборам: отказов 0, строк переходов 184, расхождений с базелью 0»: лог этого прогона не искал и не сверял, бриф прямо говорит «сверять не нужно»; подтверждены только строка Core и сборка. Сборку и тесты сам по запрету брифа не запускал.

Полный прогон: dotnet build/test не запускались (запрет брифа); выполнены node .pm/locfile.cjs по 11 файлам (числа в п.1), grep [Fact]/[Theory] (30 фактов, 0 Theory), grep внешних вызовов обёрток (все живы), чтение логов ведущего _main_test.out/_main_build.out (0 отказов, 0 предупреждений, exit 0).

## Отчёт критика, партия 67, часть ea4

Отчёт по брифу crit-ea4 (SceneCanvas.cs, коммит 52072e2, main).

Подтверждено: 1, 2, 3, 4, 5, 6, 7, 8.

1. Подтверждено. Прогон `node C:/work/dancelab/.pm/locfile.cjs`: SceneCanvas.cs 403 (по пункту 8 не применяется, совпадает с заявленными 403), SkeletonBones.cs 149, AxonGeometry.cs 113, AxonLabelLayout.cs 129, SkeletonBonesTests.cs 125, AxonGeometryTests.cs 84, AxonLabelLayoutTests.cs 89. Все новые файлы и тесты не больше 200 строк кода.
2. Подтверждено. Публичная поверхность прежняя: оба конструктора (C:\work\dancelab\tools\player_trial\SceneCanvas.cs:73, 84), HintFontSize:60, LabelFontSize:65, TrackerId:71, SetAxonScene:96, RotateAxon:108, AxonViewYawDegrees:116, AxonViewPitchDegrees:122, AxonSummary:129, AxonDrawBounds:139, AxonLabelsClearOfDrawing:150, SetFloor:156, SetUsers:163, protected OnRender:169, OnKeyDown:367, OnMouseLeftButtonDown:396, OnMouseMove:410, OnMouseLeftButtonUp:424; класс по-прежнему internal sealed. Вынесены только приватные члены; DrawUser остался приватной обёрткой с той же сигнатурой (SceneCanvas.cs:521-522).
3. Подтверждено. Все 37 несовпавших удалённых строк из C:\work\dancelab\.pm\out\c3\_mc_s33-scenecanvas.txt нашли пару в новых файлах, ни одна не теряет логику. Переименования: Freeze переведён в AxonGeometry.Freeze (7 строк, например SceneCanvas.cs:24 и AxonGeometry.cs:36); AxonFigureBounds в AxonGeometry.FigureBounds с новым параметром Pen? gridPen (AxonGeometry.cs:45, 55); тело AxonLabelsClearOfDrawing в AxonLabelLayout.ClearOfDrawing с gridPen (AxonLabelLayout.cs:123, 129); RescaleAxonShapes в AxonGeometry.Rescale, центр холста ушёл в аргументы вызова w/2, h/2 (AxonGeometry.cs:92 против старых строк 520-521); PlaceAxonLabels в AxonLabelLayout.Place с параметрами w, h, measure, gridPen (AxonLabelLayout.cs:20-21); вызов MakeText(shapes[i].Text, LabelFontSize, LabelBrush) стал measure(shapes[i].Text), то же выражение ушло в лямбду на месте вызова (SceneCanvas.cs:248); GridPen стал параметром gridPen (6 строк); SegmentIntersectsRect получил префикс AxonGeometry. (AxonLabelLayout.cs:101, 145); Text стал drawText через делегат, на месте вызова передан метод Text (SkeletonBones.cs:177, SceneCanvas.cs:524); private стал internal у перенесённых деклараций (8 строк); комментарий «ставит PlaceAxonLabels» стал «ставит Place» (AxonLabelLayout.cs:152). Строк с другой логикой: 0.
4. Подтверждено, по всем четырём парам та же логика. Скелет: Gold, PersonColors, 16 групп имён и 15 BonePairs совпадают значение в значение (SkeletonBones.cs:22-68 против старых 29-75); тело Draw совпадает со старым DrawUser построчно, порядок вычислений тот же (SkeletonBones.cs:96-179 против старых 830-920), словарь суставов вынесен в ValidJoints без изменения условия (SkeletonBones.cs:71-83 против старых 831-838). Геометрия: AxonShapeKind, AxonShape, Freeze, FigureBounds, Rescale, ScalePoint, SegmentIntersectsRect, SegmentsIntersect совпадают построчно (AxonGeometry.cs:12-146); FitToCanvas повторяет блок масштаба старого BuildAxonShapes: формула scale и условие Math.Abs(scale - 1.0) > 1e-9 те же (AxonGeometry.cs:88-90 против старых 354-356), центр w/2, h/2 при w,h равных ActualWidth/ActualHeight на месте вызова (SceneCanvas.cs:239-240, 247 против старых 520-521). Раскладка: Place, ChooseLabelRect, LabelRectScore, ClearOfDrawing совпадают построчно, включая неиспользуемую переменную diff, которая была и осталась (AxonLabelLayout.cs:64 против старой 587). Остаток: OnRender, DrawAxon, DrawFront, DrawTop, CollectAxonShapes, обработчики ввода, MakeText/Caption/Text совпадают построчно (SceneCanvas.cs:169-200, 207-224, 255-363, 367-439, 442-519, 527-542); порядок в BuildAxonShapes сохранён: FitToCanvas до Place (SceneCanvas.cs:247-248 против старых 358, 361).
5. Подтверждено. Файлы существуют; Fact: 8 + 6 + 5 = 19, Theory: 0 (подсчёт grep по всем трём файлам). Окна нет: во всех тестах только StaRunner.Run, а C:\work\dancelab\tests\DanceLab.View.Tests\StaRunner.cs:13-29 создаёт обычный поток со STA, без Window, Application и Dispatcher. Размеры 125/84/89, в пределах 200. Тесты обращаются к поверхности новых типов (SkeletonBones.Draw: SkeletonBonesTests.cs:31; AxonGeometry.SegmentsIntersect, SegmentIntersectsRect, FigureBounds, FitToCanvas, ScalePoint, Freeze: AxonGeometryTests.cs:29-91; AxonLabelLayout.ClearOfDrawing, Place: AxonLabelLayoutTests.cs:36-96), копий логики в тестах нет.
6. Подтверждено. В SceneCanvas.cs все 9 using заняты (например System.Globalization через CultureInfo:304, System.Windows.Input через KeyEventArgs:367); все поля читаются (Background:173, FloorPen:463, CaptionPillBrush:535, axonScreen:132 и 294, floorYm:445 и 464 и т.д.); все методы вызываются или публичные; следов перенесённых членов (Gold, PersonColors, BonePairs, группы имён, AxonFigureBounds, локальный Freeze<T>) в файле не осталось, перья Axon* объявлены один раз (SceneCanvas.cs:226-228).
7. Подтверждено как приведённые строки ведущего, по условию пункта не перепроверялись: Core 924, Capture 93, Voice 23, View 1133, отказов 0 (24.12.2026, после слияния); сборка 0 ошибок и 0 предупреждений; полный прогон с окном 132 по шести наборам: отказов 0, строк переходов 184, расхождений с базелью 0.
8. Подтверждено. ValidJoints внутри SkeletonBones есть (SkeletonBones.cs:71-83, вызов:97); AxonGeometry.FitToCanvas содержит 9 строк из хвоста BuildAxonShapes, условие пересчёта масштаба и центр холста те же (AxonGeometry.cs:85-94 против старых 352-359 и 520-521); переименование в комментарии подтверждено (AxonLabelLayout.cs:152 против старой 227); SceneCanvas.cs 403 строк кода, пункт 1 к нему не применялся.

Неверно или неточно: нет.

Пропущено: нет. Сборка и тесты не запускались (запрещены брифом), старый файл сверен по дампу git show 52072e2^, временный дамп удалён. Полный прогон не выполнялся; строки прогона ведущего приведены в пункте 7. Проверки выполнены за 16 вызовов инструментов. Останавливаюсь.

## Отчёт критика, партия 67, часть sd7

Проверка завершена. Отчёт по брифу `C:\work\dancelab\.pm\briefs\crit-sd7.md`.

Подтверждено:

1: подтверждено. Прогон `node C:/work/dancelab/.pm/locfile.cjs` по десяти файлам, строк кода: HistoryFeature.cs 195, IHistoryView.cs 13, IHistoryHost.cs 26, IHistoryActions.cs 11, HistoryCatalogInfo.cs 41, DanceRefCatalog.cs 48, NextUpAdvisor.cs 158, HistoryCatalogInfoTests.cs 71, DanceRefCatalogTests.cs 60, NextUpAdvisorTests.cs 112. Все не больше 200.

2: подтверждено. Поверхность HistoryFeature прежняя: конструктор с пятью параметрами (HistoryFeature.cs:43), поля history, historyOwner, demoHistory, danceRefs, advisorEverOpened, advisorLast (75, 79, 84, 88, 91, 94), вложенный AdvisorAskOutcome (98), все 19 методов с теми же именами, сигнатурами и доступностью (116-346), включая DanceRefCardTitle, FindDanceRef, AdvisorFailNote как static. Три интерфейса переехали без изменений: IHistoryView (IHistoryView.cs:13-24 против старых строк 24-35), IHistoryHost (IHistoryHost.cs:14-51 против старых 40-77, 17 членов в том же порядке), IHistoryActions (IHistoryActions.cs:10-27 против старых 82-99).

3: подтверждено. Все 22 несовпавшие удалённые строки имеют пары в новых файлах, логика не отличается ни в одной. Совпадения с точностью до переименований: danceRefsSource -> source (DanceRefCatalog.cs:17, 45), danceRefs -> items (DanceRefCatalog.cs:25, 44, 52, 57), host.Catalog -> параметр catalog (DanceRefCatalog.cs:25, 31, 45), DanceRefCardTitle -> HistoryCatalogInfo.CardTitle (DanceRefCatalog.cs:41), host.Opts.Seq -> параметр seq (HistoryCatalogInfo.cs:33), demoHistory/advisorEverOpened/history/danceRefs/FindDanceRef/advisorLast -> обращения через feature. (NextUpAdvisor.cs:117, 122, 138, 142, 168, 183, 195, 208), снятие `!` у danceRefs в трёх строках NextUpAdvisor.cs:53, 56, 66 (параметр стал non-nullable, вызывающий по-прежнему передаёт danceRefs из HistoryFeature.cs:277). Структурно изменённые строки: CatalogHistoryFields свёрнут в пересылку `=> HistoryCatalogInfo.Fields(host.Opts.Seq, Card.TitleEntry(host.Opts.Seq), ...)` (HistoryFeature.cs:206), хвост OnPreGameScreenShown переехал в NextUpAdvisor.OnPreGameScreen (HistoryFeature.cs:320, NextUpAdvisor.cs:87-96), EnsureDanceRefs свёрнут в `danceRefs = danceRefCatalog.Ensure(host.Catalog)` (HistoryFeature.cs:285), одинокий `return;` присутствует в тех же позициях guard (NextUpAdvisor.cs:119, 128, 133, 174, 190, 203). Ни в одной логика не изменилась.

4: подтверждено по всем пяти парам. Fields и CardTitle: тела идентичны старым CatalogHistoryFields и DanceRefCardTitle построчно, включая ветку разбора seq и Regex (HistoryCatalogInfo.cs:18-56 против старых 293-323, 443-448). Ensure и Find: guard по ReferenceEquals, порядок построения DanceRef (те же 8 аргументов, длительность `entry.Stats?.DurationSec ?? 0.0`), присваивание items/source и поиск по Seq идентичны (DanceRefCatalog.cs:23-66 против старых 416-439, 451-467). NextUpAdvisor: RefreshRecommendations, AdvisorDebug, OnPreGameScreen, AdvisorOnSectionShown, AdvisorOpenAndAsk, AdvisorAskAsync, AdvisorFailNote построчно те же, порядок вычислений и условия совпадают (NextUpAdvisor.cs:51-224 против старых 392-637); порядок в OnPreGameScreenShown сохранён: сначала три проверки сцен/проверки (HistoryFeature.cs:304-318), затем маршрут советчика. Интерфейсы: идентичны (см. пункт 2). Остаток фичи: HistoryPath, EnsureHistory, TrackDurationSec, DeleteHistoryFile, оба AppendAttempt, AppendAttemptsForAll, AppendAttemptCore идентичны старым (HistoryFeature.cs:116-269 против старых 204-386).

5: подтверждено. Три файла существуют; grep счётчик `[Fact]`/`[Theory]`: 7 + 6 + 7 = ровно 20. Окна и потоков интерфейса нет: только заглушки StubHistoryView, StubHistoryHost, StubHistorySceneSetupActions, StubHistorySceneCheckActions, StubHistoryCard (NextUpAdvisorTests.cs:30-33), временный каталог вместо данных (NextUpAdvisorTests.cs:28). Размеры 71/60/112 (пункт 1). Тесты зовут поверхность: HistoryCatalogInfo.Fields/CardTitle (HistoryCatalogInfoTests.cs:26, 97), DanceRefCatalog.Ensure/Find (DanceRefCatalogTests.cs:26, 43, 68, 78, 85), NextUpAdvisor.AdvisorFailNote/RefreshRecommendations/AdvisorOnSectionShown/AdvisorOpenAndAsk/AdvisorDebug (NextUpAdvisorTests.cs:69-154); скопированной логики нет.

6: подтверждено. Все 7 директив using в HistoryFeature.cs нужны: System (Func, 35), System.Collections.Generic (List, 88), System.IO (Path, File, 117, 153), System.Threading.Tasks (Task, 340), DanceLab.Core.Canonical (TrialScore, 219; тип в src/DanceLab.Core/Canonical/TrialScore.cs:7), DanceLab.Core.Flow (PreGameScreen, 302; src/DanceLab.Core/Flow/Screens.cs:18), DanceLab.Core.Profiles (TrialAttempt, RecordEntry, DanceRef, UiMode; все в src/DanceLab.Core/Profiles). Убранные using переехали к использовителям: Regex в HistoryCatalogInfo.cs:6 (вызов :40), Dispatcher в NextUpAdvisor.cs:10 (:74-80). Неиспользуемых полей и методов нет: все поля читаются или пишутся (host, view, sceneSetup, sceneCheck, cardFactory, danceRefCatalog, advisorFlow, Card), внешние вызовы методов подтверждены grep: MainWindow.Advisor.cs:27-45, MainWindow.Journal.cs:205-215, MainWindow.cs:914-919, AttemptRestart.cs:233, AttemptPlayback.cs:408, RecordCardFeature.cs:266-288, ProfilesFeature.cs:121-127, PreviewFlow.cs:141-145, AttemptFeature.cs:104, тесты HistoryFeatureTests.cs:463-465, 550-551; остальные методы зовутся внутри фичи (AppendAttemptCore из AppendAttempt, EnsureDanceRefs из RefreshRecommendations, AdvisorAskAsync из AdvisorOpenAndAsk).

7: подтверждено (по условию пункта строки готовые, сверка не требовалась). Строка Core: Core 924. Сырая строка в выводе ведущего `.pm/out/ea1_test.out:33` от 24.12.2026 19:39: "Passed! - Failed: 0, Passed: 922, Skipped: 2, Total: 924 ... DanceLab.Core.Tests.dll (net48)", что совпадает с Core 924 и отказов 0. Остальные числа (Capture 93, Voice 23, View 1133, сборка 0/0, полный прогон с окном 132: отказов 0, строк переходов 184, расхождений 0) приведены как заданы.

8: подтверждено. NextUpAdvisor получает фичу в конструкторе и хранит (NextUpAdvisor.cs:24, 39-44). Обращения к прежним полям на тех же местах и в том же порядке: feature.demoHistory в том же guard (117 против старой строки 532), feature.advisorEverOpened = true до Advisor.Open() (122-123 против старых 537-538), feature.history и feature.danceRefs! в BuildUserPrompt (138 против старой 553), feature.FindDanceRef в цикле имён (142 против старой 557), feature.advisorLast в четырёх тех же исходах AdvisorAskAsync (168, 183, 195, 208 против старых 581, 596, 608, 621) с теми же значениями полей.

Неверно или неточно: нет.

Пропущено: нет. Сборку и тесты не запускал (запрет брифа, пункт 7 принят как готовые строки ведущего).

Полный прогон: dotnet build / dotnet test не запускались по запрету брифа; выполнены locfile и grep-проверки, все пройдены.

Останов: дальше не ищу и не перепроверяю.

## Отчёт критика, партия 67, часть sd8

Все проверки завершены. Итоговый отчёт.

## Отчёт критика, партия 67, sd8: дробление MediaFeature.cs (7eb3a02)

Подтверждено

1: подтверждено, `node .pm/locfile.cjs`, строк кода: MediaFeature.cs 104, PreviewFlow.cs 108, SpeedSoundController.cs 182, MediaFiles.cs 56, MediaView.cs 10, MediaHost.cs 49, MediaActions.cs 16, PreviewFlowTests.cs 122, SpeedSoundControllerTests.cs 82, MediaFilesTests.cs 89. Каждый файл не больше 200.

2: подтверждено, поверхность прежняя, слово в слово: конструктор (старый 145-147 → MediaFeature.cs:36-38), все 9 явных реализаций IMediaActions (старый 161-177 → MediaFeature.cs:50-66), все internal-члены с теми же именами, сигнатурами и доступностью, включая static SpeedStepDir (старый 580 → MediaFeature.cs:160). Три интерфейса были и в старом файле на уровне namespace (не вложенные): IMediaView старый 22-30 → MediaView.cs:6-14, IMediaHost старый 32-84 → MediaHost.cs:11-63, IMediaActions старый 86-117 → MediaActions.cs:8-39, члены идентичны. Новых и удалённых членов нет.

3: подтверждено, по отчёту ведущего (C:/work/dancelab/.pm/out/c3/_mc_s35-mediafeature.txt:15-23): удалено 361 строка кода, не совпали 3, все три тривиальные. Совпадают 358 из 361. Три несовпавшие строки, using System.Windows.Media, using System.Windows.Threading, using DanceLab.Core.Play; пары в новых файлах им не нужны: типы, которыми пользовался старый код, живут в PlayerTrial (IAttemptActions.cs, IHistoryActions.cs, ILoginActions.cs, RecordCardFeature.cs, GameChrome.cs, Program.cs с class Options, все namespace PlayerTrial) или DanceLab.Core.Profiles (src/DanceLab.Core/Profiles/TrialAttempt.cs, TrialHistory.cs), а System.Windows.Media и System.Windows.Threading не употребляются ни в одном из 7 новых файлов (grep по файлам пуст). Все три using были мёртвыми уже в старом файле. Строк, где логика отличается: 0 (тела сверены построчно, см. п. 4).

4: подтверждено, по каждой паре та же логика, тела совпадают слово в слово: StartPreview старый 264-268 → PreviewFlow.cs:51-55; StopPreviewByButton 277-280 → PreviewFlow.cs:61-64; EndPreview 291-320 → PreviewFlow.cs:72-101 (порядок тот же: PreviewEnded, строки истории, пауза с охраной носителя, второй вид, второй носитель, хвост часов, UpdatePlayButton, оверлеи, PreGame, экран конца); WritePreviewRows 330-348 → PreviewFlow.cs:108-126; WritePreviewRow 356-386 → PreviewFlow.cs:131-161; ApplySpeedSound 399-471 → SpeedSoundController.cs:48-120 (константы 3.0 и 5 переехали с теми же значениями, старый 124-125 → SpeedSoundController.cs:20-21); RemoveSpeedSound 479-497 → SpeedSoundController.cs:125-143; TrackSpeedSound 512-554 → SpeedSoundController.cs:155-197; SpeedSoundStep 562-573 → SpeedSoundController.cs:202-213; SpeedStepDir 580 → SpeedSoundController.cs:217; SpeedSoundName 588-597 → SpeedSoundController.cs:222-231; UpdateSoundStatusLine 605-625 → SpeedSoundController.cs:236-256; FindVideo 630-654 → MediaFiles.cs:22-46; FindMusic 662-672 → MediaFiles.cs:51-61; MusicFromCatalog 680-690 → MediaFiles.cs:66-76; остаток фичи: ApplyVideoLayout 185-210 → MediaFeature.cs:74-99, EnsureMusicOpenedAsync 222-251 → MediaFeature.cs:108-137, Pos 696 → MediaFeature.cs:174, Dur 702-704 → MediaFeature.cs:177-179. Расхождения: только пустые строки между методами, логики не касаются.

5: подтверждено, три файла существуют, атрибутов Fact и Theory в сумме ровно 15 (grep: 5+5+5). Размеры 122/82/89, не больше 200. Окна игры нет: MediaFilesTests без WPF вообще (MediaFilesTests.cs:38-43); PreviewFlowTests и SpeedSoundControllerTests выполняют сущность в одном STA-потоке StaRunner (StaRunner.cs:16-29: голый поток ApartmentState.STA, без окна и без диспетчера), SetupWpf создаёт только MediaElement, TextBlock, Grid (MediaFeatureTests.cs:79-88). Тесты обращаются к поверхности новых типов: конструируют реальные PreviewFlow (PreviewFlowTests.cs:56), SpeedSoundController (SpeedSoundControllerTests.cs:26), MediaFiles (MediaFilesTests.cs:41) и зовут их методы; заглушки реализуют интерфейсы IMediaView и IMediaHost (MediaFeatureTests.cs:23, 35), копии кода сущностей в тестах нет.

6: подтверждено, в MediaFeature.cs нет неиспользуемых usings (все пять, строки 9-13, употребляются: Func 36-38, CultureInfo 174 и 177-179, Task 108, Visibility 82-98, MediaElement/TextBlock/Grid 25 и 36 и 74-99), неиспользуемых полей нет (host, cardFactory, media, preview, speed, files, Card, все читаются). Оговорка: обёртка WritePreviewRow (MediaFeature.cs:149) внешних вызовов не имеет, но и в старом файле метод не имел внешних вызовов (git grep 7eb3a02^: единственные обращения, вызовы изнутри WritePreviewRows, старый 341 и 347, и комментарий в HistoryCatalogInfo.cs:17); член сохранён ради неизменной поверхности (п. 2), мёртвым кодом от дробления это не стало.

7: подтверждено, готовые строки из knowledge/status/STATUS.md (записи 24.12, 18:26 и 18:36 мск, строки 54-55): строка Core: «Core 924, Capture 93, View 1133, Voice 23, отказов 0»; сборка 0 ошибок и 0 предупреждений; полный прогон с окном 132 по шести наборам: отказов 0, строк переходов 184, расхождений с базелью 0.

Неверно или неточно

Нет.

Пропущено

Нет. Сборку и тесты не запускал по запрету брифа; прогоны п. 7 взяты готовыми строками из STATUS.md, как бриф и предписывает. Временная копия старого файла создана вне репозитория (C:/Users/ilril/AppData/Local/Temp/sd8_old_MediaFeature.cs), репозиторий не менялся.

Остановился, дальнейших проверок не веду.

## Отчёт критика, партия 67, часть sd9

Проверка завершена, все пункты закрыты. Отчёт.

Подтверждено:

1: подтверждено. `node .pm/locfile.cjs`: Drivers.cs 76, VoiceFixtures 46, RepoPaths 18, ControlSearch 113, PollWait 21, DemoPose 19, PngSnapshot 27, KeyInput 41; тесты: VoiceFixturesTests 102, RepoPathsTests 47, ControlSearchTests 120, PollWaitTests 35, DemoPoseTests 61, PngSnapshotTests 79. Все не больше 200 строк кода.

2: подтверждено. Все 18 членов старого MainWindow сохранены в `C:/work/dancelab/tools/player_trial/Regression/Drivers.cs` (строки 44-149): имена, параметры, типы возврата и доступность те же. Единственное отличие: у WaitFor убран модификатор `async` (Drivers.cs:141, старый файл строка 308), сигнатура (имя, параметры, `Task<bool>`) прежняя, поведение то же.

3: подтверждено. Все 14 несовпавших строк из `_mc_s36-drivers.txt` имеют пары в новых файлах, 14 из 14 совпадают с точностью до переименований. Переименования: `RepoPath(x)` → `RepoPaths.Resolve(repoRoot, x)` (VoiceFixtures.cs:40,52; RepoPaths.cs:14,16); `RepoRoot()` → параметр repoRoot (RepoPaths.cs:16); `WaitFor` → `PollWait.Until` (PollWait.cs:13); `SendKey` → `KeyInput.Send(window, key)` (KeyInput.cs:17); `this` → `window` (KeyInput.cs:19,23,35); `SavePng` → `PngSnapshot.Save(content, full)` (PngSnapshot.cs:16), cast `(FrameworkElement)Content` перенесён в обёртку Drivers.cs:125; `ButtonContentText` private → internal в ControlSearch.cs:47. Строк с другой логикой нет.

4: подтверждено, по каждой паре та же логика. ReadPcm16 слово в слово (VoiceFixtures.cs:16-33 против старых 41-58); FindPath та же логика, замена RepoPath на RepoPaths.Resolve (VoiceFixtures.cs:40-56); все шесть поисков в ControlSearch слово в слово: FindButtonByText 22-41, ButtonContentText 49-55, FindTextBox 59-80, CountCardTitles 86-102, FindTextBlockByText 108-127, FindCardByTitle 133-140; Until слово в слово (PollWait.cs:15-26); WithHeadShift слово в слово (DemoPose.cs:15-23); Save та же логика (PngSnapshot.cs:18-31, cast уехал в обёртку); Send та же логика с this → window (KeyInput.cs:19-51); GestureAimAt, GesturePointAt, DriveGestures, DriveDuoHead, HoldTicks слово в слово (Drivers.cs:68-121 против старых 156-220).

5: подтверждено. Файлы существуют; сумма Fact и Theory ровно 24 (6+7+3+3+3+2, grep). В шести новых тестовых файлах нет MainWindow, new Window, Dispatcher, Application.Current, .Show (grep нашёл такие совпадения только в других, более старых файлах тестов); безоконные проверки идут через StaRunner (StaRunner.cs:11-34: STA-поток, окно не создаётся и не показывается). Тесты зовут поверхность новых типов: ControlSearch 7 вызовов, DemoPose 4, PngSnapshot 3, PollWait 3, RepoPaths 3, VoiceFixtures 6 (grep по `Тип.Член`), копий производственных тел в тестах нет.

7: подтверждено как готовые строки ведущего (без перепроверки по брифу): Core 924, Capture 93, Voice 23, View 1133, отказов 0 (24.12.2026, после слияния); сборка 0 ошибок и 0 предупреждений; полный прогон с окном 132 по шести наборам: отказов 0, строк переходов 184, расхождений с базелью 0.

Неверно или неточно:

6: неверно в части using. В текущем Drivers.cs остались мёртвые директивы: 20 неиспользуемых using (строки 10, 11, 12, 13, 14, 15, 19, 21, 22, 23, 24, 25, 26, 27, 29, 30, 32, 33, 34, 35: System.Collections.Generic, System.Globalization, System.IO, System.Linq, System.Text.RegularExpressions, System.Text.Json, System.Windows.Documents, System.Windows.Media, System.Windows.Media.Imaging, System.Windows.Media.Media3D, System.Windows.Threading, DanceLab.Capture, DanceLab.Core.Canonical, DanceLab.Core.Flow, DanceLab.Core.Play, DanceLab.Core.Profiles, DanceLab.Core.Scene, DanceLab.Core.Settings, DanceLab.View, DanceLab.Voice) и неиспользуемый alias DuoSlotButtons (строка 36, упомянут только в самом объявлении). Grep по ASCII-токенам показывает, что файл реально использует только System, System.Threading.Tasks, System.Windows, System.Windows.Controls, System.Windows.Input, DanceLab.Core.Reconstruction и DanceLab.Core.Gestures (GestureDemo объявлен в src/DanceLab.Core/Gestures/GestureDemo.cs:16). По полям и методам претензий нет: полей в файле нет, у всех 18 членов есть внешние вызовы (grep: FindButtonByText 165 вхождений, DriveGestures 107, WaitFor 94, SendKey 48, GesturePointAt 38 и т.д.).

Пропущено: нет, проверены все 7 пунктов.

Полный прогон: сборка и тесты не запускались (запрет брифа, строки ведущего приведены как готовые); выполнены чтение файлов, git show a856cf6^ (только чтение), node .pm/locfile.cjs по 14 файлам, grep-проверки фактов, оконности, вызовов и using. Сверка 24 фактов: 24/24 сходятся.

## Отчёт критика, партия 67, часть sd1

Все проверки выполнены. Итоговый отчёт.

Подтверждено: 1, 2, 3, 4, 5, 6, 7, 8

1: подтверждено, node .pm/locfile.cjs: AdvisorClient 187, AdvisorServer 186, AdvisorHttp 106, AdvisorStatusChannel 51, AdvisorUnloadTimer 41, AdvisorProcessUtil 65, AdvisorStatus 10, AdvisorAnswer 15; тесты: AdvisorClientTests 50, AdvisorHttpTests 72, AdvisorServerTests 64, AdvisorStatusChannelTests 69, AdvisorUnloadTimerTests 42, AdvisorProcessUtilTests 41; помощники AdvisorHttpStubHandler 48, AdvisorHttpTestFactory 11 (уже в tests/DanceLab.View.Tests). Все не больше 200.

2: подтверждено, публичная поверхность AdvisorClient прежняя, сигнатуры и доступность совпадают: ctor(string, Action<string>) старый 93 / новый AdvisorClient.cs:47; Installed 110/61; event Action? StatusChanged 113/64; Status 116/71; Open 122/77; Close 154/109; StopNow 171/126; AskAsync 189/144; Dispose 238/193; класс internal sealed : IDisposable там и там; AdvisorStatus и AdvisorAnswer перенесены без изменений (AdvisorStatus.cs, AdvisorAnswer.cs = старый 16-49). Реализационное отличие, не поверхности: StatusChanged из события-поля стал свойством add/remove с делегированием в AdvisorStatusChannel (AdvisorClient.cs:64-68).

3: подтверждено, все 82 несовпавшие удалённые строки из отчёта ведущего найдены в новых файлах через механические переименования, ни одна не меняла логики. Переименования: Port/HealthUrl/CompletionsUrl → AdvisorHttp.Port/HealthUrl/CompletionsUrl, private → internal (AdvisorHttp.cs:24-26); SetStatus( → setStatus( в AdvisorServer (старый 266 → AdvisorServer.cs:59) и status.Set( в StopNowCore (старый 517 → AdvisorClient.cs:232); disposed → isDisposed() (старый 281 → AdvisorServer.cs:68); process/externalProcess/stopping → server.process/... (старый 143-146 → AdvisorClient.cs:98-101); SafeId/SafeExitCode/DisposeQuietly/TryKill/OnServerOutput → AdvisorProcessUtil.*, у TryKill добавлен параметр debugLog (старый 639 → AdvisorProcessUtil.cs:61); StartFlowAsync → StartAsync (старый 264 → AdvisorServer.cs:57); unloadTimer → timer и UnloadDelay → delay внутри AdvisorUnloadTimer (старый 570 → AdvisorUnloadTimer.cs:32); StopNowCore из тика → колбэк onUnload() (старый 590 → AdvisorUnloadTimer.cs:53); SendWarmupAsync из MarkReady → http.SendWarmup() (старый 411 → AdvisorHttp.cs:52). Строк с отличающейся логикой: 0.

4: подтверждено, по всем шести парам та же логика: StartAsync/SpawnServer/WaitForServerAsync/MarkForeignServer/OnProcessExited (AdvisorServer.cs:57-237) повторяют старый StartFlowAsync + MarkReady + OnProcessExited (264-405, 408-412, 485-497) по порядку проверок, блокировкам по общему sync, статусам и местам логов; AdvisorHttp.HealthOkAsync (107-121 = старый 464-478), PostChatAsync (77-104 = 434-461), SendWarmup/SendWarmupAsync (52-74 = 408-431) дословно; AdvisorStatusChannel.Set (38-70) = старый SetStatus (520-552) с тем же объектом блокировки; AdvisorUnloadTimer Start/Cancel/OnUnloadTimerTick (28-54) = старый 566-591; AdvisorProcessUtil OnServerOutput/SafeId/SafeExitCode/DisposeQuietly/TryKill (15-79) = старый 481-483, 598-658; фасад Open/Close/StopNow/AskAsync/Dispose/StopNowCore (AdvisorClient.cs:77-233) = старый 122-179, 189-255, 499-518 с заменой обращений на server./status./http./unloadTimer./AdvisorProcessUtil.

5: подтверждено, 6 тестовых файлов существуют; [Fact] по строкам: AdvisorClientTests 4 (22,31,42,52), AdvisorHttpTests 8 (22,28,34,40,48,62,70,82), AdvisorServerTests 4 (30,42,54,66), AdvisorStatusChannelTests 5 (18,29,42,55,73), AdvisorUnloadTimerTests 3 (17,28,39), AdvisorProcessUtilTests 5 (17,24,31,37,44), итого ровно 29, Theory нет; окна и потоков интерфейса нет (нет Window/Application/насоса сообщений; DispatcherTimer в тестах таймера не тикает, тик не проверяется, AdvisorUnloadTimerTests.cs:3-4); размеры по п.1; тесты вызывают поверхность новых типов (ctor, Open, StopNow, AskAsync, Status, StatusChanged, StartAsync, Set, Start/Cancel, SafeId и т.д.) и не копируют продакшн-код.

6: подтверждено, в новом AdvisorClient.cs мёртвого кода нет: все using задействованы (System.Diagnostics на 85/217, System.IO на 51-57, System.Threading.Tasks, System.Windows.Threading на 50), все поля и методы используются; прежние члены перенесены и там используются (HealthPollInterval/ReadyLimit, AdvisorServer.cs:24-25, Warmup-константы, AdvisorHttp.cs:27-29); grep по StartFlowAsync/StartUnloadTimer/CancelUnloadTimer находит только комментарии (AdvisorServer.cs:3,54,168; AdvisorUnloadTimer.cs:2).

7: подтверждено как готовые строки ведущего (сам не прогонял, по запрету брифа), Core 924, Capture 93, Voice 23, View 1133, отказов 0 (24.12.2026); сборка 0 ошибок 0 предупреждений; полный прогон с окном 132: отказов 0, строк переходов 184, расхождений 0. Те же числа в сообщении коммита a8b540f.

8: подтверждено, StartFlowAsync разрезан на StartAsync (AdvisorServer.cs:57), SpawnServer (109), WaitForServerAsync (169), MarkForeignServer (90); порядок прежний: setStatus(Loading) вне try (59, как старый 266), health 2с, MarkForeignServer, isDisposed||stopping, SpawnServer, null-проверка, WaitForServerAsync; общий catch в StartAsync (81-86) охватывает вызовы SpawnServer (73) и WaitForServerAsync (79), исключения из них попадают в setStatus(Failed) как раньше. Помощники: отклонение уже снято задачей sg1, в текущем main AdvisorHttpStubHandler.cs и AdvisorHttpTestFactory.cs лежат в tests/DanceLab.View.Tests (коммит bf14782, содержимое без изменений); grep по tools и tests показывает использование только тестами (AdvisorHttpTests.cs:44,53,66,74,78,86; AdvisorServerTests.cs:22) и внутри самих помощников, продакшн-код их не читает.

Неверно или неточно: пункт 8 неточно в формулировке брифа: «помощники лежат в рабочей папке tools/player_trial» устарело, коммит bf14782 (T111f8sg1) уже перенёс их в tests/DanceLab.View.Tests. Суть пункта подтверждена. Вне чек-листа: заголовочные комментарии помощников и AdvisorHttpTests.cs:5 всё ещё утверждают, что они живут в player_trial,, устаревший комментарий.

Пропущено: нет.

Полный прогон: не выполнялся (бриф запрещает сборку и тесты, ветка main только для чтения); строки ведущего приняты как данные: Core 924, Capture 93, Voice 23, View 1133, отказов 0; полный прогон с окном 132: отказов 0, переходов 184, расхождений 0.

Проверенные файлы: C:\work\dancelab\tools\player_trial\AdvisorClient.cs, C:\work\dancelab\tools\player_trial\AdvisorServer.cs, C:\work\dancelab\tools\player_trial\AdvisorHttp.cs, C:\work\dancelab\tools\player_trial\AdvisorStatusChannel.cs, C:\work\dancelab\tools\player_trial\AdvisorUnloadTimer.cs, C:\work\dancelab\tools\player_trial\AdvisorProcessUtil.cs, C:\work\dancelab\tools\player_trial\AdvisorStatus.cs, C:\work\dancelab\tools\player_trial\AdvisorAnswer.cs, C:\work\dancelab\tests\DanceLab.View.Tests\ (6 тестовых файлов и 2 помощника), старый файл C:\Users\ilril\AppData\Local\Temp\advisor_old_8c9cd0d.cs, отчёт ведущего C:\work\dancelab\.pm\out\c3\_mc_s25-advisorclient.txt.

Проверка окончена.

## Отчёт критика, партия 67, часть sf

Отчёт по брифу crit-sf.md (T111f8sf, коммит 95ab726):

Подтверждено: 1, 2, 3, 4, 5, 6.

- 1: подтверждено. В старом файле (95ab726^:src/DanceLab.Capture/SkeletonRecord.cs) UTF8Encoding встречается один раз, строка 21 (объявление Utf8NoBom), других использований типов пространства System.Text (Encoding, StringBuilder) нет; Utf8JsonWriter живёт в System.Text.Json (using строка 6 старого / строка 5 текущего). В текущем файле C:\work\dancelab\src\DanceLab.Capture\SkeletonRecord.cs using System.Text и поле Utf8NoBom отсутствуют.
- 2: подтверждено. Старый KinectPoseSource.cs: поле sensorId строка 20, единственная запись строка 32, чтений нет (SensorInfo в строках 37-41 получает параметр конструктора sensorId, не поле). Текущий C:\work\dancelab\src\DanceLab.Capture.Kinect\KinectPoseSource.cs: поле удалено, параметр sensorId остался (строка 29) и идёт в SensorInfo (строка 36).
- 3: подтверждено. Старый PoseReconstructor.cs: limbJoints создана строка 101, наполняется строками 105-107, чтений нет. Текущий C:\work\dancelab\src\DanceLab.Core\Reconstruction\PoseReconstructor.cs: limbJoints нет; using System.Collections.Generic (строка 2) нужен: Dictionary строки 22, 42, 94, 100, List строки 83, 110.
- 4: подтверждено. Старый ScreenNewtonSolver.cs: LambdaCeiling только объявление строка 25, в старом файле не читается (читается только LambdaFloor, строка 80). В текущем файле grep LambdaCeiling: 0 совпадений.
- 5: подтверждено. Версия 14421a0^: OnDepth host строка 302 до Marshal.Copy строка 304, OnColor host строка 316 до Marshal.Copy строка 318. Текущий C:\work\dancelab\src\DanceLab.Capture.Nuitrack\NuitrackPoseSource.cs: OnDepth host строка 216 до NuitrackFrames.ToImage строка 217, OnColor host строка 228 до ToImage строка 229; копирование внутри NuitrackFrames.cs, Marshal.Copy строки 35 и 42, то есть метка по-прежнему берётся до копирования. Порядок тот же.
- 6: подтверждено. git show --stat 95ab726: ровно 5 исходников (SkeletonRecord.cs, KinectPoseSource.cs, NuitrackPoseSource.cs, PoseReconstructor.cs, ScreenNewtonSolver.cs) плюс knowledge/status/reports/T111f8sf-cleanup.md.

Неверно или неточно: нет.

Пропущено: нет. Пункт 7 по брифу не проверяется, привожу готовую строку ведущего: Core 924, Capture 93, Voice 23, View 1133, отказов 0; сборка 0 ошибок и 0 предупреждений. Сборку и тесты не запускал согласно запрету брифа.

Полный прогон: не выполнялся (запрещён брифом); все выводы по чтению версий файлов 95ab726^ / 14421a0^ и рабочей ветки main.
