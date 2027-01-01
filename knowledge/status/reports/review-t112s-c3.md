# Ревью T112s-c3 (первый контур)

Копия: C:/work/dancelab-wt/t112sc3, ветка t112sc3. Коммиты main..t112sc3: 27ee9a87 (код и заглушки, 17 файлов), 46ac780f (новый тест), e7ef779d (отчёт задачи).

## Вердикт

Не блокирует. Блокирующих замечаний нет. Операция и место её вызова соответствуют контракту, удалённые члены нигде не используются, поведение продукта по чтению кода не изменилось. Замечаний 11, все неблокирующие; из них два стоит закрыть до слияния, как только среду можно будет гонять: проверка источника в тесте (2) и заглушки без воспроизведения эффектов (6).

Оговорка по брифу ревью: строка «Контракт» называет файл C:/work/dancelab/.pm/briefs/t112s-c3.md, строка «Запреты» запрещает файлы .pm. Я прочитал только названный файл (разделы «Решение ведущего (дизайн)» и «Требования»), остальные файлы .pm не открывал.

## Замечания

1. Не блокирующее. Отчёт говорит «состав и порядок сохранены» (C:/work/dancelab-wt/t112sc3/knowledge/status/reports/T112s-c3.md:8), но две строки вида сдвинулись относительно операции. В main tools/player/Features/RecordCardLoader.cs:52-53 `currentVideoFile2 = null;` и `secondViewCorrections = 0;` стояли между `media2Ok = false;` (:51) и `media2.Stop();` (:54). В ветке они на RecordCardLoader.cs:51-52, после всей операции (tools/player/Features/MediaFeature.cs:80-91). Чтений этих полей между старыми строками нет, поэтому по чтению кода поведение то же. Но требование 1 велело описать оставленные эффекты, а сдвиг в отчёте не назван.

2. Не блокирующее, стоит поправить. Тест не может упасть от снятия источника. tests/DanceLab.View.Tests/MediaFeatureTests.Reset.cs:36 задаёт только `host.Media2Value.Clock = ...`; Source в предсостоянии не задан. Тогда `Assert.Null(host.Media2Value.Source);` (:41) выполнено и без строки MediaFeature.cs:84 `host.Media2.Source = null;`: у свежего MediaElement свойство и так пустое (по чтению; прогоном не проверялось). Комментарий :4-5 «источник снимается отдельно» это скрывает. Поправка: задать Source в предсостоянии (:35-36) и убедиться прогоном, что без MediaFeature.cs:84 тест красный.

3. Не блокирующее. «Тест умеет падать» не подтверждено ни для одного эффекта: мутационная проверка не делалась (T112s-c3.md:43-44, «не прогнаны: сбой среды»). Бриф это допускает. По чтению: девять полевых эффектов ловятся, каждое поле заложено ненулевым (Reset.cs:27-35) и проверено (:42-50). Stop и Close по отдельности неразличимы: обе видны только через `Assert.Null(host.Media2Value.Clock);` (:40). Исполнитель это указал сам (T112s-c3.md:57-59).

4. Не блокирующее, стоит поправить. Мёртвый член поверхности. После удаления линзы `RemoveSpeedSound()` из RecordCardHostBridge член IMediaActions.RemoveSpeedSound (tools/player/Features/MediaActions.cs:29, отсчёт от строки 34 диффа, отдельно не печатал) остался без вызовов через поверхность. Команда `grep -rnE '\.RemoveSpeedSound\(' tools/player --include=*.cs` выводит три строки: Features\MediaFeature.cs:64 (явная реализация), Features\MediaFeature.cs:180 (internal, вызов `speed.RemoveSpeedSound()`), MainWindow.Media.cs:36 (обёртка окна на internal-метод). Пять заглушек IMediaActions в тестах реализуют его зря.

5. Не блокирующее. Заглушка SplitMedia копирует список эффектов операции: tests/DanceLab.View.Tests/RecordCardLoaderTests.Fakes.cs:34-51 повторяет MediaFeature.cs:80-91 (Media2OkValue, Stop, Close, Source, MediaOkValue, VideoOkValue, PendingRestoreValue, PendingResumeValue, MusicEndedValue, CurrentMusicFileValue, MediaGenerationValue++). Это параллельная копия знания: тесты загрузчика проверяют состояние, которое пишет сама заглушка. Требование 3 («ожидания не меняются») так исполнено, но при правке операции копия за ней не пойдёт. Для следующей задачи: собрать в тестах загрузчика настоящую MediaFeature на заглушке окна или проверять только сам вызов.

