# T111f8pr5: вынос сборки шести экранов профилей в тип ProfileScreens (шаг 5)

Дата: 2026-12-25
Копия: C:/work/dancelab-wt/pr5-screens, ветка pr5-screens

## План

- Исходник: tools/player_trial/PreGameChrome.Profiles.cs (241 LOC по брифу, фактическое записать).
- Новый тип: tools/player_trial/ProfileScreens.cs, internal sealed class, конструктор PreGameChrome chrome.
- Шесть ленивых свойств: ProfilesList, HistoryList, NextUpList, Measures, Editor, Delete.
- В классе: ленивое поле profileScreensField + свойство profileScreens + шесть переходников.
- Закрытые члены класса открываются internal точечно с пометкой `// internal: ProfileScreens (T111f8pr5)`.
- Тест: tests/DanceLab.View.Tests/ProfileScreensTests.cs, 2-3 факта о ленивости.

## Ход работы

- Фактическое число строк исходника до правок: 241 LOC (бриф: 241).
- Создан tools/player_trial/ProfileScreens.cs: internal sealed class, конструктор
  ProfileScreens(PreGameChrome chrome) хранит класс в закрытом поле; шесть ленивых
  свойств ProfilesList, HistoryList, NextUpList, Measures, Editor, Delete; шесть
  полей-экземпляров (profilesListScreen, historyScreen, nextUpScreen, measuresScreenBuilder,
  profileEditorView, profileDeleteView) переехали в тип.
- В классе PreGameChrome.Profiles.cs: ленивый profileScreensField + profileScreens,
  шесть переходников с прежними именами, типами, доступностью и док-комментариями.
- Открыто internal (пометка `// internal: ProfileScreens (T111f8pr5)`), все точечными
  заменами одной строки:
  - PreGameChrome.Profiles.cs: ProfileById, MakeRowCard (обе перегрузки),
    BuildEditorContent, ColorBrush (static), bandButtons, bandTitles, measuresScreen,
    editingProfileId, contentRowButtons, contentRowElements, profileCancelButton,
    editorNameField, profilesLibrary;
  - PreGameChrome.cs: contentPanel, editorName, loginDuoCreateMode, contentRowLabel,
    ProfilePalette (static), SetBand, PlaceCardsRow, SetStatusLine, cardsRowElements;
  - PreGameChrome.Card.cs: LayoutHeight;
  - PreGameChrome.Login.cs: sensorRunning.
- События: вызов события вне объявляющего класса невозможен в C# (CS0070) независимо от
  доступности; вызовы остались в классе пятью однострочными internal-методами
  RaiseRecommendSectionShown, RaiseProfileCreated, RaiseProfileEdited, RaiseProfileClosed,
  RaiseProfileDeleted; ProfileScreens зовёт их через chrome. (подробно в секции
  «Неверно или неточно»).
- Уже открытые члены не трогал: Show, SetPageIndicator (public), RecommendSectionShown,
  ProfileCreated, ProfileEdited, ProfileClosed, ProfileDeleted (public события).
- Рефлексия по полям profilesListScreen, historyScreen, nextUpScreen, measuresScreenBuilder,
  profileEditorView, profileDeleteView: поиск GetField не нашёл ни одного вхождения.
- Сканер dead_fwd2: 2 неиспользуемых форвардера, оба чужие, в PreGameChrome.Card.cs
  (MakeStars, FormatDuration, leftover другой задачи); в моих файлах unused нет, мёртвых
  членов после выноса не осталось.
- LOC после правок: PreGameChrome.Profiles.cs 165 (норма не больше 200), ProfileScreens.cs 100,
  ProfileScreensTests.cs 32.
- Тест tests/DanceLab.View.Tests/ProfileScreensTests.cs: 2 факта (повторное обращение к
  экранам списков даёт те же объекты; повторное обращение к «Меркам», редактору и экрану
  удаления даёт те же объекты).
