# Ревью первого контура T112s-c6i

Вердикт: не блокирует. Блокирующих замечаний 0, неблокирующих 6, заметок 5.

Копия C:/work/dancelab-wt/t112sc6i, ветка t112sc6i, база c32f5419, коммиты 742a942d (код и тесты,
14 файлов, 63 вставки / 57 удалений) и e6886214 (только knowledge/status/reports/T112s-c6i.md).
Роль только на чтение: сборка, тесты и code_size не запускались.

## Блокирует

1. Пусто. Все пять замен эквивалентны старому коду, отклонений от брифа не найдено.

## Стоит поправить (все не блокирующие)

1. (не блокирующее) Мёртвый параметр element в TutorialActivationRule.Counts.
   tools/player/Features/TutorialActivationRule.cs:20-21 сигнатура
   `Counts(FrameworkElement element, TutorialStep step, bool tutorialOn, string? lastConfirmSource, bool isPracticeElement)`,
   тело :23-36 параметр element не читает: единственное чтение (`ReferenceEquals(element, practiceButton)`)
   удалено, теперь `return isPracticeElement;` (:36). Из-за этого все шесть тестов
   tests/DanceLab.View.Tests/TutorialActivationRuleTests.cs по-прежнему создают настоящую WPF-кнопку
   (`var button = new Button();` перед утверждениями :21, :31, :52, :62, :72) в STA ради неиспользуемого
   аргумента и в сбойной среде падают по Win32Exception (отчёт задачи, раздел 3: финально 6 из 6, база 2 из 6).
   Правило стало чистой функцией: снять параметр (решение ведущего, в брифе оговорён только тип элемента
   в сигнатурах) или записать в отчёте, почему он остаётся. Со снятым параметром шесть тестов становятся
   безоконными и зелёными в любой среде.

2. (не блокирующее) Затронутый класс тестов не прогнан. tests/DanceLab.View.Tests/NextUpAdvisorTests.cs:22
   `private readonly StubHistoryHost host;`, :31 `host = new StubHistoryHost(root);`, :205-210 тест
   AdvisorDebug_GoesToHostSayDebug: `advisor.AdvisorDebug("advisor: проверка");` и
   `Assert.Contains("SayDebug advisor: проверка", host.Calls);`. Это вторая проверка изменённого тела
   NextUpAdvisor.AdvisorDebug через изменённую заглушку, но фильтр в отчёте задачи (раздел 3, строка 86)
   только `AttemptFlowCommandsTests|AttemptFeatureTests|HistoryFeatureTests|TutorialFeatureTests|TutorialActivationRuleTests`.
   Там же не прогнаны классы, собирающие изменённую заглушку TutorialViewStub: TutorialStepTickerTests.cs:17, :29
   и ClockTestsD2.cs:199 (`new TutorialViewStub()`). По чтению кода они должны быть зелёными (заглушка
   выполняет действие сразу, предикат тот же), но это не показано. Прогнать до слияния.

3. (не блокирующее) Ложный комментарий там же: NextUpAdvisorTests.cs:202-203
   `/// <summary>Факт: отладка клиента модели идёт в SayDebug окна (заглушка отдаёт` /
   `/// Dispatcher текущего потока; history, раздел 5, T103d2b).</summary>`. Планировщика у заглушки больше
   нет: HistoryFeatureTests.Helpers.cs:103 `public void RunOnUi(Action action) => action();`.

4. (не блокирующее) Мёртвые using System.Windows.Threading в тестах. Команда
   `grep -nE "Dispatcher|Threading" tests/DanceLab.View.Tests/HistoryFeatureTests.Helpers.cs tests/DanceLab.View.Tests/HistoryFeatureTests.Advisor.cs`
   даёт только строки самих using: Helpers.cs:15 и Advisor.cs:18. В Helpers.cs до правки using работал
   (база c32f5419: :80 `DispatcherValue = Dispatcher.CurrentDispatcher`, :104 `public Dispatcher Dispatcher => DispatcherValue;`),
   то есть мёртвым его сделала эта задача; в Advisor.cs он был не нужен уже на базе (только слова в комментарии
   и имени теста), но дифф переписал шапку этого файла и using оставил. В AttemptFlowCommandsTests.cs тот же
   using заданием снят (дифф, строка 14), здесь для единообразия надо так же.

