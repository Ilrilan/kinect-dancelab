# T108b: игровой экран — запись без видео получает кольцо ракурса

Старт: 18.12.2026, 11:59 МСК (машина +0500).

Примечание ведущего проекта: время в файле московское. Две метки исполнителя шли вперёд реальных часов (12:15 и 12:25) и одна назад (12:07); поправлены по времени снимков и отчёта (работа 11:59-12:12). Исполнитель: implementer.
Файлы: только tools/player_trial/MainWindow.cs и tools/player_trial/GameChrome.cs.

## План (из брифа)

1. поле viewCamera; 2. LoadRecord (wanted = viewCamera ?? opts.Camera); 3. PopulateAngles
случай videoPath == null; 4. SwitchAngle случай !videoOk; 5. SetCameraMenu без guard;
6. ApplyVideoLayout без SetVideoAvailable, метод удалить; 7. жесты на паузе (S94);
8. регрессии catalog/ui/duo; 9. снимки; проверки: build, test, 6 регрессий, git status.

## Ход работы

- 11:59 МСК — старт, читаю спеки и код.
- 12:04 МСК — факты собраны: catalog идёт в игровом оформлении (`--ui game --regress catalog --no-sensor`,
  подпись «Ракурс 5»); у записей регрессий ui (gLO_sBM_cAll_d14_mLO5_ch01) и catalog с видео
  (танцор 15) на диске все 9 файлов камер — кольцо из 9 кнопок. Начинаю правки: GameChrome.cs
  (Tag, CameraMenuRoot, удаление SetVideoAvailable), затем MainWindow.cs.
- 12:07 МСК — правки сделаны: GameChrome (Tag снят с кнопки ракурса, свойство CameraMenuRoot,
  SetVideoAvailable удалён), MainWindow (поле viewCamera; LoadRecord wanted и ветка без видео;
  PopulateAngles string? + ветка videoPath==null + помощник AddRingButton; SwitchAngle ветка
  !videoOk; SetCameraMenu без guard; ApplyVideoLayout без SetVideoAvailable;
  CollectPauseGestureTargets и OnGestureShake по S94; регрессии catalog/ui/duo).
  PlayerTrial.csproj — 0 предупреждений, 0 ошибок. Дальше: полная сборка, тесты, регрессии.
- 12:10 МСК — dotnet build-server shutdown; dotnet build DanceLab.sln — 0/0;
  dotnet test DanceLab.sln — 356 из 356 (Core 219, View 85, Capture 45, Voice 7).
  Регрессии по одному окну, все PASS: catalog 18/18 (+1: шаг «запись без видео» стал двумя
  проверками), ui 34/34 (+4 проверки S94), duo 81/81 (+3: кнопка видна, азимут центра,
  зоны фронтальны), pregame 132/132, music 24/24, media 19/19.
- 12:11 МСК — регрессии готовы, начинаю снимки (4, по одному окну); до снимков зафиксирован
  состав data/profiles для проверки «появиться не должно».
- 12:13 МСК — снимки сделаны (game-no-video, game-no-video-camera, camera, game-duo-no-video),
  все файлы на месте. Каталога data/profiles после снимков нет (его не было и до). Временные
  файлы разбора логов удалены. Финально: dotnet build-server shutdown, dotnet build DanceLab.sln
  0/0, git status — два файла кода + этот файл, player_trial.exe и MSBuild.exe в tasklist нет.

## Итог

- GameChrome.cs: у кнопки ракурса снят Tag no-gesture (S94); публичное свойство CameraMenuRoot
  (панель меню с заголовком и CameraHost, без затемнения); SetVideoAvailable удалён с комментарием.
- MainWindow.cs: поле viewCamera; LoadRecord — wanted = viewCamera ?? opts.Camera, ветка без видео
  (currentCamera = wanted ?? c05, PopulateAngles(null)); PopulateAngles(string?) с веткой
  videoPath == null (кольцо из девяти кнопок без проверки файлов) и записью viewCamera в ветке
  с видео; помощник AddRingButton (общий код кнопки кольца); SwitchAngle — ветка !videoOk
  (меняются только ракурс, подпись, кольцо, азимут; меню закрывается) и viewCamera в ветке с видео;
  SetCameraMenu без guard по videoOk; ApplyVideoLayout без SetVideoAvailable;
  CollectPauseGestureTargets — при открытом меню только потомки CameraMenuRoot;
  OnGestureShake — Play+открытое меню закрывает меню (S94).
- Регрессии: catalog 18 PASS (было 17), ui 34 (было 30), duo 81 (было 78), pregame 132, music 24,
  media 19 — все PASS, RESULT: PASS.
- Сборка 0/0; тесты 356 (Core 219, View 85, Capture 45, Voice 7).
- Не делалось (вне задачи, T108c): карточка записи (строка «Ракурс», кнопки «‹»/«›») и голос.

## Приёмка первым контуром (ведущий проекта, 18.12.2026, 12:16)

Дифф прочитан целиком (два файла): правки соответствуют разделу 13 и S94; выход за букву брифа один — построение кнопки кольца вынесено в помощник `AddRingButton` (одинаковый код двух веток, поведение не менялось). Повторный прогон ведущего проекта: сборка 0/0, тесты 356 (Core 219, View 85, Capture 45, Voice 7), регрессии `catalog` 18 (было 17), `ui` 34 (было 30), `duo` 81 (было 78), `pregame` 132, `music` 24, `media` 19 (все повторено ведущим проекта). Снимки просмотрены ведущим проекта: `game-no-video.png` (призрак со спины, цвета левой и правой руки поменявшись местами, «Ракурс 1»), `game-no-video-camera.png` (меню ракурса с кольцом из девяти кнопок, пятая подсвечена), `camera.png` (с видео; переснят ведущим проекта с выдержкой 3 секунды, чтобы меню не лежало на карточке конца трека), `game-duo-no-video.png` (вдвоём без видео, кнопка ракурса видна). Каталога `data/profiles` после снимков нет. Замечание первого контура передано в T108c: выбор текущего положения кнопкой кольца должен закрывать меню (в обеих ветках `SwitchAngle` был простой выход).
