# Ревью T112s-c8a (первый контур)

Вердикт: блокирует. Одно блокирующее замечание (площадка окна настроек: SettingsFeature запоминает пустой hudShell, показ площадки упадёт на первой раскладке окна), четыре неблокирующих, две заметки. Остальные девять операций перенесены без смены поведения.

После правки 594468f6: не блокирует, см. раздел «Дополнение» в конце.

Корень копии: C:/work/dancelab-wt/t112sc8a (ветка t112sc8a, коммиты 59ea4f6d код и d0e32f8c отчёт); пути ниже относительные. Тесты гонялись на собранных исполнителем бинарниках (tests/DanceLab.View.Tests/bin/Debug/net48/DanceLab.View.Tests.dll от 01.01.2027 17:10:13, коммиты в 17:11), сборку ревьюер не запускал.

## Блокирует

1. Блокирующее. Площадка окна настроек: поверхность IPlayAreaView захватывается в конструкторе SettingsFeature раньше, чем окно создаёт hudShell. В настройках лежит null, показ площадки падает.
   - Поле без инициализатора: MainWindow.cs:191 «internal readonly HudShellView hudShell = null!;», единственное присваивание MainWindow.cs:322 «hudShell = WindowViewParts.MakeHudShell(this);».
   - Первое обращение к settingsFeature в конструкторе окна раньше этой строки: MainWindow.cs:286 «WindowSettingsLoader.ApplyTuning(this);» ведёт на WindowSettingsLoader.cs:33 «window.gestures.Methods = window.MethodsMask();» и MainWindow.Settings.cs:41 «internal ConfirmMethods MethodsMask() => settingsFeature.MethodsMask();». Запасной путь тот же: MainWindow.cs:301 MakeDebugPanel, WindowChromeSetup.cs:40 «window.CreateDarkButtonStyle()», MainWindow.Settings.cs:35 «internal Style CreateDarkButtonStyle() => settingsFeature.CreateDarkButtonStyle();». Комментарий самого окна это подтверждает: MainWindow.Settings.cs:24 (первое обращение к фиче в конструкторе окна, до создания устройств).
   - В этот момент выполняется MainWindow.Settings.cs:25 «new SettingsFeature(this, preGame, hudShell, () => recordCard)» с hudShell == null, дальше SettingsFeature.cs:157 «windowChrome = new SettingsWindowChrome(host, playArea);».
   - Показ площадки: HudShellView.cs:58 «_playAreaHost.SizeChanged += (s, e) => playAreaChanged();», делегат WindowViewParts.cs:101 «() => window.ApplyPlayArea()», MainWindow.Settings.cs:29 «settingsFeature.ApplyPlayArea()», SettingsWindowChrome.cs:47 «PlayArea.Layout(playAreaHostWidth, playAreaHostHeight)», SettingsWindowChrome.cs:24 «private double playAreaHostWidth => playArea.PlayAreaHostWidth;» → NullReferenceException на первой раскладке окна.
   - До правки: MainWindow.Settings.cs (база, строка 66) «double ISettingsHost.PlayAreaHostWidth => hudShell.PlayAreaHost.ActualWidth;» читалось в момент вызова через окно и не зависело от момента создания фичи.
   - Это случай правила 11 (specs/player/architecture.md:267): сборка и тесты без окна его не видят, видит только прогон с окном. Дизайн брифа (C:/work/dancelab/.pm/briefs/t112s-c8a.md:21, «передаёт его SettingsWindowChrome вместо членов host») исполнителем выполнен буквально; он столкнулся с порядком создания в конструкторе окна. После правки обязателен прогон с окном.

## Стоит поправить

2. Не блокирующее. Устаревший заголовок Features/ISensorSessionHost.cs:5-6: «// Панели видов и сцены» ... «операции показа ShowViews/ShowSceneView (правило 9 шаблона», «выноса, T112s-c7): типов окна в показе нет.» Операций в файле больше нет (теперь Features/ISensorSessionView.cs:13 и :16). Требование 4 «комментарии правдивы».

