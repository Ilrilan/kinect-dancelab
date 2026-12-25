# Разведка T111f7i: проверки читают виды напрямую

Дата: 2026-12-26

### 1. Поверхность IGameChecks

Интерфейс: `tools/player/Regression/GameChecks.cs:16-32`, пространство DanceLab.Player, internal. Членов 4, все void, все писатели (членов на чтение нет; комментарий в файле, строки 4-5 и 14: чтение состояния водителями остаётся прямым, члены только на запись без логики).

| член | сигнатура | объявление | что пишет | реализация (явная, в окне) |
|---|---|---|---|---|
| StagePlay | void StagePlay(string step) | GameChecks.cs:22 | шаг хода попытки | MainWindow.Play.cs:249 |
| SetMediaOk | void SetMediaOk(bool value) | GameChecks.cs:25 | флаг «носитель открыл файл» | MainWindow.Media.cs:91 |
| SetMusicEnded | void SetMusicEnded(bool value) | GameChecks.cs:28 | флаг «конец файла музыки» | MainWindow.Media.cs:92 |
| SetGesturesFrozen | void SetGesturesFrozen(bool value) | GameChecks.cs:31 | флаг «часы жестов стоят» | MainWindow.Input.cs:205 |

Окно реализует интерфейс, объявления в трёх частях: MainWindow.Play.cs:38, MainWindow.Media.cs:21, MainWindow.Input.cs:35. Доступ водителей: свойство `Checks => this` (GameChecks.cs:38).

Потребители (строки с обращением через `Checks.`, по файлам; папки Regression/ и Shots/, без bin и obj):

| файл | обращений |
|---|---|
| Shots/GameScreenShots.cs | 12 |
| Shots/TourSteps.cs | 7 |
| Shots/TourRunner.cs | 4 |
| Regression/PreGameHistoryAttemptsRegression.cs | 4 |
| Regression/MusicShortWavRegression.cs | 3 |
| Shots/PreGameShots.cs | 3 |
| Regression/CatalogCameraRegression.cs | 2 |
| Regression/MediaRegression.cs | 2 |
| Regression/PreGamePlaybackRegression.cs | 2 |
| Regression/UiRegression.cs | 2 |
| Regression/CatalogRegression.cs | 1 |
| Regression/DuoPlaySoloRegression.cs | 1 |
| Regression/DuoPlayStartRegression.cs | 1 |
| Regression/DuoPlayerLossRegression.cs | 1 |
| Regression/DuoNoVideoRegression.cs | 1 |
| Regression/PreGameUiChecks.cs | 1 |
| Regression/RegressionChecks.cs | 1 |
| Shots/TourBitmapChecks.cs | 1 |

Итого около 50 обращений в 18 файлах (18 Regression + 5 Shots, счёт по строкам). Всего файлов .cs в папках: 90.

### 2. Прямые чтения видов по текстовым вхождениям имён типов

Мои счётчики (подстрочные вхождения, папки Regression/ и Shots/, без bin и obj) против чисел аудита:

| тип | аудит (файлы, вхождения) | моё: Reg | моё: Shots | чистые обращения к виду |
|---|---|---|---|---|
| PreGameChrome | 13 и 45 | 45 / 13 файлов | 0 / 0 | 39 статических членов + 6 уточнителей в using-псевдонимах |
| DuoSlotButtons | 6 и 12 | 12 / 6 | 0 / 0 | 0: все 12 вхождений внутри 6 строк using-псевдонимов |
| GameStyle | 3 и 5 | 18 / 8 | 0 / 0 | 5 вхождений / 3 файла (GameStyle.AccentColor) |
| GameChrome | 1 и 3 | 48 / 14 | 1 / 1 | 3 вхождения / 1 файл (GameChrome.StopPoseSecondsLeft) |
| GhostCanvas | 2 и 2 | 0 / 0 | 2 / 2 | 0 чтений: параметр помощника и комментарий |
| PlayArea | 1 и 1 | 12 / 3 | 0 / 0 | 1 вхождение / 1 файл (PlayArea.Layout) |

