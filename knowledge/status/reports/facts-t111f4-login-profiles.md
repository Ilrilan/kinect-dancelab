# T111f4, разведка 2: вход соло и вдвоём, возвраты профилей и ряда ракурсов (24.12.2026)

Назначение: факты для подпунктов контракта T111f4 «внутренние шаги экранов как шаги состояний» (`specs/player/trial-architecture.md`) по областям входа (соло и вдвоём) и возвратов «откуда пришли»; дополняет общий список `facts-t111f4-bridges.md`. Собрано исполнителем-разведчиком (только чтение кода) 24.12.2026 на основной ветке 84431bb. Итог разведчика: девять полей входа с объявлениями, писателями и читателями (включая два разных ritualMatch: MainWindow.cs:375 и PreGameChrome.cs:868); девять установок пары ответов таблицей; путь после входа с условиями обучения (TutorialFeature.cs:163-167) и быстрой проверки (SceneCheckFeature.cs:362-378); писатель ProfileReturnScreen один (Navigation.cs:90-93), писатель editBack и editBackCloses один (OpenProfileEditor), таблица восьми способов открыть список профилей и редактор; secondRowOpen с пятью писателями и CameraRowBack; пять неясных пунктов. Не собрано: читатели duoSoloAsked и читатель playersCount при запуске попытки, имя метода-владельца строк 738-841 PreGameChrome.Login.cs. Номера строк установок пары ответов в брифе разведчика были смещены на 7-9 строк от фактических. Ведущий принял отчёт как собрание фактов; сверка формулировок с кодом делается при написании подпунктов. Ниже отчёт разведчика.

# Разведка 2 для T111f4: вход соло и вдвоём, возвраты профилей и ракурсов

Дата: 24.12.2026. Только факты, только чтение кода. Формат: файл:строка.


## 1. Поля входа: объявления, писатели, читатели

Хранилища нескольких полей живут в ProfilesFeature (фича профилей), MainWindow держит прокси-свойства, LoginFeature ходит через ILoginHost.

