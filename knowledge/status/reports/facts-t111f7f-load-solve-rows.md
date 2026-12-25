# Facts T111f7f (part 2): long methods of record loading, setup solver, table row builders

Date: 2026-12-26
Working copy: C:/work/dancelab-wt/x2 (read-only, except this report)
Counting method: lines of code = all lines of the method body range minus blank lines and lines whose first non-space character is `//` (counted with grep -c on sliced ranges).

Раздел 1. RecordCardLoader.LoadRecord

Заголовок: tools/player/Features/RecordCardLoader.cs, сигнатура `internal void LoadRecord(string seq)` (строка 108), void, весь результат через поля host (IRecordCardHost) и вызовы поверхностей. Диапазон 108-244, брутто 137 строк (тело 110-243). Строк кода 108 (способ: sed -n '110,243p' | grep -cvE 'пустая|комментарий //'). Аудит назвал 136: это брутто-длина метода, не строки кода.

Шаги (номер, строки, суть, локали, поля, помощники; помощники-обёртки этого же файла указаны по строкам файла):
1. 111-139: сброс состояния прежней записи (носители, флаги, счётчики, призраки, оверлеи). Локали нет. Пишет: mediaOk, videoOk, media2Ok, musicEnded, mediaGeneration, track, scorer, camTracks, follower, lastScore, lastScoredT, attemptOpen, coverageSum, coverageCount, lastVideoSeconds, currentMusicFile=null, currentVideoFile2, secondViewCorrections. Зовёт: RemoveSpeedSound (:93), Attempt.ResetForNewRecord, ghost.SetUser/ResetFrame, HideFinalOverlay (:86), game.HideAllOverlays.
2. 141-142: заголовок трека и путь canonical.json. Локаль canonicalPath (читают 145, 161, 166). Зовёт: game.SetTrack, RecordCardTitles.GameTrackTitle (tools/player/Features/RecordCardTitles.cs:23), host.RepoRoot. Читает uiMode, titleEntry.
3. 143-162 (try/catch): загрузка эталона, скорер, длины призраков, сдвиг пола четырём канвасам. Локаль groundShift (152, читают 153-157). Пишет track, scorer, ghostLen, referenceGroundShift. Зовёт: CanonicalTrack.Load (src/DanceLab.Core/Canonical/CanonicalTrack.cs:44, реализация CanonicalTrackJson.cs:16), new AttemptScorer, GhostLengths.FromLeg (tools/player/GhostLengths.cs:33), GhostCanvas.ComputeGroundShift (tools/player/GhostCanvas.cs:293), SetStatus (:99).
4. 164-167: кадры корня по камерам, follower пересоздан. Пишет camTracks, follower (поверх шага 1). Зовёт: host.LoadCamRoot (Features/IRecordCardHost.cs:97; реализация MainWindow.Card.cs:90 -> MainWindow.Startup.cs:147), new FrameFollower.
5. 171: интервалы поз остановки. Зовёт RecomputeStopPoseIntervals (:87 -> Attempt).
6. 173-189: выбор файла видео с подменой ракурса. Локали: videoPath (173, читают 192-197), wanted (174, читает 203), name (179), m (180), candidate (183). Читает track?.Video, viewCamera, opts.Camera. Зовёт FindVideo (:94), Regex.Match, File.Exists.
7. 191-227: развилка видео/без видео. Видео: videoOk, currentVideoFile, PopulateAngles (:89), media.Source/Play (194-198). Без видео: currentCamera (203), PopulateAngles(null), fallbackClock.Restart, поиск музыки FindMusic (:95) ?? MusicFromCatalog (:96), медиа играет музыку, два варианта SetStatus (216-218, 223-225). Локаль musicPath (191, пишется 210, читается шагом 8).
8. 229-240: источник второго вида, раскладка видео, рестарт с нуля, открытие музыки. Пишет currentMusicFile (236). Зовёт ApplySecondViewSource (:88), Media.ApplyVideoLayout, RestartFromZero (:90), EnsureMusicOpenedAsync (:91) при musicPath != null (237-240).
9. 242-243: скорость звука и кнопка воспроизведения. Зовёт ApplySpeedSound (:92), Attempt.UpdatePlayButton.

