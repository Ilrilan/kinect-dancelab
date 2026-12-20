# T110crit. Критик: T110g2 и T110z4

## Ход работы

- 12:26 — создан отчёт; начинаю: лог коммитов, диффстаты, затем проверка пунктов чек-листа по коду.
- 12:30 — проверены все 12 пунктов по коду (PreGameChrome.cs, MainWindow.cs, оба тест-файла) и по диффам ce554e4/9a8fc08; независимый прогон: сборка 0 ошибок/0 предупреждений, тесты Core 377, Capture 55, View 266, Voice 9 (+1 пропуск), все зелёные. Журналы ведущего: RESULT PASS во всех трёх, счёт проверок последнего прогона 103/445/450 (заявлено 104/446/451 — у каждого ровно на 1 больше, по-видимому строка RESULT считается проверкой; дельта pregame 5 совпадает). Отчёт обновлён, работа окончена.

## Итог

1. подтверждено — PreGameChrome.cs:2501,2505,2506 (SetColumn 0, SetRow 1, SetRowSpan 5); Grid.SetColumnSpan в файле только на строке 5086 для «empty», на loginDuoSceneFrame нет.
2. подтверждено — PreGameChrome.cs:3247 (panelHeightChrome = 6 + 2*24 + 2 + 2*12 = 80), 3254-3257 (min из 520 и totalHeight*0.83 − labelHeight − 80); ApplyLoginSceneView:3269 берёт loginLeaderScene.Height (запасная константа 520 только до разметки, 3270-3273).
3. подтверждено — tests/DanceLab.View.Tests/LoginPanelFitsTests.cs: ровно 4 факта (строки 70, 91, 121, 153): вдвоём блок правее рамки; 1320x780 и 1265x715 подписи/рамки внутри; 1920x1080 холст 520.
4. подтверждено — MainWindow.cs:16590 «блок состояния входа вдвоём правее сцены и не наезжает на неё» и 16598 «строки мест и кнопки входа вдовоём внутри площади» в шаге «1» RunDuoRegression (комментарий 16553); AssertLoginPanelsInArea — локальная функция 13505-13518 с текстом «панели «Эталон» и «Вы» целиком в площади: подписи и рамки не обрезаны», вызвана в двух шагах (13659, 14709).
5. подтверждено — PreGameChrome.cs:3692 ключ из семи компонент, 3693-3696 выход при том же ключе, 3698 запоминание; Show: 4271-4275 сброс loginButtonsKey = null при screen == Login; loginButtons.Children.Clear() в файлах только на 3699.
6. подтверждено — PreGameChrome.cs:3753 HeadAnswer = (OpenNewProfileScreen, PickProfile); подсказка 3661-3662: «Создайте профиль или выберите из списка» + «Кивните — новый профиль, покачайте головой — выбрать из списка».
7. подтверждено — PreGameChrome.cs:3763-3771: ветка else (не known и не suggest) даёт HeadAnswer = (PickProfile, PickProfile).
8. подтверждено с оговоркой — замена в обоих методах есть (дифф 9a8fc08: 3566→3569 и 3687→3704; свойство 2043). Но «в файле такого тройного условия не осталось» — неверно: то же тройное условие осталось в аксессорах LoginDuoConfirmHeading (2025) и LoginDuoConfirmNote (2031), они дублируют свойство вместо использования.
9. подтверждено — PreGameChrome.cs:2080-2083 LoginButtonByText(string) → FindDuoButton(loginButtons, text), null если нет.
10. подтверждено — MainWindow.cs:14789 «вход без совпадения ждёт и кивок, и покачивание»; 14794-14798 два StepRitual + ReferenceEquals, «кнопка ряда входа не перестраивается между тиками ритуала»; 14802-14805 голос «да» → ProfileEdit, «в состоянии «Не узнал» голос «да» открывает создание профиля»; 14807-14810 голос «нет» → Profiles, «в состоянии «Не узнал» голос «нет» открывает выбор профиля» — всё прямой подачей OnVoiceCommand.
11. подтверждено — tests/DanceLab.View.Tests/LoginRowStabilityTests.cs: 5 фактов (72, 94, 120, 139, 158) ровно по описанию.
12. подтверждено — git show --stat ce554e4: только PreGameChrome.cs, MainWindow.cs, LoginPanelFitsTests.cs (новый); git show --stat 9a8fc08: только PreGameChrome.cs, MainWindow.cs, LoginRowStabilityTests.cs (новый); src/ и спеки не тронуты.

Полный прогон: dotnet build C:/work/dancelab-wt/t110crit/DanceLab.sln (0 ошибок, 0 предупреждений); dotnet test — Core 377, Capture 55, View 266, Voice 9 пройдено + 1 пропуск, 0 не пройдено. Журналы ведущего (Temp/pg_longdance): t110g2_duo, t110g2_pregame, t110z4_pregame — последняя строка RESULT: PASS во всех трёх; проверок в последнем прогоне 103/445/450 против заявленных 104/446/451 (разница ровно 1 у каждого — видимо, считается строка RESULT; дельта T110z4 = 5 совпадает).

Вне чек-листа (не исправлять, только зафиксировать):
- PreGameChrome.cs:2025, 2031 — LoginDuoConfirmHeading/LoginDuoConfirmNote повторяют тройное условие вместо свойства LoginDuoConfirmOffer (риск расхождения при будущей правке).
- PreGameChrome.cs:2016, 2020 — LoginDuoConfirmButton/LoginDuoDeclineButton проверяют только loginDuoConfirmOffer && !duoLoginOn, без remeasureMode (не баг: в перезаписи мерок кнопки не показываются и Visibility-проверка спасает, но стиль расходится со свойством).
