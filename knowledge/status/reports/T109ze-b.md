# T109ze-b: слои игроков второй сцены в парной игре

Статус: влито в main 29.12.2026

Бриф: .pm/briefs/audit/T109ze-b.md. Спека: specs/player/second-scene-change.md (S2, S3, S6, Contract, строка T109ze-b). Факты: knowledge/status/reports/facts-t109ze-duo-channel.md.

## Ход работы

- Спека и факты прочитаны. Копия C:/work/dancelab-wt/z109b на ветке z109b.
- Прочитаны целевые файлы: MainWindow.cs (поля secondGhost), WindowViewParts.BuildVideo, MainWindow.Play.CreateAttemptFeature, SecondViewController (ApplySecondViewSource), RecordCardLoader, MainWindow.Startup (тик), DuoZoneRenderer, MainWindow.Duo (делегаты очистки, конструктор duoZone), DuoAttemptRunner.UpdateLiveDuo.
- Путь передачи слоёв выбран как у secondGhost: члены IViewsHost и IRecordCardHost (явные реализации окна), без IAttemptView. Потребители обновлений заглушек найдены: AngleRingTests.ViewsPaneHost, ViewsFeatureTests.Helpers.FakeHost, RecordCardSpeedTests.Fakes.StubHost, RecordCardFeatureTests.Helpers.StubHost, RecordCardStartTests.Fakes.SplitHost.
- Состояние снимка two-views-duo уже заведено в StartupRecordShots (вход вдвоём, LoadRecord, R) и ShotStates/ShotBeams; в GameScreenShots остаётся случай с ракурсом c09.
- Приступаю к правкам: поля окна, компоновка, интерфейсы, контроллер, загрузчик, тик, зоны, очистка.
- Готово: поля secondUserLeft/secondUserRight (MainWindow.cs), компоновка в строке 1 (WindowViewParts), члены IViewsHost/IRecordCardHost + реализации окна (Views/Card), шимы и угол/видимость в SecondViewController, SetLengths/SetGroundShift списком в RecordCardLoader, helper UpdateSecondSceneView в MainWindow.Startup, очистка в делегатах MainWindow.Duo, DuoZoneRenderer принимает слои и кормит их кадрами зон, заглушки пяти тестовых хостов обновлены.
- Дальше: новый файл тестов, дополнения регрессий duo, случай two-views-duo в GameScreenShots, прогон copy_test.
- Готово: тесты SecondSceneDuoTests.cs (раскладка, кормление тиком зон, очистка, соло не кормит слои), дополнения DuoPlayStartRegression и DuoNoVideoRegression (слои показаны, угол равен secondGhost, после старта оба слоя с кадрами), случай two-views-duo в GameScreenShots (SecondViewCamera c09 + ApplySecondViewSource; лестница старта уже была в StartupRecordShots). Вызов конструктора DuoZoneRenderer в DuoZoneRendererTests обновлён под новую сигнатуру (без новых фактов). LOC всех изменённых файлов до 200 (максимум 190: SecondViewController, RecordCardStartTests.Fakes).
- Запущен прогон bash /c/work/dancelab/.pm/copy_test.sh z109b z109b view Tests.
- Прогон прошёл: сборка без ошибок (error lines 0, exit 0), тесты DanceLab.View.Tests: Passed 2537, Failed 0, Skipped 0 (было 2533, плюс 4 новых факта).

## Итог

### Сделано

1. Слои игроков второй сцены: поля secondUserLeft и secondUserRight рядом с secondGhost, флаги ShowFloor/ShowLabels/ShowDirectionArrow false, UserAtReferenceRoot true, ReferenceOpacity 0 (tools/player/MainWindow.cs:116-121); оба в строке 1 сетки secondViewHost поверх secondGhost, тот же родитель, без своей высоты (tools/player/Startup/WindowViewParts.cs:49-53). Наружу возвращены тем же способом, каким возвращается secondGhost: члены IViewsHost (tools/player/Features/IViewsHost.cs:37-38) и IRecordCardHost (tools/player/Features/IRecordCardHost.cs:80-81) с явными реализациями окна (tools/player/MainWindow.Views.cs:81-82, tools/player/MainWindow.Card.cs:79-80) и шимами моста (tools/player/Features/RecordCardHostBridge.cs:64-65). Класс GhostCanvas не менялся.

2. Слои получают всё, что получает secondGhost: угол CameraYawRad при двух ракурсах и видимость вместе с ним (tools/player/Features/SecondViewController.cs:186-193, шимы :56-58), SetLengths и SetGroundShift при загрузке записи (tools/player/Features/RecordCardLoader.cs:91-106, помощник SecondSceneCanvases :126-133), на каждом тике SetReference и SetFrame запасным широким видом (tools/player/MainWindow.Startup.cs:114, помощник UpdateSecondSceneView для трёх холстов списком :136-150). Строки по три раза не копированы: два коротких помощника-списка.

