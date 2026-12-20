# Факты: вход вдвоём — способы действия по состояниям

Метка времени: 12:13

## Подтверждено

### 1. Состояния входа вдвоём (UpdateLoginDuo / RebuildDuoExtraRow; DuoLineText / DuoSlotButtonsFor)

Кнопки места задаёт DuoSlotButtonsFor (MainWindow.cs:6407-6426), текст строки — DuoLineText (MainWindow.cs:6431-6477), кнопки рисует RebuildDuoExtraRow (PreGameChrome.cs:3423-3439), «Войти одному» показывается при Solo (PreGameChrome.cs:3396-3401), «Играть вдвоём» — по duoPlayVisible (PreGameChrome.cs:3404), которую задаёт окно: duoSlotProfiles[0] != null && duoSlotProfiles[1] != null (MainWindow.cs:6398-6401).

| Состояние места | Текст строки | Кнопки (событие) | Как нажимаются сегодня | Ответ головой | Голос «да/нет» |
|---|---|---|---|---|---|
| Счёт идёт, тела нет | «Слева/Справа: встаньте на место» (MainWindow.cs:6461-6464) | нет (None, MainWindow.cs:6409-6411; ряд пуст PreGameChrome.cs:3425-3428) | — | нет | нет |
| Счёт идёт, ног не видно | «отойдите на шаг назад» (MainWindow.cs:6466-6469) | нет | — | нет | нет |
| Счёт идёт | «счёт N из 3» / «повторяйте за призраком» (MainWindow.cs:6466-6476) | нет | — | нет | нет |
| Закончен, узнан или профиль закреплён (Solo) | «Слева/Справа: Имя» (MainWindow.cs:6437-6451) | «Войти одному» в ряду строки → DuoSoloRequested (PreGameChrome.cs:2500-2502; ряд — BuildDuoSideRow 3409-3418) | только мышь (Click) | нет | нет |
| Закончен с предложением (Confirm) | «Слева/Справа: похоже, вы Имя» (MainWindow.cs:6449-6451) | «Это я» → DuoSlotAccepted; «Выбрать профиль» → DuoSlotProfile (PreGameChrome.cs:3431-3432) | только мышь (MakeDuoSlotButton вешает Click, PreGameChrome.cs:3442-3450) | нет | нет |
| Закончен без совпадения (Choose) | «Слева/Справа: выберите профиль» (MainWindow.cs:6443-6446) | «Выбрать профиль» → DuoSlotProfile; «Новый профиль» → DuoSlotNewProfile (PreGameChrome.cs:3436-3437) | только мышь | нет | нет |
| Оба места с профилями | — | «Играть вдвоём» → DuoPlayRequested (PreGameChrome.cs:2505, видимость 3404) | только мышь | нет | нет |

События и подписки: DuoPlayRequested → EnterDuo, DuoSoloRequested → EnterSolo, DuoSlotAccepted → AcceptDuoSlot, DuoSlotProfile → OpenDuoSlotProfiles, DuoSlotNewProfile → OpenDuoSlotNewProfile (MainWindow.cs:1716-1720). Свойства: LoginDuoPlayButton (PreGameChrome.cs:1998), LoginDuoLeftSoloButton (2021), LoginDuoSideButton(side, text) ищет видимую кнопку по тексту (2044-2062).

HeadAnswer на экране входа вдвоём: НЕ задаётся. В UpdateLoginDuo / RebuildDuoExtraRow / MakeDuoSlotButton (PreGameChrome.cs:3372-3450) вхождений HeadAnswer нет. Единственный duo-связанный HeadAnswer ставит одиночный вход на вопросе «Играем вдвоём?» (PreGameChrome.cs:3605-3623: Confirm → DuoConfirmRequested, Decline → DuoDeclineRequested). При переключении в режим duo HeadAnswer пуст: SwitchLoginMode зовёт SetDuoConfirmOffer(false) ДО SetLoginDuo(true) (MainWindow.cs:4916-4917) → UpdateLoginState (PreGameChrome.cs:3332-3335) → RebuildLoginButtons первой строкой ставит HeadAnswer = (null, null) (PreGameChrome.cs:3601).

