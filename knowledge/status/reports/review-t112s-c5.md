# Ревью T112s-c5 (первый контур)

Актуальное состояние: после правок вердикт «не блокирует», см. раздел «Дополнение после правок» в конце. Текст первого круга ниже сохранён как история.

Вердикт первого круга: блокирует.

Продуктовый код соответствует дизайну: три операции профилей и дозапись истории добавлены у владельцев, пять мест записи и PreviewFlow переведены, порядок эффектов сохранён, сеттеры сняты, новых членов в host-интерфейсах нет. Блокируют два места. Первое: заглушка профилей в TutorialFeatureTests не ведёт состояние хоста, из-за чего два существующих факта будут падать по настоящей причине. Второе: детектор требования 2 не пуст, старт пишет состояние профилей вне владельца и вне регрессии, отчёт исполнителя утверждает обратное.

Все пути ниже относительны корня копии C:/work/dancelab-wt/t112sc5. Ветка t112sc5, коммиты f1c84f3f (код) и 07b27982 (отчёт); база ветки 518a01f9, текущий main 76b588e7.

## Блокирует

1. Блокирующее. Два существующих факта TutorialFeatureTests будут падать после правки.
   - tools/player/Features/TutorialFeature.cs:246 `Profiles.ReplaceProfile(done);`, затем :247 `SaveProfiles();`, :248 `preGame.SetProfiles(profiles);`, где `profiles => host.Profiles` (:50).
   - tests/DanceLab.View.Tests/TutorialFeatureTests.Helpers.cs:114 `public void ReplaceProfile(UserProfile profile) => LastReplaced = profile;`: заглушка только запоминает профиль, host.Profiles не пишет. Поле LastReplaced не читает ни один тест (grep LastReplaced по tests: только :114 и :121).
   - До правки фича сама писала состояние через сеттер host.Profiles, и хост-заглушка (TutorialFeatureTests.Helpers.cs:88 `public ProfileStoreState Profiles { get; set; } = ProfileStoreState.Empty;`) получала обновлённый список.
   - Ассерты читают состояние хоста: tests/DanceLab.View.Tests/TutorialFeatureTests.Lifecycle.cs:114-116 `var updated = host.Profiles.Current;` и `Assert.NotNull(updated!.TutorialDoneUtc);`; tests/DanceLab.View.Tests/TutorialFeatureTests.Plan.cs:124 `Assert.NotNull(host.Profiles.Current!.TutorialDoneUtc);`. Хост создаётся из профиля без зачёта (TutorialFeatureTests.Helpers.cs:221-222), WithTutorialDone возвращает новый экземпляр (src/DanceLab.Core/Profiles/UserProfile.cs:131), поэтому Current остаётся профилем с TutorialDoneUtc, равным null: оба ассерта падают.
   - TutorialFeatureTests.Lifecycle.cs:119 `Assert.Same(host.Profiles, view.ProfilesShown[0]);` теперь проходит впустую: вид получает необновлённое состояние, комментарий :118 «вид получил обновлённое хранилище» ничем не проверен.
   - Нарушены требование 3 («ожидания существующих фактов не меняются») и пункт проверки «новых упавших нет». Почему этого не видно в прогонах исполнителя, не подтверждено (списков упавших в отчёте нет; там сказано, что все падения средовые и множества совпали).
   - Направление правки: заглушка ведёт запись в состояние хоста, как StubProfiles(host) в LoginReturnTests.Helpers.cs (около :21-45), тогда ассерты остаются прежними.

2. Блокирующее. Детектор требования 2 не пуст: запись состояния профилей вне владельца осталась в продукте.
   - tools/player/Startup/WindowStartupGame.cs:47 `window.profiles = StartupProfiles.Load(plan.PreGameState, window.opts, window.Profiles.profilesPath, LoginFeature.DuoDemoProfiles);`: это код старта, не регрессия. Свойство окна пересылает в поле владельца (tools/player/MainWindow.Startup.cs:243 `set => Profiles.profiles = value`).
   - Там же WindowStartupGame.cs:46 `window.historyFeature.demoHistory = plan.DemoHistoryWanted;` и :48 `window.Profiles.appliedProfileId = window.profiles.CurrentId;`: прямые записи полей владельцев из старта.
   - Отчёт исполнителя knowledge/status/reports/T112s-c5.md:24 «записей host.Profiles и host.History в tools/player нет» и :33 «их пишет регрессия»: детектор сужен до host.Profiles, утверждение про строку 243 неверно.
   - Место старое, дизайном не охвачено, поведение продукта не меняется. Нужно решение ведущего: принять запись старта как исключение (поправить комментарий MainWindow.Startup.cs:243, он называет писателем только Regression/PreGameRitualProfilesRegression, и текст отчёта) либо завести операцию начальной загрузки у владельца.

