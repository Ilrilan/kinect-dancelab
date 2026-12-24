# Критик, партия 74: второй контур новых целей, чистки и двух шагов разборов утилит (24.12.2026)

Смысл проверки: четыре задачи проверены каждая своим критиком. T111f5d2zA: мост показа и девять новых целей жеста (таблица, регистрации окна, внутренние методы вида). T111f5d2zC: чистка после перевода кнопок, часть 1 (события без подъёмов, мёртвые подключения, защита обхода родителей). T111f8si2: пробник голоса, шаг второй (синтез проб, проверка проб, режимы прослушивания). T111f8sh2: окно просмотра сенсора, шаг второй (запись).

Как проверяли: только чтение кода, диффы git, поиск по ASCII-шаблонам, пересчёт строк и сверка удалённых строк с новыми по отчёту ведущего; сборку и тесты критики не запускали. Прогон ведущего в основной ветке после слияния всех четырёх задач (84431bb): сборка 0 ошибок и 0 предупреждений, Core 984, View 1341, Capture 93, Voice 23, отказов 0. Расход критиков: 1,14 млн токенов, 69 вызовов (от 0,15 до 0,50 млн на задачу; большая часть этого чтение кеша контекста).

Разбор различий ведущего (24.12.2026): T111f5d2zC, T111f8si2 и T111f8sh2 приняты, замечаний к коду нет. По T111f5d2zA вторым контуром найдена ошибка, пропущенная первым контуром ведущего: клетка пятна палитры (`Profile.Colour:<номер>`) построена в строке экрана ProfileEdit, хотя пятна показаны на экране ProfileColours; нажатие пятна не находило бы строку в таблице. Ошибка исправлена задачей T111f5d2zA2 (7226320: клетка перенесена в строку экрана ProfileColours, добавлен факт «команда пятна находит строку на экране цветов, на экране редактора строк нет»). Неточности формулировок ведущего: в брифе критика новых целей повторена та же ошибка (клетка названа стоящей на экране ProfileColours); размер файла проверок регистраций назван 202 вместо 204 строк кода. Оговорка критика T111f8sh2: тесты записи строят сеанс сенсора закрытым конструктором и читают закрытое поле полотна через отражение; это хрупко (ломается во время выполнения при смене сигнатуры), но более простого пути без правки боевого кода нет; замечание отнесено к разбору реестра файлов. Отставленные мелочи, назначены задаче T111f5d2zD: имя метода `WholeTable_MarkedRows_Are28` при проверяемом числе 29; файл проверок регистраций вырос с 204 до 213 строк кода. Файл видов профилей вырос в этой задаче с 824 до 828 строк кода, следующая задача перевода кнопок уменьшила его до 804.

## Отчёт критика, партия 74, часть za

Отчёт по брифу crit-74za (коммит fcebef8, 13 файлов)

Подтверждено

1. Подтверждено. Targets.PreGame.Record.cs: RecordGenrePrefix:80 и строитель RecordGenre:108-112; RecordClassBasic:48, RecordClassAdvanced:52, RecordClassFull:56; CameraSecondRow:60. Targets.PreGame.Profiles.cs: ProfileNew:62, ProfileEditCancel:66, ProfileCardPrefix:70 + строитель ProfileCard:90-98, ProfileColourPrefix:74 + строитель ProfileColour:102-105 (число инвариантной культурой, :104). Отвержение пустого и двоеточия: ArgWithoutColon (Record.cs:134-145, ArgumentException) и проверки в ProfileCard (Profiles.cs:92-95).

2. Подтверждено, кроме одного подпункта (см. «неверно»). Жанр Styles→Records: PlayerFlow.PreGame.Record.cs:27-28. Вкладки класса Records→Records: :34-37. Camera.SecondRow Views→Camera: :80-82. Profile.New Profiles→ProfileEdit: PlayerFlow.PreGame.Profiles.cs:35. Карточка игрока Profiles→Profile: :36. Profile.EditCancel мост на ProfileEdit: :47. Preview.Watch построен BridgeCell: PlayerFlow.PreGame.Record.cs:56. Клетка Profile.Close на ProfileEdit снята (дифф: старая строка BridgeCell(ProfileClose, ProfileEdit) удалена), на Login :25 и Profiles :34 остались.

