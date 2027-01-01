# Ревью T112s-b12-a (первый контур)

Вердикт: не блокирует. Писатель этапа один, тела мест 16-21 целевой шаг не называют, регистры передают step.To.Step, ядро и формат FlowEdge не тронуты, фича не знает FlowCoordinator, тесты читают цель из таблицы. Замечаний 7, все не блокирующие.

Разобран коммит 964e5abd. Коммит отчёта 19fd8a53 не разбирался, отчёт задачи читан как контракт.

## Замечания

### Блокирует

Пусто.

### Стоит поправить (не блокирующие)

1. Побочная правка сделала комментарий менее точным. tools/player/Features/SceneSetupStartSteps.cs:6: конец строки был «через SceneSetupPointsStep», стал «через SceneSetupPoints» (дифф шапки файла: одна строка `-`, одна `+`). К задаче отношения не имеет, тип называется SceneSetupPointsStep (поле :28 `private readonly SceneSetupPointsStep pointsStep;`). Вернуть слово.

2. Обёртки окна ищут цель в таблице собственным путём, и этот путь продублирован. tools/player/MainWindow.SceneSetup.cs:83 `private static string SceneSetupEdgeTo(FlowState from, FlowKey key) => PlayerFlow.Table[from][key][0].To.Step;`, :84-86 три вызова с заранее названными строкой и клеткой. Тот же поиск повторён в тестовом помощнике tests/DanceLab.View.Tests/SceneSetupFeatureTests.Flow.cs:32-38 (EntryTo, NextTo, PointsTo). Знание «как пройти по таблице» живёт в двух местах (правило 7 AGENTS.md), а производственная копия не закрыта тестами без окна: методы private static на MainWindow. Литералов имени шага вне таблицы нет, значения совпадают с прежними (строки :45, :88, :92), в каждой из трёх клеток один вариант, поэтому не блокирует. Предложение: один internal static помощник (например, в tools/player/Flow), его зовут и обёртки, и тесты.

### Заметки (не блокирующие)

3. Присваивание Stage сдвинулось в двух телах: StartSceneSetup было :48, стало :71; BeginSceneSetupPoints было :120, стало :133 (теперь внутри enterStep). Читателей Stage между старой и новой позицией нет. Все ссылки Stage вне Regression (grep): проверки самих тел SceneSetupStartSteps.cs:93, :113, :148, :163, SceneSetupRoundSteps.cs:42, тики SceneSetupTickRouter.cs:57, :64, :70 и WindowGestureTick.cs:70, окно MainWindow.Flow.Scene.cs:161, свойство MainWindow.SceneSetup.cs:39, подписка журнала MainWindow.Journal.cs:55-57. Ни одна не вызывается из строк 54-70 и 129-132: ResetSetupDiagonal (PreGameChrome.SceneSetup.cs:149-156) ставит поле и перестраивает экран, Stage не читает. Единственный теоретический читатель: подписка журнала, если журнал опрашивает её со своего таймера; окно длится микросекунды, раньше его не было. Наблюдаемый порядок вызовов вида не изменился.

4. Страж имён не закрывает литералы To строк. tests/DanceLab.View.Tests/SceneSetupFeatureTests.Flow.cs:115-116 сравнивает имена SceneSetupStep, SceneSetupStage и PreGameSteps.Of(SceneSetup); ExpandStepRows (src/DanceLab.Core/Flow/PlayerFlow.PreGameSteps.cs:27-33) отвергает неизвестный шаг только у ключей таблицы (From). Опечатка в To строки теперь даёт ArgumentException в EnterStep (SceneSetupFeature.cs:141-142) на выполнении, раньше была ошибкой компиляции. Дешёвое усиление: тест по всем рёбрам строк SceneSetup, что To.Step разбирается в оба перечисления.

5. Мёртвый сеттер остался. tools/player/Features/SceneSetupFeature.cs:111 `private SceneSetupStage sceneSetupStage { get => host.SceneSetupStage; set => host.SceneSetupStage = value; }`: записей через свойство нет (grep `\bsceneSetupStage\s*=[^=]` по tools/player и tests: 0 строк). Это вторая потенциальная точка записи Stage в классе писателя; снять в подзадаче B.

6. Точность комментариев. tools/player/MainWindow.Flow.Scene.cs:240-242 «обёртки окна с теми же именами остались прямым вызовам вне потока»: из пяти изменившихся методов узла обёртки остались у трёх (MainWindow.SceneSetup.cs:72-75), обёртки RestartSceneSetupShow и RestartSceneSetup удалены. Там же :44-45 переписаны только переносы строк док-комментария TakeSceneCheckPoint, правка без отношения к задаче.

