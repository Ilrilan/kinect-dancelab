# T111f4k2: вход в игру, кивок и покачивание идут строками таблицы

Дата: 25.12.2026
Итог: не подтвердил: сборка копии падает на 4 осиротевших события в PreGameChrome.cs (файл вне списка): см. «Неверно или неточно»; ядро, Capture и Voice зелёные с ожидаемыми числами, View.Tests не собирается по той же причине.

## Сделано

Правки только в файлах из списка брифа.

Ядро:
- PreGameGuards.Login.cs: константа DuoConfirmOffer (на входе показан вопрос «Играем вдвоём?»).
- PlayerFlow.PreGame.Login.cs: на шагах Counting и Question перед клеткой LoginOutcome добавлены клетки Confirm (DuoConfirmOffer -> Login.Duo, Duo.Confirm) и Cancel (DuoConfirmOffer -> Login.Counting, Duo.Decline); шапка переписана (ответ головой идёт строками шагов).
- PlayerFlow.Screens.cs: строка экрана Login с мостами LegacyHeadYes/LegacyHeadNo снята.
- PlayerFlow.cs: пометка Bridge по приставке Legacy в помощнике Row снята (вызовы Row у других экранов остались).
- FlowModel.cs: свойство FlowEdge.Bridge НЕ снято (см. «Неверно»), в комментарии помечено как подлежащее снятию.
- FlowCoordinator.cs: условие if (!edge.Bridge) снято, тело сверки исхода слово в слово, сверка выполняется всегда.

Окно:
- MainWindow.Flow.Login.cs: guards.Register(DuoConfirmOffer, step => preGame.LoginDuoConfirmOffer) рядом с прочими условиями входа; читает те же данные, что условие LoginDuoConfirmOffer вида, ничего не меняет.
- MainWindow.Input.cs: регистрации LegacyHeadYes (блок с задержкой кивка на AccuracyLow) и LegacyHeadNo сняты; AnswerHead и обёртки CancelRow/ResumeRow не тронуты; четыре мёртвые регистрации снят следующая задача.

Вид:
- PreGameChrome.Login.cs, RebuildLoginButtons: сняты все шесть присваиваний HeadAnswer и осиротевшие локальные функции Confirm, Decline, Accept, PickProfile; reset HeadAnswer = (null, null) оставлен; комментарии переписаны (кивок и покачивание ведут строки шагов).

Тесты ядра (числа фактов):
- PlayerFlowTableSnapshot.cs: перечень LegacyBridges и LegacyRows сняты, Login 293 -> 285 вариантов (37 многовариантных ключей без изменений).
- PlayerFlowTableSnapshotTests.cs: факт LegacyRows_MatchSnapshotList_BothWays снят (1).
- FlowTests.Bridges.cs: факт переписан в LegacyActions_GoneFromTable (в таблице нет действий на приставке Legacy), 1 вместо 1.
- FlowTests.Back.cs: из факта BackRows... снята сверка со списком мостов снимка, факт остался.
- PlayerFlowPreGameBridgeTests.cs: сняты LegacyRows_CarryBridge, OtherPreGameRows_NoBridge, MarkedRows_OnlyLoginLegacyHeadYesAndNo; в фактах DuoPlay/DuoSoloPrefix убраны проверки Bridge, CameraPick переименован в CameraPick_LeadsToRecord. 7 фактов -> 4.
- PlayerFlowPreGameLoginStepRowsTests.cs: Remeasure переписан (Confirm и Cancel на Remeasure отсутствуют), факту ScreenRow добавлены проверки отсутствия Confirm/Cancel, добавлен факт CountingAndQuestion_HeadRows_DuoConfirmOfferBeforeOutcome (Confirm на Duo с Duo.Confirm, Cancel на Counting с Duo.Decline, оба при DuoConfirmOffer, ключ события последним). 10 -> 11.
Итог по Core: снято 5, добавлено 2 (включая переписанный Bridges 1:1 как снят+добавлен), чистая разность Passed 1088 -> 1085, пропусков 2. Прогон: Passed! 1085, Skipped 2 (точное совпадение с расчётом).

