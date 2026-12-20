# Факты: карта нажатий в окне игрока (T111f2c, «нажатие цели — один путь»)

Дата: 2026-12-21. Только чтение. Дополнение к `knowledge/status/reports/arch-facts.md` (разделы B и C там уже покрывают часть вопросов; ниже — то, чего там нет, и снятые цитаты). Номера строк в arch-facts.md частично разошлись с текущим кодом (см. «Неверно/неточно»).

## A. Активация цели жестом (GestureController.cs, 325 строк)

### A1. GestureTarget и регистрация целей

- `GestureTarget` — readonly-struct, два поля: `FrameworkElement Element` и `Rect Bounds` (границы в координатах корня окна). Создаёт его только окно: `new GestureTarget(element, bounds)` — `MainWindow.cs:6002`. Объявление: `GestureController.cs:13-24`.
- Регистрации в контроллере нет: цели передаются списком в каждый тик `Step(double dtSec, ReconstructedPose? pose, IReadOnlyList<GestureTarget> targets, ...)` — `GestureController.cs:109`.
- Кто попадает в цели — коллектор окна `CollectGestureTargets` (`MainWindow.cs:5980-6016`), условие:
  `element.IsVisible && (element.Tag as string) != "no-gesture" && ((element is Button button && button.IsEnabled) || Gesture.GetAction(element) != null)` (`MainWindow.cs:5993-5995`).
  То есть **все видимые включённые кнопки** плюс элементы с присоединённым действием `Gesture.Action` (присоединённое свойство, `Gesture.cs:10-24`; «Кнопкам не нужно: кнопка нажимается сама»). `Gesture.SetAction` ставится в рабочем коде: `PreGameChrome.cs:4764, 5014` (карточки/кнопки), `5930` (карточка записи), `7034` (строка-карточка), `7561`; `GameChrome.cs:2052`.
- Паузные цели: `CollectPauseGestureTargets` (`MainWindow.cs:5841-5863`) — корни `game.FinalBandRoot` / `PauseViewsRoot` / `PauseCameraRoot` / `PauseMenuRoot`, иначе пусто.
- Вызовы в рабочем пути: тик `OnTick` → `UpdateGestures()` (`MainWindow.cs:4513`); там `var targets = preGameRoot != null ? CollectGestureTargets(preGameRoot) : CollectPauseGestureTargets();` (`MainWindow.cs:5576`) и три вызова `gestures.Step`: 5563 (экран-вопрос, `NoGestureTargets`, поле `MainWindow.cs:876`), 5592 (плоскости нет), 5607 (обычный). Остальные вызовы `Collect*` — из снимков/регрессий (13588–14314, 14935+, 17563, 17696).

### A2. Кивок на наведённой цели

Событие: `public event Action<FrameworkElement>? Activated;` (`GestureController.cs:78`) — несёт элемент цели. Нажатие по переднему фронту Nod:

```csharp
private void HandleNodPress(bool nodPressed)                                  // GestureController.cs:269
{
    if (!nodPressed) { return; }
    if (activeElement != null) { Activate(activeElement); }
    else { FreeNod?.Invoke(); }                                               // 282
}

private void Activate(FrameworkElement element)                               // GestureController.cs:312
{
    Activated?.Invoke(element);
    if (element is Button button)
    {
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));            // 317 — тот же путь, что клик мышью
    }
    else
    {
        Gesture.GetAction(element)?.Invoke();                                 // 321
    }
}
```

Обработчик окна `OnGestureActivated` (`MainWindow.cs:6266-6279`) только пишет журнал и засчитывает шаг обучения Nod: после журнала — `if (!tutorialOn || !ReferenceEquals(element, preGame.TutorialPracticeButton)) return; ... if (tutorialStep == TutorialStep.Nod) NextTutorialStep();`. Само нажатие кнопки делает контроллер через `RaiseEvent(Button.ClickEvent)` — отдельного пути в MainWindow нет.

### A3. Строка журнала `activate`

`MainWindow.cs:6268-6269`:
`journal?.Input("activate", "нажатие цели жестом: " + ButtonLabel(element) + "; " + JournalCursor() + "; " + JournalHead()); // ввод (T110ad2; курсор и голова — T110ai1)`

`ButtonLabel` (`MainWindow.cs:2285-2307`): Name элемента → `Content as string` → `(Content as TextBlock).Text` → имя типа. В контроллере журнала нет.

