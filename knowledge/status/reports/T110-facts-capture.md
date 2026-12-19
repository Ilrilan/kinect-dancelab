# T110: факты про запись данных сенсора и их воспроизведение

Дата: 2026-12-19, московское время 15:12. Разведка только-чтение.

## 1. specs/capture/index.md

- Статус: realisation, revision 2 (строки 3-4).
- Сценарии (по одной строке):
  - S1 (строка 52): слой отдаёт координаты суставов и метку времени кадра.
  - S2 (строка 54): две реализации одного интерфейса Kinect SDK 2.0 и Nuitrack, C#.
  - S3 (строка 56): запись замеров отдельными прогонами на каждый трекер, одновременно не запускаются.
  - S4 (строка 58): вместе со скелетом пишется вся информация о сцене с трекера (высота пола, дальность стен).
  - S5 (строка 60): отдельный режим зонда 5-10 с сырых кадров глубины и цвета, кадры накапливаются в памяти, сброс после остановки, вне репозитория, около 1,5-3 ГБ на прогон.
  - S6 (строка 63): просмотрщик sensor_view, живые данные, три режима трекера, автостоп 3 минуты, достройка, призрак-силуэт; запись из окна: «кнопка „Старт записи“ с заданной длительностью в секундах, после нажатия пауза 5 секунд с крупным обратным отсчётом», запись «в тот же формат skeleton.jsonl, что и у зонда, в папку data/captures/<время>_<трекер>_<название>», «красный индикатор и оставшееся время, Enter или кнопка останавливают запись досрочно», «Источник при этом не перезапускается».
  - S7 (строка 67, предложение агента, не подтверждено): расчёт SceneInfo из короткой записи глубины при калибровке.
- Контракт записи (строки 29-33): JSON Lines, одна строка на кадр: время устройства и хоста, id трекера и сенсора, суставы с координатами в метрах и уверенностью (или Inferred). Метаданные в первой строке: трекер, версия, дата, сценарий, ширина/высота кадров глубины и цвета. «Карты глубины и цвета не записываются (S13)» (строка 13).
- Формат файла (строки 133): «Файл skeleton.jsonl по схеме specs/capture/schemas/capture-record.schema.json: первая строка header, далее frame по кадру»; асинхронная буферизованная запись, при переполнении буфера запись останавливается с ошибкой.
- Каталог прогона (строки 137-143): data/captures/<дата-время>_<трекер>_<сценарий>/, внутри run.json, depth.bin (uint16 LE, мм), color.bin (формат из run.json, без сжатия), depth.times.jsonl, color.times.jsonl, skeleton.jsonl.
- Частота (строки 163-167): измерено Kinect SDK 30,0 кадр/с (интервал 33,3 мс, разброс 0,5 мс); глубина 512x424, цвет 1920x1080 YUY2; «Плоскость пола приходит в каждом кадре тела, даже когда людей в кадре нет».
- Поля кадра скелета (строки 119-122): SkeletonFrame: DeviceTimeUs, HostTimeUtcTicks, Users (TrackedUser: Id, Joints), Scene (может null); RawJoint: Name, X, Y, Z, Conf (double?), State (tracked/inferred/not-tracked/null). SceneInfo (строка 122): FloorPlane (4 числа или null), Other (словарь).
- Интерфейс IPoseSource (строки 105-110): TrackerId, Sensor, Start, Stop, event FrameReceived. IRawImageSource (строки 111-115): StartImages/StopImages, DepthReceived, ColorReceived.
- Размер записи в МБ/мин: в спеке НЕ написан (есть только оценка 1,5-3 ГБ на прогон глубины+цвета, строка 60).
- Воспроизведение записи: отдельного сценария S<N> про воспроизведение нет; упоминание в Tasks строка 189: «Тестовый просмотрщик tools/sensor_view (S6): ... воспроизведение записи; проверен на живом Kinect SDK и Nuitrack скриншотами окна».
- Ревизия 2, отличия (строки 193-203): IPoseSource.IsAvailable; CaptureSession.Run(pose, images, options) возвращает 0/2/3/4; буферы; цвет YUY2 (Kinect) / RGB24 (Nuitrack); версия трекера после старта; Nuitrack: параметры камеры в SceneInfo.Other, «Плоскость пола Nuitrack не отдаёт», «Kinect SDK отдаёт FloorClipPlane в каждом кадре тела» (строка 202).

## 6. Записи на диске (data/captures, содержимое не читалось)

