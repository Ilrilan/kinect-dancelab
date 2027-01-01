# SOLID критик D (инверсия зависимостей), T112s

принять с замечаниями

Объём: tools/player (610 файлов .cs), src/DanceLab.Core (183 файла). Слой захвата смотрелся только как зависимость. База скилла, эталон specs/player/architecture.md, decisions.md Д21-Д23, facts-solid-known.md прочитаны; порядок процедуры соблюдён (карта, правило зависимостей, замеры, чтение сигнальных файлов).

## Находки

№ | серьёзность | принцип или правило | доказательство | что не так | направление
1 | важно | правило зависимостей эталона: ядро не ссылается на сенсор (architecture.md:16, :95); Dependency Inversion (references/principles.md:31) | src/DanceLab.Core/DanceLab.Core.csproj:7 (ProjectReference на DanceLab.Capture); using DanceLab.Capture в 4 файлах Reconstruction (PoseReconstructor.cs:3, Conversion.cs, LimbRebuilder.cs, JointGate.cs); тип SkeletonFrame, 5 вхождений (grep -ohE по Reconstruction) | самый внутренний слой ссылается на сборку устройства-сенсора: зависимость идёт наружу, ядро нельзя собрать без захвата (зеркалит в tests/DanceLab.Core.Tests.csproj:13) | объявить в ядре собственные типы кадра и скелета; слой захвата переводит сенсорные типы в них на своей границе
2 | важно | Dependency Inversion: детали времени не достаются старшей частью сама (references/principles.md:59, явные зависимости); эталон :247 и :160 (тик окна даёт dt, часы чистые) | grep DateTime в tools/player/Features: около 25 мест в 20 файлах; примеры: TutorialStepTicker.cs:66-69 (dt считается из DateTime.UtcNow), LoginEntryStep.cs:157-158, AttemptSessionWatchdog.cs:70-71, AttemptHudOps.cs:82, SpeedSoundController.cs:84,94,101, AttemptLiveRun.cs:151, ProfilesFeature.cs:119,131,182; два разных источника: UtcNow (HistoryFeature.cs:251) против местного Now (NextUpAdvisor.cs:53) | фичи сами читают настенные часы вместо получения dt тика или функции времени: логику с временем не проверить без реального ожидания, источник времени разъехался по вызовам (UtcNow против местного Now) | передавать dt тика окна или Func<DateTime> через конструктор по готовому образцу GhostCanvas.cs:125 (AnchorUtcNow) и StopwatchLike-адаптеров попытки
3 | важно | Dependency Inversion: файловая деталь внутри политики; единый источник истины (references/principles.md:35) | конвенция имён файлов ракурсов повторена в четырёх местах: CameraCodes.cs:83-101, ViewsFeature.cs:214-224, SecondViewController.cs:210-216, AngleRing.cs:81-95 (Path.GetFileName/GetDirectoryName/Combine + File.Exists); HistoryFeature.cs:155-157 (File.Delete); SpeedSoundController.cs:59 (File.Exists) | политика (смена ракурса, история, звук скорости) сама ходит в файловую систему и знает конвенцию имён, хотя в слое фич есть устройства-хранилища (MediaFiles.cs, RecordCardLoader.cs): четыре копии правила имени файла | свести резолв и удаление файлов ракурсов и истории в одно устройство-хранилище и передавать его фичам
4 | желательно | явные зависимости: без изменяемой глобальной статики (references/principles.md:59) | Shots/TourReport.cs:9 (public static int ExitCode { get; internal set; }); писатель ShotDrivers.cs:41, читатели Program.cs:80, :130 | код возврата тура живёт в изменяемой статике, драйвер снимков и точка входа связаны скрыто | вернуть результат драйвера значением и убрать статику
5 | желательно | явные зависимости и единый источник значений по умолчанию (references/principles.md:59; запах «глобальные умолчания», references/smells.md:38) | PreGameChrome.Settings.cs:58 и :284, MainWindow.cs:169 (TuningSettings.Default и DefaultHoldSec), RecordCardState.cs:259 (DifficultyScale.Default), PreGameChrome.Profiles.cs:391-393 (статические свойства на ProfilesLibrary.ProfilesPerPage) | вид и окно сами достают умолчания из статических свойств ядра в местах использования вместо передачи настроек при сборке частей | отдавать TuningSettings и константы раскладки частей при сборке окна, статические чтения убрать
6 | желательно | Dependency Inversion: часы создаются владельцем, а не старшей частью (правило адаптеров эталона :350, T111f5b2) | CarrierState.cs:66 (public StopwatchLike MusicTailClock { get; } = new StopwatchLike()); StopwatchLike.cs:14 (внутри System.Diagnostics.Stopwatch.StartNew()) | состояние фичи строит конкретные часы со Stopwatch внутри вместо получения адаптера параметром | принимать часы (или Func<double>) параметром конструктора состояния носителей

