# T111f5b-Profiles. Вынос фичи: профили

## Ход работы

### 01:13
- Создан отчёт. Прочитаны спека (раздел «Фичи», «Шаблон выноса фичи», принципы 1, 2, 4, 5, 7, 11), инвентаризация `arch-facts-areas.md`.
- Инвентаризация устарела по строкам (она до разбиения файла окна). Фактически методы области профилей лежат в `MainWindow.Profiles.cs`: OpenProfiles, CreateProfile, EditProfile, SelectProfile, DeleteProfile, ApplyProfiles, SaveProfiles, CloseProfiles (8 методов). Методы истории (HistoryPath, EnsureHistory, DeleteHistoryFile, AppendAttempt*, CatalogHistoryFields, AppendAttemptCore) живут в `MainWindow.Journal.cs` — область Journal (T111f5c), не моя. FinishRemeasure/ProfileLegM/LoginMeasures — в `MainWindow.Duo.cs` (область login). В мою задачу по букве брифа входит только файл `MainWindow.Profiles.cs`.
- Все 8 методов зовутся из чужих файлов (MainWindow.cs, MainWindow.Input.cs, MainWindow.Duo.cs, MainWindow.Tutorial.cs, Regression/) — все остаются пересылками.

### 01:22 (до сборки)
- Сверены факты: 8 членов окна вне области, которые зовёт перенесённый код — EnsureHistory (Journal.cs), UpdateDuoLoginPanel (Ritual.cs), LoginMeasures (Duo.cs), DeleteHistoryFile (Journal.cs), ResetBodyCalibration (Play.cs), TutorialDue, OpenTutorial (Tutorial.cs), SetStatus (Card.cs); все `private` и лежат в файлах чужих областей.
- Решение по видимости: члены окна остаются `private` (их файлы не в списке файлов задачи), IProfilesHost реализуется окном ЯВНЫМИ реализациями в `MainWindow.Profiles.cs` — неявная реализация интерфейса требует public, а «сделать internal» недостаточно (CS0535), и править чужие файлы бриф запрещает.
- Решение по конфликту имён: поле `profiles` переносится в фичу, а его пересылка в окне обязана сохранить имя `profiles` (чужие вызывающие не меняются), поэтому свойство фичи названо `Profiles` (ед. число занято); поле `_profiles` — по букве шаблона.
- Скрипт переноса (вне репозитория, Node): `Features/ProfilesFeature.cs` создан — блок 164 строки (142 непустых) перенесён слово в слово; проверка посимвольным диффом: отличаются ровно 8 строк-подписей (private→internal), остальное 1:1; блок присутствует в новом файле ровно один раз.
- `MainWindow.cs`: 8 строк полей заменены на пересылки-свойства в одну строку; остальные строки не тронуты.
- `PreGameChrome.Profiles.cs`: в строке класса дописан `IProfilesView`; все 4 члена вида (SetProfiles, Show, SetLoginDuoCreateMode, ProfileReturnScreen) уже public — правок видимости не потребовалось.
- Прочитаны api ядра для тестов (ProfileStoreState, UserProfile, BodyMeasures, ProfileStore); проверено `InternalsVisibleTo("DanceLab.View.Tests")` (tools/player_trial/InternalsVisibleTo.cs).
- Проверка тайминга захвата журнала: фича создаётся лениво на первом обращении к пересылкам; в конструкторе окна это строка `profilesPath = ...` (MainWindow.cs ~L1904), а `journal = SessionJournal.Start(...)` — ~L1317, раньше; журнал не переприсваивается — захват безопасен, поведение то же.
- Сборка решения: 0 ошибок, 0 предупреждений.