5. (не блокирующее) Зелёный после возврата не показан и не выписан. Отчёт задачи, раздел 4 пункт 3: поломка
   заглушки даёт логические падения HoldStep_NodDoesNotPress_HoldDoes и SideArmStep_SideArmPressOnButton_CountsStep,
   «правки возвращены»; раздел 3: в финальном прогоне TutorialFeatureTests 3 падения, все Win32Exception,
   как и в базовой линии (NodStep_, HoldStep_, SideArmStep_). Требование 2 брифа: «верни и покажи зелёный».
   В разделе 5 «Не подтверждено» этого пункта нет (там два других). Возвращённая заглушка по чтению верна
   (TutorialFeatureTests.Helpers.cs:41 `ReferenceEquals(element, PracticeButton)`), поэтому это пробел отчёта,
   а не кода: дописать в «Не подтверждено» или повторить прогон до 6 раз по брифу.

6. (не блокирующее) Сравнение «другой элемент» осталось без проверки продукта.
   TutorialActivationRuleTests.cs:70-72 DoesNotCount_ForOtherElement теперь проверяет лишь
   `return isPracticeElement;` при ложном признаке; само сравнение переехало в
   PreGameChrome.Tutorial.cs:53 `public bool IsPracticeButton(FrameworkElement element) => ReferenceEquals(element, tutorialPracticeButton);`
   и тестов не имеет; в TutorialFeatureTests.Practice.cs только положительные случаи
   (:50, :86, :126 `view.PracticeButton = button;`, нажимается всегда учебная кнопка). Это следствие
   согласованного дизайна, не ошибка исполнителя. Дешёвое дополнение с окном: одна проверка в
   Regression/PreGameTutorialStepsRegression.cs (там уже есть `window.preGame.TutorialPracticeButton`, :85):
   IsPracticeButton истинен для учебной кнопки и ложен для другого элемента.

## Заметки

1. Отчёт задачи, раздел 1: «Всего в диффе 13 файлов (9 продуктовых, 4 тестовых)», фактически 14 (9 + 5):
   `git diff --stat c32f5419..742a942d` выводит «14 files changed, 63 insertions(+), 57 deletions(-)»;
   раздел 6 того же отчёта говорит 14. Строка в разделе 1 устарела.
2. В перечне читателей публичного свойства TutorialPracticeButton пропущен
   tools/player/Regression/E2ePreGameStyles.cs:122 `var practice = window.preGame.TutorialPracticeButton;`.
3. tools/player/MainWindow.Input.cs:128 `if (!tutorialOn || !ReferenceEquals(element, preGame.TutorialPracticeButton))`:
   окно само сравнивает с кнопкой рядом с новым предикатом вида. Вне объёма брифа, кандидат на следующую задачу.
4. Порядок остановки таймера не утверждается: заглушка пишет только признак
   (AttemptFlowCommandsTests.cs:33), в список Calls его не пишет. Прежде таймер в Calls тоже не попадал,
   так что это не ослабление. При желании писать «StopCountdownTimer» в Calls и проверять место в BeginPreview.
5. Копия в исходном состоянии: `git status --short` показывает только незатреканные commit-msg-1.txt и
   commit-msg-2.txt (в коммиты не попали, как велено брифом); `git diff --stat 742a942d..HEAD` содержит
   только отчёт задачи.

## Ответы по шести вопросам

