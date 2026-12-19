# T110p. Индикатор позы остановки с обратным отсчётом

## Ход работы

- 16:50 — бриф прочитан, отчётный файл создан. Начинаю: читаю спеку `specs/player/trial-dance-flow.md` и текущий код `GameChrome.cs` / `MainWindow.cs` в копии `C:\work\dancelab-wt\t110win3`.
- 16:55 — прочитал спеку (S107, пункт «Индикатор позы», регрессия ui, T110p в Tasks), `GameChrome.cs` (кольцо отсчёта, ShowCountdown/ShowFinal/ShowFinalDuo/HideAllOverlays), `MainWindow.cs` (UpdateStopPoseTick 7744, FireStopPose 7783, ResetStopPoseTrackers 7801, вызовы 2813/8304/8971), `StopPoseTracker.cs` (State, HeldSec, StopPoseParams.HoldSec 4.0), RunUiRegression (блоки позы остановки 11496-11658 и ожидания начальной позы 11867-11987), тесты DanceLab.View.Tests (StaRunner, LayoutFitsTests с `new GameChrome()`), InternalsVisibleTo есть.
- 16:55 — проверил по коду, где состояния вне удержания сбрасывают трекеры: пауза/отсчёт/итог — ветка 7751-7755 в UpdateStopPoseTick (тик зовётся при каждом кадре, включая паузу); загрузка записи — 2813; показ — StartPreview 8304 и EndPreview → HideAllOverlays 8353; рестарт и ожидание начальной позы — RestartFromZero 8971; уход в библиотеку — BackToLibrary → HideAllOverlays 2187. Одного добавления `SetStopPoseHold(false, 0)` в ResetStopPoseTrackers достаточно, отдельных строк в точки входа состояний не нужно.
- 16:55 — начинаю правки GameChrome.cs: StopPoseSecondsLeft, SetStopPoseHold, плашка 220x140 с силуэтом и числом, свойства для тестов, скрытие в ShowFinal/ShowFinalDuo/HideAllOverlays.
- 17:00 — правки кода сделаны: GameChrome.cs (поля и свойства, постройка плашки в BuildOverlay, силуэт MakeStopPoseIcon, StopPoseSecondsLeft, SetStopPoseHold, скрытие в ShowFinal/ShowFinalDuo/HideAllOverlays), MainWindow.cs (SetStopPoseHold(false,0) в ResetStopPoseTrackers, блок индикатора в UpdateStopPoseTick по трекеру с наибольшим HeldSec). Замечание: StopPoseParams.HoldSec — поле экземпляра, не статическое, поэтому в UpdateStopPoseTick стоит `new StopPoseParams().HoldSec` (как в существующем коде 7816; значение то же 4.0, что у трекеров с конструктором по умолчанию).
- 17:00 — регрессия --regress ui: добавлены 6 проверок (удержание 1 с виден «3»; удержание 2 с «2» и убывает; рука ушла — скрыт; после срабатывания с меню паузы — скрыт; «Продолжить» с отсчётом — скрыт; ожидание начальной позы — скрыт).
- 17:00 — создан тест tests/DanceLab.View.Tests/StopPoseIndicatorTests.cs (теория из 8 случаев StopPoseSecondsLeft, счёт вниз при удержании, плашка: показ/скрытие/ShowFinal/HideAllOverlays/размер 220x140). Запускаю сборку решения.
- 17:05 — первая сборка дала 6 ошибок в новом коде: у Line свойства называются StrokeStartLineCap/StrokeEndLineCap (не StrokeStartCap/StrokeEndCap), Canvas.Left/Top — присоединённые свойства, в инициализаторе нельзя. Исправлено, пересборка: 0 предупреждений, 0 ошибок.
- 17:08 — тесты: DanceLab.View.Tests 166/166 (из них новые StopPoseIndicatorTests 10/10 фильтрованным прогоном), решение целиком: Core 306/306, Capture 55/55, Voice 8 пройдено + 1 пропуск (Fixtures_RecognizedAsTheirPhrases — ожидаемый пропуск, папки data в копии нет), 0 не пройдено.

## Итог

### Сделал

Код (только в копии `C:\work\dancelab-wt\t110win3`, diff к main 0ce0473: GameChrome.cs +126, MainWindow.cs +63):

