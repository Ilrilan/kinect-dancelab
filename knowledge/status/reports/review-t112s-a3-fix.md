Ревью первого контура: коммит 38a8056e (T112s-a3 fix, ветка t112a3fix), база 0047d3b1.
Копия: C:/work/dancelab-wt/t112a3fix. Сборка и тесты не запускались (по брифу).

Вердикт: блокирующих замечаний нет. Коммит является чистым разнесением одного теста вместе с его частной заглушкой в новый partial-файл, без изменения тестов; в коммите только три заявленных файла.

Блокирует

Пусто.

Стоит поправить

1. После переноса тесты не запускались, и это написано в отчёте исполнителя: knowledge/status/reports/T112s-a3-fix.md:19, строка «после переноса тесты окна не запускались по брифу (сбой среды), зелёность даёт сборка». Одна сборка не доказывает, что тест остался в наборе: после переноса основной файл больше не ссылается ни на тест, ни на заглушку (grep по слову FaceCapableSource в PlayerSessionFaceTests.cs после коммита пуст), поэтому гипотетическое невключение нового файла в компиляцию дало бы 0 ошибок и тихо потеряло бы тест. Включение косвенно подтверждается csproj (см. вопрос 3), но прямая проверка только одна: в прогоне на main у класса PlayerSessionFaceTests должно остаться 11 тестов, включая FaceBodyId_SetterWritesCapabilitySource_AndSkipsSourceWithoutAbility. Прошу ведущего при прогоне на main сверить это число.

Заметки

1. В рабочей копии лежит незакоммиченный файл commit-msg-1.txt (команда git status --short, вывод «?? commit-msg-1.txt»). В коммит он не попал, но перед любым git add -A в этой копии его надо удалить.

Ответы по вопросам

1. Перенос дословный, ничего не потеряно и не добавлено.
   - До: 11 атрибутов [Fact], [Theory] нет. Команда git show 0047d3b1:tests/DanceLab.View.Tests/PlayerSessionFaceTests.cs | grep -n "\[Fact\]\|\[Theory\]" -A 2 даёт строки 68, 82, 91, 102, 111, 126, 143, 155, 170, 190, 200.
   - После: 10 [Fact] в PlayerSessionFaceTests.cs (строки 69, 83, 92, 103, 112, 127, 144, 156, 171, 191) плюс 1 [Fact] в PlayerSessionFaceTests.Ability.cs:15. Итого 11.
   - Перенесён ровно один тест: FaceBodyId_SetterWritesCapabilitySource_AndSkipsSourceWithoutAbility (был PlayerSessionFaceTests.cs:201 на базе, стал PlayerSessionFaceTests.Ability.cs:16), вместе со своей частной заглушкой FaceCapableSource (была строка 218, стала PlayerSessionFaceTests.Ability.cs:33).
   - Построчное сравнение: diff <(удалённые строки старого файла) <(добавленные строки нового файла) выдал только два расхождения: «1,2c1,14» (в старом файле заменены строка комментария «/// сенсор не нужен.» и объявление «public class PlayerSessionFaceTests»; в новом файле это шапка из 14 строк: 4 using, namespace, комментарий класса, «public partial class PlayerSessionFaceTests») и «50c62,63» (убрана одна пустая строка в конце блока, добавлены две закрывающие скобки). Остальные 47 строк (атрибут, имя, тело, два Assert.Equal, вся заглушка) совпадают и идут в том же порядке.
   - Множество public-методов класса до и после совпадает: diff <(база | names) <(основной файл + новый файл | names) выдал «exit=0».

2. Да, с одним уточнением по using.
   - partial в обоих файлах: PlayerSessionFaceTests.cs:19 «public partial class PlayerSessionFaceTests», PlayerSessionFaceTests.Ability.cs:13 «public partial class PlayerSessionFaceTests». Модификаторы одинаковые (public, без sealed), как и на базе (строка 18 «public class PlayerSessionFaceTests»).
   - Пространство имён то же, в обоих файлах блочное: PlayerSessionFaceTests.cs:7 и PlayerSessionFaceTests.Ability.cs:6 «namespace DanceLab.View.Tests».
   - using: в новом файле подмножество старого. PlayerSessionFaceTests.cs:1-5: System, System.Collections.Generic, DanceLab.Capture, DanceLab.Player, Xunit. PlayerSessionFaceTests.Ability.cs:1-4: System, DanceLab.Capture, DanceLab.Player, Xunit. System.Collections.Generic перенесённому коду не нужен, коллекций в нём нет.
   - Дублей помощников нет: PlayerId, OtherId, MakeFrame, FaceDict, MakeSession, FakeSource остались только в основном файле (строки 21, 22, 25, 37, 64, 202), FaceCapableSource есть только в новом (строка 33). Заглушку FakeSource перенесённый тест берёт из основной части (PlayerSessionFaceTests.Ability.cs:26 «var plain = new FakeSource();»), внутри одного класса это законно.
   - Порядок прежний: перенесённый тест был последним по порядку в классе и остался последним, взаимный порядок остальных десяти не менялся (номера их строк сдвинулись ровно на +1). Видимость прежняя: тест public void, заглушка private sealed class, константа PlayerId осталась private в основной части.
   - Комментарий нового файла соответствует содержимому (PlayerSessionFaceTests.Ability.cs:9 «Частичная часть PlayerSessionFaceTests: тесты способности источника позы из T112s-a3.»).

3. Да. Команда git show --stat 38a8056e: три файла, «3 files changed, 85 insertions(+), 50 deletions(-)»: knowledge/status/reports/T112s-a3-fix.md (+19), tests/DanceLab.View.Tests/PlayerSessionFaceTests.Ability.cs (+63), tests/DanceLab.View.Tests/PlayerSessionFaceTests.cs (+3/-50). Файлов commit-msg*.txt в коммите нет. Родитель коммита и main оба равны 0047d3b1 (git rev-parse --short).
   Дополнительно: tests/DanceLab.View.Tests/DanceLab.View.Tests.csproj не содержит ни Compile Include/Remove, ни EnableDefaultCompileItems (grep по слову Compile нашёл только строку 3 «<TargetFramework>net48</TargetFramework>»), то есть новый файл попадает в сборку стандартной маской, как и соседние файлы вида Tests.Часть.cs (например, AttemptFeatureTests.Actions.cs, ConfirmMethodsMaskTests.Helpers.cs). Имя PlayerSessionFaceTests.Ability.cs соответствует принятому в проекте образцу.

Не подтверждено

- Сборка (0 ошибок, 0 предупреждений): не запускалась по брифу.
- code_size: счётчик не запускался. Мой простой подсчёт (непустые строки, не начинающиеся с //) даёт те же числа: PlayerSessionFaceTests.cs 206 -> 173, PlayerSessionFaceTests.Ability.cs 0 -> 43.
- Прогон тестов: число тестов класса и зелёность перенесённого теста не подтверждены (см. «Стоит поправить», пункт 1).
- Журнал сборки C:/work/dancelab/.pm/out/a3fix_build.out не читался.
- TreatWarningsAsErrors и Nullable в csproj тестов не заданы (grep пуст); Directory.Build.props не читался, вне рамок брифа.

Просмотрено: tests/DanceLab.View.Tests/PlayerSessionFaceTests.cs, tests/DanceLab.View.Tests/PlayerSessionFaceTests.Ability.cs, knowledge/status/reports/T112s-a3-fix.md, tests/DanceLab.View.Tests/DanceLab.View.Tests.csproj (grep) - вызовов инструментов: 4
