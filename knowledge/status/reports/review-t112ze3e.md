# Ревью T112ze3e (копия C:/work/dancelab-wt/t112ze3e, HEAD 77682d63 относительно b7a4532b)

Вердикт: блокирующего нет

Ревью T112z-e3-e: HEAD 77682d63 относительно b7a4532b (8 файлов, +75 и -24). Ничего не собиралось и не запускалось, git только чтение.

Стоит поправить

1. tools/player/Regression/E2eGamePreview.cs:130-131, комментарий при снятом FAIL читается наоборот: «Кнопку вне предложения строит» / «только экран предложения (PreviewScreens.BuildOffer)». Буквально выходит, что кнопку вне предложения строит экран предложения; смысл обратный: кнопку строит только экран предложения, поэтому вне предложения её нет. Комментарий также не говорит, что SKIP теперь покрывает и экран предложения (раньше там был FAIL) и почему это допустимо. Вариант текста: «Кнопку строит только экран предложения (PreviewScreens.BuildOffer), вне предложения её нет. Отсутствие на самом предложении уже покрыто FAIL входа (RequireButton :92, пресс :100-101), поэтому здесь SKIP с именем экрана».

Подтверждено (по вопросам 1-7)

1. Главное: обязательный отказ не стал пропуском.
   - Дифф: на базе :128-141 стояло `if (window.preGame.CurrentScreen == PreGameScreen.PreviewOffer)` с `walk.StepFact(PreGameScreen.PreviewOffer, "жест", false, ...)` и ветка `else { walk.SkipFact(...) }`. Теперь E2eGamePreview.cs:132-134 безусловно: `walk.SkipFact(PreGameScreen.PreviewOffer, "жест", "кнопки «Сразу танцевать» нет: экран " + window.preGame.CurrentScreen + ", попытка ведёт «Танцевать» с карточки");`
   - FAIL с именем кнопки «Посмотреть» и экраном остался там, где кнопка обязательна: E2eGamePreview.cs:92 `var watch = walk.RequireButton("Посмотреть", PreGameScreen.PreviewOffer, "«Посмотреть» предложения");`, E2eWalkChecks.cs:21 `StepFact(screen, "жест", false, detail, "кнопки «" + text + "» нет на экране " + screen);`, счёт отказа E2eWalk.cs:53-56 `if (!ok) { Fails++; }`. Строки :92-98 диффом не тронуты.
   - В RunAttemptFromOffer (E2eGamePreview.cs:123, private, других вызовов в файле нет) два входа, оба после напечатанного FAIL: :93-97 (watch == null, FAIL от RequireButton) и :100-105 (`if (!await walk.GesturePressGame(watch, "preview", ...)`; E2eGameWalk.cs:84-85 `var ok = await AwaitGame(...)` и `StepGame(state, "жест", ok, label, null, note);`, Fails++ на E2eGameWalk.cs:26-29). До :92 путь идёт только при offered == true (:84-86, предикат `window.preGame.CurrentScreen == PreGameScreen.PreviewOffer`), иначе :89 уходит в RunAttemptToFinal и в RunAttemptFromOffer не попадает.
   - Вывод: каждый SKIP на :132 идёт ровно за одним FAIL по причине входа. Формально SKIP печатается и на экране предложения (раньше там был FAIL), но счёт Fails и вердикт прогона не меняются ни на одном достижимом пути, имя кнопки и фактический экран остаются в строке SKIP. Обязательность предложения держится на RequireButton «Посмотреть» (:92).
   - Кнопку строит только предложение: единственная сборка этого текста в продукте PreviewScreens.cs:42 `new BandItem("Сразу танцевать", CommandKind.Press, Targets.PreviewDance));` (grep по tools/player без Regression).
   - Логика возврата не тронута: :136 `return await ReturnToCardAndAttempt();` как на базе; отчёт исполнителя (T112z-e3-e.md, пункт 6) соответствует диффу.
   - Прогон e2e: не подтвердил (запрещено брифом).
