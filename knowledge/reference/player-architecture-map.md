# Карта устройства игры: слои, классы, швы, константы, данные

> Состояние кода: коммит `10c88eeb` (после изменений T112a1, T112a2, T112a3, T112a4, T112a5, T112a6, T112a8: сужение поверхностей носителя, карточки, входа и истории, состояние попытки в фиче попытки, имена членов к PascalCase). Таблицы собраны 26.12.2026 скриптом ведущего проекта прямо из кода и сверены с новым прогоном того же скрипта после T111f11 (33 строки таблиц заменены, строка снятого класса убрана) и после T111f12 (20 строк таблиц заменены: размеры изменённых файлов, состав поверхностей `IRecordCardHost`, `IAttemptView`, `IViewsHost`, `IViewsState`, строки фич и объём тестов окна; 29.12.2026) и после T109ze (23 строки таблиц заменены, класс `SecondViewLayout` добавлен: вторая сцена во втором виде; 29.12.2026) и после T112w (12 строк таблиц заменены, классы `MediaPositionWait`, `MediaPositionFact` и константа `MediaPositionFactKind` добавлены: ожидание факта в проверках времени носителя; 29.12.2026) и после T112a1, T112a2, T112a3, T112a4, T112a5, T112a6, T112a8 (строки таблиц заменены: пересчитаны `IAttemptActions`, `ICarrierEventsHost`, `IHistoryHost`, `ILoginHost`, `IRecordCardHost`, `IRestartOwner`, поверхности карточки и входа разбиты на узкие по потребителям, добавлены `INextUpAdvisorHost` и новые строки таблиц, ребро `HistoryFeature` к `AttemptFeature`; 31.12.2026) и после круга T112s (44 задачи, код на коммите `180bad80`: члены с типами окна в хост-интерфейсах фич заменены операциями поверхностей вида, set-члены состояния рестарта — операциями владельца, добавлены узкие поверхности, таблица швов точечно сверена с новым генератором; 01.01.2027); описания словами написаны ведущим по этим таблицам и по чтению кода.
> Эта версия заменяет карту от 21.12.2026 (коммит c7795d9), которая описывала код до рефакторинга 22-26.12.2026: тогда в области карты было 107 файлов и 44 интерфейса, а класс окна насчитывал 11919 строк кода. Сейчас в области 603 файла и 87 интерфейсов, класс окна разрезан на части, и ни один файл игры не длиннее 200 строк кода.
> Мерка: [architecture.md](../../specs/player/architecture.md) (карта частей, правила зависимостей, принципы 1-13). Если карта и спека расходятся, верна спека: карта её объясняет, а не заменяет.

## Как читать

- Сначала раздел «Коротко»: общая картина на одной странице.
- Дальше от общего к частному: проекты и папки, слои, запуск и такты, путь команды, части игры (фичи), швы (интерфейсы), классы по слоям, ядро и библиотеки, константы и словари, данные на диске, проверки, открытые места.
- Имена в кодовых кавычках (`MainWindow`, `ILoginHost`) это имена классов и файлов: по ним можно искать в репозитории.
- Схемы нарисованы языком Mermaid: на GitHub они показываются картинками, в простом редакторе виден их текст. Под каждой схемой стоит таблица с теми же фактами.
- «Строк кода» считаются без комментариев и пустых строк, как в правиле владельца о размере файлов (предел 200).
- Числа в таблицах собраны скриптом по именам типов. Там, где имя члена класса совпадает с именем типа (например `Program`, `SceneCheck`, `StartGate`), в подсчёте обращений возможны лишние единицы: на порядок чисел это не влияет, а выводы в тексте сверены с кодом вручную.

## Словарик терминов

| Слово | Что означает в этом проекте |
| --- | --- |
| Игра | приложение `tools/player`: одно окно WPF, в котором живут экраны до танца и сам танец. |
| Окно | класс `MainWindow` и его части (файлы `MainWindow.*.cs`, папка `Startup/`): собирает все части, соединяет их и тикает. Решений не принимает. |
| Вид | класс, который раскладывает элементы на экране и показывает состояние: `PreGameChrome` (экраны до танца), `GameChrome` (экран танца), `GestureOverlay` (слой жестового курсора) и их части. |
| Фича | часть игры, которая владеет состоянием своей области и исполняет назначенные ей действия: вход, профили, карточка записи, попытка, носители, ракурсы и другие. Фич 12. |
| Попытка | один проход танца: старт, отсчёт, танец, итоги. |
| Ход танца | то же, что попытка, с точки зрения автомата: шаги «ждём позу», «отсчёт», «играет», «пауза», «итоги». |
| Шов, поверхность | интерфейс, которым соединяются две части. Потребитель знает только шов, поставщик его реализует. |
| Поверхность окна | шов с именем `I<Имя>Host`: фича читает через него общее состояние окна; реализует окно. |
| Поверхность показа | шов с именем `I<Имя>View`: фича показывает через него; реализует вид. |
| Поверхность действий | шов с именем `I<Имя>Actions`: чужие фичи зовут через него эту фичу; реализует сама фича. |
| Держатель | небольшой класс, который реализует несколько швов и пересылает вызовы к настоящим данным (например `AttemptOwnerHost`). |
| Переходник | класс, который превращает сырой сигнал (жест, фраза, нажатие, клавиша) в команду игры. |
| Источник команд | то, откуда приходит команда: жест, голос, мышь, клавиатура или программа. |
| Таблица переходов | единый список строк «в таком состоянии по такой команде перейти туда и сделать то» (`PlayerFlow` в ядре). |
| Автомат | `FlowMachine`: чистое применение таблицы переходов к текущему состоянию. |
| Состояние | тройка «ступень, экран, шаг» (`FlowState`): до танца или танец, какой экран, какой шаг внутри экрана. |
| Цель | идентификатор кнопки или элемента, к которому относится нажатие (`Targets`): по нему таблица находит строку. |
| Действие, условие | именованные функции, которые называет строка таблицы: действие выполняет переход, условие решает, подходит ли строка. |
| Носители | видео и звук: два видео (`media`, `media2`) и звук скорости (`speedMedia`). |
| Журнал | `SessionJournal`: построчная запись всего, что происходит в сеансе (строки `flow`, `state`, `gesture`). |
| Сеанс, сессия | `PlayerSession`: кадры сенсора (скелеты людей), живые или из записи. |
| Ритуал | «три счёта» на входе: игра узнаёт игрока по сложению и калибрует сцену. |
| Призрак | фигура эталона на экране; кости окрашены по отклонению игрока. |
| Эталон | каноническая поза записи танца (`data/derived/trial/<имя>.canonical.json`), с которой сравнивается игрок. |
| Ракурс | положение виртуальной камеры показа: спереди, сзади, слева, справа. |
| Настройка | файл `data/settings/tuning.json`: время удержания и другие параметры, которые владелец подбирает сам. |
| Проверки, регрессии | программы без человека: сами открывают экраны, нажимают кнопки, читают, что показалось, и сравнивают с ожидаемым. |

## Коротко

- Игра это одно окно WPF (`tools/player`). Внутри восемь слоёв, снаружи внутрь: окно, виды, проверки и снимки, переходники, фичи, устройства, общие определения, ядро. Зависимость смотрит только внутрь: внешняя часть знает внутреннюю, внутренняя про внешнюю не знает.
- В игре 12 фич. Восемь ведут экраны до танца (вход, профили, карточка записи, быстрая проверка сцены, параметры и 3D сцена, полная настройка сцены, обучение, настройки) и четыре ведут ход танца (попытка, носители, ракурсы, история и советы).
- Любая команда идёт одним путём: источник (жест, голос, мышь, клавиатура, программа) → переходник → единый вход `UserInput` → проведение `FlowCoordinator` (условие строки, автомат, действие, строка журнала) → действие фичи → показ через поверхность показа. Команда без строки в таблице ничего не делает.
- Таблица переходов одна, в ядре (`src/DanceLab.Core/Flow/`): 24 экрана до танца и ступень танца, 20 видов команд, цели `Targets`, условия `PlayGuards` и `PreGameGuards`, шаги `PlaySteps`.
- Окно тикает раз в 33 миллисекунды (30 раз в секунду). Один тик обходит по порядку всех, кому нужно время. Отдельные часы: отсчёт (раз в секунду) и выгрузка модели советов (через 5 минут без вопросов).
- Фича соединяется с остальным тремя родами швов: поверхность окна (реализует окно), поверхность показа (реализует вид), поверхность действий (реализует сама фича). Всего интерфейсов 128: из них 48 поверхностей окна, 38 поверхностей показа, 14 поверхностей действий.
- Числа, которые владелец будет подбирать, лежат в трёх местах: константы в коде (раздел 9), файл настройки `data/settings/tuning.json` (время удержания) и реестр оценок в спеке (`specs/estimates.md`).
- Ядро `src/DanceLab.Core` не знает ни про окно, ни про WPF, ни про сенсор: чистые правила (жесты, ритуал, поза остановки, профили, сцена, каноническая поза, автомат).
- Проверки: 4126 тестов без окна в четырёх проектах (Core 1108, Capture 99, Voice 28, View 2891; прогон ведущего без окна 01.01.2027 на main после круга T112s; оконные тесты вида не подтверждены до перезагрузки машины) и прогоны с окном по шести наборам (экраны до танца, каталог, интерфейс, вдвоём, медиа, музыка).
- Что осталось открытым: раздел 12.

## 1. Проекты и папки

Решение `DanceLab.sln`. «Ссылается на» показывает, какой проект какой знает.

| Проект | Папка | Ссылается на | Что делает |
| --- | --- | --- | --- |
| `Player` | `tools/player` | `DanceLab.Core`, `DanceLab.View`, `DanceLab.Voice`, `DanceLab.Capture` и его две реализации | игра: окно, фичи, виды, проверки |
| `DanceLab.Core` | `src/DanceLab.Core` | `DanceLab.Capture` (только типы кадров для достройки суставов) | ядро: чистые правила без WPF |
| `DanceLab.View` | `src/DanceLab.View` | `DanceLab.Capture`, `DanceLab.Core` | общие помощники отрисовки скелета |
| `DanceLab.Voice` | `src/DanceLab.Voice` | ни на что в проекте | распознавание фраз и словарь голосовых команд |
| `DanceLab.Capture` | `src/DanceLab.Capture` | ни на что в проекте | кадры сенсора, запись и воспроизведение сеанса |
| `DanceLab.Capture.Kinect` | `src/DanceLab.Capture.Kinect` | `DanceLab.Capture` | источник кадров Kinect SDK 2.0 |
| `DanceLab.Capture.Nuitrack` | `src/DanceLab.Capture.Nuitrack` | `DanceLab.Capture` | источник кадров Nuitrack |
| `SensorView` | `tools/sensor_view` | захват, ядро, `DanceLab.View` | отдельный просмотр сенсора |
| `VoiceProbe` | `tools/voice_probe` | `DanceLab.Voice` | проверка голосовых команд без окна |
| `capture_report` | `tools/capture_report` | вне решения (скрипты на Node TS) | сводка по записям сеансов |
| тесты | `tests/` | см. раздел 11 | тесты без окна |

Внутри игры (`tools/player`, 566 файлов):

| Папка | Файлов | Что лежит |
| --- | --- | --- |
| корень | 283 | окно (`MainWindow.*.cs`, 29 файлов), виды и их части, устройства, общие перечисления |
| `Features/` | 121 | фичи, их сущности, поверхности и держатели |
| `Regression/` | 79 | проверки с окном по наборам |
| `Attempt/` | 26 | сущности хода танца: воспроизведение, рестарт, поза остановки, ожидание позы, данные попытки |
| `Startup/` | 18 | части окна: запуск, настройка, такты жестов |
| `Shots/` | 11 | снимки состояний и тур по моментам |
| `SceneSetup/` | 9 | сущности полной настройки сцены |
| `Input/` | 8 | переходники: единый вход, жесты, голос, мышь, клавиатура |
| `Login/` | 6 | сущности входа: счёт ритуала, вход вдвоём, поверхности |
| `Flow/` | 6 | проведение команды, реестры действий и условий, поверхности хода |

## 2. Слои и зависимости

Слои стоят снаружи внутрь; внешняя часть знает внутреннюю, внутренняя про внешнюю не знает. В таблицах ниже: сколько файлов и строк кода в каждом слое, кто кого использует и сколько раз.

Два слоя наперёд. «Проверки и снимки» стоят отдельным слоем: это программы без человека, которые управляют окном. По правилу спеки они должны общаться с игрой только через поверхность проверок `IGameChecks`, а сегодня читают виды напрямую (открытый вопрос T111f7i, раздел 12). «Общие определения» это небольшая группа перечислений и параметров запуска (`UiMode`, `AppMode`, `PlayArea`, `Options` и другие), которую читают все слои, поэтому она стоит глубже остальных.

Как файлы разложены по слоям: по папке (`Features/`, `Attempt/`, `Login/`, `SceneSetup/` это фичи; `Regression/` и `Shots/` это проверки; `Input/` и `Flow/` это переходники; `Startup/` это окно), в корне папки: файлы `MainWindow.*` это окно; классы, наследующие элемент WPF, это виды; остальное по имени (журнал, сенсор, голос и советчик это устройства; перечисления и параметры это общие определения). Несколько файлов-помощников лежат не в «своей» папке: так сложилось при дроблении, в таблицах они отнесены по смыслу.

| Слой | Файлов | Строк кода | Что делает (по спеке) |
| --- | --- | --- | --- |
| Окно | 52 | 4237 | сборка частей и тики |
| Виды | 169 | 14209 | раскладка, показ состояния, объявление команд элементов |
| Проверки и снимки | 104 | 11277 | автоматические прогоны с окном, снимки экранов, замеры без окна |
| Переходники | 24 | 1437 | единственный вход команд, проведение команды, перевод сигналов источников |
| Фичи | 164 | 11908 | состояние своей области и назначенные ей действия таблицы переходов |
| Устройства | 33 | 2533 | журнал, кадры сенсора, файлы, распознавание фраз, советчик |
| Общие определения | 18 | 514 | перечисления и параметры, которые читают все слои |
| Ядро: автомат | 37 | 2220 | таблица переходов и её применение к состоянию, без WPF |

Схема. Слои и ссылки между ними. Стрелка «использует».

```mermaid
flowchart LR
  L0["Окно"]
  L1["Виды"]
  L2["Проверки и снимки"]
  L3["Переходники"]
  L4["Фичи"]
  L5["Устройства"]
  L6["Общие определения"]
  L7["Ядро: автомат"]
  L0 -->|12 типов| L7
  L0 -->|6 типов| L6
  L0 -->|13 типов| L5
  L0 -->|75 типов| L4
  L0 -->|16 типов| L3
  L0 -->|10 типов| L2
  L0 -->|20 типов| L1
  L1 -->|5 типов| L7
  L1 -->|7 типов| L6
  L1 -->|3 типа| L5
  L1 -->|12 типов| L4
  L1 -->|3 типа| L3
  L2 -->|7 типов| L7
  L2 -->|6 типов| L6
  L2 -->|10 типов| L5
  L2 -->|12 типов| L4
  L2 -->|4 типа| L3
  L2 -->|8 типов| L1
  L2 -->|1 тип| L0
  L3 -->|7 типов| L7
  L3 -->|2 типа| L6
  L3 -->|2 типа| L5
  L3 -->|2 типа| L1
  L4 -->|6 типов| L7
  L4 -->|7 типов| L6
  L4 -->|11 типов| L5
  L4 -->|7 типов| L3
  L4 -->|2 типа| L2
  L4 -->|18 типов| L1
  L5 -->|1 тип| L6
  L5 -->|1 тип| L3
  L5 -->|3 типа| L1
  L6 -->|1 тип| L5
  L6 -->|1 тип| L2
  L6 -->|1 тип| L1
  L6 -->|1 тип| L0
  L7 -->|1 тип| L3
  L7 -->|1 тип| L1
  L7 -->|1 тип| L0
```

| Кто использует → кого | Типов | Обращений | Направление |
| --- | --- | --- | --- |
| Окно → Ядро: автомат | 12 | 328 | внутрь |
| Окно → Общие определения | 6 | 57 | внутрь |
| Окно → Устройства | 13 | 68 | внутрь |
| Окно → Фичи | 75 | 530 | внутрь |
| Окно → Переходники | 16 | 58 | внутрь |
| Окно → Проверки и снимки | 10 | 18 | внутрь |
| Окно → Виды | 20 | 76 | внутрь |
| Виды → Ядро: автомат | 5 | 474 | внутрь |
| Виды → Общие определения | 7 | 91 | внутрь |
| Виды → Устройства | 3 | 53 | внутрь |
| Виды → Фичи | 12 | 43 | внутрь |
| Виды → Переходники | 3 | 51 | внутрь |
| Проверки и снимки → Ядро: автомат | 7 | 286 | внутрь |
| Проверки и снимки → Общие определения | 6 | 49 | внутрь |
| Проверки и снимки → Устройства | 10 | 31 | внутрь |
| Проверки и снимки → Фичи | 12 | 107 | внутрь |
| Проверки и снимки → Переходники | 4 | 20 | внутрь |
| Проверки и снимки → Виды | 8 | 54 | наружу |
| Проверки и снимки → Окно | 1 | 362 | наружу |
| Переходники → Ядро: автомат | 7 | 92 | внутрь |
| Переходники → Общие определения | 2 | 14 | внутрь |
| Переходники → Устройства | 2 | 14 | внутрь |
| Переходники → Виды | 2 | 4 | наружу |
| Фичи → Ядро: автомат | 6 | 200 | внутрь |
| Фичи → Общие определения | 7 | 114 | внутрь |
| Фичи → Устройства | 11 | 145 | внутрь |
| Фичи → Переходники | 7 | 35 | наружу |
| Фичи → Проверки и снимки | 2 | 7 | наружу |
| Фичи → Виды | 18 | 70 | наружу |
| Устройства → Общие определения | 1 | 6 | внутрь |
| Устройства → Переходники | 1 | 1 | наружу |
| Устройства → Виды | 3 | 6 | наружу |
| Общие определения → Устройства | 1 | 2 | наружу |
| Общие определения → Проверки и снимки | 1 | 2 | наружу |
| Общие определения → Виды | 1 | 1 | наружу |
| Общие определения → Окно | 1 | 2 | наружу |
| Ядро: автомат → Переходники | 1 | 1 | наружу |
| Ядро: автомат → Виды | 1 | 1 | наружу |
| Ядро: автомат → Окно | 1 | 1 | наружу |

Ссылки наружу (внутренний слой знает внешний). Перечислены все: какая часть → какой тип, обращений, где пример.

| Слои | Ссылок | Что именно (часть → тип, обращений, пример) |
| --- | --- | --- |
| Проверки и снимки → Окно | 64 | `Regression/CatalogCameraRegression` → `MainWindow` (29, `Regression/CatalogCameraRegression.cs:27`); `Regression/CatalogBrowseRegression` → `MainWindow` (21, `Regression/CatalogBrowseRegression.cs:28`); `Regression/PreGameVoiceSpeedAngleRegression` → `MainWindow` (19, `Regression/PreGameVoiceSpeedAngleRegression.cs:27`); `Regression/PreGameStylesRecordsRegression` → `MainWindow` (14, `Regression/PreGameStylesRecordsRegression.cs:29`); `Regression/UiPreviewOfferRegression` → `MainWindow` (13, `Regression/UiPreviewOfferRegression.cs:30`); `Regression/PreGameHistoryAttemptsRegression` → `MainWindow` (12, `Regression/PreGameHistoryAttemptsRegression.cs:26`); `Regression/CatalogVoiceTabsRegression` → `MainWindow` (11, `Regression/CatalogVoiceTabsRegression.cs:25`); `Regression/UiGameScreensRegression` → `MainWindow` (11, `Regression/UiGameScreensRegression.cs:25`); `Regression/CatalogRunsRegression` → `MainWindow` (10, `Regression/CatalogRunsRegression.cs:25`); `Regression/CatalogRingCardsRegression` → `MainWindow` (9, `Regression/CatalogRingCardsRegression.cs:28`); `Regression/PreGameSceneSetupAnswersRegression` → `MainWindow` (9, `Regression/PreGameSceneSetupAnswersRegression.cs:30`); `Regression/PreGameMenuRegression` → `MainWindow` (8, `Regression/PreGameMenuRegression.cs:26`); `Regression/PreGameStyleGesturesRegression` → `MainWindow` (8, `Regression/PreGameStyleGesturesRegression.cs:27`); `Regression/PreGameProfileEditorRegression` → `MainWindow` (7, `Regression/PreGameProfileEditorRegression.cs:24`); и ещё 50 |
| Фичи → Виды | 38 | `UserBodyDisplay` → `GhostLengths` (5, `Features/UserBodyDisplay.cs:26`); `SettingsFeature` → `SettingsStyles` (4, `Features/SettingsFeature.cs:160`); `IRecordCardHost` → `GhostCanvas` (4, `Features/IRecordCardHost.cs:76`); `RecordCardHostBridge` → `GhostCanvas` (4, `Features/RecordCardHostBridge.cs:62`); `SceneFeature` → `SceneCanvas` (4, `Features/SceneFeature.cs:29`); `RecordCardState` → `ViewCameraLabels` (4, `RecordCardState.cs:210`); `Attempt/FinalCardTexts` → `GameChrome` (3, `Attempt/FinalCardTexts.cs:66`); `Attempt/FinalCardTexts` → `DuoFinalColumn` (3, `Attempt/FinalCardTexts.cs:66`); `RecordCardState` → `RecordCardTexts` (3, `RecordCardState.cs:249`); `ViewsFeature` → `AngleRing` (2, `Features/ViewsFeature.cs:62`); `Attempt/IAttemptView` → `GameChrome` (2, `Attempt/IAttemptView.cs:80`); `Attempt/IAttemptView` → `DuoFinalColumn` (2, `Attempt/IAttemptView.cs:80`); `IViewsHost` → `GhostCanvas` (2, `Features/IViewsHost.cs:33`); `ProfilesLibrary` → `HistoryScreen` (2, `ProfilesLibrary.cs:55`); и ещё 24 |
| Проверки и снимки → Виды | 17 | `Regression/DuoLoginEntranceRegression` → `LoginScreenProbe` (13, `Regression/DuoLoginEntranceRegression.cs:53`); `Regression/DuoLoginProfilesRegression` → `LoginScreenProbe` (8, `Regression/DuoLoginProfilesRegression.cs:117`); `Regression/PreGameLoginRegression` → `LoginScreenProbe` (4, `Regression/PreGameLoginRegression.cs:217`); `Regression/PreGameRitualProfilesRegression` → `LoginScreenProbe` (4, `Regression/PreGameRitualProfilesRegression.cs:103`); `Regression/PreGameUiChecks` → `LoginScreenProbe` (4, `Regression/PreGameUiChecks.cs:58`); `Regression/UiStopPosePauseRegression` → `GameChrome` (3, `Regression/UiStopPosePauseRegression.cs:87`); `Regression/PreGameVoiceSpeedAngleRegression` → `GameStyle` (3, `Regression/PreGameVoiceSpeedAngleRegression.cs:68`); `Regression/PreGameTutorialStepsRegression` → `GestureHints` (3, `Regression/PreGameTutorialStepsRegression.cs:116`); `Regression/UiSettingsRegression` → `GestureHints` (3, `Regression/UiSettingsRegression.cs:57`); `Regression/UiSettingsRegression` → `PreGameChrome` (2, `Regression/UiSettingsRegression.cs:55`); `Regression/CatalogBrowseRegression` → `CameraRingView` (1, `Regression/CatalogBrowseRegression.cs:210`); `Regression/CatalogUi` → `GameStyle` (1, `Regression/CatalogUi.cs:119`); `Regression/PreGameUiChecks` → `GameStyle` (1, `Regression/PreGameUiChecks.cs:160`); `Shots/TourTsvRow` → `GhostCanvas` (1, `Shots/TourTsvRow.cs:28`); и ещё 3 |
| Фичи → Переходники | 17 | `GestureTargetScanner` → `GestureTarget` (7, `Features/GestureTargetScanner.cs:64`); `LoginReturn` → `FlowCoordinator` (2, `Features/LoginReturn.cs:24`); `LoginDuoAnswers` → `IPreGameFlow` (2, `Features/LoginDuoAnswers.cs:51`); `LoginDuoStep` → `IPreGameFlow` (2, `Features/LoginDuoStep.cs:26`); `LoginFeature` → `IPreGameFlow` (2, `Features/LoginFeature.cs:39`); `LoginSoloStep` → `IPreGameFlow` (2, `Features/LoginSoloStep.cs:32`); `SceneCheckRunner` → `IPreGameFlow` (2, `Features/SceneCheckRunner.cs:25`); `SceneSetupPlaceStep` → `IPreGameFlow` (2, `Features/SceneSetupPlaceStep.cs:22`); `SceneSetupTickRouter` → `IPreGameFlow` (2, `Features/SceneSetupTickRouter.cs:21`); `TutorialFeature` → `IPreGameFlow` (2, `Features/TutorialFeature.cs:38`); `TutorialStepTicker` → `IPreGameFlow` (2, `Features/TutorialStepTicker.cs:24`); `Login/DuoLogin` → `HeadAnswerTracker` (2, `Login/DuoLogin.cs:61`); `SettingsFeature` → `InputOptions` (2, `Features/SettingsFeature.cs:86`); `SceneCheckFeature` → `IPreGameFlow` (1, `Features/SceneCheckFeature.cs:69`); и ещё 3 |
| Устройства → Виды | 4 | `RecordCatalog` → `GenreLabels` (2, `RecordCatalog.cs:21`); `RecordOrder` → `GenreLabels` (2, `RecordOrder.cs:16`); `TrackClock` → `StartGate` (1, `TrackClock.cs:19`); `VoiceController` → `VoicePhraseWindow` (1, `VoiceController.cs:30`) |
| Фичи → Проверки и снимки | 2 | `CaptureGestureTracker` → `CaptureCursorSample` (4, `Features/CaptureGestureTracker.cs:43`); `CaptureGestureTracker` → `CursorFrameSample` (3, `Features/CaptureGestureTracker.cs:44`) |
| Переходники → Виды | 2 | `GestureController` → `HaloLayout` (2, `GestureController.cs:254`); `GestureController` → `RayCursor` (2, `GestureController.cs:48`) |
| Общие определения → Проверки и снимки | 1 | `Options` → `AdvisorCheck` (2, `Options.cs:107`) |
| Общие определения → Окно | 1 | `OptionsTour` → `DoubleList` (2, `OptionsTour.cs:39`) |
| Ядро: автомат → Переходники | 1 | `Core/FlowModel` → `Gesture` (1, `Core/Flow/FlowModel.cs:84`) |
| Общие определения → Устройства | 1 | `Options` → `JournalPrint` (2, `Options.cs:138`) |
| Ядро: автомат → Окно | 1 | `Core/FlowModel` → `Program` (1, `Core/Flow/FlowModel.cs:88`) |
| Общие определения → Виды | 1 | `Options` → `SceneCheck` (1, `Options.cs:117`) |
| Ядро: автомат → Виды | 1 | `Core/Screens` → `SceneCheck` (1, `Core/Flow/Screens.cs:63`) |
| Устройства → Переходники | 1 | `VoiceController` → `VoiceStateResolver` (1, `VoiceController.cs:144`) |

## 3. Запуск игры и такты

### Старт

Порядок запуска (файл и строка на коммите карты):

1. `Program.Main` (`tools/player/Program.cs:13`): разбор ключей запуска (`Options.Parse`), режимы без окна (замеры, статистика, проверка советчика), затем создание окна `new MainWindow(opts)` и `app.Run(window)`.
2. Конструктор окна (`tools/player/MainWindow.cs:258`) собирает части по порядку:
   - журнал: `WindowJournal.Start` (папка `data/sessions`);
   - настройка: `WindowSettingsLoader.ApplyTuning` (читает `data/settings/tuning.json`, раздаёт время удержания трекерам), `ApplyAppearance` (`data/settings/appearance.json`);
   - оформление окна: `WindowChromeSetup` (размер по рабочей области, отладочная панель `DebugPanelView`, кольцо камер `CameraRingView`, события носителей `CarrierEvents`);
   - виды: `WindowViewParts` (видео, итоговый экран `FinalScreenView`, панель сенсора `SensorPanelView`, экран вдвоём `DuoScreenView`, оболочка игрового экрана `HudShellView`);
   - вход и автомат: `WindowCommandInput` (включатели `InputOptions`, автомат `FlowMachine(PlayerFlow.Table, FlowState.PreGame(Login))`, реестры `FlowActions` и `FlowGuards`, читатели шагов, координатор `FlowCoordinator`, единый вход `UserInput`, поверхности хода `AttemptFlow` и `PreGameFlow`, переходники `GestureInput`, `PointerInput`, `KeyboardInput`, устройство голоса `VoiceController` и переходник `VoiceInput`);
   - профили и советчик: `WireProfiles` (создаёт `AdvisorClient`);
   - подписки экранов, клавиши (`PreviewKeyDown` → `WindowKeys`), таймер тика (`timer.Tick`, 33 миллисекунды), событие загрузки окна `Loaded` → `ApplyStartup`.
3. `ApplyStartup` → `WindowStartup.Apply` (`Startup/WindowStartup.cs:18`): план запуска `StartupPlan.From` (что открыть по ключам, путь сцены), чтение сцены `SceneStore.Load` (`data/scene/scene.json`), затем одна из двух ветвей:
   - игровая (`WindowStartupGame.RunAsync`): игровое оформление, каталог `RecordCatalog.LoadGame` и таблица показателей `data/derived/trial/stats.tsv`, демо-история, профили `StartupProfiles.Load`, первый экран входа `ShowLogin`; после загрузки проверки и снимки, если они запрошены ключами;
   - прямая (`WindowStartupDirect.RunAsync`): сразу загрузить запись `opts.Seq` и запустить танец; так работают прогоны регрессий, тур и снимки.
4. Сенсор: `StartAsync` → `SensorSessionController.StartAsync` (`Features/SensorSessionController.cs:134`): `PlayerSession.Create` (живой сенсор) или `CreateReplay` (запись сеанса), подписки на кадры, запись сеанса `LiveRecorder` по кнопке.

Фичи создаются не в конструкторе, а при первом обращении: в каждом файле области (`MainWindow.Login.cs`, `MainWindow.Play.cs` и так далее) стоит свойство вида `private LoginFeature loginFeature => _loginFeature ??= new LoginFeature(...)`. Кто какую фичу создаёт: последний абзац раздела 5.

### Такты

В игре три таймера и два источника кадров.

| Источник | Период | Что вызывает | Где создаётся |
| --- | --- | --- | --- |
| `window.timer` | 33 мс (30 раз в секунду) | `OnTick` → `TickCore` | `MainWindow.cs:197`, подписка `:331` |
| `countdownTimer` | 1 с | `CountdownTick` → команда `CountdownTick` в автомат | `MainWindow.cs:65`, `WindowChromeSetup.cs:52` |
| `AdvisorUnloadTimer` | 5 минут после последнего вопроса | выгрузка модели советов | `AdvisorClient.cs:31` |
| кадры сенсора | по сенсору | событие `FrameReceived`: `PlayerSession` (скелет), окно (пол, кадры записи, время кадра) | `DanceLab.Capture/Frames.cs:209`, подписки `SensorSessionController.cs:180-182` |
| кадры записи | по записи | `ReplayPoseSource.FrameReceived` | `DanceLab.Capture/ReplayPoseSource.cs:91` |

