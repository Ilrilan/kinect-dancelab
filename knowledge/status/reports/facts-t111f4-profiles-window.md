# Факты T111f4g: окно и вид семейства профилей

Все пути от корня копии C:/work/dancelab-wt/p1/. Разведка read-only, сборка и тесты не запускались.

## 1. PreGameChrome.Navigation.cs: Show и GoBack

Show(PreGameScreen screen, string? remeasureProfileId = null), строки 66-262 (далее сокращение N = tools/player_trial/PreGameChrome.Navigation.cs):

- N:66: сигнатура Show со вторым параметром remeasureProfileId (по умолчанию null).
- N:72-86: UseBandFrame: Profiles, Profile, ProfileEdit, ProfileColours, ProfileDelete в списке экранов с рамкой (там же Records, History, NextUp, Measures).
- N:90-93: запись ProfileReturnScreen: только если IsProfileScreen(screen) и текущий экран не профильный и не remeasureMode; в перезаписи мерок адрес возврата не меняется.
- N:95-96: CurrentScreen = screen; затем UpdateHeaderTargetTags().
- N:105: remeasureMode = remeasureProfileId != null (пишется на каждом Show).
- N:106: remeasureName = имя профиля по id или пустая строка.
- N:117-120: вход на Profiles сбрасывает profilesPage = 0.
- N:149-154: на Profile без selectedProfileId берётся profileState.CurrentId.
- N:158: HeadAnswer = (null, null): сброс вопроса экрана.
- N:186-209: switch перестроек: Profiles -> RebuildProfiles (187), Profile -> RebuildProfile (190), ProfileEdit -> RebuildProfileEdit (193), ProfileColours -> RebuildProfileColours (196), ProfileDelete -> RebuildProfileDelete (199), History/NextUp/Measures (201-209).
- N:242-250: строка состояния: профильные экраны ведут её сами (IsProfileScreen), прочим пусто.
- N:260-261: SetBreadcrumbs(); ScreenShown?.Invoke(screen).

GoBack(), строки 264-316, ветки профильного поддерева:

- N:293-295: Profiles: ProfileClosed?.Invoke() (окно ведёт CloseProfiles).
- N:296-298: Profile: Show(PreGameScreen.Profiles).
- N:299-301: ProfileEdit: CancelEditor().
- N:302-304: ProfileColours: Show(PreGameScreen.ProfileEdit).
- N:305-310: ProfileDelete, History, NextUp, Measures: Show(PreGameScreen.Profile).

Смежное: HasPages для Profiles N:321-338 (case :329), CanTurnForward :350-351 (CountProfilesPages), CanTurnBackward :374-375, TurnPage -> TurnProfilesPage :400-402. BackButtonText(): Profiles :561-565 (по ProfileReturnScreen: Menu -> «‹ Главное», Login -> «‹ Назад», Styles -> «‹ Стили», иначе «‹ Записи»), Profile :566-567, ProfileEdit :568-574 (editBackCloses -> «‹ Назад», иначе по editBack), ProfileColours/Delete/History/NextUp/Measures :575-580 («‹ Профиль»). Заголовки: Profiles «Кто играет» :503-505, Profile «Профиль» :506-508, ProfileEdit «Изменить» :509-511, ProfileColours «Цвет» :512-514, ProfileDelete «Удалить» :515-517, History :518-520, NextUp «Что потренировать» :521-523, Measures «Мерки» :524-526.

## 2. PreGameChrome.Profiles.cs: методы вида и поверхность

P = tools/player_trial/PreGameChrome.Profiles.cs.

