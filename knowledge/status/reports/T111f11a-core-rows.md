# T111f11a: ядро, новые цели, условие и строки таблицы переходов

Дата: 2026-12-26

## Ход работы

- [x] Прочитаны разделы спеки specs/player/commands-change.md («Ядро: цели и условие», «Ядро: строки», «Проверки»)
- [x] Правки 1-6: Targets.cs, Targets.PreGame.Record.cs, PreGameGuards.Record.cs, PlayerFlow.PreGame.Record.cs, PlayerFlow.Screens.cs, PlayerFlow.PlayStart.cs
- [x] Тесты (пункт 7): создан PlayerFlowCommandsChangeRowsTests.cs (факты а-ж), обновлены ожидания упавших тестов ядра и снимок
- [x] Прогоны f11a1, f11a2, f11a3
- [x] Размеры файлов (все не длиннее 200 строк кода)
- [x] git status и полный диф задачи

## Сделано

Файлы (копия C:/work/dancelab-wt/f11a, ветка f11a):

- src/DanceLab.Core/Flow/Targets.cs: цели Speed.Down, Speed.Up, Speed.Normal, SpeedPrefix, строители Speed(double), SpeedValue(FlowStep), действие PreGamePage; докстринги с T111f11a и specs/player/commands-change.md; строка в шапке файла.
- src/DanceLab.Core/Flow/Targets.PreGame.Record.cs: RecordOpenTypePrefix, строитель RecordOpenType(int), действия RecordViewAngle, RecordViewsCount.
- src/DanceLab.Core/Flow/PreGameGuards.Record.cs: условие RecordTypeAvailable.
- src/DanceLab.Core/Flow/PlayerFlow.PreGame.Record.cs: клетка-выбор «связка N» в строке Records; семь клеток строки Record (Start с тремя вариантами и Press скорости, Camera:, PauseViewsCount:); шапка, докстринг (27 целей, 29 клеток на 10 экранах), комментарии перед строками.
- src/DanceLab.Core/Flow/PlayerFlow.Screens.cs: листание (PageNext, PagePrev, PreGamePage) в строках Styles, Records, History, NextUp; новые строки экрана Camera и Profiles; шапка и докстринг поправлены.
- src/DanceLab.Core/Flow/PlayerFlow.PlayStart.cs: клетка Press Speed: с целью «тот же шаг» последней в WaitStartPose, Countdown, Prepare, Playing, Preview; числа клеток в докстринге (7, 6, 6, 8, 5, 9), комментарии.
- tests/DanceLab.Core.Tests/PlayerFlowCommandsChangeRowsTests.cs: новый файл, 7 фактов (а-ж) по образцу соседних тестов строк.
- tests/DanceLab.Core.Tests/PlayerFlowPreGameRecordRowsTests.cs: ожидания ровно на новые клетки (имена целей, пропуск не-Press ключей, префиксы Speed и PauseViewsCount, исключения для клетки-выбора и действий карточки).
- tests/DanceLab.Core.Tests/PlayerFlowTableSnapshot.cs: числа из сообщения непрошедшего теста снимка: Styles 4/0 -> 6/0, Records 7/0 -> 11/1, Record 10/2 -> 19/3, Camera 19/0 -> 25/0, Profiles 67/3 -> 77/3, History 4/0 -> 6/0, NextUp 4/0 -> 6/0, WaitStartPose 9/2 -> 10/2, Countdown 9/3 -> 10/3, Prepare 12/3 -> 13/3, Playing 10/2 -> 11/2, Preview 8/2 -> 9/2; сумма вариантов 903 -> 943.
- tests/DanceLab.Core.Tests/FlowTests.Columns.cs: столбцы AllowedColumns: PageNext и PagePrev на Styles, Records, Camera, Profiles, History, NextUp; Start на Record (голосовой «Старт» карточки).
- tests/DanceLab.Core.Tests/PlayTableContract.CorePlay.cs, PlayTableContract.FinalPreview.cs: пять новых строк буквального списка контракта ступени Play и заполнитель Speed:<значение>; счётчик строк 239 -> 244.

Прогоны:

