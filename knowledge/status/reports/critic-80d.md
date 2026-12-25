# Второй контур, партия 80d

Дата: 25.12.2026. Копия: C:/work/dancelab-wt/c80d. Отчёты скрипта: .pm/cc_<коммит>.txt и .pm/cc_<коммит>_split.txt (семь коммитов).

## Проверка по строкам таблицы

### 1. f572ca3c, T111f8st1
1: подтверждено: новые файлы без звёзд (StartupPlanTests 60, StartupProfilesTests 42, ShotBeams 68, StartupPlan 38, StartupProfiles 25, cc_f572ca3c.txt:7-14); исходник MainWindow.Startup.cs 756->674* сейчас 170 (locfile), цепочка довела; звезда на MainWindow.cs 689: файл не дробился (только internal у voiceFrozen), размер прежний.
2: подтверждено: отчёт и ведущий: 756->674, 38/25/68, факты 6+4=10 = строка «test facts delta 10» (cc:16).
3: подтверждено: cc:18 «pairs 134, same 5, wsonly 0, differs 11».
4: подтверждено: missing 10: а=2 (gesturesFrozen, shotDrivers: private->internal, surplus-строки 45-46), б=8 (вычисления плана и профилей уехали в StartupPlan.From / StartupProfiles.Load с заменой RepoRoot()->repoRoot и DuoDemoProfiles()->duoDemoProfiles; лучи в ShotBeams.Apply с window./MainWindow.: surplus 49-50, 62-70); в=0, г=0.
5: подтверждено: ShotBeams, StartupPlan, StartupProfiles: unique (cc:21-23).
6: подтверждено: voiceFrozen MainWindow.cs:568 internal на коммите (в родителе private), gesturesFrozen 1013 private -> 895 internal, shotDrivers 1027 private -> 909 internal, DriveSceneSetupLowShot SceneSetup.cs:81 private -> internal; DriveGestures и GesturePointAt уже internal в родителе (Regression/Drivers.cs:55,65); размеры ведущего совпадают со скриптом; порог по журналам и прогон снимков: не подтвердил (журналы и прогон вне копии).
7: подтверждено: StartupPlanTests 60 строк, 6 фактов; StartupProfilesTests 42 строки, 4 факта; оба зовут новый тип (вхождений 18 и 6); ShotBeams без нового теста: объяснено в отчёте (работа с живым окном, снимки состояний ведёт ведущий).

### 2. 707a43da, T111f8lf1
1: подтверждено: новые файлы без звёзд (LoginSoloStepTests 196, LoginSoloStep 181); LoginFeature.cs 652->533* сейчас 193 (locfile), цепочка довела.
2: неверно: 652->533 и 181 совпадают со скриптом, факты 5 совпадают; размер теста: отчёт (таблица «Сделано») и ведущий называют 199, скрипт даёт 196 (cc_707a43da.txt:7; locfile по git show 707a43da:tests/DanceLab.View.Tests/LoginSoloStepTests.cs = 196).
3: подтверждено: cc:13 «pairs 166, same 12, wsonly 0, differs 12».
4: подтверждено: missing 53: а=4 (заголовок класса дополнен ILoginRitualCount, surplus:65; поле ritualCount без readonly, LoginFeature.cs:51 на коммите; RitualEnter и RitualRemeasured получили параметр-делегат, surplus:166,168), б=2 (EnterAs(...)->enterAs(...), surplus:167; FinishRemeasure()->finishRemeasure(), surplus:169), г=47 (строки 4-50: приватные пересылки и две строки тела, оставшиеся в LoginFeature.cs:81-89,122-125,188 или переехавшие в LoginSoloStep.cs:60-76,118 слово в слово; счётчик путается на дублях «фича+шаг»; проверено циклом по всем 45 именам: у каждого имя осталось в фиче или шаге); в=0.
5: подтверждено: LoginSoloStep: unique (cc:16).
6: подтверждено: делегаты у RitualEnter/RitualRemeasured (surplus:148-149: переходники фичи передают EnterAs и FinishRemeasure); readonly снят (LoginFeature.cs:51 «private LoginRitual ritualCount»); замечание ведущего о неиспользуемых profilesFactory/Profiles шага: LoginSoloStep.cs:34,39: определения, чтений свойства Profiles внутри шага нет (тик читает host.Profiles, строки 61 и 129); порог по журналам: не подтвердил (вне копии).
7: подтверждено: LoginSoloStepTests 196 строк, 5 фактов, зовёт LoginSoloStep (11 вхождений).

