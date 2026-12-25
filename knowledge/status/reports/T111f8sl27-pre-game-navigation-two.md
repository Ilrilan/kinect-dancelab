# T111f8sl27: PreGameChrome.Navigation.cs: разбор на сущности (часть 2)

Статус: в работе
Исполнитель: implementer (GLM-5.3-Flash)
Начало: 2026-12-25

## План
1. Прочитать брифы: .pm/briefs/task-split-common.md, .pm/briefs/split/T111f8sl27.md
2. Разобрать tools/player_trial/PreGameChrome.Navigation.cs на сущности
3. Отчёт

## Ход работы

## Разбор файла на сущности (после шага T111f8sl4)

Исходник: 327 строк кода (locfile.cjs). Что реально осталось в файле:

| Член (диапазон строк) | Обязанность | Строк кода | Зависимости |
|---|---|---|---|
| MoveTo (32-43) | перенос элемента в новую панель | ~8 | только параметры; зовут части класса SceneSetup (7 мест) |
| HeaderText (44-45) | текст шапки для регрессии | 1 | breadcrumbs |
| ShowLastPage, PageCount (46-65) | последняя страница карточек | ~10 | BuildCards, recordsPage, RebuildRecords |
| Show (66-249) | показ экрана: рамка, сбросы страниц, показ/скрытие панелей, перестройка, статусная строка | ~180 | ~30 приватных членов, 22 Rebuild-метода |
| GoBack (250-256) | «Назад»: тонкий вызов BackRoutes (T111f8sl4) | ~5 | BackRoutes, события класса |
| HasPages, CanTurnForward, CanTurnBackward, TurnPage (257-353) | листание списков | ~85 | 6 полей страниц, 6 Turn-методов, счётчики страниц |
| SetBreadcrumbs (354-404) | шапка: укладка «Нет», голос, «Назад», заголовок | ~45 | noButton, backButton, header, backLayoutHooked, UpdatePlateOffsets |
| ProfileReturnScreen (406-408) | блок T111f8pg, не трогать | 1 | контракт |

Выносимые сущности (4 новых типа, по порядку файла, папка tools/player_trial):

| Тип / файл | Поверхность | Что переносится | Строк кода |
|---|---|---|---|
| ElementMover.cs / ElementMover (internal static) | Move(element, target) | тело MoveTo | ~8 |
| ScreenPanelsVisibility.cs / ScreenPanelsVisibility | Show(screen, sceneSetupStep) | блок показа/скрытия 10 панелей из Show (124-135) | ~30 |
| ScreenRebuilds.cs / ScreenRebuilds | Run(screen); таблица экран-перестройка | switch перестроек из Show (153-223) | ~25 |
| NoButtonPlacement.cs / NoButtonPlacement (internal static) | PlaceOnce(noButton, backButton, header, ref layoutHooked, updatePlateOffsets) | первичная укладка «Нет» из SetBreadcrumbs (362-379) | ~15 |

В исходном файле остаются: Show-оркестратор (рамка, сбросы страниц, remeasure, статусная строка,
спецслучай Login), GoBack-обвязка, листание, ShowLastPage/PageCount, SetBreadcrumbs-обвязка,
HeaderText, ProfileReturnScreen.

## Ход работы

1. Брифы прочитаны, файл прочитан целиком, разбор выше.
2. База тестов View.Tests до правок: 1963 passed (dotnet test, копия sl27-pgnav).
3. Созданы 4 файла сущностей, правится исходный файл, затем тесты.
4. Первая проверка copy_check (метка T111f8sl27): build exit 1. Ошибки: CS0103 CommandKind
   в NoButtonPlacement.cs (не было using DanceLab.Core.Flow) и CS0236 в Navigation.cs
   (инициализатор поля звал методы экземпляра). Исправлено: using добавлен; таблица
   перестроек строится лениво в свойстве ScreenRebuildsTable (Nullable включён в
   Directory.Build.props). Повторная проверка запущена.
