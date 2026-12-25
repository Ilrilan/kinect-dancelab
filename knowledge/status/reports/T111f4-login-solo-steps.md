# T111f4 (вход без вдвоём): шаги экрана Login

Статус: код готов, сборка и прогон пройдены (исполнитель T111f4, шаг первый).

## Ход работы

- Прочитан бриф, факты кода (facts-t111f4-login-solo.md, разделы 1-4), контракт (таблица «Вход (экран Login)», поправка 25.12.2026 08:45).
- Изучены образцы: строки шагов и tutorialSkip (PlayerFlow.PreGame.Misc.cs), условия SceneSolved* и читатель SceneCheck (MainWindow.Flow.Scene.cs), StepRitual (LoginFeature.cs), ряд входа (PreGameChrome.Login.cs).
- Core открывает internals только DanceLab.Core.Tests (CoreTestsVisibility.cs), поэтому константы исходов в RitualOutcomes сделаны публичными, как PreGameGuards и Targets, иначе LoginFeature их не увидит.
- Вычисление known/suggest вынесено в общий статический метод LoginFeature.LoginMatch: зовут фича (MatchKind) и вид (UpdateLoginState), как предусмотрено пунктом 3 брифа.
- ExpandStepRows кладёт клетки шага поверх строки экрана с тем же ключом, поэтому Confirm/Cancel на шагах переопределяют мосты LegacyHeadYes/LegacyHeadNo только на своих шагах.

## Код готов

- Ядро: новые файлы src/DanceLab.Core/Flow/RitualOutcomes.cs (исходы события LoginOutcome: Restart, Done, TimedOut, Greet, Remeasured) и src/DanceLab.Core/Flow/PreGameGuards.Login.cs (9 имён условий); Targets.PreGame.Login.cs получил LoginRitualRestart, LoginRitualResult, LoginEnter, LoginRemeasureDone.
- Ядро: PlayerFlow.PreGame.Login.cs переписан: со строки экрана убраны мост Login.ThisIsMe, Press Login.NewProfile, Press Login.PickProfile; объявлены строки шагов Counting, Question (общая клетка LoginOutcome), NoSensor, Done.Known, Done.Suggest, Done.None, TimedOut.Known, TimedOut.Suggest, TimedOut.None, Remeasure; псевдоцель «Вход» собрана помощником AfterLogin(action) в порядке таблицы контракта.
- Ядро: PlayerFlow.PreGame.Profiles.cs: со строки экрана Login убран мост Profile.Close.
- Фича: LoginFeature.cs. Конструктор получает IPreGameFlow (поле flow); StepRitual в трёх ветках исхода больше не делает работу сама, а подаёт flow.Emit(CommandKind.LoginOutcome, ...): RestartDue после записи данных подаёт Restart, GreetReady пишет причину журнала и подаёт Greet, Finished пишет ritualFinished/ritualMeasures/ritualMatch/журнал и подаёт Done или TimedOut по фазе, RemeasureFinished подаёт Remeasured. Новые методы: RitualRestart, RitualResult (пустой), RitualEnter, RitualRemeasured, MatchKind, статический LoginMatch; поле ritualFrameScene держит кадр сцены, нужный действию строки после события.
- Вид: PreGameChrome.Login.cs. LoginStep() рядом с RebuildLoginButtons (Remeasure, Question, Duo, Done.*, TimedOut.*, NoSensor, Counting); UpdateLoginState зовёт общий LoginFeature.LoginMatch.
- Окно: MainWindow.Flow.Login.cs. Читатель шага и 9 условий исхода лямбдами в SubscribeLoginFlow (RegisterLoginFlowGuards не тронут); 4 регистрации действий LoginRitualRestart, LoginRitualResult, LoginEnter, LoginRemeasureDone; 4 члена ILoginFlowNode с явными реализациями, зовущими фичу входа. MainWindow.Login.cs передаёт preGameFlow в конструктор фичи.
- Тесты: FlowPreGameActionsStubNode.Login.cs получил 4 новых члена заглушки (компиляция проекта тестов окна).

## Прогон

- bash /c/work/dancelab/.pm/copy_test.sh i1 ii1 core PlayerFlowPreGameLogin: сборка решения без ошибок и предупреждений (error lines in build: 0, build exit 0), тесты фильтра DanceLab.Core.Tests: Failed 2, Passed 3, Total 5.

Упавшие тесты (старые проверки строк входа, их переводит следующий исполнитель):
- DanceLab.Core.Tests.PlayerFlowPreGameLoginRowsTests.LoginFamily_PressKeyNames_MatchTargetList
- DanceLab.Core.Tests.PlayerFlowPreGameLoginRowsTests.LoginFamily_EveryTargetHasExpectedCell_TableBuilds