## Известно

Совпадений с knowledge/status/reports/facts-solid-known.md нет: ни одна находка не повторяет пункты файла и не переоткрывает принятые решения (сужения хостов, чтение полей окна проверками, FakeSource и прочее относятся к буквам I, S и тестам).

## Метрики

- Размер: node tools/code_size/code_size.ts 200: файлов 1857; длиннее 200 строк кода 0; 151-200: 247; всего строк кода 154135 (по всему решению).
- Рёбра csproj: Player -> Capture, Capture.Kinect, Capture.Nuitrack, Core, View, Voice (разрешено: окно к устройствам и ядру); Core -> Capture (нарушение, находка 1); View.Tests -> Player, SensorView, VoiceProbe, View (тесты окна, разрешено); Core.Tests -> Capture, Core (зеркало нарушения 1). Остальные рёбра внутрь.
- using System.Windows в src/DanceLab.Core: 0. Ссылок на MainWindow вне комментариев в tools/player/Features: 0 (все 40 файлов с упоминанием несут его только в комментариях и doc-строках). Ссылок на типы видов (PreGameChrome, GameChrome, GestureOverlay) в Features: 0.
- Изменяемая статика: tools/player 3 срабатывания, из них реально изменяемое одно (TourReport.ExitCode); Core 0 изменяемых (все статические свойства только для чтения, умолчания).
- Время и среда: DateTime.UtcNow/Now в Features около 25 мест в 20 файлах; Environment в Features и Core 0 (только Program, окно, advisor); Core/Flow чист по времени и вводу-выводу: 0 срабатываний (grep System.IO, DateTime, Stopwatch, File., Directory., Process. по src/DanceLab.Core/Flow).
- Источники ввода состояние окна не читают: grep "window." по tools/player/Input: 0.
- Файлы и каталоги в Features: 7 файлов с File/Directory; из них устройства (MediaFiles, RecordCardLoader), 4 политика-места конвенции имён плюс HistoryFeature и SpeedSoundController (находка 3).

## Не подтвердил

- Абзацы от 01.01.2027 в specs/player/arch-critic-t109-change.md прочитаны по заголовкам (grep -n по началу строки, 35 строк с датой): это вердикты контуров ревью по меткам band-target и наборам проверок T112z; тела абзацев не читались (файл очень велик, бюджет). Пересмотра решений по направлению зависимостей в них не видно.
- Строки 375-447 specs/player/architecture.md (история задач T111f7) читались с обрезкой строк до 500 знаков: это история исполнения, правил по букве D там сверх прочитанного не видно.
- Содержательный эффект смешения местного Now и UtcNow в рекомендациях (границы суток) не проверялся: это логика, не направление зависимости.
- Остальные из 71 файла игрока с File/Directory/Process (журнал, хранилища, Regression, Shots, Program) приняты как владельцы ввода-вывода без построчного аудита; построчно проверены только Features и Core.

вне буквы: блокирующее из ревью 01.01.2027 (кнопки полосы меню паузы без метки band-target, там же абзац 159) относится к букве O (один путь ввода), не к D.

Отчёт: готово