Числа аудита по PreGameChrome, DuoSlotButtons, GhostCanvas совпадают с подстрочными; по GameStyle, GameChrome, PlayArea совпадают только с «чистыми» обращениями. Разница объясняется вложенными подстроками: «GameChrome» внутри «PreGameChrome», «GameStyle» внутри имён классов-сегментов (PreGameStylesRecordsRegression и др.), «PlayArea» внутри имени помощника проверок InPlayArea и контейнера hudShell.PlayAreaHost, «GameChrome» внутри метода окна UpdateGameChrome (Shots/GameScreenShots.cs:87).

Таблица чистых вхождений (тип, член, места, что делает проверка, есть ли член IGameChecks с тем же):

| тип | член | места (file:line) | что делает проверка | в IGameChecks |
|---|---|---|---|---|
| PreGameChrome | SceneSetupStep (enum, 24) | PreGameSceneSetupAccuracyRegression.cs:74,103,143,175,200,210,225; PreGameSceneSetupAnswersRegression.cs:58,91,102,118,142,206,229,234; PreGameSceneSetupEntryRegression.cs:72,88,103,119,140; PreGameSceneSetupPointsRegression.cs:54,174; PreGameSceneDemos.cs:142,146 | сверяет шаг настройки сцены (window.preGame.SetupStep) с ожидаемым шагом в Assert и условиях ожидания | нет |
| PreGameChrome | SettingsMethod (enum, 12) | UiSettingsRegression.cs:48,63,78,87,88,89,90,99,111,112,113,114 | находит кнопку способа настроек по имени и кликает её (RaiseEvent Button.ClickEvent) или убеждается в отсутствии | нет |
| PreGameChrome | SettingsConfirmMethodsError (текст, 1) | UiSettingsRegression.cs:101 | сверяет текст ошибки настроек с константой вида | нет |
| PreGameChrome | MethodRows (список, 1) | UiSettingsRegression.cs:55 | перебирает строки способов и требует кнопку для каждой | нет |
| PreGameChrome | DanceRefTitle (стат. метод, 1) | PreGameDemoHistoryRegression.cs:171 | строит ожидаемый заголовок записи для сверки в истории | нет |
| PreGameChrome | уточнитель псевдонима (6) | CaptureRegression.cs:31, CatalogRegression.cs:31, MusicRegression.cs:35, MediaRegression.cs:31, PreGameRegression.cs:31, UiRegression.cs:31 | using DuoSlotButtons = DanceLab.Player.PreGameChrome.DuoSlotButtons; сам псевдоним в папках не используется | нет |
| GameStyle | AccentColor (стат., 5) | CatalogUi.cs:119; PreGameUiChecks.cs:160; PreGameVoiceSpeedAngleRegression.cs:68,124,145 | сверяет цвет фона кнопки с акцентным цветом (признак выбранной кнопки) | нет |
| GameChrome | StopPoseSecondsLeft (стат. метод, 3) | UiStopPosePauseRegression.cs:87,93,94 | сверяет window.game.StopPoseHoldSeconds с расчётом остатка удержания | нет |
| PlayArea | Layout (стат. метод, 1) | DuoLoginConfirmRegression.cs:75 | считает ожидаемый размер области от габаритов hudShell.PlayAreaHost для сверки раскладки | нет |
| GhostCanvas | тип в подписи (1) | Shots/TourTsvRow.cs:28 | параметр `GhostCanvas ghost` у помощника строки тура, чтения элемента нет | нет |
| GhostCanvas | упоминание в комментарии (1) | Shots/TourSteps.cs:130 | пояснение задержки диспетчера до снимка | нет |
| DuoSlotButtons | псевдонимы (6 строк, 12 вхождений) | см. выше | чтений нет | нет |

Член IGameChecks, дающий то же, отсутствует для всех строк: все 4 члена интерфейса писатели (void), читающих членов нет (GameChecks.cs:14, 16-32).

### 3. Сводка по членам видов

