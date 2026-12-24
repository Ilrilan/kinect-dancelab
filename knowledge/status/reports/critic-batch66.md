# Критик, партия 66: второй контур задач дробления файлов за пределами ядра и задачи-поправки видимости

Смысл проверки: правило размеров владельца (T111f8) применён к файлам библиотеки окна, захвата, сенсоров и голоса, к коротким файлам окна и к задаче-поправке: GestureDemo (sb7), FrameFollower (sc1), SkeletonRecord (sc2), KinectPoseSource (sc3), VoiceListener (sc4), NuitrackPoseSource (sc5), ImageRun (sc6), RecordCatalog (sd2), внутренняя видимость новых типов ядра (se). Каждую задачу проверял свой критик по восьми пунктам (для se шесть пунктов): размеры, поверхность исходного типа, перенос по отчёту ведущего о несовпавших строках, логика по парам методов, новые тесты, мёртвый код, прогон основной ветки, особый пункт задачи.

Как проверяли: только чтение кода и отчётов, поиск по ASCII-шаблонам, счётчик строк кода ведущего; сборку и тесты критики не запускали. Независимый прогон ведущего в основной ветке после слияния (a4d907e): сборка 0 ошибок и 0 предупреждений, Core 924, View 942, Capture 93, Voice 23, отказов 0. Расход критиков: 2,46 млн токенов, 166 вызовов (от 0,09 до 0,62 млн на задачу).

Разбор различий ведущего (24.12.2026): замечаний к переносу кода нет, все задачи приняты. Отличия от дословного переноса, найденные критиками и принятые ведущим: sc1, в помощнике `TrackMoment.U` снята проверка диапазона индекса (на всех четырёх вызовах индекс гарантированно в границах); sc3, в `KinectFaceTracker` добавлена проверка на null перед `IsTrackingIdValid` (на обычном пути поведение то же); sc5, метка времени кадра глубины и цвета берётся после `Marshal.Copy`, а не до него (сдвиг на время копирования, доли миллисекунды); порядок возвращается задачей T111f8sf. Найденная попутно старая мёртвая память, не связанная с дроблением: поле `Utf8NoBom` в SkeletonRecord.cs, поле `sensorId` в KinectPoseSource.cs (пишется и не читается); вместе с найденными ранее (локальная переменная `limbJoints` в PoseReconstructor.cs, константа `LambdaCeiling` в ScreenNewtonSolver.cs) снимается задачей T111f8sf. Неточности формулировок брифов ведущего: пункт о размерах для удалённого исходного файла (sc6); в коммите se есть ещё файл отчёта исполнителя (31-й файл); частные брифы sd3, sd4, sd5 и sd6 называли старые имена копий (исполнители работали по именам из заданий; имена в генераторе брифов исправлены). Урок по расходу: готовые строки прогона в брифе экономят критикам по два-три вызова на перекодировку лога; в этой партии никто вызовов на это не потратил.

## Отчёт критика, партия 66, часть sb7

Проверка завершена. Все данные собраны, отчёт по трём секциям.

Подтверждено:

1: подтверждено. `node .pm/locfile.cjs`: GestureDemo.cs 75, DemoStance.cs 73, DemoPointing.cs 96, DemoHeadMotions.cs 28, DemoStanceTests.cs 81, DemoPointingTests.cs 113, DemoHeadMotionsTests.cs 62. Все не больше 200.

2: подтверждено. Публичная поверхность прежняя, 11 членов с теми же именами, сигнатурами, значениями по умолчанию (включая `shiftXM = 0.0`) и доками: DepthM, Scene, Stance, Eye, PointAt, Nod, Shake, NodByPitch, ShakeByYaw, WithSideArm, WithFootOut (старый файл, строки 17, 51, 54, 63, 79, 144, 152, 162, 170, 183, 224 против C:/work/dancelab/src/DanceLab.Core/Gestures/GestureDemo.cs:19, 33, 36, 45, 57, 63, 69, 77, 85, 98, 109). Вложенных типов нет в обеих версиях.

3: подтверждено. Все 31 несовпавшей удалённой строки из `C:/work/dancelab/.pm/out/c3/_mc_s15-gesturedemo.txt` имеют пары в новых файлах: 7 констант и 3 сигнатура методов (старые строки 19-35, 249, 289, 301) в DemoStance.cs:18-31, 39, 79, 91; 20 строк тел методов (старые 65, 82-84, 109, 128, 134-139, 146-147, 154-155, 195-207) в DemoPointing.cs:22, 26, 42-44, 76, 82-87, 111-123 и DemoHeadMotions.cs:15-16, 23-24. Отличия только переименования: члены стойки через `DemoStance.*`, `DepthM` через `GestureDemo.DepthM`, `Scene` через `GestureDemo.Scene`, и `private` на `internal` у перенесённых членов DemoStance. Строк с отличающейся логикой: 0.

4: подтверждено, та же логика во всех четырёх парах. Стойка: Stance, StanceJoints, AddArm, ReplaceHead, J перенесены без изменений тела и порядка добавления суставов (DemoStance.cs:33-94 против старых 54-57, 249-268, 271-287, 289-299, 301-304); алиас `DemoStance.DepthM = GestureDemo.DepthM` (DemoStance.cs:16) дает то же значение 2.5. Показ рукой: Eye, PointAt (те же 32 итерации, та же формула `t = disc <= 0.0 ? HandTipReachM : -b + Math.Sqrt(disc)`), PointAlongRay (те же 6 суставов и дистанции), WithSideArm (тот же switch) без изменений (DemoPointing.cs:24-132 против старых 63-70, 79-106, 126-141, 183-216). Кивки: Nod, Shake, NodByPitch, ShakeByYaw без изменений (DemoHeadMotions.cs:13-42 против старых 144-149, 152-157, 162-165, 170-173). Фасад: Scene и DemoScene без изменений (GestureDemo.cs:33, 134-140 против старых 51, 117-123), WithFootOut перенесен дословно (GestureDemo.cs:109-131 против старых 224-246); публичные методы стали делегирующими, что при тождественных перенесенных телах поведение не меняет.

5: подтверждено. Три файла тестов существуют; Fact 6 + 8 + 6 = 20, Theory 0 (grep по `[Fact]` и `[Theory]`); создания окна игры и потоков интерфейса нет ни в одном файле; размеры 81, 113, 62. Тесты зовут поверхность новых типов, код не копируют: DemoStance.Stance/StanceJoints/ReplaceHead/J (DemoStanceTests.cs:17, 53, 68, 82), DemoPointing.Eye/PointAt/WithSideArm (DemoPointingTests.cs:24, 33, 49, 70, 87, 97, 108, 119), DemoHeadMotions.Nod/Shake/NodByPitch/ShakeByYaw (DemoHeadMotionsTests.cs:16, 32, 41, 47, 56, 65); проверки через готовую библиотечную поверхность (Vec3, PointingRay.Eye, GestureDemo.Scene).

