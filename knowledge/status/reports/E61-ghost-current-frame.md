# E61: связка рамки текущего кадра (T53)

Статус: выполнено (исполнитель, 2026-12-14)

План:
- [x] Файлы прочитаны (ScreenBox, FrameFollower, GhostCanvas, MainWindow 940-1010, оба теста)
- [x] A. ScreenBox.cs: поля CurLeft/CurRight после CurFeetY, параметры конструктора curLeft/curRight, класс-комментарий дополнен
- [x] B. FrameFollower.cs: curNearestUMin/UMax, присваивания в ветке nearest, curLeft/curRight переданы в ScreenBox, summary дополнен
- [x] C. GhostCanvas.cs: SetFrame 15 параметров, вызов SceneFollower.Update с cur*, OnRender с 11 нулями, summary дополнен
- [x] D. MainWindow.cs: оба вызова SetFrame в StepVideoFrame заменены, комментарий дополнен
- [x] E. Тесты: ScreenBoxTests.cs добавлен ScreenBox_CurrentSides_DefaultIsNaN; FrameFollowerTests.cs в CurrentFrameBoxFollowsCurrentFrame добавлены проверки CurLeft/CurRight (не NaN). Проверку ширины Cur-рамки против объединённой НЕ добавил (оговорка брифа): ширина bbox отдельного кадра в RoundedTimesTrack постоянна (140 px: uMin/uMax сдвигаются на одинаковые 200 px с кадра 100), но объединённая рамка окна ±0.7 с для t=2.0 захватывает кадры 78–162 по обе стороны сдвига — её ширина 340 px, поэтому (CurRight−CurLeft) = 140·z ≠ (Right−Left) = 340·z. Реальный прогон это подтвердил: «ширина Cur-рамки 1259,999 против объединённой 3059,998» — проверка удалена
- [x] F. grep: вызовы SetFrame только в GhostCanvas.cs (определение + OnRender) и MainWindow.cs (2 вызова); других нет
- [x] Проверка: dotnet build DanceLab.sln — «Сборка успешно завершена. Предупреждений: 0. Ошибок: 0» (12.02:00:00 ~11 с, все проекты, включая DanceLab.View, PlayerTrial, DanceLab.View.Tests)
- [x] Проверка: dotnet test tests/DanceLab.View.Tests — «Пройден! не пройдено 0, пройдено 51, пропущено 0, всего 51» (первый прогон: 1 красный — добавленная проверка ширины Cur-рамки, см. пункт E; после её удаления по оговорке брифа — 51/51)
- [x] Проверка: dotnet test tests/DanceLab.Core.Tests — «Пройден! не пройдено 0, пройдено 64, пропущено 0, всего 64»