- P:32-62: SetProfiles(ProfileStoreState): кладёт profileState, чинит selectedProfileId, RebuildProfilePlate, перестройка видимого экрана, SetBreadcrumbs.
- P:146-150: OpenNewProfileScreen(): OpenProfileEditor(null, Profile, closes: true); Show(ProfileEdit) (создание со входа).
- P:153-169: IsProfileScreen(screen): 8 экранов Profiles, Profile, ProfileEdit, ProfileColours, ProfileDelete, History, NextUp, Measures.
- P:172-175: CountProfilesPages(): (Profiles.Count + 1 + ProfilesPerPage - 1) / ProfilesPerPage.
- P:179-190: OpenProfileEditor(id, back, closes): пишет editingProfileId, editBack, editBackCloses, editorName, editorColorIndex.
- P:193-197: OpenProfileEdit(): OpenProfileEditor(selectedProfileId, Profile, closes: false); Show(ProfileEdit).
- P:200-204: OpenNewProfileFromList(): OpenProfileEditor(null, Profiles, closes: false); Show(ProfileEdit).
- P:206-209: OpenProfileColours(): Show(ProfileColours).
- P:211-219: OpenProfileDelete(): deleteProfileId = selectedProfileId (если не null); Show(ProfileDelete).
- P:221-225: SelectProfileRow(id): selectedProfileId = id; Show(Profile).
- P:230-285: RebuildProfiles(): полоса страницами по 5, карточки PlayerCardItem и последней «Новый профиль» (Targets.ProfileNew, :264); индикатор :270; строка «Игроков N · текущий: X» :283-284.
- P:287-299: TurnProfilesPage(step): страницы списка, за границей ничего.
- P:303-307: PlayerCardItem: BandItem с Targets.ProfileCard(profile.Id), команду ведёт таблица.
- P:377-407: RebuildProfile(): без выбора строка «Выберите профиль или создайте новый» :386; полоса из шести :397-403: Танцевать (Targets.ProfileSelect(id)), Изменить (Targets.ProfileEdit), Удалить (Targets.ProfileDeleteScreen), История (Targets.ProfileHistory), Что потренировать (Targets.ProfileNextUp), Мерки (Targets.ProfileMeasures); сводка BuildProfileCard :406.
- P:725-761: RebuildProfileEdit(): полоса :738-742: Цвет › (Targets.ProfileColours), Перезаписать мерки (Targets.RemeasureMeasures), Сохранить (Targets.ProfileSave), Отмена (Targets.ProfileEditCancel); editorSaveButton = bandButtons[2] :743, profileCancelButton = bandButtons[3] :744; «Перезаписать мерки» доступна при profile != null и sensorRunning :745-750.
- P:821-850: RebuildProfileColours(): шесть пятен Targets.ProfileColour(index) :833, у выбранного «Выбран», строка «Цвет профиля X» :848-849.
- P:862-893: RebuildProfileDelete(): полоса Удалить (Targets.ProfileDelete) / Отмена (Targets.ProfileDeleteCancel) :873-875, текст подтверждения :881-892.
- P:897-906: ConfirmProfileDelete(): ProfileDeleted?.Invoke(deleteProfileId); deleteProfileId = null; Show(Profiles).
- P:909-913: CancelProfileDelete(): deleteProfileId = null; Show(Profile).
- P:916-919: SaveEditorFromBand(): SaveEditor(editingProfileId == null ? null : ProfileById(editingProfileId)).
- P:922-926: PickEditorColour(index): editorColorIndex = index; Show(ProfileEdit).
- P:930-940: CancelEditor(): editBackCloses или loginDuoCreateMode -> ProfileClosed?.Invoke(); иначе editingProfileId = null; Show(editBack).
- P:979-998: SaveEditor(profile): пустое имя: выход :981-985; правка: ProfileEdited?.Invoke(id, name, colorHex); Show(Profile) :991-992; создание: ProfileCreated?.Invoke(name, colorHex) :996.
- P:1000-1007: UpdateSaveAvailability(): «Сохранить» доступна, пока имя не пустое после Trim.
- P:624-630: MakeRowCard(text, tooltip, target): строки Истории и «Что потренировать» с командами (Record.Open / Recommend.Open).

Открытая поверхность вида для профилей (читатели вне вида):

