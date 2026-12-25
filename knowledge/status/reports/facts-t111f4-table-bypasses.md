# Факты T111f4k: переходы мимо таблицы

Отчёт разведчика, 25.12.2026. Отчёт критика о точках правки и обходах: knowledge/status/reports/arch-critic-family-touchpoints.md (раздел про обходы, строки 19 и 83, метрики 206).

Маршрут голоса: VoiceInput.Command (tools/player_trial/Input/VoiceInput.cs:55-81): «да» подаёт Confirm(Voice) (63-66), «нет» подаёт Cancel(Voice) (69-72), на ступени Play решает таблица PlayCommandOf (75-79), всё остальное до игры уходит в legacyRouter (81), то есть в LegacyVoiceCommand окна мимо таблицы.

## 1. Голосовые ветки (LegacyVoiceCommand, tools/player_trial/MainWindow.Input.cs:742-817)

| файл:строка | команда | что зовёт | чем покрыто по таблице |
| --- | --- | --- | --- |
| MainWindow.Input.cs:755 | Style на Записях | preGame.SetGenre (756) | клетка Press Record.Genre: есть только на экране Styles (PlayerFlow.PreGame.Record.cs:40, действие MainWindow.Flow.Record.cs:128); на Records клетки нет, обход без строки |
| MainWindow.Input.cs:758 | FilterBasic | preGame.SetClass(false) (759) | клетка Record.ClassBasic на Records (Record.cs:47; действие Record.cs:129) делает то же, обход-дубль |
| MainWindow.Input.cs:761 | FilterAdvanced | preGame.SetClass(true) (762) | клетка Record.ClassAdvanced (Record.cs:48; действие Record.cs:130), обход-дубль |
| MainWindow.Input.cs:764 | FilterFull | preGame.SetClass(false, true) (765) | клетка Record.ClassFull (Record.cs:49; действие Record.cs:131), обход-дубль |
| MainWindow.Input.cs:767 | OpenType N | OpenRecord(entry.Seq) (771) | клетка Record.Open: на Records (Record.cs:50; действие Record.cs:132), обход |
| MainWindow.Input.cs:775 | Profile на Записях | OpenProfiles() (776) | клетка Profile.Open на Records (PlayerFlow.PreGame.Profiles.cs:28; действие MainWindow.Flow.Profiles.cs:66), обход |
| MainWindow.Input.cs:778 | Start на карточке | StartFromCard() (779) | Press Record.Start с условиями (Record.cs:61-64; действие Record.cs:135), обход |
| MainWindow.Input.cs:781 | Back на карточке | preGame.Show(Records) (782) | строки Cancel ShowRecords и Back HeaderBack экрана Record (PlayerFlow.Screens.cs:32-33), обход |
| MainWindow.Input.cs:784, 787, 790 | SpeedDown/Up/Normal | ступени скорости (785, 788, 791) | строк нет; вне объёма контракта: ступени скорости карточки записи в Out of scope (specs/player/trial-pregame-states.md:345) |
| MainWindow.Input.cs:793 | ViewAngle N на карточке | VoiceViewAngle(N, onPause: false) (794) | клеток Press Camera:N на карточке нет (Camera.Pick: только на экране Camera, Record.cs:98), обход без строки |
| MainWindow.Input.cs:796, 799 | ViewsTwo/ViewsOne на карточке | SetViewsCount(2/1) (797, 800) | клетки Views.Count: есть на экране Views (Record.cs:107); на Record строк нет; на паузе голос уже идёт таблицей (VoiceInput.cs:119-123), обход частичный |
| MainWindow.Input.cs:802 | Back на экранах профиля | preGame.GoBack() (803) | строки Back экранов профилей (PlayerFlow.Screens.cs:54-68: HeaderBack, LegacyCloseProfiles), обход |
| MainWindow.Input.cs:810, 813 | PageNext/PagePrev до игры | preGame.TurnPage (811, 814) | строки PageNext/PagePrev есть только на ступени Play (PlayerFlow.PlayScreens.cs:38-39); до игры строк нет, обход без строки |

## 2. Обёртки окна с preGame.Show и preGame.GoBack

