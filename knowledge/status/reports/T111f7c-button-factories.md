# T111f7c: фабрики кнопок (единый источник истины)

Дата: 2026-12-26

Задача: каждое из имён MakePrimaryButton, MakeSecondaryButton, MakeCommandButton должно быть определено ровно один раз во всей папке игры и тестах. Внешний вид и поведение кнопок не меняются.

## Сделано

Чтение (до правки):

- MakePrimaryButton и MakeSecondaryButton: настоящие строители в tools/player/GameButtons.cs:63 и :108; в tools/player/GameStyle.cs:94 и :100 однострочные пересылки (return GameButtons.MakePrimaryButton(text, width), вторичная так же). Тела делают одно и то же, оформление одно: реальные стили живут один раз в GameButtons.
- MakeCommandButton: определение в tools/player/LoginBlockUpdater.cs:241 (выбирает primary или secondary, отступ 12, FlowDecl.SetKind и SetTarget); в tools/player/PreGameChrome.Login.cs:212 однострочная пересылка к loginBlockUpdater. Читатель пересылки один: DuoLoginStateView.cs:220-226; тесты MakeCommandButton не зовут.

Решение (до правки):

- MakeCommandButton: определение остаётся в LoginBlockUpdater (он строитель кнопок входа, знает FlowDecl), пересылка из PreGameChrome.Login снимается с комментарием, читатель DuoLoginStateView переводится на chrome.loginBlockUpdater.MakeCommandButton (свойство loginBlockUpdater уже internal).
- MakePrimaryButton и MakeSecondaryButton: по брифу оставили бы одно определение в GameButtons и перевели читателей GameStyle на GameButtons, но тест tests/DanceLab.View.Tests/GameButtonsTests.cs:120-121 (тест (е) SetSegmentSelected_TogglesColors_GameStyleDelegates, док класса «делегирование одноимённых членов GameStyle») прямо зовёт GameStyle.MakePrimaryButton и GameStyle.MakeSecondaryButton и проверяет фасад; тесты править нельзя. Перевод читателей ломает сборку тестов, обратный вариант (снять определения из GameButtons) ломает тесты GameButtonsTests.cs:58 и :76. Пара остаётся как есть, по этим двум именам пункт не подтверждается (см. «Неверно или неточно»). Техническая альтернатива без смены теста существует (метод в GameStyle превратить в свойство-делегат на GameButtons), но это форма решения, которой нет в брифе, имя члена в GameStyle останется объявлено; без одобрения ПМ не делаю.

Правка (внесена):

- tools/player/PreGameChrome.Login.cs: пересылка MakeCommandButton снята целиком вместе со своим doc-комментарием, на её месте комментарий T111f7c с указанием, где живёт определение и кто читатель.
- tools/player/DuoLoginStateView.cs: 4 вызова (строки 220, 221, 225, 226) переведены с chrome.MakeCommandButton на chrome.loginBlockUpdater.MakeCommandButton; свойство loginBlockUpdater уже internal (PreGameChrome.Login.cs:281).
- Тесты, спеки, GameButtons.cs, GameStyle.cs, LoginBlockUpdater.cs: не тронуты.

Проверка (бриф, шаг 4), строки определений:

- MakePrimaryButton: tools/player/GameButtons.cs:63
- MakeSecondaryButton: tools/player/GameButtons.cs:108
- MakeCommandButton: tools/player/LoginBlockUpdater.cs:241 (единственная, задвоение снято)
- MakePrimaryButton и MakeSecondaryButton остались и в GameStyle.cs:94 и :100: причина в секции ниже.

Полная проверка (бриф, шаг 5): bash /c/work/dancelab/.pm/copy_check.sh f7c f7c. Build succeeded, 0 Warning(s), 0 Error(s), build exit 0, test exit 0, четыре строки Passed!:

- DanceLab.Core.Tests: Failed 0, Passed 1085, Skipped 2
- DanceLab.Capture.Tests: Failed 0, Passed 93, Skipped 0
- DanceLab.Voice.Tests: Failed 0, Passed 22, Skipped 1
- DanceLab.View.Tests: Failed 0, Passed 2480, Skipped 0

Совпадает с требованием брифа (Core 1085, 2 пропуска; Capture 93; Voice 22, 1 пропуск; View 2480; отказов 0).

## Неверно или неточно

Пункт «каждое из трёх имён определено ровно один раз» подтверждён только для MakeCommandButton. Для пары MakePrimaryButton и MakeSecondaryButton он противоречит тестовому контракту: tests/DanceLab.View.Tests/GameButtonsTests.cs:120-121 (тест (е) SetSegmentSelected_TogglesColors_GameStyleDelegates) прямо зовёт GameStyle.MakePrimaryButton и GameStyle.MakeSecondaryButton и проверяет делегирование фасада, закреплённое в док-комментарии класса тестов. Тесты править нельзя по брифу, поэтому: перевод читателей GameStyle на GameButtons ломает сборку тестов; обратный вариант (снять определения из GameButtons, оставить фасад) ломает тесты на GameButtons (GameButtonsTests.cs:58, 76). По брифу такой случай останавливается и описывается, правка не делалась. Технически существует форма без смены теста (методы GameStyle превратить в свойства-делегаты на GameButtons), но она не из брифа и имя члена в GameStyle останется объявлено; решение за ПМ.

## Пропущено

Нет: все шаги брифа выполнены, вне брифа ничего не искал, коммитов нет, git не трогался.


## Первый контур (ведущий, 00:06 мск)

- Сделанная часть: пересылка `MakeCommandButton` в `PreGameChrome.Login.cs` снята, определение одно (`LoginBlockUpdater.MakeCommandButton`); единственный читатель `DuoLoginStateView` (четыре вызова) зовёт его через `chrome.loginBlockUpdater`, это свойство уже описано как читаемое видом входа вдвоём. Внешний вид и поведение кнопок не меняются.
- Остановленная часть: пересылки `MakePrimaryButton`, `MakeSecondaryButton` (и ещё трёх членов кнопок) в `GameStyle` остались. Чтение ведущего: игровой код зовёт кнопки только через оболочку `GameStyle` (26 вызовов в шести файлах), `GameButtons` напрямую зовут только тесты, и тест `GameButtonsTests` проверяет саму пересылку. Исполнитель остановился верно: бриф запрещал править тесты и в то же время требовал ровно одно определение, это противоречие брифа. Решение ведущего: продолжение задачей T111f7c2 после слияния T111f7b (общий файл `LoginDuoPanelView.cs`): снять пять пересылок, перевести шесть файлов на прямой вызов `GameButtons`, убрать из теста проверки пересылки, снять заметку о снятой пересылке в `PreGameChrome.Login.cs`.
- Проверки: сборка 0 предупреждений; Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2480, отказов 0.
- Расход: один исполнитель, 20 вызовов, около 0,42 миллиона токенов.
