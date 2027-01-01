# Первый контур T112z-r1-b (копия t112zr1b) и T112z-r4, r5 (копия t112zr4)

Статус: готово, 2026-01-01.

Вердикт: блокирующего нет. Вызовов инструментов: 10 из 10. Токены: счётчика нет, оценка около 280 тыс. входных (с повтором контекста на каждом вызове) и около 12 тыс. выходных. Два последних крупных вывода прочитать не удалось, их пункты перечислены в «Не подтверждено».

## Блокирует

1. Пусто.

## Стоит поправить

1. Отчёт T112z-r4.md, раздел 1, неточные строки: «тот же факт, что у соседних шагов :150 и :183». В коммите 960dede7 tools/player/Regression/E2eGamePreview.cs:150 это `}`, :183 это комментарий ReturnToCardAndAttempt. Тот же факт `window.stage == Stage.Play && window.countdownRemaining > 0` стоит на :175 и :208.
2. E2eGamePreview.cs:164, устаревшие ссылки в комментарии после сдвига строк этим же коммитом: `// (:102), пресс не прошёл` и `GesturePressGame (:110-111)`. Теперь RequireButton на :112, GesturePressGame на :120-121.
3. r5 не внесён, шаги остались. tools/player/Regression/E2eGamePause.cs:76-77 `walk.VoiceGame("медленнее", "play", "«медленнее» даёт 0.5", () => Math.Abs(window.speedFactor - 0.5) <= 0.01)`, дальше :82-83 «быстрее», :88-89 «обычная скорость». Сам отчёт (раздел 2) говорит, что спека на ступени Play строки для голосового Speed.Down не даёт. Шаги p1-сценария продолжат падать; нужно решение ведущего: снять, инвертировать в ожидание отказа или подавать скорость на карточке записи.

## Заметки

1. tests/DanceLab.Core.Tests/PlayerFlowTableSnapshotTests.cs:54-55 `var snapshotSum = 0; var actualSum = 0;` копятся (:58, :60) и идут только в сообщение Assert.True (:79), утверждения на сумму нет; равенство вытекает из :61 и :77. Не из этого диффа.
2. E2eGamePause.cs:88-89 «обычная скорость» ждёт `Math.Abs(window.speedFactor - 1.0) <= 0.01`, а :82-83 уже требует 1.0: условие выполнено до команды, шаг пустой. Не из этого диффа.
3. Новый шаг ждёт только Countdown (E2eGamePreview.cs:146-147); строка допускает и GateWanted на Play.WaitStartPose (src/DanceLab.Core/Flow/PlayerFlow.PreGame.Record.cs:76). Как у соседних шагов (:175, :208), но если гейт сработает, шаг упадёт через 5 с.
4. В копии A отчёт T112z-r1-b.md не в коммите (`?? knowledge/status/reports/T112z-r1-b.md`), в копии B отчёт в коммите. В обеих копиях не отслежен commit-msg-1.txt. В коммиты эти файлы не попали.

## Ответы на вопросы

A1: подтверждено. tests/DanceLab.Core.Tests/FlowTests.Columns.cs:33 `[PreGameScreen.PreviewDone] = new[] { CommandKind.Cancel, CommandKind.Back, CommandKind.ToTracks },`; tests/DanceLab.Core.Tests/PlayerFlowTableSnapshot.cs:40 `new("PreviewDone", 7, 1),`. Спека specs/player/pregame-states.md:251 `| PreviewDone | ToTracks (голос «к трекам») | | Menu | PreviewDone.Library |`, поправка от 01.01.2027 на :257. Второе число не меняется: многовариантный ключ один (Press PreviewDone.Dance с двумя рёбрами, :248-249), ToTracks добавляет ключ с одним ребром. Продукт: src/DanceLab.Core/Flow/PlayerFlow.PreGame.Record.cs:113 `StepCell(CommandKind.ToTracks, null,`. Проверки не тронуты: `git show --stat 13fa607d` даёт «2 files changed, 2 insertions(+), 2 deletions(-)», обе строки ожидания; PlayerFlowTableSnapshotTests.cs:61 `if (a.Variants != line.Variants || a.MultiVariantKeys != line.MultiVariantKeys)` и :76-77 `Assert.True(diff.Count == 0 && snapshot.Length == actual.Count,` на месте. Продукт не тронут.