### 01:24 (тесты)
- Написаны тесты `tests/DanceLab.View.Tests/ProfilesFeatureTests.cs`: 11 фактов, записывающие заглушки вида и окна, файл хранилища во временном каталоге, журнал null.
- Стилизация под xUnit-анализатор (Assert.Single вместо Assert.Equal(1, …Count)).
- Два первых прогона тестов поймали ошибки самих тестов: Save создаёт каталог сам (тест с «no-such-dir» не ломал Save — заменён на недопустимый символ пути, собираемый конкатенацией, чтобы валидацию делал только код фичи); ApplyProfiles-факт не задавал CurrentId. Исправлено в тестах, код фичи не менялся.
- Итоговый прогон: сборка 0/0; `dotnet test <копия>/DanceLab.sln --no-build` — 0 не пройдено.

## Итог

### Перенесено
- 8 методов области профилей из `MainWindow.Profiles.cs` в класс `ProfilesFeature` (`tools/player_trial/Features/ProfilesFeature.cs`, новый, 279 строк): OpenProfiles, CreateProfile, EditProfile, SelectProfile, DeleteProfile, ApplyProfiles, SaveProfiles, CloseProfiles.
- Блок переноса: 164 строки, из них 142 непустых. Конструктор фичи только запоминает переданное (host, view, journal).
- 8 полей области перенесены в фичу: `profiles` (= ProfileStoreState.Empty), `profilesPath` (= string.Empty), `appliedProfileId`, `remeasureProfileId`, `duoSlotChoosing`, `duoSlotCreating`, `duoSlotProfiles` (= { null, null }, readonly), `duoSoloAsked` (= { false, false }, readonly).

### Проверка строк
- Посимвольный дифф старого блока против блока в новом файле: отличий 8, все — строки-подписи методов, единственное изменение `private` → `internal` (для вызова пересылками и тестами). Остальные 134 непустые строки слово в слово, 1:1; блок в новом файле ровно один.

### Поверхности (обе объявлены в Features/ProfilesFeature.cs)
- `IProfilesView` (реализует PreGameChrome, интерфейс дописан в строке класса `PreGameChrome.Profiles.cs`): SetProfiles — 3 вызова, Show — 5, SetLoginDuoCreateMode — 2, ProfileReturnScreen — 1. Все 4 члена уже были public.
- `IProfilesHost` (реализует MainWindow; интерфейс дописан в строке класса `MainWindow.Profiles.cs`): EnsureHistory — 1, UpdateDuoLoginPanel — 2, LoginMeasures — 2, DeleteHistoryFile — 1, ResetBodyCalibration — 1, TutorialDue — 1, OpenTutorial — 1, SetStatus — 1.
- Устройства и ядро напрямую: `SessionJournal?` получен в конструкторе; FlowMachine/FlowActions перенесённый код не зовёт — не передавались.

### Пересылки (все 8 методов зовутся из чужих файлов — все остались)
- В `MainWindow.Profiles.cs`: OpenProfiles, CreateProfile, EditProfile, SelectProfile, DeleteProfile, ApplyProfiles, SaveProfiles, CloseProfiles — по одной строке `private void X(...) => Profiles.X(...);`. Вызывающий код в чужих файлах не менялся.
- Регистраций действий таблицы и мостов Legacy в файле самой области НЕ БЫЛО — переносить нечего. Остались в `MainWindow.Input.cs` (файл не трогался, до отдельной задачи): мост `LegacyCloseProfiles` (строка 615), голосовое `VoiceAction.Profile when records → OpenProfiles()` (строка 752). В конструкторе окна (MainWindow.cs, не трогался) остались подписки вида: ProfileOpened→OpenProfiles, ProfileClosed→CloseProfiles, ProfileCreated→CreateProfile, ProfileEdited→EditProfile, ProfileSelected→SelectProfile, ProfileDeleted→DeleteProfile — их покрывают пересылки.

### Оставшиеся в окне поля (MainWindow.cs, только строки этих полей)
- 8 строк полей заменены пересылками в одну строку: `profiles`, `profilesPath`, `appliedProfileId`, `remeasureProfileId`, `duoSlotChoosing`, `duoSlotCreating` — `{ get => Profiles.X; set => Profiles.X = value; }`; `duoSlotProfiles`, `duoSoloAsked` — get-only пересылки (поля readonly, переназначения нет, запись элементов через get работает как раньше). Комментарии и doc-строки над полями не тронуты.
- `preGame` и `journal` остались полями окна (используются всеми областями) — переданы в конструктор фичи.

