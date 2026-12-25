# Второй контур, партия 79h

Дата: 2026-12-25. Копия: C:/work/dancelab-wt/c79h (main 881ab7bf). Бриф: C:/work/dancelab/.pm/briefs/crit-79h.md.
Сверка по версиям файлов на коммитах задач, не по рабочему дереву: после задачи 1 чужая задача T111f5d2z1 (af3f022b) меняла PlayerFlow.PreGame.Login.cs, после задачи 7 чужая задача T111f8sr15 (881ab7bf) меняла MainWindow.cs и Regression.

## Строка 1: T111f4j, вход вдвоём (8a434997)

1.1 Спека-код: подтверждено. 12 строк шага Login.Duo таблицы «Вход (экран Login)» (specs/player/trial-pregame-states.md:289-300 на коммите) есть в src/DanceLab.Core/Flow/PlayerFlow.PreGame.Login.cs:151,154,156,160-166,168,172,175-176,179-180 с теми же командой, условием, целью и действием: SlotAccept на Login.Duo, SlotProfile на Profiles, SlotNewProfile на ProfileEdit.DuoNew, Solo с четырьмя вариантами (DuoSoloTutorialDue на Tutorial.Point, DuoSoloSceneCheckNoScreen на SceneCheck.NoScreen, DuoSoloSceneCheckWanted на SceneCheck.Point1, без условия на Menu), Play на «Вход» (AfterLogin), AskSolo на Login.Duo, Confirm на Duo.VoiceYes, Cancel на Duo.VoiceNo, LoginOutcome с RitualBodiesLost на Login.Counting с действием Login.DuoLost. Цели «Profiles.DuoSlot» и «Вход» в коде целью экрана без шага и псевдоцелью AfterLogin (flow.cs:154, 168, 192-201): правило «шаг по данным читателя», то же поведение.
1.2 Регистрации: подтверждено. tools/player_trial/MainWindow.Flow.Login.cs:186-203 регистрируют и 210-227 реализуют те же методы окна: EnterDuo (210), EnterSolo (211, 187), AcceptDuoSlot (212, 188), OpenDuoSlotProfiles (213, 189), OpenDuoSlotNewProfile (214, 190), EnterDuoMode (215, 191-192), DeclineDuoConfirm (216, 193), AskSolo (224, 200), ApplyDuoAnswer (225-226: VoiceYes/VoiceNo зовут ApplyDuoAnswer(null, true/false)), DuoLost (227, 203).
1.3 Гварды: подтверждено. reg.cs:107-113: DuoSoloTutorialDue, DuoSoloSceneCheckNoScreen, DuoSoloSceneCheckWanted читают login.DuoSlotProfilePinned(SideOf(...)), Profiles.TutorialDue(), session, scene.Screen; RitualBodiesLost сравнивает step.Command.TargetId с RitualOutcomes.BodiesLost; присвоений в лямбдах нет. Имена-константы: src/DanceLab.Core/Flow/PreGameGuards.Login.cs:40-49.
1.4 Тесты Core: подтверждено. В коммите 6 атрибутов Fact/Theory в новом tests/DanceLab.Core.Tests/PlayerFlowPreGameLoginDuoStepRowsTests.cs, 0 добавленных в изменённых PlayerFlowPreGameLoginRowsTests.cs и PlayerFlowTableSnapshot.cs; в отчёте: «Новые факты ядра: 6» (T111f4-login-duo-steps.md:140).

## Строка 2: T111f8vw1 (27978aec)

2a подтверждено. split_check old2 (1438 строк) vs MainWindow.cs + FinalScreenView.cs + SensorPanelView.cs: missing 90, из них 13 комментариев и 77 кода; все 77 механические: поля-элементы стали закрытыми полями подвида с подчёркиванием (_card, _front, _top, _stats, _noSensor, _total, _retryButton, _closeButton, _soloStack, _duoGrid, _duoNames/Titles/Bigs/Stats, _duoDuration, _sceneView), кисти Text/RingIdle переданы параметрами конструктора (text/ringIdle), локаль var main = mainArea снята (3 использования переписаны на mainArea, четвёртое ушло в BuildPanel(views, mainArea)); выражения те же. Изменения поведения нет.
2b подтверждено. 106 членов public/internal старого MainWindow есть в новом с теми же именами, типами и доступностью (проверка поверхности: not found 0).
2c подтверждено. locfile на коммите: MainWindow.cs 917 (в брифе 917), FinalScreenView.cs 143, SensorPanelView.cs 67; все новые файлы не длиннее 200.
2d подтверждено. grep по tools src tests: class FinalScreenView: 1, class SensorPanelView: 1.
2e подтверждено. FinalScreenViewTests 4 + SensorPanelViewTests 4 = 8 фактов, каждый файл в пределах 3-8; в отчёте: 2119 на 2127, рост ровно 8 (T111f8vw1-final-sensor-views.md:47, 53).

