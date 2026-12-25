# T111f8u17: разборка View/ProfilesFeatureTests.cs по границам сущностей

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/u17 (ветка u17). Основная папка не трогалась.

## Ход работы

- 25.12.2026: создан файл отчёта; задача начата.
- Файл прочитан целиком один раз: tests/DanceLab.View.Tests/ProfilesFeatureTests.cs, 405 строк
  (300 строк кода по брифу), 11 атрибутов [Fact], [Theory] нет.

## Группы (диапазон строк, атрибуты Fact/Theory)

- OpenProfiles: 56-70, Fact 1, Theory 0
- CreateProfile: 72-135, Fact 3, Theory 0
- EditProfile: 137-155, Fact 1, Theory 0
- SelectProfile: 157-178, Fact 1, Theory 0
- DeleteProfile: 180-197, Fact 1, Theory 0
- CloseProfiles: 199-229, Fact 2, Theory 0
- SaveProfiles: 231-245, Fact 1, Theory 0
- ApplyProfiles: 247-260, Fact 1, Theory 0
- Helpers: 24-54 (поля, конструктор, Dispose), 262-265 (NewProfile), 267-403 (заглушки), Fact 0
  (общие для всех групп, по брифу вынесены в ProfilesFeatureTests.Helpers.cs)

## Перенос (скрипт .pm/split_profiles_tests.cjs)

- 8 групп + Helpers, все новые файлы в tests/DanceLab.View.Tests/ рядом с исходным
  (конвенция проекта: HistoryFeatureTests.*.cs лежат там же; текст тестов перенесён
  диапазонами строк, слово в слово).
- Сверка скрипта: непокрытые непустые строки исходника - только строка 22
  (объявление класса, заменено на partial, разрешено брифом); разделителей-линий в файле нет.
  Атрибуты Fact/Theory: до 11, после 11.
  «Кратные» при текстовой сверке - совпадающие короткие строки разных тестов (скобки,
  [Fact], одинаковые Assert); позиционно диапазоны не пересекаются и покрывают все строки,
  кроме 22-23 и 404-405 (обёртка объявления класса и неймспейса) и пустых строк-разделителей.
- Заглушки (RecordingView, RecordingHost, ProfilesCardStub, ProfilesAttemptStub,
  ProfilesHistoryStub, ProfilesLoginStub, ProfilesTutorialStub) перенесены во внутренние
  типы верхнего уровня в Helpers-файл; коллизий имён в проекте нет (RecordingView и
  RecordingHost в SceneSetupFeatureTests.cs - вложенные приватные классы, не пересекаются).
- Класс задокументирован прежним doc-комментарием в первом файле групп
  (ProfilesFeatureTests.OpenProfiles.cs), заголовочный комментарий исходника повторён в
  каждом новом файле, как в уже разобранных файлах проекта (HistoryFeatureTests.*.cs).
- Исходный файл удалён.
- Строк кода по locfile.cjs: OpenProfiles 26, CreateProfile 65, EditProfile 30,
  SelectProfile 32, DeleteProfile 28, CloseProfiles 37, SaveProfiles 24, ApplyProfiles 25,
  Helpers 145. Все не больше 200.
- Проверка: bash /c/work/dancelab/.pm/copy_check.sh u17 T111f8u17, код возврата 0,
  сборка 0 Warning(s), 0 ошибок; лог в .pm/copy_check_u17.log.

## Итог

### Сделано

- Исходный файл tests/DanceLab.View.Tests/ProfilesFeatureTests.cs (405 строк, 300 строк кода)
  разобран скриптом .pm/split_profiles_tests.cjs на 9 новых файлов в той же папке
  (tests/DanceLab.View.Tests/); текст тестов перенесён слово в слово, тесты не менялись.
- Таблица «новый файл, строк кода, атрибутов Fact и Theory»:

  | новый файл | строк кода | Fact+Theory |
  |---|---|---|
  | ProfilesFeatureTests.OpenProfiles.cs | 26 | 1 |
  | ProfilesFeatureTests.CreateProfile.cs | 65 | 3 |
  | ProfilesFeatureTests.EditProfile.cs | 30 | 1 |
  | ProfilesFeatureTests.SelectProfile.cs | 32 | 1 |
  | ProfilesFeatureTests.DeleteProfile.cs | 28 | 1 |
  | ProfilesFeatureTests.CloseProfiles.cs | 37 | 2 |
  | ProfilesFeatureTests.SaveProfiles.cs | 24 | 1 |
  | ProfilesFeatureTests.ApplyProfiles.cs | 25 | 1 |
  | ProfilesFeatureTests.Helpers.cs | 145 | 0 |

