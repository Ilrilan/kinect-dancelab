# Изменение: команды игрока идут через общий вход в архитектуре игрока

> Status: realisation
> Revision of: [architecture.md](architecture.md), [voice-menu.md](voice-menu.md), [play-states.md](play-states.md)

Решение владельца 26.12.2026, дословно: «Пункт 3, мосты: переносить ли в общий список. Советую да.- да»; «Пункт 3, голосовое «назад»: А или Б. Советую Б.  - делай везде, это реализация команды перехода назад. И если ты упустил где-то в одном месте подобное, проверяй где ещё любые команды (голос, жест, кнопка и т.д.) идут напрямую а не через общий механизм интерфейса с человеком».

Изменение переводит в общий вход команд (UserInput, FlowCoordinator, таблица переходов) всё, что игрок подаёт в обход списка переходов: голосовые команды экранов до танца, листание жестом у края до танца, кнопки скорости на карточке записи и на нижней полосе игрового экрана. Служебное управление остаётся прямым и вносится в спеку архитектуры отдельным списком. Ревизия всех входов сделана 26.12.2026: четыре разведчика (клавиатура, панель и события окна; голос; жесты, мышь и программные действия; нижняя полоса, кольцо ракурсов и ползок кадра) и сверка ведущего по коду. Таблица находок ниже, факты разведки в `.pm/out/c5/` (папка ведущего, в репозиторий не попадает).

Статус `realisation` поставлен в автономном режиме по распоряжению владельца 15.12.2026 (дословно: «Сценарии и контракты так же продумай сам, я выполню проверку уже по факту реализованного», [voice-menu.md](voice-menu.md)); переходы сценарии, контракт, реализация сделаны ведущим, проверка владельца по факту.

## Находки ревизии

Классификация: «переносится» (игровая команда игрока, идёт в обход), «служебное» (управление окном и отладкой, остаётся прямым и вносится в спеку списком), «уже через общий вход».

Переносится:

| Номер | Вход | Где | Что делает сегодня | Задачи |
| --- | --- | --- | --- | --- |
| A1 | Голосовые команды экранов до танца: стиль, вкладки класса, «связка N», профиль, «назад», скорость, ракурс, число ракурсов, листание | `tools/player/Startup/WindowVoiceRoute.cs:32-107`; проверки состояния окна в источнике: `tools/player/Startup/WindowCommandInput.cs:118` (`onPlayStage`, `onRecordCard`), читает `tools/player/Input/VoiceInput.cs:84-96` | прежний маршрут окна вызывает методы видов и фич напрямую | a, b |
| A2 | Листание жестом у края на экранах до танца | `tools/player/Features/EdgePagerDriver.cs:116-123` → `tools/player/InputWindowHost.cs:36` | `preGame.TurnPage` напрямую; на паузе тот же жест уже идёт командой | a, b |
| A3 | Кнопки скорости на карточке записи (мышь и жест) | `tools/player/RecordSpeedBand.cs:29-32` → `tools/player/PreGameChrome.Card.cs:107, 227` → `tools/player/MainWindow.Flow.Record.cs:90` | событие вида пишет в ползок скорости отладочной панели | a, c |
| A4 | Кнопки скорости нижней полосы игрового экрана (мышь и жест) | `tools/player/BottomBand.cs:139-148` → `tools/player/GameChrome.cs:162, 178` → `tools/player/Startup/WindowViewParts.cs:112` | событие вида пишет в ползок скорости отладочной панели | a, c |

Служебное (остаётся прямым, вносится в [architecture.md](architecture.md) списком «Прямые входы вне общего списка»):

