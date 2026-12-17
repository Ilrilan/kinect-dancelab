# T101g: данные второй редакции подбора музыки

Статус: принято двумя контурами 17.12.2026 (T101h: критик 16 из 16, дефектов нет)
Дата: 2026-12-17
Ведущий проекта (данные, команды инструмента, разбор руками). Код — задачи T101f-T101f6b.

Контракт: `specs/studio/music-pick-change.md`.

## 1. Что сделано

1. Пул `data/motorica/music_pick/pool.tsv` (вне git): 744 строки — Локинг 40, джаз 508, чарльстон 116, свободный стиль 80; 14 столбцов, последний `octaveUp`; строки архива удалены (180 строк, 180 каталогов, 1,1 ГБ). Темпы пересчитаны точным алгоритмом T101f3.
2. Таблица целей `specs/studio/music-pick-targets.tsv`: 47 строк, темпы движения с точностью алгоритма; четыре цели удвоены по проверке субгармоник; «Take the 'A' Train» — 172 по записи.
3. Назначение: `match --targets specs/studio/music-pick-targets.tsv --pool data/motorica/music_pick/pool.tsv --out data/motorica/music_pick/picks.tsv --rejected data/motorica/music_pick/rejected.txt` — «целей: 47, назначено: 47, из них ярус 1: 35, ярус 2: 5, ярус 3: 7, повторно: 0, без кандидата (0)». Правило стиля отсекло 305 треков пула, слабая сила — 80.
4. Разбор руками всех 47 назначений по названию, жанрам и меткам площадки: отклонено 5 треков (раздел 2), назначение повторено.
5. Установка, каталог и проверки — раздел 5.

## 2. Отклонённые при разборе (`data/motorica/music_pick/rejected.txt`)

| Трек | Автор, площадка | Куда был назначен | Причина |
| --- | --- | --- | --- |
| One Love (Only One) | admiralbob77, ccMixter | Bounding with Bud (169,9) | темп автора 58, замер 174: счётчик взял тройное деление медленного блюза (метки chill, blues) |
| Inner Cumulus Universe | speck, ccMixter | Oh Bop Sh'bam (159,7) | темп автора 80, замер 160: инструмент прошёл как ярус 1, потому что двойной пульс выше 250 не считается |
| Welcome to AB Smoke's Jazz Club | Rafiralfiro, Jamendo | Louisiana (98,8) | фоновая музыка для видеоблогов (жанры electronic, nujazz, метка vlog) к чарльстону 1920-х |
| New Orleans Orust | Solxis, Jamendo | Forty and Tight (119,2) | сила темпа 0,36 у порога 0,35, двойной пульс не найден (октава минус 0,0002) |
| Damon Ice - swing guetta riddim | Damon Ice, Jamendo | Groovin' High (95,9) | электронный кроссовер (riddim) вместо джаза |

После отклонения инструмент назначил замены сам: Bounding with Bud — «Swing Dance», Oh Bop Sh'bam — «(Jazz Flamenco) Sol y luna», Louisiana — «SWING IN ORLEANS», Forty and Tight — «Mood Swing», Groovin' High — «Nouillebauten full swing» (смещения по цепочке: Glad Rag Doll, Wabash Blues, Take the 'A' Train).

## 3. Назначение

