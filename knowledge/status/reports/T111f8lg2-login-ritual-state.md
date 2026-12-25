# T111f8lg2: часть PreGameChrome.Login.cs, шаг 2 (панели сцены входа, состояние ритуала, блок состояния)

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/lg2-ritual (ветка lg2-ritual, от main)

## План

- LoginScenePanels (internal static class): MakeLoginSceneCanvas, BuildLoginUserSceneHost, MakeLoginScenePanel, UpdateLoginPanelSizes, ApplyLoginSceneView
- LoginRitualState (internal sealed class): поля ritualState, ritualMatch, ritualHint, leaderCount, leaderCaption, ritualLeader; SetRitualScene, SetRitual, LoginStep
- LoginBlockUpdater (internal sealed class): поле loginButtonsKey; UpdateLoginState, RebuildLoginButtons, MakeCommandButton, AddCommandLoginButton
- Тесты: LoginRitualStateTests.cs, LoginBlockUpdaterTests.cs

## Факты до правок

- PreGameChrome.Login.cs: 496 строк кода (729 строк файла).
- Тесты DanceLab.View.Tests до правок: 2378 [Fact], 15 [Theory].
- Внешние зовущие: `MainWindow.Flow.Login.cs:90` зовёт `preGame.LoginStep()`; `DuoLoginStateView` зовёт `chrome.UpdateLoginState()`, `chrome.MakeCommandButton`, пишет `chrome.leaderCount`/`chrome.leaderCaption` (SetRitualSceneDuo, строки 94-95) и читает их (161-165); `PreGameChrome.Navigation.cs:162` пишет `loginButtonsKey = null` (сброс при Show); `PreGameChrome.cs` (конструктор, 604-607) зовёт `MakeLoginSceneCanvas`, передаёт делегатами `BuildLoginUserSceneHost`/`MakeLoginScenePanel` в LoginScenesView и вешает `UpdateLoginPanelSizes` на SizeChanged.

## Таблица членов

| Член или поле | Где объявлен | Кто читает и пишет вне группы | Уехал в тип | Переходник |
|---|---|---|---|---|
| MakeLoginSceneCanvas | Login.cs, private static | PreGameChrome.cs:604, 605 (делегат) | LoginScenePanels | private static, прежняя сигнатура |
| BuildLoginUserSceneHost | Login.cs, private | PreGameChrome.cs:606 (делегат) | LoginScenePanels | private, `LoginScenePanels.BuildLoginUserSceneHost(this)` |
| MakeLoginScenePanel | Login.cs, private static | PreGameChrome.cs:638 (MakeLoginScenePanelTuple) | LoginScenePanels | private static |
| UpdateLoginPanelSizes | Login.cs, private | PreGameChrome.cs:607 (SizeChanged) | LoginScenePanels | private |
| ApplyLoginSceneView | Login.cs, private | вне группы нет (звали уехавшие UpdateLoginPanelSizes и SetRitualScene) | LoginScenePanels | переходник не оставлен: scanner dead_fwd2 назвал его unused (п.9 общего брифа: строку своего разбора удалить); зовущий метод уехал целиком |
| SetRitualScene | Login.cs, public | окно через интерфейс входа | LoginRitualState | public |
| SetRitual | Login.cs, public | окно через интерфейс входа | LoginRitualState | public |
| LoginStep | Login.cs, internal | MainWindow.Flow.Login.cs:90 | LoginRitualState.LoginStep (свойство) | `internal string LoginStep()` |
| UpdateLoginState | Login.cs, internal | DuoLoginStateView.cs:84,134; класс (UpdateLogin, SetDuoConfirmOffer) | LoginBlockUpdater | internal |
| RebuildLoginButtons | Login.cs, private | только уехавший UpdateLoginState | LoginBlockUpdater | переходника нет: внешних зовущих нет (правило мёртвых членов, п.9 общего брифа) |
| MakeCommandButton | Login.cs, internal | DuoLoginStateView.cs:220-226 | LoginBlockUpdater | internal |
| AddCommandLoginButton | Login.cs, private | только уехавший RebuildLoginButtons | LoginBlockUpdater | переходника нет: внешних зовущих нет |
| ritualState, ritualMatch, ritualHint | Login.cs, private | только уехавшие методы | LoginRitualState | свойства RitualState, RitualMatch, RitualHint (только чтение) |
| leaderCount, leaderCaption | Login.cs, internal | DuoLoginStateView (пишет 94-95, читает 161-165); уехавший UpdateLoginState | LoginRitualState | свойства LeaderCount, LeaderCaption (get + internal set: запись в DuoLoginStateView) |
| ritualLeader | Login.cs, private | только уехавшие UpdateLoginPanelSizes и SetRitualScene | LoginRitualState | свойство HasLeader (только чтение) |
| loginButtonsKey | Login.cs, private | Navigation.cs:162 пишет (Show) | LoginBlockUpdater.ButtonsKey (public get/set) | private свойство loginButtonsKey с get и set |
| loginStandText | Login.cs, private | пишут уехавшие BuildLoginUserSceneHost и SetRitualScene; читает класс (LoginStandTextVisibility) | остаётся в классе | открыт internal |
| sensorRunning | Login.cs, internal | пишет SetSensor (класс), читают класс, ProfileScreens, LoginBlockUpdater | остаётся в классе | без изменений |