1. Эквивалентность подтверждена по всем пяти местам.
   - Таймер: tools/player/Features/AttemptFlowCommands.cs:73, :86, :97 `host.StopCountdownTimer();` стоит
     ровно на месте `host.CountdownTimer.Stop();` (дифф, ханк @@ -65,41 +65,41 @@: три замены одной строки,
     соседи не тронуты). Реализация AttemptOpsHost.cs:221
     `void IAttemptCommandsHost.StopCountdownTimer() => countdownTimer.Stop();` на том же поле :64
     `private readonly DispatcherTimer countdownTimer;` (заполняется в конструкторе :110), которое возвращал
     прежний член `=> countdownTimer`. Порядок в BeginPreview сохранён: между `host.SetPauseMenuCore(false);` (:96)
     и `host.CountdownRemaining = 0;` (:98).
   - Планирование: старое NextUpAdvisor.cs:102-108 `if (host.Dispatcher.CheckAccess()) { host.SayDebug(line); }
     else { host.Dispatcher.InvokeAsync(() => host.SayDebug(line)); }`. Новое окно MainWindow.Advisor.cs:61-70
     `if (Dispatcher.CheckAccess()) { action(); } else { Dispatcher.InvokeAsync(action); }`, действие в
     NextUpAdvisor.cs:102 `host.RunOnUi(() => host.SayDebug(line));`. Dispatcher окна тот же, что возвращал
     прежний член `INextUpAdvisorHost.Dispatcher => Dispatcher`. Есть доступ: прямой синхронный вызов того же
     замыкания. Нет доступа: то же замыкание в той же перегрузке InvokeAsync(Action), тот же отложенный результат.
     Разница только в создании замыкания и в прямом пути, на поведение не влияет.
   - Кнопка: TutorialFeature.cs:219-220 передаёт `preGame.IsPracticeButton(element)`; вид
     PreGameChrome.Tutorial.cs:53 сравнивает с `tutorialPracticeButton` (:240 `=> tutorialView.PracticeButton`),
     с тем же объектом, с которым фича сверяла раньше через свойство :50 `=> tutorialPracticeButton!`
     (на базе член интерфейса реализовывался этим свойством неявно: `git show c32f5419:tools/player/PreGameChrome.Tutorial.cs`
     даёт только :32 и :50).

2. Поверхности верны. IAttemptCommandsHost без таймера, с `void StopCountdownTimer();`
   (AttemptFlowCommands.cs:34), using System.Windows.Threading снят. INextUpAdvisorHost без планировщика,
   с `void RunOnUi(Action action);` (INextUpAdvisorHost.cs:24). ITutorialView без кнопки, с
   `bool IsPracticeButton(FrameworkElement element);` (ITutorialView.cs:34). Тип параметра FrameworkElement:
   это элемент цели жеста из события GestureController.Activated (факты, 7.2), он приходит в
   TutorialFeature.cs:217 `OnTutorialMethodActivated(FrameworkElement element)` и уходит из фичи в вид.
   Исключение подтверждаю: контроль из вида в фичу не течёт, фича лишь спрашивает вид о событийном аргументе.
   Реализации на тех же полях (см. пункт 1). Единственные реализаторы: AttemptOpsHost.cs:50,
   MainWindow.Advisor.cs:18, PreGameChrome.Tutorial.cs:32 и три заглушки (команда
   `grep -rnE "(interface|class)\s+\w+.*\b(IAttemptCommandsHost|INextUpAdvisorHost|ITutorialView)\b" tools/player tests`),
   параллельных копий знаний нет. Заголовки правдивы: INextUpAdvisorHost.cs:8-10 «выполнение действия в потоке
   интерфейса», AttemptFlowCommands.cs:32-33, ITutorialView.cs:31-33.

3. TutorialActivationRule. Семантика пустой кнопки сохранена: раньше ReferenceEquals(element, null) давал ложь
   для любого не-null элемента (аргумент события не допускает null), теперь тот же ReferenceEquals с тем же
   допускающим null полем делает вид; случай «null-элемент и пустая кнопка» даёт истину и раньше, и теперь.
   Тесты: 7 вызовов и 7 утверждений с прежними ожидаемыми значениями (TutorialActivationRuleTests.cs:21, :31,
   :32, :42, :52, :62, :72), ни одно не удалено и не перевёрнуто. Ослаблено одно: DoesNotCount_ForOtherElement
   (см. «Стоит поправить» 6). Все шесть по-прежнему строят WPF-кнопку в STA (см. «Стоит поправить» 1).

4. Заглушки переведены как велено: AttemptFlowCommandsTests.cs:24 признак, :33 `=> StopCountdownTimerCalled = true;`
   с утверждениями :101, :116, :140; HistoryFeatureTests.Helpers.cs:103 мгновенное выполнение (SayDebug и прежде
   шёл синхронно, так как заглушка отдавала Dispatcher текущего потока); TutorialFeatureTests.Helpers.cs:41
   предикат по заданному элементу. Подтверждаю оценку исполнителя: тела MainWindow.Advisor.cs:61-70 и
   PreGameChrome.Tutorial.cs:53 безоконными тестами не достигаются, тесты строят только заглушки, а MainWindow
   и PreGameChrome в конструкторах создают элементы WPF. Дешёвого безоконного способа нет: он потребовал бы
   новой абстракции поверх пяти строк (бриф новые поверхности запрещает). Что дёшево: снять мёртвый параметр
   Counts («Стоит поправить» 1), тогда TutorialActivationRuleTests уходят от STA и WPF; для IsPracticeButton
   одна проверка с окном в готовой регрессии («Стоит поправить» 6); для RunOnUi достаточно сверки тел из пункта 1.

