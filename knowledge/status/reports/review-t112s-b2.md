# Ревью T112s-b2: имя демо-профиля одной константой (S2), первый контур

Копия C:/work/dancelab-wt/t112sb2, коммит bc1087d5. Пути ниже относительно корня копии.

Вердикт: блокирующего нет. Контракт задачи выполнен, поведение не меняется, переделка коммита не требуется.

## Блокирует

Пусто. Ничего не подтвердил: ни нарушения контракта, ни смены поведения не нашёл.

## Стоит поправить

1. Тот же дефект, что в S2, остался у двух соседних демо-профилей. Вне рамок брифа (S2 называет только «Аня»), решает ПМ: расширять задачу или заводить следующую.
   «Гость», три места, как у «Аня» (все три строки видны в контексте диффа):
   - tools/player/DemoProfiles.cs:42 `profiles.Add(MakeProfile("Гость", "#F2F3F5", new BodyMeasures(1.76, 0.43, 0.29, 0.61, 0.92, 0.49, 150)));`
   - tools/player/Features/LoginFeature.cs:256 `FillDemoPlayer(1, PlayerSide.Right, profiles.Profiles.FirstOrDefault(p => p.Name == "Гость"));`
   - tools/player/Features/DuoEntryOps.cs:76 `var name = side == 0 ? DanceLab.Player.DemoProfiles.DemoProfileName : "Гость";`
   «Демо», три места:
   - tools/player/DemoProfiles.cs:34 `var demo = MakeProfile("Демо", "#7FD3FF", RitualDemo.StanceMeasures());`
   - tools/player/Startup/StartupLoginShots.cs:35 `window.Profiles.remeasureProfileId = window.profiles.Profiles.First(p => p.Name == "Демо").Id;`
   - tools/player/Startup/StartupLoginShots.cs:99 `var suggested = window.profiles.Profiles.FirstOrDefault(p => p.Name == "Демо");`
   Доказательство: grep -rn --exclude-dir=Regression --exclude-dir=bin --exclude-dir=obj '"Гость"\|"Демо"' по tools/player копии, шесть строк вывода, все приведены. Этот поиск сверх вопросов брифа, но в названной им папке.

## Заметки

1. Разное написание одной ссылки. tools/player/Features/DuoEntryOps.cs:76 `var name = side == 0 ? DanceLab.Player.DemoProfiles.DemoProfileName : "Гость";`, а tools/player/Features/LoginFeature.cs:255 и :299 пишут коротко `DemoProfiles.DemoProfileName`. Оба файла в namespace DanceLab.Player (заголовки ханков диффа). Единственный тип с таким именем: `tools/player/DemoProfiles.cs:16:    internal static class DemoProfiles` (grep "class DemoProfiles" по .cs копии). Полное имя избыточно.
2. В корне копии лежит незакоммиченный commit-msg-1.txt: `git -C C:/work/dancelab-wt/t112sb2 status --short` даёт `?? commit-msg-1.txt`. В коммите его нет (вопрос 4). Попадёт в гит, только если кто-то добавит все файлы разом.
3. Литерал «Аня» остался в проверках, это вне рамки брифа и правильно: Regression (например tools/player/Regression/DuoLoginEntranceRegression.cs:122 `checks.Assert(window.profiles.Current != null && window.profiles.Current.Name == "Аня",`), тесты (tests/DanceLab.View.Tests/StartupProfilesTests.cs:18 `Assert.Contains(profiles.Profiles, p => p.Name == "Аня");`, tests/DanceLab.View.Tests/DuoEntryOpsTests.cs:98, :102). Проверки читают значение независимой строкой и упадут, если константу изменят.
4. XML-док константы повторяет значение текстом: tools/player/DemoProfiles.cs:24 `/// <summary>Имя демо-профиля «Аня», единственное место истины (T112s-b2).</summary>`. При смене значения править и эту строку.

## Ответы по вопросам

