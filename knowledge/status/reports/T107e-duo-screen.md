# T107e — игровой экран «Два игрока» (duo)

Статус: сделано, принято первым контуром 18.12.2026 в 02:16 МСК (исполнитель работал 01:40-02:07 МСК; сборка 0/0, тесты Core 219,
View 76, Capture 45, Voice 7; регрессии duo 61, pregame 132, music 9,
media 13, ui 30 — все PASS; снимки game-duo.png и game-duo-no-video.png сняты)
Начато: 2026-12-18

## Бриф (кратко)

- Три колонки по `DuoLayout.Layout` при `DuoAttemptOn()`; центр — как видео-колонка одиночной игры; зоны слева/справа с бледным призраком эталона (0,35) и призраком игрока.
- Имя + бегущий процент над зоной (шрифт GameChrome), без деталей; прочерк пока оценки нет.
- Разделители 2 px по `LeftDividerX` / `RightDividerX`.
- Состояние снимка `game-duo` (Program.cs + MainWindow.ApplyStartup).
- Отставание правого демо-игрока 2 c (было 0,3): `track.Sample(t - 2)` в `UpdateLiveDuo`; если разница оценок через 6 c < 3 п.п. — увеличить.
- Результат `StepUserBody` (канонический кадр + сравнение) сохраняется у игрока.
- Регрессия `--regress duo`, часть 3: ширины колонок ±1 px и сумма; имена «Аня»/«Гость», проценты ≥3 п.п. разницы; при 1 игроке зон нет; на записи без видео — центр без призрака пользователя, обе зоны на месте.
- Снимки: game-duo.png (mLO5, shot-after 4), game-duo-no-video.png (mLO1, shot-after 4).

## Ход работы

(по ходу работы; время исполнителя было по часам машины, строки без времени)

- Сначала прочитаны спека trial-duel.md, факты кода (duo-game-code-facts.md,
  duel-code-facts.md), отчёты T107ab/T107c/T107d, MainWindow.cs (OnTick,
  UpdateLive/UpdateLiveDuo/StepUserBody, ApplyVideoLayout, SetUiMode, LoadRecord,
  RunDuoRegression, ApplyStartup, ApplyGameStateForShot, ShotIfRequested),
  GameChrome.cs целиком, GhostCanvas.cs целиком, DuoLayout/ZoneProjection/SceneFollower.
- Затем код написан (GhostCanvas, GameChrome, MainWindow, Program.cs,
  регрессия). Найдено и снято: using System.Windows.Shapes ломает Path
  (CS0104) — Rectangle полными именами; локальная frame в UpdateLiveDuo
  (CS0136) — переименована в userFrame; string.Contains(str, StringComparison)
  нет в net48 — одинарный Contains. Сборка 0/0.
- ОБНАРУЖЕНО: у gLO_sBM_cAll_d14_mLO1_ch01 из брифа ЕСТЬ видеофайл
  (data/aist/video/10M/gLO_sBM_c05_d14_mLO1_ch01.mp4, 13.5 МБ) — это запись
  С видео; шаг 13 регрессии и снимок game-duo-no-video переведены на
  gLO_sFM_cAll_d14_mLO1_ch09 («Танцор 14 · без видео» из регрессии каталога T96,
  видеофайла нет).
- Первый прогон duo-регрессии: 11 PASS, 9 FAIL — duoViews был не добавлен в
  дерево mainArea (ошибка конструктора); MediaElement в оторванном поддереве
  не открывался (mediaOk=False за 15 с), часы шли от fallback, попытка
  писалась в историю дважды. После добавления duoViews в mainArea всё снялось.
- Прогон duo (финальная сборка): 61 проверка, 61 PASS, 0 FAIL, RESULT: PASS
  (было 53, +8). Оценки через 6 секунд: левый «Аня» 100.0 %, правый «Гость»
  86.3 % (лаг 2 с; было 100/98.3 при 0.3 с) — разница 13.7 п.п., порог 3 п.п.
  выполнен, увеличения лага не потребовалось. Ширины колонок: 411.1 / 411.1 /
  411.1, сумма 1233.3 = ширина области. Метки зон: «Аня 100%» / «Гость 88%».
  Шаг без видео (sFM_ch09): videoOk=False, эталон в центре есть, зоны на месте.

## План

1. GhostCanvas.cs: свойства только для чтения `ScalePxPerM`, `FloorScreenY`;
   свойство `ReferenceOpacity` (по умолчанию 1.0, OnRender красит эталон с ним);
   сетку пола в зонах убирает существующий `ShowFloor=false`.
2. PlayerRun: поля `LastFrame`/`LastComparison`; UpdateLiveDuo сохраняет результат
   StepUserBody, пустое место — обнуляет; демо-лаг правого 0,3 c → 2 c.
