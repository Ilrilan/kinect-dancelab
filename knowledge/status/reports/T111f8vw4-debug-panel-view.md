# T111f8vw4: отладочная панель, подвид DebugPanelView

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/vw4-debugpanel (ветка vw4-debugpanel, от main)

## Ход работы

- Прочитаны диапазоны: поля 74-147, 601-645, конструктор 774-1073, 1270-1372. MainWindow.cs: 837 строк кода на старте (locfile). Окно partial: Regression/*.cs, MainWindow.*.cs, Shots/GameScreenShots.cs (вложенный partial) читают приватные члены, поэтому приватные переходники покрывают всех читателей; regressions используют internal-члены через window.<имя>.
- Тёмные стили: CreateDarkButtonStyle/CreateDarkComboBoxStyle/CreateDarkComboBoxItemStyle объявлены в чужих файлах (MainWindow.Settings.cs:37-41, форвард к SettingsFeature), сами методы не переезжают; в подвид уезжают вызовы Resources.Add с комментариями S23/E32, стили и словарь Resources приходят параметрами.
- status объявлен в чужом MainWindow.Input.cs:988 (internal readonly TextBlock), sensorButton в чужом MainWindow.Capture.cs:528: оба остаются полями окна, передаются подвиду параметрами (образец: shell в T111f8vw2).

Таблица читателей (вне переносимых диапазонов MainWindow.cs):

| Элемент | Кто читает вне диапазона | Уезжает / переходник |
|---|---|---|
| trackerBox | MainWindow.Capture.cs (5: IsEnabled, SelectedIndex) | уезжает, переходник private |
| recordButton | MainWindow.Capture.cs (2) | уезжает, переходник private |
| modeLabel | нет (только сборка bar) | уезжает целиком, переходник не нужен |
| modeBox | MainWindow.Input.cs:1, MainWindow.Capture.cs:1, строка 1289 (--mode scene) | уезжает, переходник private |
| playButton | MainWindow.Play.cs:76 (UseAttemptElements) | уезжает, переходник private |
| restartButton | подписка 1276 (окно, B7b) | уезжает, переходник private |
| attemptButton | подписка 1277 (окно, B7b) | уезжает, переходник private |
| countdownLabel | нет | уезжает целиком, переходник не нужен |
| countdownBox | Regression/UiStartGateRegression, UiRegression, UiCountdownRestartRegression, MainWindow.Play.cs | уезжает, переходник internal |
| speedLabel | нет | уезжает целиком, переходник не нужен |
| speedSlider | Regression (DuoNoVideo, MusicPlayback, Media, MediaPlayback, MusicSpeedGuard, UiCountdownRestart, UiStopPosePause, UiPauseContinue, MusicStageHalf, UiStart, UiRegression), MainWindow.Input.cs (3), MainWindow.cs:1280 (game.SpeedSelected) | уезжает, переходник internal |
| speedValue | MainWindow.Card.cs:44 (IRecordCardHost.SpeedValue) | уезжает, переходник private |
| soundValue | MainWindow.Media.cs (передача в SpeedSoundController) | уезжает, переходник private |
| zoomLabel | нет (ZoomControl.cs строит свой локальный zoomLabel) | уезжает целиком, переходник не нужен |
| zoomSlider | Regression (UiStart x3, UiRegression), MainWindow.Input.cs (2), MainWindow.Views.cs:72 (IViewsHost.ZoomSlider), MainWindow.cs:1281 (game.ZoomSelected) | уезжает, переходник internal |
| zoomValue | MainWindow.Views.cs:71 (IViewsHost.ZoomValue) | уезжает, переходник private |
| countdownText | MainWindow.Play.cs:76, Shots/GameScreenShots.cs:140 (вложенный partial), MainWindow.cs:1174 (ghostPanel) | уезжает, переходник private |
| uiButton | подписка 945 (окно, SetUiMode) | уезжает, переходник private |
| controls | Regression/UiRegression, Regression/UiGameScreensRegression (window.controls) | уезжает, переходник internal |
| bars | MainWindow.cs:1191 (параметр HudShellView), MainWindow.Input.cs (1), Regression (2) | уезжает, переходник internal |
| hud | MainWindow.Play.cs:76, MainWindow.cs:1172 (hudPlate.Child), GameChrome.UseAttemptElements | уезжает, переходник private |
| status | поле чужого файла (Input.cs:988), читают Input.cs:102, Card.cs:44 (IRecordCardHost.Status) | остаётся полем окна, параметр подвида |
| sensorButton | поле чужого файла (Capture.cs:528), подписка 902 (окно) | остаётся полем окна, параметр подвида |
| angleRing | CameraRingView (937), Features/AngleRing.cs, Regression (4) | остаётся полем окна, параметр подвида |

Порядок сохранён: подвид строится на месте бывшего диапазона (после Background, до cameraRing); внутри подвида: построение элементов, стили, селекторы, стартовые значения, сборка bar/controls/bars; окно после создания подвида подписывает обработчики (прежние строки 897-915), зовёт OnZoomChanged (строка 923), затем trigger OnSpeedChanged и cameraRing (937). Особенность: подвид ставит speedSlider.Value до подписки окна, событие ValueChanged до обработчика окна не доходит, поэтому в окне на месте блока --speed добавлен триггер с условием, точно повторяющим срабатывание события (значение изменилось от 1.0).

## Перенос выполнен

- `tools/player_trial/DebugPanelView.cs` (156 строк кода): конструктор 47 строк кода строит 21 элемент (код из инициализаторов полей окна слово в слово, кисти text/panel приходят параметрами) и зовёт четыре закрытых построителя: ApplyWindowStyles (S23/E32: словарь ресурсов окна и три стиля параметрами: сами методы стилей в чужих файлах), FillSelectors (трекер по индексу из аргументов окна, «Проба», отсчёт 5), ApplyStartValues (--zoom, --speed), Assemble (bar/controls/bars, порядок детей прежний; status, sensorButton, angleRing пришиваются параметрами). Открытые свойства get: TrackerBox, RecordButton, ModeBox, PlayButton, RestartButton, AttemptButton, CountdownBox, SpeedSlider, SpeedValue, SoundValue, ZoomSlider, ZoomValue, CountdownText, UiButton, Controls, Bars, Hud.
- `tools/player_trial/MainWindow.cs`: 837 -> 777 строк кода (минус 60). Уехали объявления 21 элемента и конструкторский диапазон 887-965 (стили, селекторы, стартовые значения, сборка); взамен поле debugPanel, 17 переходников с прежними именами, типами и доступностью и блок создания подвида с подписками на месте прежнего диапазона. Строки B7b (1275-1277), game.SpeedSelected/ZoomSelected (1280-1281), modeBox.SelectedIndex (--mode scene, 1289), hudPlate.Child = hud, ghostPanel.Children.Add(countdownText) не менялись: работают через переходники. modeLabel, countdownLabel, speedLabel, zoomLabel уехали без переходников: читателей вне перенесённого кода нет (ZoomControl.cs строит свой локальный zoomLabel), переходники были бы помечены dead_fwd2 как unused.
- Тесты: `tests/DanceLab.View.Tests/DebugPanelViewTests.cs`, 6 фактов через StaRunner, без окна: селекторы и стартовые индексы; начальные значения и видимости; стартовые --zoom/--speed; тёмные стили в словаре окна; порядок детей bar и bars; порядок детей controls (13 детей, кольцо angleRing на прежнем месте). Числа DanceLab.View.Tests: 2191 до, 2197 после (ровно +6).
- dead_fwd2 по tools/player_trial: classes 343; unused 1: Features/LoginFeature.cs:121 `private void EnterDuo() => host.EnterDuo();`: строка чужая, существовала до задачи (та же в отчётах T111f8vw2/T111f8vw3); строк подвида и окна с пометкой unused нет, чужие строки не трогал.
- Полный прогон copy_check (метка T111f8vw4): build exit 0, 0 Warning(s), 0 ошибок, все зелёные:

```
Passed!  - Failed:     0, Passed:  1081, Skipped:     2, Total:  1083 - DanceLab.Core.Tests.dll
Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93  - DanceLab.Capture.Tests.dll
Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23  - DanceLab.Voice.Tests.dll
Passed!  - Failed:     0, Passed:  2197, Skipped:     0, Total:  2197 - DanceLab.View.Tests.dll
test exit 0
```

## Итог (25.12.2026)

### Сделано

- Подвид DebugPanelView (T111f8vw4, отладочная панель B7b, оформление UiMode.Debug): `C:/work/dancelab-wt/vw4-debugpanel/tools/player_trial/DebugPanelView.cs`, 156 строк кода; конструктор 47 строк кода строит 21 элемент отладочного оформления (перенос слово в слово) и собирает bar/controls/bars в прежнем порядке детей; настройки и значения приходят параметрами: кисти text/panel, словарь ресурсов окна, три тёмных стиля (S23, E32), индекс трекера (--tracker), стартовые --zoom/--speed; status, sensorButton (поля окна из чужих файлов) и angleRing (элемент CameraRingView) пришиваются параметрами. 17 открытых свойств get для элементов, которые читает другой код.
- Окно `C:/work/dancelab-wt/vw4-debugpanel/tools/player_trial/MainWindow.cs`: 837 -> 777 строк кода (минус 60). Таблица «уехал или переходник» выше; 17 переходников-свойств с прежними именами, типами и доступностью (private/internal); порядок добавления элементов в родителей сохранён; обработчики событий, читающие состояние окна, подписаны в окне тем же кодом на переходниках.
- Тесты: `C:/work/dancelab-wt/vw4-debugpanel/tests/DanceLab.View.Tests/DebugPanelViewTests.cs`, 6 фактов, без окна, STA через StaRunner.
- Числа тестов DanceLab.View.Tests: 2191 до, 2197 после (ровно +6). Полный прогон copy_check (метка T111f8vw4): build exit 0, 0 Warning(s), все четыре проекта зелёные (строки Passed! выше).

### Неверно или неточно

- Стартовая скорость --speed: значение применено параметром конструктора подвида, как требует бриф, но при этом слайдер получает значение до подписки окна, и событие ValueChanged до обработчика окна не доходит (сегодня событие срабатывало на строке установки значения после подписки). На месте прежнего блока --speed окно зовёт обработчик с условием `opts.Speed.HasValue && speedSlider.Value != 1.0`, точно повторяющим срабатывание события (сегодня событие возникает только при изменении от 1.0). Без этой строки --speed молча терял бы скорость (speedFactor оставался бы 1.0 при слайдере 1.5).
- Тёмные стили: методы CreateDarkButtonStyle/CreateDarkComboBoxStyle/CreateDarkComboBoxItemStyle объявлены в чужих файлах (MainWindow.Settings.cs:37-41, форварды к SettingsFeature), переносить их нельзя, поэтому в подвид уехали только вызовы Resources.Add с комментариями S23/E32, а стили и словарь Resources приходят параметрами конструктора.
- status (MainWindow.Input.cs:988) и sensorButton (MainWindow.Capture.cs:528) объявлены в чужих файлах: остались полями окна и переданы подвиду параметрами (образец: shell в T111f8vw2); всё, что их читает, не менялось.
- Кисти Text/Panel окна: приватные статические, в подвид приходят параметрами text/panel (как Text у CameraRingView), поэтому в перенесённых выражениях построения стоит Foreground = text/panel вместо Text/Panel; остальной код построения слово в слово.
- Скорость --speed, равная 1.0: сегодня и после правки обработчик OnSpeedChanged на старте не зовётся (событие не срабатывает без изменения значения): поведение совпадает.

### Пропущено

Нет.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка T111f8vw4): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2197 (ровно 6 новых фактов), отказов 0.
- Сравнение строк (split_norm.cjs, со снятием имён полей подвида и параметров): не найдено 32, все объяснены: 21 объявление полей окна с инициализаторами (в подвиде те же инициализаторы слово в слово присваиваются полям с подчёркиванием, сверены чтением файла), 2 строки `Foreground = Text` многолинейных инициализаторов (кисть приходит параметром), 3 строки добавления тёмных стилей в словарь ресурсов (словарь приходит параметром), 4 строки стартовых значений `--zoom` и `--speed` (подвид применяет их параметрами), 1 строка сборки панели (локальная переменная построителя) и 1 строка индекса трекера (параметр). До создания подвида элементы нигде не читаются (проверено поиском по конструктору).
- Два места поведения сверены с прежним кодом: `--zoom` прежде применялся событием слайдера и затем явным вызовом, теперь одним явным вызовом `OnZoomChanged()` после подписки; `--speed` прежде применялся только событием слайдера (значение менялось от 1.0 после подписки), теперь условие `opts.Speed.HasValue && speedSlider.Value != 1.0` перед явным вызовом `OnSpeedChanged()`, случай `--speed 1.0` совпадает с прежним.
- Прогон с окном (набор «вид окна», там шаги с отладочной панелью и слайдерами) выполняется ведущим после слияния.
