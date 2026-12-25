# T111f8sl24: разбор tools/player_trial/GameChrome.cs на сущности, шаг второй

Дата: 25.12.2026
Статус: в работе
Копия: C:/work/dancelab-wt/sl24-gamechrome (ветка sl24-gamechrome, от main)
Исходный файл: tools/player_trial/GameChrome.cs (489 строк кода)

## Перечень сущностей в GameChrome.cs (после шага sl16)

| Сущность | Обязанность | Члены (строки исходника) | LOC | Зависимости | Файл и тип |
|---|---|---|---|---|---|
| Плашка «Пауза» | построение таблетки и правило видимости | поля 57, 91; SetPaused 547-552; UpdatePausePill 554-570; блок BuildOverlay 326-335 | ~33 | GameStyle; видимость отсчёта, карточки, меню, экранов ракурсов, ворот; UpdateNoButton | PausePillView.cs / PausePillView: выносится |
| Отсчёт и «Приготовиться» | кольцо 260 с цифрой, анимация, надпись | поля 58-60, 117; блок 362-395; ShowCountdown 710-737; ShowPrepare 611-616; PrepareTextElement 183-184 | ~75 | GameStyle, CountdownFillColor; UpdatePausePill (действие) | CountdownView.cs / CountdownView: выносится |
| Плашка «Показ» | надпись режима показа | поле 114; блок 337-348; строка SetPreview 518; PreviewRoot 657-658 | ~18 | GameStyle | PreviewPillView.cs / PreviewPillView: выносится |
| Индикатор позы остановки | плашка с силуэтом и секундами | поля 122-125; MakeStopPoseIcon 283-319; блок 397-433; SetStopPoseHold 698-708; StopPoseSecondsLeft 684-696; свойства 186-193 | ~105 | GameStyle, CountdownFillColor | StopPoseHoldView.cs / StopPoseHoldView: выносится |
| Плашка голосовой фразы | последняя фраза на паузе | поля 92-93; блок 350-360; ShowVoicePhrase 677-682 | ~20 | GameStyle | следующий шаг цепочки |
| Строки зон вдвоём | «имя NN%» и «игрока не видно» | поля 86-89; MakeZoneHint 266-277; цикл ctor 221-231; SetZoneScore 478-498; ZoneScoreLine 501; ZoneScoreElement 504; SetZoneLost 527-530; ZoneHintElement 533 | ~60 | GameStyle | следующий шаг цепочки |
| Сборка оверлея | BuildOverlay и порядок слоёв | BuildOverlay 322-460; SetWindowSize 663-675 | ~55 | подвиды | следующий шаг цепочки (после двух выше) |
| Поверхность вида | публичные свойства и методы-пересылки | строки 127-215, 462-545, 572-675, 739-879 | ~150 | подвиды TopBand, BottomBand, FinalCard, FinalBand, PauseMenuBand, StartGate, PauseCameraScreens, ProgressTrack, ZoomControl | остаётся в GameChrome.cs: публичная поверхность не меняется (ограничение брифа) |

Остаётся в GameChrome.cs также: поля _countdown, _pausePaused, _finalCard (их читает
частица GameChrome.NoButton.cs, которую трогать нельзя), _finalShown, _voicePill(+Text),
_windowWidth/Height, _pauseMenuRequested, _zoneScores/_zoneHints, константа
CountdownFillColor (передаётся подвидам параметром).

## Что сделано

Вынесены четыре подвида (первые по порядку построения BuildOverlay; код перенесён слово
в слово, публичная поверхность GameChrome не тронута):

| Новый тип | Файл | Что получил от вида |
|---|---|---|
| PausePillView (internal sealed) | tools/player_trial/PausePillView.cs | построение таблетки; правило видимости Update(); состояние паузы и видимость соседей: 7 функций |
| CountdownView (internal sealed) | tools/player_trial/CountdownView.cs | кольцо отсчёта с цифрой и анимацией, надпись «Приготовиться»; ShowCountdown, ShowPrepare; UpdatePausePill: действием |
| PreviewPillView (internal sealed) | tools/player_trial/PreviewPillView.cs | надпись «Показ»; SetVisible(on) |
| StopPoseHoldView (internal sealed) | tools/player_trial/StopPoseHoldView.cs | плашка, силуэт MakeStopPoseIcon, SecondsLeft; SetVisible(visible, secondsLeft) |

Ограничение частицей GameChrome.NoButton.cs (не трогалась): она читает поля
_pausePaused, _countdown, _finalCard: все три остались полями вида; кольцо приходит
алиасом `_countdown = countdown.Root`, пауза PausePillView получает функцией
`() => _pausePaused`. Порядок «таблетка, потом кнопка «Нет»» в UpdatePausePill сохранён.
StopPoseSecondsLeft остался публичной статикой GameChrome с прежней сигнатурой: 
пересылка StopPoseHoldView.SecondsLeft (её читают тесты StopPoseIndicatorTests).

## Тесты

| Файл | Фактов |
|---|---|
| tests/DanceLab.View.Tests/PausePillViewTests.cs | 5 |
| tests/DanceLab.View.Tests/CountdownViewTests.cs | 6 |
| tests/DanceLab.View.Tests/PreviewPillViewTests.cs | 3 |
| tests/DanceLab.View.Tests/StopPoseHoldViewTests.cs | 6 |