| Стиль | Танец (песня из имени) | Темп движения, уд/мин | Трек | Автор | Площадка и лицензия | Темп трека | Подгонка, % | Ярус | Проверить на слух |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Локинг | arethafranklinrocksteady | 117.2 | Metallic Funk | Han Sino | Jamendo, CC BY-SA 3.0 | 122.7 | -4.4 | 1 | нет |
| Локинг | princesexydanser | 124.2 | ADRIAN SANCHEZ THONY THOMAS - FURRY FUNK | Adrian Sanchez DJ | Jamendo, CC BY-SA 3.0 | 127.0 | -2.2 | 1 | нет |
| Локинг | boogiewonderland | 131.2 | EL3KTR0 FUNK - ScratchDee | Tony-b | Jamendo, CC BY-SA 3.0 | 129.0 | +1.6 | 1 | нет |
| Локинг | dennisscorpiocoffey | 140.8 | Papy funk | Chriss ONAC | Jamendo, CC BY-SA 3.0 | 140.0 | +0.6 | 1 | нет |
| Локинг | jamesbrownpapasgotabrandnewbag | 163.4 | Groove avec yollon pie funK | GASNOPROD | Jamendo, CC BY 2.0 | 173.7 (удвоенный счёт) | -5.9 | 3 | ярус 3 |
| Джаз | dizzygillespiegroovinghigh | 95.9 | Nouillebauten full swing | Jean La Nouille | Jamendo, CC BY-NC-SA 2.0 | 96.3 | -0.3 | 1 | граница ярусов |
| Джаз | bennygoodmanairmailspecial | 104.7 | Minor Swing | Postartem | Jamendo, CC BY-NC-SA 3.0 | 104.8 | -0.2 | 1 | нет |
| Джаз | jimmyluncefordfordancersonly | 155.1 | FOCUS - jazz organ version | Angus & Friends | Jamendo, CC BY-ND 3.0 | 155.0 | +0.1 | 1 | быстрый танец |
| Джаз | dizzygillespieohbopshbam | 159.7 | (Jazz Flamenco) Sol y luna | Jose Gil | Jamendo, CC BY 3.0 | 160.0 | -0.2 | 1 | быстрый танец |
| Джаз | lionelhamptonflyinghome | 161.8 | Un air manouche | Les Kangourous | Jamendo, CC BY-NC-SA 2.0 | 162.3 | -0.3 | 1 | быстрый танец |
| Джаз | glennmillerinthemood | 164.6 | A CASA DI MONTALBANO - old jazz version | Angus & Friends | Jamendo, CC BY-ND 3.0 | 164.8 | -0.1 | 1 | быстрый танец |
| Джаз | budpowellboundingwithbud | 169.8 | Swing Dance | Heinz Neumann | Jamendo, CC BY-NC-ND 3.0 | 163.9 | +3.6 | 1 | быстрый танец |
| Джаз | dukeellingtontaketheatrain | 172.0 | Polished Jazz | Jazzpospolita | Jamendo, CC BY-NC-SA 2.5 | 187.6 | -8.3 | 1 | быстрый танец, цель по записи |
| Джаз | bennygoodmansugarfootstomp | 196.3 | alien swing with birdy | Crazzzy Kurt | Jamendo, CC BY-NC-SA 3.0 | 194.0 (удвоенный счёт) | +1.2 | 3 | ярус 3, быстрый танец |
| Джаз | countbasieshortygeorge | 211.0 | Chichinette Swing | Baking Jazz Power | Jamendo, CC BY-NC-SA 3.0 | 210.2 (удвоенный счёт) | +0.4 | 3 | ярус 3, быстрый танец |
| Чарльстон | royalgardenblues | 86.8 | cool jazz | Misty ld | Jamendo, CC BY-SA 3.0 | 85.8 | +1.1 | 1 | граница ярусов |
| Чарльстон | whitemanpaulandhisorchestraloisiana | 98.8 | SWING IN ORLEANS | JAY MARTINEZ | Jamendo, CC BY-NC-ND 3.0 | 99.9 | -1.1 | 1 | нет |
| Чарльстон | lloydkeatingandhismusicturnontheheat | 103.4 | swing | Delfo zimbone | Jamendo, CC BY-NC-SA 3.0 | 104.0 | -0.5 | 1 | нет |
| Чарльстон | beatlestreetwashboardbandfortyandtight | 119.2 | Mood Swing | John Russell | Jamendo, CC BY-ND 3.0 | 119.3 | -0.1 | 1 | нет |
| Чарльстон | thesavoyorpheansfivefoottwoeyesofblue | 120.9 | Jaunt [Jazz] | Hardcore Scm | Jamendo, CC BY 3.0 | 121.3 | -0.3 | 1 | нет |
| Чарльстон | tedlewisgladragdoll | 159.9 | Jam in jazz-guitar for my friends by Philippe Mangold | Jazz Friends | Jamendo, CC BY-NC-SA 3.0 | 160.1 | -0.1 | 1 | быстрый танец |
| Чарльстон | charlestonchaserswabashblues | 176.1 | Underground Jazz | OSKAR&BRUNO | Jamendo, CC BY-NC-SA 3.0 | 187.7 | -6.2 | 1 | быстрый танец |
| Чарльстон | therythmiceightumthaumthadadada | 196.9 | Fun fun fun | Reiswerk | ccMixter, Attribution Noncommercial (3.0) | 199.8 (удвоенный счёт) | -1.5 | 3 | ярус 3, быстрый танец |
| Чарльстон | therythmiceightkansascitykitty | 200.6 | Puzzle Stomp | Baking Jazz Power | Jamendo, CC BY-NC-SA 3.0 | 187.0 (удвоенный счёт) | +7.3 | 3 | ярус 3, быстрый танец |
| Чарльстон | thesavoyorpheansthecharleston | 210.9 | 17. Sunrise Swing | Michał Jałochowski | Jamendo, CC BY-NC-ND 3.0 | 214.0 | -1.4 | 1 | быстрый танец |
| Свободный стиль | ch15 | 84.0 | 10 Yea ( Hip Hop Mix ) | Hasenchat | Jamendo, CC BY-SA 3.0 | 83.3 | +0.8 | 1 | нет |
| Свободный стиль | ch9 | 99.1 | electo hip hop | Sp6Fik | Jamendo, CC BY-SA 2.0 | 99.0 | +0.1 | 2 | ярус 2 |
| Свободный стиль | ch8 | 99.4 | Karen Hazel(Hip-Hop) | Only Good Noiz | Jamendo, CC BY-SA 3.0 | 100.0 | -0.6 | 2 | ярус 2 |
| Свободный стиль | ch1 | 99.9 | - Dj ViCtOr - Gret Hip Hop ( Album Lento Violento Vol.2 ) 2O13 | Djvictor | Jamendo, CC BY 3.0 | 102.0 | -2.0 | 1 | нет |
| Свободный стиль | ch20 | 101.5 | HIP HOP INDIO | Javier Otamendi | Jamendo, CC BY-SA 3.0 | 100.0 | +1.5 | 2 | ярус 2 |
| Свободный стиль | ch13 | 114.7 | Hip Hop Levels | Hasenchat | Jamendo, CC BY-SA 3.0 | 110.0 | +4.2 | 2 | ярус 2 |
| Свободный стиль | ch5 | 116.9 | Killer Lady - Hip Hop Mix | Hasenchat | Jamendo, CC BY-SA 3.0 | 120.0 | -2.6 | 2 | ярус 2 |
| Свободный стиль | ch6 | 119.2 | hip hop beat 2 | Jay2Rod | Jamendo, CC BY-SA 3.0 | 113.3 | +5.2 | 1 | нет |
| Свободный стиль | ch3 | 120.1 | accidental hip hop | A Social Path | Jamendo, CC BY-SA 3.0 | 125.0 | -3.9 | 1 | нет |
| Свободный стиль | ch0 | 120.5 | 22 Desire ( Female Hip Hop Mix ) | Hasenchat | Jamendo, CC BY-SA 3.0 | 120.0 | +0.4 | 1 | нет |
| Свободный стиль | ch4 | 120.5 | accidental hip hop | A Social Path | Jamendo, CC BY-SA 3.0 | 125.0 | -3.6 | 1 | нет |
| Свободный стиль | ch2 | 120.7 | accidental hip hop | A Social Path | Jamendo, CC BY-SA 3.0 | 125.0 | -3.5 | 1 | нет |
| Свободный стиль | ch28 | 120.8 | Parazitii-Violent(Dj Pymp ACPLA Hip-Hop House Mix) | Dj Pymp | Jamendo, CC BY-SA 2.0 | 129.0 | -6.4 | 1 | нет |
| Свободный стиль | ch16 | 132.1 | Dj Mixer Rap Brasília - (DESTAQUE) R.A.V - Combina Comigo part Hungria Hip Hop e Pacificadores | RapDf | Jamendo, CC BY-SA 3.0 | 134.0 | -1.4 | 1 | нет |
| Свободный стиль | ch19 | 134.4 | What i Wanted - Hip Hop Mix | Hasenchat | Jamendo, CC BY-SA 3.0 | 133.3 | +0.9 | 1 | нет |
| Свободный стиль | ch17 | 137.5 | HiP HoP' N dUbiNg | PhOniAndFlOrE | Jamendo, CC BY-SA 3.0 | 138.0 | -0.3 | 1 | нет |
| Свободный стиль | ch29 | 151.3 | hip hop souljahz feat. maxi_k/p2op | mr mamadou | Jamendo, CC BY-SA 3.0 | 160.0 | -5.5 | 1 | нет |
| Свободный стиль | ch30 | 151.5 | hip hop souljahz feat. maxi_k/p2op | mr mamadou | Jamendo, CC BY-SA 3.0 | 160.0 | -5.3 | 1 | нет |
| Свободный стиль | ch10 | 155.4 | Dance with me to Hip Hop | Hasenchat | Jamendo, CC BY-SA 3.0 | 154.8 | +0.4 | 1 | нет |
| Свободный стиль | ch22 | 161.4 | Ils me rendent dingue - Hip Hop style | Hip HOP Consient | Jamendo, CC BY-SA 3.0 | 168.0 (удвоенный счёт) | -4.0 | 3 | ярус 3 |
| Свободный стиль | ch24 | 163.6 | Hip-Hop 1 | Deff Syndicate | Jamendo, CC BY 3.0 | 168.0 (удвоенный счёт) | -2.6 | 3 | ярус 3 |
| Свободный стиль | ch14 | 165.7 | 19 Tuba ( Hip Hop Mix ) | Hasenchat | Jamendo, CC BY-SA 3.0 | 160.0 | +3.6 | 1 | нет |

