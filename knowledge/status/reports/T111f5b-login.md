# T111f5b — вынос фичи: вход

## Ход работы

- 01:42 — задача начата. Прочитан бриф целиком. Создан отчётный файл. Читал спеку
  `specs/player/trial-architecture.md`: раздел «Фичи (`tools/player_trial/Features/`)» целиком
  с «Шаблоном выноса фичи», принципы 1, 2, 4, 5, 7, 11; инвентаризацию
  `knowledge/status/reports/arch-facts-areas.md`.
- 01:45–04:00 — анализ (скрипт в temp, потерян при перезагрузке, результаты сохранены в отчёте):
  - извлечены все методы трёх файлов области и их ссылки на поля окна; список внешних вызывающих;
  - область по инвентаризации шире трёх файлов: в `MainWindow.Duo.cs` лежат и методы области
    play (попытка вдвоём: StartDuoAttempt, UpdateLiveDuo, UpdateDuoLayout, UpdateZones,
    UpdateZoneSide, PlayerBySide, DuoAttemptOn, DemoFrameOnFloor, FindPlayerByBody, OtherPlayer —
    10 методов, их тела зовут private-члены чужих файлов Play/Media/Solver/Capture — перенос
    невозможен без правки чужих файлов) и 4 метода, чьи тела используют private-вложенные типы
    окна (PlayerRun — private sealed class в MainWindow.cs, DuoDemoMatchKind — private enum):
    DemoDuoMatch, EnterDuo, DuoHeaderText, FillDemoPlayer.
- 04:21 — возобновление после перезагрузки. Скрипты переношу в `.pm` копии (указание ПМ).
  Проверено: `playerPicker` в копии отсутствует (grep по tools/player_trial — 0 вхождений),
  пункт про playerPicker неприменим к состоянию копии.
- 04:24 — зафиксирован список переноса полей (см. «Итог»).
- 04:30–04:35 — написан и выполнен генератор `.pm/login_move.cjs`: создан
  `Features/LoginFeature.cs`, переписаны три файла области, из MainWindow.cs удалены 23 строки
  полей области, к строке класса `PreGameChrome.Login.cs` дописан `ILoginView`, к строке класса
  `MainWindow.Login.cs` — `ILoginHost`. Ловушка генератора: fileTop обрезал открывающую скобку
  класса — вставлена, сборка продолжилась.
- 04:36 — проверка сохранности строк: первый прогон по источникам из ОСНОВНОЙ папки дал ложные
  расхождения — основная папка ушла вперёд копии (там уже есть playerPicker, ApplyKnownBuilds).
  Источники взяты из HEAD самой копии (read-only `git show`, состояние репо не менялось) →
  `.pm/originals/`. Чекер `.pm/check_lines.cjs` переведён на глобальные счётчики строк.
- 04:37 — первая сборка: 31 ошибка → `lastRitualState` зовут Startup.cs (5 мест), Journal.cs (1),
  CaptureRegression.cs (2), PreGameRegression.cs (18) — поле возвращено в MainWindow.cs, фича
  читает/пишет через ILoginHost.LastRitualState; добавлены Stage в интерфейс и аксессор
  DuoRitualMeasures (его читает оставшийся в окне EnterDuo через свойство-пересылку).
- 04:38 — сборка решения 0 ошибок / 0 предупреждений.
- 04:39–04:41 — тесты `tests/DanceLab.View.Tests/LoginFeatureTests.cs`: 16 фактов; прогон
  поймал три дефекта теста (Suggest/Confirm требуют непустой профиль в заглушке; WPF-элементы
  заглушек требуют STA — тела обёрнуты в StaRunner, как в GestureControllerJournalTests).
  Промежуточная тонкость: прямой сброс тестового csproj собрал AnyCPU (bin/Debug), у решения
  x64 (bin/x64/Debug) — после пересборки решения тесты фичи попали в прогон.
- 04:41 — финал: нормализация CRLF в правленых файлах; сборка 0/0; тесты решения одним вызовом
  — все зелёные (числа в «Итоге»).

## Итог