6. Не блокирующее, не подтверждено. Эффекты на состояние окна воспроизводит только SplitMedia, и то при подключённом окне. Вторая точка создания заглушки без окна: tests/DanceLab.View.Tests/RecordCardLoaderSecondSceneTests.cs:112 `() => new SplitMedia(), () => new SplitViews(), seq => null);`. SplitMedia.ResetForNewRecord при пустом Host выходит до эффектов (RecordCardLoaderTests.Fakes.cs:38 `if (Host == null) { return; }`), проводка `Media.Host = Host;` есть только в tests/DanceLab.View.Tests/RecordCardLoaderTests.cs:30. Остальные заглушки IMediaActions эффектов не воспроизводят вовсе (RecordCardFeatureTests.Stubs.cs:121-125, RecordCardSpeedTests.Fakes.cs:104, AttemptActionsStubs.cs:31, ViewsFeatureTests.Helpers.cs:211). Проверяют ли тесты этих классов флаги носителей или поколение после загрузки, я не смотрел (лимит вызовов). В отчёте задачи эта точка не упомянута.

7. Не блокирующее. Базовая линия несопоставима. T112s-c3.md:36: «после правок 26 из 34 упало; на базовом коде (git stash) 32 из 33 упало». Новый тест объясняет 33 против 34, но не 26 против 32 упавших (прошло 8 против 1). Значит средовой сбой нестабилен от прогона к прогону; «единая причина» мной не проверена (логов нет, гонять запрещено).

8. Не блокирующее. Список оставшихся писателей в отчёте (T112s-c3.md:49-56) неполный и с номерами строк из main. Нет CarrierEvents.cs (восемь мест) и RecordCardLoader.cs:179 (currentMusicFile). videoOk в ветке на RecordCardLoader.cs:133 и :141 (в отчёте :144 и :152), IGameChecks на MainWindow.Media.cs:94-95 (в отчёте :91-92). Полный список в ответе 6: 22 места в 8 файлах против 13 мест у исполнителя.

9. Заметка. tools/player/Features/MediaActions.cs:37-43: два последних члена интерфейса (MusicFromCatalog, ResetForNewRecord) стоят с отступом 4 пробела, остальные члены (:13-36) с отступом 8. Команда `grep -nE '^    [^ ]' tools/player/Features/MediaActions.cs` выдаёт 8-12 (шапка) и 37, 38, 40-43.

10. Заметка. MediaFeature.cs:81, комментарий «источник выбирает ApplySecondViewSource ниже»: в MediaFeature ниже его нет, «ниже» относилось к телу загрузчика.

11. Заметка. Отчёт задачи: счёт заглушек расходится (T112s-c3.md:25 «в пяти тестовых файлах», :64 «4 заглушки IMediaActions и 2 заглушки IRecordCardLoaderHost»); плейсхолдеры `<test-commit>` и `<report-commit>` (:70-71) не заполнены, фактически 46ac780f и e7ef779d.

## Ответы на вопросы

1. Подтверждено, с одной оговоркой (замечание 1). Сравнил тело целиком: main RecordCardLoader.cs:49-70 и ветка :49-59. Двенадцать эффектов main:50-63 (RemoveSpeedSound, media2Ok, media2.Stop, Close, Source, mediaOk, videoOk, pendingRestore, pendingResume, musicEnded, currentMusicFile, mediaGeneration++) стоят в MediaFeature.cs:80-91 теми же строками в том же порядке, отличия только в префиксе `host.`. Загрузчик зовёт `Media.ResetForNewRecord();` на RecordCardLoader.cs:50, сразу после `media.Close();` (:49), там, где стояла первая строка диапазона. Порядок относительно Attempt.ResetAttemptState (ветка :54, main :65), Attempt.ResetForNewRecord (ветка :59, main :70) и показа карточки не изменился.

