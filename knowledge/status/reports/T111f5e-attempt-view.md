# T111f5e. Показ AttemptFeature через поверхность вида

## Ход работы

(первая метка ниже поставлена неверно — «на глаз», 12:05; исправлено на факт: начато ~07:00,
метка времени по часам берётся командой `date -d '2 hours ago' +%H:%M` с этого места)

- Прочитаны спека `specs/player/trial-architecture.md` (принципы 1, 4, 5, раздел «Виды»,
  «Шаблон выноса фичи» п. 9, задача T111f5e в Integration), отчёт критика
  `knowledge/status/reports/arch-critic-features.md` (раздел 1), фича, частица вида,
  MainWindow.Play.cs, тесты. Составлена инвентаризация.
- 07:19 — инвентаризация записана в отчёт; выбор по неясности (реализация в GameChrome через
  частицу) описан; правки: интерфейс IAttemptView (18 новых членов), IAttemptHost
  (+CountdownIndex, −CountdownTimer), поля и конструктор фичи.
- 07:19-07:25 — правка тел фичи (15 методов), частица GameChrome.Attempt.cs (реализация
  поверхности + UseAttemptElements), MainWindow.Play.cs (создание фичи + явные реализации),
  тесты (заглушки, факт 7 на записи заглушки, 4 новых факта).
- 07:26 — сборка решения: 1 синтаксическая ошибка (пропущена «)» в game.SetHud), исправлена;
  пересборка 0 ошибок / 0 предупреждений.
- 07:27 — первый прогон тестов: 1 падение — новый факт 12 (Assert.Contains по коллекции
  проверяет элемент целиком, в записи многострочная статистика); записи заглушки ShowFinal /
  SetFinalCard нормализованы (переводы строк → « | »), уточнены утверждения.
- 07:29 — второй прогон тестов (одним вызовом по решению): все зелёные.
- 07:30 — сверка строк скриптом `.pm/check-lines.cjs`: расхождения — только строки обращений
  к контролам; отчёт дополнен.

### Выбор по неясности (буква спеки)

Контролы, которые фича правит, — поля окна (`MainWindow`), а не GameChrome (hud — MainWindow.cs:850,
playButton — :109, countdownText — :151, итоги — :173-228, призрак — :272, zoomSlider — :149,
videoZoom/videoPan — :238-239, videoPanel — :271). GameChrome владеет только элементами игрового
слоя (_playButton, _countdownText, _finalCard — его собственные). Поверхность IAttemptView уже
связана с GameChrome (GameChrome.Attempt.cs). По букве спеки («виды реализуют» поверхности,
шаблон п. 3) новые операции показа объявлены в IAttemptView и реализованы GameChrome в частице
GameChrome.Attempt.cs; элементы отладочного слоя, призрак и видео-трансформы окно передаёт виду
один раз при создании фичи — методом `GameChrome.UseAttemptElements` (вызов в MainWindow.Play.cs,
принцип 10: окно собирает части). Контролы фиче больше не передаются и фичей не держатся
(правило 9 шаблона). Образец «две поверхности вида» (IRecordCardView + IRecordCardGameView)
здесь неприменим в лоб: отладочные элементы хода танца принадлежат окну, а не PreGameChrome.

### Инвентаризация (шаг 1)

Поля фичи — элементы управления (конструктор), обращения до правки:

| Поле | Тип | Член | Обращений | Строки AttemptFeature.cs (до правки) |
|---|---|---|---|---|
| ghost | GhostCanvas | SetFrame | 2 | 492, 515 |
| | | SetUser | 3 | 569, 582, 656 |
| | | SetLengths | 2 | 689, 767 |
| | | ActualWidth/ActualHeight | 4 | 492, 510-511, 515 |
| countdownText | TextBlock | Text | 3 | 1040, 1197, 1252 |
| | | Visibility | 4 | 1041, 1198, 1259, 1574 |
| countdownBox | ComboBox | SelectedIndex | 1 | 1195 |
| playButton | Button | Content | 1 | 1139 |
| hud | TextBlock | Text | 3 | 796, 805, 830-834 |
| | | Inlines.Clear/Add | 8 | 816-825 |
| finalCard | Border | Visibility | 3 | 1323, 1380, 1407 |
| finalTitle | TextBlock | Text (запись/чтение) | 3+2 | 1296, 1313, 1326, 1327, 1330 |
| finalTotal | TextBlock | Text/FontSize (запись/чтение) | 8+3 | 1299-1316, 1326-1330 |
| finalStats | TextBlock | Text (запись/чтение) | 3+2 | 1301, 1307-1308, 1318-1320 |
| finalSoloStack | StackPanel | Visibility | 2 | 1290, 1378 |
| finalDuoGrid | Grid | Visibility | 2 | 1291, 1379 |
| finalDuoNames | TextBlock[2] | Text | 2 | 1370 |
| finalDuoTitles | TextBlock[2] | Text | 2 | 1371 |
| finalDuoBigs | TextBlock[2] | Text | 2 | 1372 |
| finalDuoStats | TextBlock[2] | Text | 2 | 1373 |
| finalDuoDuration | TextBlock | Text | 1 | 1377 |