В телах зарегистрированных действий (не обходы):
- MainWindow.Flow.Misc.cs:66 ShowSettingsScreen:66 — тело действия SettingsOpen (MainWindow.Flow.Misc.cs:119; клетка меню PlayerFlow.PreGame.Misc.cs:37). Подписка SettingsRequested снята раньше (MainWindow.Flow.Misc.cs:53-54).
- MainWindow.Flow.Scene.cs:105 OpenSceneParams:102 — тело действия SceneParamsOpen (MainWindow.Flow.Scene.cs:137; клетка PlayerFlow.PreGame.Scene.cs:28).
- MainWindow.Flow.Record.cs:185 CameraRowBack(step):177 — тело действия CameraRowBack (MainWindow.Flow.Record.cs:151; строки шагов Camera Record.cs:122-127).
- MainWindow.Duo.cs:521 EnterDuo:471 — тело действия Duo.Play (MainWindow.Flow.Login.cs:124); клетка Duo.Play мост (PlayerFlow.PreGame.Login.cs:23), мост снимается T111f4k (спека 317).
- Адаптеры ShowScreen: MainWindow.Flow.Login.cs:137, MainWindow.Flow.Profiles.cs:85, MainWindow.Flow.Record.cs:155, MainWindow.Flow.Scene.cs:176 — зовутся телами действий семейств (например MainWindow.Flow.Profiles.cs:74-77).
- MainWindow.Media.cs:50 ShowPreviewDoneScreen — зовётся из PreviewFlow.EndPreview (tools/player_trial/Features/PreviewFlow.cs:100); покрыто строкой PlaybackEnded → PreGame.PreviewDone (PlayerFlow.PlayStart.cs:59).
- MainWindow.Startup.cs, метод ApplyStartup (39): Show на строках 117, 199, 237, 243, 261, 266, 271, 276, 372, 378, 383, 399, 403, 428, 439, 442, 447, 453, 464, 471, 535, 539, 543, 546, 556, 562, 565 — восстановление сохранённого состояния при старте приложения, команды ввода нет; контрактом T111f4 старт программы не оговорён (раздел 7).

Обходы (прямые вызовы не из тел зарегистрированных действий):
- MainWindow.Flow.Login.cs:77 EnterAsCurrentProfile:68 — Show(Menu) из подписки LoginAccepted (52); должно стать событием LoginOutcome (раздел 3).
- MainWindow.Flow.Record.cs:72 — подписка LibraryRequested, Show(Records) прямо в обработчике; покрыто строками экрана Record (PlayerFlow.Screens.cs:32-33).
- Голосовые ветки MainWindow.Input.cs:782 и 803 (раздел 1).

## 3. Подписки preGame.<Событие> += с прямой сменой экрана или шага

- MainWindow.Flow.Login.cs:52 LoginAccepted += EnterAsCurrentProfile → Show(Menu) (77). Вид события LoginOutcome введён в CommandKind (src/DanceLab.Core/Flow/FlowModel.cs:78), строки не построены, задача T111f4i (спека 365); контракт: фичи подают события там, где сегодня меняют стадию или шаг сами (спека 323).
- MainWindow.Flow.Login.cs:61 DuoAnswerRequested += ApplyDuoAnswer — голос да/нет на входе вдвоём; контракт T111f4j часть 2 (спека 366). Меняет ли экран LoginFeature.ApplyDuoAnswer (LoginFeature.cs:538) не проверял.
- MainWindow.Flow.Login.cs:62 DuoConfirmRequested += EnterDuoMode — дублирует действия Duo.Join и Duo.Confirm (MainWindow.Flow.Login.cs:129-130; клетки PlayerFlow.PreGame.Login.cs:28-29); смены экрана нет (SwitchLoginMode, Login.cs:93).
- MainWindow.Flow.Login.cs:63 DuoDeclineRequested += DeclineDuoConfirm — смены экрана нет (флаг и SetDuoConfirmOffer, Login.cs:98-102); действие Duo.Decline зарегистрировано (Login.cs:131).
- MainWindow.Flow.Record.cs:72 LibraryRequested += Show(Records) — покрыто PlayerFlow.Screens.cs:32-33.
- MainWindow.Flow.Profiles.cs:38 ProfileOpened += OpenProfiles — покрыто клетками Profile.Open на всех экранах (PlayerFlow.PreGame.Profiles.cs:24-69; действие MainWindow.Flow.Profiles.cs:66); обход: событие вида и строка таблицы живут параллельно.
- MainWindow.Flow.Profiles.cs:39 ProfileClosed += CloseProfiles → Show(Profile или ProfileReturnScreen) (ProfilesFeature.cs:302) — мосты LegacyCloseProfiles (PlayerFlow.Screens.cs:55-56) и Profile.Close (PlayerFlow.PreGame.Profiles.cs:25, 34), снимаются k.
- MainWindow.Flow.Profiles.cs:44, 45 ProfileCreated/ProfileEdited += CreateProfile/EditProfile → Show(Login) (ProfilesFeature.cs:169, 210) — перезапись мерок, задача T111f4i (спека 365); строк этих переходов в таблице нет.
- MainWindow.Flow.Profiles.cs:46 ProfileDeleted += DeleteProfile — смену экрана в ProfilesFeature.DeleteProfile (238) не проверял.
- MainWindow.Flow.Scene.cs:78 SceneCheckSkipped += SkipSceneCheck → Show(Menu) (SceneCheckFeature.cs:519) — клетка-мост SceneCheck.Skipped (PlayerFlow.PreGame.Scene.cs:32; действие MainWindow.Flow.Scene.cs:136), мост снимается k.
- MainWindow.Flow.Scene.cs:88 SceneSetupRequested += StartSceneSetup → Show(SceneSetup) (SceneSetupFeature.cs:170) — дублирует клетки Press SceneSetup.Requested на Menu, SceneCheck, SceneParams (Scene.cs:29, 33, 38; действие Scene.cs:145).
- MainWindow.cs:1616 DebugRequested += SetUiMode(Debug) — режим вида, не экран автомата.
- Не меняют экран или шаг: MainWindow.Flow.Record.cs:87 SpeedSelected (значение слайдера), MainWindow.cs:1660 VoiceToggled, MainWindow.Flow.Misc.cs:45 TutorialSpeakerToggled, MainWindow.Flow.Profiles.cs:51-52 RecommendSectionShown и ScreenShown (советник и история, HistoryFeature.cs:302).

