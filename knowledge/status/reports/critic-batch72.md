# Критик, партия 72: второй контур второй партии перевода кнопок экранов до игры (24.12.2026)

Смысл проверки: три задачи проверены каждая своим критиком. T111f5d2a4: мосты пути помечены в таблице (свойство Bridge у строки, помощник BridgeCell, координатор читает только свойство, поправка клетки выбора положения ряда). T111f5d2m: главное меню (шесть кнопок полосы, снятые подписки и объявления четырёх событий). T111f5d2e: экран входа и экран вдвоём (кнопки-включатели, слоты, ответы, кнопка пропуска обучения, мёртвый строитель целей числа игроков). По каждой: команды кнопок и их цели, отсутствие двойного исполнения, переходы через зарегистрированное действие, снятые и оставшиеся подписки с живыми подъёмами, тесты-читатели, новые тесты без окна, размеры, состав коммитов.

Как проверяли: только чтение кода, диффы git, поиск по ASCII-шаблонам и пересчёт строк; сборку и тесты критики не запускали. Прогон ведущего в основной ветке после слияния всей партии (825de9e): Core 984, View 1280, Capture 93, Voice 23, отказов 0. Полный прогон с окном 136 запущен после слияния следующих задач: пять наборов из шести чистые, в наборе игрового оформления одна неверная строка таблицы (кнопка «Посмотреть», см. разбор различий). Расход критиков: 1,55 млн токенов, 94 вызова (от 0,30 до 0,76 млн на задачу; большая часть этого чтение кеша контекста).

Разбор различий ведущего (24.12.2026): все три задачи приняты, замечаний к коду нет. Находка полного прогона 136: кнопка «Посмотреть» экрана предложения показа уводит окно на экран показа, а её строка записана как «окно остаётся»; в списке строк без моста (строка 342 спеки) ведущий назвал «просмотр показа» по ошибке, поправка внесена подпунктом T111f5d2a5. Неточности брифа ведущего: a4, пункт 4 недосчитывал клетки с тем же экраном (их 25 клеток и 24 имени, пропущена клетка Profile.Open на самом экране Profiles); a4, пункт 8 говорил, что менялся тест координатора, а менялись только его комментарии. Неточности отчёта исполнителя входа (формулировки): размеры PreGameChrome.cs и MainWindow.Flow.Misc.cs названы по промежуточному состоянию копии (984 и 75 вместо 980 и 73); «16 кнопок» считает мёртвый строитель MakePlayersTarget; кнопки «Один» и «Вдвоём» карточки записи остались событиями, их перевод перенесён в T111f5d2z1.

## Отчёт критика, партия 72, часть a4

Проверка завершена, все пункты закрыты. Отчёт.

Подтверждено:

- 1: подтверждено, FlowModel.cs:100-105: `public bool Bridge { get; init; }`, комментарий «Только для инициализации, по умолчанию ложь»; позиционные параметры прежние: старая версия (git show 70a08f4^:FlowModel.cs, строка 100) `FlowEdge(string? Guard, FlowState To, string Action)`, новая та же плюс свойство.
- 2: подтверждено, PlayerFlow.PreGame.cs:145-152: ключ `new FlowKey(CommandKind.Press, target)` (строка 151), один вариант `new FlowEdge(null, S(screen), action) { Bridge = true }` (строка 150), guard null.
- 3: подтверждено, ровно 14 вызовов (grep по src/tools/tests, count=14): Record.cs:39,47,52; Login.cs:22,23,24; Profiles.cs:25,34,37,45,46; Scene.cs:31,45; Misc.cs:44. Имена целей сверены с константами: Targets.PreGame.Record.cs:23,32,35; Targets.PreGame.Login.cs:20,29,41; Targets.PreGame.Profiles.cs:21,25,29; Targets.PreGame.Scene.cs:18,55; Targets.PreGame.Misc.cs:20.
- 5: подтверждено, PlayerFlow.PreGame.Record.cs:62: `PressCell(Targets.CameraPickPrefix, S(PreGameScreen.Record), ...)` без Bridge; основание PreGameChrome.Camera.cs:187-191: `PickCardViewAndClose` безусловно зовёт `Show(PreGameScreen.Record)` (строка 190).
- 6: подтверждено, PlayerFlow.cs:58,61: `StartsWith("Legacy")` ставит Bridge в помощнике Row; ровно 14 литералов `"Legacy` в PlayerFlow.Screens.cs (строки 21,22,33,34,39,40,43,53,54,59,60,83,86,87), все внутри вызовов Row; в остальном ядре единственное вхождение, сам помощник (PlayerFlow.cs:58), строки для них больше нигде не строятся.
- 7: подтверждено, FlowCoordinator.cs:144 `if (!edge.Bridge)`, приставки Legacy в коде файла нет (только в комментариях 11-13 и 144, описывающих новое правило); формат строки прежний: старая версия (git show 70a08f4^) строки 143-153 имела `isBridge = StartsWith("Legacy")`, строка 149 `details += "; окно осталось: " + windowState.Name` и Head (156-166) не изменились.
- 9: подтверждено, FlowTests.cs:251-252 (38 состояний, 38 ключей), PlayTableTests.cs:62-63 (38, 38), FlowMachineRowsFindTests.cs:217 (377 вариантов); все три файла отсутствуют в списке коммита.
- 10: подтверждено, счётчик «непустые строки без ведущего //» даёт точно: FlowModel 65, PlayerFlow.PreGame 103, PlayerFlow 123, FlowCoordinator 112, PlayerFlowPreGameBridgeTests 153, FlowCoordinatorBridgeTests 93, FlowCoordinatorOutcomeTests 115.
- 11: подтверждено, `git show --stat 70a08f4`: ровно 14 файлов, состав совпадает с перечнем брифа (отчёт, FlowModel.cs, пять PreGame.<Семейство>.cs, PlayerFlow.PreGame.cs, PlayerFlow.cs, FlowCoordinator.cs, PlayerFlowPreGameRecordRowsTests.cs, PlayerFlowPreGameBridgeTests.cs, FlowCoordinatorOutcomeTests.cs, FlowCoordinatorBridgeTests.cs). Коммит содержится в main (git branch --contains: main), рабочее дерево на main.