5. Побочных правок нет; переименование теста AdvisorDebug_GoesThroughDispatcherToSayDebug в
   AdvisorDebug_GoesThroughRunOnUiToSayDebug (HistoryFeatureTests.Advisor.cs:117) оправдано. Длина: максимум 191
   строка кода в 14 файлах (подсчёт grep: непустые строки без чисто комментариев; TutorialFeatureTests.Helpers.cs
   191, HistoryFeatureTests.Helpers.cs 183, AttemptOpsHost.cs 172, TutorialFeature.cs 172, NextUpAdvisor.cs 165),
   всё не длиннее 200, сходится с отчётом (code_size: перелимита 0). Комментарии внутри диффа правдивы; ложные
   и мёртвые остались только вне диффа («Стоит поправить» 3, 4). file:line отчёта задачи проверены и верны:
   AttemptFlowCommands.cs:34/:73/:86/:97, AttemptOpsHost.cs:221, INextUpAdvisorHost.cs:24, MainWindow.Advisor.cs:61-70,
   NextUpAdvisor.cs:102, ITutorialView.cs:34, PreGameChrome.Tutorial.cs:53, TutorialActivationRule.cs:19-21 и :36,
   TutorialFeature.cs:219-220, AttemptFlowCommandsTests.cs:24/:33/:101/:116/:140, HistoryFeatureTests.Helpers.cs:9/:103,
   HistoryFeatureTests.Advisor.cs:12/:117, TutorialFeatureTests.Helpers.cs:41. Пересечения с T112s-c6g нет:
   `git diff --name-only c32f5419..742a942d` не содержит ISensorSessionHost, SensorSessionController,
   MainWindow.Capture.cs, ISettingsHost, SettingsFeature, MainWindow.Settings.cs, Startup/WindowChromeSetup.cs.
   Детектор повторён: `grep -nE "\b(DispatcherTimer|Dispatcher|Button|ComboBox|Brush|Grid|Canvas|TextBlock|TextBox|UIElement|Panel|Border)\b"`
   по трём файлам интерфейсов даёт 0 строк, exit=1, как в отчёте.

6. По брифу сделано всё: три пункта дизайна, детектор 0, заглушки по дизайну, запретные файлы не тронуты,
   перелимита нет, мутации возвращены. Не сделано или не показано: прогон NextUpAdvisorTests и ещё двух классов
   на изменённых заглушках («Стоит поправить» 2), зелёный после возврата для HoldStep_ и SideArmStep_ (5),
   ложный комментарий и мёртвые using в тестах (3, 4). Слияние не блокирует ничто; условие перед слиянием одно:
   прогнать NextUpAdvisorTests (и рядом TutorialStepTickerTests, ClockTestsD2).

## Не подтверждено

- Сборка 0 ошибок / 0 предупреждений, прогоны тестов, code_size и все проверки падения: не повторялись
  (роль только на чтение), взяты из отчёта задачи.
- Безоконное покрытие тел MainWindow.Advisor.cs:61-70 и PreGameChrome.Tutorial.cs:53: недостижимо, тела сверены
  со старым кодом по диффу.
- Зелёный HoldStep_NodDoesNotPress_HoldDoes и SideArmStep_SideArmPressOnButton_CountsStep после возврата мутаций:
  не показан ни исполнителем, ни мной (среда).
- Точный счётчик code_size: считал grep, а не node tools/code_size/code_size.ts.

Просмотрено: дифф 14 файлов (5 тестовых, 9 продуктовых) + NextUpAdvisorTests.cs, TutorialStepTickerTests.cs, ClockTestsD2.cs, PreGameChrome.Tutorial.cs (база и кончик), AttemptOpsHost.cs, MainWindow.Input.cs — 13 вызовов

## Дополнение после правки

Правка: 135b4d88 (код по ревью, 7 файлов) и e35285b4 (отчёт). main не менялся: `git merge-base HEAD main`
даёт c32f5419, `git rev-parse --short main` даёт c32f5419. Вердикт тот же: не блокирует. Новых блокирующих 0,
новых неблокирующих 1, заметок 3.

