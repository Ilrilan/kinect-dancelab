# Факты T111f4g: строки таблицы, регистрации и вид профилей

(collected 2026-12-25, read-only)

Note: body in English because bash templates here are ASCII-only (brief rule); chat report to the PM is Russian. Line numbers are today's working tree.

## 1. Table rows today: four screens

Screen-level Cancel/Back rows: src/DanceLab.Core/Flow/PlayerFlow.Screens.cs (ScreensRows).
- Profiles :54-56: Cancel -> S(Profiles), action "LegacyCloseProfiles" (bridge); Back -> S(Profiles), "LegacyCloseProfiles" (bridge).
- Profile :57-59: Cancel -> S(Profiles), "ProfileBack"; Back -> S(Profiles), "HeaderBack".
- ProfileEdit :60-62: Cancel -> S(ProfileEdit), "LegacyCancelEditor" (bridge); Back -> S(ProfileEdit), "LegacyCancelEditor" (bridge).
- ProfileColours :63-65: Cancel -> S(ProfileEdit), "ShowProfileEdit"; Back -> S(ProfileEdit), "HeaderBack".

Legacy bridges (bodies):
- LegacyCloseProfiles: registered CancelRow("LegacyCloseProfiles", step => preGame.GoBack()) at tools/player_trial/MainWindow.Input.cs:515. Today's body = GoBack(); GoBack case Profiles -> ProfileClosed?.Invoke() (tools/player_trial/PreGameChrome.Navigation.cs:293-295); subscription preGame.ProfileClosed += CloseProfiles (tools/player_trial/MainWindow.Flow.Profiles.cs:39) -> ProfilesFeature.CloseProfiles() (tools/player_trial/Features/ProfilesFeature.cs:295-303): cancelled = remeasureProfileId != null :297, clears remeasureProfileId / duoSlotChoosing / duoSlotCreating :298-300, SetLoginDuoCreateMode(false) :301, Show(cancelled ? Profile : ProfileReturnScreen) :302.
- LegacyCancelEditor: registered CancelRow(..., step => preGame.GoBack()) at MainWindow.Input.cs:516. GoBack case ProfileEdit -> CancelEditor() (Navigation.cs:299-301) -> PreGameChrome.CancelEditor() (tools/player_trial/PreGameChrome.Profiles.cs:930-940): if (editBackCloses || loginDuoCreateMode) -> ProfileClosed?.Invoke() :932-936 (same CloseProfiles path); else editingProfileId = null; Show(editBack) :938-939.

Press rows: src/DanceLab.Core/Flow/PlayerFlow.PreGame.Profiles.cs, PreGameProfilesRows() :17-71.
- Login :23-25: PressCell Profile.Open -> S(Profiles) :24; BridgeCell Profile.Close -> S(Login) :25.
- Profiles :32-36: PressCell Profile.Open -> S(Profiles) :33; BridgeCell Profile.Close -> S(Profiles) :34; PressCell Profile.New -> S(ProfileEdit) :35; PressCell Profile.Card: -> S(Profile) :36.
- Profile :37-44: PressCell Profile.Open :38; BridgeCell Profile.Select: -> S(Profile) :39; PressCell Profile.DeleteScreen -> S(ProfileDelete) :40; PressCell Profile.Edit -> S(ProfileEdit) :41; PressCell Profile.History -> S(History) :42; PressCell Profile.NextUp -> S(NextUp) :43; PressCell Profile.Measures -> S(Measures) :44.
- ProfileEdit :45-49: PressCell Profile.Open :46; BridgeCell Profile.EditCancel -> S(ProfileEdit) :47; BridgeCell Profile.Save -> S(ProfileEdit) :48; PressCell Profile.Colours -> S(ProfileColours) :49.
- ProfileColours :51-53: PressCell Profile.Open :52; PressCell Profile.Colour: -> S(ProfileEdit) :53.