1. Одно место истины: подтверждено для кода. Объявление одно: tools/player/DemoProfiles.cs:25 `internal const string DemoProfileName = "Аня";`. Все четыре использования читают его: DemoProfiles.cs:41 (создание, `profiles.Add(MakeProfile(DemoProfileName, "#FFC24A", ...`), LoginFeature.cs:255, :299, DuoEntryOps.cs:76. Других вхождений DemoProfileName в коде копии нет: grep по .cs, .xaml, .json, .ts, .py, .resx, .config, .props (без .git, bin, obj, data) даёт пять строк, объявление и четыре использования.
   grep «Аня» по tools/player (без Regression, bin, obj) даёт 18 строк: объявление и 17 строк комментариев и XML-доков (DemoProfiles.cs:13, :24; PreGameChrome.Header.cs:90, :99, :173; ProfilePlateContent.cs:2; Features/LoginFeature.cs:250, :293; Features/WindowLoginState.cs:13; Features/DuoEntryOps.cs:1, :71, :165; Startup/StartupRecordShots.cs:83, :92; Startup/StartupProfiles.cs:14; Startup/WindowStartupGame.cs:70; Startup/StartupDuoShots.cs:50). Кодовых литералов, подписей на экране и ресурсов нет. Формулировка брифа «только объявление константы» буквально неточна. Отчёт исполнителя перечисляет 16 прежних строк-комментариев (Startup одной маской) и не называет :24, док новой константы. Обоснование «это не имя профиля» в отчёте есть одной фразой (комментарии и XML-док), оно верно.
2. Вид сравнения: подтверждено, не менялся.
   - LoginFeature.cs:255: было `profiles.Profiles.FirstOrDefault(p => p.Name == "Аня")`, стало `p.Name == DemoProfiles.DemoProfileName`.
   - LoginFeature.cs:299: было `if (p.Name == "Аня")`, стало `if (p.Name == DemoProfiles.DemoProfileName)`.
   Порядок операндов и оператор == те же (строковое равенство, регистр учитывается), значение константы то же.
   - DuoEntryOps.cs:76 сравнением не является, заменён литерал в тернарнике. Сравнение ниже не тронуто: DuoEntryOps.cs:80 `if (p.Name == name)`, в диффе файла одна строка.
3. Поведение: подтверждено, меняются только объявление константы и литералы. Три кодовых файла: DemoProfiles.cs (+ XML-док, + константа, + пустая строка, литерал в MakeProfile), DuoEntryOps.cs (1 строка), LoginFeature.cs (2 строки). Единственное сверх этого: отчёт задачи knowledge/status/reports/T112s-b2.md (21 строка). Значение зафиксировано прежними тестами (StartupProfilesTests.cs:18, DuoEntryOpsTests.cs:98-102), новый тест не нужен.
4. Подтверждено. node tools/code_size/code_size.ts 200 из корня копии: `files: 1857; over 200 code lines: 0; 151-200: 247; total code lines: 154140`, код возврата 0. Отслеживаемые файлы копии не изменены относительно коммита (status показывает только commit-msg-1.txt), то есть замер относится к содержимому коммита. git show --name-status bc1087d5: четыре файла (A knowledge/status/reports/T112s-b2.md, M tools/player/DemoProfiles.cs, M tools/player/Features/DuoEntryOps.cs, M tools/player/Features/LoginFeature.cs), commit-msg*.txt нет.

## Не подтверждено

1. Сборка и тесты: не запускал (запрещено брифом, идут параллельно), компиляцию изменения не подтвердил.
2. Покрытие тестами строк LoginFeature.cs:255 и DuoDemoProfiles (:294-305): не проверял, в бюджет не уложился.
3. Причина полного имени в DuoEntryOps.cs:76 (была ли ошибка компиляции с коротким): не подтвердил. По usings файла и единственности типа необходимости в нём нет.
4. Порядок «дифф по одному файлу за вызов» не соблюдён: дифф прочитан одним вызовом вместе со списком файлов, так как этот порядок даёт 7 вызовов (список 1 + три файла + счётчик 1 + две записи отчёта 2) при бюджете 6. Первый вывод переполнился и прочитан из сохранённого файла отдельным вызовом.

Просмотрено: .pm/briefs/audit/review-t112s-b2.md; knowledge/status/reports/T112s-b2.md; tools/player/DemoProfiles.cs (фрагмент диффа); tools/player/Features/DuoEntryOps.cs (дифф, строки 1-16 и 73-92); tools/player/Features/LoginFeature.cs (фрагменты диффа); результаты grep по tools/player, tests, Regression; счётчик строк кода; вызовов инструментов: 6
