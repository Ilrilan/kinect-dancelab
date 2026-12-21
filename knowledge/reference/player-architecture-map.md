# Карта архитектуры игры: слои, классы, швы, принципы

> Состояние кода: коммит `c7795d9`. Собрано 21.12.2026, 12:09:58 скриптом ведущего проекта прямо из кода, не по памяти.
> Мерка: [trial-architecture.md](../../../specs/player/trial-architecture.md): карта частей, правила зависимостей, принципы 1–12.
> Числа и имена — из кода. Формулировки ответственности — ведущего проекта; там, где стоит «(из комментария класса)», взято первое предложение комментария самого класса.

## Как читать

- Части игры стоят слоями, снаружи внутрь: окно и виды, проверки и снимки, переходники, фичи, устройства, ядро. Зависимость смотрит только внутрь: внешняя часть знает внутреннюю, внутренняя про внешнюю не знает.
- Шов — интерфейс, которым соединяются две части. Потребитель знает только шов, поставщик его реализует.
- Схемы нарисованы языком Mermaid: на GitHub они показываются картинками, в простом редакторе виден их текст. Под каждой схемой стоит таблица с теми же фактами.
- «Строк кода» — без комментариев и пустых строк, как считает правило владельца о размере файлов.

Область карты: `tools/player_trial` и `src/DanceLab.Core/Flow`. В ней 107 файлов, 72 типа верхнего уровня (всех с вложенными 146), 44 интерфейса, 34457 строк кода.

## Коротко

- Строение: 7 слоёв и 12 фич. Каждая фича соединена с остальным тремя родами швов: поверхность окна (реализует окно), поверхность показа (реализует вид), поверхность действий (реализует сама фича, зовут чужие фичи).
- Что уже стоит на принципах: одна точка входа команд, таблица переходов как единый источник, у каждого сквозного занятия один владелец, фичи проверяются без окна через заглушки швов (раздел 6).
- Главные долги (числа и места — в разделах 1, 3, 4, 6, 7):
  1. Класс окна — самый большой тип области: 11919 строк кода, реализует 12 швов поверхностей окна на 339 членов; файлы проверок и снимков — части того же класса.
  2. Фичи зависят от видов и окна напрямую: 31 ссылка на 12 типов — классы видов (`GameChrome`, `GhostCanvas`, `PreGameChrome`, `PlayArea`, `Options`, `SceneCanvas`) и общие перечисления и типы, объявленные в файлах видов и окна (`UiMode`, `DuoFinalColumn`, `GhostLengths`, `DuoSlotButtons`, `SceneSetupStep`, `SettingsMethod`).
  3. Фичи длиннее 200 строк кода: 10 из 12.
  4. Поверхности окон ещё широкие: `IAttemptHost` (52), `IRecordCardHost` (51), `ILoginHost` (46), `IMediaHost` (39), `IViewsHost` (39).

## 1. Слои и зависимости

| Слой | Файлов | Строк кода | Что делает (по спеке) |
| --- | --- | --- | --- |
| Окно | 23 | 5713 | сборка частей и тики |
| Виды | 26 | 10204 | раскладка, показ состояния, объявление команд элементов |
| Проверки и снимки | 16 | 8516 | автоматические прогоны с окном и снимки экранов |
| Переходники | 13 | 1244 | единственный вход команд, проведение команды, перевод сигналов источников |
| Фичи | 13 | 6430 | состояние своей области и назначенные ей действия таблицы переходов |
| Устройства | 10 | 2045 | журнал, кадры сенсора, файлы, распознавание фраз |
| Ядро: автомат | 6 | 305 | таблица переходов и её применение к состоянию, без WPF |

Важно про два слоя. Файлы проверок и снимков (16 файлов, 8516 строк кода) — это части того же класса `MainWindow`: они вынесены в свои папки, но остаются внутри класса окна и читают игру напрямую, минуя швы. Заявленная шов-поверхность для них — `IGameChecks`. Файлы самого окна — 22 файла, 5066 строк кода.

Про слой устройств: в этой карте он стоит внутри фич, потому что по правилам зависимостей спеки фичи получают устройства напрямую (журнал, сессия, хранилища). В принципе 1 спеки устройства названы внешними по отношению к переходникам — это несоответствие в тексте спеки, помечено ведущим для правки.

Схема 1. Слои и ссылки между ними. Стрелка «использует».

```mermaid
flowchart LR
  L0["Окно"]
  L1["Виды"]
  L2["Проверки и снимки"]
  L3["Переходники"]
  L4["Фичи"]
  L5["Устройства"]
  L6["Ядро: автомат"]
  L0 -->|5 типов| L6
  L0 -->|10 типов| L5
  L0 -->|34 типа| L4
  L0 -->|12 типов| L3
  L0 -->|4 типа| L2
  L0 -->|13 типов| L1
  L1 -->|3 типа| L6
  L1 -->|3 типа| L5
  L1 -->|3 типа| L3
  L2 -->|3 типа| L6
  L2 -->|7 типов| L5
  L2 -->|2 типа| L4
  L2 -->|6 типов| L3
  L2 -->|8 типов| L1
  L2 -->|5 типов| L0
  L3 -->|3 типа| L6
  L3 -->|2 типа| L5
  L3 -->|1 тип| L1
  L4 -->|2 типа| L6
  L4 -->|10 типов| L5
  L4 -->|3 типа| L3
  L4 -->|11 типов| L1
  L4 -->|1 тип| L0
```

| Кто использует → кого | Типов | Обращений | Направление |
| --- | --- | --- | --- |
| Окно → Ядро: автомат | 5 | 97 | внутрь |
| Окно → Устройства | 10 | 49 | внутрь |
| Окно → Фичи | 34 | 340 | внутрь |
| Окно → Переходники | 12 | 36 | внутрь |
| Окно → Проверки и снимки | 4 | 9 | внутрь |
| Окно → Виды | 13 | 102 | внутрь |
| Виды → Ядро: автомат | 3 | 286 | внутрь |
| Виды → Устройства | 3 | 34 | внутрь |
| Виды → Переходники | 3 | 12 | внутрь |
| Проверки и снимки → Ядро: автомат | 3 | 222 | внутрь |
| Проверки и снимки → Устройства | 7 | 23 | внутрь |
| Проверки и снимки → Фичи | 2 | 30 | внутрь |
| Проверки и снимки → Переходники | 6 | 10 | внутрь |
| Проверки и снимки → Виды | 8 | 108 | **наружу** |
| Проверки и снимки → Окно | 5 | 34 | **наружу** |
| Переходники → Ядро: автомат | 3 | 28 | внутрь |
| Переходники → Устройства | 2 | 10 | внутрь |
| Переходники → Виды | 1 | 7 | **наружу** |
| Фичи → Ядро: автомат | 2 | 66 | внутрь |
| Фичи → Устройства | 10 | 59 | внутрь |
| Фичи → Переходники | 3 | 8 | **наружу** |
| Фичи → Виды | 11 | 120 | **наружу** |
| Фичи → Окно | 1 | 10 | **наружу** |

Ссылки наружу (внутренний слой знает внешний) — по правилам спеки это долг. Перечислены все: какая часть → какой тип, обращений, где пример.

