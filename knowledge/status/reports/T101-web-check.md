# Отчёт проверки по сети T101

Дата: 2026-12-17. Проверяющий со веб-доступом, только чтение и поиск. Файлы сверены: specs/studio/music-pick-targets.tsv, data/motorica/music_pick/picks.tsv, specs/player/music-pick.tsv, data/motorica/music_pick/pool.tsv, source.json каталога pool (44 уникальных трека).

Ограничения среды (важно для трактовки): jamendo.com заблокирован на сетевом уровне из этой сети (TLS connection reset на все запросы; пробованы WebFetch, curl, прокси-читалка, веб-архив web.archive.org — снимков страниц нет). tunebat.com отдаёт 403 автоматическим запросам. После первых успешных загрузок freesound.org стал отдавать 403 (rate-limit), commons.wikimedia.org — 429. Часть значений BPM зафиксирована по поисковой выдаче (songbpm, tunebat, getsongbpm, music4dance, audiokeychain, sfrbeats, Trackify).

## A. Темпы оригинальных песен (все 22 строки с basis=original)

| # | Песня (исполнитель) | targetBpm | Число базы | Вердикт | Источник |
|---|---|---|---|---|---|
| 1 | Earth, Wind & Fire — Boogie Wonderland | 132 | songbpm 132; tunebat 131 (версия с The Emotions; другой релиз 142) | совпадает | songbpm.com/@earth-wind-fire/boogie-wonderland; tunebat.com/Info/Boogie-Wonderland-with-The-Emotions-Earth-Wind-Fire-The-Emotions/6SbpeSMRF8kpCPvNtxKrEQ |
| 2 | Dennis Coffey — Scorpio | 119 | tunebat 119; songbpm 119; sfrbeats 118; ремикс M+M 116 | совпадает | tunebat.com (URL из выдачи не зафиксирован) |
| 3 | James Brown — Papa's Got a Brand New Bag | 128 | songbpm 129; tunebat 130; audiokeychain 131 | совпадает | getsongbpm.com (URL из выдачи не зафиксирован) |
| 4 | Prince — Sexy Dancer | 121 | songbpm 121; tunebat 121; getsongbpm 123 | совпадает | songbpm.com/@prince/sexy-dancer; tunebat.com/Info/Sexy-Dancer-Prince/3KgByVmDzMkOXwtbqbqjBn |
| 5 | Aretha Franklin — Rock Steady | 105 | songbpm 105; getsongbpm 103; audiokeychain 104 | совпадает | songbpm.com/@aretha-franklin/rock-steady |
| 6 | Benny Goodman — Air Mail Special | 112 | songbpm 112 (double 224); music4dance 231 (≈115,5 в половинном) | совпадает | songbpm.com/@benny-goodman/air-mail-special |
| 7 | Benny Goodman — Sugar Foot Stomp | 99 (196 полный) | songbpm 203 (половинный ≈101,5) | база даёт другое число | songbpm.com/@benny-goodman/sugar-foot-stomp |
| 8 | Bud Powell — Bouncin' With Bud | 168 | songbpm 84, double 168 | совпадает | songbpm.com/@bud-powell/bouncin-with-bud |
| 9 | Count Basie — Shorty George | 207 | songbpm 103, double 206 | совпадает (Δ1) | songbpm.com/@count-basie/shorty-george |
| 10 | Dizzy Gillespie — Groovin' High | 95 | songbpm 95 (double 190) | совпадает | songbpm.com/@dizzy-gillespie/groovin-high |
| 11 | Dizzy Gillespie — Oop Bop Sh'Bam | 154 | не найдено (в источниках только «medium swing» без числа) | не найдено | songbpm.com/@dizzy-gillespie/oop-bop-shbam — 404 |
| 12 | Duke Ellington — Take the 'A' Train | 172 | songbpm 94 (double 188); tunebat: версии 94 и 167/169 | база даёт другое число | songbpm.com/@duke-ellington/take-the-a-train; tunebat.com/Info/Take-The-A-Train-Duke-Ellington/6UoY35JUYSrw3FIhy1NEB5 |
| 13 | Glenn Miller — In the Mood | 163 | getsongbpm 164; music4dance 160; audiokeychain 165; songbpm/tunebat 172 | совпадает (164–165; songbpm/tunebat дают 172 — расхождение) | getsongbpm.com/song/in-the-mood/BNNDV2; songbpm.com/@glenn-miller/in-the-mood |
| 14 | Jimmie Lunceford — For Dancers Only | 154 | JAAH-аннотация 148,99 | база даёт другое число (Δ5) | mtg.github.io/JAAH/data/for_dancers_only.html |
| 15 | Lionel Hampton — Flying Home | 161 | songbpm 159 | совпадает (Δ2) | songbpm.com/@lionel-hampton/flying-home |
| 16 | Beale Street Washboard Band — Forty and Tight (1929, Vocalion 1016) | 119 | не найдено | не найдено | discogs.com/release/7608029 (дискография без BPM) |
| 17 | Charleston Chasers — Wabash Blues (1927; в seq опечатка «swabash») | 173 | не найдено | не найдено | syncopatedtimes.com/charleston-chasers |
| 18 | Ted Lewis — Glad Rag Doll (1929, Columbia 1709-D) | 162 | не найдено | не найдено | — |
| 19 | The Rhythmic Eight — Kansas City Kitty (1930) | 203 | не найдено | не найдено | — |
| 20 | The Savoy Orpheans — Five Foot Two, Eyes of Blue | 121 | не найдено | не найдено | — |
| 21 | The Savoy Orpheans — The Charleston | 111 | не найдено (качественно: записи The Charleston 1920-х идут ~170–220) | не найдено | — |
| 22 | Paul Whiteman — Louisiana (1927, Victor 21438, соло Бикса) | 98 | не найдено (качественно: быстрый фокстррот ≈90–100 в половинном счёте — согласуется) | не найдено | — |