### 2. EnterDuo / EnterSolo / OpenDuoSlotProfiles / OpenDuoSlotNewProfile / AcceptDuoSlot

- EnterDuo (MainWindow.cs:6563-6616): читает закрепления и мерки обоих мест → duo = true (6570) → playersCount = 2 (6571) → заполняет duoPlayers (6572-6589) → мерки правого дописываются версией в его профиль, текущим правый не становится (6594-6601) → ResetDuoLogin (6603) → шапка (6604) → EnterAs левого (6606-6609) или сразу главное меню (6610-6615).
- EnterSolo (MainWindow.cs:6621-6642): профиль/мерки места → duo = false (6627) → playersCount = 1 → ResetDuoLogin → EnterAs(profile) или меню (6632-6641).
- Поле duo: `private bool duo;` (MainWindow.cs:371, по умолчанию false). Во время всего входа вдвоём (счёт, «Это я», выбор профилей) duo остаётся false: SwitchLoginMode (4903-4922) duo не меняет. duo = true только в EnterDuo (6570) и StartDuoDemo (6708).
- OpenDuoSlotProfiles (MainWindow.cs:6662-6666): duoSlotChoosing = 0/1 → OpenProfiles() → экран Profiles (2245-2250).
- OpenDuoSlotNewProfile (MainWindow.cs:6671-6676): duoSlotCreating = 0/1 → SetLoginDuoCreateMode(true) (PreGameChrome.cs:2035-2038) → OpenNewProfileScreen() → экран «Изменить» (PreGameChrome.cs:3698-3701).
- AcceptDuoSlot («Это я» места, MainWindow.cs:6646-6657): match.Profile == null — выход без действия; иначе duoSlotProfiles[i] = match.Profile → UpdateDuoLoginPanel().

### 3. NearestPoseForGestures (MainWindow.cs:5260-5292)

- Подтверждено с ОДНИМ исключением: при duo == false и 2+ людях в кадре возвращается null — `if (frame.Users.Count != 1) return null; // без duo и не один человек: жесты стоят` (5285-5288). Исключение: на экране Login при активном вопросе «Играем вдвоём?» (preGame.LoginDuoConfirmOffer) возвращается поза ближайшего к сенсору человека и при 2+ людях (5271-5275).
- Следствие: на входе вдвоём (duo ещё false) и на экране профилей при выборе профиля для места, когда в кадре двое, поза null — doc-комментарий сам формулирует «Без duo — как сегодня (двое в кадре: жесты стоят)» (5254-5255). Если в кадре остался один человек — поза возвращается (5290-5291) и курсор жестов на экране профилей может работать.
- Условия UpdateGestures (4928-4963): gesturesFrozen → выход (4930-4933); !gestures.Enabled || uiMode != UiMode.Game || (preGame.GestureRoot == null и не пауза) → Reset (4947-4960). На Login GestureRoot == null всегда: `public FrameworkElement? GestureRoot => CurrentScreen == PreGameScreen.Login ? null : root;` (PreGameChrome.cs:1582). Исключение на Login: при preGame.HasHeadAnswer кивок/покачивание считаются без курсора и целей (NoGestureTargets, MainWindow.cs:4951-4956) — на duo-входе HeadAnswer пуст, так что и этого нет.

### 4. GestureBodyIdForDuo / GestureDuoSlotViews / gestureMenuSlots

- GestureBodyIdForDuo (MainWindow.cs:5297-5311): тело левого места, если занято; иначе тело правого, если занято; оба пусты — null.
- GestureDuoSlotViews (MainWindow.cs:5316-5327): на Stage.Play — attemptSlots.Slots; до трека — gestureMenuSec += 1/30 и gestureMenuSlots.Update(CollectBodySpots(frame, trackerId), gestureMenuSec).
- gestureMenuSlots — поле `private readonly PlayerSlots gestureMenuSlots = new PlayerSlots();` (MainWindow.cs:555); обновляется внутри GestureDuoSlotViews при каждом вызове. Вызывается только из NearestPoseForGestures в ветке duo && Users.Count >= 2 (5277-5283), т.е. в меню/паузе при duo после входа. Во время входа вдвоём не вызывается (duo false).