- ProfileReturnScreen: tools/player_trial/PreGameChrome.cs:513, public get, private set, по умолчанию PreGameScreen.Records; пишется только в Show (N:90-93).
- EditingProfileId: tools/player_trial/PreGameChrome.Login.cs:83, internal get => editingProfileId (поле tools/player_trial/PreGameChrome.cs:534); читает tools/player_trial/MainWindow.Flow.Login.cs:139.
- LoginDuoCreateMode: tools/player_trial/PreGameChrome.Login.cs:79, public get => loginDuoCreateMode (поле tools/player_trial/PreGameChrome.cs:757).
- SetLoginDuoCreateMode(bool): tools/player_trial/PreGameChrome.Login.cs:86-89, public; зовут Features/ProfilesFeature.cs:160, 301 и Features/LoginFeature.cs:189, 662.
- LoginDuoMode: tools/player_trial/PreGameChrome.Login.cs:77, public get => duoLoginOn.
- LoginDuoConfirmOffer: tools/player_trial/PreGameChrome.Login.cs:79-81, public; в перезаписи мерок вопрос не рисуется (не remeasureMode).

Плашка шапки: цель Profile.Open ставится один раз при построении шапки, без условий: tools/player_trial/PreGameChrome.cs:1195-1197 (FlowDecl.SetKind(profileButton, Press); FlowDecl.SetTarget(profileButton, Targets.ProfileOpen)); единственная динамика: тег no-gesture на шаге показов SceneSetup: tools/player_trial/PreGameChrome.Header.cs:70-80 (UpdateHeaderTargetTags). Цель Profile.Close ни на каком элементе интерфейса не объявлена: только ключ таблицы (src/DanceLab.Core/Flow/Targets.PreGame.Profiles.cs:24) и имя действия регистрации (tools/player_trial/MainWindow.Flow.Profiles.cs:67). Клетки Profile.Close в таблице на Login и Profiles: src/DanceLab.Core/Flow/PlayerFlow.PreGame.Profiles.cs:25, 34 (BridgeCell).

## 3. Features/ProfilesFeature.cs

F = tools/player_trial/Features/ProfilesFeature.cs.

- F:141-146: OpenProfiles(): preGame.SetProfiles(profiles); EnsureHistory(); preGame.Show(Profiles).
- F:155-182: CreateProfile(name, colorHex): ветка duoSlotCreating (:157-171): профиль в список, слот, Show(Login); обычная: мерки входа, ApplyProfiles(openLibrary: true).
- F:185-190: EditProfile(id, name, colorHex): замена имени и цвета, ApplyProfiles(openLibrary: false).
- F:197-235: SelectProfile(id): ветка duoSlotChoosing (:199-212): слот, UpdateDuoLoginPanel, Show(Login); обычная: WithLastUsed + мерки входа, ApplyProfiles(openLibrary: true).
- F:238-244: DeleteProfile(id): DeleteHistoryFile(id); ApplyProfiles(openLibrary: false).
- F:248-273: ApplyProfiles(openLibrary): SaveProfiles, SetProfiles, смена текущего -> ResetBodyCalibration (:252-257), host.ApplyKnownBuilds :259, openLibrary -> TutorialDue ? OpenTutorial : Show(Menu) (:261-272).
- F:276-288: SaveProfiles(): ProfileStore.Save, журнал, сбой -> SetStatus.
- F:295-303: CloseProfiles(): cancelled = remeasureProfileId != null; сброс remeasureProfileId, duoSlotChoosing, duoSlotCreating, SetLoginDuoCreateMode(false); Show(cancelled ? Profile : ProfileReturnScreen).

Поля состояния: все internal поля, не свойства: profiles :81, profilesPath :83, appliedProfileId :85, remeasureProfileId :87, duoSlotChoosing :89, duoSlotCreating :91, duoSlotProfiles :93, duoSoloAsked :95. Узкая поверхность IProfilesActions (явная реализация :113-117): SaveProfiles, OpenProfiles, ApplyProfiles.

Кто пишет поля вне фичи:

