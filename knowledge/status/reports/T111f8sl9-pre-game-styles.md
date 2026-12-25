# T111f8sl9: разбор tools/player_trial/PreGameChrome.Styles.cs

Дата: 25.12.2026
Исполнитель: implementer (GLM-5.3-Flash)
Статус: в работе

## Разбор исходного файла

Исходник: `tools/player_trial/PreGameChrome.Styles.cs`, 301 строк кода. Partial-класс
`PreGameChrome` (группа «Styles»): свойства регрессии, переключение записей/стиля/вкладки,
перелистывание страниц, два построителя экранов, карточка, группировка записей.
Ограничение частного брифа: публичные и внутренние имена и сигнатуры не менять.

Существенная находка: вложенный `RecordCard` объявлен `private sealed class` в `PreGameChrome.cs`
(строка 890), поэтому новые типы не могут иметь его в сигнатурах; править `PreGameChrome.cs`
бриф запрещает. Решение: группировка строит свои группы (`RecordCardsBuilder.Group`), а
`BuildCards` в partial-классе переводит группы в `RecordCard` (9 строк адаптера); `MakeRecordsCard`
в фабрике получает первую запись связки `RecordEntry` вместо карточки.

### Сущности

| Что | Обязанность | Члены (строки исходника) | Строк кода | Зависимости | Новый файл / тип |
|---|---|---|---|---|---|
| Группировка записей | связки по номеру типа, полные по танцам, сортировка Takes, поиск по номеру типа | BuildCards (333-388), RecordOfType (144-158) | 66 | records, CompareTakes (Card.cs), RecordEntry | RecordCardsBuilder.cs / RecordCardsBuilder (+ вложенный Group) |
| Карточка записи | оформление карточки: название, длительность, сложность, подсветка, команда Record.Open | MakeRecordsCard (276-326) | 46 | GameStyle, FlowDecl, Targets, CommandKind, DifficultyScale, FormatDuration и MakeStars (Card.cs) | RecordsCardFactory.cs / RecordsCardFactory |
| Вкладки класса | полоса «Базовые/Продвинутые/Полные N» | блок RebuildRecords (216-238) | 15 | BandItem, Targets, CommandKind | RecordTabsBuilder.cs / RecordTabsBuilder |
| Сетка стилей | число страниц и элементы страницы «Стиль» | CountStylesPages (113-117), блок RebuildStyles (179-201) | 24 | RecordCatalog, BandItem, Targets, CommandKind | StylesGridModel.cs / StylesGridModel (+ вложенный PageItems) |
| Остаётся в исходнике | свойства регрессии (30-49), SetRecords/SetGenre/SetClass (52-112), перелистывание (118-143), StylesPage/StylesPageCount (159-162), каркасы RebuildStyles/RebuildRecords, адаптеры-обёртки | | ~165 | состояние и экраны класса | PreGameChrome.Styles.cs |

Перелистывание (TurnRecordsPage, TurnStylesPage) и переключение (SetRecords, SetGenre, SetClass)
не выносятся: это публичная/внутренняя поверхность класса, связанная с состоянием (recordsPage,
stylesPage) и экранами (RebuildRecords, RebuildStyles, Show, SetBreadcrumbs): вынос потребовал бы
правок других файлов.

Вложенные `Group` и `PageItems` живут в файлах своих типов (узкий интерфейс, пункт брифа);
топ-уровня новых типов четыре.

## Ход работы

- 25.12.2026: разбор, таблица сущностей; пишу четыре типа и обёртки в Styles.cs, затем тесты.
- 25.12.2026: восемь файлов записаны (4 типа + 4 теста), Styles.cs переписан. Размеры ниже.

### Размеры, строк кода (счётчик locfile.cjs)

| Файл | До | После |
|---|---|---|
| tools/player_trial/PreGameChrome.Styles.cs | 301 | 200 |
| tools/player_trial/RecordCardsBuilder.cs | новый | 82 |
| tools/player_trial/RecordsCardFactory.cs | новый | 62 |
| tools/player_trial/RecordTabsBuilder.cs | новый | 26 |
| tools/player_trial/StylesGridModel.cs | новый | 45 |
| tests/DanceLab.View.Tests/RecordCardsBuilderTests.cs | новый | 113 |
| tests/DanceLab.View.Tests/RecordsCardFactoryTests.cs | новый | 106 |
| tests/DanceLab.View.Tests/RecordTabsBuilderTests.cs | новый | 56 |
| tests/DanceLab.View.Tests/StylesGridModelTests.cs | новый | 54 |

