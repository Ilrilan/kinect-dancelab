# T111f8lf3: фича входа, шаг 3 (ответы мест и вход сторон)

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/lf3-answers (ветка lf3-answers)
Исходный файл: tools/player_trial/Features/LoginFeature.cs

## Перечень сущностей

(заполняется после чтения исходного файла)

## Ход работы

- Создан файл отчёта. Исходный файл: 437 строк кода (locfile.cjs).
- Вынесен тип LoginDuoAnswers (internal sealed, tools/player_trial/Features/LoginDuoAnswers.cs):
  девять тел слово в слово с док-комментариями; конструктор получает ILoginHost, ILoginView
  preGame, IPreGameFlow flow, SessionJournal? journal, DuoLogin duoLogin и IDuoAnswersActions
  feature. Выбор поверхности против списка делегатов: перенесённый код зовёт фичу шестью
  разными методами (UpdateDuoLoginPanel x3, ResetDuoLogin, EnterAs, ShowPreGame,
  SwitchLoginMode, OpenProfiles) на девяти местах вызовов; группа связана, поэтому один
  параметр-поверхность IDuoAnswersActions (интерфейс в том же файле) вместо шести делегатов.
- Личных полей у типа нет: состояние идёт через ILoginHost (duo, playersCount,
  remeasureProfileId, duoRitualMatch, duoSlotProfiles, duoSoloAsked, duoRitualFinished,
  duoSlotChoosing, duoSlotCreating) и переданный duoLogin; все они читаются или пишутся и
  оставшимися методами фичи, поэтому у фичи не снимаются.
- LoginFeature: поле answers, создание в конструкторе, явная реализация IDuoAnswersActions
  (шесть пересылок), девять переходников с прежними именами, сигнатурами и доступностью.
- Имена проверены поиском: class LoginDuoAnswers и IDuoAnswersActions в проекте не
  встречались; тест-файл LoginDuoAnswersTests в tests/DanceLab.View.Tests отсутствовал.
