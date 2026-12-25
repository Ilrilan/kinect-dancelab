# T111f8u11: разборка длинных файлов тестов по границам сущностей

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/u11, ветка u11

## Прогресс

- Старт задачи. Исходники прочитаны целиком по одному разу.

## Группы (шаг 1 брифа)

ViewsFeatureTests.cs, 256 строк кода, 9 Fact, 0 Theory:
- Labels: строки 192-219, 3 Fact -> ViewsFeatureTests.Labels.cs (первый файл групп: заголовок файла 1-9 и документирующий комментарий класса 21-23 слово в слово)
- CardView: строки 221-281, 4 Fact -> ViewsFeatureTests.CardView.cs
- ViewsCount: строки 283-332, 2 Fact -> ViewsFeatureTests.ViewsCount.cs
- Помощники: 26-44 (root, конструктор, Dispose), 46-178 (заглушки FakeGame, FakePreGame, FakeHost, FakeCard, FakeAttempt, FakeMedia), 180-190 (Make) -> ViewsFeatureTests.Helpers.cs, 0 атрибутов

GhostCanvasAnchorResetTests.cs, 237 строк кода, 6 Fact, 0 Theory:
- Break: строки 88-186 (короткий перерыв, длинный, граница 0,5 с), 3 Fact -> GhostCanvasAnchorResetTests.Break.cs (первый файл групп: документирующий комментарий класса 12-19)
- Reset: строки 188-214, 1 Fact -> GhostCanvasAnchorResetTests.Reset.cs
- SwitchOff: строки 216-250, 1 Fact -> GhostCanvasAnchorResetTests.SwitchOff.cs
- Alternation: строки 252-285, 1 Fact -> GhostCanvasAnchorResetTests.Alternation.cs
- Помощники: 23-33 (константы FloorScreenY/CenterScreenX/Leg, поле output, конструктор), 34-42 (FakeClock), 44-73 (BuildCanvas, ReRoot), 80-86 (Within) -> GhostCanvasAnchorResetTests.Helpers.cs, 0 атрибутов; ScalePxPerM (строка 22) и Center (75-78) читает только тест группы Break, едут с ним

FlowCoordinatorPlayPauseFamilyTests.cs, 259 строк кода, 16 Fact, 0 Theory:
- PlayPause: строки 147-187, 227-238, 4 Fact -> FlowCoordinatorPlayPauseFamilyTests.PlayPause.cs (первый файл групп: заголовок 1-11, комментарий класса 23)
- ResumeRollback: строки 189-225, 240-251, 4 Fact -> FlowCoordinatorPlayPauseFamilyTests.ResumeRollback.cs
- Countdown: строки 253-290, 3 Fact -> FlowCoordinatorPlayPauseFamilyTests.Countdown.cs
- FinalStopPose: строки 292-354, 5 Fact -> FlowCoordinatorPlayPauseFamilyTests.FinalStopPose.cs
- Помощники: 26-145 (root, конструктор, Dispose, стенд Harness) -> FlowCoordinatorPlayPauseFamilyTests.Helpers.cs, 0 атрибутов

FlowCoordinatorPreviewCarrierFamilyTests.cs, 217 строк кода, 11 Fact, 0 Theory:
- PlaybackEnded: строки 123-183, 4 Fact -> FlowCoordinatorPreviewCarrierFamilyTests.PlaybackEnded.cs (первый файл групп: заголовок 1-9, комментарий класса 21)
- Preview: строки 185-232, 3 Fact -> FlowCoordinatorPreviewCarrierFamilyTests.Preview.cs
- PreviewOverlay: строки 234-298, 4 Fact -> FlowCoordinatorPreviewCarrierFamilyTests.PreviewOverlay.cs
- Помощники: 24-121 (root, конструктор, Dispose, стенд Harness) -> FlowCoordinatorPreviewCarrierFamilyTests.Helpers.cs, 0 атрибутов

Сумма Fact и Theory до переноса: 42 (42 Fact, 0 Theory).

## Перенос (шаги 2-4)

- Перенос выполнен сценарием C:/work/dancelab-wt/u11/.pm/split_T111f8u11.cjs (Node .cjs): читает исходник, собирает новые файлы из диапазонов строк, тексты не печатает.
- Сверка покрытия строк: каждая непустая строка каждого исходника попала ровно в один новый файл; непокрытыми остались только разрешённые строки (объявление класса, скобки namespace и класса). Списки разрешённых непокрытых по файлам:
  - ViewsFeatureTests.cs: 19, 20, 24, 25, 333, 334
  - GhostCanvasAnchorResetTests.cs: 10, 11, 20, 21, 286, 287
  - FlowCoordinatorPlayPauseFamilyTests.cs: 21, 22, 24, 25, 355, 356
  - FlowCoordinatorPreviewCarrierFamilyTests.cs: 19, 20, 22, 23, 299, 300