6: подтверждено. Мертвого кода в GestureDemo.cs нет: SceneDiagonalIn используется в DemoScene (строка 136), RightLegJoints и LeftLegJoints в WithFootOut (строка 116), DemoScene в инициализаторе Scene (строка 33); все 4 using заняты (System: Math, ArgumentException, Array; System.Collections.Generic: List в строке 117; DanceLab.Core.Reconstruction: ReconstructedPose, ReconstructedJoint, FootSide; DanceLab.Core.Scene: ScreenPlane, ScreenSolver, Vec3).

7: подтверждено. Прогон ведущего в main, коммит a5047bf подтвержден предком main (git merge-base --is-ancestor). Строка Core: `Passed!  - Failed:     0, Passed:   924, Skipped:     0, Total:   924, Duration: 3 s - DanceLab.Core.Tests.dll (net48)`. Также View.Tests 942/0, Capture.Tests 93/0, Voice.Tests 23/0, `test exit 0` (C:/work/dancelab/.pm/out/c3/_main_test.out); сборка `Build succeeded. 0 Warning(s) 0 Error(s)` (C:/work/dancelab/.pm/out/c3/_main_build.out).

Неверно или неточно: нет.

Пропущено: нет. Сборку и тесты сам не запускал по запрету брифа, пункт 7 взят из готовых строк прогона ведущего, как предписано.

## Отчёт критика, партия 66, часть sc1

Проверка завершена. Отчёт.

- Подтверждено: 1, 2, 3, 4, 5, 6, 7, 8.

1: подтверждено, `node .pm/locfile.cjs` по всем десяти файлам: FrameFollower.cs 150, CamTrack.cs 169, TrackMoment.cs 84, FramingPlanCache.cs 26, FrameTarget.cs 15, InternalsVisibleTo.cs 1, тесты 64 / 78 / 30 / 42; максимум 169, все не больше 200.

2: подтверждено, публичная поверхность FrameFollower прежняя: 6 констант AutoZoomFallback 1.6, BboxWindowSec 0.7, ShoePadRows 75.0, FootRows 30.0, MaxTotalZoom 12.0, CentreGainAtSlider1 0.25 (старый da44cc7^:363-368 = текущий FrameFollower.cs:29-34), LastTarget { get; private set; } (старый 375 = новый 41), конструктор Dictionary&lt;string, CamTrack&gt; (старый 386 = новый 51), Reset(double sliderZoom) (старый 392 = новый 57), кортежный Update с теми же 7 параметрами (старый 414-416 = новый 79-81). Публичные CamTrack и FrameTarget тоже перенесены со всей поверхностью.

3: подтверждено, по отчёту ведущего (_mc_s19-framefollower.txt:16) несовпавших удалённых строк 7, все 7 нашли пары с точностью до переименований, строк с другой логикой 0: RootU(i) → U(rows, i), 4 строки (старый 216, 228, 244, 245 → TrackMoment.cs:54, 66, 82, 83); GetPlan → planCache.Get, 2 строки (старый 444 → FrameFollower.cs:109, старый 586 → FramingPlanCache.cs:18); var i = IndexOfNearest(t) → var i = nearestIndex с переносом IndexOfNearest(t) в аргумент вызова (старый 195 → TrackMoment.cs:33 + CamTrack.cs:186).

4: подтверждено, все пять пар «та же логика». CamTrack: тела Count, TryGetBox, TryGetRoot, TryGetNearest, TryGetRootNearest, TryGetFrame, RootU, IndexOfNearest слово в слово (старый 21-316 = CamTrack.cs:22-239), TryGetMoment теперь делегирует в TrackMoment.Get (CamTrack.cs:186). TrackMoment.Get против старого TryGetMoment (старый 183-264 = TrackMoment.cs:21-102): порядок одинаков, init, проверка пустого трека, prev/next (198-207 = 36-45), ветка без соседей (210-218 = 48-56), ветка одного соседа (221-230 = 59-68), доля f (233-241 = 71-79), интерполяция рамки и корня по трём случаям (244-261 = 82-99). FramingPlanCache.Get против старого GetPlan (586-604 = FramingPlanCache.cs:18-36): условие перестройки кеша и TryGetValue/Add слово в слово. FrameTarget (старый 324-341 = FrameTarget.cs:10-27) слово в слово. Update, Reset, FallbackView, TryGetAutoFrame (старый 392-396, 414-558, 561-572, 575-580 = FrameFollower.cs:57-61, 79-223, 226-237, 240-245): все 12 шагов построчно совпадают, единственный текстовый сдвиг, GetPlan → planCache.Get (старый 444 / новый 109).

5: подтверждено, четыре файла существуют, [Fact] в сумме ровно 18 (CamTrackTests 6: строки 23, 35, 42, 52, 65, 75; TrackMomentTests 6: 19, 25, 40, 53, 72, 87; FrameTargetTests 3: 12, 22, 29; FramingPlanCacheTests 3: 23, 34, 45), [Theory] нет; окна игры и потоков интерфейса нет (usings только System/DanceLab.View/Xunit, только чистая математика); размеры 64/78/30/42; тесты бьют по поверхности новых типов: методы CamTrack (CamTrackTests.cs:27, 45, 56, 70-72, 79-81), TrackMoment.Get напрямую включая internal (TrackMomentTests.cs:22, 31, 44, 57, 64, 82, 96), конструктор и поля FrameTarget (FrameTargetTests.cs:15-19, 25-26, 32-36), FramingPlanCache.Get с Assert.Same/NotSame (FramingPlanCacheTests.cs:28-31, 39-42, 50-54), копий алгоритма в тестах нет.

6: подтверждено, в текущем FrameFollower.cs мёртвого кода нет: оба using нужны (Math/ArgumentNullException, Dictionary:43, 51); все 6 констант используются (229, 94/175, 135/179/187/189, 181/189, 110, 155); все поля используются (cameras 53/86/243, planCache 44→109, hasOutput 96/220/235, lastZoom/lastPanX/lastPanY 98/216-218, lastBox 98/219, hasCentre 59/156/160/234, centreU/centreV 158-165/169-170); FallbackView вызывается на 88 и 101, TryGetAutoFrame на 175; следов старых plans/plansW..plansVh, GetPlan, RootU, TryGetMoment в файле не осталось.

7: подтверждено, строка Core из лога прогона ведущего (C:\work\dancelab\.pm\out\c3\_main_test.out, датирован 24.12 19:09): «Passed! - Failed: 0, Passed: 924, Skipped: 0, Total: 924 - DanceLab.Core.Tests.dll»; там же View.Tests 942/0, Capture.Tests 93/0, Voice.Tests 23/0, совпадает с брифом; _main_build.out: «Build succeeded. 0 Warning(s) 0 Error(s)», build exit 0.

8: подтверждено, правило NaN то же: старый RootU (da44cc7^:277-278) «var u = rows[index][1]; return double.IsNaN(u) || double.IsInfinity(u) ? double.NaN : u;» и новый U (TrackMoment.cs:107-108) совпадают построчно; бросок ArgumentOutOfRangeException из старого RootU (272-275) в U убран, но при всех четырёх вызовах (TrackMoment.cs:54, 66, 82, 83) индексы 0, k, prev, next гарантированно в границах (проверки веток 28-31, 39, 48, 59), поведение не меняется.

- Неверно или неточно: нет.

