# Ревью T112z-th (первый контур), копия t112zth, коммит 3e984ef8

Вердикт: блокирующего нет. Вызовов инструментов: 10 (лимит 10). Токены: не подтверждено, инструмента счёта у ревьюера нет.

Все пути ниже относительно корня копии C:/work/dancelab-wt/t112zth (коммит 3e984ef8).

## Блокирует

Пусто. По коду неправильного поведения не найдено. Сборку и тесты не запускал (запрет брифа), результат прогона ведущего не подтверждён ничем из этого отчёта.

## Стоит поправить

1. Главный механизм без теста, защитный тест проверяет только явный параметр. Помощник передаёт путь явно: tests/DanceLab.View.Tests/MainWindowFlowWiringTests.Helpers.cs:70 `var window = new MainWindow(new Options { Profiles = ViewTestPaths.TempProfilesPath() });`. WireProfiles передаёт абсолютный путь без изменений: tools/player/Startup/WindowCommandInput.cs:134-136 `window.Profiles.profilesPath = window.opts.Profiles == null ? ProfileStore.DefaultPath : Path.IsPathRooted(window.opts.Profiles) ? window.opts.Profiles : ...`. Поэтому утверждения Helpers.cs:86-87 `Assert.StartsWith(Path.GetTempPath(), window.Profiles.profilesPath)` истинны по построению. Перестановка ProfileStore.DefaultPath (tests/DanceLab.View.Tests/ViewTestPaths.cs:49-54, вызов в :63), которая одна накрывает остальные окна (по grep: 26 файлов, 45 созданий `new MainWindow(`), нигде не проверена: если каркас перестанет срабатывать, эти окна снова пойдут в настоящий data, и ни один тест не упадёт. Попутно мёртвый член: `DefaultProfilesPath()` (ViewTestPaths.cs:34-37), grep по tests, src, tools даёт только определение. Одно исправление закрывает оба пункта: факт с `Assert.Equal(ViewTestPaths.DefaultProfilesPath(), ProfileStore.DefaultPath)` (или окно с `new Options()`).

2. Отражение в закрытый член продукта. src/DanceLab.Core/Profiles/ProfileStore.cs:17 `public static string DefaultPath { get; } = ComputeDefaultPath();`, сеттера нет, поэтому тест пишет в сгенерированное компилятором поле: ViewTestPaths.cs:51-53 `.GetField("<DefaultPath>k__BackingField", BindingFlags.NonPublic | BindingFlags.Static)!` и `.SetValue(null, defaultProfilesPath);`. Имя поля не входит в контракт продукта: если свойство станет выражением или переименуется, GetField вернёт null, `!` даст NullReferenceException в конструкторе каркаса, и весь прогон View упадёт с неразборчивой диагностикой. Отказ громкий, не тихий, поэтому не блокирует. Минимум: явная проверка с понятным сообщением. Надёжнее: внутренняя точка вставки в продукте (решение ПМ, это добавило бы продукту член ради тестов, как уже сделано для AppearanceDemoPath).

3. Отчёт устарел и нарушает форму. knowledge/status/reports/T112z-th.md:60 "ModuleInitializer до любых тестов переставляет" и :80 "их накрывает единый ModuleInitializer из ViewTestPaths.cs". В коде не ModuleInitializer, а каркас xunit: ViewTestPaths.cs:7-8 прямо говорит, что ModuleInitializer недоступен на net48; атрибут в :17, класс в :58-64. Строки :80-81 "инвариант «все окна во временной папке» выполняется и проверяется защитным тестом" неверны (пункт 1). Длинные тире (U+2014) есть в строках 71 и 73 вопреки требованию брифа.

## Заметки

1. Новый факт (MainWindowFlowWiringTests.Helpers.cs:81-88) единственный в семействе MainWindowFlowWiringTests создаёт окно вне StaRunner.Run; остальные факты обёрнуты, например VoiceYes.cs:23-26, BackButton.cs:29-32. Пройдёт ли на потоке xunit по умолчанию, покажет только прогон.
2. Временные каталоги не удаляются: ViewTestPaths.cs:41-42 (`Directory.CreateDirectory(dir)` без удаления) и WindowSettingsLoaderTests.cs:30-31. В отчёте объявлено (строка 90, «как у существующих тестов»).
3. Комментарий ViewTestPaths.cs:5-6 "Продукт не меняется: подмена живёт только в тестовой сборке" читается так, будто коммит продукт не трогает, а в том же коммите добавлен tools/player/Options.cs:47-50 `public string? AppearanceDemoPath { get; internal set; }` с пометкой «только для тестов». Это точка вставки без условий под тесты, не осведомлённость.
4. WindowSettingsLoaderTests теперь проверяют только ветку подмены; выбор по умолчанию (Regress или GameState в data/preview/appearance-demo.json, tools/player/Startup/WindowSettingsLoader.cs:51-53) в тестах View больше не утверждается.
5. Числа инвентаризации расходятся: grep даёт 28 файлов и 50 созданий `new MainWindow(`, бриф 48 в 29 файлах, отчёт (строка 79) 24 файла и 43 места вне помощников. На покрытие не влияет (пункт 1 ответа 2). Мелочь: отчёт (строки 7-8) указывает WindowCommandInput.cs:128-133, фактически WireProfiles в :131-140.

## Ответы на вопросы 1-5

