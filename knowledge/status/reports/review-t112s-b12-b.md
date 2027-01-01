# Ревью T112s-b12-b (первый контур)

Дата: 2027-01-01. Копия C:/work/dancelab-wt/t112sb12b, ветка t112sb12b, коммиты e8384d38 (код) и
17597de7 (отчёт задачи, по брифу не разбирался). Пути от корня копии, номера строк на ветке
t112sb12b, если не написано «main». Поиск шёл по содержимому коммитов:
git -C <копия> grep -n <шаблон> t112sb12b -- <путь>.

## Вердикт

Блокирует: одно замечание (второй путь поиска цели вне ядра, правило вопроса 8 ведущего).
Поведение продукта по диффу не изменилось, требования 1-7 выполнены, снос заглушек скриптом чистый.

## Замечания

### Блокирует

1. Блокирующее. Второй путь поиска цели в таблице: вне ядра, в трёх копиях, без теста (вопрос 8).
   Доказательство: tools/player/MainWindow.SceneSetup.cs:93-95
   `private static string SceneSetupPlaceTo() => PlayerFlow.Table[SceneSetupStepState(SceneSetupPointsTo())]`
   `[new FlowKey(CommandKind.SceneSolved, null)]`
   `.First(edge => edge.Guard == PreGameGuards.SceneSolvedPlace).To.Step;`
   и :96-98 то же выражение для PreGameGuards.SceneSolvedSaved. Их зовут обёртки :79
   (BeginSceneSetupPlace) и :104 (ShowSceneSetupDone). Выбор варианта по имени guard обходит
   FlowEdgeTarget.StepOf (src/DanceLab.Core/Flow/FlowEdgeTarget.cs:15) и дословно повторяет
   тестовый помощник tests/DanceLab.View.Tests/SceneSetupFeatureTests.Flow.cs:30-31
   `PlayerFlow.Table[from][key].First(edge => edge.Guard == guard).To.Step;`.
   Путь «строка, клетка, вариант по guard» живёт в двух выражениях окна и в тестах, в ядре его нет.
   Это откат пункта 2 правки по ревью A (knowledge/status/reports/T112s-b12-a.md:128-133:
   «дублирования пути ... больше нет ни в продукте, ни в тестах»); в A продуктового выбора по
   guard не было, обе копии в окне добавлены задачей B.
   Теста на продуктовые копии нет: FlowEdgeTarget_MatchesTableToForWrapperRows (Flow.cs:255-273)
   проверяет только строки StepOf, :271 `Assert.Throws<InvalidOperationException>(() =>` утверждает,
   что на клетке Points SceneSolved StepOf бросает исключение; док-комментарий :250
   `/// всех строках, которыми пользуются обёртки окна (Regression, StartupProfileShots),` после B
   неверен: обёртки читают ещё две клетки, тест их не сверяет.
   Комментарий tools/player/MainWindow.SceneSetup.cs:84
   `/// путь поиска один, продуктовая функция FlowEdgeTarget.StepOf, копий нет.`
   противоречит :93-98.
   Поведение само по себе верное: помощник возвращает To строки с нужным guard, строки закреплены
   тестами ядра (tests/DanceLab.Core.Tests/PlayerFlowPreGameSceneSetupSolvedRowsTests.cs:27-31).
   Ранг присвоен по правилу ведущего из вопроса 8 («должен жить в одной функции ядра и иметь
   тест»); по поведению замечание безвредно, правка маленькая.
   Направление: перегрузка в ядре, например FlowEdgeTarget.StepOf(from, key, guard); её зовут
   помощники окна :93-98 и тестовый GuardedTo (Flow.cs:30-31); тест :255 дополнить двумя клетками
   (SceneSolvedPlace, SceneSolvedSaved) и поправить комментарии MainWindow.SceneSetup.cs:82-88,
   Flow.cs:249-251.

### Стоит поправить