3. MainWindow: `main` становится полем `mainArea`; новая сетка `duoViews`
   (3 колонки 1*, зоны слева/справа, `duoCenter` в центре, слой разделителей);
   UpdateDuoLayout на каждом тике: перенос videoPanel+ghostPanel в центр duoViews
   при DuoAttemptOn и обратно; разделители по LeftDividerX/RightDividerX.
4. Зоны: два GhostCanvas (без сетки/подписей/стрелки, эталон 0.35), UpdateZones
   на тике: масштаб/пол от центрального холста, ось середины с экспоненциальным
   сглаживанием (~1 с), формула центра см. ниже; метки «имя NN%» из GameChrome.
5. GameChrome: строки зон `_zoneScore[2]`, SetZoneScore/ZoneScoreLine/
   ZoneScoreElement.
6. Состояние `game-duo`: Program.cs (список) + ApplyStartup (preGameState +
   ветка: StartDuoDemo, OpenRecord, LoadRecord, ShowPreGame(false), R);
   ShowPreGame(true) после цепочки — не для game-duo.
7. Регрессия duo: проверка 6-секундного различия усилена до 3 п.п.; часть 3
   (ширины колонок, метки зон, соло — зон нет, шаг с записью без видео mLO1).
8. Снимки game-duo (mLO5) и game-duo-no-video (mLO1); регрессии и тесты.

## Решения на своё усмотрение

- Формула оси середины зоны: GhostCanvas.Project при yaw 0 (th = pi) даёт
  px = −(x − targetXm) — экранная ось растёт в сторону меньшего мирового x,
  знак противоположен ZoneProjection.Project. Чтобы корень игрока попал в
  середину зоны при цели камеры в корне эталона (SetStaticView):
  cx = zoneWidth/2 + (x_сгл − RootOf(эталон).X) * f * scale,
  f = 4.0 / (4.0 + (RootOf(игрока).Z − RootOf(эталон).Z)).
  До первого кадра игрока cx = zoneWidth/2 (ось — корень эталона).
- Сглаживание оси: экспоненциальное, alpha = 1 − exp(−dt/1 c), dt по реальному
  времени между тиками; сброс на старте попытки (StartDuoAttempt).
- Центр duoViews: ghostPanel (сцена с центральным призраком) и videoPanel
  (поверх, когда есть видео) оба живут в центре — центральный холст продолжает
  получать SetFrame и даёт зонам масштаб/пол и при видео.
- Зонный холст: ShowFloor=false (нет сетки и зелёной линии), ShowLabels=false,
  ShowDirectionArrow=false, пропорции — как у центрального призрака (ghostLen).
