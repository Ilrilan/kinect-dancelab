# T101c5b — сторона с помехой остаётся без темпа, перерасчёт архива, назначение, каталог, сверки

статус: завершено 17.12.2026 02:31 МСК (начато 02:18 МСК)

## Ход работы

- 02:18-02:21 — прочитаны спека, отчёты T101c5a, music_pick.py; пул:
  412 строк, archive 180, в полосе 76-80,5 — 96, прочерков 0.
- Правки music_pick.py (вариант C): tempo без exclude (сверка с сохранённой
  копией $TEMP/pg_longdance_t101c5a_head_music_pick.py побитная на 3 треках
  пула — ia-78_love-is… 95.81824291042238/0.34050121923776955,
  317c0143… 126.54035055932346/0.9065173423867829, ccm-70664
  178.96033809727885/0.7475217455979296 — BITWISE_OK, FAILS 0); константы
  ARCHIVE_REDO_* заменены на ARCHIVE_ARTIFACT_BAND=(76.0,80.5);
  audio_tempo_pool пишет прочерк в bpm/strength и durationSec, счётчик
  «помеха вращения» в итоговой строке; float('-') даёт ValueError — строка
  с прочерком в cmd_match выпадает из расчёта (проверено, комментарий
  добавлен); --redo сохранён; шапка модуля переписана. py_compile OK.
- Снимок pool.tsv до прогона: $TEMP/pg_longdance/t101c5b/pool-before.tsv
  (md5 совпадает с исходным); снимок picks.tsv прежнего прогона:
  $TEMP/pg_longdance/t101c5b/picks-before.tsv (md5 32d9e5d64fb15e4c6be5801860c53b70).
- 02:21 — запущен перерасчёт архива на настоящем пуле
  (audio-tempo --pool … --redo archive, лог data/motorica/music_pick/
  audio-tempo-redo.log), завершён 02:25, код 0.
- 02:26 — match: треков пула с темпом и длиной 262 (96 прочерков выпали до
  фильтра: float('-') даёт ValueError), фильтр музыки отсёк 54; целей 47,
  назначено 47, приблизительных 0, повторно 0, без кандидата 0.
  Прошли фильтр по группам: CA 75/5, CH 100/16, JZ 48/32, LO 39/1 (прошло/
  отсечено). По площадкам: jamendo 149/0, archive.org 81/3, wikimedia 28/10,
  freesound 0/41, ccmixter 4/0. Архивные: в расчёте 84, прошло 81, отсечено 3
  (ia-78_neath-the-south-sea-moon…, ia-78_birdie-a-sweety-tweety…,
  ia-78_im-looking-for-a-blue-bird…).
- 02:27 — apply по брифовой команде упал: KeyError 'id' -- код читает
  --credits как таблицу пула по столбцу id (docstring: «--credits -- pool.tsv
  с этими столбцами по id трека»), в specs/player/music-pick.tsv столбца id
  нет. Перенаправлено: --credits data/motorica/music_pick/pool.tsv (выходной
  файл кредитов -- константа specs/player/music-pick.tsv, как в брифе).
  Результат: назначено 47, скопировано 47, нет файла трека 0, удалено 0,
  кредитов 47.
- 02:28 — перегенерация каталога (motorica_export.py --catalog
  data/motorica/music_pick/catalog-new.txt): танцев 121 (KR 8, LH 31, LO 6,
  PO 17, JZ 16, CH 17, TP 4, CA 22), с музыкой 121 (датасет 74, подбор 47);
  сообщение «строка в specs/player/music-pick.tsv есть, файла подбора нет»
  не печаталось. Сравнение с прежним каталогом построчно без комментариев:
  121=121, не изменилось 105, изменилось 16 -- все сменившие трек (токен-путь
  прежний, изменилось название трека), потерявших трек 0, строк датасета среди
  различий 0. Каталог скопирован поверх specs/player/game-catalog-motorica.txt.
