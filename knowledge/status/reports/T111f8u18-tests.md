# T111f8u18: разборка длинных файлов тестов по границам сущностей

Дата: 25.12.2026
Исполнитель: implementer (субагент)

## Ход работы

- Старт: создан файл отчёта.
- Прочитаны исходники: tests/DanceLab.View.Tests/SessionJournalTests.cs (362 строки, 15 Fact) и tests/DanceLab.View.Tests/SceneCheckFeatureTests.cs (374 строки, 15 Fact). Theory нет ни в одном.
- Группы SessionJournalTests (диапазоны, Fact): Line 82-119+279-287 (2), Reason 121-224 (6), Debug 226-239 (1), Heartbeat 241-277 (2), Start 289-314 (1), Print 316-325 (1), Error 327-337 + помощник Thrown 48-59 (1), Unexplained 339-359 (1). Помощники FakeClock/ReadAll/ParseAll, читаемые 2+ группами, в SessionJournalTests.Helpers.cs.
- Группы SceneCheckFeatureTests (диапазоны, Fact): Open 107-185 (5), Finish 187-227 (2), ApplyParams 229-287 (4), Calibrate 289-319 (2), SaveScene 321-332 (1), DemoParams 334-349 (1). Заглушки StubSceneCheckView 24-48 и StubSceneCheckHost 50-82, помощники MakeSession 89-93, Run 95-105, FakeSource 351-371, читаемые всеми группами, в SceneCheckFeatureTests.Helpers.cs.
- Разборка выполнена скриптом .pm/split_T111f8u18.cjs (перенос по диапазонам строк). Сверка покрытия: у SessionJournalTests пропущенных непустых строк нет; у SceneCheckFeatureTests вне диапазонов только строка 88, открывающая скобка класса (заменена каркасом, как и строка объявления 87 и закрывающие 372-373). Дублей нет. Классы объявлены partial, исходные файлы удалены.
- Топ-левел internal FakeClock из брифа не сделан: в пространстве имён уже есть internal FakeClock в GhostCanvasAnchorResetTests.Helpers.cs, вынос дал бы коллизию; помощник перенесён без изменения текста как private nested в частичном классе (виден всем частям). ReadAll/ParseAll: private static заменено на internal static (одно слово), тела без изменений.
- Размеры: все 16 новых файлов не больше 111 строк кода (locfile.cjs), лимит 200 соблюдён. Сумма Fact до 30, после 30, Theory 0.
- Запущена проверка copy_check.sh (сборка и тесты).
- Результат copy_check.sh: build exit 0 (0 Warning(s), 0 ошибок), test exit 0; DanceLab.View.Tests Total 1407, отказов 0; Core.Tests 1017, Capture.Tests 93, Voice.Tests 23, все зелёные.
- Инцидент с перегенерацией: первый прогон скрипта терял две строки namespace в каждом файле (дефект диспетчера сегментов: массив-каркас трактовался как диапазон строк), найден по CS1022 при сборке, скрипт исправлен, файлы перегенерированы из копий исходников в .pm/src; diff против первых файлов показал ровно добавление строк namespace в каждом из 16 файлов, других отличий нет, что заодно подтвердило идентичность исходников u18 и main для этих двух файлов. Временные копии удалены.

## Сделано

Перенос скриптом .pm/split_T111f8u18.cjs по диапазонам строк; тексты тестов слово в слово, классы объявлены partial, исходные файлы удалены. Сверка покрытия: каждая непустая строка исходника попала ровно в один новый файл; вне диапазонов остались только заменённые строки (объявление класса, его открывающая и две закрывающие скобки, две сигнатуры помощников).

SessionJournalTests.cs (было 315 строк кода, 15 Fact):

| Новый файл | Строк кода | Fact и Theory |
|---|---|---|
| SessionJournalTests.Line.cs | 72 | 2 |
| SessionJournalTests.Helpers.cs | 34 | 0 |
| SessionJournalTests.Reason.cs | 111 | 6 |
| SessionJournalTests.Debug.cs | 27 | 1 |
| SessionJournalTests.Heartbeat.cs | 46 | 2 |
| SessionJournalTests.Start.cs | 36 | 1 |
| SessionJournalTests.Print.cs | 23 | 1 |
| SessionJournalTests.Error.cs | 35 | 1 |
| SessionJournalTests.Unexplained.cs | 33 | 1 |

SceneCheckFeatureTests.cs (было 305 строк кода, 15 Fact):

