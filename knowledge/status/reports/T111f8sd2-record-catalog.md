# T111f8sd2: дробление tools/player_trial/RecordCatalog.cs

Дата: 24.12.2026
Статус: в работе

## Перечень сущностей

Исходник: tools/player_trial/RecordCatalog.cs, 301 строка кода (счётчик проекта). Два типа:
RecordEntry (строки 10-159) и internal static RecordCatalog (строки 161-430).

| Сущность | Обязанность | Члены исходника | Файл / тип |
|---|---|---|---|
| Строка каталога | поля строки, ленивые Track/Stats, ReleaseTrack, список камер видео | RecordEntry целиком (10-159): ctor(19-32), поля(14-17), свойства(34-102), VideoCameras(65-90), HasVideo(97), Track(112-128), Stats(136-151), ReleaseTrack(154-158) | RecordEntry.cs / RecordEntry (internal, как было) |
| Метки стилей | порядок стилей и русские названия по коду | GenreOrder(169-173), GenreNames(175-196), GenreName(199-202) | GenreLabels.cs / GenreLabels (internal static): Order, Names, Name |
| Порядок каталога | сортировка записей | Compare(304-349) | RecordOrder.cs / RecordOrder.Compare (internal static) |
| Разбор файла набора | строка набора → записи, без сортировки | тело Load(211-262) без Sort, Dancer(298-302) | RecordSetReader.cs / RecordSetReader.Read + private Dancer |
| Подгрузка эталонов | EnsureStats по корню и по таблице, чтение одного эталона | EnsureStats(361-372, 380-389), LoadTrack(396-417) | RecordTrackLoader.cs / RecordTrackLoader (internal static) |
| Остаётся в RecordCatalog.cs | фасад с прежней поверхностью: GenreOrder/GenreName, Load, LoadGame, обёртки EnsureStats/LoadTrack, RepoRoot | 165-430 остатки | RecordCatalog.cs / RecordCatalog |

Публичные и внутренние имена и сигнатуры RecordCatalog и RecordEntry сохранены слово в слово:
GenreOrder, GenreName, Load, LoadGame, EnsureStats x3, LoadTrack, RepoRoot; тела обёрток
делегируют новым типам. Compare и Dancer были приватными — вынесены без обёрток.

## Размеры до/после

Счётчик проекта (строки кода без комментариев и пустых строк):

| Файл | Было | Стало |
|---|---|---|
| tools/player_trial/RecordCatalog.cs | 301 | 69 |
| tools/player_trial/RecordEntry.cs | новый | 102 |
| tools/player_trial/GenreLabels.cs | новый | 38 |
| tools/player_trial/RecordOrder.cs | новый | 46 |
| tools/player_trial/RecordSetReader.cs | новый | 57 |
| tools/player_trial/RecordTrackLoader.cs | новый | 52 |
| tests/DanceLab.View.Tests/RecordEntryTests.cs | новый | 100 |
| tests/DanceLab.View.Tests/RecordSetReaderTests.cs | новый | 95 |
| tests/DanceLab.View.Tests/RecordOrderTests.cs | новый | 56 |
| tests/DanceLab.View.Tests/RecordTrackLoaderTests.cs | новый | 109 |

Все затронутые файлы не больше 200 строк кода. Самый длинный метод после дробления
(Read в RecordSetReader) около 50 строк кода, лимит 80 не превышен.

Новые тесты: 4 файла, 23 факта (RecordEntryTests 7, RecordSetReaderTests 6,
RecordOrderTests 5, RecordTrackLoaderTests 5). Прежние тесты не менялись.

## Итог

- Сделано: RecordCatalog.cs (301 строк кода) разбит на сущности, все новые типы
  internal в tools/player_trial: RecordEntry.cs (строка каталога, 102),
  GenreLabels.cs (порядок и русские названия стилей, 38), RecordOrder.cs
  (сортировка каталога, 46), RecordSetReader.cs (разбор файла набора, 57),
  RecordTrackLoader.cs (подгрузка эталонов и показателей, 52); RecordCatalog.cs
  остался фасадом с прежними именами и сигнатурами (GenreOrder, GenreName, Load,
  LoadGame, EnsureStats x3, LoadTrack, RepoRoot), тела обёрток делегируют новым
  типам. Приватные Compare и Dancer перенесены без обёрток. Новые тесты в
  tests/DanceLab.View.Tests: RecordEntryTests (7 фактов), RecordSetReaderTests (6),
  RecordOrderTests (5), RecordTrackLoaderTests (5), всего 23 факта; прежние тесты
  не менялись. Прогон 2 (copy_check.sh, метка T111f8sd2): build exit 0 (без
  предупреждений), Passed! по всем четырём проектам: Core.Tests 902 (2 skipped),
  Capture.Tests 57, Voice.Tests 9 (1 skipped), View.Tests 924 из 924. Число тестов
  View.Tests выросло с 901 до 924, ровно на 23 новых факта.
- Неверно или неточно: в прогоне 1 упал мой новый факт RecordSetReaderTests.MinimalRowDefaults
  (тестовая строка была из 4 токенов вместо 5 по формату набора, раздел 1); исправлена
  фикстура теста «s JB basic m0 smpl», код сущностей не менялся.
- Пропущено: нет.