### 3. 573af7bc, T111f8du2
1: подтверждено: новые файлы без звёзд (DuoLayoutView 118, DuoZoneRenderer 106, тесты 137 и 137); MainWindow.Duo.cs 322->216* сейчас 126 (du3 довёл).
2: подтверждено: 322->216, 118, 106, факты 4+4=8 (cc:7-13); ведущий те же числа.
3: подтверждено: cc:15 «pairs 187, same 5, wsonly 0, differs 24».
4: подтверждено: missing 22: б=20 (DuoAttemptOn()->duoAttemptOn(), uiMode->uiMode(), videoOk->videoOk(), game.SetDuoScreen->setDuoScreen, ApplyVideoLayout->applyVideoLayout, game.SetZoneScore->setZoneScore, zoneGhostLeft.SetUser(null,null)->clearZoneGhostLeft(), game.SetZoneLost->setZoneLost, track.Sample->currentTrack.Sample, ghostLen->ghostLen(), PlayerBySide->playerBySide, CoverageOk->coverageOk, DuoLostHintSec->duoLostHintSec: surplus 116-163), г=2 (заголовки UpdateDuoLayout и UpdateZones остались с прежними сигнатурами, тела заменены переходниками к ленивым подвидам: surplus 52, 60); а=0, в=0.
5: подтверждено: DuoLayoutView, DuoZoneRenderer: unique (cc:18-19).
6: подтверждено: DuoLostHintSec это private const double окна (MainWindow.cs:388 на коммите), замена на параметр ничего не меняет; SetZoneLost/SetZoneScore в IAttemptView отсутствуют (git grep на коммите пуст): два делегата оправданы; трек читается один раз в локальную (surplus 152); порог по журналам и снимки: не подтвердил (вне копии).
7: подтверждено: DuoLayoutViewTests 137 строк, 4 факта; DuoZoneRendererTests 137 строк, 4 факта; зовут свои типы.

### 4. 5d708113, T111f4k2
1: подтверждено с оговоркой: новых файлов нет (added 0); звёзды на MainWindow.Input.cs 692, PreGameChrome.Login.cs 661, PreGameChrome.cs 530: крупные до задачи (703/686/534 «до» в таблице скрипта); тест PlayerFlowPreGameLoginStepRowsTests.cs 185->207: выше 200, перерасход 7 строк признан в отчёте, ответа «необходимо ли?» нет.
2: неверно: после-числа совпадают почти везде, но до-числа таблицы исполнителя не совпадают со скриптом на большинстве строк (PreGameGuards.Login 11 против 18; PlayerFlow.PreGame.Login 141 против 145; Screens 79 против 77; PlayerFlow 122 против 123; TableSnapshot 73 против 69; SnapshotTests 119 против 108; Bridges 49 против 54; Back 118 против 112; BridgeTests 152 против 150; StepRows 176 против 185; FlowCoordinator 122 против 123; PreGameChrome.Login 681 против 686; VoiceYes 52 против 53; BridgeTests 91 против 93; OutcomeTests 121 против 115; GestureHead 90 против 99; LoginRowStability 132 против 140; LoginDuoConfirm 88 против 94; RitualProfilesRegression 152 против 151; MainWindow.Input 704 против 703); FlowModel.cs в отчёте «67 -> 70», в скрипте «70 -> 67» (направление перепутано); MainWindow.Flow.Login.cs «после 137» в отчёте против 134 в скрипте. Причина: таблица замерена на промежуточных состояниях трёх исполнителей, скрипт мерит финальный коммит (родитель 08a53346). Число фактов: дельта скрипта -7 = -3 (Core: снято 5, добавлено 2, как в отчёте) + -4 (View: BridgeTests 2->0, OutcomeTests 4->3, FlowCoordinatorTests 8->7: в теле отчёта по секциям сходится); строка subject «снят 1 факт» описывает только доделку k2c и без контекста вводит в заблуждение. Ведущий: PreGameChrome.Login 686->661 и MainWindow.Input 703->692 совпадают со скриптом; PlayerFlow.PreGame.Login «141 -> 149» и FlowCoordinator «122 -> 120»: до-числа не совпадают (145 и 123).
3: подтверждено: cc:45 «pairs 845, same 118, wsonly 0, differs 77».
4: не применимо: слово в слово не запускалось: новых типов 0 (cc:47 «word-for-word check not run ... new types 0»), MISSING нет.
5: подтверждено: новых типов нет, проверка уникальности пуста.
6: подтверждено: клетки Confirm/Cancel под условием DuoConfirmOffer стоят на шагах Counting и Question (PlayerFlow.PreGame.Login.cs:90-98, регистрация условия MainWindow.Flow.Login.cs:106); строка экрана Login с мостами снята (PlayerFlow.Screens.cs: остались только комментарии о снятии); свойство FlowEdge.Bridge снята (FlowModel.cs: 0 вхождений; FlowCoordinator.cs:12 комментарий «выполняется всегда», условия if с edge.Bridge нет); пометка по приставке Legacy снята (PlayerFlow.cs: только комментарии); шесть присваиваний HeadAnswer сняты (PreGameChrome.Login.cs: остались только сбросы :394, :749); четыре события сняты (PreGameChrome.cs: только комментарий :398-399); регистрации LegacyHeadYes/LegacyHeadNo сняты (MainWindow.Input.cs: 0 вхождений); регрессии переписаны (DuoLoginHeadAnswersRegression.cs:56 LoginStep() == ..., в DuoLoginConfirmRegression.cs HeadAnswer в коде нет). Порог по журналам и прогон с окном: не подтвердил (вне копии).
7: не применимо: новых типов и новых тестовых файлов нет (added 0).

