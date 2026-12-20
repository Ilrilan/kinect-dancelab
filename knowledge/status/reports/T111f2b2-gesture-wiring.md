# T111f2b2 — жесты идут через общий вход команд

## Ход работы

- 23:32 Задача получена. Прочитал спеку trial-architecture.md целиком, arch-facts.md (раздел B) и arch-facts-press.md (разделы C: GoBack целиком, CloseProfiles, CancelEditor), классы T111f2b1 (UserInput, InputOptions, FlowActions, FlowCoordinator), PlayerFlow.cs, FlowTests.cs, участки MainWindow.cs.
- 23:32 Подтверждено по коду: CloseProfiles (MainWindow:7832) ведёт в `cancelled ? Profile : preGame.ProfileReturnScreen` — путь зависит от внутреннего состояния → мост LegacyCloseProfiles. CancelEditor (PreGameChrome:7352) ведёт в `ProfileClosed` при editBackCloses/loginDuoCreateMode, иначе `Show(editBack)` — тоже мост LegacyCancelEditor. Остальные профильно-экранные ветки GoBack однозначны (Profile→Profiles, ProfileColours→ProfileEdit, ProfileDelete/History/NextUp/Measures→Profile, PreviewOffer/PreviewDone→Record): To в таблице уже верны.
- 23:32 IsProfileScreen (PreGameChrome:4185) содержит все 8 экранов профиля: Profiles, Profile, ProfileEdit, ProfileColours, ProfileDelete, History, NextUp, Measures — все имеют строки Cancel в таблице, снимать нечего.
- 23:40 Пишу GestureInput.cs и правки MainWindow.cs (проводка, OnGestureShake → пересылка, SetUiMode/G/ToggleVoice ставят InputOptions), затем таблицу и тесты.
- 00:15 Код написан. Сборка решения: сначала CS8602 (лямбда читала поле coordinator до присваивания) — переставил создание: machine/actions/coordinator, затем userInput с методом-группой coordinator.Handle (по букве брифа userInput шёл раньше, но раковине нужен существующий координатор). Сборка 0 ошибок, 0 предупреждений.
- 00:20 Прогон решения: 4 падения в моих новых тестах окна + 1 в старом LoginLayoutTests.TutorialAndGameGhosts — InvalidOperationException «поток не может получить доступ к объекту». Изолированно каждый тест зелёный. Диагностика шагами показала бросок внутри new MainWindow: Style.Seal → Setter.Seal → Freezable.Freeze → FireChanged → InvalidateSubProperty → GetValue → VerifyAccess.
- 00:30 Корень: статические незамороженные кисти MainWindow (Panel/Text/RingIdle/RingActive/RingActiveText, старые поля 59-67) стоят в сеттерах тёмного стиля кнопки (CreateDarkButtonStyle, 2266-2269); Style.Seal в окне на втором STA-потоке пытается их заморозить и инвалидирует элементы окна первого потока. Гонка только при параллельном создании окон — в регрессиях (один поток) не воспроизводится; мои 4 теста окна добавили параллельные создания.
- 00:35 Исправление: заморозил статические кисти при объявлении (Frozen-хелпер, поведение не меняется). Отступление от буквы брифа «больше в файле окна ничего не менять» — отражено в отчёте; без него требование «тесты окна зелёные» в прогоне решения недостижимо (гонка до правки была и в базовом LoginLayoutTests при параллельной нагрузке).
- 00:40 Прогон решения дважды: Voice.Tests 9 (+1 skip — старый), Core.Tests 456 (+1 skip — старый), Capture.Tests 55, View.Tests 331 — все зелёные. FlowTests (ядро) зелёные с обновлённым списком мостов.

## Итог

### Сделал

Файлы (2 новых, правки в 3 по брифу + 1 отступление):