## 4. Регистрации Legacy и общих действий (MainWindow.Input.cs, RegisterFlowActions, 492-599)

Проверка «имя названо строкой таблицы»: сверка всех 50 имён, зарегистрированных actions.Register и CancelRow, по цитатам в src/DanceLab.Core/Flow.

Осиротевшие (регистрация есть, строк в таблице нет):
- LegacyTutorialShake (MainWindow.Input.cs:507): мост снят T111f4f (PlayerFlow.Screens.cs:85, покачивание ведёт строка шага Shake, PlayerFlow.PreGame.Misc.cs:59-61).
- LegacyCameraRowBack (MainWindow.Input.cs:514): мосты сняты T111f4c (PlayerFlow.Screens.cs:34-36; строки шагов Camera объявлены в PlayerFlow.PreGame.Record.cs:122-127).
- Обе снимает задача k: «задачу k снимает осиротевшие регистрации» (specs/player/trial-pregame-states.md:303).

Названы строками таблицы (по одной и более на каждое имя):
- LegacyHeadYes (регистрация MainWindow.Input.cs:495): PlayerFlow.Screens.cs:23, 41, 45.
- LegacyHeadNo (506): PlayerFlow.Screens.cs:24, 42.
- LegacyCloseProfiles (515): PlayerFlow.Screens.cs:55-56.
- LegacyCancelEditor (516): PlayerFlow.Screens.cs:61-62.
- HeaderBack (523), ShowMenu (527), ShowStyles (528), ShowRecords (529), ShowCamera (530), CardBack (531), ProfileBack (532), ShowProfileEdit (533): строки Cancel и Back экранов в PlayerFlow.Screens.cs:26-83.
- Resume, ResumeTail, ResumeWithRollback, RestartFromEnd (540-543), PauseCameraClose (544), PauseViewsClose (545) и все действия ступени Play (555-598): строки ступени Play (PlayerFlow.Play.cs, PlayStart, PlayPause, PlayScreens, PlayScreensView).

## 5. Обёртки CancelRow и ResumeRow