Неверно или неточно:

- 4: неточно, перечисленные клетки существуют и все построены PressCell без Bridge, но счёт занижен: фактически 25 клеток и 24 имени, а не 24 и 23. Не охвачена клетка Profiles.cs:33: `PressCell(Targets.ProfileOpen, S(PreGameScreen.Profiles), ...)` на самом экране Profiles («Кто играет» на открытом списке). Полный подсчёт по файлам: Record.cs 5 (строки 38,46,63,65,70), Login.cs 6 (25,28,29,30,31,36), Profiles.cs 1 (33), Scene.cs 9 (34,35,36,39,40,41,42,43,44), Misc.cs 4 (51,52,53,54); имя PlayersCount повторяется на двух экранах, остальных повторов нет. PressCell вне файлов PreGame в ядре не используется (grep: 0 вхождений).
- 8: неточно в одной детали, всё, кроме скобки, подтверждено: BridgeTests 6 фактов без окна (строки 51,67,100,114,141,173); FlowCoordinatorBridgeTests 2 факта (78: Bridge без «окно осталось», строка 94; 101: имя на Legacy без Bridge даёт окончание, строка 116); RecordRowsTests ждёт Record у Camera.Pick: (строка 31); другие старые тесты не менялись (в коммите только 4 тестовых файла из списка). Неточность: в FlowCoordinatorOutcomeTests.cs изменились только комментарии (диффа: 13 строк, шапка и summary факта (г)); код факта про мост не менялся, ручных строк со старыми именами в нём нет и присваивания `Bridge = true` нет, факт (г) использует реальную таблицу PlayerFlow.Table (FlowCoordinatorOutcomeTests.cs:147), Bridge приходит через помощник Row. Ручная строка с `Bridge = true` есть в FlowCoordinatorBridgeTests.cs:83, но с тестовым именем Test.BridgeAction, не со старым.

Пропущено:

- 12: не проверял, бриф помечает строки как готовые и «сверять не нужно», сборка и тесты запрещены брифом. Сборку и тесты не запускал (по условиям), файл отчёта исполнителя не открывал как источник доказательств.

## Отчёт критика, партия 72, часть m

Проверка завершена. Все доказательства собраны, отчёт:

## Подтверждено

1: подтверждено, PreGameChrome.Menu.cs:49-54, шесть BandItem с CommandKind.Press; цели-константы: Record.Dance (Targets.PreGame.Record.cs:20), Tutorial.Open (Targets.PreGame.Misc.cs:17), SceneSetup.Requested (Targets.PreGame.Scene.cs:34), SceneParams.Open (Targets.PreGame.Scene.cs:21), Scene3d.Open (Targets.PreGame.Scene.cs:37), Settings.Open (Targets.PreGame.Misc.cs:23). Прежний файл (a72cfc6^) строил те же кнопки лямбдами: Show(PreGameScreen.Styles) и четыре подъёма событий (old_PreGameChrome.Menu.cs:45-50). Click/SetAction в Menu.cs нет: единственное вхождение «Click», комментарий на строке 5.

