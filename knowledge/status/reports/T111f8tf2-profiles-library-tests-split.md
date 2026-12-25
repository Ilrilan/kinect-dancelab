# T111f8tf2: тест библиотеки профилей длиннее нормы, разнести на файлы

## Сделано

- Разнесение tests/DanceLab.View.Tests/ProfilesLibraryTests.cs (до: 325 строк кода): помощники (Recorder, MakeLibrary, Profiles, Attempt, Attempts, Pick, Picks, Catalog, FindIn) вынесены в ProfilesLibraryTests.Helpers.cs (public partial class ProfilesLibraryTests, тела слово в слово); факты CountProfilesPages_GrowsWithProfilesAndTurnsStayInBounds и IsProfileScreen_CoversProfileSubtree вынесены в ProfilesLibraryPagingTests.cs (тела слово в слово), в исходном файле остались пять фактов группы входов (три факта SetProfiles, SetHistoryAndSetRecommendations, SetAdvice). Имена фактов, тела и число фактов не менялись, всего 7.
- Способ для paging-файла: дублирование закрытых копий помощников (Recorder, MakeLibrary, Profiles), а не общий partial-файл. Причина: partial-классы не делят закрытые члены, копии помощников нужны в обоих вариантах; общий файл получил бы обе копии в одном файле (около 220 строк кода) и нарушил бы норму 200, при дублировании в норму укладывается каждый файл (образец: PlayerFlowPreGameLoginConfirmRowsTests.cs).
- Размеры после (node C:/work/dancelab/.pm/locfile.cjs):
   179  tests/DanceLab.View.Tests/ProfilesLibraryTests.cs
   105  tests/DanceLab.View.Tests/ProfilesLibraryTests.Helpers.cs
   108  tests/DanceLab.View.Tests/ProfilesLibraryPagingTests.cs
- Самопроверка отступов (git diff по ProfilesLibraryTests.cs + pairs_norm): pairs 172, same 1, wsonly 0, differs 1, unpaired 170
- Прогон точечный (bash /c/work/dancelab/.pm/copy_test.sh tf2-tests tf2 view ProfilesLibrary): Passed!  - Failed:     0, Passed:     7, Skipped:     0, Total:     7, Duration: 1 s - DanceLab.View.Tests.dll (net48)

## Неверно или неточно

- Нет.

## Пропущено

- Нет.

## Итог ведущего (первый контур)

- Причина задачи: исполнитель T111f8pr2 сдал тестовый файл на 325 строк кода, а ведущий принял его, не сверив размер тестового файла (общий бриф требует не больше 200). Ошибка ведущего. Урок: в первом контуре сверять размеры всех новых файлов, включая тесты.
- Сверка строк (split_norm.cjs): из 325 строк кода старого файла не совпала одна, объявление класса (стало `public partial`); все факты и помощники нашлись в трёх новых файлах. Сверка отступов (pairs_norm.cjs): 0 пар, изменившихся только пробелами.
- Точечный прогон в копии (журнал tf2_one.out): сборка без ошибок и предупреждений, `Passed!` 7, отказов 0.
- Бюджет превышен на два вызова (17 вместо 15): одна итерация правки недостающей строки using.
- Расход: 17 вызовов, около 0,53 миллиона токенов.