## Стоит поправить

3. Не блокирующее. ILoginReturnHost.Profiles мёртвый член. tools/player/Features/LoginReturn.cs его не читает: grep "host\.Profiles" по файлу даёт 0 строк. Объявление tools/player/Login/ILoginReturnHost.cs:18 `ProfileStoreState Profiles { get; }`, реализация tools/player/MainWindow.Login.cs:62 `ProfileStoreState ILoginReturnHost.Profiles => ((ILoginHost)this).Profiles;`. Дизайн велел оставить чтение, но по правилу 9 (на каждый член вопрос «точно ли нужен») член пора снять вместе с реализацией окна; свойство заглушки LoginReturnTests.Helpers.cs:49 остаётся как состояние заглушки.

4. Не блокирующее. Сеттер свойства окна history мёртвый. tools/player/MainWindow.Startup.cs:249 `internal IReadOnlyList<AttemptRecord> history { get => historyFeature.history; set => historyFeature.history = value; }`: после снятия IMediaHost.History.set писателей нет ни в продукте, ни в регрессии (детекторы Б и В в ответе 5). Оставить только get.

5. Не блокирующее. Устаревшие комментарии поверхностей (требование 4).
   - tools/player/Features/IHistoryActions.cs:2-3 «интерфейс перенесён из HistoryFeature.cs без изменений; реализует HistoryFeature, зовут ProfilesFeature и карточка записи» и :10 «чтение истории при первом показе и удаление истории вместе с профилем»: теперь в поверхности есть операция записи (AppendPreviewAttempt, :32), и её зовёт tools/player/Features/PreviewFlow.cs:153.
   - tools/player/Features/IProfilesActions.cs:14-16 «сохранение хранилища и открытие/применение профилей. Реализует ProfilesFeature; обучение зовёт TutorialFeature, вход ... LoginFeature (T111f5b3)»: не названы три операции записи (:30, :33, :36) и новые зовущие tools/player/Features/DuoEntryOps.cs:150 и tools/player/Features/LoginReturn.cs:48.

6. Не блокирующее. DuoEntryOpsTests: заглушка владельца недоступна тестам и не связана с хостом. tests/DanceLab.View.Tests/DuoEntryOpsTests.cs:90-91 `var profiles = new StubDuoProfiles();` и `return (new DuoEntryOps(host, view, () => profiles), host, view);`: состояние State заглушки не читает ни один факт. В окне IDuoEntryHost.Profiles и поле владельца одно и то же (tools/player/MainWindow.Duo.cs:189), в заглушке это два разных состояния, поэтому `host.SetProfiles(host.Profiles)` (tools/player/Features/DuoEntryOps.cs:152) в тесте получает состояние без замены; SetProfiles пишет только имя вызова (DuoEntryOpsTests.cs:45). Ни один факт не проверяет, что вход вдвоём передал в ReplaceProfile профиль правого места с мерками. До правки это тоже никто не проверял (ассертов на ProfilesValue после EnterDuo нет), ослабления нет, пробел есть.

7. Не блокирующее. Факт дозаписи истории проверяет половину договора. tests/DanceLab.View.Tests/OwnerWriteOpsTests.cs:81 `Assert.Equal(shown, view.SetHistoryArgs.Count);`: «без обновления советчика» (дизайн и комментарий IHistoryActions.cs:30-31) не ассертится.

8. Не блокирующее. Имя файла не совпадает с классами. tests/DanceLab.View.Tests/OwnerWriteOpsTests.cs:14 `public partial class ProfilesFeatureTests` и :64 `public partial class HistoryFeatureTests`; класса OwnerWriteOpsTests нет, фильтр FullyQualifiedName~OwnerWriteOpsTests выбирает 0 тестов (я гонял по именам фактов). Конвенция проекта: Class.Part.cs (LoginFeatureTests.Helpers.cs, HistoryFeatureTests.AppendAttempt.cs). Комментарии классов :13 и :63 описывают партиалы так, будто весь ProfilesFeatureTests и весь HistoryFeatureTests занимаются операциями владельца.