7. Мелочи отчёта задачи: путь к StartupProfileShots без папки (фактически tools/player/Startup/StartupProfileShots.cs); поле и присваивание preGame названы :37 и :71, фактически SceneSetupFeature.cs:38 и :72.

## Ответы на вопросы

1. Подтверждено. `grep -nE "SceneSetupStage\s*=|SetSceneSetupStep\(" tools/player/Features/SceneSetupStartSteps.cs` даёт 0 строк (rc=1). Писатель один: tools/player/Features/SceneSetupFeature.cs:139-143 `internal void EnterStep(string step)`, :141 `host.SceneSetupStage = (SceneSetupStage)Enum.Parse(typeof(SceneSetupStage), step);`, :142 `preGame.SetSceneSetupStep((SceneSetupStep)Enum.Parse(typeof(SceneSetupStep), step));`. Передан в StartSteps конструктором (SceneSetupFeature.cs:78, аргумент `EnterStep`; поле :29 `Action<string> enterStep`). Другие писатели остались только в файлах подзадачи B: SceneSetupPlaceStep.cs:42, SceneSetupRoundSteps.cs:62, :97, :142. Файлы SceneSetupPlaceStep.cs и SceneSetupRoundSteps.cs не тронуты: `git diff --stat main...t112sb12a` перечисляет в tools/player только четыре файла (SceneSetupFeature.cs, SceneSetupStartSteps.cs, MainWindow.Flow.Scene.cs, MainWindow.SceneSetup.cs).

2. Подтверждено. Тела мест 16-21 (SceneSetupStartSteps.cs:52-182) не содержат присваиваний Stage и литералов SceneSetupStep, остались только проверки прежнего шага :93, :113, :148, :163. Регистры tools/player/MainWindow.Flow.Scene.cs передают To ребра: :202 `actions.Register(Targets.SceneSetupRequested, step => node.StartSceneSetup(step.To.Step));`, :211 GoSceneSetupNext, :216 GoSceneSetupReady, :220 BeginSceneSetupPoints, :224 RestartSceneSetupShow, :227 RestartSceneSetup (все с `step.To.Step`). Действие получает To своей строки: tools/player/Flow/FlowCoordinator.cs:205-208 `machine.Jump(edge.To);`, `var step = new FlowStep(from, command, edge.To, edge.Action, edge.Guard);`, `actions.Execute(step);`.
Сверка по src/DanceLab.Core/Flow/PlayerFlow.PreGame.Scene.cs (To и действие строки совпали с телом, которое зовёт регистр):
- :45 Menu Press SceneSetupRequested, :64 и :66 NoScreen, :76 и :78 Failed, :124 и :125 SceneParams NoScene: To Diagonal, действие SceneSetupRequested, регистр :202, тело StartSceneSetup;
- :88 Diagonal Confirm и :89 Press Next: To Ready, SceneSetupNext, :211, GoSceneSetupNext;
- :92 Ready Confirm и :93 Press Ready: To Points, SceneSetupPoints, ветка Ready :216, GoSceneSetupReady;
- :105 Retry Confirm и :106 Press Retry: To Points, SceneSetupPoints, ветка else :224, RestartSceneSetupShow;
- :108 AccuracyLow Confirm (условие AccuracyLowNodAllowed) и :109 Press Restart: To Ready, SceneSetupRestart, :227, RestartSceneSetup.
Строка Place Elapsed :95 (To Points, действие SceneSetupPoints) приходит в ветку From «Place» (:218-221): тело получает Points из ребра, MainWindow.Flow.Scene.cs:220 `node.BeginSceneSetupPoints(step.To.Step);`, дальше SceneSetupStartSteps.cs:133 `enterStep(step);`. Литерала нет; тест Flow_ElapsedOnPlaceStartsPoints (SceneSetupFeatureTests.Flow.cs:192-204) гоняет эту строку через FlowMachine и сверяет стадию с To найденного ребра.
Строки мест 1-3 и 11-15 вне изменения: :90 (Diagonal в Diagonal, регистр :201 не менялся), :110-111 (AccuracyLow в Done, KeepSceneSetupAsIs, тело подзадачи B), :112-115 (Done в Menu, FinishSceneSetupAtDone, не менялся).
Дополнение ведущего, обёртки окна (tools/player/MainWindow.SceneSetup.cs:72-86). StartSceneSetup берёт To строки Menu, клетка (Press, SceneSetupRequested), первый вариант: это строка таблицы :45, сегодня Diagonal. GoSceneSetupNext берёт To строки шага Diagonal, клетка (Confirm, null): :88, Ready, строка найдена через To входа. GoSceneSetupReady берёт To строки Ready, клетка (Confirm, null): :92, Points. Во всех трёх клетках один вариант, индекс [0] верен. Второго способа назвать цель вне таблицы нет: литералов имени шага в коде окна нет, имена есть только в комментарии :80-81. Появился второй путь в таблицу (замечание 2). Обёртки зовут только прямые вызовы вне потока: Regression/PreGameMenuRegression.cs:103, PreGameSceneDemos.cs:138, PreGameSceneSetupPointsRegression.cs:204, PreGameSceneSetupAnswersRegression.cs:204 и :224, PreGameSceneSetupExitRegression.cs:45 и :75, Startup/StartupProfileShots.cs:150-152, :159-161, :186-188, :194-196. Явные реализации узла (MainWindow.Flow.Scene.cs:258-263, :291) теперь идут прямо в фичу с шагом ребра, обёртки окна минуют.

