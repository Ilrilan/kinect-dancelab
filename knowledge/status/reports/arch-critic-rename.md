# Архитектурный критик: заготовка изменения T111f9 (снятие слова trial с имён игрока)

Вердикт: принять с замечаниями (7 обязательных правок в текст контракта до старта rn1).

Дата: 2026-12-25. Объект: specs/player/trial-rename-change.md (162 строки). Контекст: строка T111f9 в specs/player/trial-architecture.md:388, факты knowledge/status/reports/facts-t111f9-rename.md (706 строк, читал таблицы), specs/decisions.md (Д21-Д23), AGENTS.md копии (текст совпадает с основным, сверно diff --strip-trailing-cr). База принципов: .agents/skills/clean-architecture-review (SKILL.md, principles.md, smells.md, detectors.md). Режим: только чтение и поиск (git grep), сборка, тесты и git не запускались.

## 1. Соответствие решению владельца и правилам репозитория

Подтверждено:
- Решение владельца зафиксировано: Д22 (specs/decisions.md:49) с дословной цитатой 24.12.2026; объект ссылается на него (trial-rename-change.md:6).
- Меняются только имена: состав изменения объявлен (trial-rename-change.md:6); содержание спек не трогается, кроме двух заголовков и строки Drill-down (строки 27, 142); поведение закреплено S8 (строка 33: сборка, все тесты, полный прогон по шести наборам, сверка с базелью строк переходов).
- Формат данных не меняется: история попыток пишется через DTO, имя типа в JSON не попадает (TrialHistoryStore.cs:92 "JsonSerializer.Serialize(ToDto(attempt), SaveOptions)"), поэтому переименование AttemptRecord формат строки истории не меняет.
- Single Source of Truth: правило имён после волны живёт в одном месте, architecture.md (строка 157), решение живёт в журнале Д22; параллельной копии правила нет.
- XAML в проекте игры нет (git ls-files "tools/player_trial/*.xaml": 0), смена RootNamespace и AssemblyName не ломает pack-URI; ссылки на player_trial.exe в коде нет, только в docs/local-model.md:42 (покрыто rn4 "docs/").
- Пробелы: находки F1, F3, F4 в таблице ниже.

## 2. Новые имена таблиц А и Б

- Занятость подтверждена независимым поиском (git grep -w, src tools tests): ScoringParams, AttemptScorer, AttemptFrameScore, AttemptScoreAccumulator, AttemptScore, AttemptComparison, AttemptComparer, AttemptRecord, AttemptHistory, AttemptHistoryLineParser, AttemptHistoryStore, AttemptStatistics, AttemptSeqLookup, RunData, AttemptParams, WatchAttemptSession, RestartAttemptSessionAsync: по каждому 0 вхождений; пространство DanceLab.Player: 0; объявлений типов Player, RunData, AttemptParams, ScoringParams нет. Раздел 9 фактов (facts:663-688) не проверял ScoringParams, RunData, AttemptRecord, AttemptFrameScore, AttemptScoreAccumulator, AttemptComparison; настоящая проверка это закрывает.
- Смысл имён подтверждён чтением: ScoringParams держит пороги оценки и кривые скоринга (TrialParams.cs:9-38: DeadZone, Saturation, ErrorThreshold, ShiftWindow, MotionWeight, PoseScore01); AttemptRecord соответствует содержимому, "Одна попытка в истории профиля... Неизменяемая запись" (TrialAttempt.cs:5-9); RunData соответствует собственному словарю кода, "Разбор данных прогона (S49), общий для окна и тура" (TrialData.cs:10-14). Имя AttemptRecord оставляю как есть: альтернативы (AttemptHistoryLine) привязывают тип к формату хранения, AttemptRecord нейтральнее и точнее.
- Согласованность с соседями: семейство Attempt* уже живёт в окне (папка tools/player_trial/Attempt, 25 файлов с IAttemptHost, IAttemptActions и подобными; AttemptFeature.cs:30; HistoryFeature.cs:27), ядро получает AttemptScore, AttemptScorer, AttemptHistory без параллельных перечислений одного процесса.
- Z1 (замечание): свойства хост-интерфейсов переименовываются в AttemptParams "чтобы имя свойства не совпадало с именем типа" (trial-rename-change.md:90), но совпадение имени свойства и типа в C# законно и уже живёт в коде: IAttemptHost.cs:44 "TrialParams TrialParams { get; }". Имя AttemptParams на свойстве с порогами оценки вводит в заблуждение: это не параметры попытки, это пороги скоринга.
- F2 (важно): таблицы А и Б конфликтуют на имени TrialParams, см. таблицу находок.

