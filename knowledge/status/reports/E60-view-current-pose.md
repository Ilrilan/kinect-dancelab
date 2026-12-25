# E60a: рамка текущего кадра в ScreenBox (T52)

Дата: 2026-11-24. Бюджет: 4 файла, 25 минут.

## План

1. ScreenBox.cs: поля CurTop/CurBottom/CurFeetY + параметры конструктора.
2. FrameFollower.cs: вычисление рамки ближайшего кадра.
3. Тесты: ScreenBox_CurrentFrame_DefaultIsNaN, CurrentFrameBoxFollowsCurrentFrame.
4. Прогон: dotnet build DanceLab.sln, dotnet test tests/DanceLab.View.Tests.

## Ход работы

- [x] Спека S47 (specs/player/player.md:101, контракт «Доведения по финальному туру, продолжение» :286) и T52 прочитаны; ScreenBox.cs, FrameFollower.cs, оба теста прочитаны.
- [x] Правки сделаны: ScreenBox.cs (CurTop/CurBottom/CurFeetY + 3 необязательных параметра конструктора), FrameFollower.cs (curNearestVMin/VMax + curVMaxPad/curBottom/curTop/curFeetY при построении ScreenBox), ScreenBoxTests.cs (+ScreenBox_CurrentFrame_DefaultIsNaN), FrameFollowerTests.cs (RoundedTimesTrack + lowerFromFrame/lowerRows, +CurrentFrameBoxFollowsCurrentFrame).
- [ ] Прогон dotnet build DanceLab.sln и dotnet test tests/DanceLab.View.Tests.
