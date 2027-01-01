# Ревью T112s-c6d (первый контур)

Вердикт: не блокирует. Копия C:/work/dancelab-wt/t112sc6d, дифф main...t112sc6d (50684fba код, 024f265d отчёт задачи). Вердикт после правки по ревью: блокирует, см. раздел «Дополнение». Вердикт после второго дополнения: не блокирует, см. раздел «Второе дополнение» в конце.

Блокирует

1. Ничего. Поведение продукта на основных путях не изменилось: все замены 1:1 (тот же элемент через обёртку, то же действие, тот же порядок), см. ответы 3 и 4.

Стоит поправить (все не блокирующие)

1. Не блокирующее. Слабые утверждения на скрытие носителя. `Assert.False(host.Media2.Visible)` проходит при любом поведении потребителя: заглушка скрыта с рождения (tests/DanceLab.View.Tests/StubCarrierView.cs:23 `public bool VisibleValue { get; set; }`), а тест не показывает её перед вызовом. Места: tests/DanceLab.View.Tests/SecondViewControllerTests.cs:143 `Assert.False(host.Media2.Visible); // и свёрнут (S1)` и :169 (хост ViewsPaneHost, tests/DanceLab.View.Tests/AngleRingTests.cs:166 `public ICarrierView Media2 => media2 ??= new StubCarrierView();`); tests/DanceLab.View.Tests/CarrierEventsTests.cs:213 `Assert.False(host.Media2Value.Visible);` (:57 `public StubCarrierView Media2Value = new StubCarrierView();`). До правки носитель был настоящий (Visibility по умолчанию Visible), утверждение умело падать. Теперь строки tools/player/Features/SecondViewController.cs:198, :250 и tools/player/Features/CarrierEvents.cs:181 не покрыты тестом, который умеет падать. Правка: `Contains("Visible False", ...Calls)` по журналу заглушки либо `Visible = true` перед вызовом. Показ (Visible = true, SecondViewControllerTests.cs:115) и чтение (тест раскладки :212) умеют падать, тест на Height (:222 `Assert.Equal(43.0, host.Media2.Height, 3);`) умеет падать.

2. Не блокирующее. Контракт Duration изменён против c6a: было бросание без TimeSpan, стало ноль (tools/player/CarrierView.cs:35 `public TimeSpan Duration => carrier.NaturalDuration.HasTimeSpan ? carrier.NaturalDuration.TimeSpan : TimeSpan.Zero;`). Сигнал-ноль сливает два состояния: «нет TimeSpan» и «TimeSpan равен нулю». Разница видна только у носителя нулевой длины: tools/player/MediaQuirks.cs:26 `duration > TimeSpan.Zero && position >= duration - ...` против прежнего :21 `duration.HasTimeSpan && ...`; tools/player/Features/AttemptHudOps.cs:105 `if (mediaOk && media.Duration != TimeSpan.Zero)` прежде при HasTimeSpan ставил длительность 0, теперь уходит в ветку эталона; tools/player/Features/MediaFeature.cs:201 `internal string Dur() => media.Duration != TimeSpan.Zero` прежде писал бы «0.00», теперь «нет». Исполнитель отступление объявил (knowledge/status/reports/T112s-c6d.md:118-120), потребителей `.Duration` вне диффа в tools/player нет (grep). Основные пути эквивалентны. Стоит либо осознанно принять, либо вернуть различие (TimeSpan? или флаг) отдельной задачей.

3. Не блокирующее. Финальное состояние двух файлов не собиралось перед коммитом: `find tools/player tests/DanceLab.View.Tests -name "*.cs" -newer tests/DanceLab.View.Tests/bin/Debug/net48/DanceLab.View.Tests.dll` отдаёт tools/player/Features/AttemptHudOps.cs и tools/player/Features/MediaFeature.cs; dll от 2027-01-01 17:09, коммит 50684fba в 17:13:22. «0 ошибок, 0 предупреждений» (T112s-c6d.md:75-76) относится к состоянию до последней правки (по виду это хвостовые комментарии у :105 и :201, но не подтверждено). Пересобрать на main.

4. Не блокирующее. Отчёт задачи: числа не сходятся. T112s-c6d.md:87 «45 тестов ушли в зелёный». По числам самого отчёта (188: 137 красных, 51 зелёный; 191: 89 и 102; 4 новых по имени, из них 3 новых и 1 переписанный вместо снятого Duration_ForwardsNaturalDuration_SameFailureAsDirectRead; 4 прежних зелёных стали красными) выходит 137 - 1 - X + 4 + 4 = 89, X = 55; проверка зелёными: 51 - 4 + 55 = 102. Строку :87 и «4 новых теста» (:92 против «3 новых» :86) поправить.

