# T109v: второй контур — сцена

Проверка по копии C:\work\dancelab-wt\critic-b (снимок 3cb6e40). Сборка и тесты — собственный прогон
с ключом -p:NuitrackNet=C:/work/dancelab/data/third_party/nuitrack-sdk/Nuitrack/lib/csharp/nuitrack.net.dll.
Московское время: часы машины на 2 часа вперёд, журналы регрессий идут по машинному времени.

| № | Пункт чек-листа | Вердикт | Чем подтверждено |
|---|---|---|---|
| 1 | Ритуал пишет азимут и корень в сцену, в профиль только мерки, пол через FloorGeometry.FromPlane | подтверждено | MainWindow.cs:5476-5481 (в фазах Settle/Done запоминаются ritualFacingRad = HeadingRad канонического корня и ritualRootPos = RitualRootPosition); CalibrateSceneFromRitual 6541-6572: WithFacing(градусы, точка) на 6547, пол FloorGeometry.FromPlane (src/DanceLab.Core/Scene/FloorGeometry.cs:14) на 6556, запись только в файл сцены SaveScene 6576-6594; профиль: EnterAs 6437-6450 пишет только мерки (WithVersion(measures) 6442). Уточнение: FloorGeometry.FromPlane вызывается только когда в кадре сессии есть плоскость пола (6551-6553); в демо-прогоне её нет, и регрессия прямо проверяет «в демо-прогоне пол из кадра не пишется» (MainWindow.cs:11824-11827) |
| 2 | Таймаут 1,5 с — рестарт сам, подсказка, кнопки «Повторить» нет | подтверждено | MainWindow.cs:593 RitualRestartSec = 1.5; 596 RitualRestartHint = «Встаньте в кадр и повторите» (в чек-листе «повторить», фактическая строка «повторите»); 5506-5509 подсказка при TimedOut; 5547-5558 рестарт: Reset, Waiting, сброс мерок и азимута. Кнопки: PreGameChrome.cs:2620-2631 — при TimedOut только «Это я» (если узнан) и «Выбрать профиль»; комментарий 2622 «„Повторить“ больше нет»; «Повторить» по всему player_trial — только «Повторить показ»/«Повторить настройку» полной настройки (PreGameChrome.cs:3434, 3449) |
| 3 | Без пройденного ритуала в библиотеку не пускают, выбор профиля остаётся, без сенсора как раньше | подтверждено | На экране входа GestureRoot = null (PreGameChrome.cs:1140) — целей жеста нет вовсе; кнопки входа строит RebuildLoginButtons (PreGameChrome.cs:2596-2648) — только «Это я»/«Выбрать профиль»/«Новый профиль», «Это я» появляется только при фазе Done (2602-2613); голосовые действия требуют экранов записей/карточки/профиля/паузы (MainWindow.cs:5102-5179); покачивание на Login не обрабатывается (4820-4856, случая Login нет). Библиотека открывается только через EnterAs (6437-6449, openLibrary: true) и «Это я» (1615-1626). Без сенсора: профиль → «Танцевать» → меню (MainWindow.cs:2227, регрессия 12492-12519), как раньше |
| 4 | Быстрая проверка: точка 24 px акцент, 60 px / 0,5 с, три точки, ошибка через ScreenPlane, средняя не больше 0,10 м пишется в сцену, надписи, «Позже» без записи | подтверждено | MainWindow.cs:600 точки (0.25,0.75) левый верхний, (0.75,0.25) правый нижний, (0.5,0.5) центр; 603 SceneCheckAimTolPx = 60.0; 606 SceneCheckHoldSec = 0.5; 609 SceneCheckTolM = 0.10. Круг: PreGameChrome.cs:1766 Ellipse Width=24 Height=24 Fill=AccentColor; заголовок «Покажите рукой на точки» PreGameChrome.cs:1786. Удержание: StepSceneCheck MainWindow.cs:6658-6704 (сброс вне допуска 6677-6681, накопление 6683, фиксация 6689-6696); ошибка в метрах по plane.WidthM/HeightM плоскости экрана 6692-6694; итог FinishSceneCheck 6709-6729: средняя не больше 0,10 → WithCheck + SaveScene + меню 6718-6728; счётчик «1 из 3» SetSceneCheck PreGameChrome.cs:1161-1168; «Позже» SkipSceneCheck MainWindow.cs:6732-6739 без записи; регрессия 11831-11877 проходит три точки демо-лучами и проверяет «Позже» |
| 5 | Правило открытия: только сенсорная сессия + пройденный ритуал + у сцены есть экран | подтверждено | Условие MainWindow.cs:6629-6637 OpenSceneCheckAfterLogin: «if (session == null либо scene.Screen == null либо preGame.CurrentScreen != PreGameScreen.Menu) return;» затем StartSceneCheck(). Единственный вызов — EnterAs 6449; EnterAs с ритуалом: 5537-5541 (фаза Done + приветствие) и 1615-1626 («Это я», кнопка есть только при Done). Без сенсора session == null — проверка не открывается; вход вдвоём ведёт к ней через тот же EnterAs/EnterSolo 5934. Состояние снимка --game-state scene-check (3244-3249) — явный демо-режим снимка, не правило открытия |
| 6 | В --regress/--game-state с --no-sensor курсор по GestureDemo.Scene | подтверждено | MainWindow.cs:5313-5335 GestureScreenPlane: 5320-5327 «if (opts.NoSensor && (opts.Regress != null или opts.GameState != null)) return GestureDemo.Scene;»; шаги, которым нужен файл сцены с экраном, подают его сами: scene-params 3428-3438 и scene-3d 3453-3464 подставляют DemoSceneParams при пустом экране |
| 7 | Регрессии пишут data/preview/scene-demo.json, data/scene/scene.json не пишут | подтверждено | MainWindow.cs:3093-3095: scenePath = (opts.Regress != null или opts.GameState != null) ? data/preview/scene-demo.json : data/scene/scene.json; SceneStore.Save только в SaveScene 6587 и в сбросе сцены регрессии 11610 — обе пишут scenePath; data/scene/scene.json вне окна упоминается только в RunSceneCheck Program.cs:190 — только чтение |
| 8 | --scene-check печатает параметры сцены без окна; состояния ritual-timeout, scene-check приняты парсером | подтверждено | Program.cs:55-58 RunSceneCheck до создания Application (окна нет, new Application() на 60 идёт после); RunSceneCheck Program.cs:178-237 печатает versions, diagonalIn, screen, floor, facingDeg, playerStart, checkErrorM, даты, сенсоры; файла нет — код возврата 1 (193-197). Состояния: MainWindow.cs:3103 «opts.GameState == "ritual-timeout" || opts.GameState == "scene-check"» в списке допустимых состояний, Program.cs:603 — тот же список при разборе аргументов |
| 9 | «Параметры сцены»: таблица с пометками, ступени 43/50/55/65 и «Сохранить» в ряду 2, подсветка, запись, «Назад»/«нет» в меню, пустая — «Сцена не настроена» | подтверждено | PreGameChrome.cs:168 DiagonalSteps 43, 50, 55, 65; 3131-3212 RebuildSceneParams: ряд 2 — ступени в колонках 1-4 (3189), «Сохранить» в колонке 5 (3206); пометки «измерено»/«внесено» в SceneParamRows 3251 и далее; подсветка выбранной или текущей ступени 3173 и ApplyDiagonalHighlight 3209; «Сохранить» пишет: MainWindow.cs:6598-6607 ApplySceneParamsSave → WithDiagonal + SaveScene; выбор без «Сохранить» файл не пишет (регрессия 11937-11939); «Назад» PreGameChrome.cs:3049-3051 → меню; «нет» головой MainWindow.cs:4841-4846 → меню; пустая сцена «Сцена не настроена» PreGameChrome.cs:3142-3151; регрессия 11889-11947 проверяет числа (65, 1.44, 0.81, 1.20, 0.95), ступени и сохранение 50 |
| 10 | Удержания быстрой проверки и полной настройки считаются реальным временем: один промежуток за тик, предел 0,1 с | подтверждено | MainWindow.cs:4878-4884 SceneDt(): время от прошлого тика, Math.Max(0, Math.Min(0.1, dt)); вызов один за тик 3621; StepSceneCheck(sceneDt) 3622, StepSceneSetup(sceneDt) 3623; полная настройка: StepSceneSetup 6914 sceneSetupClock += dt — часы настройки, удержание луча 6958 «sceneSetupClock - sceneSetupHoldStart >= SceneSetupRayHoldSec»; проверка в центре 7091 «sceneSetupCheckHoldSec += dt» |
| 11 | Регрессии pregame, ui, duo, catalog — RESULT: PASS в свежих журналах (прогон ведущего 00:27-00:35 МСК) | неверно | Журналы data/preview/trial-regress-*.log, время в них машинное (минус 2 часа = Москва). pregame [02:33:09.244 машинного = 00:33:09 МСК] RESULT: FAIL «восемь лучей запускают проверку в центре (stage=Retry, лучей=8, solved=нет)» с NullReferenceException. catalog [02:33:03.149 = 00:33:03 МСК] RESULT: FAIL «запись с видео с карточки по S145 …», в подпроверках videoOk=False. ui [02:18:40.272 = 00:18 МСК] и duo [02:19:04.150 = 00:19 МСК] — строки раньше 00:27 МСК: не подтвердил: журнал от прежнего прогона; на 00:36 МСК свежих строк ещё нет — дополню, когда появятся |
| 12 | Сборка 0 предупреждений 0 ошибок; тесты решения все пройдены | подтверждено | dotnet build C:/work/dancelab-wt/critic-b/DanceLab.sln -p:NuitrackNet=… : «Предупреждений: 0, Ошибок: 0». dotnet test того же решения: Voice.Tests 0 не пройдено, 7 пройдено, 1 пропущено (8); Core.Tests 0, 299 (299); Capture.Tests 0, 45 (45); View.Tests 0, 132, 1 пропущено (133) |

