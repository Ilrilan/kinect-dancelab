# T111f4k3b: голосовой «старт» на карточке записи идёт строкой таблицы

Дата: 25.12.2026
Статус: готово (полная проверка зелёная)

## План

1. Прочитать спеку и разведку, файлы маршрута.
2. VoiceInput: правило «старт» на карточке записи -> Press Record:Start, источник Voice.
3. Окно: передача делегата, снятие ветки Start в LegacyVoiceCommand.
4. Снятие обхода: StartFromCard в MainWindow.Card.cs, RecordCardFeature, RecordCardStart.
5. Тесты: новые факты VoiceInput, перепись фактов StartFromCard.
6. copy_check, замер чисел тестов, отчёт.

## Журнал

- 25.12.2026: задача начата, файл отчёта создан.
- Прочитаны спека-контекст (facts-t111f4k-remains.md, раздел 5), VoiceInput.cs, MainWindow.Input.cs (379-463), MainWindow.Card.cs, RecordCardFeature.cs (165-190), RecordCardStart.cs, WindowCommandInput.cs, тесты VoiceInputTests, VoiceInputPlayTests, RecordCardStartTests, RecordCardFeatureTests.Start, MainWindowFlowWiringTests.
- План правок: VoiceInput получает необязательный делегат onRecordCard (null = не карточка), правило перед отступлением к legacyRouter; MakeVoiceInput (Startup/WindowCommandInput.cs, единственное место создания переходника) передаёт проверку окна; случай Start на карточке снят из LegacyVoiceCommand (локальная record остаётся: её зовут Back, скорость, ракурс, ракурсы); сняты StartFromCard: MainWindow.Card.cs:36, RecordCardFeature.cs:174, RecordCardStart.cs:77-86 (член CardSeq сущности остаётся без читателя: снят тоже); DuoPlayStartRegression.cs:52 комментарий переписан.
- Тесты: VoiceInputTests.cs +3 факта (старт на карточке: Press Record.Start и строка ввода; старт на другом экране до игры: прежний маршрут; не-старт на карточке: прежний маршрут); RecordCardStartTests.cs 7 фактов переписаны на два действия (число прежнее); RecordCardFeatureTests.Start.cs 2 факта переписаны (число прежнее); новый файл MainWindowFlowWiringTests.VoiceCardStart.cs, 1 факт (окно: строка flow Press Record.Start Voice). Ожидаемый сдвиг View: +4.
- Внимание: файл Startup/WindowCommandInput.cs отсутствует в списке разрешённых, но создание переходника (new VoiceInput) живёт только там (MainWindow.cs:893 зовёт MakeVoiceInput); без правки одной строки пункт 2 частного брифа («передай делегат при создании переходника») невыполним. Правка внесена, отклонение зафиксировано в отчёте.
- Правки внесены (все точечными заменами Edit): VoiceInput.cs (правило карточки, делегат onRecordCard, доки), WindowCommandInput.cs (делегат окна в MakeVoiceInput), MainWindow.Input.cs (случай Start снят, дока метода и комментарии), MainWindow.Card.cs (пересылка снята), RecordCardFeature.cs (пересылка снята), RecordCardStart.cs (метод, его док и мёртвый член CardSeq сняты, док класса переписан), DuoPlayStartRegression.cs:52 (комментарий по факту).
- Тесты: VoiceInputTests.cs +3 факта, новый файл MainWindowFlowWiringTests.VoiceCardStart.cs (1 факт), RecordCardStartTests.cs переписан (7 фактов, число прежнее: 5 фактов звали StartFromCard, переписаны на два действия и отдельное условие), RecordCardFeatureTests.Start.cs переписан (2 факта, число прежнее).
- Проверка отступов (pairs_norm, по каждому изменённому файлу): VoiceInput pairs 23 wsonly 0; WindowCommandInput pairs 1 wsonly 0; MainWindow.Input pairs 7 wsonly 0; MainWindow.Card pairs 1 wsonly 0; RecordCardFeature pairs 3 wsonly 0; RecordCardStart pairs 25 wsonly 0; DuoPlayStartRegression pairs 3 wsonly 0; VoiceInputTests pairs 61 wsonly 0; RecordCardStartTests pairs 32 wsonly 0; RecordCardFeatureTests.Start pairs 10 wsonly 0.
- Размеры (строк кода, до и после): VoiceInput 103 и 110; WindowCommandInput 122 и 122; MainWindow.Input 471 и 468; MainWindow.Card 120 и 119; RecordCardFeature 139 и 138; RecordCardStart 104 и 94; DuoPlayStartRegression 144 и 144; VoiceInputTests 102 и 138; RecordCardStartTests 132 и 133; RecordCardFeatureTests.Start 68 и 68; MainWindowFlowWiringTests.VoiceCardStart (новый) 28.
- Базовое число тестов View до правок: 2448 (0 отказов, прямой прогон tests/DanceLab.View.Tests с -p:NuitrackNet; ожидание после: 2452, сдвиг +4).
- dead_fwd2 по tools/player_trial: в моих файлах мёртвых пересылок нет; две чужие в PreGameChrome.Card.cs (MakeStars, FormatDuration к RecordCardStars) существовали до задачи: не тронуты.

## Сделано

Голосовой «старт» на карточке записи (ступень PreGame, экран Record) теперь идёт строкой таблицы: VoiceInput перед отступлением к старому маршруту подаёт в единый вход Press цели Record:Start (константа ядра Targets.RecordStart, та же, что у строки Press экрана Record) с источником Voice; строку flow пишет таблица, условие строки (PreviewOfferWanted) решает координатор до действия, шаги ставит таблица. Обход снят: ветка VoiceAction.Start в LegacyVoiceCommand, пересылки и метод StartFromCard (окно, фича, сущность).

