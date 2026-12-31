# T112m: правка карты архитектуры по итогам T112a1-T112a8

Дата: 2026-12-31
Бриф: C:/work/dancelab/.pm/briefs/t112m-map.md
Изменённый файл: knowledge/reference/player-architecture-map.md (только он, инструментом Edit)

## Сделал

Все десять пунктов брифа. Число членов каждого интерфейса взято из кода подсчётом объявлений в теле интерфейса (двумя независимыми способами, результаты совпали). Номера строк карты даны по состоянию до правки.

1. Ребро HistoryFeature к AttemptFeature. Было: ребра нет ни в графе, ни в таблице швов. Стало: в графе добавлено `nHistoryFeature --> nAttemptFeature` (перед ребром к RecordCard, строка около 400), в таблице швов добавлена строка `HistoryFeature | AttemptFeature | IAttemptActions` (перед группой HistoryFeature, около строки 437). В таблице фич у HistoryFeature шов «нет» заменён на `IAttemptActions` (25) и в «Зовёт фичи» добавлен `AttemptFeature` (около строки 470). Источник: tools/player/Features/HistoryFeature.cs:44-46 (конструктор принимает `Func<IAttemptActions>`).
2. AttemptActions 17 и 25. Было: 17 в строке фичи AttemptFeature (около 469) и в строке IAttemptActions (около 544). Стало: 25 в обоих местах. Источник: tools/player/Attempt/IAttemptActions.cs:13-129, 25 членов; блок T112a4-a на строках 99-128 (ResetAttemptState, SetAttemptTrack, AttemptOpen, LastScore, CoverageSum, CoverageCount, CloseAttempt).
3. HistoryHost 17 и 10. Было: 17 в строках около 470 и 569. Стало: 10 в обоих; потребители в строке 569 сужены с `HistoryFeature`, `NextUpAdvisor` до `HistoryFeature`. Источник: tools/player/Features/IHistoryHost.cs:14-36 (10 членов); советник ушёл на INextUpAdvisorHost: tools/player/Features/NextUpAdvisor.cs:20, 39.
4. Поверхности карточки. Было: `RecordCardHost` (52) как поверхность фичи в строках около 474, 587 и 624. Стало: в строке фичи четыре поверхности `RecordCardFeatureHost` (14), `RecordCardLoaderHost` (28), `RecordCardSpeedHost` (11), `RecordCardStartHost` (13); в таблице интерфейсов строка IRecordCardHost переписана как объединение (66: 14, 28, 11, 13, собственных членов нет, потребители «нет», заглушек 2) и добавлены четыре новые строки таблицы с числом членов и потребителями (FeatureHost и RecordCardFeature, LoaderHost и RecordCardHostBridge плюс RecordCardLoader, SpeedHost и RecordCardSpeed, StartHost и RecordCardStart). Источники: tools/player/Features/IRecordCardFeatureHost.cs:12 (14), IRecordCardLoaderHost.cs:15 (28), IRecordCardSpeedHost.cs:12 (11), IRecordCardStartHost.cs:13 (13), IRecordCardHost.cs:10 (объединение без собственных членов); RecordCardFeature.cs:77-80 (фича принимает поверхности параметрами конструктора), RecordCardHostBridge.cs:19-24 и RecordCardLoader.cs:27 (потребители LoaderHost).
5. Самые широкие поверхности. Было: «`IRecordCardHost` (51 член), `ILoginHost` (46), `IMediaHost` (39), `IViewsHost` (36), `ISceneSetupHost` (35)» (около строки 524). Стало: «`ILoginHost` (88: пять поверхностей входа 78 и 10 собственных), `IRecordCardHost` (66: объединение четырёх поверхностей карточки, собственных членов нет), `ICarrierEventsHost` (43), `IMediaHost` (39), `IViewsHost` (37), `ISceneSetupHost` (37)». Все числа пересчитаны по коду (ILoginHost.cs:24, ICarrierEventsHost.cs:14, MediaHost.cs, IViewsHost.cs, ISceneSetupHost.cs). Заодно поправлены итоги «Всего интерфейсов 87» и «Все интерфейсы игры (87)» на 97 (около строк 506 и 528) и число поверхностей окна 38 на 48 в таблице родов (около строки 510): в коде 97 объявлений internal interface, поверхностей окна 48.
6. Поверхности входа. Было: `ILoginHost` 46 членов, потребители шесть Login-классов (около строк 471, 572, 625). Стало: в таблицу добавлены пять строк ILoginReturnHost (2), ILoginSoloStepHost (19), ILoginDuoAnswersHost (9), ILoginEntryStepHost (29), ILoginDuoStepHost (19) с потребителями LoginReturn, LoginSoloStep, LoginDuoAnswers, LoginEntryStep, LoginDuoStep; строка ILoginHost переписана: 88 членов (78 наследует, 10 собственных), потребитель один LoginFeature; в таблице фич у LoginFeature хост помечен как «88: наследует 78, собственных 10»; в таблице «Самые широкие швы» ILoginHost 46 и 88 с потребителем LoginFeature. Числа совпали с брифом (2, 19, 9, 29, 19). Источники: tools/player/Login/ILoginReturnHost.cs:14 (2), ILoginSoloStepHost.cs:14 (19), ILoginDuoAnswersHost.cs:15 (9), ILoginEntryStepHost.cs:15 (29), ILoginDuoStepHost.cs:15 (19), ILoginHost.cs:24 (объединение) и ILoginHost.cs:26-35 (10 собственных), Features/LoginFeature.cs:36, 57 (ILoginHost host).
7. ICarrierEventsHost. Было: 41 (около строк 560, 628). Стало: 43 в обоих местах. T112a1 сняла пять членов, T112a5 переименовала имена, счёт по коду 43. Источник: tools/player/Features/ICarrierEventsHost.cs:14-67.
8. IRestartOwner. Было: 41 (около строк 589, 627). Стало: 43 в обоих. Источник: tools/player/Attempt/IRestartOwner.cs:15-68; T112a4 добавила ResetScoreFields(bool) (строка 50) и SetTrackScorer (строка 51).
9. Список поверхностей окна. Было: 38 имён (около строки 641). Стало: 48 имён: добавлены IRecordCardFeatureHost, IRecordCardLoaderHost, IRecordCardSpeedHost, IRecordCardStartHost, ILoginDuoAnswersHost, ILoginDuoStepHost, ILoginEntryStepHost, ILoginReturnHost, ILoginSoloStepHost, INextUpAdvisorHost. Список сверен с объявлениями частичных классов MainWindow (grep по MainWindow*.cs): все прежние 38 имён существуют в коде, снятых нет. INextUpAdvisorHost (4 члена, T112a4-c) вписан и в таблицу интерфейсов перед IPlaybackOwner. Источники: tools/player/Features/INextUpAdvisorHost.cs:10 (4 члена), MainWindow.Advisor.cs:15, MainWindow.Login.cs:34, MainWindow.Card.cs:21.
10. Заголовок-снимок. Было: коммит `597d0149` (после T112w), перечень сверок до 29.12.2026. Стало: коммит `10c88eeb` (git log -1 основной папки, 31.12.2026), дата снимка 31.12.2026, в перечень учтённых изменений добавлены T112a1, T112a2, T112a3, T112a4, T112a5, T112a6, T112a8 с описанием. Эталон: specs/player/arch-critic-t109-change.md, секции T112a1-T112a6, T112a8, и specs/player/architecture.md, строка 446.