Тесты вида:
- FlowCoordinatorBridgeTests.cs: оба факта про Bridge сняты, класс-заглушка с пояснением.
- FlowCoordinatorOutcomeTests.cs: Handle_Bridge_WindowStateDiffersFromTo_NoCheck снят.
- MainWindowFlowWiringTests.VoiceYes.cs: оба факта переписаны под строки (Question: DuoConfirmOffer + Duo.Confirm + строка flow с Voice; Done.Known: Login.ThisIsMe, вход текущим профилем, строка перехода с Confirm и Voice).
- GestureHeadTests.HeadAnswer.cs: секции входа переписаны (пары на входе нет), секции проверки и параметров сцены и настройки сцены не тронуты.
- LoginRowStabilityTests.cs: DoneNoMatch_SetsHeadAnswer_AndHintCallsNod и TimedOutNoMatch_SetsHeadAnswerBothWays переписаны под строки шагов Done.None и TimedOut.None (пары нет, клетки ведут те же действия), подсказка про кивок осталась.
- LoginDuoConfirmTests.ConfirmOffer.cs: ConfirmOfferOn переписан (пара заменена данными условия и видимостью кнопок), ConfirmOfferOff не тронут.
- NoButtonTests.NoButtonTableTests.cs: не менялся, правило «Нет» на входе держится строками шагов (ScreenHasCancel истинен за счёт Cancel на Counting и Question).

Регрессия:
- PreGameRitualProfilesRegression.cs: проверка HasHeadAnswer после ритуала заменена на шаг Done.Known и кнопку «Это я»; проверка пары в «Не узнал» заменена на клетки строк шага Done.None (Confirm Login.NewProfile, Cancel Login.PickProfile). Пути и остальные проверки не тронуты.

Проверка copy_check (один прогон): build exit 1 (4 ошибки, только PreGameChrome.cs), Passed! Voice 22 (1 пропуск), Passed! Core 1085 (2 пропуска), Passed! Capture 93, у View.Tests строки нет (сборка не удалась). Сборка до этого проверена точечно: DanceLab.Core.Tests собирается без ошибок и предупреждений.

Таблица размеров (строки кода счётчиком locfile.cjs, до -> после):
- PreGameGuards.Login.cs 11 -> 19
- PlayerFlow.PreGame.Login.cs 141 -> 149
- PlayerFlow.Screens.cs 79 -> 74
- PlayerFlow.cs 122 -> 122
- FlowModel.cs 67 -> 70
- PlayerFlowTableSnapshot.cs 73 -> 51
- PlayerFlowTableSnapshotTests.cs 119 -> 64
- FlowTests.Bridges.cs 49 -> 31
- FlowTests.Back.cs 118 -> 101
- PlayerFlowPreGameBridgeTests.cs 152 -> 62
- PlayerFlowPreGameLoginStepRowsTests.cs 176 -> 207 (новый факт, до 200 не уложился, перерасход 7 строк)
- FlowCoordinator.cs 122 -> 120
- MainWindow.Input.cs 704 -> 692 (крупный файл был до задачи, резать им другой задачи)
- MainWindow.Flow.Login.cs 131 -> 137
- PreGameChrome.Login.cs 681 -> 661 (крупный файл был до задачи)
- VoiceYes 52 -> 58, FlowCoordinatorBridgeTests 91 -> 6, FlowCoordinatorOutcomeTests 121 -> 100, GestureHead 90 -> 91, LoginRowStability 132 -> 151, LoginDuoConfirm 88 -> 91, NoButton 56 -> 56, PreGameRitualProfilesRegression 152 -> 156

## Неверно или неточно

1. Свойство FlowEdge.Bridge (FlowModel.cs) не снято: его читают три теста ядра вне списка, без них сборка не идёт: PlayerFlowSteppedTargetsTests.cs:48, PlayerFlowPreGameRecordStartRowsTests.cs:103, PlayerFlowPreGameSceneCheckStepRowsTests.cs:128. После задачи Bridge всюду ложь, эти три факта остаются зелёными без правок. Снять свойство вместе с этими чтениями: следующий шаг.
2. Сборка PlayerTrial падает: 4 осиротевших события вида, единственные подъёмы которых были в снятых парах (CS0067, предупреждения считаются ошибками):
   - PreGameChrome.cs:385 ProfileOpened, :391 LoginAccepted, :420 DuoConfirmRequested, :424 DuoDeclineRequested.
   Нужная правка вне списка: удалить эти четыре объявления (подписки окна на них в MainWindow.Flow.Login.cs:86, 129-130 станут мёртвыми и снимаются той же правкой; тела EnterAsCurrentProfile, EnterDuoMode, DeclineDuoConfirm остаются действиями строк). Файл зарезервирован за задачей T111f4k3 (HeadAnswer и пары SceneCheck/SceneParams), поэтому не правил.