## Замечания по убыванию серьёзности

1. (Пункт 11) Свежий прогон объединённой ветки красный: pregame FAIL и catalog FAIL.
   pregame: все восемь углов приняты удержанием (ASSERT «угол N из 4 … принят» PASS в журнале),
   затем SolveSceneSetup не сошёлся — stage=Retry (MainWindow.cs:7010-7021), а сценарий регрессии
   дальше читает solve-результат (MainWindow.cs:12050-12059) и падает NullReferenceException:
   «ASSERT восемь лучей запускают проверку в центре: FAIL … ; исключение: NullReferenceException».
   Прежний прогон 00:17:51 МСК заканчивался PASS — разница между прогонами есть (ветка менялась
   между 00:17 и 00:33 либо решатель ведёт себя иначе на этих лучах).
2. (Пункт 11) catalog FAIL: музыка и заголовки в подпроверках верные, но videoOk=False (панель
   видео есть, кадра видео нет) в трёх подпроверках. Аналогичный FAIL по videoOk был и в более
   раннем прогоне [00:43 машинного 19.12 = 22:43 МСК 18.12], а в 00:17 МСК журнал был PASS —
   похоже на нестабильность/media-окружение, требует внимания ведущего.
3. (Пункт 11) ui и duo к моменту отчёта от прежнего прогона — пункт полностью не закрыт,
   файл будет дополнен свежими строками RESULT.
