# T110g3: экран входа, два остатка: ряд кнопок «Это вы?» переносится на следующую строку, проверка регрессии «кнопки ряда входа внутри площади», аксессоры читают LoginDuoConfirmOffer

## Ход работы

- Старт. Прочитан бриф, найдены строки loginButtons (PreGameChrome.cs 645, 1621-1622) и аксессоры (PreGameChrome.Login.cs 51-72). Читаю участки кода и тестов.
- Правки внесены:
  - PreGameChrome.cs: поле loginButtons и его создание - WrapPanel вместо StackPanel, комментарий про перенос (T110g3);
  - PreGameChrome.Login.cs: четыре аксессора (LoginDuoConfirmButton, LoginDuoDeclineButton, LoginDuoConfirmHeading, LoginDuoConfirmNote) читают LoginDuoConfirmOffer, у кнопок осталась проверка видимости; LoginStateBounds уже есть, новый не нужен;
  - LoginPanelFitsTests.cs: два факта (1265x715 перенос и все кнопки в блоке состояния; 1920x1080 одна строка и в блоке состояния) + помощники FeedSuggest, ButtonBounds, Inside;
  - PreGameLoginRegression.cs: шаг 1b-1-проверка «Это вы?» в сегменте входа, закрытый метод CheckLoginSuggestRowInArea + помощники, состояние ряда возвращается прежнее.
- Запускаю сборку и тесты.
- Первая сборка: ошибка CS1503 - FindDuoButton в PreGameChrome.Login.cs принимал StackPanel, а ей теперь передаётся WrapPanel (loginButtons). Параметр сменён на Panel (это и есть «всё, что читало loginButtons как StackPanel»). Пересборка: 0 warnings, 0 errors.
- Тесты: Voice 9 и 1 пропуск; Core всего 597 (595 прошло, 2 пропуска SkippableFact без фикстур data в копии, мой дифф Core не трогает); Capture 57; View всего 901 (899 + 2 новых), 900 прошло, 1 упал.
- Упавший тест: LoginDuoConfirmTests.ConfirmOfferOn_ShowsQuestionButtons_HidesDigit, строка 182 читает Parent кнопки вопроса как StackPanel (rowButtons = (confirm!.Parent as StackPanel)?...), родитель теперь WrapPanel, получается -1 вместо 2. Файл вне списка задачи, по запрету брифа не правил: нужно tests/DanceLab.View.Tests/LoginDuoConfirmTests.cs, правка одной строки (as StackPanel -> as Panel).
- eolchk: files 4, problems 0.

## Итог

### Сделал

- tools/player_trial/PreGameChrome.cs: ряд кнопок входа loginButtons - WrapPanel вместо StackPanel (поле 645, создание 1621 с комментарием T110g3 о переносе по ширине блока состояния).
- tools/player_trial/PreGameChrome.Login.cs: аксессоры LoginDuoConfirmButton, LoginDuoDeclineButton, LoginDuoConfirmHeading, LoginDuoConfirmNote читают LoginDuoConfirmOffer (у кнопок осталась проверка видимости своей кнопки); FindDuoButton принимает Panel вместо StackPanel.
- tests/DanceLab.View.Tests/LoginPanelFitsTests.cs: два факта T110g3 - SuggestLogin_LowArea_RowWrapsInsideStateBlock (1265x715: три кнопки целиком в блоке состояния, «Новый профиль» на второй строке) и SuggestLogin_LargeWindow_SingleRowInsideStateBlock (1920x1080: одна строка, в блоке состояния); помощники FeedSuggest, ButtonBounds, Inside. Внутренний аксессор границ блока уже был (LoginStateBounds), новый не добавлял.
- tools/player_trial/Regression/PreGameLoginRegression.cs: шаг 1b-1-проверка «Это вы?» в сегменте входа после утверждений ритуала: закрытый метод CheckLoginSuggestRowInArea подводит ряд к предложению (сходство «Демо» между KnownAt и SuggestAt), UpdateLayout, проверяет три кнопки на InPlayArea и вхождение в блок состояния, затем возвращает ряд прежним SetRitual(savedState, savedMatch); помощники LoginButtonBounds, Inside.

### Прогнал

- dotnet build DanceLab.sln: 0 Warning(s), 0 Error(s).
- dotnet test DanceLab.sln --no-build: Voice 9 прошло, 1 пропуск; Core всего 597, прошло 595, пропущено 2 (SkippableFact без фикстур data, в копии data нет, до задачи так же - дифф Core не касается); Capture 57 прошло; View всего 901, прошло 900, упал 1 (см. «Не подтвердил»); новые два факта View прошли.
- node .pm/tools/eolchk.cjs .pm/files.txt: files 4, problems 0.

### Не подтвердил / проблемы

- Нужно: tests/DanceLab.View.Tests/LoginDuoConfirmTests.cs. Причина: тест ConfirmOfferOn_ShowsQuestionButtons_HidesDigit строкой 182 читает Parent кнопки вопроса как StackPanel; с переносом ряда на WrapPanel приведение даёт null, rowButtons = -1 вместо 2, тест падает. Файл вне списка задачи, по запрету брифа не правил; правка одна строка (as StackPanel -> as Panel), поведение не меняет.
- Шаг регрессии pregame с окном не запускал: запрещено брифом (прогон делается в основной папке, его делает ведущий).
- Правка теста по разрешению ведущего (файл добавлен в список задач): tests/DanceLab.View.Tests/LoginDuoConfirmTests.cs, строка 182 - приведение родителя кнопки вопроса as StackPanel заменено на as Panel (смысл проверки не менялся, другие строки файла не тронуты). Пересборка и повторный прогон: 0 Warning(s), 0 Error(s); Voice 9 прошло, 1 пропуск; Core всего 597 (595 прошло, 2 пропуска без фикстур data, как до задачи); Capture 57 прошло; View всего 901, все 901 прошли, строк Failed нет. eolchk: files 5, problems 0.
