# T67b: хранилище профилей (S68)

- [x] A. ProfileStoreState.cs — написан: конструктор копирует список и нормализует CurrentId, WithProfiles/WithCurrent, Empty, ArgumentNullException на null
- [x] B. ProfileStore.cs — написан: Load с catch → Empty (JsonDocument вручную), Save через .tmp + Replace/Move, JsonSerializer camelCase с отступами, даты yyyy-MM-ddTHH:mm:ssZ, NaN-версии не пишутся, DefaultPath через предков с DanceLab.sln
- [x] C. тесты ProfileStoreTests.cs — написаны: 11 фактов (a-i + конструктор null)
- [x] D. сборка и тесты — dotnet build DanceLab.sln: 0 предупреждений, 0 ошибок; dotnet test tests/DanceLab.Core.Tests: 104/104 пройдено (93 прежних + 11 новых)
- Заметка: у UserProfile нет публичного способа задать Id, а круг Save → Load обязан сохранять id из файла (тест a) — в ProfileStore профиль собирается через Create/With*, затем id восстанавливается закрытым конструктором через рефлексию
- Заметка 2: на net48 ConstructorInfo.Invoke(null, args) (двухаргументный MethodBase.Invoke) бросает TargetException для конструктора; использован одноаргументный Invoke(object[]), после этого всё прошло
- Заметка 3: решение собирается в bin\x64\Debug, dotnet test без пересборки берёт bin\Debug — прогон тестов делать без --no-build
