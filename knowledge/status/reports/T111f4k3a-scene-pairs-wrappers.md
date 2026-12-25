# T111f4k3a: ответ головой на экранах проверки и параметров сцены идёт строками таблицы; пары вида и обёртки сняты

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/k3a-pairs (ветка k3a-pairs)

## План

1. Поиск разрешённых файлов.
2. Чтение затронутых файлов кода окна и вида.
3. Снятие пар HeadAnswer в SceneCheck и SceneParams, снятие свойств, сбросов, AnswerHead, обёрток.
4. Переписывание комментариев.
5. Переписывание фактов и регрессий под строки таблицы.
6. Самопроверка отступов, полная проверка copy_check, отчёт.

## Сделано

(заполняется по ходу)

### Инвентарь правок (по файлам из поиска)

- PreGameChrome.SceneCheck.cs: сброс и пара (OpenSetup, Skip) сняты, локальные функции
  Skip и OpenSetup сняты (становились неиспользуемыми, CS8321), комментарии переписаны.
- PreGameChrome.SceneParams.cs: сброс и пара (OpenSetup, null) сняты, локальная функция
  OpenSetup снята, комментарий переписан.
- PreGameChrome.cs: свойства HeadAnswer и HasHeadAnswer сняты с док-комментариями.
- PreGameChrome.Login.cs: три сброса сняты, комментарии шапки и ряда переписаны.
- PreGameChrome.Navigation.cs: сброс в Show снят, комментарий переписан.
- PreGameChrome.SceneSetup.cs: сброс снят, два комментария переписаны.
- MainWindow.Input.cs: AnswerHead снят; четыре мёртвые регистрации сняты
  (LegacyTutorialShake, LegacyCameraRowBack, LegacyCloseProfiles, LegacyCancelEditor);
  обёртки CancelRow и ResumeRow сняты, регистрации прямыми с теми же именами и телами;
  комментарии переписаны.
- События пары SceneCheckSkipped и SceneSetupRequested (PreGameChrome.cs) и их подписки
  (MainWindow.Flow.Scene.cs) сняты: единственные подъёмы были в локальных функциях пары,
  без снятия CS0067 ломает сборку (предупреждения считаются ошибками). Подписки звали те
  же коды узла, что действия строк таблицы, поведение не меняется. Это правка сверх
  списка брифа, но обязательная для сборки; запишу в «Неверно или неточно».
- Комментарии: GestureController.cs, MainWindow.Flow.Record.cs, MainWindow.Tutorial.cs,
  MainWindow.Flow.Scene.cs, LoginDuoPanelView.cs, ядро PlayerFlow.cs и PlayerFlow.Screens.cs.
- Тесты: GestureHeadTests.HeadAnswer.cs (факт переписан под строки шагов NoScreen, Failed,
  NoScene), GestureHeadTests.Step.cs (комментарий), FlowSceneButtonsTests.cs (факт в
  переписан под строки шага NoScreen), SettingsScreenTests.cs (проверка пары снята),
  LoginDuoAnswerTests.cs (факт только про пару снят), LoginDuoConfirmTests.ConfirmOffer.cs
  (проверка пары снята, имя факта без HeadAnswer), LoginRowStabilityTests.cs (две проверки
  пары сняты, клетки строк остались).
- Регрессии: PreGameSceneCheckRegression.cs и PreGameAssumedSceneCheckRegression.cs
  (проверки пар заменены клетками Confirm/Cancel шагов NoScreen и Failed), комментарии в
  DuoLoginHeadAnswersRegression.cs и DuoLoginConfirmRegression.cs.
- Ожидаемые брифом, но не найденные поиском (правок не требуют, искать нельзя):
  MainWindowFlowWiringTests.SceneSetupNod.cs, MainWindowFlowWiringTests.CancelRows.cs,
  NoButtonTests.NoButtonTableTests.cs, PreGameRitualProfilesRegression.cs,
  PreGameSceneSetupAnswersRegression.cs.
- Числа тестов до: Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2414.

### Ход работы

- Правки кода окна, вида и ядра внесены (список выше). События пары и подписки сняты.
- Дальше: тесты, регрессии, самопроверка отступов, размеры, полная проверка.

### Проверки до полной проверки

- Живых ссылок на снятые члены нет: поиск по HeadAnswer, HasHeadAnswer, AnswerHead,
  CancelRow, ResumeRow, Legacy-регистрациям в tools, tests, src даёт только комментарии
  об их снятии.
- Самопроверка отступов (pairs_norm, 25 изменённых файлов): wsonly 0 у всех; differs
  только на переписанных строках.
- dead_fwd2: 2 неиспользуемые пересылки, обе в PreGameChrome.Card.cs (MakeStars,
  FormatDuration), файл вне задачи и вне списка поиска, существовали до задачи, не тронуты.
- Размеры затронутых файлов (LOC, было после предыдущих задач): MainWindow.Input.cs
  515 -> 471; PreGameChrome.cs около 380 -> 370; SceneCheck 165 -> 158; SceneParams
  190 -> 183; SceneSetup 199 -> 198; Login 661 -> 659; Navigation 175 -> 173 (файлы
  не дробились: задача поведения, новые типы брифом не заданы).
