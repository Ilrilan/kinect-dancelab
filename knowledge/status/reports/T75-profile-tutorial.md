# T75: профиль помнит, что обучение жестам пройдено

Спека: `specs/player/trial-gesture-menu.md`, подраздел «Ядро: профиль помнит обучение».

- [x] A. UserProfile: свойство TutorialDoneUtc, параметр конструктора, Create null, Restore optional, With-методы переносят, WithTutorialDone (только TutorialDoneUtc, Unspecified → UTC)
- [x] B. ProfileStore: ProfileDto.TutorialDoneUtc, ParseProfile читает необязательное поле (нет/null → null, строка → TryDate, другое → InvalidDataException), RestoreProfile + ToDto
- [x] C. тесты: ProfileTests.TutorialDonePropagatesAndWithTutorialDoneSets (плюс LastUsedUtc не меняется — поправка ПМ); ProfileStoreTests: круг Save→Load с датой и null, формат записи "yyyy-MM-ddTHH:mm:ssZ", Load_TutorialDoneUtc_MissingNullAndBadTypes (нет поля / null / "not a date" → Empty / число → Empty)
- [x] D. сборка: dotnet build DanceLab.sln — предупреждений 0, ошибок 0
- [x] E. прогон тестов: dotnet test tests/DanceLab.Core.Tests — пройдено 145, не пройдено 0 (было 143, новые 2)
