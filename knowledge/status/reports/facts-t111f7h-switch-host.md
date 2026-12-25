# T111f7h facts: поверхность переключения оформления IUiModeSwitchHost

Дата: 2026-12-26. Разведка в копии C:/work/dancelab-wt/x4. Все пути относительно неё.

## 1. Интерфейс IUiModeSwitchHost: 29 членов

Определение: `tools/player/Features/UiModeSwitcher.cs:16-76`. Единственный потребитель: фича
`UiModeSwitcher`, метод `SetUiMode` (UiModeSwitcher.cs:101-168).

| N | Член | Сигнатура | Определение | Использование | Что делает фича | Род результата |
|---|------|-----------|-------------|---------------|-----------------|----------------|
| 1 | UiMode | `UiMode { get; set; }` | UiModeSwitcher.cs:19 | :103, :108 | сравнивает и записывает режим оформления | значение/настройка |
| 2 | InputOptions | `InputOptions { get; }` | :21 | :109 | ставит поле `Mode` включателя источников | значение/настройка |
| 3 | Opts | `Options { get; }` | :23 | :154, :167 | читает `Seq` (заголовок трека, строка состояния) | значение/настройка |
| 4 | CurrentCamera | `string? { get; }` | :25 | :155 | читает выбранный ракурс | значение |
| 5 | SpeedFactor | `double { get; }` | :27 | :161 | читает множитель скорости | значение |
| 6 | ZoomValue | `double { get; }` | :29 | :163, :165 | читает масштаб (округляет) | значение |
| 7 | ModeScene | `bool { get; }` | :31 | :123 | читает режим «Сцена» | значение |
| 8 | ModeBox | `ComboBox` | :33 | :125 | ставит `SelectedIndex = 0` | элемент экрана (ComboBox) |
| 9 | Bars | `StackPanel` | :35 | :130 | ставит `Visibility` | элемент экрана (StackPanel) |
| 10 | HudPlate | `Border` | :37 | :134 | ставит `Visibility` | элемент экрана (Border) |
| 11 | PreGameRoot | `FrameworkElement` | :39 | :115 | ставит `Visibility` | элемент экрана (FrameworkElement) |
| 12 | PlayRoot | `DockPanel` | :41 | :116 | ставит `Visibility` | элемент экрана (DockPanel) |
| 13 | Chrome | `GameChrome` | :43 | :131-133, :143, :151, :154, :155, :161, :163 | читает и пишет свойства вида, зовёт его методы | класс вида |
| 14 | Views | `Grid` | :45 | :136 (читает `Margin` на :137) | ставит `Margin` | элемент экрана (Grid) |
| 15 | DuoViews | `Grid` | :47 | :137 | ставит `Margin` | элемент экрана (Grid) |
| 16 | VideoPanel | `Grid` | :49 | :138 | ставит `Margin` | элемент экрана (Grid) |
| 17 | GhostPanel | `Grid` | :51 | :139 | ставит `Margin` | элемент экрана (Grid) |
| 18 | Ghost | `GhostCanvas` | :53 | :135, :166 | ставит `ShowLabels`, зовёт `ResetFrame()` | класс вида |
| 19 | RingButtons | `IReadOnlyList<Button>` | :55 | :156-158 | пишет `Content`, читает `Tag` каждой кнопки | элемент экрана (коллекция Button) |
| 20 | ApplyStage | `void ApplyStage()` | :57 | :120 | вызывает | операция (команда) |
| 21 | ClosePauseCameraScreens | `void ClosePauseCameraScreens()` | :59 | :144 | вызывает | операция (команда) |
| 22 | PauseScreensClosedByWindow | `void PauseScreensClosedByWindow()` | :61 | :147 | вызывает | операция (команда) |
| 23 | UpdatePlayButton | `void UpdatePlayButton()` | :63 | :164 | вызывает | операция (команда) |
| 24 | UpdateCardViewCamera | `void UpdateCardViewCamera()` | :65 | :162 | вызывает | операция (команда) |
| 25 | GameTrackTitle | `string GameTrackTitle(string seq, bool gameForm, RecordEntry? entry)` | :67 | :154 | запрашивает заголовок трека | операция (запрос значения) |
| 26 | TitleEntry | `RecordEntry? TitleEntry(string seq)` | :69 | :154 | запрашивает запись по строке | операция (запрос значения) |
| 27 | AngleButtonLabel | `string AngleButtonLabel(string cam)` | :71 | :158 | запрашивает подпись кнопки кольца | операция (запрос значения) |
| 28 | FollowerReset | `void FollowerReset(double zoom)` | :73 | :165 | вызывает сброс следящего кадра | операция (команда) |
| 29 | SetStatus | `void SetStatus(string text)` | :75 | :167 | вызывает вывод строки состояния | операция (команда) |