3. Подтверждено, со сдвигом присваивания Stage в двух телах (замечание 3). Писатель стоит на месте прежнего вызова вида: StartSceneSetup :65 было, :71 стало; GoSceneSetupNext :93-94 было, :100 стало (проверка Stage :93 до него); BeginSceneSetupPoints :125 было, :133 стало; RestartSceneSetup :165-166 было, :175 стало. GoSceneSetupReady (:120) и RestartSceneSetupShow (:155) передают шаг дальше, как прежде звали BeginSceneSetupPoints. Проверки Stage прежние: SceneSetupStartSteps.cs:93, :113, :148, :163 (до правки :86, :106, :139, :153), все до вызова писателя. Показ экрана до строки состояния: SceneSetupStartSteps.cs:77 `preGame.Show(PreGameScreen.SceneSetup);`, :78 `preGame.SetSceneSetupStatus("Кивните или нажмите «Дальше ›»");`. Остальные строки тел в диффе не менялись: в StartSceneSetup удалены :48 и :65, добавлена :71; в BeginSceneSetupPoints удалены :120 и :125, добавлена :133.

4. Подтверждено. `git diff --stat main...t112sb12a`: 12 файлов, ни одного в src/, формат FlowEdge и ядро не менялись. `grep -nE "FlowCoordinator|FlowEdge|PlayerFlow|FlowMachine"` по Features/SceneSetupFeature.cs и Features/SceneSetupStartSteps.cs: 0 строк (rc=1); фича получает `string step` и `Action<string> enterStep` (SceneSetupStartSteps.cs:29, :36).

5. Подтверждено по коду, прогоны не повторялись (см. «Не подтверждено»).
- Страж умеет падать: SceneSetupFeatureTests.Flow.cs:112-117, два Assert.Equal по массивам имён (сравнение последовательностей, порядок значим): :115 `Assert.Equal(Enum.GetNames(typeof(SceneSetupStep)), Enum.GetNames(typeof(SceneSetupStage)));`, :116 `Assert.Equal(PreGameSteps.Of(PreGameScreen.SceneSetup), Enum.GetNames(typeof(SceneSetupStep)));`.
- Тесты мест через поток: Flow.cs:121-131 Send повторяет шаги координатора (Find с условиями, Jump(edge.To), Execute), :133-143 Wire ставит настоящие RegisterSceneFlowActions и RegisterSceneFlowGuards; ожидаемый шаг читается из PlayerFlow.Table (:25 `PlayerFlow.Table[from][key][variant].To.Step`), литералов шага в файле нет. Покрыты: Press вход из меню (:148-159), Confirm на Diagonal (:163-174), Confirm на Ready (:178-189), Elapsed на Place (:193-204), Press Retry (:208-220), Press Restart (:224-236); все три ветви регистра SceneSetupPoints (Ready, Place, else) прогнаны.
- Прямые тесты передают шаг из таблицы: SceneSetupStartStepsTests.cs (9 вызовов через SceneSetupFlowSteps.EntryTo, NextTo, PointsTo, RetryToTarget, RestartTo; писатель подменён EnterTestStep с тем же разбором имени), SceneSetupFeatureTests.Start.cs :35, :65; Next.cs :21, :35, :49; Ready.cs :39; Completion.cs :37, :52.
- Ожидания эффектов не менялись: `git diff -U1` по этим шести файлам показывает только замену аргумента вызова (Start 4 строки, Next 6, Ready 2, Completion 4; заглушка FlowPreGameActionsStubNode.Scene.cs 12: только подписи, записываемые имена прежние). В SceneSetupStartStepsTests.cs 31 строка изменения: шапка, `using System;`, аргумент конструктора, метод EnterTestStep и 9 вызовов; проверки не тронуты.
- Без окна не прогоняются: в наборе задачи таких тестов нет (Flow.cs, SceneSetupStartStepsTests, SceneSetupFeatureTests.* работают на RecordingView и RecordingHost, элементы WPF не создают; по отчёту фильтр задачи 47 пройдено, падений от окна нет). Без окна живут только пути через обёртки окна: Regression и StartupProfileShots (список в ответе 2).

