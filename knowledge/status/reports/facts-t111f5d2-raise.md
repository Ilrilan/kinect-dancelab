# Факты: где строятся кнопки, поднимающие события видов (T111f5d2)

Дата: 24.12.2026

## Раздел 1. События preGame.*: объявление, точка вызова, элемент, экран, аргумент

Объявления всех событий: tools/player_trial/PreGameChrome.cs:900-1014 и 1131-1190; SettingsMethodToggled: PreGameChrome.Settings.cs:114. Типы аргументов взяты из объявлений. Экран: значение PreGameScreen и место его Show. Сокращения: ПК = PreGameChrome, МВ = MainWindow.

| Событие | Объявлено | Поднимается | Элемент | Текст | Экран (показ) | Аргумент |
|---|---|---|---|---|---|---|
| RecordOpened | ПК.cs:900 | ПК.Profiles.cs:514; ПК.Styles.cs:326-327 | кнопка-карточка MakeRowCard (ПК.Profiles.cs:624-638, TargetButtons.MakeTemplatedButton + Gesture.SetAction 636); карточка Border на «Записях» (ПК.Styles.cs:309-327, MouseLeftButtonDown + SetAction) | текст строки HistoryRowText (528); название записи (290) | History (ПК.Profiles.cs:416), Records (ПК.Styles.cs:98) | string seq |
| TakeSelected | ПК.cs:903 | ПК.Card.cs:342 (из StepTake 333) | кнопки полосы BandItem (ПК.Card.cs:285, 288) | «‹», «›» | Record (Navigation.cs:178 RebuildRecord; Show: Features/RecordCardFeature.cs:324) | string seq |
| StartRequested | ПК.cs:906 | ПК.Card.cs:254 | BandItem (ПК.Card.cs:258) | «Старт» | Record (там же) | нет |
| SpeedSelected | ПК.cs:909 | ПК.Card.cs:240 | BandItem ступени скорости (ПК.Card.cs:243, тексты RecordSpeedSteps, комментарий 232: «0,5x», «1x», «1,5x», «2x») | ступени скорости | Record (там же) | double |
| LibraryRequested | ПК.cs:912 | ПК.Navigation.cs:281 | не кнопка: GoBack с экрана Record, то есть шапка «‹ Назад» (ПК.cs:1262-1265, FlowDecl Back 1265) или покачивание | текст шапки по уровню (SetBreadcrumbs) | Record (там же) | нет |
| PreviewWatchSelected | ПК.cs:915 | ПК.Card.cs:374 | BandItem (373-375) | «Посмотреть» | PreviewOffer (RebuildPreviewOffer ПК.Card.cs:366; Show: RecordCardFeature.cs:382) | нет |
| PreviewDanceSelected | ПК.cs:918 | ПК.Card.cs:375 | BandItem (373-375) | «Сразу танцевать» | PreviewOffer (там же) | нет |
| PreviewDoneDanceSelected | ПК.cs:922 | ПК.Card.cs:400 | BandItem (399-401) | «Танцевать» | PreviewDone (RebuildPreviewDone ПК.Card.cs:392; Show: MainWindow.Startup.cs:276) | нет |
| PreviewDoneLibrarySelected | ПК.cs:925 | ПК.Card.cs:401 | BandItem (399-401) | «К трекам» | PreviewDone (там же) | нет |
| ProfileOpened | ПК.cs:928 | ПК.cs:1299; ПК.Login.cs:770; ПК.Login.cs:817 | шапка: плашка профиля profileButton (ПК.cs:1298-1302); вход: кнопки ряда AddLoginButton (Login.cs:833-838) | плашка профиля (имя или «Выбрать профиль»); «Выбрать профиль» (785, 794, 813, 817) | шапка на всех экранах до игры; Login (Show: Features/LoginFeature.cs:163) | нет |
| ProfileClosed | ПК.cs:931 | ПК.Navigation.cs:294 (GoBack Profiles); ПК.Profiles.cs:946 (CancelEditor); ПК.Login.cs:829 | шапка «‹ Назад» или покачивание; BandItem «Отмена» (ПК.Profiles.cs:765); кнопка ряда «Отмена» (Login.cs:829) | «‹ Назад»; «Отмена» | Profiles (Show: Features/ProfilesFeature.cs:145), ProfileEdit (ПК.Profiles.cs:149), Login в режиме перезаписи (LoginFeature.cs:163) | нет |
| RitualRequested | ПК.cs:934 | ПК.Profiles.cs:748 | BandItem (ПК.Profiles.cs:763) | «Перезаписать мерки» | ProfileEdit (ПК.Profiles.cs:149) | string? (id профиля) |
| LoginAccepted | ПК.cs:937 | ПК.Login.cs:765 | кнопка ряда GameStyle.MakePrimaryButton (Login.cs:779, 784, 805); также кивок HeadAnswer (778, 783) | «Это я» | Login (LoginFeature.cs:163) | нет |
| ProfileCreated | ПК.cs:940 | ПК.Profiles.cs:1008 (из SaveEditor) | BandItem (ПК.Profiles.cs:764) | «Сохранить» | ProfileEdit (ПК.Profiles.cs:149) | (string name, string colorHex) |
| ProfileEdited | ПК.cs:943 | ПК.Profiles.cs:1003 | тот же BandItem «Сохранить» (764) | «Сохранить» | ProfileEdit (там же) | (string id, string name, string colorHex) |
| ProfileSelected | ПК.cs:946 | ПК.Profiles.cs:397 | BandItem (ПК.Profiles.cs:413) | «Танцевать» | Profile (Show: Features/LoginFeature.cs:762) | string id |
| ProfileDeleted | ПК.cs:949 | ПК.Profiles.cs:905 | BandItem (ПК.Profiles.cs:919) | «Удалить» | ProfileDelete (ПК.Profiles.cs:211) | string id |
| DebugRequested | ПК.cs:952 | ПК.cs:1306 | шапка: headerGearButton GameStyle.MakeRoundButton (ПК.cs:1303, Tag no-gesture 1304) | «⚙» | шапка на всех экранах до игры | нет |
| RecommendationOpened | ПК.cs:956 | ПК.Profiles.cs:576 | кнопка-карточка MakeRowCard (624-638) | текст строки RecommendRowText (956-965) | NextUp (ПК.Profiles.cs:417) | string seq |
| RecommendSectionShown | ПК.cs:960 | ПК.Profiles.cs:586 | не кнопка: в RebuildNextUp при recommendations.Count > 0 (584-587) | нет | NextUp (там же) | нет |
| ScreenShown | ПК.cs:964 | ПК.Navigation.cs:261 | не кнопка: конец Show(screen) (Navigation.cs:95-261) | нет | все экраны до игры (Show единый вход) | PreGameScreen |
| DuoPlayRequested | ПК.cs:967 | ПК.cs:1640 | duoPlayButton GameStyle.MakePrimaryButton (ПК.cs:1638) | «Играть вдвоём» | Login, панель входа вдвоём (ПК.cs:1629-1659) | нет |
| DuoSoloRequested | ПК.cs:970 | ПК.cs:1635 (Left); ПК.cs:1637 (Right) | duoLeftSoloButton/duoRightSoloButton MakeSecondaryButton (ПК.cs:1634, 1636) | «Войти одному» | Login, панель вдвоём (там же) | PlayerSide |
| DuoSlotAccepted | ПК.cs:974 | ПК.Login.cs:561 | MakeDuoSlotButton (Login.cs:571-579) | «Это я» | Login, ряды мест вдвоём (Login.cs:553-569) | PlayerSide |
| DuoSlotProfile | ПК.cs:978 | ПК.Login.cs:562; ПК.Login.cs:566 | MakeDuoSlotButton (571-579) | «Выбрать профиль» | Login, ряды мест (там же) | PlayerSide |
| DuoSlotNewProfile | ПК.cs:982 | ПК.Login.cs:567 | MakeDuoSlotButton (571-579) | «Новый профиль» | Login, ряды мест (там же) | PlayerSide |
| DuoJoinRequested | ПК.cs:986 | ПК.Login.cs:824 | кнопка ряда MakeSecondaryButton (824) | «Войти вдвоём» | Login (Login.cs:820-825) | нет |
| DuoConfirmRequested | ПК.cs:990 | ПК.Login.cs:747 (кивок HeadAnswer 755); ПК.cs:1646 | duoConfirmButton MakePrimaryButton (ПК.cs:1644) | «Да, вдвоём» | Login, вопрос «Играем вдвоём?» (Login.cs:743-760) | нет |
| DuoDeclineRequested | ПК.cs:994 | ПК.Login.cs:752 (покачивание 755); ПК.cs:1649 | duoDeclineButton MakeSecondaryButton (ПК.cs:1647) | «Нет, один» | Login, тот же вопрос | нет |
| DuoAnswerRequested | ПК.cs:999 | ПК.Login.cs:528 (true); ПК.Login.cs:533 (false) | не кнопка: HeadAnswer VoiceYes/VoiceNo (Login.cs:526-536) | нет | Login, ответ голосом без места (524-536) | bool (yes) |
| PlayersCountSelected | ПК.cs:1002 | ПК.Card.cs:274 (1); ПК.Card.cs:275 (2); ПК.Login.cs:847 | BandItem (Card.cs:274-275); кнопка MakePlayersTarget (Login.cs:841-853, MakeTargetButton + SetAction 851) | «Один», «Вдвоём»; заголовок цели Login.cs:843 | Record при duoCardOn (Card.cs:272-276); Login, ряд числа игроков (Login.cs:839-840) | int (1 или 2) |
| ViewCameraSelected | ПК.cs:1006 | ПК.Camera.cs:125 | BandItem положения (CameraRowsBuilder.BuildBandItems, ПК.Camera.cs:121-131) | номер положения | Camera (Show: ПК.Camera.cs:97; Navigation.cs:288) | int (положение) |
| ViewsCountSelected | ПК.cs:1010 | ПК.Camera.cs:93 | BandItem (CameraRowsBuilder.BuildViewsItems, CameraRowsBuilder.cs:105-106) | «Один ракурс», «Два ракурса» | Views (Show: ПК.Camera.cs:129) | int (1 или 2) |
| SecondViewSelected | ПК.cs:1014 | ПК.Camera.cs:128 | BandItem положения второго ряда (ПК.Camera.cs:121-128) | номер положения | Camera, ряд второго ракурса (ПК.Camera.cs:119) | int (положение) |
| VoiceToggled | ПК.cs:1131 | ПК.cs:1285 | шапка: voiceButton (ПК.cs:1282-1286, Tag no-gesture) | микрофон, подсказка «Голосовые команды (V)» (1283) | шапка, после первого Show (1284) | нет |
| TutorialRequested | ПК.cs:1134 | ПК.Menu.cs:46 | BandItem (Menu.cs:44-51) | «Обучение» | Menu (RebuildMenu Navigation.cs:168-169; Show: LoginFeature.cs:625 и др.) | нет |
| TutorialSkipRequested | ПК.cs:1137 | ПК.cs:1731 | TargetButtons.MakeTargetButton (ПК.cs:1730) | «Пропустить» | Tutorial (показ панели: Navigation.cs:140; Show: Features/TutorialFeature.cs:215) | нет |
| TutorialSpeakerToggled | ПК.cs:1190 | ПК.cs:1296 | шапка: tutorialSoundButton (ПК.cs:1293-1297, Tag no-gesture) | кнопка звука обучения | только Tutorial (комментарий 1291-1292) | нет |
| SceneCheckSkipped | ПК.cs:1141 | ПК.SceneCheck.cs:209; покачивание HeadAnswer (SceneCheck.cs:280) | BandItem (ПК.SceneCheck.cs:275, 284) | «Позже» | SceneCheck (Show: Features/SceneCheckFeature.cs:372, 393) | нет |
| SceneParamsRequested | ПК.cs:1145 | ПК.Menu.cs:48 | BandItem (Menu.cs:44-51) | «Параметры сцены» | Menu (там же) | нет |
| SceneParamsSaveRequested | ПК.cs:1149 | ПК.SceneParams.cs:272 (Save 268-274) | BandItem (ПК.SceneParams.cs:276) | «Сохранить» | SceneParams (Show: МВ.cs:1710-1712) | нет |
| SceneSetupRequested | ПК.cs:1153 | ПК.Menu.cs:47; ПК.SceneCheck.cs:214; ПК.SceneParams.cs:134 | BandItem (Menu.cs:47; SceneCheck.cs:274; SceneParams.cs:137); кивок SceneCheck (280), SceneParams (141) | «Настройка сцены», «Настроить сцену» | Menu (там же); SceneCheck (там же); SceneParams без сцены (ПК.SceneParams.cs:117-144) | нет |
| Scene3dRequested | ПК.cs:1157 | ПК.Menu.cs:49 | BandItem (Menu.cs:44-51) | «3D сцена» | Menu (там же) | нет |
| SettingsRequested | ПК.cs:1161 | ПК.Menu.cs:50 | BandItem (Menu.cs:44-51) | «Настройки» | Menu (там же) | нет |
| SettingsHoldStepRequested | ПК.cs:1165 | ПК.Settings.cs:140 (-1); ПК.Settings.cs:145 (+1) | BandItem (ПК.Settings.cs:179) | «−», «+» | Settings, страница удержания (ПК.Settings.cs:170-182; Show: МВ.cs:1716) | int (-1 или +1) |
| SettingsMethodToggled | ПК.Settings.cs:114 | ПК.Settings.cs:228 | кнопка TargetButtons.MakeTemplatedButton (ПК.Settings.cs:231-241, SetAction 237) | «вкл» / «выкл» (235) | Settings, страница способов (ПК.Settings.cs:183-191) | (SettingsMethod, bool) |
| SceneSetupNext | ПК.cs:1169 | ПК.SceneSetup.cs:301; кивок (315) | BandItem (ПК.SceneSetup.cs:304) | «Дальше ›» | SceneSetup, шаг Diagonal (ПК.SceneSetup.cs:276-317; Show: Features/SceneSetupFeature.cs:168) | нет |
| SceneSetupReady | ПК.cs:1173 | ПК.SceneSetup.cs:323; кивок (327) | BandItem (ПК.SceneSetup.cs:326) | «Готов» | SceneSetup, шаг Ready (319-329) | нет |
| SceneSetupRetry | ПК.cs:1176 | ПК.SceneSetup.cs:335; кивок (339) | BandItem (ПК.SceneSetup.cs:338) | «Повторить показ» | SceneSetup, шаг Retry (331-341) | нет |
| SceneSetupRestart | ПК.cs:1179 | ПК.SceneSetup.cs:347; кивок (358) | BandItem (ПК.SceneSetup.cs:356) | «Повторить настройку» | SceneSetup, шаг AccuracyLow (343-360) | нет |
| SceneSetupKeep | ПК.cs:1183 | ПК.SceneSetup.cs:352; покачивание (358) | BandItem (ПК.SceneSetup.cs:357) | «Сохранить как есть» | SceneSetup, шаг AccuracyLow (там же) | нет |
| SceneSetupFinishRequested | ПК.cs:1187 | ПК.SceneSetup.cs:366; кивок (371) | BandItem (ПК.SceneSetup.cs:369) | «Готов» | SceneSetup, шаг Done (362-373) | нет |