- remeasureProfileId: пересылка окна tools/player_trial/MainWindow.cs:381; tools/player_trial/MainWindow.Flow.Login.cs:76 (null), :86 (id); tools/player_trial/MainWindow.Duo.cs:520 (null); tools/player_trial/MainWindow.Startup.cs:158 (id «Демо»); регрессия через RemeasureProfileIdForChecks (tools/player_trial/MainWindow.cs:868); фича входа через host: tools/player_trial/Features/LoginFeature.cs:94, 163, 225, 624; тесты tests/DanceLab.View.Tests/ProfilesFeatureTests.CloseProfiles.cs:46.
- duoSlotChoosing: пересылка tools/player_trial/MainWindow.cs:454; пишет tools/player_trial/Features/LoginFeature.cs:652 (слот), :185 (null); читает tools/player_trial/MainWindow.Input.cs:344, 351-353; читает tools/player_trial/Regression/DuoRegression.cs:577, 585, 596; тесты ProfilesFeatureTests.CloseProfiles.cs:28.
- duoSlotCreating: пересылка tools/player_trial/MainWindow.cs:457; пишет tools/player_trial/Features/LoginFeature.cs:661, :186; читает tools/player_trial/MainWindow.Input.cs:344, 351-353; тесты ProfilesFeatureTests.CloseProfiles.cs:29, ProfilesFeatureTests.CreateProfile.cs:66.

Поверхности окна ILoginHost: tools/player_trial/MainWindow.Login.cs:65 (RemeasureProfileId), :75 (DuoSlotChoosing), :76 (DuoSlotCreating).

## 4. Обёртки окна и регистрации

tools/player_trial/MainWindow.Profiles.cs (пересылки, файл 44 строки):

- :18-19: Profiles => _profiles ??= new ProfilesFeature(this, preGame, journal, tutorial, login, historyFeature, () => recordCard, () => attemptFeature) (фабрика фичи).
- :25 internal OpenProfiles (Regression/PreGameStylesRecordsRegression), :27 internal CreateProfile, :29 private EditProfile, :31 internal SelectProfile (обе: Regression/PreGameRitualProfilesRegression), :33 private DeleteProfile, :35 private ApplyProfiles, :37 private SaveProfiles, :39 internal CloseProfiles (Regression/PreGameProfileEditorRegression), :42 void IProfilesHost.ApplyKnownBuilds.

tools/player_trial/MainWindow.Flow.Profiles.cs:

- :36-40: SubscribeProfilesFlow: preGame.ProfileOpened += () => OpenProfiles(); preGame.ProfileClosed += CloseProfiles.
- :42-47: SubscribeProfilesEditFlow: ProfileCreated -> CreateProfile, ProfileEdited -> EditProfile, ProfileDeleted -> DeleteProfile.
- :49-53: SubscribeProfilesHistoryFlow: RecommendSectionShown, ScreenShown += OnPreGameScreenShown.
- :56-58: RegisterProfilesFlowGuards(guards, node): пустое тело, условий нет.
- :64-82: RegisterProfilesFlowActions: ProfileOpen -> OpenProfiles (:66), ProfileClose -> CloseProfiles (:67), ProfileSave -> SaveProfile (:68), ProfileSelectPrefix -> SelectProfile(AfterColon) (:69), ProfileDelete -> DeleteSelectedProfile (:70), ProfileDeleteScreen -> OpenDeleteScreen (:71), ProfileDeleteCancel -> CancelDeleteScreen (:72), ProfileEdit -> EditSelectedProfile (:73), ProfileHistory/ProfileNextUp/ProfileMeasures -> ShowScreen (:74-76), ProfileColours -> ShowScreen (:77), ProfileNew -> OpenNewProfileFromList (:78), ProfileCardPrefix -> SelectProfileCard (:79), ProfileColourPrefix -> PickProfileColour (:80), ProfileEditCancel -> CancelProfileEditor (:81).
- :85-97: явные реализации IProfilesFlowNode; мосты: DeleteSelectedProfile -> preGame.ConfirmProfileDelete (:89), SaveProfile -> preGame.SaveEditorFromBand (:90), EditSelectedProfile -> preGame.OpenProfileEdit (:91), OpenDeleteScreen -> preGame.OpenProfileDelete (:92), CancelDeleteScreen -> preGame.CancelProfileDelete (:93), OpenNewProfileFromList -> preGame.OpenNewProfileFromList (:94), SelectProfileCard -> preGame.SelectProfileRow (:95), PickProfileColour -> preGame.PickEditorColour (:96), CancelProfileEditor -> preGame.CancelEditor (:97).