| Номер | Вход | Где |
| --- | --- | --- |
| B1 | Клавиши оформления и включателей: F4, F11, G, V | `tools/player/Startup/WindowKeys.cs:57-77` |
| B2 | Клавиши Space и R вне ступени Play и кнопки отладочной панели вне ступени Play (вход для отладочной панели, снимков и регрессий) | `tools/player/Startup/WindowKeys.cs:45, 54`; `tools/player/Startup/WindowViewParts.cs:107-111`; `tools/player/Attempt/PlayEntries.cs:41-47` |
| B3 | Отладочная панель: селекторы трекера и режима, кнопка сенсора, запись, ползунки скорости и кадра; кольцо ракурсов (видно только в отладке) | `tools/player/Startup/WindowChromeSetup.cs:46-51`; `tools/player/Features/AngleRing.cs:125`; `tools/player/MainWindow.ModeView.cs:48` |
| B4 | Переключатели оформления: «Игровой экран», шестерёнка, кнопка отладки верхней полосы | `tools/player/Startup/WindowChromeSetup.cs:79`; `tools/player/Startup/WindowViewParts.cs:92, 103`; `tools/player/PreGameChrome.cs:367`; `tools/player/TopBand.cs:119` |
| B5 | Кнопка микрофона и кнопка звука обучения | `tools/player/PreGameChrome.cs:364-365` |
| B6 | События окна и носителей: закрытие, загрузка, тик часов, семь событий MediaElement | `tools/player/MainWindow.cs:322, 331, 333, 334`; `tools/player/Startup/WindowChromeSetup.cs:90-98` |
| B7 | Вращение аксонометрии мышью и стрелками на холсте сцены | `tools/player/SceneCanvas.cs:258-292` |
| B8 | Ползок кадра игрового экрана: непрерывная настройка вида, не команда перехода | `tools/player/ZoomControl.cs:55, 97` → `tools/player/Startup/WindowViewParts.cs:113` |
| B9 | Жесты, которые фичи читают своими трекерами и подают программным событием через общий вход: настройка и быстрая проверка сцены, вход вдвоём, обучение, протокол записи | `tools/player/Features/SceneSetupPointsStep.cs:58-127`; `tools/player/Features/SceneCheckRunner.cs:41, 124, 168`; `tools/player/Login/DuoLogin.cs:155`; `tools/player/Features/TutorialFeature.cs:86, 207-210`; `tools/player/Features/CaptureGestureTracker.cs:61-135` |
| B10 | Показы экранов фичами, программные переходы автомата, водители проверок и снимков, старт | `tools/player/Flow/FlowCoordinator.cs:61-120`; `tools/player/MainWindow.Play.cs:248-255`; `tools/player/Startup/WindowStartupGame.cs`; папки `Regression` и `Shots` |

Уже через общий вход: кивок, покачивание, вторая рука, нога; нажатие цели жестом и мышью на элементах с объявленной командой; клавиши Space и R на ступени Play; голосовые «да», «нет» и команды паузы; листание жестом на паузе; затемнения экранов паузы; события попытки с источником Program.

---

## Scenarios (изменения)

**S1.** Голосовое «назад» действует на каждом экране до игры, где есть переход назад (кнопка «‹ Назад» шапки или строка шага), и ведёт туда же, куда ведёт кнопка: команда идёт через общий вход как `Back` с источником `Voice`, путь решает таблица переходов. На входе и в главном меню, где кнопки «назад» нет, команда ничего не делает.

**S2.** Голосовые команды экранов до танца (стиль, «все», «базовые», «продвинутые», «связка ноль» … «связка пять», «выбрать профиль», «старт», «медленнее», «быстрее», «обычная скорость», «ракурс N», «два ракурса», «один ракурс», «следующая страница», «предыдущая страница») действуют, как раньше, и идут через общий вход и таблицу переходов: источник голоса не читает экран и ступень окна, каждая фраза переводится в одну команду независимо от экрана. Команда, не подходящая к экрану, ничего не делает.

**S3.** Микрофон слушает на всех экранах до игры, кроме входа (там только на шагах-вопросах, как раньше), главного меню и обучения жестам (там наставник говорит голосом, микрофон не слушает, как раньше). Кнопка микрофона и индикатор (уровень, последняя фраза или «слушаю») видны в шапке на всех экранах до игры, кроме входа и главного меню (на обучении кнопка была видна и раньше). На игровом экране правила прежние: пауза без отсчёта.

**S4.** Листание жестом у края на экранах до игры («Стиль», «Ракурс», «Кто играет», «Записи», «История», «Что потренировать») идёт командой `PageNext` или `PagePrev` с источником `Gesture` через общий вход, как на экране положений паузы; на первой и последней странице ничего не делает.

