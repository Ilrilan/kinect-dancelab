# T111f8sl4: дробление tools/player_trial/PreGameChrome.Navigation.cs

Дата: 25.12.2026. Исполнитель: implementer (сабагент).
Брифы: `.pm/briefs/task-split-common.md`, `.pm/briefs/split/T111f8sl4.md`.
Копия: `C:/work/dancelab-wt/sl4-navigation` (ветка sl4-navigation).

## Разбор исходного файла

Исходник: 509 строк кода. Члены (диапазоны строк файла с комментариями):

| Член | Строки | Обязанность | Зависимости | Решение |
|---|---|---|---|---|
| MoveTo | 30-41 | перенос элемента в новую панель | только параметры | остаётся (8 строк кода, зовут из SceneSetup-части; кандидат в таблице «на следующий шаг») |
| HeaderText | 42-43 | текст шапки для регрессии | breadcrumbs | остаётся |
| ShowLastPage, PageCount | 44-63 | последняя страница карточек | BuildCards, recordsPage | остаётся (привязан к состоянию карточек) |
| Show | 64-262 | показ экрана: рамка, сбросы страниц, видимость, перестройка | ~30 приватных членов, 22 Rebuild-метода | остаётся (оркестратор; из него вынесен предикат рамки) |
| GoBack | 263-316 | «Назад» по экранам | Show, события, CameraRowBack, CancelEditor | выносится в BackRoutes |
| HasPages, CanTurnForward, CanTurnBackward, TurnPage | 317-413 | листание списков | 6 полей страниц, history, recommendations, 6 Turn-методов | остаётся (широкая поверхность; в таблице «на следующий шаг») |
| SetBreadcrumbs | 414-540 | шапка: «Нет», голос, «Назад», заголовок | noButton, header, голос, breadcrumbs | остаётся как обвязка; чистые таблицы выносятся |
| BackButtonText | 541-587 | подпись «‹ Назад» по уровню | CurrentScreen, ProfileReturnScreen, editBack, editBackCloses | выносится в BackButtonLabels |

Выносимые сущности (4 новых типа, internal static, папка tools/player_trial, пространство PlayerTrial):

| Тип / файл | Поверхность | Что переносится | Строк кода переносится |
|---|---|---|---|
| ScreenTitles.cs / ScreenTitles | For(screen, stubTitle, genreCode, recordTitle) | switch заголовков из SetBreadcrumbs (строки 458-539) | ~78 |
| BackButtonLabels.cs / BackButtonLabels | For(screen, profileReturnScreen, editBack, editBackCloses) | тело BackButtonText (541-587) | ~44 |
| BackRoutes.cs / BackRoutes | Run(screen, show, libraryRequested, cameraRowBack, closeSecondRow, profileClosed, cancelEditor) | тело GoBack (264-316) | ~50 |
| BandFrameScreens.cs / BandFrameScreens | Includes(screen) | перечень экранов рамки из Show (72-86) | ~17 |

В исходном файле остаются: Show (оркестратор, публичная поверхность прежняя), GoBack как
тонкий вызов BackRoutes, SetBreadcrumbs как обвязка вызовов ScreenTitles/BackButtonLabels,
листание, MoveTo, ShowLastPage/PageCount, HeaderText.

## Сделано

Созданы 4 новых типа (internal static, tools/player_trial, пространство PlayerTrial):

- BandFrameScreens (BandFrameScreens.cs, 25): предикат «экран с полосой-рамкой» из Show,
  Includes(screen). Тест BandFrameScreensTests, 4 факта.
- BackButtonLabels (BackButtonLabels.cs, 52): подпись «‹ Назад» по уровню, тело BackButtonText,
  For(screen, profileReturnScreen, editBack, editBackCloses). Тест BackButtonLabelsTests, 6 фактов.
- BackRoutes (BackRoutes.cs, 62): таблица переходов «‹ Назад», тело GoBack,
  Run(screen, show, libraryRequested, cameraRowBack, closeSecondRow, profileClosed, cancelEditor).
  Тест BackRoutesTests, 8 фактов.
- ScreenTitles (ScreenTitles.cs, 63): заголовки «хлебных крошек», switch из SetBreadcrumbs,
  For(screen, stubTitle, genreCode, recordTitle). Тест ScreenTitlesTests, 6 фактов.

В PreGameChrome.Navigation.cs: Show зовёт UseBandFrame(BandFrameScreens.Includes(screen)),
SetBreadcrumbs зовёт BackButtonLabels.For и ScreenTitles.For (название записи карточки даёт
RecordTitle на месте вызова), GoBack стал тонким вызовом BackRoutes.Run, BackButtonText удалена.
Публичная поверхность PreGameChrome прежняя: Show, GoBack, HeaderText, ShowLastPage, HasPages,
CanTurnForward, CanTurnBackward, TurnPage; SetBreadcrumbs и MoveTo остались приватными с теми же
именами, их зовут другие части класса (Profiles, Card, Styles, SceneSetup) без правок.
Код перенесён слово в слово, менялись только обращения к приватным членам (параметры/делегаты).