[Fact] в DanceLab.View.Tests: 1883 → 1903 (ровно +20). Прежние тесты не менялись.
Имена типов и файлов проверены поиском до создания: свободны.

## Размеры (LOC без комментариев и пустых строк)

| Файл | До | После |
|---|---|---|
| tools/player_trial/GameChrome.cs | 489 | 356 |
| tools/player_trial/PausePillView.cs |: | 50 |
| tools/player_trial/CountdownView.cs |: | 82 |
| tools/player_trial/PreviewPillView.cs |: | 25 |
| tools/player_trial/StopPoseHoldView.cs |: | 92 |
| tests/DanceLab.View.Tests/PausePillViewTests.cs |: | 104 |
| tests/DanceLab.View.Tests/CountdownViewTests.cs |: | 90 |
| tests/DanceLab.View.Tests/PreviewPillViewTests.cs |: | 48 |
| tests/DanceLab.View.Tests/StopPoseHoldViewTests.cs |: | 74 |

dead_fwd2.cjs по GameChrome.cs: пустых однострочных пересылок не нашёл (вывод «groups 1»,
строк на удаление нет; новые пересылки публичные: PrepareTextElement, PreviewRoot,
StopPoseSecondsLeft, их читают окно, фичи и тесты).

GameChrome.cs остался больше 200 строк кода (356): ответ на «необходимо ли?»: в остатке
публичная поверхность вида (~150 LOC пересылок и свойств, смена запрещена брифом),
плашка голосовой фразы (~20), строки зон вдвоём (~60) и сборка оверлея BuildOverlay
(~55). Первые два пункта: кандидаты следующего шага цепочки, после них файл подойдёт
к границе.

## Прогон 1 (copy_check, метка T111f8sl24)

Сборка упала: CS0266 в GameChrome.cs(274): `_countdown = countdown.Root;`, поле вида
типа Grid, а Root подвида был объявлен FrameworkElement. Исправлено: CountdownView.Root
теперь возвращает Grid (точный тип кольца; остальных читателей не задело). Повторная
проверка запущена с меткой T111f8sl24b.

## Прогон 2 (метка T111f8sl24b)

Сборка упала: CS1061 в CountdownViewTests.cs(106): PrepareText подвида был объявлен
FrameworkElement, тест зовёт .Text. Исправлено: CountdownView.PrepareText теперь возвращает
TextBlock (пересылка PrepareTextElement вида не меняется). Точечная сборка
DanceLab.View.Tests со зависимостями прошла без ошибок и предупреждений; полная проверка
запущена с меткой T111f8sl24c.

## Прогон 3 (метка T111f8sl24c): итог

Сборка: exit 0, строк с «error»: 0. Тесты: exit 0, строки «Passed!»:

- DanceLab.Core.Tests.dll: Failed: 0, Passed: 1075, Total: 1077
- DanceLab.Capture.Tests.dll: Failed: 0, Passed: 93, Total: 93
- DanceLab.Voice.Tests.dll: Failed: 0, Passed: 22, Total: 23
- DanceLab.View.Tests.dll: Failed: 0, Passed: 1983, Total: 1983

DanceLab.View.Tests: 1963 → 1983, ровно на 20 новых фактов.

## Неверно или неточно

- Две сборки упали из-за типов возврата свойств новых подвидов (Root/PrepareText были
  FrameworkElement, читателям нужны Grid/TextBlock); исправлено точным типом, попало в
  прогоны 1 и 2, в отчёте выше.
- Оценки LOC сущностей в перечне: приближённые (по диапазонам строк исходника).

## Пропущено

нет: всё из брифа выполнено (четыре сущности по лимиту задачи, остаток описан таблицей
для следующего шага цепочки).

## Итог ведущего (первый контур)

Перенос подтверждён сверкой строк: из 752 непустых строк старого файла не найдено дословно 59, все объяснены переносом в подвиды: объявления полей-элементов переехали в новые классы, построение элементов перенесено слово в слово, обращения к элементам заменены корнем подвида (`pausePill.Root`, `countdown.Root`, `countdown.PrepareText`, `previewPill.Root`, `stopPose.Root`), правило видимости таблетки паузы (семь условий по соседним элементам) перенесено в `PausePillView.Update` и читает соседей функциями. Поверхность `GameChrome` прежняя: `PrepareTextElement`, `PreviewRoot`, `StopPoseHoldRoot` и статика `StopPoseSecondsLeft` остаются с прежними сигнатурами и пересылают к подвидам; поля `_pausePill`, `_countdown`, `_finalCard` остались полями вида, их читает частица `GameChrome.NoButton.cs`. Другие существующие файлы не менялись. Числа тестов в копии: Core 1075 (2 пропуска), View 1983 (рост ровно на 20: 5, 6, 3 и 6 фактов), Capture 93, Voice 22 (1 пропуск), отказов 0.

Замечание ведущего (не блокирует): таблетка паузы получает семь функций-соседей; при следующем шаге этой цепочки рассмотреть один небольшой тип состояния таблетки, который вид считает сам, чтобы поверхность подвида была короче. Остаток `GameChrome.cs` 356 строк кода: открытая поверхность вида, плашка голосовой фразы, строки зон, сборка наложений; следующий шаг цепочки описан в отчёте.

Расход: один исполнитель, 63 вызова, около 3,64 миллиона токенов, 21 минута.