Заметки

1. Комментарии неполны или отстали: tools/player/Features/ICarrierView.cs:7-8 перечисляет Visible, Height, Source, HasAudio, но не NaturalVideoWidth/Height, ActualWidth/Height и nullable Open; то же в tests/DanceLab.View.Tests/StubCarrierView.cs:2-3 и :14-15; tools/player/Attempt/PlayEntries.cs:125 «сравнение с NaturalDuration», а :126 сравнивает `media.Duration`; T112s-c6d.md:14 «MediaQuirks.cs:20», фактически :22-26.

2. Поверхность выросла с 9 до 19 членов. Четыре чтения раскладки нужны одному потребителю (tools/player/Features/VideoFrameStep.cs:55-74); им место в отдельной узкой поверхности, а не в ICarrierView. Геттер Height в продукте не читается (единственное обращение tools/player/Features/SecondViewController.cs:102 `media2.Height = layout.PartHeight;`), он есть по формулировке брифа «чтение и запись».

3. Заглушка отдаёт раскладку константами (StubCarrierView.cs:79-82, нули): готовый путь VideoFrameStep на ней недостижим, как был недостижим на настоящем элементе. Сделать поля задаваемыми дёшево.

4. Тест обёртки Duration проверяет только неоткрытый носитель (tests/DanceLab.View.Tests/CarrierViewTests.cs:82): пересылка настоящего TimeSpan не покрыта и раньше (нужен файл медиа).

5. `Open(null)` как «снять источник» описан (ICarrierView.cs:17-18) и эквивалентен `Source = null`, но читается непривычно.

Ответы на вопросы 1-7

1. Да. tools/player/Features/ICarrierEventsHost.cs:18-19 `ICarrierView Media { get; } ICarrierView Media2 { get; }` / `ICarrierView SpeedMedia { get; }`; tools/player/Features/MediaHost.cs:54-55 `ICarrierView Media2 { get; }` / `ICarrierView SpeedMedia { get; }`; tools/player/Features/IViewsHost.cs:37-38 `ICarrierView Media { get; }` / `ICarrierView Media2 { get; }`. Окно и переходники отдают существующие обёртки: tools/player/CarrierWindowHost.cs:27-29 `window.carrierView`, `window.carrierView2`, `window.speedCarrierView`; tools/player/MainWindow.Media.cs:29, 75-76; tools/player/MainWindow.Views.cs:78-79; tools/player/MainWindow.Play.cs:80; три обёртки стали internal (tools/player/MainWindow.Card.cs:86, 88, 90). `grep -rn "new CarrierView(" tools/player` даёт ровно 3 строки (MainWindow.Card.cs:86, 88, 90): новых обёрток нет.

2. Да. Команда: `grep -rnE "MediaElement|SpeedRatio|NaturalDuration" tools/player/Features tools/player/Attempt | grep -vE ":[0-9]+:\s*(//|///)" | wc -l`, результат `0`. Полный grep даёт 22 строки, все комментарии: AttemptHudOps.cs:30, 94; ICarrierView.cs:2, 14, 26, 27, 29; CarrierEvents.cs:2, 14; ICarrierEventsHost.cs:16; MediaFeature.cs:126, 127, 200; RecordCardSpeed.cs:41; SecondViewController.cs:82, 229; SpeedSoundController.cs:92; UiModeSwitcher.cs:66; RestartMedia.cs:66; PlayEntries.cs:125. Пометок задач в остатках нет; отстал только PlayEntries.cs:125 (заметка 1).

3. Да, гарантируется компилятором (поля и члены типизированы ICarrierView) и сверкой тел. Сверено по диффу: Source = u даёт Open(u) в том же месте (MediaFeature.cs:82, 143; SpeedSoundController.cs:143, 166; SecondViewController.cs:238, 249, 276; ViewsFeature.cs:241; RestartMedia.cs:74-77: чтение Source, Close, Open, Play в прежнем порядке); SpeedRatio даёт Speed (CarrierEvents.cs:41, 159; AttemptRestart.cs:240); IsAtEnd(x.Position, x.NaturalDuration) даёт IsAtEnd(x.Position, x.Duration) (PlayEntries.cs:126, AttemptFeature.cs:467, SecondViewController.cs:144, SpeedSoundController.cs:196); Visibility даёт Visible (CarrierEvents.cs:181; SecondViewController.cs:97, 198, 241, 250). Play, Pause, Stop, Close, Position, IsMuted, HasAudio, Source-чтение (CarrierEvents.cs:44, 213; SpeedSoundController.cs:130) и Height (SecondViewController.cs:102) текста не меняли. tools/player/Features/AttemptFlowCommands.cs не менялся: :115 это строка doc-комментария (`/// pendingRestore) вне ступени Play: носитель стоит или идёт по resume; media.Play() и`), кода носителя в файле нет.

