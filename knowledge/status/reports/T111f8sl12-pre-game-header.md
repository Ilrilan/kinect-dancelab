# T111f8sl12: tools/player_trial/PreGameChrome.Header.cs

Дата: 25.12.2026
Исполнитель: implementer (GLM-5.3-Flash)
Бриф: .pm/briefs/task-split-common.md, .pm/briefs/split/T111f8sl12.md

## Ход работы

1. Прочитаны оба брифа, исходный файл (319 строк, 218 строк кода), найдены места использования
   членов из других partial-файлов.

## Перечень сущностей

| Сущность | Обязанность | Члены (строки исходного файла) | Строк кода | Зависимости (вне сущности) | Файл и тип |
|---|---|---|---|---|---|
| Отступы и перенос плашек шапки | отступы плашек от краёв окна, перенос «‹ Назад» между левой частью шапки и правой группой, ширина промежуточных кнопок | UpdatePlateOffsets (212-253), MoveBackToRightGroup (257-267), MoveBackToLeft (271-282), MidWidthBetweenBackAndProfile (287-316) | ~75 | root, noButton, backButton, profileButton, headerGearButton, headerRightPanel, header | tools/player_trial/HeaderPlateOffsets.cs, internal static HeaderPlateOffsets |
| Плашка профиля в шапке | содержимое и подпись: duo-имена, приглашение, монограмма и имя | RebuildProfilePlate (86-126); точка вызова SetDuoHeader (129-134) | ~32 | duoHeaderOn, duoHeaderText, profileState.Current, profileButton, profilePlateText, ColorBrush | tools/player_trial/ProfilePlateContent.cs, internal static ProfilePlateContent |
| Голос в шапке | текст индикатора по статусу, ширина полосы уровня | SetVoice: switch и clamp (140-169) | ~20 | voiceText, voiceButton, voiceLevelFill, voiceAllowed | tools/player_trial/VoiceHeaderText.cs, internal static VoiceHeaderText |

Остаётся в исходном файле: поля noButton, backLayoutHooked, voiceAllowed (их пишут и читают
другие partial-файлы: PreGameChrome.Settings.cs:258, PreGameChrome.Navigation.cs:362-382),
UpdateVoiceButtonVisibility, NoButtonShown, UpdateHeaderTargetTags, свойства ProfilePlateText,
NoButton, VoiceButtonVisibility, HeaderPlates, SetDuoHeader, SetVoice и обёртки
RebuildProfilePlate, UpdatePlateOffsets: публичная и внутренняя поверхность PreGameChrome
не меняется, имена и сигнатуры прежние.

Решение: типы 1-3 выносятся (3 новых типа, лимит 4); UpdateHeaderTargetTags (6 строк кода)
остаётся в исходном файле: вынос дал бы тип ради трёх присваиваний Tag.

## Сделано

Типы перенесены словом в слово, менялись только обращения к приватным членам (параметры
метода Apply/Build, Func-кисть ColorBrush) и комментарии шапки новых файлов:

- HeaderPlateOffsets (internal static): Apply, MoveBackToRightGroup, MoveBackToLeft,
  MidWidthBetweenBackAndProfile.
- ProfilePlateContent (internal static): Build возвращает (Content, Text); обёртка
  RebuildProfilePlate на PreGameChrome ставит profileButton.Content и profilePlateText.
- VoiceHeaderText (internal static): For, LevelWidth; SetVoice остаётся на PreGameChrome.
- Публичная и внутренняя поверхность PreGameChrome не менялась; другие файлы не правились
  (git status: только PreGameChrome.Header.cs изменён, остальное новые файлы).

Таблица размеров (строки кода счётчиком locfile.cjs):

| Файл | До | После |
|---|---|---|
| tools/player_trial/PreGameChrome.Header.cs | 218 | 98 |
| tools/player_trial/HeaderPlateOffsets.cs | новый | 86 |
| tools/player_trial/ProfilePlateContent.cs | новый | 43 |
| tools/player_trial/VoiceHeaderText.cs | новый | 34 |
| tests/DanceLab.View.Tests/HeaderPlateOffsetsTests.cs | новый | 93 |
| tests/DanceLab.View.Tests/ProfilePlateContentTests.cs | новый | 74 |
| tests/DanceLab.View.Tests/VoiceHeaderTextTests.cs | новый | 45 |

Новые тесты (xunit, без окна, WPF-элементы в STA-потоке через StaRunner): HeaderPlateOffsetsTests
(4 факта), ProfilePlateContentTests (4 факта), VoiceHeaderTextTests (7 фактов), всего 15.

Числа тестов: DanceLab.View.Tests до 1700, после 1715 (рост ровно 15 = новые факты);
Core 1065, Voice 22, Capture 93: без изменений.

Имена новых типов проверены поиском до создания (grep по tools/src/tests, ls tests): не заняты.

Прогон copy_check.sh sl12-header T111f8sl12 (третий, финальный): build exit 0, ошибок 0,
test exit 0; строки Passed!:
- Passed! - Failed: 0, Passed: 1065 - DanceLab.Core.Tests.dll
- Passed! - Failed: 0, Passed: 22 - DanceLab.Voice.Tests.dll
- Passed! - Failed: 0, Passed: 93 - DanceLab.Capture.Tests.dll
- Passed! - Failed: 0, Passed: 1715 - DanceLab.View.Tests.dll

Прогон 1 упал: xUnit2013 (Assert.Equal для размера коллекции) в HeaderPlateOffsetsTests: 
исправлено на Assert.Single. Прогон 2 упал: мой тест NoCollapsed_BackStaysInHeaderLeft ждал
одну кнопку в шапке, а там «Нет» и вернувшийся «Назад»: исправлено на проверку присутствия
обеих. Прогон 3 зелёный.

## Неверно или неточно

- В обёртке UpdatePlateOffsets вызов UpdateVoiceButtonVisibility стоит до вызова Apply, в
  оригинале он стоял между установкой отступа «Нет» и расчётом геометрии (внутри того же
  прохода после того же guard). Итоговое состояние разметки то же (видимость и отступы
  независимы), порядок внутри прохода другой; охрана «окно не разметлено» сохранена дословно
  в обёртке.
- Тело RebuildProfilePlate переструктурировано неизбежно: три точки присваивания
  (profileButton.Content, profilePlateText) стали тремя точками возврата кортежа
  (Content, Text) из ProfilePlateContent.Build; присваивания остались в обёртке.

## Пропущено

- Нет: перечень сущностей полный, третий тип (UpdateHeaderTargetTags) остался в исходном
  файле осознанно, не как пропуск. Временные файлы диагностических прогонов лежат в
  .pm/ копии (new_tests.out, test_utf8.out).


