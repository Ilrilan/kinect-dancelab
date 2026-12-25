# T111f8u16: разборка длинных файлов тестов по границам сущностей

Дата: 25.12.2026
Исполнитель: implementer (ZCode)

## Ход работы

- Бриф прочитан, задача: чистый перенос тестов из трёх файлов View/*.cs в новые файлы по группам, без изменения текстов и числа тестов.
- Файлы находятся в `tests/DanceLab.View.Tests/` (префикс `View/` в брифе: относительно проекта тестов); новые файлы кладутся рядом, как существующие разбиения проекта (ConfirmMethodsMaskTests.Nod.cs и т.п.).

## Группы

### LoginFeatureTests.cs (546 строк, 19 Fact, 0 Theory)

- Surface (поверхность входа, режимы входа и «вдвоём»): строки 39-84, 3 Fact.
- ApplyLoginPeople (счёт людей в кадре, вопрос вдвоём): 86-134, 4 Fact.
- DuoPlace (состояния и строки мест): 136-214, 4 Fact.
- DuoAnswer (ответы мест, закрепление профиля): 216-264, 3 Fact.
- EnterSolo (вход одним, смена режима): 266-301, 2 Fact.
- Reset (сброс входа, поверхность хоста): 303-344, 3 Fact.
- Помощники (общие для 2+ групп): Waiting/Done/Profile 24-37, Make 346-355, StubView 357-437, StubHost 439-511, LoginProfilesStub 513-525, LoginSceneCheckStub 527-543.

### LoginDuoConfirmTests.cs (257 строк, 3 Fact, 0 Theory)

- ConfirmOffer (вопрос включён/выключен): 68-80, 153-226, 2 Fact.
- DuoMode (кнопки вопроса в режиме вдвоём): 82-95, 108-137, 228-254, 1 Fact.
- Помощники (общие): константы 30-32, BuildLogin 34-59, Arrange 61-66, ContentText 97-106, Descendants 139-151. TextOf (68-80) и ButtonsOf/VisibleAlongTree (82-95, 108-137) читает только одна группа, они едут с ней.

### LoginPanelFitsTests.cs (262 строки, 6 Fact, 0 Theory)

- DuoLogin (дефект A, блок состояния правее рамки): 30-35 (поле output и конструктор), 73-91, 1 Fact.
- SoloLogin (дефект B, подписи и рамки в экране): 93-172, 3 Fact.
- SuggestLogin («Это вы?», перенос ряда кнопок): 174-259, 2 Fact.
- Помощники (общие): BuildLogin 37-64, Arrange 66-71.

## Перенос

- Сценарий `C:/work/dancelab-wt/u16/.pm/split_login_tests.cjs` (Node .cjs): собирает новые файлы из диапазонов строк, сверяет покрытие. Результат: по всем трём исходникам «coverage OK», каждая непустая строка попала ровно в один файл; вне диапазонов остались только строка объявления класса (переведена в partial) и снятые фигурные скобки конца файла, дубликатов нет.
- Суммы Fact/Theory: до 19+3+6 = 28, после 19+3+6 = 28 (совпадает по каждому файлу).
- Нестрочные изменения (допустимы брифом и п. 3): объявление класса в partial во всех файлах; у общих помощников private на internal (Waiting, Done, Profile, Make, BuildLogin в двух файлах, Arrange в двух файлах, ContentText, Descendants); StubView и StubHost переведены из вложенных private в верхнеуровневые internal sealed (текст тел без изменений); у четырёх заглушек убран 1 уровень отступа (4 пробела, перенос на верхний уровень).
- Строки кода (locfile.cjs): максимум 185 (LoginFeatureTests.Helpers.cs), остальные 37-94, все новые файлы не больше 200.
- Исходные файлы удалены (помощники переехали в .Helpers.cs). Константы RootWidth/RootHeight и поле output с конструктором остались дословно (private), читаются только внутри одного файла/одного класса.

## Проверка

- `bash /c/work/dancelab/.pm/copy_check.sh u16 T111f8u16`: build exit 0, строк с error в логе сборки 0, «0 Warning(s)»; test exit 0.
- DanceLab.View.Tests: `Passed!  - Failed:     0, Passed:  1407, Skipped:     0, Total:  1407, Duration: 19 s - DanceLab.View.Tests.dll (net48)`: Total ровно 1407, отказов 0.
- Остальные проекты зелёные: DanceLab.Core.Tests Passed 1015, Skipped 2, Total 1017, Failed 0; DanceLab.Capture.Tests Passed 93, Total 93; DanceLab.Voice.Tests Passed 22, Skipped 1, Total 23, Failed 0.

## Отчёт

### Сделано

Три исходных файла `tests/DanceLab.View.Tests/` разобраны на 14 новых файлов (частичные классы исходных имён, полные имена тестов не изменились). Путь в брифе `View/<Имя>.cs` соответствует `tests/DanceLab.View.Tests/<Имя>.cs`.

LoginFeatureTests.cs (было 452 строк кода, 19 Fact):

| Новый файл | Строк кода | Fact/Theory |
|---|---|---|
| LoginFeatureTests.Surface.cs | 56 | 3/0 |
| LoginFeatureTests.ApplyLoginPeople.cs | 61 | 4/0 |
| LoginFeatureTests.DuoPlace.cs | 81 | 4/0 |
| LoginFeatureTests.DuoAnswer.cs | 59 | 3/0 |
| LoginFeatureTests.EnterSolo.cs | 48 | 2/0 |
| LoginFeatureTests.Reset.cs | 52 | 3/0 |
| LoginFeatureTests.Helpers.cs | 185 | 0/0 |

LoginDuoConfirmTests.cs (было 206, 3 Fact):

| Новый файл | Строк кода | Fact/Theory |
|---|---|---|
| LoginDuoConfirmTests.ConfirmOffer.cs | 94 | 2/0 |
| LoginDuoConfirmTests.DuoMode.cs | 77 | 1/0 |
| LoginDuoConfirmTests.Helpers.cs | 69 | 0/0 |

LoginPanelFitsTests.cs (было 201, 6 Fact):

| Новый файл | Строк кода | Fact/Theory |
|---|---|---|
| LoginPanelFitsTests.DuoLogin.cs | 37 | 1/0 |
| LoginPanelFitsTests.SoloLogin.cs | 82 | 3/0 |
| LoginPanelFitsTests.SuggestLogin.cs | 85 | 2/0 |
| LoginPanelFitsTests.Helpers.cs | 45 | 0/0 |

Сумма Fact/Theory: до 28/0 (19+3+6), после 28/0 (19+3+6): совпадает по каждому файлу. Теорий в исходниках не было. Сверка покрытия сценария: «coverage OK» по всем трём исходникам, каждая непустая строка ровно в одном файле; вне диапазонов: только объявление класса и снятые закрывающие скобки. Строка прогона: `Passed!  - Failed: 0, Passed: 1407, Skipped: 0, Total: 1407 - DanceLab.View.Tests.dll`.

### Неверно или неточно

Полный дословный перенос соблюдён для всех тел тестов, usings, пространств имён, документирующих комментариев (заголовок файла LoginFeatureTests и doc-комментарий класса: в первых файлах групп Surface / ConfirmOffer / DuoLogin). Отклонения от дословности, все: в объявленных брифом границах:

- tests/DanceLab.View.Tests/LoginFeatureTests.cs:22, LoginDuoConfirmTests.cs:28, LoginPanelFitsTests.cs:28: `public class` на `public partial class` во всех 14 новых файлах (требование п. 2 брифа).
- LoginFeatureTests.Helpers.cs: методы Waiting, Done, Profile, Make: `private static` на `internal static` (строки 24, 29, 34, 346 исходника; требование п. 3); StubView и StubHost: вложенные `private sealed class` переведены в верхнеуровневые `internal sealed class` (строки 358, 441), телу без изменений.
- LoginFeatureTests.cs:357-543 (заглушки) и LoginDuoConfirmTests/LoginPanelFitsTests Helpers-методы: у верхнеуровневых типов и internal-методов убран один уровень отступа (4 пробела), текст строк не менялся; у методов-помощников двух других файлов `private static` на `internal static` (LoginDuoConfirmTests.cs:38, 61, 98, 139; LoginPanelFitsTests.cs:42, 66).
- Отступление от буквы п. 3 брифа: методы-помощники не могут быть верхнеуровневыми типами в C#, поэтому они оставлены членами того же частичного класса (internal static), объявленными в файле .Helpers.cs,: доступность для всех новых файлов обеспечена.

### Пропущено

Нет.
- Исходники трёх файлов извлечены из HEAD основного репозитория (в HEAD копии этих путей нет, разбор там не закоммичен); сверка номеров строк с отчётом разбора сходится.
- Правка выполнена скриптом .pm/fix_stubs.cjs: 10 строк помощников internal static на private static (Feature 4, DuoConfirm 4, PanelFits 2), 4 заглушки возвращены в частичный класс LoginFeatureTests.Helpers.cs (188 строк, с документацией и отступами исходника). Сверка .pm/verify_stubs.cjs: Feature 470/469, DuoConfirm 236/235, PanelFits 242/241, у каждого ровно 1 несовпадение (объявление класса, стало partial). VERIFY PASS.
- Замечание по процессу: несколько первых команд исполнялись без cd в копию и попали в основной репозиторий; созданные там записи (файл T111f8u16-tests.md в knowledge/status/reports и временные .pm/src_*.cs) удалены с побайтовой проверкой перед удалением, основной репозиторий возвращён в исходное состояние. Отчёт ведётся в копии.

### Подтверждено
- Заглушки возвращены в исходную форму внутри частичного класса LoginFeatureTests.Helpers.cs: вложенные sealed классы с прежними именами, телами, документацией и отступами исходника. StubView и StubHost снова private sealed, LoginProfilesStub и LoginSceneCheckStub снова вложенные internal sealed, как в оригинале.
- Помощникам возвращён private static, всего 10 строк: LoginFeatureTests.Helpers.cs строки 15, 20, 25, 30 (исходник 24, 29, 34, 346: Waiting, Done, Profile, Make); LoginDuoConfirmTests.Helpers.cs строки 25, 48, 56, 66 (исходник 38, 61, 98, 139: BuildLogin, Arrange, ContentText, Descendants); LoginPanelFitsTests.Helpers.cs строки 21, 45 (исходник 42, 66: BuildLogin, Arrange). Тексты тестов, имена тестов, имена файлов групп и разбиение по группам не менялись, других правок нет.
- Сверка дословности (.pm/verify_stubs.cjs, скрипт по брифу; непустые строки исходника из git show HEAD, проверка дословного вхождения с отступами в файлы групп): LoginFeatureTests 470 непустых, совпало 469, не совпало 1 (объявление класса, строка 22, стало partial); LoginDuoConfirmTests: непустых 236, совпало 235, не совпало 1 (строка 28); LoginPanelFitsTests: непустых 242, совпало 241, не совпало 1 (строка 28). Ожидание брифа выполнено: ровно одна несовпадающая строка на исходник, и это объявление класса. VERIFY PASS.
- Полная проверка копии: bash /c/work/dancelab/.pm/copy_check.sh u16 T111f8u16_fix, код выхода 0; в отфильтрованном выводе только строки Passed!, строк с error и warning нет; отказов 0; пройдено: DanceLab.Core.Tests 1015, DanceLab.Capture.Tests 93, DanceLab.Voice.Tests 22, DanceLab.View.Tests 1407 (как ожидалось).
- Скрипты и исходники сохранены в .pm копии: fix_stubs.cjs, verify_stubs.cjs, src_*.cs, copy_check_out.txt.

### Неверно или неточно
- Бриф: исходники по git show HEAD:tests/DanceLab.View.Tests/<имя>.cs. В копии u16 это не работает: в её HEAD оригиналов уже нет, разбор закоммичен в копии и оригиналы удалены коммитом. Исходники взяты из HEAD основного репозитория; совпадение всех номеров строк с отчётом разбора в копии и итоговая сверка дословности подтверждают, что это те же исходники.
- Бриф упомянул вынос наверх только StubView и StubHost; фактически верхнеуровневыми internal sealed стали и LoginProfilesStub с LoginSceneCheckStub (в исходнике они вложенные). Возвращены все четыре, иначе сверка дословности не сходится.

### Пропущено
- Нет.
