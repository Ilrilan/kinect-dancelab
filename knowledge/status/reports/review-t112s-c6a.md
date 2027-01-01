# Ревью T112s-c6a (первый контур)

Вердикт: блокирует (одно замечание, в тестах; продукт не затронут).

Копия C:/work/dancelab-wt/t112sc6a, ветка t112sc6a, коммиты fb60aba2 (код) и bd14928a (отчёт), база ветки c7deb43f. Пути ниже даны от корня копии. Среда сбойная: классы, создающие элементы WPF или MediaElement, не гонялись, сборка и player не запускались.

## Блокирует

1. Блокирующее. Переведённый тест упадёт на здоровой машине по причине кода, а не среды.
   - tests/DanceLab.View.Tests/RecordCardLoaderTests.cs:168 `var musicPath = Path.Combine(Path.GetTempPath(), "record-card-split-music-mLO5.wav");`
   - tests/DanceLab.View.Tests/RecordCardLoaderTests.cs:179 `Assert.Contains("Open " + musicPath, state.Item4);`
   - tests/DanceLab.View.Tests/StubCarrierView.cs:37 `public void Open(Uri source) => Note("Open " + source);`
   Заглушка пишет в журнал Uri.ToString(), тест ждёт исходную строку пути. Та же цепочка на .NET Framework (powershell -NoProfile -Command, $p = Path.Combine(Path.GetTempPath(), 'record-card-split-music-mLO5.wav')):
   musicPath : C:\Users\ilril\AppData\Local\Temp\record-card-split-music-mLO5.wav
   recorded  : Open file:///C:/Users/ilril/AppData/Local/Temp/record-card-split-music-mLO5.wav
   expected  : Open C:\Users\ilril\AppData\Local\Temp\record-card-split-music-mLO5.wav
   equal     : False
   Assert.Contains(string, IEnumerable<string>) ищет точное совпадение элемента. Итог: LoadRecord_NoVideo_WithMusic_OpensMusicFile сейчас красный по среде, а после перезагрузки машины останется красным по коду; «упавшие совпадают с базовой линией или исчезли» для него не выполнено. Варианты правки: заглушка пишет source.OriginalString, либо тест ждёт «Open » + new Uri(musicPath).ToString().

## Стоит поправить

