# T111f8pg4: виды-части экрана входа (LoginScenesView, LoginStateBlockView, LoginDuoPanelView)

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/pg4-login (ветка pg4-login)

## Ход работы

- Создан файл отчёта.
- Читаю исходник PreGameChrome.cs (кусок конструктора экрана входа) и объявления полей в PreGameChrome.Login.cs.
- Прочитан кусок конструктора (строки 605-827), объявления в PreGameChrome.cs 227-326 и PreGameChrome.Login.cs 856-879, разведка facts-login-remainders.md (раздел 3) и facts-pregame-chrome-members.md (строки «вход соло», «вход вдвоём, сцена», «блок входа», «вход вдвоём, панель», «вход поверх»).
- Проверка рефлексии: grep по `GetField("<имя>")` для всех 33 имён в tests и tools: 0 вхождений, правки тестовых файлов не нужны (пункт 6 общего брифа).

## Таблица разбора

| элемент | где объявлен | кто читает кроме куска | что уехало в подвид | что стало |
| --- | --- | --- | --- | --- |
| loginScreen | Chrome.cs 229 | UpdateLoginPanelSizes, границы входа, «вход поверх» | строки, колонки, добавления детей | поле класса, параметр LoginScenesView |
| loginUserScene | Login.cs 858 | BuildLoginUserSceneHost (при построении подвида), UpdateLoginPanelSizes, ApplyLoginSceneView, SetRitualScene, LoginUserScene | настройка ReferenceOpacity 0 | поле класса (читается делегатом при построении подвида, T111f8pg1), параметр LoginScenesView |
| loginLeaderScene | Login.cs 857 | UpdateLoginPanelSizes, ApplyLoginSceneView, SetRitualScene, LoginLeaderScene | создание | LoginScenesView, переходник |
| loginLeaderFrame | Chrome.cs 274 | LoginLeaderFrameBounds | создание | LoginScenesView, переходник |
| loginUserFrame | Chrome.cs 276 | LoginUserFrameBounds | создание | LoginScenesView, переходник |
| loginLeaderPanel | Chrome.cs 279 | UpdateLoginDuo | создание, расстановка | LoginScenesView, переходник |
| loginUserPanel | Chrome.cs 281 | UpdateLoginDuo | создание, расстановка | LoginScenesView, переходник |
| loginLeaderLabel | Chrome.cs 285 | UpdateLoginPanelSizes | создание (out-параметр, кортеж) | LoginScenesView, переходник |
| loginUserLabel | Chrome.cs 287 | UpdateLoginPanelSizes | создание (out-параметр, кортеж) | LoginScenesView, переходник |
| loginDuoLeft | Chrome.cs 293 | SetRitualSceneDuo | создание, длины, сетка | LoginScenesView, переходник |
| loginDuoCenter | Chrome.cs 295 | SetRitualSceneDuo | создание, длины, сетка | LoginScenesView, переходник |
| loginDuoRight | Chrome.cs 297 | SetRitualSceneDuo | создание, длины, сетка | LoginScenesView, переходник |
| loginDuoSceneFrame | Chrome.cs 271 | LoginDuoSceneFrameBounds, SetRitualSceneDuo | создание, колонка/ряд/охват | LoginScenesView, переходник |
| loginState | Chrome.cs 291 | UpdateLoginState, LoginStateBounds | создание и сборка | LoginStateBlockView, переходник |
| loginHeading | Login.cs 860 | UpdateLoginState | создание | LoginStateBlockView, переходник |
| loginNote | Login.cs 862 | UpdateLoginState | создание | LoginStateBlockView, переходник |
| loginDigit | Chrome.cs 263 | UpdateLoginState, UpdateLoginDuo | создание | LoginStateBlockView, переходник |
| loginDigitCaption | Chrome.cs 266 | UpdateLoginState, UpdateLoginDuo | создание | LoginStateBlockView, переходник |
| loginProgress | Login.cs 864 | UpdateLoginState | создание | LoginStateBlockView, переходник |
| loginButtons | Login.cs 867 | UpdateLoginState, RebuildLoginButtons, AddCommandLoginButton | создание | LoginStateBlockView, переходник |
| duoLeftSoloButton | Chrome.cs 307 | UpdateLoginDuo, LoginDuoSideButton | создание, команды | LoginDuoPanelView, переходник |
| duoRightSoloButton | Chrome.cs 309 | UpdateLoginDuo, LoginDuoSideButton | создание, команды | LoginDuoPanelView, переходник |
| duoPlayButton | Chrome.cs 305 | UpdateLoginDuo | создание, команда | LoginDuoPanelView, переходник |
| duoConfirmButton | Chrome.cs 323 | RebuildLoginButtons | создание, команда | LoginDuoPanelView, переходник |
| duoDeclineButton | Chrome.cs 326 | RebuildLoginButtons | создание, команда | LoginDuoPanelView, переходник |
| duoLeftBar | Chrome.cs 301 | UpdateLoginDuo | создание | LoginDuoPanelView, переходник |
| duoRightBar | Chrome.cs 303 | UpdateLoginDuo | создание | LoginDuoPanelView, переходник |
| duoLeftRow | Chrome.cs 312 | UpdateLoginDuo | сборка (инициализатор снят) | LoginDuoPanelView, переходник |
| duoRightRow | Chrome.cs 314 | UpdateLoginDuo | сборка (инициализатор снят) | LoginDuoPanelView, переходник |
| duoLeftExtra | Chrome.cs 317 | RebuildDuoExtraRow | сборка (инициализатор снят) | LoginDuoPanelView, переходник |
| duoRightExtra | Chrome.cs 319 | RebuildDuoExtraRow | сборка (инициализатор снят) | LoginDuoPanelView, переходник |
| duoLeftLine | Login.cs 878 | UpdateLoginDuo | сборка (инициализатор снят) | LoginDuoPanelView, переходник |
| duoRightLine | Login.cs 879 | UpdateLoginDuo | сборка (инициализатор снят) | LoginDuoPanelView, переходник |
| loginDuoPanel | Chrome.cs 299 | UpdateLoginDuo, LoginDuoRowsBounds | создание и заполнение (инициализатор снят) | LoginDuoPanelView, переходник |