3. Подтверждено. Уникальных целей в клетках PlayerFlow.PreGame*.cs: 69 (grep по "Targets." в PressCell/BridgeCell). Клеток: 82 PressCell + 15 BridgeCell = 97 (grep, минус определения помощников PlayerFlow.PreGame.cs:132 и :145). Варианты: Assert.Equal(385, variants), FlowMachineRowsFindTests.cs:217. Мостов пути 15: PlayerFlowPreGameBridgeTests.cs:17-34 (15 записей). Старых мостов 14: :135 (Assert.Equal(14, legacyRows)). Помеченных всего 29: :191 (PathBridges.Length + 14 = 29).

4. Подтверждено. Девять регистраций: MainWindow.Flow.Record.cs:99-102 (Genre, ClassBasic, ClassAdvanced, ClassFull) и :115-119 (SecondRow); MainWindow.Flow.Profiles.cs:74-77 (New, Card, Colour, EditCancel). Camera.SecondRow зовёт node.OpenSecondRow() и node.ShowScreen(PreGameScreen.Camera) (Record.cs:115-119), то же у кнопки в RebuildViews: PreGameChrome.Camera.cs:99-103 (OpenSecondRow(); Show(PreGameScreen.Camera)). Явные реализации зовут методы вида: Record.cs:125-139 (SetGenre→preGame.SetGenre:137, OpenSecondRow→preGame.OpenSecondRow:139), Profiles.cs:81-93 (OpenNewProfileFromList:90, SelectProfileCard→preGame.SelectProfileRow:91, PickProfileColour→preGame.PickEditorColour:92, CancelProfileEditor→preGame.CancelEditor:93).

5. Подтверждено (git diff PreGameChrome.Profiles.cs). OpenNewProfileFromList (internal, файл:200) с телом прежней локальной Create (Create удалена, тело идентично: OpenProfileEditor(null, PreGameScreen.Profiles, closes: false); Show(ProfileEdit)). PickEditorColour (internal, :953) с телом прежней Pick (editorColorIndex = index; Show(ProfileEdit)); локальная Pick:855-857 теперь зовёт его. SelectProfileRow private→internal (:221), CancelEditor private→internal (:961). Кнопка «Новый профиль» зовёт OpenNewProfileFromList (:264). Прочие BandItem с действиями не тронуты (в диффе единственная изменённая строка BandItem - «Новый профиль»).

6. Подтверждено. RecordRowsTests: новые клетки :22, :24-26, :40; RecordGenre в факте строителей :148 и :166. ProfilesRowsTests: снятая клетка ProfileClose/ProfileEdit удалена из списка (дифф), новые клетки :32-33, :44-45, строители :112-116. BridgeTests: 15 мостов :17-34, 29 помеченных :191. FlowMachineRowsFindTests: 385, :217. FlowPreGameActionsTests: девять целей в перечнях (5 в RegisterRecord, 4 в RegisterProfiles, дифф), имена фактов обновлены (Fifteen→Twenty, Twelve→Sixteen). Число фактов не изменилось: [Fact] старое=новое: 6/5/6/9/10. По диффам удалённых проверок нет, только добавления и обновления ожидаемых значений.

7а. Подтверждено: WholeTable_MarkedRows_Are28 (PlayerFlowPreGameBridgeTests.cs:174) проверяет PathBridges.Length + 14 = 29 (:191), имя прежнее.
7в. Подтверждено: locfile.cjs даёт старый 824 (git show fcebef8^), новый 828.

8. Подтверждено: git show --stat fcebef8 перечисляет ровно 13 файлов.

Неверно или неточно

2 (подпункт). Неверно: «пятно палитры с ProfileColours на ProfileEdit». В коде клетка Profile.Colour стоит на экране ProfileEdit и ведёт на ProfileEdit (PlayerFlow.PreGame.Profiles.cs:50; тест PlayerFlowPreGameProfilesRowsTests.cs:44). Пятна в виде рендерятся на экране цветов (PreGameChrome.Profiles.cs:845 RebuildProfileColours, Pick :855), и спека (specs/player/trial-architecture.md:345) говорит «пятно палитры экрана цветов». В таблице клетка стоит не на том экране.

7б. Неточно: FlowPreGameActionsTests.cs по locfile.cjs вырос с 204 до 213, а не с 202 до 213 (старая версия через git show fcebef8^, узел .pm/locfile.cjs).

Пропущено

9. Не проверялось: бриф прямо говорит «сверять не нужно» (готовые строки ведущего). Остальное проверено полностью.

## Отчёт критика, партия 74, часть zc

Отчёт по брифу crit-74zc (коммит a5d7bb3, чистка после перевода кнопок, часть 1).

Подтверждено