- Пропущено: нет. Сборку и тесты по запрету брифа не запускал, прогоны взяты из логов ведущего; старый файл извлечён из git read-only во временный каталог C:\Users\ilril\AppData\Local\Temp\crit-sc1-old.

Проверенные файлы: C:\work\dancelab\src\DanceLab.View\FrameFollower.cs, C:\work\dancelab\src\DanceLab.View\CamTrack.cs, C:\work\dancelab\src\DanceLab.View\TrackMoment.cs, C:\work\dancelab\src\DanceLab.View\FramingPlanCache.cs, C:\work\dancelab\src\DanceLab.View\FrameTarget.cs, C:\work\dancelab\src\DanceLab.View\InternalsVisibleTo.cs, C:\work\dancelab\tests\DanceLab.View.Tests\{CamTrackTests,TrackMomentTests,FrameTargetTests,FramingPlanCacheTests}.cs, C:\work\dancelab\.pm\out\c3\_mc_s19-framefollower.txt, C:\work\dancelab\knowledge\status\reports\T111f8sc1-frame-follower.md.

## Отчёт критика, партия 66, часть sc2

Проверки закончены. Отчёт по брифу crit-sc2 (партия 66, SkeletonRecord.cs, коммит f13d984).

Подтверждено: 1, 2, 3, 4, 5, 7, 8.

1: подтверждено. `node C:/work/dancelab/.pm/locfile.cjs`: SkeletonRecord.cs 164, RunHeader.cs 25, CaptureBufferOverflowException.cs 11, SkeletonRecordReader.cs 31, SkeletonFrameJson.cs 77, SkeletonRecordParser.cs 125, InternalsVisibleTo.cs 1, SkeletonFrameJsonTests.cs 88, SkeletonRecordParserTests.cs 77. Все не больше 200.

2: подтверждено. Публичная поверхность совпадает слово в слово: RunHeader (FormatVersion, ctor на 7 параметров, 7 свойств) старый 13-35 против RunHeader.cs:6-28; CaptureBufferOverflowException (ctor string) старый 38-43 против CaptureBufferOverflowException.cs:6-11; SkeletonRecordWriter: ctor(Stream, RunHeader, int=4096, bool=false) SkeletonRecord.cs:32, FramesWritten :43, Write :46, Complete :60, Dispose :77, internal static WriteFrameSize :127, internal static WriteHeaderObject :153 (те же сигнатуры, что старый 64, 75, 78, 92, 109, 159, 185); SkeletonRecordReader: ctor(Stream) SkeletonRecordReader.cs:13, Header :20, ReadFrames :22, Dispose :36 (старый 309, 316, 318, 332). Private ParseHeader/ParseFrame читателя стали internal static нового парсера, это расширение, публичную поверхность не трогает.

3: подтверждено. В разделе removed lines with no matching added line ровно 4 строки, всем найдены пары. Итого 4 из 4 совпадают с точностью до переименований, двумя видами: 2 строки через добавление квалификатора `SkeletonRecordParser.` (старый "Header = ParseHeader(first);" против SkeletonRecordReader.cs:17; старый "yield return ParseFrame(text);" против SkeletonRecordReader.cs:32) и 2 строки через смену `private static` на `internal static` (старые заголовки ParseHeader/ParseFrame против SkeletonRecordParser.cs:27 и :75). Строк с отличающейся логикой в отчёте нет, и по прямому сравнению тел их тоже нет: тело WriteFrame старого файла (222-301) совпадает слово в слово с SkeletonFrameJson.cs:14-92, минус FlushLine, который переехал к вызывающему (SkeletonRecord.cs:190-191).

4: подтверждено по всем трём парам, та же логика.
- ParseHeader: SkeletonRecordParser.cs:27-56 против старого 346-375; ParseFrame: SkeletonRecordParser.cs:75-143 против старого 394-462. Тела идентичны, порядок проверок (kind, formatVersion, tracker, sensor, scene, floorY из scene.other) и условия те же.
- Запись кадра: SkeletonFrameJson.cs:12-92 против старого тела WriteFrame 221-301. Идентично, включая условия j.Conf.HasValue, j.State != null, слияние floorY в scene.other и порядок свойств; FlushLine перенесён в SkeletonRecord.cs:188-192 без изменения порядка (сначала сериализация, потом flush).
- SkeletonRecordWriter: WriteFrameSize SkeletonRecord.cs:127-144 против старого 159-176, WriteHeaderObject SkeletonRecord.cs:153-186 против старого 185-218, а также ctor, Write, Complete, Dispose, Run, FlushLine, WriteHeader идентичны; extra?.Invoke(json) на том же месте (:184 против старого 216).

5: подтверждено. Файлы существуют; grep -c "[Fact]": 5 в SkeletonFrameJsonTests.cs и 6 в SkeletonRecordParserTests.cs, Theory 0 в обоих, сумма ровно 11. Окна игры и потоков интерфейса нет: в тестах только MemoryStream, Utf8JsonWriter, JsonDocument, Xunit. Строки кода 88 и 77 (п. 1). Тесты зовут поверхность нового типа: SkeletonFrameJson.Write (SkeletonFrameJsonTests.cs:16), SkeletonRecordParser.ParseHeader и ParseFrame (SkeletonRecordParserTests.cs:26, 43, 51, 57, 72, 82); копии производственного кода в тестах нет, только сборка фикстур.

7: подтверждено как готовые строки брифа, прогон не повторялся (запрет брифа): Core.Tests Passed 924, Failed 0; View.Tests 942, Failed 0; Capture.Tests 93, Failed 0; Voice.Tests 23, Failed 0; сборка 0 ошибок и 0 предупреждений.

8: подтверждено. Старый файл: public sealed class RunHeader (строка 13), public sealed class CaptureBufferOverflowException : Exception (строка 38), public sealed class SkeletonRecordReader : IDisposable (строка 305). Сейчас: RunHeader.cs:6, CaptureBufferOverflowException.cs:6, SkeletonRecordReader.cs:9, все public sealed.

Неверно или неточно: 6.

6: неверно. В SkeletonRecord.cs:21 осталось неиспользуемое приватное поле `private static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(false);`. Grep по файлу даёт единственное вхождение, только объявление; в старом файле то же (строка 53), то есть поле было мёртвым и до задачи, и в файле осталось. Остальное чисто: остальные 9 полей, все методы и 6 из 7 using имеют живое использование; using System.Text держится только на этом мёртвом поле. Попутное замечание, не проверяемое здесь: у мёртвого приватного поля с инициализатором компилятор обычно выдаёт CS0414, что плохо стыкуется со строкой "0 предупреждений" из п. 7; сборку не запускал, так что это наблюдение, а не факт.

Пропущено: сборку и тесты не запускал по запрету брифа (в main их прогнал ведущий, его строка приведена в п. 7 как готовая). Рабочих файлов не правил, в репозитории только чтение, старый файл извлечён во временный файл вне репозитория (C:\Users\ilril\AppData\Local\Temp\sc2crit\SkeletonRecord.old.cs). Других пропусков нет.

## Отчёт критика, партия 66, часть sc3

Отчёт по брифу crit-sc3 (партия 66, sc3, коммит c1c10a2).

Подтверждено:

