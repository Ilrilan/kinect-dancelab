# T111f8sl31: разбор tools/player_trial/PreGameChrome.SceneCheck.cs на сущности

Дата: 25.12.2026. Копия: C:/work/dancelab-wt/sl31-pgscenecheck (ветка sl31-pgscenecheck).
Брифы: общий .pm/briefs/task-split-common.md, частный .pm/briefs/split/T111f8sl31.md.

## Что реально в файле

241 строк кода, 334 строки всего: часть класса PreGameChrome (implements ISceneCheckView),
экран быстрой проверки сцены. Блок T111f8pg (строки 289-331, перенесённые поля) не трогается.

| Часть | Строки (с коммент.) | Код, строк | Суть, кто читает |
|---|---|---|---|
| Свойства регрессии: SceneCheckRoot, SceneCheckCounterText, SceneCheckResultText, SceneCheckLaterButton, SceneCheckNoScreen, SceneCheckOverTolerance, SceneCheckSetupButton | 30-46 | 8 | публичная поверхность, читают тесты раскладки и регрессии |
| SceneCheckViewRect() | 49-60 | 10 | rect макета в координатах корня, fallback Rect.Empty; читают SceneCheckFeature.cs (284), LayoutFitsScreen.cs (168), LayoutBandSceneTests.Helpers.cs (92) |
| SetSceneCheck / SetSceneCheckNoScreen / SetSceneCheckHold / SetSceneCheckOverTolerance / SetSceneCheckPoint | 61-118 | 36 | реализация ISceneCheckView; Set* вызывают SceneCheckFeature.cs |
| ApplySceneCheckPoint + ApplySceneCheckRing | 119-180 | 52 | позиция точки и дуга кольца на макете |
| UpdateSceneCheckMockSize | 181-197 | 13 | рамка 16:9 по области хоста; вызывается из PreGameChrome.cs (1128 SizeChanged, 1311) |
| RebuildSceneCheck | 198-287 | 60 | перестройка экрана: поле содержания, тексты, полоса команд, пары HeadAnswer |
| Блок T111f8pg: поля + const SceneCheckNoScreenHint | 289-331 | 19 | поля экрана (перемычка, не трогать) |

Поля и методы снаружи файла (частные части того же класса, PreGameChrome.cs): sceneCheckView
(Canvas, стр. 94), sceneCheckFrame (Border, 98), sceneCheckPoint (Ellipse, 101),
sceneCheckRingTrack (Ellipse, 106), root (RootGrid, 65), contentPanel, SetBand, FindBandButton,
ApplySceneFieldColumns, SetStatusLine, GameStyle, HeadAnswer.

## Сущности

| N | Сущность | Члены | Код, строк | Зависимости | Файл / тип |
|---|---|---|---|---|---|
| 1 | Прямоугольник макета проверки | Of(view, root) | 10 | sceneCheckView, root | tools/player_trial/SceneCheckViewRects.cs, internal static SceneCheckViewRects (по образцу SceneSetupRects, T111f8sl7) |
| 2 | Разметка макета проверки | ApplyMockSize(u,v,progress), ApplyPoint(u,v,progress), ApplyRing(u,v,progress) | 65 | view, host, frame, point, ringTrack, ring (параметры конструктора) | tools/player_trial/SceneCheckMockLayout.cs, internal sealed SceneCheckMockLayout |

Остаётся в исходном файле: свойства регрессии и SceneCheckViewRect() (публичная поверхность,
тело стало пересылкой на SceneCheckViewRects.Of), методы Set* интерфейса ISceneCheckView,
RebuildSceneCheck, блок T111f8pg. Ленивое свойство MockLayout создаёт SceneCheckMockLayout
из полей окна (инициализатор поля не может ссылаться на поля экземпляра); UpdateSceneCheckMockSize
остаётся частным методом-пересылкой, его зовут PreGameChrome.cs (1128, 1311).

На следующий шаг цепочки (таблица по требованию брифа):

| Сущность | Члены | Код, строк | Почему не вынесена сейчас |
|---|---|---|---|
| RebuildSceneCheck | RebuildSceneCheck() | 60 | содержит пары HeadAnswer (S121; по брифу их снимает отдельная задача автомата), использует SetBand/FindBandButton/ApplySceneFieldColumns/contentPanel/GameStyle и состояние экрана |
| Set* методы ISceneCheckView | SetSceneCheck, SetSceneCheckNoScreen, SetSceneCheckHold, SetSceneCheckOverTolerance, SetSceneCheckPoint | 36 | публичная поверхность интерфейса окна, имена и сигнатуры менять нельзя; тела короткие, состояние экрана общее |
| Свойства регрессии | 7 свойств | 8 | публичная поверхность окна, читают тесты |

## Сделано

Новые файлы (по одному типу в файле, код перенесён слово в слово, имена и сигнатуры
публичной поверхности PreGameChrome прежние):