- 02:28 — сверки раздела 6 (accept_checks.py): 12 PASS, 0 FAIL. picks.tsv 47
  строк; каждый wav читается soundfile.info, длительность >= danceSec-1;
  лишних wav нет; каждый назначенный трек проходит фильтр музыки; отношения
  темпов в допуске (original только 1); mCA_ch2/ch3/ch4 -- один трек
  (42d3898e-f7a0-45af-9722-d3059ae1686a), mCA_ch29/ch30 -- один трек
  (f61af09e-b1b3-492e-aec9-b89ce0d3fa9d); каталог 121 строка, 74 строки
  датасета не изменились; кредиты 47, имён без повторов; архивные строки:
  годы 1920-1925, темпы вне 76-80,5.
- Стили: LO точно 5, JZ точно 10, CH точно 10, CA точно 22; приблизительных
  0, повторно 0, без кандидата 0 (прежде: 4 приблизительных, 2 повторно).
  Сменили трек 16 танцев (7 JZ + 9 CH); назначенных архивных сторон 13
  (5 JZ + 8 CH); прежних треков потеряли назначение 11 (1 -- отсечён
  фильтром музыки: c4ca1793 «Swing High, Swing Low (film)», speaker в авторе;
  10 -- обошли треки своей/соседней группы ближе по темпу, в основном
  архивные стороны).

## Итог

Сделано (изменены только tools/aist_import/music_pick.py,
specs/player/game-catalog-motorica.txt, specs/player/music-pick.tsv,
data/motorica/music_pick/{pool.tsv,picks.tsv,47 wav,audio-tempo-redo.log,
catalog-new.txt} и этот файл):

1. music_pick.py точно по выбору C: tempo(env, fps) без exclude (побитная
   сверка с сохранённой копией на 3 треках пула, см. ниже); константы
   ARCHIVE_REDO_* удалены, одна ARCHIVE_ARTIFACT_BAND=(76.0, 80.5);
   audio_tempo_pool пишет прочерк в bpm/strength и заполняет durationSec,
   счётчик «помеха вращения» в итоговой строке; строка с прочерком считается
   имеющей темп (без --redo не пересчитывается), float('-') отбрасывает её
   в cmd_match (одноразовая проверка ValueError + комментарий); --redo
   сохранён; шапка модуля и комментарии переписаны. py_compile OK.
2. Перерасчёт архива (единственный прогон audio-tempo): итоговая строка
   «строк: 412, заполнено: 180, помеха вращения: 96, не читается: 0».
   Сверка с копией до прогона: изменились 96 архивных строк (bpm, strength),
   232 не-архивные и 84 архивные без прочерка -- дословно прежние значения;
   прочерков 96 (ровно прежние 96 значений в полосе). Распределение архива
   без прочерка (84 стороны) по полосам 10: 80-90: 3, 90-100: 14, 100-110: 25,
   110-120: 4, 120-130: 2, 130-140: 4, 150-160: 4, 160-170: 3, 170-180: 8,
   180-190: 5, 190-200: 8, 200-210: 4.
3. match, apply, перегенерация каталога -- см. ход работы. match: назначено
   47 из 47, приблизительных 0, повторно 0, без кандидата 0.
4. Каталог заменён: различий 16 (только смена трека, токены на месте,
   датасет 74 не тронут).
5. Сверки раздела 6: 12 PASS, 0 FAIL (перечень -- в ходе работы).

Побитная сверка tempo с сохранённой копией до T101c5a:
- ia-78_love-is-just-a-gamble… (archive): 95.81824291042238 / 0.34050121923776955
- 317c0143… (openverse): 126.54035055932346 / 0.9065173423867829
- ccm-70664 (ccmixter): 178.96033809727885 / 0.7475217455979296
- 3 BITWISE_OK, отказов 0.

Сменившие трек (танец -> трек: название | исполнитель | год | площадка |
темп трека при цели):
JZ:
- bennygoodmansugarfootstomp_003 -> MAYTIME (EN EL MES DE MAYO) | Vincent
  Lopez and His Hotel Pennsylvania Orchestra | 1924 | archive.org | 99.04 (99)
- budpowellboundingwithbud_006 -> BEES KNEES | Atlantic Dance Orchestra
  (Ted Lewis) | 1922 | archive.org | 166.99 (168)
- countbasieshortygeorge_007 -> Show Me The Way | Jack Stillman's Orchestra |
  1925 | archive.org | 204.82 (207), было approx
- dizzygillespieohbopshbam_005 -> THE LAST TIME | Louis Armstrong & His Hot
  Seven | 1923 | archive.org | 157.15 (154), было approx