Виды держат поля окна: `internal readonly PreGameChrome preGame` (MainWindow.Startup.cs:186) и `internal readonly GameChrome game` (MainWindow.Input.cs:233). Основной объём чтений идёт через эти поля и текстово не содержит имён типов, поэтому в раздел 2 не попал. Счёт по подстрокам `preGame.`, `game.`, `hudShell.` в Regression/ и Shots/ (без bin и obj). Членов IGameChecks на чтение нет, поэтому колонка одна: нет.

Итог: обращений preGame.* 1379 в 49 файлах, различных членов 102; game.* 248 в 17 файлах; hudShell.* 9 (PlayRoot 7, PlayAreaHost 2, один файл). Члены вида с префиксом Set*/Show*/Turn*/GoBack/ OpenPauseCamera: вызовы методов вида (запись/навигация), не чтения.

#### Члены PreGameChrome через window.preGame

| член | вхождений | файлов | в IGameChecks |
|---|---|---|---|
| preGame.BandCount | 10 | 2 | нет |
| preGame.CameraButtonCount | 10 | 2 | нет |
| preGame.CameraPositions | 3 | 1 | нет |
| preGame.CanTurnBackward | 4 | 1 | нет |
| preGame.CanTurnForward | 3 | 1 | нет |
| preGame.CardTitles | 11 | 3 | нет |
| preGame.CurrentGenre | 4 | 3 | нет |
| preGame.CurrentScreen | 382 | 44 | нет |
| preGame.CurrentTutorialStep | 18 | 1 | нет |
| preGame.DiagonalButtonTitles | 4 | 2 | нет |
| preGame.GestureRoot | 106 | 27 | нет |
| preGame.GoBack | 11 | 5 | нет |
| preGame.HeaderText | 22 | 8 | нет |
| preGame.HistoryPage | 4 | 1 | нет |
| preGame.HistoryRowButtons | 2 | 1 | нет |
| preGame.HistoryRowTexts | 7 | 1 | нет |
| preGame.LoginDuoConfirmButton | 3 | 1 | нет |
| preGame.LoginDuoConfirmHeading | 3 | 1 | нет |
| preGame.LoginDuoConfirmNote | 3 | 1 | нет |
| preGame.LoginDuoConfirmOffer | 17 | 1 | нет |
| preGame.LoginDuoDeclineButton | 3 | 1 | нет |
| preGame.LoginDuoLeftLine | 18 | 4 | нет |
| preGame.LoginDuoLeftSoloButton | 1 | 1 | нет |
| preGame.LoginDuoMode | 28 | 3 | нет |
| preGame.LoginDuoPlayButton | 24 | 4 | нет |
| preGame.LoginDuoRightLine | 51 | 4 | нет |
| preGame.LoginNoteText | 6 | 1 | нет |
| preGame.LoginStep | 4 | 2 | нет |
| preGame.MarkedProfileCard | 2 | 1 | нет |
| preGame.MenuSettingsButton | 2 | 1 | нет |
| preGame.NextUpRowButtons | 3 | 1 | нет |
| preGame.PlayersOneButton | 9 | 3 | нет |
| preGame.PlayersTwoButton | 10 | 4 | нет |
| preGame.PreviewOfferRoot | 5 | 3 | нет |
| preGame.ProfileCancelButtonElement | 3 | 3 | нет |
| preGame.ProfileCardButton | 1 | 1 | нет |
| preGame.ProfileCardNames | 2 | 1 | нет |
| preGame.ProfilePlateText | 5 | 2 | нет |
| preGame.ProfileStatusText | 2 | 1 | нет |
| preGame.RecommendRowTexts | 11 | 2 | нет |
| preGame.RecordCameraButton | 5 | 1 | нет |
| preGame.RecordOfType | 1 | 1 | нет |
| preGame.RecordStatusText | 20 | 6 | нет |
| preGame.RecordsPage | 26 | 4 | нет |
| preGame.RecordsPageCount | 12 | 4 | нет |
| preGame.Root | 125 | 24 | нет |
| preGame.Scene3dCanvas | 10 | 1 | нет |
| preGame.Scene3dCaptionVisibility | 2 | 1 | нет |
| preGame.SceneCheckCounterText | 4 | 2 | нет |
| preGame.SceneCheckLaterButton | 1 | 1 | нет |
| preGame.SceneCheckNoScreen | 2 | 1 | нет |
| preGame.SceneCheckOverTolerance | 4 | 1 | нет |
| preGame.SceneCheckResultText | 7 | 2 | нет |
| preGame.SceneCheckSetupButton | 2 | 2 | нет |
| preGame.SceneCheckViewRect | 3 | 3 | нет |
| preGame.SceneParamsText | 15 | 2 | нет |
| preGame.SceneSetupCounterText | 8 | 4 | нет |
| preGame.SceneSetupDoneButton | 4 | 3 | нет |
| preGame.SceneSetupHintText | 19 | 4 | нет |
| preGame.SceneSetupPassLineText | 4 | 2 | нет |
| preGame.SceneSetupPlaceRemainingText | 1 | 1 | нет |
| preGame.SceneSetupPlaceTitleText | 8 | 2 | нет |
| preGame.SceneSetupPointLineText | 6 | 1 | нет |
| preGame.SceneSetupResultText | 11 | 3 | нет |
| preGame.SelectedDiagonalButtonTitle | 6 | 1 | нет |
| preGame.SelectedSetupDiagonalStep | 4 | 1 | нет |
| preGame.SelectedStyleButtonTitle | 2 | 1 | нет |
| preGame.SetAdvice | 1 | 1 | нет |
| preGame.SetConfirmMethods | 1 | 1 | нет |
| preGame.SetGenre | 3 | 3 | нет |
| preGame.SetPageIndicator | 1 | 1 | нет |
| preGame.SetProfiles | 12 | 7 | нет |
| preGame.SetRecommendations | 1 | 1 | нет |
| preGame.SetRitual | 2 | 1 | нет |
| preGame.SetScene | 12 | 6 | нет |
| preGame.SetSceneCheckNoScreen | 4 | 1 | нет |
| preGame.SetSceneSetupStep | 1 | 1 | нет |
| preGame.SetVoice | 1 | 1 | нет |
| preGame.SettingsErrorText | 7 | 1 | нет |
| preGame.SettingsHoldValueText | 8 | 1 | нет |
| preGame.SettingsMethodButton | 14 | 1 | нет |
| preGame.SettingsMethodsForwardButton | 4 | 2 | нет |
| preGame.SettingsMinusButton | 1 | 1 | нет |
| preGame.SettingsPage | 4 | 1 | нет |
| preGame.SettingsPlusButton | 2 | 1 | нет |
| preGame.SetupStep | 37 | 5 | нет |
| preGame.Show | 33 | 17 | нет |
| preGame.ShowTutorial | 1 | 1 | нет |
| preGame.StatusLineText | 12 | 2 | нет |
| preGame.StyleButtonTitles | 7 | 1 | нет |
| preGame.StylesPage | 20 | 2 | нет |
| preGame.StylesPageCount | 3 | 2 | нет |
| preGame.TakeNextButton | 11 | 3 | нет |
| preGame.TakePrevButton | 11 | 4 | нет |
| preGame.TakesCount | 9 | 3 | нет |
| preGame.TurnPage | 8 | 3 | нет |
| preGame.TurnStylesPage | 6 | 4 | нет |
| preGame.TutorialCursorVisibility | 8 | 1 | нет |
| preGame.TutorialHoldText | 2 | 1 | нет |
| preGame.TutorialHoldVisibility | 2 | 1 | нет |
| preGame.TutorialPracticeButton | 8 | 1 | нет |
| preGame.TutorialTitleText | 14 | 1 | нет |

