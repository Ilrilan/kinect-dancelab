# Ревью T112s-a1 (первый контур), коммит 93af51c6

Вердикт: блокирующих замечаний нет. Есть 2 замечания уровня «стоит поправить» и 5 заметок. Сборку и прогон тестов ревью не выполняло (запрещены брифом); в отчёте исполнителя внутри коммита итогов тестов ещё нет.

Блокирует

Не найдено.

Стоит поправить

1. Зеркало ссылки в тестах ядра осталось, причина в отчёте не указана. tests/DanceLab.Core.Tests/DanceLab.Core.Tests.csproj:13 `<ProjectReference Include="..\..\src\DanceLab.Capture\DanceLab.Capture.csproj" />` (коммит этот файл не трогает). Ссылка сейчас действительно нужна: 7 из 257 файлов tests/DanceLab.Core.Tests содержат `using DanceLab.Capture;` и собирают фикстуры из SkeletonFrame/RawJoint. Отчёт исполнителя в коммите (knowledge/status/reports/T112s-a1.md: «Статус: в работе.», журнал из одной строки) про csproj тестов молчит, условие вопроса 4 «причина указана в отчёте» не выполнено. Минимум: дописать причину в отчёт. Вариант: отдельная задача на перевод фикстур тестов ядра на границу и снятие ссылки.

2. Переехавший ToFrame переписан без теста. src/DanceLab.Capture/Frames.cs:253 `public static SkeletonFrame ToFrame(ReconstructedPose pose, SkeletonFrame source)`: switch заменён цепочкой тернарников (:263 `var state = j.Origin == JointOrigin.Measured ? "tracked" : j.Origin == JointOrigin.Reconstructed ? StateReconstructed : ...`). Команда `grep -rn "ToFrame" tests` даёт 0 строк, новый тест проверяет только ToCore. Эквивалентность держится на том, что у JointOrigin ровно 4 члена (src/DanceLab.Core/Reconstruction/Types.cs:7-20: Measured, Reconstructed, Extrapolated, Invalid): старая ветка `default` совпадает с новой `== Invalid`. Регрессии нет (теста не было и раньше), но перенос стоит закрыть тестом на 4 происхождения и на пустую позу или пустой кадр.

Заметки

1. Ядро в комментарии называет внешний слой: src/DanceLab.Core/Reconstruction/Conversion.cs:8 «Conversion.ToCore на границе (DanceLab.Capture), неявные операторы на Capture.RawJoint и», :10 «в кадр захвата) переехал в DanceLab.Capture, ядро от него освободилось.». Имя файла Conversion.cs тоже перестало соответствовать содержимому: класс Conversion из ядра ушёл, в файле SourceJoint, SourceUser, SourceFrame.

2. Неявный оператор делает полную копию кадра: Frames.cs:178 `public static implicit operator SourceFrame(SkeletonFrame f) => Conversion.ToCore(f);`, :244 `new SourceFrame(f.DeviceTimeUs, f.HostTimeUtcTicks, f.Users.Select(u => new SourceUser(u.Id, u.Joints.Select(ToCore).ToList())).ToList())`. Каждый вызов src/DanceLab.View/MultiUserReconstructor.cs:38 `var pose = rc.Process(single);` теперь выделяет копию всех суставов человека, раньше кадр шёл по ссылке. Цена мала, но спрятана в неявном преобразовании.

3. Null на границе: Frames.cs:244 бросит NullReferenceException внутри оператора, если Users или Joints равны null; конструкторы не проверяют (Frames.cs:139-146, :69-73). Раньше тот же NRE возникал в ядре (src/DanceLab.Core/Reconstruction/PoseReconstructor.cs:79 `if (frame.Users.Count == 0)`). Класс сбоя тот же, место другое.

4. В копии остался незакоммиченный commit-msg-1.txt (`git status --short` даёт `?? commit-msg-1.txt`); в коммит он не попал.

