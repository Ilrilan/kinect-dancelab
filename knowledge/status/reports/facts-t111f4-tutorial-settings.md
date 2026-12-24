# T111f4, разведка 2: обучение и страницы настроек (24.12.2026)

Назначение: факты для подпунктов контракта T111f4 «внутренние шаги экранов как шаги состояний» (`specs/player/trial-architecture.md`) по областям обучения и страниц настроек; дополняет общий список `facts-t111f4-bridges.md`. Собрано исполнителем-разведчиком (только чтение кода) 24.12.2026 на основной ветке 84431bb. Итог разведчика: все поля и 7 значений шага обучения с триггерами и завершением (около 30 строк фактов); команда пропуска обучения и мост кивка на обучении с обработчиками; счётчики читателей шага обучения по 12 файлам с примерами и по 129 файлам без читателей; поле номера страницы настроек с писателями, читателями и парами ответов на обеих страницах; пять непонятных мест. Не собраны построчные примеры для PreGameChrome.cs (5 обращений), PreGameTutorialStepsRegression.cs (28) и TutorialFeatureTests.cs (60): только числа. Тело окончания обучения в файле окна отсутствует, это пересылка в фичу. Ведущий принял отчёт как собрание фактов; сверка формулировок с кодом делается при написании подпунктов. Ниже отчёт разведчика.

# Факты T111f4: обучение и страницы настроек (разведка 2)

Дата: 24.12.2026. Только чтение кода, без предложений по переделке.

## 1. Обучение: TutorialFeature

Файл фичи: `tools/player_trial/Features/TutorialFeature.cs` (441 строка, один файл, не разделён).
Пересылки окна: `tools/player_trial/MainWindow.Tutorial.cs` (строки 15-45: поле `tutorial`,
методы-пересылки, реализация ITutorialHost). Ссылки на TutorialFeature: MainWindow.cs,
MainWindow.Flow.Misc.cs, MainWindow.Tutorial.cs, Features/AttemptFeature.cs,
Features/ProfilesFeature.cs, Features/SceneFeature.cs, Features/SettingsFeature.cs,
src/DanceLab.Core/Flow/PlayerFlow.PreGame.Misc.cs, tests/DanceLab.View.Tests/TutorialFeatureTests.cs.

Поля:
- `tutorialOn`: `internal bool tutorialOn;` TutorialFeature.cs:128 (обучение идёт, открыто потоком).
- `tutorialStep`: `internal TutorialStep tutorialStep = TutorialStep.Point;` TutorialFeature.cs:129.
- Пересылки в окне: MainWindow.cs:756 `private bool tutorialOn { get => tutorial.tutorialOn; }`,
  MainWindow.cs:757 `private TutorialStep tutorialStep { get => tutorial.tutorialStep; }`.
- Тип: `public enum TutorialStep` в src/DanceLab.Core/Gestures/GestureLeader.cs:9-32,
  значения: Point, Nod, SideArm, Foot, Hold, Shake, Stop (7 значений; Stop: «поза остановки
  держится четыре секунды», комментарий строки 30).

Переход к следующему шагу по значениям (все через `NextTutorialStep`, TutorialFeature.cs:343-368;
он ищет текущий шаг в `tutorialPlan` и зовёт `StartTutorialStep(tutorialPlan[index + 1])`,
TutorialFeature.cs:367; на последнем шаге плана: `journal?.Reason("обучение пройдено")` и
`FinishTutorial()`, TutorialFeature.cs:362-363):
- Point: метод `StepTutorial` (TutorialFeature.cs:294), ветка 317-325: `tutorialPointSec` копится,
  пока `gestures.CursorVisible`, при `>= tuning.HoldSec`, NextTutorialStep (324). Триггер: таймер
  шага (тикающий StepTutorial) плюс удержание курсора время из настройки.
