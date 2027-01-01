# Ревью первого контура T112s-c6g

Статус: готов. Файл создан первым действием со строкой «в работе», полный отчёт дописан в конце.

Вердикт: не блокирует. Блокирующих 0, неблокирующих 7 (2 «стоит поправить», 5 заметок).
Копия C:/work/dancelab-wt/t112sc6g, ветка t112sc6g. Дифф c32f5419..c9af720c: 10 файлов, +49/-70. Коммит 75f4ba67 добавляет только knowledge/status/reports/T112s-c6g.md (147 строк).

## Блокирует

1. Пусто. Нарушений контракта, читателей снятых членов и пересечения с запретами не найдено; доказательства в ответах ниже.

## Стоит поправить (не блокирующее)

1. Устаревший заголовок tools/player/Features/SettingsFeature.cs. Строка 13 (`публичные и внутренние методы остались обёртками прежних имён и сигнатур`) и строка 108 (`обёртки прежних имён и сигнатур`) обещают, что все методы фичи остались обёртками. После задачи обёрток CreateDarkButtonStyle и Frozen в фиче нет (бывшие строки 203 и 172). Соседний заголовок Features/SettingsStyles.cs:5-7 исправлен (`Обёртки SettingsFeature остались над ComboBox-стилями;`), этот нет. Требование 4 брифа: комментарии правдивы, в том числе сводки в заголовках.

2. Устаревшая посылка в tools/player/Features/SettingsFeature.cs:147-148 и :158 (`фича создаётся в конструкторе окна раньше, чем` / `hudShell (T112s-c8a, ревью)`). До правки фичу создавал вызов window.CreateDarkButtonStyle() внутри WindowChromeSetup.MakeDebugPanel: MainWindow.cs:301 `debugPanel = WindowChromeSetup.MakeDebugPanel(this);`, бывшая строка MainWindow.Settings.cs:37 `internal Style CreateDarkButtonStyle() => settingsFeature.CreateDarkButtonStyle();`. После правки этот запуск снят; ближайшее найденное обращение в конструкторе MainWindow.cs:324 `settingsFeature.UsePlayAreaView(hudShell);`, уже после hudShell (MainWindow.cs:322). Поведение от сдвига не меняется: конструктор фичи только запоминает ссылки (SettingsFeature.cs:149-155). В отчёте задачи этот побочный эффект не назван.

## Заметки (не блокирующие)

1. Заголовок tools/player/MainWindow.Settings.cs:1-6 перечисляет, что осталось в файле (свойство создания фичи, пересылки, явные реализации ISettingsHost), и не упоминает сборку тёмного стиля кнопки, которая теперь принадлежит окну (:33-37), а не пересылке.
2. tools/player/MainWindow.Settings.cs:9 `using System.Windows.Media;`: после снятия членов Brush типа из этого пространства в файле не осталось (92 строки, прочитан целиком). Предупреждением компилятора не является, кандидат на уборку.
3. Путь отказа не проверяет трекер: TrackerBoxEnabledCalls утверждается только в tests/DanceLab.View.Tests/SensorSessionControllerTests.cs:176 и :202; тест SensorIndicator_StartAsyncFailure_LeavesIndicatorOff (:210) утверждений по трекеру не имеет. Требование брифа (утверждения после старта и остановки) выполнено, путь отказа вне требования.
4. tools/player/Features/SensorSessionController.cs у предела: оценка grep 200 строк кода (всего 250); дифф файла 5 строк на 5, роста нет.
5. В копии остались незакоммиченные commit-msg-1.txt и commit-msg-2.txt (`?? commit-msg-1.txt`, `?? commit-msg-2.txt`); отслеживаемые файлы чистые, инъекции возвращены.

## Ответы на шесть вопросов

