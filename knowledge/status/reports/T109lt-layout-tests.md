# T109lt — безоконная проверка раскладки

## Ход работы

- 21:01 — бриф прочитан, копия `C:\work\dancelab-wt\t109lt` на месте, отчёт создан. Читаю спеку `specs/player/trial-layout-gesture.md` (S141) и код `tools/player_trial`.
- 21:08 — изучено: `PreGameChrome` internal, строит все экраны кодом; `Show(PreGameScreen)` переключает Login/Library/Record/Profile/Tutorial; `GestureRoot` на входе null. Правило целей окна — `CollectGestureTargets` (MainWindow.cs:3914): кнопки доступные, без Tag «no-gesture», элементы с `Gesture.Action`, границы `TransformToAncestor(shell)`. Демо-данные снимков: `DemoProfiles.Build` (в памяти), `DemoHistory.Build`, каталог `RecordCatalog.Load(specs/player/trial-set.txt)` (регрессия pregame, MainWindow.cs:2497); в копии папки data нет — EnsureStats просто не находит эталоны, чтения данных не будет.
- 21:12 — пишу `InternalsVisibleTo.cs`, `StaRunner.cs`, `LayoutFitsTests.cs` в копии. Первая сборка упала (net48 не знает init-свойств в тестовом классе) — заменил на обычные свойства, пересборка 0 предупреждений 0 ошибок.
- Факт первого прогона (пробный тест, удалён): Библиотека 21 цель, Fits=false, зона 0x142; Карточка записи 13 целей, Fits=false, зона 0x137; Профиль 16 целей, Fits=false, зона 330x0; Обучение 3 цели, Fits=false, зона 115x130 (минимум стороны 195 = 0,25 H). Все экраны, кроме входа, сейчас не проходят правило сетки — включая обучение, хотя задача предполагала, что оно проходит (см. «Итог»). Ожидания в тестах зафиксированы по этим числам.
- 21:14 — `LayoutFitsTests`: 5/5 прошли (вход, библиотека, карточка, профиль, обучение). Запускаю полную сборку и тесты решения.
- 21:16 — полная сборка решения: 0 предупреждений, 0 ошибок. Тесты решения: Core.Tests 299 прошло, View.Tests 92 прошло (87 прежних + 5 новых), Capture.Tests 45 прошло, Voice.Tests 6 прошло, 1 пропущен (был пропущен и до задачи), 0 не пройдено.

## Итог

Сделано (только в копии `C:\work\dancelab-wt\t109lt`, git не тронут):

- `tools/player_trial/InternalsVisibleTo.cs` — новый файл, одна строка `[assembly: InternalsVisibleTo("DanceLab.View.Tests")]`.
- `tests/DanceLab.View.Tests/StaRunner.cs` — новый файл: действие в потоке с `ApartmentState.STA`, исключение пробрасывается в тест. Окно не создаётся и не показывается.
- `tests/DanceLab.View.Tests/LayoutFitsTests.cs` — новый файл, 5 тестов. Экран строится без окна: `PreGameChrome.Root` кладётся в корень `Grid` 1320x780, затем `Measure` → `Arrange` → `UpdateLayout`; данные подаются как у состояний снимков: `DemoProfiles.Build` (в памяти, S68), `DemoHistory.Build`, каталог `RecordCatalog.LoadGame(specs/player)` (путь снимков; таблицы показателей из data нет — папки data в копии нет, ничего из неё не читается). Карточка записи: `SetRecord` + `SetTakes` (исполнения связки LO advanced m0 — три) + `Show(Record)` + `SetSpeed(1.0)` + `SetViewCamera("c01", 0, true)`; профиль: `SetProfiles` + `SetHistory` + `Show(Profile)`; обучение: `Show(Tutorial)` + `ShowTutorial(Point, GestureLeader.PoseAt(...), null, ...)`.
- Сбор целей — дубль правила `CollectGestureTargets` окна (видимые и доступные кнопки без `Tag` «no-gesture», элементы с `Gesture.Action`, границы `TransformToAncestor` к корню) с заменой `IsVisible` на проверку `Visibility` вдоль предков до корня (без показанного окна `IsVisible` лжёт). Метод окна не трогался. **Стоит позже вынести правило в общий помощник окна и теста, чтобы они не разошлись.**

Таблица по факту первого прогона (зоны `GestureTargetsMath.Build` при высоте 780, минимум стороны 0,25 H = 195):

| Экран | Целей | Fits | Самая сжатая зона |
|---|---|---|---|
| Вход | 0 (GestureRoot null, жесты выключены) | true (тривиально) | нет зон |
| Библиотека | 21 | false | 0x142 (обрезана целиком) |
| Карточка записи | 13 | false | 0x137 (обрезана целиком) |
| Профиль | 16 | false | 330x0 |
| Обучение | 3 | false | 115x130 |

Тесты зафиксированы по этому факту («не помещается» с числами в сообщении); после разбивки раскладок (T109lb–T109le) другая задача переворачивает ожидания на правило сетки.

Числа проверок:

- Сборка `dotnet build C:/work/dancelab-wt/t109lt/DanceLab.sln -p:NuitrackNet=...`: 0 предупреждений, 0 ошибок.
- Тесты `dotnet test C:/work/dancelab-wt/t109lt/DanceLab.sln -p:NuitrackNet=...`: DanceLab.Core.Tests 299 прошло / 0 не пройдено; DanceLab.View.Tests 92 прошло (5 новых `LayoutFitsTests`) / 0; DanceLab.Capture.Tests 45 прошло / 0; DanceLab.Voice.Tests 6 прошло, 1 пропущен, 0 не пройдено.

Не подтвердил / проблемы:

- **«Отдельный тест: экран обучения проходит Fits» — не подтвердил**: факт первого прогона противный ожиданию задачи — на старой раскладке обучение не помещается: 3 цели (плашка «Обучение» и плашка профиля рядом в шапке), самая сжатая зона 115x130 при минимуме 195. Тест `TutorialScreen_OldLayout_DoesNotFit` фиксирует факт с числами в сообщении; переворот на `Fits=true` останется за задачей разбивки раскладок.
- Рекомендации «Что потренировать» на экране профиля не подавались (`SetRecommendations` наполняется моделью советов в окне, у снимков шаблон): число целей профиля может отличаться от снимка с живыми рекомендациями. Каталог подан без таблицы показателей из `data/derived` (её в копии нет) — подписи карточек без процентов, число кнопок это не меняет.
