# T111f5d2e login: кнопки семейства подают команды напрямую

Дата: 2026-12-25. Статус: в работе.

## План

1. Прочитать бриф-контекст: specs/player/trial-architecture.md (пункт T111f5d2 и пункт d), факты raise и gesture-paths, отчёт a3.
2. Перевести кнопки Login/вдвоём/пропуск обучения на команды (PreGameChrome.Login.cs, PreGameChrome.cs панель вдвоём и пропуск обучения).
3. Окно: MainWindow.Flow.Login.cs, MainWindow.Flow.Misc.cs (снять подписки где не осталось подъёмов).
4. Объявления событий PreGameChrome.cs без подъёмов и читателей.
5. Тесты FlowLoginButtonsTests.cs, перевод тестов-читателей.
6. copy_check.sh s50-login f5d2elogin.

## Прогресс

- Бриф прочитан; прочитаны пункт d спеки (specs/player/trial-architecture.md:341), факты
  raise (разделы 1 и 3) и gesture-paths, отчёты a2-login и a3.
- PreGameChrome.Login.cs: кнопки ряда входа («Это я» x3, «Новый профиль» x2, «Войти
  вдвоём»), кнопки мест (RebuildDuoExtraRow через MakeDuoSlotButton с целью вместо
  Action) и MakePlayersTarget переведены на FlowDecl.SetKind/SetTarget; добавлена
  перегрузка AddLoginButton(button, target); свойство EditingProfileId.
- PreGameChrome.cs: панель вдвоём (duoPlayButton, duoLeft/RightSoloButton,
  duoConfirmButton, duoDeclineButton) и кнопка «Пропустить» — команды вместо Click;
  сняты объявления событий DuoPlayRequested, DuoSoloRequested, DuoSlotAccepted,
  DuoSlotProfile, DuoSlotNewProfile, DuoJoinRequested, TutorialSkipRequested.
- MainWindow.Flow.Login.cs: сняты подписки DuoPlay/DuoSolo/DuoSlotAccepted/DuoSlotProfile/
  DuoSlotNewProfile/DuoJoin; остались LoginAccepted, RitualRequested, DuoAnswerRequested,
  DuoConfirmRequested, DuoDeclineRequested, PlayersCountSelected (подъёмы вне файлов
  задачи: HeadAnswer, голос, Card.cs). Регистрация Login.NewProfile переведена на метод
  вида OpenNewProfileScreen (прежнее тело ShowScreen(ProfileEdit) теряло
  OpenProfileEditor(null, ...) — режим создания редактора); реализация RemeasureMeasures
  берёт id из preGame.EditingProfileId вместо null; узел ILoginFlowNode дополнен
  OpenNewProfileScreen.
- MainWindow.Flow.Misc.cs: подписка TutorialSkipRequested снята (подъём один, на кнопке).
- FlowPreGameActionsTests: в заглушку узла добавлен OpenNewProfileScreen (член
  интерфейса).
- Новый тест tests/DanceLab.View.Tests/FlowLoginButtonsTests.cs: 8 фактов (ряд входа
  suggest, узнавание и таймаут, ряды мест, панель вдвоём, вопрос «Играем вдвоём?»,
  «Пропустить» обучения, id перезаписи из вида, единый путь ввода мышь/жест).
- Правка размеров после первого прогона: в PreGameChrome.Login.cs убрана перегрузка
  AddLoginButton(button, target), кнопки ряда строятся MakeCommandButton (переименованная
  MakeDuoSlotButton, общий строитель ряда мест и ряда входа); тест сжат хелпером
  AssertCommand. Код: Login.cs 653 до / 649 после (норму не вырос), PreGameChrome.cs
  985 / 984, MainWindow.Flow.Login.cs 100 / 96, MainWindow.Flow.Misc.cs 76 / 75, новый
  тест 174 (норма 200).
- Первые прогоны: copy_check №1 (на смешанном состоянии до правки размеров): сборка 0
  ошибок, Core 976/978 (2 пропущено), Capture 93, Voice 22/23 (1 пропущено), View 1272/1273
  с одним отказом RegressionLogTests.Limit_DisposedBeforeExpiry_DoesNotFire (таймерный
  тест журнала регрессий, к задаче отношения не имеет; в изоляции зелёный, восемь копий
  строились одновременно). Свежий прогон №2 запущен.