2. Подтверждено. Удалены: сеттеры IRecordCardLoaderHost MusicEnded, MediaGeneration, MediaOk, Media2Ok (теперь только чтение, tools/player/Features/IRecordCardLoaderHost.cs:33-34, :45, :47), члены PendingRestore и PendingResume (там же), линзы RecordCardHostBridge musicEnded, mediaOk, media2Ok, pendingRestore, pendingResume и RemoveSpeedSound(), их явные реализации в MainWindow.Card.cs и в двух заглушках окна. Обоснование: после переноса ни один оставшийся писатель не идёт через эти поверхности (ответ 6: остальные пишут через IViewsHost, ICarrierEventsHost, IRestartOwner, IRecordCardFeatureHost, IGameChecks). Отражение и строки: поиск по tools/player и tests/DanceLab.View.Tests (имена в кавычках, nameof, `Path=` в XAML, typeof шести типов) дал только строки журнала тестов: `Assert.Contains("RemoveSpeedSound", ...)` на tests/DanceLab.View.Tests/RecordCardLoaderTests.cs:87 и RecordCardFeatureTests.Start.cs:51 и сами заглушки. Обе проверки через Contains, лишняя запись «ResetForNewRecord» в журнале их не ломает. Привязок в XAML к именам нет. Сеттер IRecordCardFeatureHost.MediaGeneration остался, у него есть писатель (RecordCardFeature.cs:194).

3. Подтверждено частично. secondViewCorrections: поле окна tools/player/MainWindow.cs:105 `internal int secondViewCorrections;` (комментарий: счётчик исправлений позиции media2, диагностика), объявлено на IViewsHost.cs:57 и IRecordCardLoaderHost.cs:25; кроме сброса загрузчика пишут только SecondViewController.cs:131 `secondViewCorrections++;` и :204 `secondViewCorrections = 0;`. Это ракурсы. currentVideoFile2: живёт в держателе состояния носителей tools/player/Features/CarrierState.cs:72 `public string? CurrentVideoFile2 { get; set; }` (открытый файл второй камеры), читается обработчиками носителей для журнала (ICarrierEventsHost.cs:30, CarrierEvents.cs:164), но пишут его тоже только SecondViewController.cs:196, :233, :245, :273 и сброс загрузчика. По писателю это ракурсы, по хранению и смыслу (открытый файл media2) поле пограничное. Оставлять на месте правильно, контракт велит не переносить вслепую. Для следующей задачи: назначить владельца явно; сейчас загрузчик остаётся вторым писателем двух полей ракурсов (RecordCardLoader.cs:51-52).

4. По коду корректен, со слабостями из замечаний 2 и 3. Сигнатура помощника совпадает: tests/DanceLab.View.Tests/MediaFeatureTests.VideoLayout.cs:52 `Run(Action<MediaFeature, StubMediaView, StubMediaHost, StubMediaAttempt> body, ...)`; заглушка передаёт SpeedSoundFile в поле (MediaFeatureTests.Helpers.cs:131) и создаёт настоящий MediaElement (Helpers.cs:86), поэтому в этой среде тест не гоняется. RemoveSpeedSound снимает файл только при непустом состоянии (tools/player/Features/SpeedSoundController.cs:130-136), тест закладывает `speed.wav` (Reset.cs:35), проверка :50 ловит снятие эффекта. Заглушки: изменены 9 существующих тестовых файлов, 8 классов-заглушек (в брифе шесть): 5 реализаций IMediaActions (AttemptActionsStubs.cs:31, RecordCardFeatureTests.Stubs.cs:121-125, RecordCardLoaderTests.Fakes.cs:34-51, RecordCardSpeedTests.Fakes.cs:104, ViewsFeatureTests.Helpers.cs:211), 2 реализации IRecordCardLoaderHost (RecordCardFeatureTests.Helpers.cs, RecordCardStartTests.SplitHostFakes.cs), 1 реализация IMediaHost (MediaFeatureTests.Helpers.cs). Строки Assert в диффе не тронуты; инициализаторы в RecordCardFeatureTests.Helpers.cs лишь повторяют значения по умолчанию. Две проверки журнала идут через Contains и по чтению остаются зелёными.

5. Не подтверждено. Тесты не гонял. По отчёту цифры 26 из 34 против 32 из 33 (замечание 7): разница 33 против 34 объясняется новым тестом, разница числа упавших не объясняется.

6. Таблица оставшихся писателей вне MediaFeature (нумерация ветки t112sc3):