- duo: MainWindow.cs:401 (private bool duo;). Писатели: MainWindow.Login.cs:52 (прокси ILoginHost.Duo), LoginFeature.cs:613 (false, EnterSolo), LoginFeature.cs:678 (true, StartDuoDemo), MainWindow.Duo.cs:478 (true, EnterDuo). Прямых читателей поля вне MainWindow/LoginFeature в выборках нет; значение уходит в вид через SetPlayersSwitch(duo, playersCount): LoginFeature.cs:617, 671, 683; MainWindow.Duo.cs:513.
- playersCount: MainWindow.cs:404 (private int playersCount = 1;). Писатели: MainWindow.Login.cs:53 (прокси), LoginFeature.cs:614 (1, EnterSolo), LoginFeature.cs:670 (count == 2 ? 2 : 1, SetPlayersCount), LoginFeature.cs:679 (2, StartDuoDemo), MainWindow.Duo.cs:479 (2, EnterDuo). Читатели: LoginFeature.cs:671, 683 (SetPlayersSwitch); где игроками определяется запуск попытки (T107d), в собранные файлы не попал.
- duoSlotChoosing: ProfilesFeature.cs:89 (internal int? duoSlotChoosing;), прокси MainWindow.cs:454, LoginFeature.cs:104. Писатели: LoginFeature.cs:652 (0 или 1, OpenDuoSlotProfiles), LoginFeature.cs:185 (null, ResetDuoLogin), ProfilesFeature.cs:201 (null, SelectProfile для места), ProfilesFeature.cs:299 (null, CloseProfiles). Читатель: ProfilesFeature.cs:157 и 199 (duoSlotCreating/duoSlotChoosing is int slot).
- duoSlotCreating: ProfilesFeature.cs:91, прокси MainWindow.cs:457, LoginFeature.cs:105. Писатели: LoginFeature.cs:661 (0 или 1, OpenDuoSlotNewProfile), LoginFeature.cs:186 (null, ResetDuoLogin), ProfilesFeature.cs:159 (null, CreateProfile, ветка места вдвоём), ProfilesFeature.cs:300 (null, CloseProfiles). Читатель: ProfilesFeature.cs:157.
- duoSlotProfiles: ProfilesFeature.cs:93 (internal readonly UserProfile?[] duoSlotProfiles = { null, null };). Писатели (элементы): LoginFeature.cs:182-183 (null, ResetDuoLogin), LoginFeature.cs:472 (tick.Pin[i], StepRitualDuo), LoginFeature.cs:642 (профиль, AcceptDuoSlot), ProfilesFeature.cs:166 (новый профиль, CreateProfile места), ProfilesFeature.cs:205 (выбранный профиль, SelectProfile места), Regression/DuoRegression.cs:663, 676 (null). Читатели: LoginFeature.cs:611 (EnterSolo), MainWindow.Duo.cs:474-476 (EnterDuo), MainWindow.Capture.cs:195 (KnownBuilds(duoSlotProfiles, current)).
- duoSoloAsked: ProfilesFeature.cs:95 (internal readonly bool[] duoSoloAsked = { false, false };). Писатели (элементы): LoginFeature.cs:187-188 (false, ResetDuoLogin), LoginFeature.cs:473 (false, StepRitualDuo, место закрепило профиль), LoginFeature.cs:643 (false, AcceptDuoSlot), ProfilesFeature.cs:167 (false, CreateProfile места), ProfilesFeature.cs:206 (false, SelectProfile места). Читатели массива не собраны (см. раздел 6).
- duoConfirmDeclined: MainWindow.cs:420 (private bool duoConfirmDeclined;), прокси MainWindow.Login.cs:77, LoginFeature.cs:106. Писатели: LoginFeature.cs:190 (false, ResetDuoLogin), LoginFeature.cs:280 (false, ApplyLoginPeople, людей меньше двух), LoginFeature.cs:301 (false, SwitchLoginMode), MainWindow.Flow.Login.cs:97 (true, DeclineDuoConfirm). Читатель: LoginFeature.cs:272 (DuoLoginText.DuoOfferFor(people, soloDone, duoConfirmDeclined, remeasureProfileId == null)).
- ritualMatch: два разных поля с одним именем.
  - Узел: MainWindow.cs:375 (private ProfileMatch ritualMatch = new ProfileMatch(null, 0.0);), интерфейс ILoginHost.RitualMatch: MainWindow.Login.cs:61. Писатели: LoginFeature.cs:155 (пустой, ShowLogin), LoginFeature.cs:294 (пустой, SwitchLoginMode), LoginFeature.cs:388 (step.Match, StepRitual, исход Finished), LoginFeature.cs:403 (пустой, RestartDue), MainWindow.Startup.cs:222 (профиль «Демо» со сходством между SuggestAt и KnownAt, снапшот login-suggest). Читатели вне фичи: MainWindow.Flow.Login.cs:68 (EnterAsCurrentProfile), Regression/CaptureRegression.cs:140-142, MainWindow.cs:861 (RitualMatchForChecks).
  - Вид: PreGameChrome.cs:868 (private ProfileMatch ritualMatch). Писатель: PreGameChrome.Login.cs:355 (SetRitual, параметр match). Читатели: PreGameChrome.Login.cs:641-645.
- remeasureProfileId: хранилище ProfilesFeature.cs:87 (internal string? remeasureProfileId;), прокси MainWindow.cs:381, LoginFeature.cs:94, параметр Show: PreGameChrome.Navigation.cs:66. Писатели: MainWindow.Flow.Login.cs:74 (null, EnterAsCurrentProfile без профиля), MainWindow.Flow.Login.cs:83 (id, RemeasureMeasures), LoginFeature.cs:624 (null, EnterSolo без профиля), LoginFeature.cs:744 (null, EnterAs), LoginFeature.cs:754 (null, FinishRemeasure), MainWindow.Duo.cs:520 (null, EnterDuo без левого профиля), MainWindow.Startup.cs:158 (id профиля «Демо», снапшот login-remeasure), ProfilesFeature.cs:298 (null, CloseProfiles). Читатели: LoginFeature.cs:225 (DuoLoginEngaged: перезапись всегда одиночная), LoginFeature.cs:360 (шаг ритуала), LoginFeature.cs:752 (FinishRemeasure).

## 2. HeadAnswer: пары «да/нет» на входе (PreGameChrome.Login.cs)

