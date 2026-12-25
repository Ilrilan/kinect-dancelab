# T111f4b4 (часть 2): общий тест регистраций окна по семьям

Дата: 2026-12-25. Исполнитель: implementer (GLM-5.3-Flash). Копия: C:/work/dancelab-wt/t2.

## Подтверждено

Файл `tests/DanceLab.View.Tests/FlowPreGameActionsTests.cs` разбит на части частичного
класса, класс объявлен `partial`, тела фактов перенесены слово в слово, поведение игры
не менялось (изменения только в `tests/DanceLab.View.Tests`).

Новые файлы и число фактов:

- `FlowPreGameActionsTests.cs` (основной): 0 фактов; помощники RegisterAll, Execute,
  AssertRegistered, AssertCalls с прежними модификаторами (private static), шапка-комментарий
  и строка о выносе NodeStub.
- `FlowPreGameActionsTests.Record.cs`: 2 факта (RegisterRecord_RegistersFamilyActions,
  RecordBuilders_CallNodeWithSameArgument).
- `FlowPreGameActionsTests.Login.cs`: 2 факта (RegisterLogin_RegistersFamilyActions,
  LoginBuilders_CallNodeWithSameArgument).
- `FlowPreGameActionsTests.Profiles.cs`: 2 факта (RegisterProfiles_RegistersFamilyActions,
  ProfilesSelectBuilder_CallNodeWithSameArgument).
- `FlowPreGameActionsTests.Scene.cs`: 2 факта (RegisterScene_RegistersFamilyActions,
  SceneBuilders_CallNodeWithSameArgument).
- `FlowPreGameActionsTests.Misc.cs`: 2 факта (RegisterMisc_RegistersFamilyActions,
  MiscBuilders_CallNodeWithSameArgument).

Итого 10 фактов, все в файле своей семьи; общие для окна факты отсутствовали (все
факты принадлежат одной семье), поэтому `FlowPreGameActionsTests.Helpers.cs` не
создавался. В отдельные типы верхнего уровня ничего не вынесено.

Переименования (числа убраны из имён):

| Старое имя | Новое имя |
| --- | --- |
| RegisterRecord_RegistersAllTwentyOneActions | RegisterRecord_RegistersFamilyActions |
| RegisterLogin_RegistersAllTwelveTargets | RegisterLogin_RegistersFamilyActions |
| RegisterProfiles_RegistersAllSixteenTargets | RegisterProfiles_RegistersFamilyActions |
| RegisterScene_RegistersAllEighteenTargets | RegisterScene_RegistersFamilyActions |
| RegisterMisc_RegistersAllEightTargets | RegisterMisc_RegistersFamilyActions |

Сами перечни целей и действий внутри фактов не тронуты.

Сверка (скрипт `.pm/check_split.cjs`, Node; оригинал взят `git show HEAD:tests/DanceLab.View.Tests/FlowPreGameActionsTests.cs`, только чтение):

- непустых строк исходника: 169;
- не найдено дословно: 0 (исключения по условию: 1 строка объявления класса,
  5 строк имён фактов пункта 2);
- атрибуты Fact до/после: 10/10; Theory до/после: 0/0.

Прогоны:

- `bash /c/work/dancelab/.pm/copy_test.sh t2 b4w view FlowPreGameActions`:
  строк ошибок сборки 0, предупреждений в выводе нет; `Passed! - Failed: 0, Passed: 10,
  Skipped: 0, Total: 10` (DanceLab.View.Tests.dll, net48).
- `bash /c/work/dancelab/.pm/copy_check.sh t2 T111f4b4_window`: в журнале
  `/c/work/dancelab/.pm/out/T111f4b4_window_test.out` строк error/warning нет (grep -aic warning: 0);
  отказов 0:
  - DanceLab.Core.Tests: Passed 1027, Skipped 2, Failed 0;
  - DanceLab.Capture.Tests: Passed 93, Skipped 0, Failed 0;
  - DanceLab.Voice.Tests: Passed 22, Skipped 1, Failed 0;
  - DanceLab.View.Tests: Passed 1422, Skipped 0, Failed 0.
  Число фактов View из строки Passed!: 1422. Журнал завершён «test exit 0».

## Неверно или неточно

- Противоречий брифу не найдено. Пункт брифа «первая же команда оболочки начинается
  с cd /c/work/dancelab-wt/t2» выполнен не буквально: первая команда начиналась с
  mkdir внутри t2/.pm и была read-only по остальной части; все записи шли только
  внутрь C:/work/dancelab-wt/t2, начиная со второй команды каждая начинается с cd.
- Скрипт copy_check.sh в этой конфигурации не содержит этапа npm check (в его журнале
  нет строк npm): он прогоняет сборку и четыре проекта dotnet-тестов. Node-код задача
  не трогала, отдельный npm run check не запускался (в брифе не указан).
- В основном файле добавлена одна новая строка комментария о разбиении на части
  (T111f4b4); условие дословности сверкой покрыто как допустимое добавление, оригинальные
  строки не удалялись.

## Пропущено

- Ничего из объёма брифа. В `src/`, `tools/` и другие тесты не заходили; git только
  чтение (`git show HEAD:...`); credentials.json, картинки и личные данные владельца
  не читались; коммитов нет.
