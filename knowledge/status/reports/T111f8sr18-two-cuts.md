# T111f8sr18: два дочерних разреза (сценарий показа и тесты решателя проверки)

Дата: 25.12.2026
Копия: C:\work\dancelab-wt\sr18-two-cuts

## Сделано

Разрез 1: tools/player_trial/Regression/UiPreviewOfferRegression.cs (209 строк кода, 35 проверок). Шаги с комментария «поза остановки останавливает показ» до конца блока try (включая «К трекам» с «Показа закончен») переехали в новый класс UiPreviewStopRegression (файл tools/player_trial/Regression/UiPreviewStopRegression.cs, 63 строки кода, 8 проверок). На их месте в остатке стоят создание класса и await previewStop.Run(previewHistoryPath) внутри того же try. Путь файла истории передан параметром Run(string previewHistoryPath); уехавшие строки его не переписывают, только читают. Поля нового класса: window, checks, ui (inv в уехавших строках не используется). Фикстура и finally с восстановлением профиля остались в исходном классе. Остаток: 174 строки кода, 27 проверок.

Разрез 2: tests/DanceLab.View.Tests/SceneCheckRunnerTests.cs (239 строк кода). Класс StepReadingFlow и факты Step_Failed_WithoutSceneScreen_ReturnsFailed, StepSceneCheck_DoneDeadline_EmitsElapsedBeforeReset переехали слово в слово в новый файл tests/DanceLab.View.Tests/SceneCheckRunnerAutoExitTests.cs (класс SceneCheckRunnerAutoExitTests, StepReadingFlow объявлен вложенным закрытым классом; 58 строк кода). Первый факт собирает заглушки в самом факте (host, view, state, flow, runner по образцу второго факта). Остаток: 196 строк кода.

Правки видимости: нет (ни один член окна или водителя не потребовалось делать internal).

Проверки переноса: names_ms (пара 1): only before 0, only after 0; names_ms (пара 2): only before 0, only after 0. moved_check (пара 1): missing 0, surplus 40 (каркас нового файла: usings, namespace, скобки, поля, конструктор, подпись Run, комментарии шапки). moved_check (пара 2): missing 1 (строка var (runner, state, _, host, _) = MakeRunner(); заменена по частному брифу пятью строками заглушек), surplus 24 (usings, namespace, скобки, строки заглушек, комментарии шапки). Счётчик проверок: до 35, после 27 + 8 = 35. Размеры: 174 / 63 / 196 / 58 строк кода, все не больше 200. Конец строк новых файлов: CRLF (eol_crlf.cjs).

Полный прогон (bash /c/work/dancelab/.pm/copy_check.sh sr18-two-cuts sr18): сборка решения без ошибок, build exit 0, ошибок 0; четыре строки Passed!:
- DanceLab.Core.Tests: Passed: 1087, Skipped: 2
- DanceLab.Capture.Tests: Passed: 93, Skipped: 0
- DanceLab.Voice.Tests: Passed: 22, Skipped: 1
- DanceLab.View.Tests: Passed: 2199, Skipped: 0
Отказов 0, новых фактов нет (View 2199, как ожидалось). Числа совпали с ожиданием частного брифа.

## Неверно или неточно

Нет. Пробная сборка одного проекта перед полным прогоном без свойства NuitrackNet падала на недостающей сборке nuitrack.net в копии (ссылка лежит вне гита, в data/third_party основной папки); с тем же свойством, что передаёт copy_check.sh, сборка чистая, 0 предупреждений и 0 ошибок. На результат задачи не повлияло.

## Пропущено

Нет.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка sr18): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2199 (новых фактов нет), отказов 0.
- Сравнение строк (split_norm.cjs): сценарий показа: каждая строка старого файла найдена (209; не найдено 0), лишние только каркас нового класса (28) и две строки вызова; тесты: не найдена 1 строка (вызов закрытого помощника `MakeRunner`, заменён по брифу пятью строками заглушек), лишние 16 (каркас и эти строки). Числа сошлись: проверок 35 = 27 + 8, фактов 10 = 8 + 2.
- Размеры после задачи: `UiPreviewOfferRegression.cs` 174, `UiPreviewStopRegression.cs` 63, `SceneCheckRunnerTests.cs` 196, `SceneCheckRunnerAutoExitTests.cs` 58 строки кода; все не больше 200.
- Прогон с окном (набор «вид окна») выполняется ведущим после слияния.