**S5.** Кнопки скорости на карточке записи и на нижней полосе игрового экрана (мышью и жестом) и голосовые «медленнее», «быстрее», «обычная скорость» подают через общий вход команду `Press` с целью скорости. Скорость меняется на тех же ступенях (0.5×, 1×, 1.5×, 2×), подсветка текущей ступени на карточке и на полосе следует за скоростью. Кнопки нижней полосы действуют на тех же шагах танца, что и раньше: ожидание начальной позы, отсчёт, «Приготовиться», идущий трек, показ.

**S6.** Служебное управление (перечень B1-B10 в находках) остаётся прямым и не проходит через общий вход; список внесён в спеку архитектуры.

### Удаляемые сценарии

- [voice-menu.md](voice-menu.md), S84, часть: перечень экранов, где микрофон слушает, заменяется правилом S3 (голос слушает на всех экранах до игры, кроме входа вне шагов-вопросов, главного меню и обучения жестам); исключение обучения жестам сохраняется.
- [voice-menu.md](voice-menu.md), T155, часть: «голосовое «назад» остаётся прежним маршрутом окна» снято (S1).

### Out of scope

- Служебное управление B1-B10.
- Хранение скорости и кадра: значение по-прежнему держит ползок отладочной панели, действия таблицы пишут в него; перенос значения во владельца-фичу отдельной задачей T111f12.
- Мост `Click` в `GestureController.Activate` для кнопок без объявленной команды: после изменения полос таких кнопок в полосах нет, мост остаётся для прочих кнопок; проверка целей жеста и снятие моста отдельной задачей T111f12a.
- Жесты, читаемые фичами напрямую (B9).
- Показы экранов фичами и программные переходы (B10).
- Поле `stage` окна и временная линза состояния целиком: снимается в T111f5d вместе с последним писателем экрана; здесь снимается только чтение состояния окна источниками голоса и листания.
- Находки 8 и 9 аудита (широкие держатели попытки, `ProfilesLibrary`) отложены владельцем до ближайшей правки хода танца и экранов профилей.

---

## Варианты

1. Число ракурсов голосом на карточке: новая цель `Views.Count:n` (ключ экрана «Ракурсы эталона») со строками на карточке и на пяти шагах паузы против существующего ключа `PauseViewsCount:n` (голос и кнопки паузы) с одной новой клеткой на карточке. Выбран второй: одна клетка вместо шести, имя цели историческое, переименование строк паузы в это изменение не входит.
2. «Старт» голосом: цель `Record.Start` на карточке и вид `Start` на паузе (как теперь, источник выбирает по состоянию окна) против одного вида `Start` и строки `(Start, null)` на карточке с теми же тремя вариантами, что у кнопки. Выбран второй: источник не читает состояние окна.
3. «Связка N» голосом: цель карточки `Record.Open:<seq>` (источнику пришлось бы искать запись) против новой цели `Record.OpenType:<n>` с условием строки `RecordTypeAvailable`. Выбран второй: поиск остаётся в действии, отсутствие связки на вкладке ведёт строкой с условием без расхождения «окно осталось».

---

## Contract (дельта)

### Ядро: цели и условие (`src/DanceLab.Core/Flow/`)

`Targets.cs` (цели двух ступеней):

```csharp
public const string SpeedDown = "Speed.Down";       // голос «медленнее»
public const string SpeedUp = "Speed.Up";           // голос «быстрее»
public const string SpeedNormal = "Speed.Normal";   // голос «обычная скорость»
public const string SpeedPrefix = "Speed:";         // кнопка ступени скорости: Speed:<0.5|1.0|1.5|2.0>
public static string Speed(double value);            // "Speed:" + value.ToString("0.0", инвариантная культура)
public static double SpeedValue(FlowStep step);      // часть после двоеточия, double, инвариантная культура
public const string PreGamePage = "PreGame.Page";    // имя действия листания экранов до игры
```

`Targets.PreGame.Record.cs`:

```csharp
public const string RecordOpenTypePrefix = "Record.OpenType:";   // голос «связка N»
public static string RecordOpenType(int number);                 // Record.OpenType:<n>
public const string RecordViewAngle = "Record.ViewAngle";        // действие строки ключа Camera:<cNN> на карточке
public const string RecordViewsCount = "Record.ViewsCount";      // действие строки ключа PauseViewsCount:<n> на карточке
```

`PreGameGuards.Record.cs`: `public const string RecordTypeAvailable = "RecordTypeAvailable";` (истинно, когда на открытой вкладке класса есть исполнение связки с номером из цели).