- Тесты: снят 1 факт (LoginDuoAnswerTests.DuoLogin_HeadAnswerPair_NotSet, только про пару);
  переписаны 2 факта под строки таблицы (GestureHeadTests.HeadAnswer.cs один, теперь
  SceneCheckRows_And_SceneParamsNoScene_LeadBandActions; FlowSceneButtonsTests один,
  теперь SceneCheckNoScreen_RowsLeadBandActions); переименован 1 факт без смены сути
  (LoginDuoConfirmTests.ConfirmOfferOff_NoQuestion_NoHeadAnswer ->
  ConfirmOfferOff_NoQuestionButtons); проверки пар внутри фактов сняты в
  SettingsScreenTests и LoginRowStabilityTests (2 факта, сами факты с проверками строк
  остались). Ожидаемое число тестов View после: 2413 (2414 минус 1 снятый факт).
- Правки только в файлах из списка поиска и в двух файлах ядра (комментарии).

### Итог проверки (copy_check k3a-pairs k3a)

- Сборка без ошибок и предупреждений (build exit 0).
- Core: Passed! 1085 (2 пропуска): как ожидалось.
- Capture: Passed! 93.
- Voice: Passed! 22 (1 пропуск).
- View: Passed! 2444, отказов 0.
- Число фактов в изменённых тестах: снят ровно 1 (LoginDuoAnswerTests 2 -> 1), у прочих
  шести файлов число фактов прежнее (сверка [Fact]/[Theory] HEAD против рабочего дерева:
  всего 22 -> 21).
- Числа тестов View: до правок в этой копии 2445 (восстановлено: 2444 + 1 снятый факт),
  после 2444; разность -1 равна снятым минус добавленным (1 снят, 0 добавлены). Число
  2414 из последнего коммита ветки с фактическим прогоном копии не сошлось: числа в
  сообщениях коммитов плавали между параллельными копиями (родительский коммит писал
  2413, а его следующий отсчитывал от 2407), расхождение существовало до правок.

## Неверно или неточно

- Бриф разрешал править только найденные поиском файлы, но не предупреждал, что события
  пары SceneCheckSkipped и SceneSetupRequested останутся без подъёмов после снятия пар:
  их единственные подъёмы были в локальных функциях Skip и OpenSetup. CS0067 (событие
  никогда не используется) при предупреждениях как ошибках сломал бы сборку, поэтому
  события и их две подписки сняты тоже (PreGameChrome.cs, MainWindow.Flow.Scene.cs);
  поведение не меняется: действия строк таблицы зовут те же коды узла
  (node.SkipSceneCheck, node.StartSceneSetup). Это правка сверх списка, о ней же в «Сделано».
- Ожидаемые брифом места в пяти файлах поиском не нашлись и не правились (правки там
  не требуются): MainWindowFlowWiringTests.SceneSetupNod.cs, MainWindowFlowWiringTests.CancelRows.cs,
  NoButtonTests.NoButtonTableTests.cs, PreGameRitualProfilesRegression.cs,
  PreGameSceneSetupAnswersRegression.cs: следов пары там уже нет (сняты задачами раньше).
- Ожидаемое число тестов View (2414) не совпало с фактическим до правок (2445), см. итог.
- Локальные функции Skip и OpenSetup удалялись вместе с присваиваниями пары: иначе
  CS8321 (локальная функция не используется) тоже ломал бы сборку.

## Пропущено

- Нет: все пункты брифа выполнены. Окно игры не запускал (регрессии с окном гоняет
  ведущий). Коммит не делал.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка k3a): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2444 (2445 до правок, снят один факт только про пару), отказов 0.
- Поведение сверено по коду. Ответ головой на экранах быстрой проверки и параметров сцены раньше шёл через пару вида: локальные функции звали события, подписки звали методы окна `SkipSceneCheck` и `StartSceneSetup`. Теперь кивок и покачивание идут командами Confirm и Cancel через общий вход, строки шагов NoScreen и Failed ведут те же методы окна (цели `SceneCheckSkipped` и `SceneSetupRequested`); сверено по таблице действий в `MainWindow.Flow.Scene.cs`.
- Обёртки `CancelRow` и `ResumeRow`: на ступени игры ответ головой всегда был ложным (условие метода требовало ступень до игры), поэтому прямые регистрации с теми же именами и телами поведение не меняют.
- Сверка отступов (pairs_norm.cjs) по 25 файлам: 0 пар, изменившихся только пробелами. Правки в девяти файлах (ядро, контроллер жестов, панель входа вдвоём, три части окна, шаг жеста, две регрессии входа вдвоём) только в комментариях, сверено построчно.
- Тесты и регрессии: один факт снят (только про пару), два переписаны под клетки строк Confirm и Cancel шагов NoScreen и Failed, один переименован без смены сути, в двух файлах сняты проверки пары внутри фактов. Регрессии быстрой проверки сцены проверяют клетки строк вместо пары; порядок шагов не менялся.
- Отступление исполнителя принято: сняты события `SceneCheckSkipped` и `SceneSetupRequested` и две их подписки. Единственные подъёмы были в локальных функциях пары; событие без подъёмов ломает сборку, потому что предупреждение считается ошибкой. Мой бриф этого не предвидел.
- Размеры: `MainWindow.Input.cs` 515 -> 471, `PreGameChrome.cs` 374 -> 370, `PreGameChrome.Login.cs` 661 -> 659.
- Ожидание числа тестов вида в брифе было неверным (2414 против факта 2445): числа в сообщениях коммитов расходятся из-за разных баз копий; впредь базу не обещать.
- Расход выше бюджета: 133 вызова против 110 (25 файлов: чтение, правки, самопроверка каждого), около 7,61 миллиона токенов. Поведение на живых жестах проверит прогон с окном после слияния волны.
