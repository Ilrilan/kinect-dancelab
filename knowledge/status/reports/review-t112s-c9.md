# Ревью T112s-c9 (первый контур)

Вердикт: не блокирует. Контракт брифа выполнен, поведение продукта не изменилось.
Замечаний 6: блокирующих 0, стоит поправить 1, заметок 5.
После правок (коммит 0f020a54): снято 3, принято ведущим без правки 3; блокирующих по-прежнему нет.
Пути ниже даны от корня копии C:/work/dancelab-wt/t112sc9.

## Блокирует

Пусто.

## Стоит поправить

1. (не блокирующее) Отчёт задачи называет коммиты, которых нет в истории ветки.
   knowledge/status/reports/T112s-c9.md:35: «LoginReturnStep.cs добран отдельным коммитом e2a0b3cd вслед за afb2d5f0».
   Команда `git log --oneline main..t112sc9` даёт одну строку: «b60e0975 T112s-c9: фича входа больше не держит координатор потока: программный переход возврата в начало собран в слое потока; отчёт задачи».
   `git merge-base --is-ancestor e2a0b3cd t112sc9` даёт exit 1 (объекты в репозитории есть, в ветку не входят).
   История собрана в один коммит, текст отчёта остался прежним.

## Заметки

1. (не блокирующее) tools/player/Flow/LoginReturnStep.cs:12 «using DanceLab.Core.Flow;» не используется:
   FlowCoordinator объявлен в «namespace DanceLab.Player» (tools/player/Flow/FlowCoordinator.cs:24), LoginReturn тоже
   (tools/player/Features/LoginReturn.cs:9); имён из DanceLab.Core.Flow в файле нет. Предупреждением сборки не является.
2. (не блокирующее) Карта частей не знает новый класс: specs/player/architecture.md:86 перечисляет для Flow/ только
   «`FlowCoordinator`, `FlowActions`, `FlowGuards`». LoginReturnStep (как и AttemptFlow, PreGameFlow, PreGameStepReaders)
   в карте отсутствует. Спека была вне пределов задачи, вопрос ведущему.
3. (не блокирующее) Шапка tests/DanceLab.View.Tests/LoginReturnTests.cs:1-2: «возврат в начало по программе как часть
   фичи входа (T111f6b)», «из ступени Play ReturnToStart пишет одну строку flow». Теперь ReturnToStart зовётся у шага слоя
   потока (:79-81, :107-109, :138-140, :166-168), шапка шаг не упоминает. Утверждения при этом верны.
4. (не блокирующее) Защиты от null (tools/player/Flow/LoginReturnStep.cs:24-25) тестом не покрыты; требованием брифа не заявлены.
5. (не блокирующее) В корне копии 4 неотслеживаемых файла commit-msg-1.txt .. commit-msg-4.txt (`git status --short`);
   в коммит они не попали, как требует бриф. Осталось почистить копию.

## Ответы на вопросы 1-6

1. Подтверждено. Ссылок на FlowCoordinator нет: `git grep -n "FlowCoordinator" -- tools/player/Features` даёт 0 строк (exit 1).
   Конструктор tools/player/Features/LoginReturn.cs:27-28 «internal LoginReturn(ILoginReturnHost host, SessionJournal? journal,
   Func<IProfilesActions> profilesFactory, Action backToLibrary, Action showLogin)» без координатора.
   Тело ReturnToStartBody (:41-50) слово в слово равно старому телу ReturnToStart (main, :41-50); отличие только в отступе,
   тело вышло из лямбды. Строка :48 «host.Profiles = new ProfileStoreState(host.Profiles.Profiles, null); // текущего нет, список
   остаётся» не тронута. Шапка правдива: :2 «координатора фича не держит», :3 «(правило зависимостей архитектуры: от
   координатора потока фичи не зависят, К7)», :4 «перехода и прыжок автомата ведёт слой потока (Flow/LoginReturnStep, T112s-c9)».

2. Подтверждено. tools/player/Flow/LoginReturnStep.cs:30-31: «internal void ReturnToStart(string reason) =>» /
   «coordinator.Program("возврат в начало: " + reason, () => loginReturn.ReturnToStartBody(reason));», больше класс ничего не делает.
   Защиты :24-25: «this.coordinator = coordinator ?? throw new ArgumentNullException(nameof(coordinator));» и то же для loginReturn.
   Слой: specs/player/architecture.md:85 относит папку к переходникам («Переходники (`tools/player/Input/`, `Flow/`)»), :98 держать
   FlowCoordinator переходникам разрешает; зависимость шага на фичу идёт снаружи внутрь и правилу :76 не противоречит.
   Образец в той же папке: tools/player/Flow/AttemptFlow.cs:23 «private readonly FlowCoordinator coordinator;», конструктор :27.
   Usings внутри namespace соответствуют папке (во всех 7 файлах Flow/ usings внутри).

3. Подтверждено. tools/player/MainWindow.Login.cs:162 «_loginReturn ??= new LoginReturn(this, journal, () => Profiles,
   BackToLibrary, () => login.ShowLogin());», :163 «(_loginReturnStep ??= new LoginReturnStep(coordinator, _loginReturn)).ReturnToStart(reason);».
   Координатор идёт шагу, не фиче. Вызов оттуда же: tools/player/MainWindow.Capture.cs:111 «ReturnToStart("новичок в центре, человек " +
   newcomerId.ToString(CultureInfo.InvariantCulture));» внутри try/finally :109-116 (предохранитель returningToStart). Поле окна не nullable:
   tools/player/MainWindow.cs:256 «internal readonly FlowCoordinator coordinator;». Поиск «LoginReturn|ReturnToStart» по tools/player и tests:
   созданий LoginReturn пять, все без координатора (MainWindow.Login.cs:162; LoginReturnTests.cs:76, :104, :135, :163); созданий с
   координатором нет. Поле или параметр с именем coordinator, кроме нового шага, есть у AttemptFlow.cs:23/:27, MainWindow.cs:256 и
   Startup/WindowCommandInput.cs:45 (создаёт).