## Подтверждено

| Кнопка | Файл:строка (после правки) | Цель | Было | Стало |
|---|---|---|---|---|
| «Это я» ряда входа (known) | PreGameChrome.Login.cs:797 | Login.ThisIsMe | LoginAccepted (Click) | Press, команда |
| «Это я» ряда входа (suggest) | PreGameChrome.Login.cs:804 | Login.ThisIsMe | LoginAccepted (Click) | Press, команда |
| «Это я» ряда входа (TimedOut, known) | PreGameChrome.Login.cs:820 | Login.ThisIsMe | LoginAccepted (Click) | Press, команда |
| «Новый профиль» ряда входа (suggest) | PreGameChrome.Login.cs:806 | Login.NewProfile | вызов OpenNewProfileScreen по Click (786) | Press, команда |
| «Новый профиль» ряда входа (без совпадения) | PreGameChrome.Login.cs:814 | Login.NewProfile | вызов OpenNewProfileScreen по Click (793) | Press, команда |
| «Войти вдвоём» ряда входа | PreGameChrome.Login.cs:845 | Duo.Join | DuoJoinRequested (Click) | Press, команда |
| «Это я» места | PreGameChrome.Login.cs:568 | Duo.SlotAccept:сторона | DuoSlotAccepted (Click) | Press, команда |
| «Выбрать профиль» места (x2) | PreGameChrome.Login.cs:569, 573 | Duo.SlotProfile:сторона | DuoSlotProfile (Click) | Press, команда |
| «Новый профиль» места | PreGameChrome.Login.cs:574 | Duo.SlotNewProfile:сторона | DuoSlotNewProfile (Click) | Press, команда |
| «Войти одному» левого места | PreGameChrome.cs:1618 | Duo.Solo:Left | DuoSoloRequested (Click) | Press, команда |
| «Войти одному» правого места | PreGameChrome.cs:1621 | Duo.Solo:Right | DuoSoloRequested (Click) | Press, команда |
| «Играть вдвоём» панели вдвоём | PreGameChrome.cs:1625 | Duo.Play | DuoPlayRequested (Click) | Press, команда |
| «Да, вдвоём» вопроса | PreGameChrome.cs:1632 | Duo.Confirm | DuoConfirmRequested (Click) | Press, команда |
| «Нет, один» вопроса | PreGameChrome.cs:1636 | Duo.Decline | DuoDeclineRequested (Click) | Press, команда |
| «Пропустить» обучения | PreGameChrome.cs:1714 | Tutorial.Skip | TutorialSkipRequested (Click) | Press, команда |
| «Один»/«Вдвоём» числа игроков (MakePlayersTarget) | PreGameChrome.Login.cs:862 | Players.Count:n | PlayersCountSelected (Click + Gesture.SetAction) | Press, команда (строитель без живых вызовов, см. «Неверно») |

Кнопки, оставшиеся событиями (подъёмы вне файлов задачи или HeadAnswer): «Выбрать
профиль» ряда входа (ProfileOpened, задача f), «Отмена» перезаписи (ProfileClosed,
задача f), «Один»/«Вдвоём» карточки записи (PlayersCountSelected, PreGameChrome.Card.cs:267-268,
файл задачи d), кивки и покачивания HeadAnswer (LoginAccepted, DuoConfirmRequested,
DuoDeclineRequested), голос DuoAnswerRequested, «Перезаписать мерки» (RitualRequested,
PreGameChrome.Profiles.cs:748, задача f).