| Слои | Ссылок | Что именно (часть → тип, обращений, пример) |
| --- | --- | --- |
| Фичи → Виды | 25 | `ViewsFeature` → `UiMode` (11, `Features/ViewsFeature.cs:90`); `AttemptFeature` → `UiMode` (9, `Features/AttemptFeature.cs:176`); `RecordCardFeature` → `GhostCanvas` (9, `Features/RecordCardFeature.cs:114`); `LoginFeature` → `DuoSlotButtons` (9, `Features/LoginFeature.cs:32`); `SettingsFeature` → `PreGameChrome` (8, `Features/SettingsFeature.cs:471`); `SceneSetupFeature` → `PreGameChrome` (7, `Features/SceneSetupFeature.cs:67`); `SceneSetupFeature` → `SceneSetupStep` (7, `Features/SceneSetupFeature.cs:67`); `SettingsFeature` → `SettingsMethod` (7, `Features/SettingsFeature.cs:471`); `AttemptFeature` → `GameChrome` (5, `Features/AttemptFeature.cs:80`); `RecordCardFeature` → `UiMode` (5, `Features/RecordCardFeature.cs:124`); `TutorialFeature` → `UiMode` (5, `Features/TutorialFeature.cs:57`); `AttemptFeature` → `GhostLengths` (5, `Features/AttemptFeature.cs:144`); `MediaFeature` → `UiMode` (4, `Features/MediaFeature.cs:50`); `AttemptFeature` → `DuoFinalColumn` (4, `Features/AttemptFeature.cs:80`); и ещё 11 |
| Проверки и снимки → Виды | 20 | `Regression/PreGameRegression` → `PreGameChrome` (28, `Regression/PreGameRegression.cs:917`); `Regression/PreGameRegression` → `SceneSetupStep` (24, `Regression/PreGameRegression.cs:917`); `Regression/UiRegression` → `PreGameChrome` (17, `Regression/UiRegression.cs:1151`); `Regression/UiRegression` → `SettingsMethod` (12, `Regression/UiRegression.cs:1151`); `Regression/UiRegression` → `UiMode` (4, `Regression/UiRegression.cs:105`); `Regression/PreGameRegression` → `GameStyle` (4, `Regression/PreGameRegression.cs:178`); `Regression/UiRegression` → `GameChrome` (3, `Regression/UiRegression.cs:379`); `Regression/PreGameRegression` → `UiMode` (3, `Regression/PreGameRegression.cs:3092`); `Shots/GameShots` → `UiMode` (2, `Shots/GameShots.cs:299`); `Regression/CatalogRegression` → `GameStyle` (1, `Regression/CatalogRegression.cs:113`); `Regression/DuoRegression` → `PlayArea` (1, `Regression/DuoRegression.cs:160`); `Regression/CaptureRegression` → `DuoSlotButtons` (1, `Regression/CaptureRegression.cs:31`); `Regression/CatalogRegression` → `DuoSlotButtons` (1, `Regression/CatalogRegression.cs:31`); `Regression/Drivers` → `DuoSlotButtons` (1, `Regression/Drivers.cs:31`); и ещё 6 |
| Фичи → Окно | 6 | `AttemptFeature` → `Options` (2, `Features/AttemptFeature.cs:175`); `LoginFeature` → `Options` (2, `Features/LoginFeature.cs:69`); `RecordCardFeature` → `Options` (2, `Features/RecordCardFeature.cs:84`); `TutorialFeature` → `Options` (2, `Features/TutorialFeature.cs:72`); `HistoryFeature` → `Options` (1, `Features/HistoryFeature.cs:74`); `MediaFeature` → `Options` (1, `Features/MediaFeature.cs:49`) |
| Проверки и снимки → Окно | 5 | `Regression/DuoRegression` → `DuoDemoMatchKind` (14, `Regression/DuoRegression.cs:384`); `Regression/CaptureRegression` → `CaptureRegression` (13, `Regression/CaptureRegression.cs:263`); `Regression/CaptureRegression` → `Expectations` (4, `Regression/CaptureRegression.cs:266`); `Regression/CaptureRegression` → `CaptureCursorSample` (2, `Regression/CaptureRegression.cs:250`); `Regression/CaptureRegression` → `CursorMetrics` (1, `Regression/CaptureRegression.cs:304`) |
| Фичи → Переходники | 4 | `SettingsFeature` → `GestureController` (2, `Features/SettingsFeature.cs:81`); `TutorialFeature` → `GestureController` (2, `Features/TutorialFeature.cs:104`); `LoginFeature` → `HeadAnswerTracker` (2, `Features/LoginFeature.cs:160`); `SettingsFeature` → `InputOptions` (2, `Features/SettingsFeature.cs:83`) |
| Переходники → Виды | 3 | `Input/GestureInput` → `UiMode` (5, `Input/GestureInput.cs:47`); `Input/InputOptions` → `UiMode` (1, `Input/InputOptions.cs:10`); `Input/VoiceInput` → `UiMode` (1, `Input/VoiceInput.cs:46`) |

## 2. Фичи и их швы

У каждой фичи три рода швов.

```mermaid
flowchart LR
  W["Окно (MainWindow)"] -- "реализует IИмяHost" --> F["Фича"]
  V["Вид (PreGameChrome, GameChrome)"] -- "реализует IИмяView" --> F
  F -- "реализует IИмяActions" --> O["Другие фичи"]
```

- `I<Имя>Host` — поверхность окна: фича читает через неё общее состояние окна. Временный шов на время переноса, сужается с каждым шагом.
- `I<Имя>View` — поверхность показа: фича показывает через неё, реализует вид.
- `I<Имя>Actions` — поверхность действий: чужие фичи зовут через неё эту фичу, реализует сама фича.

Схема 2. Кто из фич кого зовёт (стрелка — «зовёт через поверхность»).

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
  nAttemptFeature -->|History| nHistoryFeature
  nAttemptFeature -->|Login| nLoginFeature
  nAttemptFeature -->|Media| nMediaFeature
  nAttemptFeature -->|RecordCard| nRecordCardFeature
  nAttemptFeature -->|Scene| nSceneFeature
  nAttemptFeature -->|Views| nViewsFeature
  nHistoryFeature -->|RecordCard| nRecordCardFeature
  nHistoryFeature -->|SceneCheck| nSceneCheckFeature
  nHistoryFeature -->|SceneSetup| nSceneSetupFeature
  nLoginFeature -->|Profiles| nProfilesFeature
  nLoginFeature -->|SceneCheck| nSceneCheckFeature
  nMediaFeature -->|Attempt| nAttemptFeature
  nMediaFeature -->|History| nHistoryFeature
  nMediaFeature -->|Login| nLoginFeature
  nMediaFeature -->|RecordCard| nRecordCardFeature
  nProfilesFeature -->|Attempt| nAttemptFeature
  nProfilesFeature -->|History| nHistoryFeature
  nProfilesFeature -->|Login| nLoginFeature
  nProfilesFeature -->|RecordCard| nRecordCardFeature
  nProfilesFeature -->|Tutorial| nTutorialFeature
  nRecordCardFeature -->|Attempt| nAttemptFeature
  nRecordCardFeature -->|History| nHistoryFeature
  nRecordCardFeature -->|Login| nLoginFeature
  nRecordCardFeature -->|Media| nMediaFeature
  nRecordCardFeature -->|Views| nViewsFeature
  nSceneSetupFeature -->|SceneCheck| nSceneCheckFeature
  nSettingsFeature -->|RecordCard| nRecordCardFeature
  nTutorialFeature -->|Profiles| nProfilesFeature
  nTutorialFeature -->|SceneCheck| nSceneCheckFeature
  nTutorialFeature -->|Settings| nSettingsFeature
  nViewsFeature -->|Attempt| nAttemptFeature
  nViewsFeature -->|Media| nMediaFeature
  nViewsFeature -->|RecordCard| nRecordCardFeature
