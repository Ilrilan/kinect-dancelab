# Критик, партия 3 ночи: выносы фич, удержание курсора и кнопка «Нет», подключение выбора игрока

## Ход работы

- 05:04 — копия на a05c818, git status чист. Начал: проверка коммитов, карты файлов, затем чек-лист 1–16.

### П.1 перенос слово в слово (по 3 метода на фичу, diff `git show <c>^:<area>` против Features/*.cs)
- Profiles (abaf55c): CreateProfile, SelectProfile, ApplyProfiles — подтверждено (только private→internal); строка host.ApplyKnownBuilds() в ApplyProfiles добавлена позже коммитом fcf4d3d (git log -S), к выносу не относится.
- Media (6ab9544): EnsureMusicOpenedAsync — подтверждено (только host.); TrackSpeedSound — подтверждено (только host.); WritePreviewRow — неверно: код слово в слово, но комментарий испорчен механической заменой «trial-history» → «trial-host.History» (Features/MediaFeature.cs:327; ещё «trial-host.Catalog.md» :123, :633; git log -S указывает на 6ab9544). До выноса: MainWindow.Media.cs:231 «(trial-history, раздел 6)».
- RecordCard (8032cf9, area MainWindow.Card.cs): LoadRecord, TakesOf, BackToLibrary — подтверждено (только private→internal, тела идентичны).
- Login (25ef0d8, areas MainWindow.Ritual.cs / MainWindow.Duo.cs): StepRitual, UpdateDuoLoginPanel, EnterAs — подтверждено (private→internal; playerPicker.PlayerId → host.PlayerId — форма host., поле появилось ранее в fcf4d3d).
- Views (c1eaf8e): SwitchAngle, UpdateCardViewCamera, PopulateAngles — подтверждено (только private→internal).

### П.2 правило полей
- Подтверждено. ProfilesFeature: 11 полей, все области профилей (Features/ProfilesFeature.cs:71-89). MediaFeature: 2 константы + host/game/media/soundValue/countdownText (:104-111). RecordCardFeature: takeSelection (:280), gameCatalog (:281), fallbackClock/musicTailClock (:200-201). LoginFeature: 8 полей + 3 константы = 11 объявлений входа (:133-162). ViewsFeature: только 2 константы (:457,:465). Общее состояние осталось в окне: opts MainWindow.cs:74, stage :873, catalog :896, uiMode :899, history :1023, session :1079, journal :1232.
- Diff MainWindow.cs против af051cb (14 хунков): вне полей — только свойства-пересылки на фичи (profiles/profilesPath/appliedProfileId → Profiles, tutorialOn/tutorialStep/tutorialFrozen/tutorialDemoFrame → tutorial) и 4 строки других задач ночи: pointerInput/voiceInput (a4133ff, T111f2b3+2c2), gestures.HoldSec (a05c818, T154a) — git log -S.

### П.3 поля двух фич
- Подтверждено: повторов полей-состояния нет. Уникальные имена: profiles-набор только в ProfilesFeature; takeSelection/gameCatalog только в RecordCardFeature; tutorial-набор только в TutorialFeature; leaderAbsentSec/ritualDoneT/duoRitualMeasures/duoHead/lastDuoViews/lastDuoPoses/lastDuoFloor/duoLeaderAbsentSec только в LoginFeature; константы SpeedSound* только в Media, CameraYaw* только в Views. host/preGame/game/journal — инфраструктура поверхностей по шаблону, у каждой фичи свой интерфейс, состоянием не являются.

### П.4 поверхности
- Подтверждено (с одним замечанием). Host-интерфейсы: все члены реализованы окном явно (IProfilesHost 9, IMediaHost 40, IRecordCardHost 53, ILoginHost 28, IViewsHost 21 — каждый с явной реализацией I<Name>Host.<член> в файлах области; скрипт: 0 неиспользуемых). Виды: PreGameChrome : IProfilesView (PreGameChrome.Profiles.cs:29), : ILoginView (PreGameChrome.Login.cs:28), : IRecordCardView (PreGameChrome.Card.cs:28), : IViewsPreGameView (PreGameChrome.Camera.cs:31); GameChrome : IMediaView (GameChrome.Media.cs:6), : IRecordCardGameView (:7), : IViewsView (GameChrome.Views.cs:6); сборка 0/0 — все члены интерфейсов реализованы. IRecordCardDuoRun — DuoRunForward (MainWindow.Card.cs:160), ProfileId зовётся (1 вызов).
- Замечание: ILoginView.SetProfiles (Features/LoginFeature.cs:56) не зовётся перенесённым кодом LoginFeature (0 вызовов preGame.SetProfiles в фиче); зовут окно: MainWindow.Duo.cs:525, MainWindow.Startup.cs:110.
- Конструктор окна против af051cb: правки только других задач ночи — pointerInput/voiceInput (a4133ff), gestures.HoldSec (a05c818).