3. Не блокирующее. «Один раз» для кольца ракурсов не выполнено. MainWindow.Views.cs:48 «game.UseAngleRingElements(angleRing, ringButtons, ghost); // internal: читатели напрямую (T111f8mw7)» стоит в геттере перед «return _viewsFeature ??= ...» (:49) и выполняется при каждом обращении к свойству, а не один раз при создании потребителя, как пишут Features/IAngleRingView.cs:15 («окно передаёт их виду один раз методом UseAngleRingElements»), GameChrome.Views.cs:6 и :24-25 и отчёт задачи (T112s-c8a.md:13). Поведение не ломает (три присваивания тех же readonly-полей окна), но расходится с образцом UseAttemptElements. Комментарий «internal: читатели напрямую (T111f8mw7)» перевешан со свойства на вызов и теперь объясняет не то.

4. Не блокирующее, закрыть до приёмки. Отчёт задачи не называет по именам тесты «+17/−1»: T112s-c8a.md:49 «Состав упавших отличается от базовой линии в пределах средового шума: +17/−1 тест, каждый проверен по сообщению», T112s-c8a.md:58 «Совпадение множества упавших тестов с базовой линией по-тестно не достигнуто». Критерий проверки брифа («упавшие по среде совпадают с базовой линией или исчезли») отчётом не выполнен, и по этим данным его не проверить: без имён среду от утверждения не отличить. Нужны поимённые списки до и после.

5. Не блокирующее. Сводки частей хрома устарели: PreGameChrome.Card.cs:32 и PreGameChrome.Login.cs:29 «Код перенесён из PreGameChrome.cs без изменений.», хотя в обоих файлах теперь новый код T112s-c8a (PreGameChrome.Card.cs:36-52, PreGameChrome.Login.cs:33-44).

## Заметки

6. Строчные ссылки отчёта сдвинуты: T112s-c8a.md:27 «MainWindow.Card.cs:344-357», по диффу MakeRecordCard на MainWindow.Card.cs:34-40 (вызов UseCardStatus на :36); T112s-c8a.md:13 «MainWindow.Views.cs:53-64», свойство на :43-52.

7. Вне десяти операций, не трогалось и не должно было: Features/IViewsHost.cs:37 «List<Button> RingButtons { get; }», :40 «GhostCanvas SecondGhost { get; }», :42 «IReadOnlyList<GhostCanvas> SecondSceneCanvases { get; }»; Features/ViewsFeature.cs:148 «private List<Button> ringButtons => host.RingButtons;» всё ещё получает элементы окна через хост. К следующему кругу.

## Ответы на вопросы 1-8

1. Да. Команда (корень копии): grep -rnE "ClearAngleRing|AddAngleRingButton|SetGhostCameraYaw|ShowGameRoot|ShowStatus|SetPlayAreaSize|ShowViews|ShowSceneView|PlayAreaHostWidth|PlayAreaHostHeight" tools/player --include=*.cs. Результат: объявления только в интерфейсах вида (Features/IAngleRingView.cs:21, :25, :28; Features/IPlayAreaView.cs:12, :13, :17; Features/ISensorSessionView.cs:13, :16; Features/IRecordCardView.cs:46; Login/ILoginView.cs:38) и в реализациях вида (GameChrome.Views.cs:34, :46, :67; HudShellView.cs:77, :80, :83; MainWindow.Capture.cs:266-267 как явные реализации ISensorSessionView; PreGameChrome.Card.cs:48; PreGameChrome.Login.cs:44). В шести хостах членов с этими именами нет. Остались упоминания в комментариях: Features/IRecordCardFeatureHost.cs:4, Features/IRecordCardLoaderHost.cs:6, Features/SettingsFeature.cs:67-68 (правдивые) и устаревший Features/ISensorSessionHost.cs:5-6 (замечание 2). Остатков с пометкой задачи нет.