- jimmyluncefordfordancersonly_004 -> If I can't get the Sweetie I want |
  Paul Whiteman & his Orchestra | 1925 | archive.org | 157.26 (154), было
  approx
- dizzygillespiegroovinghigh_004 -> macho swing (huot) | JEREMY | -- |
  jamendo | 95.87 (95) (трек перешёл с bennygoodmansugarfootstomp)
- dukeellingtontaketheatrain_001 -> Top Liner Rag (1916) | Joseph Lamb | -- |
  wikimedia | 172.07 (172) (освободился budpowell)
CH:
- beatlestreetwashboardbandfortyandtight_003 -> Aunt Hager's Blues | Original
  Memphis Five | 1923 | archive.org | 118.19 (119)
- charlestonchaserswabashblues_004 -> BEE'S KNEES | The Original Memphis Five
  | 1922 | archive.org | 172.97 (173)
- lloydkeatingandhismusicturnontheheat_010 -> Don't bring me Posies | Benson
  Orchestra of Chicago | 1923 | archive.org | 103.65 (103.52)
- tedlewisgladragdoll_007 -> UNDERNEATH THE DIXIE MOON | Ray Miller… | 1920 |
  archive.org | 161.45 (162), повтор снялся
- therythmiceightkansascitykitty_001 -> The Hoodoo Man | Ben Selvin… | 1924 |
  archive.org | 204.13 (203), было approx, повтор снялся
- therythmiceightumthaumthadadada_009 -> DIXIE HIGHWAY | Vincent Lopez… |
  1922 | archive.org | 197.45 (197.56)
- thesavoyorpheansthecharleston_005 -> Charlie, My Boy | Ben Selvin… | 1924 |
  archive.org | 111.29 (111)
- whitemanpaulandhisorchestraloisiana_006 -> Shanghai Lullaby | Broadway
  Dance Orchestra (Isham Jones) | 1924 | archive.org | 98.07 (98)
- thesavoyorpheansfivefoottwoeyesofblue_008 -> Itsenssyjt - 03 - Space-age
  elevator jazz | Itsensäsyöjät | -- | wikimedia | 119.90 (121) (трек перешёл
  с beatlestreet)
Число различий каталога: 16.

Потеряли назначение 11 прежних треков:
- c4ca1793 «Swing High, Swing Low (film)» (Speaker JohnAnkerBow в авторе) --
  отсечён фильтром музыки (S9, немузыкальное слово в строке автора).
- 10 обошли ближе по темпу (своя/соседняя группа пополнилась архивом):
  18d4539c «swing» (185,17; цель 207 -> архив 204,82); 21d6af9e «Close Up
  Swing» (143,79; цель 154 -> архив 157,15); d569c25e «Serpentine Swing»
  (143,71; цель 154 -> архив 157,26); b0f008d2 «All Mine Jazzing» (109,99;
  цель 111 -> архив 111,29); 7136b8db «Bayard's touch Swing» (120,19; цель
  121 -> 119,90 wikimedia, вымовленный из beatlestreet архивом); 259f6a4e
  «17» (104,99; цель 103,52 -> архив 103,65); e577ab1f «American Beauty Rag»
  (178,20; цель 173 -> архив 172,97); 51a8ba22 «James Scott - Ragtime Betty»
  (172,14; цель 172 -> 172,07 wikimedia); c06d7012 «Bohemia Rag» (192,64;
  цели 203 и 197,56 -> архив 204,13 и 197,45); 52bae0e1 «Ragtime Oriole»
  (95,85; цель 98 -> архив 98,07).

Все назначения JZ и CH (танец | основание | цель | трек (bpm) | исполнитель |
год | площадка | группа | отношение темпа):
- bennygoodmanairmailspecial_002 | original | 112 | b6ec44a3 Porch Swing
  Days (110.81) | Kevin MacLeod | -- | wikimedia | JZ | 0.9894
- bennygoodmansugarfootstomp_003 | original | 99 | ia-78_maytime (99.04) |
  Vincent Lopez… | 1924 | archive.org | CH | 1.0004
- budpowellboundingwithbud_006 | original | 168 | ia-78_bees-knees (166.99) |
  Atlantic Dance Orchestra | 1922 | archive.org | CH | 0.9940
