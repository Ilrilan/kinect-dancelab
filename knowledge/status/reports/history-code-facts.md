# Разведка кода для контракта specs/player/trial-history.md

Статус: ГОТОВО (2026-12-17). Только чтение, код не менялся. Все пути абсолютные,
в тексте ниже — от корня репозитория C:\work\dancelab.

## Вопросы: все 1-9 собраны. Пробелы: пары «состояние → файл снимка» не существуют
в репозитории (файл снимка задаётся только аргументом --shot при запуске); кода
поиска «базовой/продвинутой связки с тем же номером» через ступень вверх нет —
есть только группировка внутри одного класса (BuildCards) и исполнений одной
связки (TakesOf).

---

## 1. Итог попытки

- Типы оценки: `TrialParams` — src/DanceLab.Core/Canonical/TrialScorer.cs:7-29
  (DeadZone 0.35, Saturation 1.0, ErrorThreshold 0.8, ShiftWindow 0.35, ShiftRate 0.1,
  RunningWindow 3.0, MinCoverageBones 4). `TrialScore` — там же :32-57: поля только
  для чтения `Running01` (:44), `Total01` (:47), `Errors` (:50), `Coverage` (:53),
  `ShiftSec` (:56). `TrialScorer.Update(tSec, user)` — :90-178, возвращает новый
  TrialScore на каждый кадр; отдельного «финального» метода у скорера нет.
- Поля окна: `private TrialScore? lastScore` — tools/player_trial/MainWindow.cs:346;
  `private double finalDurationSec` :180 («длительность трека, ClockSeconds на момент
  MediaEnded»); `coverageSum` :181 и `coverageCount` :182 (среднее покрытие для
  финала, т.к. TrialScore.Coverage — покрытие последнего кадра); копятся при каждом
  скоринге :1787-1792; сбрасываются при загрузке записи :1234-1237 и рестарте :3633-3636.
- Мастер-часы `ClockSeconds()` — MainWindow.cs:3243-3262: у видео возвращает
  `lastVideoSeconds = media.Position.TotalSeconds` (:3260); при смене ракурса —
  последнее значение (:3250-3253); у музыки после конца файла — конец файла плюс
  резервные часы (:3255-3258); без носителя — fallbackClock (:3245-3248).
- `FinishPlayback()` — MainWindow.cs:3323-3339: пауза носителя, `paused = true`,
  `finalDurationSec = ClockSeconds()` (:3336), затем `ShowFinalOverlay()` (:3337).
  Вызывается из конца видео (MediaEnded) :627 и конца движения у музыки :1664.
- `ShowFinalOverlay()` — MainWindow.cs:3389-3433: `score = lastScore`; если score
  null — карточка «Трек закончен» без оценки (--no-sensor или сенсор не видел
  танцора) :3393-3409; иначе «Трек пройден», `finalTotal.Text = (score.Total01*100)
  .ToString("0")+"%"` (:3415), среднее покрытие `coverageSum/coverageCount` (:3416),
  строки «Грубые ошибки: N», «Покрытие: N%», «Длительность: м:сс» (:3417-3419).
  Ставит `finalShown = true` (:3432). Второй вызов ShowFinalOverlay — :4086
  (сценарий регрессии ui).
- Прерывание игроком. Отдельного флага/события «попытка прервана» в коде нет.
  Пути выхода из попытки:
  - «К трекам» → `BackToLibrary()` — MainWindow.cs:1106-1115 (пауза носителя,
    `game.HideAllOverlays()`, экран Library); подписки :759-761 (game.FinalCloseClick,
    game.BackClick), :728-757 (подключение событий preGame).
  - Закрытие окна: `Closing += (s, e) => StopNow()` — MainWindow.cs:807;
    `StopNow()` :3948-3974 (останавливает таймеры, глушит сенсор, session = null).
  - Рестарт: R / «Старт» → `RestartFromZero()` :3633-3636 сбрасывает lastScore,
    coverage; `StartAttempt()` :3343-3362 прячет финал и перезапускает отсчёт.
  - Пауза Space → `TogglePlay()` :3264-3306.
  Позиция носителя в момент прерывания доступна через `ClockSeconds()` — и на
  BackToLibrary (media.Pause только ставит паузу, mediaOk не сбрасывается), и до
  StopNow (Closing идёт до Dispose сессии). Значение в `finalDurationSec` пишется
  только в FinishPlayback; при прерывании его никто не пишет.