Итого: 33 элемента куска; 31 становится переходником, loginScreen и loginUserScene остаются полями класса (loginUserScene читает делегат BuildLoginUserSceneHost прямо при построении LoginScenesView, правило пункта 5 общего брифа).

- Написаны три подвида: LoginScenesView.cs (146 LOC, конструктор 20 LOC кода + два закрытых построителя), LoginStateBlockView.cs (64 LOC), LoginDuoPanelView.cs (74 LOC). Конструктор класса заменён на создание подвидов и финальную расстановку; добавлена обёртка MakeLoginScenePanelTuple (панель и подпись кортежем).
- Строки кода главного файла: PreGameChrome.cs до 530, после 374; PreGameChrome.Login.cs до 686, после 661 (только строки объявлений).
- Правки объявлений в другой части класса (PreGameChrome.Login.cs), все на строку-переходник: loginLeaderScene, loginHeading, loginNote, loginProgress, loginButtons, duoLeftLine (инициализатор снят), duoRightLine (инициализатор снят). loginUserScene не менялась (осталась полем).
- Быстрая сборка PlayerTrial без ошибок и предупреждений (свойство NuitrackNet как в copy_check.sh).
- dead_fwd2: unused 3, все чужие и до задачи (Features/LoginFeature.cs:123 EnterDuo, MainWindow.Duo.cs 71 и 74); в новых файлах и PreGameChrome неименованных строк нет.
- Тесты написаны: LoginScenesViewTests (4 факта), LoginStateBlockViewTests (3 факта), LoginDuoPanelViewTests (3 факта). Запускаю полную проверку copy_check.
- Полная проверка: bash /c/work/dancelab/.pm/copy_check.sh pg4-login pg4: build exit 0, ошибок 0; Core Passed! 1085 (2 пропуска), Capture Passed! 93, Voice Passed! 22 (1 пропуск), View Passed! 2296 (0 пропусков), test exit 0.

## Сделано