1: подтверждено. node .pm/locfile.cjs: KinectPoseSource.cs 178, KinectFaceTracker.cs 110, KinectImageReaders.cs 101, KinectFrameMapping.cs 37; тесты KinectFaceTrackerTests.cs 65, KinectImageReadersTests.cs 33, KinectFrameMappingTests.cs 37. Все меньше или равно 200 строк кода.

2: подтверждено. Публичная поверхность прежняя, список совпадает попарно (старый файл из git show c1c10a2^ / новый KinectPoseSource.cs): класс public sealed : IPoseSource, IRawImageSource (стар:15 / нов:16), const Id (17/18), ctor(string) (39/30), EnableFace (58/51), FaceBodyId (65/58), TrackerId (67/60), Sensor (69/62), IsAvailable (72/65), Version (74/67), события FrameReceived, DepthReceived, ColorReceived (76-80/69-73), Start, Stop, StartImages, StopImages, Dispose (82-185/75-140), internal static FaceBindsToBody(int?, int, bool) (233/167, сигнатура та же, FaceBindingTests.cs:17 продолжает вызывать её на KinectPoseSource). Ни один публичный член не исчез и не добавился.

3: подтверждено. В отчёте ведущего (_mc_s21-kinectsource.txt:17-39) 23 несовпавших удалённых строки; пары нашёл для всех 23. Из них 22 совпадают с точностью до механических переименований и переносов: StateName, FloorPlane, словарь интринсиков уехали в KinectFrameMapping.cs:14-46 (тела идентичны); поля и методы лица уехали в KinectFaceTracker.cs; переименования: проверка depthReader/colorReader на null заменена на !images.IsOpen (нов KinectPoseSource.cs:154, KinectImageReaders.cs:23, эквивалентно), StateName стал KinectFrameMapping.StateName (KinectPoseSource.cs:206), обработчики DepthReceived/ColorReceived стали внутренними событиями DepthFrame/ColorFrame (KinectImageReaders.cs:68, 97) с пересылкой лямбдами (KinectPoseSource.cs:42-43), body.TrackingId, users.Count, plane.X..W, k.FocalLengthX стали параметрами trackingId, userCount, x..w, focalLengthX (KinectFaceTracker.cs:63-66, 75; KinectFrameMapping.cs:30, 38-44), локальные x,y,z.W кватерниона стали параметрами перегрузки (KinectFaceTracker.cs:137, 141-145, формулы стар:223-224 и нов:143-144 совпадают символ в символ), inline byte[w*h*2] плюс Buffer.BlockCopy стали DepthBytes (KinectImageReaders.cs:59-64, 90), явное приведение (double)float заменено неявным расширением на месте вызова (KinectPoseSource.cs:222), значения те же. Логика отличается в 1 строке: стар KinectPoseSource.cs:352 `if (faceSource.IsTrackingIdValid)` против нов KinectFaceTracker.cs:83 `if (faceSource != null && faceSource.IsTrackingIdValid)`, добавлена защитная проверка на null (в старом файле блок шёл под внешней проверкой faceSource != null на стар:339, новая проверка страхует параллельный Close), на обычном пути поведение то же.

4: подтверждено, по всем четырём парам «та же логика». Лицо: открытие стар:96-101 = KinectFaceTracker.cs:32-38 (те же аргументы FaceFrameSource и 4 флага), привязка стар:312-316 = KinectPoseSource.cs:211 плюс KinectFaceTracker.cs:61-68 (то же условие и тот же порядок), запись в сцену стар:339-358 = KinectPoseSource.cs:225-229 плюс ApplyTo KinectFaceTracker.cs:71-89 (тот же расчёт fresh и тот же набор ключей в том же порядке), кватернион совпадает (см. п.3). Читатели: Open/Close стар:139-149, 157-170 = KinectImageReaders.cs:26-39, 41-56 (та же схема null-guard и порядок reader затем source), OnDepthFrame стар:365-393 = KinectImageReaders.cs:66-93 и OnColorFrame стар:395-425 = 95-125 идентичны кроме выноса DepthBytes, преобразование Depth16 то же. Отображения: StateName стар:206-217 = KinectFrameMapping.cs:14-25 идентичный switch, FloorPlane стар:320 = 28-31 то же условие и массив, интринсики стар:326-336 = 34-46 те же 7 ключей и значения. KinectPoseSource: ctor стар:39-51 = нов:30-44 плюс пересылка событий, OpenSensor/CloseSensorIfIdle стар:187-204 = нов:142-159 (условие эквивалентно через images.IsOpen), OnBodyFrame стар:270-363 = нов:172-234, порядок вычислений тот же: суставы, привязка лица, пол, floorY, интринсики, лицо, scene, handler.

5: подтверждено. Три файла существуют; Fact: 7 (KinectFaceTrackerTests.cs:14,21,28,36,45,54,63) + 4 (KinectImageReadersTests.cs:12,21,28,35) + 4 (KinectFrameMappingTests.cs:13,19,26,39) = ровно 15, Theory 0; окон, игровых циклов и потоков в тестах нет (только Dictionary, Math, Assert); размеры 65/33/37 (см. п.1); тесты вызывают поверхность новых типов (KinectFaceTracker.FaceBindsToBody, QuaternionToPitchYaw, HasSource, Close, ApplyTo; KinectImageReaders.IsOpen, Close, DepthBytes; KinectFrameMapping.FloorPlane, IntrinsicsToDictionary), скопированного кода типов в тестах нет.

7: подтверждено. Готовая строка ведущего, C:/work/dancelab/.pm/out/c3/expect66.txt:1: «Core.Tests Passed 924, Failed 0; View.Tests 942, Failed 0; Capture.Tests 93, Failed 0; Voice.Tests 23, Failed 0; сборка 0 ошибок и 0 предупреждений», совпадает с ожидаемой в брифе (по брифу прогон не повторял).

8: подтверждено. В проекте DanceLab.Capture.Kinect атрибут один раз: KinectPoseSource.cs:5; grep по src, tests, tools других вхождений в этом проекте не находит (csproj чист). В репозитории есть те же атрибуты других сборок (DanceLab.Capture, Nuitrack, Core, View, Voice, player_trial), по одной на сборку, это разные проекты, повторов внутри Kinect нет.

Неверно или неточно:

6: неточно. Мёртвого кода от самого дробления не осталось: поля лица и читателей из исходника ушли в новые типы полностью, все три using живые (System: KinectPoseSource.cs:34,69,187; System.Collections.Generic: 194,202,217; Microsoft.Kinect: 19,24,25,172), методы OpenSensor, CloseSensorIfIdle, OnBodyFrame, FaceBindsToBody используются. Но одно поле write-only в файле есть: sensorId объявлено KinectPoseSource.cs:20, присвоено :32 и нигде не читается (ctor в SensorInfo на :38 передаёт параметр, не поле). Оно было write-only и до задачи (старые строки 19 и 41), то есть дробление мёртвого кода не добавило, но дословное утверждение «не осталось неиспользуемых полей» строго неверно.

Пропущено: нет.

## Отчёт критика, партия 66, часть sc4

Отчёт по брифу crit-sc4 (VoiceListener.cs разбит на сущности, коммит c54212e):

Подтверждено

