# Реестр длинных танцев

Дата составления: 2026-12-16. Задание владельца, дословно: «Дальше сразу проработай и подготовь подключение длинных танцев - составь их реестр, проверь где есть записи с видео танцора а где (другие датасеты) будут только анимированные призраки эталона».

Реестр собран скриптом по данным на диске (вне git): список движений AIST++, имена файлов ключевых точек и видео, длительности из заголовков видео и музыки, сводка FineDance `data/finedance/summary.csv`, имена и индекс Motorica. Обзор датасетов целиком: [long-dance-datasets.md](long-dance-datasets.md); правила работы с ними: [specs/datasets.md](../specs/datasets.md).

## Сводка

| Источник | Что это | Записей | Длина | Видео танцора | Движение | Музыка | Готовность |
| --- | --- | --- | --- | --- | --- | --- | --- |
| AIST++, базовые связки (sBM) | короткая связка на 16 счётов; в AIST++ каждую связку танцуют двое из 30 танцоров, пара снята в среднем в 10 ракурсах | 120 пар «танцор плюс связка» с движением (всего в AIST++ 120 пар: 60 связок × по 2 танцора) | 7.1-12.0 с | 9 дублей каждого размеченного ракурса | SMPL, 60 кадр/с | короткий проход в начале музыкальной пьесы (29.5-63.0 с), связка занимает около 24 процентов пьесы | подключены: 30 записей в наборе пробы |
| AIST++, продвинутые связки (sFM) | связка на 64 счёта, по шесть на жанр, каждую танцуют около трёх танцоров | 178 пар «танцор плюс связка» (из них 27 с движением) | 28.4-48.0 с | 9 дублей каждого размеченного ракурса | SMPL для 27 пар, для остальных 3D-ключевые точки | почти вся музыкальная пьеса (29.5-63.0 с), связка занимает около 94 процентов пьесы | подключены 30 записей (по три типа на жанр); остальные добавляются тем же путём |
| FineDance | полноценный сольный танец под песню | 203 танца на 181 песню, 18 пар стилей | 17-393 с, медиана 130 с | нет | захват движения, SMPL-H, 30 кадр/с | своя песня, расхождение больше секунды в 7 парах | нужен импортёр в каноническую позу |
| Motorica Dance | полноценный сольный танец под песню | 121 танец, 8 стилей | 27-415 с, медиана 159 с | нет | захват движения, BVH, 120 кадр/с | 84 танца с музыкой (74 по имени, 10 по номеру без подтверждения), 37 без музыки | нужны разборщик BVH и сверка синхронизации музыки |
| Полная база AIST (Showcase, Battle, Cypher) | длинные выступления, несколько танцоров сменяют друг друга | по странице базы: Showcase 96 счётов в среднем 75 с, Battle около 4 минут, Cypher около 10 минут | 75 с - 10 мин | 9, 5 и 3 камеры | не размечено | своя | не готово: нет движения, доступ по заявке, парные и групповые вне рамок |

Видео танцора есть только у AIST++. Продвинутые связки AIST++ — единственное «подлиннее с видео»: связка на 64 счёта почти на всю короткую музыкальную пьесу, полминуты-минуту. Танцы под песню в несколько минут есть только без видео: FineDance и Motorica.

## 1. AIST++: связки с видео

Тип записи задан полем s в имени: sBM базовая, sFM продвинутая. Базовая и продвинутая связки с одним номером (mXX0-mXX5) идут под одну и ту же музыкальную пьесу: базовая — короткий проход в её начале, продвинутая — почти вся пьеса.

### Базовые связки

В AIST++ 1199 последовательностей базовых связок (с ракурсами), 120 пар «танцор плюс связка», 60 связок (по 6 на жанр), 30 танцоров: каждую связку танцуют двое, каждая пара снята в среднем в 10 ракурсах. С движением у нас 118 пар (383 последовательностей с ракурсами).

| Жанр | Связок | Пар с движением | Длина видео, с | Песен | Длина песен, с |
| --- | --- | --- | --- | --- | --- |
| JB Балетный джаз | 6 | 12 | 7.4-12.01 | 6 | 29.5-63.0 |
| BR Брейк | 6 | 12 | 7.4-12.01 | 6 | 34.0-54.0 |
| WA Ваак | 6 | 11 | 7.4-12.01 | 6 | 29.5-51.0 |
| JS Стрит-джаз | 6 | 12 | 7.4-12.01 | 6 | 29.5-51.0 |
| KR Крамп | 6 | 11 | 7.4-12.01 | 6 | 29.5-48.0 |
| LH Хип-хоп LA | 6 | 12 | 7.4-12.01 | 6 | 31.4-48.0 |
| LO Локинг | 6 | 12 | 7.4-12.01 | 6 | 31.4-51.0 |
| PO Поп | 6 | 12 | 7.4-12.01 | 6 | 29.5-51.0 |
| MH Мид хип-хоп | 6 | 12 | 7.4-12.01 | 6 | 29.5-51.0 |
| HO Хаус | 6 | 12 | 7.1-8.74 | 6 | 29.5-54.5 |
| Всего | 60 | 118 | 7.1-12.01 | 60 | 29.5-63.0 |

Набор пробы игры (`specs/player/trial-set.txt`): 60 записей, по три базовых и три продвинутых на жанр; 40 записей построены из SMPL (30 базовых и 10 продвинутых), 20 продвинутых из ключевых точек (правило отбора 2026-11-24 в комментарии к файлу набора). 61 пара файлов в `data/derived/trial`.

### Продвинутые связки с движением

В полном AIST++ 209 последовательностей продвинутых связок (с ракурсами), 178 пар «танцор плюс связка», 60 связок. Движение (SMPL) опубликовано для 28 последовательностей, это 27 пар: по одной связке на жанр, каждую показывают от одного до трёх танцоров. Длина у связки фиксированная, у всех танцоров одна и та же.

| Жанр | Связка | Танцоры | Длина видео, с | Песня, с | Видео на диске |
| --- | --- | --- | --- | --- |
| JB Балетный джаз | mJB5 | d07 | 29.53 | 29.5 | 06 |
| JB Балетный джаз | mJB5 | d08 | 29.53 | 29.5 | 13, 14 |
| JB Балетный джаз | mJB5 | d09 | 29.53 | 29.5 | 20 |
| BR Брейк | mBR0 | d04 | 47.98 | 54.0 | 01 |
| WA Ваак | mWA0 | d25 | 47.98 | 51.0 | 01 |
| WA Ваак | mWA0 | d26 | 47.98 | 51.0 | 08 |
| WA Ваак | mWA0 | d27 | 47.98 | 51.0 | 15 |
| JS Стрит-джаз | mJS3 | d01 | 34.90 | 36.0 | 04 |
| JS Стрит-джаз | mJS3 | d02 | 34.90 | 36.0 | 04 |
| JS Стрит-джаз | mJS3 | d03 | 34.90 | 36.0 | 04 |
| KR Крамп | mKR2 | d28 | 38.38 | 48.0 | 03 |
| KR Крамп | mKR2 | d29 | 38.38 | 48.0 | 10 |
| KR Крамп | mKR2 | d30 | 38.38 | 48.0 | 17 |
| LH Хип-хоп LA | mLH4 | d16 | 31.99 | 34.0 | 05 |
| LH Хип-хоп LA | mLH4 | d17 | 31.99 | 34.0 | 12 |
| LH Хип-хоп LA | mLH4 | d18 | 31.99 | 34.0 | 19 |
| LO Локинг | mLO2 | d13 | 38.38 | 40.8 | 03 |
| LO Локинг | mLO2 | d14 | 38.38 | 40.8 | 10 |
| LO Локинг | mLO2 | d15 | 38.38 | 40.8 | 17 |
| PO Поп | mPO1 | d10 | 42.65 | 45.3 | 02 |
| PO Поп | mPO1 | d11 | 42.65 | 45.3 | 09 |
| PO Поп | mPO1 | d12 | 42.65 | 45.3 | 16 |
| MH Мид хип-хоп | mMH3 | d22 | 34.90 | 37.1 | 04 |
| MH Мид хип-хоп | mMH3 | d23 | 34.90 | 37.1 | 11 |
| MH Мид хип-хоп | mMH3 | d24 | 34.90 | 37.1 | 18 |
| HO Хаус | mHO5 | d19 | 28.44 | 32.0 | 06 |
| HO Хаус | mHO5 | d21 | 28.44 | 32.0 | 20 |

Из этих пар в наборе пробы игры стоят по одной на жанр (10 записей), ещё 20 продвинутых записей набора построены из ключевых точек. Остальные пары добавляются действующим импортёром `tools/aist_import/canonical_export.py` тем же путём: имя последовательности с ракурсом, по девять дублей ракурса в `data/aist/video/10M`.

### Продвинутые связки без движения (только 3D-ключевые точки)

Остальные 151 пар «танцор плюс связка» движения не имеют: для них лежат только ключевые точки (`data/aist/extracted/keypoints3d`, все 1408 последовательностей). Каноническая поза из них строится источником `coco` импортёра; 20 таких записей уже подключены; сравнение источников записано в `data/derived/trial_coco_cmp`.