Примечание: перечень совпадает с таблицей владельцев (facts-t111f5d2-owners.md, раздел 3); строки gestures.Activated (МВ.cs:1647) и voice.StatusChanged (МВ.cs:1651) событиями видов не являются, сюда не входят.

## Раздел 2. Подписки game.* в окне и элементы игрового экрана

Подписки: MainWindow.cs:1680-1717. Объявления: GameChrome.cs:246-285. Сокращения: ГХ = GameChrome.cs, МВ = MainWindow.cs, ПС = PauseCameraScreens.cs, НП = BottomBand.cs, ВП = TopBand.cs. Видимость: нижняя полоса видна при игровом оформлении, закрытом меню паузы и без итогов (НП.cs:204-210); меню паузы показывают game.SetPauseMenu (Attempt/AttemptPlayback.cs:90, обёртки МВ.Play.cs:186, Features/AttemptFeature.cs:583); итоги game.ShowFinal (AttemptFeature.cs:748, 752, снятие 802); показ game.SetPreview(true) (AttemptFeature.cs:1047); экраны положений game.OpenPauseCamera (ГХ.cs:1240-1241), зовут действия PauseAndOpenPauseCamera (МВ.Input.cs:564) и PauseViewsOpen (МВ.Input.cs:592).

| Событие | Объявлено | Поднимается | Элемент | Ступень Play, где виден | Аргумент и цель |
|---|---|---|---|---|---|
| PlayClick | ГХ.cs:246 | НП.cs:103, пересылка ГХ.cs:334 | кнопка «⏸» плей/пауза MakeRoundButton (НП.cs:101-103) | Playing, полоса HUD | нет; МВ.cs:1680 Press(Targets.PlayPause, Pointer) |
| RestartClick | ГХ.cs:246 | НП.cs:108, ГХ.cs:335 | кнопка «⟳» MakeRoundButton (НП.cs:105-108) | Playing, полоса HUD | нет; МВ.cs:1681 Submit(Restart, Pointer) |
| AttemptClick | ГХ.cs:246 | НП.cs:112, ГХ.cs:336 | кнопка «Старт» MakePrimaryButton (НП.cs:110-112) | Playing, полоса HUD | нет; МВ.cs:1682 Submit(Start, Pointer) |
| FinalRetryClick | ГХ.cs:279 | ГХ.cs:644 | кнопка полосы итогов MakeBandButton, Tag band-target (ГХ.cs:651-653) | Final (итоговая карточка) | нет; МВ.cs:1683 Submit(Retry, Pointer) |
| FinalCloseClick | ГХ.cs:279 | ГХ.cs:645 | кнопка полосы итогов (ГХ.cs:651-653) | Final | нет; МВ.cs:1684 Submit(ToTracks, Pointer) |
| DebugClick | ГХ.cs:246 | ВП.cs:122, ГХ.cs:321 | кнопка «⚙» MakeRoundButton, Tag no-gesture (ВП.cs:118-123) | весь Play, верхняя полоса | нет; МВ.cs:1685 SetUiMode(Debug), не команда таблицы |
| BackClick | ГХ.cs:249 | ВП.cs:129, ГХ.cs:322 | кнопка «К трекам» MakeSecondaryButton (ВП.cs:126-129) | весь Play, верхняя полоса | нет; МВ.cs:1686 Submit(ToTracks, Pointer) |
| CameraMenuClick | ГХ.cs:246 | НП.cs:159, ГХ.cs:337 | кнопка «◉» MakeRoundButton, Tag no-gesture (НП.cs:155-160) | Playing, полоса HUD | нет; МВ.cs:1695 Press(Targets.PauseCameraScreen, Pointer) |
| SpeedSelected | ГХ.cs:285 | НП.cs:146, ГХ.cs:339 | сегменты скорости MakeSegmentButton (НП.cs:140-148, тексты GameChrome.SpeedSteps) | Playing, полоса HUD | double; МВ.cs:1696 speedSlider.Value = v, не команда таблицы |
| ZoomSelected | ГХ.cs:285 | ZoomControl.cs:97, ГХ.cs:331 | ползунок «Кадр» ZoomControl (ZoomControl.cs:55-97) | Playing, полоса HUD | double; МВ.cs:1697 zoomSlider.Value = v, не команда таблицы |
| PauseResumeClick | ГХ.cs:253 | ГХ.cs:710 | кнопка меню паузы MakeBandButton (ГХ.cs:708-723) | Paused (меню паузы открыто) | нет; МВ.cs:1701 Submit(Resume, Pointer) |
| PauseRestartClick | ГХ.cs:253 | ГХ.cs:711 | кнопка меню паузы (там же) | Paused | нет; МВ.cs:1702 Submit(Restart, Pointer) |
| PauseCameraClick | ГХ.cs:253 | ГХ.cs:712 | кнопка меню паузы (там же) | Paused | нет; МВ.cs:1703 Press(Targets.PauseCameraScreen, Pointer) |
| PauseBackClick | ГХ.cs:253 | ГХ.cs:713 | кнопка меню паузы (там же) | Paused | нет; МВ.cs:1704 Submit(ToTracks, Pointer) |
| PreviewStopClick | ГХ.cs:283 | НП.cs:120, ГХ.cs:338 | кнопка «Остановить показ» MakeSecondaryButton (НП.cs:117-120) | Preview (SetPreviewStopVisible НП.cs:195-198) | нет; МВ.cs:1705 Press(Targets.StopPreview, Pointer) |
| PauseCameraPicked | ГХ.cs:258 | ПС.cs:276, пересылка ГХ.cs:309 | BandItem положения (CameraRowsBuilder.BuildBandItems, ПС.cs:220-225) | PauseCamera (экран положений паузы открыт) | int; МВ.cs:1710 Press(Targets.PauseCamera("c" + NN)), NN = number по "00" |
| PauseSecondPicked | ГХ.cs:263 | ПС.cs:223, ГХ.cs:310 | BandItem положения второго ряда (там же) | PauseCamera, ряд второго ракурса | int; МВ.cs:1711 Press(Targets.PauseSecond(number)) |
| PauseViewsCountSelected | ГХ.cs:268 | ПС.cs:320, ГХ.cs:311 | BandItem «Один ракурс»/«Два ракурса» (CameraRowsBuilder.BuildViewsItems, CameraRowsBuilder.cs:105-106) | PauseCamera и PauseViews | int; МВ.cs:1712 Press(Targets.PauseViewsCount(count)) |
| PauseViewsScreenClick | ГХ.cs:276-277 | ПС.cs:224, ГХ.cs:312 | BandItem «Ракурсы ›» (там же) | PauseCamera | нет; МВ.cs:1713 Press(Targets.PauseViewsScreen, Pointer) |
| PauseSecondRowClick | ГХ.cs:276-277 | ПС.cs:321, ГХ.cs:313 | BandItem «Второй ›» (ПС.cs:318-321) | PauseViews | нет; МВ.cs:1714 Press(Targets.PauseSecondRow, Pointer) |
| PauseMainRowClick | ГХ.cs:276-277 | ПС.cs:225, ГХ.cs:314 | BandItem «Основной ›» (там же) | PauseCamera, ряд второго ракурса | нет; МВ.cs:1715 Press(Targets.PauseMainRow, Pointer) |
| PauseScreensCloseClick | ГХ.cs:276-277 | ПС.cs:121, ГХ.cs:315 | затемнение экрана положений (клик по подложке, PauseScreensView dim, ПС.cs:117-122) | PauseCamera | нет; МВ.cs:1716 Press(Targets.PauseScreensClose, Pointer) |
| PauseViewsCloseClick | ГХ.cs:277 | ПС.cs:122, ГХ.cs:316 | затемнение «Ракурсов эталона» (там же) | PauseViews | нет; МВ.cs:1717 Press(Targets.PauseViewsClose, Pointer) |