1: подтверждено. LOC счётчиком `node C:/work/dancelab/.pm/locfile.cjs`: VoiceListener.cs 185, CaptureResampler.cs 103, VoskResultParser.cs 47, InternalsVisibleTo.cs 1, CaptureResamplerTests.cs 108, VoskResultParserTests.cs 60. Все шесть не больше 200.

2: подтверждено. Публичная поверхность VoiceListener прежняя: класс `public sealed ... : IDisposable` (старый c54212e^:20 и текущий VoiceListener.cs:20), ctor(string, VoicePhraseTable) (старый:44, новый:41), const DefaultDevicePart (старый:23, новый:23), события Command/Heard/Level (старый:54-60, новый:52-58), Start(string devicePart = DefaultDevicePart) (старый:100, новый:84), static Devices() (старый:134, новый:115), static ModelPresent(string) (старый:146, новый:127), Feed(byte[], int) (старый:157, новый:138), Stop() (старый:183, новый:164), Dispose() (старый:222, новый:201). Имена, сигнатуры и доступность совпадают; новых публичных членов нет.

3: подтверждено, 12 из 12 несовпавших удалённых строк имеют пару, все только с переименованиями приёмников, логика не менялась: `_resampleStep = (double)TargetRate / ...` (старый:126) → `_resampler.SetStep(...)` VoiceListener.cs:107 + `_resampleStep = step;` CaptureResampler.cs:67; `if (string.IsNullOrEmpty(text))` (старый:303) → VoiceListener.cs:246 (text → parsed.Value.Text); `Heard?.Invoke(text, confidence)` (старый:306) → VoiceListener.cs:249; `var command = _table.Parse(text, confidence, endSec)` (старый:307) → VoiceListener.cs:250; пять строк микса каналов (старые:318, 319, 323, 324, 325) → CaptureResampler.cs:76, 77, 81, 82, 83 (format.Channels → параметр channels, e.BytesRecorded → bytesRecorded, e.Buffer → buffer); `Feed(_captureBuffer, _captureFill)` (старый:348) → CaptureResampler.cs:106 (`_feed(...)`); `Feed(_captureBuffer, CaptureChunkBytes)` (старый:365) → CaptureResampler.cs:123; `Level?.Invoke(level)` (старый:382) → CaptureResampler.cs:140 (`_onLevel(level)`). Строк с изменившейся логикой: 0.

4: подтверждено, все три пары «та же логика»:
- Захват: Start в старом сбрасывал секундомер и три поля (старый:105-108) → `_resampler.Begin()` VoiceListener.cs:89, тело Begin CaptureResampler.cs:50-53, тот же порядок; Stop в finally сбрасывал три поля (старый:198-200) → `_resampler.Reset()` VoiceListener.cs:179, тело Reset CaptureResampler.cs:59-61; тело OnDataAvailable (старый:318-351) перенесено в Process (CaptureResampler.cs:76-109) построчно; AppendCaptureSample (старый:355-368) = CaptureResampler.cs:113-126; RaiseLevel (старый:371-383) = CaptureResampler.cs:129-141; колбэк `level => Level?.Invoke(level)` VoiceListener.cs:48 сохраняет прежнюю null-семантику вызова события.
- JSON: блок разбора (старый:265-301) = VoskResultParser.cs:17-55, отличия только `return null` в catch и хвостовой `return (text, confidence)`; новый HandleResult VoiceListener.cs:243-252 сохраняет порядок: битый JSON → выход, пустой текст → выход, затем endSec, Heard, Command.
- Остаток VoiceListener: static ctor, Devices, ModelPresent, Feed, Dispose, EnsureRecognizer, AcceptFeedChunk идентичны построчно (новые:34-39, 115-124, 127-131, 138-158, 201-209, 211-224, 226-234 против старых:37-42, 134-143, 146-150, 157-177, 222-230, 232-245, 247-255); ctor отличается только созданием _resampler (VoiceListener.cs:48); Stop отличается только `_resampler.Reset()` (VoiceListener.cs:179).

5: подтверждено. CaptureResamplerTests.cs 6 атрибутов [Fact] (строки 43, 54, 65, 86, 100, 115), VoskResultParserTests.cs 7 [Fact] (строки 9, 19, 29, 39, 48, 57, 65), [Theory] нет, сумма ровно 13. Окна игры и потоков интерфейса не создаются (единственная работа с потоками: `Thread.Sleep(120)` CaptureResamplerTests.cs:126, сон тестового потока для троттлинга уровня). Тесты обращаются к поверхности типов: `new CaptureResampler(...)`, Process/SetStep/Reset/Begin (строки 33, 49, 70, 93, 106, 110, 121 и далее), `VoskResultParser.TryParse(...)` (VoskResultParserTests.cs:12, 22, 32, 42, 51, 60, 68); копий производственного кода в тестах нет, хелперы FloatBytes/Decode только готовят вход и декодируют выход.

6: подтверждено. В текущем VoiceListener.cs все 7 using используются (System: Math/BitConverter/ArgumentNullException; Collections.Generic: List; IO: File/Path в ModelPresent:129-130; Linq: Select в Devices:120; NAudio.CoreAudioApi: MMDeviceEnumerator; NAudio.Wave: WasapiCapture/WaveInEventArgs; Vosk: Model/VoskRecognizer); using System.Diagnostics и System.Text.Json удалены вместе с переносом кода. Все оставшиеся поля и константы имеют места использования: _table:250, _gate:86/144/166, _model:47/204/222, _recognizer, _capture, _resampler:89/107/179/261, _feedBuffer/_feedFill:150-155/185-189, _bytesFed:187/231/248, FeedChunkBytes:150-155, TargetRate:107, BytesPerSec:248, DefaultDevicePart:23/84. Неиспользуемых методов нет (все 10 вызываются).

7: подтверждено. Прогон ведущего в main после слияния, `C:/work/dancelab/.pm/out/c3/_main_test.out`: `Passed!  - Failed:     0, Passed:   924, Skipped:     0, Total:   924 - DanceLab.Core.Tests.dll (net48)`; также Capture 93, View 942, Voice 23, все Failed: 0. Сборка `C:/work/dancelab/.pm/out/c3/_main_build.out`: Build succeeded, 0 Warning(s), 0 Error(s).

Неверно или неточно

Нет. Расхождений с утверждениями брифа не найдено.

Пропущено

Нет. Сборку и тесты не запускал по запрету брифа (использованы готовые логи прогона ведущего, как бриф и предписывает для пункта 7).

## Отчёт критика, партия 66, часть sc5

Все 7 пунктов проверены. Отчёт.

Подтверждено:

1: подтверждено. node C:/work/dancelab/.pm/locfile.cjs, строк кода: NuitrackPoseSource.cs 179, NuitrackRuntime.cs 108, NuitrackFrames.cs 35, NuitrackPump.cs 29, NuitrackConfigOverrides.cs 30, InternalsVisibleTo.cs 1, NuitrackConfigOverridesTests.cs 68. Все не больше 200.

