# T95b — библиотека с вкладками класса и ряд исполнений на карточке записи

статус: начато

- Бриф: `C:\Users\ilril\AppData\Local\Temp\pg_longdance\t95b_brief.md`
- Задача T95 спеки `specs/player/trial-catalog.md` (S3, S4, S7), часть 2: интерфейс.
- Файлы: `tools/player_trial/PreGameChrome.cs`, `tools/player_trial/MainWindow.cs`, `tools/player_trial/RecordCatalog.cs` (один новый член `RecordEntry.HasVideo`).
- Бюджет: 50 минут.

## Ход работы

- Прочитал бриф, спеку trial-catalog.md, RecordCatalog.cs целиком, навигацию PreGameChrome.cs (SetRecords/SetGenre/SetRecord/SetLevelFilter/RecordOfType/FilterRecords/RebuildLibrary/MakeRecordCard/RebuildRecord) и раскладку библиотеки.
- Прочитал MainWindow.cs: OpenRecord, StartFromCard, OnVoiceCommand, ApplyStartup (состояния снимков), RunPreGameRegression (голос «связка пять», «быстрее/медленнее»), фикстуры голоса через VoiceFixturePath/manifest.json.
- Сверка с брифом: в RunPreGameRegression шагов, зовущих SetLevelFilter/«Все», не нашлось (SetLevelFilter зовётся только из OnVoiceCommand); переписывать, видимо, нечего — проверю по числу проверок 81 после правок.
- Проверил данные: game-catalog.txt 298 записей (298 без комментариев), рядом game-catalog-finedance.txt (203 полных) и game-catalog-motorica.txt (121 полных) — их исключает фильтр Full; таблица data/derived/trial/stats.tsv есть (299 строк); видео data/aist/video/10M — 3878 файлов, камеры c01…c09, имена с c01 на месте cAll.
- План правок: RecordEntry.HasVideo (один новый член, ленивое кеширование); PreGameChrome — поле класса вместо advancedFilter, classRow на всю ширину над стилями и сеткой, RecordCard+BuildCards+CompareTakes, карточка-связка, ряд «Исполнение» (SetTakes/TakeSelected), освобождение эталонов вне сетки; MainWindow — словарь выбранных исполнений, OpenRecord+SetTakes, ResolveTake, голос SetClass, состояние library-advanced, путь record через OpenRecord.

## Правки

- `tools/player_trial/RecordCatalog.cs`: `RecordEntry.HasVideo` — ленивый член с кешем `hasVideo` (bool?, null = не считался): имя вида gXX_sYY_cAll_…, файл data/aist/video/10M/&lt;имя с cAll→c01…c09&gt;.mp4, корень — Root; чужой формат — ложь без обращения к диску.
- `tools/player_trial/PreGameChrome.cs`:
  - поля: `advancedFilter` → `classAdvanced`+`classFull`; `levelRow` → `classRow`; новые `takes`, `takeCurrent`, `takesRow`; событие `TakeSelected`; приватный класс `RecordCard`;
  - раскладка библиотеки: ряд вкладок класса — общая верхняя строка на всю ширину (GridSpan 2), под ним колонка стилей 220 и сетка;
  - `SetRecords(entries, genreCode, advanced = false)` — по умолчанию «Базовые»; `SetGenre` сохраняет класс, при отсутствии связок — первый класс со связками (базовые → продвинутые → полные);
  - `SetLevelFilter` → `SetClass(bool advanced, bool full = false)`; `FilterRecords` удалён; `RecordOfType` ищет связку на открытой вкладке, возвращает первое исполнение;
  - `BuildCards(genre, advanced, full)` — связки без Full в порядке каталога, `Takes` сортирует `CompareTakes` (видео сначала, номер танцора как число, имя); Full-записи ни на одну вкладку и ни в одну карточку не попадают, вкладка full пока пустая;
  - `RebuildLibrary`: вкладки «Базовые N»/«Продвинутые N» при N>0, выбранная подсвечена, стиль прежних сегментов (`MakeLevelSegment` → `MakeClassTab`), доступны жесту; колонка стилей — только стили со связками класса, порядок прежний; сетка 3 на 2, не больше шести карточек-связок;
  - карточка связки: «Связка N», миниатюра — кадр середины первого исполнения, длительность и звёзды первого исполнения, строка уровня убрана, клик/жест — `RecordOpened` с первым исполнением;
  - память: после перестройки освобождаются `ReleaseTrack` записей вне новой сетки, кроме `currentRecord`;
  - карточка записи: ряд «Исполнение» между верхней полосой и показателями (строка 1 сетки), `SetTakes(IReadOnlyList<RecordEntry>, RecordEntry)` + `RebuildTakesRow`/`TakeTitle`: «Танцор N» без ведущих нулей, «· без видео», без номера — «Исполнение k»; одно исполнение — ряд скрыт; текущее подсвечено, кнопки доступны жесту, клик — `TakeSelected`.