#### Члены GameChrome через window.game

| член | вхождений | файлов | в IGameChecks |
|---|---|---|---|
| game.Bottom | 15 | 6 | нет |
| game.CameraButtonElement | 11 | 4 | нет |
| game.CameraTextElement | 14 | 4 | нет |
| game.DuoColumnBig | 4 | 1 | нет |
| game.DuoColumnName | 6 | 1 | нет |
| game.FinalBandRoot | 4 | 2 | нет |
| game.FinalShown | 5 | 2 | нет |
| game.NoButton | 4 | 3 | нет |
| game.OpenPauseCamera | 1 | 1 | нет |
| game.Overlay | 12 | 3 | нет |
| game.PauseCameraCornerButton | 3 | 1 | нет |
| game.PauseCameraOpen | 20 | 2 | нет |
| game.PauseCameraPage | 6 | 1 | нет |
| game.PauseCameraPagesCount | 2 | 1 | нет |
| game.PauseCameraRoot | 4 | 1 | нет |
| game.PauseMenuRoot | 23 | 7 | нет |
| game.PauseViewsOpen | 18 | 2 | нет |
| game.PauseViewsRoot | 4 | 1 | нет |
| game.PrepareTextElement | 3 | 2 | нет |
| game.PreviewRoot | 4 | 1 | нет |
| game.ScorePlateElement | 5 | 2 | нет |
| game.SetPreview | 1 | 1 | нет |
| game.ShowCountdown | 1 | 1 | нет |
| game.StartGateHintText | 5 | 1 | нет |
| game.StartGateRoot | 6 | 1 | нет |
| game.StopPoseHoldSeconds | 5 | 1 | нет |
| game.StopPoseHoldVisible | 12 | 3 | нет |
| game.Top | 11 | 4 | нет |
| game.TrackTextElement | 2 | 1 | нет |
| game.ZoneHintElement | 15 | 1 | нет |
| game.ZoneScoreLine | 17 | 3 | нет |
| game.log | 1 | 1 | нет |
| game.md | 4 | 3 | нет |
| game.png | 1 | 1 | нет |

