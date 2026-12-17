# T101f2 — правки инструмента подбора музыки по первому контуру

статус: в работе

- Задача: второй темп трека (octaveUp в пуле, второй кандидат в match, столбец octave в picks/кредитах), частичный успех в apply (код 1 + причины), encoding='utf-8' в subprocess.
- Файл: tools/aist_import/music_pick.py
- Спека specs/studio/music-pick-change.md прочитана (S5a, Contract-дельта), music_pick.py прочитан целиком.
- План: помощник tempo_scores (массивы счёта до/после приора) -> tempo без изменения чисел; octaveUp в audio_tempo_pool (дописывается в конец заголовка, прочерк при удвоенном темпе > 250); второй кандидат в cmd_match (OCTAVE_MIN_RATIO = 0.8), столбец octave в picks.tsv и кредитах; cmd_apply: кредиты только по танцам с файлом, код 1 при частичном успехе, encoding='utf-8' в subprocess.run.
- Проверки планируются на копии пула в data/motorica/music_pick/scratch-t101f2/.
- 10:30: правки кода внесены полностью (tempo_scores/tempo_peak/tempo/octave_up, audio_tempo_pool с octaveUp, cmd_match с кандидатами и столбцом octave, cmd_apply с obtained/кодом 1/encoding). Дальше: py_compile, проверка на копии пула, s110.wav, match.
- 10:40: py_compile OK. audio-tempo --pool на копии (24 строки): bpm/strength/durationSec не изменились ни в одной строке (diff пуст), octaveUp заполнен во всех 24, заголовок дополнен последним столбцом. s110.wav: основной темп 77.09 (совпадает с замером спеки 77,1), octaveUp = 0.6435 — ожидалось не меньше 0,8, НЕ ПОДТВЕРЖДЕНО (диагностика: в окне 151.86-156.49 один лаг 34 = 152.00 bpm со счётом 0.8210 против пика 1.2742; соседний лаг 33 = 156.61 даёт 0.7054, т.е. число устойчиво). match на копии: заголовок 12 колонок, 5 назначено, 42 без кандидата, строк с octave=1 нет (пул LO, быстрым целям JZ/CH кандидатов нет); синтетическая проверка ветки: eligible_tracks вернул (0.05, t1, 200.0, octave=1) — ветка удвоенного кандидата работает. apply не запускался (запрещено брифом), по чтению кода: кредиты по obtained (танцы с файлом), столбец octave, возврат 1 при no_file/failed, subprocess.run с encoding='utf-8'.
- статус: завершено. Изменён только tools/aist_import/music_pick.py; проверки на копиях в data/motorica/music_pick/scratch-t101f2/ (вне гита). Настоящие pool.tsv и pool-ch-modern.tsv не читались и не менялись, команды pool и apply не запускались.
