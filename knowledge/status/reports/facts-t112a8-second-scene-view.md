# T112a8: факты о видимости слоёв и состоянии вида второй сцены

Статус: готово

## Факты

### Вопрос 1: кто ставит видимость холстов и слоёв второй сцены

1. tools/player/Startup/WindowViewParts.cs:51-52, метод BuildVideo (начало на строке 21): при сборке окна secondUserLeft.Visibility и secondUserRight.Visibility ставятся в Visibility.Collapsed, слои создаются свёрнутыми (сборка secondViewHost на строках 41-47).
2. tools/player/MainWindow.Startup.cs:162-168, метод ShowSecondSceneLayers: видимость считает чистая функция SecondViewLayout.UserLayersVisible(DuoAttemptOn()), результат присваивается secondUserLeft.Visibility и secondUserRight.Visibility (строки 166-167). Правило одно и живёт на окне (S6, S7, T109ze-a5, комментарий 154-160).
3. tools/player/MainWindow.Startup.cs:144, метод UpdateSecondSceneView (начало 142): зовёт ShowSecondSceneLayers() на каждом тике второй сцены; ветка включена проверкой secondGhost.Visibility == Visibility.Visible в тике окна (MainWindow.Startup.cs:110-115).
4. tools/player/CarrierWindowHost.cs:32: явная реализация ICarrierEventsHost.ShowSecondSceneLayers() пересылает на window.ShowSecondSceneLayers(), комментарий: правило слоёв одно, на окне.
5. tools/player/Features/CarrierEvents.cs:157, метод Media2Failed (начало 149): зовёт host.ShowSecondSceneLayers(); там же строки 155-156 ставят host.media2.Visibility = Visibility.Collapsed и host.secondGhost.Visibility = Visibility.Visible.
6. tools/player/Features/SecondViewController.cs:169-180, метод ShowSecondScene(Visibility visibility, double? yawRad): ставит угол всем трём холстам (171-174), затем secondGhost.Visibility = visibility (176) и всегда secondUserLeft.Visibility = Visibility.Collapsed (177) и secondUserRight.Visibility = Visibility.Collapsed (179). Вызывается только из ApplySecondViewSource того же файла: строка 200 с Collapsed (один ракурс, S136) и строка 206 с Visible и углом второй камеры (два ракурса).
7. Связанная точка панели: tools/player/Features/MediaFeature.cs:98, метод ApplyVideoLayout (начало 74): host.SecondViewPanel.Visibility по условию host.ViewCount == 2.

Защитное сворачивание: SecondViewController.cs:177-179 внутри ShowSecondScene при каждом вызове, и при показе и при скрытии, принудительно сворачивает оба слоя игроков; комментарий отсылает к правилу окна ShowSecondSceneLayers (упоминание также в xml-doc на строке 168). Зовёт его только ApplySecondViewSource (строки 200 и 206). Итог: у слоёв игроков два писателя видимости, правило окна (MainWindow.Startup.cs:162) и защитное сворачивание контроллера (SecondViewController.cs:177-179); third writer только при создании окна (WindowViewParts.cs:51-52).

### Вопрос 2: что говорит спека

1. specs/player/architecture.md:445, раздел Tasks, строка T112a8: «T112a8 вторая сцена: один писатель видимости слоёв (защитное своравливание в `Features/SecondViewController.cs` снимается или идёт через правило окна) и одна точка записи состояния вида (`Startup/WindowSettingsLoader.cs:51-60` пишут мимо `SecondViewController.SetViewCount`)». Ранее в той же строке: «Решения ведущего 29.12.2026: правило зависимостей, размеры файлов и один владелец видимости слоёв второй сцены подтверждены». Отдельного раздела с этим правилом в architecture.md больше нет.
2. specs/player/reference-views.md: заголовок раздела «Игра: второй вид» на строке 88; сам раздел описывает состав панели, слои упомянуты на строке 90 (в парной игре в строке 1 поверх secondGhost лежат secondUserLeft и secondUserRight). Правило одного владельца сформулировано в соседнем разделе «Игра: вторая сцена» (заголовок на строке 99), пункт на строке 104: «Правило видимости слоёв игроков одно, в окне: `ShowSecondSceneLayers` (`tools/player/MainWindow.Startup.cs`), решение принимает чистая функция `SecondViewLayout.UserLayersVisible` (слои видимы, только когда идёт парная игра). Правило зовут тик второй сцены и отказ файла второй камеры (`tools/player/Features/CarrierEvents.cs` через `ICarrierEventsHost`). Контроллер второго вида (`SecondViewController.ShowSecondScene`) при показе показывает только `secondGhost` и сворачивает оба слоя, при сворачивании второй сцены сворачивает все три холста. Слои создаются свёрнутыми». Сценарии: S137 (строка 25, «В одиночной игре слои игроков пусты и скрыты»), S136 (строка 27).

