# Критик, партия 1: остаток входа и источников жестов (T111f2b3 + T111f2c2, T110ah2 + T153b)

## Ход работы

- 01:05 — начал: бриф прочитан, копия на месте, отчётный файл создан. Читаю код Input/, GestureController, окна.

## Итог

(заполняется в конце)
- 01:20 — пункты 1-13 и 15 проверены по коду (Input/, GestureController, MainWindow.Input, PreGameChrome, PlayerFlow, FootConfirmTracker, 6 тест-файлов). Запускаю сборку решения (пункт 14).
- 01:11 — сборка решения: 0 ошибок, 0 предупреждений. Тесты одним вызовом (--no-build): Core 473 (472 пройдено, 1 skip: PointingRayTests.OwnerRecording_PointingRay_SolverConverges), Capture 55 (0 skip), View 355 (0 skip), Voice 10 (9 пройдено, 1 skip: VoiceTests.Fixtures_RecognizedAsTheirPhrases). Совпало с ожиданием брифа.

## Итог

1: подтверждено — Input/FlowDecl.cs:16-21 RegisterAttached Kind (CommandKind?), Target (string); только Get/Set (23-41), логики нет.
2: подтверждено — PointerInput.cs:29 AddHandler(Button.ClickEvent, handledEventsToo: true); 42-44 Press → input.Press(GetTarget, Pointer); 46-49 другой вид → Submit(kind, Pointer); 40 без команды — ничего; uiMode не проверяется; Dispose 55-64 снимает подписку.
3: подтверждено — GestureController.cs:609 Activated?.Invoke всегда; 610-613 GetKind != null → return (Click и Gesture.Action не звались); 615-621 мост (RaiseEvent Click / Gesture.GetAction) при отсутствии команды.
4: подтверждено — GestureInput.cs:37 подписка в конструкторе, 144 снятие в Dispose; 75-78 не в UiMode.Game → return; 80-84 без Kind → return.
5: подтверждено — PreGameChrome.cs:1342 SetKind(backButton, CommandKind.Back); backButton.Click += в PreGameChrome*.cs нет (единственный backButton.Click в GameChrome.cs:750 — игровая шапка, другой компонент, вне пункта).
6: подтверждено — MainWindow.Input.cs:623 Register("HeaderBack", step => preGame.GoBack()); все Register/CancelRow имена по 1 разу (17 шт.), FlowActions.cs:26-29 бросает на повтор. Таблица: backButton скрыт только на Login и Menu (PreGameChrome.Navigation.cs:429-431); в PlayerFlow.Screens.cs строки Back ровно у 22 экранов = все, кроме Login/Menu (25, 28, 31, 34, 37, 41, 45, 48, 51, 54, 57, 60, 63, 66, 69, 72, 75, 78, 81, 84, 88, 91); действия соответствуют веткам GoBack (PreGameChrome.Navigation.cs:264-318).
7: подтверждено — VoiceInput.cs:46 строка «voice» текстом «« + Text + »: + Action», побайтово равна первой строке старого OnVoiceCommand (в 3bbef1e метод лежит в MainWindow.cs:6248, строка 6251; MainWindow.Input.cs в 3bbef1e ещё нет); строка до проверки режима (46 < 47); Yes → Confirm(Voice) 52-55; остальное legacyRouter 58.
8: подтверждено — MainWindow.Input.cs:717-720 OnVoiceCommand = voiceInput.Command(command); LegacyVoiceCommand 731-833: диф против 3bbef1e OnVoiceCommand — удалены только строка журнала, проверка uiMode и случай Yes, 26 случаев в том же порядке; 14 вызовов OnVoiceCommand(new VoiceCommand(...)) в Regression/*.cs, список идентичен efbdda4/c96693d (диф IDENTICAL; сами Regression-файлы в 3bbef1e не существуют).
9: подтверждено — PreGameRegression.cs:3501-3527, DuoRegression.cs:1304-1330, UiRegression.cs:1144-1170: if (opts.Journal) → Assert(flowMismatch == 0) по строкам flow с «окно осталось»; без журнала проверка не ставится; маркер пишет FlowCoordinator.cs:61.
10: подтверждено — GestureController.cs:198 footTracker.Update(dtSec, pose) позой того же Step; фронты 202-203 и 209-211 против прошлых тактов; HandlePresses на трёх путях 231/249/354; 397-401 side-arm → Activate (LastConfirmSource "side-arm"), 424-428 правая нога → Activate ("foot"); левая цель не нажимает (условие 424 только Right); без цели — строка 404 («вторая рука в сторону; …») + SideArm 405, строка 431-432 («нога правая|левая; …») + Foot 433; Reset 173-176 сбрасывает footTracker и оба счётчика.
11: подтверждено — GestureInput.cs:98-106 SideArm → Confirm(Gesture); 123-126 Foot(Right) → Confirm; 127-130 Foot(Left) → Cancel; 113-116 None — ничего; 118-121 в отладке команд нет; Dispose 142-146 снимает Shake, FreeNod, Activated, SideArm, Foot; строк side-arm/foot источник не пишет (только shake 46 и nod 59).
12: подтверждено — FootConfirmTracker.cs:61-67 варианты Kinect (SpineBase/AnkleRight/AnkleLeft) первыми, затем Nuitrack (Waist/RightAnkle/LeftAnkle), затем канонические (root/ankle_r/ankle_l); Find 251-268 первый найденный; диф против 1c89a9e — только константы → массивы, новый Find и комментарии; остальной код не менялся.
13: подтверждено — PointerInputTests 4 факта (строки 57/77/98/117), GestureInputActivatedTests 2 (92/114), VoiceInputTests 3 (85/104/120), GestureSideArmFootInputTests 10 (218-420), MainWindowFlowWiringTests 9 фактов, +5 новых (213/233/251/269/291; до a4133ff было 4), FootConfirmTests 12 (было 11), новый NuitrackJointNames_ConfirmsSameAsKinectNames (329). SettingsScreenTests: теперь подпись «‹ Главное» + FlowDecl.GetKind == Back (112-119); прямой клик по кнопке на «Настройках» больше не проверяется — путь нажатия шапки покрыт фактами окна (д)/(е) на Styles/Records и (ё) на Settings (тот же PointerInput + HeaderBack + таблица).
14: подтверждено — dotnet build: 0 ошибок, 0 предупреждений; dotnet test --no-build: Core 473 (472 passed, 1 skip: OwnerRecording_PointingRay_SolverConverges), Capture 55, View 355, Voice 10 (9 passed, 1 skip: Fixtures_RecognizedAsTheirPhrases). Ожидание брифа совпало.
15: подтверждено — правило «Нажатие цели — один путь» в спеке одно (trial-architecture.md:192); окно FlowDecl не читает (в MainWindow*.cs вхождений нет; читают только GestureController 610, GestureInput 80/88, PointerInput 39/44; объявляет вид PreGameChrome 1342); gestures.Activated += один (MainWindow.cs:1884 → OnGestureActivated, MainWindow.Input.cs:654-667 — только строка activate и зачёт шага обучения, команду не подаёт).

Полный прогон: dotnet build DanceLab.sln (0/0) + dotnet test DanceLab.sln --no-build — Core 472/473 (+1 skip), Capture 55/55, View 355/355, Voice 9/10 (+1 skip), не пройдено 0.

Замечания (по убыванию серьёзности):
1. Путь сверки в брифе неточен: в 3bbef1e нет tools/player_trial/MainWindow.Input.cs (файл появился позже, в T111f5a1) — OnVoiceCommand лежит в MainWindow.cs:6248; Regression-файлы в 3bbef1e тоже не существуют. Сверки выполнены по фактическим местам (MainWindow.cs в 3bbef1e; Regression — против родителей задач efbdda4/c96693d), результат положительный.
2. SettingsScreenTests: прямой клик-путь кнопки шапки на «Настройках» покрытием потерян (остались метка и FlowDecl.Kind); тот же код нажатия покрыт с других экранов фактами окна — потери реального покрытия нет, но Screen-специфичного клика на Settings больше нет.
3. Вне чек-листа (не грав): GameChrome.cs:750 — игровая шапка держит свою backButton с Click → BackClick без FlowDecl; это разрешённый спекой временный мост («таких элементов не остаётся к концу T111f5d»), фиксирую для полноты.