2. Не блокирующее. Мёртвый сеттер аксессора этапа (второй закрытый путь записи).
   tools/player/Features/SceneSetupFeature.cs:113
   `private SceneSetupStage sceneSetupStage { get => host.SceneSetupStage; set => host.SceneSetupStage = value; }`.
   Единственное использование аксессора это чтение, :95
   `SceneSetupStage ISceneSetupDriverHost.Stage => sceneSetupStage;`
   (git grep -n "sceneSetupStage\b" t112sb12b -- tools/player даёт ровно две строки: :95 и :113).
   Писатель :143 пишет `host.SceneSetupStage = (SceneSetupStage)Enum.Parse(typeof(SceneSetupStage), step);`
   напрямую, аксессор ему не нужен. Требование 2 допускало аксессор только «если он нужен писателю».
   Унаследовано от A, но названо контрактом B. Направление: свойство только на чтение.

### Заметки

3. Вероятно лишний using, побочная правка (требование 7): tests/DanceLab.View.Tests/SceneSetupFeatureTests.Flow.cs:13
   `using DanceLab.Core.Scene;` добавлен задачей B; grep ScreenPlane|Vec3|SceneSettings|ScreenAim|SceneInfo
   по файлу даёт 0. Типы пространства полностью не перечислял, поэтому «вероятно».

4. Три одинаковые копии подмены писателя для тестов: SceneSetupPlaceStepTests.cs:34,
   SceneSetupRoundStepsTests.cs:39, SceneSetupTickRouterTests.cs:36
   `private void EnterTestStep(string step)` (плюс копия A в SceneSetupStartStepsTests). Можно свести
   в один общий помощник тестов.

5. Новая зависимость без защиты от null: SceneSetupPlaceStep.cs:37 и SceneSetupRoundSteps.cs:37
   `this.enterStep = enterStep;` без проверки, хотя рядом стоит
   `this.flow = flow ?? throw new ArgumentNullException(nameof(flow));` (SceneSetupPlaceStep.cs:35).
   Null вылезет NRE на первом переходе, а не на конструкторе. В продукте недостижимо
   (SceneSetupFeature.cs:76, :78 передают EnterStep).

6. Неточности в отчёте задачи (только документация): в таблице «Сверка строк» регистр
   SceneSetupRestart указан как «:232 (после A)», фактически MainWindow.Flow.Scene.cs:230
   (кусок диффа @@ -225,14 +228,14 @@: Restart :230, Keep :231, Finish :232); ветвь Place
   указана как «:215-221», фактически около :221-224. Заголовок
   SceneSetupRoundStepsTests.Stubs.cs:3-4 называет пользователями RoundStepsHost и RoundStepsView
   только SceneSetupTickRouterTests и SceneSetupStartStepsTests; git grep -l показывает ещё
   SceneSetupFinishExitTests.cs.

7. Устаревшая ссылка в тронутой строке комментария: tools/player/MainWindow.Flow.Scene.cs:232
   `// шаг Done: «Готов» ведёт в меню, Show(Menu) под условием (SceneSetupFeature.cs:646-649); ...`
   Файл фичи сейчас 335 строк, проверка живёт в MainWindow.Flow.Scene.cs:162-164 и
   SceneSetupFinishExit.cs. Ссылка была и на main, но строку задача B правила.

8. Тесты вне фильтра исполнителя, которых коснулось изменение: FlowPreGameActionsTests.cs и
   RecordFlowNodeSetSpeedTests.cs используют заглушку FlowPreGameActionsStubNode.Scene.cs (шесть
   подписей изменились), SceneSetupStartStepsTests.cs использует перенесённые заглушки RoundSteps*.
   Фильтр брифа их не включал, после правки их никто не гонял. Для прогона критиком.

## Ответы на вопросы 1-7

