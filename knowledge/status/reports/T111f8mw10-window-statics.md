# T111f8mw10: главное окно, шаг 6 (статика окна: кисти, отчёт тура, подсказка кольца, список без целей, режим окна)

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/mw10-statics

## Ход работы

- Старт: tools/player_trial/MainWindow.cs = 194 строк кода (locfile.cjs), совпадает с брифом.
- Свойство сборки из copy_check.sh: -p:NuitrackNet=C:/work/dancelab/data/third_party/nuitrack-sdk/Nuitrack/lib/csharp/nuitrack.net.dll
- Пробный прогон плана: 14 файлов, 31 замена, SUSPECT 5 (кисти в MainWindow.cs, по правилу на кисть), WARN 5, MISSING и ERROR нет. Совпало с брифом.
- Рабочий прогон --apply: APPLIED files 14, replacements 31.
- Ручные правки: MainWindow.cs (сняты TourExitCode, TourTsvColumns, блок кистей с комментарием, RingArrowToolTip, NoGestureTargets, enum AppMode), MainWindow.Settings.cs (снят помощник Frozen), CameraRingView.cs (добавлена const ArrowToolTip), WindowGestureTick.cs (добавлены using System.Collections.Generic и поле NoGestureTargets), комментарии в Program.cs, ShotDrivers.cs, TourRunner.cs, TourBitmapChecks.cs, CameraRingViewTests.cs (2 места), ISensorSessionHost.cs.
- Новые файлы: tools/player_trial/WindowBrushes.cs, tools/player_trial/AppMode.cs, tools/player_trial/Shots/TourReport.cs.
- Самопроверка отступов: 10 изменённых файлов, везде wsonly 0.
- Сборка проекта до полной проверки: 0 ошибок, 0 предупреждений, правки по месту не потребовались.
- Полная проверка: сборка без ошибок и предупреждений, четыре строки Passed!, отказов 0.

## Сделано

Числа утилиты (план mw10.json): пробный прогон 14 файлов, 31 замена, SUSPECT 5 (пять объявлений кистей в MainWindow.cs, правило пропущено по одному), WARN 5, MISSING и ERROR нет; рабочий прогон APPLIED files 14, replacements 31. Совпало с брифом.

Перенос (имя окна: новый владелец и член):
- TourExitCode: TourReport.ExitCode, public static int { get; internal set; }, новый файл tools/player_trial/Shots/TourReport.cs, док-комментарий тот же
- TourTsvColumns: TourReport.TsvColumns, internal static readonly string[], инициализатор и док-комментарий слово в слово, там же
- Panel, Text, RingIdle, RingActive, RingActiveText: WindowBrushes.Panel, WindowBrushes.Text, WindowBrushes.RingIdle, WindowBrushes.RingActive, WindowBrushes.RingActiveText, все internal static readonly Brush, новый файл tools/player_trial/WindowBrushes.cs; блок комментария о замороженных кистях (4 строки, T111f2b2) переехал слово в слово; два бывших закрытых поля открыты; хвостовые пометки по брифу (Panel: WindowChromeSetup, WindowViewParts, части окна; Text и RingIdle: WindowViewParts, части окна; RingActive и RingActiveText: части окна; с пометкой T111f8mw10); закрытый помощник private static Brush Frozen перенесён из MainWindow.Settings.cs
- RingArrowToolTip: CameraRingView.ArrowToolTip, internal const string в tools/player_trial/CameraRingView.cs, значение и док-комментарий те же
- NoGestureTargets: private static readonly IReadOnlyList<GestureTarget> NoGestureTargets = new GestureTarget[0]; в tools/player_trial/Startup/WindowGestureTick.cs, док-комментарий тот же, добавлен using System.Collections.Generic;
- вложенный enum AppMode: верхнеуровневый internal enum в новом файле tools/player_trial/AppMode.cs, пространство имён PlayerTrial, док-комментарий тот же; ссылки MainWindow.AppMode стали AppMode

Удаления руками: MainWindow.cs сняты объявления TourExitCode, TourTsvColumns, блок кистей с комментарием, RingArrowToolTip, NoGestureTargets, enum AppMode, все с док-комментариями; MainWindow.Settings.cs снят помощник Frozen (строка 29).