Порядок одного тика (`TickCore`, `MainWindow.Startup.cs:58-136`):

1. Счётчик тиков; сторож часов рестарта; сторож сеанса попытки (`AttemptSessionWatchdog`).
2. Пол: отслеживание каждый тик, пересчёт раз в 30 тиков; выбор игрока `UpdatePlayerPicker`; строка журнала о сенсоре.
3. Звук скорости, второй вид, живая 3D сцена (или вид сцены сенсора в режиме «Сцена»).
4. Ритуал входа; жесты (`WindowGestureTick.Update`: курсор, цели, удержания, кивок и покачивание).
5. Быстрая проверка сцены, полная настройка сцены, обучение, голос, раскладка вдвоём.
6. Танец: кадр видео и время трека; конец музыки; шаг кадра (`attemptFeature` → `parts.VideoFrame`); эталон для призраков; живой тик игрока (`parts.LiveRun`); поза остановки; ожидание начальной позы; зоны.
7. Раз в шесть тиков: надписи табло (`parts.HudOps`) и игровой экран (`GameChrome`).

Журнал обнимает тик: `journal.BeginTick` перед `TickCore` и `journal.EndTick` после.

## 4. Путь команды и таблица переходов

По шагам:

1. Источник: жест (кивок, покачивание, удержание курсора на цели, вторая рука в сторону, нога), голосовая фраза, нажатие кнопки, клавиша или программа (регрессия, таймер отсчёта).
2. Переходник переводит сырой сигнал в команду: `GestureInput`, `VoiceInput`, `PointerInput`, `KeyboardInput`. У каждого свой поставщик: жесты идут через владельца курсора `GestureController`, голос через `VoiceInput` и словарь фраз из библиотеки `DanceLab.Voice` (переходник переводит фразу в команду одной таблицей соответствия и не читает состояние окна, T111f11b).
3. Единый вход `UserInput`: принимает команду, при необходимости переносит выполнение в поток интерфейса.
4. Проведение `FlowCoordinator`: читает состояние автомата, находит строку таблицы по состоянию и команде, проверяет условие строки (`FlowGuards`), переводит автомат (`FlowMachine`), выполняет действие (`FlowActions`) и пишет строку журнала `flow`.
5. Действие принадлежит фиче: каждая фича регистрирует свои действия в `FlowActions` по именам из `PlayerFlow.Actions`.
6. Показ: фича зовёт свою поверхность показа, вид рисует.

Что лежит в ядре (`src/DanceLab.Core/Flow/`):

| Часть | Что это | Число |
| --- | --- | --- |
| `Stage` | ступень: до танца (`PreGame`) или танец (`Play`) | 2 |
| `PreGameScreen` | экран до танца | 24 |
| `CommandKind` | вид команды (`Confirm`, `Cancel`, `Press`, `Back`, `PageNext` и другие) | 20 |
| `FlowSource` | откуда пришла команда: жест, голос, мышь, клавиатура, программа | 5 |
| `FlowState` | состояние: ступень, экран, шаг | |
| `FlowKey` | ключ строки: вид команды и цель (для нажатия) | |
| `FlowEdge` | строка таблицы: условие, куда перейти, какое действие | |
| `PlayerFlow` | сама таблица: собирается при первом обращении из строк экранов, пяти семейств строк до танца (`Record`, `Login`, `Profiles`, `Scene`, `Misc`) и строк ступени танца | 13 файлов `PlayerFlow.*.cs` |
| `Targets` | идентификаторы целей (кнопок и элементов) | 144 имени (117 констант и 27 строителей), файлы `Targets*.cs` по пяти семействам |
| `PlaySteps`, `PreGameSteps` | имена шагов танца и шагов экранов до танца | 11 и 5 семейств |
| `PlayGuards`, `PreGameGuards` | имена условий строк | 12 и 47 |
| `RitualOutcomes` | исходы счёта ритуала | 6 |

Файлы таблицы: `PlayerFlow.cs` (сборка), `PlayerFlow.Screens.cs` (возвраты между экранами), `PlayerFlow.PreGame.*.cs` (пять семейств строк до танца), `PlayerFlow.Play*.cs` (строки танца: старт, пауза, экраны паузы).

Регистрации в игре: `Flow/FlowActions.cs` и `Flow/FlowGuards.cs` это словари «имя → функция», которые заполняют фичи; `Flow/PreGameStepReaders.cs` это словарь «экран → читатель шага», который заполняет окно (`MainWindow.Flow.*.cs`).

Одно место осталось вне таблицы (мост, до T111f5d): признак «окно показывает экраны до танца или танец» пишет код входа напрямую (`Features/LoginEntryStep.cs:81`). Голосовые команды с 26.12.2026 (T111f11) идут через общий вход: переходник `VoiceInput` переводит фразу в команду одной таблицей соответствия, не читая экран и ступень окна; прежний маршрут окна (`Startup/WindowVoiceRoute.cs`) снят. Служебные входы, оставшиеся прямыми (отладочная панель, клавиши оформления, ползок кадра и другие), перечислены в спеке [architecture.md](../../specs/player/architecture.md), раздел «Переходники».

Схема. Путь команды: источник → переходник → единый вход → проведение → действие фичи → показ.

```mermaid
flowchart LR
  nGestureController[GestureController]
  nVoiceController[VoiceController]
  nGestureInput[GestureInput]
  nVoiceInput[VoiceInput]
  nPointerInput[PointerInput]
  nKeyboardInput[KeyboardInput]
  nUserInput[UserInput]
  nFlowCoordinator[FlowCoordinator]
  nFlowGuards[FlowGuards]
  nFlowMachine[FlowMachine]
  nPlayerFlow[PlayerFlow]
  nFlowActions[FlowActions]
  nFlowActions -->|действия регистрируют фичи| FS["Фичи"]
  FS --> V["Виды через поверхности показа"]
```

| Тип | Слой | Отвечивает за | Кто использует |
| --- | --- | --- | --- |
| `GestureController` | Переходники | владелец жестового курсора: курсор, цели, ореолы, кивок и покачивание, удержание, строки журнала о курсоре | `Input/GestureInput`, `MainWindow.Input` |
| `VoiceController` | Устройства | расознавание голосовых фраз (устройство) | `SettingsFeature`, `VoiceGate`, `Input/VoiceInput`, `InputWindowHost`, `MainWindow.Input`, `MainWindow.Settings`, `Startup/WindowCommandInput`, `VoicePhraseWindow` |
| `GestureInput` | Переходники | перевод сигналов жестового курсора в команды | `MainWindow.Input`, `Startup/WindowCommandInput` |
| `VoiceInput` | Переходники | перевод услышанных фраз в команды | `MainWindow`, `Startup/WindowCommandInput` |
| `PointerInput` | Переходники | перевод нажатий элементов мышью в команды | `MainWindow`, `Startup/WindowCommandInput` |
| `KeyboardInput` | Переходники | перевод нажатий клавиш в команды | `MainWindow`, `Startup/WindowCommandInput` |
| `UserInput` | Переходники | единственный вход команд в игру (с маршалингом в поток интерфейса) | `Flow/AttemptFlow`, `Flow/PreGameFlow`, `Input/GestureInput`, `Input/KeyboardInput`, `Input/PointerInput`, `Input/VoiceInput`, `MainWindow`, `Startup/WindowCommandInput` |
| `FlowCoordinator` | Переходники | проведение команды: условие строки, автомат, действие, строка журнала перехода | `LoginReturn`, `Flow/AttemptFlow`, `MainWindow`, `Startup/WindowCommandInput` |
| `FlowGuards` | Переходники | реестр условий, которые называет таблица переходов | `Flow/FlowCoordinator`, `MainWindow`, `MainWindow.Flow.Login`, `MainWindow.Flow.Misc`, `MainWindow.Flow.Profiles`, `MainWindow.Flow.Record`, `MainWindow.Flow.Scene`, `Startup/WindowCommandInput` |
| `FlowMachine` | Ядро: автомат | чистый автомат: применение таблицы переходов к состоянию | `Flow/AttemptFlow`, `Flow/FlowCoordinator`, `MainWindow`, `Startup/WindowCommandInput` |
| `PlayerFlow` | Ядро: автомат | таблица переходов уровня экранов (данные, единый источник) | `GameChrome.NoButton`, `PreGameChrome.Header`, `Regression/PreGameAssumedSceneCheckRegression`, `Regression/PreGameRitualProfilesRegression`, `Regression/PreGameSceneCheckRegression`, `Startup/WindowCommandInput`, `Core/PlayerFlow.PreGameSteps` |
| `FlowActions` | Переходники | реестр действий, которые называет таблица переходов | `Flow/FlowCoordinator`, `MainWindow`, `MainWindow.Flow.Login`, `MainWindow.Flow.Misc`, `MainWindow.Flow.Profiles`, `MainWindow.Flow.Record`, `MainWindow.Flow.Scene`, `Startup/WindowCommandInput` |

Схема. Что создаёт окно (главный класс `MainWindow` и его части).

| Слой | Что создаёт окно |
| --- | --- |
| Окно | `CarrierWindowHost`, `InputWindowHost`, `StartupPlan`, `WindowSettingsState` |
| Виды | `CameraRingView`, `DebugPanelView`, `DuoLayoutView`, `DuoScreenView`, `DuoZoneRenderer`, `FinalScreenView`, `GameChrome`, `GestureOverlay`, `GhostCanvas`, `HudShellView`, `PreGameChrome`, `SensorPanelView`, `UserBody` |
| Проверки и снимки | `ShotDrivers` |
| Переходники | `AttemptFlow`, `FlowActions`, `FlowCoordinator`, `FlowGuards`, `GestureController`, `GestureInput`, `GestureTarget`, `InputOptions`, `KeyboardInput`, `PointerInput`, `PreGameFlow`, `PreGameStepReaders`, `UserInput`, `VoiceInput` |
| Фичи | `AttemptFeature`, `CaptureGestureTracker`, `CarrierEvents`, `CarrierState`, `DuoAttemptRunner`, `DuoEntryOps`, `EdgePagerDriver`, `GesturePlaneResolver`, `GesturePosePicker`, `GestureTargetScanner`, `HistoryFeature`, `LoginFeature`, `LoginReturn`, `MediaFeature`, `ProfilesFeature`, `RecordCardFeature`, `ReplayClock`, `RestartState`, `SceneCheckFeature`, `SceneFeature`, `SceneSetupFeature`, `SceneSetupSolver`, `SceneSetupState`, `SensorSessionController`, `SessionRecorder`, `SettingsFeature`, `TutorialFeature`, `UiModeSwitcher`, `ViewsFeature`, `VoiceGate`, `WindowLoginState`, `WindowRitualState` |
| Устройства | `AdvisorClient`, `TrackClock`, `VoiceController` |
| Ядро: автомат | `FlowMachine` |

Кто создаёт главные части: `AttemptFeature`: `MainWindow.Play`; `HistoryFeature`: `MainWindow.Advisor`; `LoginFeature`: `MainWindow.Login`; `MediaFeature`: `MainWindow.Media`; `ProfilesFeature`: `MainWindow.Profiles`; `RecordCardFeature`: `MainWindow.Card`; `SceneCheckFeature`: `MainWindow.SceneCheck`; `SceneFeature`: `MainWindow.Scene3d`; `SceneSetupFeature`: `MainWindow.SceneSetup`; `SettingsFeature`: `MainWindow.Settings`; `TutorialFeature`: `MainWindow.Tutorial`; `ViewsFeature`: `MainWindow.Views`.

## 5. Части игры: фичи и их швы

Фича владеет состоянием своей области и исполняет назначенные ей действия таблицы переходов. У каждой фичи три рода швов:

```mermaid
flowchart LR
  W["Окно (MainWindow)"] -- "реализует IИмяHost" --> F["Фича"]
  V["Вид (PreGameChrome, GameChrome)"] -- "реализует IИмяView" --> F
  F -- "реализует IИмяActions" --> O["Другие фичи"]
```

- `I<Имя>Host` (поверхность окна): фича читает через неё общее состояние окна. По спеке этот шов временный и сужается с каждым шагом.
- `I<Имя>View` (поверхность показа): фича показывает через неё, реализует вид.
- `I<Имя>Actions` (поверхность действий): чужие фичи зовут через неё эту фичу, реализует сама фича.

Схема и таблицы ниже: кто из фич кого зовёт, за что каждая фича отвечает, сколько в ней строк кода и какие у неё швы (в скобках число членов).

Схема. Кто из фич кого зовёт (стрелка «зовёт через поверхность действий»).

```mermaid
flowchart TB
  subgraph pre["До игры"]
    nLoginFeature[Login]
    nProfilesFeature[Profiles]
    nRecordCardFeature[RecordCard]
    nSceneCheckFeature[SceneCheck]
    nSceneFeature[Scene]
    nSceneSetupFeature[SceneSetup]
    nSettingsFeature[Settings]
    nTutorialFeature[Tutorial]
  end
  subgraph run["Ход танца"]
    nAttemptFeature[Attempt]
    nHistoryFeature[History]
    nMediaFeature[Media]
    nViewsFeature[Views]
  end
  nAttemptFeature --> nHistoryFeature
  nAttemptFeature --> nRecordCardFeature
  nAttemptFeature --> nMediaFeature
  nAttemptFeature --> nSceneFeature
  nAttemptFeature --> nViewsFeature
  nAttemptFeature --> nLoginFeature
  nHistoryFeature --> nAttemptFeature
  nHistoryFeature --> nRecordCardFeature
  nHistoryFeature --> nSceneCheckFeature
  nHistoryFeature --> nSceneSetupFeature
  nLoginFeature --> nProfilesFeature
  nLoginFeature --> nSceneCheckFeature
  nMediaFeature --> nAttemptFeature
  nMediaFeature --> nHistoryFeature
  nMediaFeature --> nRecordCardFeature
  nMediaFeature --> nLoginFeature
  nProfilesFeature --> nAttemptFeature
  nProfilesFeature --> nHistoryFeature
  nProfilesFeature --> nRecordCardFeature
  nProfilesFeature --> nTutorialFeature
  nProfilesFeature --> nLoginFeature
  nRecordCardFeature --> nAttemptFeature
  nRecordCardFeature --> nHistoryFeature
  nRecordCardFeature --> nMediaFeature
  nRecordCardFeature --> nViewsFeature
  nRecordCardFeature --> nLoginFeature
  nSceneSetupFeature --> nSceneCheckFeature
  nSettingsFeature --> nRecordCardFeature
  nTutorialFeature --> nProfilesFeature
  nTutorialFeature --> nSceneCheckFeature
  nTutorialFeature --> nSettingsFeature
  nViewsFeature --> nAttemptFeature
  nViewsFeature --> nRecordCardFeature
  nViewsFeature --> nMediaFeature
```

| Кто зовёт | Кого зовёт | Через какую поверхность |
| --- | --- | --- |
| `AttemptFeature` | `HistoryFeature` | `IHistoryActions` |
| `AttemptFeature` | `RecordCardFeature` | `IRecordCardActions` |
| `AttemptFeature` | `MediaFeature` | `IMediaActions` |
| `AttemptFeature` | `SceneFeature` | `ISceneActions` |
| `AttemptFeature` | `ViewsFeature` | `IViewsActions` |
| `AttemptFeature` | `LoginFeature` | `ILoginActions` |
| `HistoryFeature` | `AttemptFeature` | `IAttemptActions` |
| `HistoryFeature` | `RecordCardFeature` | `IRecordCardActions` |
| `HistoryFeature` | `SceneCheckFeature` | `ISceneCheckActions` |
| `HistoryFeature` | `SceneSetupFeature` | `ISceneSetupActions` |
| `LoginFeature` | `ProfilesFeature` | `IProfilesActions` |
| `LoginFeature` | `SceneCheckFeature` | `ISceneCheckActions` |
| `MediaFeature` | `AttemptFeature` | `IAttemptActions` |
| `MediaFeature` | `HistoryFeature` | `IHistoryActions` |
| `MediaFeature` | `RecordCardFeature` | `IRecordCardActions` |
| `MediaFeature` | `LoginFeature` | `ILoginActions` |
| `ProfilesFeature` | `AttemptFeature` | `IAttemptActions` |
| `ProfilesFeature` | `HistoryFeature` | `IHistoryActions` |
| `ProfilesFeature` | `RecordCardFeature` | `IRecordCardActions` |
| `ProfilesFeature` | `TutorialFeature` | `ITutorialActions` |
| `ProfilesFeature` | `LoginFeature` | `ILoginActions` |
| `RecordCardFeature` | `AttemptFeature` | `IAttemptActions` |
| `RecordCardFeature` | `HistoryFeature` | `IHistoryActions` |
| `RecordCardFeature` | `MediaFeature` | `IMediaActions` |
| `RecordCardFeature` | `ViewsFeature` | `IViewsActions` |
| `RecordCardFeature` | `LoginFeature` | `ILoginActions` |
| `SceneSetupFeature` | `SceneCheckFeature` | `ISceneCheckActions` |
| `SettingsFeature` | `RecordCardFeature` | `IRecordCardActions` |
| `TutorialFeature` | `ProfilesFeature` | `IProfilesActions` |
| `TutorialFeature` | `SceneCheckFeature` | `ISceneCheckActions` |
| `TutorialFeature` | `SettingsFeature` | `ISettingsActions` |
| `ViewsFeature` | `AttemptFeature` | `IAttemptActions` |
| `ViewsFeature` | `RecordCardFeature` | `IRecordCardActions` |
| `ViewsFeature` | `MediaFeature` | `IMediaActions` |

Таблица фич: за что отвечает, размер, свои швы (в скобках число членов), чужие фичи, кто создаёт.

| Фича | Отвечает за | Строк кода | Действия (реализует фича) | Показ (реализует вид) | Окно (реализует окно) | Прочие свои швы | Зовёт фичи | Создаёт |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `AttemptFeature` | ход одной попытки: пуск, пауза, отсчёт, ожидание начальной позы, поза остановки, итоги, показ; владелец признаков хода | 1403 | `AttemptActions` (25), `AttemptCoreActions` (12) | `AttemptView` (44) | `AttemptHost` (20), `AttemptCommandsHost` (13), `AttemptHudHost` (6), `AttemptLiveHost` (8), `AttemptOpsHost` (4), `AttemptStartGateHost` (9), `AttemptStopPoseHost` (15) | `IAttemptBody` (9), `IAttemptClock` (2), `IAttemptDemoInput` (3), `IAttemptDuoRun` (5), `IAttemptFlow` (3) | `HistoryFeature`, `RecordCardFeature`, `MediaFeature`, `SceneFeature`, `ViewsFeature`, `LoginFeature` | `MainWindow.Play` |
| `HistoryFeature` | история попыток профиля, рекомендации и советчик | 214 | `HistoryActions` (5) | `HistoryView` (5) | `HistoryHost` (10) | `IAttemptActions` (25) | `AttemptFeature`, `RecordCardFeature`, `SceneCheckFeature`, `SceneSetupFeature` | `MainWindow.Advisor` |
| `LoginFeature` | вход: выбор профиля, ритуал «три счёта», вход вдвоём, возврат в начало | 954 | `LoginActions` (4) | `LoginView` (18) | `LoginHost` (88: наследует 78, собственных 10) | `ILoginRitualCount` (1), `ILoginFlowNode` (21) | `ProfilesFeature`, `SceneCheckFeature` | `MainWindow.Login` |
| `MediaFeature` | носители: видео, музыка, звук скорости; режим показа записи | 146 | `MediaActions` (9) | `MediaView` (4) | `MediaHost` (39) | нет | `AttemptFeature`, `HistoryFeature`, `RecordCardFeature`, `LoginFeature` | `MainWindow.Media` |
| `ProfilesFeature` | профили: список, выбор, создание, удаление, применение мерок | 376 | `ProfilesActions` (3) | `ProfilesView` (4) | `ProfilesHost` (1) | `IProfilesFlowNode` (14) | `AttemptFeature`, `HistoryFeature`, `RecordCardFeature`, `TutorialFeature`, `LoginFeature` | `MainWindow.Profiles` |
| `RecordCardFeature` | карточка записи и каталог: загрузка записи, старт из карточки, предложение показа, выход в библиотеку | 735 | `RecordCardActions` (3) | `RecordCardGameView` (5), `RecordCardView` (4) | `RecordCardFeatureHost` (14), `RecordCardLoaderHost` (30), `RecordCardSpeedHost` (11), `RecordCardStartHost` (13) | `IRecordCardClock` (2), `IRecordCardDuoRun` (5) | `AttemptFeature`, `HistoryFeature`, `MediaFeature`, `ViewsFeature`, `LoginFeature` | `MainWindow.Card` |
| `SceneCheckFeature` | быстрая проверка сцены тремя точками | 344 | `SceneCheckActions` (5) | `SceneCheckView` (13) | `SceneCheckHost` (12) | нет | нет | `MainWindow.SceneCheck` |
| `SceneFeature` | сцена в окне: параметры сцены, живая 3D сцена, образцы пола | 385 | `SceneActions` (4) | `SceneView` (4) | `SceneHost` (5) | `ISceneFlowNode` (31) | нет | `MainWindow.Scene3d` |
| `SceneSetupFeature` | полная настройка сцены по шагам и местам | 1041 | `SceneSetupActions` (2) | `SceneSetupView` (16) | `SceneSetupSolverHost` (19), `SceneSetupDriverHost` (9), `SceneSetupHost` (35) | нет | `SceneCheckFeature` | `MainWindow.SceneSetup` |
| `SettingsFeature` | настройки игры: применение настройки, включатели способов, оформление окна | 149 | `SettingsActions` (1) | `SettingsView` (4) | `SettingsHost` (25) | `ISettingsGestures` (2) | `RecordCardFeature` | `MainWindow.Settings` |
| `TutorialFeature` | обучение жестам: план шагов по включателям, зачёт шагов | 353 | `TutorialActions` (2) | `TutorialView` (8) | `TutorialHost` (8) | `ITutorialGestures` (5) | `ProfilesFeature`, `SceneCheckFeature`, `SettingsFeature` | `MainWindow.Tutorial` |
| `ViewsFeature` | ракурсы и виды: кольцо ракурсов, второй вид, смена и восстановление после смены записи | 162 | `ViewsActions` (5) | `ViewsPreGameView` (3), `ViewsView` (2) | `ViewsHost` (37) | `IViewsState` (4) | `AttemptFeature`, `RecordCardFeature`, `MediaFeature` | `MainWindow.Views` |

### Фичи своими словами

Экраны до танца:

- `LoginFeature` (вход; файл `Features/LoginFeature.cs`, создаётся в `MainWindow.Login.cs`). Показ экрана входа, счёт ритуала «три счёта», выбор профиля или предложение «похоже, вы…», вход вдвоём, возврат в начало. Состоит из шагов: `LoginSoloStep` (счёт соло), `LoginDuoStep` (счёт и панель вдвоём), `LoginDuoAnswers` (ответы мест), `LoginEntryStep` (ступень окна, смена режима, тик), `LoginReturn` (возврат в начало). Общие данные: `Login/LoginRitual` (счётчик ритуала) и `Login/DuoLogin` (места, счёты, ответы).
- `ProfilesFeature` (профили; `MainWindow.Profiles.cs`). Список профилей, выбор, создание, правка, удаление, применение мерок. Хранилище `data/profiles/profiles.json` (`ProfileStore` в ядре). Экраны профилей держит `ProfilesLibrary` (корневая папка): страницы списков, история, варианты «Что потренировать».
- `RecordCardFeature` (карточка записи и каталог; `MainWindow.Card.cs`). Загрузка записи, старт из карточки, предложение показа, выход в библиотеку. Сущности: `RecordCardLoader` (загрузка), `RecordCardStart` (старт), `RecordCardSpeed` (скорость), `RecordCardTakes` (исполнения), `RecordCardTitleLookup` (заголовки), `CardViewController` (ракурсы карточки). Каталог записей `RecordCatalog` (устройство) читает `data/derived/trial/`.
- `SceneCheckFeature` (быстрая проверка сцены; `MainWindow.SceneCheck.cs`). Три точки на площади, приём показа, результат; после проверки сцена сохраняется (`SceneCheckSceneStore` → `data/scene/scene.json`).
- `SceneSetupFeature` (полная настройка сцены; `MainWindow.SceneSetup.cs`). Шаги по местам и точкам (диагональ, готовность, место, точки), решатель `SceneSetupSolver`, два круга показов, итог с точностью. Сущности: `SceneSetupRoundState`, `SceneSetupPlaceStep`, `SceneSetupPointsStep`, `SceneSetupRoundSteps`, `SceneSetupStartSteps`, `SceneSetupTickRouter`, `SceneSetupFinishExit`, `Scene3dUserFeed`; данные и правила в папке `SceneSetup/`.
- `SceneFeature` (сцена в окне; `MainWindow.Scene3d.cs`). Параметры сцены, живая 3D сцена двух призраков, оценка пола (`SceneFloorEstimator`).
- `TutorialFeature` (обучение жестам; `MainWindow.Tutorial.cs`). План шагов по включателям (`TutorialStepPlan`, чистая логика `TutorialPlanSteps`), тик шагов (`TutorialStepTicker`), кадр человека (`TutorialUserFrameSource`), озвучивание `TutorialSpeaker`.
- `SettingsFeature` (настройки; `MainWindow.Settings.cs`). Применение настройки: время удержания раздаётся трекерам и контроллеру жестов (через шов `ISettingsGestures`); включатели способов подтверждения; сохранение `data/settings/tuning.json`. Оформление окна (полный экран, размеры игровой площади) применяет `SettingsWindowChrome`.

Ход танца:

- `AttemptFeature` (попытка; `MainWindow.Play.cs`). Самая большая фича: один проход танца от ожидания позы до итогов. Её собирает корень композиции `AttemptParts` (`Features/AttemptParts.cs`): данные попытки `PlayState`, читальщик признаков хода `AttemptFlags` (читает шаг автомата), два держателя поверхностей `AttemptOwnerHost` и `AttemptOpsHost`, и сущности: `AttemptStopPoseOps` (поза остановки), `AttemptStartGateOps` (ожидание начальной позы), `AttemptPlayback` (воспроизведение), `AttemptRestart` (отсчёт и рестарт), `VideoFrameStep` (кадр видео), `UserBodyDisplay` (тело человека), `PauseScreensOps` (экраны паузы и ракурсов), `FinalOverlay` (итоговая вуаль), `AttemptLiveRun` (живой тик), `AttemptHudOps` (надписи табло), `AttemptFlowCommands` (команды автомата), `AttemptStageOps` (входы попытки). Вдвоём: `DuoAttemptRunner`, `DuoEntryOps`. Сторож сеанса: `AttemptSessionWatchdog`. Общие данные: `CarrierState` (носители), `RestartState` (рестарт).
- `MediaFeature` (носители; `MainWindow.Media.cs`). Видео, музыка, звук скорости; режим показа записи. Сущности: `PreviewFlow` (показ фрагмента), `SpeedSoundController` (звук скорости), `MediaFiles` (пути файлов).
- `ViewsFeature` (ракурсы и виды; `MainWindow.Views.cs`). Кольцо ракурсов `AngleRing`, второй вид `SecondViewController`, выбор ракурса карточки `CardViewController`.
- `HistoryFeature` (история и советы; `MainWindow.Advisor.cs`). История попыток профиля (`AttemptHistory` в ядре), варианты «Что потренировать» (`NextUpAdvisor`, правила в ядре `RecommendationRules`), совет локальной модели (`AdvisorClient`, `AdvisorServer`, `AdvisorHttp`).

Рядом с фичами в папке `Features/` живут ещё: `UiModeSwitcher` (переключение игрового и отладочного оформления, клавиша F4 или шестерёнка), `SensorSessionController` (сеанс сенсора: старт, стоп, рестарт, строка состояния), `SessionRecorder` (запись сеанса кнопкой), `VoiceGate` (разрешение слушать микрофоном по ступени, экрану и паузе; маршрут команд больше не решает), `GestureTargetScanner`, `GesturePosePicker`, `GesturePlaneResolver` (цели жеста), `CarrierEvents` (события носителей), `ReplayClock` (часы записи), `WindowLoginState` и `WindowRitualState` (общее состояние входа).

## 6. Швы: кто через какой интерфейс к кому обращается

Всего интерфейсов 128. По родам:

| Род | Сколько | Кто реализует | Кто потребляет |
| --- | --- | --- | --- |
| Поверхность окна `I<Имя>Host` | 48 | окно (`MainWindow.<Область>.cs`) или его держатель (`CarrierWindowHost`, `InputWindowHost`) | фичи и их сущности |
| Поверхность действий `I<Имя>Actions` | 14 | сама фича | чужие фичи и окно |
| Поверхность показа `I<Имя>View` | 38 | вид (`PreGameChrome.<Группа>.cs`, `GameChrome.<Группа>.cs`) | своя фича и её сущности |
| Поверхность владельца (`IPlaybackOwner`, `IRestartOwner`) | 2 | держатель `AttemptOwnerHost` | сущности хода танца |
| Поверхность хода (`IAttemptFlow`, `IPreGameFlow`) | 2 | `AttemptFlow`, `PreGameFlow` (переходники) | фичи: читают шаг автомата, подают программный переход |
| Поверхность жестов (`ITutorialGestures`, `ISettingsGestures`) | 2 | контроллер жестов `GestureController` | фичи обучения и настроек |
| Адаптеры часов, игрока пары, тела (`IAttemptClock`, `IClock`, `IMusicClock`, `IRecordCardClock`, `IAttemptDuoRun`, `IRecordCardDuoRun`, `IAttemptBody`) | 7 | окно | советы, попытка, карточка записи, носители |
| Узлы таблицы (`ILoginFlowNode`, `IMiscFlowNode`, `IProfilesFlowNode`, `IRecordFlowNode`, `ISceneFlowNode`) и прочие (`GesturePressSink`, `ICarrierDiagnostics`, `ICarrierPlaybackReader`, `ICarrierReader`, `ILoginRitualCount`, `INextUpAdvisorHistory`, `IRestartClockGuardOps`, `IRestartStateOps`) | 13 | окно (`MainWindow.Flow.*.cs`) и держатели | сборка строк таблицы при старте, чтение носителей и состояния рестарта |
| Поверхность проверок `IGameChecks` | 1 | окно | проверки и снимки |
| Ввод демо-позы `IAttemptDemoInput` | 1 | окно | попытка |

Три правила, по которым это читается:

- Фича не держит окно или вид напрямую: она держит `I<Имя>Host` и `I<Имя>View`. Поэтому фича проверяется без окна: в тестах вместо поверхностей стоят заглушки.
- Чужую фичу зовут только через её `I<Имя>Actions` и получают отложенно (например `Func<IRecordCardActions>`), потому что фичи создаются при первом обращении.
- Поверхности окна по спеке временные: они сужаются с каждым шагом. Самые широкие сегодня: `ICarrierEventsHost` (39), `IMediaHost` (38), `ISceneSetupHost` (37), `ILoginEntryStepHost` (28), `IRecordCardLoaderHost` (26).

Ниже полная таблица интерфейсов: имя, род, число членов, кто реализует, кто потребляет, сколько заглушек в тестах.

