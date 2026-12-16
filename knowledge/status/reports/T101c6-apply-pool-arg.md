# T101c6 — аргумент `--pool` команды `apply`

статус: завершено (17.12.2026 02:37 МСК)

## Сделал

В `tools/aist_import/music_pick.py` переименовал аргумент команды `apply`
`--credits` → `--pool` (5 мест, поведение не менялось):

1. Шапка модуля, пример вызова: `apply --picks <tsv> --pool <tsv> --pool-dir <каталог> --music-dir <каталог>`.
2. Шапка модуля, описание: `(--pool -- входная таблица пула pool.tsv с этими столбцами по id трека)`.
3. Докстринг `cmd_apply`: добавлено «название, автор, лицензия и адреса трека -- из строки пула --pool по trackId (входная таблица пула pool.tsv)».
4. Тело `cmd_apply`: `read_tsv(args.credits)` → `read_tsv(args.pool)`.
5. Разбор аргументов: `p.add_argument('--pool', required=True, help='входная таблица пула pool.tsv (поля трека по trackId)')`.

Константа выходного файла `CREDITS_OUT` не трогалась (выходной файл кредитов
остался `specs/player/music-pick.tsv`). Нижнерегистровых вхождений «credits»
в файле не осталось.

## Прогнал

- `python -m py_compile tools/aist_import/music_pick.py` — без ошибок.
- Прогон из временного каталога `$TEMP/pg_longdance/t101c6/`:
  `apply --picks data/motorica/music_pick/picks.tsv --pool data/motorica/music_pick/pool.tsv --pool-dir data/motorica/music_pick/pool --music-dir <tmp>/music`
  → «назначено: 47, скопировано: 47, нет файла трека: 0, удалено: 0, кредитов: 47».
- Сверка: `specs/player/music-pick.tsv` vs копия до прогона — 48 строк
  (заголовок + 47 строк танцев), различий 0; в `<tmp>/music` ровно 47 файлов,
  все wav.
- sha256 до и после совпали побайтово по всем трём файлам: music-pick.tsv
  `991b48de7193ee24807b2e3bdbdba1c49d41bf6e53aadfe4e18182db3a8c86c8`,
  picks.tsv `2c7a9cb2cb05891113ff45afccd2cc34e938d4057db15b01b8afb2bea2f6a481`,
  pool.tsv `5969ac123b1441bf53a75f7b05f29da7fa2eb18a14a4527fee791e2125dacfa6`
  (перевода строк тоже нет — суммы байтово одинаковые).
- Вызов со старым именем `--credits`: ошибка разбора аргументов
  («the following arguments are required: --pool»), код возврата 2.
- `apply --help` показывает `--pool` с help-строкой.

## Не подтвердилось / проблемы

Не подтвердившегося нет. Примечание: в брифе сказано «47 строк» — в файле 48
строк вместе с заголовком (47 строк танцев), различий 0, суммы совпали.
git не трогал (кроме чтения — не требовалось), спеки и документы не правил.

- Роль: исполнитель одной задачи по контракту (бриф ПМ).
- Спека: `specs/studio/music-pick.md`, раздел 3 (команда `apply`); поправка 17.12.2026: `--credits` → `--pool`.
- Файлы: `tools/aist_import/music_pick.py` (команда `apply`), `specs/player/music-pick.tsv` (переписывается прогоном).
- Бюджет: 10 минут.