Шов по полям: метод читает и пишет около 30 host-свойств, объявленных в этом же файле строками 50-83 (мосты к IRecordCardHost); обёртки методов к Attempt/Media/Views на строках 86-103; SetStatus своя копия (99-103).

Естественные швы (описание, не проект):
- «Сброс» = шаг 1: вход не нужен (seq не используется), результат — чистые поля; одинокая группа без чтения последующих локалей.
- «Загрузка эталона» = шаги 2-5: вход seq; результат track, scorer, ghostLen, groundShift, camTracks, follower; внутри единая локаль canonicalPath.
- «Выбор носителя» = шаги 6-7: вход seq, track?.Video, ракурс wanted; результат videoPath либо musicPath + статусы; развилка одна.
- «Применение и старт» = шаги 8-9: вход musicPath и mediaGeneration; результата нет, финальные вызовы.

Соседи рядом: GhostCanvas/GhostLengths (рисование и пропорции), DanceLab.Core.Canonical (чтение эталона), Media-поверхность (FindVideo/FindMusic/MusicFromCatalog — поиск файлов уже вынесен туда), MainWindow.LoadCamRoot (кадры камер), RecordCardTitles (заголовок). Сам метод не делает ничего из этого руками, только последовательность и состояния.

Тесты: tests/DanceLab.View.Tests/RecordCardLoaderTests.cs — 5 тестов по имени: сброс носителя и состояния, нет canonical (track null + статус), нет видео и музыки (камера по умолчанию), нет видео с музыкой, заголовок трека из имени. Упоминания LoadRecord также в RecordCardFeatureTests.Navigation.cs, .Start.cs, .Helpers.cs (tests/DanceLab.View.Tests) — через обёртку в RecordCardFeature.

Раздел 2. SceneSetupSolver.Solve

Заголовок: tools/player/Features/SceneSetupSolver.cs, сигнатура `internal void Solve(ISceneSetupSolverHost host)` (строка 99), void, исход через host.EmitSceneSolved(строка-исход) + поля host + своё свойство LastDeviationM. Диапазон 99-209, брутто 111 строк (тело 101-208). Строк кода 86 (тот же способ подсчёта). Аудит назвал 110: это брутто-длина, не строки кода.

Шаги:
1. 101-103: входы и решение. Локали: diagonal (101, читает 194), result (102, читают 115-150), placeName (103, читают 110, 180). Зовёт SceneSettings.DefaultDiagonalIn (src/DanceLab.Core/Scene/SceneSettings.cs:13), ScreenSolver.SolveByTargets (src/DanceLab.Core/Scene/ScreenSolver.cs:28).
2. 104-114: строка журнала и отладки. Зовёт host.Note, host.SayDebug.
3. 115-139: ветка неуспеха: отклонение (если решателя нет — среднее по показам места на действовавшем экране), показы места снимаются, пробы центра сбрасываются, LastDeviationM пишется, исход Retry. Локали: deviationM (120, читают 129, 136), deviationSum (123). Пишет host.SceneSetupAims (RemoveRange 133), SceneSetupPassAims.Clear (134), SceneSetupCenterSamples.Clear (135), своё поле sceneSetupLastDeviationM (:95). Зовёт ScreenSolver.ResidualM (ScreenSolver.cs:54), SceneSetupFeature.SolvedRetry (Features/SceneSetupFeature.cs:59).
4. 141-150: книга успеха: решённый экран, среднее смещение по показам места, новый действующий экран. Локаль mean (142, читают 149, 192). Зовёт ScreenSolver.ResidualM. Пишет host.SceneSetupSolved (141), SceneSetupLastMeanM (149), SceneSetupActing (150).
5. 152-177: центр настройки (круг 1, место Center): среднее проб середин плеч, иначе запас по положению игрока. Пишет host.SceneSetupCenterX/Z (168-169 или 174-175), SceneSetupCenterSamples.Clear (170). Зовёт host.SceneSetupPlayerPosition (172).
6. 179-188: отладка и не последнее место круга — исход Place. Зовёт SceneSetupFeature.SolvedPlace (:60).
7. 190-200: конец круга в допуске: сцена дополняется WithDiagonal/WithScreen/WithCheck, запись в файл, исход Saved. Зовёт SceneSettings.WithDiagonal (SceneSettings.cs:77), host.SaveScene, SolvedSaved (:61).
8. 202-206: круг ещё не последний — исход SolvedSecondRound (:62).
9. 208: иначе исход SolvedAccuracyLow (:63).

