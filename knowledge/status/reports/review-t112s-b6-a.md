# Ревью T112s-b6-a, первый контур

Вердикт: не блокирует. Замечаний 5: блокирующих 0, стоит поправить 2, заметки 3.

## Блокирует

Пусто.

## Стоит поправить

1. Не блокирующее. Окно не передаёт резервные часы явно: tools/player/MainWindow.cs:99 `internal readonly RestartState restartState = new RestartState();`. В продукте RestartState.FallbackClock по-прежнему строит само состояние через умолчание: tools/player/Attempt/RestartState.cs:28 `FallbackClock = fallbackClock ?? new StopwatchLike();`. Требование 2 называет обе часы и говорит «Окно передаёт экземпляр явно», но ссылается только на MainWindow.cs:86, так что буква требования выполнена. Если ведущий имел в виду обе часы, это отклонение от требования 2 по смыслу находки D5 (knowledge/status/reports/solid-d.md:15). Правка в одну строку: new RestartState(new StopwatchLike()).
2. Не блокирующее. Отчёт исполнителя (входит в коммит) knowledge/status/reports/T112s-b6-a.md:7 указывает DiagClock на «RestartState.cs:44 после вставки конструктора»; фактически :41. Доказательство: `grep -n DiagClock tools/player/Attempt/RestartState.cs` выводит `41: public System.Diagnostics.Stopwatch DiagClock { get; } = new System.Diagnostics.Stopwatch();`; на main строка 33 (`git show main:tools/player/Attempt/RestartState.cs | grep -n DiagClock`), вставка добавила 8 строк. Там же оборванное словосочетание «Диагностический DiagClock». Неверная ссылка уходит в базу знаний.

## Заметки

3. Не блокирующее. Слабая проверка в новом тесте: tests/DanceLab.View.Tests/ClockTests.cs:107 `Assert.True(frozen >= 0);` не может упасть. StopwatchLike.cs:19 `public double TotalSeconds => accumulated + ((sw.Elapsed.TotalSeconds - lastMark) * rate);` при rate >= 0 всегда неотрицательно, переменная frozen ничего не проверяет. Содержательная проверка: повторное чтение TotalSeconds до Restart равно frozen. Проверка Restart на :106 осмысленная: после SetRate(0) TotalSeconds равен accumulated, без сброса вернулся бы frozen > 0.
4. Не блокирующее. RestartState.FallbackClock без теста (ни подкладка, ни умолчание). Требование 4 просило тесты только для CarrierState, но второй конструктор из требования 2 остался непокрытым.
5. Не блокирующее, вне диффа, существовало до задачи. Три комментария называют часы «StopwatchLike ... закрытый вложенный тип окна», хотя класс вынесен из окна (StopwatchLike.cs:2-3, T111f8f) и читатели теперь зависят от IMusicClock: tools/player/MainWindow.Card.cs:117 `/// <summary>Часы носителя: StopwatchLike ... фича зовёт Restart/SetRate`, tools/player/Attempt/IAttemptClock.cs:5 `/// <summary>Часы трека окна (StopwatchLike ...): ровно те члены,`, tools/player/Features/IRecordCardClock.cs:36 `/// <summary>Часы окна (StopwatchLike ...): ровно те члены,`.

## Ответы на вопросы

1. Все шесть требований выполнены, по пункту 2 с оговоркой (замечание 1).
   1) Да. tools/player/IMusicClock.cs:12-19, ровно три члена (TotalSeconds, SetRate, Restart); tools/player/StopwatchLike.cs:12 `internal sealed class StopwatchLike : IMusicClock`, в диффе изменена только эта строка, тело :14-34 не тронуто.
   2) Да, с оговоркой. tools/player/Features/CarrierState.cs:17-19 (конструктор, `MusicTailClock = musicTailClock ?? new StopwatchLike();`), :74 `public IMusicClock MusicTailClock { get; }`; tools/player/Attempt/RestartState.cs:26-28, :53 `public IMusicClock FallbackClock { get; }`; tools/player/MainWindow.cs:86 `new CarrierState(new StopwatchLike())`; DiagClock не входит ни в один диапазон диффа (на ветке :41). Окно для RestartState экземпляр не передаёт (MainWindow.cs:99).
   3) Да. Объявлены как IMusicClock: tools/player/CarrierWindowHost.cs:52, tools/player/MainWindow.Startup.cs:264 и :268, tools/player/TrackClock.cs:28 и :36, tools/player/Features/ICarrierEventsHost.cs:48, tools/player/MainWindow.Play.cs:151 и :153 (AttemptClockForward). Только зовут члены (Restart, SetRate), тип не объявляют, правки не нужны: tools/player/MainWindow.Media.cs:52, tools/player/MainWindow.Card.cs:149 и :154, tools/player/Attempt/AttemptFinalizer.cs:67, tools/player/Attempt/CarrierOps.cs:62 и :86, tools/player/Features/CarrierEvents.cs:195-196, tools/player/Features/RecordCardSpeed.cs:117. Уже были IAttemptClock: MainWindow.Play.cs:105-106 и :235, tools/player/Attempt/ICarrierPlaybackReader.cs:14.
   4) Да по коду. tests/DanceLab.View.Tests/ClockTests.cs:73-84 подкладка FakeMusicClock (`public double TotalSeconds => Seconds;`), :86-96 тест с подкладкой, :98-108 тест без параметра. В существующих тестах изменены только типы деклараций заглушек (tests/DanceLab.View.Tests/CarrierEventsTests.cs:112, ClockTests.B1.cs:21 и :25, TrackClockTests.cs:26 и :30), ожидания не менялись. Прогон: не подтверждено (сбой среды, раздел ниже).
   5) Да. Папки Regression в диффе нет; `grep -rnE "StopwatchLike|MusicTailClock" tools/player/Regression --include=*.cs | wc -l` выводит 0. Правки только типов, построение в MainWindow.cs:86 с той же семантикой (часы создаются при создании состояния).
   6) Да. `node tools/code_size/code_size.ts 200` из папки копии выводит `files: 1876; over 200 code lines: 0`.