2. Да, с одной оговоркой. IAngleRingView объявлен без типов окна (string, double, bool, Action<string>; Features/IAngleRingView.cs:18-29), входит в IViewsView (Features/IViewsView.cs:10 «internal interface IViewsView : IAngleRingView»), реализует GameChrome (GameChrome.Views.cs:15). Тела перенесены слово в слово: ClearAngleRing, AddAngleRingButton (тот же порядок: кисти, SetLeft и SetTop, подписка клика, холст, список), SetGhostCameraYaw (GameChrome.Views.cs:34-67 против бывших реализаций окна в MainWindow.Views.cs). Потребители зовут вид: Features/AngleRing.cs:59, :72, :97, :108; Features/ViewsFeature.cs:183, :236. Элементы окно передаёт не «один раз» (замечание 3). Оговорка: членов Canvas AngleRing и GhostCanvas Ghost в IViewsHost нет, но список кнопок кольца и призрак второй сцены по-прежнему уходят потребителю через хост (заметка 7), это вне десяти операций.

3. Да. ShowGameRoot объявлен в Login/ILoginView.cs:38, реализует PreGameChrome: PreGameChrome.Login.cs:44 «public void ShowGameRoot(bool on) => loginGameRoot.Visibility = on ? Visibility.Visible : Visibility.Collapsed;» (прежнее тело окна слово в слово). Корень передан один раз: MainWindow.cs:323 «preGame.UseGameRoot(hudShell.PlayRoot);» сразу после создания hudShell (:322); preGame к этому моменту создан (поле с инициализатором, MainWindow.Startup.cs:225). LoginEntryStep зовёт вид: Features/LoginEntryStep.cs:91 «preGame.ShowGameRoot(!pre);», порядок с записью preGame.Root.Visibility прежний. Явной реализации в окне нет (строка снята из MainWindow.Login.cs).

4. Да, с отклонением по месту. ShowStatus объявлен в Features/IRecordCardView.cs:46, реализует PreGameChrome: PreGameChrome.Card.cs:48-52 (тело прежнее: сначала Text, затем ToolTip). Элемент передан один раз: MainWindow.Card.cs:36 «preGame.UseCardStatus(status);» внутри MakeRecordCard (:34-40), который зовётся один раз благодаря «_recordCard ??= MakeRecordCard()» (:29); status это поле с инициализатором (MainWindow.Input.cs:210). Мост: Features/RecordCardHostBridge.cs:23 поле cardView, конструктор :28 принимает IRecordCardView, :79 «cardView.ShowStatus(text, text);»; загрузчик прокидывает (Features/RecordCardLoader.cs:26-28). Форвардящих реализаций в окне не осталось (обе строки сняты из MainWindow.Card.cs).
   Отклонение (реализация в PreGameChrome.Card.cs, а не рядом с SetStatusLine): допустимо. PreGameChrome разбит по группам экранов (specs/player/architecture.md:349), строка «: IRecordCardView» объявлена именно в этом файле (:34), лимит 200 строк соблюдён (мой прогон node tools/code_size/code_size.ts 200: «files: 1902; over 200 code lines: 0»).

5. Частично. IPlayAreaView объявлен только с double и void с шестью double (Features/IPlayAreaView.cs:10-18), реализует HudShellView.cs:77-87, тела те же: ActualWidth и ActualHeight обёртки, Width, Height, Margin площадки. Порядок чтения двух размеров и вызова сохранён: Features/SettingsWindowChrome.cs:47 «PlayArea.Layout(playAreaHostWidth, playAreaHostHeight);», :49 «playArea.SetPlayAreaSize(width, height, 0, top, 0, 0);». SettingsFeature получает поверхность параметром конструктора и передаёт её SettingsWindowChrome (Features/SettingsFeature.cs:157). Но окно передаёт её раньше, чем создаёт (замечание 1): поведение продукта здесь меняется.