5. SourceFrame несёт HostTimeUtcTicks (Conversion.cs:63), который ядро не читает: в PoseReconstructor.cs используются только frame.Users (:79, :85), frame.DeviceTimeUs (:82, :86, :105, :131, :132) и user.Joints (:94, :109, :110). Безвредно.

Ответы по вопросам 1-6

1. Да. `git show 93af51c6:src/DanceLab.Core/DanceLab.Core.csproj`: только PropertyGroup (net48, RootNamespace), ни одного ProjectReference и PackageReference, то есть нет и ссылки на SDK трекеров. `grep -rn "DanceLab.Capture\|Microsoft.Kinect\|nuitrack" src/DanceLab.Core`: `using DanceLab.Capture` отсутствует, есть только комментарии Conversion.cs:8, :10 и строки-идентификаторы трекеров "nuitrack" (JointGate.cs:53, PoseReconstructor.cs:27, Types.cs:160-170). Захват ссылается на ядро: src/DanceLab.Capture/DanceLab.Capture.csproj:7 `<ProjectReference Include="..\DanceLab.Core\DanceLab.Core.csproj" />`. Круга нет: у ядра ссылок ноль, Capture.Kinect.csproj:25 и Capture.Nuitrack.csproj:12 ссылаются только на Capture. Контракт specs/player/architecture.md:95 «Ядро не ссылается ни на что в проекте.» и :16 «Зависимости только вовнутрь.» выполнен на уровне сборок.

2. Да. SourceJoint: конструктор `(string name, double x, double y, double z, double? conf = null, string? state = null)`, свойства Name string, X/Y/Z double, Conf double?, State string?; ровно таков RawJoint (Frames.cs:44, :54-58, :61). SourceUser `(int id, IReadOnlyList<SourceJoint> joints)`, Id int; ровно TrackedUser (Frames.cs:69, :75-76). SourceFrame `(long deviceTimeUs, long hostTimeUtcTicks, IReadOnlyList<SourceUser> users)`; это SkeletonFrame (Frames.cs:139, :148-150) без Scene и FloorY, которые ядро не читает. Перевод живёт на границе: Frames.cs:237 `public static class Conversion`, :243-244 ToCore(кадр), :247 `public static SourceJoint ToCore(RawJoint j) => new SourceJoint(j.Name, j.X, j.Y, j.Z, j.Conf, j.State);`, неявные операторы :64 и :178. Файл Conversion.cs ядра импортирует только System.Collections.Generic.

3. Да. `git show --format= -U4 93af51c6 -- <4 файла ядра>`: JointGate.cs: минус `using DanceLab.Capture;` и 8 сигнатур RawJoint -> SourceJoint (Observe, IsMissing, MeasuredConfidence, Pos, BaseReliable, SpeedOk, JitterOk, MarkMeasured); LimbRebuilder.cs: минус using и 3 сигнатуры (:22 ProcessLimb, :124 Measured, :126 Invalid); PoseReconstructor.cs: минус using, :77 `public ReconstructedPose Process(SourceFrame frame)`, :93 `var raw = new Dictionary<string, SourceJoint>();`. Тела методов, пороги и порядок операций не тронуты. ToFrame перенесён в захват с заменой switch на тернарники, при 4 членах JointOrigin отображение то же (замечание 2).

4. Частично. Вне диффа код согласован с новым ребром (по чтению, не сборкой). src/DanceLab.View/MultiUserReconstructor.cs (лежит в View, не в Capture): :3 `using DanceLab.Capture;`, :37-38 `var single = new SkeletonFrame(...)` и `var pose = rc.Process(single);` проходят через неявный оператор, :46 `var one = Conversion.ToFrame(pose, single);` уходит в DanceLab.Capture.Conversion; DanceLab.View.csproj:8-9 ссылается на Capture и Core. tools/pose_eval/Program.cs: :5 `using DanceLab.Capture;`, :65 `var pose = reconstructor.Process(frame);`, :78 `writer.Write(Conversion.ToFrame(pose, frame));`; PoseEval.csproj:9-10. tools/sensor_view (LiveSession.cs:35, ReplayController.cs:63) и tools/player (PlayerSession.cs:44) используют только MultiUserReconstructor, tools/sensor_probe реконструктор не использует. А вот зеркало tests/DanceLab.Core.Tests.csproj:13 осталось, причины в отчёте нет (замечание 1).