- Nod: обработчик окна `OnGestureActivated` (MainWindow.Input.cs:652, ветка 662-665): при
  `tutorialOn`, элемент равен `preGame.TutorialPracticeButton` и шаг Nod, NextTutorialStep.
  Триггер: жест-кивок на учебной кнопке (событие gestures.Activated, подписка MainWindow.cs:1649).
- SideArm, Foot, Hold: обработчик фичи `OnTutorialMethodActivated` (TutorialFeature.cs:377-398):
  источник шага ("side-arm"/"foot"/"hold") совпал с `gestures.LastConfirmSource` и элемент равен
  TutorialPracticeButton, NextTutorialStep (397). Триггер: жест на учебной кнопке.
- Shake: команда Cancel "LegacyTutorialShake" из таблицы (PlayerFlow.Screens.cs:83), обработчик
  MainWindow.Input.cs:504-510: при `tutorialOn && tutorialStep == TutorialStep.Shake`, NextTutorialStep (508), иначе ничего. Триггер: жест-покачивание как команда Cancel.
- Stop: `StepTutorial`, ветка 327-337: `tutorialStopTracker.Update(...) == StopPoseState.Fired`, NextTutorialStep (335). Триггер: удержание позы остановки, счёт по реальному времени.

Что показывается в конце обучения и после отказа:
- `FinishTutorial` (TutorialFeature.cs:403-425): `tutorialOn = false`, стоп голоса, маска способов
  к настройкам (RestoreMethodsMask), профиль помечается пройденным (WithTutorialDone,
  SaveProfiles, preGame.SetProfiles, 413-421), `preGame.Show(PreGameScreen.Menu)` (423),
  `OpenSceneCheckAfterLogin()` (424): главное меню, затем быстрая проверка сцены.
- Отказ через «Пропустить»: Press-цель Targets.TutorialSkip ("Tutorial.Skip") на экране Tutorial
  (PlayerFlow.PreGame.Misc.cs:43-44) ведёт к тому же FinishTutorial (MainWindow.Flow.Misc.cs:96),
  то есть обучение засчитывается.
- Отказ уходом (назад, смена экрана): `StepTutorial`, TutorialFeature.cs:301-308: если режим,
  ступень или CurrentScreen не обучение, то `tutorialOn = false`, стоп голоса, RestoreMethodsMask,
  профиль НЕ отмечается (комментарий 301: «обучение не отмечается (S80)»).

План `tutorialPlan`:
- Объявление: TutorialFeature.cs:130, начальное значение `GestureLeader.TutorialPlan(ConfirmMethods.All)`.
- Пишет: `OpenTutorial` (TutorialFeature.cs:182-192): `tutorialPlan = GestureLeader.TutorialPlan(MethodsMask())`
  на строке 190, затем StartTutorialStep(Point). Маска приходит от SettingsFeature.MethodsMask
  (SettingsFeature.cs:455) через ISettingsActions (TutorialFeature.cs:122).
- Строит ядро: `GestureLeader.TutorialPlan` (GestureLeader.cs:134-164): Point, включённые «да»
  (Nod, SideArm, Foot, CursorHold), Shake, всегда Stop последним; чистая функция, маску не меняет.
- Читают: NextTutorialStep (TutorialFeature.cs:351), StartTutorialStep передаёт вид
  `preGame.ShowTutorialPlan(tutorialPlan)` (TutorialFeature.cs:214); вид по плану строит точки и
  подпись оставшихся шагов (PreGameChrome.Tutorial.cs:71-89).

Открытие обучения: `OpenTutorial` требует UiMode.Game, Stage.PreGame (TutorialFeature.cs:184-187);
кнопка шапки: OpenTutorialFromHeader (TutorialFeature.cs:195-198). Кнопка меню: Press-цель
Targets.TutorialOpen ("Tutorial.Open", Targets.PreGame.Misc.cs:17) в строке Menu
(PlayerFlow.PreGame.Misc.cs:36), действие MainWindow.Flow.Misc.cs:95 -> node.OpenTutorialFromHeader().

## 2. Обучение: команды

