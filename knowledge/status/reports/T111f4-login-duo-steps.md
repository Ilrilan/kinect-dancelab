# T111f4 (вход вдвоём): строки шага Login.Duo

Статус: готово (задачи j1, j1b и j2).

## Ход работы

- Прочитан бриф, контракт (таблица «Вход (экран Login)», поправка 11:20, «Механизм» п. 4/7/8), факты входа вдвоём, образец входа соло.
- Ядро: RitualOutcomes.BodiesLost; PreGameGuards.DuoSoloPinned и RitualBodiesLost; Targets: DuoAskSoloPrefix + строитель DuoAskSolo(side), действия DuoVoiceYes, DuoVoiceNo, LoginDuoLost.
- Ядро: строка шага Login.Duo в PlayerFlow.PreGame.Login.cs по таблице; помощник AfterLogin получил необязательный guard (вариант DuoSoloPinned); действие Press для целей с аргументом: приставка с двоеточием (ключ реестра окна, как в клетках строки экрана и тесте Execute).
- Фича: ApplyDuoAnswer подаёт flow.Emit(Press, цель строителя) по виду действия правила; None при вопросе: как сегодня, без команды; новые AskSolo, DuoLost, DuoSlotProfilePinned; ветка SwitchedSolo подаёт LoginOutcome RitualBodiesLost.
- Вид: пара VoiceYes/VoiceNo и HeadAnswer в UpdateLoginDuo сняты, событие DuoAnswerRequested снято (объявление было в PreGameChrome.Login.cs, не в PreGameChrome.cs, подъёмов не осталось).
- Окно: регистрации DuoAskSoloPrefix, DuoVoiceYes, DuoVoiceNo, LoginDuoLost; условия DuoSoloPinned и RitualBodiesLost; подписка DuoAnswerRequested снята; интерфейс ILoginFlowNode дополнен AskSolo, VoiceYes, VoiceNo, DuoLost.
- VoiceQuestionStep: добавлен экран Login (восемь шагов-вопросов); оба места с preGame.HasHeadAnswer в MainWindow.Input.cs заменены на VoiceQuestionStep(Login, шаг).
- Заглушка узла: AskSolo, VoiceYes, VoiceNo, DuoLost.

## Код готов

Фактический список упавшего (полная проверка copy_check j1 tj1, затем точечные прогоны):

- Сборка решения (src, tools): чисто, 0 предупреждений и 0 ошибок в коде задачи.
- tests/DanceLab.View.Tests не собирается (поэтому тесты окна не запускались):
  - tests/DanceLab.View.Tests/LoginDuoAnswerTests.cs, строки 64 и 98: error CS1061 'PreGameChrome' does not contain a definition for 'DuoAnswerRequested' (событие снято по пункту 4 брифа; старый тест подписок, переводит следующий исполнитель).
- tests/DanceLab.Core.Tests: 1 упавший из 1077 (пройдено 1074, пропущено 2):
  - PlayerFlowPreGameLoginRowsTests.LoginFamily_PressKeyNames_MatchTargetList (Expected 13, Actual 14: в семействе появился ключ Press Duo.AskSolo:); старый тест, следующий исполнитель.
- Снимок таблицы PlayerFlowTableSnapshot обновлён и зелёный: Login 219/13 стало 228/15 (сообщение теста; прогон copy_test core PlayerFlowTableSnapshot: Passed, 2 теста).
- Voice.Tests: Passed (22); Capture.Tests: Passed (93).

## Итог

### Подтверждено