Счёт по родам: операции 10 (N20-29), элементы экрана 10 (N8-12, N14-17, N19),
классы вида 2 (N13 Chrome, N18 Ghost), значения/настройки 7 (N1-7). Итого 29.

Детально по Chrome (что фича читает и пишет у GameChrome): `Top.Visibility` (:131),
`UpdateBottomVisibility(isGame)` (:132), `Overlay.Visibility` (:133), чтение
`PauseCameraOpen` и `PauseViewsOpen` (:143), `HideAllOverlays()` (:151), `SetTrack(...)` (:154),
`SetCamera(camera, gameForm)` (:155), `SetSpeed(...)` (:161), `SetZoom(...)` (:163).
По Ghost: `ShowLabels` (:135), `ResetFrame()` (:166).

## 2. Кто реализует

Объявление: `tools/player/InputWindowHost.cs:20` — `internal sealed class InputWindowHost :
IEdgePagerHost, IGestureScanHost, IGesturePlaneHost, IGesturePoseHost, IVoiceGateHost,
IUiModeSwitchHost`. Все члены реализованы явными реализациями в InputWindowHost.cs:99-127
(бриф ожидал около 104-117; строки сместились).

| Член | Реализация | Род пересылки |
|------|------------|---------------|
| UiMode | `window.settingsState.UiMode` (get и set), :99 | прямое чтение/запись поля окна |
| InputOptions | `window.inputOptions`, :100 | отдаёт поле окна (объект настроек) |
| Opts | `window.opts`, :101 | отдаёт поле окна |
| CurrentCamera | `window.viewsFeature.CurrentCamera`, :102 | пересылка к другой фиче |
| SpeedFactor | `window.speedFactor`, :103 | поле окна |
| ZoomValue | `window.debugPanel.ZoomSlider.Value`, :104 | чтение элемента окна (ползунок) |
| ModeScene | `window.mode == AppMode.Scene`, :105 | вычисление из поля окна |
| ModeBox | `window.debugPanel.ModeBox`, :106 | отдаёт готовый элемент окна |
| Bars | `window.debugPanel.Bars`, :107 | отдаёт готовый элемент окна |
| HudPlate | `window.hudPlate`, :108 | отдаёт готовый элемент окна |
| PreGameRoot | `window.preGame.Root`, :109 | отдаёт элемент вида PreGameChrome |
| PlayRoot | `window.hudShell.PlayRoot`, :110 | отдаёт элемент окна |
| Chrome | `window.game`, :111 | отдаёт поле окна (GameChrome) |
| Views | `window.views`, :112 | отдаёт готовый элемент окна |
| DuoViews | `window.duoScreen.DuoViews`, :113 | отдаёт готовый элемент окна |
| VideoPanel | `window.videoPanel`, :114 | отдаёт готовый элемент окна |
| GhostPanel | `window.ghostPanel`, :115 | отдаёт готовый элемент окна |
| Ghost | `window.ghost`, :116 | отдаёт поле окна (GhostCanvas) |
| RingButtons | `window.ringButtons`, :117 | отдаёт список кнопок окна |
| ApplyStage | `window.ApplyStage()`, :118 | вызов метода окна |
| ClosePauseCameraScreens | `window.ClosePauseCameraScreens()`, :119 | вызов метода окна |
| PauseScreensClosedByWindow | `window.PauseScreensClosedByWindow()`, :120 | вызов метода окна |
| UpdatePlayButton | `window.UpdatePlayButton()`, :121 | вызов метода окна |
| UpdateCardViewCamera | `window.UpdateCardViewCamera()`, :122 | вызов метода окна |
| GameTrackTitle | `RecordCardFeature.GameTrackTitle(seq, gameForm, entry)`, :123 | статический вызов другой фичи |
| TitleEntry | `window.TitleEntry(seq)`, :124 | вызов метода окна |
| AngleButtonLabel | `window.AngleButtonLabel(cam)`, :125 | вызов метода окна |
| FollowerReset | `window.follower?.Reset(zoom)`, :126 | вызов метода объекта окна |
| SetStatus | `window.SetStatus(text)`, :127 | вызов метода окна |