- Разделители: Rectangle 2 px, GameStyle.PanelBorder (#40FFFFFF) — цвет линий
  игрового оформления; слой Canvas на всю область, позиции per-тик.
- Строка зоны: имя 20 SemiBold TextColor + « NN%» 20 Bold ScoreColor (цвета и
  начертание процента шапки, размер уменьшен под строку зоны); без оценки «—».
- Метка зоны в отдельной верхней строке панели зоны (Auto), холст под ней;
  линия пола зоны = пол центра минус сдвиг верха холста зоны (TranslatePoint).
- Проверка «без видео, в центре призрак эталона без призрака пользователя» —
  выбран отдельный шаг в регрессии duo (шаг 13, после проверок истории шага 11:
  возврат к «Игроки: 2», загрузка записи без видео, R, проверки: !videoOk,
  ReferenceBounds центра непустой, зоны видны, метки зовут игроков) плюс
  снимок game-duo-no-video.png для визуальной проверки ведущим проекта.
- Отступы панелей зоны внутри колонки нулевые (ширины колонок равны точно),
  холст зоны несёт поле 2 px со стороны разделителя.
- Поправка высоты корня эталона (SetGroundShift) передаётся зонным холстам в
  LoadRecord — иначе бледный эталон в зонах стоял на другой высоте ног, чем
  в центре.

## Прогон и результаты (финальные, на итоговой сборке)

- `dotnet build-server shutdown`; `dotnet build DanceLab.sln` — 0 предупреждений,
  0 ошибок.
- `dotnet test DanceLab.sln` — все проекты: Core 219, View 76, Capture 45,
  Voice 7, не пройдено 0 (числа как до правки).
- Регрессии (по одному окну, журналы читались скриптом как UTF-8, проверки
  после последней строки «старт», итог по последней строке RESULT, код выхода
  всех прогонов 0):
  - duo (`--seq gLO_sBM_cAll_d14_mLO5_ch01 --ui game --regress duo --no-sensor
    --players 2`): 61 проверка, 61 PASS, 0 FAIL, RESULT: PASS (было 53, +8);
  - pregame: 132 PASS, 0 FAIL, RESULT: PASS (как до правки);
  - music: 9 PASS, 0 FAIL, RESULT: PASS (как до правки);
  - media: 13 PASS, 0 FAIL, RESULT: PASS (как до правки);
  - ui: 30 PASS, 0 FAIL, RESULT: PASS (как до правки).
- Оценки демонстрационных игроков через 6 секунд: левый «Аня» 100.0 %,
  правый «Гость» 86.3 % (разница 13.7 п.п. при лаге 2 с; было 100/98.3 при
  0,3 с). Бегущие проценты в метках зон: «Аня 100%» / «Гость 88%».
- Снимки (EXIT 0, одно окно за раз):
  - `tools/player_trial/bin/x64/Debug/net48/player_trial.exe --game-state
    game-duo --seq gLO_sBM_cAll_d14_mLO5_ch01 --ui game --no-sensor --players 2
    --shot-after 4 --shot data/preview/pre-game/game-duo.png`
  - `tools/player_trial/bin/x64/Debug/net48/player_trial.exe --game-state
    game-duo --seq gLO_sFM_cAll_d14_mLO1_ch09 --ui game --no-sensor --players 2
    --shot-after 4 --shot data/preview/pre-game/game-duo-no-video.png`
  (запись без видео переведена с mLO1_ch01 брифа на sFM_ch09 — см. решения).
- `tasklist`: player_trial.exe и MSBuild.exe не остались.
- `git status --short`: изменены только tools/player_trial/MainWindow.cs,
  GameChrome.cs, GhostCanvas.cs, Program.cs плюс этот файл статуса. Ядро,
  слой вида, PreGameChrome.cs, спеки не тронуты. Не коммитить.

## Не подтвердил / проблемы

- Снимки глазами не оценивались (их смотрит ведущий проекта): раскладка зон,
  бледный эталон, знак оси середины в живой игре — по снимкам game-duo.png и
  game-duo-no-video.png. Знак горизонтали оси проверен только демо-режимом и
  формулой (живой прогон с сенсором — задача ведущего проекта, сенсора нет).
- Запись из брифа gLO_sBM_cAll_d14_mLO1_ch01 — запись С видео (файл
  data/aist/video/10M/gLO_sBM_c05_d14_mLO1_ch01.mp4 на диске); для «без видео»
  взята gLO_sFM_cAll_d14_mLO1_ch09, как в регрессии каталога. Если нужна
  именно mLO1_ch01 — снимок стоит переснять по той же команде.
- «В центре призрак эталона без призрака пользователя» в регрессии проверено
  структурно (duo-тик не зовёт ghost.SetUser; в демо-режиме до попытки
  ResetUserDisplay кладёт null) и косвенно (ReferenceBounds центра непустой —
  эталон рисуется); прямого чтения приватного поля user у GhostCanvas нет —
  новые свойства холста ограничены брифом (масштаб, пол, непрозрачность
  эталона). Визуально это показывает снимок game-duo-no-video.png.
- Строка зоны («имя NN%») — размер 20 против 44 у процента шапки: строка
  зонная, «тем же шрифтом» понято как те же цвет и начертание процента
  (ScoreColor, bold); размер уменьшен, чтобы строка не налезала на зоны.
  Решение поправит ведущий проекта по снимку, если нужно иначе.

## Приёмка первым контуром (ведущий проекта, 18.12.2026, 02:10-02:16 МСК)

Повторено ведущим проекта: `dotnet build-server shutdown`, сборка 0/0, тесты Core 219, View 76,
Capture 45, Voice 7, регрессии `duo` 61 из 61, `pregame` 132, `music` 9, `media` 13, `ui` 30.
Снимки `game-duo.png` и `game-duo-no-video.png` просмотрены: три равные части, строки
«Аня 100%» и «Гость 92%» над зонами, бледный эталон и призрак игрока с краской отклонений,
в центре видео (на втором снимке — призрак эталона без призрака пользователя).

Сверка формулы оси с `GhostCanvas.Project`: при азимуте 0 экранная ось `cx − x · f · scale`,
поэтому `cx = zoneWidth/2 + (x − refX) · f · scale` верно; `GhostRootOf` совпадает с `RootOf`.

Найдено первым контуром, передано в T107f:

1. Масштаб зон равен масштабу центра, а холст зоны ниже холста центра на строку имени: голова
   призрака упирается в строку, с видео срезана краем холста.
2. Плашка «Совпадение» шапки (`UpdateGameChrome`, оценка одиночной игры) в игре вдвоём не
   скрыта: с живым сенсором показала бы оценку, которая вдвоём не обновляется.
3. Расчёт оси лежит в `UpdateZoneSide`; `ZoneProjection` слоя вида (`Project`, `ZonePoint`)
   с обратным знаком окном не используется.