2: подтверждено, подписки сняты (дифф: удалены `preGame.TutorialRequested += OpenTutorialFromHeader`, `preGame.SettingsRequested += ShowSettingsScreen`, `preGame.SceneParamsRequested += OpenSceneParams`, `preGame.Scene3dRequested += OpenScene3d`). После задачи совпадения только комментарии: TutorialRequested, MainWindow.Flow.Misc.cs:9,34; SettingsRequested, Misc.cs:9,42,49; SceneParamsRequested, MainWindow.Flow.Scene.cs:13,54,72; Scene3dRequested, Scene.cs:13,54; в tests/DanceLab.View.Tests вхождений нет. Декларации сняты из PreGameChrome.cs: в прежнем были на строках 1107, 1118, 1130, 1134, в текущем файле вхождений нет (удалено 15 строк, 4 события с комментариями).

3: подтверждено, подписка на месте: MainWindow.Flow.Scene.cs:59; декларация: PreGameChrome.cs:1119; два живых подъёма-кивка: PreGameChrome.SceneCheck.cs:214 (быстрая проверка) и PreGameChrome.SceneParams.cs:134 (параметры сцены).

4: подтверждено, дифф двух flow-файлов (72 строки, прочитан целиком) содержит только снятие подписок и правки комментариев; строка подписки SceneSetupRequested сохранена, удлинён только хвостовой комментарий. Тела регистраций зовут те же методы: OpenTutorialFromHeader (MainWindow.Flow.Misc.cs:92, узел 102), ShowSettingsScreen (Misc.cs:94, 103), OpenSceneParams (MainWindow.Flow.Scene.cs:97, 115), OpenScene3d (Scene.cs:102, 126), StartSceneSetup (Scene.cs:101, 125); Record.Dance ведёт ShowScreen(Styles) (MainWindow.Flow.Record.cs:90), прежде вид звал Show(Styles) сам (old_PreGameChrome.Menu.cs:45).

5: подтверждено, строки Press в меню: Record.Dance → Styles (PlayerFlow.PreGame.Record.cs:24; действие MainWindow.Flow.Record.cs:90), Tutorial.Open → Tutorial (PlayerFlow.PreGame.Misc.cs:36; действие через OpenTutorialFromHeader → TutorialFeature.cs:197, 215 Show(PreGameScreen.Tutorial)), Settings.Open → Settings (PlayerFlow.PreGame.Misc.cs:37; действие Misc.cs:52), SceneParams.Open → SceneParams (PlayerFlow.PreGame.Scene.cs:27; действие MainWindow.Flow.Scene.cs:77), SceneSetup.Requested → SceneSetup (PlayerFlow.PreGame.Scene.cs:28; действие SceneSetupFeature.cs:168 Show(PreGameScreen.SceneSetup)), Scene3d.Open → Scene3d (PlayerFlow.PreGame.Scene.cs:29; действие SceneSetupFeature.cs:176). Исходы совпадают.

6: подтверждено, FlowMenuButtonsTests.cs: 6 фактов (строки 100, 118, 137, 156, 184, 202), окно MainWindow не создаётся (строится только PreGameChrome, строки 29-38, 123 и далее); 172 строки кода по счётчику ведущего совпали; других тестов в коммите нет.

7: подтверждено, счётчик (не пустые и не целиком комментарий): Menu.cs 35, Flow.Scene.cs 106, Flow.Misc.cs 74, PreGameChrome.cs 981, все четыре совпали точно.

8: подтверждено, `git show --stat a72cfc6`: ровно 6 файлов (отчёт T111f5d2m-menu-buttons.md, FlowMenuButtonsTests.cs, MainWindow.Flow.Misc.cs, MainWindow.Flow.Scene.cs, PreGameChrome.Menu.cs, PreGameChrome.cs).

## Неверно или неточно

Нет.

## Пропущено

Пункт 9 не проверял: по брифу это готовые строки, сверять не нужно; сборку и тесты бриф запускать запретил. Замечание вне проверки: после a72cfc6 в main есть более поздний коммит baadcdb, но он файлы этой области не трогает (лог по путям пуст), рабочее дерево соответствует состоянию коммита.

Полный прогон: сборка и тесты не запускались (запрет брифа); проверка выполнена чтением файлов, диффов и git show.

