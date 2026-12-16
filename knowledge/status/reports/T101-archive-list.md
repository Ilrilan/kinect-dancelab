C:\work\dancelab\data\motorica\music_pick\archive-list.tsv

# T101 — список сторон 78 об/мин из archive.org (georgeblood, 1917-1925)

Список: `data/motorica/music_pick/archive-list.tsv` (UTF-8, заголовок + 60 строк, все стороны первого эшелона 195-330 с). Скрипты — Node в `$TEMP/pg_longdance/archive/`, кэш ответов — `$TEMP/pg_longdance/archive-cache/` (User-Agent DanceLab-music-pick/1.0, пауза ≥0,52 с между запросами).

## Числа по запросам и фильтрам

Поиск по исполнителям, 5 батчей (`collection:georgeblood AND date:[1917-01-01 TO 1925-12-31] AND (creator:… OR …)`), найдено / скачано страницами / осталось после предфильтра поиска:

| Батч (исполнители) | Найдено | Скачано | После предфильтра |
|---|---|---|---|
| Original Dixieland … Paul Whiteman (9 имён) | 211 | 211 | 211 |
| Benson Orchestra … Jean Goldkette (9) | 157 | 157 | 157 |
| Art Landry … Richard M. Jones (9) | 52 | 52 | 52 |
| Erskine Tate … Phil Ohman (9) | 7 | 7 | 7 |
| George Olsen … Cotton Pickers (9) | 210 | 210 | 210 |
| Итого | 637 | 637 | 637, уникальных идентификаторов 609 |

Поле `length` в поисковой выдаче отсутствовало — предфильтр длины на этапе поиска не отсёк ничего (0), год отсёк 0 (диапазон дат уже в запросе).

Метаданные: запланировано к загрузке 467 (после лимита «не более 60 кандидатов на исполнителя»; 142 кандидата за лимитом: Original Memphis Five 31, Vincent Lopez 43, Yerkes 68). Загружено 467 из 467, ошибок 0.

Отсев при разборе метаданных (правила брифа):

- нет года в `metadata.date`: 0; год вне 1917-1925: 0;
- файлов VBR MP3: 0 или >1: 0 случаев;
- длина MP3 вне 165-330 с: 18;
- запрещённые слова в названии/темах/жанре/примечаниях: 53 стороны (54 вхождения): waltz 36, song 7, hawaiian 2, comedy 2, march 2, ukulele 2, opera 1, vocal 1, singer 1 (одна сторона с двумя словами);
- осталось: 396 сторон — первый эшелон (195-330 с) 107, второй (165-194 с) 289.

Список: взяты 60 лучших, весь список заполнил первый эшелон (второй не понадобился). Запрос по темам (`subject:"Fox-Trot"` / jazz / charleston / "Dance music") не выполнялся: первый эшелон дал 107 ≥ 30. Проверка речи (.asr.srt) для первых 25 строк: файл есть у 7 (все скачаны, ошибок нет), нет у 18 — прочерк; меньше 20 слов у 4 (вероятно инструментал); больше 20 слов у 3 — из них 2 явные вокальные, см. «Сомнительное». Для строк 26-60 проверка речи не делалась (по брифу только первые 25).

## Список (60 сторон, все первый эшелон)