Все установки: 393, 543, 748, 764, 787, 792, 801, 813, 819 (бриф называл 536, 755, 778, 783, 792, 804, 810: смещение 7-9 строк). Плюс общий сброс при любой смене экрана: PreGameChrome.Navigation.cs:158.

| строка | пара | состояние входа | «да» (кивок) | «нет» (покачивание) |
| --- | --- | --- | --- | --- |
| 393 | (null, null) | уход с входа вдвоём (тело SetLoginDuo(false), 365-398) | ответа нет | ответа нет |
| 543 | (VoiceYes, VoiceNo) | вход вдвоём активен, вопрос без места (T110aa, S23) | DuoAnswerRequested(true), PreGameChrome.Login.cs:533-536 → MainWindow.Flow.Login.cs:54, ApplyDuoAnswer(null, true) | DuoAnswerRequested(false), Login.cs:538-541 → ApplyDuoAnswer(null, false) |
| 748 | (null, null) | перестройка ряда кнопок входа (ключ loginButtonsKey, 740-746): вопроса нет до веток | нет | нет |
| 764 | (Confirm, Decline) | подтверждение «Играем вдвоём?» (LoginDuoConfirmOffer, 752-769) | DuoConfirmRequested (756) → EnterDuoMode, MainWindow.Flow.Login.cs:55, 88-91 → SwitchLoginMode(true) | DuoDeclineRequested (761) → DeclineDuoConfirm, Flow.Login.cs:56, 95-98: duoConfirmDeclined = true, вопрос скрыт |
| 787 | (Accept, null) | соло, Done, known (783-789) | LoginAccepted (774) → EnterAsCurrentProfile, Flow.Login.cs:44, 66-77 | ответа нет |
| 792 | (Accept, PickProfile) | соло, Done, suggest (790-796) | «Это я» → LoginAccepted → вход | «Выбрать профиль» → ProfileOpened (779) → OpenProfiles, MainWindow.Flow.Profiles.cs:38 → ProfilesFeature.cs:141-146 |
| 801 | (OpenNewProfileScreen, PickProfile) | соло, Done, без совпадения (797-804) | «Новый профиль» → OpenNewProfileScreen, PreGameChrome.Profiles.cs:146-150 | «Выбрать профиль» → ProfileOpened → список профилей |
| 813 | (Accept, suggest ? PickProfile : null) | соло, TimedOut, known или suggest (806-815) | «Это я» → вход | «Выбрать профиль», только при suggest |
| 819 | (PickProfile, PickProfile) | соло, TimedOut, без совпадения (816-820) | «Выбрать профиль» | «Выбрать профиль» |

Отдельно: перезапись мерок, ряд входа: кнопка «Отмена» зовёт ProfileClosed (Login.cs:837-840), подписка CloseProfiles: MainWindow.Flow.Profiles.cs:39.

## 3. Путь после опознавания

EnterAsCurrentProfile: MainWindow.Flow.Login.cs:66-77 (бриф называл 61-72). ritualMatch.Profile != null → EnterAs(ritualMatch.Profile, ritualMeasures); иначе remeasureProfileId = null и preGame.Show(PreGameScreen.Menu) (S140).

EnterAs: LoginFeature.cs:734-747. Обновляет профиль (LastUsed, мерки версией), remeasureProfileId = null, ApplyProfiles(openLibrary: true), затем OpenSceneCheckAfterLogin() (LoginFeature.cs:746).

ApplyProfiles(openLibrary: true): ProfilesFeature.cs:248-273. openLibrary: если TutorialDue() (ProfilesFeature.cs:264) → OpenTutorial(), иначе Show(Menu) (270).

TutorialDue вычисляется: TutorialFeature.cs:163-167: uiMode == Game && stage == PreGame && session != null && profiles.Current.TutorialDoneUtc == null (S80). Прокси: ProfilesFeature.cs:131, MainWindow.Tutorial.cs:28.

OpenSceneCheckAfterLogin: SceneCheckFeature.cs:362-378 (через MainWindow.SceneCheck.cs:30, LoginFeature.cs:123). Условия дословно: session == null или CurrentScreen != Menu → выход, ничего не открывается (364-367); scene.Screen == null → Show(SceneCheck) + SetSceneCheckNoScreen(true), предложение настройки без экрана (369-374); иначе StartSceneCheck() → Show(SceneCheck) (377, 382-395). Итог: обучение перебивает проверку (проверка требует открытого меню); без сенсорной сессии не открывается ни то, ни другое (комментарий 355-360).

