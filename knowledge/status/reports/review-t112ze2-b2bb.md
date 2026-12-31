# Ревью T112z-e2 (лестница снимков) и T112z-b2-b-b (довесок duo-части)

Часть А. T112z-e2. Вердикт: блокирующего нет (с оговоркой: пункт 1 «Стоит поправить» решает ПМ, см. А4).
Часть Б. T112z-b2-b-b. Вердикт: блокирующего нет.

Объект. А: коммит HEAD копии C:/work/dancelab-wt/t112ze2 относительно c934b22c, 7 файлов, 123 вставки, 8 удалений. Б: коммит HEAD копии C:/work/dancelab-wt/t112zb2b относительно 4daeb845, 5 файлов, 105 вставок, 64 удаления. Ничего не собиралось и не запускалось, всё ниже по чтению кода. Пути в замечаниях от tools/player/ копий, если не сказано иное.

## Стоит поправить

1. А4, списки duo-игры вне четырёх названных мест не дополнены.
   StartupPlan.cs:46-49: `var demoHistoryWanted = preGameState == "history" || preGameState == "history-page2" || preGameState == "next-up"`, дальше `|| preGameState == "game-duo" || preGameState == "game-duo-lost"` и `|| preGameState == "two-views-duo"`. pause-duo и final-duo в перечне нет, значит demoHistoryWanted = false: читается настоящий файл истории вместо DemoHistory, а по комментарию :44-45 в снимках модель советов не запускается (T103d2b).
   StartupProfiles.cs:20-25: те же game-duo, game-duo-lost, two-views-duo получают `DemoProfiles.Build(withDemo: false, demoCurrent: false)`, новые состояния уходят в ветку по умолчанию.
   Комментарий лестницы StartupRecordShots.cs:96-98 говорит «как в game-duo». Видимый эффект на кадр не подтвердил (снимки не запускались). Если по контракту pause-duo и final-duo идут в условиях game-duo, пункт становится блокирующим; снимается прогоном двух снимков либо решением ПМ.

2. Уставший заголовок StartupRecordShots.cs:3: `// preview-offer, preview-done, record-duo, game-duo, game-duo-lost, two-views-duo.` Новых состояний в перечне заголовка нет.

3. Ссылки в новом GameScreenShotsCarrier.cs отстали от его же вставок. :19 цитирует `(GameScreenShots.cs:107, :146, :180, :195, :220)`, по факту проверки носителя стоят на GameScreenShots.cs:115, :154, :188, :203, :228 (сдвиг 8 строк от добавленных :45, :47 и :77-82). :21 цитирует `(Startup/StartupRecordShots.cs:104)`, по факту WaitFor стоит на :108.

4. А2, мёртвая ветка после нового ожидания. GameScreenShots.cs:228-232 в StopPoseForShot по-прежнему играет носитель: `if (window.carrierState.MediaOk && window.paused)` и `window.media.Play();`, но WaitCarrierRunningForShot (GameScreenShotsCarrier.cs:33-38) для stop-pose уже снял паузу: ветка больше не срабатывает. Либо убрать, либо оставить с пометкой.

## Подтверждено

А1. Да. StartupProfileShots.cs:95 `window.preGame.Show(PreGameScreen.Records);` стоит раньше :98 `window.preGame.ShowLastPage();` внутри условия library-full-last; дифф перенёс Show вверх. Сам предохранитель ShowLastPage (PreGameChrome.Navigation.cs:86-89) не перечитывал: не подтвердил.

А2. Да. GameScreenShotsCarrier.cs:27-28 ограничивает ожидание пятью состояниями (pause, pause-menu, gesture-pause, stop-pose, preview), :33 `await MainWindow.WaitFor(() => window.carrierState.MediaOk, TimeSpan.FromSeconds(15));`, :34-38 играет носитель, если он на паузе. Вызов на GameScreenShots.cs:45, до ApplyGameStateForShot (:46). Последующие снимки ожидание не меняет: каждый снимок отдельный процесс, .pm/matrix_shots.sh:83 `timeout 60 $EXE --seq $seq --ui game --no-sensor $keys --game-state $s --shot-after $after --shot $png`, снимок закрывает окно (GameScreenShots.cs:51 `window.Close();`). Предел не съеден: matrix_shots.sh:78 `after=3` (:79 `after=4` только для game-duo-lost), то есть 3 + 15 + 0.6 с (GameScreenShots.cs:49) с запасом внутри 60 с (:11, :83). Внутри одного снимка: pause и pause-menu после ожидания заходят в ветку паузы PauseForShot (GameScreenShots.cs:115-119) на играющем носителе.

А3. Да. GameScreenShotsCarrier.cs:56-61: для login-timeout, login-timeout-new, ritual-timeout вызывает `window.preGame.SetRitual(window.ritualState.LastRitualState, window.ritualState.RitualMatch, string.Empty);`, та же строка, что у login-suggest (StartupLoginShots.cs:103). Ввода нет: в диффе нет клавиш, жестов и нажатий. Фаза TimedOut: StartupLoginShots.cs:30-31 ставит RitualDemoStand для этих состояний, :56 рвёт цикл по `LastRitualState.Phase == RitualPhase.TimedOut`. По самому снимку не смотрел.