- Самопроверка отступов (pairs_norm, требование wsonly 0):
  - PreGameChrome.Profiles.cs: pairs 116, same 4, wsonly 0, differs 34, unpaired 78;
  - PreGameChrome.cs: pairs 9, same 0, wsonly 0, differs 9, unpaired 0;
  - PreGameChrome.Card.cs: pairs 1, same 0, wsonly 0, differs 1, unpaired 0;
  - PreGameChrome.Login.cs: pairs 1, same 0, wsonly 0, differs 1, unpaired 0.
  (differs здесь содержательные изменения строк: смена доступности, комментарии,
  перенесённые тела; unpaired это добавленные и удалённые строки.)
- Ленивость построения без отражения не наблюдаема: конструкторы экранов только сохраняют
  переданные ссылки, детей в панель содержания не добавляют; факт в тест не включён.
- Предварительная сборка tests/DanceLab.View.Tests (с -p:NuitrackNet): Build succeeded,
  без ошибок и предупреждений.

## Итог

- Полная проверка `bash /c/work/dancelab/.pm/copy_check.sh pr5-screens pr5`:
  build exit 0, `0 Warning(s)`, ошибок 0. Четыре строки Passed!:
  - DanceLab.Core.Tests: Passed 1085, Skipped 2;
  - DanceLab.Capture.Tests: Passed 93, Skipped 0;
  - DanceLab.Voice.Tests: Passed 22, Skipped 1;
  - DanceLab.View.Tests: Passed 2451, Skipped 0.
- Число тестов вида: до 2449 (журнал ведущего st4_test.out), после 2451, разность 2 =
  2 новых факта.
- Члены: что уехало и что стало переходником:
  - ProfileScreens.cs (уехал): ProfilesList, HistoryList, NextUpList, MeasuresTable
    (стал Measures), profileEditor (стал Editor), profileDelete (стал Delete) вместе с
    шестью полями экземпляров; тела слово в слово, обращения к членам класса через
    `chrome.`;
  - PreGameChrome.Profiles.cs (переходник, по одной строке, прежние имя, тип,
    доступность, док-комментарий): ProfilesList => profileScreens.ProfilesList,
    HistoryList => profileScreens.HistoryList, NextUpList => profileScreens.NextUpList,
    MeasuresTable => profileScreens.Measures, profileEditor => profileScreens.Editor,
    profileDelete => profileScreens.Delete; плюс ленивый profileScreens.
- Результат задачи: подтверждено.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка pr5): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2451 (2449 и 2 новых факта), отказов 0.
- Прочитаны целиком `ProfileScreens.cs` и `ProfileScreensTests.cs`, дифф части профилей сверен по парам строк: шесть ленивых свойств перенесены слово в слово (аргументы конструкторов экранов в прежнем порядке, обращения через `chrome.`); в классе ленивый экземпляр и шесть переходников с прежними именами.
- Сверка отступов (pairs_norm.cjs) по четырём изменённым частям: 0 пар, изменившихся только пробелами; в `PreGameChrome.cs`, `PreGameChrome.Card.cs` и `PreGameChrome.Login.cs` правки только сменой модификатора в 11 строках.
- Отступление исполнителя принято: вызвать событие может только объявляющий класс (ошибка компилятора независимо от доступности), поэтому пять вызовов событий остались в классе однострочными внутренними методами `RaiseRecommendSectionShown`, `RaiseProfileCreated`, `RaiseProfileEdited`, `RaiseProfileClosed`, `RaiseProfileDeleted`; тип зовёт их через `chrome.`. Мой бриф это предвидел неверно. Поведение прежнее.
- Третий факт о ленивости не написан: построение экранов не наблюдаемо без отражения (конструкторы экранов только сохраняют ссылки). Два факта о единственности экземпляров написаны.
- Размеры в норме: часть профилей 241 -> 165, `ProfileScreens.cs` 100, тест 32 строки кода. Ожидание 155-170: факт 165, в коридоре.
- Замечание для следующей задачи главного файла: таблицу `ProfilePalette` тип читает как статический член класса; при переносе таблицы в отдельный тип этого читателя нужно перевести.
- Расход: один исполнитель, 80 вызовов (верх бюджета), около 1,82 миллиона токенов.