### Вопрос 3: состояние вида (число ракурсов) и его писатели

1. SecondViewController.SetViewCount: tools/player/Features/SecondViewController.cs:262-287, сигнатура internal void SetViewCount(int count). Нормализует count к 1 или 2 (264); при том же значении только зовёт ApplyVideoLayout (265-268); иначе пишет поле viewCount (271; поле объявлено на строке 33, свойство ViewCount на 38, xml-doc 257-261); при 1 останавливает и закрывает media2 (272-279), при 2 зовёт ApplySecondViewSource (281-283), в конце ApplyVideoLayout (286). Видимость панели и загрузка носителя при смене числа происходят только через этот метод.
2. tools/player/Startup/WindowSettingsLoader.cs:51-60, метод ApplyAppearance(MainWindow window) (начало 45): строка 51 window.viewsFeature.ViewCount = appearance.ViewCount; строка 52 window.viewsFeature.SecondViewCamera = appearance.SecondCamera; строки 53-56 перекрытие от window.opts.Views; строки 58-61 перекрытие от window.opts.Camera2. Это запись через свойство ViewsFeature, а не через SetViewCount: ViewsFeature.cs:115 определяет ViewCount { get => secondView.ViewCount; set => secondView.ViewCount = value }, то есть пишется поле контроллера напрямую, панель и носитель при старте не согласуются. ApplyAppearance зовётся из конструктора MainWindow (MainWindow.cs:284, комментарий 282-283).
3. Как WindowSettingsLoader получает контроллер: через ленивое свойство окна viewsFeature, MainWindow.Views.cs:38-42 (private ViewsFeature? _viewsFeature; internal ViewsFeature viewsFeature => _viewsFeature ??= new ViewsFeature(this, game, preGame, ...)); конструктор ViewsFeature (ViewsFeature.cs:78-90) создаёт secondView = new SecondViewController(host, media) на строке 88. Параметром контроллер не передаётся.
4. Другие писатели того же состояния: Features/CardViewController.cs:41 (private void SetViewCount(int count) => secondView.SetViewCount(count), вызов на строке 116 из выбора на карточке); MainWindow.Views.cs:48 (internal void SetViewCount(int count) => viewsFeature.SetViewCount(count), пересылка ViewsFeature.cs:129); внешние вызовы window.SetViewCount: tools/player/Shots/GameScreenShots.cs:145 и tools/player/Startup/StartupRecordShots.cs:97; в Regression ещё MediaRegression.cs:176. Запись свойства мимо метода, как у загрузчика, есть также в tools/player/Shots/GameScreenShots.cs:135 и 162 (SecondViewCamera). Сам контроллер пишет поле на строке 271.
5. Читатели-линзы того же значения, копий не создают: Features/AttemptOwnerHost.cs:94 (private int viewCount => Views.ViewCount), Features/PauseScreensOps.cs:46, Features/RecordCardFeature.cs:111, Features/RecordCardSpeed.cs:67, Features/RecordCardStart.cs:52, CarrierWindowHost.cs:46, MainWindow.Card.cs:63, MainWindow.Media.cs:69. Отдельное зеркало для экранов паузы: PauseCameraScreens.cs:52 (поле) и 134-138 (SetState кладёт значение), кормится из GameChrome.SetPauseCameraScreens (GameChrome.cs:329-330).

### Вопрос 4: тесты

1. tests/DanceLab.View.Tests/SecondViewControllerLayersTests.cs, 44 строки кода: показ второй сцены даёт видимый secondGhost и оба слоя игроков свёрнутыми (17-30); скрытие даёт свёрнутыми все три холста (35-51). Прямое покрытие защитного сворачивания.
2. tests/DanceLab.View.Tests/SecondViewControllerTests.cs, 199 строк кода: поведение SetViewCount, в том числе «то же число: только раскладка» (17 и далее).
3. tests/DanceLab.View.Tests/SecondSceneSoloTests.cs, 70 строк кода: соло, включает второй вид через viewsFeature.SetViewCount(2) (строки 32, 58), слои пусты и скрыты.
4. tests/DanceLab.View.Tests/SecondSceneDuoTests.cs, 193 строк кода: парная игра, слои получают те же кадры игроков (74-77, 93-94, 101-102, 123-132).
5. tests/DanceLab.View.Tests/SecondViewLayoutTests.cs, 66 строк кода: чистая функция SecondViewLayout (UserLayersVisible, Compute).
6. tests/DanceLab.View.Tests/GameChromeSecondSceneTests.cs, 69 строк кода: кормление второго холста игровым экраном.
7. tests/DanceLab.View.Tests/CarrierEventsTests.cs, 192 строки кода (файл из T112a1): заглушка ICarrierEventsHost реализует ShowSecondSceneLayers с записью вызова (строка 91, поля слоёв 65-66 и 75-76), покрывает ветку Media2Failed.
8. tests/DanceLab.View.Tests/ViewsFeatureTests.ViewsCount.cs, 49 строк кода: SetViewsCount при том же числе сохраняет раскладку и пишет хранилище сразу (14-29).
9. tests/DanceLab.View.Tests/CardViewControllerTests.cs, 86 строк кода: выбор числа ракурсов через карточку.
10. Запись состояния при загрузке настройки (ApplyAppearance, WindowSettingsLoader): тестов нет, поиск по ApplyAppearance и WindowSettingsLoader в tests/DanceLab.View.Tests/ не дал ни одного файла.