Выбор способа передачи: состояние и элементы, оставшиеся в классе, приходят параметром `PreGameChrome chrome` и читаются через `chrome.` (образец DuoLoginStateView, T111f8lg1): при трёх группах и десятке членов это меньше строк в классе, чем делегаты или интерфейс-поверхность; интерфейс-поверхность не понадобился, потому что группа пишет в класс только через уже открытые internal-члены (loginStandText, sensorRunning) и свои ленивые типы.

## Открытые члены (private → internal, точечные правки)

- PreGameChrome.Login.cs: `loginLeaderScene` (свойство), `loginUserScene` (readonly-поле), `loginStandText`: `// internal: LoginScenePanels, LoginRitualState (T111f8lg2)`; `remeasureMode`: `// internal: LoginRitualState, LoginBlockUpdater (T111f8lg2)`.
- PreGameChrome.cs: `loginScreen`, `loginLeaderLabel`, `loginUserLabel`: `// internal: LoginScenePanels (T111f8lg2)`; `duoConfirmButton`, `duoDeclineButton`, `remeasureName`: `// internal: LoginBlockUpdater (T111f8lg2)`.

## Рефлексия

Поиск `GetField("` с именами ritualState, ritualMatch, loginButtonsKey, leaderCount, ritualLeader: единственное совпадение: `MainWindowFlowWiringTests.VoiceYes.cs:61` ищет поле `ritualMatch` у `MainWindow` (другой класс, его поля не трогались). Поиск по полям PreGameChrome не найден, правок чужих тестов не нужно.

## Размеры после правок (строки кода)

- PreGameChrome.Login.cs: 496 → 222 (в ожидаемых 200-225).
- LoginScenePanels.cs: 98; LoginRitualState.cs: 81; LoginBlockUpdater.cs: 177 (все не длиннее 200).
- Тесты: LoginRitualStateTests.cs 4 факта, LoginBlockUpdaterTests.cs 3 факта (7 новых [Fact]).

## Правка чужого тестового файла (разрешена п.6 общего брифа)

`tests/DanceLab.View.Tests/FlowLoginSoloStepsTests.cs`: хелпер `Set` писал поля PreGameChrome по имени через `GetField`; поля ritualState и ritualMatch уехали в LoginRitualState. Заменено: сначала поиск поля, при промахе: поиск свойства с тем же именем (`GetProperty(name, NonPublic | Instance)`). Для этого в классе оставлены закрытые свойства-переходники с прежними именами `ritualState` и `ritualMatch` (get и закрытый set, пишут в loginRitualState; у LoginRitualState свойства RitualState и RitualMatch получили внутренние установщики). Остальные имена (sensorRunning, remeasureMode) остались полями класса и идут прежней веткой.

## Самопроверка отступов (pairs_norm, требование wsonly 0)

- PreGameChrome.Login.cs: pairs 408, same 6, wsonly 0, differs 19, unpaired 383
- PreGameChrome.cs: pairs 6, same 0, wsonly 0, differs 6, unpaired 0
- DuoLoginStateView.cs: pairs 5, same 0, wsonly 0, differs 5, unpaired 0
- FlowLoginSoloStepsTests.cs: pairs 11, same 2, wsonly 0, differs 1, unpaired 8

## Мёртвые члены после задачи

dead_fwd2: из трёх пометок unused моя одна (переходник ApplyLoginSceneView) снята удалением; оставшиеся две чужие (PreGameChrome.Card.cs:188 и 190, MakeStars и FormatDuration, задача T111f8_CARD не эта) не тронуты. Снятых по поиску закрытых членов без читателей больше нет: каждый из удалённых (поля ritualState, ritualMatch, ritualHint, leaderCount, leaderCaption, ritualLeader, loginButtonsKey, методы RebuildLoginButtons, AddCommandLoginButton и тело ApplyLoginSceneView) проверен поиском перед удалением.

