# T111f5d2a2 profiles: имена целей и строки Press семейства Profiles

Дата: 2026-12-24. Копия: C:/work/dancelab-wt/s46-profiles, ветка s46-profiles.

## Подтверждено

Цели: 12 (число по именам, повторов на нескольких экранах не считается). Клеток строк Press: 37.

| Цель | Экран(ы) кнопки | Экран после действия |
|---|---|---|
| Profile.Open | все 24 экрана до игры (плашка шапки, факты раздел 1) | Profiles |
| Profile.Close | Profiles, ProfileEdit, Login | мост (тот же экран) |
| Profile.Save | ProfileEdit | мост (ProfileEdit) |
| Profile.Select: (строитель ProfileSelect(id)) | Profile | мост (Profile) |
| Profile.Delete | ProfileDelete | Profiles |
| Profile.DeleteScreen | Profile | ProfileDelete |
| Profile.DeleteCancel | ProfileDelete | Profile |
| Profile.Edit | Profile | ProfileEdit |
| Profile.History | Profile | History |
| Profile.NextUp | Profile | NextUp |
| Profile.Measures | Profile | Measures |
| Profile.Colours | ProfileEdit | ProfileColours |

Мосты (путь решает прежнее действие):

| Цель | Экран | Причина |
|---|---|---|
| Profile.Close | Profiles | CloseProfiles: Show(cancelled ? Profile : ProfileReturnScreen), условие (Features/ProfilesFeature.cs:302) |
| Profile.Close | ProfileEdit | тот же метод, «Отмена» редактора (PreGameChrome.Profiles.cs:765) |
| Profile.Close | Login | тот же метод, «Отмена» ряда входа (подписка MainWindow.Flow.Profiles.cs:14) |
| Profile.Save | ProfileEdit | CreateProfile/EditProfile: вход вдвоём, обучение или меню, Show условный и не один (Features/ProfilesFeature.cs:157-190, 261-272) |
| Profile.Select | Profile | SelectProfile: вход вдвоём, обучение или меню (Features/ProfilesFeature.cs:199-234) |

Остальные 7 целей: переход один и безусловный, экран указан (Show в действии кнопки вида: PreGameChrome.Profiles.cs:403, 409, 743, 909, 915, 416-418; один Show в OpenProfiles: Features/ProfilesFeature.cs:145).

Кнопки семейства: 6 событий брифа дают 5 целей: ProfileCreated и ProfileEdited поднимает одна кнопка «Сохранить» (PreGameChrome.Profiles.cs:764, SaveEditor 1003 и 1008), сделана одна цель Profile.Save; RecommendSectionShown и ScreenShown не вошли (без кнопки). Ни одно из 6 событий не поднимается только кивком или голосом. Переходы раздела 3 фактов: все 7 вошли.

Файлы и размеры (locfile):
- src/DanceLab.Core/Flow/Targets.PreGame.Profiles.cs: 27 строк кода (12 имён, строитель с ArgumentException на пустой аргумент и аргумент с двоеточием).
- src/DanceLab.Core/Flow/PlayerFlow.PreGame.Profiles.cs: 65 строк кода (37 клеток, помощник PressRow внутри файла, раз деления на области не потребовалось, PreGameFamilies не менялся).
- tests/DanceLab.Core.Tests/PlayerFlowPreGameProfilesRowsTests.cs: 100 строк кода, 5 новых фактов.

Проверка копии: bash /c/work/dancelab/.pm/copy_check.sh s46-profiles a2profiles: сборка 0 ошибок (exit 0), тесты: Core 955 всего = 950 прошло + 5 новых прошло, 3 старых отказа; Capture 93, отказов 0; Voice 22 прошло + 1 пропущен; View 1203 всего = 1202 прошло, 1 старый отказ.

## Неверно или неточно

- Бриф ждал отказов 0: фактически 4 старых теста упали из-за роста таблицы, по правилу брифа не правлены:
  1) tests/DanceLab.Core.Tests/FlowTests.cs:251: Assert.Equal(37, PlayerFlow.Table.Count), факт 38: клетка Profile.Open на Menu создала строку экрана без строк;
  2) tests/DanceLab.Core.Tests/PlayTableTests.cs:62: то же число 37, факт 38;
  3) tests/DanceLab.Core.Tests/FlowMachineRowsFindTests.cs:215: Assert.Equal(288, variants), факт 325: таблица выросла ровно на 37 клеток семейства;
  4) tests/DanceLab.View.Tests/MainWindowFlowWiringTests.cs, факт Window_Created_AllGuardsAndRestartFamilyActionsRegistered: «действие не зарегистрировано: PreGame.Login, Press, Profile.Open»: тест требует регистрации каждого действия Press таблицы, регистрации приносит задача T111f5d2d (семейство f), не эта задача.
- Бриф перечисляет ProfileCreated и ProfileEdited как отдельные кнопки: по фактам (раздел 1) это одна кнопка «Сохранить», цели объединены в Profile.Save; из-за этого целей 12, а не 13.
- Толкование «имя действия равно ключу цели» для строителя: имя действия сделано равным ключу-префиксу с двоеточием («Profile.Select:»); образец PauseAngleCell сам зовёт действие по имени («SwitchAngle»), так что это чтение правила, а не списанный образец.
- «Шапка на всех экранах до игры» взята буквально: клетка Profile.Open на всех 24 значениях PreGameScreen, включая Menu и Stub.

## Пропущено

Нет. Всё из брифа сделано; регистрации действий окна (T111f5d2d, семейство f) вне области этой задачи.