## Итог

Подтверждено:
- пункты брифа 1-5 выполнены, пункт 6 прогнан: сборка решения без ошибок и предупреждений, фильтр тестов ядра 3 из 5 прошёл;
- TutorialDue есть в PreGameGuards.Profiles.cs, остановка из пункта 1 брифа не потребовалась;
- вид считал known и suggest из своих полей (UpdateLoginState, PreGameChrome.Login.cs:653-655), вычисление вынесено в один метод LoginFeature.LoginMatch, который зовут фича и вид, как разрешал пункт 3 брифа.

Неверно или неточно:
- бриф называл RitualOutcomes internal, но ядро открывает internals только тестам ядра (src/DanceLab.Core/CoreTestsVisibility.cs), а константы зовёт фича входа в другом проекте (tools/player_trial); класс сделан публичным, как PreGameGuards и Targets;
- общая клетка LoginOutcome по брифу ведёт вариант RitualRestart на Login.Counting и с шага Question тоже; контракт (specs/player/trial-pregame-states.md:266) для Question записывает Login.Question; сделал по брифу: машина уходит на Counting, шаг читателю продолжает давать данные вида, пока показан вопрос;
- бриф не предполагал нового поля у фичи: кадр сцены был локальной переменной StepRitual, а калибровка перезаписи переехала в действие строки после события, поэтому добавлено поле ritualFrameScene.

Пропущено:
- строки шага Login.Duo не делаются (по брифу, задача входа вдвоём); мосты Confirm и Cancel строки экрана (LegacyHeadYes, LegacyHeadNo) не тронуты;
- старые упавшие тесты не исправлялись (перечислены выше), новые тесты по брифу не пишутся;
- кнопка «Отмена» перезаписи сегодня поднимает событие вида ProfileClosed, а не команду Press Profile.Close (PreGameChrome.Login.cs, ветка remeasureMode): клетка объявлена по брифу, источник команды появится в следующей задаче; вид сверх LoginStep не менялся;
- показ ряда после исхода счёта отложен на один тик: после подачи события StepRitual выходит без SetRitual, вид обновляется следующим тиком фичи.

## Поправка строк и тесты

(исполнитель T111f4, шаг второй. Хронология прогонов сохранена ниже, итог в конце раздела.)

Итог.

Строки (src/DanceLab.Core/Flow/PlayerFlow.PreGame.Login.cs):
- клетка события LoginOutcome стала своя у каждого шага, варианты собраны один раз (ritualResults, loginEnter, restartCounting, restartQuestion, помощник Joined): Counting 11 вариантов (RitualRestart на Counting, шесть результатов, четыре «Вход»), Question 11 (RitualRestart на Question, шесть результатов, четыре «Вход»), NoSensor 6 результатов, Done.Known 4 «Вход», три TimedOut по одному RitualRestart на Counting, Remeasure 3 (RitualRemeasured на Profile.Plain, RitualRestart и RitualTimedOutNone на Remeasure);
- из строки Remeasure убраны клетки Confirm и Cancel (их место заняли мосты экрана LegacyHeadYes и LegacyHeadNo, которые шаг наследует без своей клетки), остались Press Login.PickProfile, Press Profile.Close и событие;
- варианты «Вход» в клетке Question переставлены за шесть результатов: правило «безусловный вариант не последний» (PlayTableTests.EveryCell_UnguardedVariantIsLast) требовало безусловный исход последним;
- верхний комментарий и комментарий над клетками переписаны по факту поправки 10:10.

Переведённые тесты:
- tests/DanceLab.Core.Tests/PlayerFlowPreGameLoginRowsTests.cs: перечень ExpectedCells получил шаг клетки (ThisIsMe на Done.Known, NewProfile на Done.Suggest, PickProfile на NoSensor), у «Это я» клетка с четырьмя условными вариантами псевдоцели, NewProfile ведёт на шаг ProfileEdit.New; в перечень имён добавлен Profile.Close (13 имён);
- tests/DanceLab.Core.Tests/PlayerFlowPreGameProfilesRowsTests.cs: клетка Profile.Close со строки экрана Login снята из перечня (её проверяет новый тест строк шагов);
- tests/DanceLab.Core.Tests/PlayerFlowTableSnapshot.cs: группа Login 192/0 стала 219/13 (числа из сообщения теста снимка), из мостов пути сняты Login.ThisIsMe и Profile.Close;
- tests/DanceLab.View.Tests/LoginFeatureTests.Helpers.cs и LoginFeatureTests.Surface.cs: три места сборки фичи получили шестой аргумент конструктора (flow, записывающая заглушка FlowRecorder);
- tests/DanceLab.View.Tests/MainWindowFlowWiringTests.VoiceYes.cs: голосовое «да» на входе проверяется исходом (главное меню после входа): вопрос «Это я» теперь ведёт строкой шага действием Login.ThisIsMe, событие LoginAccepted поднимает кнопка вида, а не мост пути;
- tests/DanceLab.View.Tests/FlowPreGameActionsTests.Login.cs: в регистрации семейства добавлены четыре цели строк события и факт LoginStepRowActions_CallNode (зовут узла RitualRestart, RitualResult, RitualEnter, RitualRemeasured).

