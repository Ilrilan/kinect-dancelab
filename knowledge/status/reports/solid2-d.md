# SOLID критик 2, буква D (инверсия зависимостей), T112s

Статус: готово

принять с замечаниями

Объём: tools/player (окно, вход, поток, фичи, виды, голос, регрессии) и src/DanceLab.Core; слой захвата только как зависимость. Счётчик: node tools/code_size/code_size.ts 200: файлов 1883, длиннее 200 строк кода 0, 151-200: 250, всего 156005. База скилла (SKILL.md, principles, smells, detectors) и эталон specs/player/architecture.md прочитаны; порядок процедуры соблюдён (карта, правило зависимостей, детекторы, чтение сигнальных файлов). Среда сбойная: сборка, тесты и player не запускались, только чтение, поиск и счётчик.

## Находки (новые)

№ | серьёзность | принцип или правило | доказательство | что не так | направление
1 | важно | принцип 1 эталона (architecture.md:16): фича не ссылается на WPF-класс вида; правило 9 шаблона выноса (architecture.md:265): контролы вида фиче не передаются | поверхности фич типизированы WPF-контролами: ICarrierEventsHost.cs:17 (MediaElement Media, Media2), IRecordCardFeatureHost.cs:23-24, IRecordCardLoaderHost.cs:36-37, IRecordCardSpeedHost.cs:17 (MediaElement); члены-пересылки в телах фич: AngleRing.cs:40 (Canvas), SettingsWindowChrome.cs:21-22 (Grid), SceneFeature.cs:140-141 (TextBlock), SceneSetupFeature.cs:106 (Grid, файл в полёте у T112s-b12), RecordCardFeature.cs:108-118, RecordCardSpeed.cs:69-70, RecordCardStart.cs:51-56; MediaFeature.cs:37 получает MediaElement параметром конструктора. Детектор: grep -rnE "(TextBlock|Canvas|MediaElement|Grid) [a-zA-Z]+ =>" tools/player/Features: около 30 членов в 10 файлах | фича-слой зависит от конкретных типов окна и вида вместо узкой поверхности показа: тот же разрыв, который сняла T111f5e у AttemptFeature, остался у носителей, ракурсов, сцены и настройки окна; фичу с MediaElement не проверить без окна | повторить приём T111f5e: операции узкой I<Name>View вместо членов-контролов, контролы остаются у окна и вида
2 | желательно | явные зависимости: детали создаются корнем композиции, не старшей частью (references/principles.md:59) | MediaFeature.cs:49 (files = new MediaFiles(host)), RecordCardFeature.cs:91 (loader = new RecordCardLoader(...)): хранилища файлов строятся внутри конструкторов фич | устройство-хранилище нельзя подменить в тесте и нельзя заменить без правки фичи | принимать MediaFiles и RecordCardLoader параметрами конструктора от окна, образец: часы носителей T112s-b6-a
3 | заметка | статические умолчания, читаемые внутри логики (среда) | src/DanceLab.Core/Profiles/ProfileStore.cs:40 (Environment.GetEnvironmentVariable(DANCELAB_DATA_ROOT)), чтение при каждом обращении к DefaultPath (:20-23) | чтение среды живёт в статическом свойстве ядра-хранилища; единственное место (:37), потребляется при сборке окна (Startup/WindowCommandInput.cs:136), поэтому не поднято выше заметки | держать как есть или принимать корень данных параметром при сборке; DefaultPath остаётся помощником композиции

## Состояние находок первого круга (solid-d.md)

