# T111f5d2z1: кнопка "Отмена" перезаписи мерок объявляет команду

Статус: выполнено, проверка пройдена.

## Сделано
1. `tools/player_trial/PreGameChrome.Login.cs`: кнопка "Отмена" шага перезаписи (ряд входа, remeasureMode) теперь объявляет Press с целью `Targets.ProfileClose` через `AddCommandLoginButton`, как соседние переведённые кнопки; собственное действие `() => ProfileClosed?.Invoke()` снято. Ставший ненужным помощник `AddLoginButton` (единственный вызов был у этой кнопки) удалён; ссылка на него в комментарии `AddCommandLoginButton` переписана. Поведение не менялось: действие строки `Targets.ProfileClose` в окне то же `CloseProfiles` (`MainWindow.Flow.Profiles.cs:99`).
2. Событие `ProfileClosed` и подписка оставлены: подъёмы остались в `PreGameChrome.Navigation.cs:206` и `PreGameChrome.Profiles.cs:626` (другие задачи хвостов). Комментарий подписки в `MainWindow.Flow.Profiles.cs:47` ещё упоминает "Отмена" в перезаписи мерок; файл вне перечня брифа, не правил.
3. Комментарий в `src/DanceLab.Core/Flow/PlayerFlow.PreGame.Login.cs` (шаг Remeasure): фраза про "источник команды Press Profile.Close появится в следующей задаче" переписана: кнопку ведёт клетка Press Profile.Close, команда объявлена видом (T111f5d2z1). Код ядра не менялся.
4. Тесты `tests/DanceLab.View.Tests/FlowLoginButtonsTests.cs`: новый факт `RemeasureCancel_DeclaresProfileClose` (строит экран `chrome.Show(PreGameScreen.Login, "p1")`, находит кнопку по подписи "Отмена" через `LoginButtonByText`, проверяет `FlowDecl.GetKind` Press и `FlowDecl.GetTarget` ProfileClose, `Gesture.GetAction` null) по образцу `FlowProfilesButtonsTests`. Шапка файла переведена: "Отмена" больше не в перечне кнопок-событий. Переведённые тесты: `RemeasureCancel_DeclaresProfileClose` (новый). Прежних тестов, читавших событие или действие этой кнопки, поиском по tests/DanceLab.View.Tests не нашлось (`ProfilesFeatureTests.CloseProfiles` проверяет метод фичи напрямую, не кнопку). `Assert.Null(Gesture.GetAction)` для этой кнопки раньше не проверялся; в новом факте проверяется и верен.

## Прогнал
`bash /c/work/dancelab/.pm/copy_check.sh z1-remeasure-cancel tz1`, один раз в конце: сборка и тесты без ошибок и предупреждений (exit 0).
- Passed! - Failed: 0, Passed: 1081, Skipped: 2, Total: 1083 - DanceLab.Core.Tests
- Passed! - Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests
- Passed! - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests
- Passed! - Failed: 0, Passed: 2128, Skipped: 0, Total: 2128 - DanceLab.View.Tests
View: 2127 прежних + 1 новый факт. Отказов 0.

## Не подтвердил / проблемы
Нет. Замечание вне правок: комментарий подписки `ProfileClosed` в `tools/player_trial/MainWindow.Flow.Profiles.cs:47` упоминает "Отмену" в перезаписи мерок и устареет после перевода остальных подъёмов; файл вне перечня брифа, не тронут.

## Итог ведущего (первый контур)

Правка сверена по диффу: кнопка «Отмена» шага перезаписи мерок создаётся тем же помощником, что остальные кнопки ряда с командой таблицы (`AddCommandLoginButton`), с целью `Targets.ProfileClose`; строка `Press ProfileClose` на шаге `Login.Remeasure` была в таблице, её действие зовёт тот же `CloseProfiles`, что и прежняя подписка. Помощник ряда с собственным действием (`AddLoginButton`) снят: читателей не осталось. Событие `ProfileClosed` оставлено: подъёмы есть у других кнопок (профили, редактор). Комментарий ядра переписан, код ядра не менялся. Тест: `RemeasureCancel_DeclaresProfileClose` (1 факт) в `FlowLoginButtonsTests`. Числа тестов в копии (база 918782ae): Core 1083 (2 пропуска), View 2128, Capture 93, Voice 22 (1 пропуск), отказов 0. По разведке `facts-t111f5d2z-tails.md` остальные носители собственного действия исключения: мост жеста остаётся механизмом исключений (ступени скорости карточки записи), задача T111f5d2z закрывается с этим решением.

Расход: один исполнитель, 36 вызовов, около 0,81 миллиона токенов, 12 минут.