6. Да. ISensorSessionView узкий, без типов окна (Features/ISensorSessionView.cs:10-17). MainWindow реализует его тем же кодом: MainWindow.Capture.cs:39 «... : Window, ISensorSessionHost, ISensorSessionView, ISessionRecorderHost», :266-267 прежние тела под именем ISensorSessionView. SensorSessionController получает поверхность параметром конструктора (Features/SensorSessionController.cs:33 «internal SensorSessionController(ISensorSessionView views, IClock? clock = null)»); порядок эффектов в OnModeChanged прежний: :51 ShowViews, :52 ShowSceneView, затем host.SetStatus. Единственный продуктовый вызов обновлён: MainWindow.cs:272 «sensorSession = new SensorSessionController(this, Clock);».

7. Да. В диффе 30 файлов tools/player: Features (AngleRing, IAngleRingView, IPlayAreaView, IRecordCardFeatureHost, IRecordCardLoaderHost, IRecordCardView, ISensorSessionHost, ISensorSessionView, IViewsHost, IViewsView, LoginEntryStep, RecordCardFeature, RecordCardHostBridge, RecordCardLoader, SensorSessionController, SettingsFeature, SettingsWindowChrome, ViewsFeature), Login (ILoginEntryStepHost, ILoginView), GameChrome.Views, HudShellView, MainWindow (главный файл и части Capture, Card, Login, Settings, Views), PreGameChrome.Card, PreGameChrome.Login. Файлов, где живут девятнадцать операций (VoiceGate, UiModeSwitcher, InputWindowHost, ICarrierEventsHost, CarrierWindowHost, IRecordCardSpeedHost, RecordCardSpeed, IProfilesHost, ProfilesFeature, MainWindow.Profiles, SceneFeature, MainWindow.Scene3d, MainWindow.ModeView), в диффе нет; в тронутых файлах изменены только строки десяти операций и их вызовов. Новых потребителей с типами окна нет: три новые поверхности и два новых члена (ShowGameRoot(bool), ShowStatus(string, string)) состоят из string, double, bool, Action<string>; методы Use* с типами окна (GameChrome.Views.cs:26, PreGameChrome.Login.cs:38, PreGameChrome.Card.cs:45) зовутся только окном (MainWindow.Views.cs:48, MainWindow.cs:323, MainWindow.Card.cs:36), как UseAttemptElements (specs/player/architecture.md:352).