**Перенесено в `tools/player_trial/Features/LoginFeature.cs` (новый, 1181 строка).**
Методы области — 34 штуки, 871 непустая строка, слово в слово: Login.cs — 9 (ShowPreGame,
ApplyStage, ShowLogin, ResetDuoLogin, UpdateRitual, DuoLoginEngaged, UpdateLoginMode,
ApplyLoginPeople, SwitchLoginMode); Ritual.cs — 6 (StepRitual, StepRitualDuo,
UpdateDuoLoginPanel, DuoSlotButtonsFor, DuoPlaceKindFor, RitualRootPosition); Duo.cs — 19
(ApplyDuoAnswer, StepDuoHead, DuoLineText, SlotUserFrame, CollectBodySpots, EnterSolo,
AcceptDuoSlot, OpenDuoSlotProfiles, OpenDuoSlotNewProfile, SetPlayersCount, StartDuoDemo,
AttemptBodySpots, SetDuoDemoRightBody, DuoDemoProfiles, EnterAs, FinishRemeasure, ProfileLegM,
LoginMeasures, LegsMissing).

**Проверка сохранности строк** (`.pm/check_lines.cjs`, источник — HEAD копии): все 871 непустая
строка перенесённых методов есть в файле фичи ровно по одному разу — 0 расхождений по 574
уникальным строкам; 30 строк-подписей расширены `private`→`internal` (нужно пересылкам и
тестам; тела не тронуты); избыток `        {` ×2 и `        }` ×1 — новый конструктор фичи и
инициализатор поля lastDuoViews, не из перенесённого кода. Оставшиеся в окне блоки (14 методов,
478 непустых строк) не тронуты — 0 расхождений.

**Поля.** В фичу переехали 11 объявлений (используются только методами области): leaderAbsentSec,
ritualDoneT, duoRitualMeasures, duoHead, lastDuoViews, lastDuoPoses, lastDuoFloor,
duoLeaderAbsentSec и константы GreetHoldSec, RitualRestartSec, RitualRestartHint; из MainWindow.cs
удалено 23 строки (объявления + их doc-комментарии), на месте следов не оставлено — поля другими
областями не использовались. `lastRitualState` остался в окне (его зовут Startup/Journal/
Regression) — фича читает/пишет через `ILoginHost.LastRitualState`.

**Поверхности (обе объявлены в файле фичи; окно реализует ILoginHost явной реализацией
интерфейса в MainWindow.Login.cs).**
- `ILoginView` — 19 членов, все уже public в PreGameChrome (доступность не менялась; файл вида —
  только строка класса): Root, RefreshBandFrame, SetRitualScene, SetRitual, Show, SetSensor,
  SetLoginDuoCreateMode, SetDuoConfirmOffer, SetLoginDuo, SetDuoJoinOffer, CurrentScreen,
  LoginDuoMode, SetRitualSceneDuo, SetRitualDuo, SetProfiles, SetDuoHeader, SetPlayersSwitch,
  OpenNewProfileScreen, ProfileReturnScreen. Вызовов перенесённого кода: SetDuoConfirmOffer 5,
  Show 4, SetDuoJoinOffer 4, SetPlayersSwitch 3, SetLoginDuo 3, LoginDuoMode 3, SetRitualScene 2,
  SetRitual 2, SetLoginDuoCreateMode 2, SetDuoHeader 2, CurrentScreen 2, SetSensor 1,
  SetRitualSceneDuo 1, SetRitualDuo 1, Root 1, RefreshBandFrame 1, ProfileReturnScreen 1,
  OpenNewProfileScreen 1.