### Ядро: строки

`PlayerFlow.PreGame.Record.cs`:

- экран Records: `PressCell(RecordOpenTypePrefix, Records, RecordOpenTypePrefix)`.
- экран Record, новые клетки: `StepCell(Start, null, (PreviewOfferWanted → PreviewOffer, RecordOfferPreview), (GateWanted → Play.WaitStartPose, RecordStart), (без условия → Play.Countdown, RecordStart))`; `PressCell(SpeedDown, Record, SpeedDown)`; `PressCell(SpeedUp, Record, SpeedUp)`; `PressCell(SpeedNormal, Record, SpeedNormal)`; `PressCell(SpeedPrefix, Record, SpeedPrefix)`; `PressCell(CameraPrefix, Record, RecordViewAngle)`; `PressCell(PauseViewsCountPrefix, Record, RecordViewsCount)`.
- экран Records, «связка N»: клетка-выбор `(Press, Record.OpenType:<n>)`: вариант под условием `RecordTypeAvailable` ведёт на Record действием `RecordOpenTypePrefix`, безусловный вариант остаётся на Records тем же действием.

`PlayerFlow.Screens.cs`, листание: на экранах Styles, Records, History, NextUp в строку добавляются `(PageNext, тот же экран, PreGamePage)` и `(PagePrev, тот же экран, PreGamePage)`; для экранов Camera и Profiles заводятся строки экрана из этих двух клеток (сборщик копирует их в шаги). Шапка файла правится: Camera и Profiles получают строку экрана только для листания.

`PlayerFlow.PlayStart.cs`: в строки WaitStartPose, Countdown, Prepare, Playing, Preview добавляется `Cell(Press, SpeedPrefix, SpeedPrefix, тот же шаг)`. Число клеток: WaitStartPose 7, Countdown 6, Prepare 6, Playing 8, Preview 9.

Семантика неизменна: строка без условия, цель равна текущему состоянию, меняется только действие; сверка окна с целью расхождений не даёт.

### Переходники (`tools/player/Input/`, `tools/player/Features/`, `tools/player/InputWindowHost.cs`)

`VoiceInput`:

```csharp
internal sealed class VoiceInput
{
    public VoiceInput(VoiceController? voice, UserInput input, SessionJournal? journal);
    public void Command(VoiceCommand command);
    internal static FlowCommand? Translate(VoiceCommand command);   // одна таблица соответствия, состояние окна не читает
}
```

Параметры `legacyRouter`, `onPlayStage`, `onRecordCard` снимаются. `Command`: строка ввода `voice` (тот же текст), в отладочном оформлении ничего, иначе `input.Submit(Translate(command))`, когда перевод есть. Перевод (источник `Voice` у всех):

| VoiceAction | Команда |
| --- | --- |
| Yes | Confirm |
| No | Cancel |
| Back | Back |
| Start, Resume, Restart, ToTracks, PageNext, PagePrev | тот же вид команды |
| Style | `Press(Record.Genre:<код>)`, код пуст: перевода нет |
| FilterBasic, FilterAdvanced, FilterFull | `Press(Record.ClassBasic)`, `Press(Record.ClassAdvanced)`, `Press(Record.ClassFull)` |
| OpenType | `Press(Record.OpenType:<номер>)`, номера нет: перевода нет |
| Profile | `Press(Profile.Open)` |
| SpeedDown, SpeedUp, SpeedNormal | `Press(Speed.Down)`, `Press(Speed.Up)`, `Press(Speed.Normal)` |
| ViewAngle | `Press(Camera:cNN)`, номера нет: перевода нет |
| ViewsTwo, ViewsOne | `Press(PauseViewsCount:2)`, `Press(PauseViewsCount:1)` |
| None | перевода нет |

`VoiceGate.UpdateVoice`: микрофон слушает в игровом оформлении на ступени Play при паузе без отсчёта (как теперь), на ступени PreGame на всех экранах, кроме Login (слушает только на шагах-вопросах `VoiceQuestionStep(Login)`), Menu и Tutorial (обучение жестам: наставник говорит голосом). Член поверхности `IVoiceGateHost.VoiceQuestionStep(screen)` остаётся, зовётся только для Login.

