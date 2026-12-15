# T67a: мерки тела, узнавание, профиль (S60-S62)

- [x] A. BodyMeasures.cs
- [x] B. UserProfile.cs
- [x] C. ProfileMatcher.cs
- [x] D. тесты ProfileTests.cs
- [x] E. сборка и тесты

Итог: dotnet build DanceLab.sln — 0 предупреждений, 0 ошибок;
dotnet test tests/DanceLab.Core.Tests — 93 пройдено (было 84, добавлено 9).
Поправка по ходу: Assert.Equal(0, Versions.Count) заменён на Assert.Empty
(анализатор xUnit2013 ломал сборку).