1: подтверждено. В текущем коде поиск по `SceneParamsSaveRequested|SettingsHoldStepRequested|SettingsMethodToggled|SceneParamsSaveRequestedKeep` в `tools/player_trial`, `tests`, `src` даёт только комментарии (`C:/work/dancelab/tools/player_trial/MainWindow.Flow.Misc.cs:7,48,58`, `MainWindow.Flow.Scene.cs:56`, `PreGameChrome.Settings.cs:37`), объявлений, держателей и читателей нет. В версии до задачи они были: PreGameChrome.cs:1092 и 1100 (объявления), PreGameChrome.Settings.cs:130-131 (два пустых обращения `_ = ...` внутри `RebuildSettings`, метод начинается на строке 123), PreGameChrome.SceneParams.cs:424 (`SceneParamsSaveRequestedKeep`).

2: подтверждено. Дифф FlowMiscButtonsTests.cs показывает снятие только подписок, списков и `Assert.Empty`: `chrome.SettingsHoldStepRequested += steps.Add` + `Assert.Empty(steps)` и `chrome.SettingsMethodToggled += ...` + `Assert.Empty(toggles)`. Проверки команд и жеста на месте: `C:/work/dancelab/tests/DanceLab.View.Tests/FlowMiscButtonsTests.cs:55-63` (Press, цели HoldStep, `Gesture.GetAction` null) и 132-134. Число фактов 6 до и 6 после.

3: подтверждено. `Program.cs` текущие using только System, System.IO, System.Windows (строки 4-6); поиск `Profiles|Profile` по файлу пуст и в текущей, и в pre-версии (в pre using был на строке 7, использований нет). `DoubleList.cs` текущие using System, System.Collections.Generic (строки 4-5), Globalization используется полными именами на строке 26 (`System.Globalization.NumberStyles.Float`, `System.Globalization.CultureInfo.InvariantCulture`); в pre using был на строке 6 при том же полнотипном использовании на строке 27, то есть был мёртвым до задачи.

4: подтверждено. Комментарий над `RegisterMiscFlowActions` (`C:/work/dancelab/tools/player_trial/MainWindow.Flow.Misc.cs:89-91`) соответствует коду: 7 регистраций по ключам `Targets.*`, тела зовут методы вида через `IMiscFlowNode` (строки 94-100), мост помечен на TutorialSkip (строка 95, «путь решает действие»); старые строки «Регистрации никто не зовёт...» сняты (дифф).

5: подтверждено. `C:/work/dancelab/tools/player_trial/Input/PointerInput.cs:82-88`: `node is Visual || node is System.Windows.Media.Media3D.Visual3D` выбирает `VisualTreeHelper.GetParent`, иначе null, и при пустом берётся `LogicalTreeHelper.GetParent` для FrameworkElement/FrameworkContentElement (Run как FrameworkContentElement идёт по логическому родителю). Дифф показывает, что заменена только эта строка, остальной путь прежний.

6: подтверждено. Новый факт `RunInside_TextBlockInElementWithPress_MouseDown_GivesCommandNoException` (`C:/work/dancelab/tests/DanceLab.View.Tests/PointerInputElementTests.cs:143-165`): `Press(root, run)` на строке 158, та же цель `Record.Open:gLO_sBM_cAll_d14` (162), `FlowSource.Pointer` (163); окна нет, Setup создаёт только Grid и PointerInput (строки 28-38). Фактов было 4, стало 5. Счётчик: `node .pm/locfile.cjs PointerInputElementTests.cs` = 126 строк кода, не длиннее 200.

7: подтверждено. `RecommendationOpened` объявлена и жива: `C:/work/dancelab/tools/player_trial/PreGameChrome.cs:934`. `git show --stat a5d7bb3`: ровно 10 файлов (отчёт, два теста, DoubleList.cs, PointerInput.cs, MainWindow.Flow.Misc.cs, PreGameChrome.cs, PreGameChrome.SceneParams.cs, PreGameChrome.Settings.cs, Program.cs); ни один файл из запретного списка не менялся.

8: подтверждено как данные брифа (в брифе указано «сверять не нужно»): Core 984, View 1341, Capture 93, Voice 23, отказов 0, сборка 0/0.

Неверно или неточно

Нет.

Пропущено

Нет.

## Отчёт критика, партия 74, часть si2

Отчёт по брифу crit-74si2 (партия 74, часть si2, tools/voice_probe, коммит 25262d2).

Подтверждено:

1: подтверждено. locfile: Program.cs 159, FixtureSynthesizer.cs 98, FixtureChecker.cs 77, MicrophoneListener.cs 79, FixtureSynthesizerTests.cs 63. Все меньше 200, Program.cs и FixtureSynthesizer.cs в идеальном диапазоне 80-180.

2: подтверждено (остаток поверхности совпадает с учётом заявленных отличий из п.7). Остались на Program с теми же сигнатурами: WriteLock (Program.cs:15), _log (:17), Main(:19), PrintHelp(:114), ListDevices(:128), DefaultModelPath(:142, был private, стал internal), FindRoot(:148), OpenLog(:162), Line(:173). Новых членов нет. Ушли только заявленные: StateLock (старый :24), LevelClock (старый :30, теперь MicrophoneListener.cs:17), методы SynthesizeFixtures, SynthesizeNewFixtures, CheckFixtures, RecognizeFile, ListenMicrophone, OnLevel и класс ManifestEntry переехали в новые типы.

3: подтверждено. В отчёте ведущего 41 несовпавшая удалённая строка (_mc_s52-voice2.txt:15-55). 40 из 41 нашли пару с точностью до переименований: Line стал line (старый :192 = FixtureSynthesizer.cs:62); вызовы получили квалификатор класса и аргумент Line (старый :104 = Program.cs:91); List&lt;ManifestEntry&gt; стал List&lt;FixtureSynthesizer.ManifestEntry&gt; (старый :266 = FixtureChecker.cs:32); DefaultModelPath стал Program.DefaultModelPath (старый :272 = FixtureChecker.cs:38); ManifestEntry стал internal (старый :199 = FixtureSynthesizer.cs:69); DefaultModelPath private стал internal (старый :404 = Program.cs:142). Одна строка без пары: поле StateLock (старый :24), снято намеренно (заявлено в п.7). Расхождений логики вне заявленных нет.

4: подтверждено, та же логика по всем парам. SynthesizeFixtures: старый :159-196 = FixtureSynthesizer.cs:29-66; SynthesizeNewFixtures: старый :213-251 = FixtureSynthesizer.cs:83-121; ManifestEntry: старый :199-206 = FixtureSynthesizer.cs:69-76. CheckFixtures: старый :258-322 = FixtureChecker.cs:24-88 (те же проверки манифеста, Feed/Stop, условие ok: Action, GenreCode Ordinal, TypeNumber, итог и коды 2/0/1). RecognizeFile: старый :328-360 = MicrophoneListener.cs:23-55; ListenMicrophone: старый :367-392 = MicrophoneListener.cs:62-87, единственное отличие из п.7 (подписка Level); OnLevel: старый :395-401 = MicrophoneListener.cs:90-96; LevelClock: старый :30 = MicrophoneListener.cs:17. Остаток Program: Main :32-124 = :19-111; PrintHelp :127-138 = :114-125; ListDevices :141-152 = :128-139; FindRoot :410-421 = :148-159; OpenLog :424-432 = :162-170; Line :435-442 = :173-180; DefaultModelPath :404-407 = :142-145. Порядок вычислений и условия везде совпадают.

5: подтверждено. FixtureSynthesizerTests.cs существует, 63 строки кода; 5 [Fact] (строки 17, 25, 37, 56, 65), [Theory] 0. Окна и живого сенсора нет: ни WPF, ни VoiceListener, ни устройств в файле. Тесты зовут поверхность: JsonSerializer по FixtureSynthesizer.ManifestEntry (:20-22, :30, :47) и Program.DefaultModelPath (:70, :73), проверки содержательные (Assert.Equal на конкретные значения), пустых нет. Grep по tests на FixtureChecker и MicrophoneListener: единственное попадание, комментарий в FixtureSynthesizerTests.cs:4, тестов нет.

6: подтверждено. StateLock в Program.cs отсутствует. Using 4 штуки и все живые: System (Console, StringComparison, DateTime, AppContext), System.IO (File, Path, Directory, StreamWriter), System.Text (UTF8Encoding), DanceLab.Voice (VoiceListener на :32, :130). Все методы вызываются: PrintHelp (:52, :82, :100), ListDevices(:89), DefaultModelPath извне (FixtureChecker.cs:38, MicrophoneListener.cs:36, :64, тесты :70, :73), FindRoot(:22), OpenLog(:23), Line(:26 и далее), WriteLock(:105, :175), _log(:107-108, :168, :178).