1. Новый `tools/player_trial/Input/GestureInput.cs` — источник жестов: подписка на Shake/FreeNod контроллера; Shake() пишет строку ввода «покачивание головой; <JournalCursor>; <JournalHead>», при Mode != Game возвращается, иначе input.Cancel(FlowSource.Gesture); Nod() — «кивок без выбранного элемента; …», input.Confirm(FlowSource.Gesture). Задержка кивка шага «Точность низка» в источник не перенесена (мост LegacyHeadYes). Dispose снимает подписки (тест подтверждает).
2. `tools/player_trial/MainWindow.cs`:
   - проводка после preGame.DebugRequested, до подписок, которые сняты: inputOptions {Mode=uiMode, Gestures=gestures.Enabled, Microphone=true}; machine=new FlowMachine(PlayerFlow.Table, PreGame(Login)); actions; coordinator=new FlowCoordinator(machine, actions, journal, ReadFlowState); userInput=new UserInput(coordinator.Handle, маршалер, inputOptions); RegisterFlowActions(); gestureInput=new GestureInput(...). Маршалер: Dispatcher.CheckAccess — сразу, иначе BeginInvoke. Microphone=true, потому что voice создаётся ниже в конструкторе и включён по умолчанию (VoiceController.enabled=true); синхронизацию ведёт ToggleVoice.
   - ReadFlowState(): stage==Play → Play(""), иначе PreGame(preGame.CurrentScreen).
   - RegisterFlowActions: мосты LegacyHeadYes (гейт задержки только для источника Gesture: sceneSetupActive && sceneSetupStage==AccuracyLow && !SceneSetupAccuracyLowNodAllowed), LegacyHeadNo, LegacyTutorialShake, LegacyShake (три ветки Play как есть), LegacyCameraRowBack; настоящие CancelRow: ShowMenu, ShowStyles, ShowRecords, ShowCamera, CardBack→GoBack, ProfileBack→GoBack, ShowProfileEdit→GoBack, LegacyCloseProfiles→GoBack, LegacyCancelEditor→GoBack. Строки Back и прочие не регистрируются (T111f2c).
   - жесты. Shakes/FreeNod подписки окна сняты; OnGestureShake заменён пересылкой gestureInput.Shake() с комментарием «проверки зовут тот же путь, что событие жеста (T111f2b2)»; 12 вызовов в регрессиях не тронуты.
   - InputOptions пишет только окно: SetUiMode ставит Mode, клавиша G ставит Gestures, ToggleVoice ставит Microphone=voice.Enabled.
   - ОТСТУПЛЕНИЕ (за буквой брифа, объяснено выше): статические кисти Panel/Text/RingIdle/RingActive/RingActiveText заморожены при объявлении (хелпер Frozen + комментарий). Поведение не меняется; без этого «тесты окна зелёные» в прогоне решения недостижимы (гонка WPF-стилей между STA-потоками, падал и старый тест LoginLayoutTests).
3. `src/DanceLab.Core/Flow/PlayerFlow.cs` (данные): было → стало —
   - Profiles, Cancel: CloseProfiles → **LegacyCloseProfiles** (To прежний: PreGame.Profiles). Подтверждено кодом: CloseProfiles (MainWindow:7832) ведёт в `cancelled ? Profile : preGame.ProfileReturnScreen` — путь по внутреннему состоянию.
   - ProfileEdit, Cancel: CancelEditor → **LegacyCancelEditor** (To прежний: PreGame.ProfileEdit). Подтверждено кодом: CancelEditor (PreGameChrome:7352) ведёт в ProfileClosed при editBackCloses/loginDuoCreateMode, иначе Show(editBack) — путь по внутреннему состоянию.
   - Остальные строки Cancel сверены с ветками GoBack (цитата в arch-facts-press, раздел C) — To верны, правок не требовали: Profile→Profiles (ProfileBack), ProfileColours→ProfileEdit (ShowProfileEdit), ProfileDelete/History/NextUp/Measures→Profile (ProfileBack), PreviewOffer/PreviewDone→Record (CardBack).
   - IsProfileScreen (PreGameChrome:4185) содержит все 8 экранов профиля (Profiles, Profile, ProfileEdit, ProfileColours, ProfileDelete, History, NextUp, Measures) — строки Cancel снимать нечего.