9. Не блокирующее. Ветвь отстаёт от main. База 518a01f9, main 76b588e7; в трёх файлах ветки уже есть изменения main от T112s-c9 (57bf28d7): tools/player/Features/LoginReturn.cs (41 строка), tests/DanceLab.View.Tests/LoginReturnTests.cs (25), tools/player/MainWindow.Login.cs (13). Перед слиянием нужна сшивка (в LoginReturn.cs правится та же строка возврата в начало) и повторная сборка с безоконными прогонами. Ревью сделано по версии ветки от 518a01f9.

## Заметки

10. Крайний случай FinishRemeasure эквивалентен по содержанию. tools/player/Features/LoginFeature.cs:336-340 `var stale = profiles.Profiles.FirstOrDefault(p => p.Id == id);` и `if (stale != null) { Profiles.ReplaceProfile(stale.WithVersion(measures)); }`: раньше при идентификаторе, которого нет в списке, создавался новый экземпляр ProfileStoreState с тем же содержимым, теперь состояние не пересоздаётся. Сравнений по ссылке нет (grep ReferenceEquals с profile по tools/player: только UI-кнопки).

11. tools/player/Features/ProfilesFeature.cs ровно 200 строк кода (code_size), LoginFeature.cs 197: предел достигнут, следующее добавление потребует резать файл.

12. В регрессии состояние профилей пишут 16 мест в 9 файлах (перечень в ответе 4). Они вне дизайна, но сеттер MainWindow.Startup.cs:243 держат именно регрессия и старт.

## Ответы на вопросы 1-7

1. Операции на месте. tools/player/Features/IProfilesActions.cs:30, :33, :36 объявляют ReplaceProfile, SetCurrent, ClearCurrent; реализация у владельца tools/player/Features/ProfilesFeature.cs:81-86 явная, как ApplyProfiles (:79). IHistoryActions.cs:32 объявляет AppendPreviewAttempt, реализация HistoryFeature.cs:80-86 (та же дозапись, что была в PreviewFlow, без вида и без советчика). Тесты OwnerWriteOpsTests.cs: четыре факта, у каждого есть ассерт, падающий при снятии эффекта: ReplaceProfile, :29 `Assert.Same(fresh, feature.profiles.Profiles.Single(p => p.Id == fresh.Id));` при исходном stale в списке; SetCurrent, Assert.Equal(second.Id, CurrentId) при исходном null; ClearCurrent, Assert.Null(CurrentId) при исходном first.Id; AppendPreviewAttempt, `Assert.Equal(before + 1, feature.history.Count);`. Прогон без сборки: 8 из 8 пройдены (4 новых факта и 4 факта LoginReturnTests), команды в конце отчёта. Оговорка: класса OwnerWriteOpsTests не существует (замечание 8).

2. Пять мест переведены, порядок эффектов тот же. DuoEntryOps.cs:150-152 ReplaceProfile, SaveProfiles, SetProfiles(host.Profiles). LoginReturn.cs:48-50 ClearCurrent, ApplyProfiles(openLibrary: false), showLogin. LoginFeature.cs:321-324 ReplaceProfile, SetCurrent, remeasureProfileId = null, ApplyProfiles(openLibrary: true); LoginFeature.cs:336-342 замена и ApplyProfiles(openLibrary: false). TutorialFeature.cs:246-248 ReplaceProfile, SaveProfiles, preGame.SetProfiles(profiles). Крайний случай с идентификатором, которого нет в списке: результат тот же (замечание 10); ReplaceProfile у владельца повторяет старое выражение Select слово в слово (ProfilesFeature.cs:82), CurrentId не меняет. В DuoEntryOps.cs:9 `using System.Linq` заменён на `using System`: Linq в файле больше нет (grep: 0), нужно для Func.

3. PreviewFlow верен. tools/player/Features/PreviewFlow.cs:151 `if (host.HistoryOwner == owner)`, :153 `History.AppendPreviewAttempt(attempt);`, :154 `host.PreviewHistoryUpdated(host.History);`. Guard по владельцу сохранён, host.PreviewHistoryUpdated остался в PreviewFlow, в окне IMediaHost.History читает то же поле владельца (MainWindow.Media.cs:61), так что эффект тот же.