Комментарии со старыми именами (менялось только имя): Program.cs стр. 88 (TourReport.ExitCode у каждой записи), ShotDrivers.cs стр. 41, TourRunner.cs стр. 25, TourBitmapChecks.cs стр. 102 (TourReport.TsvColumns), CameraRingViewTests.cs стр. 4 и 83 (CameraRingView.ArrowToolTip), ISensorSessionHost.cs стр. 22 (AppMode: внутренний тип в AppMode.cs, T111f8mw10).

Правки для зелёной сборки вне плана: не потребовались.

Размеры, LOC до и после (до измерено в основной папке, её рабочее дерево по этим путям чистое): MainWindow.cs 194 и 172, MainWindow.Settings.cs 49 и 48, CameraRingView.cs 34 и 35, WindowGestureTick.cs 107 и 109, Program.cs 110 и 110, ShotDrivers.cs 17 и 17, TourRunner.cs 181 и 181, TourBitmapChecks.cs 90 и 90, CameraRingViewTests.cs 92 и 92, ISensorSessionHost.cs 31 и 31; новые: WindowBrushes.cs 13, AppMode.cs 8, TourReport.cs 16. Все новые файлы сильно меньше нормы 200.

Самопроверка отступов (pairs N, wsonly W): MainWindow 45/0, Settings 4/0, CameraRingView 6/0, WindowGestureTick 6/0, Program 3/0, ShotDrivers 1/0, TourRunner 7/0, TourBitmapChecks 1/0, CameraRingViewTests 4/0, ISensorSessionHost 1/0. Требование wsonly 0 выполнено во всех десяти.

Тесты: до по брифу Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2480; после фактически те же: Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2480. Полная проверка: build exit 0 без предупреждений, test exit 0, четыре строки Passed! (Voice, Core, Capture, View), отказов 0.

## Неверно или неточно

- MainWindow.cs после задачи 172 строки кода против ожидаемых «около 177»: разница от схлопывания пустых строк вокруг снятого блока кистей; состав переноса совпал с брифом.
- Число View-тестов «до»: прошлых прогонов в .pm/out основной папки не нашлось, поэтому «до» взято из брифа (2480); «после» измерено фактически, совпало.

## Пропущено

Нет.


## Первый контур ведущего (22:14 мск)

Проверено по копии mw10-statics против базы 18260679.

- Порог по журналам копии: сборка без ошибок и предупреждений, четыре строки прохождений, отказов 0, вида 2480.
- Дифф кода: 17 файлов, 44 добавленные и 81 снятая строка; пары строк 90, изменившихся только пробелами 0.
- Перевод читателей объяснён механической заменой по плану: 40 пар строк. Ещё одна пара, длинная строка подписи кольца в CameraRingView.cs, сверена глазами: изменился только приёмник, у ToolTip имя окна сменилось именем вида.
- Остальные строки прочитаны: 31 снятая строка объявлений в MainWindow.cs (свойство кода возврата, массив столбцов, блок кистей с комментарием, константа подсказки, список без целей, перечисление режима) и помощник Frozen в MainWindow.Settings.cs; четыре строки комментариев со старыми именами в Program.cs, ShotDrivers.cs, TourRunner.cs и TourBitmapChecks.cs; добавленные константа в CameraRingView.cs и закрытое поле с using в WindowGestureTick.cs.
- Три новых файла прочитаны целиком: WindowBrushes.cs (пять кистей с прежними цветами, помощник заморозки, блок комментария о гонке стилей), TourReport.cs (код возврата с той же доступностью, столбцы слово в слово), AppMode.cs (перечисление Probe и Scene с прежним док-комментарием).
- Сверка списком имён: в MainWindow.cs не осталось ни одного объявленного имени плана.

Принятые отклонения

- Ожидание «около 177 строк» не совпало: по счётчику 172 (исполнитель схлопнул пустые строки вокруг снятого блока кистей). Оценка ведущего была арифметической, без учёта пустых строк.

Размеры: MainWindow.cs 194 -> 172, MainWindow.Settings.cs 49 -> 48, CameraRingView.cs 34 -> 35, WindowGestureTick.cs 107 -> 109, WindowBrushes.cs 13 (новый), AppMode.cs 8 (новый), TourReport.cs 16 (новый) строк кода.

Расход: один исполнитель, 43 вызова и около 0,72 миллиона токенов, 8 минут.
