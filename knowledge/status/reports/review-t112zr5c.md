# Ревью t112zr5c (коммит 303b3fb0)

готово

Вердикт: блокирующего нет. Вызовов инструментов: 7 (6 на чтение и проверки, 1 на этот отчёт, плюс создание файла в начале). Токены: счётчика у ревьюера нет, не подтверждено. Сборку, тесты и player не запускал.

Блокирует:
1. Пусто.

Стоит поправить:
1. В проверяемом коммите 303b3fb0 отчёт задачи заглушка. Доказательство: git show 303b3fb0, файл knowledge/status/reports/T112z-r5-c.md, 6 добавленных строк, среди них «В работе: разведка по файлам каркаса, правки впереди, прогон после коммита.» и «FINAL_REPORT_PLACEHOLDER». Полный отчёт (15 строк) пришёл вторым коммитом 81730200 «docs(status): T112z-r5-c: отчёт задачи дополнен итогом тестов» (git log: 81730200 над 303b3fb0); он появился в копии уже во время ревью. Сливать нужно оба коммита вместе, иначе в main попадёт заглушка. Расхождение в документах ПМ: в брифе задачи написано «Один коммит», на ветке их два.
2. За рамками перечисленных в брифе строк остался ещё один устаревший комментарий того же рода. tools/player/Regression/E2eGame.cs:5: «скорость голосом, показ, итоги и возврат к трекам. Ввод только жестами и голосом»: в шапке части «игра» скорость по-прежнему названа шагом голосом внутри игры, хотя с T112z-r5-b она задаётся на карточке записи (в E2eGamePause.cs:5-6 это уже поправлено).

Заметки:
1. tests/DanceLab.View.Tests/E2eGameTrackLimitTests.cs:7 «namespace DanceLab.Player.Tests»: в проекте 678 файлов с «namespace DanceLab.View.Tests», 2 с «DanceLab.Player» и только этот с «DanceLab.Player.Tests» (grep -rh -m1 "^namespace" | sort | uniq -c). На сборку не влияет: tools/player/InternalsVisibleTo.cs:3 открывает внутренности сборке DanceLab.View.Tests.
2. tests/DanceLab.View.Tests/E2eGameTrackLimitTests.cs:1 «// Tests/E2eGameTrackLimitTests.cs: стеночный предел отрезка трека каркаса e2e...»: шапка с путём «Tests/» есть только в этом файле (grep -rl "^// Tests/" даёт 1), остальные тесты начинаются с номера задачи или описания (пример: DuelZoneViewsTests.cs, «// T111f8sl34: безоконные проверки...»).
3. Отчёт задачи, строка 15: исполнитель израсходовал 16 вызовов вместо 14 и указал это сам.

Ответы на вопросы 1-5:
1. Подтверждено. Помощник один: tools/player/Regression/E2eGame.cs:245 «internal static double TrackLimitSec(double durationSec, double speedFactor)», :247 «return durationSec / Math.Max(speedFactor, 0.2) + 2.0;». Применён ровно в двух местах: E2eGamePreview.cs:128 и :229 «var limit = TrackLimitSec(duration, window.speedFactor);» (grep TrackLimitSec по tools и tests: определение, 2 вызова, 3 вызова в тесте). Поле то же, что в пассивной проверке: E2eGamePause.cs:83 «var cardSpeed = Math.Abs(window.speedFactor - 0.5) <= 0.01;» (её комментарий :78-82, отсюда в брифе «около :81»). Прежний код в обоих местах «duration + 2.0» (удалённые строки диффа). Другие пределы не менялись: в E2eGame.cs один кусок «@@ -240,6 +240,13 @@», строки :169 «hold + 2.0», :175 «7.0», :188 «hold + 2.0» на месте. Файлов E2eGameDuo*.cs в stat коммита нет.
2. Подтверждено. Обе строки шага печатают ту же переменную limit: E2eGamePreview.cs:131 «"предел " + Sec(limit) + ": показ записи по спеке с множителем скорости + 2 с"», :232 «"предел " + Sec(limit) + ": доигрывание записи с множителем скорости + 2 с"». Остальные строки пределов от длительности трека не зависят и не правились (E2eGame.cs:112, :177, :191). Старый образец «duration + 2.0» остался только в E2eGameDuoPause.cs:73 и :75 (duo, по контракту не трогать).
3. Подтверждено. E2eGamePause.cs:5-6: «голосом, пассивная проверка скорости: 0,5 задаётся «медленнее» на карточке записи, здесь «быстрее» и «обычная скорость» её не меняют.»; :16-18: «рестарт и пассивная проверка скорости (0,5 задаётся на карточке записи);». Код соответствует: E2eGamePause.cs:83-98 проверяет скорость 0,5 и что «быстрее» и «обычная скорость» её не меняют.
4. Подтверждено. tests/DanceLab.View.Tests/E2eGameTrackLimitTests.cs:12 «Assert.Equal(10.0, E2eGame.TrackLimitSec(10.0, 0.5) - E2eGame.TrackLimitSec(10.0, 1.0), 10);» (0,5 даёт на длительность дольше), :18 «Assert.Equal(12.0, E2eGame.TrackLimitSec(10.0, 1.0), 10);» (длительность плюс 2), :24 «Assert.Equal(E2eGame.TrackLimitSec(10.0, 0.2), E2eGame.TrackLimitSec(10.0, 0.1), 10);» (0,1 зажимается до 0,2). Тест вызывает помощник каркаса, своей копии формулы нет. В отчёте назван: knowledge/status/reports/T112z-r5-c.md:7 (в HEAD 81730200; в самом 303b3fb0 отчёт заглушка, см. «Стоит поправить» 1).
5. Подтверждено. Stat коммита: 5 файлов (отчёт, тест, E2eGame.cs, E2eGamePause.cs, E2eGamePreview.cs), +50/-6, продуктового кода нет; commit-msg-1.txt и commit-msg-2.txt остались неотслеживаемыми, в коммит не попали. code_size из папки копии: «files: 1857; over 200 code lines: 0; 151-200: 247; total code lines: 154135». Длинных тире в отчёте 0 (grep -c U+2014), жирного выделения нет. Ссылки в комментарии помощника точны: tools/player/TrackClock.cs:195 «...TotalSeconds * Math.Abs(host.SpeedFactor) + 0.12», specs/player/play-states.md:272 «зажим 0,2 … 2,0»; TrackDurationSec скорость не учитывает (tools/player/Features/HistoryFeature.cs:145-146, время последнего кадра).

Не подтверждено:
- Прогон тестов (COPY TEST RESULT: OK, Passed 2751, Failed 0) и реальная работа каркаса в окне на скорости 0,5: сборку, тесты и player не запускал по запрету брифа.
- Точное число токенов.

Просмотрено: дифф 303b3fb0 (5 файлов), E2eGamePause.cs, E2eGame.cs, отчёт T112z-r5-c.md, брифы t112zr5c и review-t112zr5c, отдельные строки TrackClock.cs, MainWindow.Card.cs, HistoryFeature.cs, play-states.md, 7 вызовов