8. Тесты и сопутствующее:
   - Перенос заглушек подтверждён по диффу, утверждения сохранены. AngleRingTests: операции переехали из ViewsPaneHost в FakeGame (tests/DanceLab.View.Tests/ViewsFeatureTests.Helpers.cs:62-82), утверждения читают game (tests/DanceLab.View.Tests/AngleRingTests.cs:45-48, :65-68, :80, :94-96). LoginEntryStepTests: GameRootCalls из StubHost в StubView (tests/DanceLab.View.Tests/LoginEntryStepTests.cs:179-180), то же в tests/DanceLab.View.Tests/LoginFeatureTests.Helpers.cs:48-50. Карточка: StatusBlock хоста заменён записью в заглушке вида (tests/DanceLab.View.Tests/RecordCardFeatureTests.Stubs.cs:30-31 и :37-42, tests/DanceLab.View.Tests/RecordCardStartTests.Fakes.cs:99-110), утверждения читают StatusTextValue (tests/DanceLab.View.Tests/RecordCardFeatureTests.Status.cs:29, tests/DanceLab.View.Tests/RecordCardLoaderTests.cs:171, :184, :201). Настройки: StubPlayAreaView (tests/DanceLab.View.Tests/SettingsFeatureTests.Helpers.cs:111-125), утверждения те же (tests/DanceLab.View.Tests/SettingsWindowChromeTests.cs:25-26, :39-40). Сенсорная сессия: StubSensorSessionView (tests/DanceLab.View.Tests/SensorSessionControllerTests.cs:46-52), утверждения view.ViewsShownCalls и view.SceneViewShownCalls (:232-233). Пять заглушек ILoginView в чужих фактах получили пустой ShowGameRoot с пометкой «не проверяется».
   - «Умеют падать»: по чтению да, утверждения читают только записи заглушек вида, которые пишутся одними операциями вида (пример: LoginEntryStepTests.cs:63 и :70 ожидают [false], затем [false, true] из view.GameRootCalls). Мутацией не проверял, правки запрещены.
   - Мой прогон на вершине (без сборки, --no-build): dotnet test tests/DanceLab.View.Tests/DanceLab.View.Tests.csproj --no-build --filter "FullyQualifiedName~AngleRingTests|FullyQualifiedName~LoginEntryStepTests|FullyQualifiedName~SettingsWindowChromeTests|FullyQualifiedName~SettingsFeatureTests|FullyQualifiedName~LoginFeatureTests.ShowPreGame_GameRoot" -v n --nologo. Итог: «не пройдено 2, пройдено 27, пропущено 0, всего 29». Упали оба средой, созданием объекта WPF, утверждений среди падений нет:
     - SettingsFeatureTests.CreateDarkComboBoxStyles_ParseToStyles: XamlParseException (System.Windows.Style), внутри Win32Exception «Недостаточно ресурсов памяти для обработки этой команды» в RegisterClassEx; StaRunner.cs:34, SettingsFeatureTests.Styles.cs:50;
     - SettingsFeatureTests.CreateDarkButtonStyle_BuildsTemplateWithTriggers: та же Win32Exception; StaRunner.cs:34, SettingsFeatureTests.Styles.cs:25.
     Класс SettingsFeatureTests я отнёс к безоконным по поиску конструкторов элементов; два его факта создают Style через StaRunner, гонять их я не собирался.
   - Тесты, переставшие проходить, по именам: не подтверждено (раздел «Не подтверждено», пункт 1). Среди 29 прогнанных упали только два названных выше, оба средой.
   - 200 строк: node tools/code_size/code_size.ts 200 → «over 200 code lines: 0».
   - История копии: 59ea4f6d добавляет три новых файла (A: Features/IAngleRingView.cs, Features/IPlayAreaView.cs, Features/ISensorSessionView.cs); d0e32f8c содержит только отчёт задачи. Незакоммичены лишь commit-msg-1.txt и commit-msg-2.txt, их бриф велит не добавлять.
   - Комментарии: два устаревших заголовка (замечание 5), один устаревший заголовок хоста (замечание 2), один перевешанный (замечание 3); остальные проверенные правдивы.
   - Отчёт задачи против диффа: по пяти областям соответствует. Расхождения: «один раз» (замечание 3), строчные ссылки (заметка 6), отсутствие имён упавших тестов (замечание 4).

Отклонения исполнителя, проверка ведущего:
- ShowStatus в PreGameChrome.Card.cs вместо «рядом с SetStatusLine»: допустимо, обоснование в ответе 4.
- Снятые using System.Windows и System.Windows.Controls в Features/SensorSessionController.cs: мёртвые, имён типов WPF в файле нет (grep по Visibility|Button|ComboBox|Thickness|Brush|Grid|TextBlock|Window|Canvas пуст). Кроме этих строк файл менялся только в вызовах ShowViews и ShowSceneView, значит usings были мёртвыми и до правки. Снятие продиктовано лимитом 200 строк, на поведение не влияет. Формально это побочная правка против «побочных правок нет».

## Не подтверждено

1. Поимённый список тестов, переставших проходить (119/86 до, 103/102 после), и причина каждого. В отчёте имён нет; базовый прогон требует сборки базы ветки, а сборка ревьюеру запрещена; готовые бинарники main (C:/work/dancelab, 01.01.2027 15:02:50) не годятся как «до»: между базой ветки 3f613b56 и main 6008da84 в tools/player, tests и src изменены 25 файлов (750 добавлений, 107 удалений).
2. Сборка 0 ошибок и 0 предупреждений: не собирал, тесты шли на бинарниках исполнителя.
3. Классы, создающие элементы WPF или MediaElement, не гонялись: SensorSessionControllerTests, RecordCardFeatureTests, RecordCardStartTests, RecordCardLoaderTests (заглушка хоста создаёт TextBlock), ViewsFeatureGhostYawTests (MediaElement), остальная часть SettingsFeatureTests и прочие «Settings» из фильтра исполнителя. Их утверждения проверены только чтением.
4. «Умеют падать»: мутацией не проверял.
5. Замечание 1 найдено по коду; окно проигрывать запрещено, окончательное подтверждение за прогоном с окном после правки.
6. LayoutBandFixTests (единственное утверждение в логе исполнителя): не смотрел.
7. Цифра «PreGameChrome.cs 209 строк» после вставки: вариант не собирал.