### A4. Поиск кнопки по тексту подписи в контроллере

**Нет.** В `GestureController.cs` текст подписи не читается и не сравнивается ни разу; единственная работа с элементом — `Tag == "band-target"` для зон полосы (`GestureController.cs:189`). Фильтр по `Tag != "no-gesture"` делает коллектор окна (`MainWindow.cs:5994`).

## B. Поиск по тексту подписи: рабочий код vs проверки

Помощник поиска `FindButtonByText(DependencyObject root, string text)` — `MainWindow.cs:6573-6596`, в док-комментарии прямо: «регрессия и снимки жестов (T76)». Сравнение через `ButtonContentText(button)` (строка / TextBlock / склейка нескольких TextBlock через пробел, `MainWindow.cs:6598+`). **Все** его вызовы в MainWindow — проверки или снимки (см. таблицу); рабочего вызова не найдено.

| Место | Цитата | Метод | Рабочий/проверка |
|---|---|---|---|
| MainWindow.cs:2732 | `var danceNow = FindButtonByText(preGame.GestureRoot!, "Сразу танцевать"); ... danceNow.RaiseEvent(...)` | `DismissPreviewOffer` (2724) — зовётся только из регрессий (20163, 20341, 20430) | проверка |
| MainWindow.cs:6734 | `var button = root == null ? null : FindButtonByText(root, buttonText);` | `ApplyGestureShot(string buttonText)` (6728) — снимок жеста | проверка (снимок) |
| MainWindow.cs:11941 | `var tracks = FindButtonByText(game.PauseMenuRoot!, "К трекам");` | `ApplyGameStateForShot` (11863), case снимка «жесты-пауза» | проверка (снимок) |
| MainWindow.cs:13609–14493, 14500, 14515 и т.п. | `FindButtonByText(...)` + `RaiseEvent(Button.ClickEvent)` | `RunUiRegression` (13491–14605) | проверка |
| MainWindow.cs:15001–18289 (множество) | `FindButtonByText(preGame.Root/GestureRoot!, ...)` | `RunPreGameRegression` (14881–18370) | проверка |
| MainWindow.cs:18806, 19223–19426 | `FindButtonByText(...)` | `RunDuoRegression` (18371–19641) | проверка |
| MainWindow.cs:19650–19658 | `FindButtonByText(preGame.Root, "Танцевать")?.RaiseEvent(...); var styleButton = FindButtonByText(preGame.Root, genreName);` | `OpenStyleFromMenu` (19642) — зовут только регрессии (20143, 20185, 20247, 20329, 20373, 20407) | проверка |
| MainWindow.cs:19752-19753 | `var text = button.Content as string ?? (button.Content as TextBlock)?.Text; if (text != null && text.StartsWith(prefix, ...))` | `RunCatalogRegression` (19665+) | проверка |
| MainWindow.cs:16042, 16105, 16174, 16202 | `preGame.SceneSetupResultText.StartsWith(...)` (текст результата, не кнопка) | `RunPreGameRegression` | проверка |
| MainWindow.cs:18106, 18113 | `t.StartsWith(pickTitle + ":")`, `rowText.StartsWith(pickDance.GenreName + " · ")` (тексты строк, не кнопки) | `RunPreGameRegression` | проверка |
| MainWindow.cs:1337 | `.StartsWith("testhost", ...)` — имя процесса, не подпись | старт окна, гейт журнала | рабочий, но не поиск кнопки |
| MainWindow.cs:2285-2307 | `ButtonLabel`: Name → `Content as string` → `TextBlock.Text` → тип | журнал ввода (`click`, `activate`, `nod`) | рабочий (только подпись для журнала, поиска нет) |
| PreGameChrome.cs:2143 | `(button.Content as string ?? (button.Content as TextBlock)?.Text) == text` | `FindDuoButton` (2140) ← `LoginDuoSideButton` (2133) / `LoginButtonByText` (2156); док: «(T110z4, проверки ряда)»; зовут только регрессии MainWindow (16657–18877) | проверка |
| PreGameChrome.cs:3114 | `if (stepText == text)` в `SpeedStepOf` — подпись кнопки скорости → число ступени | цикл по `recordSpeedButtons` (SetSpeed, ~3105): `MarkTargetSelected(button, ...)` | рабочий |
| PreGameChrome.cs:5653 | `MarkTargetSelected(button, label.Text == selectedSetupDiagonal.Value.ToString("0", inv));` | `RebuildSceneSetup` (диагональ): подсветка выбранной ступени полосы | рабочий |
| PreGameChrome.cs:7528 | `if (button.Content is TextBlock label && label.Text == text)` | `ButtonOfContentRow` (7525+): `takePrevButton = ButtonOfContentRow("‹"); takeNextButton = ButtonOfContentRow("›");` (SetTakes, 7517-7518) | рабочий |
| GameChrome.cs:1961 | `if (button.Content is TextBlock label && label.Text == cornerTitle)` | `RebuildPauseCameraRows`: `_pauseCameraCorner` — угловая кнопка «Ракурсы ›»/«Основной ›» только на последней странице | рабочий |

