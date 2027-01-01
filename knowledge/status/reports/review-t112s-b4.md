# Ревью T112s-b4: словарь голосовых действий вместо switch (O3)

Коммит ce4dd050 в копии C:/work/dancelab-wt/t112sb4, HEAD копии тот же коммит. Первый контур, только чтение, без сборки и запусков.

Вердикт: блокирующего нет. Поведение всех 21 ветки то же, действие без обработчика даёт тот же null. Контракт specs/player/architecture.md:224 (таблица `VoiceAction` → `FlowCommand`, метод `Translate`, одна таблица в одном месте, состояние экранов источнику не передаётся) выполнен; цитата «одна таблица в одном месте» в комментарии tools/player/Input/VoiceInput.cs:25-26 совпадает со спекой. Замечания уровня «стоит поправить»: 2, заметки: 4.

## Блокирует

Ничего.

## Стоит поправить

1. Тест полноты проверяет устройство таблицы, а не поведение. tests/DanceLab.View.Tests/VoiceInputTests.cs:181 `var hasHandler = VoiceInput.Handlers.ContainsKey(action);`, :182 `Assert.Equal(!inDefault.Contains(action), hasHandler);`. VoiceInput.Translate в тесте не вызывается ни разу, хотя имя метода начинается с Translate_ (:176). Тест пройдёт, если Translate перестанет читать таблицу, и сломается при переименовании Handlers при том же поведении. Не блокирует: поведение всех 21 ветки покрыто прежними тестами, которые дифф не менял (VoiceInputTests.cs:127-147 семнадцать записей через Translate, :86-89 Yes, :105-111 No, Back, Start, :163-169 случаи без данных). Вариант через поведение: для каждого значения Enum.GetValues подать в VoiceInput.Translate команду с данными, как в :131 (GenreCode "waltz") и :135 (TypeNumber 3), и проверять HasValue: истина для всех действий, кроме перечисленных исключений.
2. В отчёте исполнителя нет итога прогона тестов. knowledge/status/reports/T112s-b4.md:3 `прогон тестов voice и view запланирован через .pm/copy_test.sh, итог добавлен строкой в чат.`, :17 `(строки COPY TEST RESULT) ожидается, итог будет строкой в чат`. Файл закоммичен в ce4dd050 в таком виде. Дополнить итогами, когда параллельный прогон в копии закончится.

## Заметки

1. Неточные ссылки в отчёте исполнителя (T112s-b4.md:7): `VoiceInput.cs:31-64`, фактически объявление Handlers на VoiceInput.cs:30, записи :33-62, закрытие :63; `VoiceInput.cs:116-124`, фактически Translate :118-123 (комментарий :115-117).
2. Комментарии нового кода объясняют результат через удалённый код: VoiceInput.cs:43, :49, :56 заканчиваются словами `как прежняя default-ветка`. В тесте имя `inDefault` (:178) и суффикс `ExceptListedDefaults` (:176) называют default то, что теперь «действие без записи в таблице».
3. Комментарий метода Translate начинается словами «Таблица обработчиков (T112s-b4)» (VoiceInput.cs:115), хотя таблица описана на :25-29, а метод только берёт запись и зовёт обработчик.
4. В копии остался незакоммиченный файл: `git -C C:/work/dancelab-wt/t112sb4 status --short` даёт `?? commit-msg-1.txt`. В коммите его нет; в следующий коммит попасть не должен.

## Ответы по вопросам

### Вопрос 1

Да, все 21 ветка. Источник: удалённые ветки и добавленные строки диффа `git -C C:/work/dancelab-wt/t112sb4 show --format= ce4dd050` (VoiceInput.cs: +53, -67). Веток с несколькими метками в прежнем switch не было; в таблице 21 запись, по одной на метку.

| Метка | Строка VoiceInput.cs | Команда (вид, цель), источник Voice | Прежняя ветка |
|---|---|---|---|
| Yes | :33 | Confirm, null | та же |
| No | :34 | Cancel, null | та же |
| Back | :35 | Back, null | та же |
| Resume | :36 | Resume, null | та же |
| Restart | :37 | Restart, null | та же |
| Start | :38 | Start, null | та же |
| ToTracks | :39 | ToTracks, null | та же |
| PageNext | :40 | PageNext, null | та же |
| PagePrev | :41 | PagePrev, null | та же |
| Style | :42-44 | Press, RecordGenre(command.GenreCode!), только при непустом GenreCode | та же, when !string.IsNullOrEmpty |
| FilterBasic | :45 | Press, RecordClassBasic | та же |
| FilterAdvanced | :46 | Press, RecordClassAdvanced | та же |
| FilterFull | :47 | Press, RecordClassFull | та же |
| OpenType | :48-50 | Press, RecordOpenType(command.TypeNumber.Value), только при TypeNumber != null | та же, when TypeNumber != null |
| Profile | :51 | Press, ProfileOpen | та же |
| SpeedDown | :52 | Press, SpeedDown | та же |
| SpeedUp | :53 | Press, SpeedUp | та же |
| SpeedNormal | :54 | Press, SpeedNormal | та же |
| ViewAngle | :55-60 | Press, Camera("c" + TypeNumber.Value.ToString("00", InvariantCulture)), только при TypeNumber != null | та же, when TypeNumber != null |
| ViewsTwo | :61 | Press, PauseViewsCount(2) | та же |
| ViewsOne | :62 | Press, PauseViewsCount(1) | та же |

