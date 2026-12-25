# T111f8sl25: разбор tools/player_trial/PreGameChrome.Profiles.cs на сущности

Задача: разделить PreGameChrome.Profiles.cs на сущности (частный бриф .pm/briefs/split/T111f8sl25.md + общий бриф .pm/briefs/task-split-common.md). Worktree: C:/work/dancelab-wt/sl25-pgprofiles.

## Статус

- 2026-12-25: задача начата, брифы и исходник прочитаны.

## Разбор исходного файла (после T111f8sl21)

Файл: tools/player_trial/PreGameChrome.Profiles.cs, 720 строк кода (locfile.cjs). Это часть
WPF-класса PreGameChrome. Найдено ограничение: PreGameChrome.Navigation.cs (менять нельзя)
напрямую читает поля profilesPage, historyPage, nextUpPage, history, recommendations,
profileState, measuresScreen и зовёт приватные Rebuild*, TurnHistoryPage, TurnNextUpPage,
CountProfilesPages. Поэтому поля остаются в классе, приватные методы остаются обёртками,
новые типы получают элементы и состояние параметрами конструктора и методов.

| Сущность | Обязанность | Члены (строки исходника) | Строк кода | Вынос |
|---|---|---|---|---|
| ProfilesListScreen | построение и листание «Кто играет» | RebuildProfiles 248-303, TurnProfilesPage 305-317, PlayerCardItem 321-325, CountProfilesPages 172-175 | 81 | да, шаг 1 |
| HistoryScreen | экран «История»: ряд карточек попыток, страницы | RebuildHistory 405-440, TurnHistoryPage 442-452 | 47 | да, шаг 2 |
| NextUpScreen | экран «Что потренировать»: рекомендации, совет модели | RebuildNextUp 459-495, TurnNextUpPage 497-507, UpdateNextUpStatusLine 511-525, FindDanceRef 829-840 | 74 | да, шаг 3 |
| MeasuresScreen | экран «Мерки»: таблица мерок | RebuildMeasures 554-600 | 46 | да, шаг 4 |
| Экран «Профиль» с карточкой | сводка игрока, карточка в поле содержания | RebuildProfile 330-360, BuildProfileCard 363-387, ProfileById 389-400 | 68 | следующий шаг (ограничение ниже) |
| MakeRowCard (2 перегруза) | построитель строк-карточек | 528-550 | 24 | остаётся: делегат для HistoryScreen и NextUpScreen |
| Редактор профиля | экран «Изменить», состояние правки, сохранение | OpenProfileEditor 179-190, EditorStep 195-208, OpenProfileEdit/OpenNewProfileFromList/SelectProfileRow 211-243, RebuildProfileEdit 605-641, BuildEditorContent 644-697, SaveEditorFromBand 796-799, PickEditorColour 802-806, CancelEditor 810-820, SaveEditor 845-873, UpdateSaveAvailability 866-873 | ~160 | следующий шаг цепочки |
| Экран «Цвет» | палитра из шести пятен | RebuildProfileColours 701-730, SelectedSpotLabel 732-739 | 35 | следующий шаг |
| Экран «Удалить» | подтверждение удаления | RebuildProfileDelete 742-773, Confirm/CancelProfileDelete 777-793 | 40 | следующий шаг |
| Публичная поверхность | SetProfiles/SetHistory/SetRecommendations/SetAdvice, свойства регрессии, OpenNewProfileScreen, IsProfileScreen, ColorBrush, DanceRefTitle, блок полей T111f8pg | 31-175, 874-959 | ~120 | остаётся всегда |

Ограничение для следующих шагов: поля profileStatusText, profileCard, editingProfileId,
editBack, editBackCloses, editorColorIndex лежат в блоке T111f8pg (не трогать). После выноса
экранов «Профиль», «Цвет», «Удалить» и редактора поле profileCard останется без читателей
внутри класса: CS0414 (предупреждение равно ошибке). Нужен либо новый публичный акцессор,
либо право править блок полей.

## Ход работы

- 2026-12-25: четыре типа созданы (ProfilesListScreen, HistoryScreen, NextUpScreen,
  MeasuresScreen), исходный файл переписан: тела вынесены, на их местах обёртки с прежними
  именами и сигнатурами (Navigation.cs и окно зовут их как прежде), блок T111f8pg не тронут.