Просмотрено: бриф ревью, бриф задачи, отчёт исполнителя T112s-c8a.md, review-t112s-c8.md (строка 36), specs/player/architecture.md (:252-267, :349-355), .pm/out/explore-showops.md, дифф main...t112sc8a целиком (30 файлов tools/player, 22 файла tests), MainWindow.cs:260-339, вызовы, детектор, code_size, два прогона тестов; вызовов: 21.

## Дополнение (после правки по ревью и перебазировки)

Вердикт после правки: не блокирует. Блокирующее замечание 1 закрыто; замечания 2, 3 и 5 закрыты; замечание 4 закрыто по существу, с оговорками (пункты 9 и 10). Новых замечаний три, все неблокирующие (пункты 8-10).

Коммиты после перебазировки: bc45c508 (перенос), 9b09231d (отчёт), 594468f6 (правка по ревью, 11 файлов), 434fe909 (отчёт); база ветки теперь 6008da84, то есть main. Незакоммичены только commit-msg-1.txt, -2, -3, -4. Хеши 59ea4f6d и d0e32f8c выше относятся к первому кругу, до перебазировки.

### 1. Блокирующее замечание 1 (подтверждено закрытым)

- Конструктор больше не принимает поверхность: Features/SettingsFeature.cs «public SettingsFeature(ISettingsHost host, ISettingsView preGame, Func<IRecordCardActions> card)»; поверхность приходит методом «public void UsePlayAreaView(IPlayAreaView view) => playArea = view;».
- Окно передаёт её после присваивания hudShell: MainWindow.cs:322 «hudShell = WindowViewParts.MakeHudShell(this);», MainWindow.cs:324 «settingsFeature.UsePlayAreaView(hudShell);».
- До передачи событие не обрабатывается: Features/SettingsFeature.cs ApplyPlayArea «var view = playArea; if (view == null) { return; }». После передачи размеры читаются в момент вызова: Features/SettingsWindowChrome.cs «internal void ApplyPlayArea(IPlayAreaView playArea)», «PlayArea.Layout(playArea.PlayAreaHostWidth, playArea.PlayAreaHostHeight)», «playArea.SetPlayAreaSize(width, height, 0, top, 0, 0);». Потерянных событий нет: обработчик подписывается в конструкторе HudShellView (HudShellView.cs:58 «_playAreaHost.SizeChanged += (s, e) => playAreaChanged();»), синхронного вызова playAreaChanged нет (упоминания только :32 и :58), между подпиской (:322) и передачей (:324) стоит одна строка :323.
- Тест tests/DanceLab.View.Tests/SettingsFeatureTests.MethodToggles.cs «ApplyPlayArea_BeforeHandover_NoCalls_AfterHandover_WritesSize»: зовёт ApplyPlayArea до передачи (исключение уронило бы тест), передаёт заглушку 1600 на 900, зовёт снова и требует «Assert.Single(playArea.SetPlayAreaSizeCalls)» и (1600, 900, 0, 0, 0, 0). Умеет падать по чтению: без передачи или без вызова после неё падает на Single и Equal, без проверки на null падает на первом вызове. Мутацией не проверял.
- Прогоны на бинарниках исполнителя (01.01.2027 17:27:54, позднее всех исходников правки, самый поздний 17:27:51). Общий фильтр AngleRingTests, LoginEntryStepTests, SettingsWindowChromeTests, RecordCardLoaderCarrierOpsTests и новый факт: «не пройдено 1, пройдено 17, пропущено 0, всего 18». Одиночные прогоны нового факта, пять раз: прошёл в первом, третьем, четвёртом и пятом, упал во втором. Оба падения средовые и до тела теста: Win32Exception «Недостаточно ресурсов памяти для обработки этой команды» в RegisterClassEx, трассировка tools/player/VoiceController.cs:34, затем конструктор SettingsFeatureTests (SettingsFeatureTests.MethodToggles.cs:57).