- `tools/player_trial/MainWindow.cs`: словарь `takeSelection` + `TakeKey`/`TakesOf`/`ResolveTake`; `OpenRecord` запоминает выбор и зовёт `SetTakes`; `RecordOpened` → `ResolveTake`, `TakeSelected` → `OpenRecord`; голос: `FilterBasic`/`FilterAdvanced` → `SetClass(false/true)`, случай `FilterAll` удалён; состояния снимков: `library-advanced` в белом списке и ветке библиотеки, путь `record`/`gesture-dwell` идёт через `OpenRecord` (там же `SetTakes`); `StartFromCard` не тронут.
- Сборка `dotnet build DanceLab.sln`: 0 ошибок, 0 предупреждений.
- Тесты `dotnet test DanceLab.sln`: Core 151 пройдено, Capture 45, View 56, Voice 7 — все зелёные, падений нет.
- Прогоняю регрессии по очереди (pregame → ui → media → music), журналы читаются по последнему запуску.

## Прогоны (все из корня репозитория, по одному окну)

- `dotnet build DanceLab.sln` — 0 ошибок, 0 предупреждений.
- `dotnet test DanceLab.sln` — все проходят: DanceLab.Core 151, DanceLab.Capture 45, DanceLab.View 56, DanceLab.Voice 7 (падений 0).
- `--ui game --regress pregame --seq gLO_sBM_cAll_d14_mLO5_ch01 --no-sensor` — 81 ASSERT, 81 PASS, 0 FAIL, `RESULT: PASS` (как до правок, 81; голосовой шаг «связка пять» выполнялся: PASS, cardSeq верный).
- `--no-sensor --regress ui --seq gLO_sBM_cAll_d14_mLO5_ch01` — 30 ASSERT, 0 FAIL, `RESULT: PASS`.
- `--ui game --regress media --seq gLO_sBM_cAll_d14_mLO5_ch01 --no-sensor` — 13 ASSERT, 0 FAIL, `RESULT: PASS`.
- `--ui game --regress music --seq gLO_sFM_cAll_d13_mLO1_ch02 --no-sensor` — 8 ASSERT, 0 FAIL, `RESULT: PASS`.
- Снимки сделаны (не читались, по брифу): `data/preview/pre-game/library.png` (game-state library), `data/preview/pre-game/library-advanced.png` (library-advanced), `data/preview/pre-game/record.png` (record, seq gLO_sFM_cAll_d14_mLO1_ch09).

## Итог

- Сделано по пунктам брифа 1-11: 1 HasVideo; 2 RecordCard+CompareTakes; 3 SetClass вместо SetLevelFilter, SetGenre сохраняет класс с откатом к первому классу со связками, Full нигде не показывается; 4 ряд вкладок «Базовые N»/«Продвинутые N» на всю ширину над стилями и сеткой, при N>0, выбранная подсвечена, доступна жесту; 5 колонка стилей фильтруется по классу; 6 карточка-связка без строки уровня; 7 освобождение эталонов вне сетки; 8 ряд «Исполнение» с SetTakes/TakeSelected; 9 словарь выбранных исполнений и ResolveTake в MainWindow; 10 голос SetClass, «все» ничего не делает; 11 регрессия без потерь проверок, состояние снимка library-advanced добавлено.
- Изменённые файлы: `tools/player_trial/RecordCatalog.cs` (только HasVideo: член + приватное поле кеша), `tools/player_trial/PreGameChrome.cs`, `tools/player_trial/MainWindow.cs`. Файл статуса: `knowledge/status/reports/T95b-library-takes.md`. Чужие файлы рабочего дерева (tools/aist_import/*, StatsTable.cs, каталоги game-catalog-finedance/motorica, импортёры FineDance/Motorica) не тронуты.
- Не подтвердил: в брифе (пункт 11 и строка снимка record) сказано, что у связки «Локинг, продвинутая 1» (gLO_sFM_cAll_d1X_mLO1_…) нет видео только у танцора 13 — по факту на диске (data/aist/video/10M) из трёх исполнений 13/14/15 видео есть только у танцора 15 (c01…c09); у 13 и 14 видео нет. Код отработал правило пункта 1 как написано: на снимке record ожидаемо «Танцор 15», «Танцор 13 · без видео», «Танцор 14 · без видео».
- Не подтвердил: шаг регрессии pregame, зависящий от фильтра «Все», не нашёлся — SetLevelFilter из регрессии не вызывался, «связка пять» и раньше открывала базовую связку; переписывать ничего не пришлось, 81 проверка сохранилась.
- Замечание по объёму: «в RecordCatalog.cs только один новый член» — новый публичный член один (HasVideo), к нему добавлено единственное приватное поле `hasVideo` (bool?) для «считается один раз при первом обращении».

статус: готово