```

| Кто зовёт | Кого зовёт | Через какой шов |
| --- | --- | --- |
| `AttemptFeature` | `HistoryFeature` | `IHistoryActions` |
| `AttemptFeature` | `LoginFeature` | `ILoginActions` |
| `AttemptFeature` | `MediaFeature` | `IMediaActions` |
| `AttemptFeature` | `RecordCardFeature` | `IRecordCardActions` |
| `AttemptFeature` | `SceneFeature` | `ISceneActions` |
| `AttemptFeature` | `ViewsFeature` | `IViewsActions` |
| `HistoryFeature` | `RecordCardFeature` | `IRecordCardActions`, `IRecordCardDuoRun` |
| `HistoryFeature` | `SceneCheckFeature` | `ISceneCheckActions` |
| `HistoryFeature` | `SceneSetupFeature` | `ISceneSetupActions` |
| `LoginFeature` | `ProfilesFeature` | `IProfilesActions` |
| `LoginFeature` | `SceneCheckFeature` | `ISceneCheckActions` |
| `MediaFeature` | `AttemptFeature` | `IAttemptActions` |
| `MediaFeature` | `HistoryFeature` | `IHistoryActions` |
| `MediaFeature` | `LoginFeature` | `ILoginActions` |
| `MediaFeature` | `RecordCardFeature` | `IRecordCardActions` |
| `ProfilesFeature` | `AttemptFeature` | `IAttemptActions` |
| `ProfilesFeature` | `HistoryFeature` | `IHistoryActions` |
| `ProfilesFeature` | `LoginFeature` | `ILoginActions` |
| `ProfilesFeature` | `RecordCardFeature` | `IRecordCardActions` |
| `ProfilesFeature` | `TutorialFeature` | `ITutorialActions` |
| `RecordCardFeature` | `AttemptFeature` | `IAttemptActions` |
| `RecordCardFeature` | `HistoryFeature` | `IHistoryActions` |
| `RecordCardFeature` | `LoginFeature` | `ILoginActions` |
| `RecordCardFeature` | `MediaFeature` | `IMediaActions` |
| `RecordCardFeature` | `ViewsFeature` | `IViewsActions` |
| `SceneSetupFeature` | `SceneCheckFeature` | `ISceneCheckActions` |
| `SettingsFeature` | `RecordCardFeature` | `IRecordCardActions` |
| `TutorialFeature` | `ProfilesFeature` | `IProfilesActions` |
| `TutorialFeature` | `SceneCheckFeature` | `ISceneCheckActions` |
| `TutorialFeature` | `SettingsFeature` | `ISettingsActions` |
| `ViewsFeature` | `AttemptFeature` | `IAttemptActions` |
| `ViewsFeature` | `MediaFeature` | `IMediaActions` |
| `ViewsFeature` | `RecordCardFeature` | `IRecordCardActions` |

Таблица фич: за что отвечает, размер, свои швы (в скобках — число членов), чужие поверхности, кто создаёт.

| Фича | Отвечает за | Строк кода | Реализует | Хост: окно реализует | Показ: вид реализует | Зовёт фичи | Создаёт |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `AttemptFeature` | ход одной попытки: пуск, пауза, отсчёт, ожидание начальной позы, поза остановки, итоги, показ; владелец флагов хода | 1222 | `IAttemptActions` (15) | `IAttemptHost` (52) | `IAttemptView` (40) | `HistoryFeature`, `LoginFeature`, `MediaFeature`, `RecordCardFeature`, `SceneFeature`, `ViewsFeature` | `MainWindow.Play` |
| `HistoryFeature` | история попыток профиля, рекомендации и советчик | 356 | `IHistoryActions` (5) | `IHistoryHost` (17) | `IHistoryView` (5) | `RecordCardFeature`, `SceneCheckFeature`, `SceneSetupFeature` | `MainWindow.Advisor` |
| `LoginFeature` | вход: выбор профиля, ритуал «три счёта», вход вдвоём, возврат в начало | 833 | `ILoginActions` (4) | `ILoginHost` (46) | `ILoginView` (18) | `ProfilesFeature`, `SceneCheckFeature` | `MainWindow.Login` |
| `MediaFeature` | носители: видео, музыка, звук скорости; режим показа записи | 370 | `IMediaActions` (9) | `IMediaHost` (39) | `IMediaView` (4) | `AttemptFeature`, `HistoryFeature`, `LoginFeature`, `RecordCardFeature` | `MainWindow.Media` |
| `ProfilesFeature` | профили: список, выбор, создание, удаление, применение мерок | 169 | `IProfilesActions` (3) | `IProfilesHost` (1) | `IProfilesView` (4) | `AttemptFeature`, `HistoryFeature`, `LoginFeature`, `RecordCardFeature`, `TutorialFeature` | `MainWindow.Profiles` |
| `RecordCardFeature` | карточка записи и каталог: загрузка записи, старт из карточки, предложение показа, выход в библиотеку | 394 | `IRecordCardActions` (3) | `IRecordCardHost` (51) | `IRecordCardView` (4), `IRecordCardGameView` (4) | `AttemptFeature`, `HistoryFeature`, `LoginFeature`, `MediaFeature`, `ViewsFeature` | `MainWindow.Card` |
| `SceneCheckFeature` | быстрая проверка сцены тремя точками | 256 | `ISceneCheckActions` (5) | `ISceneCheckHost` (12) | `ISceneCheckView` (13) | — | `MainWindow.SceneCheck` |
| `SceneFeature` | сцена в окне: параметры сцены, живая 3D сцена, образцы пола | 187 | `ISceneActions` (2) | `ISceneHost` (13) | `ISceneView` (4) | — | `MainWindow.Scene3d` |
| `SceneSetupFeature` | полная настройка сцены по шагам и местам | 610 | `ISceneSetupActions` (2) | `ISceneSetupHost` (36) | `ISceneSetupView` (16) | `SceneCheckFeature` | `MainWindow.SceneSetup` |
| `SettingsFeature` | настройки игры: применение настройки, включатели способов, оформление окна | 300 | `ISettingsActions` (1) | `ISettingsHost` (25) | `ISettingsView` (4) | `RecordCardFeature` | `MainWindow.Settings` |
| `TutorialFeature` | обучение жестам: план шагов по включателям, зачёт шагов | 252 | `ITutorialActions` (2) | `ITutorialHost` (8) | `ITutorialView` (8) | `ProfilesFeature`, `SceneCheckFeature`, `SettingsFeature` | `MainWindow.Tutorial` |
| `ViewsFeature` | ракурсы и виды: кольцо ракурсов, второй вид, смена и восстановление после смены записи | 460 | `IViewsActions` (5) | `IViewsHost` (39) | `IViewsView` (2), `IViewsPreGameView` (3) | `AttemptFeature`, `MediaFeature`, `RecordCardFeature` | `MainWindow.Views` |

## 3. Швы (интерфейсы)

Всего интерфейсов в области карты: 44. «Реализаций в тестах» — сколько классов-заглушек в `tests/DanceLab.View.Tests` реализуют шов. «Зовут изнутри окна» — части проверки и снимков, которые обращаются к шову будучи частями того же класса окна.

| Интерфейс | Роль | Членов | Реализует | Потребители | Зовут изнутри окна | Реализаций в тестах |
| --- | --- | --- | --- | --- | --- | --- |
| `IGameChecks` | поверхность проверок и снимков | 6 | `MainWindow` в `MainWindow.Input.cs` | — | `Regression/GameChecks` | 0 |
| `IAttemptActions` | поверхность действий: чужие фичи зовут эту фичу | 15 | `AttemptFeature` | `MediaFeature`, `ProfilesFeature`, `RecordCardFeature`, `ViewsFeature`, `MainWindow.Play` | — | 4 |
| `IAttemptBody` | прочий шов | 21 | `MainWindow.AttemptBodyForward` | `AttemptFeature` | — | 1 |
| `IAttemptClock` | адаптер часов окна | 2 | `MainWindow.AttemptClockForward` | `AttemptFeature` | — | 1 |
| `IAttemptDuoRun` | адаптер игрока пары | 5 | `MainWindow.AttemptDuoRunForward` | `AttemptFeature` | — | 1 |
| `IAttemptHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 52 | `MainWindow` в `MainWindow.Play.cs` | `AttemptFeature` | — | 1 |
| `IAttemptView` | поверхность показа: фича показывает, реализует вид | 40 | `GameChrome` в `GameChrome.Attempt.cs` | `AttemptFeature` | — | 1 |
| `IHistoryActions` | поверхность действий: чужие фичи зовут эту фичу | 5 | `HistoryFeature` | `AttemptFeature`, `MediaFeature`, `ProfilesFeature`, `RecordCardFeature` | — | 4 |
| `IHistoryHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 17 | `MainWindow` в `MainWindow.Advisor.cs` | `HistoryFeature` | — | 1 |
| `IHistoryView` | поверхность показа: фича показывает, реализует вид | 5 | `PreGameChrome` в `PreGameChrome.Profiles.cs` | `HistoryFeature` | — | 1 |
| `ILoginActions` | поверхность действий: чужие фичи зовут эту фичу | 4 | `LoginFeature` | `AttemptFeature`, `MediaFeature`, `ProfilesFeature`, `RecordCardFeature` | — | 4 |
| `ILoginHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 46 | `MainWindow` в `MainWindow.Login.cs` | `LoginFeature` | — | 1 |
| `ILoginView` | поверхность показа: фича показывает, реализует вид | 18 | `PreGameChrome` в `PreGameChrome.Login.cs` | `LoginFeature` | — | 1 |
| `IMediaActions` | поверхность действий: чужие фичи зовут эту фичу | 9 | `MediaFeature` | `AttemptFeature`, `RecordCardFeature`, `ViewsFeature` | — | 3 |
| `IMediaHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 39 | `MainWindow` в `MainWindow.Media.cs` | `MediaFeature` | — | 1 |
| `IMediaView` | поверхность показа: фича показывает, реализует вид | 4 | `GameChrome` в `GameChrome.Media.cs` | `MediaFeature` | — | 1 |
| `IProfilesActions` | поверхность действий: чужие фичи зовут эту фичу | 3 | `ProfilesFeature` | `LoginFeature`, `TutorialFeature` | — | 2 |
| `IProfilesHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 1 | `MainWindow` в `MainWindow.Profiles.cs` | `ProfilesFeature` | — | 1 |
| `IProfilesView` | поверхность показа: фича показывает, реализует вид | 4 | `PreGameChrome` в `PreGameChrome.Profiles.cs` | `ProfilesFeature` | — | 1 |
| `IRecordCardActions` | поверхность действий: чужие фичи зовут эту фичу | 3 | `RecordCardFeature` | `AttemptFeature`, `HistoryFeature`, `MediaFeature`, `ProfilesFeature`, `SettingsFeature`, `ViewsFeature` | — | 6 |
| `IRecordCardClock` | адаптер часов окна | 2 | `MainWindow.ClockForward` | `RecordCardFeature` | — | 1 |
| `IRecordCardDuoRun` | адаптер игрока пары | 5 | `MainWindow.DuoRunForward` | `HistoryFeature`, `RecordCardFeature`, `MainWindow.Advisor` | — | 1 |
| `IRecordCardGameView` | поверхность показа: фича показывает, реализует вид | 4 | `GameChrome` в `GameChrome.RecordCard.cs` | `RecordCardFeature` | — | 1 |
| `IRecordCardHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 51 | `MainWindow` в `MainWindow.Card.cs` | `RecordCardFeature` | — | 1 |
| `IRecordCardView` | поверхность показа: фича показывает, реализует вид | 4 | `PreGameChrome` в `PreGameChrome.Card.cs` | `RecordCardFeature` | — | 1 |
| `ISceneActions` | поверхность действий: чужие фичи зовут эту фичу | 2 | `SceneFeature` | `AttemptFeature` | — | 1 |
| `ISceneCheckActions` | поверхность действий: чужие фичи зовут эту фичу | 5 | `SceneCheckFeature` | `HistoryFeature`, `LoginFeature`, `SceneSetupFeature`, `TutorialFeature` | — | 4 |
| `ISceneCheckHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 12 | `MainWindow` в `MainWindow.SceneCheck.cs` | `SceneCheckFeature` | — | 1 |
| `ISceneCheckView` | поверхность показа: фича показывает, реализует вид | 13 | `PreGameChrome` в `PreGameChrome.SceneCheck.cs` | `SceneCheckFeature` | — | 1 |
| `ISceneHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 13 | `MainWindow` в `MainWindow.Scene3d.cs` | `SceneFeature` | — | 1 |
| `ISceneSetupActions` | поверхность действий: чужие фичи зовут эту фичу | 2 | `SceneSetupFeature` | `HistoryFeature` | — | 1 |
| `ISceneSetupHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 36 | `MainWindow` в `MainWindow.SceneSetup.cs` | `SceneSetupFeature` | — | 1 |
| `ISceneSetupView` | поверхность показа: фича показывает, реализует вид | 16 | `PreGameChrome` в `PreGameChrome.SceneParams.cs` | `SceneSetupFeature` | — | 1 |
| `ISceneView` | поверхность показа: фича показывает, реализует вид | 4 | `MainWindow` в `MainWindow.Scene3d.cs` | `SceneFeature` | — | 1 |
| `ISettingsActions` | поверхность действий: чужие фичи зовут эту фичу | 1 | `SettingsFeature` | `TutorialFeature` | — | 1 |
| `ISettingsHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 25 | `MainWindow` в `MainWindow.Settings.cs` | `SettingsFeature` | — | 1 |
| `ISettingsView` | поверхность показа: фича показывает, реализует вид | 4 | `PreGameChrome` в `PreGameChrome.Settings.cs` | `SettingsFeature` | — | 1 |
| `ITutorialActions` | поверхность действий: чужие фичи зовут эту фичу | 2 | `TutorialFeature` | `ProfilesFeature` | — | 1 |
| `ITutorialHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 8 | `MainWindow` в `MainWindow.Tutorial.cs` | `TutorialFeature` | — | 1 |
| `ITutorialView` | поверхность показа: фича показывает, реализует вид | 8 | `PreGameChrome` в `PreGameChrome.Tutorial.cs` | `TutorialFeature` | — | 1 |
| `IViewsActions` | поверхность действий: чужие фичи зовут эту фичу | 5 | `ViewsFeature` | `AttemptFeature`, `RecordCardFeature` | — | 2 |
| `IViewsHost` | поверхность окна: фича читает общее состояние окна (временная, сужается) | 39 | `MainWindow` в `MainWindow.Views.cs` | `ViewsFeature` | — | 1 |
| `IViewsPreGameView` | поверхность показа: фича показывает, реализует вид | 3 | `PreGameChrome` в `PreGameChrome.Camera.cs` | `ViewsFeature` | — | 1 |
| `IViewsView` | поверхность показа: фича показывает, реализует вид | 2 | `GameChrome` в `GameChrome.Views.cs` | `ViewsFeature` | — | 1 |

