# T108c: строка «Ракурс» на карточке записи + голос

Задача: PreGameChrome — общий ряд «Игроки и ракурс», кнопки «‹»/«›», событие
ViewStepSelected, SetViewCamera; MainWindow — доступные положения по исполнению,
обработчик, голос ViewAngle на карточке и паузе, закрытие меню в SwitchAngle,
шаги регрессии pregame, снимки.

## Ход

- 12:18 МСК. Начало: читаю спеки и код факты.
- (Время в файле московское; метки исполнителя после 12:18 шли вперёд реальных часов и поправлены ведущим проекта по времени снимков и отчёта: работа 12:18-12:35.)
- 12:26 МСК. Прочитаны: view-angle-code-facts.md, trial-catalog.md раздел 13 и S7,
  trial-voice-menu.md S93/маршрутизация/регрессия, trial-labels.md строки 141-143 и 192.
  Код: PreGameChrome (RebuildRecord 3119-3230, MakeSpeedSegment/PlayersSegment 1469-1519,
  свойства 620-737, события 431-508), MainWindow (OnVoiceCommand 4113+, SwitchAngle 5888-5963,
  PopulateAngles 5797, SetUiMode 5424, OpenRecord 1574, подписки 1230-1285, pregame 8493-8605,
  duo 9377-9407, VoiceFixturePath 4238).
- 12:27 МСК. Факты: у gLO_sBM_cAll_d14_mLO5_ch01 есть все 9 файлов камер в 10M; canonical
  video = c05 (без выбора открывается c05); у gLO_sFM_cAll_d14_mLO1_ch09 файлов нет (без видео);
  фикстура «ракурс сзади» = rakurs_szadi.wav в манифесте; opts.Camera по умолчанию null.
  Затронутая проверка duo 9405 (PlayersRowVisibility == Collapsed после входа одного) противоречит
  новому «ряд виден всегда» — переведу её на проверку скрытых кнопок игроков, отражу в отчёте.
- 12:27 МСК. Начинаю правки PreGameChrome.cs.
- 12:29 МСК. Правки внесены:
  - PreGameChrome.cs: поля viewLabel/viewPrevButton/viewNextButton/shownViewCamera/
    shownViewAvailable/shownViewGameForm; событие ViewStepSelected; RebuildRecord — ряд
    playersRow общий «Игроки и ракурс», виден всегда, части «Игроки» скрыты вне duo,
    отступ-распорка 6, кнопки «‹»/«›» через MakeViewStepButton (вид невыбранной ступени,
    ToolTip, Gesture.SetAction); SetViewCamera/ApplyViewCamera/ViewLabelText; свойства
    ViewRowElement/ViewLabelElement/ViewPrevElement/ViewNextElement.
  - MainWindow.cs: подписка ViewStepSelected → StepCardView; OpenRecord — UpdateCardViewCamera
    (заодно покрывает TakeSelected); SetUiMode — UpdateCardViewCamera у game.SetSpeed;
    SwitchAngle — SetCameraMenu(false) при выборе текущего в обеих ветках; новые
    CardViewCameras (правило RecordEntry.HasVideo: 10M/<Seq cAll→c0N>.mp4, файл на диске),
    CameraNumber, UpdateCardViewCamera (вне доступных — c05), StepCardView, VoiceViewAngle;
    OnVoiceCommand — case ViewAngle при (record || onPause) и TypeNumber; pregame — блок
    шагов ракурса (12 проверок) после скорости голосом; duo — проверка ширины ≤ 240 (шаг 4a)
    и перевод проверки «переключателя нет» на скрытые кнопки (ряд теперь всегда виден).
- 12:30 МСК. Сборка DanceLab.sln: 0 предупреждений, 0 ошибок (правка net48: string.Contains
  без StringComparison). Тесты: Core 219, View 85, Capture 45, Voice 7 — все прошли.
- 12:30 МСК. Запуск регрессии pregame (--no-sensor, одно окно).
- 12:58 МСК. Первый прогон pregame (до правки выравнивания): 144 PASS / 0 FAIL, RESULT: PASS.
  Обнаружено: ActualWidth ряда был ровно 240.0 — панель растягивается по колонке и не меряет
  содержимое. В PreGameChrome поставил playersRow.HorizontalAlignment = Left — теперь ширина
  равна содержимому (в одиночной игре 95.1).
- 13:00 МСК. Пересборка 0/0, повторный pregame: 144 PASS / 0 FAIL, RESULT: PASS. Видно в логе:
  ряд=95.1; старт-ракурс camera=c01, файл gLO_sBM_c01_d14_mLO5_ch01.mp4, подпись «Ракурс 1».