`IEdgePagerHost`: член `TurnPausePage` снимается, `TurnPage(delta)` теперь означает «листание командой через общий вход» и реализуется `window.gestureInput.TurnPage(delta)`; `EdgePagerDriver` в обеих ветвях зовёт `host.TurnPage`. Подача `EdgePager.Feed` с доступностью страниц остаётся: на первой и последней странице события переворота нет.

### Окно (`tools/player/`)

- `Startup/WindowVoiceRoute.cs` удаляется целиком (`OnVoiceCommand`, `LegacyVoiceCommand`, `StepSpeedVoice`).
- `MainWindow.Input.cs`: `OnVoiceCommand(command) => voiceGate.OnVoiceCommand(command)`; члены `LegacyVoiceCommand`, `StepSpeedVoice` снимаются; докстринги `UpdateVoice` и `OnVoiceCommand` переписаны.
- `Startup/WindowCommandInput.cs:118`: `new VoiceInput(window.voice, window.userInput, window.journal)`.
- `MainWindow.VoiceAnswers.cs`: `VoiceQuestionStep(screen, step)` истинно только для Login на шагах Question, Duo, Done.Known, Done.Suggest, Done.None, TimedOut.Known, TimedOut.Suggest, TimedOut.None; ветки Settings, SceneSetup, SceneCheck, SceneParams снимаются (читатель один: `WindowGestureTick.cs:52` и поверхность голоса, оба про Login).
- `MainWindow.Flow.Record.cs`, `IRecordFlowNode` получает `OpenRecordOfType(int number)`, `StepSpeed(int direction)`, `SetSpeed(double value)`, `CardViewAngle(int number)`; регистрации в `RegisterRecordFlowActions`:
  - `RecordOpenTypePrefix`: `node.OpenRecordOfType(Targets.Number(step))` (тело: `preGame.RecordOfType(n)`, запись есть: `OpenRecord(seq)`);
  - `SpeedDown`: `node.StepSpeed(-1)`; `SpeedUp`: `node.StepSpeed(1)`; `SpeedNormal`: `node.SetSpeed(1.0)`;
  - `SpeedPrefix`: `node.SetSpeed(Targets.SpeedValue(step))`;
  - `RecordViewAngle`: `node.CardViewAngle(Targets.Number(step))` (тело: прежний `window.VoiceViewAngle(number, onPause: false)`);
  - `RecordViewsCount`: `node.SetViewsCount(Targets.Number(step))`.
  Тела `StepSpeed` и `SetSpeed`: прежний код `WindowVoiceRoute.StepSpeedVoice` (ближайшая меньшая или большая ступень среди `GameChrome.SpeedSteps`, на краю на месте) и запись значения в ползок скорости отладочной панели; переезжают без изменений логики.
- Условие `RecordTypeAvailable` регистрируется в `RegisterRecordFlowGuards`: `preGame.RecordOfType(Targets.Number(step)) != null`.
- `Startup/WindowFlowActions.cs`: `actions.Register(Targets.PreGamePage, step => window.preGame.TurnPage(step.Command.Kind == CommandKind.PageNext ? 1 : -1))`.

### Виды (`tools/player/`)

- `PreGameChrome.Navigation.cs:235-239`: кнопка микрофона и блок индикатора видны на всех экранах до игры, кроме Login и Menu (`voiceScreen = CurrentScreen != PreGameScreen.Login && CurrentScreen != PreGameScreen.Menu`).
- `RecordSpeedBand.Items`: ступени скорости карточки строятся `BandItem` с командой `Press` и целью `Targets.Speed(<ступень>)`, подсветка текущей ступени прежняя; параметр-колбэк снимается.
- `PreGameChrome.Card.cs:107` зовёт `Items` без колбэка; событие `SpeedSelected` (`:227`) снимается; подписка `MainWindow.Flow.Record.cs:90` снимается; комментарий в шапке файла (`:12-13`) переписан.
- `Band.cs:142-150`, `ContentRows.cs:173-181`, `PauseBandLayout.cs:84-92`: запасные ветки «элемент без команды: Click и Gesture.Action» снимаются. Присоединённое свойство `Gesture.Action` (`Gesture.cs`) и его чтение `GestureTargetScanner.cs:108` и `GestureController.cs:351` снимаются: читателей не остаётся.
- `BottomBand.cs:139-148`: сегменты скорости объявляют команду `FlowDecl` вида `Press` с целью `Targets.Speed(<ступень>)`; событие `SpeedSelected` снимается (`BottomBand.cs:49-50, 145`; `GameChrome.cs:162, 178`; `WindowViewParts.cs:112`).