## 4. Возвраты профилей

Поля:
- ProfileReturnScreen: PreGameChrome.cs:513 (public PreGameScreen ProfileReturnScreen { get; private set; } = PreGameScreen.Records). Единственный писатель: Navigation.cs:90-93 в Show: IsProfileScreen(screen) && !IsProfileScreen(CurrentScreen) && !remeasureMode → ProfileReturnScreen = CurrentScreen. Читатели: ProfilesFeature.cs:302 (CloseProfiles), Navigation.cs:562-565 (текст «‹ Назад» списка: Menu → «‹ Главное», Login → «‹ Назад», Styles → «‹ Стили», иначе «‹ Записи»), LoginFeature.cs:775 (LoginMeasures: мерки входа только при ProfileReturnScreen == Login).
- editBack: PreGameChrome.cs:550 (private PreGameScreen editBack = PreGameScreen.Profile). editBackCloses: PreGameChrome.cs:554 (private bool editBackCloses). Единственный писатель обоих: OpenProfileEditor, Profiles.cs:179-183. Читатели: Navigation.cs:569-574 (текст кнопки редактора: editBackCloses, иначе editBack == Profiles → «‹ Кто играет» : «‹ Профиль»), Profiles.cs:963-970 (CancelEditor).

Ключевые тела:
- OpenNewProfileScreen: Profiles.cs:146-150: редактор (null, back = Profile, closes = true), Show(ProfileEdit).
- OpenProfileEdit («Изменить» на «Профиле»): Profiles.cs:193-197: (selectedProfileId, Profile, false).
- OpenNewProfileFromList («Новый профиль» списка «Кто играет»): Profiles.cs:200-202: (null, Profiles, false).
- CancelEditor: Profiles.cs:961-971: editBackCloses или loginDuoCreateMode → ProfileClosed (окно); иначе editingProfileId = null, Show(editBack).
- GoBack: Navigation.cs:264-309: Profiles → ProfileClosed (293-295), Profile → Show(Profiles) (296-298), ProfileEdit → CancelEditor (299-301), ProfileColours → Show(ProfileEdit), ProfileDelete/History/NextUp/Measures → Show(Profile).
- CloseProfiles (подписка ProfileClosed: MainWindow.Flow.Profiles.cs:39): ProfilesFeature.cs:295-303: cancelled = remeasureProfileId != null; сброс remeasureProfileId, duoSlotChoosing, duoSlotCreating, SetLoginDuoCreateMode(false); Show(cancelled ? PreGameScreen.Profile : ProfileReturnScreen).
- OpenProfiles: ProfilesFeature.cs:141-146: SetProfiles, EnsureHistory, Show(Profiles). Подписка «Выбрать профиль»: MainWindow.Flow.Profiles.cs:38; подъёмы ProfileOpened: PreGameChrome.Login.cs:779, 826 (ряд входа).

Таблица: откуда открыт список или редактор, поле, возврат.

