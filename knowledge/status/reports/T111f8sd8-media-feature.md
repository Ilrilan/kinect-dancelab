# T111f8sd8: дробление tools/player_trial/Features/MediaFeature.cs

Дата: 24.12.2026

## План работы

1. Прочитать исходный файл, составить перечень сущностей.
2. Вынести сущности во internal-типы, код слово в слово.
3. Новые тесты в tests/DanceLab.View.Tests/.
4. Проверка copy_check.sh, замер размеров.

## Перечень сущностей

Исходник: 707 строк, 444 строк кода. Внешние читатели подтверждены grep: MainWindow.Media.cs
(StartPreview, StopPreviewByButton, ApplySpeedSound, RemoveSpeedSound, TrackSpeedSound,
ApplyVideoLayout, FindVideo, Pos, Dur), AttemptFeature.cs (Pos, EndPreview через IPlaybackOwner),
RecordCardFeature.cs и ViewsFeature.cs (через IMediaActions), MediaFeatureTests.cs
(14 фактов: ApplyVideoLayout, StartPreview, StopPreviewByButton, SpeedSoundStep,
MediaFeature.SpeedStepDir static, SpeedSoundName, UpdateSoundStatusLine, FindMusic,
MusicFromCatalog, WritePreviewRows, RemoveSpeedSound). Все эти имена и сигнатуры остаются
на MediaFeature; тела переезжают, члены ведут к ним одной строкой.

| Сущность | Обязанность | Члены (строки исходника) | LOC кода | Зависимости | Файл / тип |
|---|---|---|---|---|---|
| IMediaView | поверхность показа фичи (реализует GameChrome) | 24-30 | 4 | нет | Features/MediaView.cs, interface IMediaView |
| IMediaHost | поверхность окна на время переноса | 36-84 | 46 | Options, UiMode, ProfileStoreState, RecordEntry, TrialAttempt | Features/MediaHost.cs, interface IMediaHost |
| IMediaActions | узкая поверхность фичи для чужих фич | 89-117 | 25 | нет | Features/MediaActions.cs, interface IMediaActions |
| PreviewFlow | показ записи: начало, конец по позе/кнопке/концу носителя, строки истории preview | StartPreview 264-268, StopPreviewByButton 277-280, EndPreview 291-320, WritePreviewRows 330-348, WritePreviewRow 356-386 | 73 | IMediaHost, IMediaView, MediaElement, IAttemptActions, ILoginActions, IHistoryActions (лениво), TrialAttempt, TrialHistory | Features/PreviewFlow.cs, internal sealed class PreviewFlow |
| SpeedSoundController | подготовленный звук ступеней скорости: применение/снятие, сторож открытия, тик следования, ступень, каталог, имя файла, подпись звука | к consts 124-125, ApplySpeedSound 399-471, RemoveSpeedSound 479-497, TrackSpeedSound 512-554, SpeedSoundStep 562-573, SpeedStepDir 580, SpeedSoundName 588-597, UpdateSoundStatusLine 605-625 | 161 | IMediaHost, MediaElement, TextBlock, IAttemptActions (лениво), GameChrome.SpeedSteps, MediaQuirks | Features/SpeedSoundController.cs, internal sealed class SpeedSoundController |
| MediaFiles | поиск файлов записи: видео AIST++, музыка по токену mXXN, музыка из каталога игры | FindVideo 630-654, FindMusic 662-672, MusicFromCatalog 680-690 | 38 | IMediaHost (RepoRoot, Catalog), Regex | Features/MediaFiles.cs, internal sealed class MediaFiles |
| остаётся в MediaFeature | раскладка по видео, сторож музыки, позиция/длительность для лога, делегаты прежних имён | ApplyVideoLayout 185-210, EnsureMusicOpenedAsync 222-251, Pos 696, Dur 702-704, конструктор, адаптеры IMediaActions | ок. 100 | IMediaHost, IMediaView (только проброс), MediaElement, IRecordCardActions (лениво) | Features/MediaFeature.cs, class MediaFeature (имена и сигнатуры прежние) |

Интерфейсы не новые типы по поведению (перенесены слово в слово), тестов на них нет; тесты на
три сущности с поведением: PreviewFlowTests, SpeedSoundControllerTests, MediaFilesTests.

## Лог

Начал. Перечень сущностей составлен, внешние читатели проверены grep.
Файлы записаны (6 в Features, 3 теста), MediaFeature.cs переписан (тела переехали, имена и
сигнатуры прежние). Счётчик LOC: все файлы в норме. copy_check: сборка без ошибок и
предупреждений, все тесты зелёные.

## Размеры (LOC счётчиком .pm/locfile.cjs)

| Файл | До | После |
|---|---|---|
| Features/MediaFeature.cs | 444 | 104 |
| Features/MediaView.cs | новый | 10 |
| Features/MediaHost.cs | новый | 49 |
| Features/MediaActions.cs | новый | 16 |
| Features/PreviewFlow.cs | новый | 108 |
| Features/SpeedSoundController.cs | новый | 182 |
| Features/MediaFiles.cs | новый | 56 |
| tests/PreviewFlowTests.cs | новый | 122 |
| tests/SpeedSoundControllerTests.cs | новый | 82 |
| tests/MediaFilesTests.cs | новый | 89 |

## Тесты

- PreviewFlowTests.cs: 5 фактов (начало показа, конец с открытым и закрытым носителем,
  строки по игрокам вдвоём, демо-история ничего не пишет).
- SpeedSoundControllerTests.cs: 5 фактов (ступень по SpeedSteps, каталог ступени, имя файла
  вариантов, подпись звука, идемпотентное снятие). ApplySpeedSound/TrackSpeedSound без окна
  не проверяются — как и в прежнем MediaFeatureTests (конвейер носителя).
- MediaFilesTests.cs: 5 фактов (пустое имя, прямое видео в 10M, поиск по подкаталогам,
  музыка по токену mXXN, музыка из каталога игры).
- Число тестов DanceLab.View.Tests: было 942, стало 957 (ровно +15 новых фактов). Прежние
  тесты не менялись, факт-счёт прежний.

## Проверка

bash /c/work/dancelab/.pm/copy_check.sh s35-mediafeature T111f8sd8:

- build exit 0 (без ошибок и предупреждений, предупреждения считаются ошибками);
- Passed! - Failed: 0, Passed: 922, Skipped: 2, Total: 924 - DanceLab.Core.Tests.dll
- Passed! - Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests.dll
- Passed! - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll
- Passed! - Failed: 0, Passed: 957, Skipped: 0, Total: 957 - DanceLab.View.Tests.dll
- test exit 0

## Отчёт

- Сделано: MediaFeature.cs (444 -> 104 LOC) разбит на сущности: PreviewFlow (показ записи,
  108), SpeedSoundController (подготовленный звук скорости, 182), MediaFiles (поиск файлов,
  56); поверхности IMediaView/IMediaHost/IMediaActions вынесены в одноимённые файлы. Тела
  перенесены слово в слово; имена и сигнатуры членов MediaFeature прежние — окно, чужие фичи
  и прежние тесты собираются без правок. Новые типы internal; 15 новых фактов в трёх тестах;
  проверка copy_check зелёная, см. выше.
- Неверно или неточно: нет.
- Пропущено: нет.