## Отчёт критика, партия 72, часть e

Отчёт по партии 72e, коммит 825de9e в main.

Подтверждено:

- 2: подтверждено. В PreGameChrome.Login.cs и PreGameChrome.cs нет ни одного Gesture.SetAction и ни одного Click на переведённых кнопках (grep "SetAction" и "(duoPlayButton|duoConfirmButton|duoDeclineButton|duoLeftSoloButton|duoRightSoloButton|tutorialSkipButton).Click" на 825de9e - 0 вхождений). Единственный оставшийся "button.Click +=" (PreGameChrome.Login.cs:846, AddLoginButton) стоит на событийных кнопках «Выбрать профиль»/«Отмена» (строки 794, 803, 822, 826, 839). Прежний строитель числа игроков имел Click плюс Gesture.SetAction (старая версия, old-login.cs:850-851), новый - только FlowDecl.SetKind/SetTarget (PreGameChrome.Login.cs:855-856). Тесты требуют GetAction null (FlowLoginButtonsTests.cs:44-46). Подъёмы вне кнопок не тронуты: голос DuoAnswerRequested Login.cs:535/540, HeadAnswer Login.cs:756, 761, 774, назначения HeadAnswer 543, 748, 764, 787, 792, 801, 813, 819.
- 3: подтверждено. Регистрация MainWindow.Flow.Login.cs:114 зовёт node.OpenNewProfileScreen(); прежняя заглушка ShowScreen(PreGameScreen.ProfileEdit) (old-flowlogin.cs:109). Новый член узла: интерфейс MainWindow.Flow.Login.cs:37, явная реализация :139 (preGame.OpenNewProfileScreen()). Тело вида сохранено: PreGameChrome.Profiles.cs:146-149 = OpenProfileEditor(null, PreGameScreen.Profile, closes: true) затем Show(ProfileEdit); прежние кнопки звали OpenNewProfileScreen (old-login.cs:786, 793).
- 4: подтверждено. MainWindow.Flow.Login.cs:130 - RemeasureMeasures(preGame.EditingProfileId), раньше null (old-flowlogin.cs:125). Свойство: PreGameChrome.Login.cs:83 (internal string? EditingProfileId => editingProfileId). Подъём события с тем же id: PreGameChrome.Profiles.cs:748 - RitualRequested?.Invoke(editingProfileId).
- 5: подтверждено. Слово-grep семи имён на 825de9e по tools/player_trial и tests/DanceLab.View.Tests: ни подъёмов, ни читателей, ни деклараций; остались только комментарии (MainWindow.Flow.Login.cs:6-7, 50-51, 87; MainWindow.Flow.Misc.cs:12, 38) и совпадения по строителям целей Targets.DuoSlotProfile/DuoSlotNewProfile (PreGameChrome.Login.cs:570, 574-575; FlowLoginButtonsTests.cs:95-97; FlowPreGameActionsTests.cs:195-196). Деклараций в PreGameChrome.cs ноль. Подписки сняты в MainWindow.Flow.Login.cs (дифф: минус 6 строк +=) и MainWindow.Flow.Misc.cs:20 (TutorialSkipRequested, дифф-merge строка 20-22).
- 6: подтверждено. Декларации шести на месте: PreGameChrome.cs:918, 921, 954, 958, 963, 966. Живые подъёмы: LoginAccepted - PreGameChrome.Login.cs:774 (HeadAnswer, кивок); RitualRequested - PreGameChrome.Profiles.cs:748; DuoAnswerRequested - PreGameChrome.Login.cs:535/540 (голос); DuoConfirmRequested - PreGameChrome.Login.cs:756; DuoDeclineRequested - PreGameChrome.Login.cs:761; PlayersCountSelected - PreGameChrome.Card.cs:267 и 268.
- 7: подтверждено. git diff 825de9e^ 825de9e -- MainWindow.Flow.Login.cs: в блоке регистраций изменены ровно две строки (LoginNewProfile: ShowScreen(ProfileEdit) на node.OpenNewProfileScreen(); явная реализация RemeasureMeasures: null на preGame.EditingProfileId) плюс один новый член узла OpenNewProfileScreen (две строки: интерфейс и реализация). Прочие изменения диффа - снятые подписки и комментарии (предмет пункта 5), регистраций не касаются.
- 8: подтверждено. git diff a72cfc6 825de9e по двум файлам: Misc.cs - только комментарий шапки и замена подписки TutorialSkipRequested комментарием; PreGameChrome.cs - четыре блока (снятие деклараций шести duo-событий, снятие декларации TutorialSkipRequested, команды панели вдвоём, команда «Пропустить»). Слово-grep шести имён (TutorialRequested, TutorialSkipRequested, SettingsRequested, SceneParamsRequested, Scene3dRequested, DuoJoinRequested) в этих файлах даёт только комментарии Misc.cs:9, 36, 45, 52; в PreGameChrome.cs ноль вхождений.
- 9: подтверждено. FlowLoginButtonsTests.cs: 8 фактов (git grep -c "[Fact]" = 8), MainWindow не создаётся (только PreGameChrome и StaRunner), 174 строки кода. FlowPreGameActionsTests.cs: заглушка дополнена OpenNewProfileScreen (строка 51; в stat коммита ровно +1 строка), фактов 10. Других тестовых файлов в коммите нет (git show --stat).
- 10: подтверждено. git diff 825de9e^ 825de9e --stat -- tools/player_trial/Regression пуст - регрессии не менялись. Подъёмы стоят на кнопках, которые теперь несут команду: DuoRegression.cs:292 жмёт LoginDuoPlayButton (Duo.Play, PreGameChrome.cs:1589), :355 - LoginDuoLeftSoloButton (Duo.Solo:Left, PreGameChrome.cs:1582); PreGameTutorialStepsRegression.cs:228-230 жмёт «Пропустить» (Tutorial.Skip, PreGameChrome.cs:1683). Обе регрессии - частичные классы MainWindow (DuoRegression.cs:35), окно ведёт ввод через PointerInput (MainWindow.cs в списке файлов с PointerInput; Input/PointerInput.cs читает FlowDecl), то есть клик подаёт Press в таблицу.
- 11: подтверждено по счётчику ведущего .pm/locfile.cjs: PreGameChrome.Login.cs 649 (до 653), MainWindow.Flow.Login.cs 96 (до 100), FlowLoginButtonsTests.cs 174. Размеры после слияния: PreGameChrome.cs 980, MainWindow.Flow.Misc.cs 73.
- 12: подтверждено. git show --stat 825de9e: ровно 7 файлов - отчёт T111f5d2e-login-buttons.md, FlowLoginButtonsTests.cs, FlowPreGameActionsTests.cs, MainWindow.Flow.Login.cs, MainWindow.Flow.Misc.cs, PreGameChrome.Login.cs, PreGameChrome.cs; других нет.
- 13: не сверялось по условию брифа («готовые строки, сверять не нужно»).