1. Эквивалентность подтверждена по всем местам.
   - Режим. SensorSessionController.cs:44 `var scene = host.SensorSceneModeSelected;`; условие переехало в окно без изменений: MainWindow.Capture.cs:263 `bool ISensorSessionHost.SensorSceneModeSelected => debugPanel.ModeBox.SelectedIndex == 1;`. Индексы верны: DebugPanelView.cs:121-122 (`_modeBox.Items.Add("Игра");`, `_modeBox.Items.Add("Сцена сенсора");`). Читается в тот же момент, внутри OnModeChanged.
   - Трекер. Четыре замены на тех же строках, с теми же значениями и соседями: SensorSessionController.cs:142 false, :207 true, :214 false, :246 true (`host.SetTrackerBoxEnabled(...)`); реализация MainWindow.Capture.cs:264 `debugPanel.TrackerBox.IsEnabled = enabled`. Других обращений к TrackerBox в контроллере нет (grep).
   - Стиль: тот же стиль. Кисти: WindowBrushes.cs:15-16, те же экземпляры Text (0xe6e6ea) и RingIdle (0x2a2c34), что возвращали снятые члены (бывшие MainWindow.Settings.cs:62, 64). Замораживание: WindowBrushes.cs:24 `private static Brush Frozen(Brush brush) => SettingsStyles.Frozen(brush);`, снятая обёртка SettingsFeature.Frozen была прозрачной пересылкой в тот же способ (`=> SettingsStyles.Frozen(brush)`). Шаблон: тот же статический способ Features/SettingsStyles.cs:33 `internal static Style CreateDarkButtonStyle(Brush ringIdle, Brush text)`, порядок аргументов в окне верен (MainWindow.Settings.cs:37: RingIdle, затем Text), тело не тронуто (единственный кусок диффа файла: комментарий в строках 5-7). Регистрация: tools/player/Startup/WindowChromeSetup.cs:37-42 не менялся, строка 40 передаёт `window.CreateDarkButtonStyle(),` конструктору DebugPanelView вместе с window.Resources. Правка WindowChromeSetup не потребовалась: вызов и так шёл к методу окна.

2. Поверхности. ISensorSessionHost: списков нет, есть `bool SensorSceneModeSelected { get; }` (:20) и `void SetTrackerBoxEnabled(bool enabled);` (:51), using System.Windows.Controls снят. ISettingsHost (SettingsFeature.cs:58-89): кистей нет. Из SettingsFeature сняты создание стиля, обёртка Frozen и чтения кистей. Читателей снятых членов не осталось: grep `\b(ModeBox|TrackerBox)\b` по tools/player и tests даёт только собственные файлы окна (DebugPanelView.cs:163, 165; MainWindow.Capture.cs:245, 263, 264; MainWindow.ModeView.cs:40; WindowChromeSetup.cs:46, 49; WindowViewParts.cs:136) и тесты конкретного вида; `host\.(RingIdle|Text)\b`, `RingIdleValue`, `SettingsFeature\.Frozen` дают 0 строк. Реализаторы интерфейсов: MainWindow и две тестовые заглушки, других нет. Дублирования знания о кистях нет: пара кистей названа один раз в коде (MainWindow.Settings.cs:37). Заголовки: два устаревших места, пункты 1 и 2 раздела «Стоит поправить».

3. Тесты. Заглушки обновлены (SensorSessionControllerTests.cs:65-66, 78; SettingsFeatureTests.Helpers.cs без кистей). Утверждения трекера сильные: точная последовательность `Assert.Equal(new[] { false, true }, host.TrackerBoxEnabledCalls)` в тесте старта (:176, метод с :159) и тесте остановки (:202, метод с :193); пропуск, лишний вызов и перестановка дают падение. Режим: :231 `h.SensorSceneModeSelected = true;`. Styles-тест сохранил все прежние утверждения (SettingsFeatureTests.Styles.cs:34-41: TargetType, Assert.Same обеих кистей, шаблон с тремя триггерами), дифф файла 5 строк на 5, утверждения вне диффа. Доказательства падения исполнителя по чтению правдоподобны и специфичны: режим наоборот даёт Expected: bool[] [False], Actual: List<bool> [] (контроллер выходит раньше показа); трекер в конце старта даёт Expected: bool[] [False, True], Actual: List<bool> [False, False]; перестановка кистей даёт `Assert.Same() Failure`, Expected: #FF2A2C34, Actual: #FFE6E6EA. Копия в исходном состоянии (git status, см. заметку 5). Метод окна одной строкой без теста приемлем: выбор кистей виден чтением, статический способ покрыт тестом, прежнее покрытие было не сильнее. Остаточный риск один: окно с этим стилем не запускалось.