Итог A: совпадает — 11; база даёт другое число — 3 (Sugar Foot Stomp 203 против 99; Take the 'A' Train 94/167–169 против 172; For Dancers Only 149 против 154); не найдено — 8 (все — записи 1920-х — 1930-х, отсутствующие в стриминговых базах темпа).

### Шесть строк с расхождением движение/цель

- Air Mail Special (движение 105, цель 112): записей ≈105 в базах нет; songbpm даёт 112. Не подтверждено.
- Take the 'A' Train (движение 236, цель 172): записей ≈236 нет; tunebat знает версии 94 и 167/169. 236 похоже на удвоение от ~118, базами не подтверждается. Не подтверждено.
- The Charleston (движение 209, цель 111): запись Savoy Orpheans в базах отсутствует; качественно записи 1920-х о The Charleston идут ~170–220, то есть 209 согласуется с полным счётом записи, 111 — половинный счёт. Согласовано только качественно.
- Scorpio (движение 140,65, цель 119): оригинал 118–121; ремикс John Morales M+M 116; записей ≈140 не найдено. Не подтверждено.
- Papa's Got a Brand New Bag (движение 163,4, цель 128): ДА — живые версии: songbpm 160 (live), Trackify 162,4 — совпадают с движением 163.
- Rock Steady (движение 117, цель 105): записей ≈117 нет; ближайшее — метрономная пометка нот Musicnotes 116 (ноты, не запись). Не подтверждено.

## B. Лицензии назначенных треков

Требование «не меньше 12 открытых страниц» выполнено частично: открыто 8 страниц (5 ✅, 3 ❌); ещё 13 запрошены, но недоступны (9 Jamendo — сетевой блок TLS; 3 Freesound — 403; 1 Commons — 429). Причина — ограничение сети проверки, не ошибка данных. Все 5 треков Локинга и 8 из 22 строк свободного стиля — Jamendo, их страницы недоступны.

