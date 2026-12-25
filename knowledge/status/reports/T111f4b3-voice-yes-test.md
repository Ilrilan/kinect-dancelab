# Тест: голосовое «да» на входе идёт строкой-мостом

Задача: вернуть один факт о голосовом «да» на экране Login через строку-мост LegacyHeadYes (снят в T111f4d часть a). Код не менялся. Копия: C:/work/dancelab-wt/v1.

## Подтверждено

- Новый факт: VoiceYes_OnLoginProfileMatch_RowLegacyHeadYes_EntersAsCurrentProfile в tests/DanceLab.View.Tests/MainWindowFlowWiringTests.VoiceYes.cs (второй факт файла).
- Число фактов класса MainWindowFlowWiringTests: было 10, стало 11 (VoiceYes.cs 1 -> 2; остальные файлы без изменений: SceneSetupNod 1, RegistrationActions 2, CancelRows 2, BackButton 4, Helpers 0, MainWindowSerialCollection 0).
- Факт: окно в игровом оформлении на экране Login, состояние соло, ритуал Done, совпадение профиля 0.99 («Это я», S121); совпадение выставлено и в окне (поле ritualMatch, как в MainWindow.Startup.cs ставит пара preGame.SetRitual + ritualMatch). Команда Confirm с источником Voice через coordinator.Handle проходит настоящую строку таблицы (Login, Confirm, LegacyHeadYes, строка в src/DanceLab.Core/Flow/PlayerFlow.Screens.cs:23, регистрация в tools/player_trial/MainWindow.Input.cs:495) и ведёт к входу как текущий профиль: утверждения снятого факта (HasHeadAnswer истинно до команды; «да» зовёт действие) плюс LoginAccepted поднят и preGame.CurrentScreen стал Menu (S140).
- Проверка из брифа: bash /c/work/dancelab/.pm/copy_test.sh v1 vy view MainWindowFlowWiring: error lines in build: 0, build exit 0, тестов пройдено 11, отказов 0 (Passed! - Failed: 0, Passed: 11). Полная проверка не запускалась, как велено в брифе.
- Ограничения соблюдены: код в src/ и tools/ не менялся, коммитов нет, git только git show, credentials.json и картинки и личные данные владельца не читались.

## Неверно или неточно

- Утверждение из брифа «было 10 фактов в этом классе» подтвердилось.
- Единственное уточнение к тексту брифа: «вход как текущий профиль» на уровне preGame наблюдается как событие LoginAccepted и смена экрана на Menu; сама подстановка профиля в окно (поле ritualMatch, private) сделана отражением, тем же способом, каким соседние факты класса ставят приватные поля окна (sceneSetupActive и другие). Другого способа поставить совпадение окну в тесте без Show нет.

## Пропущено

- Ничего из области задачи. Полную проверку (все тесты решения) не запускал: бриф запрещает.
- Заметка вне изменений: строка (Login, Confirm, LegacyHeadYes) и её действие работают; ошибок кода новый факт не вскрыл.
