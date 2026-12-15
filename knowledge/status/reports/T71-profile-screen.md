# T71: экран профиля (S67, S68)

- [x] A. PreGameChrome: список и панель профиля
Правки внесены: экран профиля (столбец 440, панель 640, «Готово»), события ProfileClosed/RitualRequested/ProfileCreated/ProfileEdited/ProfileSelected/ProfileDeleted, SetSensor, SetProfiles перестраивает список и панель, Show(PreGameScreen.Profile), хлебные крошки «Профиль» уже были.
- [x] B. PreGameChrome: правка, создание, удаление, SetSensor
Панель правки (поле имени с сохраном текста при перестроении, палитра 6 цветов, «Перезаписать мерки» с учётом SetSensor, «Сохранить» с валидацией имени, «Отмена»), подтверждение удаления с красным текстом.
- [x] C. MainWindow: хранилище, обработчики, путь --profiles
Поля profiles/profilesPath/profileReturnScreen/appliedProfileId, подписки, OpenProfiles/CreateProfile/EditProfile/SelectProfile/DeleteProfile/ApplyProfiles/SaveProfiles, profileReturnScreen в OpenRecord/BackToLibrary, ApplyStartup: состояние profile + хранилище из --profiles, SetSensor в StartAsync/StopAsync/StopNow.
- [x] D. Program.cs
Свойство Profiles, разбор --profiles, перенос в WithSeq, --game-state profile.
- [x] E. сборка и тесты
dotnet build DanceLab.sln: 0 предупреждений, 0 ошибок. DanceLab.View.Tests: 56/56. DanceLab.Core.Tests: 118/118.
- [x] F. снимки и регрессия
profile.png 92128 байт; game-start.png 117114 байт; --regress pregame: RESULT: PASS (data/preview/trial-regress-pregame.log). data/profiles/ после прогонов не существует — рабочий файл не создан.
Замечание: в брифе часовой пояс «Russia Time Zone 11» — на этой машине он даёт зимнее UTC+11, демо-профили покажут «заходил 15.12 21:40», а не московское 13:40 из примера спеки (вероятно, имелся в виду «Russia Time Zone 3»); реализовано ровно как в брифе, строка одна — правится в FormatLastUsed.
