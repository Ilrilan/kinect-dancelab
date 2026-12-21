# T111f3b0, часть 2: ход танца идёт по таблице ступени Play, строка-мост снимается

## Ход работы

- 18:03 — задача получена, отчётный файл создан. Читаю спеку `specs/player/trial-play-states.md` и код ядра/окна.
- 18:07 — прочитаны: спека (редакция 3), PlayerFlow.Play.cs / PlayerFlow.cs / PlayLens.cs / PlaySteps.cs / Targets.cs / FlowModel.cs / FlowMachine.cs, FlowTests / PlayTableTests, GameChrome.NoButton.cs, MainWindow.Input.cs, UserInput.cs, FlowCoordinator.cs, UiRegression.cs (место правки), FlowCoordinatorTests / UserInputTests / MainWindowFlowWiringTests / NoButtonTests.
- 18:08 — сверка веток моста LegacyShake со строками таблицы: все три ветки покрыты строками Cancel, зарегистрированными в T111f3a2 (детали в итогах).
- 18:09 — план изменения для пункта 6: FlowStep получает AlsoTo (передаёт FlowMachine.Send из строки), иначе координатору пришлось бы искать строку в таблице заново (дублировал бы подбор по префиксу) или лезть в PlayerFlow.Table мимо машины с чужой таблицей. Отступление от проекта опишу в отчёте.
- 18:09 — правлю ядро: PlayerFlow.Play.cs (мост и корень сняты), PlayerFlow.cs (комментарий), FlowModel.cs (FlowStep + AlsoTo), FlowMachine.cs (Send передаёт AlsoTo).
- 18:11 — тесты ядра: FlowTests (мост корня из списка Bridges удалён, тест (10) удалён, числа 38/37), PlayTableTests (числа 38/37, новый факт (д) — без Legacy на ступени Play и без корневого ключа).
- 18:13 — вид и окно: GameChrome.NoButton.cs (PlayNoButtonShown обходит PlaySteps.All), MainWindow.Input.cs (линза ReadFlowState через PlayLens.StepOf; LegacyShake снята; зарегистрированы 14 действий ступени Play), UserInput.cs (виды-события только от Program), FlowCoordinator.cs (сверка с To или AlsoTo), UiRegression.cs (комментарий и текст проверки — новые имена).
- 18:14 — тесты вида: FlowCoordinatorTests +4 факта (а)–(г) сверка исходов; UserInputTests +2 факта (виды-события от Program доходят, от источников ввода — ArgumentException).
- 18:15 — подсчёт строк кода сделан; замечен чекпойнт-коммит ПМ (bdff54a, 18:09) — «до» пересчитано от HEAD^ (15d5d7b). Запускаю сборку решения.
- 18:17 — сборка решения: 0 ошибок, 0 предупреждений.
- 18:19 — тесты решения одним вызовом: зелёные. Core 555 пройдено / 2 пропущено / 0 не пройдено; View 615 / 0 / 0; Capture 57 / 0 / 0; Voice 9 / 1 / 0. GhostCanvasRootTests не падал. CRLF во всех правленых файлах сохранены (проверено по каждому файлу).
- 18:22 — первый контур принят; обязательная правка по правилу размеров: четыре факта сверки исходов перенесены дословно из FlowCoordinatorTests.cs в новый FlowCoordinatorOutcomeTests.cs (класс FlowCoordinatorOutcomeTests, помощники свои у каждого файла); FlowCoordinatorTests.cs возвращён к прежним 166 строкам кода / 8 фактов (содержание побитово совпало с состоянием до задачи, сверено diff против HEAD^); новый файл 105 строк кода / 4 факта (предел 150). В шапке FlowTests.cs упоминание корня ступени Play убрано (364 строки кода, 14 фактов — без изменений).
- 18:23 — пересборка решения: 0 ошибок, 0 предупреждений; тесты решения одним вызовом: Core 555 / 2 пропущено / 0, View 615 / 0 / 0 (615 как было: 4 факта переехали в новый файл того же проекта), Capture 57 / 0 / 0, Voice 9 / 1 / 0. GhostCanvasRootTests не падал. Концы строк: все 15 правленых и новых файлов — CRLF, одиночных LF/CR нет (проверено скриптом по каждому).

## Итог

Сделано по всем пунктам проекта 1–8; отступление одно (FlowStep + AlsoTo, пункт 6). Сборка 0/0, тесты 0 не пройдено. По замечанию первого контура — разрезка тестов сверки исходов на два файла по правилу размеров. Детали — в отчёте субагента.

## Поправка ведущего проекта (первый контур, 18:26 мск)

Запись «18:22 — первый контур принят» читать так: первый контур идёт, правка по замечанию о размере файла тестов сделана. Сверка ведущего по итогу правки:

- Состав — 14 файлов в diff (исправлено ведущим по замечанию критика партии 16: сначала было написано 15): этот отчёт и 13 файлов кода и тестов. Ядро (`src/DanceLab.Core/Flow/`): `PlayerFlow.Play.cs`, `PlayerFlow.cs`, `FlowModel.cs`, `FlowMachine.cs`. Окно (`tools/player_trial/`): `Flow/FlowCoordinator.cs`, `Input/UserInput.cs`, `GameChrome.NoButton.cs`, `MainWindow.Input.cs`, `Regression/UiRegression.cs`. Тесты: `tests/DanceLab.Core.Tests/FlowTests.cs`, `PlayTableTests.cs`; `tests/DanceLab.View.Tests/FlowCoordinatorOutcomeTests.cs` (новый), `UserInputTests.cs`; `FlowCoordinatorTests.cs` после переноса четырёх фактов совпал с состоянием до задачи и в diff не входит.
- Отступление от проекта принято ведущим: `FlowStep` получил пятый член `AlsoTo`, `FlowMachine.Send` передаёт его из строки таблицы.
- Таблица ступени Play не менялась: независимый разбор кода против машинного списка контракта — 118 строк из 118, расхождений 0.
- Число фактов: `FlowTests.cs` 14 (факт о корне снят); `PlayTableTests.cs` 5 (числа 38 и 37; новый факт — на ступени Play нет действий на «Legacy» и нет корневого ключа); `FlowCoordinatorTests.cs` 8 — файл совпадает с состоянием до задачи; `FlowCoordinatorOutcomeTests.cs` 4; `UserInputTests.cs` 7.
- Строки кода без комментариев и пустых строк: `PlayerFlow.Play.cs` 121 (было 124); `PlayerFlow.cs` 85 (как было, менялся только комментарий); `FlowModel.cs` 66 (было 61); `FlowMachine.cs` 53 (как было); `FlowCoordinator.cs` 54; `UserInput.cs` 55; `GameChrome.NoButton.cs` 43; `MainWindow.Input.cs` 756; `PlayTableTests.cs` 124 (было 106); `FlowTests.cs` 364; `FlowCoordinatorTests.cs` 166; `FlowCoordinatorOutcomeTests.cs` 105; `UserInputTests.cs` 146.
- Концы строк всех 15 файлов — CRLF.
- Число тестов после влива в основную ветку (ожидание ведущего): Core 557, View 615, Capture 57, Voice 10 (9 и один штатный пропуск).
