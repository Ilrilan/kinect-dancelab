# T111f8mw4:CarrierWindowHost и снятие закрытых пересылок (MainWindow.cs, шаг 4)

Дата: 2026-12-25
Копия: C:/work/dancelab-wt/mw4-host (ветка mw4-host)
Брифы: .pm/briefs/task-split-common.md, .pm/briefs/split/T111f8mw4.md

## Ход работы

- Прочитаны брифы. Исходный файл tools/player_trial/MainWindow.cs, фактические строки кода: 467.
- Grep нашёл 26 закрытых пересылок вида `private X имя => другой.Член;`: 23 из списка брифа
  (trackerBox и recordButton в списке брифа уже internal, их не трогаю), плюс duoSoloAsked
  (пересылка на статический Profiles, не подвид, в списке брифа нет) и floorYm (пересылка на
  фичу sceneFeature, в списке брифа нет). Обе оставляю.
- Отражения по именам пересылок нет (GetField/GetProperty: 0 вхождений).
- Читатели пересылок только в самом MainWindow.cs (RingArrowElement => ringArrow) и частях окна:
  Play (10 финальных имён в вызове UseAttemptElements), Card (SpeedValue), Views (ZoomValue),
  Media (soundValue в конструкторе MediaFeature), Scene3d (4 явных реализации ISceneView),
  Settings (PlayArea), Duo (3 разделителя в конструкторе DuoLayoutView). userHeading читателей
  не имеет вовсе. Все остальные вхождения (DuoLayoutView, GameChrome.Attempt, SceneFeature,
  RecordCardSpeed, SpeedSoundController, SettingsWindowChrome, ViewsFeature, MediaFeature,
  UserBodyDisplay, CatalogBrowseRegression, WindowChromeSetup, комментарии) это собственные
  одноимённые члены или комментарии чужих классов, не читатели.
- Члены, которых будет читать CarrierWindowHost, уже internal: media, media2, speedMedia,
  secondGhost, mediaOk, media2Ok, videoOk, speedFactor, uiMode, currentVideoFile,
  currentVideoFile2, viewCount, journal, mediaEndedCount, musicEnded, speedSoundOpened,
  speedMediaOpenedCount, speedMediaFailedCount, speedSoundFailMessage, speedSoundFile,
  speedSoundStep, paused, stage, game, preGame (CurrentScreen public), game.PauseCameraOpen,
  game.PauseViewsOpen, SetStatus, UpdatePlayButton, ClockSeconds. Требуют private -> internal:
  speedSoundFailedFile, speedSoundFailedStep, speedSoundRetries, musicEndSeconds,
  musicTailClock, pendingRestore, pendingResume, switchingCamera (MainWindow.cs), attempt
  (Play), ClosePauseCameraScreens, FinishPlayback, PauseScreensClosedByWindow (Play),
  ApplySpeedSound (Media), RestartDiag (Startup). MainWindow.Input.cs не трогается вовсе.
- План: новый Features/CarrierWindowHost.cs (44 члена явной реализации слово в слово с window.),
  снятие блока поверхности и 23 пересылок в MainWindow.cs, правки 8 частей окна,
  WindowChromeSetup.MakeCarrierEvents строит new CarrierEvents(new CarrierWindowHost(window)).
- Правки внесены: новый файл создан, класс окна теряет ICarrierEventsHost, блок поверхности
  (45 строк членов и док-комментарий) перенесён в CarrierWindowHost, 23 пересылки сняты,
  читатели переведены на подвиды, 14 членов открыты до internal с пометкой
  `// internal: CarrierWindowHost (T111f8mw4)` (8 в MainWindow.cs, 4 в Play, по 1 в Media
  и Startup); MainWindow.Input.cs не тронут. В MainWindow.cs удалены три блока комментариев,
  описывавшие только снятые пересылки (soundValue, дуальная карточка, userHeading), иначе они
  прицепились бы к чужим членам; комментарий шапки Scene3d.cs и строки о CarrierEvents в
  MainWindow.cs и WindowChromeSetup.cs обновлены по теме.
- Проверка остатка: dead_fwd2 по всем файлам tools/player_trial: 0 строк о снятых пересылках;
  grep по 23 именам в частях окна: только обновлённый комментарий Scene3d.cs; пометок unused
  в затронутых файлах нет; отражений по именам нет.
- Размеры (строк кода, до -> после): MainWindow.cs 467 -> 399; CarrierWindowHost.cs новый 59;
  WindowChromeSetup.cs 65; Play 154; Card 119; Views 85; Media 69; Scene3d 28; Settings 49;
  Duo 126; Startup 170. Все не длиннее 200.
- Самопроверка отступов pairs_norm по 10 изменённым файлам: wsonly 0 везде.

## Сделано

- Новый тип `internal sealed class CarrierWindowHost : ICarrierEventsHost` в
  `tools/player_trial/Features/CarrierWindowHost.cs` (59 строк кода): конструктор хранит окно,
  45 строк явной реализации перенесены из MainWindow.cs слово в слово с заменой обращения на
  `window.`, док-комментарий блока перенесён.
- MainWindow.cs: класс теряет `, ICarrierEventsHost`, блок поверхности снят, шапка-комментарий
  полей carrierEvents обновлена; WindowChromeSetup.MakeCarrierEvents строит
  `new CarrierEvents(new CarrierWindowHost(window))`.