Через IAttemptHost (члены-контролы поверхности окна):

| Член | Тип | Обращений | Строки |
|---|---|---|---|
| ZoomSlider | Slider | Value ×2 | 484, 867 |
| VideoPanel | Grid | ActualHeight ×1 | 485 |
| VideoZoom | ScaleTransform | ScaleX/ScaleY ×2 | 499-500 |
| VideoPan | TranslateTransform | X/Y ×4 | 490-491, 501-502 |

Мёртвый член IAttemptHost: `CountdownTimer` (DispatcherTimer) — из фичи ни одного обращения
(фича зовёт своё поле `countdownTimer` из конструктора; проверено grep) — снят по брифу
(«убрать члены, оставшиеся без вызовов»). Замечание: критик (arch-critic-features.md, раздел 1)
писал «0 мёртвых» в IAttemptHost — по факту CountdownTimer был мёртв.

### Носители (шаг 1, отдельно — не трогались)

- `media`: Play 1091; Pause 1111, 1119, 1164, 1219; Stop 1493, 1514; Close 1530; Position
  чтение/запись 1021, 1085, 1095, 1494, 1515; NaturalVideoWidth/Height 486, 498; ActualWidth/Height
  486-487, 497-498, 508; NaturalDuration 852-853, 1085; SpeedRatio 1444; Source 1529, 1532.
- `media2`: Play 1096, 1521; Pause 1115, 1169, 1226; Stop 1497, 1519; Position 1024, 1095, 1498, 1520.
- `speedMedia`: Play 1105; Pause 1120, 1174, 1231; Close 1547; Position 1103.
- `countdownTimer` (DispatcherTimer, устройство, не контрол): Stop/Start/IsEnabled — 1044-1045,
  1200-1201, 1257, 1429, 1572. Оставлен в фиче (устройство передаётся напрямую, шаблон п. 3).

### Новые члены IAttemptView (шаг 2) — 18, все с вызовами

Реализует GameChrome в частице GameChrome.Attempt.cs; тела — прежние обращения слово в слово;
элементы окно передаёт методом `UseAttemptElements` (19 параметров, один вызов).

| Член | Прежнее обращение | Вызовов из фичи |
|---|---|---|
| `SetHud(string text)` | hud.Text | 3 |
| `SetPauseHud(poseLine, totalLine, errorsLine, timeLine, floorLine, legLine?)` | блок hud.Inlines | 1 |
| `SetCountdown(int seconds)` | countdownText.Text | 3 |
| `SetCountdownOverlay(bool visible)` | countdownText.Visibility | 4 |
| `SetPlayButton(bool paused)` | playButton.Content | 1 |
| `SetFinalCard(title, total, stats, totalFontSize)` | finalTitle/finalTotal/finalStats | 1 |
| `SetFinalDuoCard(columns, duration)` | finalDuo* + finalDuoDuration | 1 |
| `SetFinalLayout(bool duo)` | finalSoloStack + finalDuoGrid | 2 |
| `SetFinalCardVisible(bool visible)` | finalCard.Visibility | 3 |
| `SetVideoZoom(double zoom)` | videoZoom.ScaleX/ScaleY | 1 |
| `SetVideoPan(double x, double y)` | videoPan.X/Y | 2 |
| `SetGhostFrame(hasBox, 12 чисел, sliderZoom)` | ghost.SetFrame; ширину/высоту вид подставляет сам | 2 |
| `SetGhostUser(frame, deviationRad?)` | ghost.SetUser | 3 |
| `SetGhostLengths(lengths)` | ghost.SetLengths | 2 |
| `double ZoomValue { get; }` | zoomSlider.Value | 2 |
| `double VideoPanelHeight { get; }` | videoPanel.ActualHeight | 1 |
| `double GhostWidth { get; }` / `double GhostHeight { get; }` | ghost.ActualWidth/Height | 1+1 |

Константа `PoseLineFontSize` (21.0, строка «поза: NN%», S22) переехала из фичи в частицу вида —
она относится к отрисовке, тело SetPauseHud переносилось с ней слово в слово.

### Правки IAttemptHost (шаг 3)

- Убраны: `CountdownTimer` (мёртвый), `ZoomSlider`, `VideoPanel`, `VideoZoom`, `VideoPan`
  (члены-контролы; заменены чтениями значений через вид).
- Добавлен: `int CountdownIndex { get; }` — чтение «Отсчёт» (countdownBox.SelectedIndex), вход
  длительности отсчёта; поле-контрол из фичи убрано. Явная реализация в MainWindow.Play.cs.
- Из конструктора фичи убраны 16 параметров: ghost, countdownText, countdownBox, playButton,
  hud, finalCard, finalTitle, finalTotal, finalStats, finalSoloStack, finalDuoGrid,
  finalDuoNames, finalDuoTitles, finalDuoBigs, finalDuoStats, finalDuoDuration.
- MainWindow.cs НЕ правился — строк поля менять не потребовалось (создание фичи и явные
  реализации живут в MainWindow.Play.cs).

### Сверка строк (шаг 5)