| Жанр | Связок | Пар всего | С движением | Только ключевые точки | Видео на диске, последовательностей |
| --- | --- | --- | --- | --- | --- |
| JB Балетный джаз | 6 | 18 | 3 | 15 | 6 из 21 |
| BR Брейк | 6 | 16 | 1 | 15 | 3 из 21 |
| WA Ваак | 6 | 18 | 3 | 15 | 5 из 21 |
| JS Стрит-джаз | 6 | 18 | 3 | 15 | 5 из 21 |
| KR Крамп | 6 | 18 | 3 | 15 | 5 из 21 |
| LH Хип-хоп LA | 6 | 18 | 3 | 15 | 5 из 21 |
| LO Локинг | 6 | 18 | 3 | 15 | 5 из 21 |
| PO Поп | 6 | 18 | 3 | 15 | 5 из 20 |
| MH Мид хип-хоп | 6 | 18 | 3 | 15 | 5 из 21 |
| HO Хаус | 6 | 18 | 2 | 16 | 4 из 21 |
| Всего | 60 | 178 | 27 | 151 | 48 из 209 |

## 2. FineDance: полноценные танцы без видео

Видео танцора в публикации нет (проверено 2026-12-16 по README и странице проекта): папки `label_json`, `motion`, `music_wav`, `music_npy`. Эталон показывается только анимированным призраком. Формат движения и раскладка по стилям: [long-dance-datasets.md](long-dance-datasets.md).

Танцев 203, песен 181, пар стилей 17. С движением, музыкой и меткой есть все 203. Музыка длиннее или короче движения больше чем на секунду в 7 парах: 041 (186.7 с музыки против 188.6 с движения); 043 (220.0 с музыки против 240.0 с движения); 052 (81.7 с музыки против 77.9 с движения); 053 (223.6 с музыки против 220.4 с движения); 059 (73.6 с музыки против 91.6 с движения); 130 (191.0 с музыки против 173.8 с движения); 131 (191.0 с музыки против 173.8 с движения).

Общие с AIST++ стили: Popping (PO), Hiphop (MH), Locking (LO), Jazz (JB или JS), Breaking (BR). Работа на полу (доля кадров с тазом ниже 0,6 м больше 0,1) выходит из зоны уверенного видения сенсора вертикально стоящего человека.