Примечание: game.md (4), game.png (1), game.log (1) не члены вида: совпадения подстроки в ссылках на файлы (например, pregame.md) в текстах и комментариях.

#### Члены HUD-оболочки через window.hudShell

| член | вхождений | файлов | в IGameChecks |
|---|---|---|---|
| hudShell.PlayRoot | 7 | 1 | нет |
| hudShell.PlayAreaHost | 2 | 1 | нет |

### 4. Спека: строки про IGameChecks и правила зависимостей проверок

specs/player/architecture.md:
- 101: код проверок и снимков (Regression/, Shots/) зависит от поверхности проверок и больше ни от чего внутреннего; поверхность, внутренний интерфейс IGameChecks, объявлен явно и узко: читать состояние автомата и виды, программный переход Jump, подать команду, подать позу жестам, прочитать тексты элементов (К2, К11, К12). Спека уже предполагает читающие члены поверхности (читать виды, читать тексты элементов): в интерфейсе их пока нет.
- 153 и 162: Jump единственная запись состояния автомата; программные переходы, снимки и водители проверок пишут состояние тем же методом.
- 268: код проверок, слушавший наблюдатели и писавший флаги напрямую, переводится на IGameChecks и Jump (К12).
- 278: поверхность проверок IGameChecks оправдана по принципу 5, отделяет чистые водители от нечистого состояния; члены только те, что зовут водители.
- 327, 329, 332: выполненные шаги T111f3-lite, T111f3, T111f5a2: флаги переехали в AttemptFeature, водители пишут состояние только через IGameChecks; 22 записи в шести водителях заменены на Checks.Set… (21.12.2026, 100fabd).
- 364: строка задачи T111f7i: проверки читают виды через IGameChecks (находка 5; сначала разведка и решение о ширине поверхности).
- 276: код проверок живёт в tools/player/Regression/, код снимков в tools/player/Shots/, в рабочих классах его нет.

specs/player/play-states.md:
- 31: в шаг Paused приходят только водители проверок (IGameChecks.StagePlay) и промежуточное состояние внутри StartAttempt.
- 300: перечень членов: StagePlay(step) ставит шаг попытке; SetMediaOk, SetMusicEnded, SetGesturesFrozen ставят данные попытки; установщики признаков хода сняты.