| Новый файл | Строк кода | Fact и Theory |
|---|---|---|
| SceneCheckFeatureTests.Helpers.cs | 96 | 0 |
| SceneCheckFeatureTests.Open.cs | 84 | 5 |
| SceneCheckFeatureTests.Finish.cs | 51 | 2 |
| SceneCheckFeatureTests.ApplyParams.cs | 65 | 4 |
| SceneCheckFeatureTests.Calibrate.cs | 42 | 2 |
| SceneCheckFeatureTests.SaveScene.cs | 26 | 1 |
| SceneCheckFeatureTests.DemoParams.cs | 29 | 1 |

Сумма атрибутов: до 30 Fact и 0 Theory, после 30 Fact и 0 Theory. Все новые файлы не больше 200 строк кода (максимум 111).

Строки Passed! прогона:
- Passed!  - Failed:     0, Passed:  1407, Skipped:     0, Total:  1407, Duration: 18 s - DanceLab.View.Tests.dll (net48)
- Passed!  - Failed:     0, Passed:  1015, Skipped:     2, Total:  1017, Duration: 2 s - DanceLab.Core.Tests.dll (net48)
- Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93, Duration: 8 s - DanceLab.Capture.Tests.dll (net48)
- Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23, Duration: 243 ms - DanceLab.Voice.Tests.dll (net48)

## Неверно или неточно

- SessionJournalTests.cs:19 и SceneCheckFeatureTests.cs:87,88: строки объявления класса и его открывающая скобка заменены каркасом с partial, по брифу.
- SessionJournalTests.cs:63,77: ReadAll и ParseAll сменили private static на internal static (SessionJournalTests.Helpers.cs), по требованию брифа «внутренние методы»; тела и комментарии слово в слово.
- SessionJournalTests.cs:41-46: FakeClock не вынесен как внутренний тип верхнего уровня: в пространстве имён DanceLab.View.Tests уже есть internal sealed class FakeClock (GhostCanvasAnchorResetTests.Helpers.cs:65), вынос дал бы коллизию CS0101. Перенесён слово в слово как private nested в частичном классе (SessionJournalTests.Helpers.cs), виден всем новым файлам, цель брифа достигнута.
- Директивы using и строка namespace продублированы в каждый новый файл, как предписывает бриф («директивы using прежние»).
- Заголовочный комментарий SceneCheckFeatureTests.cs (строки 1-8) сохранён слово в слово в SceneCheckFeatureTests.Open.cs; документирующий комментарий класса SessionJournalTests остался в SessionJournalTests.Line.cs.

## Пропущено

Нет.

## Поправка после первого контура

Изменено: tests/DanceLab.View.Tests/SessionJournalTests.Helpers.cs, два метода, ReadAll и ParseAll: модификатор internal static возвращён к private static, тела и комментарии не тронуты. Сверка с исходником: путь git show HEAD:tests/DanceLab.View.Tests/SessionJournalTests.cs не существует, потому что чекпойнты ПМ (dd786cf) уже содержат разборку; исходник сверен в родительском чекпойнту коммите f0e05dd (только чтение): там строки 63 и 77, private static.

Прогон: bash /c/work/dancelab/.pm/copy_test.sh u18 u18_fix view SessionJournal: build exit 0, error lines in build: 0, test exit 0. Строка прогона: Passed!  - Failed:     0, Passed:    15, Skipped:     0, Total:    15, Duration: 375 ms - DanceLab.View.Tests.dll (net48).

### Подтверждено

- ReadAll и ParseAll в файле помощников снова private static, как в исходнике.
- private члены частичного класса видны во всех его файлах: сборка без ошибок строк, 15 тестов групп SessionJournal прошли, отказов 0.

### Неверно или неточно

- Пункт брифа про сверку с git show HEAD:tests/DanceLab.View.Tests/SessionJournalTests.cs: такого пути в HEAD нет, HEAD это уже чекпойнты с разборкой; сверка выполнена с f0e05dd, коммитом перед чекпойнтом, удалившим исходный файл.
- Требование первого брифа про internal static у общих помощников было излишним: private достаточно, что подтвердилось сборкой и прогоном.

### Пропущено

- Полная проверка не запускалась, по брифу: меняются два модификатора тестовых помощников, полная проверка до поправки была зелёной (View 1407).
- Скрипт copy_test.sh не печатает число предупреждений сборки (только error lines in build: 0); учитывая, что менялись только модификаторы доступа, полная проверка до поправки шла с 0 предупреждений.