Тесты: 4 новых файла, 24 факта (6+6+8+4), все чистые, без окна и STA.
Число тестов DanceLab.View.Tests: до 1567, после 1591 (рост ровно на 24 новых факта).
Прочие проекты без изменений: Core.Tests 1050, Capture.Tests 93, Voice.Tests 22.

Проверка copy_check.sh sl4-navigation T111f8sl4b: build exit 0, ошибок 0, все тесты зелёные:
Passed!  - Failed:     0, Passed:  1591, Skipped:     0, Total:  1591 - DanceLab.View.Tests.dll (net48)
Passed!  - Failed:     0, Passed:  1050, Skipped:     2, Total:  1052 - DanceLab.Core.Tests.dll (net48)
Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93 - DanceLab.Capture.Tests.dll (net48)
Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23 - DanceLab.Voice.Tests.dll (net48)

Размеры (счётчик locfile.cjs, строки кода без комментариев и пустых):

| Файл | До | После |
|---|---|---|
| tools/player_trial/PreGameChrome.Navigation.cs | 509 | 326 |
| tools/player_trial/ScreenTitles.cs | новый | 63 |
| tools/player_trial/BackButtonLabels.cs | новый | 52 |
| tools/player_trial/BackRoutes.cs | новый | 62 |
| tools/player_trial/BandFrameScreens.cs | новый | 25 |
| tests/DanceLab.View.Tests/ScreenTitlesTests.cs | новый | 61 |
| tests/DanceLab.View.Tests/BackButtonLabelsTests.cs | новый | 68 |
| tests/DanceLab.View.Tests/BackRoutesTests.cs | новый | 108 |
| tests/DanceLab.View.Tests/BandFrameScreensTests.cs | новый | 50 |

Исходник остался 326 > 200: оставшееся и «необходимо ли?»: в таблице ниже.

Остаток исходного файла на следующий шаг цепочки (сущности, которые не вынесены в этой задаче
из-за лимита 4 типов или широкой поверхности):

| Член (остаток) | Строк кода | Предлагаемый путь | Почему не сейчас |
|---|---|---|---|
| Show, тело: блоки сброса страниц (6 полей), видимость 12 элементов, сброс акцессоров, статусная строка, спецслучай Login | ~115 | PreGameShowSteps (несколько узких статических шагов с параметрами-делегатами) или оставшаяся часть Show как есть | оркестратор из ~30 приватных членов и 22 Rebuild-методов; вынос кусков требует десятков делегатов и не даёт узкой поверхности |
| SetBreadcrumbs, обвязка: «Нет», голос, «Назад», отступы | ~40 | остаётся в классе | обвязка UI-членов, чистой таблицы внутри больше нет |
| HasPages, CanTurnForward, CanTurnBackward, TurnPage | ~84 | PagingState (экземпляр с 6 полями страниц): нужен перенос объявлений полей из PreGameChrome.cs | широкая поверхность: 6 полей, 6 Turn-методов, 3 счётчика страниц, history, recommendations; правка чужого файла запрещена |
| ShowLastPage, PageCount | ~12 | вместе с PagingState | привязаны к BuildCards и recordsPage |
| MoveTo | ~8 | ElementMover (static, тест на StaRunner) | изолирован, но 8 строк кода; перенос окупится вместе с листанием или как пятый тип следующей задачи |
| HeaderText | 1 | остаётся | свойство-обёртка над breadcrumbs |

Ответ на вопрос «необходимо ли?» для остатка 326: Show как единый вход смены экрана и
SetBreadcrumbs как обвязка шапки связаны с приватным состоянием класса и без правки
PreGameChrome.cs (объявления полей) дальше не дробятся с узкой поверхностью; листание
требует переноса шести полей страниц из чужого файла. По правилу брифа это останавливается
здесь и передаётся ведущему.

## Неверно или неточно

Первая проверка (метка T111f8sl4): сборка упала, CS1503 в GoBack: метод group Show не
конвертируется в Action<PreGameScreen>, потому что у Show второй параметр remeasureProfileId
со значением по умолчанию. Исправлено: в вызов BackRoutes.Run передана лямбда
screen => Show(screen), поведение прежнее (GoBack звал Show с одним аргументом). Повторная
проверка запущена (метка T111f8sl4b).

(заполняется)

## Пропущено

- Исходный файл остался 326 строк кода (>200): остаток и таблица на следующий шаг цепочки
  перечислены выше, лимит задачи 4 новых типа исчерпан. Для продолжения дробления Show и
  листания нужна правка объявлений полей в PreGameChrome.cs (чужой файл): ведущему решать.
- Нет: других правок не делал, чужие файлы не трогал, git не трогал.