tools/player_trial/MainWindow.Input.cs:

- :515: CancelRow("LegacyCloseProfiles", step => preGame.GoBack()): путь ведёт по ProfileReturnScreen/remeasureProfileId.
- :516: CancelRow("LegacyCancelEditor", step => preGame.GoBack()): путь ведёт по editBack/editBackCloses.
- :523: actions.Register("HeaderBack", step => preGame.GoBack()).
- :527-533: CancelRow: "ShowMenu"/"ShowStyles"/"ShowRecords"/"ShowCamera" -> Show(...) (:527-530), "CardBack" -> GoBack (:531), "ProfileBack" -> GoBack (:532), "ShowProfileEdit" -> GoBack (:533).
- :624-632: тело CancelRow: сначала AnswerHead(false) («нет» экрана-вопроса), затем код строки.
- :776: case VoiceAction.Profile when records: OpenProfiles() (голос).

Строки Cancel/Back в таблице ядра: src/DanceLab.Core/Flow/PlayerFlow.Screens.cs:55-56 (Profiles: Cancel и Back -> LegacyCloseProfiles), :58-59 (Profiles: Cancel -> ProfileBack, Back -> HeaderBack), :61-62 (ProfileEdit: Cancel и Back -> LegacyCancelEditor), :64 (ProfileEdit: Cancel -> ShowProfileEdit); остальные Back/Cancel профильных экранов в том же файле (строки 43-53, 66-67), все ведут в GoBack() окна.

## 5. MainWindow.Flow.Login.cs и строки входа ядра

- tools/player_trial/MainWindow.Flow.Login.cs:84-88: private RemeasureMeasures(string? id): remeasureProfileId = id; ShowLogin().
- :123: actions.Register(Targets.RemeasureMeasures, step => node.RemeasureMeasures()): мост: ShowLogin, id ведёт вид.
- :139: void ILoginFlowNode.RemeasureMeasures() => RemeasureMeasures(preGame.EditingProfileId): id редактируемого профиля берётся у вида.
- :76: EnterAsCurrentProfile без ритуального профиля: remeasureProfileId = null; Show(Menu).
- :121-133: регистрации семейства Login: LoginThisIsMe (:121), LoginNewProfile -> OpenNewProfileScreen (:122), RemeasureMeasures (:123), Duo.* (:124-131), PlayersCountPrefix (:132), LoginPickProfile -> OpenProfilesFromLogin (:133).
- :148-149: OpenNewProfileScreen -> preGame.OpenNewProfileScreen(); OpenProfilesFromLogin -> OpenProfiles().

Строки входа ядра: src/DanceLab.Core/Flow/PlayerFlow.PreGame.Login.cs:21-38. Клетки на профили: Login -> Duo.SlotProfilePrefix -> Profiles (:26), Login -> Duo.SlotNewProfilePrefix -> ProfileEdit (:27), Login -> Login.NewProfile -> ProfileEdit (:32), Login -> Login.PickProfile -> Profiles (:33); ProfileEdit -> Ritual.RemeasureMeasures -> Login (:34-35).

Тест tests/DanceLab.Core.Tests/PlayerFlowPreGameLoginRowsTests.cs: ExpectedCells :17-33 (клетки: :23 Duo.SlotProfile -> Profiles, :24 Duo.SlotNewProfile -> ProfileEdit, :29 Login.NewProfile -> ProfileEdit, :30 Login.PickProfile -> Profiles, :31 Ritual.RemeasureMeasures с ProfileEdit -> Login); ExpectedTargetNames :36-51 (13 целей); тест 1 «таблица строится, у каждой цели клетка» :56-72; тест 2 счёт целей :76-96; тесты строителей :99-129.

## 6. Читатели методов (кому может сменить сигнатуру)

