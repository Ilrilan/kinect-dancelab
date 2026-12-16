# T95a — модель каталога для игры и таблица показателей

статус: начато

- Бриф прочитан. Область: RecordCatalog.cs, StatsTable.cs, MainWindow.cs (пункты 5-6).
- Поправка ПМ: в регрессии pregame ожидается 81 ASSERT PASS и RESULT: PASS (в брифе было 75).
- План: 1) RecordEntry новые поля (Dancer, Title, Music, Full, ленивый Track, ReleaseTrack) → 2) RecordCatalog (стили UR..CA, сортировка, LoadGame, EnsureStats с таблицей, LoadTrack) → 3) StatsTable.Load → 4) MainWindow (выбор каталога game, поиск музыки) → 5) проверки (build, tests, время старта до/после, regress pregame/ui/media/music).
- Факты: game-catalog.txt 298 строк AIST++ без music=; game-catalog-finedance.txt 203 полных танца с music= и названием; в trial-set.txt дублей (жанр, класс, тип) нет — новая сортировка порядок набора регрессии не меняет. TrackStats — src/DanceLab.Core/Canonical/TrackStats.cs, конструктор с пятью числами публичный.
- Правки готовы: RecordCatalog.cs (пункты 1-2, 4), StatsTable.cs (пункт 3), MainWindow.cs (пункты 5-6: ветка game без --regress читает LoadGame + таблица stats.tsv, pregame-регрессия — по-старому; музыка без видео — FindMusic, иначе токен music= каталога).
- dotnet build DanceLab.sln: 0 ошибок, 0 предупреждений.
- Время старта ДО правок: 13,5789 с (снимок data/preview/pre-game/t95a-before.png).
- dotnet test DanceLab.sln: все прошли — View 56, Core 151, Capture 45, Voice 7 (совпадает с брифом).
- Таблица stats.tsv на месте (298 строк AIST++), fd-строк в ней 0. Время старта ПОСЛЕ: 80,6934 с — не уложился в «не дольше, чем до»: 203 записи FineDance в каталоге игры без строк таблицы досчитываются при старте по эталонам (fd-эталоны по ~4,4 МБ, импорт идёт параллельной задачей, сейчас 94 файла). Поведение ровно по S6 («недостающие считываются при старте»); после пополнения таблицы ведущим время должно вернуться. В отчёт — как проблема.
- Снимки t95a-before.png и t95a-library.png записаны.
- Регрессии: pregame 81 ASSERT PASS + RESULT: PASS; ui 30 PASS; media 13 PASS.
- Правка ПМ (бюджет продлён на 20 минут): запасной путь «недостающие считываются при старте» отменён. EnsureStats(entries, root, table) теперь только раздаёт Stats из таблицы, с диска не читает; RecordEntry.Stats стало ленивым — без строки таблицы эталон записи читается при первом обращении к Stats (LoadTrack считает и Track, и Stats); файла нет или JSON повреждён — Stats null без исключения. Прежние перегрузки EnsureStats без таблицы не менялись (на них набор пробы).
- Правка внесена в RecordCatalog.cs, пересобираю и повторяю все проверки.
- Повторные проверки: dotnet build — 0 ошибок, 0 предупреждений; dotnet test — View 56, Core 151, Capture 45, Voice 7, все прошли; время старта ПОСЛЕ правки: 8,0901 с (до: 13,5789 с) — уложилось; снимок data/preview/pre-game/t95a-library.png перезаписан новым бинарником.
- Регрессии после правки: pregame 81 ASSERT PASS + RESULT: PASS; ui 30 PASS; media 13 PASS; music 8 PASS.
- Смоук: --game-state record fd052 (полный танец, строки в таблице нет) — карточка открылась за 10,53 с суммарно с ленивым чтением эталона 4,4 МБ и снимком t95a-record-fd052.png, без исключений.

## Итог

- Пункт 1 (RecordEntry: Dancer, Title, Music, Full, ленивые Track и Stats, ReleaseTrack) — сделано.
- Пункт 2 (девять стилей UR..CA, сортировка класс basic→advanced→full и номер танцора, LoadGame по game-catalog*.txt, EnsureStats с таблицей) — сделано; по правке ПМ EnsureStats с таблицей с диска не читает, недостающие показатели считаются ленивым свойством Stats при первом обращении.
- Пункт 3 (StatsTable.Load по заголовку, без исключений) — сделано.
- Пункт 4 (LoadTrack одной записи) — сделано.
- Пункт 5 (каталог игры при старте, регрессия pregame по-прежнему на trial-set) — сделано.
- Пункт 6 (музыка без видео: FindMusic, иначе Music записи каталога, когда файл существует) — сделано; путь каталога end-to-end не прогонялся — его регрессия `--regress catalog` по спеке в задаче T96.
- Проверки: build 0/0; тесты 56+151+45+7, все прошли; старт до 13,5789 с, после 8,0901 с; pregame 81 PASS + RESULT: PASS, ui 30, media 13, music 8.
- Таблица data/derived/trial/stats.tsv на месте, 298 строк AIST++, fd-строк 0 — при ленивых Stats это теперь не замедляет старт.
- Изменённые файлы: tools/player_trial/RecordCatalog.cs, tools/player_trial/StatsTable.cs, tools/player_trial/MainWindow.cs (только пункты 5-6).
- Не подтвердил:MusicFromCatalog end-to-end (регрессия каталога — T96); первая попытка с чтением недостающих эталонов при старте дала 80,7 с и была отменена правкой ПМ (см. выше).