Стиль карты сохранён: те же форматы таблиц, без жирного выделения и без длинных тире.

## Прогнал

- Сборку и тесты не запускал: бриф запрещает.
- git log -1 --format=%h: 10c88eeb (только чтение).
- Подсчёт членов интерфейсов: два независимых прохода awk по коду tools/player (строчный и посвойный), расхождений нет; спорные случаи (IRestartOwner 43, IAttemptActions 25, ICarrierEventsHost 43) сверены ручным чтением файлов.
- Заглушки тестов для новых строк таблицы: поиск классов-заглушек в tests (ILoginDuoAnswersHost 2, ILoginDuoStepHost 2, ILoginEntryStepHost 1, ILoginReturnHost 1, ILoginSoloStepHost 2, INextUpAdvisorHost 1, IRecordCardSpeedHost 1 прямая плюс 2 на объединении).

## Не подтвердил / проблемы

1. ISceneSetupHost: пересчёт по коду даёт 37 членов (SceneSetup/ISceneSetupHost.cs), в карте осталось 35 в строках 597 и 631. Обе строки вне списка правок брифа, не тронуты; число 37 попало в переписанную строку 524, поэтому с этими строками карта расходится.
2. IAttemptStartGateHost и IAttemptStopPoseHost: пересчёт даёт 9 и 15 (Features/AttemptStartGateOps.cs, Features/AttemptStopPoseOps.cs), в карте 11 и 16 (строки 556, 557 и 469). Вне списка правок, не тронуты.
3. Заглушки в строке IAttemptActions: оставлено 6 по прежнему тексту; повторный поиск находит 8 классов с IAttemptActions в тестах (вероятный прирост T112a4, заглушка истории). Ячейка не названа в брифе, не тронута.
4. В строке IAttemptActions хвост «и ещё 3» заменён на «и ещё 4»: полный состав скрытых потребителей карта не раскрывает, число увеличено по факту нового потребителя HistoryFeature.
5. Числа 88 (ILoginHost) и 66 (IRecordCardHost) это суммы членов поверхностей по правилу брифа «для объединений указывай сумму»; одноимённые дубли между поверхностями не вычитались.
6. Арифметика брифа «17 и 25, семь новых членов T112a4» не сходится (17 плюс 7 равно 24). По коду 25, по спеке T112a4 (пункт 1) было 18 и добавлено 7. Написано 25 по коду.

