# T110k: зоны игры вдвоём: призрак игрока у корня эталона, ось середины зоны равна корню эталона

## Ход работы

- Старт: бриф прочитан, файл статуса создан. HEAD d77deb2, ветка ki подтверждены.
- Разведка: DuoRegression.cs проверок старого правила оси не держит (там ракурсы зон и верх эталона), файл менять не нужно. Имя факта LoginLayoutTests в коде живёт только в самом тесте.
- Правки внесены: MainWindow.cs (переключатель у обоих призраков зон, переписан комментарий у полей, сняты zoneAxisM, zoneAxisValid, zoneAxisUtc, ZoneSmoothWindowSec), MainWindow.Duo.cs (ось в обеих ветках UpdateZoneSide по корню эталона, снят расчёт dt и параметр dt, переписаны summary), LoginLayoutTests.cs (факт держит включённый переключатель у зон, имя и документация по смыслу).
- Далее: сборка решения, тесты, проверка концов строк.

## Итог

### Сделал

- tools/player_trial/MainWindow.cs: обоим призракам зон (zoneGhostLeft, zoneGhostRight) в настройке зон включён UserAtReferenceRoot; комментарий у полей переписан под новое правило (T110k, S123); сняты поля сглаживания оси zoneAxisM, zoneAxisValid, zoneAxisUtc и константа ZoneSmoothWindowSec вместе с документацией.
- tools/player_trial/MainWindow.Duo.cs: в UpdateZoneSide обе ветки (с кадром игрока и без) строят кадр вида new ZoneFrame(scale, floor, refRoot.X, refRoot.Z, refRoot.X, refRoot.Z), то есть ось середины зоны всегда равна корню эталона, множитель перспективы 1; из UpdateZones снят расчёт dt, параметр dt у UpdateZoneSide удалён; сброс осей при старте попытки снят; summary UpdateZones и UpdateZoneSide переписаны. Остальное не тронуто: масштаб зоны, линия пола, краска отклонений, SetUser(frame, deviation), SetStaticView, подсказка «игрока не видно», процент. ZoneProjection слоя вида не менялся.
- tests/DanceLab.View.Tests/LoginLayoutTests.cs: факт переименован в TutorialGameAndZoneGhosts_UserAtReferenceRootOnlyWhereSpecified, держит включённый переключатель у зон слева и справа, документация переписана (T110g, T110k).
- tools/player_trial/Regression/DuoRegression.cs не тронут: проверок старого правила (ось по настоящему корню игрока, зона следует за игроком) в нём нет.

### Прогнал

- dotnet build DanceLab.sln (с -p:NuitrackNet): 0 Warning(s), 0 Error(s).
- dotnet test DanceLab.sln --no-build: Core 597 (passed 595, skipped 2), Capture 57 passed, View 899 passed, Voice passed 9 и skipped 1; Failed: 0. Число фактов по сборкам совпало с ожиданием брифа (Core 597, Capture 57, View 899, Voice 9 и 1 пропуск).
- node .pm/tools/eolchk.cjs .pm/files.txt: files 4, problems 0 (концы строк CRLF у файлов кода).

### Не подтвердил / проблемы

- Расхождений с брифом нет. Наблюдение: в Core 2 пропущенных факта из 597 (в брифе упомянут только 1 пропуск в Voice); пропуски были и до задачи, число фактов совпадает с ожидаемым, на результат задачи не влияет.
- Регрессии duo с окном в копии не запускались (по запрету брифа): их делает ведущий в основной папке; снимки game-duo и game-duo-no-video - тоже за пределами задачи.