- Объявления: CancelRow — MainWindow.Input.cs:624-635; ResumeRow — MainWindow.Input.cs:640-648. Обе перед действием зовут AnswerHead(false) (628, 642).
- Шесть регистраций ступени Play через обёртки (те же, что в контракте T111f4k, спека 367): 540 Resume (ResumeRow, attemptFeature.Resume), 541 ResumeTail (ResumeRow, attemptFeature.ResumeTail), 542 ResumeWithRollback (ResumeRow, attemptFeature.ResumeWithRollback), 543 RestartFromEnd (ResumeRow, attemptFeature.RestartFromEnd), 544 PauseCameraClose (CancelRow, attemptFeature.PauseCameraClose), 545 PauseViewsClose (CancelRow, attemptFeature.ClosePauseViewsToCamera).
- Регистрации до игры через CancelRow, не ступень Play (9): 515 LegacyCloseProfiles, 516 LegacyCancelEditor, 527 ShowMenu, 528 ShowStyles, 529 ShowRecords, 530 ShowCamera, 531 CardBack, 532 ProfileBack, 533 ShowProfileEdit.

## 6. Вызовы Show из фич (tools/player_trial/Features)

- LoginFeature.cs:163 ShowLogin (метод с 148) → Show(Login, remeasureProfileId) — тело действия Ritual.RemeasureMeasures (MainWindow.Flow.Login.cs:84-88, регистрация 123); строку таблицы с этим действием поимённо не искал (раздел 7).
- LoginFeature.cs:625 EnterSolo (607) → Show(Menu) — эффект действия Duo.Solo: (MainWindow.Flow.Login.cs:125); клетка Duo.Solo: мост (PlayerFlow.PreGame.Login.cs:24), снимается k. Внутренний вызов ещё из DuoLoginActionKind.EnterSolo (LoginFeature.cs:553-554).
- LoginFeature.cs:684 StartDuoDemo (676) → Show(Menu) — программный старт демо вдвоём, строки нет.
- LoginFeature.cs:762 FinishRemeasure (750) → Show(Profile) — перезапись мерок, задача T111f4i, строки нет.
- RecordCardFeature.cs:324 OpenRecord (311) → Show(Record) — эффект клеток Record.Open: (PlayerFlow.PreGame.Record.cs:50, 52, 112; комментарий таблицы 44-45 ссылается на этот Show).
- RecordCardFeature.cs:406 OfferPreview (398) → Show(PreviewOffer) — строка Press Record.Start с условием PreviewOfferWanted → S(PreviewOffer), действие Record.OfferPreview (Record.cs:62; регистрация MainWindow.Flow.Record.cs:134).
- RecordCardFeature.cs:460 BackToLibrary (449) → Show(Menu) — действия LeaveAttempt (MainWindow.Input.cs:574) и PreviewDoneLibrary (MainWindow.Flow.Record.cs:139; клетка Record.cs:85) ведут сюда же.
- SceneCheckFeature.cs:372 OpenSceneCheckAfterLogin (362) → Show(SceneCheck) и 393 StartSceneCheck (382) → Show(SceneCheck) — программные заходы после входа и обучения (LoginFeature.cs:746, TutorialFeature.cs:424, MainWindow.Startup.cs:191) и из SkipSceneCheck (SceneCheckFeature.cs:377); строк входа в SceneCheck в таблице не видел, семейство входа по T111f4i.
- SceneCheckFeature.cs:419 StepSceneCheck (408) → Show(Menu) — конец проверки; контракт: тики проверки подают Elapsed и SceneCheckPoint (спека 323), строки, задача T111f4e (спека 361).
- SceneCheckFeature.cs:519 SkipSceneCheck (513) → Show(Menu) — мост SceneCheck.Skipped (PlayerFlow.PreGame.Scene.cs:32).
- TutorialFeature.cs:215 StartTutorialStep (203) → Show(Tutorial) — эффект клетки Press Tutorial.Open → шаг Tutorial.Point (PlayerFlow.PreGame.Misc.cs:36; комментарий 30-34).
- TutorialFeature.cs:423 FinishTutorial (403) → Show(Menu) — покрыто клеткой Press Tutorial.Skip без условия → S(Menu), действие TutorialFinish (PlayerFlow.PreGame.Misc.cs:53; регистрация MainWindow.Flow.Misc.cs:118); комментарий таблицы: путь после FinishTutorial решает прежний код (Misc.cs:40-44).
- ProfilesFeature.cs:145 OpenProfiles (141) → Show(Profiles) — эффект клеток Profile.Open (PlayerFlow.PreGame.Profiles.cs:24-69).
- ProfilesFeature.cs:169 CreateProfile (155) и 210 EditProfile (185) → Show(Login) — перезапись мерок (T111f4i), строк нет.
- ProfilesFeature.cs:270 ApplyProfiles (248) → Show(Menu) — действия входа зовут ApplyProfiles и Show(Menu) по спеке (specs/player/trial-pregame-states.md:295).
- ProfilesFeature.cs:302 CloseProfiles (295) → Show(Profile или ProfileReturnScreen) — мосты LegacyCloseProfiles и Profile.Close.
- SceneSetupFeature.cs:170 StartSceneSetup (136) → Show(SceneSetup) — эффект клеток SceneSetup.Requested (Scene.cs:29, 33, 38; цель шаг Diagonal).
- SceneSetupFeature.cs:178 OpenScene3d (175) → Show(Scene3d) — клетка Scene3D.Open (Scene.cs:30; регистрация MainWindow.Flow.Scene.cs:146).
- SceneSetupFeature.cs:673 FinishSceneSetup (666) → Show(Menu) — строки шага Done: Confirm и Press SceneSetup.Finish, Elapsed → S(Menu) (Scene.cs:68-71).