5. Частично. tests/DanceLab.Capture.Tests/ConversionToCoreTests.cs: ToCoreTranslatesFrameWithJoints (:11-40) проверяет времена (:22-23), одного человека (:24), Id (:25), число суставов (:26), Name, X, Y, Z, Conf, State (:27-32), null Conf и State (:33-34), неявный оператор (:36-39); ToCoreEmptyFrameKeepsTimesWithoutUsers (:43-55) проверяет времена (:49-50) и пустой Users (:51) обоими путями. Scene не проверяется и не может: у SourceFrame нет поля Scene (Frames.cs:177 «...сцена ядром не читается.»), сцена сохраняется только внутри ToFrame (:257, :268 `source.Scene`). Это расходится с буквой брифа, но соответствует решению «минимальные типы»; решение за ведущим. Старые тесты: в stat коммита под tests/ только новый файл, правок и отключений старых тестов нет. Конвенции: `Assert.Equal(2, core.Users[0].Joints.Count)` (:26) повторяет 378 таких же мест в tests, нового предупреждения не создаёт; Nullable и TreatWarningsAsErrors включены (Directory.Build.props:4, :8), нарушений в новом коде не видно.

6. Да. `node tools/code_size/code_size.ts 200` из корня копии: «files: 1858; over 200 code lines: 0; 151-200: 247; total code lines: 154214». `git show --stat 93af51c6`: 9 файлов (отчёт задачи, 2 csproj, Frames.cs, 4 файла ядра, 1 новый тест), commit-msg*.txt в коммите нет.

Не подтверждено

1. Сборка и прогон тестов: бриф запрещает сборку, отчёт исполнителя в коммите «в работе», итогов нет.
2. Форма вызова .Process( в 5 файлах tests/DanceLab.Core.Tests (PoseReconstructorTests.Leg.cs, .LearnedArm.cs, .MeasuredAndReprocess.cs, .Nuitrack.cs, VTests.cs): grep через xargs упал на обратных слэшах путей. Прямой вызов r.Process(frame) компилируется через оператор, а передача метода группой (например Select(r.Process)) не скомпилируется.
3. Видимость типов ядра в tests/DanceLab.Capture.Tests: csproj:13-15 ссылается на Capture, Kinect и Nuitrack, прямой ссылки на Core нет; новый тест использует SourceFrame через транзитивность ProjectReference. Проверяется только сборкой.
4. Входит ли commit-msg-1.txt в .gitignore, не смотрел.

Просмотрено: .pm/briefs/audit/review-t112s-a1.md; diff 93af51c6 (9 файлов: src/DanceLab.Core/DanceLab.Core.csproj, src/DanceLab.Core/Reconstruction/Conversion.cs, JointGate.cs, LimbRebuilder.cs, PoseReconstructor.cs, src/DanceLab.Capture/DanceLab.Capture.csproj, src/DanceLab.Capture/Frames.cs, tests/DanceLab.Capture.Tests/ConversionToCoreTests.cs, knowledge/status/reports/T112s-a1.md); фрагменты src/DanceLab.View/MultiUserReconstructor.cs, tools/pose_eval/Program.cs, src/DanceLab.Core/Reconstruction/Types.cs, tests/DanceLab.Core.Tests/DanceLab.Core.Tests.csproj, Directory.Build.props, specs/player/architecture.md (:16, :95) - 10 вызовов