Самые широкие швы (больше членов — труднее подставить и проверить):

| Интерфейс | Членов | Реализует | Потребители |
| --- | --- | --- | --- |
| `IAttemptHost` | 52 | `MainWindow` в `MainWindow.Play.cs` | `AttemptFeature` |
| `IRecordCardHost` | 51 | `MainWindow` в `MainWindow.Card.cs` | `RecordCardFeature` |
| `ILoginHost` | 46 | `MainWindow` в `MainWindow.Login.cs` | `LoginFeature` |
| `IAttemptView` | 40 | `GameChrome` в `GameChrome.Attempt.cs` | `AttemptFeature` |
| `IMediaHost` | 39 | `MainWindow` в `MainWindow.Media.cs` | `MediaFeature` |
| `IViewsHost` | 39 | `MainWindow` в `MainWindow.Views.cs` | `ViewsFeature` |
| `ISceneSetupHost` | 36 | `MainWindow` в `MainWindow.SceneSetup.cs` | `SceneSetupFeature` |
| `ISettingsHost` | 25 | `MainWindow` в `MainWindow.Settings.cs` | `SettingsFeature` |
| `IAttemptBody` | 21 | `MainWindow.AttemptBodyForward` | `AttemptFeature` |
| `ILoginView` | 18 | `PreGameChrome` в `PreGameChrome.Login.cs` | `LoginFeature` |

## 4. Классы: за что отвечает, где используется

Типы верхнего уровня по слоям, по убыванию размера. «Строк кода» — тело типа без вложенных типов. «Используют» — части (файлы или их группы), которые зовут тип, кроме его собственных файлов. «Создаёт» — где стоит `new Тип`.

### Слой «Окно»

| Тип | Отвечает за | Строк кода | Файлы | Реализует | Используют | Создаёт |
| --- | --- | --- | --- | --- | --- | --- |
| `MainWindow` | сборка частей: создаёт фичи, виды, устройства, вход; соединяет их; тики; реализует поверхности окон для фич и поверхность проверок; в нём же частями лежат неперенесённые области и код проверок; из них 12963 строки кода — в файлах проверок и снимков | 11919 | `MainWindow.Advisor.cs`, `MainWindow.Capture.cs`, `MainWindow.Card.cs`, `MainWindow.cs` и ещё 28 | `IHistoryHost`, `IRecordCardHost`, `IGameChecks`, `ILoginHost`, `IMediaHost`, `IAttemptHost`, `IProfilesHost`, `ISceneHost`, `ISceneView` и ещё 5 | `Program` | `Program` |
| `Options` | параметры запуска и общего состояния сеанса (читают все слои) | 317 | `Program.cs` | — | `AttemptFeature`, `HistoryFeature`, `LoginFeature`, `MediaFeature`, `RecordCardFeature`, `TutorialFeature`, `MainWindow.Advisor`, `MainWindow.Card`, `MainWindow` и ещё 5 | `Program` |
| `Program` | точка входа приложения: разбор ключей запуска, создание окна, режимы без окна | 316 | `Program.cs` | — | — | — |

### Слой «Виды»

