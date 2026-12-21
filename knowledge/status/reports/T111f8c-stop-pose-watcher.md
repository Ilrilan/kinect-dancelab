# T111f8c StopPoseWatcher to Attempt folder

## Ход работы

- 13:57 — начато: читаю спеку и AttemptFeature.cs, делаю снимок в .pm.
- 14:02 — прочитаны AttemptFeature.cs (тики позы остановки 1679-1800, поля, интерфейсы
  IAttemptHost/IAttemptActions, явные реализации), MainWindow.cs (поле stopPoseIntervals 1048),
  MainWindow.Play.cs (IAttemptHost.StopPoseIntervals), MainWindow.PlayGate.cs (пересылки),
  StopPoseTracker/StopPoseDemo/StopPoseSearch, тесты. Снимок AttemptFeature.cs в .pm.
  Замечание: готовых кадров для UpdateStopPoseTick в AttemptFeatureTests нет (метод там
  не покрывается, комментарий строк 8-21) — кадры возьму из StopPoseDemo.Pose() (публичный,
  Core.Canonical) и пустого кадра; это отступление от буквы брифа, опишу в отчёте.
- 14:05 — написан tools/player_trial/Attempt/StopPoseWatcher.cs (StopPoseTick + StopPoseWatcher,
  концы строк CRLF проверены node-скриптом).
- 14:10 — правки AttemptFeature.cs: IAttemptHost без StopPoseIntervals; IAttemptActions +
  2 члена (StopPoseIntervals get, SetStopPoseIntervals); поля stopPoseWallSec/stopPoseLastTickUtc
  ушли в наблюдатель; добавлены поля stopPose и stopPoseFrames; конструктор создаёт наблюдатель;
  UpdateStopPoseTick собирает кадры в переиспользуемый массив и зовёт stopPose.Update;
  FireStopPose читает stopPose.HoldStartTrackSec(playerIndex); ResetStopPoseTrackers →
  stopPose.Reset(); RecomputeStopPoseIntervals → stopPose.RecomputeIntervals;
  InReferenceStopPose — пересылка; явные и внутренние члены IAttemptActions для окна.
- 14:12 — окно: MainWindow.cs поле stopPoseIntervals удалено; MainWindow.Play.cs явная
  реализация IAttemptHost.StopPoseIntervals удалена; MainWindow.PlayGate.cs — свойство-пересылка
  stopPoseIntervals → attemptFeature.StopPoseIntervals/SetStopPoseIntervals.
- 14:14 — тесты: AttemptFeatureTests.cs (заглушка хоста без StopPoseIntervals, факт 4 читает
  интервалы через (IAttemptActions)feature); в 4 заглушки IAttemptActions (Media, Profiles,
  RecordCard, Views) добавлены 2 пустых члена; новый tests/DanceLab.View.Tests/StopPoseWatcherTests.cs
  (7 фактов, без STA). Концы строк всех правленых файлов — CRLF.
- 14:16 — собираю решение: 0 ошибок, 0 предупреждений (5,2 с).
- 14:18 — сверка тел скриптом .pm/check-bodies.cjs (все расхождения — из списка замен проекта,
  детали в Итоге); поиск остаточных ссылок stopPoseWallSec/stopPoseLastTickUtc/StopPoseIntervalsValue —
  0 вхождений; stopPoseIntervals остался только в PlayGate-пересылке и регрессиях.
- 14:20 — тесты решения одним вызовом: View.Tests 596 прошло / 0 упало, Core.Tests 508 / 0
  (2 пропуск — fixtures), Capture.Tests 57 / 0, Voice.Tests 9 / 0 (1 пропуск). Известный
  неустойчивый GhostCanvasRootTests.Anchor_FirstUserFrame_ThenRootFollowsMovement — прошёл с
  первого раза, повтора не потребовалось. Точечный прогон StopPoseWatcherTests+AttemptFeatureTests:
  30 / 0 (из них 7 новых фактов наблюдателя).

## Итог

### Состав StopPoseWatcher (tools/player_trial/Attempt/StopPoseWatcher.cs)

Новый файл, пространство имён PlayerTrial, 158 строк (102 строки кода без комментариев и
пустых). Члены: `StopPoseTick` — readonly-структура (Active, Fired, PlayerIndex, Holding,
LeaderHeldSec); `StopPoseWatcher` — `Intervals` (свойство, владелец интервалов), `Reset()`,
`SetIntervals(...)`, `RecomputeIntervals(track, speedFactor)`, `InReferenceStopPose(t)`,
`HoldStartTrackSec(player)`, `Update(nowUtc, t, running, demo, players, lastFrames)`.
Поля часов реального времени (`wallSec`, `lastTickUtc`) переехали из фичи сюда. Без WPF,
без видов и окна; Update возвращает результат тика значением. Тело Update — перенос
UpdateStopPoseTick слово в слово с заменами по проекту задачи (проверено скриптом ниже).