Новые файлы:
- tests/DanceLab.Core.Tests/PlayerFlowPreGameLoginStepRowsTests.cs, 10 фактов: клетка события на каждом из восьми шагов отдельным фактом (Counting, NoSensor, Question, Done.Known, три TimedOut, Remeasure) с составом исходов, порядком четырёх «Вход» и целями; отсутствие клетки на Done.Suggest и Done.None; клетки Confirm, Cancel, Press остальных шагов; строка экрана без Press-клеток входа без вдвоём; строка Remeasure без своих Confirm и Cancel;
- tests/DanceLab.View.Tests/FlowLoginSoloStepsTests.cs, 5 фактов: читатель шага (NoSensor и Counting по сенсору, Done.Known, Done.Suggest, Done.None по совпадению, Remeasure в режиме перезаписи), девять условий исхода в реестре окна, общая проверка шага на Counting (событие и Cancel) и NoSensor;
- tests/DanceLab.View.Tests/LoginFeatureTests.Match.cs, 2 факта: MatchKind Known, Suggest, None по данным совпадения; пороги LoginMatch равны порогам ProfileMatcher (KnownAt, SuggestAt), в перезаписи финальной фазы нет.

Проверка (строки Passed! и Failed! полной проверки, C:/work/dancelab/.pm/out/T111f4loginsolo_test.out):
- Core: Failed 1, Passed 1074, Skipped 2, Total 1077 (база 1067, плюс 10 фактов);
- Capture: Passed 93, Total 93;
- Voice: Passed 22, Skipped 1, Total 23;
- View: Passed 1708, Total 1708 (база 1700, плюс 8 фактов);
- быстрые: Snapshot 2/2 (tt1), Login ядра 59/59 (tt2), Login вида 90/90 (tt3).

Подтверждено:
- пункты 1-4 брифа: строки поправлены по таблице, тесты ядра и окна переведены и зелёные, полная проверка собрана без ошибок и предупреждений, один отказ ядра описан ниже;
- правило «названный шаг цели объявлен» проходит, правило «безусловный вариант не последний» после перестановки в Question проходит;
- приветствие приходит с шага Done.Known и с вопроса, перезапуск счёта с трёх источников (время вышло, вопрос, перезапись мерок), как записано в комментариях файла.

Неверно или неточно:
- правило «каждая константа условий названа таблицей» (PlayTableTests.Guards_NamedByStageB) падает: константа PreGameGuards.RitualGreet объявлена, но ни один вариант таблицы её не носит (четыре варианта «Вход» стоят на условиях TutorialDue, SceneCheckNoScreen, SceneCheckWanted и безусловном, как и велит таблица контракта: «Вход» это развёртка greet-варианта, а не отдельная клетка). Отказ остался с шага первого (видовые условия там же), в ядро шага второго не добавлялся;
- бриф ожидал «на строке Remeasure нет клеток Confirm и Cancel»: своих клеток нет, но мосты экрана шаг наследует, и полная строка шага их содержит; факт в тесте проверяет именно действие моста (LegacyHeadYes и LegacyHeadNo);
- правило «отказов 0» полной проверки не достигнуто из-за того же единственного отказа.

Пропущено:
- факты фичи о подаче события в конце счёта (LoginOutcome с исходом RitualDone и записью данных до события) и при перезапуске (RitualRestart) не подтверждены: ветки StepRitual в заглушке хоста не доводятся (нужен кадр сенсора или демо-трек руководителя, у StubHost его нет); состав подаваемых исходов проверен строками таблицы (тест ядра) и условиями окна (факт реестра);
- шаг Question в общей проверке окна не открывался (вторым шагом взят NoSensor, который достижим без сенсора);
- состояния шагов входа в GestureTargetsTree.Login.cs не добавлялись: каталог заполняется по образцу соседних задач при кормлении каталога, не потребовалось фактами;
- свойство RemeasureProfileIdForChecks окна в тесте читателя шага не использовалось: шаг Remeasure даёт поле remeasureMode вида PreGameChrome, свойство окна осталось нетронутым.