| Танец (seq) | Трек (исполнитель) | Страница | Результат |
|---|---|---|---|
| LO boogiewonderland | Electro funk (iNDEX) | jamendo.com/track/1447766 | недоступна (сеть) |
| LO dennisscorpio | Funk suite (CJ Rattle) | jamendo.com/track/900206 | не проверялась (Jamendo заблокирован) |
| LO papa | Funk party 2 (CJ Rattle) | jamendo.com/track/900208 | недоступна (сеть) |
| LO prince | ACID FUNK (ProfesorJ) | jamendo.com/track/1151473 | недоступна (сеть) |
| LO rocksteady | avsterya-funk (АВСТЕРИЯ) | jamendo.com/track/1336349 | не проверялась (Jamendo заблокирован) |
| JZ airmail | 220621_2008_FR_SteelBand.wav (kevp888) | freesound.org/people/kevp888/sounds/640584 | ✅ лицензия by 4.0 совпадает; автор kevp888; длительность 178,6 c ≈ trackSec 178,60; музыка (полевая запись уличного стил-оркестра с толпой) |
| JZ sugarfoot | 220621_2007_FR_BrassBand.wav (kevp888) | freesound.org/people/kevp888/sounds/640471 | не открылась (403 rate-limit) |
| JZ groovinghigh | Swing High, Swing Low (film) (JohnAnkerBow) | commons.wikimedia.org/wiki/File:Swing_High,_Swing_Low_(film).ogg | ❌ не музыка: чтение статьи Википедии о фильме 1937 года (Spoken Wikipedia); лицензия by-sa 4.0 и автор совпадают, длительность 227 c ≈ 226,85 — но танцевать под это нельзя |
| CH fortyandtight | Jazz Drone Delicious Hot Disgusting Cold 2 (DozyPilchard) | freesound.org/people/DozyPilchard/sounds/521425 | не открылась (403 rate-limit) |
| CH swabash | James Scott — Ragtime Betty (1909) (Gnissah) | commons.wikimedia.org/w/index.php?curid=156072966 | ❌ лицензия не совпадает: в кредитах by-sa 4.0, на странице CC BY-SA 3.0 (композиция в PD США, исполнение BY-SA 3.0); автор Gnissah совпадает; длительность 202,04 c = точно; музыка (рэгтайм-фортепиано) |
| CH gladragdoll | Ragtime Betty (автор в кредитах пуст) | commons.wikimedia.org/w/index.php?curid=820054 | ✅ лицензия by-sa 3.0 совпадает; длительность 227,58 c = точно; музыка; автор машиночитаемо на странице не указан (исполнители: Дж. П. Кунья, П. К. Силва, 2005) — в кредитах тоже пусто, противоречия нет |
| CH kansascitykitty | Train.wav distant freight train bellowing (joshs) | freesound.org/people/joshs/sounds/260105 | ❌ не музыка: полевая запись гудящего грузового поезда (Hanahan, Южная Каролина); cc0 и joshs совпадают, 223,58 c = точно |
| CH umtha | Hyperfun (Kevin MacLeod) | commons.wikimedia.org/w/index.php?curid=64735214 | ✅ лицензия by 3.0 совпадает; MacLeod; длительность 233 c ≈ 233,37; музыка (стилизация под эпоху немого кино, ~200 BPM) |
| CH fivefoottwo | Jazz Drone Delicious Hot Disgusting Cold 3 (DozyPilchard) | freesound.org/people/DozyPilchard/sounds/521430 | не открылась (403 rate-limit) |
| CH thecharleston | Olde Timey (Kevin MacLeod) | commons.wikimedia.org/w/index.php?curid=64755491 | ✅ лицензия by 3.0 совпадает; MacLeod; длительность 195 c против 198,52 (Δ3,5 ≤ 5); музыка (олд-тайм, ragtime feel) |
| CH royalgarden | James Scott — Ragtime Oriole (1911) (Gnissah) | commons.wikimedia.org/w/index.php?curid=156072969 | не открылась (429 rate-limit); у соседнего трека того же автора на Commons лицензия 3.0 против 4.0 в кредитах — вероятно то же расхождение, не подтверждено |
| CA ch0, ch1, ch22, ch24 | 22 Desire (Hasenchat); Karen Hazel (Only Good Noiz); hip hop souljahz (mr mamadou); accidental hip hop (A Social Path) | jamendo.com/track/1253549, 834083, 255150, 132778 | недоступны (сеть) |
| CA ch19 | Peaceful Hip Hop (shortiefoeva2) | freesound.org/people/shortiefoeva2/sounds/411080 | ✅ лицензия cc0 совпадает; shortiefoeva2; длительность 289,87 c = точно; музыка (hip-hop beat). Примечание: в комментариях чужая претензия Label Worx на «Peaceful (Original Mix)» — правообладателю стоит учесть |

