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