Прогресс: строки PlayerFlow.PreGame.Login.cs переписаны по таблице поправки 10:10 (клетка события своя у каждого шага, Remeasure без Confirm/Cancel, комментарии по факту); снимок поправлен по сообщению теста (Login 192/0 стало 219/13, мосты Login.ThisIsMe и Profile.Close сняты); новый тест PlayerFlowPreGameLoginStepRowsTests.cs (10 фактов); переведены PlayerFlowPreGameLoginRowsTests (клетки на шагах) и PlayerFlowPreGameProfilesRowsTests (Profile.Close со строки экрана снят). Первый прогон после правок упал на сборке тестов (неполные кортежи ExpectedCells, xUnit2013): поправлено, перегон идёт.

Прогресс 2: ядро зелёное целиком на фильтрах: Snapshot 2/2, Login 59/59. Окно: новый FlowLoginSoloStepsTests.cs (5 фактов: читатель Counting/NoSensor/Done.*/Remeasure, 9 условий, Coverage на Counting и NoSensor); FlowPreGameActionsTests.Login.cs дополнен (4 цели в регистрациях + вызовы узла); тесты фичи чинились на сборке (конструктор LoginFeature получил обязательный flow, три места) + новый LoginFeatureTests.Match.cs (MatchKind и пороги LoginMatch); переведён голосовой тест VoiceYes_OnLoginProfileMatch (исход: меню после входа, событие LoginAccepted поднимает кнопка вида). Фильтр Login вида: 90/90. Идёт полная проверка copy_check.

## Снятие условия RitualGreet

Удалено и правки:
- src/DanceLab.Core/Flow/PreGameGuards.Login.cs: константа RitualGreet удалена вместе с её summary (осталось восемь условий). Шапка файла число условий не называет, поэтому не менялась.
- tools/player_trial/MainWindow.Flow.Login.cs: удалена строка guards.Register(PreGameGuards.RitualGreet, ...). Комментарий над блоком перечень условий не ведёт, не менялся.
- tests/DanceLab.View.Tests/FlowLoginSoloStepsTests.cs: RitualGreet убран из перечня факта (4), его summary переписан на «Восемь условий исхода счёта зарегистрированы в реестре условий окна».
- src/DanceLab.Core/Flow/PlayerFlow.PreGame.Login.cs: комментарий у строки Done.Known переписан: «с этого шага событием приветствия (исход RitualGreet в TargetId)». Код строк таблицы не менялся.
- RitualOutcomes.cs не менялся: там имя исхода события (константа Greet = "RitualGreet").
- grep -rn RitualGreet src tools tests --include=*.cs после правок: два вхождения, оба ожидаемые (константа исхода в RitualOutcomes.cs и переписанный комментарий).

Точечные прогоны (copy_test.sh, строки Passed!):
- tc1 core PlayTable: Passed! Failed: 0, Passed: 16, Total: 16 (падавший факт Guards_NamedByStageB проходит).
- tc2 core Snapshot: Passed! Failed: 0, Passed: 2, Total: 2; числа снимка не изменились, файл снимка не трогал.
- tc3 core Login: Passed! Failed: 0, Passed: 59, Total: 59.
- tc4 view Login: Passed! Failed: 0, Passed: 90, Total: 90.

Полная проверка copy_check.sh i1 T111f4loginsolo2 (журналы .pm/out/T111f4loginsolo2_test.out и _build.out):
- Passed! - Failed: 0, Passed: 1075, Skipped: 2, Total: 1077 - DanceLab.Core.Tests.dll (net48)
- Passed! - Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests.dll (net48)
- Passed! - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll (net48)
- Passed! - Failed: 0, Passed: 1708, Skipped: 0, Total: 1708 - DanceLab.View.Tests.dll (net48)
- Сборка: 0 Warning(s), 0 Error(s).

Подтверждено: условие RitualGreet снято во всех названных брифом местах; итоги полной проверки совпадают с ожиданием брифа: Core 1077 всего (2 пропуска), View 1708, Capture 93, Voice 23 всего (1 пропуск), отказов 0, сборка без ошибок и предупреждений.

Неверно или неточно: бриф называет журнал полной проверки <метка>_one.out, фактически проверка пишет сборку в T111f4loginsolo2_build.out и тесты в T111f4loginsolo2_test.out; файл _one.out не создавался. Числа прочитаны из строк Passed! и итога сборки в этих журналах.

Пропущено: ничего; спеки, git и личные данные владельца не трогались, таблица строк не менялась.
