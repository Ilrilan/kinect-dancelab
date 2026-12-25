# T111f8du2: окно «вдвоём», шаг 2: раскладка и зоны (DuoLayoutView, DuoZoneRenderer)

Дата: 25.12.2026
Исполнитель: implementer (GLM-5.3-Flash)
Копия: C:/work/dancelab-wt/du2-layout (ветка du2-layout)
Исходный файл: tools/player_trial/MainWindow.Duo.cs (322 строки кода)

## Таблица сущностей (по facts-window-members.md, раздел C3, и коду файла)

| Сущность | Обязанность | Члены (строки файла) | LOC | Зависит от | Новый путь и тип |
|---|---|---|---|---|---|
| UpdateDuoLayout | перекладка панелей игры вдвоём: перенос панелей между views и duoCenter, видимость видов и панелей, делители зон | Duo.cs:84-166 | 52 | DuoAttemptOn, uiMode, videoOk, videoPanel, ghostPanel, secondViewPanel, duoCenter, views, duoViews, hudPlate, duoDividerLayer, duoLeftDivider, duoRightDivider, game.SetDuoScreen/SetZoneScore, ApplyVideoLayout, zoneGhostLeft/Right.SetUser | tools/player_trial/DuoLayoutView.cs, internal sealed class DuoLayoutView, метод Update() |
| UpdateZones | тик зон: сброс или эталон и масштаб центра в обе зоны | Duo.cs:168-201 | 21 | DuoAttemptOn, track, zoneGhostLeft/Right, ghost.ScalePxPerM/FloorScreenY, ghostLen | tools/player_trial/Features/DuoZoneRenderer.cs, internal sealed class DuoZoneRenderer, метод Update(double t) |
| UpdateZoneSide | тик одной зоны: статичный вид от корня эталона, призрак игрока, подсказка «игрока не видно», строка «имя NN%» | Duo.cs:203-270 | 45 | zoneGhost, mainArea, ghost, PlayerBySide, CoverageOk, game.SetZoneLost/SetZoneScore, DuoLostHintSec | тот же файл, закрытый метод UpdateZoneSide |
| EnterDuo, DuoHeaderText, FillDemoPlayer, DemoDuoMatch | пункт C1 (вход вдвоём) | Duo.cs:272-404 | около 90 | login, profiles, duoPlayers, duoSlotProfiles, preGame | остаётся в исходном файле (следующий шаг цепочки) |
| переходники и поля окна (duoRitualMeasures, обёртки 42-53, duoAttempt и др.) | поверхность окна | Duo.cs:38-82, 407-457 | около 90 | разные | остаётся в исходном файле |

Остаётся в исходном файле: C1 (вход вдвоём: EnterDuo, DuoHeaderText, FillDemoPlayer,
DemoDuoMatch), обёртки фичи входа, переходники DuoAttemptRunner, поля окна, ленивые
экземпляры и переходники UpdateDuoLayout/UpdateZones к новым типам.

## Состав параметров новых типов (сверка по коду)

- DuoLayoutView: панели Grid videoPanel, ghostPanel, secondViewPanel, duoCenter, views,
  duoViews; Border hudPlate; Canvas duoDividerLayer; Rectangle duoLeftDivider, duoRightDivider;
  делегаты Func<bool> duoAttemptOn, Func<UiMode> uiMode, Func<bool> videoOk,
  Action<bool> setDuoScreen, Action applyVideoLayout; добавлены против эскиза брифа по коду:
  Action<int, string, bool, double> setZoneScore (два вызова game.SetZoneScore в ветке
  соло, Duo.cs:152-153), Action clearZoneGhostLeft, clearZoneGhostRight
  (zoneGhostLeft/Right.SetUser(null, null), Duo.cs:154-155).
- DuoZoneRenderer: GhostCanvas zoneGhostLeft, zoneGhostRight, ghost; Grid mainArea;
  Func<GhostLengths> ghostLen; Func<CanonicalTrack?> track; Func<bool> duoAttemptOn;
  Func<PlayerSide, PlayerRun> playerBySide (DuoAttemptRunner.PlayerBySide);
  Func<TrialComparison, bool> coverageOk (Solver.CoverageOk); Action<int, bool> setZoneLost,
  Action<int, string, bool, double> setZoneScore; double duoLostHintSec (const 1.0).
  Уточнение против брифа: в IAttemptView членов SetZoneLost/SetZoneScore нет (проверено
  tools/player_trial/Attempt/IAttemptView.cs), GameChrome не может получить новый интерфейс
  без правки чужого файла, поэтому операции игрового экрана идут двумя делегатами.

## Ход работы