4. Сеттеры сняты везде, где велено. tools/player/Login/ILoginHost.cs:30 `new ProfileStoreState Profiles { get; }`, tools/player/Login/ILoginReturnHost.cs:18, tools/player/Features/DuoEntryOps.cs:39 (IDuoEntryHost), tools/player/Features/ITutorialHost.cs:25, tools/player/Features/MediaHost.cs:32. Реализации окна: MainWindow.Login.cs:54 и :62, MainWindow.Duo.cs:189, MainWindow.Tutorial.cs:44, MainWindow.Media.cs:61. Пересылающие свойства tools/player/Features/LoginFeature.cs:106 и TutorialFeature.cs:50 только читают. Пересылающие свойства окна с записью остались: MainWindow.Startup.cs:243 (profiles) и :249 (history). Писатели profiles: только регрессией это не ограничивается.
   - Продукт вне регрессии: tools/player/Startup/WindowStartupGame.cs:47 (замечание 2).
   - Регрессия через window.profiles: tools/player/Regression/E2eGamePreview.cs:272, :288; PreGameHistoryTailRegression.cs:58, :87; PreGameRitualProfilesRegression.cs:119; UiCountdownRestartRegression.cs:63, :194; UiPreviewOfferRegression.cs:64, :222.
   - Регрессия голым именем внутри партиалов MainWindow (PreGameRegression.cs:34, CaptureRegression.cs:34): CaptureRegression.cs:95; DuoRegression.cs:69; E2eRegression.cs:151; PreGameRegression.cs:73, :173, :193.
   - Писатели history (:249): 0, включая регрессию (замечание 4).