| № | Песня | Стиль 1 | Стиль 2 | Секунд | Скорость конечностей, м/с | Доля кадров низко | Поездка, м/мин | Музыка |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 001 | feedback | Street | Jazz | 97.6 | 0.73 | 0.00 | 13.9 | совпадает |
| 002 | handclap | Street | Jazz | 103.6 | 0.70 | 0.03 | 12.9 | совпадает |
| 003 | hush | Street | Jazz | 177.6 | 0.60 | 0.00 | 10.7 | совпадает |
| 004 | lllusion | Street | Jazz | 96.3 | 0.64 | 0.01 | 12.7 | совпадает |
| 005 | juelian | Mix | Chinese | 96.1 | 0.60 | 0.00 | 10.1 | совпадает |
| 006 | killthislove | Mix | Korean | 28.2 | 0.61 | 0.00 | 11.3 | совпадает |
| 007 | leyouji | Mix | Chinese | 124.9 | 0.61 | 0.11 | 11.1 | совпадает |
| 008 | MerryCH | Mix | Choreography | 132.0 | 0.63 | 0.03 | 11.3 | совпадает |
| 009 | PhoneYaTikTok | Street | Jazz | 50.0 | 0.70 | 0.04 | 11.1 | совпадает |
| 010 | pink Venom | Street | Jazz | 183.3 | 0.71 | 0.02 | 12.9 | совпадает |
| 011 | wildfire | Street | Jazz | 73.0 | 0.63 | 0.07 | 12.3 | совпадает |
| 012 | zaijianmonika | Street | Jazz | 99.0 | 0.62 | 0.01 | 11.6 | совпадает |
| 013 | PROBLEMA | Street | Jazz | 73.9 | 0.74 | 0.02 | 11.2 | совпадает |
| 014 | let'splayball  | Mix | Korean | 231.3 | 0.92 | 0.02 | 19.2 | совпадает |
| 015 | mohewuting | Mix | Choreography | 136.4 | 0.60 | 0.00 | 14.9 | совпадает |
| 016 | qianye | Mix | Korean | 168.1 | 0.87 | 0.04 | 19.3 | совпадает |
| 017 | qinghuida1998 | Mix | Choreography | 146.0 | 0.56 | 0.08 | 12.7 | совпадает |
| 018 | tebiederen | Mix | Choreography | 169.7 | 0.88 | 0.08 | 21.8 | совпадает |
| 019 | buxiangku | Mix | Korean | 202.0 | 0.88 | 0.23 | 18.4 | совпадает |
| 020 | ineedyou | Mix | Korean | 208.5 | 0.96 | 0.03 | 22.7 | совпадает |
| 021 | dunhuang1 | Classic | DunHuang | 125.6 | 0.79 | 0.01 | 14.5 | совпадает |
| 022 | gudian1 | Classic | ShenYun | 59.8 | 0.67 | 0.00 | 17.4 | совпадает |
| 023 | gudian2 | Classic | ShenYun | 87.4 | 0.57 | 0.18 | 11.8 | совпадает |
| 024 | gudian3 | Classic | ShenYun | 68.4 | 0.79 | 0.02 | 21.0 | совпадает |
| 025 | hantang1 | Classic | HanTang | 136.0 | 0.96 | 0.02 | 26.4 | совпадает |
| 026 | hantang2 | Classic | HanTang | 141.5 | 0.39 | 0.00 | 12.7 | совпадает |
| 027 | hantang3 | Classic | HanTang | 175.4 | 0.82 | 0.23 | 16.4 | совпадает |
| 028 | kunwu1 | Classic | Kun | 179.1 | 0.39 | 0.12 | 12.2 | совпадает |
| 029 | shenyun1 | Classic | ShenYun | 88.7 | 0.47 | 0.15 | 12.2 | совпадает |
| 030 | shenyun2 | Classic | ShenYun | 49.7 | 0.67 | 0.00 | 9.8 | совпадает |
| 031 | shenyun3 | Classic | ShenYun | 49.7 | 0.64 | 0.00 | 15.8 | совпадает |
| 032 | gudian1 | Classic | ShenYun | 122.7 | 0.86 | 0.00 | 19.3 | совпадает |
| 033 | gudian2 | Classic | ShenYun | 118.6 | 0.90 | 0.13 | 19.0 | совпадает |
| 034 | gudian3 | Classic | ShenYun | 170.7 | 0.80 | 0.09 | 17.6 | совпадает |
| 035 | hantang1 | Classic | HanTang | 202.0 | 1.12 | 0.00 | 24.3 | совпадает |
| 036 | hantang2 | Classic | HanTang | 102.2 | 0.63 | 0.20 | 12.3 | совпадает |
| 037 | shenyun1 | Classic | ShenYun | 99.4 | 0.75 | 0.00 | 20.8 | совпадает |
| 038 | shenyun2 | Classic | ShenYun | 132.7 | 0.69 | 0.00 | 19.5 | совпадает |
| 039 | shenyun3 | Classic | ShenYun | 146.1 | 0.61 | 0.00 | 13.7 | совпадает |
| 040 | shenyun4 | Classic | ShenYun | 46.5 | 1.04 | 0.00 | 19.5 | совпадает |
| 041 | lirenwu | Classic | HanTang | 188.6 | 1.47 | 0.01 | 29.3 | расхождение 186.7 с |
| 042 | diexiang | Classic | ShenYun | 135.4 | 0.93 | 0.14 | 16.6 | совпадает |
| 043 | helishu | Classic | ShenYun | 240.0 | 0.95 | 0.00 | 22.3 | расхождение 220.0 с |
| 044 | xiaoyuewu | Classic | HanTang | 162.8 | 0.75 | 0.05 | 15.6 | совпадает |
| 045 | yuzhulin | Folk | Dai | 337.7 | 0.79 | 0.18 | 16.3 | совпадает |
| 046 | baiwujinhong | Classic | ShenYun | 189.8 | 0.99 | 0.04 | 18.1 | совпадает |
| 047 | huaer | Folk | Wei | 251.4 | 1.06 | 0.01 | 18.9 | совпадает |
| 048 | lirenxing | Classic | HanTang | 392.7 | 0.35 | 0.00 | 9.1 | совпадает |
| 049 | shengshi | Classic | HanTang | 197.0 | 0.83 | 0.02 | 17.7 | совпадает |
| 050 | wangxian | Classic | ShenYun | 99.1 | 0.60 | 0.00 | 11.4 | совпадает |
| 051 | xuangupiao | Classic | DunHuang | 130.7 | 0.95 | 0.00 | 14.1 | совпадает |
| 052 | AlphaTeam | Street | Breaking | 77.9 | 1.29 | 0.34 | 22.7 | расхождение 81.7 с |
| 053 | BANGBANGBANG | Mix | Korean | 220.4 | 0.89 | 0.00 | 14.2 | расхождение 223.6 с |
| 054 | Banger | Street | Breaking | 70.0 | 1.34 | 0.21 | 24.2 | совпадает |
| 055 | BeatBox | Street | Popping | 82.1 | 0.74 | 0.00 | 12.1 | совпадает |
| 056 | BigTrouble | Street | Locking | 178.0 | 1.01 | 0.04 | 12.4 | совпадает |
| 057 | Breakers_Revenge | Street | Breaking | 87.9 | 1.36 | 0.31 | 20.3 | совпадает |
| 058 | CantBuyClass | Street | Popping | 74.3 | 0.73 | 0.00 | 11.6 | совпадает |
| 059 | DjPablo | Street | Breaking | 91.6 | 1.39 | 0.25 | 25.0 | расхождение 73.6 с |
| 060 | FreakshowOnTheDanceFloor | Street | Popping | 117.5 | 0.74 | 0.00 | 10.8 | совпадает |
| 061 | GoodTimesEsone | Street | Breaking | 83.8 | 1.29 | 0.06 | 19.8 | совпадает |
| 062 | Its_Jay-Roc | Street | Breaking | 90.6 | 1.14 | 0.18 | 16.5 | совпадает |
| 063 | Just_Begun | Street | Breaking | 92.3 | 1.29 | 0.18 | 26.3 | совпадает |
| 064 | LaLaLatch | Street | Popping | 164.2 | 0.53 | 0.00 | 9.2 | совпадает |
| 065 | Obstruction | Street | Locking | 125.0 | 1.13 | 0.01 | 12.2 | совпадает |
| 066 | One | Street | Breaking | 73.7 | 1.27 | 0.15 | 17.9 | совпадает |
| 067 | PromNite | Street | Popping | 115.6 | 0.48 | 0.01 | 8.3 | совпадает |
| 068 | RunawayBaby | Street | Locking | 142.6 | 1.06 | 0.00 | 16.1 | совпадает |
| 069 | Shizihou | Street | Popping | 114.5 | 0.83 | 0.01 | 11.4 | совпадает |
| 070 | Swoop | Street | Popping | 102.3 | 0.83 | 0.00 | 11.5 | совпадает |
| 071 | Swoop_Locking | Street | Popping | 198.3 | 1.03 | 0.01 | 12.9 | совпадает |
| 072 | ameame | Folk | Miao | 159.1 | 1.07 | 0.00 | 16.0 | совпадает |
| 073 | miaolingqingchen | Folk | Miao | 197.4 | 0.98 | 0.00 | 20.0 | совпадает |
| 074 | miaonv | Folk | Miao | 142.0 | 1.14 | 0.00 | 22.4 | совпадает |
| 075 | miaozufengcai | Folk | Miao | 126.0 | 1.16 | 0.00 | 17.7 | совпадает |
| 076 | miaozuhun | Folk | Miao | 125.7 | 1.11 | 0.00 | 23.7 | совпадает |
| 077 | shanguhuiyang | Folk | Miao | 242.3 | 1.22 | 0.00 | 24.6 | совпадает |
| 078 | daizuzuhe | Folk | Dai | 157.7 | 0.47 | 0.00 | 7.7 | совпадает |
| 079 | miqing | Folk | Wei | 121.0 | 0.83 | 0.00 | 16.1 | совпадает |
| 080 | shuiyueliang | Folk | Dai | 161.9 | 0.77 | 0.00 | 12.5 | совпадает |
| 081 | yueliang | Folk | Dai | 130.2 | 0.73 | 0.01 | 13.5 | совпадает |
| 082 | taozuile_1 | Folk | Dai | 221.3 | 0.76 | 0.00 | 12.0 | совпадает |
| 083 | taozuile_2 | Folk | Dai | 244.0 | 0.59 | 0.00 | 10.1 | совпадает |
| 084 | breaking208 | Street | Breaking | 41.1 | 1.56 | 0.36 | 26.6 | совпадает |
| 085 | breaking209 | Street | Breaking | 38.8 | 1.57 | 0.30 | 33.0 | совпадает |
| 086 | delhiciousLove | Street | Breaking | 45.5 | 1.54 | 0.46 | 26.8 | совпадает |
| 087 | douwuzhiwang | Street | Popping | 126.9 | 0.60 | 0.00 | 12.9 | совпадает |
| 088 | gangsta | Street | Breaking | 40.5 | 1.53 | 0.38 | 28.4 | совпадает |
| 089 | JustFriends | Street | Popping | 68.4 | 0.67 | 0.00 | 14.6 | совпадает |
| 090 | KeepBboy | Street | Breaking | 56.6 | 1.58 | 0.45 | 26.1 | совпадает |
| 091 | popping | Street | Popping | 69.4 | 0.50 | 0.00 | 11.1 | совпадает |
| 092 | WeAreOne2017 | Street | Popping | 62.1 | 0.65 | 0.00 | 14.5 | совпадает |
| 093 | whoispoppingking | Street | Popping | 62.4 | 0.44 | 0.00 | 8.9 | совпадает |
| 094 | chiefRocka | Street | Hiphop | 164.6 | 0.95 | 0.00 | 16.5 | совпадает |
| 095 | GetIntoIt | Street | Hiphop | 115.4 | 1.08 | 0.01 | 14.1 | совпадает |
| 096 | GoCrazy | Street | Hiphop | 177.0 | 0.80 | 0.00 | 12.7 | совпадает |
| 097 | Ikarus | Street | Hiphop | 196.5 | 0.70 | 0.00 | 11.8 | совпадает |
| 098 | sevenFloul | Street | Hiphop | 99.4 | 0.85 | 0.00 | 12.0 | совпадает |
| 099 | Top | Street | Hiphop | 184.1 | 0.61 | 0.01 | 8.0 | совпадает |
| 100 | workit_Explicit | Street | Hiphop | 243.2 | 0.76 | 0.03 | 12.1 | совпадает |
| 101 | YeahUsherLilJon | Street | Hiphop | 247.4 | 0.88 | 0.00 | 12.6 | совпадает |
| 102 | 34_35 | Street | Hiphop | 159.0 | 0.92 | 0.00 | 14.6 | совпадает |
| 103 | workit | Street | Hiphop | 242.0 | 0.76 | 0.03 | 12.1 | совпадает |
| 104 | shuangren1_chenmeiying | Classic | ShenYun | 92.4 | 0.82 | 0.00 | 17.7 | совпадает |
| 105 | shuangren1_tanglanting | Classic | ShenYun | 92.4 | 0.81 | 0.21 | 17.4 | совпадает |
| 106 | shuangren2_chenmeiying | Classic | ShenYun | 129.8 | 0.66 | 0.07 | 16.5 | совпадает |
| 107 | shuangren2_tanglanting | Classic | ShenYun | 129.8 | 0.75 | 0.01 | 17.6 | совпадает |
| 108 | shuangren3_chenmeiying | Classic | ShenYun | 120.2 | 0.73 | 0.06 | 19.1 | совпадает |
| 109 | shuangren3_tanglanting | Classic | ShenYun | 120.2 | 0.70 | 0.00 | 18.5 | совпадает |
| 110 | shuangren4_chenmeiying | Classic | ShenYun | 171.2 | 0.53 | 0.08 | 13.5 | совпадает |
| 111 | shuangren4_tanglanting | Classic | ShenYun | 171.2 | 0.51 | 0.09 | 13.7 | совпадает |
| 112 | shuangren5_chenmeiying | Classic | ShenYun | 254.3 | 0.74 | 0.16 | 21.0 | совпадает |
| 113 | shuangren5_tanglanting | Classic | ShenYun | 254.3 | 0.82 | 0.16 | 20.2 | совпадает |
| 114 | hantang_part1_luozhiyuan | Classic | HanTang | 257.2 | 0.17 | 0.24 | 4.9 | совпадает |
| 115 | hantang_part1_zhoushennan | Classic | HanTang | 257.2 | 0.20 | 0.01 | 6.5 | совпадает |
| 124 | aini_47 | Street | Jazz | 193.5 | 0.79 | 0.00 | 21.8 | совпадает |
| 125 | aini_maiding | Street | Jazz | 193.5 | 0.78 | 0.00 | 17.4 | совпадает |
| 126 | guiqulaixi | Mix | Chinese | 185.0 | 0.54 | 0.00 | 11.3 | совпадает |
| 127 | guiqulaixi | Mix | Chinese | 185.0 | 0.76 | 0.01 | 22.6 | совпадает |
| 128 | qinghuaci | Street | Urban | 220.6 | 0.62 | 0.00 | 15.9 | совпадает |
| 129 | qinghuaci | Street | Urban | 220.6 | 0.73 | 0.04 | 19.6 | совпадает |
| 130 | senorita_47 | jiewu | jazz | 173.8 | 0.67 | 0.00 | 13.6 | расхождение 191.0 с |
| 131 | senorita_maiding | jiewu | jazz | 173.8 | 0.65 | 0.02 | 17.0 | расхождение 191.0 с |
| 132 | shuixingji | Mix | Choreography | 62.5 | 0.75 | 0.00 | 15.7 | совпадает |
| 133 | shuixingji | Mix | Choreography | 62.5 | 0.85 | 0.00 | 22.0 | совпадает |
| 134 | duogaduoye | Folk | Miao | 227.2 | 1.11 | 0.00 | 19.4 | совпадает |
| 135 | duogaduoye | Folk | Miao | 227.2 | 1.07 | 0.00 | 16.4 | совпадает |
| 136 | miaozudonglv | Folk | Miao | 102.3 | 0.84 | 0.00 | 10.6 | совпадает |
| 137 | miaozudonglv | Folk | Miao | 102.3 | 1.02 | 0.00 | 11.1 | совпадает |
| 138 | shiguangzhongdePaMiEr | Folk | Wei | 159.2 | 0.89 | 0.01 | 21.2 | совпадает |
| 139 | shiguangzhongdePaMiEr | Folk | Wei | 159.2 | 0.85 | 0.01 | 18.0 | совпадает |
| 140 | xuanyue01 | Folk | Dai | 234.0 | 0.66 | 0.09 | 17.1 | совпадает |
| 141 | xuanyue01 | Folk | Dai | 234.0 | 0.52 | 0.00 | 11.1 | совпадает |
| 142 | xuanyue02 | Folk | Dai | 193.4 | 0.74 | 0.01 | 22.2 | совпадает |
| 143 | xuanyue02 | Folk | Dai | 193.4 | 0.51 | 0.01 | 13.0 | совпадает |
| 144 | ying | Folk | Wei | 108.4 | 0.58 | 0.00 | 11.8 | совпадает |
| 145 | ying | Folk | Wei | 108.4 | 0.55 | 0.00 | 11.6 | совпадает |
| 146 | zhaiputao | Folk | Wei | 348.9 | 0.90 | 0.18 | 25.5 | совпадает |
| 147 | zhaiputao | Folk | Wei | 348.9 | 0.81 | 0.02 | 18.4 | совпадает |
| 148 | kongquedongnanfei | Classic | ShenYun | 192.0 | 0.69 | 0.09 | 12.5 | совпадает |
| 149 | MeGuestatTu | Mix | Korean | 218.8 | 0.85 | 0.00 | 17.2 | совпадает |
| 150 | play | Street | Jazz | 120.0 | 0.77 | 0.00 | 12.0 | совпадает |
| 151 | xiao | Classic | ShenYun | 56.0 | 1.16 | 0.00 | 17.0 | совпадает |
| 152 | yanyuxingzhou | Classic | ShenYun | 266.5 | 0.67 | 0.00 | 13.6 | совпадает |
| 153 | yihunyisu | Classic | ShenYun | 272.3 | 0.53 | 0.18 | 11.7 | совпадает |
| 154 | zentan | Classic | ShenYun | 115.5 | 0.86 | 0.08 | 17.7 | совпадает |
| 155 | zuoshouzhiyue | Classic | ShenYun | 166.1 | 0.96 | 0.08 | 15.3 | совпадает |
| 156 | A | Street | Popping | 176.7 | 0.67 | 0.02 | 12.9 | совпадает |
| 157 | H | Street | Popping | 165.9 | 0.57 | 0.02 | 10.9 | совпадает |
| 158 | I | Street | Popping | 134.0 | 0.69 | 0.01 | 13.5 | совпадает |
| 159 | K | Street | Popping | 120.0 | 0.57 | 0.00 | 11.0 | совпадает |
| 160 | M | Street | Popping | 198.4 | 0.64 | 0.00 | 11.6 | совпадает |
| 161 | N | Street | Popping | 139.4 | 0.58 | 0.00 | 13.1 | совпадает |
| 162 | O | Street | Popping | 131.4 | 0.53 | 0.04 | 10.8 | совпадает |
| 163 | WhatImHere4 | Street | Popping | 82.5 | 0.62 | 0.00 | 11.8 | совпадает |
| 164 | CocoElvaTia | Street | Hiphop | 177.9 | 1.06 | 0.02 | 21.5 | совпадает |
| 165 | GoCrazy | Street | Hiphop | 175.7 | 0.93 | 0.01 | 18.8 | совпадает |
| 166 | Peaches | Street | Hiphop | 168.7 | 0.95 | 0.00 | 20.4 | совпадает |
| 167 | PlainJaneRemix | Street | Hiphop | 180.7 | 1.06 | 0.01 | 24.0 | совпадает |
| 168 | PraiseTheLord | Street | Hiphop | 200.7 | 1.00 | 0.00 | 22.9 | совпадает |
| 169 | TheMotto | Street | Hiphop | 141.0 | 1.02 | 0.01 | 20.1 | совпадает |
| 170 | meilideshenhua | Classic | ShenYun | 246.4 | 0.64 | 0.01 | 14.3 | совпадает |
| 171 | antifragile | Mix | Korean | 30.4 | 0.84 | 0.00 | 12.4 | совпадает |
| 172 | BitchBetterHaveMyMoney | Mix | Korean | 71.7 | 0.66 | 0.01 | 11.5 | совпадает |
| 173 | bloodline | Mix | Korean | 62.1 | 0.78 | 0.07 | 14.6 | совпадает |
| 174 | ILLELLA | Mix | Korean | 48.0 | 0.66 | 0.00 | 12.7 | совпадает |
| 175 | kickit | Mix | Korean | 35.0 | 0.77 | 0.00 | 15.6 | совпадает |
| 176 | LOCO | Mix | Korean | 192.7 | 0.72 | 0.04 | 15.6 | совпадает |
| 177 | miansha | Street | Hiphop | 27.4 | 0.81 | 0.00 | 11.7 | совпадает |
| 178 | nxde | Mix | Korean | 34.4 | 0.65 | 0.00 | 11.2 | совпадает |
| 179 | pinkvenom | Mix | Korean | 53.8 | 0.82 | 0.00 | 12.7 | совпадает |
| 180 | bloodline | Street | Jazz | 61.7 | 0.85 | 0.04 | 14.2 | совпадает |
| 181 | Donatella | Street | Jazz | 80.4 | 0.69 | 0.37 | 13.0 | совпадает |
| 182 | fiesta | Mix | Korean | 215.7 | 0.85 | 0.11 | 15.7 | совпадает |
| 183 | panorama | Mix | Korean | 221.4 | 0.78 | 0.13 | 14.7 | совпадает |
| 184 | Takemedown | Street | Jazz | 167.4 | 0.78 | 0.05 | 14.6 | совпадает |
| 185 | TakiTaki | Street | Jazz | 61.7 | 0.90 | 0.17 | 15.1 | совпадает |
| 186 | world | Mix | Korean | 61.4 | 0.82 | 0.00 | 13.7 | совпадает |
| 187 | 711 | Street | Jazz | 34.7 | 0.98 | 0.00 | 15.4 | совпадает |
| 188 | BolaRebola | Street | Jazz | 57.5 | 0.87 | 0.01 | 13.0 | совпадает |
| 189 | breakupwithyourgf | Street | Urban | 22.7 | 1.03 | 0.00 | 17.3 | совпадает |
| 190 | BTBT | Mix | Korean | 22.0 | 1.05 | 0.00 | 14.5 | совпадает |
| 191 | cheers | Mix | Korean | 36.0 | 0.96 | 0.00 | 13.5 | совпадает |
| 192 | cheers_part2 | Mix | Korean | 17.4 | 0.81 | 0.00 | 11.9 | совпадает |
| 193 | dreamscometrue | Mix | Korean | 68.4 | 0.83 | 0.06 | 11.4 | совпадает |
| 194 | dumbdumb | Mix | Korean | 65.5 | 0.79 | 0.00 | 8.4 | совпадает |
| 195 | G4L | Street | Urban | 81.7 | 0.85 | 0.08 | 12.3 | совпадает |
| 196 | gunshot | Mix | Korean | 135.4 | 0.82 | 0.09 | 12.2 | совпадает |
| 197 | hot | Mix | Korean | 92.5 | 0.92 | 0.06 | 12.5 | совпадает |
| 198 | idoit4 | Street | Hiphop | 39.0 | 0.85 | 0.00 | 13.8 | совпадает |
| 199 | ILLELLA | Mix | Korean | 48.7 | 0.64 | 0.00 | 10.5 | совпадает |
| 200 | killthislove | Mix | Korean | 186.9 | 0.73 | 0.01 | 10.9 | совпадает |
| 201 | monster | Mix | Korean | 177.0 | 0.66 | 0.01 | 11.3 | совпадает |
| 202 | nextlevel | Mix | Korean | 71.0 | 0.86 | 0.00 | 11.0 | совпадает |
| 203 | positions | Street | Jazz | 44.7 | 0.78 | 0.00 | 11.0 | совпадает |
| 204 | redeye | Street | Urban | 43.0 | 1.09 | 0.00 | 16.3 | совпадает |
| 205 | RingTheAlarm | Mix | Korean | 32.7 | 0.98 | 0.00 | 13.7 | совпадает |
| 206 | Run2U | Mix | Korean | 45.4 | 0.83 | 0.00 | 10.6 | совпадает |
| 207 | suffer | Street | Urban | 40.4 | 0.95 | 0.00 | 13.4 | совпадает |
| 208 | Tomboy | Mix | Korean | 72.7 | 0.63 | 0.03 | 9.6 | совпадает |
| 209 | UhOH | Mix | Korean | 217.0 | 0.71 | 0.03 | 11.8 | совпадает |
| 210 | wadada | Mix | Korean | 69.0 | 0.87 | 0.08 | 12.2 | совпадает |
| 211 | wuluodehuaban | Mix | Korean | 108.7 | 0.61 | 0.33 | 8.8 | совпадает |