4. `tests/DanceLab.Core.Tests/FlowTests.cs`: список Bridges дополнен (Profiles, Cancel, LegacyCloseProfiles) и (ProfileEdit, Cancel, LegacyCancelEditor), комментарий обновлён.
5. `tools/player_trial/Flow/FlowActions.cs`: добавлен открытый bool IsRegistered(string) (разрешено брифом).
6. Новый `tests/DanceLab.View.Tests/GestureInputTests.cs` (4 факта): покачивание в Game → одна команда Cancel/Gesture в раковине + строка ввода shake; кивок → одна Confirm/Gesture + строка nod; Debug → команд нет, строки ввода есть; Dispose снимает подписки (команд и строк больше нет). Реальный GestureController, позы GestureDemo, журнал SessionJournal.Start во временном каталоге.
7. Новый `tests/DanceLab.View.Tests/MainWindowFlowWiringTests.cs` (4 факта, класс в непараллельной коллекции): (а) после создания окна все действия таблицы для Confirm и Cancel зарегистрированы (проверка по IsRegistered для каждого состояния-ключа и вида); (б) мост зовёт прежний код — на Login с HeadAnswer от вопроса «Играем вдвоём?» (SetDuoConfirmOffer(true)) Confirm(Voice) зовёт «да» (LoginDuoMode), Confirm(Gesture) на шаге «Точность низка» в первые полторы секунды — не зовёт (шаг выставлен полями окна sceneSetupActive/sceneSetupStage/clock/openedAt — выставить удалось, «не подтвердил» нет); (в) на Styles Cancel(Gesture) ведёт в Menu; (г) в журнале после перехода строка flow «PreGame.Styles → PreGame.Menu; Cancel; Gesture». Отражение в тесте: SetUiMode/ShowPreGame, поле preGame и журнал координатора — поверхность проверок окна появится в T111f5a; в тестовом процессе окно журнал не создаёт (имя testhost).

### Прогнал

- `dotnet build DanceLab.sln -v q -nologo -p:NuitrackNet=...` — 0 ошибок, 0 предупреждений (после исправления CS8602).
- `DOTNET_CLI_UI_LANGUAGE=en dotnet test DanceLab.sln --no-build` — дважды подряд: Voice.Tests 9 passed / 1 skipped (skip старый), Core.Tests 456 passed / 1 skipped (skip старый), Capture.Tests 55 passed, View.Tests 331 passed; 0 failed. В View.Tests: 4 новых факта GestureInputTests + 4 новых факта MainWindowFlowWiringTests + обновлённые FlowTests.
- До стабилизации: 3 прогона с 5 падениями (гонка WPF-стилей) — устранена заморозкой кистей, см. выше.
- Регрессии с окном не запускал — по брифу их ведёт основной проект (проверка: в журналах нет «flow» с «окно осталось»).

### Не подтвердил / проблемы

- Всё из брифа подтверждено, «не подтвердил» нет. Два отступления от буквы брифа, оба с причиной:
  1. Порядок создания проводки: coordinator создаётся до userInput (раковина — метод-группа coordinator.Handle; лямбда по брифу читала поле до присваивания — CS8602). Поведение то же.
  2. Заморозка статических кистей в MainWindow.cs — см. выше; без неё падали и старые тесты окна при параллельном прогоне решения.
- Микрофон в проводке: true (голос создаётся ниже по конструктору, по умолчанию включён — VoiceController.enabled=true); точную синхронизацию ведёт ToggleVoice.
- Числа прогонов: 331 теста View.Tests, 457 Core.Tests, 55 Capture.Tests, 10 Voice.Tests; два устойчивых зелёных прогона подряд.