## Строка 3: T111f8sl33 (109d0a0d)

3a подтверждено. split_check old3 (274 строки) vs ProfilesFeature.cs + три интерфейсных файла: missing 1, и это строка комментария, расширенная пометкой о выносе (пара видна в surplus); surplus 40: шапки (using, namespace, скобки) трёх новых файлов.
3b подтверждено. 19 членов public/internal старого ProfilesFeature остались в новом (not found 0); интерфейсы объявлены по одному типу в Features/IProfilesView.cs (16 строк кода), IProfilesHost.cs (13), IProfilesActions.cs (15). Бриф формулировал «в файле фичи»: фактически интерфейсы в отдельных файлах рядом, что соответствует списку файлов коммита и отчёту исполнителя.
3c подтверждено. locfile: ProfilesFeature.cs 194, интерфейсы 15/13/16.
3d подтверждено. Каждое имя interface IProfilesView/IProfilesHost/IProfilesActions встречается 1 раз.
3e подтверждено. Новых тестов нет: в коммите нет файлов tests/; в отчёте: новых тестов нет, перенос существующих типов (образец T111f8sl23).

## Строка 4: T111f8sl36 (d3f64f9b)

4a подтверждено. split_check old4 (447 строк) vs пять новых файлов: missing 70, из них 1 комментарий и 69 кода; все 69 механические по карте брифа: поля окна читаются через host. (host.SceneSetupActive, host.SceneSetupClock, host.SceneSetupHintReady, host.Scene, host.Session, host.GesturesFrozen, host.Stage), шаги через pointsStep.UpdateSceneSetupUi()/pointsStep.StepSceneSetupPoints(), placeStep.StepSceneSetupPlace(), roundState.SceneSetupPauseOver(), тексты через SceneSetupTexts.PlaceName(host.SceneSetupPlace); helper StepOfCurrentSceneDiagonal заменён тем же выражением SceneSetupDiagonal.StepOf(host.Scene.DiagonalIn) (old4a:202); пять полей фичи (preGame, journal, sceneSetupAccept, sceneCheck, flow) уехали полями/параметрами частей с теми же телами (например sceneSetupAccept теперь поле SceneSetupFinishExit.cs:17), снятая пересылка SayDebug заменена своей в SceneSetupStartSteps.cs. Изменений поведения нет.
4b подтверждено. 41 член public/internal старой фичи остался (not found 0); снятые 10 пересылок и 5 полей: private, открытую поверхность не трогают.
4c подтверждено. locfile: SceneSetupFeature.cs 123 (в брифе 123), SceneSetupStartSteps.cs 132, SceneSetupTickRouter.cs 66, SceneSetupFinishExit.cs 36, Scene3dUserFeed.cs 39.
4d подтверждено. Четыре имени типов встречаются по 1 разу.
4e подтверждено. Атрибуты Fact/Theory: StartSteps 8, TickRouter 7, FinishExit 3, Scene3dUserFeed 4, сумма 22 = заявлено 22 (T111f8sl36-scene-setup-feature-two.md:26-33); каждый файл в пределах 3-8.

## Строка 5: T111f8sl38 (363805f9)

5a подтверждено. split_check old5 (543 строки) vs GameChrome.cs + три partial-файла: missing 0, перенос слово в слово; surplus 34: шапки файлов, using, namespace и объявления partial-класса.
5b подтверждено. 75 членов public/internal старого GameChrome есть в объединении четырёх файлов (not found 0).
5c подтверждено. locfile: GameChrome.cs 195 (в брифе 195), PauseMenu 37, Layout 29, Overlays 31.
5d подтверждено. Новых типов нет: файлы-части одного partial-класса GameChrome.
5e подтверждено. Тестов нет по брифу; в коммите нет файлов tests/.

## Строка 6: T111f8vw2 (167770a7)

