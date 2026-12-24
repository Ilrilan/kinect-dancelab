# T111f8se: internal-видимость новых типов ядра и один файл InternalsVisibleTo

Статус: в работе.
Копия: C:/work/dancelab-wt/s27-visibility

## Лог
- Разведка: grep объявлений типов, git show 601576a:AdvisorPrompts.cs (AnswerCheck там public, строка 9),
  csproj без явных Compile Include, два старых файла атрибута найдены.
- Заменено: 27 объявлений public на internal (sed по строке объявления типа, члены не тронуты).
- AnswerCheck.cs оставлен публичным: в 601576a он был `public sealed class`.
- Удалены Scene/CoreTestsVisibility.cs и Reconstruction/InternalsVisibleTo.cs; создан корневой
  src/DanceLab.Core/CoreTestsVisibility.cs; grep подтверждает один файл атрибута в ядре.
- Прогон copy_check.sh s27-visibility se: build exit 0, test exit 0, все тесты зелёные.

## Сделано

| Тип | Файл | Было | Стало |
|---|---|---|---|
| BuildMatcher | src/DanceLab.Core/Play/BuildMatcher.cs | public sealed class | internal sealed class |
| EntranceSelector | src/DanceLab.Core/Play/EntranceSelector.cs | public sealed class | internal sealed class |
| FrameOps | src/DanceLab.Core/Play/FrameOps.cs | public static class | internal static class |
| NewcomerWatcher | src/DanceLab.Core/Play/NewcomerWatcher.cs | public sealed class | internal sealed class |
| PickerSlot | src/DanceLab.Core/Play/PickerSlot.cs | public sealed class | internal sealed class |
| SlotKeeper | src/DanceLab.Core/Play/SlotKeeper.cs | public sealed class | internal sealed class |
| SceneFileReader | src/DanceLab.Core/Scene/SceneFileReader.cs | public static class | internal static class |
| SceneFileWriter | src/DanceLab.Core/Scene/SceneFileWriter.cs | public static class | internal static class |
| SceneJson | src/DanceLab.Core/Scene/SceneJson.cs | public static class | internal static class |
| AnswerTextRules | src/DanceLab.Core/Profiles/AnswerTextRules.cs | public static class | internal static class |
| AnswerValidator | src/DanceLab.Core/Profiles/AnswerValidator.cs | public static class | internal static class |
| UserPromptBuilder | src/DanceLab.Core/Profiles/UserPromptBuilder.cs | public static class | internal static class |
| FallbackTextBuilder | src/DanceLab.Core/Profiles/FallbackTextBuilder.cs | public static class | internal static class |
| DanceNames | src/DanceLab.Core/Profiles/DanceNames.cs | public static class | internal static class |
| DanceCatalog | src/DanceLab.Core/Profiles/DanceCatalog.cs | public static class | internal static class |
| TrialHistoryStore | src/DanceLab.Core/Profiles/TrialHistoryStore.cs | public static class | internal static class |
| TrialHistoryLineParser | src/DanceLab.Core/Profiles/TrialHistoryLineParser.cs | public static class | internal static class |
| TrialStatistics | src/DanceLab.Core/Profiles/TrialStatistics.cs | public static class | internal static class |
| TrialSeqLookup | src/DanceLab.Core/Profiles/TrialSeqLookup.cs | public static class | internal static class |
| ProfileStoreReader | src/DanceLab.Core/Profiles/ProfileStoreReader.cs | public static class | internal static class |
| ProfileStoreWriter | src/DanceLab.Core/Profiles/ProfileStoreWriter.cs | public static class | internal static class |
| PointingHandTracker | src/DanceLab.Core/Gestures/PointingHandTracker.cs | public sealed class | internal sealed class |
| CalmRayTracker | src/DanceLab.Core/Gestures/CalmRayTracker.cs | public sealed class | internal sealed class |
| SideArmTracker | src/DanceLab.Core/Gestures/SideArmTracker.cs | public sealed class | internal sealed class |
| HeadAngleGestures | src/DanceLab.Core/Gestures/HeadAngleGestures.cs | public sealed class | internal sealed class |
| HeadPointGestures | src/DanceLab.Core/Gestures/HeadPointGestures.cs | public sealed class | internal sealed class |
| GestureCooldown | src/DanceLab.Core/Gestures/GestureCooldown.cs | public sealed class | internal sealed class |

Типы, оставшиеся публичными:
- AnswerCheck (src/DanceLab.Core/Profiles/AnswerCheck.cs, строка 5): в образце
  `git show 601576a:src/DanceLab.Core/Profiles/AdvisorPrompts.cs` строка 9 была
  `public sealed class AnswerCheck`, по брифу публичный остаётся как есть.
- PersonAt и PointingState не тронуты по прямому указанию брифа.

Файл атрибута: src/DanceLab.Core/CoreTestsVisibility.cs (создан), удалены
src/DanceLab.Core/Scene/CoreTestsVisibility.cs и src/DanceLab.Core/Reconstruction/InternalsVisibleTo.cs;
grep по src/DanceLab.Core на InternalsVisibleTo показывает только корневой файл.
Ни один тип не пришлось возвращать в public: сборка и все проекты тестов прошли без обращений
к внутренним типам извне ядра.

Строки Passed! проверки (copy_check.sh s27-visibility se, build exit 0, test exit 0):

- Passed!  - Failed:     0, Passed:   902, Skipped:     2, Total:   904, Duration: 3 s - DanceLab.Core.Tests.dll (net48)
- Passed!  - Failed:     0, Passed:    57, Skipped:     0, Total:    57, Duration: 8 s - DanceLab.Capture.Tests.dll (net48)
- Passed!  - Failed:     0, Passed:     9, Skipped:     1, Total:    10, Duration: 887 ms - DanceLab.Voice.Tests.dll (net48)
- Passed!  - Failed:     0, Passed:   901, Skipped:     0, Total:   901, Duration: 13 s - DanceLab.View.Tests.dll (net48)

Число тестов совпадает с брифом: Core 904, View 901, Capture 57, Voice 10; пропуски зависят
от наличия фикстуры.

## Неверно или неточно
Нет.

## Пропущено
Нет.