3. Кормление и очистка: DuoZoneRenderer принимает слои параметрами конструктора (tools/player/Features/DuoZoneRenderer.cs:40, поля :25-26; окно передаёт в tools/player/MainWindow.Duo.cs:99) и на каждой зоне зовёт SetUser с тем же кадром и отклонениями для парного слоя, включая очистку при потере игрока (DuoZoneRenderer.cs:139, :145, вызовы :88-89) и в раннем выходе без попытки вдвоём (:72-73). Очистка зон делегатами окна очищает и слои (tools/player/MainWindow.Duo.cs:84-91). Новый член IAttemptView не понадобился. SetStaticView зон слои не получают: это зонный масштаб, secondGhost его не получает, слои рендерятся через SetFrame тика (по спеке S6: слои получают то, что получает secondGhost).

4. Тесты: новый файл tests/DanceLab.View.Tests/SecondSceneDuoTests.cs, четыре факта: раскладка (строка 1, общий родитель с secondGhost, ReferenceOpacity 0, UserAtReferenceRoot, флаги false, нет своей высоты, :25), кормление тиком зон обоих слоёв теми же кадрами (:53), очистка зон пустит слои (:78), одиночная игра: SetGhostUser кормит secondGhost и не кормит слои (:104). Чтение состояния реального GhostCanvas по UserAnchor/UserBounds, образцы: GameChromeSecondSceneTests и DuoZoneRendererTests. Конструкторный вызов в DuoZoneRendererTests.cs:37 обновлён под новую сигнатуру (два поля заглушки, новых фактов в старом файле нет). Заглушки хостов обновлены: AngleRingTests.cs:136-137, ViewsFeatureTests.Helpers.cs:115-116, RecordCardSpeedTests.Fakes.cs:153-154, RecordCardFeatureTests.Helpers.cs:72-74 и :124-125, RecordCardStartTests.Fakes.cs:60-62 и :111-112.

5. Регрессии: DuoPlayStartRegression.cs, блок двух ракурсов: слои показаны, угол равен углу secondGhost, после старта попытки оба слоя получили кадры, строка журнала дополнена (tools/player/Regression/DuoPlayStartRegression.cs:181-199). DuoNoVideoRegression.cs, блок двух ракурсов: те же три проверки (tools/player/Regression/DuoNoVideoRegression.cs:92-108). Прогон регрессий с окном, как вел бриф, не запускался.

6. Снимок two-views-duo: случай в switch и метод TwoViewsDuoForShot, второй ракурс c09 (константа NoVideoCamera) и пересчёт источника второго вида (tools/player/Shots/GameScreenShots.cs:72-74, :154-163). Вход вдвоём, LoadRecord и старт попытки по R для этого состояния уже делает лестница старта (tools/player/Startup/StartupRecordShots.cs:87-116, SetViewCount(2) до LoadRecord), поэтому состояние снимка только доводит ракурс. Снимок делает ведущий.

### Неверно или неточно

- Бриф пункта 6 предполагал искать способ включить парную игру по образцу DuoPlayStartRegression: для состояния two-views-duo этот вход уже был заведён в StartupRecordShots и ShotStates/ShotBeams (упоминание two-views-duo найдено grep), включать парную игру в GameScreenShots заново не потребовалось.
- В брифе фактов уборка зон названа только в делегатах MainWindow.Duo.cs:82-83: зоны очищаются и в раннем выходе DuoZoneRenderer.Update, слой очищен и там, иначе расходился бы с зонами на тиках без попытки вдвоём.

### Пропущено

- Прогон набора duo, снимков и окна игры не выполнялся: по брифу их ведёт ведущий; регрессии и снимок только дописаны. Других пропусков нет, все шесть пунктов сделаны.

### Прогон

- bash /c/work/dancelab/.pm/copy_test.sh z109b z109b view Tests: error lines in build 0, build exit 0; тесты DanceLab.View.Tests: Passed 2537, Failed 0, Skipped 0 (было 2533, новые факты 4), отказов 0.

### Строки кода изменённых файлов (лимит 200)

- tools/player/MainWindow.cs 174
- tools/player/Startup/WindowViewParts.cs 83
- tools/player/MainWindow.Views.cs 88
- tools/player/MainWindow.Card.cs 123
- tools/player/MainWindow.Duo.cs 131
- tools/player/MainWindow.Startup.cs 173
- tools/player/Features/IViewsHost.cs 47
- tools/player/Features/IRecordCardHost.cs 85
- tools/player/Features/RecordCardHostBridge.cs 79
- tools/player/Features/RecordCardLoader.cs 165
- tools/player/Features/SecondViewController.cs 190
- tools/player/Features/DuoZoneRenderer.cs 115
- tools/player/Regression/DuoPlayStartRegression.cs 172
- tools/player/Regression/DuoNoVideoRegression.cs 148
- tools/player/Shots/GameScreenShots.cs 178
- tests/DanceLab.View.Tests/SecondSceneDuoTests.cs 154 (новый файл)
- tests/DanceLab.View.Tests/DuoZoneRendererTests.cs 139
- tests/DanceLab.View.Tests/AngleRingTests.cs 132
- tests/DanceLab.View.Tests/ViewsFeatureTests.Helpers.cs 158
- tests/DanceLab.View.Tests/RecordCardSpeedTests.Fakes.cs 169
- tests/DanceLab.View.Tests/RecordCardFeatureTests.Helpers.cs 152
- tests/DanceLab.View.Tests/RecordCardStartTests.Fakes.cs 190