## 7. Что непонятно или спорно

- Старт приложения: 27 вызовов Show в ApplyStartup (MainWindow.Startup.cs:39, список в разделе 2) — программное восстановление сохранённого состояния без команды ввода. Упоминания старта программы в контракте T111f4 не нашёл (спека 307-346): остаются программной инициализацией или переводятся на события Program, решать ведущему.
- VoiceAction.Style на Записях (MainWindow.Input.cs:755): клетка жанра есть только на экране Styles; голосовой жанр на Records зовёт SetGenre без строки. Как команда Press Record.Genre:<код> ложится естественно, но упоминания голосовых фильтров в контракте не нашёл.
- LoginFeature.cs:163: наличие строки таблицы с действием Ritual.RemeasureMeasures не подтвердил (строки семейства Login целиком не выписывал).
- ProfileDeleted (MainWindow.Flow.Profiles.cs:46) и ViewCameraSelected (MainWindow.Flow.Record.cs:88): меняют ли обработчики экран, не проверил. Комментарий таблицы про выбор положения второго ракурса говорит «без Show» (PlayerFlow.PreGame.Record.cs:90).
- DuoAnswerRequested (MainWindow.Flow.Login.cs:61): меняет ли экран LoginFeature.ApplyDuoAnswer, не проверял; контракт относит путь к T111f4j часть 2.
- Программные Show фич, у которых строка с тем же действием и целевым экраном есть (RecordCardFeature.cs:324, 406; TutorialFeature.cs:215, 423; SceneSetupFeature.cs:170, 178, 673; ProfilesFeature.cs:145; SceneCheckFeature.cs:519): формально фича зовёт Show сама, но строка ведёт на тот же экран тем же действием; оставление тела как эффекта строки следует из комментариев таблицы и спеки 295.
- Строки-мосты, через которые живут вызовы разделов 2 и 6: Duo.Play (PlayerFlow.PreGame.Login.cs:23), Profile.Close (Profiles.cs:25, 34), SceneCheck.Skipped (Scene.cs:32), плюс мосты строк экранов LegacyCloseProfiles и LegacyCancelEditor (PlayerFlow.Screens.cs:55-56, 61-62). Все мосты снимаются задачей k (спека 317).

## Счёт обходов

- Раздел 1: веток голоса 16; обходов с готовой строкой-дублем 8 (фильтры 3, OpenType, Profile, Start, Back на карточке, Back в профилях); без строки 7 (Style, ViewAngle, ViewsTwo, ViewsOne, PageNext, PagePrev, скорость; скорость вне объёма контракта).
- Раздел 2: обходов вне тел действий 2 (MainWindow.Flow.Login.cs:77, MainWindow.Flow.Record.cs:72); в телах действий 6 позиций, из них 1 через мост (MainWindow.Duo.cs:521); старт приложения, 27 вызовов, спорно.
- Раздел 3: подписок с подтверждённой сменой экрана или шага 8; неподтверждённые 3 (DuoAnswerRequested, ProfileDeleted, ViewCameraSelected).
- Раздел 4: регистраций проверено 50, осиротевших 2 (LegacyTutorialShake, LegacyCameraRowBack).
- Раздел 5: через обёртки 6 регистраций ступени Play (540-545) и 9 регистраций до игры.
- Раздел 6: вызовов Show в фичах 21; из них покрыты эффектом строк 12, ждут строк 6 (перепись мерок 3, демо 1, конец проверки 1, ShowLogin 1), мосты 2 (LoginFeature.cs:625 через Duo.Solo:, SceneCheckFeature.cs:519).
