# T111f8sl3: tools/player_trial/Features/RecordCardFeature.cs

Дата: 25.12.2026
Статус: в работе

## Разбор исходного файла

Исходник: tools/player_trial/Features/RecordCardFeature.cs, 527 строк кода (счётчик locfile.cjs).
Шесть интерфейсов-поверхностей (IRecordCardView, IRecordCardGameView, IRecordCardActions,
IRecordCardHost, IRecordCardClock, IRecordCardDuoRun) и класс RecordCardFeature.

| Сущность | Обязанность | Члены исходника | Строк кода | Зависимости | Новый файл и тип |
|---|---|---|---|---|---|
| ряд исполнений | фильтр исполнений той же связки и запоминание выбора | takeSelection (296), TakesOf (332-345), TakeKey (347-351), ResolveTake (354-363) | 25 | catalog окна, PreGameChrome.CompareTakes | Features/RecordCardTakes.cs, RecordCardTakes |
| старт попытки и предложение показа | «Старт» карточки: предложение показа или попытка, загрузка записи до тела | StartFromCard (374-383), LoadCardRecord (387-393), OfferPreview (398-407), StartRecord (411-416), PreviewOfferWanted (422-445) | 50 | host, preGame, Attempt, Login, History, колбэк LoadRecord | Features/RecordCardStart.cs, RecordCardStart |
| чтение записи | сброс состояния, эталон, камеры, видео, музыка | LoadRecord (466-602) | 110 | host, game, Attempt, Media, Views, колбэк TitleEntry | Features/RecordCardLoader.cs, RecordCardLoader |
| заголовок трека | название трека игрового экрана и отладки по имени или записи | GameTrackTitle static (632-669) | 37 | RecordCatalog.GenreName, Regex | Features/RecordCardTitles.cs, RecordCardTitles |
| остаётся в исходном файле | карточка: SetStatus (303), OpenRecord (311), CardSeq (366), BackToLibrary (449), TitleEntry (607), OnSpeedChanged (671); конструктор и адаптер host (214-288); шесть интерфейсов поверхностей | | ~280 | | RecordCardFeature.cs (обёртки с прежними именами остаются) |

Кандидат «выбор ракурса» из брифа: отдельного члена в файле нет: подстановка камеры это
инлайновый блок внутри LoadRecord (532-547), переезжает вместе с загрузчиком; PopulateAngles и
UpdateCardViewCamera только пересылаются в ViewsFeature (строки 267-268).

Предложение показа и старт попытки из брифа объединены в один тип RecordCardStart: обе группы
держат общую часть LoadCardRecord, StartFromCard вызывает обе; раздельно пришлось бы заводить
связи между двумя новыми типами.

## Ход работы

- 25.12.2026: бриф прочитан, исходник прочитан, внешние вызовы членов проверены
  (MainWindow.Card.cs, MainWindow.Flow.Record.cs, HistoryFeature.cs), таблица сущностей выше.
- 25.12.2026: созданы четыре файла сущностей в tools/player_trial/Features/
  (RecordCardTakes, RecordCardStart, RecordCardLoader, RecordCardTitles); RecordCardFeature.cs
  разрезан: тела переехали слово в слово, остались обёртки с прежними именами и сигнатурами,
  адаптер host урезан до членов, которых зовут оставшиеся методы (SetStatus, OpenRecord,
  CardSeq, BackToLibrary, TitleEntry, OnSpeedChanged). Поверхности-интерфейсы не тронуты.
- 25.12.2026: тесты написаны (6 файлов в tests/DanceLab.View.Tests/), запускается проверка
  copy_check.
- 25.12.2026: пять прогонов copy_check. Прогоны 1-4 поймали мои же ошибки сборки и тестов
  (Task using, три члена-пересылки, usings тестов, неиспользуемое поле, чтение WPF-свойства
  вне STA, неверные ожидания к строке статуса и относительному Uri в тесте). Прогон 5
  (метка T111f8sl3g) полностью зелёный. RecordCardLoader.cs ужимлён с 202 до 198 строк кода
  (четыре тривиальные пересылки инлайнены в прямые вызовы host/Attempt/Media).

## Итог

### Сделано

Сущности и их файлы (все в tools/player_trial/Features/):

| Тип | Файл | Обязанность | Строк кода |
|---|---|---|---|
| RecordCardTakes | RecordCardTakes.cs | ряд исполнений связки: фильтр, сортировка, запоминание выбора | 46 |
| RecordCardStart | RecordCardStart.cs | «Старт» карточки: предложение показа или попытка, загрузка до тела | 104 |
| RecordCardLoader | RecordCardLoader.cs | чтение записи: сброс, эталон, камеры, видео, музыка | 198 |
| RecordCardTitles | RecordCardTitles.cs | заголовок трека игрового экрана и отладки (статик) | 38 |