3. Из-за п.2 View.Tests не собран и не прогнан: три факта в двух файлах вне списка выполняют снятые строки моста и падают при прогоне, их нужно переписать:
   - FlowCoordinatorTests.cs Handle_Bridge_NoWindowRemainedText (~137): машина на Login без шага, Confirm -> строки нет; снять факт (строк-мостов нет) или переписать на другой экран.
   - FlowCoordinatorSteplessTargetTests.cs Handle_MachineOnNamedStep_WindowOnOtherStep_CatchUpLine (~153) и Handle_MachineStepless_WindowNamesStep_NoCatchUpLine (~176): Cancel на шагах Question/Counting теперь под условием DuoConfirmOffer, в тестах реестр условий пустой (Pass бросает исключение «условие не зарегистрировано»); переписать под отказ по условию (ожидаемая строка «отказано: DuoConfirmOffer») или зарегистрировать условие в тесте.
4. Регрессии вне списка требуют пару вида и упадут при прогоне ведущего:
   - DuoLoginConfirmRegression.cs:72-76: убрать конъюнкт HeadAnswer.Yes/No из проверки вопроса (данные условия и видимость кнопок остаются); голос «да» на вопросе теперь идёт строкой Confirm шага Question и ведёт в Duo (тело шага 3 регрессии не меняется).
   - DuoLoginHeadAnswersRegression.cs:55-57: требование заданной пары «на входе вдвоём» заменить на проверку строк шага Duo (Confirm Duo.VoiceYes, Cancel Duo.VoiceNo ведут на Login.Duo) или шага LoginStep() == "Duo".
5. Число тестов View до задачи 2231 по брифу, после: не измерено (п.2); по подсчёту фактов ожидается 2228 (снято 3, добавлено 0). Число строк кода в двух крупных файлах окна превышает 200 до и после: их дробление вне этой задачи.
6. Линейки брифа для регрессий (DuoRegression.cs 156-170 и 551-553) не совпали с копией: DuoRegression.cs 148 строк, сами проверки живут в DuoLoginConfirmRegression.cs и DuoLoginHeadAnswersRegression.cs (нарезка T111f8). В DuoRegression.cs пары не читаются, править там нечего.

## Пропущено

- Прогон регрессий (окно игры не запускалось по брифу, их погонит ведущий; два места из п.4 упадут).
- Снятие свойства FlowEdge.Bridge и трёх его чтений в тестах ядра вне списка (п.1).
- Сборка и прогон View.Tests (п.2, п.3).
- Не подтверждено по этой же причине: числа фактов вида после задачи и работоспособность переписанных фактов вида (VoiceYes, GestureHead, LoginRowStability, LoginDuoConfirm компилируются в составе ядра? нет: они в View.Tests, сборка не дошла).

## Доделка T111f4k2b

Дата: 25.12.2026. Статус: не подтвердил: для зелёной сборки нужны правки двух файлов вне списка, по брифу остановился. Код не правился.

### Сделано

- Раздел отчёта создан (единственная правка в копии).
- Шаг 2 брифа выполнен: поиск читателей сверен со списком, все затронутые места прочитаны.
- Дополнительно проверено: подъёмов всех четырёх событий нет ни одного (поиск `?.Invoke` пуст), мест записи Bridge нет (поиск `Bridge = ` и `Bridge:` пуст), читатели `.Bridge` ровно три из списка (строки 48, 103, 128), в src имена событий встречаются только в комментариях (Targets.PreGame.Login.cs:19, 25, 65, 68, Targets.PreGame.Profiles.cs:17).

### Неверно или неточно

- Снять все четыре события в пределах списка нельзя: у ProfileOpened и LoginAccepted есть живые подписки вне списка, а подъёмов у обоих нет, поэтому и частичный вариант (снять только DuoConfirmRequested и DuoDeclineRequested, объявления оставить) снова даёт CS0067 и красную сборку (предупреждения считаются ошибками). Нужные правки вне списка:
  1. tools/player_trial/MainWindow.Flow.Profiles.cs:46: `preGame.ProfileOpened += () => OpenProfiles();` (SubscribeProfilesFlow). Без снятия строки удаление ProfileOpened (PreGameChrome.cs:385) даёт CS1061. После T111f4k2 подъёмов у события нет, строка осталась от прежнего поведения плашки профиля шапки (S67, T68); решение о ней за ПМ.
  2. tests/DanceLab.View.Tests/LoginDuoAnswerTests.cs:84: `chrome.LoginAccepted += () => accepted = true;` в факте SoloLogin_HeadAnswerYes_PerformsLoginAccepted (76-99). Без правки удаление LoginAccepted (PreGameChrome.cs:391) даёт CS1061. Факт падает и по времени: подъёмов LoginAccepted нет, accepted остаётся ложью. Факт про сольный узнанный вход (HeadAnswer.Yes), возможно зона T111f4k3: либо снять событие с перепиской факта здесь, либо отложить снятие события до T111f4k3.
