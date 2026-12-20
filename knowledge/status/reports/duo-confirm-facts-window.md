# Факты кода: вход вдвоём (MainWindow.cs)

Метка времени: 10:48 (обновлено 10:56)
Файл: C:\work\dancelab\tools\player_trial\MainWindow.cs (18252 строк, не ~5000)

## Подтверждено

### 1. Одиночный вход при двух и больше людях
- Метод StepRitual (6053). Подсказка при >1 человеке (6074-6077):
  `if (frame.Users.Count > 1) { hint = "В кадре двое, пусть останется один"; }`
- Одиночный RitualTracker продолжает тикать: UpdateRitual (4778) при !DuoLoginEngaged
  зовёт StepRitual (4794-4795). Тело при >1 человеке не выбирается вообще (ветка else
  не выполняется), pose остаётся null, счёт: `lastRitualState = ritual.Update(ritualT, pose, floor);` (6090).
- Часы «Три счёта» не идут: фаза Waiting (позы нет) → leaderAbsentSec растёт, после
  RitualTracker.GraceSec leaderT = 0 (6116-6122):
  `if (leaderAbsentSec > RitualTracker.GraceSec) { leaderT = 0; }`
- Выбор тела одиночного входа — ветка «ровно один» (6078-6085):
  `var userId = NearestUserId(frame, s.TrackerId);` (NearestUserId, 9724) → `pose = live;`
- Жесты без duo при двух людях стоят (5225-5228): `if (frame.Users.Count != 1) { return null; }`

### 2. Решение о переключении в режим вдвоём
- Метод UpdateLoginMode(double dt) (4823-4850), зовётся только из UpdateRitual (4794)
  при !DuoLoginEngaged. Условие (4832-4844):
```
var people = frame?.Users.Count ?? 0;
var soloDone = lastRitualState.Phase == RitualPhase.Done || lastRitualState.Phase == RitualPhase.TimedOut;
if (people >= 2 && s != null && frame != null) {
    if (soloDone) { preGame.SetDuoJoinOffer(true); }          // «Войти вдвоём» у кнопок результата
    else { preGame.SetDuoJoinOffer(false); SwitchLoginMode(toDuo: true); }  // САМОПЕРЕКЛЮЧЕНИЕ
}
```
  Это и есть точка, которую нужно заменить на явное подтверждение.
- Поля режима: свойство preGame.LoginDuoMode (PreGameChrome, другой файл), включается
  preGame.SetLoginDuo(bool) (4773, 4867, 6203); полеMainWindow duoLoginDemo (401) —
  демо-вход; duo (371), playersCount (374), loginSlots (404), duoRitual[2] (411),
  duoRitualState (413), duoRitualMatch (419), duoRitualMeasures (425),
  duoRitualFinished (427), duoSlotProfiles (432), duoSlotChoosing (435),
  duoSlotCreating (438), duoLeaderAbsentSec (466).
- DuoLoginEngaged (4803-4816): remeasure → false; ritualDemo → duoLoginDemo; иначе
  preGame.LoginDuoMode.
- ResetDuoLogin (4754-4774): новый PlayerSlots; Reset обоих RitualTracker (4757-4758);
  duoRitualState Waiting; matches/measures/finished обнулены; duoSlotProfiles null;
  duoSlotChoosing/Creating null; SetLoginDuoCreateMode(false); duoLeaderAbsentSec = 0;
  preGame.SetLoginDuo(false) (4773). Сцена входа и строки пересчитывает
  UpdateDuoLoginPanel (6313) через preGame.SetRitualDuo (6329-6332).
  Вызовы ResetDuoLogin: ShowLogin (4744), SwitchLoginMode (4866), EnterDuo (6534), EnterSolo (6560).
- SwitchLoginMode(bool toDuo) (4855-4872): «счёт начинается заново» — обнуляет
  одиночный счёт (ritual.Reset, lastRitualState Waiting, leaderAbsentSec, ritualT,
  leaderT: 4857-4865), зовёт ResetDuoLogin (4866), preGame.SetLoginDuo(toDuo) (4867),
  при возврате в одиночный ещё и SetDuoJoinOffer(false) (4868-4871).
- «В кадре никого не стало дольше паузы» — StepRitualDuo (6239-6253):
```
if (!views[0].IsOccupied && !views[1].IsOccupied) {
    duoLeaderAbsentSec += dt;
    ...
    else if (duoLeaderAbsentSec > RitualTracker.GraceSec) { SwitchLoginMode(toDuo: false); return; }
}
```

### 3. Возврат из вдвоём в одиночный
- Тот же StepRitualDuo, 6249-6252: оба места пусты дольше RitualTracker.GraceSec →
  SwitchLoginMode(toDuo: false) (6251). Плюс прямой вызов в регрессии (16515).

