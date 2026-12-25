# T111f8sr13: нарезка UiRegression.cs, часть 3 (голос на паузе, рестарт в отсчёте, ожидание начальной позы)

Дата: 25.12.2026
Статус: в работе

## Сделано

Исходник: tools/player_trial/Regression/UiRegression.cs (до правок 671 строк кода, 111 проверок Assert). Резервная копия до правок: .pm/sr13.before.cs.

Таблица групп (строки исходника до правок по таблице T111f8sr1):

| Тема | Строки исходника | Проверок | Куда перенесена |
|---|---|---|---|
| Голос числа ракурсов на паузе (S134, T109zc) | 589-632 | 5 | UiPauseVoiceViewsRegression |
| Эталонный интервал позы («Замер по каталогу») | 634-654 | 2 | UiPauseVoiceViewsRegression |
| «Сначала» (R) во время отсчёта (T109m5) | 656-767 | 17 | UiCountdownRestartRegression |
| Ожидание начальной позы (T109n) | 769-900 | 22 | UiStartGateRegression |

Новые файлы (строк кода, проверок Assert):

- tools/player_trial/Regression/UiPauseVoiceViewsRegression.cs: 77, 7 (Run принимает делегатом StopPoseRunwayAsync, как UiStopPosePauseRegression)
- tools/player_trial/Regression/UiCountdownRestartRegression.cs: 126, 17 (Run принимает делегатом StopPoseRunwayAsync)
- tools/player_trial/Regression/UiStartGateRegression.cs: 125, 22 (Run без параметра: группу поза-посадка не зовёт)

Остаток UiRegression.cs: 429 строк кода, 65 проверок. Группы после перенесённых («Итоговая карточка», «Предложение показа», «Настройки», F4) не тронуты по брифу: их выносит часть 4, остаток временно больше 200 строк. Сумма проверок 65+7+17+22 = 111 = до правок. Подключение в остатке: создание класса и await <имя>.Run(...) на месте групп, отказы сегментов сливаются в общий список в конце прогона (как в части 2).

Правки видимости (все с маркером в конце строки `// internal: Regression/<файл> (T111f8sr)`):

- MainWindow.cs: countdownBox (96), appearancePath (224), secondViewCamera (245), secondGhost (257), videoOk (710), startGateDemoFrame (742), startGateSessionDemo (743)
- MainWindow.Views.cs: SetViewsCount (50)
- MainWindow.PlayGate.cs: ResetStopPoseTrackers (52), RecomputeStopPoseIntervals (54)
- MainWindow.Play.cs: startGate (64), StartAttempt (202)
- MainWindow.Login.cs: ShowPreGame (94)
- MainWindow.Card.cs: LoadRecord (38)
- MainWindow.cs profilesPath (585): private set стал internal set, свойство стало public (CS0273: у internal-свойства нельзя объявить internal set; public get + internal set: образец Options.cs). public шире, чем «член становится internal», отмечено в разделе «Неверно или неточно».

Механические проверки:

- names_ms.cjs: before 124 (111/4/9), after 124 (111/4/9), only before 0, only after 0. Новые имена каркаса и замен: window, checks, inv, Run, UiPauseVoiceViewsRegression, UiCountdownRestartRegression, UiStartGateRegression.
- moved_check.cjs (остаток + три новых файла против копии до правок): missing 0.
- locfile.cjs: 429 / 77 / 126 / 125.
- eol_crlf.cjs прогнан на остатке и трёх новых файлах (CRLF).
- copy_check.sh (sr13-ui-three, тег sr13): build exit 1: в журнале сборки ровно две уникальные ошибки, обе чужие, до моей задачи (DuoDemoMatchKind, пункт 1 ниже), 0 Warning(s); тесты: Passed! - Failed: 0, Passed: 22 - DanceLab.Voice.Tests; Passed! - Failed: 0, Passed: 1081 - DanceLab.Core.Tests; Passed! - Failed: 0, Passed: 93 - DanceLab.Capture.Tests.
- Точечная сборка PlayerTrial.csproj с -p:NuitrackNet: ошибок в перенесённом коде нет, только две чужие ошибки базы (см. ниже).

## Неверно или неточно

1. Полная проверка copy_check.sh зелёной быть не может: база ветки (main на момент ветки) сломана без моего участия: MainWindow.cs:336 private enum DuoDemoMatchKind при internal поле duoDemoMatchKind (MainWindow.cs:345, ошибка CS0052) и использование имени DuoDemoMatchKind в существующем Regression/DuoLoginHeadAnswersRegression.cs:210 (CS0246). Файлы к моей задаче не относятся, по запрету брифа чужие файлы не правил. Точечная сборка показывает: кроме этих двух ошибок ошибок нет, то есть перенос компилируется.
2. profilesPath: пришлось сделать свойство public (get) с internal set: шире, чем предписано правилом «член становится internal»; причина CS0273 выше.
3. UiPauseVoiceViewsRegression.cs: 77 строк кода, ниже коридора 100-200 из брифа (группа всего 7 проверок, резать нельзя).

## Пропущено

Зелёная сборка решения в копии: не подтверждена: блокируется двумя чужими ошибками DuoDemoMatchKind (пункт 1 выше); всё остальное собирается без ошибок и предупреждений, тесты трёх проектов зелёные. Прогон с окном не запускался по брифу (делает ведущий после слияния). Больше пропусков нет.

## Итог ведущего (первый контур)

- Сравнение строк: старый файл (снимок 20249f08, 671 строка кода) против остатка и трёх новых файлов, не найдено 1, строка на месте в остатке без изменений (след сравнения: имя журнала `trial-regress-ui.log` содержит снятую приставку). Проверок 111 до правок, 65, 7, 17 и 22 после. Размеры: остаток 429, новые файлы 77, 126, 125.
- Видимость: восемь членов MainWindow.cs, MainWindow.Views.cs (SetViewsCount), MainWindow.PlayGate.cs (ResetStopPoseTrackers, RecomputeStopPoseIntervals), MainWindow.Play.cs (startGate, StartAttempt), MainWindow.Login.cs (ShowPreGame), MainWindow.Card.cs (LoadRecord) стали internal с пометкой T111f8sr. Свойство profilesPath стало public с внутренним set: класс окна internal, наружу сборки свойство не видно, это допустимо.
- Полная проверка в копии не подтверждена из-за поломки базы (перечисление DuoDemoMatchKind, задача T111f8sr10): Core 1081, Capture 93, Voice 22 зелёные, проект игры не собирается. Починка в задаче T111f8fx1, общая проверка после неё.