4. Подтверждено по диффу и файлу. tests/DanceLab.View.Tests/LoginReturnTests.cs: 4 факта (:62, :95, :122, :149). В диффе меняется
   только сборка, четырежды: убран аргумент coordinator у new LoginReturn, добавлено «var step = new LoginReturnStep(coordinator, feature);»,
   вызов «step.ReturnToStart("причина");». Строки Assert вне диффа. Координатор настоящий: «var coordinator = new FlowCoordinator(machine,
   new FlowActions(), new FlowGuards(), journal, () => lens);» (:67, :100, :154; :126 с journal null). PlayerReturnTests и
   FlowCoordinatorWindowMovedTests в диффе отсутствуют (`git diff --stat main...t112sc9`: 5 файлов). Оконный FlowLoginSoloStepsTests
   отмечен в отчёте задачи (T112s-c9.md:39-40), класс изменений не касается.

5. Подтверждено: 0 строк, exit 1 (команда в п.1).

6. Подтверждено. Текст причины тот же: «возврат в начало: " + reason» в шаге (:31) и дважды в теле (LoginReturn.cs:43, :47).
   Тело то же (п.1). Строку журнала по-прежнему пишет coordinator.Program, FlowCoordinator.cs в диффе отсутствует; порядок эффектов тот же.
   Длина файлов моим подсчётом (непустые строки без строк-комментариев): LoginReturn.cs 35, LoginReturnStep.cs 17, MainWindow.Login.cs 142,
   LoginReturnTests.cs 143. Побочных правок нет: коммит содержит 5 файлов, все по задаче. История: один коммит b60e0975, в нём новый
   tools/player/Flow/LoginReturnStep.cs и отчёт задачи.

## Не подтверждено

- Сборка (0 ошибок, 0 предупреждений) и прогоны тестов (4 и 8 пройдено): взято из отчёта исполнителя, сам не гонял (роль запрещает сборки и прогоны).
- node tools/code_size/code_size.ts 200 не запускал. Косвенная сверка: прирост 20 строк кода по моему подсчёту (17 новый файл, минус 5
  LoginReturn.cs, плюс 4 MainWindow.Login.cs, плюс 4 тест) совпадает с отчётом (156228 против 156208 в фактах).
- Внутренности FlowCoordinator.Program (прыжок автомата и одна строка flow после тела) не перечитывал, взяты из explore-labels-host.md D2.
- Зависят ли AttemptFlow и PreGameFlow от фич (образец для зависимости шага на фичу) не проверял.
- Поиск устаревших упоминаний ReturnToStart у фичи по specs и knowledge не делал (вне каталогов брифа).
- Оконные тесты не гонялись (сбойная среда).

## Дополнение после правок

Проверен коммит правки 0f020a54 поверх b60e0975 (`git log --oneline main..t112sc9` даёт две строки). Коммит трогает 3 файла:
knowledge/status/reports/T112s-c9.md, tests/DanceLab.View.Tests/LoginReturnTests.cs (шапка), tools/player/Flow/LoginReturnStep.cs
(удалена одна строка). Код шага и тестовые утверждения не менялись, поведение прежнее.

1. Стоит поправить 1 (отчёт называл коммиты, которых нет в ветке): снято. knowledge/status/reports/T112s-c9.md:33-35: имена e2a0b3cd и
   afb2d5f0 убраны, :35 «четыре первичных коммита ведущий сжал в один b60e0975». Один остаток, не блокирует: хеш самого коммита правки
   в отчёте не назван, :41-42 «хеш коммита этой правки ведущий впишет при записи в спеку, в отчёте не нужен»; фактически это 0f020a54.
2. Заметка 1 (лишний using): снято. tools/player/Flow/LoginReturnStep.cs:11 остался один «using System;», строки
   «using DanceLab.Core.Flow;» в файле нет. Оставшийся using нужен (ArgumentNullException, :23-24). Тело шага прежнее: :29-30
   «coordinator.Program("возврат в начало: " + reason, () => loginReturn.ReturnToStartBody(reason));».
3. Заметка 3 (шапка теста): снято. tests/DanceLab.View.Tests/LoginReturnTests.cs:1-2 «тесты собирают шаг слоя потока LoginReturnStep
   (T112s-c9) с настоящим координатором»; соответствует сборке в четырёх фактах (:79, :107, :138, :166).
4. Заметки 2 (карта частей), 4 (тест на null-защиты), 5 (файлы commit-msg): приняты ведущим без правки, по указанию не проверялись.

Повторно после правки: `git grep -n "FlowCoordinator" -- tools/player/Features` даёт 0 строк (exit 1). Сборка и прогон
LoginReturnTests (4 пройдено) после правки взяты из отчёта задачи (T112s-c9.md:46-47), сам не гонял.

Просмотрено: tools/player/Features/LoginReturn.cs, tools/player/Flow/LoginReturnStep.cs, tools/player/MainWindow.Login.cs,
tools/player/MainWindow.Capture.cs (:103-118), tests/DanceLab.View.Tests/LoginReturnTests.cs, knowledge/status/reports/T112s-c9.md,
specs/player/architecture.md (:72-103), бриф и два файла фактов, коммит правки 0f020a54; вызовов: 16 (14 первый проход, 2 дополнение).