всего: 47; проверить на слух: 23 (из них ярусы 2 и 3: 12)

## 4. Проверить на слух (23 танца)

Инструмент пометил ярусами 2 и 3 треки, у которых счёт музыки можно понять двумя способами; руками добавлены быстрые танцы джаза и чарльстона от 150 ударов в минуту (медленная пьеса с частым пульсом может пройти как ярус 1), два танца на границе ярусов (октава 0,59 и 0,59) и «Take the 'A' Train» (цель взята по записи, оценка движения 240 не кратна ей).

Счёт музыки неоднозначен (ярусы 2 и 3, 12 танцев): Um Tha Um Tha Da Da Da («Fun fun fun»), Kansas City Kitty («Puzzle Stomp»), Sugar Foot Stomp («alien swing with birdy»), Shorty George («Chichinette Swing»), Papa's Got a Brand New Bag («Groove avec yollon pie funK»), свободный стиль ch22, ch24 (ярус 3); ch9 («electo hip hop»), ch8 («Karen Hazel (Hip-Hop)»), ch20 («HIP HOP INDIO»), ch13 («Hip Hop Levels»), ch5 («Killer Lady - Hip Hop Mix») (ярус 2).

Быстрый танец джаза или чарльстона (9): For Dancers Only, Oh Bop Sh'bam, Flying Home, In the Mood, Take the 'A' Train, Bounding with Bud (джаз); Wabash Blues, Glad Rag Doll, The Charleston (чарльстон).

