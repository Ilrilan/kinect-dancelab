# Ревью T112s-c2 (первый контур)

Вердикт: не блокирует. Замечаний 5, все не блокирующие.

Копия C:/work/dancelab-wt/t112sc2, ветка t112sc2, коммиты 02feb01a (код) и bec1aeb0 (отчёт задачи, не разбирался). Пути ниже от корня копии.

## Блокирует

Ничего.

## Стоит поправить

1. Не блокирующее. Null вместо словаря даёт не внятную ошибку. tools/player/ScreenPanelsVisibility.cs:36: `.Where(id => !panels.ContainsKey(id))`. При panels == null конструктор падает NullReferenceException без имени параметра; ArgumentNullException нет, теста на этот случай нет. Не блокирует: параметр объявлен не допускающим null, рабочий вызов один (PreGameChrome.Navigation.cs:43) и передаёт настоящий словарь. Если фраза брифа «null-словарь даёт внятную ошибку» означает словарь со значениями null, это подтверждено (вопрос 2).

## Заметки

2. Не блокирующее. Порядок эффектов изменился на одном элементе. Старое тело Show ставило подсказку статуса третьей (старая строка 67, между measuresScreen и tutorialMentorPanel). Новое ставит её последней: tools/player/ScreenPanelsVisibility.cs:60 `statusHint.Visibility = Visibility.Visible; // подсказка видна и на «Изменить» (правка T110y2f)` идёт после цикла по словарю (:55-58). Присваивания независимы, видимость пары считается только из ключа, набора и шага, на продукт не влияет. Относительный порядок девяти панелей прежний.
3. Не блокирующее. Запись вида tools/player/PreGameChrome.Navigation.cs:46 `[PanelId.Login] = loginScreen,` идёт через индексатор: при повторном ключе запись молча перезапишется, все ключи останутся на месте, и конструктор подмены не заметит. Сейчас дублей нет (вопрос 3). Запись вида `{ PanelId.Login, loginScreen }` идёт через Add и бросает ArgumentException при дубле.
4. Не блокирующее. Устаревший комментарий класса, не из этой задачи: tools/player/PreGameChrome.Navigation.cs:29 `Код перенесён из PreGameChrome.cs без изменений.` Уже не соответствует свойству PanelsVisibility (:43-56), переписанному этой задачей (и членам T111f8sl27, T111f8pgn1 до неё).
5. Не блокирующее. Тест полноты проверяет имя только одной недостающей панели: tests/DanceLab.View.Tests/ScreenPanelsVisibilityCompletenessTests.cs:35 `panels.Remove(PanelId.SceneParamsTable);` и :40 `Assert.Contains(PanelId.SceneParamsTable.ToString(), error.Message);`. Сообщение с несколькими именами (`string.Join` на ScreenPanelsVisibility.cs:41) тестом не покрыто.

## Ответы на вопросы