6a подтверждено. split_check old6 с 27978aec (1311 строк) vs MainWindow.cs + DuoScreenView.cs + HudShellView.cs: missing 89, комментариев нет, 89 строк кода. Классы строк: 65 механических переименований по карте брифа (duoViews на _duoViews, duoLeftZone на _leftZone, duoRightZone на _rightZone, zoneGhostLeft на _ghostLeft, zoneGhostRight на _ghostRight, duoDividerLayer на _dividerLayer, playAreaHost на _playAreaHost, playArea на _playArea, playRoot на _playRoot, preGame.Root на preGameRoot, gestureOverlay.Root на gestureOverlayRoot, ApplyPlayArea() на playAreaChanged() через делегат Action: HudShellView.cs:31 и 57); 4 переходника с прежними именами и доступностью (playRoot => hudShell.PlayRoot, DuoZoneGhostLeft/Right => duoScreen.ZoneGhostLeft/Right, Content = hudShell.PlayAreaHost); 20 строк: расширения private на internal чужих задач T111f8sr в интервале 27978aec..167770a7 (в новых строках комментарии // internal: Regression/...), к разбору задачи 6 не относятся; то же расширение у enum DuoDemoMatchKind (MainWindow.cs:336 на коммите). Порядок детей playRoot прежний: bars, game.Top, game.Bottom, mainArea (HudShellView.cs:35, 38, 41, 42); пришивка bars в конструкторе подвида до первого добавления (34-35). Изменений поведения в переносе нет.
6b подтверждено. 105 из 106 членов public/internal старого MainWindow на месте с теми же именами и доступностью; единственный not found: profilesPath, setter изменился private на internal (чужая задача интервала, комментарий // internal: Regression/PreGameLoginRegression).
6c подтверждено. locfile: MainWindow.cs 852 (в брифе 852), DuoScreenView.cs 80, HudShellView.cs 37.
6d подтверждено. DuoScreenView: 1, HudShellView: 1.
6e подтверждено. DuoScreenViewTests 4 + HudShellViewTests 4 = 8 фактов = заявлено в брифе 8 и в отчёте «Всего 8 новых фактов» (T111f8vw2-duo-hud-views.md:47).

## Строка 7: T111f8fx3 (e4ce2d82)

7.1 подтверждено. Число Assert( до (e4ce2d82~1) и после равно во всех 12 файлах: 9/9, 12/12, 20/20, 27/27, 63/63, 22/22, 17/17, 13/13, 13/13, 22/22, 6/6, 7/7; совпадает с таблицей отчёта.
7.2 подтверждено. git diff коммита: 20 правок только разрешённых видов: using добавлены в 9 файлах и 2 сняты (System.Threading.Tasks после синхронизации Run), async/Task: 2 раза public async Task Run стал public void Run и 1 раз void стал async Task, await снят в 2 вызовах и добавлен в 1, window.WindowState в 2 строках, MainWindow.PreviewSessionDirCount в 1 строке. Строк текстов проверок в дифе нет.
7.3 подтверждено. В коммите ровно 12 файлов tools/player_trial/Regression/, новых файлов нет.

## Пункт 8: независимый прогон

8 подтверждено. bash /c/work/dancelab/.pm/copy_check.sh c79h t79h: exit 0; ошибок сборки 0, предупреждений 0; строки Passed!: DanceLab.Core.Tests 1083 всего (Passed 1081, Skipped 2), DanceLab.Capture.Tests 93, DanceLab.Voice.Tests 23 всего (Passed 22, Skipped 1), DanceLab.View.Tests 2185; Failed 0 (.pm/run79h.log).

## Сверка дельт DanceLab.View.Tests (2127 на 2185)

- База 2127 уже содержит тесты задачи 2: отчёт vw1 даёт 2119 на 2127 (рост 8), файлы FinalScreenViewTests (4) и SensorPanelViewTests (4) на месте. Поэтому между 2127 и 2185 считают задачи sl34, d2z1, sl37, sl35, sl36, vw2: отчёты дают 17+1+7+4+22+8 = 59, факт 2185-2127 = 58.
- Фактические атрибуты Fact/Theory в дифах коммитов: sl34 (b83182bd) 16 добавлено, 0 удалено (DuelZoneViewsTests 6, VoicePhrasePillTests 5, FinalResultsViewTests 5); d2z1 (af3f022b) 1; sl37 (b3a30857) 7; sl35 (ee231c1f) 4; sl36 (d3f64f9b) 22; vw2 (167770a7) 8. Сумма 58: совпадает с фактом.
- Завышает на единицу отчёт T111f8sl34: «рост ровно 17 = 6 + 5 + 6» (T111f8sl34-game-chrome-three.md:63); в FinalResultsViewTests фактически 5 атрибутов, а не 6.

## Сторонние находки (вне перечня)

- Мёртвая пересылка tools/player_trial/Features/LoginFeature.cs:121 (private void EnterDuo() => host.EnterDuo()): вызовов нет, в файле имя встречается только в объявлении и комментариях (45, 541, 544). Отмечена и в отчёте vw2 (dead_fwd2: unused 1). К задачам партии не относится.
- Расширения доступности private на internal в MainWindow.cs чужими задачами T111f8sr в интервале между коммитами 27978aec и 167770a7 (около 20 строк с комментариями // internal: Regression/...): при сравнении старого и нового файла выглядят как изменения исходника, к разборам задач 2 и 6 отношения не имеют.

## Итог

Подтверждено: 33 из 33 пунктов перечня (1.1-1.4, 2a-2e, 3a-3e, 4a-4e, 5a-5e, 6a-6e, 7.1-7.3, пункт 8).
Неверно или неточно: два места в отчётах исполнителей, на исход проверки не влияют: T111f8sl34 заявляет 17 новых фактов, фактически 16 (см. сверку дельт); T111f8vw2 по файлам пишет DuoScreenViewTests «5 фактов», фактически 4 (сумма 8 верна).
Пропущено: нет.