2: подтверждено. C:/work/dancelab/src/DanceLab.Capture.Nuitrack/NuitrackPoseSource.cs:14-70 против старой версии (git show 14421a0^, 322 строки): совпадают член в член Id, конструктор (string, string? = null), UseColorSensor, ConfigOverrides, ConfigResults, TrackerId, Sensor, IsAvailable, Engine, Version, три события, LastError, Start/Stop/StartImages/StopImages/Dispose, объявление класса public sealed : IPoseSource, IRawImageSource. Именились только приватные члены: поле initialized ушло в NuitrackRuntime, добавлено поле runtime, LastError переехал по позиции в блок свойств.

3: подтверждено. Все 20 строк из раздела removed lines файла C:/work/dancelab/.pm/out/c3/_mc_s23-nuitracksource.txt нашли пару в новых файлах. 18 из 20 совпадают с точностью до переименований, из них 1 дословно (var host в OnSkeleton, старая строка 271 = NuitrackPoseSource.cs:197), остальные 17 с такими заменами: ConfigOverrides -> overrides/results (NuitrackConfigOverrides.cs:20,29,33), прямые вызовы SDK -> делегаты setValue/getValue (NuitrackConfigOverrides.cs:26,29), running -> isRunning(), running=false и LastError=... -> лямбды onFatal/onError (NuitrackPump.cs:20,28,33; NuitrackPoseSource.cs:185-187), локальная string? serial -> поле (NuitrackRuntime.cs:61), Sensor=/sceneOnce= -> var sensor=/var scene= (NuitrackRuntime.cs:103,108), Engine=/depthSensor=/colorSensor=/skeletonTracker= -> пары из return и вызова (NuitrackRuntime.cs:80,85,90,95 + NuitrackPoseSource.cs:129-132), конструкторы кадров -> NuitrackFrames.cs:29,36,43 + вызовы (NuitrackPoseSource.cs:205,216,227). Логических расхождений нет; оставшиеся 2 строки (var host в OnDepth/OnColor, старые 302 и 316) заменены встроенным аргументом DateTime.UtcNow.Ticks, детали в секции «Неверно или неточно».

4: подтверждено, все пять пар «та же логика». Init/устройство/конфиг/датчики: порядок Init, версия, SelectDevice, ApplyOverrides, ReadEngine, создание трёх датчиков, подписки, BuildMetadata, sceneSent=false, Run, запуск потока сохранён (NuitrackPoseSource.cs:125-147 против старого 122-200). Кадры: тела перенесены слово в слово (NuitrackFrames.cs:15-44 против старого 272-291, 303-305, 317-319). Насос: та же последовательность Update, лицензия останавливает цикл, прочие ошибки пишутся и Sleep(10) (NuitrackPump.cs:18-37 против старого 238-258). Переопределения: слово в слово, включая ключ «?» и текст ошибки (NuitrackConfigOverrides.cs:20-34 против старого 140-155). Остаток источника: Start/Stop/StartImages/StopImages/Dispose идентичны, StopIfIdle отличается только вызовом runtime.Release() (NuitrackPoseSource.cs:178 = NuitrackRuntime.cs:125-132, эквивалент старого 231-235). Побочное: чтение серийника переехало из EnsureRunning (старый 171-179) в SelectDevice (NuitrackRuntime.cs:61-69), читается тот же DeviceInfoType у того же device, зависимого кода между ними не было.

5: подтверждено. C:/work/dancelab/tests/DanceLab.Capture.Tests/NuitrackConfigOverridesTests.cs существует, 5 атрибутов [Fact] (строки 27, 35, 43, 55, 67), [Theory] нет, 68 строк кода, окна и потоков интерфейса нет (только List, Dictionary, делегаты, Assert), тесты вызывают реальный тип NuitrackConfigOverrides.Apply (строки 19, 47, 59), копии его кода в тестах нет.

6: подтверждено. Полный проход по NuitrackPoseSource.cs: все поля используются (sensorId:35,37-38; skeletonEngine:36,38; runtime; sync; три поля датчиков; pump:146,158; running; wantSkeleton/wantImages; sceneSent/sceneOnce), все методы достижимы (Pump передан в Thread:146; OnDepth/OnColor/OnSkeleton подписаны:133,136,139), каждый using живой: System (DateTime, Func, Action), System.Threading (Thread:24,146), nuitrack (типы датчиков и кадров); старые using System.Runtime.InteropServices и nuitrack.device корректно убраны вместе с перенесённым кодом.

7: подтверждено. C:/work/dancelab/.pm/out/c3/_main_build.out: Build succeeded, 0 Warning(s), 0 Error(s), build exit 0. C:/work/dancelab/.pm/out/c3/_main_test.out: Passed! Failed: 0, Passed: 924, DanceLab.Core.Tests.dll; Failed: 0, Passed: 93, DanceLab.Capture.Tests.dll; Failed: 0, Passed: 942, DanceLab.View.Tests.dll; Failed: 0, Passed: 23, DanceLab.Voice.Tests.dll; test exit 0. Совпадает с брифом дословно.

Неверно или неточно:

Пунктов с неверным результатом нет. Одна неточность формулировки: заявление «слово в слово» выполняется для всей логики, кроме микросдвига в OnDepth/OnColor: старый код брал host-метку до Marshal.Copy (строки 302 и 316 старого файла), новый берёт её после копирования как аргумент NuitrackFrames.ToImage (NuitrackPoseSource.cs:216,227). На состав кадра не влияет, смещается только момент снятия метки времени.

Пропущено:

Нет. Сборку и тесты не запускал (запрещено брифом), для пункта 7 использовал готовые строки прогона ведущего, как и предписано.

## Отчёт критика, партия 66, часть sc6

Отчёт критика, партия 66, sc6: ImageRun.cs разбит на сущности (коммит f0ded63 в main)

Подтверждено:

1: подтверждено. Старый ImageRun.cs в коммите удалён целиком (git show --stat f0ded63: `src/DanceLab.Capture/ImageRun.cs | 240 ---`, запись `D`), поэтому размер «после задачи» у него не существует; старый объём 240 строк файла / 207 строк кода (счётчик ведущего в `C:/work\dancelab\.pm\out\c3\_mc_s24-imagerun.txt`, строка 12). Счётчик locfile.cjs по main: ImageRunRecorder.cs 80, ImageRunWriter.cs 66, MemoryPreflight.cs 60, PreflightResult.cs 17, InternalsVisibleTo.cs 1, tests/DanceLab.Capture.Tests/ImageRunWriterTests.cs 122. Все не больше 200.

2: подтверждено. Три публичных типа старого файла перенесены с теми же именами, сигнатурами и доступностью: PreflightResult (public sealed, ctor и Ok/NeedBytes/FreeBytes/ToFreeBytes: старый файл строки 11-27 = PreflightResult.cs:5-21), MemoryPreflight (public static, DefaultFactor, BytesPerPixel, FrameBytes, EstimateBytes, Check, GetFreePhysicalBytes: строки 30-92 = MemoryPreflight.cs:9-72), ImageRunRecorder (public sealed, ctor, DepthCount, ColorCount, IsFull, AddDepth, AddColor, Save: строки 98-186 = ImageRunRecorder.cs:11-94). Тела совпадают слово в слово, кроме хвоста Save (см. пункт 3).