CloseProfiles(): tools/player_trial/MainWindow.Flow.Profiles.cs:39 (подписка ProfileClosed), :67 (регистрация ProfileClose), :87 (явная реализация); tools/player_trial/Regression/PreGameProfileEditorRegression.cs:64, 70, 151 (window.CloseProfiles()); tools/player_trial/Regression/DuoRegression.cs:580, 599; tests/DanceLab.View.Tests/ProfilesFeatureTests.CloseProfiles.cs:31, 48 (feature.CloseProfiles()).

SelectProfile(id): tools/player_trial/MainWindow.Flow.Profiles.cs:69, 88; tools/player_trial/MainWindow.Profiles.cs:31 (пересылка); tools/player_trial/Regression/PreGameRegression.cs:777; tools/player_trial/Regression/PreGameTutorialStepsRegression.cs:226, 236; tools/player_trial/Regression/PreGameRitualProfilesRegression.cs:167; tools/player_trial/Regression/DuoRegression.cs:504; tests/DanceLab.View.Tests/ProfilesFeatureTests.SelectProfile.cs:32; tests/DanceLab.View.Tests/FlowPreGameActionsTests.Profiles.cs:26, 28.

OpenProfiles(): tools/player_trial/MainWindow.Flow.Profiles.cs:38, 66, 86; tools/player_trial/MainWindow.Input.cs:776 (голос); tools/player_trial/MainWindow.Flow.Login.cs:149 (OpenProfilesFromLogin); tools/player_trial/Regression/PreGameStylesRecordsRegression.cs:228; tests/DanceLab.View.Tests/ProfilesFeatureTests.OpenProfiles.cs:31; tests/DanceLab.View.Tests/LoginFeatureTests.DuoAnswer.cs:43 (Assert.Contains("OpenProfiles", ...)).

SelectProfileRow(id): tools/player_trial/MainWindow.Flow.Profiles.cs:79, 95; tests/DanceLab.View.Tests/FlowProfileExtraButtonsTests.cs:124.

CancelEditor(): tools/player_trial/PreGameChrome.Navigation.cs:300 (ветка ProfileEdit в GoBack); tools/player_trial/MainWindow.Flow.Profiles.cs:81, 97; tests/DanceLab.View.Tests/FlowProfileExtraButtonsTests.cs:122, 127.

Смежные внутренние методы вида зовут только регистрации окна (MainWindow.Flow.Profiles.cs): ConfirmProfileDelete (:89), SaveEditorFromBand (:90), OpenProfileEdit (:91), OpenProfileDelete (:92), CancelProfileDelete (:93), OpenNewProfileFromList (:94), PickEditorColour (:96). Безоконные тесты вида зовут через chrome: tests/DanceLab.View.Tests/LayoutBandTests.ProfilesScreens.cs:67 (OpenProfileDelete), LayoutBandFixTests.ProfileEdit.cs:35, 57 (OpenProfileEdit), LayoutFitsProfilesTests.cs:127, 147, 168 (OpenProfileEdit, OpenProfileDelete). Shots/: вызовов этих методов не найдено.

## 7. Тесты: каталог состояний, действия, строки ядра, общая проверка шага