- Остальные вхождения имён событий вне списка: комментарии, на сборку не влияют, не тронуты: HeaderView.cs:125, MainWindow.Flow.Login.cs:8-9, 46, 133, 157, 163, 224, LoginDuoAnswerTests.cs:19, 77, 98.

### Карта правок в пределах списка (проверена, для следующего шага)

- DuoConfirmRequested, DuoDeclineRequested: подписчики только MainWindow.Flow.Login.cs:129-130, снятие безопасно.
- FlowEdge.Bridge (FlowModel.cs:108-114 вместе с комментарием) и три чтения: PlayerFlowSteppedTargetsTests.cs:48, PlayerFlowPreGameRecordStartRowsTests.cs:103, PlayerFlowPreGameSceneCheckStepRowsTests.cs:128, факты остаются.
- FlowCoordinatorTests.cs: факт Handle_Bridge_NoWindowRemainedText (139-157) снять.
- FlowCoordinatorSteplessTargetTests.cs: факты 151-172 и 176-195, Cancel на шагах Login при пустом реестре условий; переписка по брифу (регистрация DuoConfirmOffer ложью) внутри файла возможна.
- DuoLoginConfirmRegression.cs: конъюнкт `HeadAnswer.Yes != null && HeadAnswer.No != null` в checks.Assert (72-76) и его часть в сообщении и деталях.
- DuoLoginHeadAnswersRegression.cs: проверка пары (55-57) на проверку шага или клеток шага Duo.

### Пропущено

- Шаги 3-4 брифа целиком (снятие событий и подписок, свойство Bridge, три факта вида, две регрессии): остановка по правилу брифа до расширения списка разрешённых файлов на MainWindow.Flow.Profiles.cs и LoginDuoAnswerTests.cs (или решения отложить снятие LoginAccepted до T111f4k3).
- Сборка и тесты не запускались, копия в состоянии прошлой задачи (4 ошибки CS0067 в PreGameChrome.cs); числа Core 1085 (2 пропуска) и расчётные 2228 вида не измерены.

## Доделка T111f4k2c

Дата: 25.12.2026. Статус: подтвердил: сборка копии зелёная без ошибок и предупреждений, все четыре проекта Passed!.

### Сделано

Шаг 2 (поиск читателей): все вхождения четырёх событий и все чтения .Bridge внутри списка разрешённых файлов. После правок повторный поиск членов (.ProfileOpened, .LoginAccepted, .DuoConfirmRequested, .DuoDeclineRequested, .Bridge) по tools, tests, src пуст.

Код:
- PreGameChrome.cs: сняты события ProfileOpened, LoginAccepted, DuoConfirmRequested, DuoDeclineRequested с док-комментариями; комментарий около строки 416 переписан (ответ на вопрос входа идёт строками таблицы шагов).
- MainWindow.Flow.Login.cs: сняты подписки LoginAccepted, DuoConfirmRequested, DuoDeclineRequested; тела EnterAsCurrentProfile, EnterDuoMode, DeclineDuoConfirm остались; док-комментарии (шапка 8-9, 46, 133, 157, 163) переписаны на «действие строки таблицы», комментарий 224 тоже (ссылался на снятую подписку ProfileOpened).
- MainWindow.Flow.Profiles.cs: снята подписка ProfileOpened; шапка и место подписки переписаны.
- HeaderView.cs: комментарий 125 переписан (выбор профиля идёт командой таблицы переходов).
- FlowModel.cs: свойство FlowEdge.Bridge с комментарием сняты, record свёрнут в позиционный.
- Targets.PreGame.Login.cs (19, 25, 65, 68) и Targets.PreGame.Profiles.cs (17): док-комментарии целей переписаны на «действие строки таблицы», код не менялся.

Тесты ядра (число фактов прежнее):
- PlayerFlowSteppedTargetsTests: снят конъюнкт edge.Bridge из условия факта 1.
- PlayerFlowPreGameRecordStartRowsTests: снят Assert.False(edge.Bridge) вместе с опустевшим foreach.
- PlayerFlowPreGameSceneCheckStepRowsTests: снят Assert.False(later.Bridge).

