# Second circuit, batch 80f

Date: 2026-12-25. Critic: verification of 7 tasks per crit-80f brief.

Work in progress.

Проверка по семи коммитам: commit_check.cjs прогнан для всех семи (файлы cc_<коммит>.txt в .pm копии).
Отчёты исполнителей и разборы ведущего прочитаны (knowledge/status/reports/). Текущее состояние файлов
замерено locfile.cjs на копии (main на 6104e53b).

## Задача 1, T111f8pgc1, коммит 26e73238

1.1 размеры: подтверждено: cc_26e73238.txt: PreGameChrome.Card.cs 241 -> 140 без звёздочки; новые файлы без звёздочек: RecordCardState.cs 180, RecordCardStateTests.cs 141.
1.2 числа отчёта: подтверждено: отчёт и разбор ведущего: 241 -> 140, 180, 141, 7 фактов, View 2286 -> 2293; cc: facts delta 7, subject: View 2286 -> 2293.
1.3 отступы: подтверждено: cc: pairs 213, same 12, wsonly 0, differs 13, unpaired 188.
1.4 перенос слово в слово: подтверждено: MISSING 11: класс (а) 2: заголовок класса PreGameChrome (добавлен IPreGameCardHost) и объявление UpdateRecordStatusLine (private -> internal в типе, RecordCardState.cs:226 на коммите); класс (б) 9: RecordSpeedBand.Highlight(recordSpeedButtons...) -> (RecordSpeedButtons...), secondRowOpen = false -> SecondRowOpen = false, shownViewCount = count -> ShownViewCount = count, var number = ViewCameraNumber( -> ViewCameraLabels.ViewCameraNumber(, тернарник по shownViewCount/secondRowOpen, foreach (var pair in cameraButtons) -> (CameraButtons), строка + (shownViewCount == 2, statusHint.Text = recordStatusText -> StatusHint.Text..., statusHint.Inlines.Clear() -> StatusHint...; класс (в) 0; класс (г) 0.
1.5 имена новых типов: подтверждено: cc: RecordCardState: unique.
1.6 разбор ведущего: подтверждено: UpdateRecordStatusLine internal в типе: RecordCardState.cs:226; закрытая пересылка в части: PreGameChrome.Card.cs:153 (private void UpdateRecordStatusLine() => recordCardState.UpdateRecordStatusLine();); ApplyViewCamera без переходника: git grep -w ApplyViewCamera 26e73238 -- tools tests даёт 2 вхождения, оба в RecordCardState.cs, читателей вне типа нет.
1.7 новый тест: подтверждено: RecordCardStateTests.cs: 141 строк кода (лимит 200), 7 фактов (диапазон 3-8), обращения к типу есть: 7 строк с new RecordCardState( или RecordCardState. в файле на коммите.

## Задача 2, T111f8pg4, коммит 51f8f182

2.1 размеры: не подтвердил: у обоих исходных файлов звёздочки: PreGameChrome.cs 530 -> 374, PreGameChrome.Login.cs 661 -> 661; текущее состояние (locfile на копии): 231 и 222 строк кода, обе выше 200: к текущему коммиту цепочка норму для них не достигла. Новые файлы без звёздочек: 146, 64, 74; тесты 75, 66, 58.
2.2 числа отчёта: неверно (частично): PreGameChrome.cs 530 -> 374 совпадает; размеры подвидов 146/64/74 и факты 4+3+3 совпадают (cc delta 10); но в отчёте «PreGameChrome.Login.cs до 686, после 661», по cc 661 -> 661: число «до» 686 скриптом не подтверждается.
2.3 отступы: подтверждено: cc: pairs 267, same 5, wsonly 0, differs 36, unpaired 226.
2.4 перенос слово в слово: подтверждено: MISSING 105: класс (а) 0; класс (б) 80: строки построения, где имена элементов заменены полями подвидов и делегатами (примеры: duoLeftSoloButton = GameStyle.MakeSecondaryButton... -> _duoLeftSoloButton = ..., LoginDuoPanelView.cs:53 на коммите; loginLeaderScene = MakeLoginSceneCanvas(); -> _leaderScene = makeSceneCanvas(); LoginScenesView.cs:73; loginUserScene.ReferenceOpacity = 0 -> _userScene.ReferenceOpacity = 0, LoginScenesView.cs:74); класс (в) 0; класс (г) 25: объявления полей куска, переехавшие в подвиды с переименованием (в классе остались свойства-пересылки с прежними именами; пример: private readonly Button duoPlayButton -> поле _duoPlayButton LoginDuoPanelView.cs:26 и пересылка свойством в классе).
2.5 имена новых типов: подтверждено: cc: LoginDuoPanelView, LoginScenesView, LoginStateBlockView: unique.
2.6 разбор ведущего: подтверждено: loginUserScene осталась полем класса: объявление PreGameChrome.Login.cs:858 на коммите, пересылка :178; подписка loginScreen.SizeChanged осталась в классе: PreGameChrome.cs:622; финальная расстановка в классе: PreGameChrome.cs:628, 643-645; настройка ReferenceOpacity 0 переехала в подвид: LoginScenesView.cs:74; замена двух ожиданий тестов согласуется с числами фактов 4/3/3 в трёх файлах.
2.7 новые тесты: подтверждено: три файла 75/66/58 строк кода (лимит 200), 4/3/3 фактов, обращения к каждому типу есть.

## Задача 3, T111f8pr2, коммит fcf7bf81

3.1 размеры: неверно (частично): новый файл тестов ProfilesLibraryTests.cs имеет звёздочку: 0 -> 325 (cc): правило «нет звёздочки у новых файлов» нарушено; звёздочка у исходника PreGameChrome.Profiles.cs (483 -> 384) допустима: текущее состояние 165 строк кода, норма достигнута поздней задачей цепочки; ProfilesLibrary.cs 199 без звёздочки.
3.2 числа отчёта: подтверждено: отчёт и разбор ведущего: 483 -> 384, 199, 7 фактов; cc: facts delta 7. Отметка: размер тестового файла в отчёте не назван (325 виден только в cc, учтено в 3.7).
3.3 отступы: подтверждено: cc: pairs 285, same 18, wsonly 0, differs 42, unpaired 225.
3.4 перенос слово в слово: подтверждено: MISSING 54: класс (а) 22: 4 объявления методов (CountProfilesPages, TurnHistoryPage, TurnNextUpPage, UpdateNextUpStatusLine) и 18 объявлений полей и констант, сменившие private на internal в типе; класс (б) 32: строки тел, где вызовы методов класса и обращения к полям стали делегатами и свойствами (например return ProfilesList.CountPages..., profilesPage = ...Turn...), плюс 8 строк аргументов в классе, переправленных на profilesLibrary.X (пример на коммите: PreGameChrome.Profiles.cs:451 profilesLibrary.UpdateNextUpStatusLine); класс (в) 0; класс (г) 0.
3.5 имена новых типов: подтверждено: cc: ProfilesLibrary: unique.
3.6 разбор ведущего: неверно (один пункт из трёх): делегаты вместо интерфейса: подтверждено (конструктор ProfilesLibrary.cs:113 на коммите, 16 параметров-делегатов, в subject и отчёте 16); UpdateNextUpStatusLine без переходника в классе: подтверждено (объявление ProfilesLibrary.cs:298, в классе аргумент Profiles.cs:451, переходника нет); пункт «образец RecordsLibrary.cs в копии отсутствует» коммитом опровергается: git show fcf7bf81:tools/player_trial/RecordsLibrary.cs существует (internal sealed class RecordsLibrary, строка 40 файла); вероятное объяснение: копия исполнителя была отрезана раньше точки, где файл уже был в основной ветке, но в проверяемом коммите файл есть.
3.7 новый тест: неверно: ProfilesLibraryTests.cs 325 строк кода при лимите 200 (cc: 0 -> 325 *); фактов 7 (в пределах 3-8), обращения к типу есть (7 строк).

## Задача 4, T111f8lf3, коммит 04839a5f

4.1 размеры: подтверждено: новые файлы без звёздочек: LoginDuoAnswers.cs 152, LoginDuoAnswersTests.cs 195; звёздочка у исходника LoginFeature.cs (437 -> 346) допустима: текущее состояние 193 строк кода.
4.2 числа отчёта: подтверждено: 437 -> 346, 152, 195, 6 фактов; cc: facts delta 6; разбор ведущего: View 2345 -> 2351, в subject те же числа.
4.3 отступы: подтверждено: cc: pairs 155, same 13, wsonly 0, differs 10, unpaired 132.
4.4 перенос слово в слово: подтверждено (с оговоркой об артефакте скрипта): MISSING 47: класс (а) 1: заголовок класса (добавлен IDuoAnswersActions); класс (б) 9: 8 вызовов методов фичи стали обращениями через поверхность feature.X и один host.ApplyKnownBuilds уехал в тип; класс (в) 0; класс (г) 37: артефакт: это строки пересылок к host, оставшиеся в фиче без изменений (старая строка 83 совпадает с новой строкой 99 символ в символ: private Stage stage { get => host.Stage; set => host.Stage = value; }); скрипт снимает префикс host. только в строках новых файлов, потому считает такие строки пропавшими (в surplus строка 79: та же строка со снятым префиксом). Число host-пересылок до и после: 37 и 37.
4.5 имена новых типов: подтверждено: cc: LoginDuoAnswers: unique.
4.6 разбор ведущего: подтверждено: явная реализация IDuoAnswersActions в фиче: строки 83-93 на коммите, 6 членов (UpdateDuoLoginPanel, ResetDuoLogin, EnterAs, ShowPreGame, SwitchLoginMode, OpenProfiles); седьмой факт снят: в LoginDuoAnswersTests.cs 6 атрибутов Fact; покрытие правилом ядра существует: class DuoLoginAnswersTests в tests/DanceLab.Core.Tests на коммите (DuoLoginAnswersTests.Helpers.cs, DuoLoginAnswersTests.PlaceNo.cs, DuoLoginAnswersTests.PlaceRight.cs).
4.7 новый тест: подтверждено: LoginDuoAnswersTests.cs 195 строк кода (лимит 200), 6 фактов, обращение к типу есть.

## Задача 5, T111f8in1, коммит c641bb23

5.1 размеры: подтверждено: новые файлы без звёздочек: 115, 90, 48; тесты 142, 111, 60; звёздочка у MainWindow.Input.cs (692 -> 577) допустима: текущее состояние 135 строк кода.
5.2 числа отчёта: подтверждено: таблица отчёта совпадает с cc по всем семи строкам (692 -> 577; 115; 90; 48; 142; 111; 60); delta 13 = 5+4+4; subject: View 2334 -> 2347, как в отчёте.
5.3 отступы: подтверждено: cc: pairs 277, same 4, wsonly 0, differs 7, unpaired 266.
5.4 перенос слово в слово: подтверждено: MISSING 52: класс (а) 3: заголовок класса (добавлены IEdgePagerHost, IGestureScanHost, IGesturePlaneHost: MainWindow.Input.cs:35 на коммите) и объявления UpdateEdgePager и UpdatePauseEdgePager (в типах internal, переходники private в окне); класс (б) 49: строки тел, где gestures., game., preGame., opts., scene., gestureSceneSuppressed, gesturePlaneFromScene, edgePager заменены обращениями через поверхности host.; класс (в) 0; класс (г) 0.
5.5 имена новых типов: подтверждено: cc: EdgePagerDriver, GesturePlaneResolver, GestureTargetScanner: unique.
5.6 разбор ведущего: подтверждено: переходник UpdatePauseEdgePager остался: MainWindow.Input.cs:171 на коммите; закрытые члены не открывались: коммит меняет только MainWindow.Input.cs и три новых файла (список файлов коммита), gesturePlaneFromScene осталась private: MainWindow.Input.cs:842, реализации поверхностей лежат в самом partial-классе (строки 810-811); факты обхода дерева заменены на проверяемые без окна: в GestureTargetScannerTests 4 факта.
5.7 новые тесты: подтверждено: три файла 142/111/60 строк кода (лимит 200), 5/4/4 фактов (диапазон 3-8), обращения к типам есть.

## Задача 6, T111f8st2, коммит 983018ea

6.1 размеры: не подтвердил (одна строка таблицы): новые файлы без звёздочек: 85, 96, 57, 193; звёздочка у исходника MainWindow.Startup.cs (674 -> 346) допустима: текущее состояние 170 строк кода; но в таблице звёздочка у части класса MainWindow.cs (689 -> 689): задача этот файл не сокращала, текущее состояние 399 строк кода, выше нормы, правило «нет звёздочки у частей классов» таблица не выполняет.
6.2 числа отчёта: подтверждено: 674 -> 346, типы 85/96/57/193 (таблица отчёта совпадает с cc); delta 0, новых фактов нет, тестовых файлов в коммите нет.
6.3 отступы: подтверждено: cc: pairs 446, same 0, wsonly 0, differs 21, unpaired 425; в отчёте (раздел доделки st2b) семь строк самопроверки, во всех wsonly 0.
6.4 перенос слово в слово: подтверждено: MISSING 13: класс (а) 4: объявления ritualDemo, ritualFrozen, ritualDemoStand, scene, сменившие private на internal с пометкой; класс (б) 5: ? RitualTimeoutLimitSec -> ? MainWindow.RitualTimeoutLimitSec; var mediaReady = await WaitFor -> await MainWindow.WaitFor; scene = DemoSceneParams(); три строки -> MainWindow.DemoSceneParams(); класс (в) 0; класс (г) 4: заголовки веток else if (...) стали условиями if и вариантами switch внутри новых типов (surplus: четыре строки else if (StartupXxxShots.Apply(...)), MainWindow.Startup.cs:107-110 на коммите; в типах if (preGameState == "login") и следующие).
6.5 имена новых типов: подтверждено: cc: StartupDuoShots, StartupLoginShots, StartupProfileShots, StartupRecordShots: unique.
6.6 разбор ведущего: подтверждено: StartupRecordShots.Apply: internal static async Task<bool> (StartupRecordShots.cs:16 на коммите); вызов с await: MainWindow.Startup.cs:108; обращения MainWindow.RitualTimeoutLimitSec, MainWindow.WaitFor, MainWindow.DemoSceneParams в новых файлах (git grep -c: LoginShots 1, ProfileShots 3, RecordShots 1); switch разбит на три закрытых метода: ApplyLibraryStates :80, ApplySceneStates :121, вызов ApplyStyleStates :208 (StartupProfileShots.cs); порядок четырёх вызовов прежний: MainWindow.Startup.cs:107-110; wsonly 0 по семи файлам: cc pairs.
6.7 новый тест: не применимо: тестовых файлов в коммите нет (delta 0); отклонение (ни одна ветка не имеет чистой поверхности без окна) принято ведущим.

## Задача 7, T111f8af5, коммит 7bc335b0

7.1 размеры: подтверждено: новые файлы без звёздочек: 166, 158, 70, тест 115; звёздочка у AttemptFeature.cs (409 -> 234) допустима: текущее состояние 176 строк кода.
7.2 числа отчёта: неверно: отчёт и разбор ведущего называют 6 фактов и View 2351 -> 2357; cc: facts 0 -> 5, delta 5; в файле AttemptStageOpsTests.cs на коммите 5 атрибутов Fact (git show | grep -c = 5).
7.3 отступы: подтверждено: cc: pairs 242, same 4, wsonly 0, differs 11, unpaired 227.
7.4 перенос слово в слово: подтверждено: MISSING 36: класс (а) 1: заголовок класса (сняты семь интерфейсов, остался IAttemptActions); класс (б) 16: 10 строк конструктора, где this заменён на ownerHost и opsHost (surplus: stopPoseOps, startGateOps, playback, restart, userDisplay, pauseScreens, finalOverlay, liveRun, hudOps, commands) и 6 строк явных реализаций, переехавших в держатели с заменой host.X на локальные члены; класс (в) 19: снятые пересылки фичи; имена не обнулились, живут в держателях и других типах: git grep -w по tools tests на коммите: countdownIndex 2, demoInput 6, trialParams 12, fallbackClock 12, musicTailClock 16, AttemptPlayersText 10, StartDuoAttempt 14, CoverageOk 19, secondViewCamera 22, currentCamera 42, BackToLibrary 39, RestartDiag 49, DuoAttemptOn 51, uiMode 86, session 136, ClockSeconds 110, opts 221, track 324; читателей снятых пересылок внутри фичи после снятия нет (сборка зелёная); класс (г) 0.
7.5 имена новых типов: подтверждено: cc: AttemptOpsHost, AttemptOwnerHost, AttemptStageOps: unique.
7.6 разбор ведущего: подтверждено: семь файлов сущностей в коммите отсутствуют (список файлов коммита: AttemptFeature.cs, три новых файла, тест, отчёт); держатель зовёт делегат с явным false: AttemptOpsHost.cs:118 на коммите (private void RestartFromZeroCore() => restartFromZeroCore(false); с комментарием о прежнем пустом viaStartGate); замечание о ширине держателей соответствует коду: конструктор AttemptOwnerHost принимает 20 параметров (surplus), AttemptOpsHost больше десяти.
7.7 новый тест: подтверждено по лимиту и поверхности (115 строк кода, обращение к типу есть), фактов 5 (в пределах 3-8), но не 6, как названо в отчёте (см. 7.2).

## Классификация MISSING, сводка

- 26e73238: missing 11: а 2, б 9, в 0, г 0.
- 51f8f182: missing 105: а 0, б 80, в 0, г 25.
- fcf7bf81: missing 54: а 22, б 32, в 0, г 0.
- 04839a5f: missing 47: а 1, б 9, в 0, г 37 (артефакт скрипта: строки с префиксом host. остались в фиче без изменений).
- c641bb23: missing 52: а 3, б 49, в 0, г 0.
- 983018ea: missing 13: а 4, б 5, в 0, г 4.
- 7bc335b0: missing 36: а 1, б 16, в 19, г 0.

## Сторонние находки

- Учёт снятых пересылок в T7 разошёлся по отчётам: исполнитель пишет «снято 33 закрытых пересылки», ведущий в разборе называет «четыре снятых мёртвых пересылки» из 14 несовпавших строк, по cc MISSING 36, из них строки-пересылки 19. На код не влияет (тела и поверхности сверены), но числа в текстах несопоставимы.
- Числа View в отчётах задач несопоставимы напрямую (pg4: 2286 -> 2296; lf3: 2345 -> 2351; in1: 2334 -> 2347; af5: 2351 -> 2357): задачи ветвились от разных баз и сливались волнами; итоговую сумму даёт только независимый прогон.

## Независимый прогон

(заполняется после прогона)
- bash /c/work/dancelab/.pm/copy_check.sh c80f t80f: build exit 0, test exit 0, ошибок и предупреждений нет.
- Core: Passed! 1085, Skipped 2 (ожидание брифа совпало).
- Capture: Passed! 93 (совпало).
- Voice: Passed! 22, Skipped 1 (совпало).
- View: Passed! 2475, Skipped 0 (совпало).
- Отказов 0. Все четыре числа совпали с ожиданием брифа.

## Итоги

- Подтверждено: 41 из 49 пунктов.
- Неверно или неточно: 5: 2.2 (число «до 686» для PreGameChrome.Login.cs, по cc 661 -> 661), 3.1 (звёздочка у нового файла тестов, 325 строк кода), 3.6 (RecordsLibrary.cs есть в коммите, вопреки пункту разбора ведущего), 3.7 (тестовый файл 325 строк кода при лимите 200), 7.2 (6 фактов в отчёте против 5 в файле и cc).
- Не подтвердил: 2: 2.1 (звёздочки у PreGameChrome.cs и PreGameChrome.Login.cs, текущие 231 и 222 строк кода выше нормы), 6.1 (звёздочка у части класса MainWindow.cs, текущие 399 строк кода).
- Не применимо: 1: 6.7 (тестовых файлов в коммите нет, отклонение принято ведущим).
- Независимый прогон: пройден, все четыре числа совпали с ожиданием брифа, отказов 0.


## Разбор ведущего (20:18 мск)

Отчёт критика прочитан целиком. Независимый прогон в копии партии зелёный: Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2475, отказов 0. Дефектов кода не найдено. По неверным и неподтверждённым пунктам:

- 2.1 (PreGameChrome.cs и PreGameChrome.Login.cs 231 и 222 на момент проверки): главный файл доведён до нормы задачей T111f8pg5b (172 строки кода), часть входа идёт задачей T111f8lg3. Известное открытое состояние.
- 6.1 (MainWindow.cs 399): цепочка держателей состояния запускается (решение ведущего 20:11 мск). Известное открытое состояние.
- 2.2 (число «до» 686 для PreGameChrome.Login.cs): копия исполнителя была начата до слияния соседней задачи, изменившей этот файл; по родителю коммита 661. Неточность отчёта, не кода.
- 3.1 и 3.7 (новый файл тестов ProfilesLibraryTests.cs 325 строк кода): принятая неточность той задачи; позднее файл разрезан задачей T111f8tf2, на текущей ветке в норме.
- 3.6 (образец RecordsLibrary.cs «отсутствует в копии»): в копии исполнителя файла ещё не было, в коммите слияния он есть. Формулировка разбора ведущего относится к копии, а не к коммиту.
- 7.2 (в отчёте шесть фактов, в файле пять): неточность старого отчёта (коммит перенесён целиком, как в копии исполнителя); записана в список неточностей итогового отчёта.
- Сторонние находки о несопоставимых числах снятых пересылок и чисел тестов вида у задач с разных баз: верно; итоговую сумму даёт независимый прогон.

Вывод: партия 80f принята, исправлений кода не требуется.