4. Да. tools/player/Features/ICarrierView.cs:34 `bool Visible { get; set; }`, :36 `double Height { get; set; }`; типов окна в файле нет (`using System;`). tools/player/CarrierView.cs:41 `public bool Visible { get => carrier.Visibility == Visibility.Visible; set => carrier.Visibility = value ? Visibility.Visible : Visibility.Collapsed; }`, :42 `public double Height { get => carrier.Height; set => carrier.Height = value; }`. Чтение SecondViewController.cs:97 `var parts = media2.Visible ? 2 : 1;` равно прежнему `media2.Visibility == Visibility.Visible ? 2 : 1`; записи ставили только Collapsed и Visible, другие значения в Features не встречаются.

5. Да. Подписки только в tools/player/Startup/WindowChromeSetup.cs:90-96 (файл вне диффа); `grep -rnE "Media(Ended|Opened|Failed) *\+=" tools/player` других строк не даёт.

6. Да. В диффе 33 файла продукта и 25 файлов тестов; контролы второго вида (views, duoViews, ghostPanel, duoCenter, secondViewPanel, secondViewLabel, secondGhost) правок не имеют, в SecondViewController.cs и CarrierEvents.cs они только в контексте. Файлы сверх списка брифа (Attempt/*, AttemptParts.cs, VideoFrameStep.cs, MediaQuirks.cs, MainWindow.*.cs, CarrierWindowHost.cs, MediaHost.cs, IViewsHost.cs) нужны по потоку типов, побочных правок не видно.

7. Частично. Затронутые классы переведены на StubCarrierView (25 файлов тестов). Мой прогон без окна: `dotnet test tests/DanceLab.View.Tests/DanceLab.View.Tests.csproj --no-build --filter "FullyQualifiedName~RestartMediaTests" -v n --nologo` даёт «не пройдено 0, пройдено 6, всего 6». Базовая линия и полный прогон после правки не повторялись (запрет сборки и прогона классов с WPF). Тесты на Visible и Height есть, Height и показ умеют падать, скрытие нет (замечание 1). Тесты обёртки над настоящим носителем помечены (T112s-c6d.md:113-115). `node tools/code_size/code_size.ts 200`: «files: 1906; over 200 code lines: 0». История: в 50684fba новых файлов нет, отчёт добавлен коммитом 024f265d, commit-msg-1.txt и commit-msg-2.txt не закоммичены (untracked). Комментарии в целом правдивы (заметка 1). Отчёт задачи: числа 45 и «3/4 новых» не сходятся (замечание 4), остальное соответствует диффу.

A. Поверхность сверх брифа

Добавлены сверх Visible и Height: Source (чтение), HasAudio (чтение), NaturalVideoWidth, NaturalVideoHeight, ActualWidth, ActualHeight (чтение), Open(Uri?) и перегрузка MediaQuirks.IsAtEnd(TimeSpan, TimeSpan).

Типы: bool, int, double, Uri?; типов окна нет (ICarrierView.cs:39, 41, 44-47).

Необходимость, все члены имеют потребителя в продукте: Source: tools/player/Features/CarrierEvents.cs:213 `var openedPath = host.SpeedMedia.Source?.LocalPath ?? host.SpeedMedia.Source?.ToString();`, tools/player/Features/SpeedSoundController.cs:130 `host.SpeedMedia.Source == null`, tools/player/Attempt/RestartMedia.cs:74 `var restartSource = media.Source;`; HasAudio: tools/player/Features/CarrierEvents.cs:44 `if (host.VideoOk && !host.Media.HasAudio)`; раскладка: tools/player/Features/VideoFrameStep.cs:55-56, 65-66, 74 (`media.NaturalVideoWidth`, `media.ActualWidth`, `media.ActualHeight`, `media.NaturalVideoHeight`); Open(null): MediaFeature.cs:82, SpeedSoundController.cs:143, SecondViewController.cs:249, 276.

Пересылка: tools/player/CarrierView.cs:43 `public Uri? Source => carrier.Source;`, :44 `public bool HasAudio => carrier.HasAudio;`, :45-48 прямые чтения, :26 `public void Open(Uri? source) => carrier.Source = source;`, :41-42 (вопрос 4). Все эквивалентны прямому обращению, читаются в момент вызова. Исключение один: Duration (:35), замечание 2.

Лишних операций нет. Оговорки: геттер Height в продукте не читается (заметка 2), раскладке место в отдельной поверхности.

B. Восемь новых красных

По именам названы 4 (tests/DanceLab.View.Tests/CarrierViewTests.cs):
1. Duration_UnopenedCarrier_IsZero (:82)
2. Visible_ForwardsVisibility_BothWays (:164)
3. Height_ForwardsHeight_BothWays (:182)
4. Open_Null_ClearsSourceAndReadReturnsCarrierSource (:197)
Причина: каждый идёт через InSta и создаёт настоящий MediaElement раньше любых утверждений, то есть среда. Логика по коду верна (установки и чтения сходятся, Open(null) снимает Source). Прогоном не проверял (класс создавать запрещено).

Остальные 4 по именам не подтвердил: логов прогонов в копии нет (trx отсутствует), отчёт называет классы (T112s-c6d.md:93-95), набор по словам исполнителя плавает. Кандидаты и причина по построению, у всех среда:
- AttemptRestartTests (15 фактов, :45-224): все идут через Run, tests/DanceLab.View.Tests/AttemptRestartTests.cs:34 `var timer = new DispatcherTimer();` раньше тела; в файле менялась только :38 (настоящий элемент заменён заглушкой `SpeedValue = 1.0`, равной прежнему SpeedRatio 1).
- AngleRingTests (4 факта, :39-90): tests/DanceLab.View.Tests/AngleRingTests.cs:161 `public TextBlock SecondViewLabel => secondViewLabel ??= new TextBlock();`; носители стали заглушками (:164, 166), объектов WPF стало меньше, логика не менялась.
- AttemptFlowCommandsTests (7 фактов, :94-200): tests/DanceLab.View.Tests/AttemptFlowCommandsTests.cs:25 `public DispatcherTimer CountdownTimerValue = new DispatcherTimer();`; файл теста и tools/player/Features/AttemptFlowCommands.cs вне диффа.
Чтобы назвать 4 точно, нужен лог прогона после перезагрузки машины. (Имена названы исполнителем в отчёте после правки, см. «Дополнение», пункт 4.)

C. Порядок создания носителей, обёрток и потребителей

C1. Порядок безопасен. Носители создаются инициализаторами полей, то есть до тела конструктора (tools/player/MainWindow.cs:267): media tools/player/MainWindow.cs:73 `internal readonly MediaElement media = new MediaElement { ... }`, speedMedia :82, media2 :109. Обёртки ленивые: tools/player/MainWindow.Card.cs:86 `internal ICarrierView carrierView => _carrierView ??= new CarrierView(media);`, :88 carrierView2, :90 speedCarrierView. Ни один инициализатор поля в MainWindow*.cs и ни одна строка MainWindow.cs до :267 не ссылается на обёртки и ленивые фичи (два grep, пусто), значит пустой элемент в обёртку попасть не может.

Порядок по конструктору окна: инициализаторы полей (:73, :82, :109, :95 `carrierEvents = null!`), затем тело (:267), в теле :308 `carrierEvents = WindowChromeSetup.MakeCarrierEvents(this);` (tools/player/Startup/WindowChromeSetup.cs:85, переходник читает обёртку в момент вызова), остальные потребители ленивые, создаются при первом обращении не раньше тела.

По носителям:
- media: элемент MainWindow.cs:73; обёртка MainWindow.Card.cs:86; потребители tools/player/MainWindow.Media.cs:29 (MediaFeature, ленивая, затем Features/MediaFeature.cs:45 PreviewFlow и :47 SpeedSoundController), tools/player/MainWindow.Play.cs:80 (AttemptFeature, ленивая :53, затем Features/AttemptFeature.cs:97, Features/AttemptParts.cs:133-140), tools/player/MainWindow.Views.cs:78 (в момент вызова, Features/ViewsFeature.cs:146 и :85 SecondViewController), tools/player/CarrierWindowHost.cs:27 (в момент вызова), карточка записи: MainWindow.Card.cs:29 (ленивая), Features/RecordCardFeature.cs:115 `private ICarrierView media => host.Media;`, Features/RecordCardHostBridge.cs:51 (в момент вызова; RecordCardLoader и RecordCardSpeed читают через мост, RecordCardStart и RecordCardFeature носитель полем не хранят).
- media2: элемент MainWindow.cs:109; обёртка MainWindow.Card.cs:88; потребители MainWindow.Media.cs:75, MainWindow.Views.cs:79, CarrierWindowHost.cs:28 (все в момент вызова; SecondViewController через Features/SecondViewController.cs:56), MainWindow.Play.cs:80 (ленивая), Features/RecordCardHostBridge.cs:52 (в момент вызова).
- speedMedia: элемент MainWindow.cs:82; обёртка MainWindow.Card.cs:90; потребители MainWindow.Media.cs:76, CarrierWindowHost.cs:29 (в момент вызова: SpeedSoundController.cs:141-143, 166, 196, 130; CarrierEvents.cs:213), MainWindow.Play.cs:80 (ленивая).

C2. Да. tools/player/CarrierView.cs:22 хранит только ссылку `this.carrier = carrier;`; :41-42 читают `carrier.Visibility` и `carrier.Height` при каждом вызове, кеша значений нет.

Не подтверждено (основной раунд)

- Базовая линия (188, 137 красных) и полный прогон после правки (191, 89 красных): не повторялись.
- Имена 4 прежних красных тестов (раздел B).
- Прогон 4 тестов CarrierViewTests на настоящем носителе.
- Сборка финального состояния (замечание 3) и сборка всего решения 0/0.
- Прогон остальных классов, упавших в базе только из-за носителя: подтверждён один RestartMediaTests (6 из 6).
- Строка 1 таблицы находок в knowledge/status/reports/solid2-d.md: grep по строкам, начинающимся с «|», пуст; файл фактов прочитан выборочно (заголовки и строки о членах носителей: :51, :52, :54, :95).

Дополнение (после правки по ревью, коммиты ce5f8f78 и e4f82eb0; до правки 62d119e9 и ddfe5f53 после перебазировки)

Вердикт после правки: блокирует (одно блокирующее замечание, внесено самой правкой).

Блокирует

1. Блокирующее. Инвертировано условие пуска второго видео. Было (62d119e9:144, а до задачи то же с media2.NaturalDuration): `if (!MediaQuirks.IsAtEnd(media2.Position, media2.Duration))` с телом `media2.Play();` (S131: второй играет, пока не у конца своего файла). Стало (tools/player/Features/SecondViewController.cs:144): `if (media2.HasDuration && MediaQuirks.IsAtEnd(media2.Position, media2.Duration))` с тем же телом `media2.Play();` (:146). Теперь Play зовётся только у конца файла, а пока второй носитель не дошёл до конца, Play не зовётся: после снятия паузы второй вид стоит, пока играет главный. Отчёт называет все четыре замены эквивалентными (T112s-c6d.md:37-41); в SpeedSoundController.cs:196 отрицание сохранено верно, здесь потеряно. Теста нет: tests/DanceLab.View.Tests/SecondViewControllerTests.cs не имеет утверждений на Play и Pause второго носителя (журнал заглушки не проверяется), поэтому 66 зелёных дефект не видят. Правка: `if (!media2.HasDuration || !MediaQuirks.IsAtEnd(media2.Position, media2.Duration))` и тест по журналу заглушки (Play зовётся не у конца, не зовётся у конца).

Стоит поправить (не блокирующие)

1. Не блокирующее. Тест обёртки противоречит возвращённому контракту: tests/DanceLab.View.Tests/CarrierViewTests.cs:90 `Assert.Equal(TimeSpan.Zero, duration.Item2); // вид отдаёт ноль, не бросает`, а tools/player/CarrierView.cs:36 `public TimeSpan Duration => carrier.NaturalDuration.TimeSpan;` без TimeSpan бросает. После перезагрузки машины тест упадёт. Теста обёртки на HasDuration нет, хотя отчёт его упоминает (T112s-c6d.md, раздел «Не подтверждено», пункт 1: «Duration с его новой охраной HasDuration»). Вернуть проверку c6a «падает как прямой член» и добавить HasDuration на неоткрытом носителе.

2. Не блокирующее. Показ перестал уметь падать: tests/DanceLab.View.Tests/StubCarrierView.cs:24 `public bool VisibleValue { get; set; } = true;`, поэтому tests/DanceLab.View.Tests/SecondViewControllerTests.cs:115 `Assert.True(host.Media2.Visible); // сверху видео второй камеры (S1)` проходит и без SecondViewController.cs:241. Скрытие теперь падает (подтверждено по коду: SecondViewControllerTests.cs:143, :169, CarrierEventsTests.cs:213). Правка: `Contains("Visible True", ...Calls)` либо скрыть заглушку перед вызовом.

3. Не блокирующее. Ни один тест не задаёт HasDurationValue (grep по tests: DurationValue задаёт только RecordCardCarrierViewTests.cs:61): ветки «у конца» на заглушке не проходятся, как не проходились на пустом настоящем элементе. С заглушкой это теперь дёшево закрыть (HasDurationValue, DurationValue, PositionValue), включая инверсию из блокирующего замечания.

Заметки

1. T112s-c6d.md:96 «51 − 5 ставших красными», а раздел «Четыре плавающих красных» называет четверых; пятое имя не названо.
2. Сдвиг строк после правки: CarrierView.cs Duration :36, HasDuration :39, Visible :45, Height :46; ICarrierView.cs Duration :30, HasDuration :33. Выводы C1 и C2 не меняются (CarrierView.cs:22 по-прежнему хранит только ссылку, :45-46 читают при вызове).

Подтверждено по пунктам запроса

1. Замечание 1: скрытие умеет падать (StubCarrierView.cs:24, по коду), с оговоркой «Стоит поправить» 2.
2. Duration: контракт c6a возвращён (CarrierView.cs:36); HasDuration (CarrierView.cs:39 `public bool HasDuration => carrier.NaturalDuration.HasTimeSpan;`, ICarrierView.cs:33 `bool HasDuration { get; }`) только данные (bool) и нужен шести потребителям: tools/player/Attempt/PlayEntries.cs:127, tools/player/Features/AttemptFeature.cs:467, SecondViewController.cs:144, SpeedSoundController.cs:196, AttemptHudOps.cs:105, MediaFeature.cs:201. Эквивалентность по местам: AttemptHudOps.cs:105 `if (mediaOk && media.HasDuration)` равно прежнему `mediaOk && media.NaturalDuration.HasTimeSpan`, Duration читается под охраной; MediaFeature.cs:201 `media.HasDuration ? media.Duration.TotalSeconds... : "нет"` равно прежнему; PlayEntries.cs:127 и AttemptFeature.cs:467 `HasDuration && IsAtEnd(Position, Duration)` равны прежнему `HasTimeSpan && pos >= span − 200 мс`; SpeedSoundController.cs:196 `!HasDuration || !IsAtEnd(...)` равно прежнему `!IsAtEnd(pos, NaturalDuration)` по де Моргану; SecondViewController.cs:144 не эквивалентно (Блокирует 1). Перегрузка IsAtEnd(TimeSpan, TimeSpan) удалена, вызовы уходят в IsAtEnd(TimeSpan, Duration) через неявное преобразование TimeSpan в Duration (у такой Duration HasTimeSpan истина), поэтому под охраной результат тот же. Замечание 2 снято.
3. Финальные файлы под сборкой: `find tools/player tests/DanceLab.View.Tests -name "*.cs" -newer tests/DanceLab.View.Tests/bin/Debug/net48/DanceLab.View.Tests.dll` пусто; тестовая dll от 17:29, коммит правки ce5f8f78 в 17:33:50. Мой прогон RestartMediaTests на этом билде (`--no-build`): не пройдено 0, пройдено 6, всего 6. Сборку 0/0 и прогон 20 классов не повторял.
4. Числа сходятся внутри отчёта: 137 − 1 − 70 = 66; 51 − 5 + 66 = 112; 112 + 79 = 191; по классам списка 3+2+2+6+10+5+1+5+6+3+10+2+5+2+4 = 66. Выборочные имена есть в коде: SecondViewControllerTests.cs:60, :77; CarrierEventsTests.cs:125, :155; AttemptHudOpsTests.cs:104; шесть RestartMediaTests совпали с моим прогоном. Четыре плавающих красных названы (AttemptFlowCommandsTests.ResumeOrHold_FromHalted_Resumes_AndReasonsJournal, AttemptRestartTests.CountdownEnd_AndTickStep_ByEffect, AttemptRestartTests.RestartFromZeroCore_ViaStartGate_WaitsStartPose, SecondViewControllerTests.UpdateSecondView_OneView_DoesNothing), причины названы те же, что в моём статическом разборе (AttemptRestartTests.cs:34 DispatcherTimer, AngleRingTests.cs:161 TextBlock, DispatcherTimer в AttemptFlowCommandsTests). Листинг vstest в копии не сохранён, сверка с ним невозможна.

Не подтверждено (дополнение)

- Сборка 0/0 финального состояния: не собирал.
- Полный прогон 20 классов и листинг 79 = 79: лога в копии нет.
- Четыре плавающих красных: классы создают WPF, не гонял.
- Четыре теста CarrierViewTests на настоящем носителе, включая устаревший Duration_UnopenedCarrier_IsZero.

Второе дополнение (после правки по первому дополнению и перебазировки на main после c8a; семь коммитов ветки: b29edee6, 7b850a50, 615697c9, bb287b02, 4373b1a7, 90206f3f, bc2a4c56)

Вердикт после правки: не блокирует. Блокировавшее замечание закрыто. Одно место требует проверки до прогона после перезагрузки машины (не блокирующее).

Блокирует

1. Ничего. Условие восстановлено: tools/player/Features/SecondViewController.cs:144 `if (!media2.HasDuration || !MediaQuirks.IsAtEnd(media2.Position, media2.Duration))` с телом `media2.Play();` (:146) равно выражению до задачи (6008da84: `if (!MediaQuirks.IsAtEnd(media2.Position, media2.NaturalDuration))`; сверено командой `git diff -U1 6008da84 t112sc6d -- tools/player/Features/SecondViewController.cs`).

Стоит поправить (не блокирующие)

1. Не блокирующее, требует проверки. Отчёт относит падение ResetForNewRecord_ClearsCarrierState_AndRemovesSecondCarrierSource по Assert.Null(Source) на среду (T112s-c6d.md, раздел «Перебазировка на main после c8a»: «исключение в TextBlock внутри UpdateSoundStatusLine (RemoveSpeedSound) прерывает ResetForNewRecord до Media2.Open(null)») и называет точечный перезапуск зелёным. По прочитанному коду это похоже на логику: tools/player/Features/MediaFeature.cs:82 `host.Media2.Open(null);` стоит в начале ResetForNewRecord, раньше снятия звука скорости, значит исключение в подписи звука не может опередить Open(null); исключение дало бы отказ по исключению, а не по утверждению; заглушка Open только пишет журнал и не меняет SourceValue (дифф первого раунда, tests/DanceLab.View.Tests/StubCarrierView.cs: `public void Open(Uri? source) => Note("Open " + (source == null ? "null" : source.OriginalString));`, `public Uri? Source => SourceValue;`), а тест ставит `host.Media2Value.SourceValue = new Uri("file:///second.mp4");` и ждёт пустой Source. Если тело Open в текущей заглушке не пишет SourceValue, тест красен всегда, когда среда позволяет дойти до утверждения; в списке 66 зелёных его нет (MediaFeatureTests (1), только WithClock). Проверить тело StubCarrierView.Open и утверждения теста. Правка: Open в заглушке пишет `SourceValue = source` (заглушка повторяет `Source = x`), либо тест проверяет `Contains("Open null", ...Calls)`.

2. Не блокирующее. Новый тест создаёт элементы WPF и на этой машине красен по среде в общем прогоне: tests/DanceLab.View.Tests/SecondViewCarrierEndTests.cs:35-37 обращаются к ViewsPaneHost.SecondViewPanel, Views, DuoViews (tests/DanceLab.View.Tests/AngleRingTests.cs:127 `public Grid Views => views ??= new Grid();`, :129, :135), UpdateSecondViewLabel создаёт TextBlock (AngleRingTests.cs:137; заголовок теста, строки 5-6; T112s-c6d.md:149). До задачи c6b он остаётся зависимым от среды.

Заметки

1. Ветка стоит на 31c239d4, main ушёл ещё на два коммита c8a (8fac39b2, 06017cbe): `git merge-base --is-ancestor main t112sc6d` отвечает NO. Общих файлов с веткой нет (`comm -12` по `git diff --name-only 31c239d4 main` и `31c239d4 t112sc6d` пусто): слияние или повторная перебазировка бесконфликтны, но fast-forward сейчас невозможен.
2. tests/DanceLab.View.Tests/CarrierViewTests.cs: HasDuration_ForwardsNaturalDurationHasTimeSpan (около :99) проверяет только неоткрытый носитель (оба чтения ложь): обёртка с константой false прошла бы. Помечен «не подтверждено до перезагрузки машины» (doc-комментарий, T112s-c6d.md:103).
3. После перебазировки строки ViewsPaneHost сдвинулись: AngleRingTests.cs SecondViewLabel :137, Media :140, Media2 :142 (в первом раунде :161, :164, :166).

Подтверждено по пунктам запроса

1. Все шесть мест равны выражениям до задачи (6008da84), сверено `git diff -U1 6008da84 t112sc6d` по файлам: tools/player/Attempt/PlayEntries.cs:127 и tools/player/Features/AttemptFeature.cs:467 `media.HasDuration && MediaQuirks.IsAtEnd(media.Position, media.Duration)` против `IsAtEnd(media.Position, media.NaturalDuration)`; SecondViewController.cs:144 и SpeedSoundController.cs:196 `!HasDuration || !IsAtEnd(...)` против `!IsAtEnd(..., NaturalDuration)`; AttemptHudOps.cs:105-107 `if (mediaOk && media.HasDuration) { duration = media.Duration.TotalSeconds; }` против `mediaOk && media.NaturalDuration.HasTimeSpan` и `TimeSpan.TotalSeconds`; MediaFeature.cs:201-203 `media.HasDuration ? media.Duration.TotalSeconds... : "нет"`. Равенство через HasDuration = HasTimeSpan, Duration под охраной и неявное преобразование TimeSpan в Duration. Перегрузка IsAtEnd(TimeSpan, TimeSpan) удалена, tools/player/MediaQuirks.cs вне диффа ветки.
2. Пункт 2 по чтению: тест задаёт HasDurationValue, PositionValue, DurationValue (SecondViewCarrierEndTests.cs:40-43), не у конца ждёт «Play» (:45), у конца после `Calls.Clear()` ждёт отсутствия (:46-49). Оба утверждения умеют падать: журнал второго носителя пуст до первого UpdateSecondView (сеттер ViewCount простой, SecondViewController.cs:39 `internal int ViewCount { get => viewCount; set => viewCount = value; }`, значимые свойства заглушки журнал не пишут), ворота UpdateSecondView пройдены (:91-95, :110-113, :115-124, :137-141). Прогоном не подтверждал (см. «Стоит поправить» 2); по отчёту точечный перезапуск Passed (T112s-c6d.md:95, :149).
3. tests/DanceLab.View.Tests/SecondViewControllerTests.cs:111 `host.Media2.Visible = false;` стоит перед `controller.ApplySecondViewSource();` (:113), значит `Assert.True(host.Media2.Visible)` (:116) снова умеет падать. tests/DanceLab.View.Tests/CarrierViewTests.cs: Duration_ForwardsNaturalDuration_SameFailureAsDirectRead (около :83) сверен по типу и сообщению с прямым чтением; HasDuration_ForwardsNaturalDurationHasTimeSpan есть и помечен.
4. Сшивка: tests/DanceLab.View.Tests/ViewsFeatureTests.GhostYaw.cs:45 `host.Media = new StubCarrierView();` и :46-47 `var game = new FakeGame(); var feature = new ViewsFeature(host, game, new FakePreGame(),` (состав от main, tools/player/Features/ViewsFeature.cs:76 `public ViewsFeature(IViewsHost host, IViewsView game, IViewsPreGameView preGame,`), утверждения `game.GhostYawRad` от main на месте (:27, :54). Других потерь нет: дельта продукта до и после перебазировки одинакова (27 файлов, 140 вставок, 94 удаления: `git diff --stat 6008da84 e4f82eb0 -- tools/player` и `git diff --stat 31c239d4 t112sc6d -- tools/player`). История линейная: семь коммитов без слияний. Сборка после последней правки: тестовая dll от 17:47, коммит 4373b1a7 в 17:46:57, файлов .cs новее dll нет.

Не подтверждено (второе дополнение)

- SecondViewCarrierEndTests прогоном: создаёт Grid и TextBlock, класс не гонял.
- «Стоит поправить» 1: тело StubCarrierView.Open и утверждения ResetForNewRecord_ClearsCarrierState_AndRemovesSecondCarrierSource в текущем виде не вычитаны (бюджит исчерпан).
- Сборка 0/0, code_size и прогон классов из отчёта (ViewsFeatureTests 12/12 и другие): не повторял.

Просмотрено: дифф 50684fba целиком (33 файла продукта, 25 файлов тестов), отчёт задачи T112s-c6d.md, оговорки MainWindow.cs, MainWindow.Views.cs, MainWindow.Card.cs, Startup/WindowChromeSetup.cs, Features/RecordCardFeature.cs, Features/RecordCardHostBridge.cs, тесты SecondViewControllerTests, CarrierEventsTests, AttemptRestartTests, AngleRingTests, AttemptFlowCommandsTests, ViewsFeatureTests.Helpers, StubCarrierView, specs/player/architecture.md:263-266 и 350-353, .pm/out/explore-wpf-views.md (выборочно); дополнение: дифф ce5f8f78 целиком (10 файлов), отчёт e4f82eb0, CarrierViewTests.cs:76-92, AttemptHudOpsTests.cs:104-120; второе дополнение: коммит 4373b1a7 (4 файла), SecondViewCarrierEndTests.cs, SecondViewController.cs:40-149, ViewsFeatureTests.GhostYaw.cs, AngleRingTests.cs:114-166 (ViewsPaneHost), отчёт bc2a4c56, диффы потребителей против 6008da84 — 34 вызова (20 основной раунд, 6 дополнение, 8 второе дополнение)