| Поле | Файл:строка | Кто пишет |
|---|---|---|
| media2Ok | tools/player/Features/SecondViewController.cs:197, 234, 246, 272 | SecondViewController, ракурсы (через IViewsHost) |
| media2Ok | tools/player/Features/CarrierEvents.cs:158, 177 | CarrierEvents, обработчики носителей |
| mediaOk | tools/player/Features/CarrierEvents.cs:40 | CarrierEvents |
| mediaOk | tools/player/MainWindow.Media.cs:94 | IGameChecks.SetMediaOk, проходной сеттер для прогонных водителей (вызовы: Regression/MusicShortWavRegression.cs:76, Shots/TourRunner.cs:176) |
| videoOk | tools/player/Features/RecordCardLoader.cs:133, 141 | RecordCardLoader.ChooseMedia |
| pendingRestore | tools/player/Features/ViewsFeature.cs:224 | ViewsFeature |
| pendingRestore | tools/player/Features/CarrierEvents.cs:62, 143 | CarrierEvents |
| pendingResume | tools/player/Features/ViewsFeature.cs:225 | ViewsFeature |
| pendingResume | tools/player/Features/CarrierEvents.cs:65, 144 | CarrierEvents |
| musicEnded | tools/player/Attempt/AttemptRestart.cs:250 | AttemptRestart (owner.MusicEnded, IRestartOwner) |
| musicEnded | tools/player/Features/CarrierEvents.cs:197 | CarrierEvents |
| musicEnded | tools/player/MainWindow.Media.cs:95 | IGameChecks.SetMusicEnded, драйвер (вызов: Regression/MusicShortWavRegression.cs:75) |
| currentMusicFile | tools/player/Features/RecordCardLoader.cs:179 | RecordCardLoader.ChooseMedia |
| mediaGeneration | tools/player/Features/RecordCardFeature.cs:194 | RecordCardFeature (через сеттер IRecordCardFeatureHost.MediaGeneration) |
| mediaGeneration | tools/player/Attempt/RestartMedia.cs:97 | RestartMedia (owner.MediaGeneration++) |

Итого 22 места в 8 файлах; у исполнителя 13 мест в 7 файлах. Добавлены против его списка: CarrierEvents.cs (8 мест по 5 полям) и RecordCardLoader.cs:179. CarrierEvents создаёт окно, а не MediaFeature (tools/player/Startup/WindowChromeSetup.cs:83-85, tools/player/MainWindow.cs:308), у неё своя поверхность ICarrierEventsHost с сеттерами (tools/player/CarrierWindowHost.cs:32, :34, :40, :41, :53); по правилу 10 обработчики носителей входят в группу MediaFeature, но классом она их не владеет. Как искал: `grep -rnE --include=*.cs '(media2Ok|mediaOk|videoOk|pendingRestore|pendingResume|musicEnded|currentMusicFile|mediaGeneration|Media2Ok|MediaOk|VideoOk|PendingRestore|PendingResume|MusicEnded|CurrentMusicFile|MediaGeneration)[A-Za-z0-9_]*\s*(=[^=>]|\+\+|--|\+=|-=)' tools/player` с отбрасыванием проходных `set =>`; отдельно искал префиксные `++`, `--`, Interlocked по тем же именам: пусто. Тёзка исключён: tools/player/DuoLayoutView.cs:40 `private readonly Func<bool> videoOk;`, другое поле.

7. Подтверждено. `node tools/code_size/code_size.ts 200` в копии: «files: 1884; over 200 code lines: 0; 151-200: 249; total code lines: 156073». Побочных правок нет: все 19 файлов диффа относятся к задаче, единственная случайная правка это отступ из замечания 9. История: три коммита, новые файлы (tests/DanceLab.View.Tests/MediaFeatureTests.Reset.cs, отчёт задачи) закоммичены; `git status --short` в копии показывает только commit-msg-1.txt, commit-msg-2.txt, commit-msg-test.txt, бриф задачи велит их не добавлять. Комментарии правдивы, кроме замечаний 10 и 11 и комментария теста из замечания 2.

## Не подтверждено