- `ILoginHost` — 40 свойств общего состояния окна (Stage, LastRitualState, Session, UiMode, Opts,
  Profiles get/set, Track, Duo get/set, PlayersCount get/set, LoginSlots get/set, Ritual, RitualT,
  LeaderT, RitualFinished, RitualFrozen, RitualLastTickUtc, RitualMatch, RitualMeasures,
  RitualDemo, RitualDemoStand, RemeasureProfileId get/set, FloorYm, RitualFacingRad,
  RitualRootPos, DuoRitual, DuoRitualState, DuoRitualMatch, DuoRitualFinished, DuoSlotProfiles,
  DuoSoloAsked, DuoSlotChoosing get/set, DuoSlotCreating get/set, DuoConfirmDeclined get/set,
  DuoLoginDemo, DuoDemoRightBodyId get/set, SaySink, LoginDemoPeople, PlayRoot, RitualLeader,
  DuoDemoLeftId, DuoDemoRightId) и 9 методов-членов окна (DemoDuoMatch, EnterDuo, DuoHeaderText,
  FillDemoPlayer, OpenProfiles, ApplyProfiles, OpenSceneCheckAfterLogin,
  CalibrateSceneFromRitual, NearestUserId). Журнал передан конструктору напрямую (`SessionJournal?`).
  Оговорка: «private → internal» для членов окна не потребовалось — вместо расширения доступа
  окно реализует ILoginHost явной реализацией в моём файле (OpenProfiles/ApplyProfiles/
  OpenSceneCheckAfterLogin/CalibrateSceneFromRitual — private в файлах других областей
  Profiles/SceneCheck, NearestUserId — private static в Capture.cs; их файлы не мои).

**Создание:** в MainWindow.Login.cs `private LoginFeature login => _login ??= new LoginFeature(this, preGame, journal);` + поле `_login`; конструктор окна не правился.

**Пересылки (25 + 1 свойство).** Login.cs (8): ShowPreGame, ApplyStage, ShowLogin, ResetDuoLogin,
UpdateRitual, DuoLoginEngaged, UpdateLoginMode, SwitchLoginMode. Ritual.cs (3): StepRitual,
StepRitualDuo, UpdateDuoLoginPanel. Duo.cs (15): ApplyDuoAnswer, StepDuoHead, CollectBodySpots
(static → LoginFeature.CollectBodySpots), EnterSolo, AcceptDuoSlot, OpenDuoSlotProfiles,
OpenDuoSlotNewProfile, SetPlayersCount, StartDuoDemo, SetDuoDemoRightBody, DuoDemoProfiles
(static), EnterAs, ProfileLegM, LoginMeasures, AttemptBodySpots; плюс свойство-пересылка
`duoRitualMeasures` (его читают оставшиеся в окне EnterDuo/EnterSolo). Внешние вызывающие:
ShowLogin 21, StepRitual 12, StepRitualDuo 10, ShowPreGame 13, SwitchLoginMode 6, StartDuoDemo 4,
SetDuoDemoRightBody 5, UpdateDuoLoginPanel 4, DuoLoginEngaged 2, EnterAs 1, ApplyDuoAnswer 1,
StepDuoHead 1, CollectBodySpots 1, SetPlayersCount 1, ProfileLegM 1, LoginMeasures 2,
DuoDemoProfiles 1, ApplyStage 1, UpdateLoginMode 1, UpdateRitual 3 + проверки Regression/Shots.

**Имущество входа (пункт 6):** регистраций действий таблицы и мостов в файлах области нет (0).
В MainWindow.Input.cs регистраций с вызовами методов области входа тоже нет (0):
RegisterFlowActions содержит только LegacyHeadYes/LegacyHeadNo/LegacyTutorialShake/LegacyShake/
LegacyCameraRowBack/LegacyCloseProfiles/LegacyCancelEditor/HeaderBack и строки «нет» экранов —
переносить нечего, список пуст.

**Осталось в файлах области окна (не перенесено, с причиной):**
- 10 методов области play (другая фича T111f5c, тела зовут private-члены чужих файлов):
  PlayerBySide, DuoAttemptOn, DemoFrameOnFloor, FindPlayerByBody, OtherPlayer, StartDuoAttempt,
  UpdateLiveDuo, UpdateDuoLayout, UpdateZones, UpdateZoneSide;
- 4 метода, чьи тела используют private-вложенные типы MainWindow (PlayerRun — private sealed
  class, DuoDemoMatchKind — private enum; интерфейс на них ссылаться не может, а править
  строки не-полей в MainWindow.cs нельзя): DemoDuoMatch, EnterDuo, DuoHeaderText, FillDemoPlayer
  — фича зовёт их через ILoginHost; из них EnterDuo, в свою очередь, зовёт пересылки
  ResetDuoLogin/ShowPreGame/EnterAs.