- tests/DanceLab.View.Tests/GestureTargetsTree.cs:25-27: internal static partial class GestureTargetsTree; части по семьям: GestureTargetsTree.<семейство>.cs (T111f4b2, T111f4c-j).
- :28-42: класс State(label, screen, feed, interact).
- :45-71: SingleStates(): по состоянию на каждый PreGameScreen (24); профильные :54-61 («Кто играет» :54, «Профиль» :55, «Изменить» :56 через c.OpenProfileEdit(), «Цвет» :57, «Удалить» :58, «История» :59, «Что потренировать» :60, «Мерки» :61).
- :78-116: VariantStates(): каталог NarrowScreens + дополнения + SceneVariants/MiscVariants/RecordVariants/ProfilesVariants (:107-110)/LoginVariants.
- :165-227: CheckState(state): STA, PreGameChrome, feed, CollectTargets по GestureRoot, каждая видимая цель обязана иметь команду (FlowDecl.GetKind).
- tests/DanceLab.View.Tests/GestureTargetsTree.Record.cs:15-27: образец семьи с шагами: RecordVariants() выдаёт два State с подписями «(шаг Main)», «(шаг Second)» и interact-подкормкой.
- tests/DanceLab.View.Tests/GestureTargetsTree.Profiles.cs:12-15: ProfilesVariants() пока yield break, пусто; состояния приносит задача семейства.
- tests/DanceLab.View.Tests/FlowPreGameActionsTests.Profiles.cs:11-30: RegisterProfiles_RegistersFamilyActions (:12-20, 16 целей), ProfilesSelectBuilder_CallNodeWithSameArgument (:22-29). Заглушка узла: tests/DanceLab.View.Tests/FlowPreGameActionsStubNode.Profiles.cs:12-21 (Note по каждому действию).
- src/DanceLab.Core/Flow/PlayerFlow.PreGame.Profiles.cs:17-71: строки ядра Profiles: ProfileOpen на всех 24 экранах (:23-69); Profiles: ProfileClose-мост :34, ProfileNew :35, ProfileCardPrefix :36; Profile: ProfileSelectPrefix-мост :39, DeleteScreen :40, Edit :41, History :42, NextUp :43, Measures :44; ProfileEdit: EditCancel-мост :47, Save-мост :48, Colours :49; ProfileColours: ColourPrefix :53; ProfileDelete: Delete :56, DeleteCancel :57.
- tests/DanceLab.Core.Tests/PlayerFlowPreGameProfilesRowsTests.cs:25-46: массив Cells, 19 клеток (цель, экран, экран после); тест 1 Table_HasFamilyCells :51-64; тест 2 ProfileOpen на всех экранах :67-77; тест 3 счёт целей по именам :81-99; тест 4 строители :105-117; тест 5 действия в списке таблицы :122-129; тест 6 пятно палитры :133-145.
- tests/DanceLab.View.Tests/PreGameStepRowsCoverage.cs:15-51: общая проверка шага: Check(MainWindow, PreGameScreen screen, string step, params CommandKind[] answered) :23; Assert.Equal(step, window.stepReaders.Read(screen)) :25; machine.Jump(PreGame(screen, step)) :27; каждая видимая Press-цель имеет непустую строку :36-44; каждый названный вид строки имеет строку :46-49.
- tests/DanceLab.View.Tests/PreGameStepRowsCoverageTests.cs:58: пример вызова: PreGameStepRowsCoverage.Check(window, PreGameScreen.SceneParams, "Diagonal"); отказ на чужом шаге :74; с видом строки :90.

## 8. Расхождения таблицы контракта (строки 180-195 specs/player/trial-pregame-states.md) с кодом

