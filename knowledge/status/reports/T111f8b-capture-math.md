# T111f8b. MainWindow.cs: чистые функции проверок съёмки курсора — в Regression/

## Ход работы

- 12:29 — начал. Снимок исходного текста типов в `.pm/snapshot/`, изучил типы (MainWindow.cs 1981–2153), потребителей, спеку (строка 311, принцип 10, SA6).
- 12:33 — диагностика окружения: `grep` в этой среде — ugrep, по `\r` врёт; `sed` снимает CR на входе. Правки делаю Node-скриптом (бинарно-точный, latin1 round-trip), концы строк меряю `tr|wc`.
- 12:43 — правки применены: новый `Regression/CaptureMath.cs` (182 строки, собран из снимка вычетом отступа + переименование класса), MainWindow.cs минус строки 1981–2154, замены в драйвере и тестах. Сверка тело слово-в-слово: 173 строки, 0 расхождений вне допустимых (отступ, имя класса в объявлении).
- 12:46 — метрики строк посчитаны, отчёт обновлён. Дальше: сборка решения, тесты решения.

Файлы:
- `tools/player_trial/Regression/CaptureMath.cs` — новый: `internal readonly struct CaptureCursorSample` + `internal static class CaptureMath` (бывший `CaptureRegression`: 4 константы, `Expectations`, `ExpectationsOf`, `CountEvents`, `CenteredMeanAzimuthDeg`, `MeanSpeedsDegPerSec`, `Percentile`, `SampleNear`, `WrapDegrees`, вложенный `CursorMetrics`) — тело слово в слово; usings: System, System.Collections.Generic, System.Linq.
- `tools/player_trial/MainWindow.cs` — удалены оба типа с их summary-комментариями (174 физические строки, 1981–2154); поля `capture*` не тронуты, `captureCursorBuffer` остался без квалификации типа.
- `tools/player_trial/Regression/CaptureRegression.cs` — 13 замен `CaptureRegression.` → `CaptureMath.` (строки 263–298); строка 1 (имя файла в шапке) и `RunCaptureRegression`/`CaptureRegression()` не менялись. Обращения к вложенному `CursorMetrics` через `CaptureRegression.` не найдены (там `new CursorMetrics(frames)` — это верхнеуровневый класс из `CursorMetrics.cs`, условие брифа не сработало).
- `tests/DanceLab.View.Tests/CaptureRegressTests.cs` — 29 замен `MainWindow.CaptureRegression.` → `CaptureMath.` + 3 замены `MainWindow.CaptureCursorSample` → `CaptureCursorSample` (итого 32).
- `MainWindow.Solver.cs` (228, 248) и `MainWindow.Startup.cs` (685) — простые имена, правок не нужно (проверено поиском).

Числа:
- Сверка тело слово-в-слово: сравнено 173 строки, расхождений вне допустимых (ведущий отступ, имя статического класса в строке объявления) — 0.
- MainWindow.cs: было 2157 строк (1342 кода без комментариев и пустых, 511 комментариев, 304 пустых), стало 1983 (1215 кода, 487 комментариев, 281 пустых); убыло 174 строки (127 кода). 1342 код-строки до — совпало с числом из спеки (строка 308 trial-architecture.md).
- CaptureMath.cs: 182 строки (133 кода, 26 комментариев, 23 пустых); из них на перенесённые типы: 127 кода + 24 комментария + 22 пустых = 173.
- Остаточные `CaptureRegression` в tools/ и tests/ — 3, все разрешённые: вызов `RunCaptureRegression()` (Startup.cs:685), объявление метода (CaptureRegression.cs:68), имя файла в шапке комментария (CaptureRegression.cs:1). `MainWindow.CaptureRegression`, `MainWindow.CaptureCursorSample`, `CaptureRegression.` за именем типа — 0.
- Концы строк CRLF сохранены во всех четырёх файлах: MainWindow.cs 1983 CR/1983 LF, CaptureMath.cs 182/182, CaptureRegression.cs 340/340, CaptureRegressTests.cs 139/139.

## Итог

- 12:52 — готово. Сборка решения: 0 ошибок, 0 предупреждений (перед этим одна неудачная сборка из-за моего же забытого диагностического crib_test.cs в Regression/ — удалён, в дифф не входит). Тесты решения одним вызовом, выход 0: View.Tests 589/589, Core.Tests 508 (+2 skip), Capture.Tests 57, Voice.Tests 9 (+1 skip) — не пройдено 0. Flaky GhostCanvasRootTests не упал, повтор не понадобился. Регрессии с окном не запускались.
