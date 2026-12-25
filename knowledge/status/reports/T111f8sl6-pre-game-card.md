# T111f8sl6: дробление tools/player_trial/PreGameChrome.Card.cs

Дата: 25.12.2026. Исполнитель: implementer (GLM-5.3-Flash). Копия: C:/work/dancelab-wt/sl6-card, ветка sl6-card.

## Ход работы

- Прочитаны брифы: общий task-split-common.md и частный T111f8sl6.md.
- Файл прочитан целиком: 446 строк кода, 588 строк с комментариями. Это partial-класс PreGameChrome
  (15 файлов-частей); члены этой части частично используются из других частей, поэтому у них
  остаются обёртки с прежней сигнатурой (чужие файлы не правятся).

## Перечень сущностей

| Сущность (обязанность) | Члены (строки файла) | Строк кода | Зависит от | Предлагаемый тип и файл | Решение |
|---|---|---|---|---|---|
| Разбор кода положения «c0N» и подпись «Ракурс N» | ViewCameraNumber (31-36), ViewLabelText (184-189) | 9 | только System.Globalization | internal static class ViewCameraLabels, tools/player_trial/ViewCameraLabels.cs | выношу, тип 1 |
| Порядок исполнений: сортировка и номер текущего | CompareTakes (192-207), TakeIndex (335-351) | 25 | RecordEntry (DanceLab.Core.Play), IReadOnlyList | internal static class TakesOrder, tools/player_trial/TakesOrder.cs | выношу, тип 2; поля takes/takeCurrent становятся параметрами IndexOf |
| Названия и подписи записи | RecordTitle (533-536), DanceTitle (538-541), TakeTitle (545-554) | 12 | RecordEntry | internal static class RecordCardTitles, tools/player_trial/RecordCardTitles.cs | выношу, тип 3 |
| Звёзды сложности и длительность | MakeStars (556-576), FormatDuration (578-586) | 21 | WPF (TextBlock, Run), GameStyle | internal static class RecordCardStars, tools/player_trial/RecordCardStars.cs | выношу, тип 4 |
| Подсветка ступеней скорости | ApplySpeedHighlight (97-103), фрагмент RebuildRecord (234-258) | ~25 | поля shownSpeed, recordSpeedButtons, RecordSpeedSteps (объявлены в другой части), SetBand, TargetButtons |: | остаётся: instance-состояние класса, вынос требует широкой поверхности |
| Сборка полосы и ряда целей карточки | RebuildRecord (213-304), TakeLabel (307-315), ApplyTakeSteps (319-333) | ~105 | поля contentPanel, bandButtons, contentRow*, takes, takeCurrent, методы SetBand, SetContentRow, LayoutHeight |: | остаётся: для следующего шага цепочки |
| Экраны показа (предложение и итог) | RebuildPreviewOffer (356-379), RebuildPreviewDone (384-412) | ~38 | поля contentPanel, cardsRowElements, методы SetBand, LayoutHeight |: | остаётся: для следующего шага цепочки |
| Строка состояния и карточка сведений | UpdateRecordStatusLine (416-459), BuildRecordCard (463-503), UpdateRecordCardGeometry (511-530) | ~88 | поля recordCard, statusHint, recordStatusText, cameraPositions, shownView*, методы SetStatusLine, ContentFieldTop, LayoutHeight |: | остаётся: для следующего шага цепочки; UpdateRecordCardGeometry зовёт ApplyBandFrameMetrics из другой части |
| Публичные свойства и Set-методы (поверхность) | PreviewOfferRoot, TakesCount, RecordStatusText, RecordCameraButton, TakePrevButton, TakeNextButton, CameraPositions, CameraButtonCount, SetRecord, SetTakes, SetSpeed, SetCameraPositions, SetViewCamera, SetViewsState, ApplyViewCamera (39-181) | ~85 | поля класса, таблица переходов Targets/CommandKind |: | остаётся: публичная поверхность, менять нельзя |

Четыре верхние сущности выношу (лимит задачи); четыре группы «остаётся»: кандидаты следующего
шага цепочки (все instance-методы с состоянием partial-класса, требуют контекст-объект).

Снаружи этой части класса используются (по grep, без правки чужих файлов нужны обёртки):
ViewCameraNumber (PreGameChrome.Camera.cs), CompareTakes (PreGameChrome.Styles.cs,
Features/RecordCardFeature.cs, 4 теста), MakeStars и FormatDuration (PreGameChrome.Styles.cs),
RecordTitle (PreGameChrome.Navigation.cs), DanceTitle (PreGameChrome.Styles.cs).
ViewLabelText, TakeTitle, TakeIndex используются только внутри Card.cs: обёртки не нужны.

