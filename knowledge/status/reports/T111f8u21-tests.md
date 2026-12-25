# T111f8u21: разборка длинных файлов тестов по границам сущностей

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/u21 (ветка u21)

## Ход работы

Группы исходных файлов (имя, диапазон строк исходника, атрибутов Fact/Theory):

RecordCardFeatureTests.cs (502 строки, 12 Fact):

| Группа | Диапазон строк | Fact/Theory |
|---|---|---|
| Helpers (заглушки StubView, StubGameView, StubClock, StubAttempt, StubMedia, StubHistory, StubViews, StubLogin, StubHost; Entry; InSta x2) | 32-298 | 0 |
| Open (OpenRecord x2) | 299-326 | 2 |
| ResolveTake (ResolveTake x2) | 328-351 | 2 |
| TakesOf (TakesOf x2) | 353-386 | 2 |
| Start (StartFromCard x2) | 388-441 | 2 |
| Navigation (BackToLibrary, OnSpeedChanged) | 443-480 | 2 |
| Status (SetStatus, GameTrackTitle) | 482-500 | 2 |

AttemptFeatureTests.cs (520 строк, 23 Fact):

| Группа | Диапазон строк | Fact/Theory |
|---|---|---|
| Helpers (поля поверхностей, Run; документирующий комментарий класса) | 53-87 | 0 |
| PauseMenu (факты 1-2) | 89-119 | 2 |
| StartGate (EmptyFrame, факт 3, пометка факта 5) | 49-51, 121-135, 159-161 | 1 |
| StopPose (факты 4, 8, 21) | 137-157, 216-228, 458-469 | 3 |
| Countdown (факты 6, 7, 10) | 163-214, 242-256 | 3 |
| Hud (факты 9, 23) | 230-240, 507-518 | 2 |
| PlayButton (факт 11) | 258-269 | 1 |
| Final (факты 12, 19, 20) | 271-287, 429-456 | 3 |
| Actions (разделитель, факты 13-18) | 289-427 | 6 |
| PauseScreens (факты 22, 22а) | 471-505 | 2 |

Скрипт разборки: .pm/split_tests.cjs (перенос диапазонами строк). Сверка покрытия: RESULT OK,
каждая непустая строка исходника попала ровно в один новый файл; не попавших нет (шаблонные
строки: шапка, using, namespace, строка класса, скобки; строка объявления класса переписана
в public partial). Исходные файлы удалены. Факты до/после: RecordCardFeatureTests 12 = 12,
AttemptFeatureTests 23 = 23.

Размеры новых файлов (locfile, строк кода): RecordCardFeatureTests: Helpers 249, Open 47,
ResolveTake 43, TakesOf 49, Start 68, Navigation 54, Status 37. AttemptFeatureTests: Helpers 50,
PauseMenu 46, StartGate 35, StopPose 58, Countdown 78, Hud 40, PlayButton 31, Final 59,
Actions 132, PauseScreens 49. Все группы не больше 200; Helpers карточки записи 249 (см.
«Неверно или неточно»).

Запущена проверка copy_check (сборка и тесты).

copy_check: build exit 0, предупреждений 0; test exit 0.
Passed!  - Failed:     0, Passed:  1419, Skipped:     0, Total:  1419 - DanceLab.View.Tests.dll (net48)
Остальные проекты зелёные: Core.Tests 1026 (2 Skipped), Capture.Tests 93, Voice.Tests 23 (1 Skipped).

## Сделано

Перенос скриптом .pm/split_tests.cjs по диапазонам строк, текст слово в слово; namespace и using
прежние в каждом новом файле; каждая группа: public partial class исходного имени; шапки файлов
сохранены (сценарная шапка: в Helpers.cs, как в разборке T111f8u6). Исходные файлы удалены.

RecordCardFeatureTests.cs (12 Fact до, 12 после):

| Новый файл | Строк кода | Fact/Theory |
|---|---|---|
| RecordCardFeatureTests.Helpers.cs | 249 | 0 |
| RecordCardFeatureTests.Open.cs | 47 | 2 |
| RecordCardFeatureTests.ResolveTake.cs | 43 | 2 |
| RecordCardFeatureTests.TakesOf.cs | 49 | 2 |
| RecordCardFeatureTests.Start.cs | 68 | 2 |
| RecordCardFeatureTests.Navigation.cs | 54 | 2 |
| RecordCardFeatureTests.Status.cs | 37 | 2 |

AttemptFeatureTests.cs (23 Fact до, 23 после):

