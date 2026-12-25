# T111f8sl34: tools/player_trial/GameChrome.cs, шаг третий

Дата: 25.12.2026. Исполнитель: implementer (GLM-5.3-Flash).

## Остаток сущностей в GameChrome.cs до шага (356 строк кода)

Файл после двух шагов: полосы, экраны ракурсов, таблетки и карточки уже подвиды. Остаток:

| Сущность | Строки кода | Члены состояния | Кто читает | Куда |
|---|---|---|---|---|
| Строки зон и подсказки «игрока не видно» | ~45 | _zoneScores[2], _zoneHints[2] | окно (панели зон), тесты duel | новый DuelZoneViews |
| Плашка голосовой фразы | ~15 | _voicePill, _voicePillText | окно (ShowVoicePhrase) | новый VoicePhrasePill |
| Показ итоговой карточки и полосы итогов | ~40 | _finalShown, _finalCard | NoButton-частица (_finalCard), правило нижней полосы (bottomBand.GameUiShown), тесты | новый FinalResultsView |
| Сборка оверлея (BuildOverlay) + конструктор | ~74 | все подвиды, Top/Bottom/Overlay, FinalBandRoot, PauseMenuRoot, StopPoseHoldRoot | публичные свойства | остаётся: композиционный корень, 10 входов, поверхность не узкая |
| Публичный фасад: свойства, события, пересылки | ~110 | _pausePaused, _pauseMenuRequested, _windowWidth/Height | окно, фичи, регрессии, тесты, NoButton-частица | остаётся: публичные имена и сигнатуры менять нельзя |
| Правило меню паузы SetPauseMenu | ~14 | _pauseMenuRequested | bottomBand (замыкание), screens (restorePauseMenu) | остаётся: связано с UpdateBottomVisibility, UpdateNoButton и pills |
| HideAllOverlays, SetWindowSize, SetPaused и мелкие операции | ~35 | _windowWidth/_windowHeight (только пишутся) | окно | остаётся |

План: вынести первые три сущности (DuelZoneViews, VoicePhrasePill, FinalResultsView). Остаток
после выноса оценивается в ~280 строк кода: доминирует публичный фасад, который по ограничению
брифа переносить нельзя.

## Сделано

Вынесены три сущности (по одной в файле, `internal sealed`, код перенесён слово в слово):

| Тип | Файл | Обязанность | Тесты (фактов) |
|---|---|---|---|
| DuelZoneViews | tools/player_trial/DuelZoneViews.cs | строки «имя NN%» над зонами вдвоём и подсказки «игрока не видно» (trial-duel S5-S8, T107e, T107f) | DuelZoneViewsTests.cs, 6 |
| VoicePhrasePill | tools/player_trial/VoicePhrasePill.cs | плашка последней голосовой фразы на паузе (S88, T82) | VoicePhrasePillTests.cs, 5 |
| FinalResultsView | tools/player_trial/FinalResultsView.cs | построение, показ и скрытие итоговой карточки и полосы итогов, флаг итогов (S55, S151, T110y4) | FinalResultsViewTests.cs, 6 |

В GameChrome.cs публичные и внутренние имена и сигнатуры не тронуты; тела стали пересылками
подвидам; `FinalBandRoot`, `FinalShown` стали пересылками, `_finalCard`: приватным свойством
к `finalOverlay.Card` (читают NoButton-частица и правило таблетки: как раньше). Флаг итогов
для замыкания нижней полосы читается как `finalOverlay.Shown` (тоже самое значение).
DuoFinalColumn остался вложенным публичным типом GameChrome (его читает FinalCard.SetDuo: 
чужой файл, править нельзя). Соседние файлы не тронуты, csproj не тронут.

dead_fwd2.cjs по шести партиал-файлам GameChrome: `classes 1; unused forwarders 0`: строк
не снималось (полный `find` не влез в аргументы терминала, прогнал по партиал-файлам класса
вместе: части класса сканируются вместе).

### Размеры до и после (счётчик locfile.cjs, строки кода без комментариев)

| Файл | До | После |
|---|---|---|
| tools/player_trial/GameChrome.cs | 356 | 270 |
| tools/player_trial/DuelZoneViews.cs | новый | 64 |
| tools/player_trial/VoicePhrasePill.cs | новый | 28 |
| tools/player_trial/FinalResultsView.cs | новый | 60 |
| tests/DanceLab.View.Tests/DuelZoneViewsTests.cs | новый | 94 |
| tests/DanceLab.View.Tests/VoicePhrasePillTests.cs | новый | 70 |
| tests/DanceLab.View.Tests/FinalResultsViewTests.cs | новый | 102 |