1. Механизм: частично. Подтверждено: перестановка идёт в конструкторе собственного каркаса xunit v2, ViewTestPaths.cs:17 `[assembly: TestFramework("DanceLab.View.Tests.ViewTestFramework", "DanceLab.View.Tests")]`, класс :58-64 наследует XunitTestFramework и в конструкторе зовёт RedirectDefaultProfilesPath (:63) до всех тестов; место одно (grep k__BackingField по tests, src, tools даёт только ViewTestPaths.cs:52). Порядок безопасен по чтению: запись в статическое поле через рефлексию сперва выполнит инициализатор типа, затем перекроет значение. Для профилей члены продукта не добавлялись и не использовались, для demo-файла добавлен Options.AppearanceDemoPath (использует только WindowSettingsLoader.cs:50). Не подтверждена половина про отражение: оно во внутренний член продукта есть (Стоит поправить 2). Текущий каталог и переменные окружения тесты View не трогают: grep SetCurrentDirectory, SetEnvironmentVariable, CurrentDirectory по tests/DanceLab.View.Tests пуст. Условий под тесты в продукте нет: AppearanceDemoPath нигде не разбирается из аргументов (grep: Options.cs:50, WindowSettingsLoader.cs:50, тесты).

2. Полнота: частично. Профили подтверждено. Единственная запись tools/player/Features/ProfilesFeature.cs:238 `ProfileStore.Save(profilesPath, profiles)` идёт в путь из WireProfiles (:134-136), то есть либо в явный временный (5 мест: помощник и 4 окна, WindowSettingsLoaderTests.cs:81, 105, 128, 150), либо в переставленный DefaultPath. Конструкций `"data", "profiles"` в tools/player и тестах View нет, остаётся только ProfileStore.cs:41. Мимо помощника окна накрыты перестановкой, а не явным путём (это объявленное отклонение исполнителя, отчёт строки 76-82). appearance-demo.json: единственная конструкция пути WindowSettingsLoader.cs:52; Regress = и GameState = вместе с созданием окна есть только в WindowSettingsLoaderTests, все 4 окна получают AppearanceDemoPath (:80, 104, 127, 149). Окна через OptionsParser не исключены (Не подтверждено 2). WindowSettingsLoaderTests пишет и восстанавливает по временному пути подтверждено: DemoPath() :22-35 во временном каталоге, WithDemoAppearanceFile пишет DemoPath() и в finally возвращает байты или удаляет файл.

3. Защитный тест: частично. Названное проверяет (путь профилей окна из помощника во временной папке), пропуска по коду нет: `[Fact]` без Skip (Helpers.cs:81), условного выхода нет; класс в коллекции MainWindowSerial (MainWindowFlowWiringTests.RegistrationActions.cs:28), то есть выполняется без параллелизма, а не пропускается. Слабый: защищает только 5 явных мест, главный механизм не проверяет (Стоит поправить 1).

4. Продукт: подтверждено. Только добавления: Options.cs:47-50 и WindowSettingsLoader.cs:50-53 `window.opts.AppearanceDemoPath ?? (прежнее выражение в скобках без изменений)`; null по умолчанию даёт прежний выбор. code_size 200 из корня копии: "files: 1853; over 200 code lines: 0".

5. Подтверждено, кроме отчёта. Сценарии и утверждения 4 фактов WindowSettingsLoaderTests не менялись (дифф меняет только Options), помощник только добавил Profiles. Отчёт: длинные тире есть (строки 71, 73), упоминания ModuleInitializer устарели (Стоит поправить 3). Лишних файлов нет: 6 файлов (отчёт, 3 тестовых, 2 продуктовых). Каркас зарегистрирован один раз в сборке, xunit 2.7.0 (csproj тестового проекта, строка 9), способ для net48 принятый: атрибут уровня сборки, конструктор с IMessageSink. Компиляция не проверялась (запрет сборки).

## Не подтверждено

1. Сборка и прогон тестов: запускать запрещено. По чтению ошибок компиляции не видно: Directory.Build.props:3,4,8 даёт LangVersion 10, Nullable enable, TreatWarningsAsErrors, поэтому `string?` и `!` допустимы.
2. Есть ли в тестах, создающих окна, Options через OptionsParser с --regress или --game-state (такие окна читали бы и писали настоящий demo-файл): моя проверка вернула пусто, но технически ненадёжна (пути файлов с \r), бюджет исчерпан. Исключено только прямое `Regress =` и `GameState =` (grep по каталогу, 6 файлов, окно создаётся лишь в одном из них).
3. Рабочие файлы data/settings/appearance.json и tuning.json вне охвата коммита: окна без Regress читают их при создании (WindowSettingsLoader.cs:27-30, 50-54), записи делают tools/player/Features/CardViewController.cs:145 `AppearanceStore.Save(appearancePath, ...)` и SettingsFeature.cs:241 `TuningStore.Save(tuningPath, tuning)`. Достигают ли эти записи тесты View (например, `Views = 2` при создании окна), не проверял: вне списка путей брифа и бюджета не осталось.
4. Число израсходованных токенов: инструмента нет.

Просмотрено: git show 3e984ef8 (дифф целиком, кроме отчёта), tests/DanceLab.View.Tests/ViewTestPaths.cs, tests/DanceLab.View.Tests/MainWindowFlowWiringTests.Helpers.cs, tests/DanceLab.View.Tests/WindowSettingsLoaderTests.cs, tools/player/Options.cs, tools/player/Startup/WindowSettingsLoader.cs, tools/player/Startup/WindowCommandInput.cs:128-140, src/DanceLab.Core/Profiles/ProfileStore.cs, knowledge/status/reports/T112z-th.md (строки 1-12, 56-90), grep по tests, src, tools, code_size; 10 вызовов.

готово