Все интерфейсы игры (128). «Реализаций в тестах»: сколько заглушек в тестах окна и ядра реализуют шов.

| Интерфейс | Роль | Членов | Реализует | Потребители | Заглушек в тестах |
| --- | --- | --- | --- | --- | --- |
| `ILoginFlowNode` | прочий шов | 21 | `MainWindow` в `MainWindow.Flow.Login.cs` | нет | 2 |
| `IMiscFlowNode` | прочий шов | 11 | `MainWindow` в `MainWindow.Flow.Misc.cs` | нет | 1 |
| `IProfilesFlowNode` | прочий шов | 14 | `MainWindow` в `MainWindow.Flow.Profiles.cs` | нет | 1 |
| `IRecordFlowNode` | прочий шов | 22 | `MainWindow` в `MainWindow.Flow.Record.cs` | нет | 1 |
| `ISceneFlowNode` | прочий шов | 31 | `MainWindow` в `MainWindow.Flow.Scene.cs` | нет | 1 |
| `IProfileContentHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 12 | `PreGameChrome` в `PreGameChrome.Profiles.cs` | `ProfileContentBuilder` | 1 |
| `IProfileEditorEntryHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 10 | `PreGameChrome` в `PreGameChrome.Profiles.cs` | `ProfileEditorEntry` | 1 |
| `IRecordsLibraryHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 5 | `PreGameChrome` в `PreGameChrome.Styles.cs` | `RecordsLibrary` | 1 |
| `IScreenPagingHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 20 | `PreGameChrome` в `PreGameChrome.Navigation.cs` | `ScreenPaging` | 1 |
| `IGameChecks` | поверхность проверок и снимков | 4 | `MainWindow` в `MainWindow.Input.cs` | нет | 0 |
| `GesturePressSink` | прочий шов | 10 | `GestureController` | `GesturePresses` | 1 |
| `IPreGameFlow` | поверхность хода: шаг автомата и программный переход | 1 | `PreGameFlow` | `LoginDuoAnswers`, `LoginDuoStep`, `LoginFeature`, `LoginSoloStep`, `SceneCheckFeature`, `SceneCheckRunner`, `SceneSetupFeature`, `SceneSetupPlaceStep` и ещё 3 | 8 |
| `IAngleRingView` | поверхность показа: фича показывает, реализует вид | 4 | нет | нет | 0 |
| `IAttemptActions` | поверхность действий: чужие фичи зовут эту фичу | 24 | `AttemptFeature` | `HistoryFeature`, `MediaFeature`, `PreviewFlow`, `ProfilesFeature`, `RecordCardFeature`, `RecordCardHostBridge`, `RecordCardLoader`, `RecordCardSpeed` и ещё 4 | 8 |
| `IAttemptBody` | адаптер тела игрока | 9 | `MainWindow.AttemptBodyForward` | `Attempt/IRestartOwner`, `Attempt/UserBodyStep`, `AttemptFeature`, `AttemptHudOps`, `AttemptLiveRun`, `AttemptOpsHost`, `AttemptOwnerHost`, `AttemptParts` и ещё 4 | 1 |
| `IAttemptClock` | адаптер часов окна | 2 | `MainWindow.AttemptClockForward` | `Attempt/IAttemptHost`, `Attempt/IPlaybackOwner`, `Attempt/IRestartOwner`, `AttemptOwnerHost` | 5 |
| `IAttemptCommandsHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 13 | `AttemptOpsHost` | `AttemptFlowCommands` | 1 |
| `IAttemptCoreActions` | поверхность действий: чужие фичи зовут эту фичу | 12 | `AttemptFeature` | `AttemptParts` | 0 |
| `IAttemptCountdownView` | поверхность показа: фича показывает, реализует вид | 1 | нет | `Attempt/AttemptPlayback`, `Attempt/AttemptRestart`, `Attempt/IAttemptView`, `Attempt/PrepareCountdown` | 0 |
| `IAttemptDemoInput` | ввод демо-позы | 3 | `MainWindow` в `MainWindow.Play.cs` | `Attempt/IAttemptHost`, `AttemptOpsHost` | 1 |
| `IAttemptDuoRun` | адаптер игрока пары | 5 | `MainWindow.AttemptDuoRunForward` | `Attempt/FinalCardTexts`, `AttemptFeature`, `AttemptOpsHost`, `AttemptParts`, `AttemptStartGateOps`, `AttemptStopPoseOps`, `FinalOverlay` | 1 |
| `IAttemptFinalView` | поверхность показа: фича показывает, реализует вид | 6 | нет | `Attempt/IAttemptView`, `FinalOverlay` | 0 |
| `IAttemptFlow` | поверхность хода: шаг автомата и программный переход | 3 | `AttemptFlow` | `Attempt/AttemptFlags`, `AttemptFeature`, `AttemptOpsHost`, `AttemptParts`, `AttemptStageOps` | 1 |
| `IAttemptFlowCommandsView` | поверхность показа: фича показывает, реализует вид | 1 | нет | `Attempt/IAttemptView`, `AttemptFlowCommands` | 0 |
| `IAttemptGateView` | поверхность показа: фича показывает, реализует вид | 2 | нет | `Attempt/IAttemptView`, `AttemptStartGateOps` | 0 |
| `IAttemptHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 20 | `MainWindow` в `MainWindow.Play.cs` | `AttemptFeature`, `AttemptOpsHost`, `AttemptOwnerHost`, `AttemptParts` | 1 |
| `IAttemptHudHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 7 | `AttemptOpsHost` | `AttemptHudOps` | 1 |
| `IAttemptHudOpsView` | поверхность показа: фича показывает, реализует вид | 0 | нет | `Attempt/IAttemptView`, `AttemptHudOps` | 0 |
| `IAttemptLiveHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 8 | `AttemptOpsHost` | `AttemptLiveRun` | 1 |
| `IAttemptOpsHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 4 | `AttemptOpsHost` | `AttemptStageOps` | 1 |
| `IAttemptPauseView` | поверхность показа: фича показывает, реализует вид | 10 | нет | `Attempt/IAttemptView`, `PauseScreensOps` | 0 |
| `IAttemptPlaybackView` | поверхность показа: фича показывает, реализует вид | 1 | нет | `Attempt/AttemptPlayback`, `Attempt/IAttemptView` | 0 |
| `IAttemptPlayMenuView` | поверхность показа: фича показывает, реализует вид | 2 | нет | `Attempt/AttemptPlayback`, `Attempt/IAttemptView` | 0 |
| `IAttemptStartGateHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 9 | `AttemptOpsHost` | `AttemptStartGateOps` | 1 |
| `IAttemptStopPoseHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 15 | `AttemptOpsHost` | `AttemptStopPoseOps` | 1 |
| `IAttemptStopPoseView` | поверхность показа: фича показывает, реализует вид | 1 | нет | `Attempt/IAttemptView`, `AttemptStopPoseOps` | 0 |
| `ICaptureGestureTrackerHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 2 | `MainWindow` в `MainWindow.Solver.cs` | `CaptureGestureTracker` | 1 |
| `ICarrierDiagnostics` | прочий шов | 5 | нет | `Attempt/PrepareCountdown`, `AttemptOwnerHost` | 0 |
| `ICarrierEventsHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 39 | `CarrierWindowHost` | `CarrierEvents` | 1 |
| `ICarrierPlaybackReader` | прочий шов | 2 | нет | `Attempt/CarrierOps`, `AttemptOwnerHost` | 0 |
| `ICarrierReader` | прочий шов | 9 | нет | `AttemptOwnerHost` | 0 |
| `ICarrierView` | поверхность показа: фича показывает, реализует вид | 18 | `CarrierView` | `Attempt/AttemptFinalizer`, `Attempt/AttemptPlayback`, `Attempt/AttemptRestart`, `Attempt/CarrierOps`, `Attempt/PlayEntries`, `Attempt/PrepareCountdown`, `Attempt/RestartMedia`, `CarrierWindowHost` и ещё 23 | 0 |
| `IClock` | адаптер часов окна | 1 | `SystemClock` | `AdvisorCheck`, `AdvisorClient`, `AdvisorServer`, `Attempt/AttemptRestart`, `Attempt/HudTexts`, `Attempt/RestartMedia`, `Attempt/UserBodyStep`, `DemoHistory` и ещё 34 | 1 |
| `ICountdownShowView` | поверхность показа: фича показывает, реализует вид | 1 | нет | нет | 0 |
| `IDuoAnswersActions` | поверхность действий: чужие фичи зовут эту фичу | 6 | `LoginFeature` | `LoginDuoAnswers` | 2 |
| `IDuoAttemptHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 11 | `MainWindow` в `MainWindow.Duo.cs` | `DuoAttemptRunner` | 1 |
| `IDuoEntryHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 15 | `MainWindow` в `MainWindow.Duo.cs` | `DuoEntryOps` | 1 |
| `IEdgePagerHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 15 | `InputWindowHost` | `EdgePagerDriver` | 1 |
| `IGesturePlaneHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 7 | `InputWindowHost` | `GesturePlaneResolver` | 1 |
| `IGesturePoseHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 13 | `InputWindowHost` | `GesturePosePicker` | 1 |
| `IGestureScanHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 10 | `InputWindowHost` | `GestureTargetScanner` | 1 |
| `IGhostCanvasView` | поверхность показа: фича показывает, реализует вид | 12 | `GhostCanvas` | `DuoZoneRenderer`, `IGhostCanvasView`, `IRecordCardLoaderHost`, `ISecondSceneView`, `RecordCardHostBridge`, `MainWindow.Card`, `MainWindow.Views` | 1 |
| `IGhostUserView` | поверхность показа: фича показывает, реализует вид | 1 | нет | `Attempt/IAttemptView`, `AttemptLiveRun` | 0 |
| `IHistoryActions` | поверхность действий: чужие фичи зовут эту фичу | 6 | `HistoryFeature` | `AttemptFeature`, `AttemptOwnerHost`, `AttemptParts`, `MediaFeature`, `PreviewFlow`, `ProfilesFeature`, `RecordCardFeature`, `RecordCardStart` | 5 |
| `IHistoryHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 10 | `MainWindow` в `MainWindow.Advisor.cs` | `HistoryFeature` | 1 |
| `IHistoryView` | поверхность показа: фича показывает, реализует вид | 5 | `PreGameChrome` в `PreGameChrome.Profiles.cs` | `HistoryFeature`, `NextUpAdvisor` | 1 |
| `IHudStateView` | поверхность показа: фича показывает, реализует вид | 2 | нет | нет | 0 |
| `ILoginActions` | поверхность действий: чужие фичи зовут эту фичу | 4 | `LoginFeature` | `AttemptFeature`, `AttemptOpsHost`, `AttemptParts`, `MediaFeature`, `PreviewFlow`, `ProfilesFeature`, `RecordCardFeature`, `RecordCardStart` | 5 |
| `ILoginDuoAnswersHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 9 | `MainWindow` в `MainWindow.Login.cs` | `LoginDuoAnswers` | 2 |
| `ILoginDuoStepHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 19 | `MainWindow` в `MainWindow.Login.cs` | `LoginDuoStep` | 2 |
| `ILoginEntryStepHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 28 | `MainWindow` в `MainWindow.Login.cs` | `LoginEntryStep` | 1 |
| `ILoginHost` | поверхность окна: объединение пяти поверхностей входа; собственных членов 10; сужается | 10 | `MainWindow` в `MainWindow.Login.cs` | `LoginFeature` | 1 |
| `ILoginReturnHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 1 | `MainWindow` в `MainWindow.Login.cs` | `LoginReturn` | 1 |
| `ILoginRitualCount` | прочий шов | 1 | `LoginFeature` | `LoginSoloStep` | 3 |
| `ILoginSoloStepHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 18 | `MainWindow` в `MainWindow.Login.cs` | `LoginSoloStep` | 2 |
| `ILoginView` | поверхность показа: фича показывает, реализует вид | 19 | `PreGameChrome` в `PreGameChrome.Login.cs` | `DuoEntryOps`, `LoginDuoAnswers`, `LoginDuoStep`, `LoginEntryStep`, `LoginFeature`, `LoginSoloStep` | 6 |
| `IMediaActions` | поверхность действий: чужие фичи зовут эту фичу | 9 | `MediaFeature` | `AttemptFeature`, `AttemptOpsHost`, `AttemptOwnerHost`, `AttemptParts`, `RecordCardFeature`, `RecordCardHostBridge`, `RecordCardLoader`, `RecordCardSpeed` и ещё 2 | 5 |
| `IMediaHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 38 | `MainWindow` в `MainWindow.Media.cs` | `MediaFeature`, `MediaFiles`, `PreviewFlow`, `SpeedSoundController` | 1 |
| `IMediaView` | поверхность показа: фича показывает, реализует вид | 4 | `GameChrome` в `GameChrome.Media.cs` | `MediaFeature`, `PreviewFlow` | 1 |
| `IMusicClock` | адаптер часов окна | 3 | `StopwatchLike` | `Attempt/RestartState`, `CarrierWindowHost`, `CarrierState`, `ICarrierEventsHost`, `MainWindow.Play`, `MainWindow.Startup`, `TrackClock` | 1 |
| `INextUpAdvisorHistory` | прочий шов | 1 | `HistoryFeature` | `NextUpAdvisor` | 0 |
| `INextUpAdvisorHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 4 | `MainWindow` в `MainWindow.Advisor.cs` | `NextUpAdvisor` | 1 |
| `IPlayAreaView` | поверхность показа: фича показывает, реализует вид | 3 | `HudShellView` | `SettingsFeature`, `SettingsWindowChrome` | 1 |
| `IPlaybackOwner` | поверхность владельца: сущность читает общие данные через держатель | 5 | `AttemptOwnerHost` | `Attempt/AttemptFinalizer`, `Attempt/AttemptPlayback`, `Attempt/CarrierOps`, `Attempt/PlayEntries`, `Attempt/PrepareCountdown` | 2 |
| `IPreGameCardHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 14 | `PreGameChrome` в `PreGameChrome.Card.cs` | `RecordCardState` | 1 |
| `IPrepareOverlayView` | поверхность показа: фича показывает, реализует вид | 2 | нет | нет | 0 |
| `IProfilesActions` | поверхность действий: чужие фичи зовут эту фичу | 6 | `ProfilesFeature` | `LoginFeature`, `LoginReturn`, `TutorialFeature` | 4 |
| `IProfilesHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 1 | `MainWindow` в `MainWindow.Profiles.cs` | `ProfilesFeature` | 1 |
| `IProfilesView` | поверхность показа: фича показывает, реализует вид | 4 | `PreGameChrome` в `PreGameChrome.Profiles.cs` | `ProfilesFeature` | 1 |
| `IRecordCardActions` | поверхность действий: чужие фичи зовут эту фичу | 3 | `RecordCardFeature` | `AttemptFeature`, `AttemptOwnerHost`, `AttemptParts`, `CardViewController`, `HistoryFeature`, `MediaFeature`, `ProfilesFeature`, `SettingsFeature` и ещё 1 | 6 |
| `IRecordCardClock` | адаптер часов окна | 2 | `MainWindow.ClockForward` | `IRecordCardHost`, `RecordCardHostBridge` | 3 |
| `IRecordCardDuoRun` | адаптер игрока пары | 5 | `MainWindow.DuoRunForward` | `HistoryFeature`, `IHistoryHost`, `IRecordCardHost`, `RecordCardStart`, `MainWindow.Advisor` | 2 |
| `IRecordCardFeatureHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 13 | `MainWindow` в `MainWindow.Card.cs` | `RecordCardFeature` | 2 |
| `IRecordCardGameView` | поверхность показа: фича показывает, реализует вид | 5 | `GameChrome` в `GameChrome.RecordCard.cs` | `RecordCardFeature`, `RecordCardLoader`, `RecordCardSpeed` | 3 |
| `IRecordCardHost` | поверхность окна: объединение четырёх поверхностей карточки; собственных членов нет | 0 | `MainWindow` в `MainWindow.Card.cs` | нет | 2 |
| `IRecordCardLoaderHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 26 | `MainWindow` в `MainWindow.Card.cs` | `RecordCardHostBridge`, `RecordCardLoader` | 2 |
| `IRecordCardSpeedHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 11 | `MainWindow` в `MainWindow.Card.cs` | `RecordCardSpeed` | 3 |
| `IRecordCardStartHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 13 | `MainWindow` в `MainWindow.Card.cs` | `RecordCardStart` | 2 |
| `IRecordCardView` | поверхность показа: фича показывает, реализует вид | 5 | `PreGameChrome` в `PreGameChrome.Card.cs` | `RecordCardFeature`, `RecordCardSpeed`, `RecordCardStart` | 3 |
| `IRestartClockGuardOps` | прочий шов | 2 | `MainWindow` в `MainWindow.Card.cs` | `Attempt/PrepareCountdown`, `AttemptOwnerHost`, `RecordCardFeature`, `RecordCardSpeed`, `ViewsFeature` | 4 |
| `IRestartOwner` | поверхность владельца: сущность читает общие данные через держатель | 22 | `AttemptOwnerHost` | `Attempt/AttemptRestart`, `Attempt/RestartMedia` | 2 |
| `IRestartStateOps` | прочий шов | 5 | нет | `AttemptOwnerHost` | 0 |
| `ISceneActions` | поверхность действий: чужие фичи зовут эту фичу | 5 | `SceneFeature` | `AttemptFeature`, `AttemptHudOps`, `AttemptLiveRun`, `AttemptParts`, `UserBodyDisplay` | 1 |
| `ISceneCheckActions` | поверхность действий: чужие фичи зовут эту фичу | 5 | `SceneCheckFeature` | `HistoryFeature`, `LoginFeature`, `LoginSoloStep`, `SceneCheckFinish`, `SceneSetupFeature`, `SceneSetupRoundSteps`, `TutorialFeature` | 9 |
| `ISceneCheckHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 12 | `MainWindow` в `MainWindow.SceneCheck.cs` | `SceneCheckFeature`, `SceneCheckFinish`, `SceneCheckRunner`, `SceneCheckSceneStore` | 1 |
| `ISceneCheckView` | поверхность показа: фича показывает, реализует вид | 13 | `PreGameChrome` в `PreGameChrome.SceneCheck.cs` | `SceneCheckFeature`, `SceneCheckFinish`, `SceneCheckRunner`, `SceneCheckSceneStore` | 2 |
| `ISceneHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 5 | `MainWindow` в `MainWindow.Scene3d.cs` | `SceneFeature`, `SceneFloorEstimator` | 1 |
| `ISceneLayerView` | поверхность показа: фича показывает, реализует вид | 3 | `SceneCanvas` | `SceneFeature`, `MainWindow.Scene3d` | 1 |
| `ISceneSetupActions` | поверхность действий: чужие фичи зовут эту фичу | 2 | `SceneSetupFeature` | `HistoryFeature` | 1 |
| `ISceneSetupDriverHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 11 | `SceneSetupFeature` | `Regression/SceneSetupDriver` | 1 |
| `ISceneSetupHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 37 | `MainWindow` в `MainWindow.SceneSetup.cs` | `Scene3dUserFeed`, `SceneSetupFeature`, `SceneSetupFinishExit`, `SceneSetupPlaceStep`, `SceneSetupPointsStep`, `SceneSetupRoundState`, `SceneSetupRoundSteps`, `SceneSetupStartSteps` и ещё 1 | 6 |
| `ISceneSetupSolverHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 19 | `MainWindow` в `MainWindow.Solver.cs` | `SceneSetupSolver` | 1 |
| `ISceneSetupView` | поверхность показа: фича показывает, реализует вид | 16 | `PreGameChrome` в `PreGameChrome.SceneParams.cs` | `Scene3dUserFeed`, `SceneSetupFeature`, `SceneSetupFinishExit`, `SceneSetupPlaceStep`, `SceneSetupPointsStep`, `SceneSetupRoundSteps`, `SceneSetupStartSteps`, `SceneSetupTickRouter` | 8 |
| `ISceneView` | поверхность показа: фича показывает, реализует вид | 4 | `MainWindow` в `MainWindow.Scene3d.cs` | `SceneFeature` | 1 |
| `ISecondSceneView` | поверхность показа: фича показывает, реализует вид | 17 | `MainWindow` в `MainWindow.Views.cs` | `CarrierEvents`, `MediaFeature`, `RecordCardHostBridge`, `RecordCardLoader`, `SecondViewController`, `ViewsFeature` | 2 |
| `ISensorSessionHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 21 | `MainWindow` в `MainWindow.Capture.cs` | `AttemptSessionWatchdog`, `SensorSessionController` | 1 |
| `ISensorSessionView` | поверхность показа: фича показывает, реализует вид | 2 | `MainWindow` в `MainWindow.Capture.cs` | `SensorSessionController` | 1 |
| `ISessionRecorderHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 5 | `MainWindow` в `MainWindow.Capture.cs` | `SessionRecorder` | 1 |
| `ISettingsActions` | поверхность действий: чужие фичи зовут эту фичу | 1 | `SettingsFeature` | `TutorialFeature` | 1 |
| `ISettingsGestures` | поверхность жестов: что фича читает и пишет у контроллера жестов | 2 | `GestureController` | `SettingsFeature`, `MainWindow.Settings` | 1 |
| `ISettingsHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 21 | `MainWindow` в `MainWindow.Settings.cs` | `SettingsFeature`, `SettingsWindowChrome` | 1 |
| `ISettingsView` | поверхность показа: фича показывает, реализует вид | 4 | `PreGameChrome` в `PreGameChrome.Settings.cs` | `SettingsFeature` | 1 |
| `IShowChromeView` | поверхность показа: фича показывает, реализует вид | 3 | нет | `Attempt/HudTexts`, `Attempt/IAttemptView` | 0 |
| `IShowHudView` | поверхность показа: фича показывает, реализует вид | 2 | нет | `Attempt/HudTexts`, `Attempt/IAttemptView` | 0 |
| `IStartGateShowView` | поверхность показа: фича показывает, реализует вид | 1 | нет | `Attempt/AttemptRestart`, `Attempt/IAttemptView` | 0 |
| `ITutorialActions` | поверхность действий: чужие фичи зовут эту фичу | 2 | `TutorialFeature` | `ProfilesFeature` | 1 |
| `ITutorialGestures` | поверхность жестов: что фича читает и пишет у контроллера жестов | 5 | `GestureController` | `TutorialFeature`, `TutorialStepTicker` | 0 |
| `ITutorialHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 8 | `MainWindow` в `MainWindow.Tutorial.cs` | `TutorialFeature`, `TutorialStepTicker`, `TutorialUserFrameSource` | 2 |
| `ITutorialView` | поверхность показа: фича показывает, реализует вид | 8 | `PreGameChrome` в `PreGameChrome.Tutorial.cs` | `TutorialFeature`, `TutorialStepTicker` | 1 |
| `IUiModeSwitchHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 14 | `InputWindowHost` | `UiModeSwitcher` | 1 |
| `IUserBodyView` | поверхность показа: фича показывает, реализует вид | 1 | нет | `Attempt/IAttemptView`, `UserBodyDisplay` | 0 |
| `IVideoFrameView` | поверхность показа: фича показывает, реализует вид | 6 | нет | `Attempt/IAttemptView`, `VideoFrameStep` | 0 |
| `IViewsActions` | поверхность действий: чужие фичи зовут эту фичу | 9 | `ViewsFeature` | `AttemptFeature`, `AttemptOwnerHost`, `AttemptParts`, `PauseScreensOps`, `RecordCardFeature`, `RecordCardHostBridge`, `RecordCardLoader` | 3 |
| `IViewsHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 22 | `MainWindow` в `MainWindow.Views.cs` | `AngleRing`, `CardViewController`, `SecondViewController`, `ViewsFeature` | 2 |
| `IViewsPreGameView` | поверхность показа: фича показывает, реализует вид | 3 | `PreGameChrome` в `PreGameChrome.Camera.cs` | `CardViewController`, `ViewsFeature` | 1 |
| `IViewsView` | поверхность показа: фича показывает, реализует вид | 2 | `GameChrome` в `GameChrome.Views.cs` | `AngleRing`, `ViewsFeature` | 1 |
| `IVoiceGateHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 13 | `InputWindowHost` | `VoiceGate` | 2 |
| `ITrackClockHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 18 | `MainWindow` в `MainWindow.Startup.cs` | `TrackClock` | 1 |

Самые широкие швы (больше членов: труднее подставить и проверить).

| Интерфейс | Членов | Реализует | Потребители |
| --- | --- | --- | --- |
| `ICarrierEventsHost` | 39 | `CarrierWindowHost` | `CarrierEvents` |
| `IMediaHost` | 38 | `MainWindow` в `MainWindow.Media.cs` | `MediaFeature`, `MediaFiles`, `PreviewFlow`, `SpeedSoundController` |
| `ISceneSetupHost` | 37 | `MainWindow` в `MainWindow.SceneSetup.cs` | `Scene3dUserFeed`, `SceneSetupFeature`, `SceneSetupFinishExit`, `SceneSetupPlaceStep`, `SceneSetupPointsStep`, `SceneSetupRoundState`, `SceneSetupRoundSteps`, `SceneSetupStartSteps` и ещё 1 |
| `ISceneFlowNode` | 31 | `MainWindow` в `MainWindow.Flow.Scene.cs` | нет |
| `ILoginEntryStepHost` | 28 | нет | `LoginEntryStep`, `MainWindow.Login` |
| `IRecordCardLoaderHost` | 26 | нет | `RecordCardHostBridge`, `RecordCardLoader`, `MainWindow.Card` |
| `IAttemptActions` | 24 | `AttemptFeature` | `CarrierEvents`, `HistoryFeature`, `MediaFeature`, `PreviewFlow`, `ProfilesFeature`, `RecordCardFeature`, `RecordCardHostBridge`, `RecordCardLoader` и ещё 5 |
| `IRestartOwner` | 22 | `AttemptOwnerHost` | `Attempt/AttemptRestart`, `Attempt/RestartMedia` |
| `IViewsHost` | 22 | `MainWindow` в `MainWindow.Views.cs` | `AngleRing`, `CardViewController`, `SecondViewController`, `ViewsFeature` |
| `IRecordFlowNode` | 22 | `MainWindow` в `MainWindow.Flow.Record.cs` | `Regression/E2eGamePreview` |
| `ISensorSessionHost` | 21 | `MainWindow` в `MainWindow.Capture.cs` | `AttemptSessionWatchdog`, `SensorSessionController` |
| `ISettingsHost` | 21 | `MainWindow` в `MainWindow.Settings.cs` | `SettingsFeature`, `SettingsWindowChrome` |

Швы по родам.

| Род шва | Число | Имена |
| --- | --- | --- |
| поверхность окна: фича читает общее состояние окна (временная, сужается) | 48 | `IAttemptCommandsHost`, `IAttemptHost`, `IAttemptHudHost`, `IAttemptLiveHost`, `IAttemptOpsHost`, `IAttemptStartGateHost`, `IAttemptStopPoseHost`, `ICaptureGestureTrackerHost`, `ICarrierEventsHost`, `IDuoAttemptHost`, `IDuoEntryHost`, `IEdgePagerHost`, `IGesturePlaneHost`, `IGesturePoseHost`, `IGestureScanHost`, `IHistoryHost`, `ILoginDuoAnswersHost`, `ILoginDuoStepHost`, `ILoginEntryStepHost`, `ILoginHost`, `ILoginReturnHost`, `ILoginSoloStepHost`, `IMediaHost`, `INextUpAdvisorHost`, `IPreGameCardHost`, `IProfileContentHost`, `IProfileEditorEntryHost`, `IProfilesHost`, `IRecordCardFeatureHost`, `IRecordCardHost`, `IRecordCardLoaderHost`, `IRecordCardSpeedHost`, `IRecordCardStartHost`, `IRecordsLibraryHost`, `ISceneCheckHost`, `ISceneHost`, `ISceneSetupDriverHost`, `ISceneSetupHost`, `ISceneSetupSolverHost`, `IScreenPagingHost`, `ISensorSessionHost`, `ISessionRecorderHost`, `ISettingsHost`, `ITrackClockHost`, `ITutorialHost`, `IUiModeSwitchHost`, `IViewsHost`, `IVoiceGateHost` |
| поверхность действий: чужие фичи зовут эту фичу | 14 | `IAttemptActions`, `IAttemptCoreActions`, `IDuoAnswersActions`, `IHistoryActions`, `ILoginActions`, `IMediaActions`, `IProfilesActions`, `IRecordCardActions`, `ISceneActions`, `ISceneCheckActions`, `ISceneSetupActions`, `ISettingsActions`, `ITutorialActions`, `IViewsActions` |
| поверхность показа: фича показывает, реализует вид | 38 | `IAngleRingView`, `IAttemptCountdownView`, `IAttemptFinalView`, `IAttemptFlowCommandsView`, `IAttemptGateView`, `IAttemptHudOpsView`, `IAttemptPauseView`, `IAttemptPlayMenuView`, `IAttemptPlaybackView`, `IAttemptStopPoseView`, `ICarrierView`, `ICountdownShowView`, `IGhostCanvasView`, `IGhostUserView`, `IHistoryView`, `IHudStateView`, `ILoginView`, `IMediaView`, `IPlayAreaView`, `IPrepareOverlayView`, `IProfilesView`, `IRecordCardGameView`, `IRecordCardView`, `ISceneCheckView`, `ISceneLayerView`, `ISceneSetupView`, `ISceneView`, `ISecondSceneView`, `ISensorSessionView`, `ISettingsView`, `IShowChromeView`, `IShowHudView`, `IStartGateShowView`, `ITutorialView`, `IUserBodyView`, `IVideoFrameView`, `IViewsPreGameView`, `IViewsView` |
| прочий шов | 13 | `GesturePressSink`, `ICarrierDiagnostics`, `ICarrierPlaybackReader`, `ICarrierReader`, `ILoginFlowNode`, `ILoginRitualCount`, `IMiscFlowNode`, `INextUpAdvisorHistory`, `IProfilesFlowNode`, `IRecordFlowNode`, `IRestartClockGuardOps`, `IRestartStateOps`, `ISceneFlowNode` |
| адаптер часов окна | 4 | `IAttemptClock`, `IClock`, `IMusicClock`, `IRecordCardClock` |
| адаптер игрока пары | 2 | `IAttemptDuoRun`, `IRecordCardDuoRun` |
| поверхность хода: шаг автомата и программный переход | 2 | `IAttemptFlow`, `IPreGameFlow` |
| поверхность владельца: сущность читает общие данные через держатель | 2 | `IPlaybackOwner`, `IRestartOwner` |
| поверхность жестов: что фича читает и пишет у контроллера жестов | 2 | `ISettingsGestures`, `ITutorialGestures` |
| адаптер тела игрока | 1 | `IAttemptBody` |
| ввод демо-позы | 1 | `IAttemptDemoInput` |
| поверхность проверок и снимков | 1 | `IGameChecks` |

## 7. Классы по слоям

В таблицах: типы от 15 строк кода с описанием (формулировка ведущего или первое предложение комментария класса), файлом, реализуемыми швами и главными читателями; более мелкие типы каждого слоя перечислены именами.

Типы верхнего уровня по слоям. «Строк кода»: тело типа без вложенных типов. Описание: формулировка ведущего проекта или первое предложение комментария класса. Показаны типы от 15 строк кода; более мелкие перечислены именами.