5. Детекторы (по tools/player, с --include=*.cs --exclude-dir=bin --exclude-dir=obj).
   - А. Записи .Profiles и .History с любым получателем: grep -rnE '\.(Profiles|History)\s*=[^=>]'. Результат 1 строка, OptionsParser.cs:108 `o.Profiles = Opt(args, "--profiles");` (Options.Profiles, строка пути, не состояние профилей). Записей host.Profiles и host.History: 0.
   - Б. Записи .profiles и .history через получатель: grep -rnE '\.(profiles|history)\s*=[^=>]'. Результат: пересылки MainWindow.Startup.cs:243, :249; Startup/WindowStartupGame.cs:47; 10 строк регрессии (перечень в ответе 4); чужие поля this.history в AttemptFinalizer.cs:38, AttemptRestart.cs:61, ProfilesFeature.cs:65 (зависимость, не состояние).
   - В. Записи голым именем: grep -rnP '(?<!var )(?<![.\w])(profiles|history)\s*=[^=>]'. Результат: владелец профилей ProfilesFeature.cs:39, :82, :84, :86, :132, :149, :157, :202, :211; владелец истории HistoryFeature.cs:85, :99, :132, :254; своё поле ProfilesLibrary.cs:94, :178; 6 строк регрессии.
   - Г. Свойства Profiles и History с set: grep -rnP '\b(Profiles|History)\s*\{[^}]*\bset\b'. Результат 1 строка, Options.cs:45 `public string? Profiles { get; internal set; }` (Options). Многострочных свойств с set рядом с Profiles и History: 0 (grep -B4 по строкам set).
   - Итог: по host-записям и по сеттерам в host-интерфейсах чисто; по широкой формулировке «состояния профилей вне ProfilesFeature» одна запись (замечание 2).
   - Места зовов новых операций (grep ReplaceProfile|SetCurrent\(|ClearCurrent|AppendPreviewAttempt): ровно проектные DuoEntryOps.cs:150, LoginFeature.cs:321, :322, :339, LoginReturn.cs:48, TutorialFeature.cs:246, PreviewFlow.cs:153. Других реализаторов изменённых интерфейсов в продукте нет (MainWindow, ProfilesFeature, HistoryFeature); мест создания DuoEntryOps два (MainWindow.Duo.cs:115, DuoEntryOpsTests.cs:91).

6. Доступ по правилу 9, без новых членов host-интерфейсов. DuoEntryOps получает поверхность параметром конструктора: tools/player/Features/DuoEntryOps.cs:69 `Func<IProfilesActions> profiles`, :66 `private IProfilesActions Profiles => profilesFactory();`, окно передаёт tools/player/MainWindow.Duo.cs:115 `() => Profiles`. Остальные пользовались готовым: LoginReturn.cs:21, LoginFeature.cs:37 и :42, TutorialFeature.cs:35 и :43, PreviewFlow.cs:21 и :30. В диффе у host-интерфейсов только снятые сеттеры.

7. Тесты.
   - Обновлены 12 файлов заглушек: 8 с IHistoryActions (AttemptActionsStubs.cs, AttemptPlaybackTests.Helpers.cs, MediaFeatureTests.Helpers.cs, PlaybackSplitTests.Doubles.cs, ProfilesFeatureTests.Helpers.cs, RecordCardFeatureTests.Stubs.cs, RecordCardStartTests.Fakes.cs, RestartOwnerStub.cs) и 4 с IProfilesActions (LoginFeatureTests.Helpers.cs, LoginReturnTests.Helpers.cs, LoginSoloStepTests.cs, TutorialFeatureTests.Helpers.cs); плюс History.Own(host) в MediaFeatureTests.VideoLayout.cs:62 и PreviewFlowTests.cs:55 и заглушка в DuoEntryOpsTests.cs.
   - Строк Assert в диффе нет: ни удалённых, ни изменённых. Ослабления по существу есть: замечания 1, 6, 7.
   - Упавшие до и после совпадают по средовой причине: не подтверждено (полный прогон запрещён). По чтению два факта получили настоящую причину падения (замечание 1).
   - Длины файлов: node tools/code_size/code_size.ts 200 даёт files: 1887; over 200 code lines: 0.
   - История копии: файл теста добавлен коммитом f1c84f3f (git log --diff-filter=A), рабочий каталог чист, не добавлены только commit-msg-1.txt и commit-msg-2.txt (так велено брифом). База ветки отстаёт от main (замечание 9).
   - Комментарии: tools/player/Login/ILoginReturnHost.cs:13 «состояние профилей на чтение; текущего снимает операция ClearCurrent» правдив, но член мёртвый (замечание 3). Устарели IHistoryActions.cs и IProfilesActions.cs (замечание 5); неполон комментарий MainWindow.Startup.cs:243 (замечание 2). Остальные комментарии диффа (DuoEntryOps.cs:37-38, :63, ITutorialHost.cs:23-24, ILoginHost.cs:21-22, MainWindow.Login.cs:48-49, MediaHost.cs:32, LoginFeature.cs:106, TutorialFeature.cs:50) соответствуют коду.

## Не подтверждено

- Сборка 0 ошибок и 0 предупреждений: не собирал (правило роли). Тесты гонял без сборки по бинарникам исполнителя: tests/DanceLab.View.Tests/bin/Debug/net48/DanceLab.View.Tests.dll от 2027-01-01 15:33, исходников новее нет (find -newer: 0 файлов).
- Полный прогон затронутых классов до и после правки: запрещён (классы создают элементы WPF).
- Два факта из замечания 1 не гонял: TutorialFeatureTests держит WPF (TutorialFeatureTests.Helpers.cs:6-7, :30), запрещено. Вывод сделан чтением кода.
- Почему падения из замечания 1 не проявились у исполнителя (среда или фильтр): списков упавших в отчёте задачи нет.
- Мутационная проверка «умеют падать»: сам не мутировал (только чтение), оценено по ассертам и отчёту исполнителя.
- Прогон player и окна: запрещён.

## Прогон без сборки (первый круг)

dotnet test tests/DanceLab.View.Tests/DanceLab.View.Tests.csproj --no-build --filter "FullyQualifiedName~ReplaceProfile_SwapsSameId_KeepsCurrent|FullyQualifiedName~SetCurrent_SetsCurrentId_KeepsList|FullyQualifiedName~ClearCurrent_RemovesCurrent_KeepsList|FullyQualifiedName~AppendPreviewAttempt_AppendsInMemory_DoesNotTouchView|FullyQualifiedName~DanceLab.View.Tests.LoginReturnTests". Всего тестов 8, пройдено 8: ProfilesFeatureTests.ReplaceProfile_SwapsSameId_KeepsCurrent, SetCurrent_SetsCurrentId_KeepsList, ClearCurrent_RemovesCurrent_KeepsList; HistoryFeatureTests.AppendPreviewAttempt_AppendsInMemory_DoesNotTouchView; LoginReturnTests.ReturnToStart_FromPlay_WritesOneLine_ResetsProfile_CallsLibrary, ReturnToStart_FromPreGame_DoesNotCallLibrary, ReturnToStart_NoJournal_ResetsProfileAndCallsLibrary, ReturnToStart_KeepsProfileList.

Просмотрено (первый круг): дифф main...t112sc5 целиком (35 файлов: 17 продуктовых, 17 тестовых, отчёт задачи); контракт: бриф задачи, отчёт T112s-c5.md, solid2-s.md, specs/player/architecture.md:240-269, .pm/out/explore-labels-host.md; глазами: TutorialFeatureTests.Lifecycle.cs:88-123, TutorialFeatureTests.Helpers.cs:40-125, LoginFeatureTests.Clock.cs; поиском: tools/player и tests/DanceLab.View.Tests. Вызовов: 15.

## Дополнение после правок

Проверено по копии C:/work/dancelab-wt/t112sc5 после перебазировки: коммиты ветки 3830a2c0 (код), a17f24cd (отчёт), 08eb5ad0 (правка по ревью), d9dec98b (отчёт с разделом «Правка по ревью»); база ветки fa6fd527, main на момент проверки 3194935f.

Вердикт после правок: не блокирует. Оба блокирующих замечания сняты, новых блокирующих нет.

### Снято или не снято

1. Блокирующее 1 (заглушка TutorialProfilesStub): снято чтением кода; прогоном не подтверждено (факты создают WPF, запрещено).
   - tests/DanceLab.View.Tests/TutorialFeatureTests.Helpers.cs:85 `ProfilesActions.Own(this);` в конструкторе TutorialHostStub; :126 `public void ReplaceProfile(UserProfile profile)`, :133 `owner.Profiles = new ProfileStoreState(`; поле LastReplaced снято. Единственное создание заглушки: :84 внутри конструктора хоста (grep new TutorialProfilesStub по tests: 1 строка).
   - После `Profiles.ReplaceProfile(done)` (tools/player/Features/TutorialFeature.cs:246) состояние хоста получает профиль с зачётом, ассерты TutorialFeatureTests.Lifecycle.cs:116 и TutorialFeatureTests.Plan.cs:124 находят TutorialDoneUtc. Строки Assert в этих файлах не менялись.
   - Остальные заглушки, реализующие ReplaceProfile (grep "class .*IProfilesActions" по tests: 5): LoginReturnTests.Helpers.cs:21 StubProfiles(host) ведёт хост; DuoEntryOpsTests.cs:85-100 StubDuoProfiles ведёт owner.ProfilesValue, привязка в конструкторе хоста :25; LoginFeatureTests.Helpers.cs:211 LoginProfilesStub ведёт хост только в ReplaceProfile (:228), SetCurrent (:231) и ClearCurrent (:233) пишут только строку вызова (замечание 13); LoginSoloStepTests.cs:191 StubProfiles ведёт собственное State.

2. Блокирующее 2 (запись старта): снято.
   - tools/player/Startup/WindowStartupGame.cs:47 `window.historyFeature.LoadAtStart(plan.DemoHistoryWanted);`, :48 `window.Profiles.LoadAtStart(StartupProfiles.Load(plan.PreGameState, window.opts, window.Profiles.profilesPath, LoginFeature.DuoDemoProfiles));`, затем :49 `window.preGame.SetProfiles(window.profiles);`: те же эффекты в том же порядке, что бывшие строки 46-49.
   - tools/player/Features/ProfilesFeature.Load.cs:16 `internal void LoadAtStart(ProfileStoreState state)`: `profiles = state; appliedProfileId = state.CurrentId;`; класс стал partial. tools/player/Features/HistoryFeature.cs:112 `internal void LoadAtStart(bool demoWanted)`.
   - Шов окна: tools/player/MainWindow.Startup.cs:244 `internal ProfileStoreState profiles { get => Profiles.profiles; set => Profiles.LoadAtStart(value); }`: путь записи один.
   - Детекторы по продукту: записи .Profiles и .History: 0 (OptionsParser.cs:108 не в счёт); записи .profiles и .history вне регрессии: 0 (три чужих поля this.history); писатели appliedProfileId в продукте: только ProfilesFeature.Load.cs:19 и ProfilesFeature.cs:222 (ApplyProfiles); писатели demoHistory в продукте: только HistoryFeature.cs:114.
   - Смена смысла шва проверена чтением: сеттер теперь ставит и appliedProfileId. Все 16 записей регрессий в window.profiles идут парой со строкой appliedProfileId на следующей строке (например tools/player/Regression/E2eGamePreview.cs:272 и :273, :288 и :289), конечные состояния регрессий те же; 9 строк вида `window.Profiles.appliedProfileId = window.profiles.CurrentId;` стали избыточными. Прогон регрессий не делался (запрещён).

3. Мёртвые члены и комментарии: снято. ILoginReturnHost.Profiles снят вместе с реализацией (grep ILoginReturnHost.Profiles по tools/player и tests: 0), tools/player/Login/ILoginReturnHost.cs держит только Stage. Сеттер history снят: tools/player/MainWindow.Startup.cs:250 `internal IReadOnlyList<AttemptRecord> history => historyFeature.history;`. Комментарии поверхностей правдивы: tools/player/Features/IHistoryActions.cs:1-3 и :9-11 называют дозапись и зовущих (ProfilesFeature, карточка записи, ход танца, показ записи: держатели поверхности ProfilesFeature.cs:28, RecordCardStart.cs:26, AttemptFeature.cs:88, PreviewFlow.cs:21); tools/player/Features/IProfilesActions.cs:14-19 называют три операции записи и зовущих (TutorialFeature.cs:35, LoginFeature.cs:37, DuoEntryOps.cs:63, LoginReturn.cs:23).

4. Тесты: подтверждено. tests/DanceLab.View.Tests/ProfilesFeatureTests.Owners.cs (4 факта, класс :15) и HistoryFeatureTests.Owners.cs (2 факта, класс :14) вместо OwnerWriteOpsTests.cs, имена по классам. «Умеют падать» у LoadAtStart: предусловия отличны от ожиданий (ProfilesFeatureTests.Owners.cs:69-75: CurrentId и appliedProfileId равны null, ждётся first.Id; HistoryFeatureTests.Owners.cs:44-48: demoHistory false, ждётся true). Ассерт «советчик не обновлялся»: HistoryFeatureTests.Owners.cs:35-36 (SetRecommendationsArgs и SetAdviceArgs). DuoEntryOpsTests связан с хостом и проверяет состояние: новый факт tests/DanceLab.View.Tests/DuoEntryOpsTests.cs:236 EnterDuo_RightMeasures_ReplacesRightProfileInStore, замечание 6 закрыто.

5. После перебазировки: порядок эффектов тот же. Дельта ветки на новой базе: tools/player/Features/LoginReturn.cs одна строка :48 `profilesFactory().ClearCurrent();`, далее :49 `profilesFactory().ApplyProfiles(openLibrary: false);` и :50 showLogin(); tests/DanceLab.View.Tests/LoginReturnTests.cs только `new StubProfiles(host)` в четырёх фактах; tools/player/MainWindow.Login.cs: ILoginHost.Profiles только чтение, строка ILoginReturnHost.Profiles снята. Тело возврата в начало из c9 на месте по диффу.

Снимок замечаний первого круга: 1, 2, 3, 4, 5, 6, 7, 8 сняты; 9 закрыто перебазировкой, но main снова ушёл (замечание 14); 10, 11, 12 заметки, без изменений (ProfilesFeature.cs более не на пределе: операция старта унесена в отдельный файл).

Прогон без сборки (бинарник tests/DanceLab.View.Tests/bin/Debug/net48/DanceLab.View.Tests.dll от 2027-01-01 15:57, исходников новее нет): фильтр по именам фактов владельцев, LoadAtStart, EnterDuo_RightMeasures и классам LoginReturnTests, PlayerReturnTests, FlowCoordinatorWindowMovedTests: всего 19, пройдено 19. code_size: files: 1893; over 200 code lines: 0.

### Открытые поля appliedProfileId и demoHistory (оценка)

Факты (grep по tools/player и tests/DanceLab.View.Tests). Вне владельцев пишут только проверки: appliedProfileId пишут 10 строк регрессий в 8 файлах (например tools/player/Regression/E2eGamePreview.cs:273, :289; PreGameRitualProfilesRegression.cs:120) и два факта (tests/DanceLab.View.Tests/ProfilesFeatureTests.Owners.cs:70, ProfilesFeatureTests.EditProfile.cs:28); demoHistory пишут tools/player/Regression/PreGameDemoHistoryRegression.cs:102, :224 и три факта (HistoryFeatureTests.Advisor.cs:67, AppendAttempt.cs:163, EnsureHistory.cs:73).

Оценка: для этой задачи приемлемо, блокирующим не считаю. Предмет находки критика (фичи пишут общее состояние через host) закрыт полностью: в продукте оба поля пишут только владельцы. Остальные писатели готовят состояние проверок, это не продуктовый путь. Полного «одного писателя» нет: поля internal, компилятор не защитит от нового писателя снаружи.

Чтобы закрыть (малая отдельная задача, на решение ведущего):
- demoHistory: две строки регрессии заменить на `LoadAtStart(...)`, три строки фактов на `feature.LoadAtStart(true)`, поле сделать private. Итого пять строк.
- appliedProfileId: снять 9 избыточных строк регрессий после шва; пять строк восстановления сохранённого значения (E2eGamePreview.cs:289, PreGameHistoryTailRegression.cs:88, PreGameRegression.cs:194, UiCountdownRestartRegression.cs:195, UiPreviewOfferRegression.cs:223) и строку PreGameRitualProfilesRegression.cs:120 перевести на операцию владельца или шов окна; в фактах EditProfile.cs:28 и Owners.cs:70 готовить состояние операцией (LoadAtStart с нужным CurrentId) либо оставить поле internal только для тестов. Затем private.

### Новые замечания

13. Не блокирующее. Заглушка LoginProfilesStub ведёт состояние наполовину: tests/DanceLab.View.Tests/LoginFeatureTests.Helpers.cs:228 `public void ReplaceProfile(UserProfile profile) => owner!.Profiles = new ProfileStoreState(` пишет хост и больше не пишет строку вызова; :231 `public void SetCurrent(string id) => Calls.Add("SetCurrent " + id);` и :233 `public void ClearCurrent() => Calls.Add("ClearCurrent");` пишут только строку вызова. Отчёт задачи (T112s-c5.md:40) говорит «ведёт host.Profiles» обо всей заглушке. Ничего не ломает: чтений host.Profiles в LoginFeatureTests*.cs нет (grep: 0). Стоит сделать одинаково: все три операции пишут состояние и строку вызова, как StubDuoProfiles и TutorialProfilesStub.

14. Не блокирующее. main снова ушёл после перебазировки: база ветки fa6fd527, main 3194935f (четыре коммита T112s-c3: 233b4eac, 416e293b, 810f2ecc, a13886f8). Они правят пять файлов ветки: tests/DanceLab.View.Tests/AttemptActionsStubs.cs, MediaFeatureTests.Helpers.cs, RecordCardFeatureTests.Stubs.cs, tools/player/Features/MediaHost.cs, tools/player/MainWindow.Media.cs (git diff --stat fa6fd527 main по файлам ветки: 38 вставок, 22 удаления). Перед слиянием нужна ещё одна перебазировка со сшивкой и повторный прогон безоконных фактов. Ревью сделано по версии ветки от fa6fd527.

15. Заметка. Вторые комментарии классов на партиалах: tools/player/Features/ProfilesFeature.Load.cs:9-10 даёт summary класса ProfilesFeature рядом с основным tools/player/Features/ProfilesFeature.cs:20-22; tests/DanceLab.View.Tests/ProfilesFeatureTests.Owners.cs:13-14 и HistoryFeatureTests.Owners.cs:12-13 дают summary класса рядом с ProfilesFeatureTests.OpenProfiles.cs:20-21 и HistoryFeatureTests.Helpers.cs:206-207, с тавтологией «частичная часть». Прочие части тех же классов комментариев не несут.

16. Заметка. Заглушка TutorialProfilesStub молчит без привязки: TutorialFeatureTests.Helpers.cs:128-132 `if (owner == null) { return; }`: непривязанная заглушка тихо не пишет состояние, ошибка проводки была бы скрыта; в StubDuoProfiles и LoginProfilesStub использован owner!. Сегодня все создания идут через конструктор хоста (:84-85), ветка мёртвая.

### Не подтверждено (дополнение)

- Факты TutorialFeatureTests.Lifecycle.cs:116 и Plan.cs:124 не гонялись (WPF, запрет): снятие блокирующего 1 подтверждено чтением.
- Сборка после правки: не собирал (правило роли); прогон по бинарнику исполнителя от 15:57.
- Регрессии после смены смысла шва (set => LoadAtStart): не гонялись (player запрещён), эквивалентность по чтению.
- Полный прогон затронутых классов до и после: запрещён.
- Мутационная проверка LoadAtStart (2 из 2): по отчёту исполнителя, сам не мутировал.

Просмотрено (дополнение): git log и diff --stat main...t112sc5; дифф правки 07b27982..t112sc5 по 17 файлам продукта и тестов, включая новые ProfilesFeature.Load.cs, ProfilesFeatureTests.Owners.cs, HistoryFeatureTests.Owners.cs; дельта ветки на новой базе для LoginReturn.cs, MainWindow.Login.cs, ILoginHost.cs, LoginReturnTests.cs; отчёт задачи, раздел «Правка по ревью»; поиском tools/player и tests/DanceLab.View.Tests. Вызовов на дополнение: 9.