Подписки сняты (MainWindow.Flow.Login.cs): DuoPlayRequested, DuoSoloRequested,
DuoSlotAccepted, DuoSlotProfile, DuoSlotNewProfile, DuoJoinRequested — подъёмов не
осталось (поиск по ASCII-именам в tools/player_trial и tests/DanceLab.View.Tests).
Подписка TutorialSkipRequested снята (MainWindow.Flow.Misc.cs): подъём был один, на
кнопке. Подписки остались: LoginAccepted, RitualRequested, DuoAnswerRequested,
DuoConfirmRequested, DuoDeclineRequested, PlayersCountSelected (живые подъёмы вне
файлов задачи, перечислены выше). Объявления семи событий без подъёмов и читателей
сняты (PreGameChrome.cs): DuoPlayRequested, DuoSoloRequested, DuoSlotAccepted,
DuoSlotProfile, DuoSlotNewProfile, DuoJoinRequested, TutorialSkipRequested.

Действия: регистрации T111f5d2a3 не менялись, кроме двух тел по брифу: Login.NewProfile
зовёт node.OpenNewProfileScreen() (метод вида: OpenProfileEditor(null, ...) в режиме
создания и Show(ProfileEdit)); реализация RemeasureMeasures берёт id из нового
внутреннего свойства вида EditingProfileId вместо null. Узел ILoginFlowNode дополнен
OpenNewProfileScreen.

Новых фактов: 8 (tests/DanceLab.View.Tests/FlowLoginButtonsTests.cs, 174 строки кода).
Тесты-читатели: FlowPreGameActionsTests.cs, заглушка узла дополнена одним членом
(компиляционная зависимость от нового члена интерфейса; как в задаче d); тестов,
подписанных на снятые события или жмущих переведённые кнопки ClickEvent, в
tests/DanceLab.View.Tests не нашлось.

Размеры (строк кода, locfile.cjs): PreGameChrome.Login.cs 653 до / 649 после;
PreGameChrome.cs 985 / 984; MainWindow.Flow.Login.cs 100 / 96; MainWindow.Flow.Misc.cs
76 / 75; новый тест 174 (норма 200, разбиение не потребовалось).

Итоги проверки копии (bash /c/work/dancelab/.pm/copy_check.sh s50-login f5d2elogin,
второй прогон, финальное состояние):
- build exit 0, ошибок 0, предупреждений 0;
- Core: 978 всего, 976 прошло, отказов 0, пропущено 2;
- Capture: 93 всего, отказов 0;
- Voice: 23 всего, 22 прошло, 1 пропущено;
- View: 1272 всего (1264 прежних плюс 8 новых), отказов 0.

git diff регистраций: у 10 строк RegisterLoginFlowActions тела без изменений; изменены
только две строки по брифу (Login.NewProfile и реализация RemeasureMeasures).

## Неверно или неточно

- Бриф (строка 15) даёт координаты панели вдвоём «около строк 1629-1659» и пропуска
  обучения «около строки 1730»: фактически кнопки панели на 1611-1626, «Пропустить» на
  1707-1709 (PreGameChrome.cs); объявления событий на 947-983 и 1109-1110 вместо
  «900-1020». Правки выполнены по фактическим строкам.
- Регистрация Login.NewProfile из T111f5d2a3 (ShowScreen(ProfileEdit)) неточна: прежняя
  кнопка звала OpenNewProfileScreen, а тот делает OpenProfileEditor(null, Profile,
  closes: true) и Show(ProfileEdit) (PreGameChrome.Profiles.cs:146-149) — тело a2/a3
  потеряло бы режим создания редактора. Действие переведено на метод вида.
- MakePlayersTarget (Players.Count) не имеет живых вызовов: ряд числа игроков на входе
  не строится, «Один»/«Вдвоём» живут на карточке записи как BandItem с Action
  (PreGameChrome.Card.cs:267-268, вне файлов задачи). Перевод строителя выполнен по
  брифу, поведение не меняет; факты raise (раздел 1, Login.cs:841-853) устарели.
- Регрессии жмут переведённые кнопки подъёмом ClickEvent (DuoRegression.cs:292, 355;
  PreGameTutorialStepsRegression.cs:228-233) — вне dotnet test, в этой задаче не
  перепроверялись: путь тот же (PointerInput читает FlowDecl и подаёт Press в таблицу),
  но прогоны с окном остаются за ПМ.
- Бриф ожидает View 1264: фактически 1264 прежних плюс 8 новых фактов = 1272, отказов 0.

## Пропущено

Нет: объём брифа выполнен целиком.
