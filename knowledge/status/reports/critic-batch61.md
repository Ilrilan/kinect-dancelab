# Критик, партия 61: второй контур трёх фич (T110g3, T110k, T109t5e)

Смысл проверки: три фичи, которых не было на момент вопроса владельца о полноте фич, сделаны 24.12.2026 и приняты ведущим первым контуром. Критик по коду HEAD b754880 сверил 19 утверждений ведущего (код, тесты, отчёты исполнителей, журналы прогонов) и независимо собрал и протестировал основную папку.

Как проверял: чтение кода и дифов коммитов задач, поиск по именам, самостоятельные сборка и тесты в основной папке, чтение журналов прогонов скриптом ведущего. Расход критика: 0,20 млн токенов, 23 вызова, 10 минут.

Разбор различий ведущего (24.12.2026): замечаний к коду нет. Два «неточно» относятся к формулировкам брифа. Пункт 4: фраза ведущего «верх „Новый профиль“ не ниже низа „Это я“» двусмысленна: в тесте `newProfile.Top >= itIsMe.Bottom - 0.5`, то есть по экранным координатам (ось Y растёт вниз) верх второй строки стоит на уровне низа первой строки или ниже его; код верен. Пункт 7: перечень использований `loginButtons` в брифе был неполным (есть ещё объявление поля, передача в `FindDuoButton` и три установки `Visibility`); ядро утверждения (вне `PreGameChrome` поле не используется, к другому типу не приводится) подтверждено. Расхождение с исполнителем по числу целей на «Изменить профиль» (6 вместо 7) поймано прогоном 130 с окном и поправлено коммитом b754880 до критика.

## Отчёт критика, партия 61

Ветка main, HEAD b754880.

### Подтверждено