| Тип | Отвечает за | Строк кода | Файлы | Реализует | Используют | Создаёт |
| --- | --- | --- | --- | --- | --- | --- |
| `PreGameChrome` | вид до игры: раскладка экранов, показ состояния, объявление команд элементов | 5862 | `PreGameChrome.Camera.cs`, `PreGameChrome.Card.cs`, `PreGameChrome.cs`, `PreGameChrome.Header.cs` и ещё 11 | `IViewsPreGameView`, `IRecordCardView`, `ILoginView`, `IProfilesView`, `IHistoryView`, `ISceneCheckView`, `ISceneSetupView`, `ISettingsView`, `ITutorialView` | `RecordCardFeature`, `SceneSetupFeature`, `SettingsFeature`, `GameChrome`, `MainWindow`, `MainWindow.Input`, `MainWindow.Settings`, `MainWindow.Solver`, `Regression/PreGameRegression` и ещё 1 | `MainWindow` |
| `GameChrome` | вид игрового экрана: раскладка, показ состояния попытки, объявление команд элементов | 1487 | `GameChrome.Attempt.cs`, `GameChrome.cs`, `GameChrome.Media.cs`, `GameChrome.NoButton.cs` и ещё 2 | `IAttemptView`, `IMediaView`, `IRecordCardGameView`, `IViewsView` | `AttemptFeature`, `MediaFeature`, `MainWindow`, `MainWindow.Input`, `Regression/UiRegression` | `MainWindow` |
| `GhostCanvas` | Сцена призраков 3D: мир поворачивается вокруг вертикали на -CameraYawRad матрицей 3x3, затем камера на D метров на высоте центра сцены с перспектив… (из комментария класса) | 767 | `GhostCanvas.cs` | — | `RecordCardFeature`, `ViewsFeature`, `GameChrome.Attempt`, `MainWindow.Card`, `MainWindow`, `MainWindow.Duo`, `MainWindow.Views`, `PreGameChrome`, `PreGameChrome.Login` и ещё 1 | `MainWindow` |
| `SceneCanvas` | Сцена сенсора: скелеты всех людей палками одним проходом OnRender, без WPF Shape на кадр. Вид спереди или сверху — флаг в конструкторе. Кости парам… (из комментария класса) | 715 | `SceneCanvas.cs` | — | `SceneFeature`, `SceneSetupFeature`, `MainWindow`, `MainWindow.Scene3d`, `PreGameChrome`, `PreGameChrome.Scene` | `MainWindow`, `PreGameChrome` |
| `GameStyle` | Игровая палитра и фабрики элементов HUD. (из комментария класса) | 202 | `GameChrome.cs` | — | `GameChrome.NoButton`, `GestureOverlay`, `MainWindow`, `MainWindow.Input`, `PageIndicator`, `PreGameChrome.Card`, `PreGameChrome`, `PreGameChrome.Header`, `PreGameChrome.Login` и ещё 10 | — |
| `CameraRowsBuilder` | Общий построитель экранов ракурсов. (из комментария класса) | 149 | `PreGameChrome.cs` | — | `GameChrome`, `PreGameChrome.Camera` | — |
| `PageIndicator` | Индикатор листания у края. (из комментария класса) | 149 | `PageIndicator.cs` | — | `GameChrome`, `PreGameChrome` | `GameChrome`, `PreGameChrome` |
| `GestureOverlay` | слой жестового курсора: курсор, ореолы целей, заполнение удержания | 135 | `GestureOverlay.cs` | — | `MainWindow` | `MainWindow` |
| `StatsTable` | Таблица показателей по набору записей. (из комментария класса) | 105 | `StatsTable.cs` | — | `MainWindow.Startup`, `Program` | — |
| `GhostLengths` (struct) | Длины костей и тулова для отрисовки призрака, метры. (из комментария класса) | 39 | `GhostCanvas.cs` | — | `AttemptFeature`, `RecordCardFeature`, `GameChrome.Attempt`, `MainWindow.Card`, `MainWindow`, `PreGameChrome`, `PreGameChrome.Login` | — |
| `GhostVec` (struct) | Точка скелета призрака в мировых метрах. (из комментария класса) | 31 | `GhostCanvas.cs` | — | `MainWindow.Duo` | `GhostCanvas` |
| `PlayArea` | Игровая площадь по "Считалке". (из комментария класса) | 13 | `PreGameChrome.cs` | — | `SettingsFeature`, `Regression/DuoRegression` | — |
| `UiMode` (enum) | Режим оформления окна пробного плеера. (из комментария класса) | 5 | `GameChrome.cs` | — | `AttemptFeature`, `HistoryFeature`, `LoginFeature`, `MediaFeature`, `RecordCardFeature`, `SettingsFeature`, `TutorialFeature`, `ViewsFeature`, `Input/GestureInput` и ещё 17 | — |

### Слой «Проверки и снимки»

| Тип | Отвечает за | Строк кода | Файлы | Реализует | Используют | Создаёт |
| --- | --- | --- | --- | --- | --- | --- |
| `FrameScan` | Прогон кадрирования по всей длине записей без окна. (из комментария класса) | 189 | `FrameScan.cs` | — | `Program` | — |
| `StopPoseScan` | Измерение позы остановки в эталонах, без окна и без сенсора. (из комментария класса) | 132 | `StopPoseScan.cs` | — | `Program` | — |
| `StillScan` | Измерение "неподвижный игрок по всему каталогу". (из комментария класса) | 128 | `StillScan.cs` | — | `Program` | — |
| `RegressionLog` | Журнал регрессии: каждая строка с отметкой [HH:mm:ss.fff] сразу дописывается в конец файла под замком экземпляра, чтобы след прогона пережил зависа… (из комментария класса) | 60 | `RegressionLog.cs` | — | `Regression/CaptureRegression`, `Regression/CatalogRegression`, `Regression/DuoRegression`, `Regression/MediaRegression`, `Regression/MusicRegression`, `Regression/PreGameRegression`, `Regression/UiRegression` | `Regression/CaptureRegression`, `Regression/CatalogRegression`, `Regression/DuoRegression`, `Regression/MediaRegression` и ещё 3 |
| `CatalogScan` | Обход игрового каталога с ленивой загрузкой эталонов, общий для обоих замеров без окна. (из комментария класса) | 35 | `CatalogScan.cs` | — | `StillScan`, `StopPoseScan` | — |

### Слой «Переходники»

| Тип | Отвечает за | Строк кода | Файлы | Реализует | Используют | Создаёт |
| --- | --- | --- | --- | --- | --- | --- |
| `GestureController` | владелец жестового курсора: курсор, цели, ореолы, кивок и покачивание, удержание, строки журнала о курсоре | 489 | `GestureController.cs` | — | `SettingsFeature`, `TutorialFeature`, `Input/GestureInput`, `MainWindow`, `MainWindow.Settings` | `MainWindow` |
| `CursorMetrics` | Честные метрики курсора в градусах по последовательности кадров жестов. (из комментария класса) | 255 | `CursorMetrics.cs` | — | `Regression/CaptureRegression` | `Regression/CaptureRegression` |
| `GestureInput` | перевод сигналов жестового курсора в команды | 96 | `Input/GestureInput.cs` | — | `MainWindow` | `MainWindow` |
| `VoiceInput` | перевод услышанных фраз в команды | 50 | `Input/VoiceInput.cs` | — | `MainWindow` | `MainWindow` |
| `FlowCoordinator` | проведение команды: автомат, действие таблицы, строка журнала перехода | 48 | `Flow/FlowCoordinator.cs` | — | `MainWindow` | `MainWindow` |
| `PointerInput` | перевод нажатий элементов мышью в команды | 41 | `Input/PointerInput.cs` | — | `MainWindow` | `MainWindow` |
| `UserInput` | единственный вход команд в игру (с маршалингом в поток интерфейса) | 37 | `Input/UserInput.cs` | — | `Input/GestureInput`, `Input/PointerInput`, `Input/VoiceInput`, `MainWindow` | `MainWindow` |
| `CursorFrameSample` (struct) | Кадр жестов для честных метрик курсора. (из комментария класса) | 29 | `CursorMetrics.cs` | — | `MainWindow`, `MainWindow.Solver`, `Regression/CaptureRegression` | `MainWindow.Solver` |
| `FlowActions` | реестр действий, которые называет таблица переходов | 29 | `Flow/FlowActions.cs` | — | `Flow/FlowCoordinator`, `MainWindow` | `MainWindow` |
| `FlowDecl` | Присоединённые свойства "какая команда объявлена на элементе". (из комментария класса) | 23 | `Input/FlowDecl.cs` | — | `GameChrome.NoButton`, `GestureController`, `Input/GestureInput`, `Input/PointerInput`, `PreGameChrome`, `PreGameChrome.Navigation`, `Regression/UiRegression` | — |
| `ElementLabels` | Подпись элемента для строк журнала. (из комментария класса) | 22 | `ElementLabels.cs` | — | `GestureController`, `MainWindow`, `MainWindow.Input`, `Regression/PreGameRegression` | — |
| `HeadAnswerTracker` | Смотритель головы одного места входа вдвоём. (из комментария класса) | 16 | `HeadAnswerTracker.cs` | — | `LoginFeature` | `LoginFeature` |
| `Gesture` | Действие элемента для жестов. (из комментария класса) | 13 | `Gesture.cs` | — | `GameChrome`, `GestureController`, `MainWindow.Input`, `PreGameChrome`, `PreGameChrome.Login`, `PreGameChrome.Profiles`, `PreGameChrome.Settings`, `PreGameChrome.Styles`, `Regression/PreGameRegression` | — |
| `GestureTarget` (struct) | Цель жеста: кнопка или элемент с прикреплённым действием; границы в координатах корня окна. (из комментария класса) | 10 | `GestureController.cs` | — | `GestureOverlay`, `MainWindow`, `MainWindow.Input`, `Regression/PreGameRegression` | `MainWindow`, `MainWindow.Input` |
| `InputOptions` | включатели источников ввода на сеанс | 6 | `Input/InputOptions.cs` | — | `SettingsFeature`, `Input/UserInput`, `MainWindow`, `MainWindow.Settings` | `MainWindow` |