Изменённые места карты (по нумерации до правки): строка 3 (заголовок-снимок), 400 (ребро графа), 437 (таблица швов), 469-471 (строки фич AttemptFeature, HistoryFeature, LoginFeature), 474 (строка фичи RecordCardFeature), 506, 510, 524, 528 (итоги и самые широкие), 544 (IAttemptActions), 560 (ICarrierEventsHost), 569 (IHistoryHost), 572 (ILoginHost и четыре новые строки входа), 574 (ILoginSoloStepHost после ILoginRitualCount), 578 (INextUpAdvisorHost перед IPlaybackOwner), 586-588 (IRecordCardFeatureHost, IRecordCardHost, IRecordCardLoaderHost, IRecordCardSpeedHost, IRecordCardStartHost), 589 (IRestartOwner), 624-625 и 627-628 (Самые широкие швы), 641 (список по родам). Всего 16 правок Edit.

## Довесок (по заданию ведущего, тот же день)

Закрыты пункты 1-3 раздела «Не подтвердил». Правки только в knowledge/reference/player-architecture-map.md, инструментом Edit (6 правок).

1. ISceneSetupHost. Было: 35 в строке таблицы интерфейсов (около 597) и в таблице «Самые широкие швы» (около 631), при 37 в строке 524. Стало: 37 в обеих таблицах, строка 524 совпадает. Источник: tools/player/SceneSetup/ISceneSetupHost.cs, 37 однострочных членов, событий нет (подсчёт двумя способами дал одно и то же).
2. IAttemptStartGateHost и IAttemptStopPoseHost. Было: 11 и 16 в строках около 556-557 и в строке фичи AttemptFeature (около 469). Стало: 9 и 15 во всех трёх местах. Источники: tools/player/Features/AttemptStartGateOps.cs (9 членов: строки 21-38), tools/player/Features/AttemptStopPoseOps.cs (15 членов: строки 22-50). Ячейки строки 469 поправлены вместе с 556-557, так как называют те же числа.
3. Заглушки IAttemptActions. Было: 6. Стало: 8. Источники (класс и файл:строка): StubCarrierAttempt (tests/DanceLab.View.Tests/CarrierEventsAttemptStub.cs:16), StubHistoryAttempt (HistoryFeatureTests.Helpers.cs:158), StubMediaAttempt (MediaFeatureTests.Helpers.cs:140), ProfilesAttemptStub (ProfilesFeatureTests.Helpers.cs:119), StubAttempt (RecordCardSpeedTests.Fakes.cs:52), StubAttempt (RecordCardFeatureTests.Stubs.cs:58), SplitAttempt (RecordCardStartTests.Fakes.cs:31), FakeAttempt (ViewsFeatureTests.Helpers.cs:160). Прирост против 6 дали заглушки истории (T112a4) и профилей.

Итого правок карты за задачу: 22 Edit. Пункты «Не подтвердил» 4-6 остаются записью о методике (не дефекты карты).

Статус: выполнено (включая довесок).