7: подтверждено по всем пяти подпунктам. Делегат: параметр Action&lt;string&gt; line у каждого перенесённого метода (FixtureSynthesizer.cs:29, :83; FixtureChecker.cs:24; MicrophoneListener.cs:23, :62, :90), вызовы Line стали line. Подписка уровня: MicrophoneListener.cs:72 `listener.Level += level => OnLevel(level, line)` против старой :377 `listener.Level += OnLevel`. DefaultModelPath остался в Program и internal (Program.cs:142), им пользуются FixtureChecker.cs:38, MicrophoneListener.cs:36 и :64. StateLock снят (в новом файле только WriteLock, :15); отступ двух строк поправлен: старые :282-283 = FixtureChecker.cs:48-49. Тесты только для FixtureSynthesizer: 4 факта манифеста (:17, :25, :37, :56) плюс 1 факт DefaultModelPath (:65); для FixtureChecker и MicrophoneListener тестов нет.

8: по брифу сверять не нужно; косвенная проверка: коммит 84431bb существует в истории main, 25262d2 является предком main (git log, git merge-base --is-ancestor).

Неверно или неточно:

Нет. Замечание к формулировке п.2: поверхность Program сократилась на переехавших членов и сменила доступ DefaultModelPath, но это ровно заявленные отличия п.7, логика не менялась.

Пропущено:

Нет. Сборку и тесты не запускал (запрет брифа), прогон п.8 принят по условию как готовые строки.

## Отчёт критика, партия 74, часть sh2

Проверка завершена. Отчёт по брифу crit-74sh2 (коммит 84431bb, tools/sensor_view, шаг второй: запись).

Подтверждено

1: подтверждено, locfile.cjs: MainWindow.cs 505 строк кода (норма 200, превышение ожидаемое по брифу), RecordingController.cs 143 (в идеале 80-180), RecordingControllerTests.cs 151 (меньше 200). Старый файл 606 строк кода, подтверждено тем же скриптом на дампе 84431bb^.

2: подтверждено, у MainWindow единственный публичный член, конструктор `public MainWindow()`, сигнатура прежняя (MainWindow.cs:43); класс по-прежнему `internal sealed class MainWindow : Window` (MainWindow.cs:15). Все перенесённые члены были private: enum RecState (старый 309-314), RecCountdownSeconds (316), поля recState/recPhaseStart/recSeconds/recScenario (317-320), RepoRoot (322-331). Три private-метода сохранены с теми же именами и сигнатурами как форвардеры (MainWindow.cs:310-323); добавлен один private-ровань поле `recording` (MainWindow.cs:41).

3: подтверждено, отчёт ведущего (_mc_s52-svrec.txt:9,12-19): 7 несовпавших удалённых строк, все найдены пары:
- using DanceLab.Core.Reconstruction (старый 11) удалена намеренно, пары нет, это не логика;
- условие Enter (старый 91) совпадает с точностью до переименования recState в recording.State, RecState в RecordingController.RecState (MainWindow.cs:92);
- `private enum RecState` (старый 309) переехал как `public enum RecState` (RecordingController.cs:16), значения Idle/Countdown/Recording те же;
- `if (session == null || busy)` (старый 341) в `if (session() == null || busy())` (RecordingController.cs:61);
- `session?.StopRecording()` (старый 380) в `session()?.StopRecording()` (RecordingController.cs:100);
- два условия OnTick (старые 640, 680) в MainWindow.cs:527, 567, переименование то же.
Итого 5 из 7 совпадают с точностью до переименований (recState, RecState, session, busy), 1 строка удалена намеренно (using), 1 сменила доступность (enum). Строк с другой логикой нет. Дифф --strip-trailing-cr старого и нового MainWindow.cs показывает ровно эти различия и ничего больше.

4: подтверждено, все пары «та же логика»:
- OnRecordButton: старый 333-356 против RecordingController.cs:53-76: порядок и условия идентичны, единственная разница session/busy в вызовы делегатов;
- StopRecordingNow: старый 358-387 против RecordingController.cs:78-107: идентично, кроме `session?.` в `session()?.`; порядок (сохранение was, сброс состояния, кнопка, поля ввода, оверлеи, ветка Countdown, ранний выход, try/StopRecording/status/catch) тот же;
- OnRecordTick: старый 389-436 против RecordingController.cs:109-156: слово в слово;
- RepoRoot: старый 322-331 против RecordingController.cs:158-167: слово в слово; RecCountdownSeconds = 5 (старый 316 против RecordingController.cs:23); RecState значения те же;
- остаток окна: конструктор идентичен кроме добавленной инициализации контроллера (MainWindow.cs:50) и условия Enter (92); OnTick идентичен кроме двух условий (527, 567); ApplyDepth (старый 594-618 против 481-505), LoadReplay, OnReplayTick, StartAsync, StopAsync, StopNow, ApplyCommandLine, ShotIfRequested идентичны.