- Снято 23 закрытые пересылки к подвидам, читатели переведены:

  | пересылка | читателей переведено | часть |
  |---|---|---|
  | sceneFront, sceneTop, sceneStats, sceneNoSensor | по 1 | MainWindow.Scene3d.cs (ISceneView) |
  | ringArrow | 1 | MainWindow.cs (RingArrowElement) |
  | speedValue | 1 | MainWindow.Card.cs (IRecordCardHost) |
  | soundValue | 1 | MainWindow.Media.cs (конструктор MediaFeature) |
  | zoomValue | 1 | MainWindow.Views.cs (IViewsHost) |
  | finalTitle, finalTotal, finalStats, finalSoloStack, finalDuoGrid, finalDuoNames, finalDuoTitles, finalDuoBigs, finalDuoStats, finalDuoDuration | по 1 (один вызов UseAttemptElements) | MainWindow.Play.cs |
  | duoDividerLayer, duoLeftDivider, duoRightDivider | по 1 (конструктор DuoLayoutView) | MainWindow.Duo.cs |
  | playArea | 1 | MainWindow.Settings.cs (ISettingsHost) |
  | userHeading | 0 (читателей нет) | пересылка снята |

- Блок поверхности окна: строки 835-882 (док-комментарий + 45 членов) уехали в
  CarrierWindowHost.cs; уехали все 45, имена членов прежние.
- private -> internal с пометкой `// internal: CarrierWindowHost (T111f8mw4)`, 14 членов:
  MainWindow.cs: speedSoundFailedFile, speedSoundFailedStep, speedSoundRetries,
  musicEndSeconds, musicTailClock, pendingRestore, pendingResume, switchingCamera;
  MainWindow.Play.cs: attempt, ClosePauseCameraScreens, FinishPlayback,
  PauseScreensClosedByWindow; MainWindow.Media.cs: ApplySpeedSound;
  MainWindow.Startup.cs: RestartDiag. MainWindow.Input.cs не тронут.
- Размеры (строк кода, до -> после): MainWindow.cs 467 -> 399 (цель 390-405),
  CarrierWindowHost.cs новый 59, WindowChromeSetup.cs 65, Play 154, Card 119, Views 85,
  Media 69, Scene3d 28, Settings 49, Duo 126, Startup 170: все не длиннее 200.
- Самопроверка отступов pairs_norm по 10 изменённым файлам: wsonly 0 везде.
- dead_fwd2 по всем файлам tools/player_trial: 0 строк о снятых пересылках; GetField/GetProperty
  по именам пересылок: 0 вхождений.
- Проверка копии `bash /c/work/dancelab/.pm/copy_check.sh mw4-host mw4`: build exit 0,
  test exit 0, четыре строки `Passed!`: Core 1085 (2 пропуска), Capture 93, Voice 22
  (1 пропуск), View 2466. Число тестов прежнее (новых фактов задача не требует).

## Неверно или неточно

- В списке брифа названы trackerBox и recordButton: они уже internal (читают WindowChromeSetup
  и регрессии), правило «internal и public не трогать» их исключает; закрытых пересылок
  к подвидам фактически 23, а не 25.
- Сняты также три блока комментариев, описывавших только снятые пересылки (soundValue в
  строках 126-128, дуальная карточка в 148, userHeading в 680-682), иначе они прицепились бы
  к чужим членам; обновлены по теме комментарии шапки Scene3d.cs, полей carrierEvents в
  MainWindow.cs и MakeCarrierEvents в WindowChromeSetup.cs.
- Grep брифа находит ещё две закрытые пересылки не из списка: duoSoloAsked (статический
  Profiles, не подвид) и floorYm (фича sceneFeature): обе оставлены, как и требовал бриф.

## Пропущено

- нет


## Первый контур ведущего (19:25 мск)

Проверено по копии mw4-host против базы 4a67101e.

- Порог по журналам копии: сборка без ошибок и предупреждений, четыре строки прохождений, отказов 0, вида 2466.
- Дифф прочитан целиком: главный файл 107 строк, восемь частей и WindowChromeSetup, новый тип CarrierWindowHost.cs прочитан целиком.
- Парность строк: 118 пар, изменившихся только пробелами 0.
- Перенос поверхности: 45 строк явной реализации переехали в переходник слово в слово, обращения через window., три статических вызова и вложенный enum те же.
- Перевод читателей: все 22 замены ведут к тому же элементу подвида (sensorPanel, debugPanel, final, duoScreen, hudShell, cameraRing), порядок построения ленивых подвидов не изменился.
- Числа подтверждаю: 23 снятые пересылки (22 с читателями и userHeading без читателей), 14 открытых членов (8 в главном файле, 4 в Play, по 1 в Media и Startup).

Принятые отклонения

- В брифе названы 25 пересылок, фактически закрытых 23: trackerBox и recordButton уже internal, их читают WindowChromeSetup.
- Сняты три блока комментариев, описывавших только снятые пересылки. Два из них несли знание о чужих элементах (текст подписи звука в DebugPanelView.SoundValue и смысл разворота взгляда в IAttemptBody.Heading). Их надо вернуть владельцам элементов; записано в хвост работ (T111f8tail).

Замечания критику

- Поля с прежним строковым комментарием получили вторую пометку через второй знак комментария в той же строке; читать по второй пометке.
- При слиянии с T111f8in4 две строки части Play (ClosePauseCameraScreens и PauseScreensClosedByWindow) открыты обеими задачами, пометки соединены.