- Откуда имя/стиль/уровень/скорость в момент итога. ShowFinalOverlay их не читает —
  они доступны из полей окна: `private List<RecordEntry> catalog` :280,
  `gameCatalog` :281, `TitleEntry(seq)` :2264-2277 (ищет запись по opts.Seq в
  catalog, иначе лениво грузит каталог игры), `GameTrackTitle(seq, gameForm, entry)`
  :2290-2330 — «стиль · песня» для полных танцев, «стиль · базовая/продвинутая
  связка N» для связок (парсинг имени gXX_sYY_cAll_..._mXXN_...), в отладке
  «LO · базовый · mLO5» (:2322-2324). Запись текущего трека — `LoadRecord(seq)`
  :1221 (грузит эталон data/derived/trial/<seq>.canonical.json :1248).
  Скорость: `private double speedFactor = 1.0` :425; `media.SpeedRatio = speedFactor`
  :572; сеттер :3589 (`speedFactor = v`), слайдер/ступени карточки :1053, :3592.

## 2. Сенсор

- Аргумент: `o.NoSensor = Array.IndexOf(args, "--no-sensor") >= 0;` —
  tools/player_trial/Program.cs:323; в туре форсируется `o.NoSensor = true` :362-365.
- Хранение: `public bool NoSensor { get; private set; }` — Program.cs:197;
  копится в опции запуска :246.
- Проверка: только `opts.NoSensor` в MainWindow.cs — строки 1568, 1589 (старт сенсора
  пропускается), 1759, 1963, 2046 (скоринг/показ оценки пропускается),
  2031 (`game.SetScore(!opts.NoSensor && session != null && score != null, ...)`),
  2224 (плашка sceneNoSensor). Дополнительно отсутствие сенсора видно как
  `session == null` (например :1963, :2031).

## 3. Профиль

- `ProfileStore` — src/DanceLab.Core/Profiles/ProfileStore.cs:15 (public static).
  Файл data/profiles/profiles.json; `DefaultPath` :20, вычисление :324-334 —
  ближайший предок каталога сборки с DanceLab.sln, иначе каталог сборки, затем
  data/profiles/profiles.json. Формат: `formatVersion` (константа 1, :17),
  `currentId`, `profiles[]` с id, name, colorHex, createdUtc, lastUsedUtc,
  tutorialDoneUtc, versions[7 чисел] (:82-193, DTO :336-377). Load при любой
  неудаче даёт `ProfileStoreState.Empty` (:31-43); Save через временный файл
  path+".tmp" и File.Replace/File.Move (:46-79); даты `yyyy-MM-ddTHH:mm:ssZ`
  (UtcSecondsConverter :380-392). Открытые методы: Load(:31), Save(:46);
  «создание/удаление профиля» в самом хранилище отсутствует — это делают вызывающие.
- `UserProfile` — src/DanceLab.Core/Profiles/UserProfile.cs:10 (неизменяемый):
  Id :16, Name :18, ColorHex :20, CreatedUtc :22, LastUsedUtc :24, TutorialDoneUtc :27,
  Versions :30 (не старше MaxVersions=20, :13), Reference :33 (среднее версий).
  Фабрики: Create :48, Restore :65; With* :98-137 (WithName, WithColor, WithLastUsed,
  WithVersion :114, WithTutorialDone :131).
- `ProfileStoreState` — src/DanceLab.Core/Profiles/ProfileStoreState.cs:10
  (Profiles + CurrentId).
- Экран профиля: строит PreGameChrome (tools/player_trial/PreGameChrome.cs).
  Состояние `profileState` :179, `SetProfiles(ProfileStoreState)` :749. Разделы —
  режимы `ProfilePanelMode` :251-257 (Nothing, Details, Edit, Delete) и
  `RebuildProfilePanel()` :1579-1593: список (строки `MakeProfileRow` :1517,
  аватар :1546), сведения `MakeProfileDetails` :1640-1671 (имя, строка мерок
  `MeasuresText` :1617-1631, кнопки «Выбрать»/«Изменить»/«Удалить»), правка
  `MakeProfileEditor` :1676-1762 (имя, палитра 6 цветов :260, мерки,
  «Перезаписать мерки», «Сохранить», «Отмена»; SaveEditor :1767).
  Подтверждение удаления: `MakeDeleteConfirm()` :1801-1837 — «Удалить профиль
  Имя?» (конкатенация :1805), кнопка «Удалить» с красным текстом RGB(0xE5,0x39,0x35)
  (:1810-1814), «Отмена»; событие `ProfileDeleted` :310 наружу.
