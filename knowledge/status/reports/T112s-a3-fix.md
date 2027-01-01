T112s-a3 fix: разнос PlayerSessionFaceTests до предела 200 строк кода.

Сделал: тест FaceBodyId_SetterWritesCapabilitySource_AndSkipsSourceWithoutAbility и заглушка
FaceCapableSource перенесены из tests/DanceLab.View.Tests/PlayerSessionFaceTests.cs в новый файл
tests/DanceLab.View.Tests/PlayerSessionFaceTests.Ability.cs (partial class, то же пространство имён,
класс в исходном файле помечен partial, в его комментарий добавлено указание на частичную часть).
Тела и имена тестов без изменений. Общая заглушка FakeSource осталась в исходном файле и видна
частичной части, дублей помощников нет.

Строки кода: PlayerSessionFaceTests.cs 206 до, 173 после; PlayerSessionFaceTests.Ability.cs 0 до,
43 после (подсчёт без пустых строк и комментариев, как у счётчика).

Прогнал: dotnet build tests/DanceLab.View.Tests/DanceLab.View.Tests.csproj (NuitrackNet задан):
exit 0, строк с error 0, строк с warning 0, журнал C:/work/dancelab/.pm/out/a3fix_build.out
(«Построение успешно завершено», «Предупреждений: 0»). node tools/code_size/code_size.ts 200:
over 200 code lines: 0.

Не подтвердил: точные числа пофайлового подсчёта от самого счётчика (он печатает только сводку);
после переноса тесты окна не запускались по брифу (сбой среды), зелёность даёт сборка.