### Слой «Фичи»

| Тип | Отвечает за | Строк кода | Файлы | Реализует | Используют | Создаёт |
| --- | --- | --- | --- | --- | --- | --- |
| `AttemptFeature` | ход одной попытки: пуск, пауза, отсчёт, ожидание начальной позы, поза остановки, итоги, показ; владелец флагов хода | 1222 | `Features/AttemptFeature.cs` | `IAttemptActions` | `MainWindow.Play` | `MainWindow.Play` |
| `LoginFeature` | вход: выбор профиля, ритуал «три счёта», вход вдвоём, возврат в начало | 833 | `Features/LoginFeature.cs` | `ILoginActions` | `MainWindow.Duo`, `MainWindow.Login` | `MainWindow.Login` |
| `SceneSetupFeature` | полная настройка сцены по шагам и местам | 610 | `Features/SceneSetupFeature.cs` | `ISceneSetupActions` | `MainWindow.SceneSetup` | `MainWindow.SceneSetup` |
| `ViewsFeature` | ракурсы и виды: кольцо ракурсов, второй вид, смена и восстановление после смены записи | 460 | `Features/ViewsFeature.cs` | `IViewsActions` | `MainWindow.Views` | `MainWindow.Views` |
| `RecordCardFeature` | карточка записи и каталог: загрузка записи, старт из карточки, предложение показа, выход в библиотеку | 394 | `Features/RecordCardFeature.cs` | `IRecordCardActions` | `MainWindow.Card` | `MainWindow.Card` |
| `MediaFeature` | носители: видео, музыка, звук скорости; режим показа записи | 370 | `Features/MediaFeature.cs` | `IMediaActions` | `MainWindow.Media` | `MainWindow.Media` |
| `HistoryFeature` | история попыток профиля, рекомендации и советчик | 356 | `Features/HistoryFeature.cs` | `IHistoryActions` | `MainWindow.Advisor` | `MainWindow.Advisor` |
| `SettingsFeature` | настройки игры: применение настройки, включатели способов, оформление окна | 300 | `Features/SettingsFeature.cs` | `ISettingsActions` | `MainWindow.Settings` | `MainWindow.Settings` |
| `SceneCheckFeature` | быстрая проверка сцены тремя точками | 256 | `Features/SceneCheckFeature.cs` | `ISceneCheckActions` | `MainWindow`, `MainWindow.SceneCheck` | `MainWindow.SceneCheck` |
| `TutorialFeature` | обучение жестам: план шагов по включателям, зачёт шагов | 252 | `Features/TutorialFeature.cs` | `ITutorialActions` | `MainWindow.Tutorial` | `MainWindow.Tutorial` |
| `SceneFeature` | сцена в окне: параметры сцены, живая 3D сцена, образцы пола | 187 | `Features/SceneFeature.cs` | `ISceneActions` | `MainWindow.Scene3d` | `MainWindow.Scene3d` |
| `ProfilesFeature` | профили: список, выбор, создание, удаление, применение мерок | 169 | `Features/ProfilesFeature.cs` | `IProfilesActions` | `MainWindow.Profiles` | `MainWindow.Profiles` |
| `SceneSetupShowAccept` | Приём показа на точку полной настройки сцены. (из комментария класса) | 73 | `SceneSetupShowAccept.cs` | — | `SceneCheckFeature`, `SceneSetupFeature`, `SettingsFeature`, `MainWindow`, `MainWindow.Settings` | — |
| `SceneSetupStage` (enum) | Этапы полной настройки сцены. (из комментария класса) | 10 | `Features/SceneSetupFeature.cs` | — | `MainWindow`, `MainWindow.Input`, `MainWindow.Journal`, `MainWindow.SceneSetup`, `MainWindow.Solver`, `Regression/PreGameRegression` | — |
| `SceneSetupPlace` (enum) | Места круга настройки. (из комментария класса) | 6 | `Features/SceneSetupFeature.cs` | — | `MainWindow`, `MainWindow.SceneSetup`, `MainWindow.Solver`, `MainWindow.Startup`, `Regression/PreGameRegression` | — |

### Слой «Устройства»

| Тип | Отвечает за | Строк кода | Файлы | Реализует | Используют | Создаёт |
| --- | --- | --- | --- | --- | --- | --- |
| `AdvisorClient` | Локальная модель для совета по тренировкам. (из комментария класса) | 492 | `AdvisorClient.cs` | — | `HistoryFeature`, `MainWindow.Advisor`, `MainWindow`, `Program` | `MainWindow`, `Program` |
| `SessionJournal` | запись журнала сеанса: строки, наблюдатели | 389 | `SessionJournal.cs` | — | `AttemptFeature`, `LoginFeature`, `ProfilesFeature`, `SceneCheckFeature`, `SceneSetupFeature`, `SettingsFeature`, `TutorialFeature`, `Flow/FlowCoordinator`, `GestureController` и ещё 5 | `SessionJournal` |
| `PlayerSession` | кадры сенсора: скелеты, углы лица игрока | 212 | `PlayerSession.cs` | — | `AttemptFeature`, `LoginFeature`, `SceneCheckFeature`, `SceneFeature`, `SceneSetupFeature`, `TutorialFeature`, `MainWindow.Capture`, `MainWindow`, `MainWindow.Login` и ещё 5 | `PlayerSession` |
| `RecordCatalog` | Каталог записей по файлу набора. (из комментария класса) | 198 | `RecordCatalog.cs` | — | `CatalogScan`, `RecordCardFeature`, `MainWindow.Startup`, `PreGameChrome.Navigation`, `PreGameChrome.Profiles`, `PreGameChrome.Styles`, `Regression/UiRegression`, `StatsTable`, `StillScan` | — |
| `VoiceController` | распознавание голосовых фраз (устройство) | 185 | `VoiceController.cs` | — | `SettingsFeature`, `Input/VoiceInput`, `MainWindow`, `MainWindow.Settings` | `MainWindow` |
| `JournalLine` | Одна строка журнала, прочитанная назад. (из комментария класса) | 155 | `SessionJournal.cs` | — | `Regression/DuoRegression`, `Regression/PreGameRegression`, `Regression/UiRegression` | `SessionJournal` |
| `RecordEntry` | Запись каталога: строка набора плюс эталон с показателями. (из комментария класса) | 94 | `RecordCatalog.cs` | — | `CatalogScan`, `HistoryFeature`, `MediaFeature`, `RecordCardFeature`, `ViewsFeature`, `MainWindow.Advisor`, `MainWindow.Card`, `MainWindow`, `MainWindow.Media` и ещё 6 | `RecordCatalog`, `StillScan` |
| `TrialData` | Разбор данных прогона, общий для окна и тура. (из комментария класса) | 79 | `TrialData.cs` | — | `FrameScan`, `MainWindow.Startup`, `Program` | — |
| `TutorialSpeaker` | Голос наставника обучения. (из комментария класса) | 44 | `TutorialSpeaker.cs` | — | `TutorialFeature` | `TutorialFeature` |
| `DemoHistory` | Демонстрационная история попыток. (из комментария класса) | 42 | `DemoHistory.cs` | — | `HistoryFeature`, `MediaFeature` | — |
| `DemoProfiles` | Демонстрационное хранилище профилей. (из комментария класса) | 21 | `DemoProfiles.cs` | — | `LoginFeature`, `MainWindow.Startup`, `Regression/CaptureRegression`, `Regression/DuoRegression`, `Regression/PreGameRegression` | — |
| `AdvisorAnswer` | Ответ модели на запрос совета. (из комментария класса) | 12 | `AdvisorClient.cs` | — | — | `AdvisorClient` |
| `VoiceStatus` (enum) | Состояние голосовых команд для индикатора шапки. (из комментария класса) | 8 | `VoiceController.cs` | — | `MainWindow.Input`, `MainWindow.Startup`, `PreGameChrome.Header` | — |
| `AdvisorStatus` (enum) | Состояние локальной модели для советов. (из комментария класса) | 7 | `AdvisorClient.cs` | — | `Program`, `Regression/PreGameRegression` | — |
| `MediaQuirks` | Чистая логика медиа-quirks MediaElement, вынесенная из MainWindow для юнит-тестов. (из комментария класса) | 6 | `MediaQuirks.cs` | — | `AttemptFeature`, `MediaFeature`, `ViewsFeature`, `Regression/MediaRegression` | — |