### Проверка (bash /c/work/dancelab/.pm/copy_check.sh sl34-gamechrome sl34gc2)

Сборка решения: exit 0, ошибок и предупреждений нет. Тесты:

- DanceLab.Core.Tests: Passed! 1075 (skipped 2): как до шага
- DanceLab.Capture.Tests: Passed! 93: как до шага
- DanceLab.Voice.Tests: Passed! 22 (skipped 1): как до шага
- DanceLab.View.Tests: Passed! 2135: было 2118, рост ровно 17 = 6 + 5 + 6 новых фактов

Первый прогон (sl34gc): 5 падений в новых DuelZoneViewsTests: WPF `TextBlock.Text` не
синхронизируется с `Inlines`; код подвида слово в слово (старый `ZoneScoreLine` вёл себя так же,
раньше его тесты не читали), исправлены только чтения в тесте (по фрагментам `Run`). Второй
прогон зелёный.

## Неверно или неточно

- GameChrome.cs остался 270 строк кода: выше 200. Ответ на «необходимо ли?» выносить дальше:
  нет. Остаток состоит из публичного фасада (~110 строк: свойства, события, пересылки,
  SpeedSteps): по ограничению брифа их имена и сигнатуры менять и переносить нельзя;
  композиционного корня (конструктор ~55 + BuildOverlay ~35, ~10 подвидов на входе: 
  поверхность не узкая, по правилу владельца дробить так нельзя); и трёх групп координации,
  у каждой больше четырёх связей (SetPauseMenu + SetPaused + UpdatePausePill: 24 строки,
  читают bottomBand.GameUiShown, screens, startGate, NoButton-частицу; SetWindowSize: 
  раскладка четырёх подвидов; HideAllOverlays: оркестрация девяти публичных операций).
  Дальнейший вынос был бы механическим переносом, а не сущностью.
- dead_fwd2.cjs прогнан не по всем файлам tools/player_trial: полный список превысил лимит
  аргументов оболочки; прогнал по шести партиал-файлам GameChrome (класс сканируется вместе: 
  правила скрипта соблюдены). Другие файлы папки шагом не менялись.

## Пропущено

- Остаток GameChrome.cs для следующего шага, если ведущий решит продолжать: группы
  «SetPauseMenu/SetPaused/UpdatePausePill» (24 строки, связи 5+), «SetWindowSize» (9 строк,
  раскладка 4 подвидов; поля _windowWidth/_windowHeight только пишутся: мёртвое состояние,
  на снятие нужен отдельный разрешающий шаг), «HideAllOverlays» (12 строк). Каждая: 
  координация, а не узкая сущность; по правилу владельца вынос не рекомендован.
- Нет (бюджет соблюдён: около 30 вызовов, тесты и сборка зелёные).

## Итог ведущего (первый контур)

Перенос подтверждён чтением трёх новых типов рядом с перенесёнными строками: построение и показ плашки голосовой фразы (`VoicePhrasePill`), построение, показ и скрытие итоговой карточки с полосой итогов (`FinalResultsView`; сторонние действия приходят тремя делегатами: скрыть индикатор позы, обновить таблетку паузы, обновить видимость нижней полосы) и строки «имя процент» с подсказками «игрока не видно» (`DuelZoneViews`) перенесены слово в слово с заменой доступа к полям на элементы типа; порядок вызовов в показе и скрытии тот же. Поверхность `GameChrome` прежняя (тела стали пересылками; `FinalBandRoot`, `FinalShown`, `DuoColumnName`, `DuoColumnBig` читают новый тип). Пустых пересылок нет (сканер по всем файлам папки, прогнал ведущий: 0; исполнитель прогнал сканер только по шести частям `GameChrome`). Числа тестов в копии: View 2135 (рост на 17: 6, 5 и 6 фактов), Core 1075 (2 пропуска), Capture 93, Voice 22 (1 пропуск), отказов 0. Остаток 270 строк кода: открытый фасад (около 110 строк пересылок), корень сборки и три группы координации; добирается разбором по частям класса (файлы `GameChrome.<группа>.cs`), а не выносом сущностей.

Расход: один исполнитель, 37 вызовов, около 1,81 миллиона токенов, 35 минут.