5: подтверждено, RecordingControllerTests.cs существует, 7 атрибутов [Fact] (строки 60, 73, 87, 99, 116, 132, 150), [Theory] нет, сумма 7; 151 строка кода, меньше 200. Окно не создаётся (контролы собираются напрямую, запуск через StaRunner), живого сенсора нет (StubSource, строки 17-30, все методы-заглушки). Тесты зовут публичную поверхность: c.State, c.OnRecordButton(), c.OnRecordTick(session), c.StopRecordingNow() и свойства WPF-контролов; reflection используется только на LiveSession и поле overlay полотна, копии кода контроллера в тестах нет. Проверки не пустые: состояние, тексты статуса, IsEnabled, оверлеи обеих полотен.

6: подтверждено, grep по MainWindow.cs: имён recState, recPhaseStart, recSeconds, recScenario, RepoRoot, RecCountdownSeconds, RecState вне `recording.State`/`RecordingController.RecState` нет (совпадения только на 92, 527, 567); using DanceLab.Core.Reconstruction в файле отсутствует. Все 11 using заняты, все методы и поля вызываются (OnRecordButton на 89 и 183, StopRecordingNow на 95, OnRecordTick на 532).

7: подтверждено, все шесть подпунктов:
- делегаты: поля Func<LiveSession?> session, Func<bool> busy (RecordingController.cs:35-36), передача `() => session, () => busy` (MainWindow.cs:50), использование на 61 и 100;
- свойство State (RecordingController.cs:51), окно читает его в трёх местах: лямбда Enter (MainWindow.cs:92) и два условия в OnTick (527, 567);
- тип internal (RecordingController.cs:14), методы public внутри него: конструктор 38, State 51, OnRecordButton 53, StopRecordingNow 78, OnRecordTick 109;
- reflection в тесте: приватный конструктор LiveSession через Activator (RecordingControllerTests.cs:35-41), сигнатура совпадает с LiveSession.cs:27 (6 параметров: key, pose, images, три Func); поле overlay через GetField (RecordingControllerTests.cs:55-58), поле `private string? overlay` подтверждено (SkeletonCanvas.cs:56). Оценка хрупкости: обе точки рефлексии ломаются во время выполнения, а не компиляции: смена порядка или числа параметров приватного конструктора LiveSession даёт MissingMethodException, переименование overlay даёт NullReferenceException в тесте. Более простого пути без правки производственного кода нет: у overlay нет публичного доступа, подкласс не видит private-поле, альтернатива это убрать проверки оверлеев (ослабление покрытия) или открыть поле/internal (правка производственного кода). Для LiveSession альтернатива это интерфейс или фабрика, то есть тоже правка кода. Выбор reflection оправдан, но связывает тесты с приватной сигнатурой;
- using DanceLab.Core.Reconstruction снята (старый 11, в новом файле отсутствует); она была неиспользуемой и до задачи: единственный кандидат MultiUserReconstructor объявлен в namespace DanceLab.View (src/DanceLab.View/MultiUserReconstructor.cs:14), SkeletonRecordReader в DanceLab.Capture, остальные типы локальные в SensorView;
- состояние Recording тестом не покрыто: ни один из 7 тестов не доходит до ветки RecState.Recording, StartRecording вызывается только в ветке завершения отсчёта (RecordingController.cs:127), которую тесты не достигают (одиночный тик сразу после OnRecordButton, left > 0). Причина в брифе совпадает с заголовком теста (RecordingControllerTests.cs:3 «старт записи не тестируется»); структурно подтверждается тем, что запись потребляет кадры живого источника (LiveSession.cs:101-104, LiveRecorder.Start от pose), но строгое «требует живого источника» без прогона доказать нельзя.

Неверно или неточно

Нет. Расхождений с утверждениями не найдено.

Пропущено

Пункт 8 не проверял: бриф помечает его «готовые строки, сверять не нужно». Сборку и тесты не запускал по запрету брифа, поэтому «Полный прогон» отсутствует; механические проверки выполнены чтением, диффом и grep, размеры пересчитаны locfile.cjs.

Полный прогон: не выполнялся (запрет брифа, пункт «Бюджет и запреты»); вместо него locfile.cjs и diff --strip-trailing-cr, расхождения нулевые.