### Блокирует

1. Пусто.

### Стоит поправить (не блокирующее)

1. (не блокирующее) Фраза «Dispatcher подставляется заглушкой» осталась в шапках четырёх тестовых файлов.
   Команда `grep -rnE --include=*.cs "Dispatcher подставляется заглушкой" tests` (bin и obj исключены) выводит:
   HistoryFeatureTests.AppendAttempt.cs:9, HistoryFeatureTests.Recommendations.cs:9,
   HistoryFeatureTests.EnsureHistory.cs:9 (`// авто-советчике. Окно и WPF-видео не создаются; Dispatcher подставляется заглушкой.`)
   и NextUpAdvisorTests.cs:5 (`// не создаются; Dispatcher подставляется заглушкой.`). Планировщика у заглушки
   нет с первого круга: HistoryFeatureTests.Helpers.cs:103 `public void RunOnUi(Action action) => action();`.
   Правка исправила только :202-203 в NextUpAdvisorTests.cs. Честно о первом круге: три заголовка
   HistoryFeatureTests.* я тогда не нашёл, моя проверка (grep по Dispatcher|Threading) охватывала только файлы
   .Helpers.cs и .Advisor.cs; строка 5 NextUpAdvisorTests.cs тоже прошла мимо.

### Заметки

1. Новый тест не проверяет источник нажатия. В положительном SideArmStep_SideArmPressOnButton_CountsStep есть
   `Assert.Equal("side-arm", controller.LastConfirmSource);` (TutorialFeatureTests.Practice.cs:133), в новом
   (:147-184) его нет. Без него тест пройдёт и тогда, когда шаг не засчитан из-за источника, а не из-за признака
   вида. Процедура та же, что в положительном тесте, так что риск мал; одна строка делает тест самодоказательным.
2. В новом тесте переменная targets из BuildTarget не используется (:161, дальше только otherTargets :173-177);
   `Assert.Empty(activations);` (:180) выполнится всегда, учебная кнопка в цели не подана. Короче
   `var (_, button, activations) = BuildTarget(controller);`.
3. Отчёт задачи: строка 75 по-прежнему «Всего в диффе 13 файлов (9 продуктовых, 4 тестовых)» (верно 14, поправка
   есть только в разделе 6, :152-153); `return isPracticeElement;` стоит в TutorialActivationRule.cs:35, а не :34
   (раздел 7, строка 160, и сообщение ведущего); E2ePreGameStyles.cs:122 в перечне читателей свойства так и не
   упомянут (grep по отчёту: 0 строк).

### Ответы по пяти вопросам

1. Правило: поведение то же. Тело правила правка не тронула (дифф 135b4d88 по TutorialActivationRule.cs: снят
   using System.Windows, по одной строке сводок класса и метода, сигнатура :19-20
   `Counts(TutorialStep step, bool tutorialOn, string? lastConfirmSource, bool isPracticeElement)`,
   `return isPracticeElement;` :35). Вызов TutorialFeature.cs:219-220
   `Counts(tutorialStep, tutorialOn, gestures.LastConfirmSource, preGame.IsPracticeButton(element))` передаёт
   те же четыре значения в том же порядке, элемент по-прежнему уходит в предикат вида. Нет кнопки тренировки:
   вид даёт ложь (ReferenceEquals с пустой целью), правило возвращает ложь, как и в первом круге. Тесты правила:
   6 фактов, 7 утверждений (TutorialActivationRuleTests.cs:18, :24, :25, :31, :37, :43, :49) с теми же шагом,
   источником, tutorialOn и признаком, что и в первом круге; ни одно не удалено и не перевёрнуто; без STA и без
   WPF (usings :4-6 только Gestures, Player, Xunit). Переименования правдивы:
   Counts_ForHoldStepWithMatchingSourceAndPracticeFlag (:16) и DoesNotCount_WhenPracticeFlagIsFalse (:47) вместо
   ForOtherElement. Ослабления нет: утверждение с ложным признаком и раньше проверяло только возврат признака.