- Текущий профиль в потоке попытки: поле окна
  `private ProfileStoreState profiles = ProfileStoreState.Empty` — MainWindow.cs:251;
  путь файла `profilesPath` :254, вычисляется :727-730 (opts.Profiles →
  ProfileStore.DefaultPath, относительный путь от RepoRoot). Пишется после каждой
  правки: `ApplyProfiles` → `SaveProfiles()` → `ProfileStore.Save(profilesPath,
  profiles)` :1181-1216. Текущий — `profiles.CurrentId`; смена отслеживается через
  `appliedProfileId` :257, :1185-1190 (сброс калибровки тела). Отдельного свойства
  «текущий профиль» (объект UserProfile) в окне нет — берётся поиском по Id
  (например :3114, `p.Id == id ? p.WithVersion(measures)`).

## 4. Карточка записи танца

- Экран карточки записи строит `PreGameChrome.RebuildRecord()` —
  tools/player_trial/PreGameChrome.cs:1842-2044 (описание :1839-1841).
  Правая колонка: заголовок `entry.Full ? "Полный танец · " + entry.GenreName :
  ("Продвинутая связка "/"Базовая связка ") + entry.TypeNo` — :1899-1903;
  название (песня/DanceTitle) :1912-1928; «Длительность м:сс» :1929-1934; строка
  «Сложность» + звёзды :1936-1943 (difficultyRow); ряд «Скорость» 13 + четыре
  ступени из GameChrome.SpeedSteps :1949-1961 (speedLine, событие SpeedSelected
  :283); кнопки «Старт»/«Назад» :1963-1970. Очередная строка добавляется
  `info.Children.Add(...)` / `buttons.Children.Add(...)` (:1911, 1928, 1934,
  1943, 1961, 1966, 1970). Подсветка скорости — PreGameChrome.SetSpeed :855-862
  (окно зовёт MainWindow.cs:1053, :3592).
- Карточки в сетке библиотеки: `MakeRecordCard(RecordCard)` —
  PreGameChrome.cs:2260-2310 (танец: название, вторая строка длительность + звёзды
  :2268-2285; связка: «Связка N» :2288). Класс `RecordCard` :264-271 (GenreCode,
  Full, Advanced, TypeNo, Takes). Группировка `BuildCards(genreCode, advanced,
  full)` :1363-1415: полные — карточка на запись; связки — поиск карточки
  `cards.Find(c => c.TypeNo == entry.TypeNo)` :1397 внутри стиля и класса,
  сортировка исполнений CompareTakes.

## 5. Каталог

- Строка каталога: `RecordEntry` — tools/player_trial/RecordCatalog.cs:12-152.
  Поля: Seq :34 (gLO_sBM_cAll_d14_mLO5_ch02), GenreCode :36 (LO), GenreName :39
  (русское название стиля), Advanced :41 (sFM), TypeNo :43 (номер типа, без m),
  Source :45 (smpl/coco/motorica/finedance), Full :48, Dancer :51 (цифры после _d),
  Title :54 (название песни), Music :57 (токен music=), HasVideo :65.
- Загрузка `RecordCatalog.Load(setPath)` :204-255: токены через пробел — имя,
  жанр, уровень basic/advanced/full, номер m0, источник, дальше токен music= и
  название; сортировка `Compare` :288-333 (GenreOrder :162-166; класс
  basic→advanced→full :297-298: `a.Full ? 2 : a.Advanced ? 1 : 0`; номер типа как
  число, номер танцора как число). Каталог игры `LoadGame` :262-279 — все файлы
  game-catalog*.txt из specs/player по алфавиту.
