# Критик: T71 (экран профиля)

1. [x] События и SetSensor — PreGameChrome.cs:151-166, 349-356
2. [x] Список профилей — PreGameChrome.cs:241, 490, 502-547, 515, 519, 525
3. [x] «Выберите профиль или создайте новый» — PreGameChrome.cs:253, 579
4. [x] Сведения — PreGameChrome.cs:600-621, 624-655
5. [x] Правка — PreGameChrome.cs:136, 660-743, 748-778
6. [x] Удаление — PreGameChrome.cs:782-818
7. [x] Готово/SetProfiles — PreGameChrome.cs:257-261, 275-285
8. [x] MainWindow: поля, пути, подписки, методы — MainWindow.cs:201-210, 624-634, 923-980
9. [ ]→[x-] неверно: в ветке библиотеки ApplyStartup присваивания profileReturnScreen нет (только Show, MainWindow.cs:1100-1103); OpenRecord:888 и BackToLibrary:909 есть; значение даёт инициализатор поля (207)
10. [x] ApplyStartup, демо-хранилище, Load, заглушка удалена — MainWindow.cs:1069-1103, 1082-1085; grep ProfileStore: 626/974/1085
11. [x] SetSensor у session — MainWindow.cs:2431-2440, 2461-2462, 2515-2516
12. [x] Program.cs — Profiles ~188, WithSeq 250, --profiles 347-350, --game-state profile 285-287
13. [x] dotnet build 0/0; View 56, Core 118
14. [x] RESULT: PASS 15:51:54; profile.png 92128 байт; data/profiles/ нет
15. [x] git status: 3 файла tools + 2 отчёта, specs не тронут