Скрипт `C:\work\dancelab-wt\attemptview\.pm\check-lines.cjs` (снимки до правки — в
`.pm\snapshot\`): по 15 затронутым методам (StepVideoFrame, UpdateLive, ResetUserDisplay,
ResetBodyCalibration, CollectCalibration, UpdateHud, UpdateGameChrome, ResumeFromPause,
UpdatePlayButton, RestartAttemptCountdown, CountdownTick, ShowFinalOverlay, ShowFinalOverlayDuo,
HideFinalOverlay, RestartFromZero) удалено 72 строки, добавлено 64 — все расхождения это строки
обращений к контролам и их замены на вызовы вида (в ShowFinalOverlay записи контролов заменены
на локальные переменные с теми же строковыми литералами, в UpdateHud блок Inlines переехал
в SetPauseHud). Каждая непустая строка этих методов вне мест обращений к контролам на месте:
0 расхождений вне замен.

### Тесты (шаг 4)

`tests/DanceLab.View.Tests/AttemptFeatureTests.cs`: заглушка StubAttemptView дописана 18
записывающими членами (+4 чтения значений); StubAttemptHost — убраны поля-контролы и
CountdownTimer/ZoomSlider/VideoPanel/VideoZoom/VideoPan, добавлен CountdownIndexValue; факт 7
переведён с проверок контролов на записи заглушки («SetFinalCardVisible False»,
«SetPlayButton False»). Новых фактов 4 (больше трёх):

- Факт 9 `UpdateHud_NoSession_RecordsHudText` — строка состояния (SetHud «без сенсора», время).
- Факт 10 `RestartAttemptCountdown_RecordsCountdownAndOverlay` — отсчёт (SetCountdown 4,
  SetCountdownOverlay True, ShowCountdown 4, длительность из CountdownIndex).
- Факт 11 `UpdatePlayButton_RecordsButtonAndChrome` — кнопка пуска (SetPlayButton/SetPlaying/SetPaused).
- Факт 12 `ShowFinalOverlay_NoScore_DebugRecordsCard` — отладочная карточка итога
  (SetFinalCard/SetFinalCardVisible/SetFinalLayout/ShowFinal).

### Проверка перед отчётом (шаг 6)

- Сборка всего решения: `dotnet build C:/work/dancelab-wt/attemptview/DanceLab.sln -v q -nologo
  -p:NuitrackNet=...` — **0 ошибок, 0 предупреждений**.
- Тесты решения одним вызовом: `dotnet test ... -p:NuitrackNet=...` — **не пройдено 0,
  пройдено 1145, пропущено 3, всего 1148**: DanceLab.Core.Tests 508 (+2 пропущено),
  DanceLab.View.Tests 571, DanceLab.Capture.Tests 57, DanceLab.Voice.Tests 9 (+1 пропущено).
  Нестабильный GhostCanvasRootTests.Anchor_FirstUserFrame_ThenRootFollowsMovement — прошёл.
- Регрессии с окном не запускались (по брифу).

## Итог

Сделано: все операции показа AttemptFeature идут через IAttemptView; поля-контролы и их передача
в конструктор убраны (16 параметров); реализация — GameChrome в частице GameChrome.Attempt.cs
(18 новых членов + UseAttemptElements, окна-элементы отладочного слоя соединяются с видом один
раз в MainWindow.Play.cs при создании фичи); поведение не менялось — тела перенесены слово в
слово (сверка скриптом: 72 заменённые строки, все — обращения к контролам; остальное 1:1).
IAttemptHost: −5 членов (CountdownTimer мёртвый, ZoomSlider, VideoPanel, VideoZoom, VideoPan),
+1 (CountdownIndex). MainWindow.cs не правился. Сборка 0/0; тесты решения 1145 пройдено /
0 упало / 3 пропущено (один вызов).

Не подтвердил / отклонения:

1. Буква брифа «реализует GameChrome» потребовала передачи элементов отладочного слоя, призрака
   и видео-трансформов (все — поля окна) самому виду: метод `UseAttemptElements` в частице вида.
   Альтернатива по образцу RecordCard (вторая поверхность вида, реализуемая окном) отклонена:
   против буквы брифа («операция в IAttemptView», «реализует GameChrome»). Выбор описан выше.
2. Чтения значений контролов (zoomSlider.Value, videoPanel.ActualHeight, ghost.ActualWidth/Height)
   — не «операции показа», поэтому оформлены свойствами поверхности вида (ZoomValue,
   VideoPanelHeight, GhostWidth, GhostHeight), а чтение «Отсчёта» — членом окна IAttemptHost
   (CountdownIndex): окно — владелец комбобокса, виду он не принадлежит.
3. Правку `GhostCanvas`/`ScreenBox` и числа «на глаз» в первых строках отчёта не делал; первая
   метка времени поставлена ошибочно без команды (исправлено, отмечено выше).
4. Прогон `ui`/`duo` (регрессии с окном) по брифу не запускался — поведение проверено сборкой,
   безоконными тестами и сверкой строк; путь UseAttemptElements без окна не покрыт тестом
   (вызывается окном лениво при первом обращении к attemptFeature).