- Сборка 0 ошибок и 0 предупреждений, прогоны тестов: не гонял (роль запрещает сборки и прогоны, среда сбойная).
- Мутационная проверка теста и то, что тест зелёный в здоровой среде; в частности, сбрасывают ли Stop и Close часы у MediaElement без окна.
- Единая причина падений базовой линии (замечание 7).
- Есть ли проверки состояния носителей после загрузки в RecordCardLoaderSecondSceneTests, RecordCardFeatureTests, RecordCardSpeedTests и RecordCardStartTests (замечание 6).
- Строка 1 таблицы находок solid2-s.md: в копии файла нет, в MAIN открыл только шапку до :10; содержание находки брал из брифа задачи (:16).
- Номер строки члена IMediaActions.RemoveSpeedSound (замечание 4) выведен отсчётом, не печатью файла.

## Дополнение после правок

Проверено по копии на db3207c1: на ветке пять коммитов (27ee9a87, 46ac780f, e7ef779d, 3e4c063c, db3207c1). Правка 3e4c063c затронула MediaActions.cs, MediaFeature.cs, MediaFeatureTests.Reset.cs, пять заглушек и отчёт задачи; `git status --short` показывает только commit-msg-*.txt (пять файлов, бриф задачи велит их не добавлять). Ссылки первого круга на MediaFeature.cs и Reset.cs даны по e7ef779d; после правки строки MediaFeature.cs сдвинулись на две вверх: операция на :76-90, эффекты на :78-89, `host.Media2.Source = null;` на :82. Итог по ветке: блокирующих нет; из 11 замечаний первого круга снято 5 (1, 4, 7, 8, 10), частично 2 (2 и 9), перенесено 3 (3, 5, 6), по 11 остался остаток в замечании 15; новых замечаний 4 (12-15).

### Снято

- 1 (сдвиг строк вида): описан, T112s-c3.md:73-77, формулировка совпадает с моей.
- 2, половина про источник: Source задан в предсостоянии, tests/DanceLab.View.Tests/MediaFeatureTests.Reset.cs:35 `host.Media2Value.Source = new Uri("file:///second.mp4");`, проверка :39 `Assert.Null(host.Media2Value.Source);` больше не пустая. Может ли она упасть без MediaFeature.cs:82, не подтверждено: Close (:81) стоит строкой раньше и, если он сам снимает источник, мутация не заметна; прогоном не проверялось.
- 4 (мёртвый член): снят полностью. В tools/player нет ни члена IMediaActions.RemoveSpeedSound, ни явной реализации; из пяти заглушек удалён (AttemptActionsStubs.cs, RecordCardFeatureTests.Stubs.cs, RecordCardLoaderTests.Fakes.cs, RecordCardSpeedTests.Fakes.cs, ViewsFeatureTests.Helpers.cs). Команда `grep -rnE 'RemoveSpeedSound' tools/player tests/DanceLab.View.Tests --include=*.cs`: вызовов через поверхность нет. Внутренний метод жив: Features\MediaFeature.cs:78 (вызов в операции сброса), :178 (объявление `internal void RemoveSpeedSound() => speed.RemoveSpeedSound();`), Features\SpeedSoundController.cs:76 и :116 (вызовы), :128 (объявление), MainWindow.Capture.cs:212 через MainWindow.Media.cs:36 (обёртка окна); в тестах его зовут MediaFeatureTests.SpeedSound.cs:92 и SpeedSoundControllerTests.cs:97.
- 7 (базовая линия): объяснение дано, T112s-c3.md:36-40 (исчерпание ресурсов идёт внутри процесса, срыв RegisterClassEx приходится на разный тест). Правдоподобно и совпадает с моей оценкой нестабильности; логов нет, принимаю как объяснение, не как доказательство.
- 8 (список писателей): таблица T112s-c3.md:48-64 совпадает с моей по всем 15 строкам (22 места в 8 файлах), отдельно названы два поля ракурсов (RecordCardLoader.cs:51-52).
- 10 (комментарий «ниже»): исправлен, MediaFeature.cs:79 «источник выбирает ApplySecondViewSource при загрузке новой записи (T109zb)».
- 11, в основном: счёт заглушек и плейсхолдеры хешей исправлены (T112s-c3.md:95-97, :109-110).

### Не снято

