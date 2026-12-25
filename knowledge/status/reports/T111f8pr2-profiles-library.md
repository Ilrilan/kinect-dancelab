# T111f8pr2: профили экрана до игры, шаг 2 (библиотека профилей)

Дата: 25.12.2026
Статус: в работе

## План

- Прочитать PreGameChrome.Profiles.cs, образец RecordsLibrary.cs, факты-разведку.
- Вынести группу «библиотека профилей» в ProfilesLibrary.cs, оставить переходники.
- Тесты ProfilesLibraryTests.cs, проверка copy_check в копии pr2-state.

## Таблица членов (заполняется)

## Сделано (черновик до полного прогона)

Новый тип: internal sealed class ProfilesLibrary в tools/player_trial/ProfilesLibrary.cs (198 строк кода).
Способ подачи операций класса: делегаты в конструкторе (16 аргументов: CurrentScreen, Show,
RebuildProfilePlate, RebuildProfiles, RebuildProfile, RebuildProfileEdit, RebuildProfileColours,
RebuildProfileDelete, RebuildHistory, RebuildRecord, RebuildNextUp, SetBreadcrumbs, ProfileById,
ProfilesList, HistoryList, NextUpList). Обоснование: интерфейс-поверхность потребовал бы 16 строк
явных реализаций плюс правку декларации класса (около 20 строк), ленивое свойство с делегатами
занимает 19 строк в классе и соответствует образцам DuoLayoutView и SceneSetupStepTexts.
Образец RecordsLibrary.cs из частного брифа в копии отсутствует (T111f8pgy1 идёт в другом worktree),
использованы SceneSetupStepTexts/SceneSetupMarks из этой ветки и ProfilesListScreen (T111f8sl25).

Таблица членов:
| Член | Где был | Кто читал/писал вне группы | Судьба |
|---|---|---|---|
| SetProfiles | Profiles.cs:39 | IProfilesView: DuoEntryOps, TutorialFeature, ProfilesFeature, Startup, регрессии | уехал; переходник public |
| SetHistory | Profiles.cs:74 | IHistoryView: HistoryFeature, MediaHost | уехал; переходник public |
| SetRecommendations | Profiles.cs:90 | IHistoryView: NextUpAdvisor, регрессии | уехал; переходник public |
| SetAdvice | Profiles.cs:114 | IHistoryView: NextUpAdvisor | уехал; переходник public |
| RecommendVisible | Profiles.cs:125 | IHistoryView, NextUpAdvisor | уехал; переходник public |
| RecommendRowTexts | Profiles.cs:128 | PreGameHistoryTailRegression | уехал; переходник public |
| NextUpRowButtons | Profiles.cs:130 | PreGameDemoHistoryRegression | уехал; переходник public |
| HistoryRowTexts | Profiles.cs:132 | LayoutBandRecordsTests.History, PreGameDemoHistory | уехал; переходник public |
| HistoryPage | Profiles.cs:134 | LayoutBandRecordsTests.History, PreGameDemoHistory | уехал; переходник public |
| HistoryRowButtons | Profiles.cs:136 | PreGameDemoHistoryRegression | уехал; переходник public |
| ProfileCardNames | Profiles.cs:138 | PreGameStylesRecordsRegression | уехал; переходник public |
| MarkedProfileCard | Profiles.cs:140 | PreGameStylesRecordsRegression | уехал; переходник public |
| ProfileStatusText | Profiles.cs:142 | PreGameStylesRecordsRegression | уехал; переходник public |
| ProfileCardButton | Profiles.cs:144 | PreGameStylesRecordsRegression | уехал; переходник public |
| IsProfileScreen (static) | Profiles.cs:160 | Navigation (Show, SetBreadcrumbs), MainWindow.Input | уехал; переходник public static |
| CountProfilesPages | Profiles.cs:179 | IScreenPagingHost (Navigation:207) | уехал; переходник private |
| SelectProfileRow | Profiles.cs:246 | MainWindow.Flow.Profiles:130 | уехал; переходник internal |
| TurnProfilesPage | Profiles.cs:261 | IScreenPagingHost (Navigation:214) | уехал; переходник public |
| TurnHistoryPage | Profiles.cs:351 | IScreenPagingHost (Navigation:216) | уехал; переходник private |
| TurnNextUpPage | Profiles.cs:367 | IScreenPagingHost (Navigation:217) | уехал; переходник private |
| UpdateNextUpStatusLine | Profiles.cs:375 | только аргумент NextUpList в классе | уехал; переходника нет, аргумент переправлен на profilesLibrary.UpdateNextUpStatusLine |
| profileState | поле | Show, CanTurn* (Navigation), Header:91, обёртка RebuildProfiles, ProfileById | уехал (internal); свойство-переходник get |
| selectedProfileId | поле | Show (читает и пишет), OpenProfileEdit, OpenProfileDelete, RebuildProfile, RebuildMeasures | уехал (internal); свойство get+set |
| profilesPage / historyPage / nextUpPage | поля | IScreenPagingHost (читают и пишут), Show (пишет), обёртки (пишут), CanTurn* | уехали (internal); свойства get+set |
| history | поле | IScreenPagingHost.HistoryCount, обёртка RebuildHistory | уехал (internal); свойство get |
| recommendations | поле | IScreenPagingHost.RecommendationsCount, обёртка RebuildNextUp | уехал (internal); свойство get |
| recommendCatalog | поле | обёртка RebuildNextUp | уехал (internal); свойство get |
| profileStatusText | поле | RebuildProfile (читает и пишет) | уехал (internal); свойство get+set |
| ProfilesPerPage, ListRowsPerPage | константы | обёртки Rebuild*, IScreenPagingHost.ListRowsPerPage | уехали (public const); статические свойства в классе |
| profileCardNames, profileCardButtons, markedProfileCard | поля | ленивый конструктор ProfilesList (класс) | уехали (internal); читатели переправлены на profilesLibrary.*, переходников нет |
| historyRowTexts, historyRowButtons | поля | ленивый конструктор HistoryList | уехали (internal); переправлены, переходников нет |
| nextUpRowButtons, recommendRowTexts | поля | ленивый конструктор NextUpList | уехали (internal); переправлены, переходников нет |
| adviceMain, adviceNote | поля | только группа | уехали (private); переходников нет |