Итог по B: поиск/сравнение кнопки по тексту в **рабочем** коде окна (MainWindow) не найден; рабочие сравнения по подписи живут в хромах и служат разметке состояния (подсветка выбранного, поиск своей кнопки полосы/ряда при перестройке), а не активации. `.Content.ToString()` — вхождений нет.

## C. Кнопка «‹ Назад» шапки и GoBack()

Создание: поле `private readonly Button backButton = MakePlateButton();` (`PreGameChrome.cs:517`, док 516: «на входе и в главном меню скрыта»). Сборка в шапке:

```csharp
// PreGameChrome.cs:2284-2294
backButton.HorizontalAlignment = HorizontalAlignment.Left;
backButton.VerticalAlignment = VerticalAlignment.Top;
backButton.Margin = new Thickness(8, 4, 0, 0);
backButton.Click += (s, e) => GoBack();            // 2290
backButton.SizeChanged += (s, e) => UpdatePlateOffsets();
header.Children.Add(backButton);
```

Цель жеста снимается на шаге показов полной настройки: `UpdateHeaderTargetTags()` (`PreGameChrome.cs:1507-1513`): `backButton.Tag = hide ? "no-gesture" : null;` (1510; hide = `CurrentScreen == SceneSetup && sceneSetupStep == SceneSetupStep.Points`).

Видимость и подпись — `SetBreadcrumbs()` (`PreGameChrome.cs:6018-6040`), зовётся из `Show(...)`:

```csharp
backButton.Visibility = CurrentScreen == PreGameScreen.Login || CurrentScreen == PreGameScreen.Menu
    ? Visibility.Collapsed : Visibility.Visible;               // 6031-6033
backButton.Content = GameStyle.MakeText(BackButtonText(), 15, GameStyle.Solid(GameStyle.TextColor)); // 6034
```

Подпись по уровню — `BackButtonText()` (`PreGameChrome.cs:6120-6169`): «‹ Главное» (Styles/Tutorial/SceneCheck/SceneParams/Settings/SceneSetup/Scene3d/Stub), «‹ Стили» (Records), «‹ Записи» (Record), «‹ Ракурс» (Views), для Profiles — по `ProfileReturnScreen` («‹ Главное»/«‹ Назад»/«‹ Стили»/«‹ Записи»), «‹ Кто играет» (Profile), ProfileEdit — «‹ Назад» при `editBackCloses`, иначе по `editBack`, «‹ Профиль» (ProfileColours/Delete/History/NextUp/Measures), «‹ Назад» (PreviewOffer/PreviewDone/default).

Полный `GoBack()` (`PreGameChrome.cs:4404-4456`):