Styles.cs у верхней границы (200), выше идеала 80-180: осталось состояние и переключение
(SetRecords/SetGenre/SetClass), перелистывание, свойства регрессии и каркас RebuildRecords.
Дальше дробить нечем без пятого типа (мера: не больше четырёх) или правки чужих файлов;
кандидаты для следующего шага: каркас RebuildRecords (карточки страницы + освобождение
эталонов, ~35 строк) и логика отката класса в SetGenre (~20 строк).

### Новые тесты

| Файл | Фактов |
|---|---|
| RecordCardsBuilderTests.cs | 7 |
| RecordsCardFactoryTests.cs | 6 (через StaRunner, без окна) |
| RecordTabsBuilderTests.cs | 5 |
| StylesGridModelTests.cs | 6 |
| всего | 24 |

### Проверка copy_check.sh (копия sl9-styles, метка sl9styles)

Прогон 1: сборка упала, 4 ошибки xUnit2013 в RecordCardsBuilderTests.cs (Assert.Equal с 1
вместо Assert.Single). Исправлено.
Прогон 2: сборка чистая, 1 падение моего теста StylesGridModelTests (неверное ожидание среза
страницы 1: она начинается с «LA-стиль», а не с «Локинг»). Код продукта верен, исправлено
ожидание.
Прогон 3: то же место, второй сдвиг на единицу (выбранная «MH» на позиции 3, не 2). Исправлено.
Прогон 4: всё зелёное.

Строки `Passed!` последнего прогона:

```
Passed!  - Failed:     0, Passed:  1053, Skipped:     2, Total:  1055 - DanceLab.Core.Tests.dll
Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93 - DanceLab.Capture.Tests.dll
Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23 - DanceLab.Voice.Tests.dll
Passed!  - Failed:     0, Passed:  1643, Skipped:     0, Total: 1643 - DanceLab.View.Tests.dll
build exit 0 (ошибок: 0), test exit 0
```

Число тестов DanceLab.View.Tests: до 1619, после 1643 (выросло ровно на 24 новых факта).

## Сделано

- Вынесены четыре типа (все в `tools/player_trial/`, namespace PlayerTrial):
  `RecordCardsBuilder` (группировка записей в связки/полные, сортировка, поиск по номеру типа,
  82), `RecordsCardFactory` (карточка записи, 62), `RecordTabsBuilder` (вкладки класса, 26),
  `StylesGridModel` (страница «Стиль»: число страниц и элементы страницы, 45). Вложенные
  `Group` и `PageItems` живут в файлах своих типов; топ-уровня новых типов ровно четыре.
- `PreGameChrome.Styles.cs`: 301 → 200 строк кода. Публичная и внутренняя поверхность не
  менялась (свойства регрессии, SetRecords/SetGenre/SetClass, перелистывание, RebuildStyles,
  RebuildRecords, BuildCards, MakeRecordsCard, RecordOfType, CountStylesPages остались членами
  partial-класса, тела делегируют новым типам). Другие файлы не правились.
- Новые тесты в `tests/DanceLab.View.Tests/`: 24 факта в четырёх файлах (таблица выше).
- Проверка `copy_check.sh` зелёная полностью (логи `.pm/out/sl9styles_*.out`).

## Неверно или неточно

- Не вышло строгое «слово в слово» в двух местах: названия кнопок стилей попадают в
  `styleButtonTitles` через `AddRange` результата `StylesGridModel.Items` (вместо поштучного
  Add в цикле), вкладки получают числа карточек параметрами вместо списков. Поведение то же,
  проверено тестами и регрессией проекта.
- `BuildCards` вынесен с адаптером: вложенный `RecordCard` объявлен `private` в
  `PreGameChrome.cs` (строка 890), править чужой файл бриф запрещает. Группировка возвращает
  свои группы `Group`, обёртка `BuildCards` переводит их в `RecordCard` (9 строк, плюс
  `AddRange` вместо поштучного добавления). Более чистый путь для следующего шага: сделать
  `RecordCard` internal (правка одного слова в PreGameChrome.cs) или вынести в свой файл.
- Styles.cs остался ровно на верхней границе 200 (идеал 80-180): остаток это состояние экрана
  и публичная поверхность, дробить дальше можно только пятым типом (мера: максимум четыре).

## Пропущено

- Нет. Кандидаты для следующего шага цепочки (без правки чужих файлов не сделать):
  каркас `RebuildRecords` (срез страницы карточек + освобождение эталонов, ~35 строк) и
  логика отката класса в `SetGenre` (~20 строк); при разрешении правки `PreGameChrome.cs`: 
  перенос `RecordCard` из partial-класса, после чего адаптер в `BuildCards` исчезает.