4. Повторные проверки: T111f8sl27b (ошибки в тестах: не хватало using DanceLab.Core.Flow
   в двух файлах тестов, xUnit2013 Assert.Equal для размера коллекции), исправлено:
   using добавлен, Assert.Single. Финальная проверка T111f8sl27c зелёная.

## Сделано

4 новых типа (internal, tools/player_trial, пространство PlayerTrial), код перенесён слово
в слово, менялись только using, шапки файлов и обращения к закрытым членам (элементы и
пересчёт отступов - параметрами, таблица перестроек - словарём при создании):

| Тип / файл | Поверхность | Откуда | LOC |
|---|---|---|---|
| ElementMover.cs / ElementMover (static) | Move(element, target) | тело MoveTo | 18 |
| ScreenPanelsVisibility.cs | Show(screen, sceneSetupStep) | блок показа/скрытия 10 панелей из Show | 57 |
| ScreenRebuilds.cs | Run(screen), словарь экран-перестройка | switch перестроек из Show | 21 |
| NoButtonPlacement.cs (static) | PlaceOnce(noButton, backButton, header, ref layoutHooked, updatePlateOffsets) | первичная укладка «Нет» из SetBreadcrumbs | 30 |

В PreGameChrome.Navigation.cs: MoveTo стал пересылкой в ElementMover (зовут части класса
SceneSetup, 7 мест - строка нужна); показ/скрытие панелей - вызов PanelsVisibility.Show;
switch перестроек заменён таблицей ScreenRebuildsTable (ленивое свойство: инициализатор
поля не может звать методы экземпляра); первичная укладка «Нет» - вызов NoButtonPlacement.
Публичная и внутренняя поверхность PreGameChrome прежняя; блок T111f8pg (ProfileReturnScreen)
не тронут. dead_fwd2: unused forwarders 0.

Новые тесты (tests/DanceLab.View.Tests, без окна; WPF-факты на StaRunner):

| Файл | Фактов |
|---|---|
| ElementMoverTests.cs | 4 |
| ScreenPanelsVisibilityTests.cs | 5 |
| ScreenRebuildsTests.cs | 4 |
| NoButtonPlacementTests.cs | 4 |

Число тестов: DanceLab.View.Tests до 1963, после 1980 (рост ровно 17 = 4+5+4+4).
Core.Tests 1075, Capture.Tests 93, Voice.Tests 22 - не менялись (файлы не трогал).

Проверка copy_check.sh sl27-pgnav T111f8sl27c: build exit 0, ошибок 0, все тесты зелёные:
Passed! - Failed: 0, Passed: 1980 ... DanceLab.View.Tests.dll (net48)
Passed! - Failed: 0, Passed: 1075, Skipped: 2 ... DanceLab.Core.Tests.dll (net48)
Passed! - Failed: 0, Passed: 93 ... DanceLab.Capture.Tests.dll (net48)
Passed! - Failed: 0, Passed: 22, Skipped: 1 ... DanceLab.Voice.Tests.dll (net48)

Размеры (locfile.cjs, строки кода):

| Файл | До | После |
|---|---|---|
| tools/player_trial/PreGameChrome.Navigation.cs | 327 | 259 |
| tools/player_trial/ElementMover.cs | новый | 18 |
| tools/player_trial/ScreenPanelsVisibility.cs | новый | 57 |
| tools/player_trial/ScreenRebuilds.cs | новый | 21 |
| tools/player_trial/NoButtonPlacement.cs | новый | 30 |
| tests/DanceLab.View.Tests/ElementMoverTests.cs | новый | 66 |
| tests/DanceLab.View.Tests/ScreenPanelsVisibilityTests.cs | новый | 98 |
| tests/DanceLab.View.Tests/ScreenRebuildsTests.cs | новый | 60 |
| tests/DanceLab.View.Tests/NoButtonPlacementTests.cs | новый | 72 |