**Тесты** `tests/DanceLab.View.Tests/LoginFeatureTests.cs` — 16 фактов с записывающими
заглушками StubView/StubHost (тела в StaRunner, как в GestureControllerJournalTests):
DuoLoginEngaged ×2, ApplyLoginPeople ×4, DuoSlotButtonsFor, DuoPlaceKindFor, DuoLineText ×2,
ApplyDuoAnswer ×2 (кивок при двух закреплениях → EnterDuo; покачивание при предложении →
выбор профиля для места), AcceptDuoSlot, EnterSolo без профиля (Menu, Stage.PreGame),
SwitchLoginMode, ResetDuoLogin. Без окна не проверяются (сессия сенсора, часы реального времени,
WPF-показ): UpdateRitual, StepRitual, StepRitualDuo, ApplyStage (косвенно пройден в EnterSolo),
CalibrateSceneFromRitual/OpenSceneCheckAfterLogin/ApplyProfiles/OpenProfiles/NearestUserId
(заглушки), EnterDuo/DuoHeaderText/FillDemoPlayer/DemoDuoMatch (остались в окне).

**Прогон:**
- сборка решения: 0 ошибок, 0 предупреждений;
- `dotnet test DanceLab.sln --no-build` одним вызовом: Core 476 пройдено (2 пропущено —
  владелец-фикстуры, были до задачи), Capture 55, View 375 пройдено / 0 не пройдено (включая
  16 новых), Voice 9 пройдено / 1 пропущено (пропуск был до задачи). Регрессии с окном не
  запускались (запрещено брифом).

**Не подтвердил / отклонения:**
- пункт про `playerPicker`: в копии на её коммите таких вызовов нет (grep 0) — не подтвердил,
  к состоянию копии неприменим;
- бриф «все методы файла Duo.cs переезжают»: буквальный перенос невозможен без правки чужих
  файлов (private StepUserBody/ApplyVideoLayout/CoverageOk/NearestUserId в Play/Media/Solver/
  Capture) — разделено по инвентаризации: область входа переехала (34 метода), область play
  (10 методов) осталась нетронутой для T111f5c, 4 метода с private-вложенными типами остались
  в окне за ILoginHost;
- `lastRitualState` в фичу не переехал (внешние ссылки) — решение по букве пункта 2: поле,
  к которому обращаются методы разных областей, остаётся в окне;
- FinishRemeasure/ProfileLegM/LoginMeasures (инвентаризация зовёт их областью profiles)
  переехали в фичу: физически лежат в файлах моей задачи, у ProfilesFeature своего файла с ними
  нет; ProfileLegM/LoginMeasures оставили пересылки для Play.cs/Profiles.cs;
- источники проверки строк: основная папка ушла вперёд копии, сверка велась с HEAD копии;
- концы строк переписанных файлов приведены к CRLF (репо-конвенция).

## Правка после перебазирования

- 04:46 — копия перебазирована на основную ветку (выбор игрока T131b1, выносы Profiles/Media/Card);
  git не трогал. Правки по пунктам сообщения:
1. ResetDuoLogin (Features/LoginFeature.cs:284): после duoSlotProfiles[1] = null; добавлено
   host.ApplyKnownBuilds(); // места сброшены — сложения снова по текущему профилю или правило входа (S131, T131b1).
   В ILoginHost добавлен void ApplyKnownBuilds(); (LoginFeature.cs:117); явная реализация
   void ILoginHost.ApplyKnownBuilds() => ApplyKnownBuilds(); — MainWindow.Login.cs:92. Уточнение
   к сообщению: метод окна ApplyKnownBuilds живёт в MainWindow.Capture.cs:145 (private), в
   MainWindow.Profiles.cs:50 — только явная реализация IProfilesHost; звал напрямую из своей части.