1. Подтверждено, с одним отличием в порядке (замечание 2). Конструктор: tools/player/ScreenPanelsVisibility.cs:33 `public ScreenPanelsVisibility(IReadOnlyDictionary<PanelId, UIElement> panels, TextBlock statusHint)`; полей два (:27-28), параметров два, десяти полей и параметров нет. Show (:51-61) идёт по парам словаря. Старое и новое тела сверены по каждой из девяти панелей: прежние строки Contains заменены функцией VisibilityFor (:66-76). Панель вне набора: Collapsed, как раньше. PointsLayer и TopStrip вне шага точек: Hidden, как раньше; из набора на шаге точек: Visible. Строка про подсказку сохранена дословно (:60).
2. Подтверждено частично. Проверка по всем членам PanelId: :35-37 `Enum.GetValues(typeof(PanelId)).Cast<PanelId>().Where(id => !panels.ContainsKey(id))`. Ошибка с именами всех недостающих панелей: :40-41 `throw new ArgumentException($"Словарь панелей неполон, нет панелей: {string.Join(", ", missing)}.", nameof(panels));`. Словарь со значениями null без одного ключа даёт эту ошибку, с полным набором проходит. Null вместо словаря: замечание 1. Тест проверяет нехватку ключа (:32-41) и полный набор (:45-52), элементов WPF не создаёт. Умеет падать по чтению: без исключения падает Assert.Throws (:37), без имени панели в сообщении падает Assert.Contains (:40); второе утверждение страхует и от ArgumentNullException (он производный от ArgumentException). Мутацией не проверял (править нельзя). Мой прогон: `dotnet test tests/DanceLab.View.Tests/DanceLab.View.Tests.csproj --no-build --filter "FullyQualifiedName~ScreenPanelsVisibilityCompletenessTests|FullyQualifiedName~ScreenTableTests"`: Passed 11, Failed 0, Skipped 0 (полнота 2 + ScreenTable 9).
3. Подтверждено. Словарь строится в одном месте: tools/player/PreGameChrome.Navigation.cs:44-55; поиск `Dictionary<PanelId` по tools/player даёт только :44. Девять записей, по одной на панель, в порядке членов PanelId (src/DanceLab.Core/Flow/ScreenTable.cs:53-61: Login, Measures, Mentor, SceneCheck, SceneSetup, Scene3d, SceneParamsTable, PointsLayer, TopStrip). Сверка со старыми десятью аргументами по порядку: loginScreen, measuresScreen, statusHint, tutorialView.MentorPanel, sceneCheckScreen, sceneSetupScreenView.Screen, scene3dScreen, sceneParamsTable, sceneSetupScreenView.PointsLayer, sceneSetupTopStrip. Каждое значение попало в свой ключ, ничего не потеряно и не продублировано. Подсказка осталась вторым параметром (:56). Мест создания ScreenPanelsVisibility всего четыре: Navigation.cs:43 и три в тестах, вызовов со старой подписью нет.
4. Подтверждено. В tests/DanceLab.View.Tests/ScreenPanelsVisibilityTests.cs дифф меняет только заголовок (:4-5), using (:7) и Bundle.Build (:34-47). Тела пяти фактов (Show_Login_ShowsLoginPanel_HidesOthers :53, Show_Measures_ShowsMeasuresPanel_HidesLogin :72, Show_SceneSetupAtPoints_ShowsPointsLayerAndTopStrip :90, Show_SceneSetupBeforePoints_HidesPointsLayerAndTopStrip :109, Show_Menu_HidesAllScreenPanels_KeepsStatusHint :126) в диффе отсутствуют, то есть утверждения не изменены ни на символ, ожидания не ослаблены. ScreenTableTests в диффе нет (git diff --stat по файлу пуст).
5. Подтверждено. `grep -cE "Contains\(PanelId\.[A-Za-z]+\)" tools/player/ScreenPanelsVisibility.cs` = 0. Единственное место с именами конкретных панелей: :68 `bool pointsOnly = id == PanelId.PointsLayer || id == PanelId.TopStrip;`, это правило шага настройки сцены, которое дизайн оставляет в классе. `node tools/code_size/code_size.ts 200`: files 1884, over 200: 0, total 156053; PreGameChrome.Navigation.cs по подсчёту строк диффа около 187 кодовых строк (176 до задачи, минус 2, плюс 13). Побочных правок нет: дифф затрагивает четыре файла кода и тестов плюс отчёт задачи. Комментарии в изменённых местах правдивы; одно устаревшее место не из этой задачи, замечание 4.
6. Подтверждено по чтению. Для каждой панели видимость вычисляется тем же правилом, что в старых девяти строках, подсказка видна всегда. Единственное отличие: порядок присваивания подсказки (замечание 2), на результат не влияет. Другие места, читающие видимость панелей (SceneSetupMarks.cs:150, дубль правила шага в PreGameChrome.SceneSetup.cs:61-62, по файлу фактов), в дифф не входят.

## Не подтверждено

- ScreenPanelsVisibilityTests (пять фактов, создают элементы WPF) не запускались по запрету среды; их правка подтверждена только диффом.
- «Тест умеет падать» мутацией: не воспроизводил, правка запрещена. В отчёте задачи (строки 26-28) описан прогон с ослабленной проверкой: не пройдено 1.
- Сборка 0 предупреждений: не собирал. Прогон шёл с --no-build; строка «0 Warning(s)» в выводе относится к пропущенной сборке и предупреждения компилятора не повторяет.
- Доказательство, что прогон относится к закоммиченному коду: бинарный файл тестов новее всех трёх исходников (find -newer), в git status только два незатреканных commit-msg-файла, то есть исходники после сборки не менялись.
- Обработчики изменения видимости подсказки вне диффа не искал (вне буквы); по файлу фактов, раздел 5, их нет.

## Дополнение после правок

Проверен коммит 82bbcccb, 4 файла: tools/player/ScreenPanelsVisibility.cs (+5), tools/player/PreGameChrome.Navigation.cs (+2, -1), tests/DanceLab.View.Tests/ScreenPanelsVisibilityCompletenessTests.cs (+26), отчёт задачи (+15). Побочных правок нет. Замечания 2 и 3 приняты ведущим без правки, не проверялись. Номера строк сдвинулись: в ScreenPanelsVisibility.cs после :34 на 5, в PreGameChrome.Navigation.cs на 1.