- 2, ядро: правка ослабила тест, смотри замечание 12.
- 3 (мутационная проверка): не делалась, среда; в отчёте отмечено (T112s-c3.md:84-85).
- 5 (копия эффектов в SplitMedia): оставлена на следующий заход (T112s-c3.md:98-100).
- 6 (вторая точка `new SplitMedia()` без окна, RecordCardLoaderSecondSceneTests.cs:112): оставлена на следующий заход; риск латентно красного теста в здоровой среде не закрыт.
- 9, остаток: tools/player/Features/MediaActions.cs:34 `/// <summary>Музыка из строки каталога игры (catalog, раздел 1).</summary>` всё ещё с отступом 4 пробела, её объявление на :35 уже с 8. Команда `grep -nE '^    [^ ]' tools/player/Features/MediaActions.cs` выдаёт 8-12 и 34.

### Новые замечания

12. Не блокирующее, стоит поправить. Проверка Stop и Close удалена без замены. Были предсостояние `host.Media2Value.Clock = ...` (Reset.cs:36 по e7ef779d) и `Assert.Null(host.Media2Value.Clock);` (:40); в 3e4c063c обе строки сняты, новое наблюдение Stop и Close не добавлено. По чтению: если убрать из операции MediaFeature.cs:80-81 `host.Media2.Stop(); host.Media2.Close();`, тест остаётся зелёным. Имя `ResetForNewRecord_ClearsCarrierState_StopsAndClosesSecondCarrier` (Reset.cs:20) обещает то, чего тест не проверяет. Требование 3 контракта («Stop и Close вызваны») после правки не покрыто даже совместно, а первая версия покрывала хотя бы совместно. Причина правки (Source и Clock взаимоисключаются) возврату не мешает: нужны два тела или два теста, одно с Clock (проверка часов после операции), другое с Source. Наблюдение каждого из Stop и Close по отдельности останется недоступным, пока IMediaHost.Media2 отдаёт конкретный MediaElement.

13. Не блокирующее. Отчёт искажает суть правки теста: T112s-c3.md:79-81 «Stop и Close наблюдаются только совместно через сброс Clock, строка проверки Clock и комментарий переписаны честно». Фактически строка проверки удалена (дифф: `-                Assert.Null(host.Media2Value.Clock);`), Stop и Close не наблюдаются никак. Строка :105 «сброс Clock у Stop/Close без окна не подтверждено» ссылается на несуществующую проверку.

14. Не блокирующее. Отчёт не фиксирует сборку после правки 3e4c063c: «Сборка: 0 ошибок, 0 предупреждений» стоит в разделе «Прогоны (основная задача)» (T112s-c3.md:25), в разделе «Правка по ревью» о сборке нет слова, хотя правка снимала член интерфейса и пять реализаций. По чтению состав согласован (семь реализаций IMediaActions сверены поиском первого круга, во всех пяти заглушках член снят), но сборку после правки ничто не подтверждает; я не собирал (запрещено ролью).

15. Заметка. Мелочи отчёта: диапазон операции назван «MediaFeature.cs:78-91» (T112s-c3.md:75), фактически эффекты на :78-89; список коммитов (:107-111) без db3207c1, а фраза «отдельного docs-коммита не потребовалось» (:111) устарела, db3207c1 существует.

### Не подтверждено после правок

- Сборка после 3e4c063c и зелёность теста операции в здоровой среде.
- Утверждение отчёта, что Source и Clock взаимоисключаются (T112s-c3.md:79-80): не проверял ни прогоном, ни по исходникам WPF.
- Ловит ли проверка :39 снятие строки MediaFeature.cs:82 (зависит от того, снимает ли Close источник).

### Вторая часть (правка 5f01ae7e)

Проверено по копии на 5f01ae7e: на ветке шесть коммитов; правка затронула три файла (tests/DanceLab.View.Tests/MediaFeatureTests.Reset.cs, tools/player/Features/MediaActions.cs, отчёт задачи), побочных правок нет; `git status --short` показывает только commit-msg-*.txt. Тест не гонял. Строки отчёта задачи ниже даны по 5f01ae7e. Итог: блокирующих нет; из 15 замечаний закрыто по коду и тексту 12 (1, 2, 4, 7, 8, 9, 10, 11, 12, 13, 14, 15), из них 2 и 12 закрыты по построению, прогоном не подтверждены; перенесено 3 (3, 5, 6); новых замечаний нет.