### 2. Остальные передачи элементов (нигде больше фича или хром не запоминает поздний элемент)

- Кольцо и призрак: один вызов в конструкторе окна, MainWindow.cs:323 «game.UseAngleRingElements(angleRing, ringButtons, ghost);»; в свойстве viewsFeature вызова больше нет (MainWindow.Views.cs, свойство вернулось к выражению). Элементы это поля с инициализаторами (angleRing и ringButtons MainWindow.cs:55-56, ghost MainWindow.Duo.cs:133), они существуют к передаче. Первое использование позже передачи: операции кольца зовут только Features/AngleRing.cs (PopulateAngles, AddRingButton) и Features/ViewsFeature.cs:183, :236 (SwitchAngle); PopulateAngles достижим только через Features/RecordCardLoader.cs:135 и :143 (LoadRecord, время выполнения), SwitchAngle через действие потока (Startup/WindowFlowActions.cs:90). До строки :323 конструктор трогает viewsFeature только через WindowSettingsLoader.cs:55 и :58 (сеттер SecondViewCamera, Features/ViewsFeature.cs:114 уходит в secondView), операций кольца эти пути не зовут; ApplyViewCount стоит на MainWindow.cs:354, после :323.
- Корень игры: MainWindow.cs:325 «preGame.UseGameRoot(hudShell.PlayRoot);» сразу после создания оболочки (:322); первое использование Features/LoginEntryStep.cs:91. Раньше :322 прежний код падал бы на пустом hudShell так же, значит здесь новое поведение равно прежнему.
- Статус: MainWindow.Card.cs:36 «preGame.UseCardStatus(status);» внутри MakeRecordCard до создания фичи; status это поле с инициализатором (MainWindow.Input.cs:210); ShowStatus достижим только через фичу и мост, созданные после.
- Сенсор: MainWindow.cs:272 «sensorSession = new SensorSessionController(this, Clock);», вид реализует само окно прежними телами (MainWindow.Capture.cs:266-267), зависимости те же, что в базе.

### 3. Сшивка перебазировки (потерь нет)

Суммарный дифф main..t112sc8a по трём сшитым файлам содержит только изменения этой задачи:
- tools/player/MainWindow.Card.cs: MakeRecordCard с UseCardStatus и «new RecordCardLoader(this, preGame, game, ...)»; список аргументов фичи от c6a («..., () => login, this, this,») сохранён; обе форвардящие реализации ShowStatus окна сняты.
- tests/DanceLab.View.Tests/RecordCardFeatureTests.Helpers.cs: StatusBlock и две реализации ShowStatus сняты, загрузчик получает view; поля StubCarrierView (:59-61) от main не тронуты.
- tests/DanceLab.View.Tests/RecordCardLoaderTests.cs: добавлен CardView, три утверждения читают rig.CardView.StatusTextValue; «rig.MediaValue.Calls.ToArray()» от c6a сохранён.

На вершине есть обе стороны: tools/player/Features/ICarrierView.cs:14 «internal interface ICarrierView»; tests/DanceLab.View.Tests/StubCarrierView.cs:15 «internal sealed class StubCarrierView : DanceLab.Player.ICarrierView».

Тест c6a tests/DanceLab.View.Tests/RecordCardLoaderCarrierOpsTests.cs переведён на заглушку вида корректно: явная реализация IRecordCardLoaderHost.ShowStatus и OpsHost.StatusCalls сняты, добавлена «CarrierOpsCardView : IRecordCardView» со списком StatusCalls, загрузчик строится как «new RecordCardLoader(host, cardView, new SplitGameView(), ...)», факт LoadRecord_Reset_SequenceStopClose_OnSecondCarrier читает «Assert.Contains(cardView.StatusCalls, ...)». Элементов WPF в файле нет (поиск конструкторов элементов, InSta и StaRunner пуст); класс входит в 17 прошедших моего прогона.