Target names and builders: src/DanceLab.Core/Flow/Targets.PreGame.Profiles.cs: Profile.Open :18, Profile.Close :24, Profile.Save :28, Profile.Select: :32, Profile.Delete :36, Profile.DeleteScreen :39, Profile.DeleteCancel :43, Profile.Edit :46, Profile.History :49, Profile.NextUp :52, Profile.Measures :55, Profile.Colours :58, Profile.New :62, Profile.EditCancel :66, Profile.Card: :70, Profile.Colour: :74; builders ProfileSelect(id) :78-86, ProfileCard(id) :90-98, ProfileColour(index) :102-105.

Steps: exist for Profiles, Profile, ProfileEdit; absent for ProfileColours.
- src/DanceLab.Core/Flow/PreGameSteps.Profiles.cs: :10 ProfilesSteps = Plain, FromLogin, DuoSlot, Remeasure; :13 ProfileSteps = Plain, DuoSlot; :16 ProfileEditSteps = New, DuoNew, NewFromList, Edit.
- Wired into PreGameSteps.All at src/DanceLab.Core/Flow/PreGameSteps.cs :41-43; ProfileColours absent from All (:39-49).
- No step-keyed rows exist for these screens: the arrays have no consumers besides PreGameSteps.cs :41-43 (grep over src/DanceLab.Core/Flow found none); family rows are screen-level only.

## 2. Registrations

Press rows registered by button target: tools/player_trial/MainWindow.Flow.Profiles.cs, RegisterProfilesFlowActions :64-82 (all actions.Register(Targets.X, ...)); explicit IProfilesFlowNode impls :85-97; window wrappers in tools/player_trial/MainWindow.Profiles.cs: :25 OpenProfiles, :27 CreateProfile, :29 EditProfile, :31 SelectProfile, :33 DeleteProfile, :39 CloseProfiles (all -> Features/ProfilesFeature.cs).
- :66 Profile.Open -> node.OpenProfiles() -> MainWindow.OpenProfiles() (MainWindow.Profiles.cs:25) -> ProfilesFeature.OpenProfiles() (Features/ProfilesFeature.cs:141-146).
- :67 Profile.Close -> node.CloseProfiles() -> MainWindow.CloseProfiles() (MainWindow.Profiles.cs:39) -> Feature.CloseProfiles() :295-303.
- :68 Profile.Save -> node.SaveProfile() -> preGame.SaveEditorFromBand() (PreGameChrome.Profiles.cs:916-919) -> SaveEditor :979-998 -> ProfileEdited event + Show(Profile) :991-992, or ProfileCreated :996.
- :69 Profile.Select: -> node.SelectProfile(Targets.AfterColon(step)) -> MainWindow.SelectProfile(id) (MainWindow.Profiles.cs:31) -> Feature.SelectProfile() :197-235.
- :70 Profile.Delete -> node.DeleteSelectedProfile() -> preGame.ConfirmProfileDelete() (Chrome.Profiles.cs:897-906): ProfileDeleted :901, Show(Profiles) :905.
- :71 Profile.DeleteScreen -> node.OpenDeleteScreen() -> preGame.OpenProfileDelete() (Chrome :211-219).
- :72 Profile.DeleteCancel -> node.CancelDeleteScreen() -> preGame.CancelProfileDelete() (Chrome :909-913).
- :73 Profile.Edit -> node.EditSelectedProfile() -> preGame.OpenProfileEdit() (Chrome :193-197).
- :74 Profile.History -> node.ShowScreen(History) -> preGame.Show (impl :85); :75 Profile.NextUp, :76 Profile.Measures, :77 Profile.Colours likewise.
- :78 Profile.New -> node.OpenNewProfileFromList() -> preGame.OpenNewProfileFromList() (Chrome :200-204).
- :79 Profile.Card: -> node.SelectProfileCard(AfterColon) -> preGame.SelectProfileRow(id) (Chrome :221-225).
- :80 Profile.Colour: -> node.PickProfileColour(Targets.Number(step)) -> preGame.PickEditorColour(index) (Chrome :922-926).
- :81 Profile.EditCancel -> node.CancelProfileEditor() -> preGame.CancelEditor() (Chrome :930-940).
- Guards: RegisterProfilesFlowGuards is EMPTY (:56-58; comment says family conditions registered here, T111f4c-j) - no conditions registered today.
- Subscriptions :36-53: ProfileOpened -> OpenProfiles :38, ProfileClosed -> CloseProfiles :39, ProfileCreated -> CreateProfile :44, ProfileEdited -> EditProfile :45, ProfileDeleted -> DeleteProfile :46.
- View test: tests/DanceLab.View.Tests/FlowPreGameActionsTests.cs :18-28 (real FlowActions + NodeStub), fact RegisterProfiles_RegistersAllSixteenTargets :80-89 (16 names :84-88), builders pass same argument :142-149.