### 5. bf5ccb42, T111f8pr1
1: подтверждено: новые файлы без звёзд (ProfileEditorView 199, ProfileDeleteView 88, тесты 196 и 109); PreGameChrome.Profiles.cs 586->483* сейчас 165 (locfile), цепочка довела.
2: неточно: скрипт: 586->483, 199, 88, 196, 109, факты 9; ведущий совпадает со скриптом; таблица исполнителя в трёх строках на 1-2 строки меньше замера скрипта (ProfileEditorView 197 против 199, ProfileDeleteView 87 против 88, ProfileEditorViewTests 195 против 196); шапка того же отчёта называет 483/199/88/196/109: совпадает со скриптом.
3: подтверждено: cc:15 «pairs 263, same 10, wsonly 0, differs 27».
4: подтверждено: missing 60: а=4 (поля deleteProfileId, editorColorIndex, editBack, editBackCloses переехали в подвиды с private на internal: surplus 164, 234-236), б=47 (ProfileById->profileById, SetBand->setBand с массивом, SetStatusLine->setStatusLine, bandButtons->bandButtons(), ProfilePalette->profilePalette, ColorBrush->colorBrush, editorNameField с проверкой null заменён на editorNameField() с образцом, ProfileDeleted?.Invoke->profileDeleted, Show->show, editingProfileId = null->setEditingProfileId(null): surplus 204-305), г=9 (заголовки RebuildProfileEdit, RebuildProfileColours, RebuildProfileDelete, ConfirmProfileDelete, CancelProfileDelete, SaveEditorFromBand, PickEditorColour, CancelEditor, UpdateSaveAvailability остались с прежними сигнатурами, тела заменены переходниками к ленивым profileEditor/profileDelete: surplus 96-104); в=0.
5: подтверждено: ProfileEditorView, ProfileDeleteView: unique (cc:18-19).
6: подтверждено: BuildEditorContent остался в классе (PreGameChrome.Profiles.cs:421 на коммите) и передан делегатом (surplus 130, поле buildEditorContent surplus 226); loginDuoCreateMode только чтение (Func<bool>, surplus 230); params у делегата полосы снят (grep params в ProfileEditorView пуст; setBand = Action<bool, BandItem[]>, surplus 153); null-условные операторы (surplus 279, 299, 305); локальная переменная вместо двойного чтения идентификатора (surplus 267-269); порог: не подтвердил (вне копии).
7: подтверждено: ProfileEditorViewTests 196 строк, 6 фактов; ProfileDeleteViewTests 109 строк, 3 факта; зовут свои типы (4 вхождения каждый).