### 5. Экран профилей при duoSlotChoosing / duoSlotCreating

- «Кто играет» — полоса карточек игроков, перестраивает RebuildProfiles (PreGameChrome.cs:6222-6283); карточка — BandItem-кнопка, doc: «клик и жест открывают „Профиль“» (PreGameChrome.cs:6300-6301); последняя карточка «Новый профиль» (6254-6263).
- Выбор («Выбрать» → SelectProfile, MainWindow.cs:2297-2311): при duoSlotChoosing — duoSlotChoosing = null, профиль закрепляется duoSlotProfiles[slot], UpdateDuoLoginPanel(), Show(Login). Хранилище и текущий профиль не меняются (doc 2293-2296).
- Создание (CreateProfile, MainWindow.cs:2258-2284): при duoSlotCreating — duoSlotCreating = null, SetLoginDuoCreateMode(false), профиль в список хранилища; для правого места (slot == 1) текущий не меняется (2266); duoSlotProfiles[slot] = профиль → UpdateDuoLoginPanel → Show(Login) (2260-2272).
- «Отмена» карточки и «‹ Назад» — CloseProfiles (MainWindow.cs:7199-7207): duoSlotChoosing/duoSlotCreating = null, SetLoginDuoCreateMode(false), Show(ProfileReturnScreen) — при выборе для места это вход. Подтверждено регрессией: «Отмена» вернула на вход вдвоём без изменений (MainWindow.cs:16746-16754); «‹ Назад» с «Кто играет» вернул на вход вдвоём с сохранёнными строками (16825-16831).
- Без мыши на этих экранах: GestureRoot = root (не Login) — PreGameChrome.cs:1582; цели жестов — видимые включённые кнопки (MainWindow.cs:5330-5366). Голос на profile-экранах: только «назад» → GoBack (MainWindow.cs:5796-5798) и листание страниц PageNext/PagePrev при preGame.HasPages (5823-5828); «да»/«нет» идут в AnswerHead (5799-5804), но на экранах профилей HeadAnswer не задаётся (PreGameChrome.cs:4948). Поза для жестов при двух людях null (п.3); что слой жестов делает с null-позой — не проверял (файл слоя жестов вне бюджета).

### 6. Регрессия --regress duo (RunDuoRegression, MainWindow.cs:16407+)

Кнопки нажимаются RaiseEvent(new RoutedEventArgs(Button.ClickEvent)). Шаги про вход:
- T110z1-шаги (16461-16565): 1) двое без ответа — вход одиночный (16484-16488); 2) вопрос «В кадре двое. Играем вдвоём?» с «Да, вдвоём»/«Нет, один» и HeadAnswer yes/no (16497-16506); 3) голос «да» OnVoiceCommand(new VoiceCommand("да", ...)) (16518) → вход вдвоём (16520-16522); 4) голос «нет» (16530) → вход одиночный, отказ помнится (16535-16539); 5) второй вышел — вопрос закрылся сам (16545-16547); 6) снова двое — вопрос снова (16553-16555); 7) кивок — DriveGestures(WithHeadShift(...), 3) (16559-16561) → вход вдвоём (16563-16565).
- Шаг 1: после счёта у строк мест кнопок нет (16586-16596).
- Шаг 2: два завершённых счёта — видна «Играть вдвоём» (16615-16616).
- Шаг 3: preGame.LoginDuoPlayButton?.RaiseEvent(...) (16621) → duo, playersCount 2, меню, шапка «Аня и Гость», мерки правого дописаны (16626-16647).
- Шаг 5: preGame.LoginDuoLeftSoloButton?.RaiseEvent(...) (16684) → !duo, playersCount 1, меню (16686-16689).
- Шаг 7: правый без совпадения — строка «Справа: выберите профиль», у правого «Выбрать профиль»/«Новый профиль», у левого «Войти одному», «Играть вдвоём» нет (16724-16735).
- Шаг 8: LoginDuoSideButton(1, "Новый профиль")!.RaiseEvent(...) (16740) → экран «Изменить»; ProfileCancelButtonElement RaiseEvent (16746) → возврат на вход вдвоём без изменений; повторное открытие; CreateProfile("Тест", ...) «как „Сохранить“» (16759) → «Справа: Тест», «Играть вдвоём» появилась, текущий остался «Аня» (16764-16777).
- Шаг 9: правый с предложением — «Справа: похоже, вы», есть «Это я», «Играть вдвоём» нет; me?.RaiseEvent(...) (16800) → «Играть вдвоём» появилась (16793-16803).
- Шаг 10: LoginDuoSideButton(1, "Выбрать профиль")!.RaiseEvent(...) (16817) → «Кто играет»; FindButtonByText(preGame.GestureRoot!, "‹ Назад")!.RaiseEvent(...) (16822-16825) → возврат на вход вдвоём с сохранёнными строками; повторное открытие; SelectProfile(id) напрямую, «как клик „Выбрать“» (16832-16833) → «Справа: Гость», «Играть вдвоём» появилась (16837-16842).