- f11a1 (тесты ядра с именем PlayerFlow): Passed! Failed: 0, Passed: 132, Total: 132.
- f11a2 (все тесты ядра): Passed! Failed: 0, Passed: 1092, Skipped: 2, Total: 1094 (было 1085 passed + 2 skipped).
- f11a3 (тесты окна с именем Flow): Failed! Failed: 1, Passed: 239, Total: 240; упал MainWindowFlowWiringTests.Window_Created_AllGuardsAndRestartFamilyActionsRegistered, сообщение «Действие не зарегистрировано: PreGame.Styles, PageNext, PreGame.Page». Причина не в ядре: регистрации новых действий окна приходят задачей T111f11b. Править тесты окна по брифу не стал, остановился.

Строки кода (locfile): Targets.cs 56, Targets.PreGame.Record.cs 82, PreGameGuards.Record.cs 9, PlayerFlow.PreGame.Record.cs 85, PlayerFlow.Screens.cs 88, PlayerFlow.PlayStart.cs 61, PlayerFlowCommandsChangeRowsTests.cs 152. Все не длиннее 200.

git: в копии есть чекпоинт-коммит ПМ bf86d7e0 (промежуточное состояние исполнителя, зафиксировано пульсом ведущего), в него попали правки 1-6 и часть правок тестов, поэтому git status --short показывает 7 файлов, правленных после чекпоинта (отчёт и 5 тестов). Полный диф задачи против 0c4ae037: 13 файлов, 420 вставок, 56 удалений: 6 файлов ядра, 6 файлов тестов (в том числе новый PlayerFlowCommandsChangeRowsTests.cs, 199 строк) и файл отчёта.

## Неверно или неточно

- Ожидание брифа «git status --short: ровно семь изменённых файлов кода и тестов (1-6 и снимок)» не совпало с фактом: правки 1-6 уже зафиксированы чекпоинт-коммитом ПМ bf86d7e0, поэтому в статусе остались только файлы, правленные позже (отчёт и 5 тестов). Полный состав изменений подтверждён дифом против 0c4ae037, состав тот, что бриф требует.
- В новом тесте листания первая редакция сравнивала цель клеток на строках шагов с состоянием шага; по таблице цель у строк шагов равна состоянию экрана (копия строки экрана, T111f4a). Исправлено на сравнение с состоянием экрана.

## Пропущено

- Тесты окна не правились (пункт брифа: их правит следующая задача T111f11b). Падающий тест записан выше; других падений в прогоне окна нет.
- Всего «не подтвердил» нет: все пункты 1-7 брифа выполнены.

## Первый контур (ведущий, 26.12.2026 07:32)

Проверено по диффу против 0c4ae037 (шесть файлов ядра, шесть файлов тестов).

Подтверждено:

1. Цели, строители, условие `RecordTypeAvailable` и семь клеток карточки записи соответствуют контракту спеки изменения; клетка «связка N» ведёт условием на карточку записи, без условия остаётся на «Записях».
2. Листание добавлено на Styles, Records, History, NextUp; для Camera и Profiles заведены строки экрана. Цель клеток листания на шагах равна экрану без шага (правило 3 механизма: расхождением не считается), следующая команда подводит автомат к шагу окна.
3. `Press Speed:` стоит на WaitStartPose, Countdown, Prepare, Playing, Preview с целью «тот же шаг».
4. Снимок таблицы сверен вручную по группам Records (7 → 11), Record (10 → 19), Camera (19 → 25), Profiles (67 → 77), History и NextUp (4 → 6) и пяти шагам танца (по плюс одна клетка): все приращения объясняются новыми клетками.
5. Тесты ядра: 1092, пропущено 2. Тест окна `MainWindowFlowWiringTests.Window_Created_AllGuardsAndRestartFamilyActionsRegistered` падает ожидаемо: регистрации новых действий приносит задача T111f11b.

Замечания (не меняют поведение, вынесены в задачу T111f11a2):

1. `PlayerFlow.PlayStart.cs`: докстринг метода `PlayStartRows` сдвинут на четыре пробела вправо.
2. `PlayerFlow.PreGame.Record.cs`: докстринг метода называет числа «27 целей, 29 клеток»; ручной счёт даёт 31 клетку на десяти экранах; числа снять.
3. `PlayerFlow.Screens.cs`: докстринг класса называет «22 экрана», строк в словаре 21; число снять.
4. `PlayerFlowPreGameRecordRowsTests.cs`: тело цикла в проверке приставок потеряло отступ и получило лишнюю пустую строку.
5. `PlayerFlow.cs` (замечание ведущего вне задачи исполнителя): комментарий «Menu строк не имеет» устарел ещё до задачи, строки меню приносят семейства Record и Profiles.
