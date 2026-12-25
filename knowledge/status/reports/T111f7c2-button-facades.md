# T111f7c2: пересылки кнопок в GameStyle снимаются, читатели зовут GameButtons

Дата: 2026-12-26

## Сделано

(в процессе)

- `tools/player/GameStyle.cs`: сняты пять пересылок (`MakeRoundButton`, `MakePrimaryButton`,
  `MakeSecondaryButton`, `MakeSegmentButton`, `SetSegmentSelected`, строки 87-115 до правки,
  с их док-комментариями); поправлены заголовок файла (строки 1-5) и док-комментарий класса
  (строки 13-14): GameStyle кнопок больше не строит, их строит GameButtons; остались палитра,
  кисть, панель и текст; ссылки T111f8d и T111f8sd5 сохранены.
- `tests/DanceLab.View.Tests/GameButtonsTests.cs`: тест `SetSegmentSelected_TogglesColors_GameStyleDelegates`
  (строки 101-123 до правки) переименован в `SetSegmentSelected_TogglesColors`, сняты последние
  пять строк с `viaFacade` и вызовами через `GameStyle.`; из док-комментария теста убрана фраза
  про одноимённые члены GameStyle, из док-комментария класса (строки 14-16) убрано
  «делегирование одноимённых членов GameStyle». Первые шесть тестов и числа не тронуты.
- `tools/player/PreGameChrome.Login.cs`: снята заметка из трёх строк `// T111f7c (находка 6 ...`
  (строки 197-199 до правки).
- Скрипт замен (`word_rename.cjs`, план `f7c2.json`): сухой прогон, последняя строка
  `DRY mode cs, files scanned 1495, files 6, replacements 26, report lines 6`; рабочий прогон,
  последняя строка `APPLIED mode cs, files scanned 1495, files 6, replacements 26, report lines 6`;
  в обоих выводах строк `MISSING` 0, строк `LIT` 0. Выводы: `.pm/f7c2_dry.txt`, `.pm/f7c2_apply.txt`.
- Поиск остатков: `git grep -n -E "GameStyle\.(Make(PrimaryButton|SecondaryButton|RoundButton|SegmentButton)|SetSegmentSelected)\b" -- src tools tests`
  пусто.
- Поиск определений: `git grep -n -E "(Button|void) Make(PrimaryButton|SecondaryButton|RoundButton|SegmentButton)\(|void SetSegmentSelected\(|Button MakeCommandButton\(" -- tools tests`
  ровно шесть строк:
  - `tools/player/GameButtons.cs:16: public static Button MakeRoundButton(string glyph, double size = 48.0)`
  - `tools/player/GameButtons.cs:63: public static Button MakePrimaryButton(string text, double width)`
  - `tools/player/GameButtons.cs:108: public static Button MakeSecondaryButton(string text, double width)`
  - `tools/player/GameButtons.cs:155: public static Button MakeSegmentButton(string text)`
  - `tools/player/GameButtons.cs:183: public static void SetSegmentSelected(Button button, bool selected)`
  - `tools/player/LoginBlockUpdater.cs:241: internal Button MakeCommandButton(string text, double width, bool primary, string target)`
- Полная проверка `bash /c/work/dancelab/.pm/copy_check.sh f7c2 f7c2`: build exit 0 (без ошибок
  и предупреждений), test exit 0, четыре строки `Passed!`:
  - `Passed!  - Failed:     0, Passed:  1085, Skipped:     2, Total:  1087` - DanceLab.Core.Tests
  - `Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93` - DanceLab.Capture.Tests
  - `Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23` - DanceLab.Voice.Tests
  - `Passed!  - Failed:     0, Passed:  2480, Skipped:     0, Total:  2480` - DanceLab.View.Tests

Все числа совпали с ожиданием брифа (Core 1085 при 2 пропусках, Capture 93, Voice 22 при 1
пропуске, View 2480, отказов 0); тест `SetSegmentSelected_TogglesColors` входит в 2480
(переименован, не снят).

## Неверно или неточно

Нет: все шаги брифа сошлись с ожиданиями (сухой и рабочий прогоны по 26 замен в 6 файлах,
остатков нет, определения по одному, тесты зелёные).

## Пропущено

Нет.


## Первый контур (ведущий, 00:24 мск)

- Сверка с планом: шесть файлов ровно по плану (26 замен: `BottomBand.cs` 8, `GameChrome.NoButton.cs` 1, `HeaderView.cs` 3, `LoginBlockUpdater.cs` 7, `LoginDuoPanelView.cs` 5, `TopBand.cs` 2), вне плана файлов 0, `MISSING` 0, `LIT` 0.
- Правки руками: из `GameStyle.cs` сняты пять пересылок с док-комментариями, заголовок файла и док-комментарий класса говорят, что кнопки строит `GameButtons`; в `GameButtonsTests.cs` тест переименован в `SetSegmentSelected_TogglesColors`, сняты пять утверждений про пересылку (проверки цветов на месте); из `PreGameChrome.Login.cs` снята заметка о снятой пересылке.
- Итог задачи T111f7c целиком: каждое из шести имён (`MakeRoundButton`, `MakePrimaryButton`, `MakeSecondaryButton`, `MakeSegmentButton`, `SetSegmentSelected` в `GameButtons.cs`, `MakeCommandButton` в `LoginBlockUpdater.cs`) определено ровно один раз; поиск остатков `GameStyle.` перед этими именами пуст.
- Проверки в копии: сборка 0 предупреждений; Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2480, отказов 0.
- Мелочь для критика: в `GameStyle.cs` перед закрывающей скобкой класса осталась пустая строка.
- Расход: один исполнитель, 22 вызова, около 0,22 миллиона токенов (вместе с частью 1: 42 вызова, около 0,64 миллиона).
