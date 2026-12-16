# T101c3 — фильтр музыки и точный темп для оригинала, переназначение

статус: начато 17.12.2026 00:50 MSK, завершено 01:05 MSK

## Ход работы

- 00:50 — начало; читаю спеку и music_pick.py.
- 00:52 — докачка CH-3 закончилась (в логе «итог: скачано 4», python.exe с pool нет). Пул 232: LO 40, JZ 80, CH 32, CA 80; пустых bpm 8 (CH 4, JZ 4).
- 00:55 — правки music_pick.py внесены (только match и помощники): фильтр is_music по source.json (S9: музыкальные площадки, ccMixter; Freesound прочь; прочие — по словам с начала слова без регистра, немузыкальное слово запрещает), tempo_distance с учётом basis (original — только отношение 1), eligible_tracks передаёт basis членов группы, второй проход 12% для всех целей без трека, описание match в шапке. Самопроверка фильтра (17 случаев: jamendo/freesound/ccmixter/wikimedia/без source.json/слова rag→ragtime, fox→foxtrot, hip_hop) — FAILS 0; match --help работает.
- 00:56 — запускаю audio-tempo --pool.
- 00:58 — audio-tempo --pool: строк 232, заполнено 8, не читается 0.
- 00:59 — match: треков с темпом и длиной 182, фильтр отсёк 50; целей 47, назначено 47, приблизительных 4, повторно 2, без кандидата 0. apply: скопировано 47, нет файла 0, удалено 0, кредитов 47.
- 01:00 — перегенерация каталога: 121 танец, с музыкой 121 (датасет 74, подбор 47). Сравнение со старым: 18 различий, все — смена трека (токен на месте, изменилось название) у 9 джаза, 8 чарльстона, 1 свободного стиля; строки датасета не тронуты (0); танцев без трека не появилось. Прежние названия у сменивших подтверждают фильтр: «Train.wav distant freight train bellowing», «220621_2008_FR_SteelBand.wav», «Jazz Drone ...», «LS_33872_PH_Sinulog.wav», «main menu soundtrack». Каталог скопирован поверх specs/player/game-catalog-motorica.txt (125 строк = 4 комментария + 121).
- 01:01 — запускаю сверки раздела 6.
- 01:04 — сверки раздела 6 пройдены, FAILS 0 (первый прогон скрипта сверки дал 2 ложных FAIL по группам одной песни — ошибка самого скрипта: сравнивал короткие имена с полными seq; после исправления все PASS).

## Итог

Сделано по пунктам брифа:

- 1. Фильтр музыки (S9) в `match`: помощник `is_music` по `source.json` трека + `url_host`, `host_is`, `word_hits` (music_pick.py). Музыкальные площадки (jamendo.com, ccmixter.org, freemusicarchive.org, audiomack.com, musopen.org и поддомены) и треки ccMixter (поле `source`) — музыка; freesound.org — не берётся; прочие (включая commons.wikimedia.org) — музыка только при музыкальном слове в названии/метках/жанрах (список спеки, по началу слова без регистра, «hip hop» — два слова) и без немузыкального; нет source.json — не берётся. Трек, не прошедший фильтр, исключается из списка треков до обоих проходов, как повтор взят быть не может.
- 2. Точный темп для `original`: `tempo_distance` с основанием цели — при basis=original расстояние только до отношения 1, при motion — до 1, 2, 0,5; `eligible_tracks` передаёт basis каждого члена группы песен (работает в обоих проходах).
- 3. Второй проход 12 процентов — для всех целей, оставшихся без трека (было: только motion), с пометкой approx; для original и здесь только отношение 1.
- 4. `audio-tempo --pool`: строк 232, заполнено 8 (новые CH 4 и JZ 4), не читается 0, пустых bpm не осталось.
- 5. Прогнаны по очереди match (треков с темпом и длиной 182, фильтр отсёк 50; целей 47, назначено 47, приблизительных 4, повторно 2, без кандидата 0), apply (скопировано 47, нет файла 0, удалено 0, кредитов 47), перегенерация каталога в data/motorica/music_pick/catalog-new.txt (121 танец, с музыкой 121: датасет 74, подбор 47). Сравнение построчно без комментариев: 121 = 121 строка, порядок и состав совпадают; различий 18 — все сменившие трек (токен на месте — имя файла танца, изменилось название трека), строк датасета среди различий 0, потерявших трек 0. Каталог скопирован поверх specs/player/game-catalog-motorica.txt.
- 6. Сверки раздела 6 без окна — все пройдены, FAILS 0: picks.tsv 47 строк (22 original, 25 motion, нет none); все 47 wav читаются soundfile.info, минимальный запас длины +8.42 с (все >= danceSec - 1); лишних <имя>.wav нет и у всех назначенных файлы есть; все назначенные проходят фильтр музыки; у всех 22 целей original отношение темпа 1 в допуске (худшее отклонение 0.8945 — countbasie, approx в 12 процентах; в статусе ok худшее в 4 процентах); mCA_ch2/3/4 — один трек 42d3898e, mCA_ch29/ch30 — один трек f61af09e; каталог 121 строка без комментариев, все 74 токена датасета на месте и не изменились; кредиты 47 строк, имена танцев не повторяются, у всех лицензия и её адрес.

