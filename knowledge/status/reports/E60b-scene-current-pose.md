# E60b: SceneFollower по текущей позе (T52)

Статус: в работе
Начало: 2026-11-24

Спека и оба файла прочитаны (S47 + контракт «Доведения по финальному туру, продолжение»).
net48, xunit 2.7.0, runner 2.5.7, Test.Sdk 17.9.0 — на эти версии ориентируюсь для временного проекта.

План:
1. [x] Прочитать спеку specs/player/player.md (S47 и Contract «Доведения по финальному туру, продолжение (S47)»).
2. [x] Прочитать SceneFollower.cs и SceneFollowerTests.cs.
3. [x] SceneFollower.cs переписан: новая сигнатура Update (20 параметров), выбор рамки (текущая при валидности пяти чисел и curBottom>curTop, curRight>curLeft, иначе объединённая), scaleTarget с допуском Tolerance=30 по выбранной рамке, сглаживание масштаба/пола с шагом gain (снап на первом тике после конструктора/Reset, флаг hasView), центр rootXpx, камера как раньше; XML-комментарии под S47.
4. [x] SceneFollowerTests.cs переписан: Tick под новую сигнатуру (cur* по умолчанию NaN → объединённая рамка), прежние восемь тестов сохранены, добавлены четыре: выбор текущей рамки, откат к объединённой (NaN / curBottom<=curTop / бесконечность), допуск по текущей рамке, сглаживание масштаба и пола ((1−gain)^10, 1e-9).
5. [x] dotnet build src/DanceLab.View — 0 предупреждений, 0 ошибок (Capture и Core пересобраны транзитивно).
6. [x] Временный тестовый проект (C:\Users\ilril\AppData\Local\Temp\e60b-view-tests, ссылка на src/DanceLab.View, xunit 2.7.0 / runner 2.5.7 / Test.Sdk 17.9.0, только SceneFollowerTests.cs): dotnet test — пройдено 12, не пройдено 0, пропущено 0 (12/12). Предупреждения MSB3270 в логе относятся только к временному проекту (AnyCPU против AMD64 у ссылок), не к src/DanceLab.View. Проект удалён.

Статус: завершено 2026-11-24. Изменены только src/DanceLab.View/SceneFollower.cs и tests/DanceLab.View.Tests/SceneFollowerTests.cs; git не трогал, tools/player_trial и ScreenBox/FrameFollower не трогал (следующая задача).