## 3. Структура (таблица В)

- Конфликта с Д4 и Д5 нет: отдельные приложения не начаты; эталон сам уносит переход в src/DanceLab.Player в будущее (trial-architecture.md:65, "при переходе к src/DanceLab.Player части переносятся как есть").
- Правило "скрипты и пробы на Node TS в tools/" (Д18) не задето: игра на C#, прецедент WPF-инструмента в tools/ есть (sensor_view, пространство SensorView).
- Цена решения по умолчанию (папка остаётся в tools/) низкая: пространство DanceLab.Player переезд в src/ переносит без второй волны переименований, меняются только путь проекта и строка sln (таблица В, строки 96-102). Решение верно по правилу 6 AGENTS.md (цена задела против цены переделки) и принципу 12 эталона (без задела на будущее).
- Отступление от конвенции: инструменты в tools/ держат собственные пространства имён (SensorView, SensorProbe, VoiceProbe, PoseEval, facts:510), а player забирает DanceLab.Player. Смягчается тем, что будущий переезд в src/ это имя оправдает. Оставить по умолчанию, владелец может отменить (строка 12).
- Типы по имени Player отсутствуют; слово живёт как имя поля кортежа (facts:667, SceneCanvas.cs:135), безвредно.

## 4. Порядок задач rn1-rn5

- Сборка после каждого шага возможна: rn1 меняет ядро и места употребления в окне (токен TrialParams в 33 файлах, TrialAttempt в 48, facts:477,489); rn2 только окно; rn3 атомарно несёт папку, csproj, sln, ссылку View.Tests (таблица В) и 373 объявления пространства имён (facts:507); пропущенное употребление ловится сборкой, пропущенный комментарий нет. rn4 документов на сборку не влияет, rn5 проверяет.
- F2: rn1 и rn2 правят одни файлы и конфликтуют на имени TrialParams; слить в один проход по файлу или вести rn2 раньше rn1 (тогда оставшийся после rn2 токен TrialParams однозначно тип).
- Замена по границам слова с учётом регистра (строка 48) защищает от ложных срабатываний: "industrial" не совпадает с \btrial\b, идентификаторы задач T111f9 слова не содержат, глобальной замены trial на что-либо в таблицах нет (замены именованные, построчные), литералы данных защищены перечнем вне области (строка 39).
- Базели прогонов в data/ не трогаются: литералы player_trial_regress_*, _trial_, trial-regress-*, trial-shot-* остаются в коде (вне области, строка 39), сравнение строк переходов не меняется.
- F5: rn5 ищет остатки только по src, tools, tests (S7, строка 31; строка 158); обрывы ссылок в спеках, базе знаний, скиллах, AGENTS.md и docs проверкой не покрыты, а объём велик: trial-architecture.md упоминают 76 файлов, trial.md 88 (facts:561,588), в одном коде 568 ссылок на specs/player/trial-*.
- Что проверяется сборкой: типы, члены, пространство, пути проекта и sln. Что только поиском: строковые литералы вне вне-области (как в F1), ссылки в документах, заголовки.

## 5. Пропуски

Команда брифа по файлам (git grep -il trial) дала классы: спеки (включая переименовываемые и ссылающиеся specs/core, specs/studio, specs/catalog.md, specs/datasets.md, specs/decisions.md, specs/estimates.md), docs 2 файла, .agents 3 файла, AGENTS.md (строки 112, 121, 124, покрыто rn4), knowledge/INDEX.md, 16 заметок zettel, справочник player-architecture-map.md. README.md, CLAUDE.md, setup.cmd: 0 вхождений. Вне перечня rn4 остались:
- .zcode/agents/architect-critic.md:18, ссылка на specs/player/trial-architecture.md (F6);
- knowledge/status/STATUS.md, 169 вхождений (facts:597), не назван ни в rn4, ни во вне области (F4);
- docstring ссылки в tools/aist_import (F7, facts §8, строки 655-657).
Вторая команда брифа: 1634 строки со словом в src tools tests без player_trial, из них 522 токенов типов Trial[A-Z], 568 ссылок на спеки, 38 литералов имён данных, 32 члена в нижнем регистре и порядка 45 строк тегов сценариев вида "(trial T17)" и "player/trial Contract", которым таблицы не назначают замену (F3).