| Файл | Тип | Поверхность |
|---|---|---|
| tools/player_trial/SceneCheckViewRects.cs | internal static SceneCheckViewRects | Of(view, root): тело SceneCheckViewRect; образец: SceneSetupRects (T111f8sl7) |
| tools/player_trial/SceneCheckMockLayout.cs | internal sealed SceneCheckMockLayout | ApplyMockSize(u,v,progress), ApplyPoint(u,v,progress), ApplyRing(u,v,progress): тела UpdateSceneCheckMockSize/ApplySceneCheckPoint/ApplySceneCheckRing, поля стали параметрами |

Правки исходного файла tools/player_trial/PreGameChrome.SceneCheck.cs: тело
SceneCheckViewRect() стало пересылкой на SceneCheckViewRects.Of (публичная сигнатура прежняя);
в SetSceneCheckHold и SetSceneCheckPoint вызовы переадресованы MockLayout; тела трёх
перенесённых методов удалены; UpdateSceneCheckMockSize остался частным методом-пересылкой
(его зовут PreGameChrome.cs, SizeChanged и построение экрана); добавлено ленивое свойство
MockLayout (инициализатор поля не может ссылаться на поля экземпляра) с полем mockLayout.
Блок T111f8pg (перенесённые поля) и пары HeadAnswer не тронуты. Снято 73 строки кода
(241 до, 168 после); dead_fwd2: unused forwarders 0.

Новые тесты (tests/DanceLab.View.Tests/, без окна, STA-раннер, как SceneSetupRectsTests):

| Файл | Фактов |
|---|---|
| SceneCheckViewRectsTests.cs | 4 (вне дерева Empty, границы размеченного, сдвиг отступом, чужой корень Empty) |
| SceneCheckMockLayoutTests.cs | 8 (отступ 12px, инверсия v, без размеров не ставится, кольцо 0 скрыто, половина: открытая дуга от верха, полное: замкнутая окружность, рамка 16:9 на двух хостах, хост без размеров) |

Размеры (строк кода, счётчик locfile.cjs):

| Файл | До | После |
|---|---|---|
| tools/player_trial/PreGameChrome.SceneCheck.cs | 241 | 168 |
| tools/player_trial/SceneCheckViewRects.cs | новый | 20 |
| tools/player_trial/SceneCheckMockLayout.cs | новый | 94 |
| tests/DanceLab.View.Tests/SceneCheckViewRectsTests.cs | новый | 68 |
| tests/DanceLab.View.Tests/SceneCheckMockLayoutTests.cs | новый | 131 |

Число тестов DanceLab.View.Tests: до 2048, после 2060 (рост ровно на 12 новых фактов;
прежние тесты не менялись). Сборка решения без ошибок и предупреждений (copy_check,
выход 0). Строки Passed! из прогона T111f8sl31:

- Passed! - Failed: 0, Passed: 1075, Skipped: 2, Total: 1077 - DanceLab.Core.Tests.dll
- Passed! - Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests.dll
- Passed! - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll
- Passed! - Failed: 0, Passed: 2060, Skipped: 0, Total: 2060 - DanceLab.View.Tests.dll

## Неверно или неточно

- Первый вариант SceneCheckMockLayoutTests.cs содержал 9 фактов при лимите 3-8: два факта
о рамке 16:9 объединены в один (ApplyMockSize_TakesLargest16By9OfHost), стало 8.
- Базовое число тестов View.Tests (2048) получено арифметикой из после (2060) минус
12 новых фактов: отдельный прогон «до» не делался, прежние тесты не менялись.
- Пересылки в исходном файле (SceneCheckViewRect, UpdateSceneCheckMockSize, свойство
MockLayout) остаются по необходимости: публичную поверхность менять нельзя, а
UpdateSceneCheckMockSize читается из PreGameChrome.cs (SizeChanged, построение экрана).

## Пропущено

нет (остаток файла разобран в таблице «Сущности»: RebuildSceneCheck, Set*-методы
ISceneCheckView и свойства регрессии остаются в окне, причины указаны)

## Итог ведущего (первый контур)

Перенос подтверждён сверкой строк: из 319 непустых строк старого файла не найдено дословно 40, из них 34 строки кода, все объяснены заменой доступа к членам класса на элементы и состояние, переданные параметрами (`sceneCheckView`, `sceneCheckPoint`, `sceneCheckRingTrack`, `sceneCheckRing`, координаты точки и прогресс кольца); построение кольца и раскладка макета перенесены слово в слово. Поверхность класса прежняя (`SceneCheckViewRect()` пересылает к `SceneCheckViewRects.Of`, `UpdateSceneCheckMockSize` остался закрытой пересылкой, его зовёт общий файл экранов), блок перенесённых полей и пары ответов головы не тронуты. Числа тестов в копии: Core 1075 (2 пропуска), View 2060 (рост на 12: 4 и 8 фактов), Capture 93, Voice 22 (1 пропуск), отказов 0. Остаток 168 строк кода (перестройка экрана, открытая поверхность вида, свойства регрессий) описан в отчёте.

Расход: один исполнитель, 41 вызов, около 1,11 миллиона токенов, 15 минут.