### Тесты
- `tests/DanceLab.View.Tests/ProfilesFeatureTests.cs` — новый, 11 фактов (требовалось не менее 5), покрывают все 8 методов: OpenProfiles (SetProfiles+EnsureHistory+Show Profiles), CreateProfile соло (текущий, калибровка, меню, файл записан), CreateProfile с мерками входа (версия дописана, S61), CreateProfile для места вдвоём (закрепление за местом, Show Login, текущий не меняется), EditProfile (без переходов и сброса), SelectProfile (текущий, LastUsed, меню), DeleteProfile (история удалена с профилем), CloseProfiles (возврат на экран возврата, снятие мест вдвоём), CloseProfiles при перезаписи мерок (возврат на профиль), SaveProfiles при отказе (строка статуса, исключение не выходит), ApplyProfiles когда пора обучение (S80).
- Стиль — как FlowCoordinatorTests.cs: xUnit, [Fact], временный каталог, IDisposable; заглушки RecordingView/RecordingHost записывают вызовы вида и окна; состояние фичи проверяется против поведения сегодняшнего кода (фича и есть перенесённый код).
- Методы с медиа/устройствами/таймерами: среди перенесённых таких нет. В тестах журнал null (строка «профили сохранены» не проверяется), члены окна подставлены заглушками, файл хранилища пишется во временный каталог.

### Прогон
- `dotnet build C:/work/dancelab-wt/feat-profiles/DanceLab.sln -p:NuitrackNet=...`: 0 ошибок, 0 предупреждений.
- `dotnet test C:/work/dancelab-wt/feat-profiles/DanceLab.sln --no-build -p:NuitrackNet=...`: не пройдено 0, пройдено 868, пропущено 1 (PointingRayTests.OwnerRecording_PointingRay_SolverConverges, пропуск существовал до задачи). DanceLab.Core.Tests 471/0, DanceLab.Capture.Tests 55/0, DanceLab.View.Tests 342/0 (включая 11 новых фактов).
- Регрессии с окном (pregame, duo, ui) не запускались — запрещено брифом.

### Не подтвердил / отклонения от буквы брифа
1. Свойство фичи названо `Profiles`, а не `profiles` из шаблона п. 4: имя `profiles` обязана занять пересылка хранилища `ProfileStoreState` в окне — её имя менять нельзя (чужие вызывающие не меняются). Два члена с именем `profiles` в одном классе — ошибка компиляции. Поле `_profiles` — по букве.
2. `IProfilesHost` реализован явными реализациями (`void IProfilesHost.EnsureHistory() => EnsureHistory();` — 8 строк в MainWindow.Profiles.cs) вместо «сделать internal»: неявная реализация требует public, internal не подходит (CS0535), а править файлы чужих областей (MainWindow.Play/Card/Ritual/Duo/Journal/Tutorial.cs, где живут эти члены) бриф запрещает. Поведение идентично: вызов через интерфейс ведёт к тем же членам.
3. Поля `duoSlotChoosing`, `duoSlotCreating`, `duoSlotProfiles`, `duoSoloAsked`, `remeasureProfileId` — по букве правила п. 2 (инициализатор не зависит от членов окна) перенесены в ProfilesFeature с пересылками в окне; при этом они используются областью login (параллельная задача). При слиянии параллельных задач ПМ может понадобиться решение об одном владельце этих полей (принцип 2) — сейчас OWNER-фича профилей.
4. Прогон регрессий с окном не выполнялся (запрещено) — сохранение поведения подтверждено только сборкой и безоконными тестами.
5. Инвентаризация `arch-facts-areas.md` не соответствует текущим файлам по номерам строк (составлена до разбиения окна на partial-файлы); разметка областей по ней сверена фактическим поиском методов.
