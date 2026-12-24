# T111f8sc5: разбиение src/DanceLab.Capture.Nuitrack/NuitrackPoseSource.cs

Дата: 24.12.2026
Копия репозитория: C:/work/dancelab-wt/s23-nuitracksource (ветка s23-nuitracksource)

## Разбор исходного файла

Исходник: 264 строк кода (счётчик locfile.cjs). Один класс NuitrackPoseSource с пятью изолированными
частями логики. Типы кадров (SkeletonFrame, RawJoint, TrackedUser, ImageFrame, SensorInfo, SceneInfo,
FrameSize) в namespace DanceLab.Capture, видны из DanceLab.Capture.Nuitrack без using.

| Сущность | Обязанность | Члены исходника (строки файла) | Зависимости | Новый файл и тип |
|---|---|---|---|---|
| Переопределения конфига | применить ConfigOverrides, результат или ошибку в ConfigResults, ключ "?" только читает | EnsureRunning 140-155 | Nuitrack.Set/GetConfigValue (через делегаты, чтобы тест без SDK) | NuitrackConfigOverrides.cs, internal static NuitrackConfigOverrides |
| Инициализация и устройство | Nuitrack.Init, версия, выбор устройства, конфиг Skeletonization.Type, применение переопределений, чтение движка | EnsureRunning 115-138, 157 | статический API nuitrack | NuitrackRuntime.cs, internal sealed NuitrackRuntime (Init, SelectDevice, ApplyOverrides, ReadEngine) |
| Датчики и метаданные | создание Depth/Color/Skeleton-датчиков, серийник, SensorInfo, SceneInfo (HFOV и константы), Nuitrack.Run/Release | EnsureRunning 159-201, StopIfIdle 231-235 | nuitrack датчики, GetOutputMode, DeviceInfoType | NuitrackRuntime.cs, тот же тип (CreateDepthSensor, CreateColorSensor, CreateSkeletonTracker, BuildMetadata, Run, Release) |
| Преобразование кадров | SkeletonData в SkeletonFrame (мм в метры), DepthFrame/ColorFrame в ImageFrame | OnSkeleton 272-291, OnDepth 294-306, OnColor 308-320 | nuitrack кадры, Marshal.Copy, типы DanceLab.Capture | NuitrackFrames.cs, internal static NuitrackFrames |
| Насос | цикл Nuitrack.Update, остановка по лицензии, ошибки в LastError | Pump 238-258 | Nuitrack.Update, LicenseNotAcquiredException | NuitrackPump.cs, internal static NuitrackPump |
| Остаётся в исходном файле | жизненный цикл Start/Stop/StartImages/StopImages/Dispose, lock-синхронизация, флаги wantSkeleton/wantImages/sceneSent/running, подписка и отписка событий, сценарий "сцена один раз", публичные свойства | 16-113, 203-230, 260-320 (оболочки обработчиков) | NuitrackRuntime, NuitrackFrames, NuitrackPump | NuitrackPoseSource.cs, public, сигнатуры прежние |

Особые решения:
- NuitrackRuntime.BuildMetadata возвращает кортеж (SensorInfo, SceneInfo): свойства не остаются
  неинициализированными (Nullable enable + TreatWarningsAsErrors).
- Чтение серийника перенесено в SelectDevice (там уже выбран device): между ними в исходнике нет
  зависящего от него кода, поведение то же.
- Публичная поверхность NuitrackPoseSource не меняется: имена, сигнатуры, доступность прежние.

## Выполнение

Готово. Файлы (все в папке исходника, тест в tests/DanceLab.Capture.Tests):

| Файл | Было | Стало |
|---|---|---|
| src/DanceLab.Capture.Nuitrack/NuitrackPoseSource.cs | 264 | 179 |
| src/DanceLab.Capture.Nuitrack/NuitrackRuntime.cs | новый | 108 |
| src/DanceLab.Capture.Nuitrack/NuitrackFrames.cs | новый | 35 |
| src/DanceLab.Capture.Nuitrack/NuitrackPump.cs | новый | 29 |
| src/DanceLab.Capture.Nuitrack/NuitrackConfigOverrides.cs | новый | 30 |
| src/DanceLab.Capture.Nuitrack/InternalsVisibleTo.cs | новый | 1 |
| tests/DanceLab.Capture.Tests/NuitrackConfigOverridesTests.cs | новый | 67 |

Новый тест: NuitrackConfigOverridesTests.cs, 5 фактов (внутренний тип через InternalsVisibleTo,
Nuitrack подменён делегатами). Число тестов DanceLab.Capture.Tests: 62 после, до было 57
(62 минус ровно 5 новых фактов; в старых файлах 53 атрибута [Fact], остальные случаи из [Theory]).

Проверка copy_check (вторая попытка): build exit 0, 0 ошибок и 0 предупреждений, test exit 0:
- Passed! DanceLab.Capture.Tests.dll: Failed: 0, Passed: 62, Total: 62
- Passed! DanceLab.Core.Tests.dll: Failed: 0, Passed: 902, Skipped: 2, Total: 904
- Passed! DanceLab.View.Tests.dll: Failed: 0, Passed: 901, Total: 901
- Passed! DanceLab.Voice.Tests.dll: Failed: 0, Passed: 9, Skipped: 1, Total: 10

## Сделано

- Исходник 264 строк кода разбит на 4 сущности, все новые типы internal, тела перенесены слово
  в слово, порядок вызовов и публичная поверхность NuitrackPoseSource сохранены (имена,
  сигнатуры, доступность не менялись).
- NuitrackRuntime: Init/версия, выбор устройства и конфиг движка, применение переопределений,
  создание датчиков, SensorInfo и SceneInfo, Run/Release (серийник читается в SelectDevice,
  в исходнике между ним и использованием не было зависимого кода).
- NuitrackFrames: SkeletonData в SkeletonFrame (мм в метры), Depth/ColorFrame в ImageFrame.
- NuitrackPump: цикл Nuitrack.Update, лицензионная остановка, ошибки в LastError.
- NuitrackConfigOverrides: логика ключа "?" и текстов ошибок, SDK-вызовы через делегаты,
  поэтому покрыта тестами; InternalsVisibleTo.cs по образцу CoreTestsVisibility.cs.

## Неверно или неточно

- Первая copy_check упала: в тестовом файле не хватало using DanceLab.Capture.Nuitrack
  (CS0103, 3 ошибки сборки, тесты не стартовали). Исправлено одной строкой, повторная
  проверка полностью зелёная. Других отклонений от брифа нет.

## Пропущено

- Тесты для NuitrackRuntime, NuitrackFrames и NuitrackPump не писались: их сигнатуры и тела
  напрямую используют SDK Nuitrack (Init, Create, Update, типы кадров), а частный бриф требует
  тестов только для частей без SDK и живого сенсора.
