# T111f8g CaptureMath dead code

## Ход работы

- 14:23 — старт; чтение CaptureMath.cs и CaptureRegressTests.cs, подсчёт метрик до удаления.
- 14:25 — поиск вызовов всех 10 удаляемых членов по tools/src/tests копии (без bin, obj, .pm):
  вне CaptureRegressTests.cs живых вызовов нет; совпадения в CursorMetrics.cs и FrameScan.cs —
  их собственные одноимённые члены; вложенный CaptureMath.CursorMetrics не упоминается нигде (0).
- 14:26 — CaptureMath.cs: удалены 4 константы, 5 методов, вложенный CursorMetrics; убран using
  System.Linq; в шапку добавлена строка про T111f8g. Текст оставленных членов не менялся.
- 14:26 — CaptureRegressTests.cs: удалены факты Jump30Deg_CountsAsMovementNotCalm,
  Percentile_InterpolatesLinearly и их хелпер MakeSamples (использовался только ими).
  CRLF в обоих файлах сохранён (проверка file). Метрики: CaptureMath.cs 182→76 строк,
  133→55 кодовых строк (без комментариев/пустых); фактов 9→7.
- 14:27 — сборка решения: 0 ошибок, 0 предупреждений.
- 14:28 — тесты решения одним вызовом: 0 не пройдено, 1168 пройдено, 3 пропущено.

## Итог

### Удалённые члены CaptureMath (файл tools/player_trial/Regression/CaptureMath.cs)

| Удалённый член | Вызовов вне теста до удаления | Строки до удаления (в исходном файле) |
|---|---|---|
| const CalmSpeedDegPerSec | 0 (совпадения в CursorMetrics.cs:84,125 — собственная константа класса CursorMetrics) | 33–34 |
| const MoveSpeedDegPerSec | 0 (CursorMetrics.cs:87,130 — свой член) | 36–37 |
| const MeanWindowHalfSec | 0 (CursorMetrics.cs:90,376–380 — свой член) | 39–40 |
| const StepOverPx | 0 (упоминаний нет нигде, кроме определения) | 42–43 |
| метод CenteredMeanAzimuthDeg | 0 (CursorMetrics.cs:376–377,388 — свой метод) | 88–107 |
| метод MeanSpeedsDegPerSec | 0 вне теста (тест:57; CursorMetrics.cs:121,370 — свой метод) | 109–126 |
| метод Percentile | 0 вне теста (тест:78–82; FrameScan.cs:164–216 и CursorMetrics.cs — свои методы) | 128–142 |
| метод SampleNear (private) | 0 (не вызывался даже внутри самого файла) | 144–161 |
| метод WrapDegrees | 0 вне файла (внутренний вызов только из удалявшегося CenteredMeanAzimuthDeg:102; CursorMetrics.cs:218,273,400,432 — свой метод) | 163–168 |
| вложенный класс CursorMetrics | 0 (`CaptureMath.CursorMetrics` не упоминается нигде в tools/src/tests) | 170–180 |

### Удалённые факты tests/DanceLab.View.Tests/CaptureRegressTests.cs

| Удалённый тест | Что проверял |
|---|---|
| Jump30Deg_CountsAsMovementNotCalm | скорость центрированного среднего (CaptureMath.MeanSpeedsDegPerSec) вокруг скачка 30 градусов: кадр после скачка — движение (> MoveSpeedDegPerSec), вдали — спокойный (< CalmSpeedDegPerSec), переходные кадры — NaN или не движение |
| Percentile_InterpolatesLinearly | линейная интерполяция CaptureMath.Percentile: границы 0.0/1.0, p90=90.1, p99=99.01, пустой список = 0 |
| (хелпер MakeSamples) | не факт, а приватный хелпер построения List<CaptureCursorSample>; использовался только удалённым Jump30Deg_CountsAsMovementNotCalm — оставлять его значило бы оставить мёртвый код в тесте |

### Оставшиеся члены CaptureMath и кто их зовёт

| Член | Кто зовёт (файл:строка) |
|---|---|
| struct CaptureCursorSample (текст без изменений) | заполняют: tools/player_trial/MainWindow.cs:1970 (поле captureCursorBuffer), tools/player_trial/MainWindow.Solver.cs:228,248; читает: tools/player_trial/Regression/CaptureRegression.cs:250,256 (число кадров для строки протокола «кадров протокола»); определение — CaptureMath.cs:11 |
| enum Expectations (текст без изменений) | tools/player_trial/Regression/CaptureRegression.cs:263,266,267,271,298; тест CaptureRegressTests.cs:58,66,74,85,88 |
| ExpectationsOf (текст без изменений) | CaptureRegression.cs:263; тест CaptureRegressTests.cs:59,67,75,78,86,89 |
| CountEvents (текст без изменений) | CaptureRegression.cs:274,276,277,279,280,282,283,285; тест CaptureRegressTests.cs:22–25,34–35 |

Факт CaptureRegress_RequiresReplayKey оставлен: он проверяет Options.Parse (--regress capture без
--replay), не удалявшиеся члены. Факты на ExpectationsOf — все три исхода (Movements, Pointing,
None, включая путь без маркера kinect_free и пустую строку) и регистр букв (IsCaseInsensitive) —
на месте; факты на CountEvents — границы включительно (26,3 и 47,0 в окне, 26,2/26,25 вне) и
пустой список — на месте; новых проверок не добавлялось — требуемые уже были.

### Метрики

- CaptureMath.cs: 182 строки всего → 76; кодовых строк без комментариев и пустых: 133 → 55.
- CaptureRegressTests.cs: фактов [Fact] 9 → 7.
- Шапка CaptureMath.cs: убран using System.Linq (нужен был только Percentile); using System оставлен
  (StringComparison в ExpectationsOf), using System.Collections.Generic оставлен (IReadOnlyList в
  CountEvents); в шапку добавлена строка: пиксельный подсчёт курсора удалён (T111f8g), честные
  метрики в tools/player_trial/CursorMetrics.cs. Обещаний удалённых расчётов в шапке не осталось.
- CRLF в обоих файлах сохранён (проверка утилитой file), sed -i не использовался.

### Сборка и тесты (только в копии C:\work\dancelab-wt\size5)

- dotnet build DanceLab.sln -p:NuitrackNet=... : сборка успешна, предупреждений 0, ошибок 0.
- dotnet test DanceLab.sln -p:NuitrackNet=... одним вызовом:
  DanceLab.View.Tests — 0 не пройдено, 594 пройдено, 0 пропущено (594);
  DanceLab.Core.Tests — 0 не пройдено, 508 пройдено, 2 пропущено (510);
  DanceLab.Capture.Tests — 0 не пройдено, 57 пройдено (57);
  DanceLab.Voice.Tests — 0 не пройдено, 9 пройдено, 1 пропущено (10).
  Итого: 0 не пройдено, 1168 пройдено, 3 пропущено.
  GhostCanvasRootTests.Anchor_FirstUserFrame_ThenRootFollowsMovement прошёл с первого раза,
  повтор не требовался. (Первый запуск тестов тоже завершился без сбоев процесса, но его вывод
  не сохранился из-за фильтра в моей команде — числа выше из повторного полного прогона.)

### Что не удалено и почему

Не удалено ничего из списка брифа — все 10 членов удалены. Живых вызовов перед удалением не
обнаружено, поэтому удалять ничего сверх списка тоже не пришлось. Регрессии с окном не
запускались (по брифу).
