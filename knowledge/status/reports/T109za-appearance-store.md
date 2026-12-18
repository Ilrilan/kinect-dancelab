# T109za — ядро: хранилище настройки вида

## Ход работы

- 20:01 — Начало: бриф прочитан, копия `C:/work/dancelab-wt/t109za` на месте. Читаю спеку `specs/player/trial-reference-views.md` (Contract «Ядро: настройка вида», S130) и образец `src/DanceLab.Core/Scene/SceneStore.cs`.
- 20:03 — Образцы изучены (`SceneStore`, `ProfileStore` и его тесты). Написан `src/DanceLab.Core/Profiles/AppearanceStore.cs` (новый файл, больше ничего в коде не тронуто) и `tests/DanceLab.Core.Tests/AppearanceStoreTests.cs` (9 тестов). Нормализация вне диапазона — в конструкторе `AppearanceSettings`, поэтому работает и при загрузке файла, и при прямом создании. Запускаю сборку решения и тесты.
- 20:05 — Сборка решения: 0 предупреждений, 0 ошибок. Тесты решения все пройдены (Core 288, View 87, Capture 45, Voice 6 + 1 пропущен). Отдельный прогон по фильтру AppearanceStore: 9 из 9 пройдено.

## Итог

Добавлено (только новые файлы, остальной код не тронут, git не трогался):

- `src/DanceLab.Core/Profiles/AppearanceStore.cs`
  - `public sealed class AppearanceSettings`: `public int ViewCount { get; }` (умолчание 1), `public string SecondCamera { get; }` (умолчание «c03»); конструкторы `AppearanceSettings()` (умолчания) и `AppearanceSettings(int viewCount, string? secondCamera)` — значения вне диапазона (viewCount не 1..2, secondCamera не «c01»..«c09», null) заменяются умолчаниями.
  - `public static class AppearanceStore`: `public const int FormatVersion = 1`; `public static string DefaultPath { get; }` (корень/data/settings/appearance.json, корень — ближайший предок каталога сборки с DanceLab.sln); `public static AppearanceSettings Load(string path)` — нет файла или любая неудача чтения (повреждённый JSON, другая formatVersion, неверный тип поля) дают умолчания; `public static void Save(string path, AppearanceSettings settings)` — JSON `formatVersion`/`viewCount`/`secondCamera` (camelCase, с отступами), каталог создаётся, запись во временный файл `path + ".tmp"` с заменой (File.Replace/File.Move), как у SceneStore. Неизвестные поля игнорируются.
- `tests/DanceLab.Core.Tests/AppearanceStoreTests.cs`: 9 новых тестов — круг Save → Load (два набора значений), проверка полей схемы и отсутствия временного файла, нет файла даёт умолчания (1 и «c03»), испорченный файл даёт умолчания, formatVersion 2 даёт умолчания, viewCount 3 даёт 1, secondCamera «c77» даёт «c03», неизвестное поле игнорируется, конструктор нормализует вне диапазона. Тесты сами создают и удаляют временную папку, как тесты ProfileStore.

Числа проверок:

- `dotnet build C:/work/dancelab-wt/t109za/DanceLab.sln -p:NuitrackNet=...`: предупреждений 0, ошибок 0.
- `dotnet test C:/work/dancelab-wt/t109za/DanceLab.sln -p:NuitrackNet=...`: не пройдено 0; по проектам — DanceLab.Core.Tests 288 пройдено (из них 9 новых по AppearanceStore), DanceLab.View.Tests 87 пройдено, DanceLab.Capture.Tests 45 пройдено, DanceLab.Voice.Tests 6 пройдено, 1 пропущен (фикстурный, был пропущен и раньше).
- Отдельный прогон фильтра `FullyQualifiedName~AppearanceStore`: 9 пройдено, 0 не пройдено.

Расхождений со спекой нет: сигнатуры соответствуют Contract «Ядро: настройка вида» (`specs/player/trial-reference-views.md`), S130 учтён (ViewCount 1 или 2).