### Что осталось во фиче (Features/AttemptFeature.cs)

`UpdateStopPoseTick(t)` — сбор кадров в переиспользуемый массив `stopPoseFrames`
(CanonicalFrame?[stopPoseTrackers.Length], создаётся в конструкторе) и разбор результата:
`!Active` → `ResetStopPoseTrackers()` + возврат; `Fired` → `FireStopPose(tick.PlayerIndex)` +
возврат; иначе один вызов `game.SetStopPoseHold(tick.Holding, tick.Holding ?
GameChrome.StopPoseSecondsLeft(tick.LeaderHeldSec, stopPoseParams.HoldSec) : 0)`.
`FireStopPose` — тело слово в слово, чтение начала позы через `stopPose.HoldStartTrackSec(playerIndex)`
(15 из 17 строк совпадают). `ResetStopPoseTrackers` — `stopPose.Reset()` + `game.SetStopPoseHold(false, 0)`
в прежнем порядке. `RecomputeStopPoseIntervals` — `stopPose.RecomputeIntervals(track, speedFactor)`.
`InReferenceStopPose` — пересылка на наблюдателя (метод сохранён, зовут тесты). Новое поле
`stopPose` создаётся в конструкторе из уже переданных stopPoseTrackers и stopPoseParams —
новых параметров конструктора нет. Файл: 1998 строк всего, 1361 строка кода без комментариев
и пустых (было 2026 / 1395).

### Изменения IAttemptHost и IAttemptActions

- IAttemptHost: удалён `StopPoseIntervals { get; set; }` и его пересылка в фиче
  (свойство stopPoseIntervals у фичи убрано).
- IAttemptActions: добавлены `StopPoseIntervals { get; }` и `SetStopPoseIntervals(...)` с
  XML-комментариями (зовёт окно — пересылка для Regression/UiRegression.cs и Regression/DuoRegression.cs);
  явные реализации с телами `=> stopPose.Intervals;` и `=> stopPose.SetIntervals(intervals);`,
  плюс внутренние члены фичи `StopPoseIntervals`/`SetStopPoseIntervals` (по образцу внутреннего
  Paused) — через них идёт пересылка окна (см. отступление 3).

### Изменения окна

- MainWindow.cs: удалено поле stopPoseIntervals (строка 1048).
- MainWindow.Play.cs: удалена явная реализация `IAttemptHost.StopPoseIntervals`.
- MainWindow.PlayGate.cs: добавлено свойство-пересылка `stopPoseIntervals`
  (`get => attemptFeature.StopPoseIntervals; set => attemptFeature.SetStopPoseIntervals(value);`)
  — Regression/UiRegression.cs и Regression/DuoRegression.cs не менялись (0 правок в них).
  Пересылки UpdateStopPoseTick, ResetStopPoseTrackers, RecomputeStopPoseIntervals не менялись.

### Тесты

- Новый tests/DanceLab.View.Tests/StopPoseWatcherTests.cs (243 строки, 178 кода, без окна и
  без STA), 7 фактов: (1) running=false — сброс и Active=false; (2) поза ниже порога — Active,
  не Fired, часы копятся с клампом шага 0,1 с (тик с шагом 10 минут дал +0,1 с, не +600);
  (3) поза дольше порога — Fired ровно одним тиком и индекс игрока (соло 0, вдвоём 1);
  (4) вдвоём лидер — игрок с наибольшим удержанием; (5) внутри интервала эталона — сброс и
  Active=false, после интервала удержание с нуля; (6) RecomputeIntervals без трека — пусто,
  SetIntervals подставляет; (7) демо-кадр подменяет кадры игроков (контроль без демо).
- AttemptFeatureTests.cs: заглушка StubAttemptHost потеряла StopPoseIntervals (поле и свойство);
  факт 4 StopPoseIntervals_EmptyWithoutTrack_InReferenceByWindow переведён на фичу — читает и
  подставляет через `(IAttemptActions)feature`. Остальные факты (ResetStopPoseTrackers,
  FireStopPose_CallsMediaPosForDiag и другие) зелёные без изменения смысла.
- В 4 заглушки IAttemptActions добавлены 2 пустых члена: MediaFeatureTests.cs, ProfilesFeatureTests.cs,
  RecordCardFeatureTests.cs, ViewsFeatureTests.cs.

### Числа сверки строк (скрипт .pm/check-bodies.cjs, снимок .pm/AttemptFeature.cs.bak)

