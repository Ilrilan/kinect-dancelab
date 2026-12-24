# Факты для T111f5d2: кнопки с командами, события навигации

Дата: 24.12.2026. Разведка по коду tools/player_trial и src/DanceLab.Core/Flow. Только факты, файл:строка.

## 1. События видов, которые подписывает окно

Объявления: PreGameChrome.cs:900-1190 (около 50 событий Action), PreGameChrome.Settings.cs:114
(SettingsMethodToggled), GameChrome.cs:246-285 (EventHandler и Action события).

Подписки окна: MainWindow.cs:1614-1742 (preGame.*), MainWindow.cs:1748-1785 (game.*).
Подписок на события видов в tools/player_trial/Features/*.cs не найдено: единственный `+=`
там внутренний, ViewsFeature.cs:508 (button.Click += SwitchAngle), к событиям видов не относится.

Событие; объявление; кто вызывает; что зовёт обработчик окна. Сокращения: ПК = PreGameChrome,
МВ = MainWindow.

- RecordOpened; ПК.cs:900; ПК.Profiles.cs:514 (карточка записи попытки), ПК.Styles.cs:326-327 (карточка первой записи); МВ.cs:1655 → OpenRecord(ResolveTake(seq)).
- TakeSelected; ПК.cs:903; ПК.Card.cs:342 (выбор исполнения на карточке); МВ.cs:1656 → OpenRecord(seq).
- StartRequested; ПК.cs:906; ПК.Card.cs:254 («Старт» карточки); МВ.cs:1658 → StartFromCard().
- SpeedSelected; ПК.cs:909; ПК.Card.cs:240; МВ.cs:1667 → speedSlider.Value = v.
- LibraryRequested; ПК.cs:912; ПК.Navigation.cs:281 («‹ Записи»); МВ.cs:1657 → preGame.Show(PreGameScreen.Records).
- PreviewWatchSelected; ПК.cs:915; ПК.Card.cs:374 («Посмотреть»); МВ.cs:1663 → StartPreview.
- PreviewDanceSelected; ПК.cs:918; ПК.Card.cs:375 («Сразу танцевать»); МВ.cs:1664 → ShowPreGame(false); StartAttempt().
- PreviewDoneDanceSelected; ПК.cs:922; ПК.Card.cs:400 («Танцевать»); МВ.cs:1665 → ShowPreGame(false); StartAttempt().
- PreviewDoneLibrarySelected; ПК.cs:925; ПК.Card.cs:401 («К трекам»); МВ.cs:1666 → BackToLibrary().
- ProfileOpened; ПК.cs:928; ПК.cs:1299 (кнопка шапки), ПК.Login.cs:770, 817; МВ.cs:1676 → OpenProfiles().
- ProfileClosed; ПК.cs:931; ПК.Navigation.cs:294, ПК.Profiles.cs:946, ПК.Login.cs:829 («Отмена»); МВ.cs:1677 → CloseProfiles.
- RitualRequested; ПК.cs:934; ПК.Profiles.cs:748 («Перезаписать мерки»); МВ.cs:1690 → лямбда входа в перезапись.
- LoginAccepted; ПК.cs:937; ПК.Login.cs:765 («Это я»); МВ.cs:1678 → лямбда входа.
- ProfileCreated; ПК.cs:940; ПК.Profiles.cs:1008; МВ.cs:1732 → CreateProfile(name, color).
- ProfileEdited; ПК.cs:943; ПК.Profiles.cs:1003; МВ.cs:1733 → EditProfile(id, name, color).
- ProfileSelected; ПК.cs:946; ПК.Profiles.cs:397; МВ.cs:1734 → SelectProfile(id).
- ProfileDeleted; ПК.cs:949; ПК.Profiles.cs:905; МВ.cs:1735 → DeleteProfile(id).
- DebugRequested; ПК.cs:952; ПК.cs:1306 (шестерёнка шапки); МВ.cs:1614 → SetUiMode(UiMode.Debug).
- RecommendationOpened; ПК.cs:956; ПК.Profiles.cs:576 (карточка рекомендации); МВ.cs:1740 → OpenRecord(ResolveTake(seq)).
- RecommendSectionShown; ПК.cs:960; ПК.Profiles.cs:586; МВ.cs:1741 → AdvisorOnSectionShown.
- ScreenShown; ПК.cs:964; ПК.Navigation.cs:261; МВ.cs:1742 → OnPreGameScreenShown.
- DuoPlayRequested; ПК.cs:967; ПК.cs:1640 (кнопка «играть вдвоём»); МВ.cs:1695 → EnterDuo.
- DuoSoloRequested; ПК.cs:970; ПК.cs:1635-1637 (кнопки мест); МВ.cs:1696 → EnterSolo.
- DuoSlotAccepted; ПК.cs:974; ПК.Login.cs:561 («Это я» места); МВ.cs:1697 → AcceptDuoSlot.
- DuoSlotProfile; ПК.cs:978; ПК.Login.cs:562, 566; МВ.cs:1698 → OpenDuoSlotProfiles.
- DuoSlotNewProfile; ПК.cs:982; ПК.Login.cs:567; МВ.cs:1699 → OpenDuoSlotNewProfile.
- DuoJoinRequested; ПК.cs:986; ПК.Login.cs:824 («Войти вдвоём»); МВ.cs:1701 → SwitchLoginMode(toDuo: true).
- DuoConfirmRequested; ПК.cs:990; ПК.Login.cs:747 и ПК.cs:1646; МВ.cs:1702 → SwitchLoginMode(toDuo: true).
- DuoDeclineRequested; ПК.cs:994; ПК.Login.cs:752 и ПК.cs:1649; МВ.cs:1703 → лямбда отказа.
- DuoAnswerRequested; ПК.cs:999; ПК.Login.cs:528, 533 (да/нет); МВ.cs:1700 → ApplyDuoAnswer(null, yes).
- PlayersCountSelected; ПК.cs:1002; ПК.Card.cs:274-275 («Один»/«Вдвоём»), ПК.Login.cs:847; МВ.cs:1731 → SetPlayersCount.
- ViewCameraSelected; ПК.cs:1006; ПК.Camera.cs:125; МВ.cs:1668 → PickCardView.
- ViewsCountSelected; ПК.cs:1010; ПК.Camera.cs:93; МВ.cs:1669 → SetViewsCount.
- SecondViewSelected; ПК.cs:1014; ПК.Camera.cs:128; МВ.cs:1670 → PickSecondView.
- VoiceToggled; ПК.cs:1131; ПК.cs:1285 (кнопка микрофона); МВ.cs:1651 → ToggleVoice.
- TutorialRequested; ПК.cs:1134; ПК.Menu.cs:46 («Обучение»); МВ.cs:1645 → OpenTutorialFromHeader.
- TutorialSkipRequested; ПК.cs:1137; ПК.cs:1731 («Пропустить»); МВ.cs:1646 → FinishTutorial.
- TutorialSpeakerToggled; ПК.cs:1190; ПК.cs:1296 (кнопка звука); МВ.cs:1647 → ToggleTutorialSpeaker.
- SceneCheckSkipped; ПК.cs:1141; ПК.SceneCheck.cs:209 («Позже»); МВ.cs:1648 → SkipSceneCheck.
- SceneParamsRequested; ПК.cs:1145; ПК.Menu.cs:48; МВ.cs:1708 → лямбда Show/подготовка.
- SceneParamsSaveRequested; ПК.cs:1149; ПК.SceneParams.cs:272 («Сохранить»); МВ.cs:1713 → ApplySceneParamsSave.
- SceneSetupRequested; ПК.cs:1153; ПК.Menu.cs:47, ПК.SceneCheck.cs:214, ПК.SceneParams.cs:134; МВ.cs:1714 → StartSceneSetup.
- Scene3dRequested; ПК.cs:1157; ПК.Menu.cs:49; МВ.cs:1715 → OpenScene3d.
- SettingsRequested; ПК.cs:1161; ПК.Menu.cs:50; МВ.cs:1716 → preGame.Show(PreGameScreen.Settings).
- SettingsHoldStepRequested; ПК.cs:1165; ПК.Settings.cs:140, 145 («−»/«+»); МВ.cs:1717 → ApplyTuning(tuning.StepHold(steps)).
- SettingsMethodToggled; ПК.Settings.cs:114; ПК.Settings.cs:228 (включатель способа); МВ.cs:1718 → ApplyMethodToggle.
- SceneSetupNext; ПК.cs:1169; ПК.SceneSetup.cs:301 («Дальше ›»); МВ.cs:1719 → GoSceneSetupNext.
- SceneSetupReady; ПК.cs:1173; ПК.SceneSetup.cs:323 («Готов»); МВ.cs:1720 → GoSceneSetupReady.
- SceneSetupRetry; ПК.cs:1176; ПК.SceneSetup.cs:335 («Повторить показ»); МВ.cs:1721 → RestartSceneSetupShow.
- SceneSetupRestart; ПК.cs:1179; ПК.SceneSetup.cs:347 («Повторить настройку»); МВ.cs:1722 → RestartSceneSetup.
- SceneSetupKeep; ПК.cs:1183; ПК.SceneSetup.cs:352 («Сохранить как есть»); МВ.cs:1723 → KeepSceneSetupAsIs.
- SceneSetupFinishRequested; ПК.cs:1187; ПК.SceneSetup.cs:366; МВ.cs:1724 → лямбда завершения.

GameChrome (ГХ = GameChrome.cs, МВ = MainWindow.cs):

- PlayClick, RestartClick, AttemptClick, CameraMenuClick, DebugClick; ГХ.cs:246; источники: BottomBand.cs:103, 108, 112, 159 и TopBand.cs:122, пересылка ГХ.cs:321-322, 334-337; обработчики: МВ.cs:1748-1753, 1763 (PlayClick → userInput.Press(Targets.PlayPause, Pointer); RestartClick → Submit(Restart); AttemptClick → Submit(Start); DebugClick → SetUiMode(Debug); CameraMenuClick → Press(Targets.PauseCameraScreen)).
- BackClick; ГХ.cs:249; TopBand.cs:129, пересылка ГХ.cs:322; МВ.cs:1754 → Submit(ToTracks).
- PauseResumeClick, PauseRestartClick, PauseCameraClick, PauseBackClick; ГХ.cs:253; кнопки «Продолжить», «Сначала», «Ракурс», «К трекам» ГХ.cs:710-713; МВ.cs:1769-1772 (Resume; Restart; Press(PauseCameraScreen); ToTracks).
- PauseCameraPicked; ГХ.cs:258; пересылка ГХ.cs:309; МВ.cs:1778 → Press(Targets.PauseCamera("c"+NN)).
- PauseSecondPicked; ГХ.cs:263; ГХ.cs:310; МВ.cs:1779 → Press(Targets.PauseSecond(number)).
- PauseViewsCountSelected; ГХ.cs:268; ГХ.cs:311; МВ.cs:1780 → Press(Targets.PauseViewsCount(count)).
- PauseViewsScreenClick, PauseSecondRowClick, PauseMainRowClick, PauseScreensCloseClick, PauseViewsCloseClick; ГХ.cs:276-277, пересылка ГХ.cs:312-316; МВ.cs:1781-1785 → Press(Targets.PauseViewsScreen / PauseSecondRow / PauseMainRow / PauseScreensClose / PauseViewsClose).
- FinalRetryClick, FinalCloseClick; ГХ.cs:279; кнопки «Старт», «К трекам» финала ГХ.cs:644-645; МВ.cs:1751-1752 (Retry; ToTracks).
- PreviewStopClick; ГХ.cs:283; BottomBand.cs:120, пересылка ГХ.cs:338; МВ.cs:1773 → Press(Targets.StopPreview).
- SpeedSelected, ZoomSelected; ГХ.cs:285; BottomBand.cs:146 (сегменты скорости), ZoomControl ГХ.cs:331; МВ.cs:1764-1765 → speedSlider.Value / zoomSlider.Value.

События, которых окно не подписывает: не нашёл; все события из списков объявлений имеют
подписку в MainWindow.cs. Отдельно: пересылки внутри вида (ГХ.cs:309-316, 321-322, 331-339)
это цепочки от внутренних источников вида к событиям вида, не подписки окна.

## 2. Нажатия кнопок

BandItem: объявление tools/player_trial/BandItem.cs:13, это internal readonly struct (не класс);
конструкторы BandItem.cs:15 (текст + Action? click + selected + isTarget) и BandItem.cs:26
(вариант с содержимым View для двухстрочных кнопок «Ракурса», S146).

Кнопки через new BandItem по файлам (grep -c "new BandItem", без Regression):
CameraRowsBuilder.cs: 6; PreGameChrome.Profiles.cs: 15; PreGameChrome.SceneCheck.cs: 3;
PreGameChrome.SceneSetup.cs: 7; PreGameChrome.Styles.cs: 4; PreGameChrome.SceneParams.cs: 8;
PreGameChrome.Settings.cs: 2; PreGameChrome.Menu.cs: 6; PreGameChrome.Card.cs: 13. Итого 64.

Как клик BandItem доходит до кода: Band.SetBand(bool, params BandItem[]) Band.cs:95; в
Band.cs:134 button.Click += (s, e) => click() и Band.cs:135 Gesture.SetAction(button, click):
прямой вызов Action из BandItem.Click, событие вида не поднимается.

Кнопки, созданные иначе (через поля и события вида):
- BottomBand.cs: play/restart/attempt/camera/previewStop кнопки-поля, события из BottomBand.cs:103, 108, 112, 159, 120; сегменты скорости BottomBand.cs:146 (SpeedSelected).
- TopBand.cs: debugButton:122, backButton:129.
- GameChrome.cs: кнопки паузы и финала из кортежей (Text, Event): ГХ.cs:644-645 (финал), 710-713 (пауза).
- Логин: GameStyle.MakeSecondaryButton ПК.Login.cs:817-829; MakeDuoSlotButton ПК.Login.cs:561-567.
- Профили: MakeRowCard ПК.Profiles.cs:514, 576, 636.
- Настройки: включатель ПК.Settings.cs:237.
- Шапка PreGame: кнопки ПК.cs:1285-1306; duo-кнопки ПК.cs:1635-1649.
- Features: ViewsFeature.cs:508 (кнопка ракурса, Click += SwitchAngle).

`new Button` в .cs вне Regression: совпадений не нашёл (grep -c "new Button" дал пусто);
XAML-файлов в tools/player_trial нет (find *.xaml пусто): всё окно строится кодом.

Идентификатор цели (attached property): Gesture.Action объявлен Gesture.cs:12-13
(DependencyProperty.RegisterAttached "Action", typeof(Action)), SetAction Gesture.cs:20.
Применения Gesture.SetAction (7): ContentRows.cs:167, Band.cs:135, PauseBandLayout.cs:79,
ПК.Login.cs:851, ПК.Profiles.cs:636, ПК.Settings.cs:237, ПК.Styles.cs:327.
Объявленная команда на элементе: FlowDecl.SetKind встречается в 3 местах (вне Regression):
GameChrome.NoButton.cs:55 (CommandKind.Cancel), ПК.Navigation.cs:428 (Cancel),
ПК.cs:1265 (backButton, CommandKind.Back, «назад» шапки, T111f2c2). FlowDecl.SetTarget вне
этих мест не нашёл в видах.

Реестр целей src/DanceLab.Core/Flow/Targets.cs:15 (public static class Targets): константы
PlayPause:18, PauseCameraScreen:21, PauseViewsScreen:24, PauseSecondRow:27, PauseMainRow:30,
PauseScreensClose:33, PauseViewsClose:36, StopPreview:39; префиксы PauseCameraPrefix:42
(PauseCamera:cNN), PauseSecondPrefix:45 (PauseSecond:n), PauseViewsCountPrefix:48
(PauseViewsCount:n), CameraPrefix:51 (Camera:cNN); строители PauseCamera():54, PauseSecond():60,
PauseViewsCount():66, Camera():72; разбор AfterColon():80, Number():88.

## 3. Путь нажатия мышью сегодня

PointerInput: tools/player_trial/Input/PointerInput.cs:17 (internal sealed class, IDisposable).
Конструктор PointerInput(UIElement root, UserInput input): PointerInput.cs:24; подписка
root.AddHandler(Button.ClickEvent, handler, handledEventsToo: true): PointerInput.cs:29.
Обработка OnClick: PointerInput.cs:35-52: если e.OriginalSource is Button (строка 37) и у
кнопки есть FlowDecl.GetKind(button) (строка 39), то для CommandKind.Press
input.Press(FlowDecl.GetTarget(button), FlowSource.Pointer) (строки 42-44), для других видов
input.Submit(new FlowCommand(kind.Value, null, FlowSource.Pointer)) (строки 47-48). Кнопка без
объявленной команды не подаёт ничего, её обработчики работают как раньше (PointerInput.cs:6-7).

Создание в окне: MainWindow.cs:1642 pointerInput = new PointerInput(this, userInput);
userInput = new UserInput(...) MainWindow.cs:1624-1637: раковина coordinator.Handle (1625),
маршалер в поток интерфейса (1626-1636, Dispatcher.BeginInvoke), inputOptions (1637);
machine = new FlowMachine(PlayerFlow.Table, FlowState.PreGame(PreGameScreen.Login))
MainWindow.cs:1620. UserInput: tools/player_trial/Input/UserInput.cs:13; Press(targetId,
source): UserInput.cs:49-57 → Submit(Press, targetId, source); Submit: UserInput.cs:64-75,
события попытки разрешены только от FlowSource.Program (строки 66-71, список 78-85).

Общий обработчик кликов: MainWindow.cs:1083-1095, EventManager.RegisterClassHandler на
typeof(ButtonBase) для ButtonBase.ClickEvent, один раз на процесс (флаг clickHandlerRegistered,
строки 1083-1085); делает только journal.Input("click", ElementLabels.Label(button)) для окна
MainWindow (строки 1089-1093), то есть пишет клик в журнал, имя из Name или текста Content
(комментарий строки 1080).

## 4. Строки Press в таблице переходов

Совпадения CommandKind.Press (grep по src/DanceLab.Core/Flow) есть только в четырёх файлах:
PlayerFlow.PlayPause.cs, PlayerFlow.PlayScreens.cs, PlayerFlow.PlayStart.cs, PlayerFlow.Play.cs
и в механике FlowMachine.cs. Формат: файл:строка; шаг; цель; действие; условие.

PlayerFlow.PlayPause.cs, строка шага Paused (22-32):
- :24 Paused; PlayPause; клетка ResumeCell (действие внутри помощника ResumeCell, тело не читал); нет.
- :28 Paused; PauseCameraScreen; "PauseCameraOpen" на PauseCamera+"*"; When(PlayGuards.GameUi).
- :30 Paused; CameraPrefix; "SwitchAngle" на Paused+"*"; нет.
- :31 Paused; PauseViewsCountPrefix; "PauseViewsCount" на Paused+"*"; нет.
Строка шага PauseMenu (33-43):
- :35 PauseMenu; PlayPause; ResumeCell; нет.
- :39 PauseMenu; PauseCameraScreen; "PauseCameraOpen" на PauseCamera+"*"; When(PlayGuards.GameUi).
- :41 PauseMenu; PauseViewsCountPrefix; "PauseViewsCount" на PauseMenu+"*"; нет.
- :42 PauseMenu; CameraPrefix; "SwitchAngle" на PauseMenu+"*"; нет.

PlayerFlow.PlayScreens.cs, строка шага PauseCamera (21-40):
- :27 PauseCamera; PlayPause; ResumeCell; нет.
- :31 PauseCamera; PauseViewsScreen; "PauseViewsOpen" на PauseViews+"*"; нет.
- :32 PauseCamera; PauseMainRow; "PauseMainRow" на PauseCamera+"*"; нет.
- :33 PauseCamera; PauseCameraPrefix; PauseAngleCell (ветви не дочитаны, определение Play.cs:172); нет.
- :34 PauseCamera; PauseSecondPrefix; "PauseSecondView" на PauseCamera+"*"; нет.
- :35 PauseCamera; PauseViewsCountPrefix; "PauseViewsCount" на PauseCamera+"*"; нет.
- :36 PauseCamera; PauseScreensClose; "PauseCameraClose" на PauseMenu+"*"; нет.
- :37 PauseCamera; CameraPrefix; PauseAngleCell; нет.
Строка шага PauseViews (41-52):
- :44 PauseViews; PlayPause; ResumeCell; нет.
- :48 PauseViews; PauseViewsCountPrefix; "PauseViewsCount" на PauseViews+"*"; нет.
- :49 PauseViews; PauseSecondRow; "PauseSecondRowOpen" на PauseCamera+"*"; нет.
- :50 PauseViews; PauseViewsClose; "PauseViewsClose" на PauseCamera+"*"; нет.
- :51 PauseViews; CameraPrefix; PauseAngleCell; нет.

PlayerFlow.PlayStart.cs:
- :28 WaitStartPose; CameraPrefix; "SwitchAngle" на WaitStartPose; нет (голосовой «ракурс N», редакция 4).
- :29 WaitStartPose; PauseViewsCountPrefix; "PauseViewsCount" на WaitStartPose; нет.
- :61 Preview; StopPreview; "PreviewEnd" на "PreGame.PreviewDone"; нет.

PlayerFlow.Play.cs, строители клеток (куда включены, поиск по именам не делал):
- :124 PauseCell: Choice(Press, PlayPause, When(PlayGuards.CarrierOpen, "Pause", PauseMenu)).
- :131 FinalPlayPauseCell: Choice(Press, PlayPause, When(CarrierMoving, "Pause", Final), When(CarrierAtEnd, "RestartFromEnd", Playing), When(CarrierOpen, "Resume", Final)).
- :167 PlayingPauseCameraCell: Choice(Press, PauseCameraScreen, When(CameraScreensOnPlay, "PauseAndOpenPauseCamera", PauseCamera)).
- :172-173 PauseAngleCell(kind, target, screenStep): определение, начало Choice; хвост ветвей не читал.
- :235 ключ строки: new FlowKey(cell.Kind, cell.Kind == Press ? cell.Target : null).

Механика: FlowMachine.cs:50 (ключ строки для Press включает цель), :96 (Press без цели не
матчится), :107 (составная цель сравнивается по префиксу до двоеточия).

Где строк Press нет вовсе: во всех остальных файлах Flow (grep): PlayerFlow.cs,
PlayerFlow.Screens.cs, Screens.cs, PlaySteps.cs, PlayGuards.cs, FlowModel.cs. Значит, на всех
экранах до игры (PreGame-строки, файл PlayerFlow.Screens.cs) строк Press нет.

## 5. Что непонятно

1. ResumeCell(CommandKind, Targets.PlayPause): тело помощника не читал, поэтому точное
действие и условия строки Press PlayPause на шагах Paused, PauseMenu, PauseCamera, PauseViews
(PlayPause.cs:24, 35; PlayScreens.cs:27, 44) по коду не восстановлены.
2. PauseAngleCell: определение Play.cs:172-173 обрывается на начале Choice; хвост ветвей
(действия и условия для PauseCameraPrefix и CameraPrefix) не читал.
3. На кнопках нижней полосы и паузы нет FlowDecl.SetKind (grep дал только 3 места: NoButton,
«нет» навигации, «назад» шапки), их команды подаются обработчиками окна МВ.cs:1748-1785;
являются ли кнопки полосы кандидатами на перенос под PointerInput, по коду не читается.
4. Gesture.SetAction ведёт Action вида, FlowDecl.SetKind ведёт команду таблицы: на Band-кнопках
PreGame есть только SetAction; есть ли у жеста путь в таблицу на экранах до игры, по
прочитанным файлам однозначно не видно (GestureInput.cs не входил в перечень брифа).
5. BandItem.IsTarget = false обещает Tag «no-gesture» (BandItem.cs:44), но строку установки Tag
в Band.cs я не читал; где именно ставится Tag, не проверено.