### П.5 пересылки и чужие файлы
- Подтверждено: свойства-пересылки в одну строку (MainWindow.cs: hunk 897 и др.). Вызывающий код менялся только задачами ночи: Startup.cs, Journal.cs — fcf4d3d (выбор игрока); Input.cs — a4133ff (вход через таблицу), fcf4d3d (выбор игрока), a05c818 (удержание); DuoRegression.cs — a4133ff; PreGameRegression.cs — a4133ff, f787735 (высота), a05c818 (удержание и счётчики); UiRegression.cs — a4133ff, a05c818. Коммитов выносов фич среди них нет.

### П.6 тесты фич
- Подтверждено число фактов: Profiles 11, Media 14, RecordCard 12, Login 18, Views 8 ([Fact] в tests/DanceLab.View.Tests/*FeatureTests.cs). Заглушки записывающие: RecordingView/RecordingHost (Profiles :263/:288), StubMediaView/StubMediaHost (Media :23/:34), Log-списки (RecordCard :35,:48,:59,:67), StubView/StubHost (Login :330/:418), Calls-списки (Views :49,:65).
- Без оконных тестов остались: Media: EndPreview, FindVideo, WritePreviewRow; RecordCard: TitleEntry; Views: CardViewCameras, PickSecondView; Login: ApplyStage, AttemptBodySpots, EnterAs, LoginMeasures, OpenDuoSlotNewProfile, OpenDuoSlotProfiles, ProfileLegM, SetDuoDemoRightBody, SetPlayersCount, ShowLogin, ShowPreGame, StartDuoDemo, StepDuoHead, UpdateDuoLoginPanel, UpdateLoginMode.

### П.7 удержание курсора (GestureController.cs)
- Подтверждено: состояние HoldTarget :114, HoldElapsedSec :118, HoldProgress :122, HoldArmed :126, HoldSec :111. Такт S154: та же цель — накопление (UpdateHoldArrival :506-525), другая — сброс и взвод (:518-524), ушёл — ResetHold со взводом (:486-492, вызов :510-513). Нажатие тем же путём Activate: кивок :418, вторая рука :441, нога :469, удержание :551. После нажатия DisarmHold до ухода курсора (:550; взвод возвращается в ResetHold :491 или при новой цели :523). Нажатие другим способом обнуляет и разряжает: DisarmHold в :417, :440, :468. Без наведённой цели ничего: UpdateHoldTick :534-538. Листание у края не меняется: удержание действует только при activeElement != null (:508, :534).

### П.8 время и заполнение
- Подтверждено: TuningSettings.DefaultHoldSec = 2,5 (src/DanceLab.Core/Settings/TuningSettings.cs:14), окно ставит gestures.HoldSec = tuning.HoldSec (MainWindow.cs:1326, старт и ApplyTuning). GestureOverlay: полупрозрачное заполнение (HoldFillAlpha 90, GestureOverlay.cs:24, :39-41), снизу вверх (SetHold :150-155: Height = progress*zone.Height, Top = zone.Bottom − Height), видно с первого такта (условие progress > 0.0, :123).

### П.9 журнал
- Подтверждено: строка hold «удержание курсора: <подпись>; <секунды>» (GestureController.cs:547-548); строка activate с суффиксом по LastConfirmSource (MainWindow.Input.cs:652-656, ConfirmSourceSuffix :672+: side-arm → « [вторая рука в сторону]», foot → « [нога]», hold → « [удержание]», nod/пусто — без суффикса; источники ставятся :416, :439, :467, :549).

### П.10 кнопка «Нет» до игры
- Подтверждено: одна кнопка в шапке, первое место слева с отступом 8 (PreGameChrome.Header.cs:34, :197 Thickness(8.0,...)); FlowDecl.Kind = Cancel (PreGameChrome.Navigation.cs:428); видимость из PlayerFlow.Table — строка Cancel у состояния (Header.cs:41-48, второй список отсутствует); нажатие через PointerInput и таблицу (Header.cs:48; PointerInput создаётся в MainWindow.cs:1873). «‹ Назад» на экранах с «Нет» — в правой группе, левее плашки, центры не ближе 0,125 H (Header.cs:179-199, minCenter = 0.125*ActualHeight :196); без «Нет» — «назад» слева как раньше (Header.cs:245). Голосовое «нет» — Cancel с источником Voice через таблицу (Input/VoiceInput.cs:2-3, :16-18; Input/UserInput.cs:37).

### П.11 кнопка «Нет» ступени Play
- Кнопка в шапке игрового экрана — подтверждено (GameChrome.NoButton.cs:41-57, две вставки-вызова в GameChrome.cs — комментарий :8-9). Видима на паузе без отсчёта, включая экраны положений и «Ракурсы эталона» — подтверждено (:59-70: _pausePaused && отсчёт не виден; ветки LegacyShake PauseViewsOpen/PauseCameraOpen — комментарий :1-4). На паузе первая цель CollectPauseGestureTargets — подтверждено (MainWindow.Input.cs:59, :353). Целей на меню паузы с ней пять — подтверждено (NoButtonTests.cs:219 Assert.Equal(5, withNoButton.Count)).
- «На итогах и в танце скрыта» — неверно (известно, исправляется): код скрывает (UpdateNoButton :66-69 требует паузы), но по живым прогонам владельца в основной папке после a05c818 «Нет» попадает в число целей жеста на итогах (кнопка остаётся целью жеста — Tag не помечен, :8). Исправляет исполнитель T154a/T155.

### П.12 предел целей
- Подтверждено: GestureTargetsMath.MaxTargets = 13 (src/DanceLab.Core/Gestures/GestureTargetsMath.cs:32); тесты границ: GestureTargetsTests.cs:37 (Assert 13), :198 (тринадцать проходят), :213 (четырнадцать нет). Раскладка против 1339a1e: assert-счётчики не уменьшились (LayoutFitsTests 302→302, LayoutBandTests 114→114, LayoutBandSceneTests 81→81 — ничего не удалено и не ослаблено); изменения — счётчики AllBounds.Count +1 на экранах с «Нет» (LayoutBand*.cs) и правило «Нет» в углу (LayoutFitsTests: исключение зоны 0,25 H для «Нет», отдельное правило угла).

### П.13 тесты
- Подтверждено: GestureHoldTests — 7 фактов (tests/DanceLab.View.Tests/GestureHoldTests.cs), NoButtonTests — 8 (NoButtonTests.cs), GestureSideArmFootInputTests — 10, VoiceInputTests — 3 (голосовое «нет» → Cancel(Voice) через таблицу; VoiceInput.cs:2-3, :16).

### П.14 подключение пикера (MainWindow.Capture.cs)
- Подтверждено: UpdatePlayerPicker зовётся в TickCore после блока пола (UpdateFloor/RecalcFloor :766-770 → вызов MainWindow.Startup.cs:771) и до раннего выхода режима Scene (if (mode == AppMode.Scene) ... return сразу после); CollectPeople даёт PersonAt для каждого человека кадра (MainWindow.Capture.cs:112-135, List<PersonAt>(frame.Users.Count), :135); KnownBuilds — сложения текущего и второго профиля (Capture.cs:154); ApplyKnownBuilds (Capture.cs:145-147 → playerPicker.SetKnownBuilds) зовётся из ProfilesFeature.ApplyProfiles через IProfilesHost (Features/ProfilesFeature.cs:238 → MainWindow.Profiles.cs:50) и из ResetDuoLogin (Features/LoginFeature.cs:284 → MainWindow.Login.cs:92).

### П.15 читатели пикера
- Подтверждено: соло-ритуал — host.PlayerId (Features/LoginFeature.cs:458, окно: MainWindow.Login.cs:93 int? ILoginHost.PlayerId => playerPicker.PlayerId); соло-игра — playerPicker.PlayerId (MainWindow.Play.cs:119); жесты — поле gesturePersonId (MainWindow.cs:831, пишет пикер каждый тик MainWindow.Capture.cs:104, читает MainWindow.Input.cs:442). GesturePerson удалён — 0 вхождений по коду и тестам. NearestUserId остался в трёх местах: MainWindow.Scene3d.cs:181 (диагностика), MainWindow.Input.cs:410 («Играем вдвоём?»), MainWindow.Journal.cs:87 (строка people); определение — MainWindow.Capture.cs:56.

### П.16 независимый прогон
- Сборка: 0 ошибок, 0 предупреждений (dotnet build <копия>/DanceLab.sln, лог .pm/build.log, время 12,95 с).
- Тесты одним вызовом dotnet test <копия>/DanceLab.sln --no-build: DanceLab.Voice.Tests 9 прошло / 1 пропуск; DanceLab.Core.Tests 491 / 2; DanceLab.Capture.Tests 55 / 0; DanceLab.View.Tests 448 / 0. Итог: 1003 прошло, 0 упало, 3 пропуска (прежние owner-фикстуры: Voice Fixtures_RecognizedAsTheirPhrases, Core PointingRayTests.OwnerRecording_PointingRay_SolverConverges, Core SceneHeightTests.OwnerFixture_Height_ManualAddsExactly13_3CmOverOldWay). Примечание: в сообщении коммита a05c818 указано 977 прошло — в моём прогоне 1003 (суммы по проектам совпадают с перечисленными там 491/55/448/9).

## Итог
- Подтверждено: 15 из 16 пунктов (1 с замечанием о ILoginView.SetProfiles; 11 частично — подпункт «на итогах скрыта» неверно).
- Неверно: п.1 Media/WritePreviewRow — комментарий «trial-history» испорчен в «trial-host.History» при переносе (Features/MediaFeature.cs:327; ещё :123, :633; внесён 6ab9544); п.11 «на итогах скрыта» — известный дефект живого прогона, исправляется исполнителем.
- Не подтвердил: нет.
