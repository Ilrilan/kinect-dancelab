# T76a: слой жестов на экранах до трека (tools/player_trial)

Спека: specs/player/trial-gesture-menu.md, раздел Contract, подраздел «Проба: слой жестов».
Бюджет: 5 файлов, 30 минут. Исполнитель: implementer (flash), старт 2026-12-15.

- [x] A. Gesture.cs (новый)
- [x] B. GestureOverlay.cs (новый)
- [x] C. GestureController.cs (новый)
- [x] D. PreGameChrome (GestureRoot, CurrentGenre, gear.Tag, SetAction x3)
- [x] E. MainWindow (usings, поля, конструктор, G-клавиша, OnTick, UpdateGestures и хелперы, OnGestureShake)
- [x] F. сборка (dotnet build DanceLab.sln → 0 предупреждений, 0 ошибок)
- [x] G. тесты (dotnet test DanceLab.sln → Core 145, View 56, Capture 45)
- [x] H. регрессии (pregame 47 ASSERT PASS, ui PASS, media PASS)
- [x] I. снимок (library.png, прежний вид без сенсора)

## Ход работы

- Прочитаны спека (Contract, «Проба: слой жестов»), GestureTracker.cs, GestureMath.cs.
- Якоря в PreGameChrome.cs и MainWindow.cs подтверждены: поля libraryScreen/recordScreen/profileScreen,
  session/Latest/NearestUserId/TryGetUser — совпадают с брифом.
- A-E: три новых файла дословно по брифу; PreGameChrome — 5 правок (GestureRoot+CurrentGenre, gear.Tag,
  SetAction на карточке/строке профиля/круге палитры, тело обработчика круга вынесено в локальную функцию Pick);
  MainWindow — 6 правок (using, поля, слой в shell, подписка Shake, клавиша G, UpdateGestures в OnTick,
  блок методов UpdateGestures/NearestPoseForGestures/CollectGestureTargets/OnGestureShake перед StepRitual).
- Запущена сборка. Первый прогон: 3 ошибки — нет using для Visual3D (добавлен System.Windows.Media.Media3D)
  и CS0649 на поля-заготовки gestureDemoPose/gesturesFrozen (добавлены инициализаторы = null / = false,
  семантика прежняя, присвоит следующая задача). Второй прогон: сборка успешна, 0 предупреждений, 0 ошибок.
- Тесты: Core 145, View 56, Capture 45 — все прошли, ровно по ожиданию.
- Регрессия pregame (22:37:55-22:38:01): RESULT: PASS, 47 ASSERT, 0 FAIL — как ожидалось.
- Регрессия ui (22:38:50): RESULT: PASS.
- Регрессия media (22:39:19): RESULT: PASS.
- Запущен снимок library.png: exit=0, data/preview/pre-game/library.png записан (116515 байт, 22:39).
  Картинку не открывал (по брифу и правилу сабагентов): вид снимка смотрит ПМ.

## Итог

Все пункты A-I выполнены. Отклонения от дословного кода брифа (оба — чтобы пройти warnings-as-errors,
поведение не меняют): 1) в MainWindow.cs добавлен using System.Windows.Media.Media3D (Visual3D без него
не компилировался); 2) полям gestureDemoPose/gesturesFrozen добавлены инициализаторы = null / = false
(иначе CS0649: поле нигде не присваивается — их присвоит следующая задача, снимки жестов).

# T76b (снимки и регрессия)

Спека: specs/player/trial-gesture-menu.md. Бюджет: 2 файла (MainWindow.cs, Program.cs), 25 минут.
Исполнитель: implementer (flash), старт 2026-12-15. Код берётся дословно из Temp-файла t76b_code.txt.

- [x] A. UpdateGestures заморозка
- [x] B. помощники
- [x] C. ApplyStartup
- [x] D. Program.cs
- [x] E. регрессия
- [x] F. сборка
- [x] G. регрессии pregame, ui, media
- [x] H. снимки
- [x] I. тесты Core

## Ход работы T76b

- Код прочитан из Temp-файла целиком, включая поправку ПМ к 5г (без `!paused`, имя
  «во время отсчёта попытки и трека жесты не читаются», детали с countdown).
- Якоря подтверждены до правок: UpdateGestures (строка 1982), OnGestureShake (конец 2077),
  ApplyStartup (preGameState, record-ветка, ShowPreGame(true)), Program.cs (строки 290, 297),
  RunPreGameRegression (1d, 1f, шаги 2/3, SavePng шага 4). APIs подтверждены: GestureDemo
  (src/DanceLab.Core/Gestures/GestureDemo.cs: PointAt/Stance/Shake), GestureMath.FromScreen,
  поля gestures (StepCount/CursorVisible/Dwell01/HasTarget/ActiveElement), preGame.SetGenre/
  CurrentGenre/GestureRoot, поля paused/countdownRemaining, локальная inv в регрессии.
- A-E: все правки внесены дословно (MainWindow.cs — части 1, 2, 3, 5; Program.cs — часть 4).
- F. Сборка DanceLab.sln: успешно, 0 предупреждений, 0 ошибок.
- G (pregame): RESULT: PASS, ASSERT PASS 59, FAIL 0. Расхождение с брифом: ожидалось
  47+11=58, фактически 47+12=59 — дословный код вставок содержит 12 новых Assert
  (1d-жесты 1, 1g 5, 2b+3 5, 4b 1), арифметика «+11» в брифе не сходится с его же кодом.
  Все 12 имён новых проверок совпадают 1:1 со вставками; подгонки не делал.
- G (ui): RESULT: PASS (последний прогон 22:46, ASSERT PASS 30, FAIL 0; FAIL-строки
  17:13 в логе — от старого прогона до изменений). G (media): RESULT: PASS
  (22:47, ASSERT PASS 12, FAIL 0).
- H. Снимки: gesture-point.png 118141 байт, gesture-dwell.png 112182 байт
  (data/preview/pre-game/, exit=0 у обоих запусков). Картинки не открывал: вид
  снимков смотрит ПМ.
- I. dotnet test tests/DanceLab.Core.Tests: пройдено 145, не пройдено 0, всего 145.

## Итог T76b

Все пункты A-I выполнены, оба файла правлены дословно по Temp-файлу (включая
исправленную 5г). Одно расхождение с брифом: счёт ASSERT pregame 59, а не 58 —
арифметика «47+11» в брифе не сходится с его же дословным кодом, вставки дают
12 новых Assert (все PASS, 0 FAIL, RESULT: PASS). Отклонений от кода нет,
using не добавлял, область не расширял.
