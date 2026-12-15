# T72a-2: экран входа (S58, S59, S63)

- [x] A. PreGameChrome: сцена и блок состояния
- [x] B. PreGameChrome: ProfileReturnScreen, CurrentScreen, исправления профиля
- [x] C. DemoProfiles
- [x] D. MainWindow и Program.cs
- [x] E. сборка и тесты (build 0 предупреждений / 0 ошибок; View 56/56; Core 130/130)
- [x] F. снимки и регрессия (login.png 1265x714; profile.png 1265x714; pregame RESULT: PASS)

## T72a-3: знак роста, руководитель лицом, без стрелки, рамка сцены
- [x] A. BodyMeasures: знак роста (head.Y - floorYm + HeadTopM; комментарии «Y головы − пол + HeadTopM»)
- [x] B. тесты (ProfileTests 1.70 − 0 + HeadTopM + проверка пола 0.10; RitualDemoTests 1.70 + HeadTopM; RitualTrackerTests исправлен отрицательный ожидаемый рост)
- [x] C. RitualLeader: направление взгляда (headingRad = Math.PI, doc-комментарий дополнен)
- [x] D. GhostCanvas.ShowDirectionArrow (свойство = true, блок стрелки в DrawGhost под if)
- [x] E. PreGameChrome: рамка и миниатюры (MakePoseThumb и сцена входа ShowDirectionArrow = false; сцена в Border: 1 PanelBorder, радиус 14, отступ 12)
- [x] F. сборка, тесты, снимки (build 0/0; Core.Tests 130 пройдено; View.Tests 56 пройдено; login/profile/record-jb по 1265x714)
