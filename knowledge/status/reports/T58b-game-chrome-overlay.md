# T58b: игровой HUD, слой поверх сцены (S54, S55)

Статус: завершена
Каталог работы: C:\Users\ilril\AppData\Local\Temp\gc-scratch\

## План

1. [x] Правка 1: панель оценки — горизонтальная Grid (метка+подстрока слева, число справа 44 Bold)
2. [x] Правка 2: слайдер «Кадр» — Background Solid(TrackColor), BorderBrush Solid(PanelBorder)
3. [x] Правка 3: подпись значения «Кадр» — FontFamily Segoe UI
4. [x] Overlay: убрать фон и IsHitTestVisible=false, новый BuildOverlay
5. [x] a. Таблетка «Пауза»
6. [x] b. Отсчёт (эллипс 260 + текст 150, ScaleTransform 0.7)
7. [x] c. Карточка результатов (+ GameStyle.MakeSecondaryButton)
8. [x] d. Меню ракурса (затемнение + планшет + CameraHost 160x120)
9. [x] Новые члены: CameraHost, FinalRetryClick/FinalCloseClick, SetPaused, ShowCountdown, ShowFinal, SetCameraMenu, HideAllOverlays
10. [x] Program.cs: снимки pause, countdown, final, camera (+ подписки на события)
11. [x] Сборка dotnet build Scratch.csproj (предупреждений 0)
12. [x] Прогон exe, проверка шести PNG (размеры в байтах)
13. [x] Финал: копия GameChrome.cs в tools/player_trial, build PlayerTrial.csproj (результат ниже)

## Прогресс

- Старт: файл статуса создан.
- Прочитаны gc-scratch/GameChrome.cs, Program.cs, Scratch.csproj (net48, WPF, gamechrome_scratch).
- GameChrome.cs переписан: правки 1-3 (горизонтальная панель оценки, дорожка слайдера, Segoe UI у «x1.0»).
- BuildOverlay: таблетка «Пауза», отсчёт (эллипс 260, ScaleTransform 0.7), карточка результатов, меню ракурса
  (затемнение #990B0C10 с закрытием по клику + планшет + CameraHost 160x120). Overlay без фона и без
  IsHitTestVisible=false. Добавлен GameStyle.MakeSecondaryButton.
- Новые члены: CameraHost, FinalRetryClick/FinalCloseClick, SetPaused, ShowCountdown (анимация 0.7→1.0, 200 мс),
  ShowFinal, SetCameraMenu, HideAllOverlays (реализован).
- Program.cs дополнен: pause/countdown/final/camera, подписки FinalRetry/FinalClose на вывод в консоль,
  FillCameraHost (9 кнопок-заглушек c01..c09 по эллипсу).
- Собираю: dotnet build Scratch.csproj.

## Сборки

1. `dotnet build Scratch.csproj` (gc-scratch): успешно, 0 ошибок, 0 предупреждений (MSBuild 17.3.2).
2. Финал, `dotnet build tools/player_trial/PlayerTrial.csproj` из C:\work\dancelab — дословно:

```
MSBuild version 17.3.2+561848881 for .NET
  Определение проектов для восстановления...
  Все проекты обновлены для восстановления.
  DanceLab.Capture -> C:\work\dancelab\src\DanceLab.Capture\bin\Debug\net48\DanceLab.Capture.dll
  DanceLab.Capture.Nuitrack -> C:\work\dancelab\src\DanceLab.Capture.Nuitrack\bin\Debug\net48\DanceLab.Capture.Nuitrack.dll
  DanceLab.Core -> C:\work\dancelab\src\DanceLab.Core\bin\Debug\net48\DanceLab.Core.dll
  DanceLab.Capture.Kinect -> C:\work\dancelab\src\DanceLab.Capture.Kinect\bin\Debug\net48\DanceLab.Capture.Kinect.dll
  DanceLab.View -> C:\work\dancelab\src\DanceLab.View\bin\Debug\net48\DanceLab.View.dll
  PlayerTrial -> C:\work\dancelab\tools\player_trial\bin\Debug\net48\player_trial.exe

Сборка успешно завершена.
    Предупреждений: 0
    Ошибок: 0

Прошло времени 00:00:01.59
```

Чужие файлы (src/DanceLab.View/FrameFollower.cs, tests/DanceLab.View.Tests/FrameFollowerTests.cs) не трогались;
DanceLab.View в этой сборке собрался без ошибок.

## Снимки

Прогон gamechrome_scratch.exe из gc-scratch: все шесть сняты, 1283x743, без ошибок; события
FinalRetry/FinalClose не вызывались (только подписаны на вывод «EVENT FinalRetry» / «EVENT FinalClose»).

- play.png — 40823 байта
- other.png — 36475 байта
- pause.png — 38444 байта
- countdown.png — 45610 байта
- final.png — 56128 байта
- camera.png — 41056 байта

Каталог: C:\work\dancelab\data\preview\game-scratch\

## Предупреждения сборки

(пока нет)