Примечания к разделу 2:
- Подписок game.* в МВ.cs:1680-1717 насчитано 23 (строки 1680-1686, 1695-1697, 1701-1705, 1710-1717). Бриф говорит про 26; расхождение не подтвердил: лишние три, если считать кнопки отладочной панели playButton/restartButton/attemptButton (МВ.cs:1690-1692), но они подписки не game.*, а Button.Click полей окна.
- Кнопка «Нет» игрового экрана не имеет события вида: GameChrome.NoButton.cs:50-55 (MakeSecondaryButton, FlowDecl.SetKind Cancel), видимость NoButton.cs:66-73 (пауза без отсчёта, без итогов, и у состояния есть строка Cancel); нажатие идёт через PointerInput (МВ.cs:1642) и таблицу.
- Кнопки полосы и меню паузы не поднимают события напрямую в окно: пересылки в ГХ.cs:334-339 (полоса), 321-322 (верхняя), 309-316 (экраны положений), кортежи ГХ.cs:642-657 (итоги) и 708-724 (пауза).

## Раздел 3. Кнопки до игры: цели жеста без событий из разделов 1 и 2

Механизм: Band.SetBand ставит Tag band-target и Gesture.SetAction только при Click != null (Band.cs:130-135); ряд над карточкой делает то же (ContentRows.cs:161-168). Пустые BandItem (Text пустой, Click null) держат слот, Tag ставится, действия нет (ПК.Card.cs:279, 286; ContentRows.cs:155-158).