1. Снято. tools/player/ScreenPanelsVisibility.cs:35 `if (panels == null)` и :37 `throw new ArgumentNullException(nameof(panels));`. Проверка стоит первой, до обращения к словарю (:40-42). Факт добавлен: tests/DanceLab.View.Tests/ScreenPanelsVisibilityCompletenessTests.cs:57-62 `Constructor_NullDictionary_ThrowsArgumentNull`: :59-60 `Assert.Throws<ArgumentNullException>(() => new ScreenPanelsVisibility(null!, null!))` и :62 `Assert.Equal("panels", error.ParamName);`. Утверждение сильное, тип точный и имя параметра: без проверки конструктор бросил бы NullReferenceException, и Assert.Throws падает.
5. Снято. Тест :67-77 `Constructor_TwoMissingKeys_NamesBothPanels`: сняты первый и последний члены PanelId, :70 `panels.Remove(PanelId.Login);`, :71 `panels.Remove(PanelId.TopStrip);`; оба имени проверены: :76 `Assert.Contains(PanelId.Login.ToString(), error.Message);`, :77 `Assert.Contains(PanelId.TopStrip.ToString(), error.Message);`. Если бы в текст попало только первое имя, второе утверждение падает.
4. Снято. tools/player/PreGameChrome.Navigation.cs:29-30: слов «без изменений» больше нет, новый текст перечисляет этапы правки: вынос из PreGameChrome.cs (T111f5d1), чистые таблицы отдельными типами (T111f8sl4), сущности отдельными типами (T111f8sl27), видимость панелей словарём (T112s-c2). Этапы соответствуют заголовку файла (:1-6) и диффу.

Осталось без правки, правки не требует: заголовок tests/DanceLab.View.Tests/ScreenPanelsVisibilityCompletenessTests.cs:1-2 описывает только факты (а) и (б), о фактах (в) и (г) не говорит; текст не ложный.

Прогоны после правок (из корня копии):
- Сборка командой из брифа задачи (в брифе ревью команды сборки нет, строка 10 брифа задачи): `dotnet build tests/DanceLab.View.Tests/DanceLab.View.Tests.csproj -v q -nologo -m:3 -p:NuitrackNet=C:/work/dancelab/data/third_party/nuitrack-sdk/Nuitrack/lib/csharp/nuitrack.net.dll`: Build succeeded, 0 Warning(s), 0 Error(s), 1.42 с. Инкрементальная, компилятор не запускался, предупреждения этот запуск не проверяет.
- Принудительная пересборка той же командой с `--no-incremental`: Build succeeded, 0 Warning(s), 0 Error(s), 4.51 с. Этим снимается третий пункт раздела «Не подтверждено» (сборка 0 предупреждений) для коммита 82bbcccb.
- `dotnet test tests/DanceLab.View.Tests/DanceLab.View.Tests.csproj --no-build --filter "FullyQualifiedName~ScreenPanelsVisibilityCompletenessTests|FullyQualifiedName~ScreenTableTests" -v n --nologo`: после обеих сборок Passed 13, Failed 0, Skipped 0 (полнота 4 + ScreenTable 9).
- Детектор: `grep -cE "Contains\(PanelId\.[A-Za-z]+\)" tools/player/ScreenPanelsVisibility.cs` = 0. `node tools/code_size/code_size.ts 200`: files 1884, over 200: 0, total 156075.
- После прогонов git status в копии показывает только три незатреканных commit-msg-файла, исходники не менялись.

Остаются неподтверждёнными из первого прохода, без изменений: ScreenPanelsVisibilityTests (пять фактов, элементы WPF) не запускались; «умеет падать» новых фактов (в) и (г) мутацией не проверял, оценено по чтению выше.

Просмотрено: первый проход: дифф main...t112sc2, tools/player/ScreenPanelsVisibility.cs, tools/player/PreGameChrome.Navigation.cs, tests/DanceLab.View.Tests/ScreenPanelsVisibilityTests.cs, tests/DanceLab.View.Tests/ScreenPanelsVisibilityCompletenessTests.cs, бриф задачи, отчёт задачи, explore-panels.md, solid2-o.md. Дополнение: коммит 82bbcccb (дифф трёх файлов кода и тестов). Вызовов: 20 (первый проход 15, дополнение 5, вместе с записью отчёта).