- Строка состояния: src/DanceLab.Core/Flow/PlayerFlow.Screens.cs:82-84:
  `[S(PreGameScreen.Tutorial)] = Row((Cancel, S(PreGameScreen.Tutorial), "LegacyTutorialShake"), (Back, S(PreGameScreen.Menu), "HeaderBack"))`.
  Cancel ведёт сам в себя (тот же экран Tutorial), шаг решает действие моста; Back ведёт в Menu.
- Press-цель пропуска: константа `Targets.TutorialSkip = "Tutorial.Skip"`
  (src/DanceLab.Core/Flow/Targets.PreGame.Misc.cs:20); строка Press экрана Tutorial:
  PlayerFlow.PreGame.Misc.cs:43-44 `AddRow(S(PreGameScreen.Tutorial), BridgeCell(Targets.TutorialSkip, PreGameScreen.Tutorial, Targets.TutorialSkip))`.
- Обработчик `LegacyTutorialShake`: MainWindow.Input.cs:504-510: при `tutorialOn && tutorialStep ==
  TutorialStep.Shake` зовёт `NextTutorialStep()` (508); иначе не делает ничего (не реагирует ни
  на покачивание вне шага Shake, ни при выключенном обучении).
- Регистрация цели пропуска: MainWindow.Flow.Misc.cs:96
  `actions.Register(Targets.TutorialSkip, step => node.FinishTutorial())` (комментарий: мост:
  Show(Menu), путь решает действие, TutorialFeature.cs:423); явная реализация узла:
  MainWindow.Flow.Misc.cs:107 `void IMiscFlowNode.FinishTutorial() => FinishTutorial();`.
- Тело `FinishTutorial`: в MainWindow.Flow.Misc.cs тела нет, пересылка ведёт в фичу:
  MainWindow.Tutorial.cs:34 `private void FinishTutorial() => tutorial.FinishTutorial();`,
  тело в TutorialFeature.cs:403-425 (см. раздел 1).
- Там же в реестре Misc: TutorialOpen (MainWindow.Flow.Misc.cs:95), страницы настроек и
  включатели (98-101), явные реализации узла 105-115.

## 3. Обучение: читатели шага вне фичи

Поиск: grep -E "tutorialStep|TutorialStep" (оба написания), группы файлов из брифа.
Файлы с ненулевым числом строк-совпадений:
- tools/player_trial/MainWindow.Input.cs: 4 (506, 508: условие LegacyTutorialShake; 662, 664: шаг Nod в OnGestureActivated)
- tools/player_trial/MainWindow.Tutorial.cs: 3 (30, 32, 33: пересылки OpenTutorial, StepTutorial, NextTutorialStep к фиче)
- tools/player_trial/MainWindow.cs: 3 (305: комментарий internal для Regression/PreGameTutorialStepsRegression; 757: свойство tutorialStep-пересылка; 769: tutorialDemoFrame, комментарий с тем же именем регрессии)
- tools/player_trial/PreGameChrome.Tutorial.cs: 20 (50: свойство CurrentTutorialStep => tutorialStep ?? Point; 71-73: ShowTutorialPlan; 96-100: ShowTutorial хранит шаг в поле chrome; 111, 116, 120: показ по шагу; 165, 180: чтение шага; 198-199: подпись «Осталось шагов» по плану)
- tools/player_trial/PreGameChrome.cs: 5 (примеры построчно не снял, бюджет)
- tools/player_trial/Regression/PreGameRegression.cs: 2 (142-143: создаёт PreGameTutorialStepsRegression и зовёт Run)
- tools/player_trial/Regression/PreGameTutorialStepsRegression.cs: 28 (построчные примеры не снимал, бюджет)
- tools/player_trial/Shots/GameShots.cs: 8 (68-74: строка состояния "tutorial-point"/"tutorial-nod"/"tutorial-sidearm"/"tutorial-foot"/"tutorial-hold"/"tutorial-shake"/иначе в TutorialStep.X; 77: наставник Stop или PoseAt)
- tests/DanceLab.View.Tests/LayoutBandRecordsTests.cs: 20 (317, 325, 346-349: планы шагов; 358-359; 372, 382, 386: подпись и точки; 409, 438; 701-702: прямоугольники)
- tests/DanceLab.View.Tests/LayoutFitsAsserts.cs: 6 (46: AssertTutorialStepFits; 53: ShowTutorialStep; 60: счёт элементов по шагу Nod)
- tests/DanceLab.View.Tests/LayoutFitsTutorialTests.cs: 4 (36, 42, 53, 64: проверка вписывания Point, Nod, Shake, Stop)
- tests/DanceLab.View.Tests/TutorialFeatureTests.cs: 60 (построчные примеры не снимал, бюджет)