| Открыто из | поле и значение | «Назад»/«Отмена» |
| --- | --- | --- |
| Плашка шапки (с экрана вне поддерева профилей) | ProfileReturnScreen = текущий экран (Navigation.cs:90-93) | GoBack Profiles → ProfileClosed → CloseProfiles → ProfileReturnScreen |
| Ряд входа «Выбрать профиль» (Login.cs:779, 794, 803, 813, 819, 822, 826) | ProfileReturnScreen = Login (Show с экрана Login) | CloseProfiles → Login; после ритуала выбор возвращает мерки входа: LoginMeasures (LoginFeature.cs:773-778) |
| Ряд входа «Новый профиль» (Login.cs:795, 802, Targets.LoginNewProfile; OpenNewProfileScreen) | editBack = Profile, editBackCloses = true (Profiles.cs:148) | CancelEditor → closes → ProfileClosed → CloseProfiles → ProfileReturnScreen (Login) |
| Список «Кто играет», «Новый профиль» (OpenNewProfileFromList, Profiles.cs:200) | editBack = Profiles, editBackCloses = false | CancelEditor → Show(Profiles) |
| «Профиль», «Изменить» (OpenProfileEdit, Profiles.cs:193) | editBack = Profile, editBackCloses = false | CancelEditor → Show(Profile) |
| Перезапись мерок (RemeasureMeasures, Flow.Login.cs:81-85 → ShowLogin → Show(Login, id)) | remeasureProfileId = id; remeasureMode = true; ProfileReturnScreen не меняется (Navigation.cs:90) | «Отмена» ряда входа (Login.cs:839, ProfileClosed) → CloseProfiles → cancelled → Show(Profile); успех: FinishRemeasure → Show(Profile) (LoginFeature.cs:750-763) |
| Выбор места вдвоём, «Выбрать профиль» (OpenDuoSlotProfiles, LoginFeature.cs:650-654) | duoSlotChoosing = 0/1; ProfileReturnScreen = Login | GoBack Profiles → CloseProfiles: duoSlotChoosing = null → Login; выбор: SelectProfile → Show(Login) (ProfilesFeature.cs:197-212) |
| Выбор места вдвоём, «Новый профиль» (OpenDuoSlotNewProfile, LoginFeature.cs:659-664) | duoSlotCreating = 0/1 + SetLoginDuoCreateMode(true) + OpenNewProfileScreen; editBack = Profile, editBackCloses = true | CancelEditor: loginDuoCreateMode → ProfileClosed → CloseProfiles → Login; сохранение: CreateProfile, ветка duoSlotCreating → Show(Login) (ProfilesFeature.cs:155-171) |

Создание при входе (пункт брифа) это тот же путь, что «Новый профиль» ряда входа: OpenNewProfileScreen, строка 3 таблицы; созданному профилю мерки входа дописывает CreateProfile через LoginMeasures (ProfilesFeature.cs:173-177).

## 5. Возврат ряда ракурсов

Поле secondRowOpen: PreGameChrome.cs:794 (private bool secondRowOpen;). Одноимённое поле PauseCameraScreens.cs:54 отдельного класса (экраны паузы), к экрану «Ракурс» отношения не имеет.

Писатели:
- OpenSecondRow: PreGameChrome.Camera.cs:35-43: secondRowOpen = true; зовут окно для снимка camera-view-second и «Второй ›» на «Ракурсах эталона» (Camera.cs:99-103).
- CameraRowBack: PreGameChrome.Camera.cs:46-57: при открытом ряде secondRowOpen = false (50), BuildCameraPositionRows + UpdateRecordStatusLine, остаёмся на «Ракурсе» в основном ряду; при закрытом Show(PreGameScreen.Record) (56), на карточку записи.
- BackToCameraMainRow («Основной ›»): PreGameChrome.Camera.cs:177-182: secondRowOpen = false.
- PreGameChrome.Card.cs:148: secondRowOpen = false (один ракурс: ряда второго вида нет).
- PreGameChrome.Navigation.cs:287: GoBack с Views: secondRowOpen = false, Show(PreGameScreen.Camera).

Читатель: PreGameChrome.Camera.cs:124 (secondRow = shownViewCount == 2 && secondRowOpen). GoBack для Camera зовёт CameraRowBack (Navigation.cs:283-285): из ряда второго ракурса в основной, из основного на карточку (S146, T109zc2).

## 6. Что непонятно

1. Метод-владелец строк 738-841 PreGameChrome.Login.cs (перестройка ряда кнопок входа): сигнатуру не снимал, имя метода не подтверждено; опознавательные знаки: ключ loginButtonsKey (740-746).
2. duoSoloAsked: писатели собраны, читатели нет: где массив читается при решении «войти одному?» (вероятно LoginFeature, район 480-530, не читался).
3. Разделение duo (MainWindow.cs:401), duoLoginOn (PreGameChrome.cs:719) и duoHeaderOn (PreGameChrome.cs:858): без чтения PreGameChrome.Header.cs однозначно сказать, какое из них источник истины для вида, нельзя.
4. GameChrome.Attempt.cs:145: SetFinalLayout(bool duo) совпадает именем параметра с полем; читатель ли это поля duo MainWindow, по собранным строкам не видно.
5. Читатель playersCount при запуске попытки (2 → попытка вдвоём, T107d): файл с запуском попытки в бюджет не попал.
