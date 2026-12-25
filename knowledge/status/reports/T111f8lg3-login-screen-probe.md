# T111f8lg3: часть экрана до игры «вход», шаг 3 (LoginScreenProbe)

Дата: 25.12.2026
Копия: `C:/work/dancelab-wt/lg3-probe`, ветка `lg3-probe`.

## Сделано

Тип: `internal static class LoginScreenProbe`, новый файл `tools/player_trial/LoginScreenProbe.cs`
(69 строк кода), членам первый параметр `PreGameChrome chrome`; тела перенесены слово в слово
с док-комментариями, обращения к членам класса через `chrome.` (образец ChromeGridMetrics).
Закрытые помощники остались закрытыми в типе: `FindDuoButton(panel, text)`,
`ElementBounds(chrome, element)`. Читаемые типом члены класса (`root`, `loginScreen`,
`loginScenesView`, `loginStateBlockView`, `loginDuoPanelView`, `duoLoginView`, `loginButtons`,
`loginLeaderScene`, `loginUserScene`, `loginStandText`) уже были `internal` с пометками:
смены `private` на `internal` не потребовалось, `PreGameChrome.cs` не правился, пометки не менялись.

`PreGameChrome.Login.cs`: 222 строки кода до, 159 после (норма не больше 200). Семнадцать членов
сняты одной точечной заменой, переходников не осталось.

Таблица: член группы, где уехал, читатели вне класса (файл: замен).

| Член (был в PreGameChrome) | Стал в LoginScreenProbe | Читатели (замены) |
|---|---|---|
| `LoginDuoSideButton(side, text)` | `DuoSideButton(chrome, side, text)` | DuoLoginEntranceRegression: 8, DuoLoginProfilesRegression: 8, DuoLoginHeadAnswersRegression: 1, FlowLoginButtonsTests: 5 |
| `FindDuoButton` (закрытый) | `FindDuoButton` (закрытый в типе) | внутри типа (DuoSideButton, ButtonByText) |
| `LoginButtonByText(text)` | `ButtonByText(chrome, text)` | PreGameRitualProfilesRegression: 4, PreGameLoginRegression: 3, FlowLoginButtonsTests: 9, LoginBlockUpdaterTests: 4, LoginPanelFitsTests.SuggestLogin: 6, LoginRowStabilityTests: 10 |
| `LoginDuoSceneFrameBounds` | `DuoSceneFrameBounds(chrome)` | DuoLoginEntranceRegression: 1, LoginPanelFitsTests.DuoLogin: 1 |
| `LoginSceneColumnWidth` | `SceneColumnWidth(chrome)` | DuoLoginEntranceRegression: 2 |
| `LoginScreenBounds` | `ScreenBounds(chrome)` | LoginPanelFitsTests.SoloLogin: 2 |
| `LoginStateBounds` | `StateBounds(chrome)` | DuoLoginEntranceRegression: 1, PreGameLoginRegression: 1, LoginPanelFitsTests.SuggestLogin: 2, LoginPanelFitsTests.DuoLogin: 1 |
| `LoginDuoRowsBounds` | `DuoRowsBounds(chrome)` | DuoLoginEntranceRegression: 1, DuoLoginStateViewTests: 4 |
| `LoginLeaderLabelBounds` | `LeaderLabelBounds(chrome)` | PreGameUiChecks: 1, LoginPanelFitsTests.SoloLogin: 2 |
| `LoginLeaderFrameBounds` | `LeaderFrameBounds(chrome)` | PreGameUiChecks: 1, LoginPanelFitsTests.SoloLogin: 2 |
| `LoginUserLabelBounds` | `UserLabelBounds(chrome)` | PreGameUiChecks: 1, LoginPanelFitsTests.SoloLogin: 2 |
| `LoginUserFrameBounds` | `UserFrameBounds(chrome)` | PreGameUiChecks: 1, LoginPanelFitsTests.SoloLogin: 2 |
| `LoginElementBounds(element)` (закрытый) | `ElementBounds(chrome, element)` (закрытый) | внутри типа (свойства границ) |
| `LoginLeaderScene` | `LeaderScene(chrome)` | LoginPanelFitsTests.SoloLogin: 2, LoginLayoutTests: 2 |
| `LoginUserScene` | `UserScene(chrome)` | LoginPanelFitsTests.SoloLogin: 1, LoginLayoutTests: 2 |
| `LoginStandTextVisibility` | `StandTextVisibility(chrome)` | LoginLayoutTests: 2 |
| `LoginColumnCount` | `ColumnCount(chrome)` | LoginLayoutTests: 1 |

Поиск всех читателей на копии нашёл ровно файлы списка брифа; читателей вне списка нет.
Регрессии с окном в копии не гонялись (их гоняет ведущий в основной папке); их правильность
обеспечена построением и заменой только имени обращения.

