# T111f8n: разборка LayoutFitsTests.cs по группам экранов

## Ход работы

- 21:48 — задача получена, отчётный файл создан; прочитан исходник
  `tests/DanceLab.View.Tests/LayoutFitsTests.cs` (2524 строки, 56 фактов — инвентаризация
  по группам совпала с брифом); проверено: внешних ссылок на класс `LayoutFitsTests` в
  коде нет (только упоминания в комментариях чужих файлов).
- 21:58 — разборка выполнена скриптом `.pm/split.cjs`: блоки строк оригинала переносятся
  дословно, правки только разрешённые (`private`→`internal`, `private const`→`internal const`,
  вложенные типы `TargetInfo`/`Layout` переименованы в `LayoutFitsTargetInfo`/`LayoutFitsLayout`
  на уровне пространства имён); 24 новых файла, оригинал удалён; `LayoutFitsAsserts` превысил
  лимит 200 (210 строк кода) — форматирование сообщений (DescribeTarget, Format, FormatNumber,
  Separation) вынесено в `LayoutFitsFormat.cs` (скрипт `.pm/moveformat.cjs`); сверка имён
  фактов (`.pm/check.cjs`): оригинал 56, новых 56, недостающих 0, лишних 0, дублей 0;
  сборка решения — 0 ошибок, 0 предупреждений; тесты решения одним вызовом — не пройдено 0
  (Core 569, Capture 57, View 694, Voice 10 — как ожидалось).

## Итог

Задача выполнена полностью. Код продукта (`src/`, `tools/`) не тронут, спеки не тронуты,
коммитов нет. Регрессии с окном не запускались (по брифу).

### Файлы: инфраструктура (лимит 200 строк кода)

| Файл | Строк кода | Что в нём |
|---|---|---|
| LayoutFitsScreen.cs | 183 | шапка-описание подхода (комментарий), константы RootWidth/RootHeight/NarrowRootWidth, BuildScreen (два перегруза), CaptureSceneScreens, Arrange, ChildrenOf, Descendants, VisibleToRoot, ClassifyTargetRow, RootRowOf |
| LayoutFitsTargets.cs | 186 | MeasureTargets, CollectTargets (два), DescribeElement, RectOfText, FontSizeOfText, DescribeTightest |
| LayoutFitsLayout.cs | 92 | бывшие вложенные типы: `internal sealed class LayoutFitsTargetInfo` и `internal sealed class LayoutFitsLayout` (уровень пространства имён) |
| LayoutFitsAsserts.cs | 190 | Eps, AssertFieldFits, AppendFieldCollisionProblems, AssertPlates, AppendPlateRuleProblems, AssertPlateCenters, AppendPlateCenterProblems, AppendNoButtonProblems, AssertScaleRule, AssertTutorialStepFits, ShowTutorialStep |
| LayoutFitsFormat.cs | 43 | DescribeTarget, Format, FormatNumber, Separation (выделено из asserts по лимиту 200) |
| LayoutFitsProfilesData.cs | 97 | DemoProfilesInto, PagedProfilesInto, ShortHistory, DemoHistoryInto, DanceRefsInto, DanceRefCardTitle, RecommendationsInto, ManyRecommendationsInto |
| LayoutFitsCatalogData.cs | 163 | CardSeq, GameCatalogInto, DemoScene, CatalogIntoStyles, CatalogIntoRecords, RecordCardInto, CameraScreenInto, ViewsScreenInto, AllNinePositions, TakesOf, NarrowScreens |
| LayoutFitsPages.cs | 60 | TurnStylesForward, TurnStylesForwardTwice, TurnRowForward, TurnRowForwardTwice, ClickRowButton, FindRowButton |

### Файлы: факты по группам экранов (лимит 150 строк кода)

| Группа | Файл | Строк кода | Фактов было/стало |
|---|---|---|---|
| Вход, жесты выключены | LayoutFitsLoginTests.cs | 47 | 1/1 |
| Меню | LayoutFitsMenuTests.cs | 65 | 3/3 |
| «Стиль» | LayoutFitsStylesTests.cs | 62 | 4/4 |
| «Записи» | LayoutFitsRecordsTests.cs | 61 | 4/4 |
| Настройка сцены | LayoutFitsSceneSetupTests.cs | 116 | 4/4 |
| 3D-сцена | LayoutFitsSceneTests.cs | 94 | 4/4 |
| Проверка сцены | LayoutFitsSceneCheckTests.cs | 89 | 2/2 |
| Параметры сцены | LayoutFitsSceneParamsTests.cs | 130 | 3/3 |
| Ожидание позы игрового экрана | LayoutFitsStartGateTests.cs | 58 | 1/1 |
| Карточка записи | LayoutFitsRecordCardTests.cs | 68 | 4/4 |
| Экран «Ракурс» | LayoutFitsCameraTests.cs | 76 | 3/3 |
| «Ракурсы эталона» | LayoutFitsViewsTests.cs | 56 | 2/2 |
| Режим показа | LayoutFitsPreviewTests.cs | 74 | 2/2 |
| Узкое окно 990 | LayoutFitsNarrowTests.cs | 58 | 1/1 |
| Профили, история, рекомендации, мерки | LayoutFitsProfilesTests.cs (профили) + LayoutFitsHistoryTests.cs (история, «Что потренировать», «Мерки») | 131 + 116 | 14 = 7/7 + 7/7 |
| Обучение | LayoutFitsTutorialTests.cs | 56 | 4/4 |
| Итого | 17 файлов фактов | | 56/56 |