```csharp
public void GoBack()
{
    switch (CurrentScreen)
    {
        case PreGameScreen.Styles:
        case PreGameScreen.SceneCheck: // общий выход шапки: как «Позже», без записи (T109t4)
        case PreGameScreen.SceneParams: // «‹ Главное»: параметры открыты из меню (S117, T109t1)
        case PreGameScreen.Settings: // «‹ Главное»: настройки открыты из меню (S2, T110ae3)
        case PreGameScreen.SceneSetup: // выход без сохранения (S112, T109t2)
        case PreGameScreen.Scene3d:
        case PreGameScreen.Stub:
            Show(PreGameScreen.Menu);
            break;
        case PreGameScreen.Records:
            Show(PreGameScreen.Styles);
            break;
        case PreGameScreen.Record:
            LibraryRequested?.Invoke(); // «‹ Записи»: тот же путь, что прежняя кнопка «Назад» карточки
            break;
        case PreGameScreen.Camera:
            CameraRowBack(); // из ряда второго ракурса — в основной, из основного на карточку (S146, T109zc2)
            break;
        case PreGameScreen.Views:
            secondRowOpen = false; // «‹ Назад» с «Ракурсов эталона» ведёт в основной ряд (S146, T109zc2)
            Show(PreGameScreen.Camera);
            break;
        case PreGameScreen.Tutorial:
            Show(PreGameScreen.Menu); // уход из обучения иначе, чем по шагам: не отмечается (S80)
            break;
        case PreGameScreen.Profiles:
            ProfileClosed?.Invoke(); // «‹ Главное» и «нет» головой: туда, откуда открыты (S142)
            break;
        case PreGameScreen.Profile:
            Show(PreGameScreen.Profiles); // «‹ Кто играет» (S147, T109ld)
            break;
        case PreGameScreen.ProfileEdit:
            CancelEditor(); // «‹ Профиль», у создания со входа закрытие экранов (S147, T109ld)
            break;
        case PreGameScreen.ProfileColours:
            Show(PreGameScreen.ProfileEdit); // выбор цвета возвращает на «Изменить» (S147)
            break;
        case PreGameScreen.ProfileDelete:
        case PreGameScreen.History:
        case PreGameScreen.NextUp:
        case PreGameScreen.Measures:
            Show(PreGameScreen.Profile); // «‹ Профиль» (S147, T109ld)
            break;
        case PreGameScreen.PreviewOffer:
        case PreGameScreen.PreviewDone:
            Show(PreGameScreen.Record); // «‹ Назад» шапки экранов показа ведёт на карточку (S106, T109o2; подпись T109lm)
            break;
    }
}
```

Все вызовы `GoBack()` по трём файлам:

| Файл:строка | Кто зовёт |
|---|---|
| PreGameChrome.cs:2290 | `backButton.Click += (s, e) => GoBack();` — единственный вызов в самих хромах |
| MainWindow.cs:6083 | `OnGestureShake`, ветка PreviewOffer/PreviewDone: «нет» с экранов показа |
| MainWindow.cs:6113 | `OnGestureShake`, ветка `IsProfileScreen(CurrentScreen)` |
| MainWindow.cs:6452 | `OnVoiceCommand`, `case VoiceAction.Back when profile:` |
| MainWindow.cs:15338, 15623, 15688, 15718, 16322, 16372, 16387, 16416, 16458, 16487, 16540 | `RunPreGameRegression` (проверки) |
| GameChrome.cs | вызовов нет |

Обработчики окна на события-«назад» (событий с суффиксом `BackRequested` в коде нет — grep 0):

- `preGame.LibraryRequested += () => preGame.Show(PreGameScreen.Records); // «Назад» карточки и шапки ведут к записям стиля (S145)` — `MainWindow.cs:1901`.
- `preGame.ProfileClosed += CloseProfiles; // «Назад» на профиле, «Отмена» в перезаписи мерок (S67)` — `MainWindow.cs:1921`; метод окна:

```csharp
private void CloseProfiles()                                               // MainWindow.cs:8007
{
    var cancelled = remeasureProfileId != null;
    remeasureProfileId = null;
    duoSlotChoosing = null;
    duoSlotCreating = null;
    preGame.SetLoginDuoCreateMode(false);
    preGame.Show(cancelled ? PreGameScreen.Profile : preGame.ProfileReturnScreen);
}
```

## D. Клавиатура: PreviewKeyDown целиком

`MainWindow.cs:2027-2075` (подписка лямбдой в конструкторе):