- dead_fwd2 по исходному файлу: unused forwarders 0.
- Размеры (строк кода, locfile.cjs): PreGameChrome.Profiles.cs 720 → 586; ProfilesListScreen 122;
  HistoryScreen 91; NextUpScreen 119; MeasuresScreen 81; тесты 152/131/152/100.
- Идёт проверка copy_check.sh (сборка и все тесты).
- Прогон 1: сборка View.Tests упала, CS0103 «Targets» в HistoryScreen.cs и NextUpScreen.cs: 
  Targets объявлен в DanceLab.Core.Flow (partial Targets*.cs), using добавлен в два типа и
  три тестовых файла (в ProfilesListScreen он уже был, там ошибки не было).
- Прогон 2: сборка и предупреждения без ошибок; в View.Tests упал 1 тест из 1988: 
  мой собственный NextUpScreenTests.Turn_OutOfBoundsKeepsPage: в факте ошибся в ожидании
  (из страницы 1 при двух страницах шаг за границу возвращает 1, а не 2); поведение типа
  совпадает с оригиналом (за границей: ничего). Ожидание исправлено, тип не менялся.
- Прогон 3 запущен.
- Прогон 3 (метка T111f8sl25c): сборка 0 Warning(s), 0 Error(s); все четыре тестовых проекта
  зелёные, View.Tests 1988 из 1988. Задача завершена.

## Итог: сделано

Вынесены четыре сущности по порядку файла, код перенесён слово в слово, элементы и состояние
рамки переданы параметрами конструктора и методов (часть WPF-класса PreGameChrome остаётся
одним классом; Navigation.cs, окно, фичи и регрессии зовут прежние имена и сигнатуры):

| Тип (новый файл в tools/player_trial/) | Обязанность | Строк кода | Тесты (фактов) |
|---|---|---|---|
| ProfilesListScreen.cs | «Кто играет»: RebuildProfiles, TurnProfilesPage, PlayerCardItem, CountProfilesPages | 122 | ProfilesListScreenTests.cs, 7 |
| HistoryScreen.cs | «История»: RebuildHistory, TurnHistoryPage | 91 | HistoryScreenTests.cs, 6 |
| NextUpScreen.cs | «Что потренировать»: RebuildNextUp, TurnNextUpPage, UpdateStatusLine, FindDanceRef | 119 | NextUpScreenTests.cs, 7 |
| MeasuresScreen.cs | «Мерки»: RebuildMeasures | 81 | MeasuresScreenTests.cs, 5 |

В исходном файле на месте вынесенных тел остались обёртки с прежними именами и сигнатурами
(CountProfilesPages, RebuildProfiles, TurnProfilesPage, RebuildHistory, TurnHistoryPage,
RebuildNextUp, TurnNextUpPage, UpdateNextUpStatusLine, RebuildMeasures); поля страниц и
состояния остаются в классе, их читают Navigation.cs и свойства регрессии. Блок T111f8pg
не тронут. FindDanceRef перенесён целиком (в классе читателей не оставалось).

Таблица размеров (строк кода, locfile.cjs):

| Файл | До | После |
|---|---|---|
| tools/player_trial/PreGameChrome.Profiles.cs | 720 | 586 |
| tools/player_trial/ProfilesListScreen.cs |: | 122 |
| tools/player_trial/HistoryScreen.cs |: | 91 |
| tools/player_trial/NextUpScreen.cs |: | 119 |
| tools/player_trial/MeasuresScreen.cs |: | 81 |
| tests/DanceLab.View.Tests/ProfilesListScreenTests.cs |: | 152 |
| tests/DanceLab.View.Tests/HistoryScreenTests.cs |: | 131 |
| tests/DanceLab.View.Tests/NextUpScreenTests.cs |: | 152 |
| tests/DanceLab.View.Tests/MeasuresScreenTests.cs |: | 100 |

Число тестов: DanceLab.View.Tests 1963 → 1988 (+25, ровно число новых фактов 7+6+7+5; база
расчётная: на ветке до правок прогон не снимался, после шага sl21 в его отчёте было 1724,
остальные добавили шаги цепочки между sl21 и этой веткой). dead_fwd2: unused forwarders 0.

Прогон copy_check.sh sl25-pgprofiles T111f8sl25c (сборка решения и все тесты):

