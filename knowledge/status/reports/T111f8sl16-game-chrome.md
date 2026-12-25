# T111f8sl16: tools/player_trial/GameChrome.cs

Дата: 25.12.2026
Статус: в работе

## Ход работы

- Прочитаны частный и общий брифы, отчёт создан.
- Файл прочитан целиком: 1276 строк, 770 строк кода (счётчик проекта). Класс частичный,
  соседи: GameChrome.Attempt/Media/NoButton/RecordCard/Views.cs. Проверено grep-ом:
  выносимые поля в других частях не читаются, кроме `_finalCard` (GameChrome.NoButton.cs:69),
  поэтому поле остаётся в GameChrome и получает значение из подвида.
- Имена свободны: `class PauseMenuBand|FinalBand|StartGate|FinalCard` по grep не найдены,
  файлы тестов с такими именами не заняты.

## Сущности (таблица разбора)

| Сущность | Обязанность | Члены исходника | Код строк | Зависимости | Новый файл / тип |
|---|---|---|---|---|---|
| Полоса итогов | построение рамки снизу: подложка, строка подсказки, полоса «Старт»/«К трекам»; раскладка от игровой площади | поля _finalHint(80), _finalBand(84), _finalBandButtons(87); BuildOverlay 552-620; UpdateFinalBandLayout 900-919 | ~65 | GameStyle, GestureHints, TargetButtons, StripMath, PauseBandLayout, FlowDecl, CommandKind | tools/player_trial/FinalBand.cs / FinalBand |
| Карточка результатов | построение планшета (одиночный вариант и две колонки вдвоём); заполнение; чтение колонок для регрессии | поля _finalCard(61).._duoDuration(71); BuildOverlay 475-550; тела ShowFinal 1133-1138 и ShowFinalDuo 1178-1189; DuoColumnName/Big 1166-1169 | ~90 | GameStyle, GameChrome.DuoFinalColumn | tools/player_trial/FinalCard.cs / FinalCard |
| Меню паузы | построение планшета меню паузы: подложка, строка подсказки, полоса четырёх кнопок; раскладка | поля _pauseMenu(103), _pauseMenuButtons(113), _pauseMenuHint(117), _pauseMenuBand(121); BuildOverlay 622-696; UpdatePauseMenuLayout 1021-1054 | ~75 | GameStyle, TargetButtons, StripMath, FlowDecl, CommandKind, Targets | tools/player_trial/PauseMenuBand.cs / PauseMenuBand |
| Ожидание начальной позы | построение планшета «Встаньте, как призрак» с полосой удержания; раскладка; доля заполнения | поля _startGate(136).._startGateFill(155); BuildOverlay 698-743; UpdateStartGateLayout 1001-1014; тело SetStartGateProgress 954-959 | ~50 | GameStyle | tools/player_trial/StartGate.cs / StartGate |
| Остаётся в GameChrome.cs | связка подвидов и публичная поверхность: таблетки «Пауза»/«Показ», голосовая плашка, отсчёт с анимацией, «Приготовиться», индикатор позы остановки, счёт и подсказки зон, итоги/пауза/открытие экранов | поля 40-171 (остаток), BuildOverlay 362-474 и 745-751, методы 753-1276 | см. таблицу «до/после» | TopBand, BottomBand, ProgressTrack, ZoomControl, PauseCameraScreens, новые подвиды | |

## Вынос (готово)

- Четыре новых типа перенесены кодом слово в слово: `FinalBand`, `FinalCard`, `PauseMenuBand`,
  `StartGate` (все `internal sealed`, папка tools/player_trial, как существующие подвиды TopBand
  и BottomBand). Поверхность подвидов: `Build()`, `Layout(w, h)`, у карточки `SetSingle`/`SetDuo`/
  `ColumnName`/`ColumnBig`, у ворот `SetProgress`; тестовые члены помечены `internal`.
- `_finalCard` оставлен полем GameChrome (его читает GameChrome.NoButton.cs:69) и получает
  значение из `finalCard.Build()`; публичные и внутренние члены GameChrome не менялись:
  FinalBandRoot, PauseMenuRoot, StartGateRoot, StartGateProgress*, DuoColumnName/Big,
  SetPauseMenuHint, ShowFinal, ShowFinalDuo и прочие делегируют подвидам.
- Публичная поверхность GameChrome не менялась, другие файлы не правились.

## Тесты (созданы)

| Файл | Фактов |
|---|---|
| tests/DanceLab.View.Tests/FinalCardTests.cs | 4 |
| tests/DanceLab.View.Tests/FinalBandTests.cs | 5 |
| tests/DanceLab.View.Tests/PauseMenuBandTests.cs | 5 |
| tests/DanceLab.View.Tests/StartGateTests.cs | 5 |
| Всего новых фактов | 19 |

## Размеры до и после (счётчик проекта, строк кода)

| Файл | До | После |
|---|---|---|
| tools/player_trial/GameChrome.cs | 770 | 489 |
| tools/player_trial/FinalBand.cs | новый | 84 |
| tools/player_trial/FinalCard.cs | новый | 116 |
| tools/player_trial/PauseMenuBand.cs | новый | 102 |
| tools/player_trial/StartGate.cs | новый | 75 |
| tests/DanceLab.View.Tests/FinalCardTests.cs | новый | 82 |
| tests/DanceLab.View.Tests/FinalBandTests.cs | новый | 80 |
| tests/DanceLab.View.Tests/PauseMenuBandTests.cs | новый | 87 |
| tests/DanceLab.View.Tests/StartGateTests.cs | новый | 74 |