### Слой «Окно» (23 типа)

| Тип | Строк кода | Файл | Отвечивает за | Реализует | Кто использует |
| --- | --- | --- | --- | --- | --- |
| `MainWindow` | 2880 | `MainWindow.Advisor.cs` и ещё 37 | сборка частей: создаёт фичи, виды, устройства, вход; соединяет их; тики; реализует поверхности окон для фич и поверхность проверок | `IHistoryHost`, `ISensorSessionHost`, `ISessionRecorderHost`, `IRecordCardHost`, `IDuoAttemptHost`, `IDuoEntryHost` и ещё 21 | `CarrierWindowHost`, `InputWindowHost`, `Program`, `Regression/CaptureRunRegression`, `Regression/CatalogBrowseRegression`, `Regression/CatalogCameraRegression` и ещё 77 |
| `StartupProfileShots` | 187 | `Startup/StartupProfileShots.cs` | Состояния снимков профилей, истории, сцены и сетки экранов. (из комментария класса) | нет | `Startup/WindowStartupGame` |
| `WindowCommandInput` | 115 | `Startup/WindowCommandInput.cs` | Общий вход команд главного окна. (из комментария класса) | нет | `MainWindow` |
| `Program` | 104 | `Program.cs` | точка входа приложения: разбор ключей запуска, создание окна, режимы без окна | нет | `Core/FlowModel` |
| `WindowGestureTick` | 102 | `Startup/WindowGestureTick.cs` | Тик жестов окна: курсор, цели, удержания и вызовы фич за тик; состояние тика остаётся полями окна. (из комментария класса) | нет | `MainWindow.Input` |
| `WindowStartupGame` | 90 | `Startup/WindowStartupGame.cs` | Игровая ветвь старта: каталог записей и экран старта, снимки состояний, регрессии, сенсор, полный экран и снимок. (из комментария класса) | нет | нет |
| `StartupRecordShots` | 88 | `Startup/StartupRecordShots.cs` | Состояния снимков карточки записи и ракурсов. (из комментария класса) | нет | нет |
| `InputWindowHost` | 80 | `InputWindowHost.cs` | Переходник шести поверхностей ввода. (из комментария класса) | `IEdgePagerHost`, `IGestureScanHost`, `IGesturePlaneHost`, `IGesturePoseHost`, `IVoiceGateHost`, `IUiModeSwitchHost` | `MainWindow.Input` |
| `StartupLoginShots` | 78 | `Startup/StartupLoginShots.cs` | Состояния снимков входа и ритуала. (из комментария класса) | нет | `Startup/WindowStartupGame` |
| `WindowFlowActions` | 74 | `Startup/WindowFlowActions.cs` | Регистрации действий и условий строк окна. (из комментария класса) | нет | `MainWindow.Input` |
| `WindowViewParts` | 78 | `Startup/WindowViewParts.cs` | Сборка вида главного окна и подписки игровых экранов. (из комментария класса) | нет | `MainWindow` |
| `WindowKeys` | 60 | `Startup/WindowKeys.cs` | Клавиши окна: Space пауза/плей, R рестарт с нуля, F4 оформление, F11 полный экран, G жесты и V голос на игровом экране. (из комментария класса) | нет | `MainWindow` |
| `WindowChromeSetup` | 59 | `Startup/WindowChromeSetup.cs` | Оформление главного окна и подписки носителей. (из комментария класса) | нет | `MainWindow` |
| `CarrierWindowHost` | 56 | `CarrierWindowHost.cs` | Переходник поверхности окна для обработчиков событий носителей. (из комментария класса) | `ICarrierEventsHost` | `Startup/WindowChromeSetup` |
| `WindowSettingsLoader` | 53 | `Startup/WindowSettingsLoader.cs` | Чтение настроек запуска главного окна. (из комментария класса) | нет | `MainWindow` |
| `StartupDuoShots` | 52 | `Startup/StartupDuoShots.cs` | Состояния снимков входа вдвоём. (из комментария класса) | нет | `Startup/WindowStartupGame` |
| `WindowJournal` | 49 | `Startup/WindowJournal.cs` | Отладочная запись сеанса и общий обработчик кликов. (из комментария класса) | нет | `MainWindow` |
| `WindowStartupDirect` | 45 | `Startup/WindowStartupDirect.cs` | Прямая ветвь старта: запись грузится сразу, без каталога записей и снимков состояний. (из комментария класса) | нет | нет |
| `StartupPlan` | 33 | `Startup/StartupPlan.cs` | план запуска: что открыть по ключам командной строки | нет | `Startup/WindowStartup`, `Startup/WindowStartupGame` |
| `DoubleList` | 20 | `DoubleList.cs` | Разбор списка чисел для ключей тура. (из комментария класса) | нет | `OptionsTour` |
| `StartupProfiles` | 20 | `Startup/StartupProfiles.cs` | Выбор хранилища профилей при старте окна. (из комментария класса) | нет | `Startup/WindowStartupGame` |
| `WindowStartup` | 20 | `Startup/WindowStartup.cs` | применение стартового состояния окна по плану запуска | нет | `MainWindow.Startup` |

Мельче 15 строк кода (1): `WindowSettingsState` (12).

### Слой «Виды» (154 типов)

| Тип | Строк кода | Файл | Отвечивает за | Реализует | Кто использует |
| --- | --- | --- | --- | --- | --- |
| `PreGameChrome` | 1900 | `PreGameChrome.Camera.cs` и ещё 14 | вид до игры: раскладка экранов, показ состояния, объявление команд элементов | `IViewsPreGameView`, `IRecordCardView`, `IPreGameCardHost`, `ILoginView`, `IScreenPagingHost`, `IProfilesView` и ещё 8 | `ChromeGridMetrics`, `DuoLoginStateView`, `ISensorSessionHost`, `RecordCardTakes`, `SettingsFeature`, `LoginBlockUpdater` и ещё 9 |
| `GameChrome` | 357 | `GameChrome.Attempt.cs` и ещё 5 | вид игрового экрана: раскладка, показ состояния попытки, объявление команд элементов | `IAttemptView`, `IMediaView`, `IRecordCardGameView`, `IViewsView` | `Attempt/FinalCardTexts`, `Attempt/IAttemptView`, `BottomBand`, `DuoScreenView`, `AttemptStopPoseOps`, `SpeedSoundController` и ещё 6 |
| `ProfileEditorView` | 189 | `ProfileEditorView.cs` | Редактор профиля: шаги "Изменить" и "Цвета" и действия его кнопок. Состояние редактора здесь; идентификатор правимого профиля, поле имени и его тек… (из комментария класса) | нет | `PreGameChrome.Profiles`, `ProfileScreens` |
| `DuoLoginStateView` | 187 | `DuoLoginStateView.cs` | Состояние входа вдвоём и его показ. (из комментария класса) | нет | `PreGameChrome.Login` |
| `SceneCanvas` | 185 | `SceneCanvas.cs` | Сцена сенсора: скелеты всех людей палками одним проходом OnRender, без WPF Shape на кадр. Вид спереди или сверху, флаг в конструкторе. Кости парам… (из комментария класса) | нет | `SceneFeature`, `MainWindow.Scene3d`, `PreGameChrome`, `PreGameChrome.Scene`, `Scene3dView`, `SceneSetup/ISceneSetupView` и ещё 1 |
| `GhostCanvas` | 179 | `GhostCanvas.cs` | Сцена призраков 3D: мир поворачивается вокруг вертикали на -CameraYawRad матрицей 3x3, затем камера на D метров на высоте центра сцены с перспектив… (из комментария класса) | нет | `CarrierWindowHost`, `DuoLoginStateView`, `DuoScreenView`, `AngleRing`, `DuoZoneRenderer`, `ICarrierEventsHost` и ещё 18 |
| `PauseCameraScreens` | 174 | `PauseCameraScreens.cs` | Экраны ракурсов на паузе. (из комментария класса) | нет | `ChromeWiring`, `GameChrome` |
| `LoginBlockUpdater` | 169 | `LoginBlockUpdater.cs` | Показ блока состояния одиночного входа. (из комментария класса) | нет | `PreGameChrome.Login` |
| `SettingsStyles` | 161 | `Features/SettingsStyles.cs` | Тёмные стили окна: тёмная кнопка и полные шаблоны ComboBox и ComboBoxItem, окно регистрирует их как умолчания (Resources.Add(typeof,...)). Перенесе… (из комментария класса) | нет | `SettingsFeature` |
| `BandFrame` | 159 | `BandFrame.cs` | Рамка с полосой и рядами экранов до трека. (из комментария класса) | нет | `PreGameChrome` |
| `GhostFigurePainter` | 159 | `GhostFigurePainter.cs` | Фигура призрака: тело капсулами-конусами одним проходом, конечности тремя слоями, панели торса, бейсболка с козырьком вперёд по heading, стрелка н… (из комментария класса) | нет | `GhostCanvas` |
| `AxonSceneShapes` | 158 | `AxonSceneShapes.cs` | Сбор фигур аксонометрии. (из комментария класса) | нет | `SceneCanvas` |
| `GhostSceneView` | 155 | `GhostSceneView.cs` | Кадр сцены призрака с камерой и проекцией. (из комментария класса) | нет | `GhostCanvas`, `GhostFigurePainter`, `GhostFloorPainter`, `GhostLabelPainter` |
| `CameraRowsBuilder` | 149 | `CameraRowsBuilder.cs` | Общий построитель экранов ракурсов. (из комментария класса) | нет | `ChromeGridMetrics`, `PauseCameraPager`, `PauseCameraScreens`, `PauseScreensView`, `PreGameChrome.Camera` |
| `DebugPanelView` | 137 | `DebugPanelView.cs` | Отладочная панель, подвид окна. (из комментария класса) | нет | `MainWindow`, `Startup/WindowChromeSetup` |
| `PageIndicator` | 149 | `PageIndicator.cs` | Индикатор листания у края. (из комментария класса) | нет | `BandFrame`, `BandFrameGeometry`, `PauseScreensView` |
| `GameButtons` | 144 | `GameButtons.cs` | Фабрики кнопок HUD: круглая с глифом, главная "Старт", вторичная, сегментная скорости и выделение сегмента; палитра, в GameStyle. (из комментария класса) | нет | `BottomBand`, `GameChrome.NoButton`, `HeaderView`, `LoginBlockUpdater`, `LoginDuoPanelView`, `TopBand` |
| `ContentRows` | 131 | `ContentRows.cs` | Ряды содержания рамки. (из комментария класса) | нет | `BandFrame` |
| `LoginScenesView` | 140 | `LoginScenesView.cs` | Сетка экрана входа и панели сцен, подвид PreGameChrome. (из комментария класса) | нет | `PreGameChrome` |
| `SkeletonBones` | 140 | `SkeletonBones.cs` | Скелет человека: кости парами суставов; измеренные суставы сплошной линией цветом человека, достроенные золотым, Invalid пропускаются. Цвет человек… (из комментария класса) | нет | `AxonSceneShapes`, `SceneViews` |
| `GhostPoseSolver` | 139 | `GhostPoseSolver.cs` | Прямая кинематика и метрика позы призрака. (из комментария класса) | нет | `GhostCanvas`, `GhostFigurePainter`, `GhostFloorPainter`, `GhostSceneView` |
| `ProfileContentBuilder` | 138 | `ProfileContentBuilder.cs` | Построение содержания экранов профилей. (из комментария класса) | нет | `PreGameChrome.Profiles` |
| `FinalScreenView` | 136 | `FinalScreenView.cs` | Финальный экран итогов трека, подвид окна. (из комментария класса) | нет | `MainWindow`, `Startup/WindowViewParts` |
| `GestureOverlay` | 135 | `GestureOverlay.cs` | слой жестового курсора: курсор, ореолы целей, заполнение удержания | нет | `MainWindow.Input` |
| `ScreenPaging` | 123 | `ScreenPaging.cs` | Листание страниц экранов до игры. (из комментария класса) | нет | `PreGameChrome.Navigation` |
| `AxonLabelLayout` | 122 | `AxonLabelLayout.cs` | Раскладка подписей аксонометрии. (из комментария класса) | нет | `SceneCanvas` |
| `Band` | 112 | `Band.cs` | Полоса кнопок рамки: панель, кнопки в порядке SetBand и их надписи, состояние последнего SetBand; поиск кнопки по надписи для свойств кнопок экрано… (из комментария класса) | нет | `BandFrame` |
| `BottomBand` | 120 | `BottomBand.cs` | Нижняя полоса HUD: плей/рестарт, "Старт", "Остановить показ", сегменты скорости, "Кадр" и кнопка ракурса. Дорожку времени строит подвид ProgressTra… (из комментария класса) | нет | `ChromeWiring`, `GameChrome` |
| `SceneSetupView` | 118 | `SceneSetupView.cs` | Экран полной настройки сцены, подвид PreGameChrome. (из комментария класса) | нет | `PreGameChrome` |
| `TopBand` | 115 | `TopBand.cs` | Верхняя полоса HUD: название трека, надпись ракурса, плашка оценки "Совпадение", "К трекам" и отладка. Сеттеры, SetTrack, SetCamera, SetScore; вид… (из комментария класса) | нет | `ChromeWiring`, `GameChrome` |
| `ProfilesListScreen` | 113 | `ProfilesListScreen.cs` | Экран "Кто играет": полоса страницами по пять, карточки игроков и последней кнопкой "Новый профиль"; кнопок страниц нет, листание у края; выбор к… (из комментария класса) | нет | `PreGameChrome.Profiles`, `ProfileScreens`, `ProfilesLibrary` |
| `NextUpScreen` | 111 | `NextUpScreen.cs` | Экран "Что потренировать". (из комментария класса) | нет | `PreGameChrome.Profiles`, `ProfileScreens`, `ProfilesLibrary` |
| `DuoLayoutView` | 110 | `DuoLayoutView.cs` | Перекладка панелей игрового экрана вдвоём, на каждом тике окна. (из комментария класса) | нет | `MainWindow.Duo` |
| `FinalCard` | 110 | `FinalCard.cs` | Карточка результатов: заголовок, число и статистика; вариант вдвоём, две колонки: имя игрока, "Трек пройден"/"Трек закончен", итог и статистика ка… (из комментария класса) | нет | `FinalResultsView` |
| `BandFrameGeometry` | 108 | `BandFrameGeometry.cs` | Геометрия рамки с полосой при смене размера. (из комментария класса) | нет | `BandFrame` |
| `PauseMenuBand` | 105 | `PauseMenuBand.cs` | Меню паузы: та же рамка снизу, что у экранов до трека, строка подсказки над полосой из четырёх кнопок "Продолжить", "Сначала", "Ракурс", "К трекам… (из комментария класса) | нет | `ChromeWiring`, `GameChrome` |
| `StatsTable` | 105 | `StatsTable.cs` | Таблица показателей по набору записей. (из комментария класса) | нет | `Startup/WindowStartupGame`, `StatsLaunch` |
| `TutorialView` | 105 | `TutorialView.cs` | Экран обучения жестам, подвид PreGameChrome. (из комментария класса) | нет | `PreGameChrome` |
| `SceneSetupMarks` | 103 | `SceneSetupMarks.cs` | Метки точек шага показов полной настройки. (из комментария класса) | нет | `PreGameChrome.SceneSetup` |
| `PauseScreensView` | 100 | `PauseScreensView.cs` | Визуальное дерево экранов ракурсов паузы. (из комментария класса) | нет | `PauseCameraScreens` |
| `TargetButtons` | 99 | `TargetButtons.cs` | нет | нет | `Band`, `ContentRows`, `FinalBand`, `HeaderView`, `MeasuresScreen`, `PauseBandLayout` и ещё 11 |
| `DuoZoneRenderer` | 106 | `Features/DuoZoneRenderer.cs` | Отрисовка зон игрового экрана вдвоём. (из комментария класса) | нет | `MainWindow.Duo` |
| `ProfileScreens` | 97 | `ProfileScreens.cs` | Сборка экранов профилей. (из комментария класса) | нет | `PreGameChrome.Profiles` |
| `PauseBandLayout` | 84 | `PauseBandLayout.cs` | Геометрия экранов ракурсов паузы. (из комментария класса) | нет | `FinalBand`, `PauseCameraScreens`, `PauseScreensView` |
| `SceneParamRowTexts` | 93 | `SceneParamRowTexts.cs` | Тексты строк таблицы параметров. (из комментария класса) | нет | `PreGameChrome.SceneParams` |
| `LoginScenePanels` | 92 | `LoginScenePanels.cs` | Панели сцены входа "Эталон" и "Вы". (из комментария класса) | нет | `LoginRitualState`, `PreGameChrome.Login` |
| `SensorHeightEditor` | 92 | `SensorHeightEditor.cs` | Редактор высоты сенсора экрана "Параметры сцены". (из комментария класса) | нет | `PreGameChrome.SceneParams` |
| `AxonGeometry` | 91 | `AxonGeometry.cs` | Чистая геометрия фигур аксонометрии. (из комментария класса) | нет | `AxonLabelLayout`, `AxonSceneShapes`, `SceneCanvas`, `SceneTextStack`, `SceneViews`, `SkeletonBones` |
| `ChromeWiring` | 90 | `ChromeWiring.cs` | Сборка игрового экрана. (из комментария класса) | нет | `GameChrome` |
| `HeaderView` | 90 | `HeaderView.cs` | Шапка экранов до игры, подвид PreGameChrome. (из комментария класса) | нет | `PreGameChrome` |
| `AngleRing` | 89 | `Features/AngleRing.cs` | Кольцо кнопок камер вокруг "танцора". (из комментария класса) | нет | `ViewsFeature` |
| `SceneCheckMockLayout` | 86 | `SceneCheckMockLayout.cs` | Разметка макета быстрой проверки. (из комментария класса) | нет | `PreGameChrome.SceneCheck` |
| `SceneSetupStepTexts` | 86 | `SceneSetupStepTexts.cs` | Тексты шагов полной настройки. (из комментария класса) | нет | `PreGameChrome.SceneSetup` |
| `SceneViews` | 85 | `SceneViews.cs` | Виды спереди и сверху сцены сенсора. (из комментария класса) | нет | `SceneCanvas` |
| `AxonViewInput` | 83 | `AxonViewInput.cs` | Ввод вращения вида аксонометрии, вынесен из SceneCanvas. (из комментария класса) | нет | `SceneCanvas` |
| `HistoryScreen` | 83 | `HistoryScreen.cs` | Экран "История": полосы нет, в поле содержания ряд карточек попыток страницами по пять, новые сверху; строка-карточка, цель жеста и клик мышью, от… (из комментария класса) | нет | `PreGameChrome.Profiles`, `ProfileScreens`, `ProfilesLibrary` |
| `RecordsLibrary` | 83 | `RecordsLibrary.cs` | Библиотека записей экрана до игры. (из комментария класса) | нет | `PreGameChrome.Styles` |
| `StopPoseHoldView` | 83 | `StopPoseHoldView.cs` | Индикатор позы остановки, подвид GameChrome. (из комментария класса) | нет | `ChromeWiring`, `GameChrome` |
| `HeaderPlateOffsets` | 80 | `HeaderPlateOffsets.cs` | Раскладка плашек шапки PreGameChrome. (из комментария класса) | нет | `PreGameChrome.Header` |
| `ProfileDeleteView` | 78 | `ProfileDeleteView.cs` | Экран "Удалить": текст подтверждения в поле содержания, полоса из двух "Удалить", "Отмена". (из комментария класса) | нет | `PreGameChrome.Profiles`, `ProfileScreens` |
| `FinalBand` | 75 | `FinalBand.cs` | Полоса итоговой карточки. (из комментария класса) | нет | `FinalResultsView` |
| `LoginRitualState` | 74 | `LoginRitualState.cs` | Состояние ритуала одиночного входа. (из комментария класса) | нет | `PreGameChrome.Login` |
| `DuoScreenView` | 73 | `DuoScreenView.cs` | Игровой экран вдвоём, подвид окна. (из комментария класса) | нет | `MainWindow`, `Startup/WindowViewParts` |
| `MeasuresScreen` | 73 | `MeasuresScreen.cs` | Экран "Мерки": полосы нет, таблица мерок выбранного игрока в поле содержания, целей нет, кроме шапки; мерок нет, как они измеряются. Сетка экрана … (из комментария класса) | нет | `PreGameChrome.Profiles`, `ProfileScreens` |
| `SceneSetupPointMarkers` | 73 | `SceneSetupPointMarkers.cs` | Показ точек шага показов полной настройки сцены. (из комментария класса) | нет | `SceneSetupMarks` |
| `CountdownView` | 72 | `CountdownView.cs` | Отсчёт и "Приготовиться", подвид GameChrome. (из комментария класса) | нет | `ChromeWiring`, `GameChrome` |
| `ChromeGridMetrics` | 71 | `ChromeGridMetrics.cs` | Раскладка экрана до трека по размеру окна. (из комментария класса) | нет | `PreGameChrome` |
| `GhostGeometry` | 71 | `GhostGeometry.cs` | Чистые помощники отрисовки GhostCanvas. (из комментария класса) | нет | `GhostFigurePainter`, `GhostLabelPainter` |
| `HaloLayout` | 70 | `HaloLayout.cs` | Зоны ореолов целей окна и выбор цели по курсору. (из комментария класса) | нет | `GestureController` |
| `RecordCardsBuilder` | 69 | `RecordCardsBuilder.cs` | Группировка записей каталога в карточки стиля. (из комментария класса) | нет | `PreGameChrome.Styles`, `RecordsLibrary` |
| `StartGate` | 69 | `StartGate.cs` | Ожидание начальной позы. (из комментария класса) | нет | `ChromeWiring`, `AttemptFlowCommands`, `AttemptStartGateOps`, `GameChrome`, `TrackClock` |
| `ProgressTrack` | 68 | `ProgressTrack.cs` | Дорожка времени: надпись "m:ss / m:ss", дорожка прогресса и её заполнение; долю прогресса ведёт SetTime, ширину заполнения, UpdateProgressFill. (из комментария класса) | нет | `BottomBand`, `ChromeWiring`, `GameChrome` |
| `SceneParamsTableContent` | 68 | `SceneParamsTableContent.cs` | Постройка содержания таблицы параметров. (из комментария класса) | нет | `PreGameChrome.SceneParams` |
| `LoginDuoPanelView` | 66 | `LoginDuoPanelView.cs` | Панель входа вдвоём, подвид PreGameChrome. (из комментария класса) | нет | `PreGameChrome` |
| `LoginScreenProbe` | 63 | `LoginScreenProbe.cs` | Средства проверок раскладки экрана входа. (из комментария класса) | нет | `Regression/DuoLoginEntranceRegression`, `Regression/DuoLoginHeadAnswersRegression`, `Regression/DuoLoginProfilesRegression`, `Regression/PreGameLoginRegression`, `Regression/PreGameRitualProfilesRegression`, `Regression/PreGameUiChecks` |
| `GameStyle` | 61 | `GameStyle.cs` | Игровая палитра и фабрики элементов HUD. (из комментария класса) | нет | `BottomBand`, `CameraRowsBuilder`, `CountdownView`, `DuelZoneViews`, `DuoLoginStateView`, `DuoScreenView` и ещё 53 |
| `SensorPanelView` | 61 | `SensorPanelView.cs` | Панель "Сцена сенсора", подвид окна. (из комментария класса) | нет | `MainWindow`, `Startup/WindowViewParts` |
| `ZoomControl` | 61 | `ZoomControl.cs` | Ползунок кадра: надпись "Кадр", ползунок и значение "xN.N"; защита от повторной записи _zoomUpdateGuard ведёт SetZoom. (из комментария класса) | нет | `BottomBand`, `ChromeWiring`, `GameChrome` |
| `GhostSkin` (struct) | 59 | `GhostSkin.cs` | Разметка одного призрака. (из комментария класса) | нет | `GhostCanvas`, `GhostFigurePainter` |
| `ProfileEditorEntry` | 59 | `ProfileEditorEntry.cs` | Открытие экранов редактора профилей. (из комментария класса) | нет | `PreGameChrome.Profiles` |
| `SceneCheck` | 59 | `SceneCheck.cs` | нет | нет | `Options`, `Program`, `Core/Screens` |
| `ScreenTitles` | 59 | `ScreenTitles.cs` | Заголовки экранов до трека. (из комментария класса) | нет | `PreGameChrome.Navigation` |
| `LoginStateBlockView` | 58 | `LoginStateBlockView.cs` | Блок состояния входа, подвид PreGameChrome. (из комментария класса) | нет | `PreGameChrome` |
| `PreviewScreens` | 58 | `PreviewScreens.cs` | Экраны показа: предложение показа и его итог. Код перенесён из PreGameChrome.Card.cs без изменений. (из комментария класса) | нет | `PreGameChrome.Card` |
| `BackRoutes` | 57 | `BackRoutes.cs` | Переход "‹ Назад": текст уровня решает, куда вести, и там же "нет" головой. Вынесено из PreGameChrome.GoBack. (из комментария класса) | нет | `PreGameChrome.Navigation` |
| `DuelZoneViews` | 56 | `DuelZoneViews.cs` | Индикаторы зон игрового экрана вдвоём. (из комментария класса) | нет | `ChromeWiring`, `GameChrome` |
| `PlayerCardFactory` | 54 | `PlayerCardFactory.cs` | Аватар и содержимое карточки игрока в списке "Кто играет" и кисть цвета профиля. (из комментария класса) | нет | `PreGameChrome.Profiles`, `ProfilesListScreen` |
| `RecordCardRow` | 54 | `RecordCardRow.cs` | Ряд целей над карточкой записи и подсветка кнопок исполнений. (из комментария класса) | нет | `PreGameChrome.Card` |
| `FinalResultsView` | 53 | `FinalResultsView.cs` | Итоговые элементы игрового экрана. (из комментария класса) | нет | `ChromeWiring`, `GameChrome` |
| `GhostUserAnchor` | 53 | `GhostUserAnchor.cs` | Якорь фигуры игрока: первый непустой кадр после ResetFrame или после перерыва без игрока дольше ResetSec; краткие пропадания трекинга якорь не трог… (из комментария класса) | нет | `GhostCanvas` |
| `RecordsCardFactory` | 53 | `RecordsCardFactory.cs` | Карточка записи на "Записях". (из комментария класса) | нет | `PreGameChrome.Styles`, `RecordsLibrary` |
| `RecordInfoCard` | 52 | `RecordInfoCard.cs` | Карточка сведений записи и её геометрия. (из комментария класса) | нет | `PreGameChrome.Card` |
| `ScreenPanelsVisibility` | 51 | `ScreenPanelsVisibility.cs` | Показ и скрытие фиксированных панелей по экрану. (из комментария класса) | нет | `PreGameChrome.Navigation` |
| `BandItem` (struct) | 45 | `BandItem.cs` | Кнопка полосы: надпись, команда, признак выбранной, признак "цель жеста". Кнопка несёт команду либо не несёт ничего: пустой слот ряда, подпись, вык… (из комментария класса) | нет | `Band`, `BandFrame`, `CameraRowsBuilder`, `ContentRows`, `HistoryScreen`, `MeasuresScreen` и ещё 20 |
| `SceneCheckMockView` | 50 | `SceneCheckMockView.cs` | Макет быстрой проверки сцены, подвид PreGameChrome. (из комментария класса) | нет | `PreGameChrome` |
| `BackButtonLabels` | 48 | `BackButtonLabels.cs` | Подписи "‹ Назад": куда ведёт кнопка шапки. Вынесено из PreGameChrome.BackButtonText. (из комментария класса) | нет | `PreGameChrome.Navigation` |
| `SceneParamsFontFit` | 47 | `SceneParamsFontFit.cs` | Ширина блока таблицы параметров и подбор шрифта её блоков по ширине. (из комментария класса) | нет | `PreGameChrome.SceneParams` |
| `PausePillView` | 43 | `PausePillView.cs` | Таблетка "Пауза", подвид GameChrome. (из комментария класса) | нет | `ChromeWiring`, `GameChrome` |
| `GhostLengths` (struct) | 39 | `GhostLengths.cs` | Длины костей и тулова для отрисовки призрака, метры. (из комментария класса) | нет | `Attempt/IAttemptView`, `AttemptFeature`, `DuoZoneRenderer`, `IRecordCardHost`, `RecordCardHostBridge`, `RecordCardLoader` и ещё 11 |
| `SceneParamStepMath` | 39 | `SceneParamStepMath.cs` | Чистый расчёт ступеней полосы "Параметров сцены". (из комментария класса) | нет | `PreGameChrome.SceneParams`, `SensorHeightEditor` |
| `HistoryTexts` | 38 | `HistoryTexts.cs` | Тексты строк "Истории" и "Что потренировать". (из комментария класса) | нет | `HistoryScreen`, `NextUpScreen`, `PreGameChrome.Profiles` |
| `TutorialDotsTrack` | 38 | `TutorialDotsTrack.cs` | Точки шагов обучения: держит панель и список точек, строит точки по числу шагов плана и красит состояния. Код перенесён из PreGameChrome.Tutorial.c… (из комментария класса) | нет | `PreGameChrome.Tutorial` |
| `GhostVec` (struct) | 37 | `GhostVec.cs` | Точка скелета призрака в мировых метрах. (из комментария класса) | нет | `DuoZoneRenderer`, `GhostCanvas`, `GhostFigurePainter`, `GhostPoseSolver`, `GhostSceneView` |
| `ProfilePlateContent` | 35 | `ProfilePlateContent.cs` | Содержимое плашки профиля в шапке PreGameChrome. (из комментария класса) | нет | `PreGameChrome.Header` |
| `SceneSetupMetrics` | 35 | `SceneSetupMetrics.cs` | Размеры полной настройки сцены от игровой площади. (из комментария класса) | нет | `SceneSetupMarks` |
| `GenreLabels` | 34 | `GenreLabels.cs` | Метки стилей каталога. (из комментария класса) | нет | `RecordCatalog`, `RecordOrder` |
| `ProfileTexts` | 33 | `ProfileTexts.cs` | Тексты профиля: "заходил …" по времени Москвы, сводка мерок, метры в сантиметрах. Вынесено из PreGameChrome.Profiles.cs без изменения кода. (из комментария класса) | нет | `MeasuresScreen`, `PlayerCardFactory`, `ProfileContentBuilder` |
| `TakesOrder` | 32 | `TakesOrder.cs` | Порядок исполнений связки. (из комментария класса) | нет | `PreGameChrome.Card`, `RecordCardRow`, `RecordCardState` |
| `GhostFloorPainter` | 31 | `GhostFloorPainter.cs` | Пол и сетка сцены: линии пола 4x4 м с шагом 1 м, повёрнутые yaw, с перспективой, и зелёная линия пола поперёк взгляда камеры. Построение пола вынес… (из комментария класса) | нет | `GhostCanvas`, `GhostLabelPainter` |
| `GhostJoints` (struct) | 31 | `GhostPoseSolver.cs` | Суставы фигуры призрака в метрах. (из комментария класса) | нет | нет |
| `HudShellView` | 31 | `HudShellView.cs` | Игровое оформление, подвид окна. (из комментария класса) | нет | `MainWindow`, `Startup/WindowViewParts` |
| `TutorialColumnPlacer` | 31 | `TutorialColumnPlacer.cs` | Колонка текста шага обучения и геометрия панели наставника. (из комментария класса) | нет | `PreGameChrome.Tutorial` |
| `RecordCardStars` | 30 | `RecordCardStars.cs` | Оформление сведений записи в карточке. (из комментария класса) | нет | `RecordsLibrary` |
| `SceneParamsBandItems` | 30 | `SceneParamsBandItems.cs` | Список кнопок полосы "Параметров сцены" по режиму. (из комментария класса) | нет | `PreGameChrome.SceneParams` |
| `TutorialCursorAnimator` | 30 | `TutorialCursorAnimator.cs` | Учебный курсор обучения. (из комментария класса) | нет | `PreGameChrome.Tutorial` |
| `VoiceHeaderText` | 30 | `VoiceHeaderText.cs` | Текст индикатора голоса в шапке PreGameChrome и ширина полосы уровня. (из комментария класса) | нет | `PreGameChrome.Header` |
| `CameraRingView` | 28 | `CameraRingView.cs` | Кольцо камер, подвид окна. (из комментария класса) | нет | `MainWindow`, `Regression/CatalogBrowseRegression`, `Startup/WindowChromeSetup` |
| `SensorHeightRowTexts` | 28 | `SensorHeightRowTexts.cs` | Тексты строки высоты сенсора. (из комментария класса) | нет | `SensorHeightEditor` |
| `StylesGridModel` | 28 | `StylesGridModel.cs` | Модель страницы экрана "Стиль". (из комментария класса) | нет | `PreGameChrome.Styles` |
| `PauseCameraPager` | 27 | `PauseCameraPager.cs` | Состояние листания экрана положений паузы. (из комментария класса) | нет | `PauseCameraScreens` |
| `RecordSpeedBand` | 22 | `RecordSpeedBand.cs` | Полоса карточки записи. (из комментария класса) | нет | `PreGameChrome.Card`, `RecordCardState` |
| `SceneFieldColumns` | 27 | `SceneFieldColumns.cs` | Колонки поля экрана сцены в рамке. (из комментария класса) | нет | `PreGameChrome.SceneParams` |
| `GestureHints` | 25 | `GestureHints.cs` | нет | нет | `FinalBand`, `PreGameChrome.Menu`, `PreGameChrome.Settings`, `Regression/PreGameTutorialStepsRegression`, `Regression/UiSettingsRegression`, `StatusTexts` |
| `MeasureRows` | 24 | `MeasureRows.cs` | Строки таблицы мерок экрана "Мерки" и текст по центру строки. (из комментария класса) | нет | `MeasuresScreen` |
| `RayCursor` | 24 | `RayCursor.cs` | Курсор по лучу руки: пересечение луча плечо → запястье с плоскостью экрана сцены; пересечения нет, последняя точка, где оно было, или центр окна. … (из комментария класса) | нет | `GestureController` |
| `NoButtonPlacement` | 23 | `NoButtonPlacement.cs` | Первичная укладка кнопки "Нет" в шапке. (из комментария класса) | нет | `PreGameChrome.Navigation` |
| `VoicePhrasePill` | 23 | `VoicePhrasePill.cs` | Плашка последней голосовой фразы на паузе. (из комментария класса) | нет | `ChromeWiring`, `GameChrome` |
| `SceneTextStack` | 22 | `SceneTextStack.cs` | Текстовый стек сцены: FormattedText по DPI владельца, пилюля-подложка подписи скруглённым прямоугольником и прямая отрисовка текста поверх линий се… (из комментария класса) | нет | `SceneCanvas` |
| `BandFrameScreens` | 21 | `BandFrameScreens.cs` | Экраны с полосой-рамкой снизу. (из комментария класса) | нет | `PreGameChrome.Navigation` |
| `RecordTabsBuilder` | 21 | `RecordTabsBuilder.cs` | Вкладки класса записей в полосе. (из комментария класса) | нет | `PreGameChrome.Styles` |
| `SceneSetupStepPanels` | 21 | `SceneSetupStepPanels.cs` | Видимость пары "макет + колонка", панели шага места и инструкции "Точность низка" по шагу полной настройки. (из комментария класса) | нет | `PreGameChrome.SceneSetup` |
| `StatusTexts` | 21 | `StatusTexts.cs` | Текст строки подсказки экранов до трека. (из комментария класса) | нет | `PreGameChrome` |
| `GhostLabelPainter` | 20 | `GhostLabelPainter.cs` | Подписи сцены на подложках. (из комментария класса) | нет | `GhostCanvas` |
| `PreviewPillView` | 20 | `PreviewPillView.cs` | Надпись "Показ", подвид GameChrome. (из комментария класса) | нет | `ChromeWiring`, `GameChrome` |
| `RecordCardTexts` | 20 | `RecordCardTexts.cs` | Тексты названий карточки записи. (из комментария класса) | нет | `PreGameChrome.Card`, `RecordCardRow`, `RecordCardState` |
| `RootGrid` | 20 | `RootGrid.cs` | Корень экранов до игры. (из комментария класса) | нет | `Band`, `BandFrame`, `ContentRows`, `HeaderView`, `PreGameChrome`, `SceneSetupMarks` и ещё 2 |
| `SceneSetupDiagonalBand` | 20 | `SceneSetupDiagonalBand.cs` | Полоса шага Diagonal: кнопка на каждую ступень и "Дальше ›"; ступени запоминаются при создании кнопок, подсветка сравнивает значения, а не подписи.… (из комментария класса) | нет | `PreGameChrome.SceneSetup` |
| `SceneParamsView` | 17 | `SceneParamsView.cs` | Таблица "Параметры сцены", подвид PreGameChrome. (из комментария класса) | нет | `PreGameChrome` |
| `VoicePhraseWindow` | 17 | `VoicePhraseWindow.cs` | Последняя услышанная фраза с окном показа PhraseShowSec секунд. (из комментария класса) | нет | `VoiceController` |
| `SceneCheckViewRects` | 15 | `SceneCheckViewRects.cs` | Прямоугольник макета быстрой проверки в координатах корня окна. (из комментария класса) | нет | `PreGameChrome.SceneCheck` |
| `SceneSetupRects` | 15 | `SceneSetupRects.cs` | Прямоугольник элемента полной настройки сцены в координатах корня окна. (из комментария класса) | нет | `PreGameChrome.SceneSetup` |
| `ScreenRebuilds` | 15 | `ScreenRebuilds.cs` | Перестройки по экрану. (из комментария класса) | нет | `PreGameChrome.Navigation` |
| `ViewCameraLabels` | 15 | `ViewCameraLabels.cs` | Положение ракурса карточки записи. (из комментария класса) | нет | `PreGameChrome.Card`, `RecordCardState` |