## 3. Motorica: полноценные танцы без видео

Видео танцора нет, в репозитории авторов только рендеры стилей на YouTube (проверено 2026-12-16). Эталон показывается только анимированным призраком. Движение в BVH на одном скелете из 51 сустава, 120 кадр/с; 16 суставов канонической позы получаются напрямую.

Соответствие движения и музыки (открытый вопрос specs/datasets.md, измерено 2026-12-16 по именам файлов).

- Совпадает имя без расширения: 74 танца, по одному файлу музыки на танец; заняты все 74 файла музыки. Это Хип-хоп (LH) 31, Поппинг 17, Крампинг 8, Чарльстон 7, Джаз 6, Тэп 4, Локинг 1.
- Совпадает только номер в конце имени при том же стиле и танцоре: 10 танцев (Чарльстон 2, Джаз 4, Локинг 4). Не подтверждено: в имени танца стоит название песни, в имени музыки его нет, а у Локинга четыре танца на разные песни имеют один номер.
- Без музыки: 37 танцев: Свободный стиль целиком (22, музыки к стилю в архиве нет, подтверждено вопросом №1 в репозитории авторов), Чарльстон 8, Джаз 6, Локинг 1.
- Синхронизация не проверена: у пар по имени танец занимает 1.00-1.03 длины музыки (танец идёт почти всю музыку). С какого места музыки начинается танец, по файлам не видно; нужна сверка по ударам.