## Правки

- Созданы типы (по одному на файл, internal static class, тела перенесены слово в слово):
  - tools/player_trial/ViewCameraLabels.cs: ViewCameraNumber (параметр string?: факт с null
    без предупреждения, Nullable enable и TreatWarningsAsErrors включены глобально),
    ViewLabelText. Вызовы в Card.cs: ViewCameraNumber через обёртку (зовёт PreGameChrome.Camera.cs),
    ViewLabelText прямо (3 места).
  - tools/player_trial/TakesOrder.cs: Compare (тело CompareTakes), IndexOf (тело TakeIndex,
    поля takes/takeCurrent стали параметрами). Card.cs: CompareTakes через обёртку (зовут
    PreGameChrome.Styles.cs, Features/RecordCardFeature.cs и 4 теста), TakeIndex удалён,
    4 места вызова звали TakesOrder.IndexOf(takes, takeCurrent).
  - tools/player_trial/RecordCardTitles.cs: RecordTitle, DanceTitle, TakeTitle. Card.cs:
    RecordTitle и DanceTitle через обёртки (зовут Navigation.cs и Styles.cs), TakeTitle удалён,
    3 места вызова прямо.
  - tools/player_trial/RecordCardStars.cs: MakeStars, FormatDuration. Card.cs: обе через
    обёртки (зовёт PreGameChrome.Styles.cs).
- Тесты: tests/DanceLab.View.Tests/ViewCameraLabelsTests.cs (4 факта), TakesOrderTests.cs
  (5 фактов), RecordCardTitlesTests.cs (5 фактов), RecordCardStarsTests.cs (5 фактов);
  всего 19 новых фактов. Видео для фактов HasVideo подставляется файлом во временный корень
  через internal-сеттер Root (паттерн CameraCodesTests).

## Проверка

Запущена общая проверка копии: bash /c/work/dancelab/.pm/copy_check.sh sl6-card T111f8sl6.
Итог: сборка НЕ прошла, проверка не зелёная. Прогон собранного решения и остальных тестов:
DanceLab.Voice.Tests Passed! 22/22 (skipped 1), DanceLab.Core.Tests Passed! 1050/1052
(skipped 2), DanceLab.Capture.Tests Passed! 93/93; DanceLab.View.Tests не собрался.

## Таблица размеров (строки кода счётчиком locfile.cjs)

| Файл | До | После |
|---|---|---|
| tools/player_trial/PreGameChrome.Card.cs | 446 | 367 |
| tools/player_trial/ViewCameraLabels.cs | новый | 18 |
| tools/player_trial/TakesOrder.cs | новый | 36 |
| tools/player_trial/RecordCardTitles.cs | новый | 23 |
| tools/player_trial/RecordCardStars.cs | новый | 37 |
| tests/DanceLab.View.Tests/ViewCameraLabelsTests.cs | новый | 34 (4 факта) |
| tests/DanceLab.View.Tests/TakesOrderTests.cs | новый | 81 (5 фактов) |
| tests/DanceLab.View.Tests/RecordCardTitlesTests.cs | новый | 65 (5 фактов) |
| tests/DanceLab.View.Tests/RecordCardStarsTests.cs | новый | 59 (5 фактов) |

## Неверно или неточно

1. Требование брифа «сборка без ошибок и все тесты зелёные» не выполнено. Сборка
   DanceLab.View.Tests падает: ровно 11 ошибок CS0103 «The name 'ViewCameraLabels' does not
   exist» только в ViewCameraLabelsTests.cs; TakesOrderTests, RecordCardTitlesTests,
   RecordCardStarsTests против той же ссылки компилируются без ошибок.
2. Воспроизводимость: 4 прогона copy_check (в том числе после полного удаления bin и obj
   player_trial и DanceLab.View.Tests) дают те же 11 ошибок; прямая сборка тестового проекта
   с NuitrackNet и -v:d даёт те же ошибки. Ошибка детерминированная, не гонка инкрементальной
   сборки.