1. tools/player_trial/PreGameChrome.cs:646 `private readonly WrapPanel loginButtons;`, :1626 `loginButtons = new WrapPanel();` без Orientation, установки Orientation нет (grep loginButtons по tools/player_trial), у WrapPanel значение по умолчанию горизонтальное.
2. tools/player_trial/PreGameChrome.Login.cs:52, 56, 60, 65: четыре свойства читают LoginDuoConfirmOffer; :74 `LoginDuoConfirmOffer => loginDuoConfirmOffer && !duoLoginOn && !remeasureMode`; трёхчленное условие внутри четырёх свойств не повторено.
3. PreGameChrome.Login.cs:92 `private static Button? FindDuoButton(Panel panel, string text)`; :108 передан loginButtons (WrapPanel), :89-90 duoLeftRow, duoRightRow, duoLeftExtra, duoRightExtra (StackPanel, PreGameChrome.cs:709, 711, 714, 716).
5. tests/DanceLab.View.Tests/LoginDuoConfirmTests.cs:182 `rowButtons = (confirm!.Parent as Panel)?.Children.Count ?? -1;` (именно Panel).
6. tools/player_trial/Regression/PreGameLoginRegression.cs:110 вызов сразу после блока проверок 1b (:97-104); :215 SetRitual с suggestSimilarity (предложение «Это вы?»); три утверждения :222 «ряд из трёх кнопок построен», :226 «кнопки ряда входа внутри площади», :230 «кнопки ряда входа внутри блока состояния»; возврат :221 `SetRitual(savedState, savedMatch, string.Empty)`, он стоит после чтения границ (:217-220) и перед тремя утверждениями.
8. tools/player_trial/MainWindow.cs:1549 и :1567 `UserAtReferenceRoot = true` у зон; secondGhost объявлен :332 без флага; grep UserAtReferenceRoot по tools: установок у secondGhost нет.
9. `grep -rn -e "zoneAxis" -e "ZoneSmoothWindowSec" tools src tests --include=*.cs` вернул пусто.
10. tools/player_trial/MainWindow.Duo.cs:369-370 сигнатура UpdateZoneSide без dt; ветки :401 и :417 строят одинаковый `new ZoneFrame(scale, floor, refRoot.X, refRoot.Z, refRoot.X, refRoot.Z)`.
11. tests/DanceLab.View.Tests/LoginLayoutTests.cs:207 факт; :223 Assert.False(second), :224-225 Assert.True для zoneLeft и zoneRight.
12. specs/player/trial-duel.md:127 и :140: «ось середины зоны всегда корень эталона» с пометкой T110k; старой фразы про выбор оси по сглаженному корню игрока в файле нет (файл прочитан целиком, 196 строк; в :140 только историческая ремарка «до T110k ось шла по сглаженному положению игрока»).
13. tools/player_trial/Regression/PreGameUiChecks.cs:76 `AssertScreenFits(string label, bool assert = true, int? expectedTargets = null)`; :100-107 при HasValue проверка `screenTargets.Count == expectedTargets.Value` после проверки Fits (:98).
14. Пять числовых вызовов: CatalogBrowseRegression.cs:207 (5), :228 (6), PreGameProfileEditorRegression.cs:89 (7), UiRegression.cs:1061 (5), :1129 (5); других числовых нет; именованный аргумент ещё встречается в транзитном вызове обёртки UiRegression.cs:91 (передаёт параметр дальше, числа не задаёт).
15. UiRegression.cs:89-94: вызов uiChecks.AssertScreenFits, затем `failures.AddRange(uiRegressionChecks.Failures)` и `Clear()`; итог прогона считается по failures.Count: :1309 RESULT PASS/FAIL, :1310-1312 статус FAIL, то есть отказ помощника валит прогон ui.
16. git show 92a429e: в LayoutFitsSceneCheckTests.cs «целей три» заменено на «целей четыре», проверка Assert.Equal(4, layout.TotalCount) (LayoutFitsSceneCheckTests.cs:51) в диф не входит; в LayoutFitsViewsTests.cs «целей пять с шапкой» заменено на «целей жеста шесть (шапка и три кнопки)», одна исходная строка переформована в две (1 удаление, 2 добавления), проверка Assert.Equal(6, layout.TotalCount) (LayoutFitsViewsTests.cs:40) не менялась.
17. knowledge/status/reports/T109t5e-target-counts.md:38 раздел «Правка после прогона с окном (24.12.2026)»; число 6 упоминается только как исправленная ошибка исполнителя, в :8, :20, :34, :42 везде утверждается, что верно 7.
18. Сборка: 0 Warning(s), 0 Error(s). Тесты: Core 597 Passed, Capture 57 Passed, View 901 Passed, Voice 10 Passed, Failed: 0 во всех четырёх строках.
19. node .pm/log_targets.cjs: pregame «изменение профиля» целей 7, ожидалось 7, PASS (плюс строка отказа прошлого прогона 130 «целей 7, ожидалось 6», допущенная брифом как история); catalog «ракурсы эталона» 5 и 5 PASS, «ракурсы эталона: два ракурса» 6 и 6 PASS; ui две строки «показ закончен» 5 и 5, обе PASS.

### Неверно или неточно

4: неточно. Части про 1265x715 (:209), три кнопки Inside (:222), 1920x1080 (:238), равенство верхов с точностью 0,5 (:251) и Inside (:255) совпали, но фраза «верх „Новый профиль“ не ниже низа „Это я“» перевёрнута: tests/DanceLab.View.Tests/LoginPanelFitsTests.cs:226 требует `newProfile.Top >= itIsMe.Bottom - 0.5`, то есть верх «Новый профиль» на второй строке, по координате Y не меньше низа «Это я»; комментарий теста :204 говорит «её верх ниже низа „Это я“».

7: неточно. Ядро верно: вне PreGameChrome loginButtons не используется, к другому типу не приводится. Но перечисление «только присваивание, добавление в loginState, чтение Children и ключ ряда» неполно: grep также показывает объявление поля (PreGameChrome.cs:646), передачу в FindDuoButton (PreGameChrome.Login.cs:108) и три установки Visibility (PreGameChrome.Login.cs:500, 613, 630).

### Пропущено

Нет.

Полный прогон: `DOTNET_CLI_UI_LANGUAGE=en dotnet build DanceLab.sln -v q -nologo` (0 Warning(s), 0 Error(s)) и `DOTNET_CLI_UI_LANGUAGE=en dotnet test DanceLab.sln --no-build` (Core 597, Capture 57, View 901, Voice 10, все Passed, Failed: 0).