Снято:
- 12 (ослабление теста): тест разбит на два тела с честными именами. Тело ResetForNewRecord_WithClockOnSecondCarrier_ResetsItByStopAndClose (tests/DanceLab.View.Tests/MediaFeatureTests.Reset.cs:18-33) закладывает часы :27 `host.Media2Value.Clock = (MediaClock)new MediaTimeline(new Uri("file:///second.mp4")).CreateClock(false);` и проверяет :31 `Assert.Null(host.Media2Value.Clock);`. Тело ResetForNewRecord_ClearsCarrierState_AndRemovesSecondCarrierSource (:35 и далее) прежнее: источник заложен (:52), проверен (:56), все поля и звук скорости заложены и проверены. Старое имя с StopsAndCloses снято. По построению тело с Clock падает без MediaFeature.cs:80-81, если строка :82 `host.Media2.Source = null;` на элементе с Clock сама часы не сбрасывает (исключение или бездействие дают красный); если сбрасывает, мутация не заметна. Прогоном не подтверждено.
- 2 (источник): закрыто по построению, Source заложен в теле с источником; ловит ли проверка :56 снятие строки MediaFeature.cs:82, зависит от того, снимает ли Close источник сам, не подтверждено.
- 9, остаток: tools/player/Features/MediaActions.cs:34 выровнен до 8 пробелов. Команда `grep -nE '^    [^ ]' tools/player/Features/MediaActions.cs` выдаёт только 8-12 (шапка), строк с отступом 8 стало 20.
- 13: неверная формулировка «строка проверки Clock переписана» убрана; в отчёте сказано «в 3e4c063c строка проверки Clock была удалена (не «переписана»)» (T112s-c3.md:105-107).
- 14: сборки записаны (T112s-c3.md:25-27): «после 3e4c063c — exit 0, Предупреждений: 0, Ошибок: 0; после правки по дополнению ревью — exit 0, Предупреждений: 0, Ошибок: 0». Сам сборку не гонял (запрещено ролью), запись принята на слово.
- 15: диапазон исправлен на MediaFeature.cs:78-89 (T112s-c3.md:12, :78); db3207c1 внесён в список коммитов (:127), фраза «отдельного docs-коммита не потребовалось» убрана (:126).

Не снято:
- 3 (мутационная проверка тел): не делалась, среда; в отчёте отмечено (T112s-c3.md:29-33).
- 5 (копия эффектов в SplitMedia) и 6 (вторая точка `new SplitMedia()` без окна, RecordCardLoaderSecondSceneTests.cs:112): оставлены на следующий заход, как и раньше.

Заметки без номера:
- T112s-c3.md:106-107 говорит, что ссылка «сброс Clock у Stop/Close без окна не подтверждено» «снова указывает на существующую проверку»; фактически эта строка из раздела «Не подтверждено» убрана (:117-120 теперь о зелёности тел и теле с Source).
- В списке коммитов отчёта (:122-127) нет самого 5f01ae7e: отчёт коммитится вместе с описываемой правкой, так что последний хеш всегда отстаёт на один коммит.

Не подтверждено после второй правки: обе сборки из отчёта; зелёность обоих тел в здоровой среде; взаимоисключение Clock и Source у MediaElement; ловит ли тело с Clock снятие MediaFeature.cs:80-81 (зависит от поведения `Source = null` на элементе с Clock); ловит ли тело с Source снятие MediaFeature.cs:82 (зависит от Close).

Просмотрено: .pm/briefs/audit/review-t112s-c3.md, .pm/briefs/t112s-c3.md, дифф main...t112sc3 по tools/player и tests, дифф db3207c1~2..db3207c1, дифф 5f01ae7e~1..5f01ae7e, tools/player/Features/MediaFeature.cs, RecordCardLoader.cs (main :44-72 и ветка :44-60), IRecordCardLoaderHost.cs, MediaHost.cs, RecordCardHostBridge.cs, MainWindow.Card.cs, MainWindow.Media.cs, MediaActions.cs (дифф), tests/DanceLab.View.Tests/MediaFeatureTests.Reset.cs, RecordCardLoaderTests.Fakes.cs :34-51, отчёт T112s-c3.md (три редакции), solid2-s.md :1-10, specs/player/architecture.md:262-268; вызовов: 26, из них 3 испорчены (вывод 36 КБ не читается, файла solid2-s.md в копии нет).