Снятые мёртвые члены: нет. Проверено поиском: `loginLeaderScene`, `loginUserScene`,
`loginStandText`, `loginButtons` читают `LoginScenePanels`, `LoginBlockUpdater`,
`LoginRitualState`, `DuoLoginStateView` и тесты. Сканер dead_fwd2 (`classes 435; unused
forwarders 2`) не пометил строк этой задачи; две пометки в `PreGameChrome.Card.cs`
(`MakeStars`, `FormatDuration`) чужие, не тронуты.

Рефлексия: `grep GetField("Login...")` по `tests` и `tools` пуст, замен поиска по полю не нужно.

Тесты: новый `tests/DanceLab.View.Tests/LoginScreenProbeTests.cs`, 5 фактов без окна
(STA, экран строится как в LoginRitualStateTests): три колонки экрана входа; холсты панелей: 
те же объекты, что у подвида сцены; границы экрана до разметки пустые, после разметки не пустые;
поиск «Выбрать профиль» в начале счёта пуст и находит её после таймаута без совпадения; в режиме
вдвоём поиск находит «Войти одному» правого места.

Числа тестов: View 2475 (прогон до правок, 0 отказов) → 2480 после (+5, ровно новые факты);
Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск): как ожидал бриф.

Полная проверка `bash /c/work/dancelab/.pm/copy_check.sh lg3-probe lg3`: build exit 0,
0 ошибок, 0 Warning(s); четыре строки `Passed!`:
- `Passed!  - Failed: 0, Passed: 1085, Skipped: 2, Total: 1087 - DanceLab.Core.Tests.dll`
- `Passed!  - Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests.dll`
- `Passed!  - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll`
- `Passed!  - Failed: 0, Passed: 2480, Skipped: 0, Total: 2480 - DanceLab.View.Tests.dll`

Самопроверка отступов (pairs_norm по git diff каждого из 15 изменённых существующих файлов):
`wsonly 0` везде (PreGameChrome.Login: pairs 93, unpaired 93, wsonly 0; читатели: wsonly 0 при
pairs 1-14). Целевой прогон новых фактов до полной проверки: `Passed! Failed: 0, Passed: 5`.

## Неверно или неточно

- Факт 5 брифа («кнопка места входа вдвоём без режима вдвоём равна null») не подтвердился:
  перенесённое слово в слово тело `DuoSideButton` режим не проверяет и находит кнопки скрытой
  панели мест (панель `Collapsed`, видимость детей своя, у перенесённого члена такой проверки
  не было и прежде). Тело оставлено без изменения (бриф требует переноса слово в слово),
  тест факта 5 переведён на подтверждённое поведение: в режиме вдвоём «Войти одному» правого
  места находится; расхождение зафиксировано в док-комментарии теста.
- Строки кода вне ожидаемых диапазонов брифа: `PreGameChrome.Login.cs` 159 (бриф ожидал
  165-175), `LoginScreenProbe.cs` 69 (бриф ожидал 50-60); оба в пределах нормы не длиннее 200.

## Пропущено

Нет.


## Первый контур ведущего (20:33 мск)

Проверено по копии lg3-probe против базы 1f471cc4.

- Порог по журналам копии: сборка без ошибок и предупреждений, четыре строки прохождений, отказов 0, вида 2480 (было 2475, разность 5 равна числу новых фактов).
- Прочитаны целиком: новый тип LoginScreenProbe.cs, файл теста, изменения читателей.
- Перенос: сверка старых строк части с новыми файлами дала 17 несовпавших строк, все это заголовки семнадцати членов, ставшие методами с параметром chrome; тела совпали.
- Перевод читателей: 96 изменённых строк в шести регрессиях и восьми файлах тестов объяснены механически (к старой строке применялась замена имени обращения, результат совпал с новой строкой), необъяснённых 0.
- Размеры: часть 222 -> 159, новый тип 69, тест 105 строк, все в норме; главный файл PreGameChrome.cs не менялся.

Принятые отклонения

- Пятый факт брифа был ошибкой ведущего: поиск кнопки места никогда не проверял режим входа вдвоём, тело перенесено слово в слово, тест проверяет подтверждённое поведение (в режиме вдвоём кнопка «Войти одному» находится).
- Ожидания размеров не сбылись точно: часть 159 вместо 165-175, тип 69 вместо 50-60; оба в норме.

Замечания критику и в зачистку

- В 96 строках читателей после первого аргумента нет пробела: `ButtonByText(chrome,"Это я")`; стиль проекта ставит пробел после запятой. Назначена малая зачистка T111f8cl4.
- Регрессии с окном (шесть файлов) проверяются прогоном ведущего после слияния.