| Файл:строка | Элемент и текст | Что делает действие |
|---|---|---|
| ПК.Menu.cs:45 | BandItem «Танцевать» | Show(PreGameScreen.Styles) (там же) |
| ПК.Card.cs:257 | BandItem «Ракурс ›» | Show(PreGameScreen.Camera) (ПК.Card.cs:247-250) |
| ПК.Settings.cs:179 | BandItem «›» | ShowMethodsPage: страница 1 настроек (ПК.Settings.cs:148-152) |
| ПК.Settings.cs:188 | BandItem «‹» | ShowHoldPage: страница 0 настроек (ПК.Settings.cs:154-158) |
| ПК.SceneParams.cs:255 | BandItem ступени диагонали (тексты DiagonalSteps) | локальный выбор selectedDiagonal + подсветка (249-253), без события |
| ПК.SceneParams.cs:264 | BandItem «Высота сенсора ›» | OpenHeight: полоса высоты сенсора (258-262), без события |
| ПК.SceneSetup.cs:296 | BandItem ступени диагонали (289-297) | локальный выбор selectedSetupDiagonal (291-292), без события |
| ПК.Camera.cs:129 | BandItem «Ракурсы ›» (текст в CameraRowsBuilder) | Show(PreGameScreen.Views) (ПК.Camera.cs:129) |
| ПК.Camera.cs:130 | BandItem «Основной ›» | BackToCameraMainRow: возврат в основной ряд (ПК.Camera.cs:168-173) |
| ПК.Profiles.cs:414 | BandItem «Изменить» | редактор: Show(PreGameScreen.ProfileEdit) (400-404) |
| ПК.Profiles.cs:415 | BandItem «Удалить» | Show(PreGameScreen.ProfileDelete) (406-410) |
| ПК.Profiles.cs:416 | BandItem «История» | Show(PreGameScreen.History) (412-418) |
| ПК.Profiles.cs:417 | BandItem «Что потренировать» | Show(PreGameScreen.NextUp) (412-418) |
| ПК.Profiles.cs:418 | BandItem «Мерки» | Show(PreGameScreen.Measures) (412-418) |
| ПК.Profiles.cs:762 | BandItem «Цвет ›» | Show(PreGameScreen.ProfileColours) (741-744) |
| ПК.Profiles.cs:920 | BandItem «Отмена» экрана «Удалить» | Show(PreGameScreen.Profile) (912-916) |
| ПК.Login.cs:786, 793 | кнопки ряда «Новый профиль» | OpenNewProfileScreen: Show(ProfileEdit) (ПК.Profiles.cs:146-149); HeadAnswer без кнопки: Login.cs:792 |
| ПК.Card.cs:279, 286 | BandItem пустой слот и подпись «Исполнение N из M» (View) | действия нет: слот и подпись, Click null (279, 286; ContentRows.cs:155-158) |