Неверно или неточно:

- 1 (частично): 15 строк таблицы отчёта подтверждаются кодом: ряд входа «Это я» PreGameChrome.Login.cs:788, 793, 814 (Login.ThisIsMe), «Новый профиль» :795, 802 (Login.NewProfile), «Войти вдвоём» :834 (Duo.Join); места со стороной: :569 (Duo.SlotAccept), :570, 574 (Duo.SlotProfile), :575 (Duo.SlotNewProfile); панель вдвоём PreGameChrome.cs:1582, 1585 (Duo.Solo:Left/Right), 1589 (Duo.Play), 1596 (Duo.Confirm), 1600 (Duo.Decline); «Пропустить» PreGameChrome.cs:1683 (Tutorial.Skip). Аргументы те же, что у прежних обработчиков (PlayerSide Left/Right, EnterDuo/EnterDuoMode/DeclineDuoConfirm/FinishTutorial - Misc.cs:96; сравнение с old-flowlogin.cs:43-51). Неточна строка про «Один»/«Вдвоём»: строитель MakePlayersTarget объявляет Press и Targets.PlayersCount (PreGameChrome.Login.cs:851-857), но живых вызовов не имеет (grep MakePlayersTarget - только определение :851); реальные кнопки «Один»/«Вдвоём» карточки записи остались событиями PlayersCountSelected (PreGameChrome.Card.cs:267-268, вне файлов задачи). Итого «шестнадцать» сходится только если считать мёртвый строитель за кнопку.
- 11 (примечание): отчёт исполнителя называет PreGameChrome.cs 984 и MainWindow.Flow.Misc.cs 75, фактический счётчик ведущего на коммите даёт 980 и 73 (node .pm/locfile.cjs); расхождение 4 и 2 строки, вероятно, от замера до финальной правки.

Пропущено: нет. Полный прогон: не выполнялся - бриф запрещает запуск сборки и тестов; проверка только чтением, grep на коммите 825de9e и счётчиком строк.