- Примеры строк (specs/player):
  - game-catalog.txt (AIST++, связки): `gJB_sBM_cAll_d07_mJB0_ch01 JB basic m0 smpl`;
    `gJB_sBM_cAll_d08_mJB0_ch01 JB basic m0 smpl`; `gJB_sBM_cAll_d07_mJB1_ch01 JB basic m1 smpl`.
  - game-catalog-finedance.txt: `fd052 BR full m1 finedance music=data/finedance/extracted/finedance/music_wav/052.wav AlphaTeam`;
    `fd054 BR full m2 finedance music=.../054.wav Banger`; `fd057 BR full m3 finedance music=.../057.wav Breakers_Revenge`.
  - game-catalog-motorica.txt: `kthstreet_gKR_sFM_cAll_d01_mKR1_ch01 KR full m1 motorica music=data/motorica/extracted/motorica_dance_dataset/wav/kthstreet_gKR_sFM_cAll_d01_mKR1_ch01.wav -`;
    `kthstreet_gKR_sFM_cAll_d01_mKR3_ch03 KR full m2 motorica music=.../kthstreet_gKR_sFM_cAll_d01_mKR3_ch03.wav -`;
    `kthstreet_gKR_sFM_cAll_d01_mKR4_ch04 KR full m3 motorica music=.../kthstreet_gKR_sFM_cAll_d01_mKR4_ch04.wav -`.
- Поиск «той же ступени/номера»: метода «ступень выше» (basic→advanced→full) нет.
  Есть: `TakesOf(RecordEntry)` — MainWindow.cs:1060-1073 (исполнения одной связки:
  фильтр `!e.Full && e.GenreCode == entry.GenreCode && e.Advanced == entry.Advanced
  && e.TypeNo == entry.TypeNo`); `TakeKey` — MainWindow.cs:1076-1080
  (`GenreCode + "|" + (full|advanced|basic) + "|" + TypeNo`); `BuildCards` —
  PreGameChrome.cs:1363-1415 (группировка по стилю+классу+номеру; рядом
  basicCards/advancedCards :2110-2111). Ступень определяется полями Full,
  Advanced, TypeNo, GenreCode.

## 6. Снимки состояний --game-state

- Список значений — tools/player_trial/Program.cs:300-313: play, pause, countdown,
  final, camera, library, library-advanced, library-full, library-full-last,
  record, profile, login, login-count, login-known, login-new, login-timeout,
  login-timeout-new, login-remeasure, gesture-point, gesture-dwell, gesture-pause,
  voice-heard, tutorial-point, tutorial-dwell, tutorial-nod, tutorial-shake;
  другое значение — игнор. Применение — MainWindow.cs ApplyStartup() :1403-1520
  (preGameState :1407-1417; каталог игры + stats.tsv :1435-1437).
- Пар «состояние → файл снимка» в репозитории НЕТ: файл снимка задаётся только
  аргументом `--shot <файл>` (Program.cs:335 ShotPath, :336 --shot-after), снимки
  лежат в data/ вне репозитория. Будущих состояний profile-history и
  profile-recommend в коде нет (grep: только specs/player/trial-history.md:55).
- Демо-данные: `DemoProfiles.Build(withDemo, demoCurrent)` —
  tools/player_trial/DemoProfiles.cs:29-41 («Демо» с мерками синтетической позы,
  «Аня», «Гость»; в памяти, на диск не пишется — заголовок файла :1-3). Выбор
  источника — MainWindow.cs:1442-1449: preGameState == null → рабочий файл
  `ProfileStore.Load(profilesPath)`; login|login-count|login-new|login-timeout-new →
  DemoProfiles.Build(false,false); login-known|login-timeout|login-remeasure →
  Build(true,false); остальные состояния → Build(true,true). Демо-ритуал:
  ritualDemo :1424, :1475; ritualDemoStand :1476; прогон шагом 1/30 с :1484-1501.

## 7. Пути

- Базовый каталог: `RepoRoot()` — MainWindow.cs:4032 (ближайший предок каталога
  бинарника с DanceLab.sln), дублируется в Program.cs:157 и RecordCatalog.cs:404-413;
  аналогично `ProfileStore.ComputeDefaultPath()` — src/DanceLab.Core/Profiles/ProfileStore.cs:324-334.
- Использования: эталон data/derived/trial/<Seq>.canonical.json — RecordCatalog.cs:382,
  MainWindow.cs:1248, :4182; таблица показателей data/derived/trial/stats.tsv —
  MainWindow.cs:1437; камеры data/derived/trial/<seq>.cams.json — FrameScan.cs:57;
  видео data/aist/video/10M — MainWindow.cs:3984-3990; профили
  data/profiles/profiles.json — ProfileStore.cs:333.