- 180-181: шаги Profiles.Plain с условиями ProfilesReturnLogin / ProfilesReturn<Экран>: шагов списка нет: RegisterProfilesFlowGuards пуст (tools/player_trial/MainWindow.Flow.Profiles.cs:56-58); адрес возврата: одно значение вида ProfileReturnScreen (tools/player_trial/PreGameChrome.cs:513), пишет Show (tools/player_trial/PreGameChrome.Navigation.cs:90-93).
- 180-184, 187, 190: действие Profiles.Close: действия с именем Profiles.Close нет; мост: цель Profile.Close: клетки на Login и Profiles (src/DanceLab.Core/Flow/PlayerFlow.PreGame.Profiles.cs:25, 34), регистрация зовёт CloseProfiles (tools/player_trial/MainWindow.Flow.Profiles.cs:67); Cancel/Back идут строками LegacyCloseProfiles -> GoBack -> ProfileClosed -> CloseProfiles (src/DanceLab.Core/Flow/PlayerFlow.Screens.cs:55-56; tools/player_trial/MainWindow.Input.cs:515).
- 181: по условию на каждый экран вне поддерева: клетка Profile.Close на Profiles одна и безусловная (мост); различие решает CloseProfiles по ProfileReturnScreen; «отмена в перезаписи»: поле remeasureProfileId (tools/player_trial/Features/ProfilesFeature.cs:295-303).
- 182, 185, 188: действие Profiles.New для Profile.New: действие называется по ключу цели Profile.New (имя = ключ), зовёт OpenNewProfileFromList: редактор с editBack = Profiles, closes = false (tools/player_trial/MainWindow.Flow.Profiles.cs:78; tools/player_trial/PreGameChrome.Profiles.cs:200-204); шага NewFromList нет.
- 183, 186, 189, 191: действие Profiles.Open для Profile.Card:<id>: действие называется Profile.Card:<id>, зовёт SelectProfileCard -> SelectProfileRow: selectedProfileId = id; Show(Profile) (tools/player_trial/MainWindow.Flow.Profiles.cs:79, 95; tools/player_trial/PreGameChrome.Profiles.cs:221-225); различий Plain/DuoSlot/Remeasure в действии нет.
- 189: из Profiles.DuoSlot карточка ведёт на Profile.DuoSlot: отдельного шага нет: карточка всегда Show(Profile), различие держит duoSlotChoosing фичи, читается дальше в SelectProfile (tools/player_trial/Features/ProfilesFeature.cs:199-212).
- 192: Profile.Plain Press Profile.Select:<id> -> цель Вход, действие Profiles.Select: действие называется Profile.Select:<id>; ведёт ApplyProfiles(openLibrary: true) -> Show(Menu) или Tutorial, на вход не ведёт; в таблице клетка: мост Profile на Profile (tools/player_trial/MainWindow.Flow.Profiles.cs:69; tools/player_trial/Features/ProfilesFeature.cs:233-271; src/DanceLab.Core/Flow/PlayerFlow.PreGame.Profiles.cs:39).
- 193: Profile.DuoSlot -> Profiles.SelectForPlace: отдельного действия нет: та же SelectProfile, ветка duoSlotChoosing ведёт Show(Login) (tools/player_trial/Features/ProfilesFeature.cs:199-212).
- 194: Cancel с Profile -> действие ProfileBack: строка Cancel с именем ProfileBack зарегистрирована (tools/player_trial/MainWindow.Input.cs:532), в таблице ядра стоит на экране Profiles (src/DanceLab.Core/Flow/PlayerFlow.Screens.cs:58), не на Profile; Cancel с экрана Profile отдельной строкой в таблице не найден.
- 195: Back с Profile -> HeaderBack на Profiles того же шага списка: HeaderBack -> GoBack -> Show(Profiles) (tools/player_trial/MainWindow.Input.cs:523; tools/player_trial/PreGameChrome.Navigation.cs:296-297); «тот же шаг списка» сегодня совпадает с сохранением profilesPage, но Show при входе на Profiles сбрасывает страницу в 0 (N:117-120).
- Контекст 196-203: шаги ProfileEdit.New/DuoNew/NewFromList/Edit: в коде режимы держат editBack/editBackCloses/loginDuoCreateMode у вида и duoSlotCreating фичи (tools/player_trial/PreGameChrome.Profiles.cs:179-190, 930-940); клеток по шагам нет, Save и EditCancel: мосты (src/DanceLab.Core/Flow/PlayerFlow.PreGame.Profiles.cs:47-48).
- 208: клетка Ritual.RemeasureMeasures объявлена в файле семейства входа: подтверждено (src/DanceLab.Core/Flow/PlayerFlow.PreGame.Login.cs:34-35).

## Пропущено

- tests/DanceLab.View.Tests/PreGameStepRowsCoverageTests.cs читал выборочно (строки с вызовами), полный файл не разбирал.
- Регистрация stepReaders в MainWindow (где вносятся читатели шагов) не искалась: вне перечня брифа, пример вызова дан.
- Regression-файлы вне списка именованных вызовов не проверялись; полный вызовный граф CreateProfile/EditProfile/DeleteProfile/SaveProfiles/ApplyProfiles не собирался (в брифе запрошены только CloseProfiles, SelectProfile, OpenProfiles, SelectProfileRow, CancelEditor).