### Проверки

- Ядро (`tests/DanceLab.Core.Tests`): строки и клетки по списку выше, шаги экранов Camera и Profiles несут листание, условие `RecordTypeAvailable` в списке условий, снимок таблицы обновлён штатным способом, замыкание таблицы (каждое действие и условие названо) зелёное.
- Переходники и окно (`tests/DanceLab.View.Tests`): `VoiceInputTests` (перевод всех действий таблицы соответствия, без маршрута, без чтения состояния; отладочное оформление), `VoiceInputPlayTests`, `VoiceGateTests` (слушание на всех экранах до игры, кроме Login вне вопросов и Menu; пауза), `VoiceQuestionStepTests` (только Login), `EdgePagerDriverTests` (одна операция листания на обеих ветвях), `MainWindowFlowWiringTests.VoiceCardStart`, `MainWindowFlowWiringTests.VoiceYes` (соединение: источник голоса с тремя аргументами, регистрации действий).
- Виды (`tests/DanceLab.View.Tests`): `RecordSpeedBandTests`, `RecordCardCommandTests` (ступени карточки несут команду), `BottomBandTests`, `GameBandsWiringTests` (сегменты несут команду, события нет), `BandCommandTests`, `BandFrameTests` (запасной ветки нет), `HeaderViewTests`, `SettingsSwitchesScreenTests.Pages`, `SettingsSwitchesScreenTests.Voice` (видимость индикатора), сканер целей жеста без `Gesture.Action`.
- Прогоны с окном в основной папке: наборы `pregame`, `catalog`, `ui` после слияния задач, в конце полный прогон по шести наборам; строки `flow` без «окно осталось».
- Снимки экранов с новым индикатором микрофона просматривает ведущий (не меньше пяти экранов: «Ракурс», «Настройки», быстрая проверка, «Сцена не настроена», предложение показа).

---

## Tasks

- [ ] T111f11a. Ядро: цели, условие, строки (`Targets.cs`, `Targets.PreGame.Record.cs`, `PreGameGuards.Record.cs`, `PlayerFlow.PreGame.Record.cs`, `PlayerFlow.Screens.cs`, `PlayerFlow.PlayStart.cs`) и тесты ядра со снимком таблицы.
- [ ] T111f11b. Переходники и окно: `VoiceInput` без чтения состояния, `VoiceGate`, `EdgePagerDriver` и `InputWindowHost`, снятие `WindowVoiceRoute`, `MainWindow.VoiceAnswers`, регистрации и узел Record, `WindowFlowActions`; тесты окна.
- [ ] T111f11a2. Правка первого контура задачи a: отступ докстринга, снятые числа в докстрингах, отступ тела цикла теста, два устаревших комментария `PlayerFlow.cs`.
- [ ] T111f11b2. Правка первого контура задачи b: экран обучения жестам остаётся вне слушания микрофона (наставник говорит голосом), скобки в условии `VoiceQuestionStep`.
- [ ] T111f11c. Виды: индикатор микрофона, ступени скорости карточки и нижней полосы с командами, снятие запасных веток и `Gesture.Action`; тесты видов.
- [ ] T111f11d. Приёмка: первый и второй контуры задач a, b, c; прогоны с окном `pregame`, `catalog`, `ui`; полный прогон по шести наборам; снимки; слияние изменения в оригинальные спеки (список прямых входов B1-B10 в [architecture.md](architecture.md), S84 и T155 в [voice-menu.md](voice-menu.md), числа клеток в [play-states.md](play-states.md)), Revision, удаление этого файла.
- [ ] T111f12 (следующая): значение скорости и кадра переходит к владельцу-фиче, ползки отладочной панели становятся входом и показом.
- [ ] T111f12a (следующая): проверка целей жеста на всех экранах (у каждой игровой кнопки объявлена команда) и снятие моста `Click` в `GestureController.Activate`.

---

_По завершении: смержить в оригинал, поднять Revision, удалить этот файл._