28 подкаталогов, все от 17 ноября 2026. Три крупные записи с глубиной+цветом (по ~718-723 МБ: kinect room-corner и kinect drift-01..10, имена по шаблону <дата-время>_<трекер>_<сценарий>). Остальные 0.7-8 МБ (только скелет, по ~1-2 МБ): static-front-person, spin-lr-arms-down (kinect/nuitrack), spin-then-hands-cnn, spin-two-then-hands, nocolor-static, cfg-read, gpu-check, gpu-check2, arms-forward-sweeps (6.5M), nuitrack-arms-sweep, nuitrack-native_nui-native-arms/-spin/-arms-2, kinect-face. Полный список имён и размеров: см. вывод команды du -sh (28 строк). Записей после 17.11.2026 нет.

## 2. tools/sensor_probe/Program.cs

- Ключи командной строки (разбор, строки 62-75): `--tracker`, `--scenario`, `--mode`, `--duration`, `--sensor-id`, `--out`, `--nuitrack-engine`, `--nuitrack-set`, `--no-color-sensor`, `--countdown`. Использование (строки 37-40): «sensor_probe --tracker kinect|nuitrack --scenario <имя> --mode skeleton|depthcolor [--duration <секунд, 10>] [--sensor-id <имя, sensor-1>] [--out <папка, data/captures>] [--nuitrack-engine <CNN_HPE|config, CNN_HPE>] [--countdown <секунд, 3>]».
- Значения по умолчанию (строки 20-32): Scenario "unnamed", Mode "skeleton", Duration 10, SensorId "sensor-1", Out Path.Combine("data","captures"), NuitrackEngine "CNN_HPE", Countdown 3.
- Проверки (строки 83-96): tracker только kinect|nuitrack; mode только skeleton|depthcolor; duration 0-120 с.
- Коды выхода (строки 14-18, 40): 0 успех, 1 ошибка аргументов, 2 отказ предпроверки памяти, 3 нет сенсора, 4 переполнение буфера.
- Что пишется и куда: RunDirectory = Path.Combine(o.Out, stamp + "_" + tracker + "_" + scenario), stamp yyyyMMdd-HHmmss (строки 148, 152); режим depthcolor включает Images (строка 154); сам прогон делает CaptureSession.Run(h.Pose, h.Images, options) (строка 180) — логика в библиотеке, консоль только разбирает аргументы (там же skeleton.jsonl для режима skeleton). Enter в консоли ставит StopRequested (строки 159-177). Вывод результата: «Кадров скелета: …, глубины: …, цвета: …» (строка 182).

## 3. tools/sensor_view (запуск и воспроизведение из окна)

Файлы исходников: LiveSession.cs, MainWindow.cs, Program.cs, SensorView.csproj, SkeletonCanvas.cs.

- Элементы управления (MainWindow.cs): ComboBox трекера с тремя режимами (строки 51-54: Kinect SDK 2.0 / Nuitrack нативный / Nuitrack AI), кнопка «Старт» (22), галки «Глубина», «Достройка», «Призрак» (23-25), «Автостоп, мин» limitBox по умолчанию «3» (26, 78-79), «Запись, с» recSecondsBox по умолчанию «30» (27, 80-82), «название» recNameBox по умолчанию «viewer» (28, 83-85), кнопка «Старт записи» (29, клик 88). Enter во время записи/отсчёта останавливает или отменяет (89-96).
- Порядок записи (OnRecordButton, строки 333-356): сначала должен быть запущен просмотр (341-345); длительность из поля, минимум 1 с, иначе 30 (347); название чистится до имени файла (348-350); состояние Countdown. Отсчёт: RecCountdownSeconds = 5 (316), оверлеи «Запись через N» и «Отойдите от сенсора» (397-399), отмена до начала (367-370).
- Начало записи (строки 403-410): папка RepoRoot()/data/captures/<yyyyMMdd-HHmmss>_<ключ трекера>_<название> (405-406), затем s.StartRecording(dir, recScenario) (407) → LiveSession.StartRecording → LiveRecorder.Start(pose, directory, scenario, Version, Engine) (LiveSession.cs 100-104). Источник не перезапускается.
- Во время записи: автостоп по recSeconds (423-428), оверлей «● ЗАПИСЬ, осталось N с» (431-433), статус с числом кадров (434); остановка досрочно — Enter или кнопка (StopRecordingNow, 358-387).
- Воспроизведение: ключи командной строки окна `--replay <путь>` и `--replay-from <сек>` (142-148, комментарий параметров 132); LoadReplay (245-263) читает файл через SkeletonRecordReader(File.OpenRead(path)) (247), прогоняет все кадры через MultiUserReconstructor (251-256), блокирует «Старт» и выбор трекера (260-261), статус «Воспроизведение записи: <папка> (<сценарий>)» (262); тик рисует кадры по времени OnReplayTick (265-269, вызов 629). Путь — до skeleton.jsonl (файл открывается напрямую).