- `Passed!  - Failed:     0, Passed:  1075, Skipped:     2, Total:  1077, Duration:  3 s - DanceLab.Core.Tests.dll`
- `Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:     93, Duration:  8 s - DanceLab.Capture.Tests.dll`
- `Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:     23, Duration: 378 ms - DanceLab.Voice.Tests.dll`
- `Passed!  - Failed:     0, Passed:  1988, Skipped:     0, Total:  1988, Duration: 40 s - DanceLab.View.Tests.dll`

Сборка: 0 Warning(s), 0 Error(s).

## Неверно или неточно

- Исходный файл остался 586 строк кода, больше 200. Ответ на «необходимо ли?»: остаток это
  редактор профиля (около 160 строк), экран «Профиль» с карточкой (68), «Цвет» (35),
  «Удалить» (40), MakeRowCard (24) и публичная поверхность с обёртками. Их вынос упирается
  в ограничение брифа: состояние редактора и профильных экранов лежит в блоке T111f8pg,
  который трогать нельзя, и после выноса соответствующих тел поля потеряют читателей внутри
  класса (CS0414, предупреждение равно ошибке). Вынос возможен, когда будет решено: право
  править блок или новые публичные акцессоры. До того остаток не сокращается.
- Отступления от дословного переноса, все без изменения поведения:
  - UpdateNextUpStatusLine: проверка экрана осталась в обёртке класса, текст строки строит
    NextUpScreen.UpdateStatusLine (в тип не передавался CurrentScreen);
  - SetBand(false) в перенесённых телах стал setBand(false, Array.Empty<BandItem>()): 
    делегат не может иметь params-массив;
  - у placeCardsRow опущен именованный аргумент paged: (имена параметров делегата недоступны
    в месте вызова);
  - в Turn-методах локальная переменная page из оригинала названа next (в оригинале это была
    перезапись поля profilesPage, в типе параметр page не переприсваивается до зажима);
  - Rebuild/Turn возвращают страницу с поправкой на выход за конец списка, обёртка пишет её
    обратно в поле (Navigation.cs читает поле как прежде).
- Три прогона copy_check: прогон 1 упал на сборке (не добавил using DanceLab.Core.Flow для
  Targets в HistoryScreen.cs и NextUpScreen.cs), прогон 2 упал на одном моём тесте (ошибка в
  ожидании факта Turn_OutOfBoundsKeepsPage, тип не менялся), прогон 3 зелёный.

## Пропущено

- Экран «Профиль» с карточкой, редактор, «Цвет», «Удалить» и MakeRowCard остаются в файле: 
  описаны в таблице разбора выше как сущности следующих шагов цепочки; мешает запрет на правку
  блока T111f8pg (детали в «Неверно или неточно»).

## Итог ведущего (первый контур)

Перенос подтверждён сверкой строк: из 919 непустых строк старого файла не найдено дословно 76, все объяснены заменой доступа к членам класса на параметры и результаты методов: номер страницы экран получает параметром и возвращает выправленным (обёртка записывает его в поле), обращения к полосе, ряду карточек, индикатору страниц и строке состояния идут делегатами, ранние выходы перестроены в возвращаемое значение. Обёртки в исходном файле однострочные (`RebuildProfiles`, `TurnProfilesPage`, `RebuildHistory`, `TurnHistoryPage`, `RebuildNextUp`, `TurnNextUpPage`, `UpdateNextUpStatusLine`, `RebuildMeasures`), поверхность класса прежняя, блок перенесённых полей не тронут. Числа тестов в копии: Core 1075 (2 пропуска), View 1988 (рост ровно на 25), Capture 93, Voice 22 (1 пропуск), отказов 0.

Решение ведущего по остатку (586 строк кода: редактор профиля около 160, экран «Профиль» 68, «Цвет» 35, «Удаление» 40, строка-карточка 24, открытая поверхность): дальнейший вынос упирается в поля перенесённого блока, которые нельзя трогать в задаче разбиения. Следующий шаг этой цепочки идёт по общему брифу видов-частей (`task-view-common.md`): экран становится своим классом вместе со своими полями, вид остаётся тонкими переходниками. Окно игры прогонами с окном проверяется после слияния группы.

Расход: один исполнитель, 59 вызовов, около 4,10 миллиона токенов, 37 минут.