- Строки шага Login.Duo по таблице контракта: пять кнопок места (SlotAccept на Duo, SlotProfile на Profiles без шага, SlotNewProfile на DuoNew, Solo с вариантами DuoSoloPinned на «Вход» иначе на Menu, Play на «Вход»), вопрос AskSolo на Duo, Confirm/Cancel на Duo с действиями Duo.VoiceYes/Duo.VoiceNo, LoginOutcome с условием RitualBodiesLost на Login.Counting с действием Login.DuoLost.
- Поправка 11:20 подтверждена кодом: условие DuoSoloPinned читает место из аргумента цели и спрашивает фичу (DuoSlotProfilePinned); голос на входе слушает на восьми шагах-вопросах (VoiceQuestionStep, экран Login), на Counting, NoSensor и Remeasure не слушает; имена действий Press по правилу имени цели.
- Ответ места (кивок и покачивание тела своего места, голос без места) больше не исполняется фичей сам: ApplyDuoAnswer пропускает ответ через duoLogin.Answer и подаёт flow.Emit(Press, цель строителя) с источником Program; None при показанном вопросе снимает флаг и обновляет панель без команды; порядок ответов мест в цикле тика сохранён (проверка смены входа перед каждым ответом).
- Кивок и покачивание головы без места на шаге Duo идут командами Confirm и Cancel в строки шага (клетки шага перекрывают мосты экрана); слой жестов считает их по VoiceQuestionStep.
- Событие DuoAnswerRequested снято: подъёмов не осталось.

### Неверно или неточно

- Бриф (пункт 4) звал объявление DuoAnswerRequested в PreGameChrome.cs: оно в PreGameChrome.Login.cs (было 955), снято там.
- Бриф (пункт 2, строка AskSolo): у клетки строки шага способа ограничить источник нет (FlowKey это вид и цель): строка оставлена без ограничения, как бриф разрешал; кнопки с целью Duo.AskSolo: нет, команду подаёт только фича.
- Бриф (пункт 5, «login.ApplyDuoAnswer» в RegisterLoginFlowActions): метод статический, экземплярного login там нет; регистрации DuoVoiceYes/DuoVoiceNo идут через члены узла VoiceYes/VoiceNo, их явные реализации окна зовут ApplyDuoAnswer(null, true/false) (обёртка MainWindow.Duo.cs над фичей). Поэтому интерфейс ILoginFlowNode дополнен четырьмя членами (AskSolo, VoiceYes, VoiceNo, DuoLost), а не двумя.
- Действия Press строк с аргументом оставлены приставками с двоеточием (Duo.Solo:, Duo.SlotAccept: и т.д.): таковы ключи реестра действий окна и соглашение клеток (тест Execute); в таблице контракта имена показаны без двоеточия как имя строки.

### Пропущено

- Старые тесты не переводились и не правились, кроме разрешённых: заглушка узла (AskSolo, VoiceYes, VoiceNo, DuoLost) и файл снимка таблицы (Login 228/15).
- Из-за несобравшегося проекта DanceLab.View.Tests список упавших тестов окна (ответы входа вдвоём, подписки, пары вида) не получен; следующий исполнитель снимает блок компиляции в LoginDuoAnswerTests.cs и переводит остальное.

## Поправка j1b

Задача: у варианта строки Duo.Solo своё условие (помощник AfterLogin подставлял общее
условие DuoSoloPinned во все четыре варианта, и строка всегда вела на Tutorial.Point при
закреплённом профиле). Поправка контракта 25.12.2026 12:10 (specs/player/trial-pregame-states.md,
под таблицей входа; в копии контракта поправки нет, сверялись по тексту брифа).

### Сделано

- src/DanceLab.Core/Flow/PreGameGuards.Login.cs: вместо DuoSoloPinned три константы
  (значение равно имени): DuoSoloTutorialDue, DuoSoloSceneCheckNoScreen, DuoSoloSceneCheckWanted.
  Комментарий: каждое истинно, когда за местом из аргумента цели закреплён профиль и
  выполнено условие варианта входа.
- src/DanceLab.Core/Flow/PlayerFlow.PreGame.Login.cs: строка Press Duo.Solo:<место> получила
  четыре варианта в порядке таблицы: DuoSoloTutorialDue на Tutorial.Point,
  DuoSoloSceneCheckNoScreen на SceneCheck.NoScreen, DuoSoloSceneCheckWanted на SceneCheck.Point1,
  без условия на Menu; действие у всех Duo.Solo (Targets.DuoSoloPrefix). Помощник AfterLogin
  возвращён к прежнему виду: один параметр action, четыре варианта без параметра условия
  (TutorialDue, SceneCheckNoScreen, SceneCheckWanted, безусловный на Menu). С CSA в строке
  при закреплённом профиле был лишний пятый вариант Menu (дубль, недостижимый), поэтому
  группа Login в таблице стала 227 вариантов вместо 228.