## 4. src/DanceLab.Capture (+ Kinect, + Nuitrack)

Файлы библиотеки: CaptureSession.cs, Frames.cs, ImageRun.cs, LiveRecorder.cs, SkeletonRecord.cs, StreamStats.cs. Реализации: KinectPoseSource.cs (Kinect), NuitrackPoseSource.cs (Nuitrack).

- IPoseSource (Frames.cs 194-210): TrackerId («kinect-sdk-2 или nuitrack», 196-197), Sensor (199), IsAvailable (201-202), Start/Stop (204-206), event FrameReceived Action<SkeletonFrame> (208-209, «вызывается на потоке трекера, подписчик не должен блокировать»). IRawImageSource (212-221): StartImages/StopImages, DepthReceived, ColorReceived.
- Кадр скелета SkeletonFrame (132-171): DeviceTimeUs, HostTimeUtcTicks, Users, Scene (SceneInfo?), FloorY (высота пола, 148-154; «в записи живёт внутри scene.other»).
- Сустав RawJoint (40-60): Name, X, Y, Z (метры, система сенсора), Conf (double?, уверенность), State («tracked, inferred, not-tracked или null», 58-59). TrackedUser (62-72): Id, Joints.
- SceneInfo (75-117): FloorPlane — «ax+by+cz+d=0 в системе сенсора, метры, или null» (88-89, ровно 4 числа, 79-82); Other — словарь (91); статический FloorYFromPlane (99-116). FloorSource enum (120-130): Estimating / Tracker / Ankles.
- ImageFrame (174-192): DeviceTimeUs, HostTimeUtcTicks, Width, Height, Format, Data. SensorInfo (23-37): Id, Serial, Depth, Color (FrameSize: Width, Height, Fps, Format, 7-21).
- Запись: SkeletonRecordWriter (SkeletonRecord.cs 51-302) — не блокирует поток трекера, кадр в ограниченную очередь, сериализация в отдельном потоке (46-50), при переполнении CaptureBufferOverflowException (37-44, 85-88). Заголовок (185-218): kind=header, formatVersion=1, tracker{id,version,engine}, sensor{id,serial,depth,color}, recordedAtUtc, scenario, note. Кадр (220-301): kind=frame, n, deviceTimeUs, hostTimeUtcTicks, users[{id, joints[{name,x,y,z,conf,state}]}], scene{floorPlane, other}; FloorY кладётся в scene.other (272-288).
- Чтение «из записи» ЕСТЬ: SkeletonRecordReader (SkeletonRecord.cs 304-463) — конструктор от Stream (309-314, Header из первой строки 312-316), ReadFrames() → IEnumerable<SkeletonFrame> (318-330), floorY читается из scene.other (449-454). Но это читатель-перечисление, а НЕ источник IPoseSource: реализация PoseSource «из записи» (Replay/Playback-класс с подпиской FrameReceived) в библиотеке не найдена — в списке файлов src/DanceLab.Capture* таких классов нет, слово Replay встречается только в tools/sensor_view/MainWindow.cs (LoadReplay, 245).
- LiveRecorder (LiveRecorder.cs 10-84): запись скелета с уже запущенного источника по требованию, «тот же формат skeleton.jsonl и тот же писатель, что в CaptureSession. Источник не запускается и не останавливается» (6-8); Start(pose, directory, scenario, trackerVersion, engine) создаёт папку и skeleton.jsonl (32-39), Stop() возвращает число кадров (42-62).
- KinectPoseSource отдаёт FloorY из FloorClipPlane (Frames.cs 148-151: «KinectPoseSource считает её из FloorClipPlane каждого BodyFrame… Nuitrack пола не даёт — null»); в sensor_view Kinect создаётся с EnableFace = true (LiveSession.cs 67).

## 5. tools/player_trial (подача записи вместо живого сенсора)