- countbasieshortygeorge_007 | original | 207 | ia-78_show-me-the-way
  (204.82) | Jack Stillman's Orchestra | 1925 | archive.org | CH | 0.9895
- dizzygillespiegroovinghigh_004 | original | 95 | 1c023452 macho swing
  (95.87) | JEREMY | -- | jamendo | JZ | 1.0092
- dizzygillespieohbopshbam_005 | original | 154 | ia-78_the-last-time
  (157.15) | Louis Armstrong… | 1923 | archive.org | CH | 1.0205
- dukeellingtontaketheatrain_001 | original | 172 | c9bc2c8e Top Liner Rag
  (172.07) | Joseph Lamb | -- | wikimedia | CH | 1.0004
- glennmillerinthemood_003 | original | 163 | 68c89286 Ragtime Betty
  (160.71) | -- | -- | wikimedia | CH | 0.9860
- jimmyluncefordfordancersonly_004 | original | 154 | ia-78_if-i-cant-get-the
  (157.26) | Paul Whiteman… | 1925 | archive.org | CH | 1.0212
- lionelhamptonflyinghome_005 | original | 161 | a96cc200 Ragtime Nightingale
  (160.66) | Gnissah | -- | wikimedia | CH | 0.9979
- beatlestreet…fortyandtight_003 | original | 119 | ia-78_aunt-hagers-blues
  (118.19) | Original Memphis Five | 1923 | archive.org | CH | 0.9932
- charlestonchaser…wabashblues_004 | original | 173 | ia-78_bees-knees
  (172.97) | Original Memphis Five | 1922 | archive.org | CH | 0.9998
- lloydkeating…turnontheheat_010 | motion | 103.52 | ia-78_dont-bring-me-posies
  (103.65) | Benson Orchestra | 1923 | archive.org | CH | 1.0013
- royalgardenblues_002 | motion | 86.83 | 5e8f90f5 Ragtime Oriole (86.08) |
  Gnissah | -- | wikimedia | CH | 0.9914
- tedlewisgladragdoll_007 | original | 162 | ia-78_underneath-the-dixie-moon
  (161.45) | Ray Miller… | 1920 | archive.org | CH | 0.9966
- therythmiceight…kansascitykitty_001 | original | 203 | ia-78_the-hoodoo-man
  (204.13) | Ben Selvin… | 1924 | archive.org | CH | 1.0056
- therythmiceight…umthaumthadadada_009 | motion | 197.56 | ia-78_dixie-highway
  (197.45) | Vincent Lopez… | 1922 | archive.org | CH | 0.9994
- thesavoyorpheans…fivefoottwo_008 | original | 121 | b3e57552 Space-age
  elevator jazz (119.90) | Itsensäsyöjät | -- | wikimedia | CH | 0.9909
- thesavoyorpheans…thecharleston_005 | original | 111 | ia-78_charlie-my-boy
  (111.29) | Ben Selvin… | 1924 | archive.org | CH | 1.0026
- whitemanpaul…loisiana_006 | original | 98 | ia-78_shanghai-lullaby (98.07) |
  Broadway Dance Orchestra | 1924 | archive.org | CH | 1.0007

Не подтвердил / проблемы:
- Брифовая команда apply с «--credits specs/player/music-pick.tsv» падает
  (KeyError: 'id'): код cmd_apply читает --credits как таблицу пула по
  столбцу id (docstring: «--credits -- pool.tsv с этими столбцами по id
  трека»); в файле кредитов столбца id нет. Прогон выполнен с
  «--credits data/motorica/music_pick/pool.tsv», выходной файл -- тот же
  specs/player/music-pick.tsv; результат по брифу (скопировано 47, кредитов
  47). Код не правил (вопрос к ПМ: поправить бриф или команду).
- Ожидания брифа по перерасчёту подтвердились: строк 412, помеха вращения
  96 (в брифе «около 96»), не читается 0, прочерков столько же, у остальных
  232 строк темп прежний.
- dotnet build/test, npm run check, pool, окна и player_trial.exe не
  запускались (запреты брифа; правки только Python и данные).
- Спека specs/studio/music-pick.md и прочие файлы вне списка брифа не
  правились.