Файлы групп с нулём обращений (выборка): MainWindow.Advisor.cs, MainWindow.Capture.cs,
MainWindow.Flow.Misc.cs, MainWindow.Play.cs, MainWindow.Settings.cs, MainWindow.SceneSetup.cs,
MainWindow.Startup.cs, все PreGameChrome.* кроме Tutorial.cs и Navigation.cs (Navigation.cs:0),
все Regression/*.cs кроме PreGameRegression.cs и PreGameTutorialStepsRegression.cs,
все tests/DanceLab.View.Tests/*.cs кроме четырёх перечисленных выше. Полный нулевой список:
129 файлов, проверено grep -c по всем маскам групп.

## 4. Страницы настроек

Файлы: `tools/player_trial/PreGameChrome.Settings.cs` (298 строк; часть PreGameChrome, вид,
реализует ISettingsView) и `tools/player_trial/Features/SettingsFeature.cs` (493 строки; фича,
реализует ISettingsActions: единственный член MethodsMask, SettingsFeature.cs:93-98).

Поле номера страницы:
- Объявление: PreGameChrome.Settings.cs:69 `private int settingsPage;` (66-68: 0, удержание,
  1, способы; экран открывается на первой). Публичный читатель: строка 102
  `public int SettingsPage => settingsPage + 1;` (номер 1 или 2, для проверок).
- Пишут (все внутри PreGameChrome.Settings.cs, других писателей нет):
  `RebuildSettings` (117-121, settingsPage = 0 на 119; зовётся при открытии экрана:
  PreGameChrome.Navigation.cs:223); `ShowMethodsPage` (126-130, = 1 на 128; тело кнопки «›»);
  `ShowHoldPage` (134-138, = 0 на 136; тело кнопки «‹»).
- Путь страниц через таблицу: строки Press экрана Settings (PlayerFlow.PreGame.Misc.cs:50-54:
  SettingsHoldPage, SettingsMethodsPage, SettingsHoldStepPrefix, SettingsMethodTogglePrefix),
  регистрации MainWindow.Flow.Misc.cs:98-101, переходы к виду 108-109 (ShowMethodsPage /
  ShowHoldPage, без Show: страница меняется внутри экрана).
- Читают: `RebuildSettingsPage` (143, ветка `if (settingsPage == 0)` на 162: страница 0, заголовок «Удержание позы и жеста», значение, кнопки «−»/«+»/«›» 171-176; страница 1, «Способы подтверждения», таблица включателей и кнопка «‹» 178-186). `SetTuning` (261-271)
  сам поле не пишет: при открытом экране зовёт RebuildSettingsPage, открытая страница сохраняется.
- Читатели вне файла (через свойство SettingsPage): tools/player_trial/Regression/UiRegression.cs
  (1171, 1175, 1178, 1183), tests/DanceLab.View.Tests/FlowMiscButtonsTests.cs (99, 113),
  tests/DanceLab.View.Tests/SettingsSwitchesScreenTests.cs (88, 96, 121, 128, 135).

Confirm и Cancel (пара HeadAnswer) на страницах настроек:
- Установка: `RebuildSettingsPage`, PreGameChrome.Settings.cs:145-152: локальная функция
  `GoToMenu` (147-150: `Show(PreGameScreen.Menu)`), затем строка 152
  `HeadAnswer = (null, (Action)GoToMenu);`. Установка одна на обе страницы: перестройка
  зваться при каждом показе страницы 0 и 1.
- Значит, на обеих страницах одинаково: «да» (Confirm), null, действия нет; «нет» (Cancel), GoToMenu, то есть Show(PreGameScreen.Menu). Комментарий 145-146: «кивка без выбранного
  элемента на этом экране нет; "нет" головой (покачивание) ведёт в главное меню».
- Путь команды в таблице: [S(PreGameScreen.Settings)] = Row((Cancel, S(PreGameScreen.Menu),
  "ShowMenu"), (Back, S(PreGameScreen.Menu), "HeaderBack")) (PlayerFlow.Screens.cs:49-51).
  Действие "ShowMenu": MainWindow.Input.cs:524 `CancelRow("ShowMenu", step => preGame.Show(PreGameScreen.Menu))`;
  "HeaderBack": MainWindow.Input.cs:520 `preGame.GoBack()`.
- Итог: «нет» на странице удержания и на странице способов ведёт в главное меню; двумя путями
  (пара HeadAnswer и строка Cancel "ShowMenu"), оба завершаются Show(PreGameScreen.Menu).

SettingsFeature (что делает фича):
- Состояние настройки (TuningSettings) живёт в окне, читается и пишется через ISettingsHost
  (комментарий SettingsFeature.cs:100-105); вид получает подачи SetTuning и SetConfirmMethods
  (PreGameChrome.Settings.cs:261-285).
- `ApplyTuning` (SettingsFeature.cs:415-452): значение действует сразу: gestures.HoldSec,
  gestures.Methods = MethodsMask(), voice.VoiceAllowed, NeedHoldSec приёмников и EdgePager,
  пересоздание RitualTracker/RitualLeader, подачи виду SetConfirmMethods/SetTuning,
  SetTutorialHoldText, запись TuningStore.Save; неудача записи, сообщение в строке состояния.
- `MethodsMask` (455-465): маска из пяти полей настройки (Nod, Shake, SideArm, Foot, CursorHold;
  Voice в маску не входит).
- `ApplyMethodToggle` (471-491): строит новый TuningSettings по переключателю; если ни одного
  способа «да» не осталось (TuningSettings.HasConfirmMethod): `preGame.ShowSettingsError(...)`
  (486) и настройки не меняются, иначе ApplyTuning. Текст ошибки: PreGameChrome.Settings.cs:64.

## 5. Непонятные места

1. PreGameChrome.cs: 5 строк с TutorialStep, построчные примеры не сняты (бюджет): чем являются
   обращения (поле chrome или пересылки) не подтверждено.
2. Regression/PreGameTutorialStepsRegression.cs (28 строк) и tests TutorialFeatureTests.cs (60
   строк): числа сняты, но какие члены фичи вызывают и не читают ли они tutorialStep напрямую
   (а не через окно) не проверено.
3. Пара HeadAnswer на настройках: кто и когда её читает (механизм AnswerHead и связь пары с
   командой Cancel) не прослежено; подтверждены только установка (null, GoToMenu) и то, что
   оба пути ведут в Show(PreGameScreen.Menu).
4. Начальное значение tutorialPlan = TutorialPlan(ConfirmMethods.All) (TutorialFeature.cs:130):
   читается ли оно где-то до первого OpenTutorial (например, видом до показа плана) не проверено.
5. Строка Cancel экрана Tutorial в таблице ведёт сам в себя (S(Tutorial), PlayerFlow.Screens.cs:83):
   подтверждено, что путь остаётся на экране, но где именно.flow запрещает или разрешает повторный
5. Строка Cancel экрана Tutorial в таблице ведёт сам в себя (S(Tutorial), PlayerFlow.Screens.cs:83):
   подтверждено, что путь остаётся на экране, но допускает ли реестр действий повторный вход в ту
   же строку состояния при покачивании вне шага Shake, по коду таблицы однозначно не видно.