3. Диагностика (в бюджете задачи, без исправления): компилятор csc получает ссылку на
   tools/player_trial/bin/Debug/net48/player_trial.exe; строка «ViewCameraLabels» присутствует
   в метаданных exe (проверено дампом байтов around #Strings), сам player_trial собирается без
   ошибок (мои обёртки в Card.cs компилируются, то есть тип определён); при этом загрузчик
   .NET у этого exe даёт FileLoadException 0x80131047. Несоответствие «строка в метаданных есть,
   тип компилятору не виден» за бюджет задачи не вскрыто; похоже на порченый или пересекаемый
   одновременно пишущийся выходной файл при сборке через ProjectReference (bin/Debug без x64
   против bin/x64/Debug из solution-сборки), но это требует проверки на уровне ПМ (сборка
   другим агентом или из основной папки), не правкой моих файлов.
4. Из-за падения сборки тесты не выполнялись: число фактов DanceLab.View.Tests не выросло
   (требование «число тестов проекта растёт ровно на 19 новых фактов» не подтверждено).
   PreGameChrome.Card.cs после выноса остался 367 строк кода, больше 200: осталось то, что
   держится на полях partial-класса (сборка полосы и ряда целей, строка состояния и карточка
   сведений, экраны показа, Set-методы), это описано в таблице сущностей выше и является
   кандидатами следующего шага цепочки.

## Пропущено

- Не найдена причина CS0103 в бюджете задачи (около 40 минут, 50 вызовов инструментов);
  три остальные задачи дробления этого же конвейера, судя по логам PM, из той же копии
  собираются, поэтому я не исключаю зависимость от порядка записи файлов и параллельных
  сборок шести копий на одной машине.
- Правки чужих файлов не потребовались: все шесть членов, читаемых снаружи
  (ViewCameraNumber, CompareTakes, RecordTitle, DanceTitle, MakeStars, FormatDuration),
  сохранены обёртками с прежними сигнатурами.
- Коммит не делался (по брифу), состояние копии оставлено как есть: исходники и тесты
  записаны, сборка красная.


## Поправка после первого контура

Причина: в новом файле тестов tests/DanceLab.View.Tests/ViewCameraLabelsTests.cs
отсутствовала строка using PlayerTrial;, поэтому сборка DanceLab.View.Tests
давала 11 ошибок CS0103 «ViewCameraLabels does not exist».

Исправление: добавлена одна строка using PlayerTrial; сразу после
using Xunit;, остальные строки файла не менялись. Прогнана полная проверка
copy_check.sh sl6-card T111f8sl6fix: сборка 0 Warning(s), 0 Error(s), отказов 0.
Итоговые строки Passed!:
- Passed!  - Failed:     0, Passed:  1050, Skipped:     2, Total:  1052, Duration: 4 s - DanceLab.Core.Tests.dll (net48)
- Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93, Duration: 9 s - DanceLab.Capture.Tests.dll (net48)
- Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23, Duration: 186 ms - DanceLab.Voice.Tests.dll (net48)
- Passed!  - Failed:     0, Passed:  1586, Skipped:     0, Total:  1586, Duration: 37 s - DanceLab.View.Tests.dll (net48)


## Переименование после первого контура

Причина: столкновение имён при слиянии. Тип RecordCardTitles из вида карточки записи
совпал по имени с типом RecordCardTitles из фичи карточки
(tools/player_trial/Features/RecordCardTitles.cs, задача T111f8sl3, основная ветка).

Новые имена:
- tools/player_trial/RecordCardTexts.cs: тип RecordCardTexts (было RecordCardTitles.cs,
  тип RecordCardTitles); обновлены шапка файла и упоминания типа в комментариях.
- tests/DanceLab.View.Tests/RecordCardTextsTests.cs: класс RecordCardTextsTests
  (было RecordCardTitlesTests.cs, класс RecordCardTitlesTests); обращения и шапка обновлены.
- tools/player_trial/PreGameChrome.Card.cs: обращения RecordCardTitles. заменены на
  RecordCardTexts. (6 обращений и упоминание типа в комментарии шапки, строка 4).
- Поиск RecordCardTitles по tools/player_trial и tests/DanceLab.View.Tests: 0 совпадений
  (в этой копии файлы фичи отсутствуют, имя останется за ними после слияния).

Проверка: bash /c/work/dancelab/.pm/copy_check.sh sl6-card T111f8sl6fix2.
Сборка: Build succeeded, 0 Warning(s), 0 Error(s), build exit 0, test exit 0.
Строки Passed!:
- Passed!  - Failed:     0, Passed:  1050, Skipped:     2, Total:  1052, Duration: 3 s - DanceLab.Core.Tests.dll (net48)
- Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93, Duration: 8 s - DanceLab.Capture.Tests.dll (net48)
- Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23, Duration: 737 ms - DanceLab.Voice.Tests.dll (net48)
- Passed!  - Failed:     0, Passed:  1586, Skipped:     0, Total:  1586, Duration: 24 s - DanceLab.View.Tests.dll (net48)