Тесты вида:
- FlowCoordinatorTests: факт Handle_Bridge_NoWindowRemainedText снят (1 факт).
- FlowCoordinatorSteplessTargetTests: факты (e) и (f) переписаны под отказ по условию; в каждом условие DuoConfirmOffer зарегистрировано ложью, проверена строка «отказано: DuoConfirmOffer», различие «догон шага есть / нет» сохранено.
- LoginDuoAnswerTests: факт SoloLogin_HeadAnswerYes_PerformsLoginAccepted переписан в SoloLogin_DoneKnown_ConfirmRow_PerformsThisIsMe: на шаге Done.Known команда Confirm ведёт действием Login.ThisIsMe, вход проверен заглушкой узла потока (LoginFlowNodeStub поверх MainWindow.RegisterLoginFlowActions); добавлен using DanceLab.Core.Play, шапка переписана.

Регрессии:
- DuoLoginConfirmRegression: из проверки вопроса убрана пара HeadAnswer, данные условия и видимость кнопок остались.
- DuoLoginHeadAnswersRegression: требование пары заменено проверкой шага window.preGame.LoginStep() == "Duo" (вход вдвоём с готовыми местами, логика шага PreGameChrome.Login.cs:817-851).

Прогон: bash /c/work/dancelab/.pm/copy_check.sh k2-pairs k2c, build exit 0, test exit 0:
- Passed! Core 1085 (2 пропуска), совпало с ожиданием брифа.
- Passed! Capture 93, Passed! Voice 22 (1 пропуск), без изменений.
- Passed! View 2232 (0 пропусков).

### Неверно или неточно

- Число вида: расчёт брифа (2231 минус снятые: 3 в k2 и 1 здесь) давал 2227, по факту 2232. От этой задачи разности нет: снят 1 факт, добавлено 0, остальные переписаны 1:1; база 2231 взята вне копии и с её составом не сходится (до доделки сборка вида в копии не шла, точной базы нет).
- Для фактов (e) и (f) FlowCoordinatorSteplessTargetTests вариант «зарегистрировать DuoConfirmOffer ложью и оставить прежнюю проверку» невыполним: безусловной клетки Cancel на шагах Counting и Question в таблице больше нет (PlayerFlow.PreGame.Login.cs, клетки только под условием), прежние проверки не проходят; применён второй вариант брифа, переписка под отказ по условию.

### Пропущено

- Прогон регрессий: окно игры по брифу не запускалось, обе правки регрессий погонит ведущий.
- Остального нет.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка k2c): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2232, Core 1085 (2 пропуска), отказов 0.
- Прочитаны отчёты трёх исполнителей и дифф кода (ядро, координатор, окно, вид, комментарии, две регрессии): на шагах Counting и Question стоят клетки Confirm и Cancel под условием DuoConfirmOffer; строка экрана Login с мостами снята; свойство Bridge и пометка по приставке Legacy сняты; сверка исхода в координаторе выполняется всегда (тело сверки слово в слово); шесть присваиваний пары на входе и четыре события вида без подъёмов сняты вместе с подписками; регистрации LegacyHeadYes и LegacyHeadNo сняты.
- Ошибки ведущего: список разрешённых файлов в брифе был слишком узким дважды. Задача остановилась с «не подтвердил» (сборка копии падала на событиях без подъёмов), первая доделка остановилась тоже (нашли ещё две подписки вне списка). Итог: три исполнителя вместо одного, 197 вызовов, около 10,02 миллиона токенов. Правило на съём членов: список файлов собирать поиском по всем читателям до запуска и давать правило «разрешён любой файл, где поиск нашёл читателя».
- Остаток по теме (снимает задача T111f4k3a): пары вида на экранах проверки и параметров сцены, свойство HeadAnswer и метод AnswerHead, обёртки CancelRow и ResumeRow, четыре регистрации без строк, комментарий в шапке `PlayerFlow.cs` про мосты обучения и настройки сцены.
- Размеры: `PreGameChrome.Login.cs` 686 → 661, `MainWindow.Input.cs` 703 → 692, `PlayerFlow.PreGame.Login.cs` 141 → 149, `FlowCoordinator.cs` 122 → 120.
- Прогон с окном (наборы «экраны до игры» и «вдвоём») выполняется ведущим после слияния волны: код входа двигался.
