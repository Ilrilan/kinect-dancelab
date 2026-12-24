# T111f8u4: разборка длинных файлов тестов по границам сущностей

Дата: 25.12.2026
Исполнитель: implementer (GLM-5.3-Flash)

## Группы исходных файлов

`LayoutBandTests.cs` (файл 970 строк, 718 строк кода, 15 Fact):

- Группа MenuScreen: строки 103-149, 1 Fact.
- Группа StylesScreen: строки 151-245 (тесты 2, 2a, 3), 3 Fact.
- Группа PauseMenu: строки 247-296 и 366-413 (тесты 4 и 7), 2 Fact.
- Группа BandFrame (шапка и кольцо индикатора рамки): строки 298-364 (тесты 5, 6), 2 Fact.
- Группа RecordCardScreens (карточка записи и экраны на её основе): строки 415-488 (тесты 9, 10), 531-554 (тест 12), 586-606 (тест 14), 4 Fact.
- Группа ProfilesScreens («Кто играет» и «Удалить»): строки 490-529 (тест 11), 556-584 (тест 13), 2 Fact.
- Группа PauseCameraScreen: строки 608-679 (тест 15), 1 Fact.
- Помощники в LayoutBandTests.Helpers.cs: константы (46-54, кроме RingEdge 56-57), BandLayout (59-101), «Построение и измерение» (681-851: BuildScreen, Arrange, MeasureTargets, ZoneOf, Descendants, DescendantButtons, VisibleToRoot), GameCatalogInto (946-954), DemoProfilesInto (963-967).

`LayoutBandFixTests.cs` (файл 559 строк, 447 строк кода, 6 Fact):

- Группа PauseCameraScreen: строки 35-157 (тесты 1, 2), 2 Fact.
- Группа ProfileEdit: строки 159-216 (тест 3), 1 Fact.
- Группа RecordCard: строки 218-275 (тест 4), 1 Fact.
- Группа MainMenu: строки 277-422 (тесты 5, 6), 2 Fact.
- Помощники в LayoutBandFixTests.Helpers.cs: константы (25-30, кроме RingEdge 32-33), DemoProfilesInto (482-486), ArrangeAt (488-503), Descendants (512-528), DescendantButtons (530-539).

Помощники одной группы едут с группой: RingEdge и MenuInto в LayoutBandTests.BandFrame.cs; RecordCardInto, CatalogTakes, AllNinePositions, CameraScreenInto, ViewsScreenInto в LayoutBandTests.RecordCardScreens.cs; PagedProfilesInto в LayoutBandTests.ProfilesScreens.cs; RingEdge в LayoutBandFixTests.PauseCameraScreen.cs; Arrange, HasAncestor в LayoutBandFixTests.ProfileEdit.cs; AssertCardInField, RecordCardInto, TakesOf в LayoutBandFixTests.RecordCard.cs.

Решение по структуре: в папке уже есть три разбитых семейства тестов (FrameFollowerTests, HistoryFeatureTests, MediaFeatureTests), и все они используют `public partial class <ИсходноеИмя>` в каждой части, а Helpers.cs держит членов того же partial-класса. Этот образец соблюдён: текст тестов слово в слово, имена тестов и класса прежние, using прежние.

## Ход работы

- Создан файл отчёта.
- Прочитаны оба исходных файла целиком, группы выписаны.
- Калибровка счётчика: locfile.cjs даёт по исходникам 718 и 447 строк кода, совпадает с брифом.
- Пишутся новые файлы.
- Все 13 новых файлов записаны, исходники LayoutBandTests.cs и LayoutBandFixTests.cs удалены (содержимое перенесено полностью).
- Замер locfile.cjs по новым файлам: MenuScreen 51, StylesScreen 85, PauseMenu 97, BandFrame 70, RecordCardScreens 170, ProfilesScreens 87, PauseCameraScreen 79, Helpers 198; FixTests: PauseCameraScreen 119, ProfileEdit 84, RecordCard 110, MainMenu 136, Helpers 62. Все не больше 200.
- Fact по новым файлам: 1+3+2+2+4+2+1 = 15 (LayoutBandTests), 2+1+1+2 = 6 (LayoutBandFixTests), всего 21 = 15+6 до задачи.
- Запущена проверка copy_check.sh: build exit 0, test exit 0, DanceLab.View.Tests Passed 1373 / Failed 0.

## Итог

### Сделано

Исходники `LayoutBandTests.cs` (718 строк кода) и `LayoutBandFixTests.cs` (447 строк кода) разобраны по группам; текст тестов перенесён слово в слово, имена тестов, класса и директивы using прежние; новых тестов нет. Структура повторяет образец проекта (FrameFollowerTests, HistoryFeatureTests, MediaFeatureTests): `public partial class` в каждой части, помощники в отдельном Helpers-файле.

LayoutBandTests (было 15 Fact, стало 15):

| Новый файл | Строк кода | Fact |
|---|---|---|
| LayoutBandTests.MenuScreen.cs | 51 | 1 |
| LayoutBandTests.StylesScreen.cs | 85 | 3 |
| LayoutBandTests.PauseMenu.cs | 97 | 2 |
| LayoutBandTests.BandFrame.cs | 70 | 2 |
| LayoutBandTests.RecordCardScreens.cs | 170 | 4 |
| LayoutBandTests.ProfilesScreens.cs | 87 | 2 |
| LayoutBandTests.PauseCameraScreen.cs | 79 | 1 |
| LayoutBandTests.Helpers.cs | 198 | 0 |

LayoutBandFixTests (было 6 Fact, стало 6):

| Новый файл | Строк кода | Fact |
|---|---|---|
| LayoutBandFixTests.PauseCameraScreen.cs | 119 | 2 |
| LayoutBandFixTests.ProfileEdit.cs | 84 | 1 |
| LayoutBandFixTests.RecordCard.cs | 110 | 1 |
| LayoutBandFixTests.MainMenu.cs | 136 | 2 |
| LayoutBandFixTests.Helpers.cs | 62 | 0 |

Сумма Fact до: 15 + 6 = 21. Сумма после: 15 + 6 = 21. Theory в исходниках не было.

Строки прогона (copy_check.sh, работа u4):
- Passed!  - Failed: 0, Passed: 1373, Skipped: 0, Total: 1373 - DanceLab.View.Tests.dll (net48)
- Passed!  - Failed: 0, Passed: 994, Skipped: 2, Total: 996 - DanceLab.Core.Tests.dll (net48)
- Passed!  - Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests.dll (net48)
- Passed!  - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll (net48)
- build exit 0, test exit 0.

### Неверно или неточно

- Помощники оставлены членами того же partial-класса в Helpers-файлах, а не «внутренними типами верхнего уровня» из шага 3 брифа: образец проекта (FrameFollowerTests.Helpers.cs и др.) держит их приватными членами partial-класса, при варианте с верхнеуровневым internal-классом тестовые файлы потребовали бы добавления `using static`, что нарушило бы требование «директивы using прежние». Цель шага 3 (все новые файлы видят общих помощников из одного Helpers-файла) достигнута.
- Комментарий-разделитель блока T110y2 (строки 415-417 исходника, без верхней пунктирной строки) и комментарии-разделители секций 1-7 переехали вместе со своими тестами без изменений; документирующий комментарий класса (15-43) перенесён дословно в LayoutBandTests.Helpers.cs, класса LayoutBandFixTests (14-22): в LayoutBandFixTests.Helpers.cs.
- Тела тестов перенесены дословно; проверка сводкой: каждый новый файл собран из непрерывных диапазонов исходника, правок текста нет.

### Пропущено

Нет.