- 13:01 МСК. Запуск catalog.
- 13:06 МСК. Регрессии (по одному окну, все PASS):
  - catalog 18 PASS / 0 FAIL
  - ui 34 PASS / 0 FAIL
  - duo 82 PASS / 0 FAIL (первый прогон показал ширину=0 — кнопки «1»/«2» перестроили карточку
    без последующей разметки; добавлен shell.UpdateLayout перед замером; повтор: 82 PASS,
    ширина ряда вдвоём 197.9)
  - music 24 PASS / 0 FAIL
  - media 19 PASS / 0 FAIL
- 13:07 МСК. Снимки: до снимков data/profiles не существует — проверю после.
- 13:10 МСК. Снимки сняты (по одному окну, все exit=0):
  data/preview/pre-game/record.png, record-duo.png, record-no-video.png, camera.png
  (--shot-after 3). После снимков data/profiles не появился.
- 13:12 МСК. Финал: build-server shutdown; dotnet build 0/0; dotnet test — Core 219,
  View 85, Capture 45, Voice 7, все прошли. git status — два файла кода и этот файл
  статуса. tasklist: player_trial.exe и MSBuild.exe не осталось.

## Итог

- PreGameChrome.cs: событие ViewStepSelected (534); поля и SetViewCamera/ApplyViewCamera/
  ViewLabelText (1564-1610); ряд «Игроки и ракурс» в RebuildRecord (3289-3321), виден всегда,
  выравнивание влево для честного замера ширины; свойства ViewRowElement/ViewLabelElement/
  ViewPrevElement/ViewNextElement (763-775).
- MainWindow.cs: подписка (1245); UpdateCardViewCamera в OpenRecord (1590) и SetUiMode (5493);
  ветка ViewAngle в OnVoiceCommand (4166); SwitchAngle — закрытие меню при выборе текущего
  положения (5908, 5941); CardViewCameras/CameraNumber/UpdateCardViewCamera/StepCardView/
  VoiceViewAngle (5987-6084); шаги pregame (8678-8767, 12 проверок); duo шаг 4a и перевод
  проверки «переключателя нет» (9593-9626).
- Регрессии: pregame 144 (+12), catalog 18, ui 34, duo 82 (+1), music 24, media 19 — все PASS.
  Ширина ряда: 95.1 в одиночной, 197.9 вдвоём. Снимки 4, data/profiles не появился.
- Единственное отступление от прежнего поведения duo-регрессии: проверка «после входа одного
  переключателя на карточке нет» (ряд Collapsed) противоречила «ряд виден всегда» (раздел 13) —
  переведена на проверку скрытых кнопок «1»/«2» при видимом ряде.

## Приёмка первым контуром (ведущий проекта, 18.12.2026, 12:39)

Дифф прочитан целиком (два файла): строка «Ракурс» в общем ряду с «Игроки» (вне игры вдвоём части «Игроки» скрыты, ряд виден всегда, выравнивание влево, чтобы ширина ряда равнялась содержимому), кнопки «‹» и «›» доступны жесту, `SetViewCamera`, `ViewStepSelected`; выбор игрока считается по исполнению карточки, недоступный выбор заменяется на c05; голос `ViewAngle` действует на карточке записи и на паузе; выбор текущего положения кнопкой кольца закрывает меню (замечание первого контура T108b снято). Правка прежней проверки регрессии `duo` («после входа одного переключателя на карточке нет») признана верной: ряд теперь общий и виден всегда, проверяются скрытые кнопки игроков. Повторный прогон ведущего проекта: сборка 0/0, тесты 356 (Core 219, View 85, Capture 45, Voice 7), регрессии `pregame` 144 (было 132, добавлено 12), `duo` 82 (было 81, добавлена проверка ширины ряда), `catalog` 18, `ui` 34, `music` 24, `media` 19 (все повторено ведущим проекта). Снимки просмотрены ведущим проекта: `record.png`, `record-duo.png` (ряд «Игроки: 1 2  Ракурс 5 ‹ ›» умещается в колонку), `record-no-video.png`, `camera.png`, а также снятые ведущим проекта `record-full.png` и `record-full-duo.png` (карточка полного танца со строкой «Ракурс» помещается в окно). Каталога `data/profiles` после снимков нет. Замечание первого контура: `CardViewCameras` продублировал правило имени файла видео из `RecordEntry.HasVideo` (параллельный механизм) — снято в T108c2.