Итог B: открыто 8 страниц — ✅ 5 (SteelBand/640584, Ragtime Betty/820054, Olde Timey, Hyperfun, Peaceful Hip Hop), ❌ 3 (Spoken Wikipedia вместо музыки; гудок поезда вместо музыки; Ragtime Betty 1909 — лицензия 3.0 на странице против 4.0 в кредитах). Не открыты 13 (9 Jamendo — сетевой блок TLS; 3 Freesound — 403; 1 Commons — 429).

## B2. Три джазовых трека в половинном счёте

Все три — Jamendo; страницы не открылись (сетевой блок), заявленный на странице темп проверить не удалось. Ниже — числа каталога pool.tsv и оценка:

- «Beep Swing» (Ivan Samshit), расчёт 89,37, цель 172: удвоение даёт 178,7; метаданные — инструментал «swing», speed_medium. Совместимо с половинным счётом быстрого свинга, но по странице не подтверждено.
- «Mood Swings» (A. Cooper), расчёт 83,35, цель 163: удвоение 166,7; жанр pop, «dramatic instrumental». Похож на реально медленный поп-инструментал, а не на свинг; по странице не подтверждено.
- «Keep swinging» (Oilboy's Aftersun), расчёт 83,34, цель 161: удвоение 166,7; жанры disco/house/tribal. Вероятен половинный счёт клубного грува, не классический свинг; по странице не подтверждено.

Формальный вывод: численно цели достигаются удвоением расчётного темпа (166,7–178,7 против целей 161–172), что согласуется с гипотезой половинного счёта; по страницам источников (Jamendo недоступен) подтверждение получить не удалось. По жанровым меткам два из трёх («Mood Swings», «Keep swinging») стилистически не являются свингом вообще.

## C. Соответствие стилю (47 строк назначений)

Метод: жанры и метки source.json каталога пула, название и автор; страницы sourceUrl — где открылись. Свободный стиль — без ограничения. Из 47 строк 44 уникальных трека (Hip-Hop 2.1 назначен трём танцам, Dance with me to Hip Hop — двум).

Итог C: подходит — 29, сомнительно — 15, не подходит — 3.

**Список «подходит» (29)**: все 22 строки свободного стиля CA (хип-хоп/электроника по метаданным — ограничений нет); LO: Electro funk (iNDEX), Funk suite (CJ Rattle), Funk party 2 (CJ Rattle), ACID FUNK (ProfesorJ) — фанк-стилистика, у двух электронная подача; CH: main menu soundtrack (old-time, фонограф межвоенной Польши), Hyperfun (стилизация под эпоху немого кино, ~200 BPM), Olde Timey (олд-тайм/рэгтайм-стилизация).

**Список «сомнительно» (15)**:
- LO avsterya-funk (АВСТЕРИЯ) — funk+rock, метка rockabily, рок-уклон.
- JZ Air Mail Special → 220621_2008_FR_SteelBand.wav — полевая запись уличного стил-оркестра с толпой и разговорами, не биг-бэнд.
- JZ Sugar Foot Stomp → 220621_2007_FR_BrassBand.wav — то же, духовой оркестр на улице.
- JZ Bounding with Bud → 220621_1999_FR_BrassBand.wav — то же.
- JZ Shorty George → 220621_2010_FR_SteelBand.wav — то же.
- JZ Ooh Bop Sh'Bam → Jump to Blues Tonight (Hasenchat) — современный электронный блюз с вокалом, не джаз 1930–1940-х.
- JZ Take the 'A' Train → Beep Swing (Ivan Samshit) — по названию и тегам инструментал «swing», но жанры пусты, страницу проверить не удалось.
- JZ In the Mood → Mood Swings (A. Cooper) — жанр pop, драматический инструментал, не биг-бэнд.
- JZ Flying Home → Keep swinging (Oilboy's Aftersun) — диско/хаус/tribal, не классический свинг.
- CH Forty and Tight → Jazz Drone... 2 (DozyPilchard) — современная джаз-дрон-импровизация с freesound.
- CH Five Foot Two → Jazz Drone... 3 (DozyPilchard) — то же.
- CH Wabash Blues → James Scott — Ragtime Betty (1909) — рэгтайм-фортепиано 1909 года: родственная эпоха, но не хот-джаз 1920-х.
- CH Royal Garden Blues → James Scott — Ragtime Oriole (1911) — рэгтайм 1911 года.
- CH Glad Rag Doll → Ragtime Betty (исполнение 2005) — рэгтайм-фортепиано.
- CH Loisiana → Bohemia Rag (Джозеф Лэмб) — классический рэгтайм 1910-х, не хот-джаз 20-х.

**Список «не подходит» (3)**:
- JZ Grooving High → «Swing High, Swing Low (film)» — не музыка: чтение статьи Википедии о фильме.
- JZ For Dancers Only → LS_33872_PH_Sinulog.wav — полевая запись фестиваля Синулог (Себу, Филиппины): барабанщики, трубы, толпа; не джаз.
- CH Kansas City Kitty → Train.wav — не музыка: запись гудящего грузового поезда.

Замечание: в группах JZ и CH подбор по формальным признакам (название содержит swing/jazz/заданный BPM) притянул 7 полевых записей и немузыкальных файлов из 20 строк; ни один из 10 джазовых треков не является классическим свингом 1930–1940-х по метаданным.

## Использованные источники

- [songbpm — Boogie Wonderland](https://songbpm.com/@earth-wind-fire/boogie-wonderland), [songbpm — Sexy Dancer](https://songbpm.com/@prince/sexy-dancer), [songbpm — Rock Steady](https://songbpm.com/@aretha-franklin/rock-steady), [songbpm — Air Mail Special](https://songbpm.com/@benny-goodman/air-mail-special), [songbpm — Sugar Foot Stomp](https://songbpm.com/@benny-goodman/sugar-foot-stomp), [songbpm — Bouncin' With Bud](https://songbpm.com/@bud-powell/bouncin-with-bud), [songbpm — Shorty George](https://songbpm.com/@count-basie/shorty-george), [songbpm — Groovin' High](https://songbpm.com/@dizzy-gillespie/groovin-high), [songbpm — Take the 'A' Train](https://songbpm.com/@duke-ellington/take-the-a-train), [songbpm — In the Mood](https://songbpm.com/@glenn-miller/in-the-mood), [songbpm — Flying Home](https://songbpm.com/@lionel-hampton/flying-home)
- [getsongbpm — In the Mood](https://getsongbpm.com/song/in-the-mood/BNNDV2), [tunebat — In the Mood](https://tunebat.com/Info/In-the-Mood-Glenn-Miller/21Ttrr0EruSy8UOKFxOjk5), [tunebat — Take the "A" Train](https://tunebat.com/Info/Take-The-A-Train-Duke-Ellington/6UoY35JUYSrw3FIhy1NEB5), [JAAH — For Dancers Only](https://mtg.github.io/JAAH/data/for_dancers_only.html)
- [Freesound 640584](https://freesound.org/people/kevp888/sounds/640584), [Freesound 260105](https://freesound.org/people/joshs/sounds/260105), [Freesound 411080](https://freesound.org/people/shortiefoeva2/sounds/411080), [Commons Olde Timey](https://commons.wikimedia.org/w/index.php?curid=64755491), [Commons Ragtime Betty](https://commons.wikimedia.org/w/index.php?curid=820054), [Commons Swing High, Swing Low (film)](https://commons.wikimedia.org/wiki/File:Swing_High,_Swing_Low_(film).ogg), [Commons Ragtime Betty 1909](https://commons.wikimedia.org/w/index.php?curid=156072966), [Commons Hyperfun](https://commons.wikimedia.org/w/index.php?curid=64735214)
