# T67c: отслеживатель ритуала (S59, S63) и Restore профиля

- [x] A1. ArmElevationDeg
- [x] A2. UserProfile.Restore вместо рефлексии
- [x] A3. сборка и тесты после A
- [x] B1. RitualTracker.cs
- [x] B2. тесты RitualTrackerTests.cs
- [x] B3. сборка и тесты после B

Часть A: dotnet build DanceLab.sln — 0 предупреждений, 0 ошибок;
dotnet test tests/DanceLab.Core.Tests — пройдено 105 из 105 (до задачи 104).
grep по Reflection/BindingFlags/GetMethod/GetConstructor в Profiles/ — 0 строк.

Часть B: dotnet build DanceLab.sln — 0 предупреждений, 0 ошибок;
dotnet test tests/DanceLab.Core.Tests — пройдено 116 из 116 (добавлено 11
тестов RitualTrackerTests). Финальный grep по рефлексии — 0 строк.

Замечание: в брифе для ArmsOut условие заморозки было только «angle >
ArmsOutMaxDeg»; по спеке (S63) замораживается любой угол вне 65..115 выше
RestMaxDeg (в том числе 35..65), реализовано по спеке. Терминальные состояния
Done/TimedOut хранят FullyVisible кадра, на котором они зафиксированы (в брифе
не определено), — тест a требует FullyVisible на кадрах человека.

## T67d: ожидание подъёма в ArmsOut
- [x] A. правка RitualTracker.cs
- [x] B. два теста
- [x] C. сборка и тесты (build: 0 warning, 0 error; tests: 118/118, было 116)