Исходник остался 259 > 200. Ответ на вопрос «необходимо ли?»: остаток - оркестрация
состояния класса, не выносится без правки чужих файлов (перечень на следующий шаг):

| Член (остаток) | Строк кода | Почему не выносится сейчас |
|---|---|---|
| Show: рамка, сбросы 6 полей страниц, remeasure, сброс акцессоров, HeadAnswer, статусная строка, спецслучай Login | ~95 | ~30 закрытых полей и методов класса; делегаты шире самой логики |
| HasPages, CanTurnForward, CanTurnBackward, TurnPage | ~84 | 6 полей страниц (объявлены в PreGameChrome.cs), 6 Turn-методов и 3 счётчика страниц из чужих частей; правка чужих файлов запрещена |
| SetBreadcrumbs: видимости «Нет», голоса, «‹ Назад», заголовок | ~30 | обвязка UI-членов и уже вынесенных таблиц; чистой логики внутри больше нет |
| ShowLastPage, PageCount | ~12 | связаны с BuildCards (Styles.cs) и recordsPage; RecordsPageCount читают извне |
| GoBack | ~5 | тонкий вызов BackRoutes (T111f8sl4) |
| HeaderText, ProfileReturnScreen | 2 | публичная поверхность и блок T111f8pg (не трогать) |

## Неверно или неточно

- Первая сборка (T111f8sl27): CS0103 CommandKind (не было using DanceLab.Core.Flow в
  NoButtonPlacement.cs) и CS0236 (инициализатор поля звал методы экземпляра); таблица
  перестроек переведена на ленивое свойство ScreenRebuildsTable.
- Вторая сборка (T111f8sl27b): в тестах не хватало using DanceLab.Core.Flow (CS0103) и
  xUnit2013 требовал Assert.Single вместо Assert.Equal для размера коллекции; исправлено.
- Извлечение первых трёх сущностей ведёт к заметке: сущность Show в предыдущем шаге
  описана как ~115 строк, фактически тело Show сейчас ~180 строк кода - в таблице выше
  использовано фактическое значение.

## Пропущено

- Исходный файл остался 259 строк кода (>200): лимит задачи - 4 новых типа, исчерпан.
  Остаток и причины - в таблице «необходимо ли?» выше; следующий шаг цепочки возможен
  только с правкой объявлений полей в PreGameChrome.cs (чужой файл) - ведущему решать.
- Число тестов Core.Tests до правок в этой копии не мерял отдельно (мерил только
  View.Tests 1963); Core/Capture/Voice файлами не тронуты, их состав не менялся.

## Итог ведущего (первый контур)

Перенос подтверждён сверкой строк: из 390 непустых строк старого файла не найдено дословно 78, все объяснены: переключатель перестроек по экрану стал таблицей «экран, перестройка» (сверено построчно: те же 22 экрана и те же 22 перестройки, экраны без перестройки по-прежнему ничего не делают); блок видимостей десяти панелей перенесён слово в слово, шаг настройки сцены пришёл параметром; перенос элемента, первичная укладка кнопки «Нет» и подписка на её смещение перенесены с обращением через делегат; остальное комментарии. Поверхность `PreGameChrome` не менялась, блок перенесённых полей не тронут, другие существующие файлы не менялись. Числа тестов в копии: Core 1075 (2 пропуска), View 1980 (рост ровно на 17), Capture 93, Voice 22 (1 пропуск), отказов 0.

Замечания ведущего (не блокируют): свойство `PanelsVisibility` строит новый объект при каждом показе экрана, а таблица перестроек строится один раз; при следующем шаге цепочки выровнять (строить один раз в конструкторе). Остаток `PreGameChrome.Navigation.cs` 259 строк кода (тело показа, листание, обвязка хлебных крошек, «Назад»): листание держится на полях страниц, которые лежат в общем файле экранов; это предмет шага «виды по экранам», а не нового выноса.

Расход: один исполнитель, 44 вызова, около 1,47 миллиона токенов, 24 минуты.