Мельче 15 строк кода (11): `SceneParamsKnown` (14), `ElementMover` (12), `Scene3dView` (12), `UserBody` (12), `ReplayDebugText` (10), `SceneSetupCounterFormat` (10), `AxonShape` (9), `WindowBrushes` (9), `RecordCard` (8), `SceneSetupStatusRoute` (7), `AxonShapeKind` (6).

### Слой «Проверки и снимки» (96 типов)

| Тип | Строк кода | Файл | Отвечивает за | Реализует | Кто использует |
| --- | --- | --- | --- | --- | --- |
| `FrameScan` | 189 | `FrameScan.cs` | Прогон кадрирования по всей длине записей без окна. (из комментария класса) | нет | `ScanLaunch` |
| `PreGameTutorialStepsRegression` | 185 | `Regression/PreGameTutorialStepsRegression.cs` | Сегмент "обучение жестам по шагам" прогона pregame. (из комментария класса) | нет | `Regression/PreGameRegression` |
| `PreGameSceneSetupAccuracyRegression` | 183 | `Regression/PreGameSceneSetupAccuracyRegression.cs` | Сегмент "неточные круги и шаг "Точность низка" прогона pregame. (из комментария класса) | нет | `Regression/PreGameRegression` |
| `DuoLoginProfilesRegression` | 181 | `Regression/DuoLoginProfilesRegression.cs` | Сегмент "цели и профили правого места на входе вдвоём" прогона duo. (из комментария класса) | нет | `Regression/DuoRegression` |
| `PreGameSceneSetupAnswersRegression` | 179 | `Regression/PreGameSceneSetupAnswersRegression.cs` | Сегмент "ответы на шагах точности и готовности" прогона pregame. (из комментария класса) | нет | `Regression/PreGameRegression` |
| `PreGameVoiceSpeedAngleRegression` | 178 | `Regression/PreGameVoiceSpeedAngleRegression.cs` | Сегмент "голос, скорость голосом и ракурс" прогона pregame. (из комментария класса) | нет | `Regression/PreGameRegression` |
| `DuoLoginHeadAnswersRegression` | 176 | `Regression/DuoLoginHeadAnswersRegression.cs` | Сегмент "ответ головой и голосом за своё место на входе вдовоём" прогона duo. (из комментария класса) | нет | `Regression/DuoRegression` |
| `PreGameLoginRegression` | 175 | `Regression/PreGameLoginRegression.cs` | Сегмент "Вход/ритуал + быстрая проверка" прогона pregame. (из комментария класса) | нет | `Regression/PreGameRegression` |
| `PreGameSceneCheckRegression` | 174 | `Regression/PreGameSceneCheckRegression.cs` | Сегмент "Проверка сцены" прогона pregame. (из комментария класса) | нет | `Regression/PreGameRegression` |
| `PreGameStylesRecordsRegression` | 172 | `Regression/PreGameStylesRecordsRegression.cs` | Сегмент "путь по новому дереву. (из комментария класса) | нет | `Regression/PreGameRegression` |
| `TourRunner` | 170 | `Shots/TourRunner.cs` | Тур ракурсов: один запуск без сенсора обходит камеры записи с файлами, на каждый момент и множитель "Кадр" ставит видео на паузу, прокручивает сгла… (из комментария класса) | нет | `Shots/ShotDrivers` |
| `UiGameScreensRegression` | 181 | `Regression/UiGameScreensRegression.cs` | Сегмент "игра включена. (из комментария класса) | нет | `Regression/UiRegression` |
| `PreGameStyleGesturesRegression` | 165 | `Regression/PreGameStyleGesturesRegression.cs` | Сегмент "жесты на экране стиля" прогона pregame. (из комментария класса) | нет | `Regression/PreGameRegression` |
| `PreGameMenuRegression` | 164 | `Regression/PreGameMenuRegression.cs` | Сегмент "Меню, настройки, параметры сцены" прогона pregame. (из комментария класса) | нет | `Regression/PreGameRegression` |
| `CatalogCameraRegression` | 161 | `Regression/CatalogCameraRegression.cs` | Сегмент "экраны ракурса карточки записи" прогона catalog. (из комментария класса) | нет | `Regression/CatalogBrowseRegression` |
| `PreGameDemoHistoryRegression` | 161 | `Regression/PreGameDemoHistoryRegression.cs` | Сегмент "демонстрационная история и "Что потренировать"". (из комментария класса) | нет | `Regression/PreGameRegression` |
| `UiPreviewOfferRegression` | 161 | `Regression/UiPreviewOfferRegression.cs` | Сегмент "предложение показа и режим показа" прогона ui. (из комментария класса) | нет | `Regression/UiRegression` |
| `PreGameSceneSetupPointsRegression` | 159 | `Regression/PreGameSceneSetupPointsRegression.cs` | Сегмент "точный круг по трём местам, итог и файл сцены" прогона pregame. (из комментария класса) | нет | `Regression/PreGameRegression` |
| `GameScreenShots` | 169 | `Shots/GameScreenShots.cs` | Прогон снимка --shot и состояния игрового экрана --game-state. (из комментария класса) | нет | `Shots/ShotDrivers` |
| `CatalogBrowseRegression` | 150 | `Regression/CatalogBrowseRegression.cs` | Первая половина прогона catalog. (из комментария класса) | нет | `Regression/CatalogRegression` |
| `PreGameUiChecks` | 149 | `Regression/PreGameUiChecks.cs` | Помощники проверок интерфейса прогона pregame. (из комментария класса) | нет | `Regression/CatalogBrowseRegression`, `Regression/CatalogCameraRegression`, `Regression/PreGameAssumedSceneCheckRegression`, `Regression/PreGameDemoHistoryRegression`, `Regression/PreGameHistoryAttemptsRegression`, `Regression/PreGameHistoryTailRegression` и ещё 21 |
| `PreGameHistoryAttemptsRegression` | 148 | `Regression/PreGameHistoryAttemptsRegression.cs` | Сегмент "строки истории попыток". (из комментария класса) | нет | `Regression/PreGameRegression` |
| `PreGameRitualProfilesRegression` | 144 | `Regression/PreGameRitualProfilesRegression.cs` | Сегмент "таймаут входа, вопрос входа, профили" прогона pregame. (из комментария класса) | нет | `Regression/PreGameRegression` |
| `CatalogRingCardsRegression` | 139 | `Regression/CatalogRingCardsRegression.cs` | Вторая половина прогона catalog, группа "кольцо ракурсов, шаги 9-10". (из комментария класса) | нет | `Regression/CatalogRegression` |
| `MusicStageHalfRegression` | 133 | `Regression/MusicStageHalfRegression.cs` | Сегмент "подготовленный звук ступеней 0.5 и 2" прогона music. (из комментария класса) | нет | `Regression/MusicRegression` |
| `DuoPlayStartRegression` | 186 | `Regression/DuoPlayStartRegression.cs` | Сегмент "попытка вдвоём. (из комментария класса) | нет | `Regression/DuoRegression` |
| `StopPoseScan` | 132 | `StopPoseScan.cs` | Измерение позы остановки в эталонах, без окна и без сенсора. (из комментария класса) | нет | `Program` |
| `CaptureRunRegression` | 129 | `Regression/CaptureRunRegression.cs` | Сегмент "прогон по записи до конца" прогона capture. (из комментария класса) | нет | `Regression/CaptureRegression` |
| `CatalogRunsRegression` | 128 | `Regression/CatalogRunsRegression.cs` | Вторая половина прогона catalog, группа "шаги 14-17". (из комментария класса) | нет | `Regression/CatalogRegression` |
| `StillScan` | 128 | `StillScan.cs` | Измерение "неподвижный игрок по всему каталогу". (из комментария класса) | нет | `Program` |
| `UiStopPosePauseRegression` | 127 | `Regression/UiStopPosePauseRegression.cs` | Сегмент "поза остановки и пауза" прогона ui. (из комментария класса) | нет | `Regression/UiRegression` |
| `CursorMetrics` | 126 | `CursorMetrics.cs` | Честные метрики курсора в градусах по последовательности кадров жестов. (из комментария класса) | нет | `CursorCalmSpeed`, `CursorHonestPairs`, `CursorRawLag`, `Regression/CaptureRegression` |
| `PreGamePlaybackRegression` | 121 | `Regression/PreGamePlaybackRegression.cs` | Сегмент "воспроизведение записи после карточки". (из комментария класса) | нет | `Regression/PreGameRegression` |
| `DuoNoVideoRegression` | 171 | `Regression/DuoNoVideoRegression.cs` | Сегмент "попытка вдвоём на записи без видео. (из комментария класса) | нет | `Regression/DuoRegression` |
| `PreGameAssumedSceneCheckRegression` | 120 | `Regression/PreGameAssumedSceneCheckRegression.cs` | Блок "проверка без сцены и плоскость по предположению" сегмента "Проверка сцены" прогона pregame. (из комментария класса) | нет | `Regression/PreGameSceneCheckRegression` |
| `PreGameSceneSetupExitRegression` | 120 | `Regression/PreGameSceneSetupExitRegression.cs` | Сегмент "выходы полной настройки и "3D сцена"" прогона pregame. (из комментария класса) | нет | `Regression/PreGameRegression` |
| `DuoPlayerLossRegression` | 117 | `Regression/DuoPlayerLossRegression.cs` | Сегмент "потеря и возврат игрока, "Сначала" при отсутствующем игроке" прогона duo. (из комментария класса) | нет | `Regression/DuoRegression` |
| `PreGameProfileEditorRegression` | 116 | `Regression/PreGameProfileEditorRegression.cs` | Сегмент "перезапись мерок, редактор профиля, фокус клавиатуры" прогона pregame. (из комментария класса) | нет | `Regression/PreGameRegression` |
| `PreGameRecordCardGesturesRegression` | 116 | `Regression/PreGameRecordCardGesturesRegression.cs` | Сегмент "жесты на карточке записи" прогона pregame. (из комментария класса) | нет | `Regression/PreGameRegression` |
| `UiStartGateRegression` | 122 | `Regression/UiStartGateRegression.cs` | Сегмент "ожидание начальной позы" прогона ui. (из комментария класса) | нет | `Regression/UiRegression` |
| `TourSteps` | 113 | `Shots/TourSteps.cs` | Шаги тура ракурсов: список камер с файлами видео, перемотка на момент с ожиданием смены кадра, шаг на после перемотки, листы "девяти ракурсов" посл… (из комментария класса) | нет | `Shots/TourRunner` |
| `UiCountdownRestartRegression` | 150 | `Regression/UiCountdownRestartRegression.cs` | Сегмент ""Сначала" во время отсчёта" прогона ui. (из комментария класса) | нет | `Regression/UiRegression` |
| `DuoLoginConfirmRegression` | 111 | `Regression/DuoLoginConfirmRegression.cs` | Сегмент "вопрос "Играем вдвоём?" на одиночном входе" прогона duo. (из комментария класса) | нет | `Regression/DuoRegression` |
| `PreGameNewcomerJournalRegression` | 111 | `Regression/PreGameNewcomerJournalRegression.cs` | Заключительные проверки прогона pregame. (из комментария класса) | нет | `Regression/PreGameRegression` |
| `PreGameHistoryTailRegression` | 109 | `Regression/PreGameHistoryTailRegression.cs` | Сегмент "хвост серии истории". (из комментария класса) | нет | `Regression/PreGameRegression` |
| `UiPauseContinueRegression` | 108 | `Regression/UiPauseContinueRegression.cs` | Сегмент "продолжения после паузы" прогона ui. (из комментария класса) | нет | `Regression/UiRegression` |
| `PreGameSceneDemos` | 106 | `Regression/PreGameSceneDemos.cs` | Помощники показов сцены прогона pregame. (из комментария класса) | нет | `Regression/PreGameLoginRegression`, `Regression/PreGameRegression`, `Regression/PreGameSceneCheckRegression`, `Regression/PreGameSceneSetupAccuracyRegression`, `Regression/PreGameSceneSetupAnswersRegression`, `Regression/PreGameSceneSetupPointsRegression` |
| `ControlSearch` | 104 | `Regression/ControlSearch.cs` | Поиск контролов и текстов в визуальном дереве. (из комментария класса) | нет | `Regression/Drivers` |
| `MusicShortWavRegression` | 101 | `Regression/MusicShortWavRegression.cs` | Сегмент "музыка короче движения" прогона music. (из комментария класса) | нет | `Regression/MusicRegression` |
| `AdvisorCheck` | 99 | `AdvisorCheck.cs` | Проверка локальной модели для советов. (из комментария класса) | нет | `Options`, `Program` |
| `CatalogVoiceTabsRegression` | 99 | `Regression/CatalogVoiceTabsRegression.cs` | Вторая половина прогона catalog, группа "шаги 11-13". (из комментария класса) | нет | `Regression/CatalogRingCardsRegression` |
| `MusicPlaybackRegression` | 99 | `Regression/MusicPlaybackRegression.cs` | Сегмент "носитель музыки записи" прогона music. (из комментария класса) | нет | `Regression/MusicRegression` |
| `DuoPlayFinalRegression` | 97 | `Regression/DuoPlayFinalRegression.cs` | Сегмент "итог вдвоём: плашка, масштаб зон, колонки итога, полоса финала, выход к трекам" прогона duo. (из комментария класса) | нет | `Regression/DuoRegression` |
| `PreGameSceneSetupEntryRegression` | 97 | `Regression/PreGameSceneSetupEntryRegression.cs` | Сегмент "вход в полную настройку. (из комментария класса) | нет | `Regression/PreGameRegression` |
| `MusicSpeedGuardRegression` | 96 | `Regression/MusicSpeedGuardRegression.cs` | Сегмент "защита часов "Сначала" и ступени без файла" прогона music. (из комментария класса) | нет | `Regression/MusicRegression` |
| `DuoLoginEntranceRegression` | 94 | `Regression/DuoLoginEntranceRegression.cs` | Сегмент "вход вдвоём: строки мест, счёт, "Играть вдвоём"" прогона duo: строки мест и рамка сцены на входе, счёт демо-людей, кнопка "Играть вдвоём" … (из комментария класса) | нет | `Regression/DuoRegression` |
| `UiSettingsRegression` | 87 | `Regression/UiSettingsRegression.cs` | Сегмент "экран "Настройки"" прогона ui. (из комментария класса) | нет | `Regression/UiRegression` |
| `CatalogUi` | 86 | `Regression/CatalogUi.cs` | Помощники чтения каталога. (из комментария класса) | нет | `Regression/CatalogBrowseRegression`, `Regression/CatalogCameraRegression`, `Regression/CatalogRegression`, `Regression/CatalogRingCardsRegression`, `Regression/CatalogRunsRegression`, `Regression/CatalogVoiceTabsRegression` и ещё 1 |
| `TourTsvRow` | 86 | `Shots/TourTsvRow.cs` | Построение строки tour.tsv. (из комментария класса) | нет | `Shots/TourSteps` |
| `DuoPlaySoloRegression` | 82 | `Regression/DuoPlaySoloRegression.cs` | Сегмент "история временного хранилища и одиночная попытка" прогона duo. (из комментария класса) | нет | `Regression/DuoRegression` |
| `MediaPlaybackRegression` | 82 | `Regression/MediaPlaybackRegression.cs` | Сегмент "клавишное управление воспроизведением" прогона media. (из комментария класса) | нет | `Regression/MediaRegression` |
| `TourBitmapChecks` | 81 | `Shots/TourBitmapChecks.cs` | Статические проверки растров снимков игровой ступени. (из комментария класса) | нет | `Shots/TourRunner`, `Shots/TourSteps` |
| `TourSheetWriter` | 78 | `Shots/TourSheetWriter.cs` | Запись листа обзора тура. (из комментария класса) | нет | `Shots/TourRunner`, `Shots/TourSteps` |
| `DuoGestureFloorRegression` | 68 | `Regression/DuoGestureFloorRegression.cs` | Сегмент "прямые проверки помощников duo. (из комментария класса) | нет | `Regression/DuoRegression` |
| `UiPauseVoiceViewsRegression` | 66 | `Regression/UiPauseVoiceViewsRegression.cs` | Сегменты "голос числа ракурсов на паузе" и "эталонный интервал позы" прогона ui. (из комментария класса) | нет | `Regression/UiRegression` |
| `ShotBeams` | 64 | `Shots/ShotBeams.cs` | Демо-лучи снимков состояний. (из комментария класса) | нет | `Startup/WindowStartupGame` |
| `SceneSetupDriver` | 61 | `Regression/SceneSetupDriver.cs` | Водители снимков настройки сцены. (из комментария класса) | нет | `MainWindow.SceneSetup` |
| `RegressionLog` | 60 | `RegressionLog.cs` | Журнал регрессии: каждая строка с отметкой [HH:mm:ss.fff] сразу дописывается в конец файла под замком экземпляра, чтобы след прогона пережил зависа… (из комментария класса) | нет | `Regression/CaptureRegression`, `Regression/CatalogRegression`, `Regression/DuoRegression`, `Regression/MediaRegression`, `Regression/MusicRegression`, `Regression/PreGameRegression` и ещё 2 |
| `UiPreviewStopRegression` | 52 | `Regression/UiPreviewStopRegression.cs` | Сегмент "второй показ и поза остановки" прогона ui. (из комментария класса) | нет | `Regression/UiPreviewOfferRegression` |
| `CursorRawLag` | 45 | `CursorRawLag.cs` | Отставание выданного направления от сырого луча. (из комментария класса) | нет | `CursorMetrics` |
| `PreGameSceneParamsEmptyRegression` | 45 | `Regression/PreGameSceneParamsEmptyRegression.cs` | Сегмент "параметры сцены без сцены" прогона pregame. (из комментария класса) | нет | `Regression/PreGameMenuRegression` |
| `ScreenZones` | 43 | `Regression/ScreenZones.cs` | Зоны целей экрана: кнопки полосы, GestureTargetsMath.BuildStrip, прочие, Build; группы между собой не расталкиваются, как в слое жестов, зоны пол… (из комментария класса) | нет | `Regression/CatalogBrowseRegression`, `Regression/PreGameStyleGesturesRegression`, `Regression/PreGameUiChecks` |
| `CatalogStatsTable` | 41 | `Regression/CatalogStatsTable.cs` | Читатели таблицы показателей. (из комментария класса) | нет | `Regression/CatalogRingCardsRegression` |
| `VoiceFixtures` | 40 | `Regression/VoiceFixtures.cs` | Файлы фикстур голоса: звук WAV и пути по manifest.json. (из комментария класса) | нет | `Regression/Drivers` |
| `PreGameShots` | 39 | `Shots/PreGameShots.cs` | Снимки допpregame экранов. (из комментария класса) | нет | `Shots/ShotDrivers` |
| `CursorHonestPairs` | 36 | `CursorHonestPairs.cs` | Честные пары соседних кадров непрерывного наведения. (из комментария класса) | нет | `CursorMetrics` |
| `KeyInput` | 36 | `Regression/KeyInput.cs` | Подача клавиши окну по реальному пути ввода. (из комментария класса) | нет | `Regression/Drivers` |
| `UiStartRegression` | 36 | `Regression/UiStartRegression.cs` | Сегмент "старт прогона. (из комментария класса) | нет | `Regression/UiRegression` |
| `CatalogScan` | 35 | `CatalogScan.cs` | Обход игрового каталога с ленивой загрузкой эталонов, общий для обоих замеров без окна. (из комментария класса) | нет | `StillScan`, `StopPoseScan` |
| `CursorCalmSpeed` | 33 | `CursorCalmSpeed.cs` | Скорость центрированного среднего азимута выданного луча на кадре. (из комментария класса) | нет | `CursorMetrics` |
| `PreGameStylesExitRegression` | 33 | `Regression/PreGameStylesExitRegression.cs` | Сегмент "выходы с записей и стиля назад" прогона pregame. (из комментария класса) | нет | `Regression/PreGameStylesRecordsRegression` |
| `ScanLaunch` | 30 | `ScanLaunch.cs` | Прогон кадрирования по всей длине записей без окна. (из комментария класса) | нет | `Program` |
| `CursorFrameSample` (struct) | 29 | `CursorFrameSample.cs` | Кадр жестов для честных метрик курсора. (из комментария класса) | нет | `CursorCalmSpeed`, `CursorHonestPairs`, `CursorMetrics`, `CursorRawLag`, `CaptureGestureTracker`, `Regression/CaptureRegression` |
| `CaptureMath` | 28 | `Regression/CaptureMath.cs` | Расчёт ожиданий регрессии capture. (из комментария класса) | нет | `Regression/CaptureRegression` |
| `PreGameVoiceOpenCardRegression` | 28 | `Regression/PreGameVoiceOpenCardRegression.cs` | Сегмент "голос открывает карточку записи" прогона pregame. (из комментария класса) | нет | `Regression/PreGameVoiceSpeedAngleRegression` |
| `RegressionChecks` | 22 | `Regression/RegressionChecks.cs` | Журнальный стержень прогона. (из комментария класса) | нет | `Regression/CaptureRegression`, `Regression/CaptureRunRegression`, `Regression/CatalogBrowseRegression`, `Regression/CatalogCameraRegression`, `Regression/CatalogRegression`, `Regression/CatalogRingCardsRegression` и ещё 58 |
| `MediaPositionWait` | 68 | `Regression/RegressionChecks.cs` | Общее ожидание факта о позиции главного носителя для сегментов набора ui. (из комментария класса) | нет | нет |
| `MediaPositionFact` | 19 | `Regression/RegressionChecks.cs` | Итог ожидания факта о позиции главного носителя. (из комментария класса) | нет | нет |
| `PngSnapshot` | 19 | `Regression/PngSnapshot.cs` | Рендер содержимого окна в PNG-файл. (из комментария класса) | нет | `Regression/Drivers` |
| `CanonicalSourceReader` | 18 | `Shots/CanonicalSourceReader.cs` | Чтение канонического источника. (из комментария класса) | нет | `Shots/TourRunner` |
| `CaptureCursorSample` (struct) | 16 | `Regression/CaptureMath.cs` | Кадр протокола курсора. (из комментария класса) | нет | `CaptureGestureTracker`, `Regression/CaptureRegression` |
| `CursorPercentile` | 16 | `CursorPercentile.cs` | Персентиль списка с линейной интерполяцией. (из комментария класса) | нет | `CursorMetrics`, `CursorRawLag` |
| `PollWait` | 16 | `Regression/PollWait.cs` | Ожидание условия с таймаутом для регрессий и снимков. (из комментария класса) | нет | `Regression/Drivers` |

Мельче 15 строк кода (5): `DemoPose` (14), `ShotDrivers` (14), `RepoPaths` (13), `TourReport` (13), `StatsLaunch` (11).

### Слой «Переходники» (25 типов)