Cancel/Back rows registered by action-name string: tools/player_trial/MainWindow.Input.cs (all bodies end in preGame.GoBack(), switch at PreGameChrome.Navigation.cs:264-316):
- :515 CancelRow("LegacyCloseProfiles", step => preGame.GoBack())
- :516 CancelRow("LegacyCancelEditor", step => preGame.GoBack())
- :523 actions.Register("HeaderBack", step => preGame.GoBack())
- :532 CancelRow("ProfileBack", step => preGame.GoBack())
- :533 CancelRow("ShowProfileEdit", step => preGame.GoBack())
Split: Press cells dispatch by button target (prefix keys parsed by Targets.AfterColon / Targets.Number); Cancel/Back cells dispatch by action name.

## 3. Mode data

List-open modes:
- ProfileReturnScreen: tools/player_trial/PreGameChrome.cs:513 (public property, private set, default Records). Single writer: PreGameChrome.Navigation.cs:90-92 in Show (entering subtree from a non-profile screen while !remeasureMode). Readers: Navigation.cs:562-565 (back caption), Features/ProfilesFeature.cs:302, LoginFeature.cs:775 (per prior report).
- remeasureProfileId: storage Features/ProfilesFeature.cs:87; proxy MainWindow.cs:381; ILoginHost proxy MainWindow.Login.cs:65; chrome Show param PreGameChrome.Navigation.cs:66 sets remeasureMode :105 and remeasureName :106. Writers: MainWindow.Flow.Login.cs:76 (null), :86 (id); MainWindow.Duo.cs:520 (null); MainWindow.Startup.cs:158 (demo id); Features/LoginFeature.cs:624,744,754 (null); ProfilesFeature.cs:298 (null, CloseProfiles). Readers: ProfilesFeature.cs:297 (cancelled flag); chrome remeasure UI PreGameChrome.Login.cs:77,653,660-662,750,842-847.
- remeasureMode: PreGameChrome.cs:880; written Navigation.cs:105; read Navigation.cs:90; Login.cs:77,653,660,750,842,847.
- remeasureName: PreGameChrome.cs:883; written Navigation.cs:106; read Login.cs:662.
- duoSlotChoosing: Features/ProfilesFeature.cs:89; proxies MainWindow.cs:454 and MainWindow.Login.cs:75 (ILoginHost). Writers: Features/LoginFeature.cs:652 (0/1 by side), :185 (null); ProfilesFeature.cs:201, :299 (null). Reader: Feature.SelectProfile :199-212 (slot branch: attach profile, Show(Login) :210).
- duoSlotCreating: Features/ProfilesFeature.cs:91; proxies MainWindow.cs:457 and MainWindow.Login.cs:76. Writers: LoginFeature.cs:661 (0/1) + SetLoginDuoCreateMode(true) :662 + preGame.OpenNewProfileScreen() :663; LoginFeature.cs:186 (null); ProfilesFeature.cs:159, :300 (null). Reader: Feature.CreateProfile :157-171 (slot branch: create + attach, Show(Login) :169).
- loginDuoCreateMode (view): PreGameChrome.cs:757; written PreGameChrome.Login.cs:88 (SetLoginDuoCreateMode :86); read Login.cs:79 (property LoginDuoCreateMode) and PreGameChrome.Profiles.cs:932 (CancelEditor). SetLoginDuoCreateMode callers: ProfilesFeature.cs:160, :301 (false), LoginFeature.cs:662 (true).