2. tests/DanceLab.Core.Tests/StripMathTests.cs:54 `Assert.Equal(0.165, StripMath.ExplainTopFrac);`, :56 `Assert.Equal(0.13, StripMath.RowTopFrac - StripMath.ExplainTopFrac, 12);`. Соседние пять литералов :49-53 (0.774, 0.164, 0.295, 0.308, 6). Член существует: src/DanceLab.Core/Gestures/StripMath.cs:31 `public const double ExplainTopFrac = 0.165;`.
3. tests/DanceLab.View.Tests/PreGameHintsTests.cs:22, summary перечисляет шесть тем: «Записей», «Ракурсов эталона», «Ракурса», «титул «Ракурса» на голосовом пути», «услышанная фраза в шапке», «стрелки исполнений в слотах». [Fact] на :29, :53, :70, :88, :117, :138 (методы :30, :54, :71, :89, :118, :139), ровно шесть.
4. tests/DanceLab.View.Tests/NextUpExplainFitsTests.cs:151 `private static Rect BaseAdviceCardRect(double width)`, вызов :140 `Assert.Equal(BaseAdviceCardRect(width), cardRect);`, остатков ShortAdviceCardRect в tests, tools, src нет (grep: 0). Комментарии :138-139 и :149-150 соответствуют текстам: Advice (:28-30, его подаёт Feed :57-61, помощник :154 строит экран с Feed), LongAdvice (:33-38). Других изменений в файле нет (два куска диффа @@ -136 и @@ -146).
5. tools/player/NextUpScreen.cs:1-3, шапка: совет модели в поле содержания над рядом (T112z-e3-c), строка состояния подсказке жеста и голоса. Не противоречит :19-23 (тот же текст в summary класса) и :147-160 (:155-157 текст пояснения из adviceMain и adviceNote, :160 `setStatusLine(statusHint());`). Изменены только строки шапки (кусок диффа @@ -1,5 +1,6 @@).
6. knowledge/status/reports/T112z-e3-c.md:12 (кусок @@ -9,7 +9,7 @@, четвёртая строка): счёт «2619 из 2619» заменён на «Актуальные цифры тестов» со ссылкой на отчёт T112z-e3-b-c. knowledge/status/reports/T112z-b1-e-d.md:10: из двух строк «(200» и «210); снимается на всех путях» (в базе) стало «(200-210); снимается на всех путях». knowledge/status/reports/T112z-e3-e.md:3 «Статус: сделано», пункты 1-7 соответствуют восьми файлам диффа.
7. Общее:
   - Запрещённого ввода в диффе нет (только assert строки, комментарии, тексты отчётов и замена печати SKIP).
   - Тесты не ослаблены, кроме разобранного в пункте 1.
   - Строк кода без комментариев и пустых: StripMathTests 174, PreGameHintsTests 174, NextUpExplainFitsTests 149, NextUpScreen 146, E2eGamePreview 175, совпадает с отчётом, всё до 200.
   - Методы до 80: E2eGamePreview самый длинный RunPreviewAndFinal :80-118, NextUpScreen Rebuild :88-127, NextUpExplainFitsTests ExplainFits :83-147, StripMathTests все отрезки между [Fact] не длиннее 18 строк кода, последний метод PreGameHintsTests :138-конец 77 строк кода.
   - Два пропущенных теста Core не из этого диффа: в Core изменён только StripMathTests.cs:54-56 (три строки Assert, без Skip); grep «Skip =» по tests/DanceLab.Core.Tests даёт 0 строк, механизм пропусков другой, источник двух пропусков не подтвердил.
   - View 2656 из 2656, Core 1092 прошло и 2 пропущено, COPY TEST RESULT: OK: не подтвердил (прогон запрещён), цифры взяты из отчёта исполнителя.

Заметки

1. В фазе показа наличие «Сразу танцевать» на здоровом предложении ничем не утверждается FAIL и не утверждалось до диффа: при удавшемся прессе путь идёт :107-117 мимо RunAttemptFromOffer. Обязательная проверка этой кнопки на предложении есть в основной части: E2eGame.cs:115 `var now = walk.RequireButton("Сразу танцевать", PreGameScreen.PreviewOffer, "«Сразу танцевать» предложения");`. К диффу претензии нет.
2. E2eGamePreview.cs:129 и T112z-e3-e.md:19 ссылаются на «:93», а вызов RequireButton стоит на :92 (:93 это `if (watch == null)`).
3. В summary PreGameHintsTests.cs:22 порядок тем не совпадает с порядком тестов (титул «Ракурса» :89 назван раньше услышанной фразы :71), на полноту не влияет.

Просмотрено: git diff b7a4532b..77682d63 целиком (8 файлов); целиком tools/player/Regression/E2eGamePreview.cs, tools/player/NextUpScreen.cs, tests/DanceLab.View.Tests/NextUpExplainFitsTests.cs; точечно tests/DanceLab.View.Tests/PreGameHintsTests.cs, tests/DanceLab.Core.Tests/StripMathTests.cs, tools/player/Regression/E2eWalkChecks.cs:16-25, E2eWalk.cs:49-83, E2eGameWalk.cs:22-34 и 75-99, src/DanceLab.Core/Gestures/StripMath.cs:31, tools/player/PreviewScreens.cs:42, E2eGame.cs:115; бриф review-t112ze3e.md. Вызовов инструментов: 11