Файлы: tools/player_trial/Input/VoiceInput.cs (правило, делегат onRecordCard, доки); tools/player_trial/Startup/WindowCommandInput.cs (окно передаёт проверку «карточка записи» при создании переходника, 1 строка); tools/player_trial/MainWindow.Input.cs (случай Start снят, комментарии); tools/player_trial/MainWindow.Card.cs и tools/player_trial/Features/RecordCardFeature.cs (пересылки StartFromCard сняты); tools/player_trial/Features/RecordCardStart.cs (метод StartFromCard, его док и мёртвый член CardSeq сняты, док класса переписан; OfferPreview, StartRecord, PreviewOfferWanted остались); tools/player_trial/Regression/DuoPlayStartRegression.cs (комментарий у строки 52 переписан по факту).

Тесты (tests/DanceLab.View.Tests/): VoiceInputTests.cs +3 факта (старт на карточке: Press Record.Start, источник Voice, строка ввода, маршрут не зван; старт на другом экране до игры: прежний маршрут окна; не «старт» на карточке: прежний маршрут); новый файл MainWindowFlowWiringTests.VoiceCardStart.cs, 1 факт (окно: фраза «старт» на карточке даёт строку flow Press Record.Start Voice, пустая карточка: окно осталось); RecordCardStartTests.cs переписан, 7 фактов, число прежнее (5 фактов, звавших StartFromCard, переведены на два действия строк и отдельное условие PreviewOfferWanted); RecordCardFeatureTests.Start.cs переписан, 2 факта, число прежнее. Регрессии не менялись (голосовой «старт» карточки они не зовут).

Числа тестов: Core 1085 до и после (2 пропуска, как в брифе), View 2448 до, 2452 после (сдвиг +4 = число новых фактов), Voice 22 (1 пропуск), Capture 93. Проверка: bash /c/work/dancelab/.pm/copy_check.sh k3b-voice k3b, сборка exit 0, ошибок 0, четыре строки Passed! (View 2452, Core 1085, Voice 22, Capture 93), отказов 0.

Размеры и отступы: таблицы выше (все файлы до 200 строк кода; wsonly 0 по всем десяти изменённым файлам).

## Неверно или неточно

1. Файл Startup/WindowCommandInput.cs отсутствовал в списке разрешённых, но пункт 2 брифа («передай делегат при создании переходника») выполним только через него: new VoiceInput живёт там (MainWindow.cs:893 лишь зовёт MakeVoiceInput). Внесена правка одной строки, отклонение вынесено здесь, не молча.
2. Делегат onRecordCard сделан необязательным параметром конструктора (null = не карточка), а не обязательным, как onPlayStage: обязательный параметр сломал бы сборку трёх прежних тестов VoiceInput (VoiceInputPlayTests.cs, VoiceGateTests.cs), которых нет в списке разрешённых файлов («прежние тесты не меняются»).
3. В RecordCardStart.cs снят ещё и член CardSeq (внутреннее свойство с доком): его единственным читателем был StartFromCard; после снятия он мёртв (проверено сборкой и тестами; dead_fwd2 чисто). Поверхность RecordCardFeature.CardSeq не тронута: её читает условие строки (MainWindow.Flow.Record.cs:166).
4. MainWindow.Input.cs остался 468 строк кода (было 471), больше 200. Ответ на «необходимо ли?» выносить: не этой задачей: бриф разрешает там только маршрут голоса, дробление файла это отдельная задача цепочки дробления; снятие одной ветки размер почти не меняет.

## Пропущено

Нет: все пункты брифа выполнены, проверка зелёная.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка k3b): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2452 (2448 и 4 новых факта), отказов 0.
- Поведение сверено по коду. Фраза «старт» на карточке записи (ступень до игры, экран записи) теперь подаётся источником голоса в общий вход командой Press цели Record:Start с источником Voice. Прежний обход снят по всей цепочке: случай в старом маршруте окна и метод `StartFromCard`, который сам выбирал предложение показа или старт. Строка таблицы с условием предложения показа уже стояла (T111f4h), её ведут те же действия `OfferPreview` и `StartRecord`. Остальные голосовые команды экранов до игры идут прежним маршрутом окна.
- Сверка отступов (pairs_norm.cjs) по 11 файлам: 0 пар, изменившихся только пробелами.
- Тесты: три факта источника голоса (команда Press цели Record:Start с источником Voice и строка ввода; «старт» на другом экране идёт прежним маршрутом), один факт проводки окна (строка `flow` Press Record.Start Voice), факты двух файлов фичи переписаны на действия строк, число фактов в них прежнее. Размеры файлов тестов в норме (наибольший 138 строк кода).
- Отступления исполнителя приняты: правка одной строки в `Startup/WindowCommandInput.cs` (там создаётся переходник голосового ввода; файла не было в списке); делегат «на карточке записи» сделан необязательным параметром конструктора источника (иначе ломалась сборка двух прежних тестов источника, которых не было в списке); в `RecordCardStart.cs` снят мёртвый член `CardSeq` (единственный читатель был снятый метод).
- Замечание для архитектурного критика: необязательный параметр-делегат в производственном конструкторе `VoiceInput` стоит ради старых тестов; возможно, тестам стоит передавать явную заглушку.
- `MainWindow.Input.cs` 468 строк кода: дробление этого файла делают отдельные задачи. Поведение на живом голосе проверит прогон с окном после слияния волны.
- Расход: один исполнитель, 79 вызовов, около 3,07 миллиона токенов.
