# T111f8pgy1: библиотека записей из PreGameChrome.Styles.cs в RecordsLibrary

Дата: 25.12.2026
Статус: в работе

## Таблица членов (заполняется по ходу)

| Член или поле | Где объявлен | Кто читает/пишет вне группы | Уехал в тип / переходник | Переходник (имя, тип, доступность) |
| --- | --- | --- | --- | --- |

## Решение по поверхности

Группа пишет `recordsPage`, который остаётся в классе (страницы), читает `CurrentScreen` и зовёт
`RebuildRecords`, `SetBreadcrumbs`, `Show`: пять операций окна. Выбрана маленькая
поверхность-интерфейс `IRecordsLibraryHost` (объявлена в RecordsLibrary.cs), которую PreGameChrome
реализует явно (образец ILoginRitualCount, T111f8lf1): конструктор типа принимает окно одним
аргументом, а список из пяти безымянных делегатов был бы в классе не короче и хуже читается.
Отступление по BuildCards: карточка RecordCard приватно вложена в PreGameChrome.cs (строка 361,
файл править запрещён брифом), поэтому BuildCards осталась телом в классе, а SetGenre получает её
счётчик делегатом `Func<string, bool, bool, int>` (второй аргумент конструктора, проводка в классе
`(genre, advanced, full) => BuildCards(genre, advanced, full).Count`).

Статические помощники: `CompareTakes`: internal static в PreGameChrome (прецедент внешнего зова
Features/RecordCardTakes.cs:44), тип зовёт `PreGameChrome.CompareTakes` напрямую; `FormatDuration`
и `MakeStars`: private static обёртки в PreGameChrome.Card.cs, тип зовёт лежащие под ними
`RecordCardStars.FormatDuration` и `RecordCardStars.MakeStars(stars)` (internal static; обёртки
однострочные passthrough, поведение идентично).

Отражение по полям: `GetField("records" | "genreCode" | "classAdvanced" | "classFull" |
"recordCards" | "recordsCard")` в tests и tools: 0 вхождений, правок поиска по полю не нужно.

## Таблица членов

| Член или поле | Где объявлен | Кто читает/пишет вне группы | Уехал в тип / переходник | Переходник (имя, тип, доступность) |
| --- | --- | --- | --- | --- |
| recordCards (поле-строитель) | Styles.cs:37 | вне группы нет; читает оставшаяся BuildCards | уехал (инициализатор PreGameChrome.CompareTakes) | свойство `private RecordCardsBuilder recordCards => recordsLibrary.RecordCards` |
| recordsCard (поле-строитель) | Styles.cs:41 | MakeRecordsCard (Styles.cs:253, остаётся) | уехал (инициализатор на RecordCardStars.*) | свойство `private RecordsCardFactory recordsCard => recordsLibrary.RecordsCard` |
| CurrentGenre | Styles.cs:44 | Regression: CatalogBrowseRegression.cs:59, PreGameVoiceOpenCardRegression.cs:43, PreGameStyleGesturesRegression.cs:155,158 | уехал | свойство-переходник `public string CurrentGenre => genreCode` (тело прежнее, genreCode стал переходником) |
| SetRecords | Styles.cs:65 | MainWindow.Startup.cs:79; тесты View.Tests (зовут фасад chrome.SetRecords) | уехал | метод-переходник `public void SetRecords(List<RecordEntry>, string, bool = false)` |
| SetGenre | Styles.cs:81 | MainWindow.Input.cs:749; MainWindow.Flow.Record.cs:57,135 (интерфейс узла) | уехал | метод-переходник `public void SetGenre(string)` |
| SetClass | Styles.cs:116 | MainWindow.Input.cs:752,755,758; MainWindow.Flow.Record.cs:58,136-138; MainWindow.Startup.cs:394,400; тесты View.Tests | уехал | метод-переходник `public void SetClass(bool, bool = false)` |
| RecordOfType | Styles.cs:159 | MainWindow.Input.cs:761; Regression/PreGameStylesRecordsRegression.cs:165 | уехал | метод-переходник `public RecordEntry? RecordOfType(int)` |
| BuildCards | Styles.cs:259 | PreGameChrome.Navigation.cs:95; SetGenre, RebuildRecords | остался телом в классе (RecordCard приватно вложен в PreGameChrome.cs:361) | нет, метод прежний |
| records (поле) | Styles.cs:281 | RebuildRecords (Styles.cs:241, остаётся) | уехал | свойство `private List<RecordEntry> records => recordsLibrary.Records` |
| genreCode (поле) | Styles.cs:283 | Navigation.cs:95,341; RebuildStyles, RebuildRecords (остаются) | уехал | свойство `private string genreCode => recordsLibrary.GenreCode` |
| classAdvanced (поле) | Styles.cs:286 | Navigation.cs:95; RebuildRecords (остаётся) | уехал | свойство `private bool classAdvanced => recordsLibrary.ClassAdvanced` |
| classFull (поле) | Styles.cs:289 | Navigation.cs:95; RebuildRecords (остаётся) | уехал | свойство `private bool classFull => recordsLibrary.ClassFull` |
| recordsPage (поле) | Styles.cs:299 | Navigation.cs:85,133,244,268; TurnRecordsPage, RebuildRecords | остался в классе | тип пишет через `IRecordsLibraryHost.RecordsPage { set; }` |