- [x] Прочитан исходный файл, составлена таблица сущностей
- [x] Вынесен DuoLayoutView (tools/player_trial/DuoLayoutView.cs, тело UpdateDuoLayout слово в слово)
- [x] Вынесен DuoZoneRenderer (tools/player_trial/Features/DuoZoneRenderer.cs, тела UpdateZones и
  UpdateZoneSide слово в слово; UpdateZoneSide был закрытым, зовут только внутри перенесённого кода,
  уехал без переходника)
- [x] Окно: ленивые duoLayout/duoZone и переходники UpdateDuoLayout, UpdateZones с прежними именами
- [x] Тесты DuoLayoutViewTests (4 факта), DuoZoneRendererTests (4 факта)
- [x] dead_fwd2 и замер размеров, полная проверка copy_check

## Зовущие UpdateDuoLayout и UpdateZones (проверено grep -w)

- UpdateDuoLayout: tools/player_trial/MainWindow.Startup.cs:802 (тик окна, ветка экранов до игры);
  упоминания в комментариях GameChrome.cs:228, Features/MediaFeature.cs:97.
- UpdateZones: tools/player_trial/MainWindow.Startup.cs:840 (тик окна, ветка трека).
- UpdateZoneSide: только внутри перенесённого кода (MainWindow.Duo.cs:199-200), уехал без переходника.

## dead_fwd2

- MainWindow.Duo.cs:71 FindPlayerByBody и :74 OtherPlayer: помечены unused; это не строки моего
  выноса: флаг существовал до задачи (зафиксирован в отчёте T111f8du1, оставлены по частному брифу
  шага 1 как поверхность окна, которую вынесет следующий шаг цепочки). Не тронуты.
- Features/LoginFeature.cs:122 EnterDuo: чужой и старый, файл задачи не трогается.

## Размеры (LOC счётчиком locfile.cjs)

| Файл | До | После |
|---|---|---|
| tools/player_trial/MainWindow.Duo.cs | 322 | 216 |
| tools/player_trial/DuoLayoutView.cs | нет | 118 |
| tools/player_trial/Features/DuoZoneRenderer.cs | нет | 106 |
| tests/DanceLab.View.Tests/DuoLayoutViewTests.cs | нет | 137 |
| tests/DanceLab.View.Tests/DuoZoneRendererTests.cs | нет | 134 |

Ответ на вопрос «необходимо ли?» для остатка 216 (выше 200): остаток ждёт следующий шаг цепочки
(вход вдвоём C1: EnterDuo, DuoHeaderText, FillDemoPlayer, DemoDuoMatch, обёртки входа, около 90 LOC),
после него файл придёт к норме; выносить C1 этим брифом запрещено, остальное: переходники и поля
окна, они часть окна.

## Проверка

Три прогона `bash /c/work/dancelab/.pm/copy_check.sh du2-layout du2` (первый: моя ошибка: 
в тесте рендерера не хватало using System.Windows.Controls и DanceLab.Core.Play; второй:
два факта упали на неверных ожиданиях моих же тестов; третий зелёный). Финал: сборка без
ошибок и предупреждений (build exit 0, test exit 0), четыре строки `Passed!`, отказов 0:

- `Passed!  - Failed: 0, Passed: 1088, Skipped: 2, Total: 1090 - DanceLab.Core.Tests.dll` (норма 1088)
- `Passed!  - Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests.dll` (норма 93)
- `Passed!  - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll` (норма 22)
- `Passed!  - Failed: 0, Passed: 2250, Skipped: 0, Total: 2250 - DanceLab.View.Tests.dll`
  (база до моих фактов была 2242, плюс 8 новых фактов; бриф ждал базу 2236, пишу как есть)

Финальные размеры (после правок тестов): MainWindow.Duo.cs 216, DuoLayoutView.cs 118,
DuoZoneRenderer.cs 106, DuoLayoutViewTests.cs 137, DuoZoneRendererTests.cs 137.

## Отчёт

### Сделано

- DuoLayoutView (tools/player_trial/DuoLayoutView.cs, 118 LOC, internal sealed): тело
  UpdateDuoLayout уехало слово в слово в метод Update(); параметры: панели Grid
  videoPanel, ghostPanel, secondViewPanel, duoCenter, views, duoViews; Border hudPlate;
  Canvas duoDividerLayer; Rectangle duoLeftDivider, duoRightDivider; делегаты Func<bool>
  duoAttemptOn, Func<UiMode> uiMode, Func<bool> videoOk, Action<bool> setDuoScreen,
  Action applyVideoLayout, Action<int, string, bool, double> setZoneScore, Action
  clearZoneGhostLeft, clearZoneGhostRight (последние три добавлены против эскиза брифа
  по коду: два вызова game.SetZoneScore и очистка zoneGhostLeft/Right в соло-ветке).