Gesture.SetAction вне Band (прямые вызовы на элементах до игры): все четыре поднимают события раздела 1, поэтому в таблицу не входят: ПК.Styles.cs:327 (карточка записи, RecordOpened), ПК.Profiles.cs:636 (строка-карточка, RecordOpened или RecommendationOpened), ПК.Settings.cs:237 (включатель способа, SettingsMethodToggled), ПК.Login.cs:851 (цель числа игроков, PlayersCountSelected). На ступени Play: PauseBandLayout.cs:79 и ContentRows.cs:167 (общий механизм).

## Раздел 4. Ползунки и поля ввода

| Элемент | Объявление | Подписка изменения | Кто пишет значение | Кто читает |
|---|---|---|---|---|
| speedSlider (Slider 0,2-2,0, шаг 0,1) | МВ.cs:140 | ValueChanged: МВ.cs:1177 (OnSpeedChanged) | preGame.SpeedSelected (МВ.Flow.Record.cs:29); game.SpeedSelected (МВ.cs:1696); голос «быстрее/медленнее» (МВ.Input.cs:842); стартовые опции (МВ.cs:1195); сброс 1,0 (МВ.Input.cs:786) | RecordCardFeature.cs:644 (текущая ступень для карточки) |
| zoomSlider (Slider 1,0-3,0, шаг 0,1) | МВ.cs:151 | ValueChanged: МВ.cs:1178 (OnZoomChanged) | game.ZoomSelected (МВ.cs:1697); стартовые опции (МВ.cs:1184) | МВ.Input.cs:967, 969 (SetZoom); ViewsFeature.cs:824 |
| внутренний слайдер ZoomControl | ZoomControl.cs:55 (ValueChanged OnZoomValueChanged) | поднимает game.ZoomSelected (ZoomControl.cs:97) | сам ползунок «Кадр» | окно получает через ZoomSelected |
| поле имени профиля editorNameField (TextBox) | ПК.cs:618 (поле вида), создаётся ПК.cs:1430-1450 | TextChanged: ПК.cs:1445-1449, обработчик внутри вида (editorName + UpdateSaveAvailability) | ПК.Profiles.cs:780 (восстановление текста при перестройке) | ПК.Profiles.cs:993 (SaveEditor, имя в ProfileCreated/ProfileEdited), ПК.Profiles.cs:1016 |

Примечание: окно на TextChanged поля имени не подписано; значение уходит в окно только событиями ProfileCreated (ПК.cs:940) и ProfileEdited (ПК.cs:943). Подписок ValueChanged/TextChanged окна на элементы видов нет: виды держат элементы у себя, наружу идут события раздела 1.

## Не подтвердил и расхождения с брифом

- 26 подписок game.* (бриф): фактически 23 подписки game.* на МВ.cs:1680-1717 (см. примечание к разделу 2). Числа 1748-1785 в facts-t111f5d2-buttons.md для game.* не совпадают с текущим кодом: в файле MainWindow.cs эти подписки стоят на 1680-1717.
- SetTarget: вызовов FlowDecl.SetTarget в tools/player_trial нет (grep), только объявление Input/FlowDecl.cs:38; как на элемент ставится цель Press, не подтвердил (совпадает с facts-t111f5d2-buttons.md, раздел 4).
- Экран показа PreviewOffer: Show вызывается в Features/RecordCardFeature.cs:382; для PreviewDone фактический вызов Show нашёлся в MainWindow.Startup.cs:276, отдельного вызова из фичи не нашёл.