### 6. 200cbfa9, T111f8pgn1
1: подтверждено: новые файлы без звёзд (ScreenPaging 150, тест 175); PreGameChrome.Navigation.cs 259->174: в норме уже на коммите.
2: подтверждено: 259->174, 150, тест 175, факты 8 (cc:7-11); ведущий те же числа.
3: подтверждено: cc:13 «pairs 129, same 2, wsonly 0, differs 30».
4: подтверждено: missing 19: а=1 (заголовок класса дополнен IScreenPagingHost: surplus 28), б=18 (шесть сбросов страниц уехали в ResetOnShow с заменой stylesPage->StylesPage и т.д.: surplus 98-104, в Show одна строка paging.ResetOnShow(screen): surplus 34; двенадцать return-границ уехали в ScreenPaging с чтением через поверхность хоста: surplus 86-97); в=0, г=0.
5: подтверждено: ScreenPaging: unique (cc:16).
6: подтверждено: HeadAnswer = (null, null) в Show не тронута (PreGameChrome.Navigation.cs:138 на коммите); выбор поверхности-интерфейса вместо 26 делегатов: IScreenPagingHost на 20 членов (surplus 61-81, явные реализации 42-60); порог: не подтвердил (вне копии).
7: подтверждено: ScreenPagingTests 175 строк, 8 фактов, зовёт ScreenPaging (13 вхождений).

### 7. c577ec43, T111f8du3
1: подтверждено: новые файлы без звёзд (DuoEntryOps 144, тест 167); MainWindow.Duo.cs 216->126: в норме на коммите.
2: подтверждено: 216->126, 144, тест 167, факты 6 (cc:7-11); ведущий те же числа.
3: подтверждено: cc:13 «pairs 156, same 5, wsonly 0, differs 10».
4: подтверждено: missing 33: а=1 (заголовок класса дополнен IDuoEntryHost: surplus 45), в=3 (duoRitualMeasures, FindPlayerByBody, OtherPlayer сняты: в MainWindow.Duo.cs на коммите их нет, осталась явная реализация IDuoEntryHost.DuoRitualMeasures с комментарием о снятии пересылки, строка 178; однофамильцы только в другом типе: DuoAttemptRunner.cs:99,138,144 и его тестах), б=25 (duoSlotProfiles->DuoSlotProfiles, duoRitualMeasures->DuoRitualMeasures, duo = true->Duo = true, playersCount = 2->PlayersCount = 2, duoPlayers->DuoPlayers, loginSlots->LoginSlots, track?->Track?, profiles->Profiles, preGame.SetProfiles(profiles)->SetProfiles(Profiles), remeasureProfileId = null->RemeasureProfileId = null, enum с квалификатором MainWindow.DuoDemoMatchKind: surplus 94-121), г=4 (заголовки DemoDuoMatch, EnterDuo, DuoHeaderText, FillDemoPlayer остались с прежними сигнатурами, тела заменены переходниками к ленивому duoEntryOps: surplus 48-51).
5: подтверждено: DuoEntryOps: unique (cc:16).
6: подтверждено: SetProfiles на поверхности хоста (IDuoEntryHost.SetProfiles: surplus 83; окно реализует строкой preGame.SetProfiles(profiles): surplus 63); сняты три пересылки без читателей (см. п.4, код на коммите подтверждает); порог: не подтвердил (вне копии).
7: подтверждено: DuoEntryOpsTests 167 строк, 6 фактов, зовёт DuoEntryOps (4 вхождения).

## Классификация строк MISSING (сводка)

- Задача 1 (10): а=2, б=8, в=0, г=0.
- Задача 2 (53): а=4, б=2, в=0, г=47 (пересылки, оставшиеся в фиче или переехавшие в шаг слово в слово; место каждой проверено на коммите).
- Задача 3 (22): а=0, б=20, в=0, г=2 (два заголовка-переходника к ленивым подвидам).
- Задача 4: MISSING нет (проверка не запускалась, новых типов 0).
- Задача 5 (60): а=4, б=47, в=0, г=9 (девять заголовков-переходников к ленивым подвидам).
- Задача 6 (19): а=1, б=18, в=0, г=0.
- Задача 7 (33): а=1, б=25, в=3 (проверено снятием: git grep -w на коммите даёт только однофамильцев DuoAttemptRunner), г=4 (четыре заголовка-переходника).
Класс (г) нигде не оставил необъяснённых строк: все заголовки класса (г) сохранили сигнатуру и стали однострочным переходником к ленивому экземпляру нового типа.