Editor data:
- editingProfileId: PreGameChrome.cs:534; written Chrome.Profiles.cs:181 (OpenProfileEditor), cleared :938 (CancelEditor) and :988 (SaveEditor); read Chrome.Profiles.cs:731 (RebuildProfileEdit), :848 (RebuildProfileColours), :918 (SaveEditorFromBand), PreGameChrome.Login.cs:83 (EditingProfileId property), :206 (remeasure button enabled).
- editBack: PreGameChrome.cs:550 (default Profile); written Chrome.Profiles.cs:182; read Navigation.cs:574 (editor back caption).
- editBackCloses: PreGameChrome.cs:554; written Chrome.Profiles.cs:183; read Navigation.cs:569 and Chrome.Profiles.cs:932.
- Single writer of all three: OpenProfileEditor(id, back, closes) Chrome.Profiles.cs:179-190. Callers: OpenNewProfileScreen :146-150 (null, Profile, closes=true) - reached from Login row Login.NewProfile (MainWindow.Flow.Login.cs:122, :148) and duo-slot creation (LoginFeature.cs:661-663); OpenProfileEdit :193-197 (selectedProfileId, Profile, closes=false) - from Profile.Edit (MainWindow.Flow.Profiles.cs:73, :91); OpenNewProfileFromList :200-204 (null, Profiles, closes=false) - from Profile.New (:78, :94).
- Duo-slot creation mode is carried by duoSlotCreating (feature) + loginDuoCreateMode (view), not by editBack/editBackCloses; CancelEditor routes it out via loginDuoCreateMode :932.
- Palette: the editor "Colour >" band button carries the table target: new BandItem("..., CommandKind.Press, Targets.ProfileColours) at PreGameChrome.Profiles.cs:739 (goes through the table row Profile.Colours, action registered at MainWindow.Flow.Profiles.cs:77 -> preGame.Show). OpenProfileColours :206-209 has one external caller MainWindow.Startup.cs:411 (regression). PickEditorColour(index) :922-926 (editorColorIndex = index, Show(ProfileEdit)).

## 4. PreGameScreen values and profile subtree

Enum: src/DanceLab.Core/Flow/Screens.cs:18. Values: Login :20, Menu :22, Styles :24, Records :26, Record :28, Camera :32, Views :35, Profiles :38, Profile :40, ProfileEdit :42, ProfileColours :44, ProfileDelete :46, History :48, NextUp :50, Measures :52, PreviewOffer :55, PreviewDone :58, Tutorial :60, SceneCheck :63, SceneParams :66, SceneSetup :69, Scene3d :72, Settings :76, Stub :80.
IsProfileScreen: tools/player_trial/PreGameChrome.Profiles.cs:153-169. In subtree: Profiles, Profile, ProfileEdit, ProfileColours, ProfileDelete, History, NextUp, Measures (:157-165). Outside: Login, Menu, Styles, Records, Record, Camera, Views, PreviewOffer, PreviewDone, Tutorial, SceneCheck, SceneParams, SceneSetup, Scene3d, Settings, Stub.

## 5. Tests

Core rows: tests/DanceLab.Core.Tests/PlayerFlowPreGameProfilesRowsTests.cs (T111f5d2a2): Cells :25-46 list all family Press cells (Profile.Open on Menu/Login/Profile :27-29; Profile.Close on Profiles/Login :30-31; Profile.New :32; Profile.Card: :33; Profile.Save :34; Profile.Select: :35; Profile.Delete :36, Profile.DeleteScreen :37, Profile.DeleteCancel :38; Profile.Edit :39; Profile.History :40, Profile.NextUp :41, Profile.Measures :42; Profile.Colours :43; Profile.Colour: :44; Profile.EditCancel :45). Facts: each cell exists, action name = target, single unconditional edge, no guard :51-64; Profile.Open on every pregame screen :66-77; family Press keys counted by name :79-99; builders reject empty/colon args :101-117; targets listed among table actions :119-129; Profile.Colour row only on Colours screen :131-145.
Core bridges: tests/DanceLab.Core.Tests/PlayerFlowPreGameBridgeTests.cs (T111f5d2a4): PathBridges :21-37, profile entries: (Login, Profile.Close) :30, (Profiles, Profile.Close) :31, (ProfileEdit, Profile.Save) :32, (ProfileEdit, Profile.EditCancel) :33, (Profile, Profile.Select:) :34. Facts: bridges marked, single unconditional, same-screen target :52-66; other same-screen Press cells unmarked :68-99; exactly 10 Legacy rows carry Bridge :115-146; total marked rows 24 :182-211.
Core flow: tests/DanceLab.Core.Tests/FlowTests.cs: AllowedColumns :20-46 (Profiles/Profile/ProfileEdit/ProfileColours/ProfileDelete/History/NextUp/Measures have Cancel+Back at :29-36); Bridges :71-83 (profile entries :79-82: Profiles Cancel/Back -> LegacyCloseProfiles, ProfileEdit Cancel/Back -> LegacyCancelEditor); BackTargets :88-110 (Profile -> Profiles :102, ProfileColours -> ProfileEdit :103, ProfileDelete/History/NextUp/Measures -> Profile :104-107); facts: Bridges_NamedLegacy_LeadToSameState :306-339; BackRows_UnconditionalHeaderBackByGoBack_ConditionalAreLegacyBridges :419-422; OldBackActionNames_GoneFromTable_ProfileBackOnlyOnCancelRows :459-512 (ProfileBack exactly on Cancel rows of Profile + 4 sub-screens, count 5 :509; Profile Cancel action equals "ProfileBack" :511-512).
Rows-tests files: dedicated for the four screens is PlayerFlowPreGameProfilesRowsTests.cs (Press rows). Login family rows (incl. the ProfileEdit-screen RemeasureMeasures cell) are read by tests/DanceLab.Core.Tests/PlayerFlowPreGameLoginRowsTests.cs: cells at :23 (Duo.SlotProfile: Login -> Profiles), :24 (Duo.SlotNewProfile: Login -> ProfileEdit), :29 (Login.NewProfile -> ProfileEdit), :30 (Login.PickProfile -> Profiles), :31 (ProfileEdit, Ritual.RemeasureMeasures -> Login). Other PlayerFlowPreGame*RowsTests.cs cover other families by name (CameraStep, Misc, Record, Scene, SceneSetupStep, SettingsStep).
View: tests/DanceLab.View.Tests/FlowPreGameActionsTests.cs - see section 2 (registrations via real FlowActions + NodeStub; 16 profile targets :84-88; builder argument :142-149). tests/DanceLab.View.Tests/GestureTargetsTree.cs :48-61 builds profile states screen-level (no steps); :107 merges ProfilesVariants(). tests/DanceLab.View.Tests/GestureTargetsTree.Profiles.cs :12-15: ProfilesVariants() is EMPTY (yield break) - step states for T111f4c-j not yet in the catalog. tests/DanceLab.View.Tests/FlowPreGameActionsStubNode.cs :15: NodeStub implements IProfilesFlowNode among five families; tests/DanceLab.View.Tests/FlowPreGameActionsStubNode.Profiles.cs :12-23: all 12 members record calls.

## 6. Contract table vs code (visible differences)

Contract: specs/player/trial-pregame-states.md :178-211 (section "Profiles and editor").
1. Contract rows are keyed by steps (:180-209); code rows are screen-level only (section 1); step names exist (PreGameSteps.Profiles.cs) but are unused in the table. The translation task must create step rows.
2. :180-181 Close conditions ProfilesReturnLogin / ProfilesReturn<screen>: no guards registered today (RegisterProfilesFlowGuards empty, MainWindow.Flow.Profiles.cs:56-58); Profiles Cancel/Back are unconditional LegacyCloseProfiles bridges (Screens.cs:55-56; Input.cs:515).
3. :182 Profile.New -> ProfileEdit.NewFromList and :185 FromLogin -> ProfileEdit.New: one Profile.New cell to S(ProfileEdit) today (PreGame.Profiles.cs:35); variant decided by OpenNewProfileFromList (Chrome:202), no step distinction.
4. :188 Profiles.DuoSlot Profile.New -> ProfileEdit.DuoNew (Profiles.NewForPlace): no such cell on Profiles today; duo editor opens from Login rows (Duo.SlotNewProfile: Targets.PreGame.Login.cs:53, row PlayerFlow.PreGame.Login.cs:27; LoginFeature.cs:661-663).
5. :190 Profiles.Remeasure Close -> Profile.Plain: today CloseProfiles shows Profile only when remeasure cancel (ProfilesFeature.cs:297, :302).
6. :191 Profiles.Remeasure Profile.Card:<id> -> Tutorial/Menu (Profiles.Select, condition TutorialDue): today card cell targets S(Profile) (PreGame.Profiles.cs:36) - behavior differs from contract.
7. :193 Profile.Plain Press Ritual.RemeasureMeasures -> Login.Remeasure: NOT confirmed - no such cell on the Profile screen today (grep over src/DanceLab.Core/Flow finds RemeasureMeasures only at PlayerFlow.PreGame.Login.cs:35 and the constant Targets.PreGame.Login.cs:29). :209 ProfileEdit Press Ritual.RemeasureMeasures -> Login.Remeasure: EXISTS, but declared in the LOGIN family file ([S(PreGameScreen.ProfileEdit)] = LoginRow(...), PlayerFlow.PreGame.Login.cs:34-35; tested at PlayerFlowPreGameLoginRowsTests.cs:31) - ProfileEdit rows are split across two family files (Profiles and Login).
8. :195-196 Profile Cancel/Back -> Profiles (same list step): today Cancel -> ProfileBack -> GoBack -> Show(Profiles) (Input.cs:532; Navigation.cs:296-298); Back -> HeaderBack -> same GoBack (Input.cs:523) - screen-level, no step.
9. :197 and :201 Save -> Tutorial/Menu with TutorialDue condition: today BridgeCell Profile.Save; path SaveEditor -> ProfileCreated -> Feature.CreateProfile -> ApplyProfiles -> TutorialDue ? OpenTutorial : Show(Menu) (ProfilesFeature.cs:264-271); condition is not in the table.
10. :199 DuoNew Save -> Login.Duo (Profile.CreateForPlace): today bridge Profile.Save -> CreateProfile duoSlotCreating branch -> Show(Login) (ProfilesFeature.cs:157-171).
11. :202 NewFromList EditCancel/Cancel/Back -> Profiles.Plain (ProfileEdit.Cancel): today CancelEditor editBack=Profiles, closes=false -> Show(Profiles) (Chrome:202, :938-939); Cancel/Back are LegacyCancelEditor bridge rows.
12. :206-207 ProfileColours rows match today: band button carries target Targets.ProfileColours (Chrome:739) -> registered action ShowScreen(ProfileColours) (MainWindow.Flow.Profiles.cs:77); PickEditorColour -> Show(ProfileEdit) (Chrome:922-926); Cancel ShowProfileEdit / Back HeaderBack -> GoBack -> Show(ProfileEdit) (Input.cs:533, :523; Navigation.cs:302-304).
13. :208 ProfileEdit Profile.Open -> Profiles: cell exists (PreGame.Profiles.cs:46), matches screen-level.
14. Note :211 (ProfileReturnScreen stays view data) matches today (section 3).

Not confirmed / unclear:
- Line drift vs prior report: facts-t111f4-login-profiles.md (24.12) cites CancelEditor at Profiles.cs:961-971 and OpenNewProfileFromList :200-202; today CancelEditor is :930-940 and OpenNewProfileFromList :200-204 (file shifted by T111f5d2z1 additions).
- CancelRow vs actions.Register difference (registration machinery in MainWindow.Input.cs): both wrap FlowActions; internals not inspected.
- Comment at MainWindow.Flow.Profiles.cs:77 cites PreGameChrome.Profiles.cs:762 for the "Colour >" view action; today the button is a BandItem with the table target at :739 - stale citation.