2. Не осталось. `grep -rn "StopwatchLike" tools/player --include=*.cs` без Regression даёт 12 строк: комментарии IMusicClock.cs:3 и :11, MainWindow.Card.cs:117, Attempt/IAttemptClock.cs:5, Features/IRecordCardClock.cs:36, Attempt/RestartState.cs:24, Features/CarrierState.cs:15, StopwatchLike.cs:1; сам класс StopwatchLike.cs:12; умолчания Attempt/RestartState.cs:28 и Features/CarrierState.cs:19; корень сборки MainWindow.cs:86. Читателей на конкретном типе: 0. Созданий new StopwatchLike() три, все в умолчаниях и в корне. Объявления MusicTailClock у читателей интерфейсные: IMusicClock (Features/ICarrierEventsHost.cs:48, TrackClock.cs:36, CarrierWindowHost.cs:52, MainWindow.Startup.cs:268), IAttemptClock (Attempt/IAttemptHost.cs:36, Attempt/ICarrierPlaybackReader.cs:14, MainWindow.Play.cs:235, Features/AttemptOwnerHost.cs:137), IRecordCardClock (Features/IRecordCardSpeedHost.cs:30, MainWindow.Card.cs:109).

3. Да, с оговоркой по замечанию 1. StopwatchLike: в диффе одна строка (декларация :12), логика :14-34 без изменений. DiagClock: в диффе отсутствует, на ветке tools/player/Attempt/RestartState.cs:41. Окно: MainWindow.cs:86 передаёт new StopwatchLike() явно для carrierState; для restartState (MainWindow.cs:99) работает умолчание.

4. Да. Тест 1 (ClockTests.cs:86-96): Assert.Same на :91 падает, если параметр игнорируется; `Assert.Equal(3.25, carrier.MusicTailClock.TotalSeconds)` на :92 падает при подмене часов (только что созданный StopwatchLike вернул бы время порядка микросекунд, а не 3.25); :93-94 проверяют, что SetRate доходит до подкладки. Тест 2 (:98-108) проверяет умолчание: `Assert.IsAssignableFrom<StopwatchLike>` на :101 и работу трёх членов на настоящем StopwatchLike; проверку первого теста не повторяет. Слабое место :107 (замечание 3).

5. Да. code_size: 0 файлов свыше 200 (грубая оценка по тронутым файлам: максимум 200 не пустых и не комментарий строк в TrackClockTests.cs, дифф его длину не менял). Побочных правок нет: 15 файлов, все по теме; Regression, спеки, STATUS.md не тронуты; служебный commit-msg-1.txt в коммит не попал (git status: `?? commit-msg-1.txt`). Дублирования знаний нет: IMusicClock.cs:1-6 ссылается на solid-d.md:15 и architecture.md, не пересказывая. Комментарии и имена в тронутых файлах правдивы; исключения: отчёт исполнителя :7 (замечание 2) и три старых комментария вне диффа (замечание 5).

## Не подтверждено

- Прогон тестов: не выполнял (запрет брифа). 32 из 46 пройдено и 14 падений Win32Exception: цифры отчёта исполнителя, журналы .pm/out не читал.
- Сборка: не выполнял (роль запрещает сборку); 0 ошибок и 0 предупреждений по отчёту исполнителя.
- «Существующие тесты проходят» (конец требования 4): подтверждено только по диффу (ожидания не менялись), прогоном нет из-за среды.
- Из папки .pm читал только два файла, названные брифом: briefs/audit/review-t112s-b6-a.md и briefs/t112s-b6-a.md (контракт требований).

Просмотрено: git log и diff main...t112sb6a (15 файлов), tools/player/StopwatchLike.cs, specs/player/architecture.md:14-25, knowledge/status/reports/solid-d.md:10-17, отчёт исполнителя (в диффе), два брифа; вызовов 10.

## Дополнение по правке 2c03cae8

Вердикт: не блокирует. Все пять замечаний сняты. Новых замечаний 1 (заметка, не блокирующее).