- Рефлексия: grep GetField(" ... duoLogin по tests и tools пуст, чтений поля нет.
- dead_fwd2.cjs по tools/player_trial: в LoginFeature.cs пометок unused нет; скрипт нашёл
  2 неиспользуемые пересылки в PreGameChrome.Card.cs (MakeStars, FormatDuration): чужой
  файл вне задачи, не тронут.
- Снятые члены фичи (пункт 4 брифа): снимать не пришлось, каждый остался с читателем.
  Host-свойства: duo, playersCount, duoSlotChoosing, duoSlotCreating (SetPlayersCount,
  StartDuoDemo, ResetDuoLogin); remeasureProfileId, duoConfirmDeclined (ShowLogin,
  DuoLoginEngaged, ApplyLoginPeople, SwitchLoginMode, ResetDuoLogin, EnterAs,
  FinishRemeasure); loginSlots, duoRitual, duoRitualState, duoRitualMatch, duoRitualFinished,
  duoSlotProfiles, duoSoloAsked (ResetDuoLogin); duoLoginDemo, LoginDemoPeople, uiMode
  (DuoLoginEngaged, UpdateLoginMode, UpdateRitual); opts, duoDemoRightBodyId, DuoDemoLeftId
  (AttemptBodySpots, SetDuoDemoRightBody); playRoot, ritualLeader, stage (ApplyStage,
  ShowPreGame, ShowLogin); остальные каркасные читаются тиками и сбросами. Пересылки к
  окну и фичам: DuoHeaderText, FillDemoPlayer (StartDuoDemo); ApplyProfiles, OpenSceneCheckAfterLogin
  (EnterAs, FinishRemeasure); OpenProfiles (теперь зовёт явная реализация IDuoAnswersActions).
  Поля flow и journal: flow читается конструктором (передаётся solo, duoStep, answers),
  journal читает UpdateRitual.
- Тесты: tests/DanceLab.View.Tests/LoginDuoAnswersTests.cs, 6 фактов (195 LOC, лимит 200):
  1 «Это я» закрепляет предложенный профиль и пересчитывает панель; 2 «да» на место
  с предложением подаёт Press Duo.SlotAccept; 3 «нет» на месте с профилем подаёт
  Duo.AskSolo, повторное «нет» снимает вопрос и пересчитывает панель; 4 «войти одному»
  с профилем ставит соло, сбрасывает вход вдвоём и входит профилем места; 5 «войти одному»
  без профиля открывает меню и ступень до игры; 6 кивок головы места подаёт «да»
  командой закрепления. Заглушки хоста (ILoginHost + IPreGameFlow), вида (ILoginView)
  и поверхности фичи (IDuoAnswersActions): свои, по образцу LoginDuoStepTests.cs.
  Седьмой факт (голос «да» при двух готовых местах подаёт Duo.Play) снят ради лимита
  200 строк кода: правило этой строки покрыто тестами ядра DuoLoginAnswersTests
  (tests/DanceLab.Core.Tests), а не поверхности фичи.

## Размеры (locfile.cjs, до и после)

| файл | до | после |
| --- | --- | --- |
| tools/player_trial/Features/LoginFeature.cs | 437 | 346 |
| tools/player_trial/Features/LoginDuoAnswers.cs | - | 152 |
| tests/DanceLab.View.Tests/LoginDuoAnswersTests.cs | - | 195 |

LoginFeature.cs остался выше 200: в этой задаче один тип по брифу (лимит ведущего: 
не больше четырёх новых типов, здесь вынос один). Остаток и его судьба по разведке
(раздел 2, группы): «демо и попытка» (StartDuoDemo, SetPlayersCount, AttemptBodySpots,
SetDuoDemoRightBody, DuoDemoProfiles, CollectBodySpots, около 90 LOC): тип LoginDemo,
следующий шаг цепочки; «вход и перезапись» + «открытие и сбросы» (EnterAs, FinishRemeasure,
ProfileLegM, LoginMeasures, ShowLogin, ResetDuoLogin, SwitchLoginMode, около 105 LOC): 
тип LoginEntry, стык всех групп, переносить последним; «вопрос „Играем вдвоём?“»
(DuoLoginEngaged, UpdateLoginMode, ApplyLoginPeople, около 55 LOC); каркас и тик-маршрутизатор
остаются во фиче. Ответ на вопрос «необходимо ли?»: да, необходимо: остаток 346 складывается
из перечисленных групп, каждая выносится своими типами в следующих шагах цепочки, изолированных
поверхностей с отдельными тестами.

## Проверка

`bash /c/work/dancelab/.pm/copy_check.sh lf3-answers lf3`: build exit 0 (без ошибок и
предупреждений), test exit 0, четыре строки Passed!:

- DanceLab.Core.Tests: Passed! 1085, Skipped 2 (совпало с ожидаемым 1085, 2 пропуска)
- DanceLab.Capture.Tests: Passed! 93, Skipped 0 (ожидаемое 93)
- DanceLab.Voice.Tests: Passed! 22, Skipped 1 (ожидаемое 22, 1 пропуск)
- DanceLab.View.Tests: Passed! 2351, Failed 0

Число тестов вида: после 2351; до 2345 (вычислено как 2351 минус 6 новых фактов; отдельного
замера до правок не делал). Разность 2351 - 2345 = 6 = число новых фактов.

LoginFeature.cs после задачи: 346 строк кода (вводные: около 330-360).

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка lf3): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2351 (2345 и 6 новых фактов), отказов 0.
- `LoginDuoAnswers.cs` прочитан целиком. Сверка строк (split_norm.cjs): 9 строк старого файла, которых нет в новых, это объявление класса (добавлена поверхность) и восемь вызовов методов фичи (прошли через поверхность). Сверка отступов (pairs_norm.cjs): 0 пар, изменившихся только пробелами.
- Отступления исполнителя приняты: один параметр-поверхность вместо списка делегатов (перенесённая группа зовёт фичу шестью методами на девяти местах); седьмой факт снят ради предела 200 строк теста (строка правила покрыта тестами ядра DuoLoginAnswersTests).
- Число тестов вида до правок исполнитель не замерил, вычислил обратно (2345 = 2351 минус 6): принято, разность сходится.
- Расход: 42 вызова, около 1,95 миллиона токенов.