| Эш. | Длина | Год | Название | Исполнитель (создатели) | Издатель | Слова |
|---|---|---|---|---|---|---|
| 1 | 3:19 | 1923 | Tears | King Oliver's Jazz Band; Hardin; Armstr… | Hot Record Society | — |
| 1 | 3:19 | 1924 | The Meanest Kind O'Blues | Fletcher Henderson and His Orchestra; J… | Vocalion | — |
| 1 | 3:19 | 1924 | NAUGHTY MAN (Picaron) | Fletcher Henderson and his Orchestra; R… | Vocalion | 14 (вер. инстр.) |
| 1 | 4:03 | 1923 | Linger Awhile | Fletcher Henderson and His Orchestra; H… | Edison | — |
| 1 | 3:24 | 1923 | YOUR TIME NOW ('Twill Be Mine After a While) | LENA WILSON; Fletcher Henderson; WILLIA… | Vocalion | 246 |
| 1 | 3:23 | 1923 | Someone Else Will Take Your Place | Alberta Hunter; Fletcher Henderson; Dav… | Paramount | 210 |
| 1 | 3:21 | 1922 | LONESOME MAMA BLUES | ORIGINAL MEMPHIS FIVE; Billie Brown | Regal | — |
| 1 | 3:24 | 1922 | Lonesome Mama Blues | Original Memphis Five; Billie Brown | Banner | — |
| 1 | 3:22 | 1924 | Blue Grass Blues | Original Memphis Five; Schoebel | Pathe Actuelle | — |
| 1 | 3:21 | 1922 | Four O'Clock Blues | Original Memphis Five; Dunn; Harsley | Grey Gull | — |
| 1 | 3:16 | 1923 | House of David Blues | Original Memphis Five; Schoebel; Meyers… | Regal | — |
| 1 | 3:16 | 1922 | I Wish I Could Shimmy Like My Sister Kate | Original Memphis Five; Clarence Williams | Regal | — |
| 1 | 3:22 | 1923 | I AIN'T NEVER HAD NOBODY CRAZY OVER ME | ORIGINAL MEMPHIS FIVE; Roth; Stein; Dur… | Bell | — |
| 1 | 3:19 | 1924 | Somebody Stole My Gal | Original Memphis Five; Wood | Perfect | — |
| 1 | 3:18 | 1922 | BEE'S KNEES | The Original Memphis Five; Lopez and Le… | Banner | 14 (вер. инстр.) |
| 1 | 3:18 | 1922 | I'M GOING AWAY TO WEAR YOU OFF MY MIND | ORIGINAL MEMPHIS FIVE; Warren Smith; Ll… | Triangle | — |
| 1 | 3:17 | 1922 | I'M GOING AWAY TO WEAR YOU OFF MY MIND | ORIGINAL MEMPHIS FIVE; Warren Smith; Ll… | Puritan | — |
| 1 | 3:16 | 1922 | I'M GOING AWAY TO WEAR YOU OFF MY MIND | ORIGINAL MEMPHIS FIVE; Warren Smith; Ll… | Puritan | — |
| 1 | 3:22 | 1924 | Oh Baby (Don't Say No-Say Maybe) | Original Memphis Five; De Sylva; Donald… | Perfect | — |
| 1 | 3:22 | 1924 | Sioux City Sue | Original Memphis Five; Napolean; Signor… | Pathe Actuelle | 4 (вер. инстр.) |
| 1 | 3:22 | 1924 | Somebody Stole My Gal | Original Memphis Five; Wood | Perfect | — |
| 1 | 3:19 | 1922 | Bee's Knees | The Original Memphis Five; Lopez and Le… | Banner | 50 |
| 1 | 3:18 | 1923 | Memphis Glide | Original Memphis Five; Signorelli; Napo… | Perfect | 3 (вер. инстр.) |
| 1 | 3:17 | 1922 | Got To Cool My Doggies Now | Original Memphis Five; Schaefer; Thomps… | Perfect | — |
| 1 | 4:39 | 1924 | IT HAD TO BE YOU | HARRY RADERMAN'S DANCE ORCHESTRA; Gus K… | Edison | — |
| 1 | 3:48 | 1924 | SOME OTHER DAY (SOME OTHER GIRL) | GREEN BROS. NOVELTY BAND; Gus Kahn & Is… | Edison | — |
| 1 | 4:49 | 1924 | It Had to Be You | Harry Raderman's Dance Orchestra; Gus K… | Edison | — |
| 1 | 4:07 | 1922 | On The Alamo | Harry Raderman's Orchestra; Isham Jones | Edison | — |
| 1 | 3:56 | 1925 | I'll See You In My Dreams | Ace Brigode and His 14 Virginians; Gus… | Edison | — |
| 1 | 3:55 | 1925 | GOTTA GETTA GIRL | QUIXY FOUR; Gus Kahn & Isham Jones | Edison | — |
| 1 | 3:55 | 1922 | On The Alamo | Isham Jones; Harry Raderman's Orchestra | Edison | — |
| 1 | 3:49 | 1924 | Shanghai Lullaby | Broadway Dance Orchestra; Isham Jones | Edison | — |
| 1 | 3:24 | 1924 | I'LL SEE YOU IN MY DREAMS | MARIE WILSON; Gus Kahn; Isham Jones | Silvertone | — |
| 1 | 3:24 | 1924 | WHY COULDN'T IT BE POOR LITTLE ME | MARIE WILSON; Gus Kahn; Isham Jones | Silvertone | — |
| 1 | 3:16 | 1924 | NEVER AGAIN | Golden Gate Orchestra; Gus Kahn and Ish… | Broadway | — |
| 1 | 3:19 | 1922 | Ka-Lu-A-Blue Danube Blues | Paul Whiteman and His Orchestra; Jerome… | His Master's Voice | — |
| 1 | 3:23 | 1922 | You Remind Me of My Mother | Paul Whiteman and His Orchestra; Cohan | His Master's Voice | — |
| 1 | 3:18 | 1923 | Chicago | Paul Whiteman and his Orchestra; FRED F… | Zonophone | — |
| 1 | 3:15 | 1922 | Carolina in the Morning | Paul Whiteman and His Orchestra; Donald… | His Master's Voice | — |
| 1 | 4:17 | 1924 | When the One You Love Loves You | The Top Notchers; Charles Hart; Cliff F… | Edison | — |
| 1 | 3:28 | 1923 | Wonderful One | Elizabeth Spencer; Paul Whiteman and Fe… | Edison | — |
| 1 | 3:23 | 1920 | Whispering | Paul Whiteman and His Ambassador Orches… | His Master's Voice | — |
| 1 | 3:18 | 1923 | Don't bring me Posies | The Benson Orchestra of Chicago; FRED R… | Zonophone | — |
| 1 | 3:23 | 1921 | I love you Sunday | The Benson Orchestra of Chicago; Straig… | His Master's Voice | — |
| 1 | 4:12 | 1922 | CALIFORNIA | VINCENT LOPEZ ORCHESTRA; Friend; Conrad | Edison Re-Creation | — |
| 1 | 3:47 | 1922 | I'LL DREAM OF YOU | VINCENT LOPEZ ORCHESTRA; A. Vecsey | Edison Re-Creation | — |
| 1 | 3:34 | 1922 | None legible | VINCENT LOPEZ AND HIS HOTEL PENNSYLVANI… | Okeh | — |
| 1 | 3:28 | 1923 | COVERED WAGON DAYS | VINCENT LOPEZ AND HIS HOTEL PENNSYLVANI… | Okeh | — |
| 1 | 3:26 | 1925 | O! KATHARINA | VINCENT LOPEZ AND HIS HOTEL PENNSYLVANI… | Parlophone | — |
| 1 | 3:24 | 1922 | ANITRA'S DANCE | VINCENT LOPEZ AND HIS HOTEL PENNSYLVANI… | Okeh | — |
| 1 | 3:23 | 1922 | DIXIE HIGHWAY | VINCENT LOPEZ AND HIS HOTEL PENNSYLVANI… | Okeh | — |
| 1 | 3:20 | 1922 | DIXIE HIGHWAY | VINCENT LOPEZ AND HIS HOTEL PENNSYLVANI… | Okeh | — |
| 1 | 3:20 | 1923 | LITTLE OLD NEW YORK (BELLA NUEVA YORK DE OTRO… | VINCENT LOPEZ AND HIS HOTEL PENNSYLVANI… | Okeh | — |
| 1 | 3:18 | 1922 | LA PALOMA (THE DOVE) | VINCENT LOPEZ AND HIS HOTEL PENNSYLVANI… | Okeh | — |
| 1 | 3:18 | 1924 | LAZY (PEREZOSO) | VINCENT LOPEZ AND HIS HOTEL PENNSYLVANI… | Okeh | — |
| 1 | 3:18 | 1925 | LONESOME (Gee, I'm awf'l lonesome) | VINCENT LOPEZ AND HIS HOTEL PENNSYLVANI… | Parlophone | — |
| 1 | 3:15 | 1923 | NO, NO, NORA | VINCENT LOPEZ AND HIS HOTEL PENNSYLVANI… | Okeh | — |
| 1 | 4:12 | 1922 | California | Vincent Lopez Orchestra; Friend; Conrad | Edison | — |
| 1 | 4:06 | 1922 | Happy Days | Vincent Lopez Orchestra; H. Williams &… | Edison | — |
| 1 | 4:01 | 1922 | I'm Just Wild About Harry | Vincent Lopez Orchestra; N. Sissle; E.… | Edison | — |

Названия и создатели в таблице укорочены для компактности; полные значения — в TSV. Состав списка по оркестрам: Original Memphis Five 17, Vincent Lopez 16, Isham Jones-кредиты 10, Paul Whiteman 6, Fletcher Henderson 4, King Oliver 1, Benson Orchestra 2, остальные — строки с композиторским кредитом Isham Jones.

## Сомнительное

1. **Вокальные, подтверждённые распознанной речью**: YOUR TIME NOW — Lena Wilson (246 слов) и Someone Else Will Take Your Place — Alberta Hunter (210 слов). В метаданных нет слов-маркеров вокала, поэтому по правилам прошли; по речи это песни с вокалом. Слушать/выкидывать — решение владельца.
2. **Вероятные вокальные без файла речи**: MARIE WILSON ×2 (Silvertone, 1924 — она вокалистка у Isham Jones), The Top Notchers / Charles Hart (тенор), Elizabeth Spencer (сопрано) — Wonderful One, Original Memphis Five + Durante (I AIN'T NEVER…), сторона с Warren Smith. Метаданные georgeblood часто не помечают вокал, фильтр по словам их не ловит.
3. **Композиторский кредит вместо исполнителя**: строки Harry Raderman's Dance/Orchestra, Green Bros. Novelty Band, Ace Brigode, QUIXY FOUR, Broadway Dance Orchestra, Marie Wilson попали в сортировку под Isham Jones — он там композитор в поле creator, не исполнитель. Golden Gate Orchestra — псевдоним California Ramblers (фактически из списка).
4. **Дубли выступлений на разных лейблах**: ~10 пар (I'M GOING AWAY… ×3, Somebody Stole My Gal ×2, Bee's Knees ×2, It Had to Be You ×2, On The Alamo ×2, I'LL SEE YOU IN MY DREAMS ×2, DIXIE HIGHWAY ×2, California ×2) — это разные пластинки одной записи/вещания; при прослушивании можно брать по одной.
5. **ANITRA'S DANCE** (Григ) у Лопеса — классическая пьеса в танцевальной аранжировке; слово classical в метаданных отсутствовало, правило не сработало.
6. **None legible** (Лопес, Okeh 1922) — название в метаданных не читается.

## Не подтвердилось

- **Запрос по темам** (`subject:"Fox-Trot"` / jazz / charleston / "Dance music") не выполнялся: порог «меньше 30 сторон нужной длины» не достигнут (первый эшелон 107).
- **Ксилофон**: сомнительных по ксилофону 0 — правило не сработало ни разу.
- **Yerkes не попал в список вообще**: у него 68+ кандидатов, все за лимитом «60 на исполнителя» (не просмотрены). Также не просмотрены: Original Memphis Five 31, Vincent Lopez 43 кандидата.
- **Доля инструменталов в строках 26-60 неизвестна**: проверка речи по брифу делалась только для первых 25; у 18 из первых 25 файла `.asr.srt` нет — речь не проверить.
- **Полноты покрытия исполнителей нет**: у ~30 имён из списка (Duke Ellington, Bennie Moten, Johnny Dodds, Sidney Bechet, Jelly Roll Morton и др.) в диапазоне 1917-1925 нашлось мало или 0 сторон — либо они тогда ещё не записывались, либо их записи лежат в других коллекциях архива, а не в georgeblood.
- **Длина сторон по поиску не проверялась** — поля length в выдаче не было; все отсечения по длине (18) сделаны по метаданным элемента.