- DuoZoneRenderer (tools/player_trial/Features/DuoZoneRenderer.cs, 106 LOC, internal
  sealed): тела UpdateZones (метод Update(double t)) и UpdateZoneSide (закрытый, уехал
  без переходника: его звали только внутри перенесённого кода) слово в слово;
  параметры: GhostCanvas zoneGhostLeft, zoneGhostRight, ghost; Grid mainArea;
  Func<GhostLengths> ghostLen; Func<CanonicalTrack?> track; Func<bool> duoAttemptOn;
  Func<PlayerSide, PlayerRun> playerBySide; Func<TrialComparison, bool> coverageOk;
  Action<int, bool> setZoneLost; Action<int, string, bool, double> setZoneScore;
  double duoLostHintSec.
- MainWindow.Duo.cs 322 -> 216 LOC: ленивые duoLayout/duoZone (как duoAttempt шага 1)
  и переходники UpdateDuoLayout, UpdateZones с прежними именами и доступностью; зовущие
  не менялись: тик окна MainWindow.Startup.cs:802 (UpdateDuoLayout) и :840 (UpdateZones).
- Тесты: tests/DanceLab.View.Tests/DuoLayoutViewTests.cs (4 факта на STA через StaRunner:
  соло держит панели в views и сбрасывает зоны; вдвоём переносит панели в центральную
  колонку; вдвоём без видео прячет панель видео; возврат вдвоём -> соло возвращает
  панели и второй вид перед подложкой HUD), tests/DanceLab.View.Tests/DuoZoneRendererTests.cs
  (4 факта на записывающих делегатах вида и настоящих GhostCanvas: без попытки вдвоём;
  без трека; игрок без кадра дольше секунды даёт подсказку; игрок с кадром и оценкой
  подаёт «имя NN%» именем и процентом). Числа тестов: Core 1088, Capture 93, Voice 22,
  View 2242 -> 2250 (плюс 8 фактов).
- Таблица размеров, dead_fwd2 и зовущие: выше. Поиск рефлексии GetField по именам
  не требовался: поля окна не становились свойствами в этой задаче.

### Неверно или неточно

- Бриф ждал для DuoZoneRenderer игровой экран как IAttemptView (SetZoneLost, SetZoneScore):
  в IAttemptView этих членов нет (проверено), а добавить GameChrome новый интерфейс без
  правки чужого файла нельзя; операции пошли двумя делегатами (поведение прежнее).
- Эскиз параметров DuoLayoutView дополнен по коду: setZoneScore, clearZoneGhostLeft,
  clearZoneGhostRight (в брифе «если нужны внутри»: они нужны).
- Два прогона проверки упали моими ошибками в новых тестах (не хватило двух using;
  неверные ожидания числа сбросов зон и забытое DuoOn=false в факте), исправлены, третий
  зелёный. Прямой dotnet test в оболочке не собирает DanceLab.Capture.Nuitrack (нет
  nuitrack.net в окружении): падения смотрел dotnet vstest по собранной dll без сборки.
- dead_fwd2 помечает MainWindow.Duo.cs:71 FindPlayerByBody и :74 OtherPlayer: флаг
  чужой и до задачи (зафиксирован в T111f8du1, там же оставлен сознательно), не мой вынос,
  не тронут. Число тестов View до задачи в копии 2242, не 2236 как в брифе.

### Пропущено

- Нет (в бюджете: около 35 вызовов, всё по брифу сделано и проверено).

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка du2): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2250 (2242 и 8 новых фактов), отказов 0.
- `DuoLayoutView.cs` и `Features/DuoZoneRenderer.cs` прочитаны целиком, дифф `MainWindow.Duo.cs` прочитан строка к строке: тела `UpdateDuoLayout`, `UpdateZones`, `UpdateZoneSide` перенесены слово в слово; отличия только в способе чтения данных окна (делегаты) и в том, что трек читается один раз в локальную переменную вместо повторного чтения свойства.
- `DuoLostHintSec` в конструкторе рендерера: это константа окна (`private const double`), захват при первом создании ничего не меняет.
- Отступления исполнителя приняты: операции над зонами идут двумя делегатами (в `IAttemptView` членов `SetZoneLost` и `SetZoneScore` нет); эскиз параметров раскладки дополнен тремя делегатами по коду.
- Неточность брифа ведущего: база View названа 2236, в копии до правок 2242.
- Размеры: `MainWindow.Duo.cs` 322 → 216 (минус 106), `DuoLayoutView.cs` 118, `Features/DuoZoneRenderer.cs` 106. Файл окна в норме (не больше 200) не уложился на 16 строк: остаток (вход вдвоём) выносит следующий шаг цепочки.
- Расход: 62 вызова, около 4,31 миллиона токенов; два первых прогона упали на ошибках в новых тестах, третий зелёный.