Фильтр музыки по числам:

Пул 232 строки, после audio-tempo все с темпом и длиной; в расчёт match вошло 182 (50 отсечено фильтром).

По площадкам (всего / прошло / отсечено):

| Площадка | Всего | Прошло | Отсечено |
| --- | --- | --- | --- |
| jamendo.com | 149 | 149 | 0 |
| freesound.org | 41 | 0 | 41 |
| commons.wikimedia.org | 38 | 29 | 9 |
| ccmixter.org | 4 | 4 | 0 |
| Итого | 232 | 182 | 50 |

По группам (всего / прошло / отсечено): LO 40/39/1, JZ 80/49/31, CH 32/19/13, CA 80/75/5.

Таблица по стилям (статусы picks):

| Стиль | Точно (ok) | Приблизительно (approx) | Повторно (reused) | Без кандидата |
| --- | --- | --- | --- | --- |
| LO | 5 | 0 | 0 | 0 |
| JZ | 7 | 3 | 0 | 0 |
| CH | 9 | 1 | 2 | 0 |
| CA | 22 | 0 | 0 | 0 |
| Итого | 43 | 4 | 2 | 0 |

Без кандидата нет — пункт «ближайшие темп и длина» не заполняется.

Сменившие трек — 18 танцев (прежний -> новый: название, площадка, темп):

- bennygoodmanairmailspecial_002: 621961fc -> b6ec44a3 «Porch Swing Days - slower (ISRC USUAN1100715)», commons.wikimedia.org, 110.81 (ok)
- bennygoodmansugarfootstomp_003: 023c1d05 -> 1c023452 «macho swing (huot)», jamendo.com, 95.87 (ok)
- budpowellboundingwithbud_006: e8ad518a -> c9bc2c8e «Top Liner Rag by Joseph Lamb (1916, Ragtime piano)», commons.wikimedia.org, 172.07 (ok)
- countbasieshortygeorge_007: c1eb23d2 -> 18d4539c «swing», jamendo.com, 185.17 (approx 12%)
- dizzygillespieohbopshbam_005: f77046af -> 21d6af9e «Close Up Swing», jamendo.com, 143.79 (approx 12%)
- dukeellingtontaketheatrain_001: 540c323c -> 51a8ba22 «James Scott - Ragtime Betty (1909)», commons.wikimedia.org, 172.14 (ok)
- glennmillerinthemood_003: 9402579b -> 68c89286 «Ragtime Betty», commons.wikimedia.org, 160.71 (ok)
- jimmyluncefordfordancersonly_004: a9a102f5 -> d569c25e «Serpentine Swing», commons.wikimedia.org, 143.71 (approx 12%)
- lionelhamptonflyinghome_005: e4b4c23e -> a96cc200 «Joseph Lamb - Ragtime Nightingale (1915)», commons.wikimedia.org, 160.66 (ok)
- beatlestreetwashboardbandfortyandtight_003: cac0c9e3 -> b3e57552 «Itsenssyjt - 03 - Space-age elevator jazz», commons.wikimedia.org, 119.90 (ok)
- charlestonchaserswabashblues_004: 51a8ba22 -> e577ab1f «American Beauty Rag - JOSEPH LAMB ... Ragtime Piano Legend», commons.wikimedia.org, 178.20 (ok)
- lloydkeatingandhismusicturnontheheat_010: ab2b5041 -> 259f6a4e «17», jamendo.com, 104.99 (ok)
- therythmiceightkansascitykitty_001: 98fc2b71 -> c06d7012 «Bohemia Rag - JOSEPH LAMB ...», commons.wikimedia.org, 192.64 (approx 12%, повторно)
- therythmiceightumthaumthadadada_009: bad725a7 -> c06d7012 «Bohemia Rag - JOSEPH LAMB ...», commons.wikimedia.org, 192.64 (ok)
- thesavoyorpheansfivefoottwoeyesofblue_008: 5cb0c17b -> 7136b8db «Bayard's touch Swing», jamendo.com, 120.19 (ok)
- thesavoyorpheansthecharleston_005: 6bc2b4ec -> b0f008d2 «All Mine Jazzing [instrumental Swing Mix]», jamendo.com, 109.99 (ok)
- whitemanpaulandhisorchestraloisiana_006: c06d7012 -> 52bae0e1 «Ragtime Oriole - JAMES SCOTT ...», commons.wikimedia.org, 95.85 (ok)
- mCA_ch19: da248100 -> 19d6179a «What i Wanted - Hip Hop Mix», jamendo.com, 132.83 (ok)