- Три подвида: tools/player_trial/LoginScenesView.cs (146 LOC), LoginStateBlockView.cs (64 LOC), LoginDuoPanelView.cs (74 LOC); построение перенесено из конструктора класса слово в слово, порядок детей тот же. Родители (loginScreen, loginState) и loginUserScene приходят параметрами, помощники класса (MakeLoginSceneCanvas, BuildLoginUserSceneHost, MakeLoginScenePanel через обёртку-кортеж MakeLoginScenePanelTuple, BuildDuoSideRow, MakeDuoBar): делегатами. Элементы наружу: свойства только с get.
- Конструктор LoginScenesView (20 LOC кода) разбит закрытыми построителями BuildSoloPanels и BuildDuoScene: кусок целиком был бы длиннее 80 строк кода.
- Таблица «элемент: уехал или переходник» выше: 31 переходник, loginScreen и loginUserScene остались полями класса.
- Строки кода PreGameChrome.cs: до 530, после 374; PreGameChrome.Login.cs: до 686, после 661.
- Правки строк объявлений в другой части класса (PreGameChrome.Login.cs), каждая на строку-переходник: loginLeaderScene, loginHeading, loginNote, loginProgress, loginButtons, duoLeftLine (инициализатор снят), duoRightLine (инициализатор снят).
- Инициализаторы сняты у переходников главной части: loginDuoPanel, duoLeftRow, duoRightRow, duoLeftExtra, duoRightExtra.
- Подписка loginScreen.SizeChanged осталась в классе той же строкой сразу после создания LoginScenesView; финальная расстановка (колонка/ряд/охват блока состояния, добавление блока в экран, ряд и охват экрана входа, root.Children.Add) осталась в классе теми же строками.
- Проверка рефлексии: GetField по всем 33 именам в tests и tools: 0 вхождений; правки тестовых файлов не потребовались.
- Тесты: tests/DanceLab.View.Tests/LoginScenesViewTests.cs (4), LoginStateBlockViewTests.cs (3), LoginDuoPanelViewTests.cs (3), всего 10 фактов, STA через StaRunner, без окна.
- Числа проверки: сборка без ошибок и предупреждений; Core Passed! 1085 (2 пропуска), Capture Passed! 93, Voice Passed! 22 (1 пропуск), View Passed! 2296 (0 пропусков), отказов 0.
- Числа вида: до фактов в этой копии 2286, после 2296, добавлено 10 фактов.
- dead_fwd2: unused 3, все до задачи и вне этой задачи (Features/LoginFeature.cs:123 EnterDuo, MainWindow.Duo.cs 71 и 74); в подвидах и PreGameChrome неименованных строк нет.

## Неверно или неточно

- Бриф называл 26 переходников; фактически уезжают 33 элемента, переходников 31: loginUserScene осталась полем класса, потому что её читает делегат BuildLoginUserSceneHost прямо при построении LoginScenesView (правило пункта 5 общего брифа, урок T111f8pg1), а loginScreen остаётся полем явно по брифу.
- Строка loginUserScene = MakeLoginSceneCanvas(); осталась в классе (создание поля), в подвид уехала только настройка ReferenceOpacity 0: следствие того же правила.
- «Полоса прогресса скрыта в начале» не подтвердилось кодом: в момент построения она видима, видимость ведёт UpdateLoginState; тест вместо этого проверяет дорожку 320 на 8, заполнение-ребёнка и видимость.
- «Кнопки вопроса скрыты в начале» не подтвердилось кодом: duoConfirmButton и duoDeclineButton в момент построения видимы, видимость ведут RebuildLoginButtons и UpdateLoginDuo; тест вместо этого проверяет команды Press и цели таблицы у всех пяти кнопок.
- «Подпись под цифрой» неточно: в коде подпись стоит рядом справа от цифры в горизонтальном месте цифры (Orientation.Horizontal, Margin 16 слева); тест проверяет как в коде.
- Число вида до фактов в копии 2286, а не 2247 из отчёта pg3: главная ветка подросла на 39 фактов чужих задач между отчётом pg3 и точкой ветвления копии.

## Пропущено

- Нет.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка pg4): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2296 (2286 и 10 новых фактов), отказов 0.
- Три подвида прочитаны целиком. Сверка строк (split_norm.cjs): 105 строк старого файла, которых нет в новых файлах, это объявления полей и строки построения с переименованными элементами (loginLeaderScene и подобные стали полями подвида); у каждой есть пара в подвидах и переходник в классе.
- Порядок создания: панель входа вдвоём и её ряды были инициализаторами полей класса, теперь создаются в конструкторе вместе с блоком состояния; между началом конструктора и этой строкой читателей этих элементов нет (проверено поиском по диапазону строк конструктора).
- Отступления исполнителя приняты: холст loginUserScene остался полем класса (его читает делегат при построении подвида); подписка размера экрана и расстановка остались в классе; два ожидания тестов заменены проверками размеров и команд (видимость ведут обновления состояния входа).
- Ошибка ведущего в брифе: названо 26 переходников, фактически 31.
- Расход: 91 вызов, около 3,57 миллиона токенов.