Сеттеры на переходники полей не нужны: вне группы поля только читают.

## Ход работы

- 25.12.2026: задача начата, отчёт создан.
- 25.12.2026: разведка (внешние зовущие, отражение, доступность типов) собрана; решение по
  поверхности записано; BuildCards остаётся в классе (см. «Решение по поверхности»).
- 25.12.2026: далее: RecordsLibrary.cs, правки PreGameChrome.Styles.cs, тесты, проверка.
- 25.12.2026: первый прогон copy_check упал на чужом проекте DanceLab.Capture.Nuitrack (сборка
  nuitrack.net.dll лежит в data/third_party, в копию работы не попадает; скрипт передаёт путь
  свойством NuitrackNet из основной папки), затем два моих компиляционных исправления:
  using DanceLab.Core.Flow (PreGameScreen живёт там, не в PlayerTrial) и явное указание
  интерфейса в списке базовых части Styles.cs (по образцу PreGameChrome.Profiles.cs:33).

## Результат

- Строки кода: PreGameChrome.Styles.cs до 213, после 164 (коридор брифа 160-180);
  новый tools/player_trial/RecordsLibrary.cs: 96 (лимит 200 соблюдён).
- Тесты: tests/DanceLab.View.Tests/RecordsLibraryTests.cs, 7 фактов (xunit, без окна,
  заглушка IRecordsLibraryHost): SetRecords запоминает записи и жанр; SetGenre сохраняет
  базовый класс и ведёт Show(Записи); SetGenre fallback на продвинутые; SetGenre fallback
  на полные; SetClass переключает класс, обнуляет страницу и перестраивает только на
  «Записях»; RecordOfType находит первую запись связки и null для чужого номера;
  RecordOfType следует открытой вкладке класса. Факт «BuildCards группирует карточки»
  заменён таб-чувствительностью RecordOfType: сама BuildCards осталась в классе
  (см. «Решение по поверхности»), группировку групп покрывают существующие
  RecordCardsBuilderTests.
- Числа тестов: View.Tests 2286 → 2293 (ровно +7 новых фактов); Core 1085 (2 пропуска),
  Capture 93, Voice 22 (1 пропуск): как ожидалось, без изменений.
- Прогон bash /c/work/dancelab/.pm/copy_check.sh pgy1-library pgy1: строки Passed! всех
  четырёх проектов (Voice 22/1, Core 1085/2, Capture 93, View 2293), build exit 0,
  warning 0.

## Сделано