Оригинальный `LayoutFitsTests.cs` удалён (по брифу, п. 4).

### Сверка имён фактов

Скриптом `.pm/check.cjs` против `git show HEAD:tests/DanceLab.View.Tests/LayoutFitsTests.cs`:
оригинал 56 имён, в новых файлах 56, недостающих 0, лишних 0, дублей 0. Имена фактов и их
число не изменились; число тестов View в прогоне — 694, как до разборки.

### Сборка и тесты (копия C:/work/dancelab-wt/fits1)

- `dotnet build C:/work/dancelab-wt/fits1/DanceLab.sln -v q -nologo -p:NuitrackNet=...` —
  «Сборка успешно завершена. Предупреждений: 0, Ошибок: 0».
- `dotnet test C:/work/dancelab-wt/fits1/DanceLab.sln -p:NuitrackNet=...` (одним вызовом):
  Core — не пройдено 0, пройдено 567, пропущено 2, всего 569; Capture — не пройдено 0,
  пройдено 57, всего 57; View — не пройдено 0, пройдено 694, всего 694; Voice — не пройдено
  0, пройдено 9, пропущено 1, всего 10. Совпадает с ожиданием на старте (не пройдено 0).

### Отступления от проекта и примечания

1. `LayoutFitsData` разделён на два файла — `LayoutFitsProfilesData` (профили, история,
   рекомендации) и `LayoutFitsCatalogData` (каталог, сцена, карточка, ракурсы, узкое окно):
   один файл вышел бы 222 строки кода (лимит 200); деление — по предложению брифа.
2. Типы `TargetInfo`/`Layout` — выбран вариант «уровень пространства имён» с именами
   `LayoutFitsTargetInfo` и `LayoutFitsLayout`; вынесены в отдельный файл
   `LayoutFitsLayout.cs`, потому что `LayoutFitsTargets` с типами внутри превысил бы 200.
3. Помощники, не названные в перечнях брифа, размещены по смыслу: `CatalogIntoStyles`,
   `CatalogIntoRecords`, `DanceRefCardTitle` — в CatalogData; `ShowTutorialStep` — в Asserts
   рядом с единственным потребителем `AssertTutorialStepFits`; `DescribeTightest` — в Targets
   (используется только `MeasureTargets`); `AppendPlateCenterProblems` — в Asserts (часть
   правила плашек, зовётся `AssertPlateCenters` и `AppendPlateRuleProblems`).
4. Константы перенесены к потребителям: RootWidth/RootHeight/NarrowRootWidth — Screen,
   Eps — Asserts, CardSeq — CatalogData.
5. Обращения к бывшим членам класса правлены только через `using static` (в файлах фактов —
   на все шесть инфраструктурных классов; инфраструктурные классы ссылаются друг на друга
   тем же способом); тела фактов и помощников перенесены слово в слово.
6. `ClickRowButton` в оригинале не вызывался ни одним фактом (проверено по HEAD) — перенесён
   как был, в `LayoutFitsPages.cs`; предупреждений сборки это не даёт.
7. Упоминания «LayoutFitsTests» в комментариях чужих файлов (LayoutBandTests.cs,
   PlayArea.cs и др.) не трогались — эти файлы вне списка брифа.

## Поправки ведущего (21.12.2026, по отчёту критика партии 25 — critic-night25.md)

- В прежнем файле было 2524 строки (git numstat 0/2524); в отчёте было «2525» — исправлено.
- LayoutFitsViewsTests.cs: по правилу счёта чек-листа (убрать пустые строки и строки-комментарии) — 57 строк кода, в таблице 56 (способ счёта исполнителя); предел 150 соблюдён. В остальных 24 файлах числа отчёта совпали с замером критика.
- Все пункты чек-листа ведущего подтверждены; перенесённые тела — 21 из 21 сверены критиком построчно.