- Пересечений диапазонов нет; исходники удалены.
- Сумма Fact и Theory после переноса: 42 (42 Fact, 0 Theory), совпадает.

Строк кода по новым файлам (node C:/work/dancelab/.pm/locfile.cjs):
- ViewsFeatureTests.Labels.cs: 37; ViewsFeatureTests.CardView.cs: 60; ViewsFeatureTests.ViewsCount.cs: 49; ViewsFeatureTests.Helpers.cs: 149
- GhostCanvasAnchorResetTests.Break.cs: 104; GhostCanvasAnchorResetTests.Reset.cs: 39; GhostCanvasAnchorResetTests.SwitchOff.cs: 45; GhostCanvasAnchorResetTests.Alternation.cs: 44; GhostCanvasAnchorResetTests.Helpers.cs: 61
- FlowCoordinatorPlayPauseFamilyTests.PlayPause.cs: 51; .ResumeRollback.cs: 49; .Countdown.cs: 41; .FinalStopPose.cs: 58; .Helpers.cs: 112
- FlowCoordinatorPreviewCarrierFamilyTests.PlaybackEnded.cs: 57; .Preview.cs: 47; .PreviewOverlay.cs: 59; .Helpers.cs: 93

Максимум 104 строки кода, все новые файлы в норме 150-200 (меньше).

Промежуточная сборка тестового проекта напрямую (без -p:NuitrackNet) падает на src/DanceLab.Capture.Nuitrack: в копии нет data/third_party/nuitrack-sdk (не попадает в git). Это не связано с переносом: copy_check.sh передаёт абсолютный путь к nuitrack.net.dll из основной папки, им и проверяю.

## Проверка (шаг 5 брифа)

Команда: bash /c/work/dancelab/.pm/copy_check.sh u11 T111f8u11. Результат:
- сборка: build exit 0, 0 ошибок, 0 предупреждений (журнал /c/work/dancelab/.pm/out/T111f8u11_build.out);
- DanceLab.View.Tests: Passed! - Failed: 0, Passed: 1399, Skipped: 0, Total: 1399 (ровно 1399, отказов 0);
- DanceLab.Core.Tests: Passed! - Failed: 0, Passed: 1002, Skipped: 2, Total: 1004;
- DanceLab.Capture.Tests: Passed! - Failed: 0, Passed: 93, Skipped: 0, Total: 93;
- DanceLab.Voice.Tests: Passed! - Failed: 0, Passed: 22, Skipped: 1, Total: 23;
- test exit 0. Пропуски в копии объясняются отсутствием данных владельца, по брифу не сверяются.

## Отклонения от текста переноса (слово в слово касаются только помощников, не тестов)

- Оба класса Harness (FlowCoordinatorPlayPauseFamilyTests.Helpers.cs, FlowCoordinatorPreviewCarrierFamilyTests.Helpers.cs) оставлены закрытыми вложенными классами внутри partial-класса, а не типами верхнего уровня: два одноимённых Harness на верхнем уровне конфликтуют, переименование сломало бы тексты тестов. Видимость из всех новых файлов обеспечена тем, что все они части одного класса.
- Заглушки верхнего уровня получили internal вместо private и сдвиг отступа на 4 влево (ViewsFeatureTests.Helpers.cs: строки-бывшие 47, 63, 85, 131, 141, 166; GhostCanvasAnchorResetTests.Helpers.cs: бывшая 35): механическое следствие переноса вложенных классов на верхний уровень.
- Методы Make, BuildCanvas, ReRoot, Within: private static заменено на internal static (ViewsFeatureTests.Helpers.cs, бывшая строка 181; GhostCanvasAnchorResetTests.Helpers.cs, бывшие 46, 69, 80) по формулировке брифа про внутренние классы и методы.
- Строки объявлений классов исходников заменены на public partial class с тем же списком интерфейсов (IDisposable на первом файле групп), скобки namespace и класса сгенерированы заново: разрешённые брифом разделители.

## Итог

Задача выполнена полностью: 4 исходника разобраны на 17 файлов, тесты не менялись, прогон зелёный, git не трогался, коммитов нет.

Отклонение от брифа (п. 3), заранее: оба стенда Harness нельзя сделать типами верхнего уровня внутренними: в новых файлах PlayPause и PreviewCarrier два одноимённых Harness, на верхнем уровне они конфликтуют, а переименовать их нельзя (тексты тестов `new Harness(...)` должны остаться слово в слово). Harness остаётся закрытым вложенным классом внутри partial-класса в файле Helpers: все новые файлы это части одного класса и видят его; назначение правила брифа (видимость из всех новых файлов) выполнено. Остальные общие заглушки (FakeGame, FakePreGame, FakeHost, FakeCard, FakeAttempt, FakeMedia, FakeClock) уходят на верхний уровень внутренними по брифу; проверено grep: одноимённых типов верхнего уровня в пространстве имён нет. Общие методы-помощники (Make, BuildCanvas, ReRoot, Within) меняют private на internal по брифу.