А4. Имена согласованы: ShotStates.cs:31 `"game-duo", "game-duo-lost", "two-views-duo", "pause-duo", "final-duo",`, лестница StartupRecordShots.cs:87-88, случаи GameScreenShots.cs:77-82 (`case "pause-duo":` и `case "final-duo":`), исключение ShotBeams.cs:17-18. Только при двух игроках: да, ветка :87-88 требует запись и ведёт `window.StartDuoDemo();` (:104) до LoadRecord (:106) и клавиши R (:109). Но два других перечня duo-игры не дополнены, см. «Стоит поправить» 1.

А5. Да. `git diff --name-status c934b22c HEAD`: только tools/player/ShotStates.cs, Shots/GameScreenShots.cs, Shots/GameScreenShotsCarrier.cs (новый), Shots/ShotBeams.cs, Startup/StartupProfileShots.cs, Startup/StartupRecordShots.cs и отчёт; код продукта вне лестницы не тронут. Размеры (оценка grep -cvE по строкам без комментариев и пустых, не code_size): GameScreenShots.cs 186, StartupProfileShots.cs 193, StartupRecordShots.cs 97, ShotBeams.cs 68, ShotStates.cs 47, GameScreenShotsCarrier.cs 34. Методы не длиннее 80 по чтению: WaitCarrierRunningForShot :24-41, ShowLoginTimeoutForShot :53-62.

Б1. Да. E2eGame.cs:170-190: `if (card == null)` с `if (inCatalog)` внутри даёт отказ, `else` играет жест по карточке и выходит, до `window.LoadRecord(window.opts.Seq);` (:190) доходит только путь «карточки нет и записи в каталоге нет». То же в E2eGameDuoGame.cs:41-62 (LoadRecord на :62). В диффе место читается запутанно (else относится к проверке card, а не inCatalog), сверял по нумерованным строкам файла.

Б2. Да. E2eGame.cs:169 и E2eGameDuoGame.cs:40 `var card = walk.TargetByFlow(Targets.RecordOpen(window.opts.Seq));`. TargetByFlow (Regression/E2eWalk.cs:181-193) сам делает `window.shell.UpdateLayout();` (:183) и сравнивает `FlowDecl.GetTarget(t.Element) == target` (:186), убранного из OpenCard UpdateLayout не потеряно. Определение Targets.RecordOpen не смотрел.

Б3. Да. E2eGameDuoPause.cs:29-38: `bool stopped;`, `try { stopped = await walk.AwaitGame(...); }`, `finally { window.stopPoseDemoFrame = null; }`.

Б4. Да. В добавленных строках нет клавиш, жестов и кликов: только чтение дерева TargetByFlow, GesturePress по найденной карточке (был и раньше) и try/finally. Код продукта не менялся: `git diff --name-status 4daeb845 HEAD` даёт только три файла Regression и отчёты. Размеры (та же оценка): E2eGame.cs 150, E2eGameDuoGame.cs 87, E2eGameDuoPause.cs 82; OpenCard :154-197, OpenCardDuo :25-69.

## Заметки

1. Прогонов нет ни у кого в этой цепочке по части Б: отчёт исполнителя T112z-b2-b.md:70 говорит, что набор e2e в копии не запускался, прогоны в сочетаниях делает ведущий после слияния. По части А исполнитель отчитывается о сборке без предупреждений и View тестах 2592/0 (T112z-e2.md:32), мною не проверялось.

2. Комментарий GameScreenShotsCarrier.cs:48-49 сам признаёт, что причина возврата экрана к Waiting к моменту кадра «по коду не подтверждено». Открытый вопрос в комментарии кода: проверить по трём снимкам таймаутов и либо закрыть, либо завести задачу.

3. Соло-близнец E2eGame.cs:139-142 снимает stopPoseDemoFrame без finally (вне диффа; AwaitGame на пределе возвращает отказ, а не бросает, риск низкий).

4. matrix_shots.sh:27 (перечень PRE_GAME) не содержит pause-duo и final-duo; файл вне коммита, его ведёт ПМ, перед прогоном дополнить.

5. Брифы t112ze2.md и t112zb2bb.md, facts-shots-ladder.md и review-t112zb2b.md полностью не прочитаны: два вывода ушёлв сохранённый файл из-за размера, виден только начало. Суть замечаний 2 и 3 прежнего ревью взята из комментариев исполнителя (E2eGame.cs:167, E2eGameDuoPause.cs:36).

6. inCatalog (E2eGame.cs:168, E2eGameDuoGame.cs:39) считается и тогда, когда карточка есть; не мешает. Поведение без --seq в Targets.RecordOpen не подтвердил.

Просмотрено: диффы c934b22c..HEAD (t112ze2, 7 файлов) и 4daeb845..HEAD (t112zb2b, 5 файлов); с номерами строк: StartupProfileShots.cs, StartupRecordShots.cs (:3, :84-139), ShotStates.cs, GameScreenShots.cs (целиком), GameScreenShotsCarrier.cs, ShotBeams.cs, StartupPlan.cs (:39-49), StartupProfiles.cs (:15-30), StartupLoginShots.cs (:23-31, :56, :103), E2eGame.cs (:154-204), E2eGameDuoGame.cs (:25-75), E2eGameDuoPause.cs (:23-47), E2eWalk.cs (:181-197), .pm/matrix_shots.sh (:4, :11, :24, :27, :78-86), отчёты T112z-e2.md и T112z-b2-b.md (выборка grep). Вызовов инструментов: 11