Старые тела 5 методов: 105 строк; совпадают слово в слово (или после переименования владельца
stopPoseIntervals→Intervals, stopPoseTrackers→trackers) 56; все остальные строки — только
замены из списка проекта задачи:
- UpdateStopPoseTick (61) → StopPoseWatcher.Update (42): совпадает 23, удалено 38, добавлено 19 —
  подпись с параметрами (nowUtc/running/demo/players/lastFrames), часы на переименованных полях,
  проверка `if (!running)`, `Reset()` + `return default`, единый цикл по игрокам до
  `trackers.Length && i < players` с кадром `demo ?? lastFrames[i]` (ветки duo/solo объединены),
  Fired → возврат результата, лидер до players, индикатор → возврат StopPoseTick. Комментарии
  S107 про лидера и XML-документация перенесены (часть про показ — во фичу).
- FireStopPose (17 → 16): совпадает 15; заменена только пара «var tracker… / HoldStartTrackSec»
  на чтение stopPose.HoldStartTrackSec(playerIndex).
- ResetStopPoseTrackers (9 → 6): совпадает 5; цикл → stopPose.Reset() (скрипт отдельно показал
  тело наблюдателя Reset: 4 совпадения, удалены только вызов game.SetStopPoseHold — остался
  во фиче — и переименование поля).
- RecomputeStopPoseIntervals (6 → 4): совпадает 3; тело → stopPose.RecomputeIntervals. В
  наблюдателе RecomputeIntervals: 4 совпадения, 2 замены — подпись и stopPoseIntervals→Intervals.
- InReferenceStopPose: наблюдатель 12 → 12, совпадает 10 (только stopPoseIntervals→Intervals);
  во фиче метод сохранён одной строкой-пересылкой.
Порядок вызовов вида и журнала в UpdateStopPoseTick, FireStopPose, ResetStopPoseTrackers —
тот же (тесты AttemptFeatureTests с записью вызовов вида зелёные).

### Сборка и тесты

- `dotnet build C:/work/dancelab-wt/size3/DanceLab.sln -p:NuitrackNet=...`: 0 ошибок, 0
  предупреждений.
- `dotnet test C:/work/dancelab-wt/size3/DanceLab.sln -p:NuitrackNet=...` одним вызовом:
  DanceLab.View.Tests 596 прошло / 0 упало; DanceLab.Core.Tests 508 / 0 (2 пропуска —
  fixture-тесты, SKIP по отсутствии fixtures); DanceLab.Capture.Tests 57 / 0;
  DanceLab.Voice.Tests 9 / 0 (1 пропуск). Итого 1070 прошло, 0 упало. Точечный прогон
  StopPoseWatcherTests + AttemptFeatureTests: 30 / 0.

### Отступления от проекта задачи

1. StopPoseTick: в проекте — readonly-структура с полями без модификатора; C# запрещает
   изменяемые поля в readonly-структуре (CS8340), поля объявлены `public readonly` и
   назначаются конструктором (инициализатор объекта недоступен); вызовы — позиционно
   с именованными аргументами.
2. Готовых кадров для UpdateStopPoseTick в AttemptFeatureTests нет (метод там не покрывается,
   комментарий строк 8-21 файла; есть только FireStopPose_CallsMediaPosForDiag). Кадры взяты
   из публичного StopPoseDemo.Pose() (Core.Canonical; условие позы проверено StopPoseTests
   ядра) и пустого кадра без валидных костей; больших построений дублировать не пришлось,
   отдельный помощник в AttemptFeatureTests не потребовался.
3. «MainWindow.Play.cs: добавить явные реализации двух новых членов IAttemptActions» —
   не выполнимо буквально: MainWindow не реализует IAttemptActions (только IAttemptHost и
   IGameChecks), добавление интерфейса потребовало бы реализации всех 17 членов. Доступ окна
   сделан через внутренние члены фичи StopPoseIntervals/SetStopPoseIntervals — ровно как в
   тексте PlayGate-пересылки задачи (`attemptFeature.StopPoseIntervals`); явные реализации
   IAttemptActions с телами из задачи лежат во фиче.
4. Соло-срабатывание: сегодня после FireStopPose(0) тело падало дальше к индикатору и звало
   game.SetStopPoseHold(false, 0) второй раз (после сброса в FireStopPose состояние трекера
   None). По проекту тик возвращается сразу при Fired — повторный вызов исчез; видимое
   состояние то же (оба вызова ставят (false, 0)); в паре ветка duo и так возвращалась сразу.
5. При неактивном тике трекеры сбрасываются дважды (внутри наблюдателя и в
   ResetStopPoseTrackers фичи) — Reset идемпотентен, видимых вызовов не добавляет
   (SetStopPoseHold(false, 0) — один, как сегодня); продиктовано текстом задачи.

Концы строк CRLF во всех новых и правленых файлах проверены node-скриптом: 0 «голых» LF.

## Итог

(заполняется в конце)