### Вопрос 5: строки кода (node .pm/locfile.cjs, первое число)

tools/player/Features/SecondViewController.cs 193; tools/player/Startup/WindowSettingsLoader.cs 61; tools/player/MainWindow.cs 176; tools/player/MainWindow.Startup.cs 181; tools/player/MainWindow.Views.cs 88; tools/player/Features/CarrierEvents.cs 164; tools/player/CarrierWindowHost.cs 62; tools/player/Startup/WindowViewParts.cs 85; tools/player/Features/MediaFeature.cs 104; tools/player/Features/ViewsFeature.cs 186; tools/player/Features/CardViewController.cs 115; tools/player/Startup/StartupRecordShots.cs 96; tools/player/Shots/GameScreenShots.cs 178. Тесты: SecondViewControllerLayersTests.cs 44; ViewsFeatureTests.ViewsCount.cs 49; SecondViewControllerTests.cs 199; SecondSceneSoloTests.cs 70; SecondSceneDuoTests.cs 193; SecondViewLayoutTests.cs 66; GameChromeSecondSceneTests.cs 69; CarrierEventsTests.cs 192; CardViewControllerTests.cs 86.

### Вопрос 6: пересечения с T112a1 и T112a2

1. Файлы T112a1: tools/player/Features/ICarrierEventsHost.cs, tools/player/Features/CarrierEvents.cs, tools/player/CarrierWindowHost.cs, tests/DanceLab.View.Tests/CarrierEventsTests.cs. Все существуют; поправка к брифу: CarrierWindowHost.cs лежит в корне tools/player, а не в Features.
2. Файлы T112a2: tools/player/Features/ISensorSessionHost.cs, tools/player/Features/SceneFeature.cs, tools/player/Features/SensorSessionController.cs, tools/player/MainWindow.Capture.cs. Все существуют.
3. Общие файлы с T112a8 (по составу из вопросов 1 и 3): Features/CarrierEvents.cs (строки 155-157, писатель видимости и вызов правила окна), tools/player/CarrierWindowHost.cs (строка 32, пересылка правила), Features/ICarrierEventsHost.cs (строка 18, члены secondGhost, secondUserLeft, secondUserRight и ShowSecondSceneLayers) и tests/DanceLab.View.Tests/CarrierEventsTests.cs (заглушка того же интерфейса). Цепочка правила окна, которую T112a8 должен привести к одному писателю, целиком лежит в файлах T112a1. Файлы SecondViewController.cs, MainWindow.Startup.cs, WindowSettingsLoader.cs, WindowViewParts.cs, ViewsFeature.cs, MainWindow.Views.cs, MediaFeature.cs с файлами T112a1 и T112a2 не пересекаются.
4. С файлами T112a2 общих нет: MainWindow.Capture.cs и тронутые T112a8 части окна (MainWindow.cs, MainWindow.Startup.cs, MainWindow.Views.cs) являются разными частичными файлами одного класса MainWindow, но как файлы не совпадают. Для справки: architecture.md:445 отправляет T112a1, T112a3, T112a5 и T112a8 ждать влива T112w из-за общих файлов Features/CarrierEvents.cs и Features/SecondViewController.cs.


## Не подтвердил

1. Тестов на ApplyAppearance и WindowSettingsLoader в tests/DanceLab.View.Tests/ нет (поиск вернул пустой список).
2. Отдельного раздела о правиле одного владельца видимости слоёв в specs/player/architecture.md вне строки 445 не нашёл; упоминание T109ze-a7 в architecture.md отсутствует.
3. В specs/player/reference-views.md раздел «Игра: второй вид» (строки 88-97) про правило владельца слоёв не говорит; правило живёт в разделе «Игра: вторая сцена» (строка 104).

## Заметки

1. Третья связанная точка: панель второго вида согласуется с ViewCount только в ApplyVideoLayout (MediaFeature.cs:98), поэтому запись свойства мимо SetViewCount при старте согласует панель лишь при первом последующем ApplyVideoLayout, а носитель media2 при двух ракурсах из загрузки не подгружается вовсе, это делает ApplySecondViewSource при загрузке записи.
2. Порядок из architecture.md:445: T112a8 после влива T112w, поскольку T112w трогает те же Features/CarrierEvents.cs и Features/SecondViewController.cs.