Граница ярусов (2): Royal Garden Blues («cool jazz»), Groovin' High («Nouillebauten full swing»).

Что проверять: музыка ведёт танец или мешает; счёт не кажется вдвое медленнее или быстрее движения; характер трека подходит стилю. Неподходящий трек отклоняется одной строкой в `rejected.txt`, повторяются `match` и `apply` (пересобираются только изменившиеся треки, около минуты на трек).

## 5. Установка, каталог, проверки

Установка (13:02-13:20 МСК): первый прогон `apply` на старом коде — «назначено: 47, скопировано: 3, подогнано: 44, нет файла трека: 0, не подогнано: 0», код 0, 52 минуты (около минуты на трек). Второй прогон после пятого отклонения (новый код, «без изменений»): пересобраны 5 вместо 1 — у mp3 длина в `pool.tsv` расходится с раскодированной на десятые доли секунды (Um Tha Um Tha Da Da Da: 203,75 против 203,47), у копий ожидание считалось с делением на factor; исправлено в T101f6c. Третий прогон (13:20): «без изменений: 47», пересборок нет, код 0, несколько секунд.

Кредиты `specs/player/music-pick.tsv` (12 столбцов): 47 строк, танцы не повторляются, все 47 файлов на месте. Площадки: Jamendo 46, ccMixter 1. Лицензии: CC BY 5, CC BY-SA 25, CC BY-ND 3, CC BY-NC-SA 10, CC BY-NC-ND 3, CC BY-NC 1. Ярусы: 1 — 35, 2 — 5, 3 — 7; удвоенный счёт у 7. Подгонка: от минус 8,3 до плюс 7,3 процента; без подгонки 3, замедлено 29, ускорено 15.