### Слой «Ядро: автомат»

| Тип | Отвечает за | Строк кода | Файлы | Реализует | Используют | Создаёт |
| --- | --- | --- | --- | --- | --- | --- |
| `PlayerFlow` | таблица переходов уровня экранов (данные, единый источник) | 170 | `Core/Flow/PlayerFlow.cs`, `Core/Flow/PlayerFlow.Play.cs`, `Core/Flow/PlayerFlow.Screens.cs` | — | `GameChrome.NoButton`, `MainWindow`, `PreGameChrome.Header` | — |
| `FlowMachine` | чистый автомат: применение таблицы переходов к состоянию | 28 | `Core/Flow/FlowMachine.cs` | — | `Flow/FlowCoordinator`, `MainWindow` | `MainWindow` |
| `PreGameScreen` (enum) | Экраны до трека: вход, главное меню, стиль, записи стиля, карточка записи, профиль, обучение; заглушки экранов сцены из главного меню. (из комментария класса) | 27 | `Core/Flow/Screens.cs` | — | `HistoryFeature`, `LoginFeature`, `ProfilesFeature`, `RecordCardFeature`, `SceneCheckFeature`, `SceneSetupFeature`, `TutorialFeature`, `MainWindow.Advisor`, `MainWindow` и ещё 26 | — |
| `CommandKind` (enum) | Вид команды игрока: "да", "нет", "назад", нажатие цели, старт, продолжить, сначала, к трекам, повтор, листание. (из комментария класса) | 14 | `Core/Flow/FlowModel.cs` | — | `Flow/FlowCoordinator`, `GameChrome.NoButton`, `Input/FlowDecl`, `Input/GestureInput`, `Input/PointerInput`, `Input/UserInput`, `PreGameChrome`, `PreGameChrome.Header`, `PreGameChrome.Navigation` и ещё 5 | — |
| `FlowSource` (enum) | Откуда пришла команда. (из комментария класса) | 8 | `Core/Flow/FlowModel.cs` | — | `Input/GestureInput`, `Input/PointerInput`, `Input/UserInput`, `Input/VoiceInput`, `MainWindow.Input` | — |
| `Stage` (enum) | Ступень окна: экраны до трека или игровой экран. (из комментария класса) | 5 | `Core/Flow/Screens.cs` | — | `AttemptFeature`, `LoginFeature`, `SceneSetupFeature`, `TutorialFeature`, `MainWindow`, `MainWindow.Input`, `MainWindow.Journal`, `MainWindow.Login`, `MainWindow.Play` и ещё 7 | — |

Вложенные типы (объявлены внутри других типов): 30. Главные из них: `MainWindow`.CaptureRegression (95), `GhostCanvas`.GhostJoints (31), `GhostCanvas`.GhostSkin (27), `MainWindow`.AttemptBodyForward (26), `MainWindow`.UserBody (24), `PreGameChrome`.BandItem (24), `MainWindow`.StopwatchLike (21), `PreGameChrome`.RootGrid (20), `MainWindow`.ClockForward (18), `MainWindow`.CaptureCursorSample (16), `StillScan`.Row (16).

## 5. Сборка и ход команды

Схема 3. Что создаёт окно.

```mermaid
flowchart LR
  nMainWindow["MainWindow"]
  nGameChrome[GameChrome]
  nMainWindow --> nGameChrome
  nGestureOverlay[GestureOverlay]
  nMainWindow --> nGestureOverlay
  nGhostCanvas[GhostCanvas]
  nMainWindow --> nGhostCanvas
  nPreGameChrome[PreGameChrome]
  nMainWindow --> nPreGameChrome
  nSceneCanvas[SceneCanvas]
  nMainWindow --> nSceneCanvas
  nFlowActions[FlowActions]
  nMainWindow --> nFlowActions
  nFlowCoordinator[FlowCoordinator]
  nMainWindow --> nFlowCoordinator
  nGestureController[GestureController]
  nMainWindow --> nGestureController
  nGestureInput[GestureInput]
  nMainWindow --> nGestureInput
  nGestureTarget[GestureTarget]
  nMainWindow --> nGestureTarget
  nInputOptions[InputOptions]
  nMainWindow --> nInputOptions
  nPointerInput[PointerInput]
  nMainWindow --> nPointerInput
  nUserInput[UserInput]
  nMainWindow --> nUserInput
  nVoiceInput[VoiceInput]
  nMainWindow --> nVoiceInput
  nAdvisorClient[AdvisorClient]
  nMainWindow --> nAdvisorClient
  nVoiceController[VoiceController]
  nMainWindow --> nVoiceController
  nFlowMachine[FlowMachine]
  nMainWindow --> nFlowMachine
```

| Слой | Что создаёт окно |
| --- | --- |
| Виды | `GameChrome`, `GestureOverlay`, `GhostCanvas`, `PreGameChrome`, `SceneCanvas` |
| Переходники | `FlowActions`, `FlowCoordinator`, `GestureController`, `GestureInput`, `GestureTarget`, `InputOptions`, `PointerInput`, `UserInput`, `VoiceInput` |
| Устройства | `AdvisorClient`, `VoiceController` |
| Ядро: автомат | `FlowMachine` |

Схема 4. Путь команды: источник → единый вход → проведение → действие фичи → показ.

```mermaid
flowchart LR
  nGestureInput[GestureInput]
  nVoiceInput[VoiceInput]
  nPointerInput[PointerInput]
  nUserInput[UserInput]
  nFlowCoordinator[FlowCoordinator]
  nFlowActions[FlowActions]
  nPlayerFlow[PlayerFlow]
  nFlowMachine[FlowMachine]
  nFlowDecl[FlowDecl]
  nGestureController[GestureController]
  nVoiceController[VoiceController]
  nGestureController --> nFlowDecl
  nFlowActions -->|действия регистрируют 0 фич| FS["Фичи"]
```

| Тип | Слой | Отвечает за | Кто использует |
| --- | --- | --- | --- |
| `GestureInput` | Переходники | перевод сигналов жестового курсора в команды | `MainWindow` |
| `VoiceInput` | Переходники | перевод услышанных фраз в команды | `MainWindow` |
| `PointerInput` | Переходники | перевод нажатий элементов мышью в команды | `MainWindow` |
| `UserInput` | Переходники | единственный вход команд в игру (с маршалингом в поток интерфейса) | `Input/GestureInput`, `Input/PointerInput`, `Input/VoiceInput`, `MainWindow` |
| `FlowCoordinator` | Переходники | проведение команды: автомат, действие таблицы, строка журнала перехода | `MainWindow` |
| `FlowActions` | Переходники | реестр действий, которые называет таблица переходов | `Flow/FlowCoordinator`, `MainWindow` |
| `PlayerFlow` | Ядро: автомат | таблица переходов уровня экранов (данные, единый источник) | `GameChrome.NoButton`, `MainWindow`, `PreGameChrome.Header` |
| `FlowMachine` | Ядро: автомат | чистый автомат: применение таблицы переходов к состоянию | `Flow/FlowCoordinator`, `MainWindow` |
| `FlowDecl` | Переходники | Присоединённые свойства "какая команда объявлена на элементе". | `GameChrome.NoButton`, `GestureController`, `Input/FlowDecl`, `Input/GestureInput`, `Input/PointerInput`, `PreGameChrome`, `PreGameChrome.Navigation`, `Regression/UiRegression` |
| `GestureController` | Переходники | владелец жестового курсора: курсор, цели, ореолы, кивок и покачивание, удержание, строки журнала о курсоре | `SettingsFeature`, `TutorialFeature`, `Input/GestureInput`, `MainWindow`, `MainWindow.Settings` |
| `VoiceController` | Устройства | распознавание голосовых фраз (устройство) | `SettingsFeature`, `Input/VoiceInput`, `MainWindow`, `MainWindow.Settings` |
Отдельного типа `KeyboardInput` из спеки в коде нет: клавиши обрабатывает окно.