- `tools/player_trial/GameChrome.cs`
  - поля `_stopPoseHold` (Grid) и `_stopPoseHoldSeconds` (TextBlock) — строки 434-441;
  - свойства для тестов и регрессии — строки 480-486: `public bool StopPoseHoldVisible { get; private set; }`, `public int StopPoseHoldSeconds { get; private set; }`, `public FrameworkElement StopPoseHoldRoot { get; private set; }`;
  - постройка плашки в BuildOverlay после надписи «Приготовиться» (строки 896-935): Grid 220x140 по центру overlay (там же, где кольцо отсчёта), Border с фоном `CountdownFillColor`, рамкой акцентом 2 и скруглением `GameStyle.Radius` (как у кольца отсчёта и плашек), `IsHitTestVisible = false`, изначально свёрнута; слева силуэт 72 на 96, справа число секунд шрифтом цифры отсчёта (150-миллиметрового стиля: GameStyle.MakeText, акцент, semiBold), размер 100 — высота строки ~117 влезает в 140;
  - `private static Canvas MakeStopPoseIcon()` — строка 561: геометрия кодом, без картинок: голова-круг (радиус 8, центр (36,14)), торс (36,26)-(36,56), левая рука вдоль тела (34,30)-(28,56), правая рука вбок под 60 градусов от вертикали из плеча (38,30) длиной 26 → конец (60,5;17), ноги (36,56)-(28,90) и (36,56)-(44,90); линии с круглыми торцами, цвет TextColor;
  - `public static int StopPoseSecondsLeft(double heldSec, double holdSec)` — строка 1451: `Ceiling(holdSec − heldSec)`, минимум 1; NaN любого аргумента или `holdSec <= 0` дают 1;
  - `public void SetStopPoseHold(bool visible, int secondsLeft)` — строка 1466: показывает/прячет плашку, текст — число `secondsLeft`, без анимации;
  - скрытие плашки: `ShowFinal` 1507, `ShowFinalDuo` 1548, `HideAllOverlays` 1790 — по одному вызову `SetStopPoseHold(false, 0)`.
- `tools/player_trial/MainWindow.cs`
  - `ResetStopPoseTrackers()` (строка 7835): добавлен `game.SetStopPoseHold(false, 0)` — через общий сброс закрыты пауза, отсчёт, итоговая карточка, срабатывание;
  - `UpdateStopPoseTick` (строки 7777-7806): после обновления трекеров лидер — `stopPoseTrackers[0]` в одиночку, в игре вдвоём трекер с наибольшим `HeldSec`; `Holding` → `SetStopPoseHold(true, StopPoseSecondsLeft(leader.HeldSec, holdSec))`, иначе `SetStopPoseHold(false, 0)`. Состояние и число — у трекера, не пересчитываются. Замечание: в брифе `StopPoseParams.HoldSec` — поле экземпляра, не статическое, поэтому стоит `new StopPoseParams().HoldSec` (как в существующем коде строки 7845; значение 4.0 то же, что у трекеров с конструктором по умолчанию).
  - Окно вне ступени Play, ожидание начальной позы и показ: отдельных строк не добавлял — все точки входа уже сбрасывают трекеры или прячут оверлеи, проверено по коду: пауза/отсчёт/итог — ветка `track == null || paused || …` в UpdateStopPoseTick (строка 7751, тик зовётся при каждом кадре окна); загрузка записи — LoadRecord 2813; показ — StartPreview 8333 и EndPreview → HideAllOverlays 8382; рестарт/ожидание начальной позы — RestartFromZero 9000; «К трекам» — BackToLibrary → HideAllOverlays 2187.
  - Состояние снимка `stop-pose` (Program.cs 591, MainWindow 3699/9813) кода не требует: кадр StopPoseDemo подаётся с старта окна, при wall-удержании 2,0 с индикатор показывает «2» (Ceil(4−2)); момент снимка ведущий ловит `--shot-after` (~2 с теперь вместо прежних ~3,5 — комментарий у 9813 говорит про ~3,5, но при 3,5 с на снимке «1»; сам код состояния не менял, окно не запускал).

Новый файл `tests/DanceLab.View.Tests/StopPoseIndicatorTests.cs` (10 тестов, без окна, STA-поток как соседние тесты GameChrome).