2. Не блокирующее. tools/player/Features/RecordCardFeature.cs:5-6, заголовочный комментарий после правки перечисляет два хоста дважды:
   `// IRecordCardFeatureHost, IRecordCardLoaderHost, IRecordCardSpeedHost, IRecordCardStartHost`
   `// IRecordCardSpeedHost, IRecordCardStartHost (объединение IRecordCardHost, T112a4-b, без`
   Правка заменила строку, начинавшуюся с «(объединение», текстом с повтором имён. Требование 4 брифа (комментарии правдивы).

3. Не блокирующее. Безоконных потребительских тестов нет на Open, Play, Stop, Close. tests/DanceLab.View.Tests/RecordCardCarrierViewTests.cs:23, :31, :37, :40, :50, :59, :66, :75 зовут заглушку напрямую, например :40 `public void Close_RecordsCall() => AssertOpRecordsCall(c => c.Close(), "Close");` Это проверка журнала заглушки, а не потребителя. Потребителя зовут только :150 (SetSpeed, операция Speed) и :175 (OfferPreview, Pause). Открытие и запуск потребителем проверяет лишь RecordCardLoaderTests.cs:179-180, который в этой среде не идёт (в заглушке хоста TextBlock и GhostCanvas). Причина: IRecordCardLoaderHost всё ещё типизирован TextBlock и GhostCanvas, безэлементную заглушку хоста загрузчика в этой задаче не построить. Требование 3 брифа «потребитель зовёт операцию (на заглушке)» закрыто для 2 из 6 операций, которые потребители реально зовут.

4. Не блокирующее. Слабые тесты обёртки, tests/DanceLab.View.Tests/CarrierViewTests.cs. :76-90 Duration_ForwardsNaturalDuration сводится к строке :90 `Assert.NotNull(read);`: доказано лишь, что у неоткрытого носителя чтение бросает исключение, перенос NaturalDuration.TimeSpan не проверен ни одним тестом. :94-106 Play_Pause_Stop_Close_RunWithoutThrow не проверяет ничего, кроме отсутствия исключения. Тесты и так не подтверждены до перезагрузки, но после неё доказательной силы не добавят.

5. Не блокирующее. Отчёт задачи knowledge/status/reports/T112s-c6a.md называет устаревшие строки. Строка :11: для RecordCardCarrierViewTests.cs указаны «(:124-136)», «(:139-148)», «(:151-167)», хосты «(:93-121)»; по grep -n фактически хосты :95-145, SetSpeed_WritesSpeedOperation_ToCarrierStub :150, SetSpeed_DoesNotSwallowCarrierError :163, OfferPreview_PausesMediaMedia2AndSpeedMedia :175. Строка :17: музыка «:153-154», фактически RecordCardLoader.cs:152-153. Строка :25: «:169-176», фактически RecordCardLoaderTests.cs:165-180. ПМ читает только отчёт, неточные ссылки мешают сверке.

## Заметки

6. Члены ICarrierView Position, Duration, IsMuted и геттер Speed в группе карточки записи потребителей не имеют: фичи зовут Open, Play, Pause, Stop, Close и сеттер Speed. Члены в интерфейсе по дизайну брифа (под задачу c6d), отклонения от контракта нет. Комментарий tests/DanceLab.View.Tests/StubCarrierView.cs:2 «ровно операции ICarrierView, которые зовут фичи карточки записи» неточен: заглушка реализует все девять членов.

7. Остаток детектора RecordCardSpeed.cs:41 это doc-комментарий-резюме фичи, был до задачи и остаётся правдивым (действие на носителе и есть SpeedRatio). В отчёте задачи он перечислен без пометки c6d, которую требует требование 1 брифа.

8. main ушёл вперёд: база ветки c7deb43f, main 559488a1 (7 коммитов T112s-c8 и T112s-c5). Пересечение файлов, изменённых в main с базы, с файлами ветки пустое (comm -12 по двум спискам git diff --name-only: 0 строк), конфликтов при слиянии не ожидается. Результат слияния никто не собирал и не гонял.

## Ответы на вопросы

1. Да. tools/player/Features/ICarrierView.cs:14-30 объявляет ровно девять членов в порядке дизайна брифа: Open(Uri), Play, Pause, Stop, Close, Position get/set, Duration get, Speed get/set, IsMuted get/set; в сигнатурах только System-типы. tools/player/CarrierView.cs:16-31 пересылает: Open -> carrier.Source = source (было media.Source = new Uri(...), RecordCardLoader.cs:136 и :152); Play, Pause, Stop, Close напрямую; Position -> carrier.Position; Duration -> carrier.NaturalDuration.TimeSpan; Speed -> carrier.SpeedRatio (было SpeedRatio = v, RecordCardSpeed.cs:106 и :109); IsMuted -> carrier.IsMuted. Окно заворачивает каждый из трёх носителей один раз: tools/player/MainWindow.Card.cs:82, :84, :86 (`private ICarrierView carrierView => _carrierView ??= new CarrierView(media);` и два таких же); десять явных реализаций четырёх хост-интерфейсов (:87-96) возвращают эти три свойства. Элементы объявлены internal readonly (MainWindow.cs:73, :82, :109) и нигде не переприсваиваются (grep по tools/player на «(media|media2|speedMedia) = new» даёт только эти три строки), поэтому ленивая обёртка не может устареть. `new CarrierView(` в tools/player встречается только в этих трёх строках.

2. Да. Члены типа ICarrierView: IRecordCardLoaderHost.cs:36-37, IRecordCardSpeedHost.cs:17-18, IRecordCardStartHost.cs:19, :22, :24, IRecordCardFeatureHost.cs:23-25. Мост RecordCardHostBridge.cs:51-52: `protected ICarrierView media => host.Media;` и media2 так же. Потребители зовут операции интерфейса: открыть затем Play (RecordCardLoader.cs:136-137 и :152-153), Pause на трёх носителях (RecordCardStart.cs:87-89, RecordCardFeature.cs:191-193, строки вызовов не менялись), Speed (RecordCardSpeed.cs:106, :109). Сброс: RecordCardLoader.cs:49 `media.Close();`, затем :50 `Media.ResetForNewRecord();`, тело совпадает с main построчно (git show main:tools/player/Features/RecordCardLoader.cs, строки 40-60 против копии). Stop, Close и снятие Source второго носителя живут в сбросе фичи Media (задача c6d) и не тронуты; заглушка теста повторяет это парой Stop и Close и сняла `Source = null` с правдивым комментарием (tests/DanceLab.View.Tests/RecordCardLoaderTests.Fakes.cs:41).

3. Да. Сигнатура RecordCardFeature.cs:78-80 без loaderHost (11 параметров). grep «new RecordCardFeature(» по tools и tests даёт ровно два места: tools/player/MainWindow.Card.cs:29 и tests/DanceLab.View.Tests/RecordCardFeatureTests.Helpers.cs:182, оба на 11 аргументов. grep «loaderHost» вне RecordCardLoader.cs: 0 строк.

4. Да. В коммите fb60aba2 21 файл кода и тестов. Среди них нет ICarrierEventsHost.cs, MediaHost.cs, IViewsHost.cs, ViewsFeature, MediaFeature, PreviewFlow, SpeedSoundController, CarrierEvents, AttemptFeature, AttemptHudOps, AttemptFlowCommands, SecondViewController и MainWindow.cs. Из файлов окна правлен только MainWindow.Card.cs (оборачивание, по дизайну брифа).

5. Команда в корне копии: grep -nE "MediaElement|SpeedRatio|NaturalDuration" tools/player/Features/IRecordCardLoaderHost.cs tools/player/Features/IRecordCardSpeedHost.cs tools/player/Features/IRecordCardStartHost.cs tools/player/Features/IRecordCardFeatureHost.cs tools/player/Features/RecordCardLoader.cs tools/player/Features/RecordCardSpeed.cs tools/player/Features/RecordCardStart.cs tools/player/Features/RecordCardFeature.cs tools/player/Features/RecordCardHostBridge.cs
   Результат, 1 строка: tools/player/Features/RecordCardSpeed.cs:41: `/// <summary>Смена скорости карточки записи (S17): SpeedRatio видео и коэффициент резервных`
   Вне комментариев: 0 строк. Остаток описан в заметке 7. Других остатков под c6d в файлах группы нет. В тестах grep -c MediaElement по RecordCard*.cs и StubCarrierView.cs даёт 0 в каждом файле.

6. Частично. tests/DanceLab.View.Tests/StubCarrierView.cs: журнал Calls (:16), PositionValue и DurationValue задаёт тест (:17-18), SpeedValue и IsMutedValue (:19-20), ErrorOnNextCall (:24). Потребительские проверки и «умеет падать»: замечания 1 и 3; способность падать доказана для Speed (:163) и на самой заглушке (:84). Мой прогон: dotnet test tests/DanceLab.View.Tests/DanceLab.View.Tests.csproj --no-build --filter "FullyQualifiedName~RecordCardCarrierViewTests" -v n --nologo -> «Пройден! : не пройдено 0, пройдено 13, пропущено 0, всего 13, длительность 59 ms»; сборка dll (16:21) не старше ни одного .cs в tools/player и tests/DanceLab.View.Tests (find -newer: пусто). Базовая линия и «после» для пяти классов с элементами WPF мной не гонялись (запрет). Числа отчёта задачи арифметически согласованы: до 104 = 66 + 38, после 117 = 66 + 51, разница 13 = новый класс, отказов 66 и 66; но один из этих 66 после перезагрузки останется красным (замечание 1). RecordCardLoaderSecondSceneTests переведён транзитивно: строит загрузчик на общей заглушке хоста (RecordCardLoaderSecondSceneTests.cs:111), MediaElement в файле нет. Размер файлов: node tools/code_size/code_size.ts 200 -> «files: 1899; over 200 code lines: 0; 151-200: 250». История копии: пять новых файлов (ICarrierView.cs, CarrierView.cs, StubCarrierView.cs, RecordCardCarrierViewTests.cs, CarrierViewTests.cs) лежат в коммите fb60aba2; рабочее дерево чистое, вне коммита только commit-msg-1.txt и commit-msg-2.txt (по брифу их не добавляют). Сдвиг main описан в заметке 8. Комментарии: две неточности (замечания 2 и 6), остальные прочитанные комментарии правдивы.

## Не подтверждено

- Сборка 0 ошибок и 0 предупреждений: не собирал (правила роли запрещают сборку), есть только заявление отчёта задачи.
- RecordCardLoaderTests, RecordCardLoaderSecondSceneTests, RecordCardSpeedTests, RecordCardFeatureTests, RecordCardStartTests, CarrierViewTests: не гонялись (создают элементы WPF или MediaElement). Их состояние на здоровой машине неизвестно; замечание 1 предсказывает один отказ.
- Базовая линия «до» и совпадение множеств отказавших тестов до и после: не воспроизводил.
- Результат слияния с текущим main (559488a1): не собран и не гонял.
- player.exe не запускался (запрет брифом).

Просмотрено: дифф main...t112sc6a~1 (21 файл: tools/player/CarrierView.cs, Features/ICarrierView.cs, IRecordCardFeatureHost.cs, IRecordCardLoaderHost.cs, IRecordCardSpeedHost.cs, IRecordCardStartHost.cs, RecordCardFeature.cs, RecordCardHostBridge.cs, RecordCardLoader.cs, RecordCardSpeed.cs, RecordCardStart.cs, MainWindow.Card.cs; tests/DanceLab.View.Tests/CarrierViewTests.cs, RecordCardCarrierViewTests.cs, RecordCardFeatureTests.Helpers.cs, RecordCardLoaderTests.Fakes.cs, RecordCardLoaderTests.cs, RecordCardSpeedTests.Fakes.cs, RecordCardSpeedTests.cs, RecordCardStartTests.SplitHostFakes.cs, StubCarrierView.cs), контракт (бриф t112s-c6a.md, отчёт T112s-c6a.md, solid2-d.md:12, architecture.md:255-359, explore-wpf-views.md) - 15 вызовов

---

## Дополнение (правка по ревью, тот же день)

Вердикт после правки: не блокирует. Замечание 1 закрыто. Замечания 2, 3, 4 закрыты. Замечание 5 закрыто частично: после перебазировки и правок в отчёте задачи снова есть устаревшие строки (замечание 9), и числа прогонов не сходятся с собственным объяснением (замечание 10).

Коммиты ветки: 3bec94b1 (код после перебазировки), 4077496b (правка по ревью), 24fb87cc (отчёт). База ветки 3f613b56; main сейчас e74dff19 (один docs-коммит сверх базы, пересечение файлов с веткой пустое). История линейная (git log --graph), рабочее дерево чистое, вне коммитов только commit-msg-1..4.txt.

### Что подтверждено

1. Сшивка перебазировки, да.
   - Сравнение заплат: diff <(git diff fb60aba2 3bec94b1) <(git diff c7deb43f 3f613b56) без строк index и diff --git. Расхождения только в строках контекста (строки задачи в двух видах, ICarrierView и MediaElement) и в заголовках хунков; ни одного потерянного или лишнего изменения. Значит, всё, что main получил с c7deb43f до 3f613b56 (задачи c7 и c8), в перебазированном коммите присутствует, типизация задачи цела.
   - Пять файлов построчно (git show main:<файл> против git show t112sc6a:<файл>): строк, добавленных main в этих файлах и отсутствующих в ветке, 0; строк, удалённых main и присутствующих в ветке, 0.
     | файл | ICarrierView main/ветка | MediaElement main/ветка | ShowStatus main/ветка |
     | --- | --- | --- | --- |
     | tools/player/Features/IRecordCardLoaderHost.cs | 0/2 | 2/0 | 2/2 |
     | tools/player/Features/RecordCardHostBridge.cs | 0/2 | 2/0 | 1/1 |
     | tools/player/MainWindow.Card.cs | 0/16 | 10/1 | 2/2 |
     | tests/DanceLab.View.Tests/RecordCardFeatureTests.Helpers.cs | 0/10 | 13/0 | 2/2 |
     | tests/DanceLab.View.Tests/RecordCardStartTests.SplitHostFakes.cs | 0/10 | 13/0 | 2/2 |
   - Единственное слово MediaElement в MainWindow.Card.cs это комментарий :82. От main сохранены операция ShowStatus (интерфейсы, мост, окно, заглушки) и поверхность призрака IGhostCanvasView (Ghost, ZoneGhostLeft, ZoneGhostRight в IRecordCardLoaderHost, мост RecordCardHostBridge, заглушки со StubGhostCanvas). От задачи сохранены типы ICarrierView во всех пяти файлах, три ленивые обёртки MainWindow.Card.cs:86, :88, :90, десять явных реализаций :91-100.
   - Без задвоений: git diff --name-status main...t112sc6a даёт 7 добавленных и 16 изменённых файлов, по одному вхождению на путь. Тестовая сборка от 16:45 (не старше ни одного .cs в tools/player и tests/DanceLab.View.Tests) загружается и идёт, значит классы фикстуры не задвоены.

2. Блокирующее замечание закрыто, да (по чтению и по идущему тесту). tests/DanceLab.View.Tests/StubCarrierView.cs:38 `public void Open(Uri source) => Note("Open " + source.OriginalString);` tests/DanceLab.View.Tests/RecordCardLoaderTests.cs:186 `var musicPath = Path.Combine(Path.GetTempPath(), "record-card-split-music-mLO5.wav");` и :197 `Assert.Contains("Open " + musicPath, state.Item4);` OriginalString у Uri, собранного из строки, равен этой строке. Тот же вид пути и то же выражение проверяет идущий без окна тест LoadRecord_Music_SequenceCloseOpenPlay_OnCarrier (RecordCardLoaderCarrierOpsTests.cs:104-109), он зелёный. Сам RecordCardLoaderTests не гонялся (среда).

3. Новый класс, да. tests/DanceLab.View.Tests/RecordCardLoaderCarrierOpsTests.cs, метод :104 `Assert.Equal(new[] { "Close", "Open " + musicPath, "Play" }, host.MediaValue.Calls);` и метод :116 `Assert.Equal(new[] { "Stop", "Close" }, host.Media2Value.Calls);` Равенство массивов строгое (состав и порядок): без вызова Close, Open или Play тест падает. Элементов WPF в классе нет (SecondSceneCanvases отдаёт пустой список, призраки через StubGhostCanvas, статус через ShowStatus). Оговорка: пара Stop, Close на втором носителе выполняется заглушкой OpsMedia самого теста (:85-91), реальный сброс второго носителя остаётся в фиче Media (c6d); тест доказывает, что загрузчик зовёт сброс ровно один раз и сам второго носителя не трогает.
   Мой прогон: dotnet test tests/DanceLab.View.Tests/DanceLab.View.Tests.csproj --no-build --filter "FullyQualifiedName~RecordCardCarrierViewTests|FullyQualifiedName~RecordCardLoaderCarrierOpsTests" --logger "console;verbosity=detailed" --nologo -> «Всего тестов: 15, Пройдено: 15», поимённо 13 RecordCardCarrierViewTests и 2 RecordCardLoaderCarrierOpsTests.

4. Правки по замечаниям первого круга.
   - Замечание 2 снято: tools/player/Features/RecordCardFeature.cs:5-7 теперь один перечень: «IRecordCardFeatureHost, IRecordCardSpeedHost, IRecordCardStartHost (объединение IRecordCardHost, T112a4-b, без приведений T112a4-b2; носители фича получает видами ICarrierView, T112s-c6a)». IRecordCardLoaderHost из перечня убран правильно: фича этот параметр больше не принимает.
   - Замечание 4: tests/DanceLab.View.Tests/CarrierViewTests.cs стал 9 фактов (:25, :37, :51, :64, :81, :101, :116, :132, :148): чтение и запись в обе стороны для Speed, IsMuted, Position; Duration сравнивается с прямым чтением NaturalDuration.TimeSpan по типу и сообщению исключения; Play, Pause, Stop, Close проверены по Clock и Position носителя. Помечены «не подтверждены до перезагрузки машины» (:2-6).
   - Замечание 3: потребительские тесты Open, Play, Close и сброса без окна появились в новом классе; Pause и Speed по-прежнему в RecordCardCarrierViewTests.cs:150 и :175.
   - Замечание 6: заголовок StubCarrierView.cs:1-5 теперь говорит правду (все девять членов, потребители зовут шесть).
   - Вынос фикстуры корректен: tests/DanceLab.View.Tests/RecordCardLoaderTests.Fixture.cs (25 строк, internal static class RecordCardLoaderFixture, константа CanonicalJson слово в слово та же), оба использования переведены (RecordCardLoaderTests.cs:50, :135), на прежнем месте указатель (:121-122). node tools/code_size/code_size.ts 200 -> «files: 1906; over 200 code lines: 0; 151-200: 252».

### Замечания после правки

9. Не блокирующее. Отчёт задачи объявляет «устарёвшие строки исправлены», но часть ссылок снова не совпадает с файлами (сдвиг от перебазировки и правок). По grep -n в копии:
   - IRecordCardLoaderHost.cs:36-37 -> фактически :39-40; IRecordCardFeatureHost.cs:23-25 -> :27-29; RecordCardFeature.cs:78-81, :118-120, :192-194 -> :77-80, :115-117, :188-190; MainWindow.Card.cs:82-97 -> обёртки :86, :88, :90, явные реализации :91-100.
   - StubCarrierView.cs:37 -> :38; RecordCardLoaderTests.cs:179-180 -> :197-198; :165-180 -> :184-199; :62-97 -> тест :43, утверждения :70-72.
   - RecordCardFeatureTests.Helpers.cs:116-125 -> :120-129; :182 -> :186; RecordCardStartTests.SplitHostFakes.cs:103-112 -> :107-116.
   - RecordCardLoaderCarrierOpsTests.cs: OpsHost :20-59 -> :25-68; OpsMedia :77-92 -> :70-92; тесты :99-107 -> :101-111 и :110-122 -> :113-123.
   - CarrierViewTests.cs: все восемь диапазонов сдвинуты, например Play «:115-126» -> :99-108, Close «:165-176» -> :140-155; в файле всего 161 строка, диапазон :165-176 за его пределами.
   Совпавшие ссылки: IRecordCardSpeedHost.cs:17-18, IRecordCardStartHost.cs:19,22,24, RecordCardHostBridge.cs:51-52, RecordCardLoader.cs:49, :136-137, :152-153, RecordCardSpeed.cs:69-70, :106, :109, RecordCardStart.cs:87-89, RecordCardCarrierViewTests.cs:150, :163, :175, :95-145, RecordCardLoaderTests.Fakes.cs:40-41, RecordCardSpeedTests.cs:62, RecordCardSpeedTests.Fakes.cs:118, RecordCardFeatureTests.Helpers.cs:60.

10. Не блокирующее, вопрос исполнителю. Числа прогонов в отчёте не сходятся с его же объяснением. Отчёт: до перебазировки 66 не пройдено / 51 пройдено / 117; после 68 / 52 / 120; прирост объяснён как тесты от main (падает по среде) и 2 новых зелёных. Из объяснения следует 67 / 53 / 120 (или 122 всего, если от main пришло три теста), в отчёте на один отказ больше и на один прошедший меньше. Какой тест перестал проходить (или исчез) и по какой причине, из отчёта не видно; утверждение «отказов по логике нет» этим не доказано. Пять классов с элементами WPF я не гонял. Нужно: список имён отказавших тестов до и после, с причиной каждого.

11. Не блокирующее. Отчёт (раздел «Сделано») приписывает RecordCardCarrierViewTests.cs «15 безоконных тестов»; в файле 13 фактов (grep -c "\[Fact\]"), 15 это сумма двух безоконных классов (13 + 2).

12. Заметка. tests/DanceLab.View.Tests/RecordCardLoaderTests.Fixture.cs:2-3 называет причиной перелимита «перевод носителей на ICarrierView»; по счётчику первого круга после этого перевода перелимита не было (over 200: 0), 203 строки появились после перебазировки вместе с тестом c7. В самом отчёте причина указана верно.

13. Заметка. tests/DanceLab.View.Tests/RecordCardLoaderCarrierOpsTests.cs:7 «отдаёт пустой список,LoadReference до холстов», пропущен пробел после запятой.

### Не подтверждено (после правки)

- Сборка 0 ошибок и 0 предупреждений после перебазировки и правок: не собирал.
- CarrierViewTests (9 фактов): не гонялись (MediaElement). Ожидания по Clock (Play ставит, Stop сохраняет и отматывает Position в 0, Close снимает) это чтение поведения WPF по справочнику, проверится после перезагрузки машины.
- RecordCardLoaderTests, RecordCardLoaderSecondSceneTests, RecordCardSpeedTests, RecordCardFeatureTests, RecordCardStartTests: не гонялись; числа отчёта 68 / 52 / 120 не воспроизводил (см. замечание 10).
- Совпадение множеств отказавших тестов с базовой линией: не подтверждено.
- Результат слияния с текущим main (e74dff19): не собран и не гонял; пересечение файлов пустое.
- player.exe не запускался (запрет).

Просмотрено (дополнение): коммит 4077496b целиком (CarrierViewTests.cs, RecordCardLoaderCarrierOpsTests.cs, RecordCardLoaderTests.Fixture.cs, RecordCardLoaderTests.cs, StubCarrierView.cs, RecordCardFeature.cs), сшивка пяти файлов против main, отчёт задачи T112s-c6a.md, безоконный прогон двух классов - 7 вызовов