3: подтверждено. В отчёте ведущего `_mc_s24-imagerun.txt` строка 13: «unmatched removed: 0», раздел «removed lines with no matching added line» пуст. Все 207 удалённых строк кода нашли пары в новых файлах. Совпадают с точностью до переноса, переименований идентификаторов нет: тела WriteBin (старый 188-197 = ImageRunWriter.cs:24-33), WriteTimes (199-208 = 35-44), WriteStreamInfo (210-223 = 46-59), WriteRunJson (225-238 = 61-74) и хвост Save со строками 180-185 (= ImageRunWriter.cs:16-21) перенесены слово в слово, имена методов сохранены. Логика отличается: нигде. Единственная содержательная новая строка кода это обращение к перенесённому члену: ImageRunRecorder.cs:93 `ImageRunWriter.Save(directory, header, d, c);` (в отчёте ведущего она в списке unmatched added, строка 76); остальное новое это шапки-комментарии, namespace/скобки, обёртка `internal static class ImageRunWriter`, перераспределение using и файлы тестов.

4: подтверждено по всем трём парам. Накопитель: ctor, DepthCount, ColorCount, IsFull, AddDepth, AddColor совпадают слово в слово (старый 106-167 = ImageRunRecorder.cs:19-80), Save делает тот же снимок массивов под тем же lock и пишет после выхода из lock (старый 172-178 = новый 85-91). Запись файлов: Save writer повторяет старый порядок вычислений один в один (каталог, depth.bin, color.bin, depth.times.jsonl, color.times.jsonl, run.json: старый 180-185 = ImageRunWriter.cs:16-21), остальные методы идентичны. MemoryPreflight и PreflightResult: тела идентичны слово в слово (старый 30-92 = MemoryPreflight.cs:9-72; старый 11-27 = PreflightResult.cs:5-21).

5: подтверждено. ImageRunWriterTests.cs существует, 122 строки кода; атрибутов Fact ровно 5 (строки 16, 40, 61, 83, 110), Theory 0, сумма 5. Окна игры и потоков интерфейса нет: using только System, System.IO, System.Linq, Xunit (строки 1-4), тело работает с временными каталогами. Тесты обращаются к поверхности типа: пять вызовов ImageRunWriter.Save (строки 24, 47, 68, 91, 116-117) с проверкой фактических файлов, копии кода writer внутри тестов нет. Доступ к internal обеспечен существующим в main src/DanceLab.Capture/InternalsVisibleTo.cs:4.

6: подтверждено. ImageRun.cs удалён в f0ded63, кода в нём не осталось. Grep по `ImageRun` в src и tests находит только комментарии-шапки в четырёх новых файлах, ссылок на тип ImageRun нет. В новых файлах мёртвого кода нет: каждый using используется (Recorder: List; Writer: CultureInfo, FileStream/Path/Directory/StreamWriter, UTF8Encoding, Utf8JsonWriter/JsonWriterOptions; MemoryPreflight: Math, ArgumentException, InvalidOperationException, Marshal/DllImport/StructLayout), все члены используются: CaptureSession.cs, FakeSource.cs, PreflightAndImageTests.cs ссылаются на перенесённые типы (список файлов grep).

7: подтверждено как готовые строки ведущего (без прогона, по брифу): Core.Tests Passed 924, Failed 0; View.Tests 942, Failed 0; Capture.Tests 93, Failed 0; Voice.Tests 23, Failed 0; сборка 0 ошибок и 0 предупреждений.

8: подтверждено. git show --stat f0ded63: ImageRun.cs удалён (240 строк), добавлены ImageRunRecorder.cs 96, ImageRunWriter.cs 76, MemoryPreflight.cs 72, PreflightResult.cs 22, ImageRunWriterTests.cs 130, всего 7 файлов. Все три прежних типа найдены в новых файлах (PreflightResult.cs, MemoryPreflight.cs, ImageRunRecorder.cs). Читатели CaptureSession.cs, tests/FakeSource.cs, tests/PreflightAndImageTests.cs в коммите отсутствуют, то есть не правились.

Неверно или неточно:

- Пункт 1, неточность формулировки брифа: «исходный файл после задачи» не существует, файл удалён в самом коммите f0ded63; приведён старый объём.
- К пункту 5 и 8, примечание без влияния на результат: исполнитель создал в копии свой InternalsVisibleTo.cs, но в коммит f0ded63 он не вошёл (нет в git show --stat); в main работает файл из прежней задачи f13d984 (src/DanceLab.Capture/InternalsVisibleTo.cs:4), дубликата нет.

Пропущено: нет.

Полный прогон: по брифу не запускался (запрещено), приняты готовые строки ведущего после слияния: Core.Tests Passed 924, Failed 0; View.Tests 942, Failed 0; Capture.Tests 93, Failed 0; Voice.Tests 23, Failed 0; сборка 0 ошибок и 0 предупреждений.

## Отчёт критика, партия 66, часть sd2

Все проверки завершены. Отчёт.

Подтверждено:

1. Подтверждено. locfile.cjs, строк кода: RecordCatalog.cs 69, RecordEntry.cs 102, GenreLabels.cs 38, RecordOrder.cs 46, RecordSetReader.cs 57, RecordTrackLoader.cs 52, RecordEntryTests.cs 100, RecordSetReaderTests.cs 95, RecordOrderTests.cs 56, RecordTrackLoaderTests.cs 109. Все не больше 200.
2. Подтверждено. Поверхность прежняя. RecordCatalog: GenreOrder (public, RecordCatalog.cs:21), GenreName (public, :24), Load (:36), LoadGame (:49), EnsureStats public/:86 internal/:97 internal, LoadTrack (:107 internal), RepoRoot (:113 internal), имена, сигнатуры и доступность равны старым (git ced7118^, строки 169, 199, 211, 270, 356, 361, 380, 396, 420). RecordEntry тоже перенесён без изменений поверхности: конструктор с теми же параметрами по умолчанию (RecordEntry.cs:21-22 = старый 19-20), все свойства и методы на месте.
3. Подтверждено. Все 8 несовпавших удалённых строк из отчёта ведущего (_mc_s26-recordcatalog.txt, строки 20-27) имеют пары с точностью до переименований: инициализация GenreOrder перенесена в GenreLabels.Order (GenreLabels.cs:14-18, содержимое массива слово в слово); GenreNames переименован в Names (GenreLabels.cs:20, 46); Compare переименован в RecordOrder.Compare и private стал internal (RecordOrder.cs:14); два entries.Sort(Compare) стали entries.Sort(RecordOrder.Compare) (RecordCatalog.cs:39, 72); ga/gb Array.IndexOf(GenreOrder) стали Array.IndexOf(GenreLabels.Order) (RecordOrder.cs:16-17). Строк с отличающейся логикой нет.
4. Подтверждено. Все шесть пар «та же логика»: RecordEntry (старый 12-159 = RecordEntry.cs 14-161, включая VideoCameras и ленивые Track/Stats); GenreOrder и GenreNames (старый 169-202 = GenreLabels.cs 14-47, все 19 названий словаря совпадают); Compare (старый 304-349 = RecordOrder.cs 14-59, порядок ключей прежний: стиль, класс, номер типа число-потом-строка, номер танцора число-потом-строка, имя); Read и Dancer (старый Load 211-262 + Dancer 297-302 = RecordSetReader.cs 19-76; единственное изменение: финальная сортировка вынесена из Read в фасад Load, RecordCatalog.cs:38-40, для вызывающих Load порядок операций прежний); EnsureStats и LoadTrack (старый 356-417 = RecordTrackLoader.cs 20-74, включая проверку table != null и условие entry.Stats == null && track != null); фасад (LoadGame и RepoRoot слово в слово, обёртки делегируют).
5. Подтверждено. Четыре файла существуют; [Fact]: 7 + 6 + 5 + 5 = 23, [Theory]: 0 (grep -rc по четырём файлам). Окон и потоков интерфейса в новых тестах нет: grep по GameWindow/Thread/Dispatcher/Application.Current даёт попадания только в других, старых файлах тестов и в obj. Тесты обращаются к поверхности новых типов: RecordSetReader.Read, RecordOrder.Compare, RecordTrackLoader.LoadTrack/EnsureStats, публичные члены RecordEntry; копий кода реализации в тестах нет (единственный встроенный код, JSON-фикстура эталона, RecordTrackLoaderTests.cs:18-35).
6. Подтверждено. В RecordCatalog.cs все четыре using заняты (System: StringComparer:58, AppDomain:115; Collections.Generic: List:38, IReadOnlyDictionary:97; IO: Directory:52, File:57/116, Path:58/116; DanceLab.Core.Canonical: TrackStats:97); приватных членов в фасаде не осталось, каждый член делегирует живому коду; GenreOrder внешне потребляется (PreGameChrome.Styles.cs:116, :180), остальные члены фасада тоже имеют вызовы по grep.
7. Подтверждено (готовые строки из брифа, сверка не требовалась, сборку и тесты не запускал по запрету). Строка Core: Core.Tests Passed 924, Failed 0. Рядом: View.Tests 942, Failed 0; Capture.Tests 93, Failed 0; Voice.Tests 23, Failed 0; сборка 0 ошибок и 0 предупреждений.