| Тип | Строк кода | Файл | Отвечивает за | Реализует | Кто использует |
| --- | --- | --- | --- | --- | --- |
| `GestureController` | 166 | `GestureController.cs` | владелец жестового курсора: курсор, цели, ореолы, кивок и покачивание, удержание, строки журнала о курсоре | `ITutorialGestures`, `ISettingsGestures` | `Input/GestureInput`, `MainWindow.Input` |
| `FlowCoordinator` | 151 | `Flow/FlowCoordinator.cs` | проведение команды: условие строки, автомат, действие, строка журнала перехода | нет | `LoginReturn`, `Flow/AttemptFlow`, `MainWindow`, `Startup/WindowCommandInput` |
| `GestureJournalState` | 121 | `GestureJournalState.cs` | Строки журнала о курсоре и голове. (из комментария класса) | нет | `GestureController` |
| `GestureInput` | 104 | `Input/GestureInput.cs` | перевод сигналов жестового курсора в команды | нет | `MainWindow.Input`, `Startup/WindowCommandInput` |
| `VoiceInput` | 95 | `Input/VoiceInput.cs` | перевод услышанных фраз в команды | нет | `MainWindow`, `Startup/WindowCommandInput` |
| `GesturePresses` | 102 | `GesturePresses.cs` | Нажатия тика: кивок по фронту сигнала, вторая рука и нога по фронту счётчиков, все по одному нажатию на выдвижение. С выбранным элементом любой сп… (из комментария класса) | нет | `GestureController` |
| `PointerInput` | 73 | `Input/PointerInput.cs` | перевод нажатий элементов мышью в команды | нет | `MainWindow`, `Startup/WindowCommandInput` |
| `GestureHoldState` | 62 | `GestureHoldState.cs` | Удержание курсора на цели. (из комментария класса) | нет | `GestureController` |
| `UserInput` | 56 | `Input/UserInput.cs` | единственный вход команд в игру (с маршалингом в поток интерфейса) | нет | `Flow/AttemptFlow`, `Flow/PreGameFlow`, `Input/GestureInput`, `Input/KeyboardInput`, `Input/PointerInput`, `Input/VoiceInput` и ещё 2 |
| `GestureSelection` | 34 | `GestureSelection.cs` | Выбор цели жеста и её ореол. (из комментария класса) | нет | `GestureController` |
| `CursorRayGeometry` | 33 | `CursorRayGeometry.cs` | Геометрия лучей для метрик курсора. (из комментария класса) | нет | `CursorCalmSpeed`, `CursorMetrics`, `CursorRawLag` |
| `FlowActions` | 33 | `Flow/FlowActions.cs` | реестр действий, которые называет таблица переходов | нет | `Flow/FlowCoordinator`, `MainWindow`, `MainWindow.Flow.Login`, `MainWindow.Flow.Misc`, `MainWindow.Flow.Profiles`, `MainWindow.Flow.Record` и ещё 2 |
| `FlowGuards` | 33 | `Flow/FlowGuards.cs` | реестр условий, которые называет таблица переходов | нет | `Flow/FlowCoordinator`, `MainWindow`, `MainWindow.Flow.Login`, `MainWindow.Flow.Misc`, `MainWindow.Flow.Profiles`, `MainWindow.Flow.Record` и ещё 2 |
| `PreGameStepReaders` | 31 | `Flow/PreGameStepReaders.cs` | Реестр "экран → читатель шага". (из комментария класса) | нет | `MainWindow`, `Startup/WindowCommandInput` |
| `KeyboardInput` | 26 | `Input/KeyboardInput.cs` | перевод нажатий клавиш в команды | нет | `MainWindow`, `Startup/WindowCommandInput` |
| `FlowDecl` | 23 | `Input/FlowDecl.cs` | Присоединённые свойства "какая команда объявлена на элементе". (из комментария класса) | нет | `Band`, `BottomBand`, `ContentRows`, `GestureTargetScanner`, `FinalBand`, `GameChrome.NoButton` и ещё 15 |
| `ElementLabels` | 22 | `ElementLabels.cs` | Подпись элемента для строк журнала. (из комментария класса) | нет | `GestureController`, `GestureJournalState`, `MainWindow.Input`, `Regression/PreGameRecordCardGesturesRegression`, `Startup/WindowJournal` |
| `AttemptFlow` | 21 | `Flow/AttemptFlow.cs` | Раковина событий попытки. (из комментария класса) | `IAttemptFlow` | `MainWindow.Play`, `Startup/WindowCommandInput` |
| `CursorJournalSnapshot` (struct) | 18 | `GestureJournalState.cs` | Снимок курсора окна для строк журнала. (из комментария класса) | нет | `GestureController` |
| `HeadAnswerTracker` | 16 | `HeadAnswerTracker.cs` | Смотритель головы одного места входа вдвоём. (из комментария класса) | нет | `Login/DuoLogin` |

Мельче 15 строк кода (6): `ConfirmSources` (13), `Gesture` (13), `PreGameFlow` (12), `VoiceStateResolver` (11), `GestureTarget` (10), `InputOptions` (6).

### Слой «Фичи» (127 типов)

| Тип | Строк кода | Файл | Отвечивает за | Реализует | Кто использует |
| --- | --- | --- | --- | --- | --- |
| `LoginEntryStep` | 191 | `Features/LoginEntryStep.cs` | Вход и смена режима с тиком входа. (из комментария класса) | нет | `LoginFeature` |
| `ProfilesLibrary` | 191 | `ProfilesLibrary.cs` | библиотека профилей экранов до игры: хранилище профилей, история, варианты «Что потренировать», страницы списков | нет | `PreGameChrome.Navigation`, `PreGameChrome.Profiles` |
| `SensorSessionController` | 189 | `Features/SensorSessionController.cs` | сеанс сенсора: старт, стоп, рестарт, статус строки состояния | нет | `AttemptSessionWatchdog`, `MainWindow.Capture` |
| `ProfilesFeature` | 185 | `Features/ProfilesFeature.cs` | профили: список, выбор, создание, удаление, применение мерок | `IProfilesActions` | `MainWindow.Profiles` |
| `AttemptRestart` | 179 | `Attempt/AttemptRestart.cs` | отсчёт и рестарт | нет | `AttemptParts`, `AttemptStageOps` |
| `HistoryFeature` | 177 | `Features/HistoryFeature.cs` | история попыток профиля, рекомендации и советчик | `IHistoryActions` | `NextUpAdvisor`, `MainWindow.Advisor`, `Regression/PreGameDemoHistoryRegression` |
| `SecondViewController` | 184 | `Features/SecondViewController.cs` | Второй вид эталона и число ракурсов. (из комментария класса) | нет | `CardViewController`, `ViewsFeature` |
| `SecondViewLayout` | 46 | `Features/SecondViewLayout.cs` | Размеры окна второго вида и видимость слоёв игроков второй сцены. (из комментария класса) | нет | `SecondViewController`, `MainWindow.Startup`, `Regression/DuoNoVideoRegression`, `Regression/DuoPlayStartRegression` |
| `SpeedSoundController` | 174 | `Features/SpeedSoundController.cs` | Сущность подготовленного звука скорости. (из комментария класса) | нет | `MediaFeature` |
| `LoginFeature` | 172 | `Features/LoginFeature.cs` | вход: выбор профиля, ритуал «три счёта», вход вдвоём, возврат в начало | `ILoginActions`, `ILoginRitualCount`, `IDuoAnswersActions` | `DuoAttemptRunner`, `InputWindowHost`, `LoginBlockUpdater`, `LoginRitualState`, `MainWindow.Login`, `Startup/WindowStartupGame` |
| `LoginSoloStep` | 165 | `Features/LoginSoloStep.cs` | Шаг счёта соло входа: тик счёта "три счёта", исходы события LoginOutcome без вдвоём и совпадение профиля после счёта. Показ, через ILoginView, общ… (из комментария класса) | нет | `LoginEntryStep`, `LoginFeature` |
| `SceneFloorEstimator` | 162 | `Features/SceneFloorEstimator.cs` | Расчёт пола сцены, выделен из SceneFeature. (из комментария класса) | нет | `SceneFeature` |
| `AttemptFeature` | 161 | `Features/AttemptFeature.cs` | ход одной попытки: пуск, пауза, отсчёт, ожидание начальной позы, поза остановки, итоги, показ; владелец признаков хода | `IAttemptActions`, `IAttemptCoreActions` | `MainWindow.Play` |
| `AttemptOwnerHost` | 160 | `Features/AttemptOwnerHost.cs` | держатель поверхностей владельца попытки: реализует IPlaybackOwner и IRestartOwner | `IPlaybackOwner`, `IRestartOwner` | `AttemptParts` |
| `TutorialFeature` | 157 | `Features/TutorialFeature.cs` | обучение жестам: план шагов по включателям, зачёт шагов | `ITutorialActions` | `MainWindow.Tutorial` |
| `RecordCardState` | 156 | `RecordCardState.cs` | Состояние карточки записи. (из комментария класса) | нет | `PreGameChrome.Card` |
| `ViewsFeature` | 162 | `Features/ViewsFeature.cs` | ракурсы и виды: кольцо ракурсов, второй вид, смена и восстановление после смены записи | `IViewsActions` | `MainWindow.Views`, `Regression/CatalogRingCardsRegression`, `Regression/DuoNoVideoRegression`, `Shots/TourRunner` |
| `NextUpAdvisor` | 149 | `Features/NextUpAdvisor.cs` | Раздел "Что потренировать дальше" фичи истории. (из комментария класса) | нет | `HistoryFeature` |
| `CarrierEvents` | 155 | `Features/CarrierEvents.cs` | Обработчики событий носителей. (из комментария класса) | нет | `MainWindow`, `Startup/WindowChromeSetup` |
| `SceneCheckRunner` | 142 | `Features/SceneCheckRunner.cs` | Запуск и тик быстрой проверки сцены. (из комментария класса) | нет | `SceneCheckFeature` |
| `RecordCardLoader` | 153 | `Features/RecordCardLoader.cs` | Чтение записи: загрузка эталона, камер и видео после сброса состояния прежней записи. (из комментария класса) | нет | `RecordCardFeature` |
| `AttemptOpsHost` | 140 | `Features/AttemptOpsHost.cs` | держатель поверхностей сущностей попытки | `IAttemptStopPoseHost`, `IAttemptStartGateHost`, `IAttemptLiveHost`, `IAttemptHudHost`, `IAttemptCommandsHost`, `IAttemptOpsHost` | `AttemptParts` |
| `DuoAttemptRunner` | 137 | `Features/DuoAttemptRunner.cs` | Ход попытки вдвоём: поиск игрока по стороне и по телу, второй игрок пары, старт попытки, живой тик двух игроков, демо-кадр на полу. Владелец данных… (из комментария класса) | нет | `MainWindow.Duo` |
| `LoginDuoAnswers` | 136 | `Features/LoginDuoAnswers.cs` | Ответы мест и вход сторон. (из комментария класса) | нет | `LoginEntryStep`, `LoginFeature` |
| `DuoLoginText` | 134 | `Login/DuoLoginText.cs` | Чистые вычисления входа вдвоём. (из комментария класса) | нет | `LoginDuoAnswers`, `LoginDuoStep`, `LoginEntryStep`, `LoginFeature`, `LoginSoloStep`, `Login/DuoLogin` |
| `AttemptPlayback` | 130 | `Attempt/AttemptPlayback.cs` | управление воспроизведением попытки | нет | `AttemptParts`, `AttemptStageOps` |
| `LoginDuoStep` | 130 | `Features/LoginDuoStep.cs` | Шаг счёта и панель входа вдвоём. (из комментария класса) | нет | `LoginEntryStep`, `LoginFeature` |
| `SceneSetupStartSteps` | 126 | `Features/SceneSetupStartSteps.cs` | Запуск и перезапуск шагов полной настройки. (из комментария класса) | нет | `SceneSetupFeature` |
| `SceneFeature` | 119 | `Features/SceneFeature.cs` | сцена в окне: параметры сцены, живая 3D сцена, образцы пола | `ISceneActions` | `ISensorSessionHost`, `MainWindow.Capture`, `MainWindow.Scene3d` |
| `DuoEntryOps` | 118 | `Features/DuoEntryOps.cs` | Вход вдвоём: узнавание демо-входа, "Играть вдвоём", текст плашки шапки, заполнение демо-игрока пары из профиля. Сущность вынесена из MainWindow.Duo… (из комментария класса) | нет | `MainWindow.Duo` |
| `DuoLogin` | 113 | `Login/DuoLogin.cs` | Сущность "вход вдвоём". (из комментария класса) | нет | `LoginDuoAnswers`, `LoginDuoStep`, `LoginEntryStep`, `LoginFeature` |
| `CardViewController` | 106 | `Features/CardViewController.cs` | Ракурсы карточки записи и хранилище выбора ракурсов. (из комментария класса) | нет | `ViewsFeature` |
| `SceneSetupSolver` | 111 | `Features/SceneSetupSolver.cs` | Решатель полной настройки сцены. (из комментария класса) | нет | `MainWindow.Solver` |
| `SceneSetupFeature` | 108 | `Features/SceneSetupFeature.cs` | полная настройка сцены по шагам и местам | `ISceneSetupActions`, `ISceneSetupDriverHost` | `SceneSetupSolver`, `MainWindow.Flow.Scene`, `MainWindow.SceneSetup` |
| `RecordCardFeature` | 107 | `Features/RecordCardFeature.cs` | карточка записи и каталог: загрузка записи, старт из карточки, предложение показа, выход в библиотеку | `IRecordCardActions` | `MainWindow.Card`, `MainWindow.ModeView` |
| `SettingsFeature` | 106 | `Features/SettingsFeature.cs` | настройки игры: применение настройки, включатели способов, оформление окна | `ISettingsActions` | `MainWindow.Settings`, `Startup/WindowChromeSetup`, `WindowBrushes` |
| `PreviewFlow` | 101 | `Features/PreviewFlow.cs` | Сущность показа записи. (из комментария класса) | нет | `MediaFeature` |
| `SceneSetupPointsStep` | 99 | `Features/SceneSetupPointsStep.cs` | Шаг показов точек: подсветка точки, счётчик, кольцо удержания, приём показа и строка состояния зоны; пять принятых показов, решатель места. (из комментария класса) | нет | `SceneSetupFeature`, `SceneSetupStartSteps`, `SceneSetupTickRouter` |
| `BodyCalibration` | 96 | `Attempt/BodyCalibration.cs` | Сущность "калибровка тела". (из комментария класса) | нет | `Attempt/HudTexts`, `Attempt/IAttemptBody`, `MainWindow.Play`, `UserBody` |
| `MediaFeature` | 96 | `Features/MediaFeature.cs` | носители: видео, музыка, звук скорости; режим показа записи | `IMediaActions` | `MainWindow.Media` |
| `SceneSetupRoundSteps` | 96 | `Features/SceneSetupRoundSteps.cs` | Раунды и исходы решателя полной настройки. (из комментария класса) | нет | `SceneSetupFeature` |
| `AttemptLiveRun` | 94 | `Features/AttemptLiveRun.cs` | Живой тик фичи попытки. (из комментария класса) | нет | `AttemptParts` |
| `LoginRitual` | 92 | `Login/LoginRitual.cs` | Сущность "счёт "три счёта"". (из комментария класса) | нет | `LoginEntryStep`, `LoginFeature`, `LoginSoloStep` |
| `EdgePagerDriver` | 90 | `Features/EdgePagerDriver.cs` | Листание у края: подача EdgePager на каждом тике жестов для листаемых экранов до игры и для экрана положений на паузе. Владелец экземпляра EdgePage… (из комментария класса) | нет | `MainWindow.Input` |
| `PlayEntries` | 87 | `Attempt/PlayEntries.cs` | Входы для экранов до игры и снимков. (из комментария класса) | нет | `Attempt/AttemptPlayback` |
| `RecordCardStart` | 85 | `Features/RecordCardStart.cs` | Старт попытки с карточки записи (specs/player/pregame-states.md, "Записи и показ "). (из комментария класса) | нет | `RecordCardFeature` |
| `CaptureGestureTracker` | 84 | `Features/CaptureGestureTracker.cs` | Трекер жестов протокола записи. (из комментария класса) | нет | `MainWindow.Solver` |
| `TutorialStepTicker` | 84 | `Features/TutorialStepTicker.cs` | Ход шага обучения по тикам. (из комментария класса) | нет | `TutorialFeature` |
| `StopPoseWatcher` | 82 | `Attempt/StopPoseWatcher.cs` | Сущность "поза остановки". (из комментария класса) | нет | `AttemptStopPoseOps` |
| `AttemptParts` | 80 | `Features/AttemptParts.cs` | корень композиции попытки: строит держатели поверхностей и сущности хода танца | нет | `AttemptFeature` |
| `PauseScreensOps` | 76 | `Features/PauseScreensOps.cs` | Операции экранов паузы и ракурсов. (из комментария класса) | нет | `AttemptParts` |
| `SceneCheckFeature` | 76 | `Features/SceneCheckFeature.cs` | быстрая проверка сцены тремя точками | `ISceneCheckActions` | `MainWindow.SceneCheck`, `MainWindow.Solver`, `Regression/PreGameSceneCheckRegression`, `Regression/PreGameSceneDemos`, `Regression/PreGameSceneSetupAccuracyRegression`, `Shots/ShotBeams` и ещё 1 |
| `SceneSetupShowAccept` | 73 | `SceneSetupShowAccept.cs` | Приём показа на точку полной настройки сцены. (из комментария класса) | нет | `SceneCheckFeature`, `SceneCheckRunner`, `SceneSetupFeature`, `SceneSetupFinishExit`, `SceneSetupPlaceStep`, `SceneSetupPointsStep` и ещё 5 |
| `SceneSetupPlaceStep` | 71 | `Features/SceneSetupPlaceStep.cs` | Шаг места полной настройки. (из комментария класса) | нет | `SceneSetupFeature`, `SceneSetupRoundSteps`, `SceneSetupTickRouter` |
| `AttemptStopPoseOps` | 70 | `Features/AttemptStopPoseOps.cs` | Логика позы остановки фичи попытки. (из комментария класса) | нет | `AttemptParts`, `AttemptStageOps` |
| `HudTexts` | 68 | `Attempt/HudTexts.cs` | Тексты показа попытки. (из комментария класса) | нет | `AttemptHudOps` |
| `AttemptFlowCommands` | 68 | `Features/AttemptFlowCommands.cs` | Команды автомата фичи попытки. (из комментария класса) | нет | `AttemptParts` |
| `FinalOverlay` | 68 | `Features/FinalOverlay.cs` | Итоговая вуаль: показ итогового экрана по режиму игры, карточка соло или две колонки вдвоём, прятанье оверлея и "К трекам"; тела прежних методов ф… (из комментария класса) | нет | `AttemptParts` |
| `RecordCardHostBridge` | 70 | `Features/RecordCardHostBridge.cs` | Мост к хосту чтения записи. (из комментария класса) | нет | нет |
| `GestureTargetScanner` | 66 | `Features/GestureTargetScanner.cs` | Сбор целей жестов: выбор корня паузы или итогов и обход визуального дерева. Обход дерева и геометрия чистые: тестируются без окна на фиктивном дереве. (из комментария класса) | нет | `MainWindow.Input` |
| `StartGateWatcher` | 67 | `Attempt/StartGateWatcher.cs` | Сущность "ожидание начальной позы". (из комментария класса) | нет | `AttemptStartGateOps` |
| `FinalCardTexts` | 66 | `Attempt/FinalCardTexts.cs` | Тексты итоговой карточки. (из комментария класса) | нет | `FinalOverlay` |
| `AttemptFinalizer` | 65 | `Attempt/AttemptFinalizer.cs` | Итог попытки и конец носителя. (из комментария класса) | нет | `Attempt/AttemptPlayback` |
| `AttemptStageOps` | 65 | `Features/AttemptStageOps.cs` | Входы попытки фичи хода танца. (из комментария класса) | нет | `AttemptParts` |
| `RestartMedia` | 65 | `Attempt/RestartMedia.cs` | Статическая сущность "перезапуск носителей с нуля". (из комментария класса) | нет | `Attempt/AttemptRestart` |
| `RecordCardSpeed` | 66 | `Features/RecordCardSpeed.cs` | Смена скорости карточки записи. (из комментария класса) | нет | `RecordCardFeature` |
| `AttemptHudOps` | 61 | `Features/AttemptHudOps.cs` | Надписи экрана фичи попытки. (из комментария класса) | нет | `AttemptParts` |
| `CarrierOps` | 61 | `Attempt/CarrierOps.cs` | Операции носителя "стоит или идёт". (из комментария класса) | нет | `Attempt/AttemptPlayback`, `Attempt/PlayEntries` |
| `SceneSetupTickRouter` | 61 | `Features/SceneSetupTickRouter.cs` | Тик полной настройки: по стадии ведёт шаг места, шаг показов, паузу круга и автоуход итога; на шагах диагонали и готовности делать нечего. (из комментария класса) | нет | `SceneSetupFeature` |
| `CameraCodes` | 57 | `Features/CameraCodes.cs` | Чистые помощники ракурсов. (из комментария класса) | нет | `AngleRing`, `CardViewController`, `SecondViewController`, `ViewsFeature`, `MainWindow.Flow.Record` |
| `AttemptStartGateOps` | 55 | `Features/AttemptStartGateOps.cs` | Логика ожидания начальной позы фичи попытки. (из комментария класса) | нет | `AttemptParts` |
| `PrepareCountdown` | 54 | `Attempt/PrepareCountdown.cs` | Отсчёт "Приготовиться". (из комментария класса) | нет | `Attempt/AttemptPlayback`, `Attempt/PlayEntries` |
| `GesturePosePicker` | 53 | `Features/GesturePosePicker.cs` | Выбор позы человека для жестов. (из комментария класса) | нет | `MainWindow.Input` |
| `SceneCheckFinish` | 53 | `Features/SceneCheckFinish.cs` | Итог быстрой проверки сцены. (из комментария класса) | нет | `SceneCheckFeature` |
| `SceneSetupTexts` | 53 | `SceneSetup/SceneSetupTexts.cs` | Тексты настройки сцены. (из комментария класса) | нет | `SceneSetupFeature`, `SceneSetupPlaceHint`, `SceneSetupPlaceStep`, `SceneSetupPointReport`, `SceneSetupPointsStep`, `SceneSetupStartSteps` и ещё 5 |
| `AttemptSessionWatchdog` | 51 | `Features/AttemptSessionWatchdog.cs` | Сторож сессии Nuitrack-триала. (из комментария класса) | нет | `SensorSessionController` |
| `MediaFiles` | 50 | `Features/MediaFiles.cs` | Сущность поиска файлов записи. (из комментария класса) | нет | `MediaFeature` |
| `VideoFrameStep` | 52 | `Features/VideoFrameStep.cs` | Шаг кадра видео: авто-зум и панорама видео по bbox танцора и пересчёт рамки сцены, тело прежнего StepVideoFrame фичи попытки слово в слово. Входы:… (из комментария класса) | нет | `AttemptParts` |
| `VoiceGate` | 47 | `Features/VoiceGate.cs` | маршрут голосовой команды текущего экрана к кнопке с командой | нет | `MainWindow.Input` |
| `UserBodyDisplay` | 47 | `Features/UserBodyDisplay.cs` | Сброс и показ тела человека. (из комментария класса) | нет | `AttemptLiveRun`, `AttemptParts` |
| `DanceRefCatalog` | 43 | `Features/DanceRefCatalog.cs` | Список танцев каталога для правил рекомендаций. (из комментария класса) | нет | `HistoryFeature` |
| `SettingsWindowChrome` | 43 | `Features/SettingsWindowChrome.cs` | Применение настроек к оформлению окна. (из комментария класса) | нет | `SettingsFeature` |
| `SceneParamsCalc` | 42 | `Features/SceneParamsCalc.cs` | Расчёты "Параметров сцены". (из комментария класса) | нет | `SceneCheckFeature` |
| `UserBodyStep` | 42 | `Attempt/UserBodyStep.cs` | Код одного игрока как статическая функция. (из комментария класса) | нет | `AttemptLiveRun` |
| `RecordCardTakes` | 40 | `Features/RecordCardTakes.cs` | Ряд исполнений связки карточки записи. (из комментария класса) | нет | `RecordCardFeature` |
| `SceneSetupZoneRule` | 38 | `SceneSetup/SceneSetupZoneRule.cs` | Правила зоны места настройки сцены. (из комментария класса) | нет | `SceneSetupFeature`, `SceneSetupPlaceHint`, `SceneSetupPlaceStep`, `SceneSetupPointsStep`, `Regression/SceneSetupDriver` |
| `UiModeSwitcher` | 38 | `Features/UiModeSwitcher.cs` | переключение игрового и отладочного оформления | нет | `MainWindow.Input` |
| `HistoryCatalogInfo` | 37 | `Features/HistoryCatalogInfo.cs` | Отображение каталога в тексты строки истории. (из комментария класса) | нет | `DanceRefCatalog`, `HistoryFeature` |
| `ReplayClock` | 37 | `Features/ReplayClock.cs` | Часы воспроизведения записи. (из комментария класса) | нет | `MainWindow.Capture` |
| `SessionRecorder` | 37 | `Features/SessionRecorder.cs` | запись сеанса кнопкой | нет | `MainWindow.Capture` |
| `SceneCheckSceneStore` | 35 | `Features/SceneCheckSceneStore.cs` | Запись сцены в файл этого запуска. (из комментария класса) | нет | `SceneCheckFeature` |
| `LoginReturn` | 34 | `Features/LoginReturn.cs` | Возврат в начало по программе. (из комментария класса) | нет | `MainWindow.Login` |
| `RecordCardTitles` | 34 | `Features/RecordCardTitles.cs` | Заголовок трека. (из комментария класса) | нет | `RecordCardFeature`, `RecordCardLoader` |
| `SceneSetupPoseMath` | 34 | `Features/SceneSetupPoseMath.cs` | Геометрия положения игрока для шагов места и показов настройки сцены. (из комментария класса) | нет | `SceneSetupFeature`, `SceneSetupPlaceStep`, `SceneSetupPointsStep` |
| `TutorialPlanSteps` | 34 | `TutorialPlanSteps.cs` | Чистая логика шагов и плана обучения. (из комментария класса) | нет | `PreGameChrome.Tutorial`, `TutorialCursorAnimator` |
| `GesturePlaneResolver` | 33 | `Features/GesturePlaneResolver.cs` | Плоскость жеста: экран для курсора жеста по сцене, предположению или демо-сцене. Чистая по данным: тестируется без окна. (из комментария класса) | нет | `MainWindow.Input` |
| `SceneSetupRoundState` | 33 | `Features/SceneSetupRoundState.cs` | Состояние хода полной настройки. (из комментария класса) | нет | `SceneSetupFeature`, `SceneSetupFinishExit`, `SceneSetupPlaceStep`, `SceneSetupPointsStep`, `SceneSetupRoundSteps`, `SceneSetupStartSteps` и ещё 1 |
| `Scene3dUserFeed` | 32 | `Features/Scene3dUserFeed.cs` | Живой кадр 3D-сцены: собирает людей последнего кадра сессии и отдаёт их холсту 3D-сцены с меткой топологии. (из комментария класса) | нет | `SceneSetupFeature` |
| `SceneSetupFinishExit` | 32 | `Features/SceneSetupFinishExit.cs` | Конец и выход полной настройки. (из комментария класса) | нет | `SceneSetupFeature` |
| `SceneSetupState` | 32 | `SceneSetup/SceneSetupState.cs` | нет | нет | `MainWindow`, `MainWindow.SceneSetup`, `MainWindow.Solver`, `Regression/PreGameMenuRegression`, `Regression/PreGameSceneDemos`, `Regression/PreGameSceneSetupAccuracyRegression` и ещё 2 |
| `DuoLoginTick` (struct) | 31 | `Login/DuoLogin.cs` | Результат одного тика входа вдвоём. (из комментария класса) | нет | нет |
| `TutorialStepPlan` | 31 | `Features/TutorialStepPlan.cs` | Плановые выборы шага обучения. (из комментария класса) | нет | `TutorialFeature` |
| `CarrierState` | 30 | `Features/CarrierState.cs` | данные носителей (носители и их признаки) | нет | `Attempt/AttemptFinalizer`, `Attempt/AttemptFlags`, `Attempt/AttemptPlayback`, `Attempt/AttemptRestart`, `Attempt/CarrierOps`, `AttemptFeature` и ещё 7 |
| `SceneRitualCalibration` | 30 | `Features/SceneRitualCalibration.cs` | Расчёт калибровки сцены из стойки ритуала и плоскости пола кадра. (из комментария класса) | нет | `SceneCheckFeature` |
| `TutorialUserFrameSource` | 28 | `Features/TutorialUserFrameSource.cs` | Силуэт человека в сцене обучения. (из комментария класса) | нет | `TutorialFeature` |
| `WindowLoginState` | 27 | `Features/WindowLoginState.cs` | нет | нет | `MainWindow`, `MainWindow.Duo`, `MainWindow.Login`, `Regression/DuoPlayerLossRegression`, `Regression/DuoPlayStartRegression` |
| `LoginRitualStep` (struct) | 26 | `Login/LoginRitual.cs` | Результат одного тика счёта. (из комментария класса) | нет | нет |
| `SceneCheckAimError` | 26 | `Features/SceneCheckAimError.cs` | Ошибка точки быстрой проверки. (из комментария класса) | нет | `SceneCheckFinish`, `SceneCheckRunner` |
| `AttemptFlags` | 24 | `Attempt/AttemptFlags.cs` | читальщик признаков хода из шага автомата и данных носителя | нет | `Attempt/AttemptFinalizer`, `Attempt/AttemptPlayback`, `Attempt/AttemptRestart`, `Attempt/PlayEntries`, `AttemptHudOps`, `AttemptLiveRun` и ещё 2 |
| `RecordCardTitleLookup` | 24 | `Features/RecordCardTitleLookup.cs` | Запись для заголовка трека. (из комментария класса) | нет | `RecordCardFeature` |
| `PlayerKnownBuilds` | 23 | `PlayerKnownBuilds.cs` | Чистая сборка списка сложений. (из комментария класса) | нет | `MainWindow.Capture` |
| `SceneSetupPointReport` | 22 | `Features/SceneSetupPointReport.cs` | Отчёт по принятой точке показов. (из комментария класса) | нет | `SceneSetupPointsStep` |
| `TutorialActivationRule` | 19 | `Features/TutorialActivationRule.cs` | Засчёт шагов "да" новых способов. (из комментария класса) | нет | `TutorialFeature` |
| `WindowRitualState` | 17 | `Features/WindowRitualState.cs` | нет | нет | `MainWindow`, `Regression/PreGameRitualProfilesRegression`, `Startup/StartupLoginShots` |
| `StopPoseTick` (struct) | 16 | `Attempt/StopPoseWatcher.cs` | Результат одного тика наблюдателя. (из комментария класса) | нет | нет |
| `CalibrationResult` (struct) | 15 | `Attempt/BodyCalibration.cs` | Результат сбора калибровки. (из комментария класса) | нет | `Attempt/UserBodyStep`, `AttemptLiveRun`, `UserBodyDisplay` |

Мельче 15 строк кода (12): `SceneSetupDiagonal` (14), `SceneCheckState` (12), `SceneSetupPointSelection` (12), `StartGateTick` (12), `PlayerRun` (11), `RestartState` (10), `SceneSetupPlaceHint` (10), `SceneSetupStage` (10), `PlayState` (9), `LoginRitualOutcome` (8), `DuoDemoMatchKind` (6), `SceneSetupPlace` (6).

### Слой «Устройства» (33 типов)