## Проверка в копии (финальный прогон, copy_check lg2-ritual lg2)

- сборка: 0 ошибок, 0 предупреждений, build exit 0
- Core: Passed! Failed: 0, Passed: 1085, Skipped: 2 (как ожидалось: 1085)
- Capture: Passed! Failed: 0, Passed: 93 (как ожидалось: 93)
- Voice: Passed! Failed: 0, Passed: 22, Skipped: 1 (как ожидалось: 22)
- View: Passed! Failed: 0, Passed: 2465, Skipped: 0; было 2458, разность 7 = 7 новых фактов
- test exit 0

## Неверно или неточно

- Переходник ApplyLoginSceneView в классе не оставлен (частный бриф п.4 перечислял его среди переходников): он остался бы без читателей и сканер dead_fwd2 зовёт такую строку удалять; правило п.9 общего брифа «мёртвые члены сними» приоритетнее, вызов уехал в LoginRitualState.SetRitualScene и LoginScenePanels целиком.
- Свойства LoginRitualState RitualState и RitualMatch получили внутренние установщики (частный бриф требовал свойства только для чтения): нужно для записи состояния по имени тестами шага окна через свойство-переходник класса; наружу (другим типам в коде) состояние по-прежнему только читается.
- Рефлексия по полям нашлась не той строкой, что в п.7 частного брифа: тесты держат имя поля в переменной хелпера Set (`GetField(name, ...)`), поэтому первый поиск по шаблону GetField("имя") совпадения не дал; упавший прогон тестов показал реального читателя, правка сделана по п.6 общего брифа.

## Пропущено

Нет.


## Первый контур ведущего (19:28 мск)

Проверено по копии lg2-ritual против базы 32d87179 (копия начата до слияния задач pg5a и mw4).

- Порог по журналам копии: сборка без ошибок и предупреждений, четыре строки прохождений, отказов 0, вида 2465 (было 2458, разность 7 равна числу новых фактов).
- Прочитаны целиком: остаток части PreGameChrome.Login.cs (222 строки кода), три новых типа, два новых файла тестов, правки DuoLoginStateView, главного файла PreGameChrome.cs и помощника FlowLoginSoloStepsTests.
- Сверка старых строк части с новыми файлами: 496 строк кода было, 17 не совпали, все объяснены: заголовки методов и объявления полей, сменившие дом, доступность или ставшие свойствами; условие «руководитель подан» стало свойством HasLeader; вызовы статичного вида панелей получили имя типа. Остальные строки совпали после снятия обращений chrome и возврата шести переименованных членов к прежним именам.
- Поведение: порядок записи состояния и вызова показа в SetRitual и SetRitualScene тот же; ключ ряда кнопок и проверка «тот же ключ» тот же; вопрос входа вдвоём читается тем же свойством класса.
- Числа подтверждаю: часть 496 -> 222, новые типы 98, 81 и 177, тесты 90 и 78 строк, 10 открытых членов (6 в главном файле, 4 в части).

Принятые отклонения

- Переходник ApplyLoginSceneView в классе не оставлен: читателей нет, вызов уехал в LoginRitualState целиком.
- Свойства RitualState и RitualMatch получили внутренние установщики: тесты шага окна пишут состояние по имени через свойство-переходник класса.
- Помощник чужого теста FlowLoginSoloStepsTests дополнен поиском свойства после поиска поля; иначе тесты шага окна падали.
- Бюджет 95 вызовов, израсходовано 78, в норме. После первого прогона нашёлся читатель поля по имени через переменную теста, отсюда две лишние правки. (Правка ведущего 19:45 мск: прежде в этой строке стоял бюджет 75 вызовов, это ошибка ведущего.)

Замечания критику и в хвост работ

- Шапка-комментарий LoginRitualState.cs говорит, что состояние остаётся в PreGameChrome; по коду состояние живёт в самом типе.
- Свойства-переходники ritualState и ritualMatch в классе нужны только записи по имени из тестов; при переводе тестов на свойство состояния их можно снять вместе с внутренними установщиками.
- Помощник постройки экрана входа без окна повторён: тот же приём есть не менее чем в девяти файлах тестов (два новых файла добавили ещё два повтора); возможен один общий помощник, это прежний узор тестов, а не находка этой задачи.
