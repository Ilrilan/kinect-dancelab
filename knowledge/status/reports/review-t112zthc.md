# Ревью t112zthc (коммит bbdf109e), первый контур

Статус: готово

Копия C:/work/dancelab-wt/t112zthc, ветка t112zthc, HEAD bbdf109e, родитель 9fb1ffa3, рабочее дерево чистое (git status --porcelain пусто).

Вердикт: блокирующего нет. Вызовов инструментов: 8. Токены: не подтверждено, счётчика нет.

Блокирует:
1. Пусто.

Стоит поправить:
1. В коммит попал служебный файл commit-msg-1.txt в корне репозитория, это не файл задачи; при слиянии он попадёт в main. Доказательство: git show --stat bbdf109e выводит строку " commit-msg-1.txt                                     |  1 +", в диффе "diff --git a/commit-msg-1.txt b/commit-msg-1.txt" и "new file mode 100644". В родителе таких файлов нет: git ls-tree -r --name-only 9fb1ffa3 | grep -i commit-msg пусто. Игнора нет: git check-ignore -v commit-msg-1.txt даёт exit=1, в .gitignore упоминаний нет. Файл сообщения по брифу задачи лежит в копии; вероятно, его добавил скрипт коммита (сам скрипт не читал), отклонения исполнителя здесь нет. Убрать до слияния (отдельный коммит с удалением) и поправить .pm/commit_copy.sh, чтобы файл сообщения не попадал в индекс.
2. Неточный адрес в отчёте: knowledge/status/reports/T112z-th.md:137 "в ProfileStoreTests.State.cs:52-53 (утверждения)". Фактически чтения на строках 51 и 52 (grep): tests/DanceLab.Core.Tests/ProfileStoreTests.State.cs:51 "Assert.True(Path.IsPathRooted(ProfileStore.DefaultPath));" и :52 "Assert.EndsWith(suffix, ProfileStore.DefaultPath, StringComparison.Ordinal);". Сдвиг на одну строку.

Заметки:
1. T112z-th.md:15 "Тесты Core, читающие DefaultPath, лежат в ProfileStoreDefaultPathTests.cs." неполно: DefaultPath читает и ProfileStoreTests.State.cs:51-52, о чём верно сказано в строке 137 того же отчёта. Формулировка взята из брифа, не ошибка исполнителя.
2. T112z-th.md:122-123 (раздел th-b): "класс сериализован с ProfileStoreTests через [Collection]" было неверно на момент th-b (у ProfileStoreTests атрибута не было), верным стало только в th-c. Историческая формулировка раздела вводит в заблуждение.
3. Вне вопроса 2, для сведения: tests/DanceLab.View.Tests/ViewTestPaths.cs:51 "Environment.SetEnvironmentVariable(ProfileStore.DataRootEnvironmentVariable, DataRoot);" и tests/DanceLab.View.Tests/MainWindowFlowWiringTests.Helpers.cs:93 "Assert.StartsWith(ViewTestPaths.DataRoot, ProfileStore.DefaultPath);". Другой тестовый проект (свой процесс), к этому коммиту отношения не имеет.
4. Концы строк в State.cs унифицированы не до конца: счётчики LF/CR 53/50 до, 54/55 после, то есть один CR без парного LF вне изменённых строк остался, коммитом не тронут. Мелочь.