Размеры: PreGameChrome.Profiles.cs 483 -> 384 строки кода (больше окна 340-360 из брифа;
200 не достигнуто). Осталось вынести около 184 строк кода: следующая группа по частному брифа: 
построение экрана «Профиль» (RebuildProfile, BuildProfileCard) и содержание редактора
(BuildEditorContent) вместе с MakeRowCard/MakeRowCard(target), около 130 строк, далее
OpenProfileEditor/EditorStep и обёртки.
GetField по полям группы в tests и tools: 0 вхождений (проверено поиском), правок чужих файлов не было.
Мёртвые члены: сканер dead_fwd2 показал один чужой строк (LoginFeature.EnterDuo, был до задачи);
своих строк unused нет, снятых членов нет.

Тесты: tests/DanceLab.View.Tests/ProfilesLibraryTests.cs, 7 фактов (SetProfiles хранит и
перестраивает видимый экран; выбор переживает присылку; отметка карточки пересобирается;
SetHistory/SetRecommendations хранят списки и зажимают страницы; SetAdvice хранит тексты и
ведёт строку состояния; число страниц растёт и листание в границах; IsProfileScreen).
Целевой прогон фактов: Passed 7, Failed 0. Сборка View.Tests чистая (без предупреждений).

## Проверка copy_check
Сборка копии: exit 0, строк error: 0 (без предупреждений).
Строки Passed! (прогон copy_check pr2-state pr2):
- DanceLab.Core.Tests: Passed! - Failed: 0, Passed: 1085, Skipped: 2, Total: 1087
- DanceLab.Capture.Tests: Passed! - Failed: 0, Passed: 93, Skipped: 0, Total: 93
- DanceLab.Voice.Tests: Passed! - Failed: 0, Passed: 22, Skipped: 1, Total: 23
- DanceLab.View.Tests: Passed! - Failed: 0, Passed: 2341, Skipped: 0, Total: 2341
Числа совпали с брифом: Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск).
Рост тестов вида: [Fact] на HEAD 2254, в рабочем дереве 2261, дельта ровно 7 (число новых фактов).

## Итог

Сделано: тип ProfilesLibrary (tools/player_trial/ProfilesLibrary.cs, 199 строк кода), тела
перенесены слово в слово, операции класса поданы делегатами; класс держит ленивый экземпляр,
20 переходников-методов/свойств с прежними именами, типами и доступностью и 11 свойств к полям
группы; списки карточек и строк переправлены на profilesLibrary.* в ленивых конструкторах
экранов; PreGameChrome.Profiles.cs 483 -> 384 строки кода. Тесты ProfilesLibraryTests.cs
(7 фактов). Полная проверка в копии зелёная, сборка без ошибок и предупреждений.

Неверно или неточно:
- ожидание брифа 340-360 строк кода не достигнуто: фактически 384 (переходники и
  свойства к ещё читаемым классом полям heavier, чем предполагалось); до правила 200 строк
  осталось вынести около 184, следующая группа: построение экрана «Профиль»
  (RebuildProfile, BuildProfileCard) и содержание редактора (BuildEditorContent) вместе
  с MakeRowCard/MakeRowCard(target);
- образец RecordsLibrary.cs из частного брифа в копии отсутствует (его задача T111f8pgy1
  идёт в другом worktree), стиль взят из SceneSetupStepTexts/SceneSetupMarks и
  ProfilesListScreen этой же ветки.

Пропущено: нет (второй тип по частному брифу не делался).

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка pr2): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2341 (2334 и 7 новых фактов), отказов 0.
- `ProfilesLibrary.cs` прочитан целиком. Сверка строк (split_norm.cjs): 54 строки старого файла, которых нет в новых, это объявления полей (переехали в тип), вызовы методов класса (стали делегатами) и аргументы ленивых экранов (переправлены на экземпляр). Сверка отступов (pairs_norm.cjs): 0 пар, изменившихся только пробелами.
- Отступления исполнителя приняты: делегаты вместо поверхности-интерфейса (16 аргументов конструктора; интерфейс дал бы больше строк в классе); `UpdateNextUpStatusLine` без переходника в классе (единственный читатель переправлен на экземпляр); образца RecordsLibrary в копии не было (задача шла в другой копии), стиль взят с соседних типов.
- Ожидание брифа 340-360 строк кода ниже факта (384): переходники и свойства к ещё читаемым полям тяжелее оценки ведущего. Остаток снимает следующий шаг (экран «Профиль» и содержание редактора).
- Замечание на будущее: 16 делегатов конструктора говорят, что следующему шагу лучше идти по поверхности-интерфейсу, как у RecordsLibrary.
- Расход: 72 вызова, около 6,71 миллиона токенов. Задача дорогая; транскрипт исполнителя ведущему недоступен, причина по транскрипту не проверена. Предположение ведущего: большой исходный файл (483 строки кода) и много переходников.