### 7. Есть ли сегодня способ без мыши (кивок / покачивание / голос)

- Начать игру вдвоём («Играть вдвоём» на входе вдвоём): НЕТ. Экран Login → GestureRoot null (PreGameChrome.cs:1582), курсора нет; HeadAnswer на duo-входе не задан (п.1) → голос «да»/«нет» ничего не делает (MainWindow.cs:5799-5804 → AnswerHead, action null → false, 5371-5387). Только мышь (PreGameChrome.cs:2505, 3442-3450).
- Войти одному («Войти одному» места): НЕТ — тот же Login-экран, только мышь (PreGameChrome.cs:2500-2502, 3396-3401).
- Подтвердить «Это я» места: НЕТ — только мышь (PreGameChrome.cs:3431; MainWindow.cs:6646-6657).
- Выбрать/создать профиль для места: ЧАСТИЧНО. Экраны «Кто играет»/«Профиль»/«Изменить» — GestureRoot есть (PreGameChrome.cs:1582), карточки «клик и жест» (PreGameChrome.cs:6300-6301); голос — только «назад» и листание страниц (MainWindow.cs:5796-5798, 5823-5828). Но при двух людях в кадре (duo ещё false) поза для жестов null (MainWindow.cs:5285-5288, doc 5254-5255) — курсор жеста в этот момент без позы; поле имени карточки создания — «мышь и клавиатура» (PreGameChrome.cs:6836-6837).
- Единственный duo-шаг, доступный без мыши сегодня: ответ на вопрос «Играем вдвоём?» на одиночном входе — кивок/покачивание (PreGameChrome.cs:3605-3623; регрессия 16559-16565) и голос «да»/«нет» (MainWindow.cs:5799-5804; регрессия 16518-16531). «Да» начинает вход вдвоём (MainWindow.cs:1722 → SwitchLoginMode(toDuo: true)); «нет» — отказ запоминается (1723-1724).

## Неверно или неточно

- Вопрос 3 предполагал: при duo == false и двух людях метод всегда возвращает null. Не совсем: на экране Login при показанном вопросе «Играем вдвоём?» возвращается поза ближайшего человека и при 2+ людях (MainWindow.cs:5271-5275) — так задумано для ответа головой на вопросе (T110z1, S15).
- Вопрос 5 упоминает «Готово» — такой кнопки не нашёл; полоса карточки создания/правки профиля: «Цвет ›», «Перезаписать мерки», «Сохранить», «Отмена» (PreGameChrome.cs:6811-6817); в регрессии роль «Сохранить» играет CreateProfile (MainWindow.cs:16759).
- Вопрос 1: «Войти одному» видна не «когда счёт закончен», а только когда место узнано или за ним уже закреплён профиль (DuoSlotButtons.Solo, MainWindow.cs:6414-6417, 6425); при «похоже, вы …» и без совпадения её нет.

## Пропущено

- Внутренности слоя жестов (что gestures.Step делает с null-позой, как считаются кивок/покачивание) — файл вне разрешённого бюджета (2 файла).
- Экран «Профиль» отдельного игрока (полоса «Выбрать»/«Изменить»/…) — прочитан только doc-комментарий карточек «Кто играет» и путь SelectProfile; сама полоса экрана «Профиль» не прочитана.
- Хвост RunDuoRegression после шагов про итоговую карточку (17038+) — ко входу не относится, не читал.