### 4. Замечания 2-5

- 2 закрыто: Features/ISensorSessionHost.cs:5-6 теперь «операции показа ShowViews/ShowSceneView на узкой поверхности ISensorSessionView (правило 9 шаблона выноса, T112s-c7, T112s-c8a): типов окна в показе нет.»
- 3 закрыто: передача одна (MainWindow.cs:323), комментарий «internal: читатели напрямую (T111f8mw7)» возвращён на строку свойства.
- 5 закрыто: сводки PreGameChrome.Card.cs и PreGameChrome.Login.cs называют новые члены (UseCardStatus/ShowStatus и UseGameRoot/ShowGameRoot, T112s-c8a). Фраза «Код перенесён из PreGameChrome.cs без изменений.» оставлена, но больше не вводит в заблуждение.
- 4 закрыто по существу: в отчёте есть имена (T112s-c8a.md:86-93): список упавших в базовой линии (86), список после правки (103), 17 тестов с результатами одиночных прогонов. Оговорки в пунктах 9 и 10.
- Детектор после перебазировки: в шести хостах членов с десятью именами нет (IViewsHost 0, ILoginEntryStepHost 0, блок ISettingsHost 0; по одному упоминанию в IRecordCardFeatureHost.cs, IRecordCardLoaderHost.cs, ISensorSessionHost.cs остались только в заголовках-комментариях). code_size 200: «files: 1909; over 200 code lines: 0».

### Новые замечания (все неблокирующие)

8. Не блокирующее. Новый факт не вполне безоконный: конструктор SettingsFeatureTests (tests/DanceLab.View.Tests/SettingsFeatureTests.MethodToggles.cs:57) создаёт VoiceController, а тот в tools/player/VoiceController.cs:34 создаёт диспетчер WPF с регистрацией окна. В сбойной среде факт падает до своего тела (у меня 1 из 5 прогонов). Чтобы факт не зависел от среды, вынести его в фикстуру без VoiceController, либо принять как есть.

9. Не блокирующее. Формула отчёта расходится с его же списками: T112s-c8a.md:87 «переставших проходить — 0; новое падение 1 — SettingsStylesTests.Frozen_ReturnsSameBrushFrozen». По словам той же строки этот тест в прогоне задачи был зелёным, после правки упал, то есть относительно прогона задачи переставший проходить есть, один, и он назван. Среди 17 тестов с одиночными прогонами (T112s-c8a.md:89-91) его нет: средовая причина утверждена (он падал и в базовой линии), но не показана прогоном. Правка SettingsStyles не трогала, причина правдоподобна.

10. Не блокирующее. Раздел первого круга в отчёте устарел после правки: T112s-c8a.md:32-35 всё ещё говорит, что конструктор SettingsFeature принимает IPlayAreaView и что окно передаёт hudShell в конструктор. Теперь поверхность передаётся методом UsePlayAreaView; раздел второго круга (T112s-c8a.md:66-69) правдив.

### Не подтверждено (дополнение)

1. Прогон с окном запрещён. Закрытие замечания 1 подтверждено по коду и безоконным фактом; окончательное подтверждение за прогоном окна (первая раскладка, изменение размера окна).
2. Сборку 0 ошибок и 0 предупреждений не запускал; мои прогоны шли на бинарниках исполнителя от 17:27:54.
3. «Умеет падать» нового факта: по чтению, мутацией не проверял.
4. Имена 17 прошедших тестов моего прогона не зафиксированы (только количество); список из 103 имён и одиночные прогоны исполнителя сверх моих 18 тестов не перепроверял.

Просмотрено (дополнение): коммиты bc45c508, 9b09231d, 594468f6 (дифф целиком), 434fe909; суммарный дифф main..t112sc8a по трём сшитым файлам; отчёт задачи, второй круг; MainWindow.cs:321-327; детектор, code_size, два прогона тестов и пять одиночных; вызовов: 9 (всего за задачу 30).