Таблица размеров «до и после» (счётчик locfile.cjs, строки кода):

| Файл | До | После |
|---|---|---|
| tools/player_trial/Features/RecordCardFeature.cs | 527 | 276 |
| tools/player_trial/Features/RecordCardTakes.cs | - | 46 |
| tools/player_trial/Features/RecordCardStart.cs | - | 104 |
| tools/player_trial/Features/RecordCardLoader.cs | - | 198 |
| tools/player_trial/Features/RecordCardTitles.cs | - | 38 |
| tests/DanceLab.View.Tests/RecordCardTitlesTests.cs | - | 59 |
| tests/DanceLab.View.Tests/RecordCardTakesTests.cs | - | 63 |
| tests/DanceLab.View.Tests/RecordCardStartTests.cs | - | 132 |
| tests/DanceLab.View.Tests/RecordCardStartTests.Fakes.cs | - | 183 |
| tests/DanceLab.View.Tests/RecordCardLoaderTests.cs | - | 125 |
| tests/DanceLab.View.Tests/RecordCardLoaderTests.Fakes.cs | - | 42 |

Новые тесты (xunit, без окна; STA для двух сущностей с WPF-заглушками окна):

| Файл | Фактов |
|---|---|
| RecordCardTitlesTests.cs | 8 |
| RecordCardTakesTests.cs | 5 |
| RecordCardStartTests.cs | 7 |
| RecordCardLoaderTests.cs | 5 |
| всего новых фактов | 25 |

Число тестов DanceLab.View.Tests: до 1511, после 1536 (прирост ровно 25 = число новых
фактов; 1511 выведено арифметически, отдельного прогона «до» не было). Остальные проекты
не изменились: Core.Tests 1038, Capture.Tests 93, Voice.Tests 22.

Строки Passed! финального прогона (метка T111f8sl3g; build exit 0, test exit 0, без
предупреждений):

- Passed! - Failed: 0, Passed: 1038, Skipped: 2, Total: 1040 - DanceLab.Core.Tests.dll (net48)
- Passed! - Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests.dll (net48)
- Passed! - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll (net48)
- Passed! - Failed: 0, Passed: 1536, Skipped: 0, Total: 1536 - DanceLab.View.Tests.dll (net48)

Отклонения от «слово в слово» (кроме using и шапок, по разрешению брифа):

- RecordCardTakes: каталог приходит Func-ом (узкая поверхность), вызовы стали catalog();
  запоминание из OpenRecord вынесено в метод Remember с той же строкой тела.
- RecordCardStart: добавлен член CardSeq (как RecordCardFeature.CardSeq, чтение host.CardSeq),
  чтобы строка StartFromCard осталась прежней.
- RecordCardStart и RecordCardLoader: пересылки членов окна переобъявлены своими приватными
  свойствами (одна строка на член, тела методов не менялись).
- RecordCardLoader: четыре тривиальные пересылки (UpdatePlayButton, ApplyVideoLayout,
  LoadCamRoot, RepoRoot) инлайнены в прямые вызовы Attempt/Media/host ради лимита 200.

### Неверно или неточно

- Исходный файл остался 276 строк кода, выше 200. Перечень оставшегося: шесть
  интерфейсов-поверхностей (~90 строк: IRecordCardView, IRecordCardGameView, IRecordCardActions,
  IRecordCardHost около 60 строк, IRecordCardClock, IRecordCardDuoRun); конструктор и ленивые
  фабрики (~30); адаптер host (~65 строк однострочных пересылок, логики нет); методы SetStatus,
  OpenRecord, CardSeq, BackToLibrary, TitleEntry, OnSpeedChanged (~90). Ответ на «необходимо ли»:
  интерфейсы можно разнести по своим файлам механически, это следующий шаг цепочки (типов не
  прибавляет); адаптер не самостоятельная сущность; каждый из оставшихся методов зовёт команды
  сразу нескольких чужих фич (ход, носители, история, вход, ракурсы), вынос даёт ещё одну копию
  адаптера по 20-30 строк на тип, экономия меньше добавки; сильнейшие кандидаты следующего
  шага: OnSpeedChanged («скорость») и BackToLibrary.
- Число «до» 1511 не прогонялось отдельной командой (первый прогон уже шёл с правками и упал
  на сборке); совпадение «плюс ровно 25» следует из неизменности прежних тестовых файлов
  (менялись только новые файлы).

### Пропущено

- «Выбор ракурса» из перечня брифа отдельной сущностью не стал: отдельного члена нет,
  подстановка камеры это инлайн-блок внутри LoadRecord (переехал с загрузчиком), PopulateAngles
  и UpdateCardViewCamera только пересылаются в ViewsFeature.
- Ничего из брифа не осталось невыполненным: четыре типа (лимит), тесты, проверка, размеры
  сняты; git, спеки, чужие файлы не тронуты.