Естественные швы:
- «Решение и отчёт» = шаги 1-2: вход показы/приближение/диагональ; результат ScreenSolveResult и строки.
- «Неуспех» = шаг 3: вход result; побочные правки списков и своего поля; исход Retry. Полностью замкнут на себя.
- «Книга успеха» = шаги 4-5: вход result.Plane, показы места, пробы центра; результат mean, центр, acting.
- «Маршрут исхода» = шаги 6-9: входы mean, допуск, место, круг, лимит кругов; исход-строка; внутри одна побочная ветка (запись сцены в Saved).

Соседи рядом: интерфейс ISceneSetupSolverHost в этом же файле (16-80) — уже готовый шов: окно реализует его явно в MainWindow.Solver.cs, вызов MainWindow.Solver.cs:41 `SolveSceneSetup() => solver.Solve(this)`. Арифметика решения и невязки уже в Core: ScreenSolver (src/DanceLab.Core/Scene/ScreenSolver.cs). Константы исходов — SceneSetupFeature.cs:59-63. Параллельный писатель Scene: SceneSetupRoundSteps.cs:44 тоже пишет WithDiagonal.

Тесты: tests/DanceLab.View.Tests/SceneSetupSolverTests.cs — заглушка host (Note, SayDebug, SaveScene, EmitSceneSolved) и проверки исходов (н

Раздел 3. Пять строителей строк PreGame

Общее: все пять — static-методы partial class PlayerFlow, тип возврата IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>, параметров нет. Вызовы подтверждены: PreGameFamilies() в src/DanceLab.Core/Flow/PlayerFlow.PreGame.cs:31-41, пять вызовов ровно на строках 35-39. Общие помощники: S (PlayerFlow.cs:46), StepCell (PlayerFlow.PreGameSteps.cs:65), AddStepRow (PlayerFlow.PreGameSteps.cs:87), ExpandStepRows (PlayerFlow.PreGameSteps.cs:24), PressCell (PlayerFlow.PreGame.cs:132).

3.1 PreGameLoginRows — src/DanceLab.Core/Flow/PlayerFlow.PreGame.Login.cs:22-198, брутто 177 (аудит 176: совпадает с брутто). Строк: 2 строки экранов (Login 9 клеток, строки 71-80; Record 1 клетка, 81-82) + 11 строк шагов AddStepRow: Counting (92), Question (96), NoSensor (103), Done.Known (109), Done.Suggest (116), Done.None (125), TimedOut.Known (134), TimedOut.Suggest (138), TimedOut.None (144), Remeasure (157), Duo (170). Клеток всего 53: PressCell 20, StepCell 33. Группы внутри: сбор общих списков вариантов 28-63 (thisIsMe, ritualResults из 6 исходов, loginEnter, restartCounting, restartQuestion, duoPlayEnter, duoSoloEnter); строки экранов 65-83; шаги счёта с вопросом вдвоём 85-99; NoSensor 101-105; семь шагов исходов счёта 107-148; Remeasure 150-163; шаг Duo 165-195. Ветвлений и циклов в теле нет (циклы только в помощниках Joined 220-238 и LoginRow 242-252). Снаружи читаются только статические таблицы имён: Targets.*, PreGameGuards.*, PreGameSteps/PreGameScreen, PressCell; переиспользование: списки ritualResults/loginEnter/duoSoloEnter/goEnter подставляются клетками нескольких строк. Помощники семейства там же: AfterLogin (207-216), Joined (220-238), LoginRow (242-252).

3.2 PreGameProfilesRows — PlayerFlow.PreGame.Profiles.cs:20-163, брутто 144 (аудит 143). Строк: 24 строки экранов в инициализаторе 22-76, из них 20 — одна и та же клетка ProfileOpen -> Profiles; ещё Profile 6 клеток, ProfileEdit 3, ProfileColours 2, ProfileDelete 3 (итого 34 PressCell); 10 строк шагов: Profiles.Plain/FromLogin/DuoSlot/Remeasure (89-112, по 5 клеток), Profile.Plain (118-121, 1), Profile.DuoSlot (122-124, 1), ProfileEdit New/DuoNew/NewFromList/Edit (136-161, по 4) — 39 StepCell. Всего 34 строки, 73 клетки. Группы: инициализатор экранов 22-76; шаги списка 78-112; шаги карточки 114-124; шаги редактора 126-161. Циклов/ветвлений в теле нет; цикл в помощнике PlainCloseVariants (169-182): перебор всех значений PreGameScreen с фильтром PreGameGuards.ProfilesReturn. Переиспользование: closeVariants посчитан один раз (86) и подставлен в три клетки шага Plain; profileEditNewFromList и profilePlain — общие локали (87-88).

3.3 PreGameRecordRows — PlayerFlow.PreGame.Record.cs:30-134, брутто 105 (аудит 104). Строк: 10 строк экранов (Menu 36, Styles 40, Records 47 — 4 клетки, History 52, Record 62 — 3 клетки, PreviewOffer 77 — 2, PreviewDone 86 — 2, Camera 102 — 4, Views 111 — 2, NextUp 116 — 1); 2 строки шагов «Ракурса»: Camera.Main (127-129), Camera.Second (130-132), по 2 клетки. Клеток 25: PressCell 17, StepCell 8. Группы: меню и записи 34-53; карточка записи и показ 55-90; экраны ракурсов 92-117; шаги рядов ракурса 120-132 (локали cameraMain/cameraSecond 125-126). Циклов/ветвлений нет; помощник RecordPressRow (137-147). Данные только статические (Targets, PreGameGuards, PlayGuards, PlaySteps); в комментарии файла заявлено «20 целей, 21 клетка на 10 экранах» — сходится с 21 клеткой строк экранов.

3.4 PreGameSceneRows — PlayerFlow.PreGame.Scene.cs:40-137, брутто 98 (аудит 97). Строк: 2 строки экранов через AddSceneRow (Menu 43-46, 3 клетки; SceneCheck 53-54, 1); 16 строк шагов: быстрой проверки NoScreen/Point1/Point2/Point3/Failed/Done (63-80; клетки 3,1,1,1,3,1), полной настройки Diagonal/Ready/Place/Points/Retry/AccuracyLow/Done (87-115; клетки 3,2,1,2,2,4,3; у Points 3+5=8 вариантов), «Параметров сцены» NoScene/Diagonal/Height (123-135; клетки 2,3,5). Всего 18 строк, 41 клетка (PressCell 12, StepCell 29). Группы: меню и строка SceneCheck 43-54; шаги быстрой проверки 56-80; шаги настройки 82-115; шаги параметров 117-135. Циклов/ветвлений нет; помощники там же: SceneSetupStep (141), SceneParamsStep (148), SceneCheckStep (155), SceneParamsEntry (165-174, единственная двухвариантная клетка с условием), AddSceneRow (177-189). Комментарий файла (28-35) сам декларирует состав: Menu 3, SceneCheck 1, 11 вариантов на шести шагах проверки, 10 клеток на трёх шагах параметров, 21 вариант на семи шагах настройки.

3.5 PreGameMiscRows — PlayerFlow.PreGame.Misc.cs:16-109, брутто 94 (аудит 93). Строк: 1 строка экрана Menu (36-38, 2 клетки); 7 строк шагов обучения Point/Nod/SideArm/Foot/Hold/Shake/Stop (62-94, по 2 клетки); 2 строки шагов настроек Hold/Methods (101-106, по 2). Всего 10 строк, 20 клеток (PressCell 6, StepCell 14 клеток из 8 вызовов: локальная клетка tutorialSkip, строки 58-61, подставлена во все 7 строк обучения). Особенность: свой локальный помощник AddRow (19-28) вместо общего. Циклов/ветвлений нет. Данные статические.

Раздел 4. Соседние строители таблиц в ядре (образцы устройства)

- Сами пять семейств PreGame — уже разрез по семействам: файл на семейство, слияние в MergePreGameFamilies (PlayerFlow.PreGame.cs:59-102) с защитой от повтора ключа (InvalidOperationException), вливание Confirm/Cancel/Back из PlayerFlow.Screens.cs через MergeScreenRow (PreGame.cs:107-127).
- Дальнейший разрез внутри семейств уже существует по вспомогательным данным: имена шагов на семейство — PreGameSteps.Login/Misc/Profiles/Record/Scene.cs; условия на семейство — PreGameGuards.Login/Misc/Profiles/Record/Scene.cs; цели на семейство — Targets.PreGame.*.cs.
- Другая форма строителя: PlayerFlow.PlayScreens.cs:22 PlayScreensRows(Dictionary table) — не возвращает, а заполняет переданную таблицу вызовами AddPauseRow по шагам (PauseCamera на 24, PauseViews на 41); Play-семейство собирается в BuildPlayRows (PlayerFlow.Play.cs:26).

Раздел 5. Тесты строителей строк (tests/DanceLab.Core.Tests, по файлу одна фраза)

- PlayerFlowPreGameLoginRowsTests.cs — семья Login строит таблицу, имена Press-ключей совпадают со списком целей, строители склеивают приставку и аргумент.
- PlayerFlowPreGameLoginStepRowsTests.cs — клетки LoginOutcome шагов Counting/NoSensor/Question ведут перезапуск, результат и приветствие по контракту.
- PlayerFlowPreGameLoginConfirmRowsTests.cs — Confirm/Cancel на Counting и Question идут под условием DuoConfirmOffer перед клеткой исхода.
- PlayerFlowPreGameLoginDuoStepRowsTests.cs — кнопки мест шага Duo ведут по таблице, Solo — четыре варианта со своими условиями, Play — четыре варианта входа.
- PlayerFlowPreGameProfilesRowsTests.cs — клетки семьи Profiles стоят на ожидаемых экранах, ProfileOpen есть на каждом экране до игры, число Press-ключей равно списку целей.
- PlayerFlowPreGameProfilesStepRowsTests.cs — ProfilesReturn покрывает все экраны вне поддерева профилей, закрытие/Новый/Карточка шагов списка ведут по контракту.
- PlayerFlowPreGameProfileCardStepRowsTests.cs — выбор профиля: два варианта на Plain, безусловный на DuoSlot, на «голом» экране клетки выбора нет.
- PlayerFlowPreGameProfileEditorStepRowsTests.cs — «Сохранить»/«Отмена»/«Назад» четырёх шагов редактора ведут по контракту (Login, Login.Duo, Profiles, карточка).
- PlayerFlowPreGameRecordRowsTests.cs — клетки записи на ожидаемых экранах с нужными действием и целью, число целей по списку, префиксы только у строителей.
- PlayerFlowPreGameRecordStartRowsTests.cs — варианты «Старта»/показа в порядке таблицы контракта, MenuDance ведёт на Styles с действием OpenStyles, клеток-мостов нет.
- PlayerFlowPreGameCameraStepRowsTests.cs — «Второй» ведёт на шаг Camera.Second, Back/Cancel из второго ряда ведут в основной, из основного — на карточку.
- PlayerFlowPreGameSceneRowsTests.cs — у каждой цели семьи Scene клетка на ожидаемом экране, цели уникальны, число клеток по экранам.
- PlayerFlowPreGameSceneCheckStepRowsTests.cs — шаги быстрой проверки: NoScreen открывает настройку или уходит в меню, Point1/2 ведут дальше, Point3 — Passed/Failed.
- PlayerFlowPreGameSceneSetupStepRowsTests.cs — все варианты строк шагов настройки по таблице контракта, Cancel отсутствует на Diagonal/Ready/Retry/Done, Confirm на AccuracyLow с условием.
- PlayerFlowPreGameSceneSetupEventRowsTests.cs — клетки Elapsed всех шагов настройки по таблице, у Points один вариант с условием паузы круга.
- PlayerFlowPreGameSceneSetupSolvedRowsTests.cs — клетка SceneSolved только на Points с пятью вариантами в порядке таблицы, guards зарегистрированы в Core.
- PlayerFlowPreGameSceneParamsStepRowsTests.cs — шаги параметров: NoScene ведёт в настройку, Diagonal/Height переключают страницы по таблице.
- PlayerFlowPreGameMiscRowsTests.cs — кнопки меню открывают обучение и настройки, «Пропустить» обучения и страницы настроек перенесены на строки шагов.
- PlayerFlowPreGameTutorialStepRowsTests.cs — клетка Skip на каждом шаге обучения в порядке контракта, Cancel только на Shake, Back в строке экрана.
- PlayerFlowPreGameTutorialEventRowsTests.cs — событийные клетки шагов обучения (Elapsed, TutorialStepDone) в порядке таблицы.
- PlayerFlowPreGameSettingsStepRowsTests.cs — строки шагов Hold и Methods по таблице, в строке экрана только Cancel и Back.
- PreGameStepRowsTests.cs — механизм ExpandStepRows: строка шага содержит ключи строки экрана, замена клетки только на своём шаге, ошибка на неизвестном шаге.

Раздел 6. Сверка с числами аудита

Аудит называл: LoadRecord 136, Solve 110, Login 176, Profiles 143, Record 104, Scene 97, Misc 93. Фактические брутто-диапазоны: 137, 111, 177, 144, 105, 98, 94 — числа аудита совпадают с брутто-длиной минус одна строка (видимо, без сигнатуры), а не со строками кода: у LoadRecord кода 108, у Solve 86.

Раздел 7. Не собрано

- Тесты, зовущие Solve через FlowSceneSetupSolverTests, перечислены по именам методов; содержательные утверждения каждого теста не вскрывались (по брифу достаточно одной фразы на файл).
- Обёртка LoadRecord в RecordCardFeature (комментарий RecordCardLoader.cs:5) не читалась; тесты RecordCardFeatureTests.* перечислены как упоминания, фразы по ним не снимались.
- Другие вызовы PreGameFamilies, кроме PlayerFlow.PreGame.cs, не искались.

## Разбор ведущего (00:26 мск)

- Числа аудита для этой группы оказались брутто-длиной методов (со комментариями и пустыми строками), а не строками кода. По счёту строк кода (без пустых строк и строк комментариев) норму 80 нарушают четыре метода: `PreGameLoginRows` 105, `PreGameProfilesRows` 107, `RecordCardLoader.LoadRecord` около 110, `SceneSetupSolver.Solve` около 88. В норме: `PreGameRecordRows` 55, `PreGameSceneRows` 71, `PreGameMiscRows` 60; их не трогаем.
- Решение по разрезу (задачи T111f7f): строители строк режутся по экранам и группам шагов разведки на статические методы, каждый заполняет переданную таблицу (образец `PlayScreensRows`), общие списки вариантов остаются локальными и передаются параметрами; `LoadRecord` режется по четырём швам (сброс, загрузка эталона, выбор носителя, применение и старт), из выбора носителя наружу возвращается один путь к музыке; `Solve` режется по швам (решение и отчёт, неуспех, книга успеха, маршрут исхода), между ними передаются результат решателя, название места, диагональ и среднее смещение.
- Поведение таблиц и методов не меняется; проверяют его существующие тесты (22 файла строк таблиц, `RecordCardLoaderTests`, `SceneSetupSolverTests`).