Ни один член реализации не создаёт элемент: все отдают готовые поля окна или пересылают вызов.

## 3. Прецедент T111f5e

### ISettingsView

Определение: `tools/player/Features/SettingsFeature.cs:39-52`.

| Член | Сигнатура | Строка | Род результата |
|------|-----------|--------|----------------|
| SetTuning | `void SetTuning(TuningSettings tuning)` | SettingsFeature.cs:42 | операция (команда показа) |
| SetConfirmMethods | `void SetConfirmMethods(ConfirmMethods methods)` | :45 | операция (команда показа) |
| SetTutorialHoldText | `void SetTutorialHoldText(string text)` | :48 | операция (команда показа) |
| ShowSettingsError | `void ShowSettingsError(string message)` | :51 | операция (команда показа) |

Реализация: `PreGameChrome` — объявление `internal sealed partial class PreGameChrome :
ISettingsView` в `tools/player/PreGameChrome.Settings.cs:33`; тела: `S
etCamera` GameChrome.cs:191, `SetZoom` GameChrome.cs:246).

Потребители: `ViewsFeature` — поле `game` (ViewsFeature.cs:57), конструктор (:72),
вызовы `game.SetCamera` :178 и :227, `game.SetZoom` :263; `AngleRing` — поле `game`
(AngleRing.cs:23), конструктор (:26), вызовы `game.SetCamera` :71 и :90.

Пересечение членов с IUiModeSwitchHost (по смыслу):

| Член IUiModeSwitchHost | Член прецедента | Совпадение |
|------------------------|-----------------|------------|
| `host.Chrome.SetCamera(...)` (UiModeSwitcher.cs:155) | IViewsView.SetCamera (IViewsView.cs:12) | да: та же операция на том же объекте (GameChrome реализует IViewsView) |
| `host.Chrome.SetZoom(...)` (UiModeSwitcher.cs:163) | IViewsView.SetZoom (:15) | да: та же операция на том же объекте |
| `host.SetStatus` (:75) | ISettingsView.ShowSettingsError (:51) | нет: строка состояния против ошибки на экране настроек |
| остальные 27 членов | — | нет: члены ISettingsView про показ настроек на PreGameChrome, с поверхностью переключения не пересекаются |

Замечание: у фичи попытки есть третья поверхность `IAttemptView`, которая тоже отдаёт
`SetZoom` и `ZoomValue` (tools/player/Attempt/HudTexts.cs:61-69).

## 4. Члены-элементы и члены-виды: что фича читает/пишет и дают ли это ISettingsView/IViewsView

- Chrome: `SetCamera` и `SetZoom` уже есть в IViewsView (IViewsView.cs:12, :15).
  Остальное (`SetTrack`, `SetSpeed`, `UpdateBottomVisibility`, `HideAllOverlays`,
  `Top.Visibility`, `Overlay.Visibility`, чтение `PauseCameraOpen`/`PauseViewsOpen`)
  в IViewsView не входит.