| Тип | Строк кода | Файл | Отвечивает за | Реализует | Кто использует |
| --- | --- | --- | --- | --- | --- |
| `SessionJournal` | 191 | `SessionJournal.cs` | запись журнала сеанса: строки, наблюдатели | нет | `Attempt/AttemptFinalizer`, `Attempt/AttemptPlayback`, `Attempt/AttemptRestart`, `CarrierWindowHost`, `AttemptFeature`, `AttemptFlowCommands` и ещё 38 |
| `AdvisorClient` | 179 | `AdvisorClient.cs` | Локальная модель для совета по тренировкам. (из комментария класса) | нет | `AdvisorCheck`, `IHistoryHost`, `MainWindow.Advisor`, `MainWindow`, `Startup/WindowCommandInput` |
| `AdvisorServer` | 179 | `AdvisorServer.cs` | Запуск и остановка llama-server.exe. (из комментария класса) | нет | `AdvisorClient` |
| `VoiceController` | 159 | `VoiceController.cs` | расознавание голосовых фраз (устройство) | нет | `SettingsFeature`, `VoiceGate`, `Input/VoiceInput`, `InputWindowHost`, `MainWindow.Input`, `MainWindow.Settings` и ещё 2 |
| `JournalLine` | 155 | `JournalLine.cs` | Одна строка журнала, прочитанная назад. (из комментария класса) | нет | `JournalPrinter`, `Regression/DuoRegression`, `Regression/PreGameNewcomerJournalRegression`, `Regression/PreGameRecordCardGesturesRegression`, `Regression/PreGameRegression`, `Regression/PreGameSceneSetupAccuracyRegression` и ещё 1 |
| `PlayerSession` | 142 | `PlayerSession.cs` | кадры сенсора: скелеты, углы лица игрока | нет | `Attempt/IAttemptHost`, `AttemptHudOps`, `AttemptLiveRun`, `AttemptOpsHost`, `AttemptStartGateOps`, `DuoAttemptRunner` и ещё 25 |
| `JournalFile` | 96 | `JournalFile.cs` | Файловая часть журнала. (из комментария класса) | нет | `SessionJournal` |
| `AdvisorHttp` | 95 | `AdvisorHttp.cs` | Транспорт к llama-server. (из комментария класса) | нет | `AdvisorClient`, `AdvisorServer` |
| `RecordEntry` | 94 | `RecordEntry.cs` | Запись каталога: строка набора плюс эталон с показателями. (из комментария класса) | нет | `CatalogScan`, `CardViewController`, `DanceRefCatalog`, `HistoryCatalogInfo`, `HistoryFeature`, `IHistoryHost` и ещё 32 |
| `RunData` | 79 | `RunData.cs` | Разбор данных прогона, общий для окна и тура. (из комментария класса) | нет | `FrameScan`, `MainWindow.Startup`, `Program`, `ScanLaunch` |
| `TrackClock` | 79 | `TrackClock.cs` | Часы трека окна: мастер-часы носителя, защита часов после "Сначала", строки таймлайна рестарта и реальное время между тиками сцены. Состояние окна … (из комментария класса) | нет | `MainWindow.Startup` |
| `FaceAngleReader` | 77 | `FaceAngleReader.cs` | Чтение углов лица из сцены кадра сенсора. (из комментария класса) | нет | `PlayerSession` |
| `RecordCatalog` | 62 | `RecordCatalog.cs` | Каталог записей по файлу набора. (из комментария класса) | нет | `CatalogScan`, `RecordCardTitleLookup`, `RecordCardTitles`, `HistoryTexts`, `RecordEntry`, `Regression/UiPreviewOfferRegression` и ещё 5 |
| `AdvisorProcessUtil` | 60 | `AdvisorProcessUtil.cs` | Служебные операции над процессом llama-server, безопасные для мёртвых и не запущенных процессов. (из комментария класса) | нет | `AdvisorClient`, `AdvisorServer` |
| `RecordSetReader` | 50 | `RecordSetReader.cs` | Читает файл набора и возвращает записи в порядке файла, без сортировки. (из комментария класса) | нет | `RecordCatalog` |
| `JournalJson` | 48 | `JournalJson.cs` | Экранирование строки JSON. (из комментария класса) | нет | `JournalFile` |
| `AdvisorStatusChannel` | 46 | `AdvisorStatusChannel.cs` | Статус локальной модели и событие его смены. (из комментария класса) | нет | `AdvisorClient` |
| `CapturePeople` | 46 | `CapturePeople.cs` | Люди кадра сенсора и ближайший пользователь. (из комментария класса) | нет | `MainWindow.Capture` |
| `JournalPrinter` | 46 | `JournalPrinter.cs` | Читаемый текст журнала. (из комментария класса) | нет | `SessionJournal` |
| `RecordTrackLoader` | 45 | `RecordTrackLoader.cs` | Подгружает эталоны data/derived/trial/&lt;Seq&gt;.canonical.json и считает показатели. (из комментария класса) | нет | `RecordCatalog` |
| `TutorialSpeaker` | 44 | `TutorialSpeaker.cs` | Голос наставника обучения. (из комментария класса) | нет | `TutorialFeature`, `TutorialStepTicker` |
| `DemoHistory` | 42 | `DemoHistory.cs` | Демонстрационная история попыток. (из комментария класса) | нет | `HistoryFeature`, `MediaHost` |
| `ValueWatchers` | 42 | `ValueWatchers.cs` | Наблюдатели значений: значения вычисляются при Observe по порядку регистрации; изменение, строка state с причиной ввода/пометки или reasonWithoutI… (из комментария класса) | нет | `SessionJournal` |
| `RecordOrder` | 41 | `RecordOrder.cs` | Порядок каталога записей. (из комментария класса) | нет | `RecordCatalog` |
| `AdvisorUnloadTimer` | 36 | `AdvisorUnloadTimer.cs` | Одноразовый таймер выгрузки модели. (из комментария класса) | нет | `AdvisorClient` |
| `SessionCleanup` | 34 | `SessionCleanup.cs` | Чистка хранения сеансов. (из комментария класса) | нет | `SessionJournal` |
| `VoiceDeviceProbe` | 25 | `VoiceDeviceProbe.cs` | Поиск микрофонного массива сенсора и проверка модели Vosk. (из комментария класса) | нет | `VoiceController` |
| `JournalPrint` | 24 | `JournalPrint.cs` | нет | нет | `Options`, `Program` |
| `DemoProfiles` | 21 | `DemoProfiles.cs` | Демонстрационное хранилище профилей. (из комментария класса) | нет | `LoginFeature`, `Regression/CaptureRegression`, `Regression/DuoRegression`, `Regression/PreGameRegression`, `Regression/PreGameRitualProfilesRegression`, `Startup/StartupProfiles` |
| `StopwatchLike` | 21 | `StopwatchLike.cs` | Мини-часы на случай, когда видео не нашлось. (из комментария класса) | нет | `Attempt/RestartState`, `CarrierWindowHost`, `CarrierState`, `ICarrierEventsHost`, `MainWindow.Play`, `MainWindow.Startup` и ещё 1 |

Мельче 15 строк кода (3): `AdvisorAnswer` (12), `AdvisorStatus` (7), `MediaQuirks` (6).

### Слой «Общие определения» (18 типов)

| Тип | Строк кода | Файл | Отвечивает за | Реализует | Кто использует |
| --- | --- | --- | --- | --- | --- |
| `Options` | 87 | `Options.cs` | параметры запуска и общего состояния сеанса (читают все слои) | нет | `Attempt/IAttemptHost`, `AttemptHudOps`, `AttemptLiveRun`, `AttemptOpsHost`, `AttemptOwnerHost`, `IHistoryHost` и ещё 30 |
| `OptionsParser` | 81 | `OptionsParser.cs` | Разбор ключей запуска в Options. (из комментария класса) | нет | `Options`, `OptionsHeadless`, `OptionsRegress`, `OptionsTour` |
| `ShotStates` | 43 | `ShotStates.cs` | Единый перечень состояний снимков. (из комментария класса) | нет | `Options`, `OptionsParser` |
| `OptionsReplay` | 39 | `OptionsReplay.cs` | Ключи --replay / --replay-speed / --replay-loop. (из комментария класса) | нет | `OptionsParser` |
| `OptionsHeadless` | 35 | `OptionsHeadless.cs` | Ключи прогона без окна вместо GUI. (из комментария класса) | нет | `OptionsParser` |
| `OptionsTour` | 34 | `OptionsTour.cs` | Ключи тура: ApplyFlags включает тур вместо --shot, ApplyLists разбирает моменты в секундах и множители "Кадр". (из комментария класса) | нет | `OptionsParser` |
| `OptionsJournal` | 24 | `OptionsJournal.cs` | Ключи --journal / --no-journal / --journal-print. (из комментария класса) | нет | `OptionsParser` |
| `OptionsRegress` | 18 | `OptionsRegress.cs` | Ключ --regress: Apply возвращает false и заполняет Options.ParseError при ошибке, консоль и код возврата 2 до открытия окна. (из комментария класса) | нет | `OptionsParser` |
| `PreGameTargetTables` | 17 | `PreGameTargetTables.cs` | Статические таблицы целей экранов до трека. (из комментария класса) | нет | `PreGameChrome.Card`, `PreGameChrome.Profiles`, `PreGameChrome.SceneParams`, `PreGameChrome.SceneSetup`, `PreGameChrome.Tutorial`, `ProfileScreens` |

Мельче 15 строк кода (9): `PlayArea` (13), `SceneSetupStep` (10), `SpeedStepTable` (10), `SettingsMethod` (9), `VoiceStatus` (8), `DuoSlotButtons` (7), `AppMode` (5), `UiMode` (5), `TrackerKeys` (4).

### Слой «Ядро: автомат» (12 типов)

| Тип | Строк кода | Файл | Отвечивает за | Реализует | Кто использует |
| --- | --- | --- | --- | --- | --- |
| `PlayerFlow` | 1217 | `Core/Flow/PlayerFlow.cs` и ещё 12 | таблица переходов уровня экранов (данные, единый источник) | нет | `GameChrome.NoButton`, `PreGameChrome.Header`, `Regression/PreGameAssumedSceneCheckRegression`, `Regression/PreGameRitualProfilesRegression`, `Regression/PreGameSceneCheckRegression`, `Startup/WindowCommandInput` |
| `Targets` | 305 | `Core/Flow/Targets.cs` и ещё 5 | Единый источник имён целей нажатия ступени Play. (из комментария класса) | нет | `BottomBand`, `CameraRowsBuilder`, `DuoLoginStateView`, `LoginDuoAnswers`, `HeaderView`, `HistoryScreen` и ещё 49 |
| `PreGameSteps` | 142 | `Core/Flow/PlayerFlow.PreGameSteps.cs` и ещё 6 | Часть PreGameSteps: признак объявленных строк шагов. Каждый вызов AddStepRow запоминает экран объявленной строки шагов; строки-копии, которые строи… (из комментария класса) | нет | `Flow/PreGameStepReaders`, `MainWindow.Flow.Record`, `Core/PlayerFlow.PreGame.Login`, `Core/PlayerFlow.PreGame.Misc`, `Core/PlayerFlow.PreGame.Profiles`, `Core/PlayerFlow.PreGame.Record` и ещё 2 |
| `PlaySteps` | 96 | `Core/Flow/PlaySteps.cs` | Имена шагов ступени Play. (из комментария класса) | нет | `Attempt/AttemptFlags`, `AttemptFlowCommands`, `AttemptStageOps`, `GameChrome.NoButton`, `MainWindow.Input`, `Regression/DuoNoVideoRegression` и ещё 14 |
| `PreGameGuards` | 87 | `Core/Flow/PreGameGuards.cs` и ещё 5 | Единый источник имён условий строк экранов до игры. (из комментария класса) | нет | `MainWindow.Flow.Login`, `MainWindow.Flow.Misc`, `MainWindow.Flow.Profiles`, `MainWindow.Flow.Record`, `MainWindow.Flow.Scene`, `Core/PlayerFlow.PreGame.Login` и ещё 5 |
| `FlowMachine` | 61 | `Core/Flow/FlowMachine.cs` | чистый автомат: применение таблицы переходов к состоянию | нет | `Flow/AttemptFlow`, `Flow/FlowCoordinator`, `MainWindow`, `Startup/WindowCommandInput` |
| `PreGameScreen` (enum) | 27 | `Core/Flow/Screens.cs` | Экраны до трека: вход, главное меню, стиль, записи стиля, карточка записи, профиль, обучение; заглушки экранов сцены из главного меню. (из комментария класса) | нет | `BackButtonLabels`, `BackRoutes`, `BandFrame`, `BandFrameGeometry`, `BandFrameScreens`, `CarrierWindowHost` и ещё 132 |
| `CommandKind` (enum) | 24 | `Core/Flow/FlowModel.cs` | Вид команды игрока: "да", "нет", "назад", нажатие цели, старт, продолжить, сначала, к трекам, повтор, листание; события попытки, источник только P… (из комментария класса) | нет | `Attempt/IAttemptFlow`, `Band`, `BandItem`, `BottomBand`, `CameraRowsBuilder`, `ContentRows` и ещё 72 |
| `PlayGuards` | 15 | `Core/Flow/PlayGuards.cs` | Единый источник имён условий строк ступени Play (изменение specs/player/architecture-change.md, "Contract ", этап B, задача B2). (из комментария класса) | нет | `Startup/WindowFlowActions`, `Core/PlayerFlow.Play`, `Core/PlayerFlow.PlayPause`, `Core/PlayerFlow.PlayStart`, `Core/PlayerFlow.PreGame.Record` |

Мельче 15 строк кода (3): `RitualOutcomes` (9), `FlowSource` (8), `Stage` (5).

Вложенных типов (объявлены внутри других типов): 18. Главные: `PlayerFlow.LoginVariants` (23), `MainWindow.ClockForward` (18), `StillScan.Row` (16).

## 8. Ядро и общие библиотеки

Ядро `src/DanceLab.Core` (179 файлов) не ссылается ни на окно, ни на WPF, ни на сенсор. Папки ядра:

| Папка | Что делает | Главные типы |
| --- | --- | --- |
| `Flow` | таблица переходов и её применение к состоянию | `PlayerFlow`, `FlowMachine`, `PlaySteps`, `PlayGuards`, `Targets` |
| `Gestures` | чтение жестов и курсора | `GestureTracker`, `CalmRayTracker`, `HeadAngleGestures`, `FootConfirmTracker`, `SideArmTracker`, `GestureLeader`, `GestureTargetsMath` |
| `Profiles` | профили, мерки, ритуал, рекомендации, тексты советов | `RitualPhaseEngine`, `RitualLeader`, `UserProfile`, `ProfileStore`, `RecommendationRules`, `AttemptStatistics`, `AttemptHistory` |
| `Canonical` | каноническая поза и оценка | `CanonicalFrame`, `CanonicalTrack`, `Canonicalizer`, `ScoringParams`, `AttemptScorer`, `StopPoseTracker` |
| `Play` | раскладка людей кадра по двум местам и выбор игрока | `PlayerSlots`, `PlayerPicker`, `DuoLoginAnswers`, `BuildMatcher`, `EntranceSelector` |
| `Scene` | геометрия сцены и решатель экрана | `SceneSettings`, `SceneStore`, `ScreenPlane`, `ScreenNewtonSolver` |
| `Reconstruction` | достройка суставов | `PoseReconstructor`, `LimbRebuilder`, `ElbowSolver` |
| `Settings` | файл настройки | `TuningSettings`, `TuningStore` |

Другие сборки:

- `DanceLab.Voice` (`src/DanceLab.Voice`): слушатель микрофона `VoiceListener`, распознаватель на модели Vosk (`VoskResultParser`, `CaptureResampler`), словарь фраз `VoicePhraseTable` (57 команд, 43 варианта произношения; модель в `data/models/vosk-model-ru-0.42`).
- `DanceLab.View` (`src/DanceLab.View`): ведение кадра за танцором (`CamTrack`, `FramingPlan`, `FrameFollower`, `SceneFollower`, `TrackMoment`) и общая реконструкция `MultiUserReconstructor`; кости скелета `Topology`.
- `DanceLab.Capture` (`src/DanceLab.Capture`): кадры сенсора, запись скелета (`SkeletonRecordWriter`, `SkeletonRecordParser`), воспроизведение (`ReplayPoseSource`), сеанс захвата `CaptureSession`. Две реализации источника кадров: `DanceLab.Capture.Kinect` (`KinectPoseSource`, `KinectFaceTracker`) и `DanceLab.Capture.Nuitrack` (`NuitrackPoseSource`, `NuitrackRuntime`).

Ниже таблицы: размеры папок ядра, главные типы ядра с описанием, остальные сборки, инструменты и проекты тестов.

Ядро `src/DanceLab.Core` (без WPF, не ссылается ни на что в проекте): 179 файлов, 12291 строк кода.

| Папка ядра | Файлов | Строк кода | Главные типы (строк кода) |
| --- | --- | --- | --- |
| `(корень)` | 1 | 1 | нет |
| `Canonical` | 26 | 1712 | `CanonicalTrackJson` (134), `TrackStatsCompute` (125), `SpeedTrack` (99), `CanonicalFrameSampler` (94), `StopPoseState` (93), `StopPoseTracker` (92), `StopPoseCondition` (90), `TorsoAxes` (90) |
| `Flow` | 37 | 2220 | `PlayerFlow` (172), `PlayerFlow` (150), `PlayerFlow` (142), `PlayerFlow` (117), `PlayerFlow` (108), `PlaySteps` (96), `PlayerFlow` (90), `PlayerFlow` (90) |
| `Gestures` | 31 | 2492 | `HeadAngleGestures` (183), `CalmRayTracker` (175), `GestureTracker` (169), `FootConfirmTracker` (164), `GestureLeader` (156), `SideArmTracker` (115), `GestureTargetsMath` (114), `HeadPointGestures` (114) |
| `Play` | 13 | 979 | `PlayerSlots` (149), `BuildMatcher` (120), `DuoLoginAnswers` (110), `EntranceSelector` (98), `SlotKeeper` (71), `PlayerPicker` (69), `NewcomerWatcher` (66), `FrameOps` (36) |
| `Profiles` | 41 | 3027 | `RitualPhaseEngine` (194), `RecommendationRules` (186), `ProfileStoreReader` (180), `AnswerTextRules` (158), `UserPromptBuilder` (131), `UserProfile` (127), `RitualLeader` (117), `AttemptStatistics` (115) |
| `Reconstruction` | 8 | 576 | `PoseReconstructor` (105), `LimbRebuilder` (104), `JointGate` (61), `LimbState` (60), `ElbowSolver` (44), `ReconstructedPose` (33), `Conversion` (32), `LimbNames` (25) |
| `Scene` | 20 | 1141 | `ScreenNewtonSolver` (161), `SceneFileReader` (111), `SceneJson` (102), `ScreenNewtonDerivatives` (95), `SceneSettings` (91), `SceneFileWriter` (89), `ScreenSolveAcceptance` (87), `ScreenPlane` (59) |
| `Settings` | 2 | 196 | `TuningStore` (123), `TuningSettings` (50) |

Главные типы ядра с описанием (от 20 строк кода, по убыванию).

| Тип | Папка | Строк кода | Отвечает за (первое предложение комментария класса) |
| --- | --- | --- | --- |
| `RitualPhaseEngine` | Profiles | 194 | Фазы ритуала и переходы по кадрам. |
| `RecommendationRules` | Profiles | 186 | Правила рекомендаций раздела "Что потренировать дальше". |
| `HeadAngleGestures` | Gestures | 183 | Кивок и покачивание по углам лица. |
| `ProfileStoreReader` | Profiles | 180 | Чтение и разбор profiles.json. |
| `CalmRayTracker` | Gestures | 175 | Спокойный луч указания. |
| `PlayerFlow` | Flow | 172 | Часть таблицы: строки семейства Login: строка экрана входа, строки шагов входа без вдвоём, карточка записи. |
| `GestureTracker` | Gestures | 169 | Отслеживатель жестов: наведение руки на экран, кивок и покачивание головы, по углам из позы, когда они есть, иначе по сдвигу точки относительно ск… |
| `FootConfirmTracker` | Gestures | 164 | Подтверждение ногой: по позе игрока кадр за кадром распознаёт жест "выдвинул ногу вперёд и держит". Правая нога, "да", левая, "нет". Класс чистый… |
| `ScreenNewtonSolver` | Scene | 161 | Метод решения экрана: демпфированный Ньютон с аналитическими производными и решение линейной системы 5 на 5. |
| `AnswerTextRules` | Profiles | 158 | Текстовые правила проверки ответа модели. |
| `GestureLeader` | Gestures | 156 | Призрак-наставник обучения жестам. |
| `PlayerFlow` | Flow | 150 | Часть таблицы: строки Press семейства Profiles в виде "экран → ". |
| `PlayerSlots` | Play | 149 | Раскладка тел кадра по двум местам, левому и правому. |
| `PlayerFlow` | Flow | 142 | Часть таблицы: помощники строк шагов ступени Play и сборка PlayRows. |
| `CanonicalTrackJson` | Canonical | 134 | Чтение и разбор canonical.json formatVersion 2. |
| `UserPromptBuilder` | Profiles | 131 | Пользовательский образец по шаблону раздела 5. |
| `UserProfile` | Profiles | 127 | Профиль танцора: имя, цвет и история мерок. Неизменяемый: правки возвращают копию с заменённым полем. |
| `TrackStatsCompute` | Canonical | 125 | Вспомогательные расчёты показателей по кадрам трека. |
| `TuningStore` | Settings | 123 | Хранилище настройки игры tuning.json, &lt;корень&gt;/data/settings/tuning.json, по образцу AppearanceStore. |
| `BuildMatcher` | Play | 120 | Совпадение сложения: окна валидных мерок людей за последние BuildCompareSec против известных сложений, заданных игрой. Совпадение, медиана валидны… |
| `PlayerFlow` | Flow | 117 | Таблица переходов игры и списки действий, условий и состояний, единый источник. |
| `RitualLeader` | Profiles | 117 | Призрак-руководитель ритуала "Три счёта". |
| `SideArmTracker` | Gestures | 115 | Подтверждение второй рукой в сторону. |
| `AttemptStatistics` | Profiles | 115 | Показатели истории по попыткам. |
| `GestureTargetsMath` | Gestures | 114 | Размеры и раскладка зон целей жеста. |
| `HeadPointGestures` | Gestures | 114 | Кивок и покачивание по сдвигу точки головы относительно скользящей базы. |
| `SceneFileReader` | Scene | 111 | Чтение scene.json. Load при любой неудаче даёт Empty. Файл версии 1 читается без экрана и ошибки проверки. |
| `DuoLoginAnswers` | Play | 110 | Правило ответов входа вдвоём, чистая функция без WPF и сенсора. |
| `PlayerFlow` | Flow | 108 | Часть таблицы: строки Press семейства Scene в виде "экран или шаг → ": Menu 3 клетки, SceneCheck 1, строки шагов быстрой проверки 11 вариантов на ш… |
| `PoseReconstructor` | Reconstruction | 105 | Достройка потерянных и ненадёжных суставов рук и ног. |
| `AppearanceStore` | Profiles | 104 | Хранилище настройки вида appearance.json, &lt;корень&gt;/data/settings/appearance.json, по образцу SceneStore. |
| `LimbRebuilder` | Reconstruction | 104 | нет |
| `SceneJson` | Scene | 102 | Узкие доступники к элементам JsonElement при разборе scene.json. |
| `SpeedTrack` | Canonical | 99 | Окно последних SmoothFrames кадров одного источника, игрока или эталона. |
| `EntranceSelector` | Play | 98 | Выбор на входе, когда сложения не заданы. |
| `PlaySteps` | Flow | 96 | Имена шагов ступени Play. |
| `EdgePager` | Gestures | 96 | Листание у края экрана. |
| `BodyMeasures` | Profiles | 96 | Мерки тела одного замера. |
| `ScreenNewtonDerivatives` | Scene | 95 | Аналитические производные решателя экрана. |
| `CanonicalFrameSampler` | Canonical | 94 | Линейная интерполяция кадров эталона на произвольный момент. |
| `StopPoseState` (enum) | Canonical | 93 | Состояние позы остановки. |
| `StopPoseTracker` | Canonical | 92 | Распознаватель позы остановки. |
| `SceneSettings` | Scene | 91 | Сцена комнаты: телевизор, пол, направление и точка игрока, результат последней проверки. Неизменяемый: With-методы возвращают копию. |
| `StopPoseCondition` | Canonical | 90 | Условие позы и неподвижность на одном кадре. |
| `TorsoAxes` (struct) | Canonical | 90 | Каноническая система торса. |
| `PlayerFlow` | Flow | 90 | Часть таблицы: сборка строк Press до игры по семействам и помощники слияния. |
| `PlayerFlow` | Flow | 90 | Часть таблицы: разлив строк экранов в шаги. |
| `DemoPointing` | Gestures | 89 | Показ рукой у демо-человека. |
| `AttemptHistoryLineParser` | Profiles | 89 | Разбор одной строки файла истории в попытку. |
| `SceneFileWriter` | Scene | 89 | Запись scene.json: каталог создаётся, JSON во временный файл path + ".tmp", затем замена целевого, File.Replace, а если целевого нет, File.Move. Н… |
| `ScreenSolveAcceptance` | Scene | 87 | Приёмка решения экрана. |
| `GestureZoneSeparation` | Gestures | 86 | Раздвижение пар зон до зазора. |
| `CanonicalFrame` | Canonical | 85 | Каноническая поза на момент времени. |
| `AttemptScorer` | Canonical | 83 | Помоментная оценка пользователя против эталонной дорожки. |
| `StopPoseSearch` | Canonical | 83 | Где поза остановки встречается в эталоне. |
| `AttemptHistoryStore` | Profiles | 83 | Хранилище файла истории попыток. |
| `ProfileMatcher` | Profiles | 83 | Узнавание танцора по меркам. |
| `ProfileStoreWriter` | Profiles | 77 | Запись profiles.json: Save пишет во временный файл и заменяет целевой. |
| `PoseMeasures` | Profiles | 76 | Мерки из достроенной позы. |
| `StripMath` | Gestures | 71 | Слоты полосы кнопок и ряда карточек. |
| `SlotKeeper` | Play | 71 | Удержание и потеря игрока при заданных сложениях. |
| `RecommendationSelection` | Profiles | 71 | Отбор и поиск вариантов рекомендаций. |
| `PlayerFlow` | Flow | 84 | Часть таблицы: строки экранов до игры. |
| `Targets` | Flow | 77 | Части класса Targets: семейство Record, имена целей кнопок до игры. |
| `PointingHandTracker` | Gestures | 70 | Выбор указывающей руки. |
| `PlayerPicker` | Play | 69 | Выбор игрока, единственный владелец решения, кто игрок, кто второй, потеряны ли они и не стоит ли в центре новичок. |
| `TorsoMeasures` | Canonical | 68 | Производные величины канонического кадра. |
| `PlayerFlow` | Flow | 81 | Часть таблицы: строки Press семейства Record и строки шагов "Ракурса". |
| `GestureDemo` | Gestures | 68 | Синтетический человек без сенсора. |
| `RitualMeasureSamples` | Profiles | 68 | Образцы мерок и углов ритуала с медианами и терминальными мерками. |

Остальные сборки решения.

| Сборка или инструмент | Папка | Файлов | Строк кода | Главные типы (строк кода) |
| --- | --- | --- | --- | --- |
| `DanceLab.View` | `src/DanceLab.View` | 15 | 1044 | `CamTrack` (165), `FramingPlan` (154), `FrameFollower` (145), `SceneFollower` (85), `TrackMoment` (80), `MultiUserReconstructor` (58) |
| `DanceLab.Voice` | `src/DanceLab.Voice` | 5 | 513 | `VoiceListener` (175), `VoicePhraseTable` (105), `CaptureResampler` (97), `VoskResultParser` (43), `VoiceAction` (25), `VoiceCommand` (18) |
| `DanceLab.Capture` | `src/DanceLab.Capture` | 16 | 1368 | `ReplayPoseSource` (157), `SkeletonRecordWriter` (153), `CaptureSession` (142), `SkeletonRecordParser` (117), `StreamStats` (97), `ImageRunRecorder` (76) |
| `DanceLab.Capture.Kinect` | `src/DanceLab.Capture.Kinect` | 4 | 424 | `KinectPoseSource` (169), `KinectFaceTracker` (103), `KinectImageReaders` (96), `KinectFrameMapping` (32) |
| `DanceLab.Capture.Nuitrack` | `src/DanceLab.Capture.Nuitrack` | 6 | 384 | `NuitrackPoseSource` (175), `NuitrackRuntime` (101), `NuitrackFrames` (29), `NuitrackConfigOverrides` (25), `NuitrackPump` (23) |
| `sensor_view` | `tools/sensor_view` | 15 | 1620 | отдельный инструмент |
| `voice_probe` | `tools/voice_probe` | 8 | 616 | отдельный инструмент |
| `capture_report` | `tools/capture_report` | 27 | 1740 | отдельный инструмент |

| Проект тестов | Папка | Файлов | Строк кода |
| --- | --- | --- | --- |
| `DanceLab.Core.Tests` | `tests/DanceLab.Core.Tests` | 256 | 21250 |
| `DanceLab.Capture.Tests` | `tests/DanceLab.Capture.Tests` | 21 | 1704 |
| `DanceLab.View.Tests` | `tests/DanceLab.View.Tests` | 653 | 56014 |
| `DanceLab.Voice.Tests` | `tests/DanceLab.Voice.Tests` | 6 | 557 |

## 9. Константы, перечисления и словари: что где лежит

Правило спеки: каждое знание живёт один раз. Ниже главные хранилища по группам: где лежит, что в нём, какие числа.

### Тексты и таблицы правил (в коде)

| Что | Где | Что внутри |
| --- | --- | --- |
| Таблица переходов | `src/DanceLab.Core/Flow/PlayerFlow.*.cs` (13 файлов) | строки «состояние и команда → условие, переход, действие» |
| Имена целей, шагов, условий, действий | `src/DanceLab.Core/Flow/Targets*.cs`, `PlaySteps.cs`, `PreGameSteps*.cs`, `PlayGuards.cs`, `PreGameGuards*.cs`, `RitualOutcomes.cs` | именованные строки, на которые ссылаются строки таблицы и регистрации фич |
| Словарь голосовых команд | `src/DanceLab.Voice/VoicePhraseTable.cs:168-242` | 57 команд (фраза, действие, код стиля, номер) и 43 варианта произношения; видов действия `VoiceAction` 22 |
| Список экранов, ступеней, видов команды | `src/DanceLab.Core/Flow/Screens.cs` (`Stage`, `PreGameScreen`), `FlowModel.cs` (`CommandKind`, `FlowSource`) | перечисления |
| Названия стилей | `tools/player/GenreLabels.cs` | порядок 19 стилей и русские названия |
| Подписи кнопки «Назад» и маршруты возврата | `tools/player/BackButtonLabels.cs`, `BackRoutes.cs` | экран → подпись (около 18 строк); экран → действие возврата (около 15 строк) |
| Надписи экранов до танца | `tools/player/ScreenTitles.cs`, `ProfileTexts.cs`, `RecordCardTexts.cs`, `HistoryTexts.cs`, `SceneSetupStepTexts.cs`, `GestureHints.cs`, `VoiceHeaderText.cs` | строки надписей по экранам |
| Надписи танца | `tools/player/Attempt/HudTexts.cs`, `Attempt/FinalCardTexts.cs`, `tools/player/StatusTexts.cs` | строки табло и итоговой карточки |
| Перестройки экранов | `tools/player/PreGameChrome.Navigation.cs:51-75` | экран → метод перестройки (22 строки) |
| Режимы окна и оформления | `tools/player/AppMode.cs`, `UiMode.cs`, `SettingsMethod.cs`, `DuoSlotButtons.cs`, `PlayArea.cs` | перечисления |

### Числа в коде

Значения приведены по умолчанию; «предварительные» владелец будет подбирать на живых прогонах.

