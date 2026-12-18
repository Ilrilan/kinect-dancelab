# Два ракурса эталона: ход и итоги задач

## T109zb — второй вид: носитель, призрак, панель, ведение за основным

### Ход работы

- 22:12 Прочитан бриф и спека `specs/player/trial-reference-views.md`. Начало: разбор кода `tools/player_trial` (MainWindow.cs, GameChrome.cs, Program.cs) и ядра `AppearanceStore`.
- 22:21 (записано в) Program.cs: аргументы `--views 1|2` и `--camera2 cXX` (перекрывают appearance.json, копируются в WithSeq), состояния снимков `two-views`, `two-views-duo`, `two-views-no-video`.
- 22:21 (записано в) MainWindow.cs: поля второго вида (media2 без звука, secondGhost без пола/подписей/человека, панель secondViewPanel в ghostPanel, рамка 2px PanelBorder, подпись «Ракурс N»), чтение appearance.json при старте с перекрытием аргументами; обработчики MediaOpened/MediaFailed media2; сборка панели в конструкторе.
- 22:21 (записано в) MainWindow.cs: ApplySecondViewSource (файл второй камеры тем же правилом FindVideo+замена камеры, иначе призрак), UpdateSecondView на тике (размер 45% ширины ghostPanel, высота 16:9, поправка расхождения >0,1 с со счётчиком secondViewCorrections, пауза на switchingCamera), SetViewCount (S136: 1 вид закрывает носитель), ApplyVideoLayout ведёт видимость панели.
- 22:21 (записано в) MainWindow.cs: пути хода танца ведут оба носителя — TogglePlay (пуск/пауза), FinishPlayback, StartAttempt, ResumeFromPause (откат на момент позы), RestartFromZero (duringCountdown — на ноль и стоит; видео — Stop+Zero+Play обоих), OnSpeedChanged, BackToLibrary, StopNow, MediaOpened media ставит media2 на время трека.
- 22:21 (записано в) MainWindow.cs: снимки two-views / two-views-duo / two-views-no-video; two-views-duo подключён к демо-профилям game-duo. Первая сборка после правок: 0 предупреждений, 0 ошибок (после фикса double.IsFinite — его нет в целевом фреймворке).
- 22:24 Проверки в регрессиях: media (--views 2: панель видна, media2Ok, расхождение ≤0,1 с через 2 с, пауза и «Сначала» ведут оба, S136 переключение на 1 вид), ui (откат «Продолжить» на обоих, ноль в перезапущенном отсчёте, старт с нуля), duo (панель в средней колонке, ширина 45%; у записи без видео второй призрак под углом второй камеры). В строки Say шагов добавлены media2/media2Ok/второй=исправлений.
- 22:26 Сборка 0/0; полный dotnet test: Voice 6 (+1 skip), View 87, Core 299, Capture 45 — не пройдено 0.

### Итог

Сделано (все правки в копии C:\work\dancelab-wt\t109b):