```csharp
PreviewKeyDown += (s, e) =>
{
    // клавиатурный фокус-гард (specs/player/trial-pre-game.md, S100, T109a): при фокусе
    // в текстовом поле клавиша уходит полю, горячие клавиши окна молчат; Esc как раньше
    if (e.Key != Key.Escape
        && (Keyboard.FocusedElement is System.Windows.Controls.Primitives.TextBoxBase
            || Keyboard.FocusedElement is System.Windows.Controls.PasswordBox))
    {
        return;
    }

    // клавиша в журнал (T110ad2, контракт «Ввод»): только те, на которые окно реагирует ниже
    if (e.Key == Key.Space || e.Key == Key.R || e.Key == Key.F4 || e.Key == Key.F11
        || (uiMode == UiMode.Game && (e.Key == Key.G || e.Key == Key.V)))
    {
        journal?.Input("key", e.Key.ToString());
    }

    if (e.Key == Key.Space)
    {
        e.Handled = true;
        PlayOrResume(); // продолжение одним путём с «Продолжить» меню (S102)
    }
    else if (e.Key == Key.R)
    {
        e.Handled = true;
        RestartFromZero(viaStartGate: true); // «Сначала» через ожидание позы (S104)
    }
    else if (e.Key == Key.F4)
    {
        e.Handled = true; // оформление окна (S50): отладка и игра по кругу
        SetUiMode(uiMode == UiMode.Game ? UiMode.Debug : UiMode.Game);
    }
    else if (e.Key == Key.F11)
    {
        e.Handled = true; // полный экран по F11 в обе стороны, в любом оформлении и на любой ступени (specs/player/trial-fullscreen.md, S2)
        ApplyFullScreen(!(WindowStyle == WindowStyle.None));
    }
    else if (e.Key == Key.G && uiMode == UiMode.Game)
    {
        e.Handled = true; // жесты включены и выключены клавишей G (S79)
        gestures.Enabled = !gestures.Enabled;
    }
    else if (e.Key == Key.V && uiMode == UiMode.Game)
    {
        e.Handled = true; // голос включается и выключается клавишей V (S90, T82)
        ToggleVoice();
    }
};
```

Клавиатура в PreGame-навигацию («назад», листание) не идёт — только Space/R/F4/F11/G/V.

## E. Подписки окна на события хромов

Блок PreGameChrome — фактически `MainWindow.cs:1876-1985` (в arch-facts.md указан 1878–1987, сместился на 2 строки). GameChrome — `MainWindow.cs:1988-2019`.