1. Да. Тела получают шаг параметром и зовут писателя A (SceneSetupFeature.EnterStep, :141-146):
   SceneSetupPlaceStep.cs:52, SceneSetupRoundSteps.cs:69, :104, :149
   `enterStep(step); // T112s-b12-b: стадия ... и шаг вида из To строки таблицы`;
   передача вниз: SceneSetupRoundSteps.cs:57 `ShowSceneSetupDone(step, "Сцена сохранена как есть",`,
   :91 `placeStep.BeginSceneSetupPlace(SceneSetupPlace.Center, step);`, :118 `: SceneSetupPlace.Right, step);`,
   :128 `ShowSceneSetupDone(step, "Сцена настроена",`.
   Собственных имён цели нет: дифф удаляет четыре пары `host.SceneSetupStage = SceneSetupStage.X;` и
   `preGame.SetSceneSetupStep(SceneSetupStep.X);` (Place, Done, Retry, AccuracyLow).
   Порядок эффектов: в теле места 22 присваивание Stage стояло вторым, вызов вида седьмым; писатель
   встал на место вызова вида, между ними SceneSetupPoint, ZoneSince, ZoneAsked, sceneSetupAccept.Reset(),
   стадию никто из них не читает (git grep -n "SceneSetupStage" по tools/player вне пяти файлов фич,
   Regression и окна даёт только SceneSetup/*.cs, MainWindow.Flow.Scene.cs:164,
   MainWindow.Journal.cs:57, WindowGestureTick.cs:70; в SceneSetupRoundState и SceneSetupShowAccept
   упоминаний нет). В телах 26-тело, 27, 31 пара Stage и шаг вида стояла рядом и заменена на месте.
   Проверка Stage до писателя: SceneSetupRoundSteps.cs:48
   `if (!host.SceneSetupActive || host.SceneSetupStage != SceneSetupStage.AccuracyLow || host.SceneSetupSolved == null)`
   стоит до вызова :57; проверка паузы :84 `if (!roundState.SceneSetupPauseOver())` до :91.

2. Требование 2 выполнено. Доказательство (ветка):
   git grep -n "host.SceneSetupStage =" t112sb12b -- tools/player
     Features/SceneSetupFeature.cs:113 (сеттер аксессора)
     Features/SceneSetupFeature.cs:143 (писатель)
     Features/SceneSetupTickRouter.cs:57, :64 (сравнения ==, чтение, попали в шаблон)
   git grep -n "SetSceneSetupStep(" t112sb12b -- tools/player
     Features/SceneSetupFeature.cs:144 (писатель)
     PreGameChrome.SceneSetup.cs:57 (реализация вида)
     Regression/PreGameSceneSetupAnswersRegression.cs:206 (Regression, исключение по брифу)
     SceneSetup/ISceneSetupView.cs:19 (интерфейс)
     SceneSetupView.cs:141 (комментарий)
   Дополнительно: git grep -nE "SceneSetupStage = [^=]" по tools/player даёт только :113 и :143,
   то есть присваиваний через аксессор тоже нет. Оговорка про аксессор: замечание 2.

3. Да. Регистры tools/player/MainWindow.Flow.Scene.cs (после B):
   :231 `actions.Register(Targets.SceneSetupKeep, step => node.KeepSceneSetupAsIs(step.To.Step));`
   :233 `... node.StartSecondRound(step.To.Step)`, :234 `... node.BeginSceneSetupRetry(step.To.Step)`,
   :235 `... node.BeginNextSceneSetupPlace(step.To.Step)`, :236 `... node.ShowSceneSetupSolved(step.To.Step)`,
   :238 `... node.BeginSceneSetupAccuracyLow(step.To.Step)`; :232 Finish и :237 RoundPause цель не
   передают (исключения 32 и 30). Явные реализации узла :267, :293-299 ведут к фиче с шагом.
   Каждое имя действия встречается в одной строке таблицы (SecondRound :97, Retry :99, Place :100,
   Done :101, AccuracyLow :103, Keep :110-111), файл src/DanceLab.Core/Flow/PlayerFlow.PreGame.Scene.cs
   в диффе отсутствует, значит регистр получает To своей строки. Особое место: SceneSolved с guard
   SceneSolvedPlace (:100) идёт BeginNextSceneSetupPlace(step) и далее
   placeStep.BeginSceneSetupPlace(лево или право, step) (SceneSetupRoundSteps.cs:116-122); Elapsed с
   guard SceneSetupPauseOver (:97) идёт StartSecondRound(step) и далее
   placeStep.BeginSceneSetupPlace(SceneSetupPlace.Center, step) (:91). Оба берут шаг из своего ребра,
   Center и Left это места (содержание тела), а не цель шага. Подтверждают тесты
   Flow_SolvedGoesNextPlace и Flow_ElapsedOnPointsStartsSecondRound. Таблица исполнителя по
   существу совпадает с фактами (explore-scene.md:20-31, explore-scene2.md:34-43); две клетки с
   номерами строк неточны, замечание 6.

4. Да. Исключения 23, 24, 30, 32, 33, 34 перечислены все, для 34 описана нужная строка. Место 32 не
   сломалось: SceneSetupFinishExit.cs в диффе нет; MainWindow.Flow.Scene.cs:162
   `private void FinishSceneSetupAtDone()` и :164
   `if (sceneSetupState.SceneSetupActive && sceneSetupState.Stage == SceneSetupStage.Done)` вне
   кусков диффа; регистр :232 `actions.Register(Targets.SceneSetupFinish, step => node.FinishSceneSetupAtDone());`
   изменился только комментарием. Места 23, 30, 33, 34: SceneSetupTickRouter.cs,
   SceneSetupPointsStep.cs, SceneSetupFinishExit.cs, SceneSetupStartSteps.cs в диффе отсутствуют.

5. Да. git diff --name-only main...t112sb12b -- src specs пуст: формат FlowEdge и ядро не менялись,
   зависимости ядра от окна не появилось. git grep -n "FlowCoordinator" t112sb12b -- tools/player/Features
   даёт только LoginReturn.cs:24, :27 (файл дифф не трогал); SceneSetupFeature получил только
   Action<string>, новых слойных зависимостей нет. Окно читает PlayerFlow.Table и PreGameGuards,
   это внешний слой; правило specs/player/architecture.md:96 запрещает такую зависимость фичам, не окну.

6. Да. Шесть потоковых тестов в tests/DanceLab.View.Tests/SceneSetupFeatureTests.FlowB.cs:
   Flow_ElapsedOnPointsStartsSecondRound (:19), Flow_CancelOnAccuracyLowKeepsScene (:39),
   Flow_SolvedGoesRetry (:57), Flow_SolvedGoesNextPlace (:74), Flow_SolvedSavedGoesDone (:93),
   Flow_SolvedAccuracyLowOpensStep (:111). Ожидание читается из таблицы: Send (Flow.cs:129-138) делает
   machine.Find, machine.Jump(edge.To), actions.Execute(new FlowStep(from, command, edge.To, edge.Action, edge.Guard))
   и возвращает `edge.To.Step`; проверки в каждом тесте
   `Assert.Equal(to, node.TargetSteps[0]); Assert.Equal(SceneSetupFlowSteps.StageEnum(to), host.SceneSetupStage);`
   `Assert.Equal(new[] { SceneSetupFlowSteps.StepEnum(to) }, view.SceneSetupStepCalls);`, литералов шага нет.
   Узел записывает шаг, который передал настоящий регистр, значит лямбды :231-238 тоже покрыты.
   Обновлённые прямые тесты передают шаг из таблицы (PlaceTo, SecondRoundTo, RetryTo, SolvedDoneTo,
   AccuracyLowTo); в их диффах меняются только строки вызовов и конструкторы, строки Assert без
   изменений. Слабое место: строка Press Keep (:111) не проверена отдельно от Cancel (:110), регистр
   один, допустимо. Без окна нельзя прогнать один обновлённый тест:
   FlowSceneSetupClockTests.StartSecondRound_WhilePauseNotOver_ChangesNothing (:222, правка :232),
   фиксатор класса создаёт `new MainWindow(new Options())` (:55); в фильтр исполнителя не входил и не гонялся.
   Остальные новые и обновлённые тесты безоконные (FlowB.cs:5-6 «окно не создаётся»,
   explore-scene2.md:88-90).

7. Да, с оговорками по замечаниям 1 и 3. Regression не тронут, вызовы идут через обёртки с
   сохранёнными сигнатурами: Regression/PreGameSceneSetupPointsRegression.cs:205
   `window.ShowSceneSetupDone("Сцена настроена", "Среднее смещение 2.0 см");`,
   Startup/StartupProfileShots.cs:171 `window.BeginSceneSetupPlace(SceneSetupPlace.Left);` и :197
   `window.ShowSceneSetupDone(...)`; обёртки MainWindow.SceneSetup.cs:79 и :104 берут цель из таблицы.
   Лимит строк: node tools/code_size/code_size.ts 200 в копии (мой прогон):
   «files: 1885; over 200 code lines: 0». Побочных правок в коде не нашёл, кроме замечания 1
   (новые помощники поиска) и замечания 3 (using). Комментарии правдивы, кроме
   MainWindow.SceneSetup.cs:84, Flow.cs:249-251 (замечание 1) и ссылки :232 (замечание 7).

## Ответы на вопросы 8-10 ведущего

8. Второй путь появился: да, подробности в замечании 1. Удалённая обёртка KeepSceneSetupAsIs:
   на main у неё был один вызывающий, MainWindow.Flow.Scene.cs:264
   `void ISceneFlowNode.KeepSceneSetupAsIs() => KeepSceneSetupAsIs();`
   (git grep -n "KeepSceneSetupAsIs" main -- tools/player tests; остальные совпадения на main это
   методы фичи, шага, интерфейса и тестов, зовущих фичу и шаг напрямую). Вызовов из Regression,
   StartupProfileShots и тестов к обёртке окна не было. После B узел идёт прямо к фиче
   (MainWindow.Flow.Scene.cs:267).

9. Скриптом правлен один файл, tests/DanceLab.View.Tests/SceneSetupRoundStepsTests.cs (отчёт,
   раздел «Отклонение»); вынесенный блок лежит в новом SceneSetupRoundStepsTests.Stubs.cs.
   Проверка всех 16 файлов диффа по блобам main и t112sb12b:
   BOM: отсутствует до и после везде (первые байты blobов «// » либо 0A «us», EF BB BF нет ни разу).
   Концы строк: CRLF в блобах на main и на ветке во всех 16 файлах (число строк с CR равно общему
   числу строк), в том числе в правленом скриптом файле 242/242 на main и 163/163 на ветке, и в
   новых файлах FlowB.cs 127/127 и Stubs.cs 105/105. Смена окончаний не произошла, дифф показывает
   только намеренные строки.
   Содержимое: перенос побайтовый, diff хвоста старого файла от строки «Заглушка записи сцены фичи»
   против хвоста Stubs.cs от той же строки даёт IDENTICAL. Остальной дифф файла: заголовок
   комментария (+2 строки), конструктор, EnterTestStep (:39-43), семь строк вызовов, удалённый блок
   с одной пустой строкой перед ним. core.autocrlf=true, атрибутов text и eol на файлах нет.
   Попутно: три тестовых файла (SceneSetupFeatureTests.Completion.cs, .Places.cs, .Step.cs) и на main,
   и на ветке начинаются с пустой строки (первый байт 0A), к задаче не относится.

10. Не задеты: SceneSetupPointsStep.cs и SceneSetupTickRouter.cs в диффе отсутствуют; в
    SceneSetupPlaceStep.cs куски диффа только заголовочный комментарий, поле и конструктор (:26-37)
    и BeginSceneSetupPlace (писатель на :52), StepSceneSetupPlace не тронут. Событие
    SceneSolved подаёт решатель: tools/player/MainWindow.Solver.cs:62
    `private void EmitSceneSolved(string outcome) => preGameFlow.Emit(CommandKind.SceneSolved, outcome);`
    (файл не менялся); git grep -n "CommandKind.SceneSolved" по tools/player даёт ещё только
    Input/UserInput.cs:88 (проверка вида команды) и ключи поиска в MainWindow.SceneSetup.cs:94, :97.
    В телах фич эмитента нет.

## Не подтверждено

- Сборка и прогоны тестов: не выполнял (роль запрещает сборку, на машине сбой окна). Числа
  исполнителя (0 ошибок, 0 предупреждений, 61 пройден) взяты из его отчёта, журналы в .pm/out не читал.
- Живой путь FlowCoordinator.Handle в окне и обёртки :79, :104 (Regression, StartupProfileShots) ни
  одним прогоном не покрыты; помощники :93-98 проверены только чтением.
- Другие писатели этапа через sceneSetupState.Stage и сеттер ISceneSetupHost окна
  (MainWindow.SceneSetup.cs:40) не искал: требование 2 называет только два шаблона.
- Тесты вне фильтра исполнителя (замечание 8) и FlowSceneSetupClockTests после правки не гонял никто;
  безоконность FlowPreGameActionsTests и RecordFlowNodeSetSpeedTests не проверял.
- Полный список типов DanceLab.Core.Scene для замечания 3 не смотрел.
- Коммит отчёта 17597de7 не разбирался (по брифу). В копии два незакоммиченных служебных файла
  commit-msg-1.txt и commit-msg-2.txt, в коммиты не входят.

Просмотрено: дифф main...e8384d38 целиком (5 файлов tools/player, 11 файлов tests), отчёт задачи
T112s-b12-b.md, отчёт A T112s-b12-a.md, бриф t112s-b12-b.md, факты explore-scene.md и
explore-scene2.md, specs/player/architecture.md:76-99, solid-s.md:10-21; вызовов: 17.

## Дополнение после правок

Дата: 2027-01-01. Проверен коммит 570ef576 (HEAD копии; 10 файлов: 5 tools/player, 1 src, 3 tests,
отчёт задачи; рабочее дерево чистое, кроме трёх служебных незакоммиченных файлов commit-msg-*.txt).
Замечание 4 отклонено ведущим, не проверялось. Итог: блокирующих замечаний не осталось, сняты 1, 2,
3, 5, 6, 7, 8; остались два не блокирующих остатка (пункты 9 и 10 ниже).

### Снято или не снято

1. Снято, остаток не блокирующий (пункт 9).
   Перегрузка в ядре: src/DanceLab.Core/Flow/FlowEdgeTarget.cs:38-49
   `public static string StepOf(FlowState from, FlowKey key, string guard)`, перебирает RowOf(from, key),
   возвращает edge.To.Step при `edge.Guard == guard` (:42-44), иначе :48
   `throw new InvalidOperationException("варианта с guard в строке нет: " + from.Name + " " + new FlowKeyDisplay(key) + " guard " + guard);`.
   Помощники окна зовут её (дифф, кусок @@ -82,20 +81,15 @@): tools/player/MainWindow.SceneSetup.cs:91
   `private static string SceneSetupPlaceTo() => FlowEdgeTarget.StepOf(SceneSetupStepState(SceneSetupPointsTo()), new FlowKey(CommandKind.SceneSolved, null), PreGameGuards.SceneSolvedPlace);`
   и :92 то же с PreGameGuards.SceneSolvedSaved; `using System.Linq;` из файла убран.
   Тестовый помощник: tests/DanceLab.View.Tests/SceneSetupFeatureTests.Flow.cs (дифф)
   `internal static string GuardedTo(FlowState from, FlowKey key, string guard) => FlowEdgeTarget.StepOf(from, key, guard);`.
   Второго пути поиска вне ядра нет: git grep -n "Guard ==\|First(edge\|PlayerFlow.Table\[" HEAD -- src tools/player
   даёт в src только FlowEdgeTarget.cs:26 и :42 (сама функция) и PlayerFlow.Play.cs:223 (построение
   таблицы), в tools/player только оценку guard при переходе (FlowCoordinator.cs:179, FlowGuards.cs:41)
   и чтение строк чужих сценариев (PreGameAssumedSceneCheckRegression.cs:70,
   PreGameRitualProfilesRegression.cs:143, PreGameSceneCheckRegression.cs:115); `.First(edge` в src и
   tools/player нет ни одного. В тестах `First(edge` остался только как эталон в проверках
   (FlowEdgeTargetTests.cs, SceneSetupFeatureTests.Flow.cs и три старых файла тестов).
   Тесты ядра: tests/DanceLab.Core.Tests/FlowEdgeTargetTests.cs (новый, 6 тестов): успех обеих
   перегрузок (:20 StepOf_ReturnsFirstUnguardedVariantTo, :32 StepOf_ReturnsGuardedVariantTo), нет
   строки для обеих (:42 StepOf_MissingRow_ThrowsWithRowName), нет клетки для обеих (:56
   StepOf_MissingCell_ThrowsWithCellName), нет варианта без guard (:71 StepOf_NoUnguardedVariant_Throws),
   нет варианта с guard (:82 StepOf_NoVariantWithGuard_ThrowsWithGuardName). Все ветви обеих
   перегрузок и RowOf покрыты.
   Тест вида FlowEdgeTarget_MatchesTableToForWrapperRows дополнен двумя клетками (дифф):
   `var placeSolved = FlowEdgeTarget.StepOf(SceneSetupFlowSteps.Setup(points), solvedCell, PreGameGuards.SceneSolvedPlace);`
   сверяется с To таблицы, то же для SceneSolvedSaved; проверка «StepOf без guard на клетке Points
   SceneSolved бросает исключение» осталась.
   Комментарии: MainWindow.SceneSetup.cs:81-86 «путь поиска один, продуктовая функция
   FlowEdgeTarget.StepOf, копий нет» теперь правда; док-комментарий теста в Flow.cs дополнен.
   Исключение: заголовок FlowEdgeTarget.cs:5-7, см. пункт 9.

2. Снято. tools/player/Features/SceneSetupFeature.cs:113
   `private SceneSetupStage sceneSetupStage => host.SceneSetupStage; // только чтение: этап пишет писатель EnterStep (T112s-b12-b, по ревью)`;
   используется чтением :95 `SceneSetupStage ISceneSetupDriverHost.Stage => sceneSetupStage;`.

3. Снято. `using DanceLab.Core.Scene;` удалён из SceneSetupFeatureTests.Flow.cs (дифф).

5. Снято. SceneSetupPlaceStep.cs:37 и SceneSetupRoundSteps.cs:37
   `this.enterStep = enterStep ?? throw new ArgumentNullException(nameof(enterStep)); // как у соседнего flow`.

6. Снято по коду. Таблица отчёта задачи теперь даёт Restart :230 (строки :108-109), ветвь Place
   :221-224, Finish :232; по диффу регистр Restart стоит на :230, Keep :231, Finish :232. Заголовок
   SceneSetupRoundStepsTests.Stubs.cs:1-5 перечисляет SceneSetupRoundStepsTests, SceneSetupStartStepsTests,
   SceneSetupTickRouterTests, SceneSetupFinishExitTests, совпадает с моим поиском первого круга.
   Фразу «RoundStepsCheck зовёт только SceneSetupRoundStepsTests» отдельно не проверял.
   Неточности в новом разделе отчёта: пункт 10.

7. Снято. tools/player/MainWindow.Flow.Scene.cs:232
   `// шаг Done: «Готов» ведёт в меню, Show(Menu) под условием: проверка в FinishSceneSetupAtDone ниже по этому файлу, тело выхода в SceneSetupFinishExit.cs; ...`.

8. Снято прогоном, см. «Прогоны».

### Остатки (не блокирующие)

9. К замечанию 1, по пункту 1 задания ведущего. Тексты ошибок различают «строки или клетки нет» и
   «варианта нет», но не различают отсутствие строки и отсутствие клетки: src/DanceLab.Core/Flow/FlowEdgeTarget.cs:55-58
   `if (!PlayerFlow.Table.TryGetValue(from, out var row) || !row.TryGetValue(key, out var edges))`
   и одно сообщение на оба случая `throw new InvalidOperationException("строки таблицы нет: " + from.Name + " " + new FlowKeyDisplay(key));`.
   Тесты это закрепляют: StepOf_MissingCell_ThrowsWithCellName (FlowEdgeTargetTests.cs:56-66) ждёт
   тот же текст «строки таблицы нет» для отсутствующей клетки. Заголовок файла :5-7 «Ошибки
   различают отсутствие строки, отсутствие клетки и отсутствие нужного варианта» говорит сильнее,
   чем код. Согласовать: развести тексты (два сообщения в RowOf, два теста) или смягчить комментарий.
   Вариант A вёл себя так же, регрессии нет.

10. Только документация. В разделе «Правка по ревью» отчёта задачи номера строк не совпадают с
    кодом коммита: перегрузка названа «:34-46», фактически FlowEdgeTarget.cs:38-49; RowOf «:50-59»,
    фактически :53-62; помощники окна «:93, :94», фактически MainWindow.SceneSetup.cs:91-92;
    комментарии «:82-92», фактически :81-86. В теле отчёта осталась устаревшая фраза
    (T112s-b12-b.md:118-119): «Помощники обёрток читают вариант с guard напрямую из PlayerFlow.Table:
    ... продуктовая FlowEdgeTarget.StepOf на ней падает по построению», после правки это неверно.

### Прогоны (мой прогон в копии, HEAD 570ef576)

- dotnet build tests/DanceLab.View.Tests/DanceLab.View.Tests.csproj -v q -nologo -m:3 с параметром
  NuitrackNet: сборка успешно завершена, предупреждений 0, ошибок 0 (1,4 с). Core.Tests: то же
  (1,1 с). Оба шага компиляции пропущены как актуальные (бинарники уже соответствуют исходникам
  коммита), поэтому счётчики 0 и 0 относятся к пропущенному шагу, а не к новому запуску компилятора.
- Core.Tests, фильтр FullyQualifiedName~FlowEdgeTarget: пройдено 6, не пройдено 0.
- View.Tests, FlowPreGameActionsTests: пройдено 14, не пройдено 0.
- View.Tests, SceneSetupStartStepsTests: пройдено 8, не пройдено 0.
- View.Tests, SceneSetupFinishExitTests: пройдено 3, не пройдено 0.
- View.Tests, фильтр FullyQualifiedName~FlowEdgeTarget (тест FlowEdgeTarget_MatchesTableToForWrapperRows):
  пройдено 1, не пройдено 0.
- Сверх задания: View.Tests, SceneSetupFeatureTests целиком: пройдено 39, не пройдено 0.
- RecordFlowNodeSetSpeedTests не гонял (по указанию ведущего).
- node tools/code_size/code_size.ts 200 в копии: files 1886, over 200 code lines 0.

Просмотрено в дополнении: коммит 570ef576 (дифф src и tools/player, дифф tests), FlowEdgeTarget.cs
целиком, отчёт задачи T112s-b12-b.md (строки 50-191); вызовов: 7.