Регрессия `--regress ui` — добавленные проверки построчно (рядом с существующими проверками позы остановки, пишут ASSERT-строки в журнал регрессии):

1. «во время удержания (после 1 с) индикатор виден, осталось 3 с» — после подачи кадра StopPoseDemo ждёт `stopPoseTrackers[0].HeldSec >= 1.0`, требует `StopPoseHoldVisible` и число 3;
2. «во время удержания (после 2 с) осталось 2 с — число убывает» — ждёт `HeldSec >= 2.0`, число 2 и меньше прежнего 3 (два момента, числа разные и убывают);
3. «рука ушла — индикатор скрыт» — кадр поднят (`stopPoseDemoFrame = null`), ждёт `!StopPoseHoldVisible`, паузы нет;
4. «после срабатывания позы (пауза с меню) индикатор скрыт» — после срабатывания и открытия меню паузы;
5. «в «Продолжить» после отката (отсчёт «Приготовиться») индикатор скрыт» — после «Продолжить» во время отсчёта;
6. «в ожидании начальной позы индикатор скрыт» — после «Старт» с суррогатом сессии в блоке T109n.
(После пункта 3 кадр позы подаётся снова — исходная проверка «поза остановки через HoldSec ставит пауза с откатом» идёт без изменений.)

### Прогнал

- `dotnet build C:/work/dancelab-wt/t110win3/DanceLab.sln -v q -nologo -p:NuitrackNet=...` — Сборка успешно завершена, Предупреждений: 0, Ошибок: 0 (первая попытка: 6 ошибок CS0117/CS0747 в новом коде силуэта, исправлены, см. ход работы).
- `dotnet test C:/work/dancelab-wt/t110win3/DanceLab.sln -p:NuitrackNet=...`:
  - DanceLab.Core.Tests: 306 пройдено / 0 не пройдено;
  - DanceLab.Capture.Tests: 55 пройдено / 0 не пройдено;
  - DanceLab.View.Tests: 166 пройдено / 0 не пройдено (было 156, +10 новых);
  - DanceLab.Voice.Tests: 8 пройдено / 1 пропуск (Fixtures_RecognizedAsTheirPhrases) — ровно ожидание брифа для копии без папки data.
- Фильтрованный прогон новых: `dotnet test ... --filter FullyQualifiedName~StopPoseIndicatorTests` — 10/10.

Ожидание против факта по каждой проверке StopPoseSecondsLeft (теория, 8 случаев):

| heldSec; holdSec | ожидалось | факт |
|---|---|---|
| 0; 4 | 4 | 4, прошёл |
| 0,2; 4 | 4 | 4, прошёл |
| 1,01; 4 | 3 | 3, прошёл |
| 3,2; 4 | 1 | 1, прошёл |
| 3,999; 4 | 1 | 1, прошёл |
| 4,0; 4 | 1 | 1, прошёл |
| 0; 0 | 1 | 1, прошёл |
| 2,0; NaN | 1 | 1, прошёл |

Плюс 2 факта: счёт вниз при удержании (1 с → 3, 2 с → 2, убывание) и плашка (показ/число 3, число 1, скрытие, ShowFinal прячет, HideAllOverlays прячет, размер 220 на 140) — прошли.

### Не подтвердил / проблемы

- Регрессию `--regress ui` и снимок `stop-pose` вживую не прогонял — по брифу окно не запускать; код собран, прогон в основной папке ведёт ведущий проекта после переноса.
- Вид плашки «на глаз» (силуэт, размер цифры 100, зазоры 8) числом не проверялся — по спеке это перцептивная оценка; проверки размера 220x140 и состояний покрыты тестом.
- Момент снимка `stop-pose` с числом «2»: при прежнем совете `--shot-after ~3.5` на снимке будет «1» (удержание 3,5 с), для «2» нужен `--shot-after` около 2-2,5 с; код состояния не менял (не входит в бриф), ведущему стоит взять момент снимка около 2,5 с.
- Комментарий у состояния снимка `stop-pose` (строки 3701 и 9816 MainWindow, «снимок с --shot-after ~3.5 ловит последние секунды удержания») остался прежним — правка комментария не входила в бриф и не требуется по коду.

## Итог

(заполняется по завершении)