2. Комментарий :202-203 исправлен («RunOnUi заглушка выполняет действие сразу»), using System.Windows.Threading
   снят в HistoryFeatureTests.Helpers.cs и HistoryFeatureTests.Advisor.cs (дифф 135b4d88). Новых мёртвых
   директив нет: в TutorialActivationRule.cs остался только `using DanceLab.Core.Gestures;` (:3, FrameworkElement
   в файле больше нет), в TutorialActivationRuleTests.cs только :4-6. Замечание снято наполовину: та же фраза
   осталась в четырёх шапках («Стоит поправить» 1).

3. Новый тест SideArmStep_PressOnOtherElement_DoesNotCount (TutorialFeatureTests.Practice.cs:147-184) проверяет
   именно это и на уровне заглушки вида. Заглушка: `view.PracticeButton = button;` (:162), её предикат
   TutorialFeatureTests.Helpers.cs:41 `ReferenceEquals(element, PracticeButton)`. Нажимается второй настоящий
   элемент `var other = new Button { Width = 120, Height = 48, Content = "Другая" };` (:164), он единственная цель
   жестов (:173 otherTargets). Утверждения: `Assert.Single(otherActivations);` (:179, другой элемент действительно
   нажат), `Assert.Equal(2, flow.Events.Count);` (:181, только два события сетапа, TutorialStepDone нет),
   `Assert.Equal(TutorialStep.SideArm, feature.tutorialStep);` (:182). Если бы фича передала правилу истину вместо
   признака вида, шаг бы засчитался и :181, :182 упали. Проверяется ложная ветвь предиката заглушкой, не продуктом:
   тело PreGameChrome.Tutorial.cs:53 по-прежнему без теста, в отчёте это записано (:198-201). Имя правдиво: шаг
   SideArm, нажатие на другой элемент, шаг не засчитан. Уточнение в заметке 1.

4. Пересечения с T112s-c6g нет: `git diff --name-only c32f5419..HEAD` выводит 17 файлов (14 первого круга,
   NextUpAdvisorTests.cs, TutorialFeatureTests.Practice.cs, отчёт задачи), ни одного из ISensorSessionHost,
   SensorSessionController, MainWindow.Capture.cs, ISettingsHost, SettingsFeature, MainWindow.Settings.cs,
   Startup/WindowChromeSetup.cs. Детектор по трём интерфейсам повторён: 0 строк, exit=1. Рабочее дерево чистое,
   кроме незатреканных commit-msg-1..4.txt (в коммитах их нет).

5. Осталось. Из шести «Стоит поправить» первого круга: 1 снят; 2 снят (отчёт :168-177: фильтр
   TutorialActivationRuleTests + NextUpAdvisorTests + TutorialStepTickerTests + ClockTestsD2 +
   AttemptFlowCommandsTests + HistoryFeatureTests, Passed 62 / Failed 0, 10 фактов NextUpAdvisorTests по именам);
   3 снят наполовину (см. выше); 4 снят; 5 принят и записан в «Не подтверждено» (отчёт :195-197); 6 закрыт на
   уровне заглушки новым тестом, тело вида осталось без проверки и это записано (:198-201). Заметки первого круга:
   1 признана в разделе 6 отчёта, строка :75 не поправлена; 2 (E2ePreGameStyles.cs:122) осталась; 3
   (MainWindow.Input.cs:128, следующая задача), 4 (порядок остановки таймера, необязательно) и 5 (commit-msg-*.txt)
   без изменений. Слияние не блокирует ничто.

### Не подтверждено (дополнение)

- Прогоны, сборка 0/0 и code_size после правки: взяты из отчёта задачи, не повторялись.
- Зелёный HoldStep_NodDoesNotPress_HoldDoes после возврата мутации не показан ни исполнителем (6 из 6 по среде),
  ни мной; зелёный нового теста показан один раз из 6 (отчёт :186-190).
- Есть ли мёртвый using System.Windows.Threading рядом с тремя заголовками HistoryFeatureTests.AppendAttempt.cs,
  .Recommendations.cs, .EnsureHistory.cs: не проверял, бюджет вызовов на дополнение исчерпан.

Просмотрено: дифф 14 файлов + NextUpAdvisorTests.cs, TutorialStepTickerTests.cs, ClockTestsD2.cs, PreGameChrome.Tutorial.cs, AttemptOpsHost.cs, MainWindow.Input.cs (первый круг) и дифф правки 7 файлов, отчёт задачи, ConfirmMethodsMaskTests.Helpers.cs (дополнение) — 19 вызовов (13 + 6)