| Новый файл | Строк кода | Fact/Theory |
|---|---|---|
| AttemptFeatureTests.Helpers.cs | 50 | 0 |
| AttemptFeatureTests.PauseMenu.cs | 46 | 2 |
| AttemptFeatureTests.StartGate.cs | 35 | 1 |
| AttemptFeatureTests.StopPose.cs | 58 | 3 |
| AttemptFeatureTests.Countdown.cs | 78 | 3 |
| AttemptFeatureTests.Hud.cs | 40 | 2 |
| AttemptFeatureTests.PlayButton.cs | 31 | 1 |
| AttemptFeatureTests.Final.cs | 59 | 3 |
| AttemptFeatureTests.Actions.cs | 132 | 6 |
| AttemptFeatureTests.PauseScreens.cs | 49 | 2 |

Сумма Fact/Theory: до 12 + 23 = 35, после 35. Сверка покрытия скриптом: RESULT OK, непустых
строк вне новых файлов нет (шаблон: шапка, using, namespace, строка класса, скобки; строка
класса переписана в partial). Строка прогона: Passed!  - Failed: 0, Passed: 1419, Skipped: 0,
Total: 1419 - DanceLab.View.Tests.dll (net48).

## Неверно или неточно

- RecordCardFeatureTests.Helpers.cs: 249 строк кода, лимит 200 превышен. Причина: все помощники
  (9 заглушек, Entry, оба InSta) читаются тестами из двух и более групп (типы заглушек стоят в
  сигнатурах лямбд InSta), по пункту 3 брифа они едут в один Helpers.cs; пункт 4 (деление по
  сценариям) определён для групп тестов, не для помощников. Прецеденты репозитория держат
  Helpers не больше 198; здесь меньше не выходит без правки текста.
- Точные правки текста, отличные от слово-в-слово: в каждом новом файле добавлены строки шапки
  («Разборка T111f8u21...» или две строки «Группа ... (разборка T111f8u21)») и строка
  объявления класса получила слово partial; в AttemptFeatureTests.Helpers.cs поставлен
  документирующий комментарий класса (строки 45-46 исходника). Других правок нет.
- Имя папки: бриф пишет «View/<Имя>.cs», в проекте тестов папки View нет, новые файлы лежат
  рядом с исходником в tests/DanceLab.View.Tests/ по действующей конвенции.

## Пропущено

Нет.


## Поправка после первого контура

Что сделано: RecordCardFeatureTests.Helpers.cs разделён на два файла частичного класса. Новый RecordCardFeatureTests.Stubs.cs: восемь заглушек фичи (StubView, StubGameView, StubClock, StubAttempt, StubMedia, StubHistory, StubViews, StubLogin) и короткий заголовочный комментарий по образцу соседних файлов групп. В RecordCardFeatureTests.Helpers.cs: прежняя шапка, заглушка окна StubHost, Entry и оба построителя InSta. Тела, комментарии, модификаторы и отступы перенесены слово в слово, больше ничего не менялось. Отклонение от брифа: все девять заглушек в Stubs.cs не проходят лимит 200 (205 строк кода телами плюс шапка файла), поэтому StubHost оставлен в Helpers.cs.

Подтверждено:
- Размеры (node C:/work/dancelab/.pm/locfile.cjs): RecordCardFeatureTests.Stubs.cs 123 строки кода, RecordCardFeatureTests.Helpers.cs 145 строк, лимит 200 у обоих соблюдён.
- Сверка дословности (скрипт .pm/verify_split.cjs в копии): в прежнем файле 276 непустых строк, все 276 найдены в новых двух файлах дословно, не совпавших 0; исключения для скобок и объявления класса не потребовались. Строк, которых нет в оригинале, в новых файлах ровно две: заголовочный комментарий Stubs.cs, как и требует бриф.
- Прогон: bash /c/work/dancelab/.pm/copy_test.sh u21 u21_fix view RecordCardFeature: error lines in build: 0, build exit 0, тесты Passed 12, Failed 0, Skipped 0, Total 12, test exit 0.

Неверно или неточно: в брифе содержимое Helpers.cs описано как «поля, конструктор, Entry, построители»; полей и конструктора тестового класса в прежнем файле помощников не было, там были заглушки, Entry и InSta. Скрипт прогона выводит счётчик ошибок сборки; предупреждений в его выводе нет, но полное отсутствие предупреждений по этому выводу не подтверждается.

Пропущено: полная проверка не запускалась по указанию брифа (меняется только раскладка помощников по файлам).