Комментарий в самом интерфейсе (GameChecks.cs:4-5): чтение состояния водителями остаётся прямым, отдельные задачи.

### 5. tests/, зовущиеся из папок проверок

- Файлов в tests/, которые зовутся из Regression/ или Shots/, не найдено: ни одного using тестового пространства имён в водителях нет (только DanceLab.Core.*, DanceLab.Voice, DanceLab.View, DanceLab.Capture и 6 псевдонимов DuoSlotButtons), поиск по именам LayoutFits и LoginBuild в папках проверок дал 0 обращений.
- Помощники LayoutFits* и LoginBuild живут в tests/DanceLab.View.Tests (67 файлов упоминают имена, определения в LayoutFits*.cs и LoginBuild.Helpers.cs): их зовут тесты, не водители проверок.
- Текстовые ссылки из папок проверок на tests/ только в комментариях: Regression/CaptureMath.cs:30 (tests/DanceLab.View.Tests/CaptureRegressTests.cs) и Shots/TourSteps.cs:67 (tests/DanceLab.View.Tests/TourStepsTests.cs).
- Обратное направление: IGameChecks в tests/DanceLab.View.Tests используют GameChecksTests.cs, AttemptStageTests.cs, AttemptFeatureTests.Final.cs, MainWindowPlayWiringTests.cs: тесты интерфейса, не чтение видов через него.

### Итоги разведки

Собрано: поверхность IGameChecks (4 писателя, 0 читателей, реализация в трёх частях MainWindow, около 50 обращений в 18 файлах водителей); все текстовые вхождения шести имён видов с классификацией (статические члены, псевдонимы, вложенные подстроки); полный агрегат чтений элементов через поля окна (preGame 1379 обращений, 102 члена, 49 файлов; game 248, hudShell 9); правила спеки со ссылками на строки.

Неверно или неточно в исходных данных: у IGameChecks 4 члена, не 5; числа аудита 3 и 5 (GameStyle), 1 и 3 (GameChrome), 1 и 1 (PlayArea) верны только для чистых обращений к типу, подстрочные счётчики выше (18/8, 48+1/14+1, 12/3); вхождения PreGameChrome 13 и 45 это статические члены вида и уточнители using-псевдонимов, а не чтения элементов; DuoSlotButtons 6 и 12 это 6 неиспользуемых using-псевдонимов, чтений нет; GhostCanvas 2 и 2 это параметр помощника и комментарий, чтений нет.

Пропущено (вне бюджета): построчная расписка 1636 обращений через window.preGame/window.game/window.hudShell (дан агрегат по членам); сверка рода каждого из 102+2 членов (свойство, метод, событие) с кодом видов; файлы окна MainWindow.* не входили в объём (по брифу только Regression/ и Shots/).

## Разбор ведущего (00:26 мск)

- Факты меняют масштаб находки 5: малые числа аудита (45, 12, 5, 3, 2, 1) считали только прямые упоминания типов видов; главный массив чтений идёт через поля окна: `window.preGame` 1379 обращений к 102 членам в 49 файлах, `window.game` 248 обращений, `window.hudShell` 9. У `IGameChecks` четыре члена-писателя и ни одного читающего.
- Решение ведущего: массовый перевод около 1600 обращений за поверхность `IGameChecks` в этой серии не делается. Цена очень велика (сотни замен в 49 файлах водителей), поверхность стала бы шириной больше ста членов, а аудит уже отмечает широкие поверхности как запах; риск для водителей окна, которыми идёт итоговый прогон, высокий. Водители проверок окна по своему смыслу читают настоящее окно.
- Вопрос владельцу (записан в спеке рядом с T111f7i): считать водители проверок окна исключением из правила «проверки читают виды через `IGameChecks`» (они читают настоящее окно через его поля) или переводить их на поверхность отдельной серией. По умолчанию до ответа владельца код не меняется.
- Дешёвая часть находки: шесть неиспользуемых псевдонимов `using` для `DuoSlotButtons` в проверках снимаются задачей гигиены.