| Событие | Строка | Что зовёт подписка (тело одной строкой) |
|---|---|---|
| gestures.Shake | 1877 | `+= OnGestureShake` — «нет, назад» |
| gestures.FreeNod | 1878-1889 | журнал nod → гейт `SceneSetupAccuracyLowNodAllowed()` → `AnswerHead(true)` |
| preGame.TutorialRequested | 1890 | `+= OpenTutorialFromHeader` |
| preGame.TutorialSkipRequested | 1891 | `+= FinishTutorial` |
| preGame.TutorialSpeakerToggled | 1892 | `+= ToggleTutorialSpeaker` — показ/звук |
| preGame.SceneCheckSkipped | 1893 | `+= SkipSceneCheck` |
| gestures.Activated | 1894 | `+= OnGestureActivated` — журнал + шаг обучения Nod (см. A2) |
| preGame.VoiceToggled | 1896 | `+= ToggleVoice` — переключатель |
| voice.Command / voice.StatusChanged | 1897-1898 | `+= OnVoiceCommand` / `+= OnVoiceStatusChanged` (статус — показ индикатора) |
| preGame.RecordOpened | 1899 | `seq => OpenRecord(ResolveTake(seq))` — навигация |
| preGame.TakeSelected | 1900 | `seq => OpenRecord(seq)` — навигация |
| preGame.LibraryRequested | 1901 | `() => preGame.Show(PreGameScreen.Records)` — навигация |
| preGame.StartRequested | 1902 | `() => StartFromCard()` — действие |
| preGame.PreviewWatchSelected | 1907 | `+= StartPreview` — действие (показ) |
| preGame.PreviewDanceSelected | 1908 | `() => { ShowPreGame(false); StartAttempt(); }` — действие |
| preGame.PreviewDoneDanceSelected | 1909 | `() => { ShowPreGame(false); StartAttempt(); }` — действие |
| preGame.PreviewDoneLibrarySelected | 1910 | `() => BackToLibrary()` — навигация |
| preGame.SpeedSelected | 1911 | `v => speedSlider.Value = v` — показ (слайдер) |
| preGame.ViewCameraSelected | 1912 | `+= PickCardView` — состояние |
| preGame.ViewsCountSelected | 1913 | `+= SetViewsCount` — состояние |
| preGame.SecondViewSelected | 1914 | `+= PickSecondView` — состояние |
| preGame.ProfileOpened | 1920 | `() => OpenProfiles()` — навигация |
| preGame.ProfileClosed | 1921 | `+= CloseProfiles` — навигация (цитата в C) |
| preGame.LoginAccepted | 1922-1933 | `if (ritualMatch.Profile != null) EnterAs(ritualMatch.Profile, ritualMeasures); else { remeasureProfileId = null; preGame.Show(PreGameScreen.Menu); }` — навигация |
| preGame.RitualRequested | 1934-1938 | `{ remeasureProfileId = id; ShowLogin(); }` — навигация |
| preGame.DuoPlayRequested | 1939 | `+= EnterDuo` — навигация |
| preGame.DuoSoloRequested | 1940 | `+= EnterSolo` — навигация |
| preGame.DuoSlotAccepted | 1941 | `+= AcceptDuoSlot` — действие |
| preGame.DuoSlotProfile | 1942 | `+= OpenDuoSlotProfiles` — навигация |
| preGame.DuoSlotNewProfile | 1943 | `+= OpenDuoSlotNewProfile` — навигация |
| preGame.DuoAnswerRequested | 1944 | `yes => ApplyDuoAnswer(null, yes)` — действие |
| preGame.DuoJoinRequested | 1945 | `() => SwitchLoginMode(toDuo: true)` — действие |
| preGame.DuoConfirmRequested | 1946 | `() => SwitchLoginMode(toDuo: true)` — действие |
| preGame.DuoDeclineRequested | 1947-1951 | `{ duoConfirmDeclined = true; preGame.SetDuoConfirmOffer(false); }` — действие |
| preGame.SceneParamsRequested | 1952-1956 | `{ preGame.SetScene(scene); preGame.Show(PreGameScreen.SceneParams); }` — навигация |
| preGame.SceneParamsSaveRequested | 1957 | `+= ApplySceneParamsSave` — действие |
| preGame.SceneSetupRequested | 1958 | `+= StartSceneSetup` — навигация |
| preGame.Scene3dRequested | 1959 | `+= OpenScene3d` — навигация |
| preGame.SettingsRequested | 1960 | `() => preGame.Show(PreGameScreen.Settings)` — навигация |
| preGame.SettingsHoldStepRequested | 1961 | `steps => ApplyTuning(tuning.StepHold(steps))` — действие |
| preGame.SceneSetupNext | 1962 | `+= GoSceneSetupNext` — действие |
| preGame.SceneSetupReady | 1963 | `+= GoSceneSetupReady` — действие |
| preGame.SceneSetupRetry | 1964 | `+= RestartSceneSetupShow` — действие |
| preGame.SceneSetupRestart | 1965 | `+= RestartSceneSetup` — действие |
| preGame.SceneSetupKeep | 1966 | `+= KeepSceneSetupAsIs` — действие |
| preGame.SceneSetupFinishRequested | 1967-1973 | `if (sceneSetupActive && sceneSetupStage == SceneSetupStage.Done) FinishSceneSetup();` — действие |
| preGame.PlayersCountSelected | 1974 | `+= SetPlayersCount` — состояние |
| preGame.ProfileCreated / Edited / Selected / Deleted | 1975-1978 | `CreateProfile` / `EditProfile` / `SelectProfile` / `DeleteProfile` — действие |
| preGame.RecommendationOpened | 1983 | `seq => OpenRecord(ResolveTake(seq))` — навигация |
| preGame.RecommendSectionShown | 1984 | `+= AdvisorOnSectionShown` — показ |
| preGame.ScreenShown | 1985 | `+= OnPreGameScreenShown` — показ |
| game.PlayClick | 1988 | `(s, e) => PlayOrResume()` |
| game.RestartClick | 1989 | `(s, e) => RestartFromZero(viaStartGate: true)` |
| game.AttemptClick | 1990 | `(s, e) => StartAttempt()` |
| game.FinalRetryClick | 1991 | `(s, e) => FinalRetry()` |
| game.FinalCloseClick | 1992 | `(s, e) => FinalToTracks()` — навигация |
| game.DebugClick | 1993 | `(s, e) => SetUiMode(UiMode.Debug)` |
| game.BackClick | 1994 | `(s, e) => BackToLibrary()` — навигация |
| game.CameraMenuClick | 1995 | `(s, e) => OpenPauseCameraScreens()` |
| game.SpeedSelected | 1996 | `(s, v) => speedSlider.Value = v` — показ (слайдер) |
| game.ZoomSelected | 1997 | `(s, v) => zoomSlider.Value = v` — показ (слайдер) |
| game.PauseResumeClick | 2001 | `(s, e) => ResumeFromPause()` |
| game.PauseRestartClick | 2002 | `(s, e) => RestartFromZero(viaStartGate: true)` |
| game.PauseCameraClick | 2003 | `(s, e) => OpenPauseCameraScreens()` |
| game.PauseBackClick | 2004 | `(s, e) => BackToLibrary()` — навигация |
| game.PreviewStopClick | 2005 | `(s, e) => StopPreviewByButton()` |
| game.PauseCameraPicked | 2009 | `number => SwitchAngle("c" + number.ToString("00", CultureInfo.InvariantCulture))` |
| game.PauseSecondPicked | 2010-2014 | `{ PickSecondView(number); RefreshPauseCameraScreens(); }` |
| game.PauseViewsCountSelected | 2015-2019 | `{ SetViewsCount(count); RefreshPauseCameraScreens(); }` |