| Стиль | Танцев | С музыкой по имени | С музыкой по номеру | Без музыки | Длина, с |
| --- | --- | --- | --- | --- | --- |
| gLH Хип-хоп (LA) | 31 | 31 | 0 | 0 | 99.9-234.5 |
| gKR Крампинг | 8 | 8 | 0 | 0 | 26.7-236.2 |
| gPO Поппинг | 17 | 17 | 0 | 0 | 64.7-240.1 |
| gLO Локинг | 6 | 1 | 4 | 1 | 122.6-255.5 |
| gJZ Джаз | 16 | 6 | 4 | 6 | 128.4-278.1 |
| gCH Чарльстон | 17 | 7 | 2 | 8 | 159.9-292.7 |
| gTP Тэп | 4 | 4 | 0 | 0 | 171.1-259.9 |
| gCA Свободный | 22 | 0 | 0 | 22 | 68.0-415.0 |
| Всего | 121 | 74 | 10 | 37 | 26.7-415.0, медиана 177.1 |

| Файл движения (без .bvh) | Стиль | Танцор | Песня в имени | Кадров | Секунд | Музыка |
| --- | --- | --- | --- | --- | --- | --- |
| kthstreet_gLH_sFM_cAll_d01_mLH_ch01_danstrams | Хип-хоп (LA) | d01 | - | 15454 | 128.8 | по имени: kthstreet_gLH_sFM_cAll_d01_mLH_ch01_danstrams (128.8 с) |
| kthstreet_gLH_sFM_cAll_d01_mLH_ch01_feelingsvstech_001 | Хип-хоп (LA) | d01 | feelingsvstech | 25041 | 208.7 | по имени: kthstreet_gLH_sFM_cAll_d01_mLH_ch01_feelingsvstech_001 (208.7 с) |
| kthstreet_gLH_sFM_cAll_d01_mLH_ch01_imhere20_005 | Хип-хоп (LA) | d01 | imhere20 | 18783 | 156.5 | по имени: kthstreet_gLH_sFM_cAll_d01_mLH_ch01_imhere20_005 (156.5 с) |
| kthstreet_gLH_sFM_cAll_d01_mLH_ch01_jesusbreak_001 | Хип-хоп (LA) | d01 | jesusbreak | 17478 | 145.6 | по имени: kthstreet_gLH_sFM_cAll_d01_mLH_ch01_jesusbreak_001 (145.6 с) |
| kthstreet_gLH_sFM_cAll_d01_mLH_ch01_thisisit_001 | Хип-хоп (LA) | d01 | thisisit | 21914 | 182.6 | по имени: kthstreet_gLH_sFM_cAll_d01_mLH_ch01_thisisit_001 (182.6 с) |
| kthstreet_gLH_sFM_cAll_d01_mLH_ch01_vibeness108bpm_001 | Хип-хоп (LA) | d01 | vibeness108bpm | 19734 | 164.4 | по имени: kthstreet_gLH_sFM_cAll_d01_mLH_ch01_vibeness108bpm_001 (164.4 с) |
| kthstreet_gLH_sFM_cAll_d01_mLH_ch01_yougonnaregretit_003 | Хип-хоп (LA) | d01 | yougonnaregretit | 11985 | 99.9 | по имени: kthstreet_gLH_sFM_cAll_d01_mLH_ch01_yougonnaregretit_003 (99.9 с) |
| kthstreet_gLH_sFM_cAll_d01_mLH1_ch01 | Хип-хоп (LA) | d01 | - | 22735 | 189.5 | по имени: kthstreet_gLH_sFM_cAll_d01_mLH1_ch01 (188.6 с) |
| kthstreet_gLH_sFM_cAll_d01_mLH11_ch11 | Хип-хоп (LA) | d01 | - | 24567 | 204.7 | по имени: kthstreet_gLH_sFM_cAll_d01_mLH11_ch11 (203.5 с) |
| kthstreet_gLH_sFM_cAll_d01_mLH12_ch12 | Хип-хоп (LA) | d01 | - | 28133 | 234.4 | по имени: kthstreet_gLH_sFM_cAll_d01_mLH12_ch12 (234.4 с) |
| kthstreet_gLH_sFM_cAll_d01_mLH13_ch13 | Хип-хоп (LA) | d01 | - | 20177 | 168.1 | по имени: kthstreet_gLH_sFM_cAll_d01_mLH13_ch13 (167.3 с) |
| kthstreet_gLH_sFM_cAll_d01_mLH14_ch14 | Хип-хоп (LA) | d01 | - | 28139 | 234.5 | по имени: kthstreet_gLH_sFM_cAll_d01_mLH14_ch14 (232.5 с) |
| kthstreet_gLH_sFM_cAll_d01_mLH15_ch15 | Хип-хоп (LA) | d01 | - | 16523 | 137.7 | по имени: kthstreet_gLH_sFM_cAll_d01_mLH15_ch15 (136.3 с) |
| kthstreet_gLH_sFM_cAll_d01_mLH2_ch02 | Хип-хоп (LA) | d01 | - | 15207 | 126.7 | по имени: kthstreet_gLH_sFM_cAll_d01_mLH2_ch02 (126.7 с) |
| kthstreet_gLH_sFM_cAll_d01_mLH3_ch03 | Хип-хоп (LA) | d01 | - | 22640 | 188.7 | по имени: kthstreet_gLH_sFM_cAll_d01_mLH3_ch03 (188.7 с) |
| kthstreet_gLH_sFM_cAll_d01_mLH4_ch04 | Хип-хоп (LA) | d01 | - | 16354 | 136.3 | по имени: kthstreet_gLH_sFM_cAll_d01_mLH4_ch04 (134.4 с) |
| kthstreet_gLH_sFM_cAll_d01_mLH6_ch06 | Хип-хоп (LA) | d01 | - | 20269 | 168.9 | по имени: kthstreet_gLH_sFM_cAll_d01_mLH6_ch06 (167.4 с) |
| kthstreet_gLH_sFM_cAll_d01_mLH7_ch07 | Хип-хоп (LA) | d01 | - | 21797 | 181.6 | по имени: kthstreet_gLH_sFM_cAll_d01_mLH7_ch07 (181.5 с) |
| kthstreet_gLH_sFM_cAll_d01_mLH8_ch08 | Хип-хоп (LA) | d01 | - | 24307 | 202.6 | по имени: kthstreet_gLH_sFM_cAll_d01_mLH8_ch08 (202.6 с) |
| kthstreet_gLH_sFM_cAll_d01_mLH9_ch09 | Хип-хоп (LA) | d01 | - | 18952 | 157.9 | по имени: kthstreet_gLH_sFM_cAll_d01_mLH9_ch09 (157.9 с) |
| kthstreet_gLH_sFM_cAll_d02_mLH_ch01_basketboll_002 | Хип-хоп (LA) | d02 | basketboll | 20660 | 172.2 | по имени: kthstreet_gLH_sFM_cAll_d02_mLH_ch01_basketboll_002 (172.2 с) |
| kthstreet_gLH_sFM_cAll_d02_mLH_ch01_danstrams_000 | Хип-хоп (LA) | d02 | danstrams | 15441 | 128.7 | по имени: kthstreet_gLH_sFM_cAll_d02_mLH_ch01_danstrams_000 (128.7 с) |
| kthstreet_gLH_sFM_cAll_d02_mLH_ch01_digit_001 | Хип-хоп (LA) | d02 | digit | 26707 | 222.6 | по имени: kthstreet_gLH_sFM_cAll_d02_mLH_ch01_digit_001 (222.5 с) |
| kthstreet_gLH_sFM_cAll_d02_mLH_ch01_glitter_001 | Хип-хоп (LA) | d02 | glitter | 24139 | 201.2 | по имени: kthstreet_gLH_sFM_cAll_d02_mLH_ch01_glitter_001 (201.2 с) |
| kthstreet_gLH_sFM_cAll_d02_mLH_ch01_hitmewobble_001 | Хип-хоп (LA) | d02 | hitmewobble | 18935 | 157.8 | по имени: kthstreet_gLH_sFM_cAll_d02_mLH_ch01_hitmewobble_001 (157.8 с) |
| kthstreet_gLH_sFM_cAll_d02_mLH_ch01_lala_001 | Хип-хоп (LA) | d02 | lala | 23482 | 195.7 | по имени: kthstreet_gLH_sFM_cAll_d02_mLH_ch01_lala_001 (195.7 с) |
| kthstreet_gLH_sFM_cAll_d02_mLH_ch01_luco100bpm_002 | Хип-хоп (LA) | d02 | luco100bpm | 19299 | 160.8 | по имени: kthstreet_gLH_sFM_cAll_d02_mLH_ch01_luco100bpm_002 (160.8 с) |
| kthstreet_gLH_sFM_cAll_d02_mLH_ch01_opdirt_002 | Хип-хоп (LA) | d02 | opdirt | 15255 | 127.1 | по имени: kthstreet_gLH_sFM_cAll_d02_mLH_ch01_opdirt_002 (127.1 с) |
| kthstreet_gLH_sFM_cAll_d02_mLH_ch01_thisisit_001 | Хип-хоп (LA) | d02 | thisisit | 21914 | 182.6 | по имени: kthstreet_gLH_sFM_cAll_d02_mLH_ch01_thisisit_001 (182.6 с) |
| kthstreet_gLH_sFM_cAll_d02_mLH_ch01_yougonnaregretit_002 | Хип-хоп (LA) | d02 | yougonnaregretit | 12011 | 100.1 | по имени: kthstreet_gLH_sFM_cAll_d02_mLH_ch01_yougonnaregretit_002 (100.1 с) |
| kthstreet_gLH_sFM_cAll_d02_mLH_ch01_yourhead108bpm_001 | Хип-хоп (LA) | d02 | yourhead108bpm | 23608 | 196.7 | по имени: kthstreet_gLH_sFM_cAll_d02_mLH_ch01_yourhead108bpm_001 (196.7 с) |
| kthstreet_gKR_sFM_cAll_d01_mKR_ch01_1stafterthecaos_000 | Крампинг | d01 | 1stafterthecaos | 14557 | 121.3 | по имени: kthstreet_gKR_sFM_cAll_d01_mKR_ch01_1stafterthecaos_000 (121.3 с) |
| kthstreet_gKR_sFM_cAll_d01_mKR_ch01_chargedcableupyour_001 | Крампинг | d01 | chargedcableupyour | 14995 | 125.0 | по имени: kthstreet_gKR_sFM_cAll_d01_mKR_ch01_chargedcableupyour_001 (125.0 с) |
| kthstreet_gKR_sFM_cAll_d01_mKR1_ch01 | Крампинг | d01 | - | 19405 | 161.7 | по имени: kthstreet_gKR_sFM_cAll_d01_mKR1_ch01 (161.7 с) |
| kthstreet_gKR_sFM_cAll_d01_mKR3_ch03 | Крампинг | d01 | - | 24150 | 201.2 | по имени: kthstreet_gKR_sFM_cAll_d01_mKR3_ch03 (201.2 с) |
| kthstreet_gKR_sFM_cAll_d01_mKR4_ch04 | Крампинг | d01 | - | 3203 | 26.7 | по имени: kthstreet_gKR_sFM_cAll_d01_mKR4_ch04 (26.7 с) |
| kthstreet_gKR_sFM_cAll_d01_mKR5_ch05 | Крампинг | d01 | - | 19124 | 159.4 | по имени: kthstreet_gKR_sFM_cAll_d01_mKR5_ch05 (159.4 с) |
| kthstreet_gKR_sFM_cAll_d01_mKR6_ch06 | Крампинг | d01 | - | 14558 | 121.3 | по имени: kthstreet_gKR_sFM_cAll_d01_mKR6_ch06 (117.5 с) |
| kthstreet_gKR_sFM_cAll_d01_mKR7_ch07 | Крампинг | d01 | - | 28346 | 236.2 | по имени: kthstreet_gKR_sFM_cAll_d01_mKR7_ch07 (236.2 с) |
| kthstreet_gPO_sFM_cAll_d01_mPO_ch01_bbonthespot_003 | Поппинг | d01 | bbonthespot | 7762 | 64.7 | по имени: kthstreet_gPO_sFM_cAll_d01_mPO_ch01_bbonthespot_003 (64.7 с) |
| kthstreet_gPO_sFM_cAll_d01_mPO_ch01_bombom_002 | Поппинг | d01 | bombom | 14114 | 117.6 | по имени: kthstreet_gPO_sFM_cAll_d01_mPO_ch01_bombom_002 (117.6 с) |
| kthstreet_gPO_sFM_cAll_d01_mPO_ch01_heropop_002 | Поппинг | d01 | heropop | 19393 | 161.6 | по имени: kthstreet_gPO_sFM_cAll_d01_mPO_ch01_heropop_002 (161.6 с) |
| kthstreet_gPO_sFM_cAll_d01_mPO_ch01_justus2_001 | Поппинг | d01 | justus2 | 28668 | 238.9 | по имени: kthstreet_gPO_sFM_cAll_d01_mPO_ch01_justus2_001 (238.9 с) |
| kthstreet_gPO_sFM_cAll_d01_mPO_ch01_luco100bpm_001 | Поппинг | d01 | luco100bpm | 19548 | 162.9 | по имени: kthstreet_gPO_sFM_cAll_d01_mPO_ch01_luco100bpm_001 (162.9 с) |
| kthstreet_gPO_sFM_cAll_d01_mPO1_ch01 | Поппинг | d01 | - | 28008 | 233.4 | по имени: kthstreet_gPO_sFM_cAll_d01_mPO1_ch01 (231.8 с) |
| kthstreet_gPO_sFM_cAll_d01_mPO2_ch02 | Поппинг | d01 | - | 16685 | 139.0 | по имени: kthstreet_gPO_sFM_cAll_d01_mPO2_ch02 (138.6 с) |
| kthstreet_gPO_sFM_cAll_d01_mPO3_ch03 | Поппинг | d01 | - | 14347 | 119.6 | по имени: kthstreet_gPO_sFM_cAll_d01_mPO3_ch03 (119.6 с) |
| kthstreet_gPO_sFM_cAll_d01_mPO4_ch04 | Поппинг | d01 | - | 17186 | 143.2 | по имени: kthstreet_gPO_sFM_cAll_d01_mPO4_ch04 (141.2 с) |
| kthstreet_gPO_sFM_cAll_d01_mPO5_ch05 | Поппинг | d01 | - | 23355 | 194.6 | по имени: kthstreet_gPO_sFM_cAll_d01_mPO5_ch05 (194.6 с) |
| kthstreet_gPO_sFM_cAll_d01_mPO6_ch06 | Поппинг | d01 | - | 17413 | 145.1 | по имени: kthstreet_gPO_sFM_cAll_d01_mPO6_ch06 (144.1 с) |
| kthstreet_gPO_sFM_cAll_d01_mPO7_ch07 | Поппинг | d01 | - | 24445 | 203.7 | по имени: kthstreet_gPO_sFM_cAll_d01_mPO7_ch07 (203.7 с) |
| kthstreet_gPO_sFM_cAll_d02_mPO_ch01_atombounce_001 | Поппинг | d02 | atombounce | 22077 | 184.0 | по имени: kthstreet_gPO_sFM_cAll_d02_mPO_ch01_atombounce_001 (184.0 с) |
| kthstreet_gPO_sFM_cAll_d02_mPO_ch01_bbonthespot_004 | Поппинг | d02 | bbonthespot | 7762 | 64.7 | по имени: kthstreet_gPO_sFM_cAll_d02_mPO_ch01_bbonthespot_004 (64.7 с) |
| kthstreet_gPO_sFM_cAll_d02_mPO_ch01_bombom_001 | Поппинг | d02 | bombom | 14114 | 117.6 | по имени: kthstreet_gPO_sFM_cAll_d02_mPO_ch01_bombom_001 (117.6 с) |
| kthstreet_gPO_sFM_cAll_d02_mPO_ch01_funk_002 | Поппинг | d02 | funk | 16942 | 141.2 | по имени: kthstreet_gPO_sFM_cAll_d02_mPO_ch01_funk_002 (141.2 с) |
| kthstreet_gPO_sFM_cAll_d02_mPO_ch01_justus2_002 | Поппинг | d02 | justus2 | 28814 | 240.1 | по имени: kthstreet_gPO_sFM_cAll_d02_mPO_ch01_justus2_002 (240.1 с) |
| kthstreet_gLO_sFM_cAll_d01_mLO_ch01_boogiewonderland_001 | Локинг | d01 | boogiewonderland | 18847 | 157.1 | по номеру: kthstreet_gLO_sFM_cAll_d01_mLO_ch01_funk_001 (141.2 с) |
| kthstreet_gLO_sFM_cAll_d01_mLO_ch01_dennisscorpiocoffey_001 | Локинг | d01 | dennisscorpiocoffey | 23431 | 195.3 | по номеру: kthstreet_gLO_sFM_cAll_d01_mLO_ch01_funk_001 (141.2 с) |
| kthstreet_gLO_sFM_cAll_d01_mLO_ch01_funk_001 | Локинг | d01 | funk | 16942 | 141.2 | по имени: kthstreet_gLO_sFM_cAll_d01_mLO_ch01_funk_001 (141.2 с) |
| kthstreet_gLO_sFM_cAll_d01_mLO_ch01_jamesbrownpapasgotabrandnewbag_001 | Локинг | d01 | jamesbrownpapasgotabrandnewbag | 29299 | 244.1 | по номеру: kthstreet_gLO_sFM_cAll_d01_mLO_ch01_funk_001 (141.2 с) |
| kthstreet_gLO_sFM_cAll_d01_mLO_ch01_princesexydanser_001 | Локинг | d01 | princesexydanser | 30659 | 255.5 | по номеру: kthstreet_gLO_sFM_cAll_d01_mLO_ch01_funk_001 (141.2 с) |
| kthstreet_gLO_sFM_cAll_d02_mLO_ch01_arethafranklinrocksteady_002 | Локинг | d02 | arethafranklinrocksteady | 14715 | 122.6 | нет |
| kthjazz_gJZ_sFM_cAll_d02_mJZ_ch01_bennygoodmanairmailspecial_002 | Джаз | d02 | bennygoodmanairmailspecial | 21282 | 177.3 | нет |
| kthjazz_gJZ_sFM_cAll_d02_mJZ_ch01_bennygoodmansugarfootstomp_003 | Джаз | d02 | bennygoodmansugarfootstomp | 20279 | 169.0 | по номеру: kthjazz_gJZ_sFM_sngl_d02_003 (278.1 с) |
| kthjazz_gJZ_sFM_cAll_d02_mJZ_ch01_budpowellboundingwithbud_006 | Джаз | d02 | budpowellboundingwithbud | 22228 | 185.2 | нет |
| kthjazz_gJZ_sFM_cAll_d02_mJZ_ch01_countbasieshortygeorge_007 | Джаз | d02 | countbasieshortygeorge | 20296 | 169.1 | нет |
| kthjazz_gJZ_sFM_cAll_d02_mJZ_ch01_dizzygillespiegroovinghigh_004 | Джаз | d02 | dizzygillespiegroovinghigh | 19213 | 160.1 | по номеру: kthjazz_gJZ_sFM_sngl_d02_004 (257.4 с) |
| kthjazz_gJZ_sFM_cAll_d02_mJZ_ch01_dizzygillespieohbopshbam_005 | Джаз | d02 | dizzygillespieohbopshbam | 21872 | 182.3 | нет |
| kthjazz_gJZ_sFM_cAll_d02_mJZ_ch01_dukeellingtontaketheatrain_001 | Джаз | d02 | dukeellingtontaketheatrain | 23234 | 193.6 | нет |
| kthjazz_gJZ_sFM_cAll_d02_mJZ_ch01_glennmillerinthemood_003 | Джаз | d02 | glennmillerinthemood | 25689 | 214.1 | по номеру: kthjazz_gJZ_sFM_sngl_d02_003 (278.1 с) |
| kthjazz_gJZ_sFM_cAll_d02_mJZ_ch01_jimmyluncefordfordancersonly_004 | Джаз | d02 | jimmyluncefordfordancersonly | 19531 | 162.8 | по номеру: kthjazz_gJZ_sFM_sngl_d02_004 (257.4 с) |
| kthjazz_gJZ_sFM_cAll_d02_mJZ_ch01_lionelhamptonflyinghome_005 | Джаз | d02 | lionelhamptonflyinghome | 21371 | 178.1 | нет |
| kthjazz_gJZ_sFM_sngl_d01_001 | Джаз | d01 | - | 29292 | 244.1 | по имени: kthjazz_gJZ_sFM_sngl_d01_001 (244.1 с) |
| kthjazz_gJZ_sFM_sngl_d01_002 | Джаз | d01 | - | 30289 | 252.4 | по имени: kthjazz_gJZ_sFM_sngl_d01_002 (252.4 с) |
| kthjazz_gJZ_sFM_sngl_d01_020 | Джаз | d01 | - | 28811 | 240.1 | по имени: kthjazz_gJZ_sFM_sngl_d01_020 (240.1 с) |
| kthjazz_gJZ_sFM_sngl_d01_021 | Джаз | d01 | - | 15404 | 128.4 | по имени: kthjazz_gJZ_sFM_sngl_d01_021 (126.2 с) |
| kthjazz_gJZ_sFM_sngl_d02_003 | Джаз | d02 | - | 33369 | 278.1 | по имени: kthjazz_gJZ_sFM_sngl_d02_003 (278.1 с) |
| kthjazz_gJZ_sFM_sngl_d02_004 | Джаз | d02 | - | 30888 | 257.4 | по имени: kthjazz_gJZ_sFM_sngl_d02_004 (257.4 с) |
| kthjazz_gCH_sFM_cAll_d02_mCH_ch01_beatlestreetwashboardbandfortyandtight_003 | Чарльстон | d02 | beatlestreetwashboardbandfortyandtight | 20560 | 171.3 | нет |
| kthjazz_gCH_sFM_cAll_d02_mCH_ch01_charlestonchaserswabashblues_004 | Чарльстон | d02 | charlestonchaserswabashblues | 19467 | 162.2 | нет |
| kthjazz_gCH_sFM_cAll_d02_mCH_ch01_lloydkeatingandhismusicturnontheheat_010 | Чарльстон | d02 | lloydkeatingandhismusicturnontheheat | 19189 | 159.9 | нет |
| kthjazz_gCH_sFM_cAll_d02_mCH_ch01_royalgardenblues_002 | Чарльстон | d02 | royalgardenblues | 21943 | 182.9 | нет |
| kthjazz_gCH_sFM_cAll_d02_mCH_ch01_tedlewisgladragdoll_007 | Чарльстон | d02 | tedlewisgladragdoll | 20777 | 173.1 | нет |
| kthjazz_gCH_sFM_cAll_d02_mCH_ch01_therythmiceightkansascitykitty_001 | Чарльстон | d02 | therythmiceightkansascitykitty | 19196 | 160.0 | нет |
| kthjazz_gCH_sFM_cAll_d02_mCH_ch01_therythmiceightumthaumthadadada_009 | Чарльстон | d02 | therythmiceightumthaumthadadada | 20446 | 170.4 | нет |
| kthjazz_gCH_sFM_cAll_d02_mCH_ch01_thesavoyorpheansfivefoottwoeyesofblue_008 | Чарльстон | d02 | thesavoyorpheansfivefoottwoeyesofblue | 20252 | 168.8 | нет |
| kthjazz_gCH_sFM_cAll_d02_mCH_ch01_thesavoyorpheansthecharleston_005 | Чарльстон | d02 | thesavoyorpheansthecharleston | 21247 | 177.1 | по номеру: kthjazz_gCH_sFM_sngl_d02_005 (163.3 с) |
| kthjazz_gCH_sFM_cAll_d02_mCH_ch01_whitemanpaulandhisorchestraloisiana_006 | Чарльстон | d02 | whitemanpaulandhisorchestraloisiana | 21771 | 181.4 | по номеру: kthjazz_gCH_sFM_sngl_d02_006 (181.2 с) |
| kthjazz_gCH_sFM_sngl_d01_007 | Чарльстон | d01 | - | 20578 | 171.5 | по имени: kthjazz_gCH_sFM_sngl_d01_007 (171.5 с) |
| kthjazz_gCH_sFM_sngl_d01_008 | Чарльстон | d01 | - | 27183 | 226.5 | по имени: kthjazz_gCH_sFM_sngl_d01_008 (226.5 с) |
| kthjazz_gCH_sFM_sngl_d01_009 | Чарльстон | d01 | - | 35130 | 292.7 | по имени: kthjazz_gCH_sFM_sngl_d01_009 (292.7 с) |
| kthjazz_gCH_sFM_sngl_d01_019 | Чарльстон | d01 | - | 21474 | 178.9 | по имени: kthjazz_gCH_sFM_sngl_d01_019 (178.9 с) |
| kthjazz_gCH_sFM_sngl_d02_005 | Чарльстон | d02 | - | 19829 | 165.2 | по имени: kthjazz_gCH_sFM_sngl_d02_005 (163.3 с) |
| kthjazz_gCH_sFM_sngl_d02_006 | Чарльстон | d02 | - | 21746 | 181.2 | по имени: kthjazz_gCH_sFM_sngl_d02_006 (181.2 с) |
| kthjazz_gCH_sFM_sngl_d02_018 | Чарльстон | d02 | - | 21097 | 175.8 | по имени: kthjazz_gCH_sFM_sngl_d02_018 (175.8 с) |
| kthjazz_gTP_sFM_sngl_d01_010 | Тэп | d01 | - | 31191 | 259.9 | по имени: kthjazz_gTP_sFM_sngl_d01_010 (259.9 с) |
| kthjazz_gTP_sFM_sngl_d02_014 | Тэп | d02 | - | 20712 | 172.6 | по имени: kthjazz_gTP_sFM_sngl_d02_014 (172.6 с) |
| kthjazz_gTP_sFM_sngl_d02_015 | Тэп | d02 | - | 20535 | 171.1 | по имени: kthjazz_gTP_sFM_sngl_d02_015 (171.1 с) |
| kthjazz_gTP_sFM_sngl_d02_016 | Тэп | d02 | - | 22059 | 183.8 | по имени: kthjazz_gTP_sFM_sngl_d02_016 (183.8 с) |
| kthmisc_gCA_sFM_cAll_d01_mCA_ch0 | Свободный | d01 | - | 49798 | 415.0 | нет |
| kthmisc_gCA_sFM_cAll_d01_mCA_ch1 | Свободный | d01 | - | 24508 | 204.2 | нет |
| kthmisc_gCA_sFM_cAll_d01_mCA_ch10 | Свободный | d01 | - | 31441 | 262.0 | нет |
| kthmisc_gCA_sFM_cAll_d01_mCA_ch13 | Свободный | d01 | - | 20091 | 167.4 | нет |
| kthmisc_gCA_sFM_cAll_d01_mCA_ch14 | Свободный | d01 | - | 33770 | 281.4 | нет |
| kthmisc_gCA_sFM_cAll_d01_mCA_ch15 | Свободный | d01 | - | 35549 | 296.2 | нет |
| kthmisc_gCA_sFM_cAll_d01_mCA_ch16 | Свободный | d01 | - | 37424 | 311.9 | нет |
| kthmisc_gCA_sFM_cAll_d01_mCA_ch17 | Свободный | d01 | - | 8164 | 68.0 | нет |
| kthmisc_gCA_sFM_cAll_d01_mCA_ch19 | Свободный | d01 | - | 21988 | 183.2 | нет |
| kthmisc_gCA_sFM_cAll_d01_mCA_ch2 | Свободный | d01 | - | 24730 | 206.1 | нет |
| kthmisc_gCA_sFM_cAll_d01_mCA_ch20 | Свободный | d01 | - | 19430 | 161.9 | нет |
| kthmisc_gCA_sFM_cAll_d01_mCA_ch22 | Свободный | d01 | - | 24016 | 200.1 | нет |
| kthmisc_gCA_sFM_cAll_d01_mCA_ch24 | Свободный | d01 | - | 16500 | 137.5 | нет |
| kthmisc_gCA_sFM_cAll_d01_mCA_ch28 | Свободный | d01 | - | 30435 | 253.6 | нет |
| kthmisc_gCA_sFM_cAll_d01_mCA_ch29 | Свободный | d01 | - | 32908 | 274.2 | нет |
| kthmisc_gCA_sFM_cAll_d01_mCA_ch3 | Свободный | d01 | - | 24730 | 206.1 | нет |
| kthmisc_gCA_sFM_cAll_d01_mCA_ch30 | Свободный | d01 | - | 33087 | 275.7 | нет |
| kthmisc_gCA_sFM_cAll_d01_mCA_ch4 | Свободный | d01 | - | 24730 | 206.1 | нет |
| kthmisc_gCA_sFM_cAll_d01_mCA_ch5 | Свободный | d01 | - | 43213 | 360.1 | нет |
| kthmisc_gCA_sFM_cAll_d01_mCA_ch6 | Свободный | d01 | - | 20883 | 174.0 | нет |
| kthmisc_gCA_sFM_cAll_d01_mCA_ch8 | Свободный | d01 | - | 19034 | 158.6 | нет |
| kthmisc_gCA_sFM_cAll_d01_mCA_ch9 | Свободный | d01 | - | 23524 | 196.0 | нет |