- tools/player_trial/MainWindow.Flow.Login.cs: регистрация DuoSoloPinned снята; три условия
  зарегистрированы лямбдами рядом с остальными условиями входа. Каждое: login.DuoSlotProfilePinned(
  SideOf(Targets.AfterColon(step))) и условие своего варианта. Источники вариантов:
  обучение назрело - Profiles.TutorialDue() (тот же источник, что регистрация PreGameGuards.
  TutorialDue в MainWindow.Flow.Profiles.cs); экран не настроен - session != null &&
  scene.Screen == null (тело IMiscFlowNode.SceneCheckNoScreen, MainWindow.Flow.Misc.cs);
  проверка запрошена - session != null && scene.Screen != null (тело
  IMiscFlowNode.SceneCheckWanted там же). Условия читают данные и ничего не меняют.
- tests/DanceLab.Core.Tests/PlayerFlowTableSnapshot.cs: Login 228/15 стало 227/15
  (числа из сообщения упавшего теста снимка: "Login в снимке 228/15, в таблице 227/15;
  сумма вариантов: снимок 846, таблица 845").

### Проверка

- Команда из брифа: dotnet test tests/DanceLab.Core.Tests (ядро). Итог: Failed: 1,
  Passed: 1074, Skipped: 2, Total: 1077.
- Упавший один: PlayerFlowPreGameLoginRowsTests.LoginFamily_PressKeyNames_MatchTargetList
  (Expected 13, Actual 14). Это известный старый тест из задачи j1 (в семействе появился
  ключ Press Duo.AskSolo:, список целей теста 13 без него); условия и варианты строки
  Duo.Solo он не перечисляет, к поправке j1b не относится, не правил по брифу.
- Тест снимка PlayerFlowTableSnapshotTests зелёный после правки чисел.
- Инвариант имён условий (GuardNames по отражению, FlowMachineRowsFindTests,
  PlayTableTests.Guards, PlayerFlowPreGameProfilesStepRowsTests): зелёные, три новые
  константы названы вариантами таблицы и вошли в множество отражением.
- tools/player_trial собирается отдельно: Build succeeded, 0 Warning(s), 0 ошибок
  (правки окна компилируются; проект тестов окна в копии не собирается, это знает ведущий).

### Не подтвердил или неточно

- Ожидание брифа "Passed! с отказами 0" не достигнуто: в копии до поправки j1b уже падал
  один старый тест ядра (см. раздел Итог задачи j1 выше), он падает и сейчас; других
  отказов нет.
- В tools/player_trial/Features/LoginFeature.cs:657 остался doc-комментарий с именем
  DuoSoloPinned над DuoSlotProfilePinned: файл вне перечня брифа, не правил.
- Контракт в копии (specs/player/trial-pregame-states.md) поправки 12:10 не содержит,
  сверялся по тексту брифа (спеки править запрещено).

## Задача j2 (тесты)


- Прочитан бриф j2, отчёт j1 (разделы «Итог», «Поправка j1b»), старый тест строк семейства Login.
- Сверка по коду: сырые строки семейства (PreGameLoginRows) не менялись; в собранной Table
  клетки шага Duo перекрывают клетки строки экрана (ExpandStepRows, PlayerFlow.PreGameSteps.cs).
  Действия строк с местом остались приставками с двоеточием (Targets.DuoSoloPrefix = "Duo.Solo:"
  и т.д., Targets.PreGame.Login.cs:72-85), вопреки формулировке брифа «без двоеточия»; тесты
  пишут реальные имена, правило имени цели соблюдено как имя строки.
- Пункт 1: в PlayerFlowPreGameLoginRowsTests добавлен ключ Duo.AskSolo: (14 целей), клетка
  AskSolo в ExpectedCells, комментарии 12 целей заменены на 14; ExpectedCells больше не требовал
  правок: To и действия сырых строк совпадают с таблицей ядра.
- Пункт 2: новый файл PlayerFlowPreGameLoginDuoStepRowsTests.cs, 6 фактов на строку шага Duo.
- Пункт 3: LoginDuoAnswerTests переведён (пара HeadAnswer на входе вдвоём не задана; на
  узнанном одиночном входе Yes выполняет LoginAccepted); подтверждено по PreGameChrome.Login.cs
  (UpdateLoginDuo пару не ставит, комментарий 531-534; Accept зовёт LoginAccepted, строка 774).
- Пункт 5: doc-комментарий над DuoSlotProfilePinned (LoginFeature.cs:657) заменён на три имени
  условий DuoSoloTutorialDue, DuoSoloSceneCheckNoScreen, DuoSoloSceneCheckWanted (одна строка).
- Прогон ядра: Passed! - Failed: 0, Passed: 1081, Skipped: 2, Total: 1083 (было 1077, +6 фактов).

## Задача j2 (тесты): итог

### Переведённые и новые тесты

| Файл | Факт | Что проверял | Что проверяет теперь |
|---|---|---|---|
| tests/DanceLab.Core.Tests/PlayerFlowPreGameLoginRowsTests.cs | LoginFamily_PressKeyNames_MatchTargetList | 13 ключей Press семейства | 14 ключей: появился Duo.AskSolo:; в ExpectedCells добавлена клетка вопроса места на шаге Duo |
| tests/DanceLab.View.Tests/LoginDuoAnswerTests.cs | DuoLogin_HeadAnswerYesNo_RaiseDuoAnswerRequested → DuoLogin_HeadAnswerPair_NotSet | пара HeadAnswer.Yes/No задана на входе вдвоём и поднимает DuoAnswerRequested | пара на входе вдвоём не задана: UpdateLoginDuo её не ставит, ответ ведёт строка шага Duo через слой окна |
| tests/DanceLab.View.Tests/LoginDuoAnswerTests.cs | SoloLogin_HeadAnswer_DoesNotRaiseDuoAnswerRequested → SoloLogin_HeadAnswerYes_PerformsLoginAccepted | на одиночном DuoAnswerRequested не поднимается, LoginAccepted выполняется | то же без снятого события: HeadAnswer.Yes узнанного входа выполняет LoginAccepted |
| tests/DanceLab.View.Tests/LoginFeatureTests.DuoAnswer.cs | ApplyDuoAnswer_NodAtPinnedPlace_EntersDuo → ApplyDuoAnswer_NodAtPinnedPlace_EmitsPlayDuoPress | фича исполняет EnterDuo сама (host.Calls) | фича подаёт в автомат Press:Duo.Play (клетка шага Duo, источник Program); для доступа к раковине FlowRecorder она вынесена в StubHost.Flow |
| tests/DanceLab.View.Tests/LoginFeatureTests.DuoAnswer.cs | ApplyDuoAnswer_ShakeAtSuggest_OpensProfileChooser → ApplyDuoAnswer_ShakeAtSuggest_EmitsSlotProfilePress | прямой вызов OpenProfiles и DuoSlotChoosing = 1 | подача Press:Duo.SlotProfile:Right и отсутствие прямого вызова фичи профилей |

Новые факты ядра: 6, файл tests/DanceLab.Core.Tests/PlayerFlowPreGameLoginDuoStepRowsTests.cs
(кнопки мест, Duo.Solo четыре варианта со своими условиями, Duo.Play четыре варианта «Вход»,
AskSolo на шаге, голос Confirm/Cancel на шаге, RitualBodiesLost на Counting).

### Прогоны

- Ядро (команда брифа): Passed!  - Failed:     0, Passed:  1081, Skipped:     2, Total:  1083
- Вид (команда брифа): Passed!  - Failed:     0, Passed:  2000, Skipped:     0, Total:  2000

### Не подтвердил и снятые утверждения

- Бриф (пункт 1, «действия у строк с местом теперь без двоеточия»): не подтвердил. Реальные
  действия строк с местом остались приставками с двоеточием (Targets.DuoSoloPrefix = "Duo.Solo:"
  и т.д., Targets.PreGame.Login.cs:72-85; таковы ключи реестра действий окна). Старый
  ExpectedCells этому соответствовал, правились только список ключей и добавление AskSolo.
  Формулировка контракта «Duo.SlotAccept» без двоеточия является именем строки.
- Assert.Contains("EnterDuo", host.Calls) снят, покрытие: подача Press:Duo.Play (факт фичи),
  строка Duo.Play с четырьмя вариантами «Вход» (новый факт ядра 3) и исполнение действий
  окна (FlowPreGameActionsTests.Login.cs).
- Assert.Equal(1, host.DuoSlotChoosing) снят, покрытие: строка Duo.SlotProfile ведёт в
  Profiles без шага, место решает читатель (новый факт ядра 1), исполнение по сторонам: 
  FlowPreGameActionsTests.Login.cs:41-45 (OpenDuoSlotProfiles:Left/Right).
- Источник Program поданной команды раковиной FlowRecorder не записывается: IPreGameFlow.Emit
  принимает только вид и цель, источник фиксирует единственная реализация
  (tools/player_trial/Flow/PreGameFlow.cs:36, FlowSource.Program).
- Кандидаты из брифа (MainWindowFlowWiringTests.VoiceYes, LoginDuoConfirmTests.ConfirmOffer,
  LoginRowStabilityTests, GestureHeadTests, FlowSceneButtonsTests, SettingsScreenTests):
  при первом прогоне вида зелёные, не касались снятого механизма, не тронуты.
- Пункт 5: doc-комментарий над DuoSlotProfilePinned заменён на имена трёх условий
  (LoginFeature.cs:657, одна строка); файлы пунктов 1-3 в пределах 200 строк кода.

## Итог ведущего (первый контур задач j1, j1b и j2)

Первый контур задачи j1 нашёл ошибку: помощник построения строки подставлял общее условие закреплённого профиля во все четыре варианта строки `Duo.Solo`, из-за чего при закреплённом профиле строка всегда вела на обучение. Контракт поправлен (7b0266f: у варианта строки одно условие, три составных условия и безусловный переход в меню), код поправлен задачей j1b; правка сверена по трём файлам: три константы условий в ядре, строка четырьмя вариантами в порядке таблицы, регистрации условий в окне (закрепление профиля за местом из аргумента цели и условие варианта входа: обучение назрело по `Profiles.TutorialDue`, экран не настроен и проверка запрошена по данным сцены окна; условия только читают). Тесты задачи j2: шесть новых фактов ядра по строкам шага `Login.Duo` (кнопки мест, четыре варианта `Duo.Solo` со своими условиями, четыре варианта `Duo.Play`, вопрос места, голос «да» и «нет», исход с пропавшими телами), список ключей Press дополнен до 14, пять фактов вида переведены с прямого исполнения ответа на подачу команды в автомат; для каждого снятого утверждения названо покрывающее (подача Press с целью кнопки, строка таблицы, исполнение действий окна). Кандидаты из брифа, не касавшиеся снятого механизма, зелёные и не тронуты. Числа в копии (база 202a31f): Core 1083 всего (2 пропуска), View 2000, отказов 0. Прогон с окном по набору «вдвоём» назначен после слияния.

Неточность брифа ведущего: в брифе j2 было сказано, что действия строк с местом в ядре записаны без двоеточия; в коде действия остались приставками с двоеточием (ключи реестра действий окна), имя без двоеточия в контракте обозначает строку. Исполнитель сверил тесты по реальной таблице.

Расход: три исполнителя: j1 3,53 миллиона токенов и 79 вызовов (бюджет 65 превышен), j1b 0,84 миллиона и 32 вызова, j2 1,96 миллиона и 54 вызова.