## Сторонние находки (вне перечня)

- PreGameChrome.cs сейчас 231 строка кода, MainWindow.cs 399 (оба выше 200): не были исходниками задач этой партии, звёзды существовали до; фиксация для следующих шагов.
- В отчёте T111f8st1 раздел «Правки» плана называет строки gesturesFrozen/shotDrivers 1013/1027, раздел «Сделано»: 895/909; по коду на коммите верны 895/909 (опечатка в одном разделе отчёта).
- Тест PlayerFlowPreGameLoginStepRowsTests.cs 207 строк (выше 200, перерасход 7 строк): отмечен в п.1 задачи 4, ответ «необходимо ли?» в отчёте не дан.

## Независимый прогон

(заполняется после прогона)
Прогон: bash /c/work/dancelab/.pm/copy_check.sh c80d t80d. build exit 0 (без предупреждений), test exit 0, отказов 0. Четыре строки Passed!:
- Passed! - Failed: 0, Passed: 1085, Skipped: 2 - DanceLab.Core.Tests.dll (ожидание: 1085, 2 пропуска): совпало.
- Passed! - Failed: 0, Passed: 93, Skipped: 0 - DanceLab.Capture.Tests.dll (ожидание: 93): совпало.
- Passed! - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll (ожидание: 22, 1 пропуск): совпало.
- Passed! - Failed: 0, Passed: 2475, Skipped: 0 - DanceLab.View.Tests.dll (ожидание: 2475): совпало.

## Итог

Подтверждено: 44 пункта из 49 (из них п.1 задачи 4 с оговоркой о тесте в 207 строк, п.6 задач 1-7 частично: пороги по журналам ведущего вне копии не проверяемы).
Неверно или неточно: п.2 задачи 2 (размер теста 199 в отчёте против 196 у скрипта); п.2 задачи 4 (до-числа таблицы исполнителя систематически не совпадают со скриптом, у FlowModel.cs направление перепутано, у MainWindow.Flow.Login.cs после-число 137 против 134; число фактов в теле отчёта сходится, строка subject «снят 1 факт» вводит в заблуждение); п.2 задачи 5 неточно (три строки таблицы на 1-2 строки меньше скрипта, шапка отчёта верная).
Пропущено: ничего из перечня; пороги по журналам ведущего (check_log.cjs) и прогоны с окном и снимками вне копии: не проверяемы вторым контуром.


## Разбор ведущего (20:20 мск)

Отчёт критика прочитан целиком. Независимый прогон в копии партии зелёный: Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2475, отказов 0. Дефектов кода не найдено. По неверным и неточным пунктам (все относятся к числам в старых отчётах, не к коду):

- п.2 задачи 2 (LoginSoloStepTests 199 в отчёте против 196 по счётчику), п.2 задачи 5 (три строки таблицы на одну-две строки меньше счётчика, шапка отчёта верная), сторонняя находка по T111f8st1 (номера строк в разделе «Правки» плана): неточности старых отчётов, записаны в список неточностей итогового отчёта.
- п.2 задачи 4 (T111f4k2): таблица размеров исполнителя мерялась на промежуточных состояниях трёх исполнителей, поэтому числа «до» не совпадают с замером по коммиту; направление для FlowModel.cs перепутано; строка темы коммита «снят 1 факт» описывает только последнюю доводку, снято семь. Числа самого ведущего по двум файлам тоже взяты с промежуточного состояния (PlayerFlow.PreGame.Login и FlowCoordinator). Код правильный: все «после»-числа и число фактов сходятся. Записано в список неточностей итогового отчёта.
- п.1 задачи 4: тест строк шага входа был длиннее нормы на семь строк; позднее он разрезан на файлы задачей T111f8tf1, на текущей ветке в норме.
- п.6 по всем строкам (пороги по журналам ведущего и прогоны с окном вне копии): эти доказательства ведущего лежат в его папке скриптов и в прогонах с окном, второй контур их не повторяет по брифу. Не дефект.

Вывод: партия 80d принята, исправлений кода не требуется.
