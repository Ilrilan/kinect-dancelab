# T101d — окно: танец Motorica с подобранной музыкой открывает файл токена

статус: начато

## Ход работы

- МСК 00:37. Читаю бриф, отчёт T101c2. Дальше: исходники RunCatalogRegression, каталог, спеки.
- МСК 00:38. Прочитано: RunCatalogRegression (5832-6282, 16 проверок; помощники OpenCard/FindCardByTitle/FindButtonByText, BackToLibrary), RecordCatalog.cs (Music/Title/GenreName/Compare — порядок каталога), загрузка каталога в ApplyStartup (регрессия catalog идёт по LoadGame: все game-catalog*.txt), PreGameChrome (DanceTitle = Title или «Танец N», страницы по 6 карточек, PageNextButton), GameTrackTitle (заголовок «GenreName · Title»). Последний прогон регрессии в журнале (машинные часы 02:00 = 00:00 МСК): 16 проверок, PASS — но по названиям карточек (boogiewonderland) это был ещё прежний каталог, до замены T101c2 в 00:35 МСК.
- МСК 00:39. План проверки 17: в RunCatalogRegression взять catalog.FirstOrDefault с Music.StartsWith("data/motorica/music_pick/"), нет такой — Say и пропуск; иначе BackToLibrary, вкладка «Полные N» (поиск по началу текста — число зависит от стиля), кнопка стиля GenreName, листание «›» до карточки с DanceTitle-заголовком, OpenCard, «Старт»; assertions: opened, cardSeq, loaded, currentMusicFile == RepoPath(Music), File.Exists, !videoOk, заголовок == GenreName + " · " + title.
- МСК 00:40. Подтверждено по данным: music_pick в KR/LH нет (0 строк), первый в порядке каталога — LO m1 kthstreet_gLO_sFM_cAll_d01_mLO_ch01_boogiewonderland_001 «Electro funk»; wav и canonical.json существуют. Правки внесены: MainWindow.cs — локальный помощник FindButtonStartingWith (после IsSelected) и блок проверки 17 в конце try перед catch. Дальше: сборка.
- МСК 00:41. Сборка dotnet build DanceLab.sln: 0 ошибок, 0 предупреждений. Тесты dotnet test DanceLab.sln: 259 из 259 — Core 151, View 56, Capture 45, Voice 7, не пройдено 0.
- МСК 00:43. Прогон --regress catalog --no-sensor (бинарник tools/player_trial/bin/x64/Debug/net48/player_trial.exe, последний запуск в журнале): 17 ASSERT PASS, 0 FAIL, RESULT: PASS. Проверка 17 нашла по каталогу окна kthstreet_gLO_sFM_cAll_d01_mLO_ch01_boogiewonderland_001 (стиль «Локинг», карточка «Electro funk», страница 1 из 2, листаний 0): музыка = C:\work\dancelab\data\motorica\music_pick\kthstreet_gLO_sFM_cAll_d01_mLO_ch01_boogiewonderland_001.wav (равна полному пути токена), файл есть, заголовок «Локинг · Electro funk», videoOk=False, stage=Play. Замечено: карточки страницы 1 «Полных» теперь показывают названия подобранных треков (Electro funk, Funk suite вместо прежних boogiewonderland, dennisscorpiocoffey) — это след смены каталога T101c2, проверки 12-13 не завязаны на конкретные названия и прошли.
- МСК 00:44. Прогон --regress pregame --seq gLO_sBM_cAll_d14_mLO5_ch01 --no-sensor: 83 ASSERT PASS, 0 FAIL, RESULT: PASS (последний запуск в журнале). git status: мои изменения только tools/player_trial/MainWindow.cs (+93 строки) и новый файл статуса; остальные изменённые файлы — незакоммиченная работа прежних задач T101c/T101c2, не тронута.

## Итог

Сделано по брифу:

- 1. В RunCatalogRegression (tools/player_trial/MainWindow.cs) добавлена семнадцатая проверка: первый по порядку каталога танец с Music.StartsWith("data/motorica/music_pick/") ищется в загруженном каталоге окна (catalog.FirstOrDefault, без заранее заданного имени); если такого нет — строка в журнал «проверка пропущена» и падения нет. Для найденного: BackToLibrary, вкладка «Полные N» (локальный помощник FindButtonStartingWith — число танцев на вкладке своё у каждого стиля, по точному тексту не найти), кнопка стиля записи (GenreName), листание «›» до страницы с карточкой (по DanceTitle-заголовку: название трека или «Танец N»), OpenCard, «Старт». Assertions: экран Record и cardSeq = имени записи, stage = Play и трек загружен, currentMusicFile = RepoPath(токен), файл существует, videoOk ложно, заголовок игрового экрана = «<GenreName> · <название трека>».
- 2. dotnet build DanceLab.sln: 0 ошибок, 0 предупреждений.
- 3. dotnet test DanceLab.sln: 259 из 259 (Voice 7, Core 151, View 56, Capture 45).
- 4. --ui game --regress catalog --no-sensor: 17 ASSERT PASS, 0 FAIL, RESULT: PASS.
- 5. --ui game --regress pregame --seq gLO_sBM_cAll_d14_mLO5_ch01 --no-sensor: 83 ASSERT PASS, 0 FAIL, RESULT: PASS.

Танец и трек проверки: kthstreet_gLO_sFM_cAll_d01_mLO_ch01_boogiewonderland_001, стиль «Локинг», карточка и заголовок игры «Electro funk» (трек «Electro funk», токен data/motorica/music_pick/kthstreet_gLO_sFM_cAll_d01_mLO_ch01_boogiewonderland_001.wav). В порядке каталога KR и LH подборов не имеют (0 строк), поэтому первый — LO m1.

Файлы изменены:

- tools/player_trial/MainWindow.cs — только RunCatalogRegression: помощник FindButtonStartingWith и проверка 17 (+93 строки).
- knowledge/status/reports/T101d-window-picked-music.md — этот файл статуса.

Не подтвердил / проблемы:

- Претензий нет: все четыре команды брифа дали ожидаемые числа. Журнал последнего прогона catalog: data/preview/trial-regress-catalog.log (запись 02:42-02:43 по машинным часам окна; в файле статуса время по msk.js — часы машины опережают московские на 2 часа).
- Побочное наблюдение вне области задачи (не правилось): карточки «Полных» называют танцы с подбором по названию трека (Electro funk, Funk suite) — ожидаемое следствие правила каталога T101c2; проверки 12-13 от конкретных названий не зависят.