- Способа подать запись вместо живого сенсора НЕТ: в Program.cs нет ключей --capture/--play/--replay/--record (grep по Program.cs и MainWindow.cs дал 0 вхождений по этим словам; разбор аргументов на строках 620-678: --players, --camera, --views, --camera2, --no-sensor (654), --ritual-demo (655), --fullscreen (658), --zoom, --speed, --shot, --shot-after). SkeletonRecordReader в player_trial не используется (grep — 0 вхождений).
- Как игра получает кадры: PlayerSession оборачивает IPoseSource (PlayerSession.cs 17-36): подписка pose.FrameReceived += OnSkeleton (35), обработчик кладёт достроенный кадр в latest (117-134), свойство Latest (84-93), TryGetUser (96-102). Документация класса: «Урезанная копия tools/sensor_view/LiveSession.cs для пробы: без глубины и записи» (12-14). Но запись у игры всё же есть, см. ниже.
- Создание сессии: StartAsync (MainWindow.cs 9365-9409): created = PlayerSession.Create(key) (9378), created.Start() (9379), после успеха created.Source.FrameReceived += TrackFloorY (9407). Пуск по флагам: `if (!opts.NoSensor) { wantRunning = true; await StartAsync(); }` (3623-3627 и 3652-3656).
- Тик: DispatcherTimer с интервалом 33 мс (MainWindow.cs 830), в обработчиках кадр берётся опросом `s.Latest` (строки 3867, 4348, 4653, 4849, 4902, 5623, 5773, 6232, 6361, 7398).
- Ключ --no-sensor: Program.cs 654 «o.NoSensor = Array.IndexOf(args, "--no-sensor") >= 0;». Эффект: сенсор не запускается (3623, 3652), статус «Идёт проба: …, без сенсора (--no-sensor). Space: пауза/плей, R: рестарт.» (3661), скоринг подменяется ручной оценкой («оценка задана руками (--no-sensor)», 11714), «без оценки (lastScore null: --no-sensor, сенсор не видел танцора)» (168, 8279).
- Своя запись данных сенсора в игре ЕСТЬ: кнопка recordButton «Запись» (MainWindow.cs 70), ToggleRecord (9246-9282): папка data/captures/<время>_<s.Key>_trial_<секвенция> (9258), recorder = LiveRecorder.Start(s.Source, dir, "trial_" + opts.Seq, …) (9259), стоп StopRecorder → r.Stop() (9265-9282). Формат тот же skeleton.jsonl (через LiveRecorder). Другие писатели рядом с кадрами — не сенсорные: BinaryWriter на 11149 пишет WAV (нарезка аудио, 11130-11164), StreamWriter у StillScan.cs 66 и WriteAllLines у FrameScan.cs 210-211 — TSV/логи регрессий.
- Состояния игры под «все движения» владельца уже есть как --game-state (Program.cs 600-616): вход «Три счёта» — login, login-count, login-new, ritual-timeout (602-604); наведение рукой — gesture-point (608), gesture-pause (609); кивок — tutorial-nod, покачивание — tutorial-shake (615); поза остановки — "stop-pose" (MainWindow.cs 3644-3649, синтетический кадр StopPoseDemo.Pose() на 3649).

## 7. Документы и заметки

docs/ про захват и записи (имя :: первая строка):
- docs/sensor-probe-howto.md :: «# Запись замеров с сенсора: как запускать»
- docs/sensor-measurements.md :: «# Замеры на сенсоре»
- docs/kinect-v2-dropouts.md :: «# Kinect v2: обрывы потока на Windows 11 (разобрано 2026-11-16)»
- docs/scene-from-depth.md :: «# Сведения о сцене из глубины: что получается, а что нет»
- Остальные (aist-format-findings, aist-inventory, aist-missing-motions, local-model, long-dance-datasets, long-dance-registry, ux-review-game-mode) — про датасеты/модель/UX, не про захват.

knowledge/zettel/: по букве задания (слова «запись», «захват», «capture» в ИМЕНИ файла или ПЕРВОЙ строке) совпадений нет: в именах таких слов нет, первые строки всех заметок — «---» (YAML-frontmatter). По frontmatter (первые 6 строк) слово «запись/записи» есть в aist-camera-facing-and-ring-orientation, aist-video-lookup-and-music-start, framing-plan-look-ahead, no-catalog-sized-work-at-startup, open-music-candidates-narrow-queries, regression-through-real-entry-point, report-after-crosscheck — но все они про записи AIST++, каталог треков и регрессии, не про захват сенсора. Заметки по железу сенсора (упомянуты в AGENTS.md): kinect-hardware-status.md, kinect-overheat-limit.md, second-sensor-plan.md.

## 6 (дополнение). Одна папка записи изнутри

data/captures/20261117-112055_kinect_static-front-person/ содержит единственный файл skeleton.jsonl (1 355 291 байт). Содержимое не читалось.

## Пропущено

- Не читал полностью CaptureSession.cs, ImageRun.cs, KinectPoseSource.cs, NuitrackPoseSource.cs (ссылки взяты из спеки, зонда и обёрток LiveSession/PlayerSession).
- Не читал SkeletonCanvas.cs (рисование в sensor_view).
- data/profiles, data/scene/scene.json, credentials.json и содержимое data/captures не читал (ограничения задания).
- Размер записи в МБ/мин в спеке не задан; фактические скелетные записи — 0.7-6.5 МБ на папку, длительность прогонов в именах не отражена, пересчёт на минуту не делал.