4. Детектор. Команда брифа по копии (пути поданы абсолютными, содержимое то же). Полный результат, 4 строки, все док-комментарии SettingsFeature.cs:
   ```
   tools/player/Features/SettingsFeature.cs:190:        /// Тёмный стиль ComboBox (E32, 2026-11-23): полный шаблон по образцу Aero2 —
   tools/player/Features/SettingsFeature.cs:193:        /// проекте нет). Части с x:Name обязательны — их ищет код ComboBox: templateRoot,
   tools/player/Features/SettingsFeature.cs:197:        /// отступ сверху 2. Регистрируется как умолчание окна: Resources.Add(typeof(ComboBox), ...).
   tools/player/Features/SettingsFeature.cs:204:        /// текстом #FF101114, отключённый — Opacity 0.5. Шаблон: Border (Background и
   ```
   Вне комментариев 0 строк; в ISensorSessionHost.cs 0 строк. Совпадает с отчётом задачи. (Префикс C:/work/dancelab-wt/t112sc6g/ в выводе опущен, строки приведены дословно.)

5. Побочные правки: WindowBrushes.cs:24 (переадресация Frozen) и комментарий SettingsStyles.cs:5-7; обе обязательны ради требования 3 (иначе строка 172 с Brush вне комментария остаётся в детекторе), поведение не меняют, в отчёте задачи раскрыты. Длина: оценка grep (непустые строки без //) у 10 файлов не выше 200, максимум SensorSessionController.cs 200. Комментарии правдивы, кроме двух мест из «Стоит поправить». file:line отчёта задачи сверены и верны: SensorSessionController.cs:44, 142, 207, 214, 246; ISensorSessionHost.cs:20, 51; MainWindow.Capture.cs:263-264; MainWindow.Settings.cs:37; WindowBrushes.cs:24; SensorSessionControllerTests.cs:65, 66, 78, 176, 202, 231; SettingsFeatureTests.Styles.cs:32; бывшие SettingsFeature.cs:77-78, 125-126, 172, 196-203 и MainWindow.Settings.cs:62, 64. Пересечение с T112s-c6i: `git diff --name-only c32f5419..c9af720c` даёт 10 файлов, ни одного из запретов брифа.

6. Не сделанного по брифу нет: все три пункта дизайна, утверждения после старта и остановки, чтение режима через свойство заглушки, детектор, доказательства падения, код и отчёт в разных коммитах. Слияние не блокирует ничто.

## Не подтверждено

1. Сборка 0/0, прогоны тестов и три падения с инъекциями: по роли не запускались, оценка только по чтению сообщений в отчёте задачи.
2. code_size не запускался (разрешены только git и grep): числа по длине в ответе 5 это оценка grep.
3. Показ в окне: player.exe запрещён, регистрация стиля умолчанием окна подтверждена чтением WindowChromeSetup.cs:37-42, не прогоном.
4. Конструктор SettingsWindowChrome не читался (вне диффа): побочных эффектов от сдвига создания SettingsFeature не ожидаю, но не проверял.
5. Обращения к пересылкам фичи между MainWindow.cs:301 и :324 (например, из MakeHudShell) не трассировал: они могли бы создавать фичу раньше :324, на вывод пункта 2 раздела «Стоит поправить» это не влияет.
6. Остаточные using в SettingsFeature.cs после снятия кистей не проверял (строки 171-296 не читал).

Расход вызовов: 17 из 18.

Просмотрено: 10 файлов диффа (SettingsFeature.cs, MainWindow.Settings.cs целиком или частично); WindowChromeSetup.cs, WindowBrushes.cs, DebugPanelView.cs, MainWindow.cs по grep; бриф t112s-c6g, факты explore-c6g (2, 5, 7), отчёт задачи, architecture.md:265 — 17