- `tools/player_trial/Program.cs` (+33 строки): `Options.Views`/`Options.Camera2`, разбор `--views 1|2` и `--camera2 cXX` (перекрывают файл настройки, вне диапазона — игнор), переносы в `WithSeq`, состояния снимков `--game-state two-views|two-views-duo|two-views-no-video`.
- `tools/player_trial/MainWindow.cs` (+519/−9): поля второго вида; media2 (Manual, Uniform, IsMuted, Volume 0) и secondGhost (ShowFloor/ShowLabels/ShowDirectionArrow false) в панели secondViewPanel (правый нижний угол ghostPanel, ширина 45% ширины ghostPanel, высота 16:9, рамка 2px `GameStyle.PanelBorder`, подпись «Ракурс N»: в игре число, в отладке код + расхождение в секундах); чтение `AppearanceStore.Load(AppearanceStore.DefaultPath)` при старте, `--views`/`--camera2` перекрывают; `ApplySecondViewSource` (файл второй камеры тем же правилом, что основной — замена cXX в имени + FindVideo; нет файла или запись без видео — призрак под углом второй камеры; при 1 виде ничего не грузит, S136); `UpdateSecondView` на каждом тике (размер, поправка расхождения >0,1 с со счётчиком `secondViewCorrections`, догон паузы/пуска, пауза на switchingCamera); `SetViewCount`; `ApplyVideoLayout` ведёт видимость панели; оба носителя ведутся во всех путях хода танца: TogglePlay, FinishPlayback, StartAttempt, ResumeFromPause (откат на момент позы, T109m), RestartFromZero (duringCountdown — на ноль и стоит до конца отсчёта, T109m5; видео — Stop+Zero+Play обоих), OnSpeedChanged, BackToLibrary (отмена отсчёта «К треками»), StopNow, MediaOpened media ставит media2 на время трека; MediaFailed media2 уводит вид в призрак (S133); в парной игре панель едет в средней колонке вместе с ghostPanel (UpdateDuoLayout без правок).
- Регрессии при `--views 2`: media — оба носителя открыты, расхождение ≤0,1 с через 2 с, пауза/«Сначала» ведут оба, переключение на 1 вид прячет панель и закрывает носитель (S135/S136); ui — ожидание media2Ok, откат «Продолжить» на момент позы у обоих, второй на нуле в перезапущенном отсчёте и после рестарта; duo — панель в средней колонке, ширина 45% средней колонки, у записи без видео второй призрак с `CameraYawRad = YawRad(secondViewCamera)`. В строки Say шагов добавлены `media2`, `media2Ok`, `второй=<исправлений>` (бриф п.6: строка Say тика в коде окна нет — трактовал как диагностические строки шагов регрессий и RestartDiag-строки «второй-вид-открыт»/«второй-вид-поправка»).
- Снимки: состояния `two-views`, `two-views-duo` (демо-профили game-duo + SetViewCount(2) до загрузки), `two-views-no-video` реализованы.
- GameChrome.cs не менялся: из S131-S133/S135/S136 в нём нет требований (полосы HUD докируются вне сцены, панель не перекрывается).

Прогнал:

- `dotnet build DanceLab.sln -p:NuitrackNet=...`: успешно, предупреждений 0, ошибок 0 (финальная, 22:26).
- `dotnet test DanceLab.sln -p:NuitrackNet=...`: не пройдено 0; пройдено: DanceLab.Core.Tests 299, DanceLab.View.Tests 87, DanceLab.Capture.Tests 45, DanceLab.Voice.Tests 6 (пропущен 1 — Fixtures_RecognizedAsTheirPhrases, без изменений).

Отложено до разрешения окон (тихий режим, не запускалось):

- Регрессии через обёртку по одной: `--seq gLO_sBM_cAll_d14_mLO5_ch01 --no-sensor --views 2 --regress media`; `--seq gLO_sBM_cAll_d14_mLO5_ch01 --no-sensor --views 2 --regress ui`; `--seq gLO_sBM_cAll_d14_mLO5_ch01 --ui game --views 2 --regress duo --no-sensor --players 2`; плюс прежние прогоны без `--views 2` (media, ui, duo) как регрессия невмешательства.
- Снимки через обёртку: `data/preview/pre-game/t109z-two-views.png` (`--game-state two-views --views 2`), `t109z-two-views-duo.png` (`--game-state two-views-duo --views 2 --ui game`), `t109z-two-views-no-video.png` (`--game-state two-views-no-video --views 2`, запись без видео, например gLO_sFM_cAll_d14_mLO1_ch09). Замер «наибольшее расхождение второго вида на десять секунд» — регрессия media при --views 2 (снимает за 2 с) и критик T109zd.

Не подтвердил / проблемы:

- Числа регрессий и снимков при `--views 2` не сняты: тихий режим запрещает запуски player_trial.exe; пути перечислены выше.
- «Строка Say тика» (бриф п.6, спека): в OnTick строки Say нет — добавил значения media2/media2Ok/второй в Say шагов регрессий и RestartDiag-события ведения; если ПМ имел в виду другую строку, уточнит — допишу.
- Живой вид окна (читаемость подписи, размер 45%, перекрытия с HUD) без снимка не проверялся — отложено до разрешения окон.
- Меню ракурса (строки «Ракурсы эталона», «Второй»), голос и сохранение настройки в appearance.json — задача T109zc, здесь не делались.