## 6. Принципы SOLID: что воплощено и где долги

### S — у части одна ответственность

Воплощено: игра поделена на 12 фич, у каждой своя область и своё состояние (Attempt, History, Login, Media, Profiles, RecordCard, SceneCheck, Scene, SceneSetup, Settings, Tutorial, Views). Сквозные занятия имеют по одному владельцу: команды — `UserInput`, проведение — `FlowCoordinator`, жестовый курсор — `GestureController`, журнал — `SessionJournal`, смена состояния — `FlowMachine`, выбор игрока — `PlayerPicker`.

Долги: фичи длиннее 200 строк кода несут в одном классе несколько обязанностей — `AttemptFeature` (1222), `HistoryFeature` (356), `LoginFeature` (833), `MediaFeature` (370), `RecordCardFeature` (394), `SceneCheckFeature` (256), `SceneSetupFeature` (610), `SettingsFeature` (300), `TutorialFeature` (252), `ViewsFeature` (460). Самые большие типы области: `MainWindow` (11919), `PreGameChrome` (5862), `GameChrome` (1487), `AttemptFeature` (1222), `LoginFeature` (833), `GhostCanvas` (767), `SceneCanvas` (715), `SceneSetupFeature` (610). Дробление на сущности — задача T111f8.

### O — открыто к расширению, закрыто к правке

Воплощено: новое поведение — новая строка таблицы переходов `PlayerFlow` и новое действие в реестре `FlowActions`; существующие экраны не правятся. Новый источник команд — свой переходник и включатель в `InputOptions`.

Долги: регистрации действий таблицы разнесены — часть остаётся в файлах окна (задача T111f5d2 о кнопках с командами); события видов «окно решает, куда идти» снимаются по мере переноса (раздел «Виды» спеки).

### L — подстановка: потребителю всё равно, кто поставщик

Воплощено: фича работает с заглушками без окна. Поверхностей показа — 14, поверхностей действий — 12; у 14 и 12 из них есть заглушки в тестах. Поставщик подменяется целиком: окно, вид и фича реализуют шов, потребитель знает только шов.

Долги: швы без заглушек в тестах: —.

### I — узкие швы

Воплощено: у 12 поверхностей действий в среднем 4.7 члена; самые узкие: `ISettingsActions` (1), `ISceneActions` (2), `ISceneSetupActions` (2), `ITutorialActions` (2).

Долги: широкие швы — `IAttemptHost` (52), `IRecordCardHost` (51), `ILoginHost` (46), `IAttemptView` (40), `IMediaHost` (39). Поверхности окон `I<Имя>Host` временны по спеке: окно реализует 12 таких швов на 339 членов; они сужаются по мере выноса общих групп (флаги хода — уже у `AttemptFeature`, носители — у `MediaFeature`).

### D — зависеть от шва, не от конкретной части

Воплощено: направление зависимостей перевёрнуто там, где нужно: окно (внешнее) реализует 12 поверхностей окон, виды реализуют 14 поверхностей показа, фичи получают чужие поверхности отложенно (`Func<I<Имя>Actions>`), проверки меняют состояние игры только через `IGameChecks` (6 членов).

Долги: ссылок наружу — 63 (слои: Фичи → Виды, Проверки и снимки → Виды, Переходники → Виды, Фичи → Переходники, Проверки и снимки → Окно, Фичи → Окно), полный перечень в разделе 1. Главные группы: общие перечисления и параметры (`UiMode`, `GameStyle`, `Options`) объявлены в файлах окна и видов, а читаются фичами и переходниками; фичи зовут классы видов напрямую; код проверок — части класса окна и читает игру напрямую.

## 7. Размеры файлов по правилу владельца

Правило: рабочий файл — не больше 150–200 строк кода без комментариев; исключение — с записанным ответом на вопрос «необходимо ли?». Предел достигается дроблением на сущности, а не разрезанием класса на файлы.

Весь репозиторий (`tools/`, `src/`, `tests/`): файлов 320, из них до 150 строк — 154, от 151 до 200 — 34, длиннее 200 — 132.

| Область | Файлов | До 150 | 151–200 | Длиннее 200 |
| --- | --- | --- | --- | --- |
| Окно | 23 | 14 | 2 | 7 |
| Виды | 26 | 10 | 1 | 15 |
| Проверки и снимки | 16 | 4 | 3 | 9 |
| Переходники | 13 | 11 | 0 | 2 |
| Фичи | 13 | 1 | 1 | 11 |
| Устройства | 10 | 5 | 0 | 5 |
| Ядро: автомат | 6 | 6 | 0 | 0 |

Файлы области карты длиннее 200 строк кода: 49. Крупнейшие 40:

| Строк кода | Файл | Слой |
| --- | --- | --- |
| 3078 | `Regression/PreGameRegression.cs` | Проверки и снимки |
| 1670 | `PreGameChrome.cs` | Виды |
| 1535 | `GameChrome.cs` | Виды |
| 1395 | `Features/AttemptFeature.cs` | Фичи |
| 1342 | `MainWindow.cs` | Окно |
| 1093 | `Regression/DuoRegression.cs` | Проверки и снимки |
| 1024 | `Regression/UiRegression.cs` | Проверки и снимки |
| 944 | `Features/LoginFeature.cs` | Фичи |
| 916 | `GhostCanvas.cs` | Виды |
| 830 | `PreGameChrome.Profiles.cs` | Виды |
| 742 | `SceneCanvas.cs` | Виды |
| 735 | `MainWindow.Startup.cs` | Окно |
| 726 | `MainWindow.Input.cs` | Окно |
| 713 | `Regression/CatalogRegression.cs` | Проверки и снимки |
| 705 | `Features/SceneSetupFeature.cs` | Фичи |
| 663 | `Shots/GameShots.cs` | Проверки и снимки |
| 653 | `PreGameChrome.Login.cs` | Виды |
| 647 | `Program.cs` | Окно |
| 569 | `SessionJournal.cs` | Устройства |
| 535 | `Features/ViewsFeature.cs` | Фичи |
| 525 | `AdvisorClient.cs` | Устройства |
| 512 | `Features/RecordCardFeature.cs` | Фичи |
| 512 | `GestureController.cs` | Переходники |
| 509 | `PreGameChrome.Navigation.cs` | Виды |
| 506 | `Regression/MusicRegression.cs` | Проверки и снимки |
| 482 | `PreGameChrome.SceneParams.cs` | Виды |
| 471 | `MainWindow.Capture.cs` | Окно |
| 461 | `PreGameChrome.Card.cs` | Виды |
| 447 | `Features/MediaFeature.cs` | Фичи |
| 424 | `MainWindow.Duo.cs` | Окно |
| 412 | `Features/HistoryFeature.cs` | Фичи |
| 394 | `PreGameChrome.SceneSetup.cs` | Виды |
| 362 | `Features/SettingsFeature.cs` | Фичи |
| 325 | `Features/SceneCheckFeature.cs` | Фичи |
| 323 | `Regression/Drivers.cs` | Проверки и снимки |
| 305 | `PreGameChrome.Styles.cs` | Виды |
| 301 | `RecordCatalog.cs` | Устройства |
| 293 | `Features/TutorialFeature.cs` | Фичи |
| 292 | `CursorMetrics.cs` | Переходники |
| 266 | `Regression/CaptureRegression.cs` | Проверки и снимки |

Остальные 9 файлов области длиннее 200 строк — тем же счётчиком.

## 8. Что дальше по спеке

- T111f3: таблица состояний хода танца; состояние хода перестаёт изображаться флагами.
- T111f5d2: кнопки видов объявляют команды, регистрации действий уходят из файлов окна.
- T111f6: журнал переходов пишет автомат, наблюдатели-дубликаты снимаются.
- T111f8: дробление длинных файлов на сущности — перечень сущностей каждого крупного файла согласуется с владельцем до выноса; счётчик строк кода переносится в `tools/`.
- T111f7: финальный аудит архитектурным критиком по этой карте: нет ссылок наружу, по одному владельцу на занятие, размеры.