### 4. Кнопки «Играть вдвоём» / «Войти одному»
- Подписки (1711-1712): `preGame.DuoPlayRequested += EnterDuo;`,
  `preGame.DuoSoloRequested += EnterSolo;`. Ещё: DuoSlotAccepted/DuoSlotProfile/
  DuoSlotNewProfile (1713-1715), DuoJoinRequested → SwitchLoginMode(toDuo: true) (1716).
- EnterDuo (6494-6547), шаги: 1) читает duoSlotProfiles[0..1] и duoRitualMeasures[0..1]
  ДО сброса (6497-6500); 2) duo = true, playersCount = 2 (6501-6502); 3) заполняет оба
  PlayerRun: сторона, профиль, BodyId из loginSlots.Slots[i].Id, мерки (6503-6520);
  4) мерки правого дописываются версией в профиль + SaveProfiles (6525-6532);
  5) ResetDuoLogin (6534), SetDuoHeader(true, ...), SetPlayersSwitch(true, 2)
  (6535-6536); 6) левый профиль есть → EnterAs(left, ...) (6539), нет → меню (6543-6545).
- EnterSolo(PlayerSide side) (6552-6573): 1) i = side == Left ? 0 : 1; 2) читает
  профиль/мерки места до сброса (6556-6557); 3) duo = false, playersCount = 1
  (6558-6559); 4) ResetDuoLogin (6560); 5) SetDuoHeader(false, ""),
  SetPlayersSwitch(false, 1) (6561-6562); 6) профиль есть → EnterAs, нет → меню (6563-6572).

### 5. Демонстрация без сенсора
- Поправка к предпосылке: --players 2 НЕ показывает экран входа. Старт (3310-3315) →
  StartDuoDemo (6637-6646): duo=true, playersCount=2, FillDemoPlayer («Аня», «Гость»),
  `preGame.Show(PreGameScreen.Menu);` — вход пропускается.
- Два демо-тела на САМОМ экране входа подаёт StepRitualDuo в демо-ветке (6208-6215):
  `spots.Add(new BodySpot(DuoDemoLeftId, -0.9, 2.5)); spots.Add(new BodySpot(DuoDemoRightId, 0.9, 2.5));`
  поза обоих RitualDemo.PoseAt(leaderT). Включается флагом duoLoginDemo
  (DuoLoginEngaged 4810-4813).
- Состояние снимка login-duo (3496-3513): `ritualDemo = true; duoLoginDemo = true;
  ShowLogin();` затем цикл StepRitualDuo(1/30) до
  `duoRitualState[0].Phase == RitualPhase.ArmsOut && duoRitualState[0].Progress01 >= 0.5`
  (3507), потом `ritualFrozen = true;` (3513).
- Состояние снимка login-duo-result (3515-3532): `ritualDemo = true; duoLoginDemo = true;
  duoDemoMatchKind = DuoDemoMatchKind.RightNoMatch; ShowLogin();` цикл StepRitualDuo до
  `duoRitualFinished[0] && duoRitualFinished[1]` (3528) в пределах RitualDemoLimitSec.

### 6. Регрессия --regress duo
- Метод RunDuoRegression (16333-~17261), описание (16313-16332), запуск (3779-3781);
  старт окна: ritualDemo = true; duoLoginDemo = true; ShowLogin() (3303-3308).
- Проверки первых шагов (до карточки записи, по порядку):
  шаг 1 (16387-16417): «на входе видна строка «Слева:»», «на входе видна строка
  «Справа:»», «до конца счёта у строк мест кнопок нет», «рамка сцены входа вдвоём
  внутри колонки сцены»;
  шаг 2 (16419-16431): «после двух завершённых счётов видна кнопка «Играть вдвоём»»;
  шаг 3 (16433-16462): ««Играть вдвоём» вошёл в главное меню с duo и playersCount 2»,
  «оба PlayerRun заполнены: Аня слева, Гость справа, с профилями и меркками», «левый
  игрок стал текущим в хранилище», «шапка называет обоих», «мерки правого места
  дописались версией в «Гость»»;
  карточка записи — шаг 4 (16464-16480, OpenRecord 16466).
- Проверок «вход вдвоём включился САМ при двух людях» НЕТ. Всю регрессию ведёт
  ручной StepRitualDuo; UpdateLoginMode при ritualDemo выходит сразу (4825-4828:
  `if (ritualDemo) { return; }`), живой вход с двумя людьми в кадре не
  прогоняется ни разу. Ассерты LoginDuoMode == true (16565, 16584, 16642) проверяют
  сохранение режима демо-входа (его каждый тик ставит StepRitualDuo: SetLoginDuo(true),
  6203), а не самовключение. Предложение «Войти вдвоём» (SetDuoJoinOffer/DuoJoinRequested,
  1716, 4838) регрессией тоже не проверяется. Т.е. для нового подтверждения проверки
  самовключения придётся писать заново — менять нечего.