- Ghost: `ShowLabels` и `ResetFrame()` нет ни в ISettingsView, ни в IViewsView.
- Элементы (`ModeBox.SelectedIndex`, `Bars.Visibility`, `HudPlate.Visibility`,
  `PreGameRoot.Visibility`, `PlayRoot.Visibility`, `Margin` у Views/DuoViews/VideoPanel/
  GhostPanel, `Content`/`Tag` у RingButtons) нет ни в одной из двух поверхностей: обе
  состоят только из операций показа, без доступа к элементам.
- Операции окна (ApplyStage, ClosePauseCameraScreens, PauseScreensClosedByWindow,
  UpdatePlayButton, UpdateCardViewCamera, GameTrackTitle, TitleEntry, AngleButtonLabel,
  FollowerReset, SetStatus) в ISettingsView/IViewsView отсутствуют.

## 5. Тесты

- `tests/DanceLab.View.Tests/UiModeSwitcherTests.cs`: создаёт `UiModeSwitcher` (:100) с
  собственным `HostStub` (:20-81), реализующим IUiModeSwitchHost на настоящих WPF-элементах
  (Grid, DockPanel, StackPanel, Border, ComboBox, Button с Tag: :33-44), настоящем
  GameChrome (:35) и настоящем GhostCanvas (:42). Окно не создаётся; прогон в StaRunner (:83-90).
- `tests/DanceLab.View.Tests/InputWindowHostTests.cs`: настоящие MainWindow и InputWindowHost
  в STA; окно строится тем же путём, что CreateWindowInGame (:18-26), хост создаётся (:34, :46);
  проверяет, что host читает тот же UiMode, что окно (:36), и видит смену оформления окном
  (:47-48). Подделки нет: настоящий вид.

## Не подтвердил и границы

- Ожидание брифа «InputWindowHost.cs около строк 104-117» не сошлось: члены на 99-127,
  объявление класса на :20 (в брифе сказано, что строки могли сместиться).
- Расположение элементов в XAML окна (window.views, window.hudShell, window.debugPanel и
  прочие) не изучалось: вне объёма брифа.
- Других реализаций IUiModeSwitchHost и других потребителей UiModeSwitcher, кроме
  перечисленных, поиск по `git grep` не нашёл.

## Разбор ведущего (00:26 мск)

- Факты подтверждают находку 3: из 29 членов поверхности 10 отдают элементы экрана, 2 класса видов и 1 переходник ввода (`InputOptions`); реализация в `InputWindowHost` целиком состоит из пересылок к полям и методам окна.
- Решение (задача T111f7h): поверхность `IUiModeSwitchHost` меняется на операции и значения, без элементов и классов видов. Остаются значения: режим оформления (чтение и запись), признак «Сцена», признак открытых экранов паузы. Операции: применить режим к источникам ввода; показать оболочку по оформлению (в игре это применение ступени); сбросить перечень режимов; применить оформление к полосам, игровому виду, подписям сцены и полям панелей; закрыть экраны ракурсов; сообщить окну об их закрытии; скрыть наложения; заголовок трека в форме оформления; ракурс в форме оформления; подписи кольца камер; обновить формы после смены. Тела операций переезжают в окно (новая файл-часть `MainWindow`), переходник `InputWindowHost` остаётся однострочным. Решения (какое оформление и в каком порядке) остаются в фиче.
- Тесты: стаб `UiModeSwitcherTests` становится записывающим (проверяет порядок операций и ранний возврат), реальные эффекты на элементах проверяются новой проверкой окна без показа (образец `InputWindowHostTests`).
- Часть находки 2 про `InputOptions` (`host.InputOptions.Mode`) закрывается здесь операцией «применить режим к источникам ввода».