Неверно или неточно: нет.

Пропущено: нет.

Файлы: C:\work\dancelab\tools\player_trial\RecordCatalog.cs, C:\work\dancelab\tools\player_trial\RecordEntry.cs, C:\work\dancelab\tools\player_trial\GenreLabels.cs, C:\work\dancelab\tools\player_trial\RecordOrder.cs, C:\work\dancelab\tools\player_trial\RecordSetReader.cs, C:\work\dancelab\tools\player_trial\RecordTrackLoader.cs, тесты в C:\work\dancelab\tests\DanceLab.View.Tests\, старая версия выгружена в C:\Users\ilril\AppData\Local\Temp\old_RecordCatalog_sd2.cs, отчёт ведущего C:\work\dancelab\.pm\out\c3\_mc_s26-recordcatalog.txt.

## Отчёт критика, партия 66, часть se

Все проверки выполнены, бюджет уложен (8 вызовов). Итоговый отчёт.

Отчёт критика, партия 66, часть se (T111f8se, коммит 4ba4aaa)

Подтверждено:

1. Подтверждено. `git show --stat 4ba4aaa`: 31 файл. 27 файлов типов, каждый с одной изменённой строкой (2 +-). Добавлен `src/DanceLab.Core/CoreTestsVisibility.cs` (+2), удалены `src/DanceLab.Core/Scene/CoreTestsVisibility.cs` (-4) и `src/DanceLab.Core/Reconstruction/InternalsVisibleTo.cs` (-6). Уточнение: 31-м файлом является отчёт исполнителя `knowledge/status/reports/T111f8se-visibility.md` (+73), он же упомянут в сообщении коммита. Выборочная сверка 5 файлов (BuildMatcher.cs, SceneJson.cs, TrialHistoryStore.cs, CalmRayTracker.cs, AnswerTextRules.cs) через `git show 4ba4aaa`: в каждом меняется только строка объявления, public -> internal, других строк с public/internal в диффе нет; по stat в каждом файле типа ровно 1 замена (1 вставка + 1 удаление).
2. Подтверждено. Grep объявлений по `src/DanceLab.Core/{Play,Scene,Profiles,Gestures}`: ровно 27 строк, все `internal` (например, `Play/BuildMatcher.cs:16` internal sealed class, `Scene/SceneJson.cs:14` internal static class, `Profiles/TrialHistoryStore.cs:15`, `Gestures/CalmRayTracker.cs:19`). Оставшиеся публичными: текущий `Play/PersonAt.cs:11` `public readonly struct PersonAt`, текущий `Profiles/AnswerCheck.cs:5` `public sealed class AnswerCheck`; до дробления: `git show 601576a:src/DanceLab.Core/Play/PlayerPicker.cs` строка 11 `public readonly struct PersonAt`, `git show 601576a:src/DanceLab.Core/Profiles/AdvisorPrompts.cs` строка 9 `public sealed class AnswerCheck`.
3. Подтверждено. Grep InternalsVisibleTo по `src/DanceLab.Core/`: ровно 1 вхождение, `src/DanceLab.Core/CoreTestsVisibility.cs:2`, строка `[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("DanceLab.Core.Tests")]`.
4. Подтверждено. Grep шести имён (BuildMatcher, SceneJson, AnswerTextRules, TrialHistoryStore, ProfileStoreReader, CalmRayTracker) по `src/` и `tools/`: 0 файлов вне `src/DanceLab.Core` (итог фильтра: 0). Первый подсчёт, показавший 16, был артефактом смешанных разделителей путей (`src\DanceLab.Core\...` не совпал с фильтром `src/DanceLab.Core/`); все 16 найденных файлов находятся внутри ядра, что для внутренних типов и ожидаемо.
5. Подтверждено. `C:\work\dancelab\knowledge\status\reports\T111f8se-visibility.md`, строки 19-45: таблица 27 строк, столбцы Тип / Файл / Было / Стало; данные строк выборочно сверены с фактическими объявлениями (совпадают, включая static/sealed). Длинных тире и жирного выделения в файле нет. Дополнительно сверены указания отчёта: AnswerCheck.cs строка 5 публичный (совпало), старая строка 9 в AdvisorPrompts.cs (совпало).
6. Строки ведущего после слияния в main, по брифу не сверялись, привожу: Core.Tests Passed 924, Failed 0; View.Tests 942, Failed 0; Capture.Tests 93, Failed 0; Voice.Tests 23, Failed 0; сборка 0 ошибок, 0 предупреждений. (Отмечаю без проверки: числа отчёта исполнителя в файле статуса другие, Core 904, View 901, Capture 57, Voice 10, в брифе сверка запрещена, расхождение не расследовал.)

Полный прогон: не выполнялся, бриф запрещает запуск сборки и тестов; пункт 6 приведён как готовые строки ведущего.

Неверно или неточно:

- Пункт 1, неточность формулировки: фраза брифа «меняет только строки объявления типов и три файла атрибута» не учитывает 31-й файл коммита, отчёт исполнителя `knowledge/status/reports/T111f8se-visibility.md` (+73 строки). По кодовой базе претензий нет.

Пропущено:

- Незавершённых проверок нет. Сборка и тесты не запускались по запрету брифа, поэтому независимого прогона пункта 6 нет.