### 7. Жестовый курсор на экране входа
- На ступени Login курсора НЕТ. UpdateGestures (4878): специальный случай Login с
  HasHeadAnswer считается без целей (4901-4906, NoGestureTargets), иначе — целиком
  сброс: `gestureOverlay.Clear(); // слой поверх остаётся пустым: курсора на вопросе нет (S121)` (4912).
  Док-комментарий NearestPoseForGestures (5205): «Экран входа: жесты выключены
  (GestureRoot пуст)».
- Кнопки экрана входа (ни в одиночном, ни в duo) к жесту не прикреплены: на входе
  целей нет, нажатия в регрессии делаются RaiseEvent (см. п. 9). В duo цели жестов нужны
  только в игре/паузе (NearestPoseForGestures 5217-5223, GestureBodyIdForDuo
  5237-5251 — тело левого места, иначе правого).

### 8. Тестовые зацепки для регрессии
- SetDuoDemoRightBody(int? bodyId) (6698-6701): `duoDemoRightBodyId = bodyId;` —
  убрать/вернуть правое демо-тело попытки; поле duoDemoRightBodyId (537),
  идентификаторы DuoDemoLeftId/DuoDemoRightId/DuoDemoReturnId (396, 398, 541).
  Вызовы регрессии: 17164 (null — потеря), 17196 (DuoDemoReturnId — возврат),
  17230, 17249; снимок game-duo-lost: 3493.
- DemoFrameOnFloor(frame, groundShift) (6710-6716): копия кадра с
  `frame.RootHeight - groundShift` — демо-игрок на полу (T107f2), используется 6853.
- duoLoginDemo (401) — включение демо-входа вдвоём: 3307, 3501, 3521 (снимки),
  16514-16524 (регрессия, шаг 6: duoLoginDemo = false; SwitchLoginMode(toDuo: false);
  UpdateRitual() — имитация тика одиночного демо-входа).
- duoDemoMatchKind (452; enum 443): Normal/RightNoMatch/RightSuggest — варианты
  узнавания демо-входа (16528, 16596, 16622).
- AttemptBodySpots (6676-6692): без сенсора левое тело DuoDemoLeftId всегда, правое —
  когда duoDemoRightBodyId != null (6685-6689).
- Для ЧИСЛА ЛЮДЕЙ на экране входа (live-режим) зацепки в файле нет: кадр берётся из
  session.Latest (4830-4832, 6219-6231); подставить синтетический кадр входу, как
  startGateDemoFrame попытке (1132, 8211), нельзя — метода не нашёл.

### 9. «Нажатие» кнопки регрессией
- Прямой подъём WPF-клика по свойству кнопки из PreGameChrome:
  `preGame.LoginDuoPlayButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));` (16436)
  «Войти одному»: `preGame.LoginDuoLeftSoloButton?.RaiseEvent(...)` (16499);
  «Это я» правого: 16615; «Новый профиль»: 16555, 16570; «Выбрать профиль»: 16632, 16647.
  Поиска/удержания жеста нет — просто ClickEvent. Кнопка-предложение «Войти вдвоём»
  (DuoJoinRequested) в регрессии не нажимается ни разу.

## Неверно или неточно
- Объём файла: 18252 строки, бриф говорил «около 5000».
- П. 5: «--players 2 подаёт два тела на экран входа» — нет: --players 2 пропускает
  вход (StartDuoDemo -> сразу PreGameScreen.Menu, 3310-3315, 6645). Тела на входе
  подаёт демо-ветка StepRitualDuo при duoLoginDemo=true (снимки login-duo,
  login-duo-result и --regress duo).
- П. 6: предпосылка «есть проверки, утверждающие, что вход включился сам при двух
  людях» — не подтвердил: таких проверок в RunDuoRegression нет (ritualDemo глушит
  UpdateLoginMode, 4825-4828); ассерты LoginDuoMode==true проверяют демо-вход.

## Пропущено
- Определение LoginDuoMode/SetLoginDuo/SetDuoJoinOffer и свойств кнопок
  (LoginDuoPlayButton, LoginDuoLeftSoloButton, LoginDuoSideButton) — в классе
  PreGameChrome, другой файл; по брифу не читал, известны только использования.
- Значение RitualTracker.GraceSec и внутренности PlayerSlots/RitualTracker — классы
  не в этом файле (grep "class RitualTracker" в файле — 0 вхождений).