6. Подтверждено. Regression не менялся: в `git diff --stat` нет файлов Regression (ветка «иначе» требования 7). Перечень мест в отчёте верен и совпадает с grep вызовов обёрток: семь мест в Regression и четыре блока по три вызова в Startup/StartupProfileShots.cs (список в ответе 2). Условия и тексты тел в диффе не менялись: проверки SceneSetupStartSteps.cs:93, :113, :148, :163 и строки подсказок и состояния без изменений. Удалены приватные обёртки окна RestartSceneSetupShow и RestartSceneSetup (MainWindow.SceneSetup.cs :79-80 до правки): кроме явных реализаций узла их никто не звал, мёртвого кода не осталось.

7. Подтверждено. `node tools/code_size/code_size.ts 200` из копии (корень скрипт берёт от своего места, import.meta.dirname): `files: 1882; over 200 code lines: 0; 151-200: 250; total code lines: 155955`. Независимый счёт awk (без пустых и строк с //): SceneSetupFeature.cs 130 (было 122), SceneSetupStartSteps.cs 131 (было 132), MainWindow.Flow.Scene.cs 173, MainWindow.SceneSetup.cs 73, SceneSetupFeatureTests.Flow.cs 166. Побочные правки: замечания 1 и 6. Прочие комментарии правдивы: EnterStep (SceneSetupFeature.cs:134-138), обёртки (MainWindow.SceneSetup.cs:69-71, :79-81), регистры (MainWindow.Flow.Scene.cs:207-208), тела (SceneSetupStartSteps.cs:48-49, :125-126) сверены с кодом.

## Не подтверждено

- Сборки и тесты не повторялись (правило ревью: без сборок и прогонов). 0 ошибок и 0 предупреждений сборки, 31 и 47 пройденных тестов взяты из отчёта задачи.
- Живые пути через обёртки окна не прогнаны (окно не запускалось, на машине сбой среды): Regression/PreGameMenuRegression.cs, PreGameSceneDemos.cs, PreGameSceneSetupPointsRegression.cs, PreGameSceneSetupAnswersRegression.cs, PreGameSceneSetupExitRegression.cs и Startup/StartupProfileShots.cs; живой FlowCoordinator.Handle в окне тоже.
- Когда журнал вычисляет подписку MainWindow.Journal.cs:55, не читалось; для замечания 3 это единственное открытое место.

Просмотрено: 4 файла продукта (дифф), 7 файлов тестов (1 целиком, 6 диффом), 5 файлов ядра и окна фрагментами, 6 файлов контракта; вызовов: 16.

## Дополнение по правке c16678bd

Вердикт: оба замечания сняты, новых блокирующих нет, новых замечаний 4, все не блокирующие. Разобран коммит c16678bd целиком (5 файлов кода и тестов плюс дополнение отчёта задачи).

1. Замечание 1 снято. tools/player/Features/SceneSetupStartSteps.cs:8 возвращено «через SceneSetupPointsStep» (дифф правки: строка `-` с «через SceneSetupPoints», строка `+` с прежним текстом). Док-комментарий TakeSceneCheckPoint (tools/player/MainWindow.Flow.Scene.cs:44-45) возвращён к переносам строк из main. Других побочных правок комментариев в диффе ветки нет: `git diff -U0 main...t112sb12a -- tools/player src` с отбором строк-комментариев перечисляет только комментарии задачи (шапки с меткой T112s-b12-a, док-комментарии шести изменившихся методов, писателя EnterStep, обёрток, регистра и реализаций узла, новый файл FlowEdgeTarget.cs целиком); строки TakeSceneCheckPoint и строка 8 файла SceneSetupStartSteps.cs в этом перечне отсутствуют.

2. Замечание 2 снято, как и предлагалось. Единая функция src/DanceLab.Core/Flow/FlowEdgeTarget.cs:19-37 `public static string StepOf(FlowState from, FlowKey key)`: первый вариант клетки без guard (:28-34), при отсутствии строки или клетки явная ошибка (:22-26), при отсутствии вариантов без guard явная ошибка (:36), обе с именем строки. Её зовут обёртки окна tools/player/MainWindow.SceneSetup.cs:83-85 (SceneSetupEntryTo, SceneSetupNextTo, SceneSetupPointsTo) и тестовый помощник tests/DanceLab.View.Tests/SceneSetupFeatureTests.Flow.cs:26; прямых запросов `PlayerFlow.Table[...][...][0]` в tools/player не осталось (grep: 0 строк). Для трёх клеток обёрток результат прежний: в каждой один вариант без guard (строки таблицы :45, :88, :92). Правка строже прежней: вариант с guard не берётся молча.

3. Ядро от окна не зависит. Файл лежит в namespace DanceLab.Core.Flow, подключены только System и System.Collections.Generic, функция читает лишь PlayerFlow.Table и свои аргументы; ссылок на tools/player нет. Зависимость направлена от окна к ядру, это разрешено (architecture.md:96). Тип FlowState.Step объявлен как непустая строка (src/DanceLab.Core/Flow/FlowModel.cs:11), возврат `edge.To.Step` из метода со строкой предупреждения не даёт.

4. Тест умеет падать. tests/DanceLab.View.Tests/SceneSetupFeatureTests.Flow.cs:245-263 FlowEdgeTarget_MatchesTableToForWrapperRows: ожидания считаются прямым индексом таблицы, независимо от функции (:248, :251, :254); для клетки входа «Параметров сцены» ожидается вариант [1] (:259), то есть первый без guard: функция старого образца «первый вариант» вернула бы [0] с другим To, проверка упала бы; клетка SceneSolved строки Points (все пять вариантов с guard, PlayerFlow.PreGame.Scene.cs:98-103) должна дать InvalidOperationException (:261-262). Слабое место: ветвь «строки или клетки нет» тестом не задета (замечание 9).

5. Перечень вызовов без ребра в отчёте верен полностью, а не выборочно (grep по шести файлам): Regression 7 мест (PreGameSceneSetupExitRegression.cs:45 и :75, PreGameMenuRegression.cs:103, PreGameSceneDemos.cs:138, PreGameSceneSetupPointsRegression.cs:204, PreGameSceneSetupAnswersRegression.cs:204 и :224), Startup/StartupProfileShots.cs 12 мест (:150-152, :159-161, :186-188, :194-196).

Новые замечания (все не блокирующие):

8. Текст ошибки неточен. src/DanceLab.Core/Flow/FlowEdgeTarget.cs:25 `throw new InvalidOperationException("строки таблицы нет: " + from.Name + " " + cell);` выдаётся и тогда, когда строка есть, но нет клетки, хотя док-комментарий (:17-18) обещает различать оба случая. Написать «строки или клетки таблицы нет».

9. Ветвь без теста. FlowEdgeTarget.cs:22-26 (нет строки или клетки) не покрыта: Assert.Throws в тесте один, на клетку без вариантов без guard (Flow.cs:261-262). Добавить второй Assert.Throws на несуществующую клетку.

10. Новый открытый тип в ядре. FlowEdgeTarget объявлен `public static class` (FlowEdgeTarget.cs:15); specs/player/architecture.md:81 перечисляет семейство Flow без него («типы, PlayerFlow, FlowMachine, PlaySteps, PlayGuards»). Нужно ли internal вместо public (InternalsVisibleTo ядра для тестов окна не проверял) и вносить ли тип в спеку, решает ведущий.

11. Строки в отчёте задачи. Дополнение к отчёту (пункт 2) называет хелперы MainWindow.SceneSetup.cs:84-86, фактически :83-85 (док-комментарий :79-81).

Не подтверждено:

- Сборку и тесты правки не повторял: 0 ошибок и 0 предупреждений, 31 и 48 пройденных тестов, code_size 0 файлов свыше 200 взяты из дополнения к отчёту задачи. По моей оценке счётом awk тестовый файл Flow.cs около 183 кодовых строк, FlowEdgeTarget.cs около 38, предел не достигнут; инструментом после правки не считал.
- Тест сверяет функцию на тех же клетках, что называют обёртки, но читает их не из обёрток: сами обёртки (MainWindow.SceneSetup.cs:83-85, private static на MainWindow) без окна не выполняются. Живые пути Regression и StartupProfileShots не прогнаны. Пары «строка, клетка» названы и в окне (:83-85), и в тесте (:247-258): это не дублирование поиска, а условие независимой проверки, замечанием не считаю.
- Тексты ошибок (имя строки и вид клетки) проверкой не охвачены.

Просмотрено (дополнение): коммит c16678bd (5 файлов кода и тестов, дополнение отчёта задачи), перечень изменённых комментариев диффа ветки; вызовов: 4 (всего с первым контуром 20).
