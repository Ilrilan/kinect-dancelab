# T101f — инструмент подбора музыки: темп движения для всех, подгонка темпа, современные площадки

статус: завершено

## Ход работы

- [старт] читаю specs/studio/music-pick-change.md, план: pedalboard → music_stretch.py → правки music_pick.py → проверки → отчёт.
- pedalboard 0.9.26 установлен; семантика time_stretch подтверждена опытом и docstring: выход = вход/factor (factor 2.0 укорачивает вдвое), вход (каналы, отсчёты) или моно (отсчёты,).
- music_stretch.py написан (float32, wav 16 бит, длительности с двумя знаками, допуск 0,05 с, rc 0/1).
- music_pick.py: docstring, константы (лицензии 8, форматы mp3, STRETCH_TOL, MUSIC_HOSTS jamendo+ccmixter, списки S10, страницы ≤12), удалены архив (ia_*, archive_candidate, ARCHIVE_*), --redo, помеха вращения, FORBIDDEN_HOSTS, MUSIC_WORDS/NONMUSIC_WORDS/word_hits, is_music по sourceUrl-хосту, добавлен dance_fit (S10), cmd_pool (source=jamendo, S10 до скачивания, ccmixter startswith), cmd_match (danceBpm/danceSec, factor 4 знака, без basis/approx/второго прохода), cmd_apply (статус ok, подгонка отдельным процессом, кредиты trackBpm/danceBpm/stretch).
- дальше: py_compile, grep запретов, растяжка и спектр, match на пуле, пробный pool.
- py_compile обоих файлов: OK. Запретные строки в music_pick.py: archive 0, ARCHIVE_ 0, APPROX_TOL 0, MATCH_TOL 0, redo 0, basis 0, approx 0, MUSIC_WORDS 0, NONMUSIC_WORDS 0, word_hits 0, ia_year 0, ia_length 0; «date» только внутри candidate. Осталось: проверки растяжки/спектра, match, пробный pool.

## Итог (2026-12-17)

- Проверки растяжки: 380.13 с → 345.58 с (÷1.10) и 422.37 с (÷0.90), rc 0. audio-tempo: 139.83 / 77.09 / 126.04; s090 0.9014 (в допуске 1.5%); s110 печатное 0.5513 -- октавный артефакт счётчика, по одноимённым пикам счёта 1.0883-1.1044 (в допуске). Высота тона: пик 43.07 Гц у обоих (0%).
- match на нынешнем пуле: 153 трека в расчёте, фильтр отсёк 163 (все ia-* и не-Jamendo/ccMixter); 47 целей: 43 ok, 2 reused, 4 none (JZ/CH). picks.tsv в scratch-t101f.
- Пробный pool JZ: скачано 2 из лимита 3 (Openverse дал 4 кандидата, 2 мимо длительности); обе строки с лицензией из восьми и sourceUrl на jamendo.com.
- apply не запускался (запрещено брифом); pool с настоящим pool.tsv не запускался; tempo() не менялась.