4. (Пункт 1, уточнение, не дефект) Пол сцены пишется только при наличии плоскости пола в кадре
   сессии; в демо-прогоне не пишется — так и задумано по регрессии.
5. (Пункт 2, мелочь) Строка подсказки в коде «Встаньте в кадр и повторите» (MainWindow.cs:596),
   в чек-листе процитирована как «повторить».

## Числа сборки и тестов

- Сборка: dotnet build C:/work/dancelab-wt/critic-b/DanceLab.sln -v q -nologo -p:NuitrackNet=C:/work/dancelab/data/third_party/nuitrack-sdk/Nuitrack/lib/csharp/nuitrack.net.dll — Предупреждений: 0, Ошибок: 0.
- Тесты: dotnet test C:/work/dancelab-wt/critic-b/DanceLab.sln -p:NuitrackNet=… :
  DanceLab.Voice.Tests — не пройдено 0, пройдено 7, пропущено 1, всего 8;
  DanceLab.Core.Tests — не пройдено 0, пройдено 299, всего 299;
  DanceLab.Capture.Tests — не пройдено 0, пройдено 45, всего 45;
  DanceLab.View.Tests — не пройдено 0, пройдено 132, пропущено 1, всего 133.

## Хронология отчёта

- 00:36 МСК — пункты 1-10 и 12 проверены и записаны; пункт 11: pregame и catalog FAIL (свежий прогон), ui и duo ждут свежих строк.

## Дополнение 00:37 МСК: свежие строки ui и duo пришли

- ui [02:34:03.782 машинного = 00:34:03 МСК] RESULT: FAIL — «Старт» при суррогате сессии открывает
  ожидание начальной позы (gate=False, paused=True, pos=2.305s); экран ожидания начальной позы
  показан (Root=Collapsed); без человека в кадре подсказка «Войдите в кадр целиком» (подсказка=пусто);
  отсчёт во время ожидания не идёт (осталось=3); стойка за 2 секунды не запускает отсчёт
  (gate=False, осталось=1); подсказка ожидания называет несовпадающие конечности (подсказка=пусто);
  карточка записи открыта для показа (screen=Menu); «Старт» карточки найден перед предложением
  показа (кнопка=False); исключение: NullReferenceException.
- duo [02:34:26.228 машинного = 00:34:26 МСК] RESULT: PASS.

Итог пункта 11 по свежему прогону 00:33-00:35 МСК: pregame FAIL, ui FAIL, duo PASS, catalog FAIL —
неверно (ожидалось четыре PASS). Три регрессии из четырёх падают, две из них с
NullReferenceException в сценарии (pregame — решатель полной настройки не сошёлся на демо-лучах,
ui — «Старт» с суррогатом сессии).

Строка «пункт 11» таблицы выше уточнена этим дополнением: вердикт «неверно», подтвердил только duo.