Grep остаточных ссылок на вынесенные поля и методы в GameChrome.cs: пусто.

## Проверка

- Первый прогон copy_check.sh: сборка упала, CS0266 в GameChrome.cs(441): `FinalBandRoot`
  типа Panel, а `FinalBand.Build()` объявлен с возвратом FrameworkElement. Исправлено:
  Build возвращает Grid (как в исходнике, где присваивалась Grid-переменная). Прогон
  перезапущен, результат ниже.
- Второй прогон: сборка зелёная (build exit 0), View.Tests 1805 из 1806: упал мой факт
  FinalCardTests.Build_GivesCollapsedPlate: после построения вариант вдвоём не свёрнут
  (его сворачивают ShowFinal и ShowFinalDuo, а не построение). Исправлено в тесте
  (убрано неверное допущение), код поведения не менялся. Третий прогон ниже.
- Третий прогон (финальный), copy_check.sh sl16-gamechrome T111f8sl16:
  - `build exit 0`, `test exit 0`;
  - `Passed!` DanceLab.Core.Tests.dll (1065 из 1067, 2 skipped);
  - `Passed!` DanceLab.Capture.Tests.dll (93 из 93);
  - `Passed!` DanceLab.Voice.Tests.dll (22 из 23, 1 skipped);
  - `Passed!` DanceLab.View.Tests.dll (1806 из 1806).

## Числа тестов

| Проект | До | После |
|---|---|---|
| DanceLab.View.Tests | 1787 (вычислено: 1806 минус 19 новых фактов) | 1806 |
| DanceLab.Core.Tests, Capture.Tests, Voice.Tests | без изменений (моих правок нет) | те же |

## Итог

### Сделано

- Из tools/player_trial/GameChrome.cs вынесены четыре сущности кодом слово в слово,
  каждая своим типом с узкой поверхностью (таблица «Сущности» выше):
  - tools/player_trial/FinalBand.cs: полоса итоговой карточки: построение рамки снизу
    (подложка, строка подсказки, кнопки «Старт»/«К трекам» с командами) и раскладка
    от игровой площади (бывший UpdateFinalBandLayout); 84 строки кода;
  - tools/player_trial/FinalCard.cs: карточка результатов: планшет с одиночным
    вариантом и двумя колонками вдвоём, заполнение (бывшие тела ShowFinal/ShowFinalDuo)
    и чтение колонок для регрессии; 116;
  - tools/player_trial/PauseMenuBand.cs: меню паузы: планшет с четырьмя кнопками
    и их командами, раскладка (бывший UpdatePauseMenuLayout); 102;
  - tools/player_trial/StartGate.cs: ожидание начальной позы: планшет с полосой
    удержания, раскладка (бывший UpdateStartGateLayout) и доля заполнения; 75.
- GameChrome.cs: 770 → 489 строк кода. Публичная и внутренняя поверхность GameChrome
  не менялась; поле `_finalCard` оставлено (его читает GameChrome.NoButton.cs:69),
  получает значение из подвида; другие файлы не правились; имена FinalBand, FinalCard,
  PauseMenuBand, StartGate свободны до создания (проверено grep).
- Новые тесты: tests/DanceLab.View.Tests/{FinalCardTests,FinalBandTests,PauseMenuBandTests,
  StartGateTests}.cs, 19 фактов; прежние тесты не менялись.
- Проверка: третий прогон copy_check.sh: сборка без ошибок и предупреждений, все
  тестовые проекты Passed!, строки выше.
- Размеры после: все новые файлы 74-116 строк кода (норма 80-180 с учётом 200);
  таблица «до/после» выше.

### Неверно или неточно

- Первый прогон: мой выбор возвращаемого типа `FinalBand.Build()` (FrameworkElement)
  не собрался: `FinalBandRoot` имеет тип Panel; исправлено возвратом Grid, как в
  исходном коде. Второй прогон: один мой факт опирался на неверное допущение о
  видимости варианта вдвоём после построения; исправлено в тесте. Код поведения в
  обоих случаях не менялся; третий прогон полностью зелёный.
- DanceLab.View.Tests до = 1787 не прогонялся отдельно, вычислено арифметически.

### Пропущено

- GameChrome.cs остался 489 строк кода (>200). Ответ на «необходимо ли»: достигнут
  предел 4 новых типа на задачу (мера ведущего 25.12.2026). Остаток: тонкие
  публичные делегации окна к подвидам и три изолированных блока для следующих шагов
  цепочки: кольцо отсчёта с анимацией и «Приготовиться»; таблетки «Пауза»/«Показ»/
  голосовая; индикатор позы остановки со статическим StopPoseSecondsLeft; счёт и
  подсказки зон (SetZoneScore, MakeZoneHint). Метод BuildOverlay остался ~115 строк
  кода (было ~330): метод предсуществующий, в этой задаче только сокращён.