Первая | состояние | доказательство по текущему main
1 (ядро ссылается на Capture) | снята | src/DanceLab.Core/DanceLab.Core.csproj:7 без ProjectReference на Capture; using DanceLab.Capture по src/DanceLab.Core: 0 во всех файлах. Остаток не нарушения: tests/DanceLab.Core.Tests.csproj:13 ссылается на Capture, тесты строят сенсорные фикстуры (PoseReconstructorTests.Helpers.cs и ещё 4 файла) — тестовая сборка данных, допустимо
2 (DateTime в фичах, около 25 мест) | снята (T112s-a6, T112s-a9) | устройство часов Clock.cs:16-35 (IClock, SystemClock.Instance:27, единственное чтение DateTime.UtcNow :34); фичи получают часы свойством с рабочим значением: AttemptHudOps.cs:53, TutorialStepTicker.cs:53, LoginEntryStep.cs:36, окно передаёт свои часы (MediaFeature.cs:44-47); DateTime.UtcNow вне Clock.cs остался только в Regression (допустимо, Clock.cs:8); LocalStamp.cs:45-57 сводит местные штампы к показанию всемирных часов (снимает разъезд UtcNow против местного Now)
3 (конвенция имён файлов ракурсов в 4 местах) | частично | осталось 2 файла и 3 места: CameraCodes.cs:82, ViewsFeature.cs:196, :216 (Path.GetFileName/GetDirectoryName/Combine); SecondViewController.cs и AngleRing.cs больше не резолвят пути; хранилище MediaFiles существует (создаётся MediaFeature.cs:49), но ViewsFeature и CameraCodes ходят в Path сами | свести оставшиеся три места в MediaFiles и принимать его параметрами
4 (TourReport.ExitCode в статике) | снята (T112s-a5) | TourRunner.cs:32 (public int ExitCode { get; private set; }), писатель :134 и :143; читатель Program.cs:82 и :134 через экземпляр драйвера; статического поля в TourReport.cs нет
5 (статические умолчания в местах использования) | частично (T112s-b6-b) | десять файлов переведены на доставку при сборке (абзац «Первый контур T112s-b6-b», arch-critic-t109-change.md:352); остаток: значения параметров по умолчанию на статических константах GestureController.cs:58, MainWindow.cs:267, TutorialView.cs:84, WindowRitualState.cs:19 (TuningSettings.DefaultHoldSec) и fallback при сборке PreGameChrome.cs:264, RecordCardState.cs:97, StatsTable.cs:27, RecordsCardFactory.cs:37; абзац задачи прямо оставил источники констант на месте | считать остаток допустимым умолчанием композиции либо доснести в чистовой задаче
6 (MusicTailClock new StopwatchLike внутри состояния) | снята (T112s-b6-a) | MainWindow.cs:86 и :99 передают new StopwatchLike() явно (часы снаружи); CarrierState.cs:17 принимает IMusicClock, умолчание new StopwatchLike() оставлено для компиляции старых тестов (абзац arch-critic-t109-change.md:348); читатели на типе интерфейса (MainWindow.Play.cs:105-106)

Находка S4 первого круга (solid-s.md, этап настройки сцены пишется в восьми местах) не переоткрывается: снимается задачей T112s-b12, абзац «Первый контур T112s-b12-a» (arch-critic-t109-change.md:356), единственный писатель SceneSetupFeature.EnterStep.

## Проверено и чисто

- Направление рёбер сборки: Player -> Capture, Capture.Kinect, Capture.Nuitrack, Core, View, Voice (Player.csproj:10-15, разрешено окну); Core -> ни на что (csproj чист); View.Tests -> View, Player, SensorView, VoiceProbe; Core.Tests -> Capture, Core (фикстуры). Нарушенных рёбер нет.
- using System.Windows в src/DanceLab.Core: 0. Ссылок на MainWindow в tools/player/Features вне комментариев: 0.
- Скрытые зависимости через статику: изменяемой статики в tools/player и Core не найдено (детектор grep -rnE "static ... =" с фильтром const/readonly: один остаток PreGameChrome.Profiles.cs:394, пересылка на const ProfilesLibrary.ListRowsPerPage:113 через член поверхности ScreenPaging.cs:37, не состояние).
- DateTime.UtcNow/Now вне Clock.cs: только Regression (CaptureRunRegression.cs:129, PollWait.cs:15 и прочие): сценарии проверок читают системное время сами, разрешено Clock.cs:8.
- Environment и Process в Features и Core: Environment.NewLine (оформление строк, не среда) и единственное чтение среды ProfileStore.cs:40 (находка 3); Process.Start в объёме нет.
- Часы как интерфейс: IClock один член UtcNow, реализации SystemClock и тестовые; IMusicClock (TotalSeconds, SetRate, Restart) со StopwatchLike и FakeMusicClock (абзац T112s-b6-a): оба оправданы по принципу 5, члены используются.
- Явное состояние в пределах буквы: запись этапа настройки сцены сведена к одному методу (T112s-b12-a), окно не пишет этап фичи.
- Служебные создания PlayerSession.cs:110-130 и SessionJournal.cs:72: фабрики самих устройств, владельцы ввода-вывода, не нарушение.

## Не подтверждено

- Сборка, тесты и прогоны с окном не выполнялись (сбой среды с 08:36, бриф): находка 1 доказана чтением типов и тел, механический эффект на тесты окна не измерен.
- SceneSetupFeature.cs, MainWindow.Flow.Scene.cs и файлы SceneSetup* могли обновиться во время чтения (T112s-b12 в полёте): член shell => host.Shell (SceneSetupFeature.cs:106) входит в находку 1, но его итоговое состояние не проверялось повторно после возможного слияния.
- Абзацы волны T112s прочитаны выборочно: свои по букве (a4-a9, b6-a, b6-b, b12-a, p1) и общий список задач; тела остальных абзацев arch-critic-t109-change.md не читались.
- Построчный аудит всех файлов фич не проводился: карта собрана детекторами, телесно прочитаны сигнальные файлы находок; возможны единичные члены-контролы за пределами перечисленных десяти файлов.

вне чек-листа: не обнаружено.

Отчёт: готово