- Новый тип `internal sealed class RecordsLibrary` в tools/player_trial/RecordsLibrary.cs:
  SetRecords, SetGenre, SetClass, RecordOfType, CurrentGenre перенесены с телами слово в
  слово и док-комментариями; поля records, genreCode, classAdvanced, classFull и строители
  recordCards, recordsCard стали полями типа. Операции окна (CurrentScreen, запись
  recordsPage, RebuildRecords, SetBreadcrumbs, Show) идут через маленькую
  поверхность-интерфейс IRecordsLibraryHost, которую PreGameChrome реализует явно
  (обоснование выбора в разделе «Решение по поверхности»); счётчик BuildCards приходит
  делегатом Func<string, bool, bool, int>.
- PreGameChrome.Styles.cs: ленивое свойство `private RecordsLibrary recordsLibrary =>
  recordsLibraryField ??= new RecordsLibrary(this, ...)` на месте прежних полей группы;
  переходники с прежними именами, сигнатурами и доступностью: SetRecords, SetGenre,
  SetClass, RecordOfType, CurrentGenre (методы и свойство), recordCards, recordsCard,
  records, genreCode, classAdvanced, classFull (свойства с get; сеттеры не нужны, вне
  группы поля только читают). Зовущие не менялись: MainWindow.Startup.cs,
  MainWindow.Input.cs, MainWindow.Flow.Record.cs, PreGameChrome.Navigation.cs, Regression,
  тесты View.Tests.
- Таблица членов выше. Мёртвых членов самого класса после выноса не осталось (переходники
  имеют читателей); dead_fwd2 назвал две строки PreGameChrome.Card.cs (MakeStars:324,
  FormatDuration:326) и три чужие строки (LoginFeature.cs:123, MainWindow.Duo.cs:71,74).

## Неверно или неточно

- BuildCards из группы выноса не переехала: возвращаемая карточка RecordCard приватно
  вложена в PreGameChrome.cs:361, файл править запрещён брифом. Тело осталось в классе
  без изменений; SetGenre получает её счётчик делегатом, что меняет четыре строки тела
  `BuildCards(...).Count` на `buildCardsCount(...)` (это не строго «слово в слово»).
- Обёртки MakeStars и FormatDuration (PreGameChrome.Card.cs:324,326) остались без
  читателей после выноса их вызова в тип; снимать их нельзя, Card.cs правит другая
  задача. Проверено поиском: читателей нет ни в tools, ни в tests (тесты зовут
  RecordCardStars напрямую).
- Инициализатор recordsCard в типе зовёт RecordCardStars.FormatDuration и
  RecordCardStars.MakeStars(stars) вместо private-обёрток класса: поведение идентично
  (обёртки однострочные passthrough, размер звёзд по умолчанию тот же), но текст
  инициализатора отличается от прежнего.
- recordCards получил переходник-свойство (его читает оставшаяся BuildCards), хотя сам
  член группы уехал.

## Пропущено

- нет: второй тип (экран записей RebuildRecords по разведке) не требовался, часть стала
  164 строк кода, лимит 200 соблюдён.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка pgy1): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2293 (2286 и 7 новых фактов), отказов 0.
- `RecordsLibrary.cs` прочитан целиком: пять методов перенесены, обращения к операциям класса идут через поверхность `IRecordsLibraryHost` (класс реализует её явно); состояние группы стало полями типа, читатели класса идут через свойства-переходники.
- Отступления исполнителя приняты: `BuildCards` осталась в классе (её карточка `RecordCard` вложена в главный файл, который правит другая задача), поэтому четыре строки `SetGenre` зовут счётчик карточек делегатом вместо `BuildCards(...).Count` (построение карточек чистое, повторный вызов ничего не меняет); инициализатор оформления карточки зовёт статические помощники напрямую вместо двух закрытых обёрток класса.
- Замечание ведущего: обёртки `MakeStars` и `FormatDuration` в `PreGameChrome.Card.cs` остались без читателей; снимаются следующей правкой этой части (сейчас её правит задача T111f8pgc1).
- Размеры: `PreGameChrome.Styles.cs` 213 → 164 (минус 49), `RecordsLibrary.cs` 96. Часть в норме.
- Расход: 41 вызов, около 2,19 миллиона токенов (один полный прогон, зелёный).