## 6. Файлы спеки (таблица Г)

## 6. Файлы спеки (таблица Г)

- Нарушения "одного владельца на занятие" нет: index.md держит карту домена и открытые вопросы (index.md:3, 9-13), player.md держит контракт настоящей игры. Объединять сейчас значило бы втащить неподтверждённый draft в realisation, против правила 6 AGENTS.md. Оставить структуру, ограничиться переименованием.
- Z3 (замечание): в Drill-down (index.md:51-58) строка корневого спеки переписывается в "Player: игрок" (trial-rename-change.md:142), а соседняя строка architecture.md остаётся "Устройство пробы игрока" (index.md:57): после волны две соседние строки одного списка описывают домен в разных словах. Согласовать обе строки или обе оставить.

## Таблица находок

F1 | блокирует | перенос без смены поведения, полнота контракта | MainWindow.Startup.cs:72 RecordCatalog.Load(Path.Combine(RepoRoot(), "specs", "player", "trial-set.txt")); StatsLaunch.cs:18 "specs/player/trial-set.txt"; таблица Г (trial-rename-change.md:135) переименовывает trial-set.txt в set.txt; в вне области (строка 39) литерала нет, в таблицах А-В его тоже нет | файл переименован, литерал в логике остался: после волны загрузка каталога ищет specs/player/trial-set.txt, которого нет; контракт не назначает задачу, где литерал правится; ловится только поиском rn5 или падением S8 | добавить строку в контракт: строковые литералы "specs/player/trial-set.txt" в MainWindow.Startup.cs и StatsLaunch.cs следуют за переименованием (specs/player/set.txt)
F2 | важно | детерминизм контракта, shotgun surgery | IAttemptHost.cs:44, IRestartOwner.cs:42 и IRecordCardHost.cs:67 (facts:536-538) объявляют "TrialParams TrialParams"; правило замены (trial-rename-change.md:48) меняет токены по границам слова; таблица А (строка 54) меняет TrialParams на ScoringParams в rn1, таблица Б (строка 88) меняет те же свойства на AttemptParams в rn2 | проход rn1 не отличит имя типа от имени свойства: свойства станут ScoringParams, строка таблицы Б со старым именем TrialParams не совпадёт, итог разойдётся с S4 молча, поиск S7 это не покажет | слить rn1 и rn2 в один проход по файлу (или вести rn2 раньше rn1) и прописать в контракте, как обходятся три свойства с именем TrialParams
F3 | важно | единый источник истины, честность сценария | замер: 1634 строки со словом (src tools tests, без player_trial); теги "(trial T17)" KinectPoseSource.cs:214, Frames.cs:94,128; "player/trial Contract" CanonicalFrame.cs:7; упоминания старых имён файлов SpeedTrack.cs:6 "TrialScorer.cs", StopPoseTracker.cs:159 "у TrialComparer"; заявление trial-rename-change.md:146 "в коде остаются только строковые литералы шаблонов имён данных" | теги сценариев и упоминания старых имён файлов в комментариях не имеют замены в таблицах и останутся после rn1-rn4: заявление строки 146 неверно, S7 найдёт их в конце как сюрприз | определить судьбу тегов в контракте: либо замена (trial T17 на player T17, имена файлов правит проход rn1 по комментариям), либо явно во вне области как исторические ссылки, по образцу идентификаторов задач; поправить строку 146
F4 | важно | единый источник истины, противоречие S5 и Contract | facts:597 STATUS.md 169 вхождений; перечень rn4 (trial-rename-change.md:140) называет INDEX.md, заметки, справочники, отчёты; S5 (строка 27) требует "ссылки во всех... базе знаний"; во вне области STATUS.md не назван | судьба knowledge/status/STATUS.md не определена: по S5 ссылки править надо, по перечню Contract он не покрыт | назвать knowledge/status/STATUS.md в rn4 (правка ссылок, по образцу S6) или внести во вне области
F5 | важно | проверяемость результата | S7 (trial-rename-change.md:31) и rn5 (строка 158) ищут остатки только по src, tools, tests; факты: 76 файлов ссылаются на trial-architecture.md, 88 на trial.md (facts:561,588) | обрыв ссылки в спеках, базе знаний, скиллах, AGENTS.md, docs никакой проверкой не покрыт | добавить в rn5 поиск старых форм ссылок (player/trial-X.md, specs/player/trial-X.md, trial-X.md) по specs, knowledge, .agents, AGENTS.md, docs
F6 | важно | ссылки ведут на новые имена | .zcode/agents/architect-critic.md:18 "default specs/player/trial-architecture.md"; .zcode в перечне rn4 (trial-rename-change.md:140) отсутствует | определение роли архитектурного критика останется со ссылкой на несуществующий файл, следующая проверка пойдёт по битому адресу | добавить .zcode/agents в перечень rn4
F7 | важно | границы области без двусмысленности | facts §8 (строки 655-657): tools/aist_import/music_speed.py:2,14,159,561 (trial-sound.md), canonical_export.py 11 мест (trial.md, trial-catalog.md), specs/datasets.md:59; вне области (trial-rename-change.md:40) исключает только опцию --trial и каталог data/derived/trial; факты помечают, что ссылки вне перечисленных мест не искались (facts:706) | папка названа во вне области, но ссылки в её docstring в области по словам "комментарии кода": исполнитель может пропустить папку по заголовку из строки 40 | перечислить в rn4 конкретные файлы и строки из раздела 8 фактов