| Что | Где | Значения |
| --- | --- | --- |
| Пороги оценки | `src/DanceLab.Core/Canonical/ScoringParams.cs:10-38` | DeadZone 0.35, Saturation 1.0, ErrorThreshold 0.8, ShiftWindow 0.35 с, ShiftRate 0.1, RunningWindow 3 с, MinCoverageBones 4, MotionMinRadPerSec 0.15, MotionHalfDivisor 2.0, MotionWeight 1.0; сетка сдвига `ShiftSteps` 14 (`AttemptScorer.cs:33`) |
| Поза остановки | `src/DanceLab.Core/Canonical/StopPoseTracker.cs:12-21`, `StopPoseCondition.cs` | HoldSec из настройки (2.5 с), GraceSec 0.3, ArmMinDeg 30, ArmMaxDeg 65, TorsoLeanMaxDeg 15, LegsMaxDeg 25, StillDeg 8, StillRootM 0.18; обязательные кости {1, 0, 4, 5, 6, 7} |
| Подтверждение ногой | `src/DanceLab.Core/Gestures/FootConfirmTracker.cs:42-57` | FootOutMinM 0.25, FootOtherMaxM 0.08, FootOutHoldSec 1.2 |
| Листание у края | `src/DanceLab.Core/Gestures/EdgePager.cs:27` | ReenterFrac 0.02 |
| Ожидание начальной позы | `src/DanceLab.Core/Play/StartGateRule.cs` | 4 конечности и их кости; в подсказке не больше 3 имён |
| Суставы и кости | `src/DanceLab.Core/Canonical/CanonicalJoints.cs`, `CanonicalFrame.cs`, `src/DanceLab.View/Topology.cs` | 12 канонических суставов и по 3 варианта имён; 8 костей; по 22 кости для Kinect и Nuitrack |
| Доли костей призрака | `tools/player/GhostLengths.cs:7-15` | от длины ноги: бедро 0.50, голень 0.50, плечо 0.35, предплечье 0.28, половина плеч 0.18, половина бёдер 0.10, торс 0.50, шея до макушки 0.23, голова 0.11 |
| Ступени скорости | `tools/player/SpeedStepTable.cs:16-22`, `PreGameTargetTables.cs:31` | 0.5; 1.0; 1.5; 2.0 и подписи «0,5x», «1x», «1,5x», «2x» |
| Тайминги входа | `tools/player/Login/LoginRitual.cs:73-76`, `Features/WindowRitualState.cs:28` | приветствие 2.0 с, рестарт счёта 1.5 с; предел ожидания = таймаут ритуала + льгота + 2.0 с |
| Отсчёт | `tools/player/Attempt/PrepareCountdown.cs:66` | «Приготовиться» 3 с; тик таймера 1 с |
| Сторож сеанса попытки | `tools/player/Features/AttemptSessionWatchdog.cs:20-23` | 0.5 кадра в секунду, 5 с, грейс при старте 20 с, лимит рестартов 10 |
| Полная настройка сцены | `tools/player/SceneSetup/SceneSetupState.cs:15-42`, `SceneSetupZoneRule.cs`, `tools/player/PreGameTargetTables.cs:18-23` | дрейф 3.0 градуса, удержание зоны 1.0 с, 2 круга, пауза 4 с, готовность 4 с; сдвиг места 0.40 м, гистерезис 0.10 м; 5 точек показа |
| Быстрая проверка сцены | `tools/player/Features/SceneCheckState.cs:16-23` | 3 точки, допуск 0.10 м, удержание 3.0 с |
| Ключи запуска | `tools/player/Options.cs:13-152`, разбор `OptionsParser.cs` | около 30 ключей и значения по умолчанию (`--seq`, `--tracker kinect`, `--mode probe`, `--ui debug` и другие) |
| Палитра и оформление | `tools/player/GameStyle.cs:18-34`, `WindowBrushes.cs` | радиус 14 и 16 цветов; кисти окна |
| Раскладка | `tools/player/PlayArea.cs`, `PageIndicator.cs`, `CameraRowsBuilder.cs`, `ProfilesLibrary.cs`, `PreGameChrome.Styles.cs` | минимальное отношение сторон 1.65; по 5 элементов на страницу |
| Советодчик | `tools/player/AdvisorClient.cs:27-32`, `AdvisorHttp.cs:24-29` | порт 18790, лимит запроса 45 с, выгрузка через 5 минут, MaxTokens 120, пути `data/models/…` |
| Захват (консоль) | `src/DanceLab.Capture/CaptureSession.cs` | длительность 10 с, отсчёт 3 с, прогрев 2 с, ожидание сенсора 10 с |

### Числа и настройки вне кода

| Что | Где | Кто читает и пишет |
| --- | --- | --- |
| Настройка игры (время удержания, включатели способов) | `data/settings/tuning.json` | читает окно при старте (`Startup/WindowSettingsLoader.cs:28`), пишет `SettingsFeature` (`TuningStore.Save`, `Features/SettingsFeature.cs:241`); в регрессиях демо-файл `data/preview/tuning-demo.json` |
| Оформление (число ракурсов, второй вид) | `data/settings/appearance.json` | читает окно при старте (`WindowSettingsLoader.cs:50`), пишет `CardViewController` (`AppearanceStore.Save`) |
| Реестр оценок (какие числа и почему) | `specs/estimates.md` | читает человек; числа перенесены в код |
| Перцептивные параметры до натанцовки | `spec/70-manual-tuning.md` | читает человек |

Ниже автоматические таблицы: все перечисления игры, ядра и библиотек, и все типы с тремя и больше константами.

Перечисления (enum) в игре, ядре и общих библиотеках: 39.

| Перечисление | Где | Членов | Что перечисляет (первое предложение комментария) |
| --- | --- | --- | --- |
| `CaptureExitCode` | `DanceLab.Capture/CaptureSession.cs`:8 | 4 | нет |
| `FloorSource` | `DanceLab.Capture/Frames.cs`:120 | 3 | Источник оценки пола живой сцены. |
| `MetricLevel` | `Core/Canonical/MetricLevel.cs`:8 | 3 | Уровень показателя по отношению к опорному числу шкалы. |
| `StopPoseState` | `Core/Canonical/StopPoseTracker.cs`:24 | 19 | нет |
| `StopPoseState` | `Core/Canonical/StopPoseTracker.cs`:25 | 19 | Состояние позы остановки. |
| `CommandKind` | `Core/Flow/FlowModel.cs`:56 | 21 | Вид команды игрока: "да", "нет", "назад", нажатие цели, старт, продолжить, сначала, к трекам, повтор, листание; события попытки, источник только P… |
| `CommandKind` | `Core/Flow/FlowModel.cs`:56 | 21 | Вид команды игрока: "да", "нет", "назад", нажатие цели, старт, продолжить, сначала, к трекам, повтор, листание; события попытки, источник только P… |
| `FlowSource` | `Core/Flow/FlowModel.cs`:82 | 5 | Откуда пришла команда. |
| `FlowSource` | `Core/Flow/FlowModel.cs`:82 | 5 | Откуда пришла команда. |
| `PreGameScreen` | `Core/Flow/Screens.cs`:18 | 24 | Экраны до трека: вход, главное меню, стиль, записи стиля, карточка записи, профиль, обучение; заглушки экранов сцены из главного меню. |
| `PreGameScreen` | `Core/Flow/Screens.cs`:18 | 24 | Экраны до трека: вход, главное меню, стиль, записи стиля, карточка записи, профиль, обучение; заглушки экранов сцены из главного меню. |
| `Stage` | `Core/Flow/Screens.cs`:8 | 2 | Ступень окна: экраны до трека или игровой экран. |
| `Stage` | `Core/Flow/Screens.cs`:8 | 2 | Ступень окна: экраны до трека или игровой экран. |
| `EdgePageEvent` | `Core/Gestures/EdgePager.cs`:4 | 3 | Событие листания у края экрана. |
| `FootSide` | `Core/Gestures/FootConfirmTracker.cs`:7 | 3 | Нога, выдвинутая вперёд для подтверждения. |
| `TutorialStep` | `Core/Gestures/GestureLeader.cs`:9 | 7 | Шаг обучения жестам. |
| `PointingHand` | `Core/Gestures/PointingState.cs`:8 | 3 | Рука, указывающая на экран. |
| `DuoLoginActionKind` | `Core/Play/DuoLoginAnswers.cs`:26 | 7 | Действие правила ответов входа вдвоём. |
| `DuoPlaceKind` | `Core/Play/DuoLoginAnswers.cs`:9 | 4 | Вид места входа вдвоём. |
| `PlayerSide` | `Core/Play/PlayerSlots.cs`:7 | 2 | Сторона игрового места. |
| `RecommendationReason` | `Core/Profiles/RecommendationReason.cs`:6 | 5 | Причина рекомендации; русский текст, Recommendations.RecommendationReasonText. |
| `RitualPhase` | `Core/Profiles/RitualPhase.cs`:4 | 7 | Фаза ритуала знакомства. |
| `JointOrigin` | `Core/Reconstruction/Types.cs`:7 | 4 | Происхождение сустава в достроенной позе. |
| `Side` | `DanceLab.View/Topology.cs`:7 | 3 | Какая сторона тела у сустава по его имени у трекера. |
| `VoiceAction` | `DanceLab.Voice/VoicePhraseTable.cs`:10 | 22 | Действие голосовой команды в меню и на паузе. |
| `AdvisorStatus` | `AdvisorStatus.cs`:7 | 4 | Состояние локальной модели для советов. |
| `AppMode` | `AppMode.cs`:7 | 2 | Режимы одного окна: игра с видео и оценкой либо сцена сенсора без видео. |
| `RestartOutcome` | `Attempt/AttemptRestart.cs`:311 | 3 | Исход рестарта, который выбрала строка таблицы по условию. |
| `AxonShapeKind` | `AxonGeometry.cs`:12 | 3 | нет |
| `DuoSlotButtons` | `DuoSlotButtons.cs`:8 | 4 | Кнопки места: None, счёт идёт, Solo, "Войти одному", Confirm, "Это я" и "Выбрать профиль", Choose, "Выбрать профиль" и "Новый профиль". |
| `DuoDemoMatchKind` | `Features/WindowLoginState.cs`:15 | 3 | Вариант узнавания демо-входа вдвоём. |
| `LoginRitualOutcome` | `Login/LoginRitual.cs`:18 | 5 | Чем тик счёта закончился. |
| `Expectations` | `Regression/CaptureMath.cs`:34 | 3 | Набор ожиданий регрессии capture для записи. |
| `MediaPositionFactKind` | `Regression/RegressionChecks.cs`:53 | 2 | Род ожидаемого факта о позиции главного носителя. |
| `SceneSetupPlace` | `SceneSetup/SceneSetupPlace.cs`:9 | 3 | Места круга настройки. |
| `SceneSetupStage` | `SceneSetup/SceneSetupStage.cs`:10 | 7 | Этапы полной настройки сцены. |
| `SceneSetupStep` | `SceneSetupStep.cs`:8 | 7 | Шаг полной настройки сцены. |
| `SettingsMethod` | `SettingsMethod.cs`:9 | 6 | Метод подтверждения включателя экрана настроек. |
| `UiMode` | `UiMode.cs`:8 | 2 | Режим оформления окна игры. |
| `VoiceStatus` | `VoiceStatus.cs`:5 | 5 | Состояние голосовых команд для индикатора шапки. |

Хранилища констант: типы с тремя и больше объявлений `const` или `static readonly`: 81. Числа и имена читаются из кода; перечень значений у главных хранилищ написан вручную в разделе о константах.

| Тип | Где | Констант | Строк кода | Что хранит (первое предложение комментария класса) |
| --- | --- | --- | --- | --- |
| `Targets` | `Core/Flow/Targets.PreGame.Scene.cs`:15 | 54 | 48 | Части класса Targets: семейство Scene: быстрая проверка, параметры сцены, полная настройка и "3D сцена". |
| `Targets` | `Core/Flow/Targets.PreGame.Record.cs`:15 | 54 | 77 | Части класса Targets: семейство Record, имена целей кнопок до игры. |
| `Targets` | `Core/Flow/Targets.PreGame.Login.cs`:17 | 42 | 56 | Части класса Targets: семейство Login, кнопки экрана входа, рядов мест вдвоём, вопроса "Играем вдвоём?", ряда "Новый профиль" и перезаписи мерок. |
| `GestureTracker` | `Core/Gestures/GestureTracker.cs`:37 | 41 | 169 | Отслеживатель жестов: наведение руки на экран, кивок и покачивание головы, по углам из позы, когда они есть, иначе по сдвигу точки относительно ск… |
| `PreGameGuards` | `Core/Flow/PreGameGuards.Profiles.cs`:12 | 32 | 41 | Часть PreGameGuards: условия семейства Profiles. |
| `Targets` | `Core/Flow/Targets.PreGame.Profiles.cs`:14 | 32 | 39 | Части класса Targets: семейство Profiles. |
| `PlaySteps` | `Core/Flow/PlaySteps.cs`:14 | 28 | 96 | Имена шагов ступени Play. |
| `PreGameGuards` | `Core/Flow/PreGameGuards.Login.cs`:10 | 26 | 16 | Часть PreGameGuards: условия строк шагов входа. |
| `PlayGuards` | `Core/Flow/PlayGuards.cs`:14 | 24 | 15 | Единый источник имён условий строк ступени Play (изменение specs/player/architecture-change.md, "Contract ", этап B, задача B2). |
| `Targets` | `Core/Flow/Targets.cs`:17 | 34 | 52 | Единый источник имён целей нажатия ступени Play. |
| `SkeletonBones` | `SkeletonBones.cs`:20 | 19 | 140 | Скелет человека: кости парами суставов; измеренные суставы сплошной линией цветом человека, достроенные золотым, Invalid пропускаются. Цвет человек… |
| `PreGameGuards` | `Core/Flow/PreGameGuards.Scene.cs`:10 | 18 | 12 | Часть PreGameGuards: условия семейства Scene. |
| `Targets` | `Core/Flow/Targets.PreGame.Misc.cs`:14 | 18 | 33 | Части класса Targets: семейство Misc. |
| `GameStyle` | `GameStyle.cs`:15 | 16 | 61 | Игровая палитра и фабрики элементов HUD. |
| `CanonicalJoints` | `Core/Canonical/CanonicalJoints.cs`:10 | 13 | 53 | Имена и поиск суставов для канонического вида. |
| `PreGameGuards` | `Core/Flow/PreGameGuards.Misc.cs`:12 | 12 | 9 | Часть PreGameGuards: условия семейства Misc. |
| `RitualOutcomes` | `Core/Flow/RitualOutcomes.cs`:13 | 12 | 9 | Исход счёта входа в TargetId события LoginOutcome. |
| `SceneSetupTexts` | `SceneSetup/SceneSetupTexts.cs`:12 | 11 | 53 | Тексты настройки сцены. |
| `StripMath` | `Core/Gestures/StripMath.cs`:12 | 11 | 71 | Слоты полосы кнопок и ряда карточек. |
| `PlayerPicker` | `Core/Play/PlayerPicker.cs`:34 | 10 | 69 | Выбор игрока, единственный владелец решения, кто игрок, кто второй, потеряны ли они и не стоит ли в центре новичок. |
| `GhostLengths` | `GhostLengths.cs`:4 | 9 | 39 | Длины костей и тулова для отрисовки призрака, метры. |
| `FootConfirmTracker` | `Core/Gestures/FootConfirmTracker.cs`:39 | 9 | 164 | Подтверждение ногой: по позе игрока кадр за кадром распознаёт жест "выдвинул ногу вперёд и держит". Правая нога, "да", левая, "нет". Класс чистый… |
| `RitualTracker` | `Core/Profiles/RitualTracker.cs`:14 | 9 | 66 | Отслеживатель ритуала знакомства. |
| `DemoStance` | `Core/Gestures/DemoStance.cs`:13 | 8 | 66 | Стойка демо-человека: суставы и кости скелета в пропорциях демо-человека ритуала, все суставы на расстоянии DepthM от сенсора, руки вдоль тела под … |
| `FramingPlan` | `DanceLab.View/FramingPlan.cs`:26 | 8 | 154 | План кадра одной камеры. |
| `CursorMetrics` | `CursorMetrics.cs`:23 | 7 | 126 | Честные метрики курсора в градусах по последовательности кадров жестов. |
| `SceneSetupState` | `SceneSetup/SceneSetupState.cs`:11 | 7 | 32 | нет |
| `GestureLeader` | `Core/Gestures/GestureLeader.cs`:40 | 7 | 156 | Призрак-наставник обучения жестам. |
| `ScreenNewtonSolver` | `Core/Scene/ScreenNewtonSolver.cs`:10 | 7 | 161 | Метод решения экрана: демпфированный Ньютон с аналитическими производными и решение линейной системы 5 на 5. |
| `AdvisorHttp` | `AdvisorHttp.cs`:22 | 6 | 95 | Транспорт к llama-server. |
| `GhostFigurePainter` | `GhostFigurePainter.cs`:15 | 6 | 159 | Фигура призрака: тело капсулами-конусами одним проходом, конечности тремя слоями, панели торса, бейсболка с козырьком вперёд по heading, стрелка н… |
| `GhostSkin` | `GhostSkin.cs`:13 | 6 | 59 | Разметка одного призрака. |
| `PreGameSteps` | `Core/Flow/PreGameSteps.cs`:16 | 6 | 59 | Имена шагов экранов до игры. |
| `PreGameSteps` | `Core/Flow/PreGameSteps.Profiles.cs`:7 | 6 | 6 | Часть PreGameSteps: шаги семейства Profiles. |
| `PreGameSteps` | `Core/Flow/PreGameSteps.Scene.cs`:7 | 6 | 23 | Часть PreGameSteps: шаги семейства Scene. |
| `GestureTargetsMath` | `Core/Gestures/GestureTargetsMath.cs`:14 | 6 | 114 | Размеры и раскладка зон целей жеста. |
| `RitualLeader` | `Core/Profiles/RitualLeader.cs`:17 | 6 | 117 | Призрак-руководитель ритуала "Три счёта". |
| `ScreenSolveAcceptance` | `Core/Scene/ScreenSolveAcceptance.cs`:11 | 6 | 87 | Приёмка решения экрана. |
| `FrameFollower` | `DanceLab.View/FrameFollower.cs`:27 | 6 | 145 | Следящий кадр: авто-зум и панорама видео по плану трека текущей камеры. <see cref="FramingPlan"/> строится один раз на камеру и набор размеров окна… |
| `AdvisorClient` | `AdvisorClient.cs`:25 | 5 | 179 | Локальная модель для совета по тренировкам. |
| `SceneSetupFeature` | `Features/SceneSetupFeature.cs`:34 | 5 | 108 | Фича "настройка сцены". |
| `WindowLoginState` | `Features/WindowLoginState.cs`:24 | 5 | 27 | нет |
| `GestureHints` | `GestureHints.cs`:10 | 5 | 25 | нет |
| `GestureOverlay` | `GestureOverlay.cs`:18 | 5 | 135 | Прозрачный слой жестов поверх обеих ступеней окна. |
| `LoginScenePanels` | `LoginScenePanels.cs`:20 | 5 | 92 | Панели сцены входа "Эталон" и "Вы". |
| `PreGameTargetTables` | `PreGameTargetTables.cs`:12 | 5 | 17 | Статические таблицы целей экранов до трека. |
| `WindowBrushes` | `WindowBrushes.cs`:12 | 5 | 9 | нет |
| `RitualDemo` | `Core/Profiles/RitualDemo.cs`:13 | 5 | 61 | Демо-человек без сенсора. |
| `UserPromptBuilder` | `Core/Profiles/UserPromptBuilder.cs`:15 | 5 | 131 | Пользовательский образец по шаблону раздела 5. |
| `LimbNames` | `Core/Reconstruction/Types.cs`:148 | 5 | 25 | нет |
| `AttemptSessionWatchdog` | `Features/AttemptSessionWatchdog.cs`:15 | 4 | 51 | Сторож сессии Nuitrack-триала. |
| `SceneFloorEstimator` | `Features/SceneFloorEstimator.cs`:18 | 4 | 162 | Расчёт пола сцены, выделен из SceneFeature. |
| `DuoLoginText` | `Login/DuoLoginText.cs`:22 | 4 | 134 | Чистые вычисления входа вдвоём. |
| `SceneCanvas` | `SceneCanvas.cs`:24 | 4 | 185 | Сцена сенсора: скелеты всех людей палками одним проходом OnRender, без WPF Shape на кадр. Вид спереди или сверху, флаг в конструкторе. Кости парам… |
| `TourSheetWriter` | `Shots/TourSheetWriter.cs`:17 | 4 | 78 | Запись листа обзора тура. |
| `StopPoseScan` | `StopPoseScan.cs`:24 | 4 | 132 | Измерение позы остановки в эталонах, без окна и без сенсора. |
| `PlayerFlow` | `Core/Flow/PlayerFlow.cs`:44 | 4 | 117 | Таблица переходов игры и списки действий, условий и состояний, единый источник. |
| `PlayerFlow` | `Core/Flow/PlayerFlow.PreGame.cs`:18 | 4 | 90 | Часть таблицы: сборка строк Press до игры по семействам и помощники слияния. |
| `PreGameSteps` | `Core/Flow/PlayerFlow.PreGameSteps.cs`:142 | 4 | 19 | Часть PreGameSteps: признак объявленных строк шагов. Каждый вызов AddStepRow запоминает экран объявленной строки шагов; строки-копии, которые строи… |
| `PreGameGuards` | `Core/Flow/PreGameGuards.Record.cs`:12 | 6 | 6 | Часть PreGameGuards: условия семейства Record. |
| `PreGameSteps` | `Core/Flow/PreGameSteps.Misc.cs`:7 | 4 | 14 | Часть PreGameSteps: шаги семейства Misc. |
| `StopPoseDemo` | `Core/Canonical/StopPoseDemo.cs`:14 | 4 | 48 | Демо-кадр позы остановки. |
| `GestureDemo` | `Core/Gestures/GestureDemo.cs`:16 | 4 | 68 | Синтетический человек без сенсора. |
| `AnswerValidator` | `Core/Profiles/AnswerValidator.cs`:14 | 4 | 51 | Проверка ответа модели. |
| `ProfileMatcher` | `Core/Profiles/ProfileMatcher.cs`:22 | 4 | 83 | Узнавание танцора по меркам. |
| `SceneSettings` | `Core/Scene/SceneSettings.cs`:10 | 4 | 91 | Сцена комнаты: телевизор, пол, направление и точка игрока, результат последней проверки. Неизменяемый: With-методы возвращают копию. |
| `TuningSettings` | `Core/Settings/TuningSettings.cs`:15 | 4 | 50 | Настройка игры: время удержания позы и жеста и включатели способов подтверждения. <see cref="HoldSec"/> всегда в границах MinHoldSec..MaxHoldSec; ш… |
| `Topology` | `DanceLab.View/Topology.cs`:18 | 4 | 42 | Кости и соглашения о координатах каждого трекера. |
| `VoiceListener` | `DanceLab.Voice/VoiceListener.cs`:20 | 4 | 175 | Слушатель голосовых команд. |
| `AxonSceneShapes` | `AxonSceneShapes.cs`:21 | 3 | 158 | Сбор фигур аксонометрии. |
| `DemoHistory` | `DemoHistory.cs`:21 | 3 | 42 | Демонстрационная история попыток. |
| `SceneCheckState` | `Features/SceneCheckState.cs`:12 | 3 | 12 | Состояние быстрой проверки сцены. |
| `FrameScan` | `FrameScan.cs`:20 | 3 | 189 | Прогон кадрирования по всей длине записей без окна. |
| `LoginRitual` | `Login/LoginRitual.cs`:70 | 3 | 92 | Сущность "счёт "три счёта"". |
| `PageIndicator` | `PageIndicator.cs`:19 | 3 | 149 | Индикатор листания у края. |
| `PreGameStyleGesturesRegression` | `Regression/PreGameStyleGesturesRegression.cs`:25 | 3 | 165 | Сегмент "жесты на экране стиля" прогона pregame. |
| `HeadingUnwrapper` | `Core/Canonical/HeadingUnwrapper.cs`:10 | 3 | 65 | Разворот направления взгляда по треку, кадр за кадром. |
| `SpeedTrack` | `Core/Canonical/SpeedTrack.cs`:15 | 3 | 99 | Окно последних SmoothFrames кадров одного источника, игрока или эталона. |
| `PointingRay` | `Core/Gestures/PointingRay.cs`:12 | 3 | 34 | Луч указания: от точки глаз игрока до кончика кисти показывающей руки. Один и тот же для настройки сцены, быстрой проверки и курсора жеста: игрок ц… |
| `RecommendationRules` | `Core/Profiles/RecommendationRules.cs`:16 | 3 | 186 | Правила рекомендаций раздела "Что потренировать дальше". |
| `CameraRing` | `DanceLab.View/CameraRing.cs`:16 | 3 | 48 | Раскладка кольца камер. |

## 10. Данные на диске

Папка `data/` в репозиторий не попадает. Кто какой путь читает и пишет (по строкам кода):

| Путь | Что там | Пишет | Читает | Формат |
| --- | --- | --- | --- | --- |
| `data/settings/tuning.json` | настройка игры | `SettingsFeature` через `TuningStore` | окно при старте (`WindowSettingsLoader`) | JSON |
| `data/settings/appearance.json` | оформление: ракурсы, второй вид | `CardViewController` через `AppearanceStore` | окно при старте | JSON |
| `data/profiles/profiles.json` | профили игроков с мерками | `ProfilesFeature` (`ProfileStore`) | окно при старте (`StartupProfiles`, `WireProfiles`) | JSON |
| история попыток профиля | по одной строке на попытку | фича истории (`AttemptHistoryStore` в ядре) | экран истории и рекомендации | JSONL |
| `data/scene/scene.json` | сцена: экран, сенсор, пол | после ритуала и быстрой проверки (`SceneCheckSceneStore`, `WindowSettingsState`) | окно при старте (`SceneStore.Load`) | JSON |
| `data/sessions/` | журналы сеансов (хранятся последние 30) | `SessionJournal` | человек и разбор логов | свой текстовый формат |
| `data/captures/` | записи сеанса по кнопке | `SessionRecorder` (`LiveRecorder`) | воспроизведение записи (`PlayerSession.CreateReplay`) | формат записи скелета |
| `data/derived/trial/` | эталоны `<имя>.canonical.json` и таблица показателей `stats.tsv` | инструменты импорта (`tools/aist_import`) | игра при старте (`RecordCatalog`, `RecordTrackLoader`, `StatsTable`) | JSON, TSV |
| `data/aist/video/10M/` | видео эталонов AIST++ | датасет (скачан) | `RecordCardLoader`, `CardViewController` | MP4 |
| `data/aist/audio/wav/` | музыка эталонов AIST++ | датасет | `MediaFiles`, `RecordCardLoader` | WAV |
| `data/derived/music-speed/` | музыка, растянутая под ступени скорости | инструмент подбора музыки | звук скорости (`speedMedia`) | WAV |
| `data/finedance/…/music_wav/`, `data/motorica/music_pick/` | музыка других датасетов | датасеты | регрессии каталога | WAV |
| `data/models/vosk-model-ru-0.42/` | модель распознавания речи | ставит владелец | `VoiceController` | модель Vosk |
| `data/models/` (llama-server) | локальная модель советов и её сервер | ставит владелец | `AdvisorClient`, `AdvisorServer` | модель |
| `data/voice-fixtures/` | звуковые фикстуры голоса (`manifest.json`) | инструмент `tools/voice_probe` | регрессии голоса | WAV, JSON |
| `data/preview/` | демо-область проверок: демо-файлы настройки, оформления, сцены, истории; журналы регрессий и снимки (`trial-regress-*.log`, `.png`); тур (`tour/`); `advisor-check.log` | регрессии и снимки | регрессии | JSON, лог, PNG |

Имена файлов регрессий в `data/preview/` ещё несут старую приставку `trial-regress-`, как и папка `data/derived/trial/`: это служебные имена, решение по ним записано в `knowledge/status/reports/T111f9-rename-tables.md`.

## 11. Проверки

Тесты без окна: сборка решения, затем `dotnet test DanceLab.sln --no-build` (в основной папке).

| Проект | Файлов | Что проверяет | Тестов (26.12.2026) |
| --- | --- | --- | --- |
| `tests/DanceLab.Core.Tests` | 256 | ядро: автомат и таблица переходов, жесты, ритуал, профили, каноническая поза, сцена, достройка | 1094 |
| `tests/DanceLab.Capture.Tests` | 21 | захват, запись, воспроизведение | 93 |
| `tests/DanceLab.Voice.Tests` | 6 | словарь фраз, распознавание на фикстурах | 23 |
| `tests/DanceLab.View.Tests` | 653 | игру без окна: фичи с заглушками поверхностей, виды и раскладку, окно; сюда же подключены инструменты `sensor_view` и `voice_probe` | 2551 |

Фичи проверяются без окна: у каждой поверхности есть заглушки (число заглушек в таблице интерфейсов, раздел 6). Тесты не читают личные данные владельца и датасет машины: в тестах корень данных пустой.

Прогоны с окном (`tools/player/Regression/`, `Shots/`): шесть наборов (экраны до танца `pregame`, каталог `catalog`, интерфейс `ui`, вдвоём `duo`, медиа `media`, музыка `music`), снимки состояний и тур по моментам. Прогон идёт в основной папке по ключу запуска `--regress <набор>`; в журнале прогона не должно быть строки `flow` с «окно осталось» (это значит, что переход сделало окно, а не таблица).

## 12. Что осталось открытым

- T111f7i. Проверки читают виды напрямую (около 1400 обращений в 49 файлах), а по правилу спеки должны через `IGameChecks`. Перевод стоит, по оценке ведущего, больше 10 миллионов токенов. Ждёт решения владельца.
- Мост вне таблицы переходов. Признак ступени пишет код входа напрямую (снимается вместе с последним писателем экранов до танца, T111f5d). Голосовые команды идут через таблицу с 26.12.2026 (T111f11, решение владельца); прямыми остались служебные входы из списка спеки (отладочная панель, клавиши оформления, ползок кадра, события окна и носителей): значение скорости и кадра у фичи (T111f12, сделано 29.12.2026: у каждого значения один владелец-фича и один метод изменения со значением в аргументе, ползки остались входами и показом); мост `Click` в `GestureController.Activate` снят 26.12.2026, нажатие цели поднимает только событие `Activated` (T111f12a).
- Широкие держатели попытки: `AttemptOwnerHost` (20 аргументов), `AttemptParts` (23), повтор членов у `IPlaybackOwner` и `IRestartOwner`.
- `ProfilesLibrary` получает окно шестнадцатью отдельными вызовами.
- Ссылки «наружу» по автоматическому подсчёту (раздел 2): фичи называют несколько типов видов (`GhostCanvas`, `SceneCanvas`, `GameChrome`, `HistoryScreen`, `AngleRing`, `SettingsStyles`); проверки знают окно и виды (T111f7i). Аудит 26.12.2026 принял состояние с замечаниями (`knowledge/status/reports/arch-critic-final.md`).
- Служебные имена со старой приставкой на диске и в ключах запуска (`data/derived/trial`, `--mode probe`, `AppMode.Probe`, `trial-regress-*`): решение по умолчанию записано в `knowledge/status/reports/T111f9-rename-tables.md`.
- После круга T112s (01.01.2027): открыты T112s-c6h (девять членов с типами окна в `IProfileContentHost` и `IPreGameCardHost`), T112s-c8b (восемнадцать операций показа в восьми host-интерфейсах) и список доработок T112s-p (19 пунктов); оконная приёмка волны ждёт перезагрузки машины.

## 13. Как перегенерировать карту

Таблицы собирает скрипт ведущего проекта `archmap2.cjs` из папки `.pm/` (в репозиторий не попадает): он читает код `tools/player` и `src/DanceLab.Core/Flow/`, разбирает объявления типов, считает обращения по именам типов, раскладывает файлы по слоям (папка, наследование от элемента WPF, имя) и пишет таблицы разделов 2, 4, 5, 6, 7, 8 и 9. Описания словами лежат рядом с ним и собираются с таблицами в этот файл. После крупных переносов карту перегенерировать: числа и имена берутся из кода, описания словами проверять вручную.