Ответы на вопросы:
1. Подтверждено. tests/DanceLab.Core.Tests/ProfileStoreTests.State.cs:9 "[Collection("DanceLab.Core.Tests.ProfileStoreTests")]", объявление класса в строке 10 "public partial class ProfileStoreTests". tests/DanceLab.Core.Tests/ProfileStoreDefaultPathTests.cs:13 "[Collection("DanceLab.Core.Tests.ProfileStoreTests")]". Имена совпадают буквально. Из четырёх объявлений partial (ProfileStoreTests.Helpers.cs:8, ProfileStoreTests.SaveLoad.cs:10, ProfileStoreTests.State.cs:10, ProfileStoreTests.LoadInvalid.cs:8) атрибут стоит только на State.cs: grep "Collection" по tests/DanceLab.Core.Tests находит ровно две строки с [Collection (указанные 13 и 9).
2. Подтверждено. grep трёх токенов по tests/DanceLab.Core.Tests (*.cs) даёт только ProfileStoreTests.State.cs:51,52 (чтение ProfileStore.DefaultPath) и ProfileStoreDefaultPathTests.cs:9,20,23,27,34,35,38,42. Расширенный поиск (DefaultPath, DANCELAB, DataRoot, EnvironmentVariable) других файлов не дал. Косвенный путь тоже закрыт: единственное чтение переменной в продукте это закрытый метод ProfileStore.ComputeDataRoot (src/DanceLab.Core/Profiles/ProfileStore.cs:38-40), он зовётся только из закрытого ComputeDefaultPath (:56-58), тот только из свойства DefaultPath (:20-22); упоминаний DataRootEnvironmentVariable в src и tools/player больше нет. Пункт 2 брифа задачи (иной путь) действительно пустой.
3. Подтверждено. git show -w --numstat bbdf109e для State.cs: "1	0"; с --ignore-cr-at-eol --ignore-blank-lines так же "1	0" (обычный numstat: 5 и 4). Единственная содержательная строка это атрибут. Остальные четыре заменённые строки отличаются только концом строки (LF стал CRLF): using static ProfileStoreHelpers (строка 5), пустая (6), public partial class ProfileStoreTests (10), пустая (12); в диффе через cat -A "-using static DanceLab.Core.Tests.ProfileStoreHelpers;$" против "+using static DanceLab.Core.Tests.ProfileStoreHelpers;^M$". Изменение счётчиков LF/CR (+1 строка, +4 перевода) этому ровно соответствует. Утверждения и поведение тестов не менялись.
4. Подтверждено. Строки 12-15: старая "указывает в настоящий data/profiles/profiles.json (src/DanceLab.Core/Profiles/ProfileStore.cs:17-42)." заменена на "вычисляется на чтение (src/DanceLab.Core/Profiles/ProfileStore.cs:17-60, константа DataRootEnvironmentVariable и закрытый расчёт корня из T112z-th-b): без переменной это настоящий data/profiles/profiles.json, непустая DANCELAB_DATA_ROOT переносит корень данных."; строки 94-96: "Продукт, кроме двух добавлений пункта 3 и правок ProfileStore из T112z-th-b (константа DataRootEnvironmentVariable, DefaultPath только для чтения, закрытый расчёт корня с переменной), не менялся; ProfilesFeature, WireProfiles без правок."; строка 125 "## Правка th-c (01.01.2027)" с таблицей состава (строки 130-133). Длинных тире нет: grep по U+2014 и U+2013 даёт 0 и 0. Адрес 17-60 верен (константа :17, свойство :20-23, ComputeDataRoot :38-54, ComputeDefaultPath :56-59, конец класса :60). Единственная неточность в строке 137, см. «Стоит поправить» 2.
5. Частично. Продукт не тронут: в git show --stat bbdf109e три файла, все вне src и tools. Но commit-msg-1.txt в корне не является файлом задачи, см. «Стоит поправить» 1.

Не подтверждено:
- Прогон тестов (1094 прошло) и сборка: не запускал по брифу.
- Лимит 200 строк кода счётчиком code_size: не запускал; по факту State.cs содержит 54 перевода строки (wc -l), то есть заведомо меньше 200.
- Что ProfilesFeature и WireProfiles действительно без правок (T112z-th.md:96): дифф th-b не смотрел, вне этого коммита.
- Расход токенов: счётчика нет.
- Расположение одиночного CR в State.cs: не уточнял (лимит вызовов).

Просмотрено: tests/DanceLab.Core.Tests/ProfileStoreTests.State.cs, knowledge/status/reports/T112z-th.md, commit-msg-1.txt (по диффу), src/DanceLab.Core/Profiles/ProfileStore.cs:14-60, grep по tests/DanceLab.Core.Tests, tests/, src, tools/player. Вызовов: 8.