Статус пяти замечаний:

1. Снято. tools/player/MainWindow.cs:99 `internal readonly RestartState restartState = new RestartState(new StopwatchLike());`; экземпляр отдельный, tools/player/MainWindow.cs:86 строит свой для carrierState. Поведение прежнее: умолчание в Attempt/RestartState.cs:28 строило такой же StopwatchLike.
2. Снято. knowledge/status/reports/T112s-b6-a.md:8-10 «Диагностический секундомер DiagClock (System.Diagnostics.Stopwatch, tools/player/Attempt/RestartState.cs:41 на ветке; на main было :33) не тронут.» Совпадает с моим grep первого круга (:41 на ветке, :33 на main).
3. Снято. tests/DanceLab.View.Tests/ClockTests.cs:104 `Assert.Equal(frozen, carrier.MusicTailClock.TotalSeconds); // при нулевом коэффициенте показание стабильно`; строка Assert.True(frozen >= 0) удалена. Проверка осмысленная: StopwatchLike.cs:19 при rate = 0 возвращает accumulated, при работающем SetRate(0) второе чтение равно первому. Ограничение точности: замечание 6.
4. Снято, умолчание проверено честно. tests/DanceLab.View.Tests/ClockTests.cs:110-116 RestartState_FallbackClock_Injected: `Assert.Same(clock, restart.FallbackClock)` на :114 падает при игнорировании параметра; `Assert.Equal(2.5, restart.FallbackClock.TotalSeconds)` на :115 падает при подмене часов (только что созданный StopwatchLike вернул бы время порядка микросекунд). tests/DanceLab.View.Tests/ClockTests.cs:119-128 RestartState_FallbackClock_DefaultWithoutParameter: `Assert.IsAssignableFrom<StopwatchLike>(restart.FallbackClock)` на :122 проверяет тип умолчания (класс запечатан, StopwatchLike.cs:12, так что это по сути точное сравнение типов); SetRate(0) на :123, два равных чтения :124-125, Restart и `Assert.Equal(0, restart.FallbackClock.TotalSeconds)` на :127 осмысленны: после SetRate(0) TotalSeconds равен accumulated > 0, ноль возможен, только если Restart сбросил накопленное. Отличие от теста CarrierState: подкладка не проверяется на SetRate (там :93-94), для Assert.Same этого достаточно.
5. Снято. tools/player/MainWindow.Card.cs:117-119 «Часы носителя: StopwatchLike (вынесен из окна в StopwatchLike.cs, T111f8f) под интерфейсом IMusicClock, фича зовёт Restart/SetRate через IRecordCardClock; адаптер пересылает к часам состояния окна (поведение то же)»; tools/player/Attempt/IAttemptClock.cs:5-8 «(реализация StopwatchLike под интерфейсом IMusicClock) ... Окно отдаёт адаптеры над часами состояния (MainWindow.Play.cs), конкретный тип часов фиче не виден»; tools/player/Features/IRecordCardClock.cs:36 «(реализация StopwatchLike под интерфейсом IMusicClock)». Все три правдивы: адаптеры MainWindow.Card.cs:149, :154 и MainWindow.Play.cs:151-153 идут к состояниям окна через IMusicClock.

Прочее по коммиту: 6 файлов (отчёт, ClockTests.cs, три файла с комментариями, MainWindow.cs), вся ветка 18 файлов, Regression, спеки и STATUS.md не тронуты. grep StopwatchLike по tools/player без Regression: 13 строк, читателей на конкретном типе по-прежнему 0; созданий new StopwatchLike() четыре: MainWindow.cs:86 и :99 (корень сборки), Attempt/RestartState.cs:28 и Features/CarrierState.cs:19 (умолчания). node tools/code_size/code_size.ts 200 из папки копии: `files: 1876; over 200 code lines: 0`.

Новое замечание:

6. Не блокирующее (заметка). tests/DanceLab.View.Tests/ClockTests.cs:103-104 и :124-125: два чтения TotalSeconds идут подряд, без паузы. Если SetRate(0) сломается, второе чтение отличается от первого на один-два такта секундомера (точность System.Diagnostics.Stopwatch в Windows порядка 100 нс); когда оба чтения попадают в один такт, проверка проходит впустую. В большинстве прогонов поломка будет видна, но не гарантированно. Детерминированной проверка станет, если между чтениями заведомо пройдёт больше одного такта.

Не подтверждено:

- Сборка и прогон тестов второго коммита: не выполнял (запрет брифа). 48 всего, 39 пройдено, 9 падений Win32Exception в StaRunner.Run: цифры отчёта исполнителя, журналы .pm/out не читал. Новые тесты FallbackClock и правка ClockTests прогоном не подтверждены.
- Служебные файлы commit-msg-1.txt и commit-msg-2.txt лежат в копии незатреканными (git status: `??`), в коммиты не входят.

Просмотрено: git diff ecb3d2eb..2c03cae8 (6 файлов), grep StopwatchLike по tools/player, code_size из копии; вызовов 2.
