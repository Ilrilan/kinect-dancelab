# T58a: игровой HUD, полосы (S52-S55)

## План
- [x] 0. Создан файл статуса, временный каталог gc-scratch
- [x] 1. Образцы прочитаны; спека подтверждает числа брифа; csproj player_trial — SDK-стиль, GameChrome.cs подхватится автоглоббингом, конфликтов имён нет
- [x] 2. A+B: UiMode и GameStyle (15 цветов, Radius, StageBrush, MakePlate, MakeText, MakeRoundButton, MakePrimaryButton, MakeSegmentButton, SetSegmentSelected)
- [x] 3. C: GameChrome (Top/Bottom/Overlay, события Play/Restart/Attempt/CameraMenu/Debug + Speed/Zoom, Set-методы, HideAllOverlays)
- [x] 4. D: Program.cs — окно 1320x780, прогон, снимки play.png и other.png
- [x] 5. dotnet build Scratch.csproj — 0 ошибок, 0 предупреждений (первый прогон: 6 ошибок — RadialGradientBrush(Color,Color) вместо GradientStop-конструктора на net48, TemplateBindingExtension через SetValue как в образце MainWindow, out DockPanel в Program.cs; исправлены, пересборка чистая)
- [x] 6. Прогон exe: exit=0; play.png 37151 байт, other.png 35200 байт (1283x743, снимок корневого DockPanel без рамки окна); EVENT-строк нет (события программно не звались)
- [x] 7. Финал: «ГОТОВО» найдена в T54a-framing-plan.md на 2-й проверке (~4 мин от старта опроса, лимит 20 мин не исчерпан) → GameChrome.cs скопирован в tools/player_trial/GameChrome.cs (25093 байта) → dotnet build DanceLab.sln выполнен.

## Результат
- Файлы: C:\Users\ilril\AppData\Local\Temp\gc-scratch\{GameChrome.cs, Scratch.csproj, Program.cs} + C:\work\dancelab\tools\player_trial\GameChrome.cs.
- Снимки: C:\work\dancelab\data\preview\game-scratch\play.png (37151 байт), other.png (35200 байт), 1283x743 (корневой DockPanel, без рамки окна).
- dotnet build Scratch.csproj: «Сборка успешно завершена. Предупреждений: 0. Ошибок: 0».
- Прогон gamechrome_scratch.exe из каталога gc-scratch: exit=0, оба PNG созданы, EVENT-строк нет (события программно не вызывались).
- dotnet build DanceLab.sln (slн_exit=0): собраны DanceLab.Capture, DanceLab.Capture.Nuitrack, DanceLab.Core, DanceLab.Capture.Kinect, PoseEval, DanceLab.Capture.Tests, DanceLab.Core.Tests, DanceLab.View, SensorProbe, SensorView, PlayerTrial (с новым GameChrome.cs), DanceLab.View.Tests; «Сборка успешно завершена. Предупреждений: 0. Ошибок: 0. Прошло времени 00:00:03.76».
- Замечание по компоновке (на усмотрение ПМ по снимкам): панель оценки в верхней полосе выше полосы 64px (метка 12 + число 44 + подстрока 13 + Padding 16,8 ≈ 107px); нижняя часть числа и подстрока попадают под слой сцены. Сделано строго по брифу/спеке.
- Тесты прогонами не затрагивались (задача только на сборку и снимки).

## Ход работы
- 2026-12-14: старт; работаю в C:\Users\ilril\AppData\Local\Temp\gc-scratch\, в репозитории до финала правлю только этот файл статуса.
- 2026-12-14: сборка и прогон прошли; замечание по компоновке: панель оценки в верхней полосе (число 44pt + метка + подстрока при высоте полосы 64 и Padding 16,8) выше полосы, нижняя часть числа и подстрока уходят под слой сцены — сделано строго по брифу, вопрос на усмотрение ПМ по снимкам.

## Результат
- (заполняется в конце)