## 4. Проверка датасетов по первоисточникам (2026-12-16)

| Датасет | Что проверено | Итог |
| --- | --- | --- |
| FineDance | README репозитория li-ronghui/FineDance, аннотация статьи arXiv 2212.03741 | видео нет; публично 7,7 часа; лицензия в README не указана, только просьба цитировать |
| Motorica Dance Dataset | README репозитория simonalexanderson/MotoricaDanceDataset, issues №1-№5 | видео нет, только рендеры; правила соответствия музыки и движения в документации нет; свободный стиль без музыки подтверждён в issue №1 |
| SoulDance | README репозитория xjli360/SoulDance-Official | исходные последовательности 2-8 минут, выдаются кусками по 5 секунд; видео в составе не заявлено; только по заявке для академического использования, открытая публикация зависит от юридических вопросов |
| OpenDance (OpenDanceSet) | аннотация arXiv 2506.07565 | данные не опубликованы, репозитория нет |
| PopDanceSet | документ в репозитории Luke-Luo1/POPDG | 1036 клипов, длиннее 29,5 с всего 14; сами видео не выложены, только ссылки |
| AIST Dance Video DB | страницы Database Structure и Terms of Use | Basic в среднем 23 с (16 счётов), Advanced в среднем 52 с (64 счёта), Showcase в среднем 75 с, Battle около 4 минут на сет, Cypher около 10 минут на сет; доступ по заявке, коммерческому продукту нужна лицензия |
| AIST++ | страницы Description и Download | 1408 последовательностей движения длиной 7,4-48,0 с, видео в 9 ракурсах с музыкой |