## F. Тесты tests/DanceLab.View.Tests: вхождения по файлам

Число строк с вхождением (grep по `*.cs` каталога, без bin/obj).

| Имя | Файлы и число вхождений |
|---|---|
| `ButtonLabel` | LayoutBandFinalTests.cs — 3; больше нигде |
| `GoBack` | **0 во всех файлах** |
| `RaiseEvent(` | LayoutBandFixTests.cs — 1; LayoutFitsTests.cs — 1; LayoutBandTests.cs — 1; SettingsScreenTests.cs — 3 |
| `RoutedEventArgs` | LayoutBandFixTests.cs — 1; LayoutFitsTests.cs — 1; LayoutBandTests.cs — 1; SettingsScreenTests.cs — 3 |
| `Key.` | 0 во всех файлах |
| `PreviewKeyDown` | 0 во всех файлах |
| `Click` | LayoutBandTests.cs — 1; LayoutBandFixTests.cs — 1; LayoutFitsTests.cs — 4; SettingsScreenTests.cs — 4 |

Файлы каталога: CameraRingTests, CaptureRegressTests, CursorMetricsTests, DuoLayoutTests, FrameFollowerTests, FramingPlanTests, GestureHeadTests, GestureHeadWithoutHandTests, GesturePersonTests, GhostCanvasAnchorResetTests, GhostCanvasRootTests, LayoutBandFinalTests, LayoutBandFixTests, LayoutBandRecordsTests, LayoutBandSceneTests, LayoutBandTests, LayoutFitsTests, LoginDuoAnswerTests, LoginDuoConfirmTests, LoginLayoutTests, LoginPanelFitsTests, LoginRowStabilityTests, MediaQuirksTests, PlayerSessionFaceAnglesTests, RegressionLogTests, ReplayOptionsTests, SceneFollowerTests, SceneSetupShowAcceptTests, ScreenBoxTests, SessionJournalTests, SettingsScreenTests, StaRunner, StartGateProgressTests, StopPoseIndicatorTests, TourScheduleTests, ZoneProjectionTests (+csproj, bin/obj).

## Неверно / неточно (относительно arch-facts.md)

- Номера строк сместились: `GoBack()` — сейчас `PreGameChrome.cs:4404-4456` (arch-facts: 4472–4551); `BackButtonText()` — `PreGameChrome.cs:6120` (arch-facts: 6188); блок подписок PreGame — `MainWindow.cs:1876-1985` (arch-facts: 1878–1987); блок GameChrome — `1988-2019` (arch-facts: 1990–2027); `PreviewKeyDown` — `2027-2075` (arch-facts: 2029–2077).
- arch-facts.md, раздел B п.3, формулировка «Активацию обычных кнопок ведёт GestureController вне MainWindow... не подтвердил подробности»: подробности теперь сняты — `GestureController.Activate` (`GestureController.cs:312-323`) зовёт `button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent))` для кнопок и `Gesture.GetAction(element)?.Invoke()` для прочих целей; окно получает только журнал и шаг обучения через `Activated`.

## Не подтвердил / пропущено

- Полного перебора всех ~120 вызовов `FindButtonByText` по одному не делал: проверены метод-обёртка и представительные вызовы каждого диапазона; диапазоны 13609–14493 и 15001–18289 отнесены к проверкам по границам методов (`RunUiRegression` 13491–14605, `RunPreGameRegression` 14881–18370), построчной сверкой не закрывал.
- Не проверял сравнения подписи вне паттернов брифа (например, через `Tag` со строкой-заголовком или `BandTitle`): поиск вёлся по паттернам брифа (`ButtonLabel`, `Content as string`, `.Content.ToString()`, `Text ==`, `StartsWith`) и по имени `FindButtonByText`.
- `tools/player_trial/GameChrome.cs` читал только точечно (1961 и `Gesture.SetAction` 2052): полной карты его внутренностей нет.