Прежние назначенные треки, отброшенные фильтром — 12 из 47: 621961fc (freesound, «220621_2008_FR_SteelBand.wav»), 023c1d05 (freesound, «220621_2007_FR_BrassBand.wav»), e8ad518a (freesound, «220621_1999_FR_BrassBand.wav»), c1eb23d2 (freesound, «220621_2010_FR_SteelBand.wav»), a9a102f5 (freesound, «LS_33872_PH_Sinulog.wav»), cac0c9e3 (freesound, «Jazz Drone Delicious Hot Disgusting Cold 2.wav»), ab2b5041 (freesound, «main menu soundtrack»), 98fc2b71 (freesound, «Train.wav distant freight train bellowing» — запись поезда), 5cb0c17b (freesound, «Jazz Drone ... 3.wav»), da248100 (freesound, «Peaceful Hip Hop»), bad725a7 (wikimedia, «Hyperfun» — нет музыкального слова), 6bc2b4ec (wikimedia, «Olde Timey» — нет музыкального слова). Остальные 4 прежних трека (540c323c, 9402579b, e4b4c23e, f77046af — джазовые половинные темпы) фильтр прошёл, но потеряли назначение из-за правила отношения 1 для original.

Число различий каталога: 18 (все — смена трека: токен танца прежний, изменилось название; строк датасета среди них 0; потерявших трек 0).

Файлы:

- Изменены: tools/aist_import/music_pick.py (только match и помощники: константы фильтра, url_host, host_is, word_hits, is_music, tempo_distance c basis, eligible_tracks, второй проход, фильтрация в cmd_match, печать отсечённых, описание match в шапке), specs/player/game-catalog-motorica.txt (заменён: 18 строк танцев со сменой трека), specs/player/music-pick.tsv (переписан apply, 47 строк).
- Данные вне git: data/motorica/music_pick/pool.tsv (8 строк с темпами), picks.tsv (47), 47 wav (перезаписаны apply), catalog-new.txt.

Не подтвердил / проблемы:

- Сборка dotnet, тесты dotnet и окно не запускались (запрет брифа; изменения в Python и текстовых файлах). Окно (T101d) не проверялось.
- Цена правила S9 для Wikimedia: фильтр отсёк 9 из 38, среди них около 6 настоящих инструменталов без музыкального слова в названии/метках («In Your Arms», «Pixelland», «Olde Timey», «Hyperfun», «Pachelbel's Howitzer», «Ujangong Mix», «jumpinboogiewoogie» — названия вроде «Pixelland» не содержат слов из списка). Это механика правила из спеки; пул после фильтра всё равно покрыл все 47 целей, но если владелец захочет вернуть такие треки, потребуется правка списка слов (вне этого брифа).
- Приблизительных стало 4 (было 0): три джазовых танца получили треки на 9-12 процентов медленнее цели (185 против 207, 144 против 154, 144 против 154) вместо прежних половинных темпов — это прямое следствие запрета отношения 2 для original; характер звучания проверяется на живом прогоне (S7).
- Проверка T101e (выборочная сверка лицензий и темпов оригиналов) — вне этой задачи.