Каталог `specs/player/game-catalog-motorica.txt` перегенерирован (`motorica_export.py --catalog`, код 0): «танцев 121, с музыкой 121 (датасет 74, подбор 47)»; сверка с версией в git: 78 строк без изменений (74 танца и 4 строки шапки), у 47 подобранных токен `music=data/motorica/music_pick/<seq>.wav` и название трека из кредитов, расхождений нет.

Сборка `dotnet build DanceLab.sln`: 0 предупреждений, 0 ошибок. Тесты `dotnet test DanceLab.sln`: 275 из 275 (View 56, Core 167, Capture 45, Voice 7; Core был 151, прибавились 16 тестов истории попыток T103a-T103a2). Регрессия каталога `--ui game --regress catalog --no-sensor`: первые три прогона дали 16 из 17 — падала проверка «полный танец открывается на карточке записи не дольше двух секунд» (3,15; 3,18; 2,03 секунды против 0,86-1,39 ночью): после сборок исполнителей оставались 14 процессов `dotnet.exe` (серверы сборки и компилятора). После `dotnet build-server shutdown` — 17 из 17, открытие 1,75 секунды. Правило для регрессий с проверками времени: перед прогоном останавливать серверы сборки.


## 6. Находки

- У ccMixter в метаданных трека есть темп, указанный автором (`bpm` в `source.json`). Из 36 треков ccMixter в пуле у 31 есть метка; с замером в пределах 2 процентов совпали 17, у 14 счётчик взял другую долю (вдвое ниже автора — 4, вдвое выше — 5, втрое — 1, иначе — 4). Два трека с расхождением в 2 и 3 раза отклонены (раздел 2).
- Метки скорости Jamendo (`speed_low` … `speed_veryhigh`) ничего не говорят о темпе: у каждого класса медиана измеренного темпа равна 120.
- Слепое место ярусов: у трека с основным темпом от 125 двойной пульс не считается (выше 250), медленная пьеса с частым мелким пульсом проходит как ярус 1. Такие назначения вносятся в список «проверить на слух» руками (S5a).
- Подгонка темпа — самое медленное место: 180 секунд звука обрабатываются 49 секунд (`pedalboard.time_stretch`), чтение файла — 0,04 секунды. Поэтому `apply` получил режим «без изменений» (T101f6): пересобираются только изменившиеся треки.
- В инструменте `apply` аргумент файла кредитов был зашит в константу; теперь есть `--credits` (T101f6), команду можно проверять на черновых данных.
