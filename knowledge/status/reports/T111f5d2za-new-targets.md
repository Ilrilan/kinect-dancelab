# T111f5d2za: мост показа и девять новых целей жеста

Дата начала: 2026-12-25. Статус: в работе.

## Ход работы

- Старт: бриф прочитан, файл отчёта создан.
- Спека (строки 343, 345) прочитана: мост Preview.Watch, 9 целей, снятая клетка Profile.Close на ProfileEdit.
- Замеры до правки (строки кода, locfile.cjs): Targets.PreGame.Record 61, Targets.PreGame.Profiles 27, PlayerFlow.PreGame.Record 48, PlayerFlow.PreGame.Profiles 65, MainWindow.Flow.Record 75, MainWindow.Flow.Profiles 59, PreGameChrome.Profiles 824.
- Правки сделаны: цели (константы, приставки, строители RecordGenre/ProfileCard/ProfileColour), клетки таблицы (Styles/Records/Views/Profiles/ProfileEdit, мост PreviewWatch, снята Profile.Close на ProfileEdit), регистрации окна (по 3 и 4 метода в интерфейсах, регистрации, явные реализации), методы вида PreGameChrome.Profiles (SelectProfileRow/OpenNewProfileFromList/PickEditorColour/CancelEditor internal, локальные функции Create и Pick сняты).
- Осталось: тесты, сборка, прогоны, copy_check.
- Тесты дополнены: RecordRowsTests (5 новых клеток в списке, 5 имён целей, RecordGenre в проверке строителей и в построении цели), ProfilesRowsTests (клетки ProfileNew, ProfileCardPrefix, ProfileColourPrefix, ProfileEditCancel; снята клетка ProfileClose на ProfileEdit; ProfileCard и ProfileColour в факте строителей), BridgeTests (15 мостов: добавлены PreviewOffer/PreviewWatch и ProfileEdit/ProfileEditCancel, убран ProfileEdit/ProfileClose; 14 заменено на 15 в комментариях, сумма помеченных 29), FlowMachineRowsFindTests (377 заменено на 385), FlowPreGameActionsTests (заглушка: 7 новых методов узла; реестры 20 целей Record и 16 целей Profiles).
- PlayerFlowPreGameTests.cs правки не потребовал: его факты на выдуманных наборах, счётчиков настоящей таблицы нет (бриф предполагал обратное).
- Итог copy_check.sh s52-za f5d2za: build exit 0, test exit 0. Core 984 (982 прошло, 2 пропущено, 0 отказов), Capture 93 (0 отказов), Voice 23 (22 прошло, 1 пропущено, 0 отказов), View 1328 (0 отказов).
- Размеры после правки (строки кода): Targets.PreGame.Record 61→71, Targets.PreGame.Profiles 27→44, PlayerFlow.PreGame.Record 48→54, PlayerFlow.PreGame.Profiles 65→68, MainWindow.Flow.Record 75→90, MainWindow.Flow.Profiles 59→71, PreGameChrome.Profiles 824→828.
- Отметка: PreGameChrome.Profiles.cs вырос на 4 строки кода (824→828) — вынос двух локальных функций в обязательные методы вида даёт +10 строк (сигнатуры и тела), снятие локальных функций возвращает 6; сжать назад без правки чужого кода нельзя. Файл и до задачи был больше нормы (824 против 200).