- Производных кешей ПО ПРОФИЛЮ в коде нет — единственный файл по профилю:
  data/profiles/profiles.json. data/derived/trial — кеши по записям каталога,
  не по профилю.

## 8. Тесты

- Проекты (tests/):
  - DanceLab.Capture.Tests: CaptureSessionTests, FloorTests, LiveRecorderTests,
    PreflightAndImageTests, RecordTests, SensorIntegrationTests, StreamStatsTests;
    помощник FakeSource.cs.
  - DanceLab.Core.Tests: CanonicalTests, CanonicalizerTests, DifficultyScaleTests,
    GestureTests, HeadingUnwrapperTests, PoseReconstructorTests, ProfileStoreTests,
    ProfileTests, RitualDemoTests, RitualTrackerTests, TorsoFrameTests, TrackStatsTests.
  - DanceLab.View.Tests: CameraRingTests, FrameFollowerTests, FramingPlanTests,
    MediaQuirksTests, SceneFollowerTests, ScreenBoxTests, TourScheduleTests.
  - DanceLab.Voice.Tests: VoiceTests.cs.
- Тесты скорера: tests/DanceLab.Core.Tests/CanonicalTests.cs:640-780+.
  Фикстуры синтетические: CanonSynth.Track(600, 60), CanonSynth.Motion(t),
  CanonSynth.Tilted(dev, validBones); StaticTrack() :681-682. Стиль — xunit
  [Fact]/[Theory+InlineData] (:641, :660-663), цикл scorer.Update(k/30.0, ...) по
  кадрам. InternalsVisibleTo не используется (grep по src/tests/tools — 0):
  TrialScorer/TrialScore публичные (TrialScorer.cs:69, :32). Внутренние типы
  player_trial (internal: RecordEntry — RecordCatalog.cs:12, PreGameChrome) юнит-тестами
  не покрыты — проверяются внутриоконными регрессиями
  `--regress media|ui|pregame|music|catalog` (Program.cs:345-349; сценарии
  MainWindow.cs:4779+; лог и скриншот в data/preview). ProfileStoreTests —
  tests/DanceLab.Core.Tests/ProfileStoreTests.cs:13-25: временный каталог в
  конструкторе, удаление в Dispose, круг Save→Load. Csproj Core-тестов: net48,
  xunit 2.7.0, Microsoft.NET.Test.Sdk 17.9.0.

## 9. Вспомогательное

- Process.Start / ProcessStartInfo: нет нигде (grep по src/ и tools/, без bin/obj —
  0 вхождений). Единственный DllImport — kernel32 в src/DanceLab.Capture/ImageRun.cs:75
  (не запуск процесса). Готового кода запуска стороннего процесса (для локальной
  модели) нет.
- Таймеры: DispatcherTimer окна 33 мс — MainWindow.cs:330; countdownTimer 1 с —
  :141; StopwatchLike (Stopwatch с SetRate) — :420, :442; Stopwatch сессии —
  PlayerSession.cs:23. Выгрузка ресурсов БЕЗ таймера: `RecordEntry.ReleaseTrack()`
  — RecordCatalog.cs:147-151; зовётся при листании страниц библиотеки —
  PreGameChrome.cs:2247-2253 (эталоны записей вне показанной страницы, текущая
  запись не трогается). Автовыгрузки по таймеру нет.
- JSON: System.Text.Json — src/DanceLab.Core/Profiles/ProfileStore.cs:5-6
  (чтение вручную JsonDocument.Parse, запись JsonSerializer.Serialize; camelCase,
  WriteIndented, даты до секунды — :23-28, конвертер :380-392). Newtonsoft.Json
  не используется.
- Текстовые шаблоны: в основном конкатенация и ToString("0", InvariantCulture);
  `string.Format` — PreGameChrome.cs:2427-2432 (FormatDuration "{0}:{1:00}");
  FormatClock — GameChrome.cs:878. Заголовок карточки — конкатенация
  "Полный танец · " + GenreName (PreGameChrome.cs:1900).
- Целевая версия и пакеты окна: tools/player_trial/PlayerTrial.csproj —
  TargetFramework net48, UseWPF true, OutputType WinExe, AssemblyName player_trial;
  PackageReference нет — только ProjectReference на DanceLab.Capture/.Kinect/.Nuitrack/
  Core/View/Voice и `<Reference Include="System.Speech" />`.