2. Соло-ритуал (StepRitual, Features/LoginFeature.cs:458-459): две строки с NearestUserId заменены
   на var userId = host.PlayerId; // игрока ведёт пикер (S131, T131b1), не «ближайший к сенсору»
   и if (userId != null && s.TryGetUser(userId.Value, out var live, out _)) — слово в слово по
   сообщению. NearestUserId выведен из фичи целиком: член из ILoginHost удалён, явная реализация
   заменена на int? ILoginHost.PlayerId => playerPicker.PlayerId; (MainWindow.Login.cs:93),
   приватная обёртка в фиче удалена; в окне метод остался (его зовёт MainWindow.Input.cs:402).
3. Тесты: в заглушку StubHost добавлены int? PlayerId и ApplyKnownBuilds (пишет в Calls),
   убран NearestUserId; два новых факта: ResetDuoLogin_RecalculatesKnownBuilds (ровно один вызов
   ApplyKnownBuilds) и HostSurface_PlayerIdInsteadOfNearestUserId (члена NearestUserId на
   поверхности нет, PlayerId есть). Живую ветку ритуала без окна не проверить (PlayerSession
   собирается только от сенсора/реплея) — поведенчески накрывается прогоном pregame.
4. Иные расхождения с основной веткой после перебазирования: сборка с правками 1-2 прошла сразу,
   других мест не нашлось — 0 дополнительных строк правок.

Проверка: сборка решения 0 ошибок / 0 предупреждений; dotnet test DanceLab.sln --no-build одним
вызовом: Core 491 пройдено (2 пропущено — владельческие фикстуры), Capture 55, View 425 / 0
не пройдено (включая 18 фактов фичи входа), Voice 9 (1 пропущено — старый пропуск). Окно и
регрессии не запускались.

## Правка по замечанию критика партии 3

- 05:54 — копия перебазирована ПМ (добавились выносы карточки записи, ракурсов, 3D сцены, хода
  танца); git не трогал. Правка: `SetProfiles` из `ILoginView` удалён (Features/LoginFeature.cs,
  строка интерфейса после SetRitualDuo, ~строка 143) — перенесённый код фичи его не зовёт (0
  вызовов в файле фичи); его зовут окно: MainWindow.Duo.cs:525 и MainWindow.Startup.cs:110 —
  вызовы не менялись. Вид: PreGameChrome.SetProfiles (MainWindow.Profiles-файл хрома
  PreGameChrome.Profiles.cs:31) был обычным public-методом (не явной реализацией) — остался без
  изменений. Из заглушки теста StubView метод SetProfiles тоже удалён (тест его не читал).

Таблица «член ILoginView — число вызовов из фичи» (grep `preGame.<член>` по
Features/LoginFeature.cs после правки): SetDuoConfirmOffer 5, Show 4, SetDuoJoinOffer 4,
SetLoginDuo 3, LoginDuoMode 3, SetPlayersSwitch 3, SetRitualScene 2, SetRitual 2,
SetLoginDuoCreateMode 2, CurrentScreen 2, SetDuoHeader 2, Root 1, RefreshBandFrame 1, SetSensor 1,
SetRitualSceneDuo 1, SetRitualDuo 1, OpenNewProfileScreen 1, ProfileReturnScreen 1 — все 18
оставшихся членов используются; убран только SetProfiles (был 0).

Проверка: сборка решения 0 ошибок / 0 предупреждений; dotnet test DanceLab.sln --no-build одним
вызовом: Core 491 (2 пропущено — владельческие), Capture 57, View 477 / 0 не пройдено (18 фактов
фичи входа в числе), Voice 9 (1 пропущено — старое). Окно и регрессии не запускались.

Замечание по нестабильности: в промежуточном прогоне этой правки (test7) один раз упал чужой
тест DanceLab.View.Tests.GhostCanvasRootTests.Anchor_FirstUserFrame_ThenRootFollowsMovement
(GhostCanvasRootTests.cs:173, зона scene3d после перебазирования, не моя область). Повторные
прогоны — изолированно на базовом состоянии (5/5), полный прогон на базовом состоянии (477/0) и
финальный полный прогон с правкой (477/0) — зелёные: разовое стечение, тест чувствителен ко
времени/порядку; к правке SetProfiles отношения не имеет.