B1: подтверждено. E2eGamePreview.cs:99-101 `if (!((IRecordFlowNode)window).PreviewOfferWanted())` ведёт в AttemptByCardStart, :146-147 ждёт `window.stage == Stage.Play && window.countdownRemaining > 0`; истина ведёт в прежний путь (:104-105). Предикат тот же, что у условия таблицы: tools/player/MainWindow.Flow.Record.cs:142 `guards.Register(PreGameGuards.PreviewOfferWanted, step => node.PreviewOfferWanted());`, класс реализует интерфейс (:84). Смысл: tools/player/Features/RecordCardStart.cs:109-112 ложь при `previewOfferShownSeq == seq`, :129 `return !AttemptHistory.HasRowWithSeq(history, seq);`, :104 «показывают один раз». Спека specs/player/pregame-states.md:325 «предложение показа ещё не показано и попытки этой записи нет в истории»; строка :242 и PlayerFlow.PreGame.Record.cs:74-77 (три варианта клетки «Старта»). Спеки и продукт в копиях одинаковы: `git -C t112zr4 diff --stat 13fa607d 960dede7` по specs/player, src/DanceLab.Core/Flow и tools/player показывает только E2eGamePreview.cs. В отчёте цитата спеки есть, потерянная проверка названа («Потеряна проверка второго показа предложения за запуск»). Поправить строки :150 и :183, пункт 1 выше.

B2: частично. Шаги приёма в отчёте названы (play-states.md:147, :154, :167, :181), сверить их со спекой не успел. Каркас подаёт команду не на допустимом шаге: E2eGamePause.cs:76-89 не менялся, голосовая команда идёт на ступени Play (пункт 3 выше). Применением считает смену speedFactor (:77, :83, :89), не строку распознавания. Фиксированных пауз в диффе нет. Ветка «спека допускает на любом шаге» не наступила: отчёт описывает третий случай (строка для голосового Speed.Down есть только на карточке записи) с file:line; из его ссылок подтверждена только PlayerFlow.PreGame.Record.cs:78 `PressCell(Targets.SpeedDown, S(PreGameScreen.Record), Targets.SpeedDown),`.

B3: частично. Продукт не тронут, лишних файлов нет: `git show --stat` 13fa607d даёт два файла tests/DanceLab.Core.Tests, 960dede7 даёт tools/player/Regression/E2eGamePreview.cs и knowledge/status/reports/T112z-r4.md. Длинных тире в отчётах нет: `grep -c "—"` даёт 0 в обоих. Длина: FlowTests.Columns.cs 94 и PlayerFlowTableSnapshot.cs 64 строки целиком; E2eGamePreview.cs 292 строк целиком, число строк кода не увидел (вывод code_size не прочитан), в отчёте исполнителя 0 файлов выше 200.

## Не подтверждено

Два последних вызова дали вывод больше лимита, сохранённый файл Read не открыл; повтор не уложился в бюджет.

1. node tools/code_size/code_size.ts 200 в копиях A и B.
2. specs/player/play-states.md:147, :154, :167, :181, :272; specs/player/voice-menu.md:39, :166.
3. tools/player/Input/VoiceInput.cs:119-122, Targets.cs:81, :94.
4. src/DanceLab.Core/Flow/PlayerFlow.PreGame.Record.cs:79-90 (Speed.Up, Speed.Normal, ключ (Start, null) на :84-87).
5. tools/player/MainWindow.Flow.Record.cs:191 (явная реализация PreviewOfferWanted); подтверждены только :84 и :142.
6. Task.Delay и Thread.Sleep в tools/player/Regression; в диффе 960dede7 их нет.
7. explore-257.md раздел 4 (seq 504-507).
8. Другие списки ожиданий с PreviewDone вне tests/DanceLab.Core.Tests (например, DanceLab.View.Tests): поиск ToTracks там не делал.
9. Тело теста FlowTests.Columns.cs:51-70 (Assert.Null на :66): опирался на отчёт исполнителя.
10. Остальные использования previewOfferShownSeq после снятия сброса.

Просмотрено: диффы 13fa607d и 960dede7; отчёты T112z-r1-b.md и T112z-r4.md; бриф t112zr4.md; specs/player/pregame-states.md (:66, :238-257, :308-330); tests/DanceLab.Core.Tests/PlayerFlowTableSnapshot.cs, PlayerFlowTableSnapshotTests.cs (:13-82), FlowTests.Columns.cs (:1-33); tools/player/Regression/E2eGamePreview.cs (:55-215), E2eGamePause.cs (:60-100); tools/player/MainWindow.Flow.Record.cs (:80-90, :138-146); tools/player/Features/RecordCardStart.cs (:104-131); src/DanceLab.Core/Flow/PlayerFlow.PreGame.Record.cs (:72-78) и PlayerFlow.*.cs (поиск ToTracks) (10 вызовов).