Расхождение: на странице базы базовые связки в среднем 23 секунды, в наших видео AIST++ они 7-12 секунд: AIST++ укладывает связку в один проход без пауз. Не проверялось.

## 5. Готовность к подключению

Что есть по пути данных сегодня (разведка 2026-12-16): движение AIST++ → `tools/aist_import/canonical_export.py` → `data/derived/trial/<имя>.canonical.json` и `<имя>.cams.json` → игровое окно читает по имени записи; видео ищется в `data/aist/video` и показывается со своей звуковой дорожкой: в окне нет отдельного источника музыки, у записи с видео звук идёт из видео. Записи без видео идут молча: в наборе пробы таких нет (у всех 60 записей есть видео), среди всех продвинутых последовательностей без видео 161 из 209. Загрузчик призрака работает по временным меткам, предела длины записи в окне и в ядре нет (прогон идёт по всей длине).

| Шаг | Продвинутые связки AIST++ (с видео) | FineDance | Motorica |
| --- | --- | --- | --- |
| Движение в каноническую позу | подключено: действующий импортёр, источник `smpl` (27 пар, из них 10 записей в наборе) или `coco` (остальные, 20 записей в наборе) | нет: нужен импортёр npy (315 значений, 6D-вращения, 30 кадр/с), проверка формата сделана `tools/aist_import/finedance_check.py` | нет: нужен разборщик BVH (в коде его нет), раскладка 51 сустава на 16 канонических описана |
| Музыка | короткая пьеса на связку; у записи с видео звук идёт дорожкой видео (измерено 2026-12-16 записью вывода звука: пока окно играет запись с видео, на устройство вывода идёт музыка, до запуска окна тишина); у записи без видео звука нет; пьесы распакованы в `data/aist/audio/wav` (60 файлов `mXXN.wav`, архивы удалены 2026-12-16, звук записи — [../specs/player/trial-sound.md](../specs/player/trial-sound.md)) | своя песня к каждому танцу, 7 пар с расхождением больше секунды | 84 танца с музыкой-кандидатом, синхронизация не сверена |
| Видео танцора | 9 дублей ракурса, готово | нет: только анимированный призрак | нет: только анимированный призрак |
| Длина в окне | до 48 с, предела нет | минуты: JSON поз на 6 минут при 30 кадр/с около 10 МБ, нужен расчёт | то же при приведении к 30-60 кадр/с |
| Нарезка на части для разучивания | не нужна | нужна (S17 системного спека, S7 Studio): метрика схожести с элементами AIST не определена | та же |

Решения за владельцем и открытые вопросы живут в [specs/datasets.md](../specs/datasets.md).