Действие без обработчика: прежде `default: return null;`, теперь VoiceInput.cs:120-122 `return Handlers.TryGetValue(command.Action, out var handler)` / `? handler(command)` / `: null;`. Записи с условием (:43, :49, :56) без данных дают null, как прежде default. Translate(null) и прежде и теперь падает на command.Action, разницы нет.

### Вопрос 2

Да. VoiceInput.cs:30 `internal static readonly IReadOnlyDictionary<VoiceAction, Func<VoiceCommand, FlowCommand?>> Handlers =`, :31 `new Dictionary<VoiceAction, Func<VoiceCommand, FlowCommand?>>`, :63 `};`: таблица строится один раз при инициализации типа. В лямбдах только параметр command и статические члены (CommandKind, Targets, FlowSource, CultureInfo); состояние экземпляра и данные вызова не захватываются, замыканий нет, поэтому лямбды кэшируются компилятором, и на вызов создаётся только FlowCommand, как прежде. Захват полей экземпляра не нужен: Translate был и остался static (:118), обработчики поля экземпляра не используют. `using System.Collections.Generic;` добавлен на :14.

### Вопрос 3

Да, три места: фраза и значение VoiceAction в src/DanceLab.Voice/VoicePhraseTable.cs (перечисление на :10), запись в Handlers (VoiceInput.cs:33-62); комментарий :28-29 это повторяет. `case VoiceAction` вне VoiceInput.cs: 0 вхождений (grep по tools/player, src, tests). Четвёртого места в коде не найдено. Спека architecture.md:224 перечисляет команды прозой, для новой команды правится по правилу SDD, это не код.

### Вопрос 4

Частично. Enum.GetValues есть (:179), исключение VoiceAction.None перечислено явно с комментарием почему (:174, :178); using System (:13) и System.Linq (:16) в файле есть. Но тест проверяет устройство таблицы, а не поведение: замечание 1 раздела «Стоит поправить».

### Вопрос 5

Да. `git -C C:/work/dancelab-wt/t112sb4 show --stat ce4dd050`: три файла (knowledge/status/reports/T112s-b4.md, tests/DanceLab.View.Tests/VoiceInputTests.cs, tools/player/Input/VoiceInput.cs), файлов src/DanceLab.Voice нет, commit-msg*.txt нет. `node tools/code_size/code_size.ts 200` из корня копии: `files: 1857; over 200 code lines: 0; 151-200: 248; total code lines: 154137`. wc -l: VoiceInput.cs 141 строка, VoiceInputTests.cs 215 строк всего, с комментариями и пустыми.

## Не подтверждено

1. Прогон тестов и сборки: не запускал по правилам ревью, в отчёте исполнителя итога нет.
2. Полный состав VoiceAction: окно grep (-A30) показало только первые 10 значений (VoicePhraseTable.cs:13-40: None, Style, FilterBasic, FilterAdvanced, FilterFull, OpenType, Profile, Start, Back, Resume), остальные не видел; число 22 взято из отчёта исполнителя.
3. Род членов Targets.RecordClassBasic, RecordClassAdvanced, RecordClassFull, ProfileOpen, SpeedDown, SpeedUp, SpeedNormal (константа, литерал или вычисляемое свойство): теперь они вычисляются один раз при инициализации типа VoiceInput, а не на каждом вызове. Для констант разницы нет; для вычисляемых значение зафиксируется при первом обращении к VoiceInput. Файл вне диффа, не смотрел. Остальные цели (RecordGenre, RecordOpenType, Camera, PauseViewsCount) остаются внутри лямбд и считаются на вызов.
4. Что остальные файлы с упоминанием VoiceAction (6 регрессий в tools/player/Regression и 10 тестовых, не считая VoiceInputTests.cs) только конструируют VoiceCommand и не держат второй таблицы по действию: подтверждено лишь отсутствие `case VoiceAction`.

Просмотрено: C:/work/dancelab/.pm/briefs/audit/review-t112s-b4.md; C:/work/dancelab-wt/t112sb4/knowledge/status/reports/T112s-b4.md; C:/work/dancelab-wt/t112sb4/tools/player/Input/VoiceInput.cs (целиком); C:/work/dancelab-wt/t112sb4/tests/DanceLab.View.Tests/VoiceInputTests.cs (строки с VoiceAction и вызовами Translate); C:/work/dancelab-wt/t112sb4/specs/player/architecture.md (:216-233); C:/work/dancelab-wt/t112sb4/src/DanceLab.Voice/VoicePhraseTable.cs (:10-40, начало перечисления); дифф ce4dd050, code_size; вызовов инструментов: 8