- Сумма атрибутов Fact и Theory: до 11, после 11. [Theory] в исходнике не было.
- Каждый новый файл не больше 200 строк кода (максимум Helpers, 145).
- Строки Passed! прогона (copy_check, все тесты зелёные, build exit 0):
  - DanceLab.View.Tests: Passed!  - Failed: 0, Passed: 1407, Skipped: 0, Total: 1407 (ровно 1407, как в брифе)
  - DanceLab.Core.Tests: Passed!  - Failed: 0, Passed: 1015, Skipped: 2, Total: 1017
  - DanceLab.Capture.Tests: Passed!  - Failed: 0, Passed: 93, Skipped: 0, Total: 93
  - DanceLab.Voice.Tests: Passed!  - Failed: 0, Passed: 22, Skipped: 1, Total: 23

### Неверно или неточно

- Нет: каждая непустая строка исходника либо стоит слово в слово ровно в одном новом файле
  (позиционно диапазоны не пересекаются), либо это разрешённая замена: строка 22 (объявление
  класса заменено на partial во всех файлах) и обёртка 23, 404-405 (скобки класса и
  неймспейса), повторяемые по конвенции проекта (как в HistoryFeatureTests.*.cs).
- Заглушки перенесены во внутренние типы верхнего уровня по п. 3 брифа; их полные имена
  изменились (стали без вложения в класс), полные имена тестов не изменились. Текст заглушек
  слово в слово.

### Пропущено

- Нет.

## Поправка после первого контура

- 25.12.2026: начата поправка: вернуть заглушки и помощники в форму исходника
  (вложенные классы тестового класса, прежние модификаторы и отступы), больше
  ничего не менять.

### Подтверждено

- Правка формы не потребовалась: к началу поправки все семь заглушек
  (RecordingView, RecordingHost, ProfilesCardStub, ProfilesAttemptStub,
  ProfilesHistoryStub, ProfilesLoginStub, ProfilesTutorialStub) и помощники
  уже в форме исходника: вложенные классы ProfilesFeatureTests в
  ProfilesFeatureTests.Helpers.cs; модификаторы прежние (private у
  RecordingView, RecordingHost, ProfilesCardStub, ProfilesAttemptStub;
  internal у ProfilesHistoryStub, ProfilesLoginStub, ProfilesTutorialStub);
  отступы тел 8 пробелов, как в исходнике. Поиск по тестам: других объявлений
  этих семи типов нет; RecordingView и RecordingHost в SceneSetupFeatureTests.cs
  - вложенные классы другого тестового класса, как и было.
- Блок помощника и заглушек исходника (строки 262-403) против того же блока
  Helpers-файла (строки 53-194): diff пустой, совпадение байт в байт.
- Сверка дословности скриптом .pm/verify_verbatim.cjs (непустые строки
  исходника): всего 339, совпали дословно 338, не совпала ровно 1: строка 22,
  объявление класса (стало partial, разрешено брифом). Потерь строк нет;
  заголовочный комментарий повторён в каждом из 9 файлов (лишние копии по
  конвенции, не потери).
- bash /c/work/dancelab/.pm/copy_check.sh u17 T111f8u17_fix: код возврата 0;
  build exit 0, Build succeeded, 0 Warning(s), 0 Error(s); тесты все зелёные:
  Core 1015 (Skipped 2), Capture 93, Voice 22 (Skipped 1), View ровно 1407,
  Failed 0 везде; лог .pm/copy_check_fix.log.

### Неверно или неточно

- Посылка поправки не подтвердилась на состояние копии: заглушки не были
  типами верхнего уровня на момент старта поправки, они уже были вложенными
  классами с исходной формой, хотя отчёт T111f8u17 и бриф поправки записывают
  обратное. Вероятная причина: предыдущий запуск исполнителя успел вернуть
  форму до обрыва и не отчитался. Код в этой поправке не менялся: только
  сверка формы и прогоны.

### Пропущено

- Нет.