## Метрики

- Строки: trial-rename-change.md 162; trial-architecture.md 408; facts-t111f9-rename.md 706; specs/player/index.md 57; specs/player/trial.md 558; TrialParams.cs 56; TrialAttempt.cs 69; TrialData.cs 117; IAttemptHost.cs 50.
- Таблицы контракта: А 13 типов, Б 14 строк, В 7 строк, Г 29 файлов.
- Детекторы (git grep, src tools tests): слово без player_trial 1634 строки; токены Trial[A-Z] 522; ссылки specs/player/trial-* 568; литералы имён данных 38; члены в нижнем регистре 32; теги сценариев порядка 45 строк; пространство PlayerTrial 373 объявлений, слово в 856 файлах (facts:507).
- Занятость: 17 новых имён, пространство DanceLab.Player и имена типов Player, RunData, AttemptParams, ScoringParams: 0 вхождений у каждого.
- Рёбра зависимостей: переименование не добавляет и не рвёт ни одного ребра; ребро tests/DanceLab.View.Tests к проекту игры сохраняется таблицей В (строка 101); в коде ядра ссылок на tools нет, только комментарии (RitualOutcomes.cs:6, Targets.PreGame.Login.cs:7, LoginRitualRule.cs:4).
- Владельцы сквозных занятий: изменение не вводит и не дублирует ни одного владельца, меняет только имена; подсчёт не применим.

## Не подтвердил

- Имена в data/ и базели прогонов: папки data/ в копии нет (facts:631); по основной папке не проверял по запрету брифа, беру раздел 7 фактов как есть.
- Поймает ли S8 разрыв из F1 без правки контракта: не прослежено, безусловно ли MainWindow.Startup.cs:72 грузит каталог и что делает RecordCatalog.Load при отсутствии файла.
- Скрипты ведущего в .pm: папки нет в копии, ссылки на tools/player_trial в них не проверены.
- Точное число тегов сценариев (F3): regex приблизительный, порядок 45 строк.
- Полнота TrialData.cs (читал до строки 60) и поведение RecordCatalog.Load: на вывод об именах не влияет.

## Итог

Вердикт: принять с замечаниями. Обязательные правки, все семь вносятся в текст trial-rename-change.md до старта rn1: F1 (литералы trial-set.txt), F2 (развязка rn1 и rn2 на TrialParams), F3 (судьба тегов сценариев и поправка строки 146), F4 (STATUS.md), F5 (поиск старых ссылок в rn5), F6 (.zcode/agents), F7 (docstring ссылки aist_import). Замечания необязательные: Z1 (имя AttemptParams на свойствах с порогами скоринга вводит в заблуждение; законность совпадения имени свойства и типа уже доказана кодом IAttemptHost.cs:44), Z2 (RunData двусмысленно с "прогоном" регрессии; допустимо по словарю кода, TrialData.cs:10), Z3 (несогласованные строки Drill-down index.md:56-57). Направление изменения верное и соответствует Д22, фактурная база добротная; контракту не хватает четырёх адресов (литерал set.txt, STATUS.md, .zcode, aist_import docstrings), одной развязки (rn1/rn2), одной поправки заявления (строка 146) и одного расширения проверки rn5.
