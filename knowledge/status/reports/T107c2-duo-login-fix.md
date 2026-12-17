# T107c2 — доработка входа вдвоём (первый контур T107c)

Статус: сделано (17.12.2026 23:41 — 18.12.2026 00:03 МСК); принято первым контуром 18.12.2026 в 00:11
(сборка 0/0, тесты 347, регрессия duo 31 из 31, pregame 132 из 132, три снимка просмотрены);
два хвоста переданы в T107c3 (мерки правого игрока в его профиль, «Отмена» карточки создания места).
Начато: 17.12.2026, 23:41 МСК

## Бриф
- Спека: `specs/player/trial-duel.md` (Contract → 4. Окно, «Вход» с уточнением первого контура, «Демонстрация без сенсора», раздел 5, Tasks).
- Файлы: `tools/player_trial/MainWindow.cs`, `PreGameChrome.cs`, `Program.cs`.
- 7 пунктов: живой вход по числу людей, смена режима, результат места, выбор/новый профиль для места, колонка сцены, регрессия `--regress duo`, снимок `login-duo-result`.

## Ход работы
- Прочитаны спека trial-duel.md, отчёт T107c, MainWindow.cs (поля duo, ShowLogin/ResetDuoLogin,
  UpdateRitual/DuoLoginEngaged, StepRitualDuo/DuoLineText, EnterDuo/EnterSolo/StartDuoDemo,
  ApplyStartup, RunDuoRegression), PreGameChrome.cs (сцена входа вдвоём 640+12margin,
  SetLoginDuo/SetRitualDuo/UpdateLoginDuo/MakeDuoSideRow, RebuildLoginButtons, Show),
  Program.cs (Options, --players, --regress duo, --game-state).
- Дефект сцены подтверждён расчётом: duo-рамка Width=640 + Margin 12+12 = 664 при колонке
  ~632 на окне 1265 (две Star-колонки) — правый край обрезается.
- План правок: PreGameChrome (дуо-панель с кнопками по состоянию места, «Войти вдвоём»
  на одиночном результате, сцена 600=180/240/180, свойства для регрессии) → MainWindow
  (DuoLoginEngaged без opts.Players, UpdateLoginMode/SwitchLoginMode, пины мест
  duoSlotProfiles, «Это я»/«Выбрать профиль»/«Новый профиль» для места, EnterDuo/EnterSolo
  по пинам, login-duo-result, регрессия) → Program.cs (login-duo-result).
- Код написан: PreGameChrome.cs — перечисление DuoSlotButtons, события DuoSlotAccepted/
  DuoSlotProfile/DuoSlotNewProfile/DuoJoinRequested, SetDuoJoinOffer, RebuildLoginButtons с
  «Войти вдвоём», SetRitualDuo с кнопками мест и playVisible, UpdateLoginDuo с rebuild
  рядов, сцена 600 (180/240/180), OpenNewProfileScreen публичный, свойства LoginDuoMode/
  LoginDuoSideButton/LoginDuoSceneFrameBounds/LoginSceneColumnWidth; MainWindow.cs — поля
  duoSlotProfiles/duoSlotChoosing/duoSlotCreating/duoDemoMatchKind/lastDuoViews+poses+floor,
  DuoLoginEngaged по preGame.LoginDuoMode, UpdateLoginMode, SwitchLoginMode, ResetDuoLogin
  с пинами, StepRitualDuo (авто-пин узнанного, выключение duo при отсутствии тел дольше
  GraceSec, хвост через UpdateDuoLoginPanel), DuoLineText/DuoSlotButtonsFor, EnterDuo/
  EnterSolo по пинам, AcceptDuoSlot/OpenDuoSlotProfiles/OpenDuoSlotNewProfile, ветки duo в
  SelectProfile/CreateProfile, CloseProfiles чистит флаги, ApplyStartup login-duo-result,
  RunDuoRegression переписана (10 шагов, хранилище во временном каталоге); Program.cs —
  login-duo-result, WithPlayers удалён (не нужен).
- Сборка после правок: 0 предупреждений, 0 ошибок.
- Первый прогон регрессии duo нашёл дефект проверки: у кнопок GameStyle Content — TextBlock,
  а не строка; FindDuoButton научен читать (Content as string) ?? (Content as TextBlock)?.Text
  (прецедент — FindButtonStartingWith регрессии catalog). Второй прогон: все проверки PASS.
- Регрессия duo: 31 PASS, 0 FAIL, RESULT: PASS, код выхода 0 (хранилище сценария в
  %TEMP%\player_trial_regress_duo\profiles.json, data/preview не пишется; старый файл
  data/preview/pre-game/profiles-regress-duo.json удалён).
- Регрессия pregame: 132 PASS, 0 FAIL, RESULT: PASS (как до правок), код выхода 0.
- Тесты: Core 219, View 76, Capture 45, Voice 7 — все прошли (числа как до правки).
- Сборка финальная: dotnet build-server shutdown; dotnet build DanceLab.sln — 0/0.
- Снимки сняты по одному окну (--ui game): login-duo.png, login-duo-result.png (вариант
  «правый без совпадения», часы стоят), record-duo.png — все процессы закрылись с кодом 0;
  глазами не оценивались (смотрит ведущий проекта).
- git status --short: изменены только tools/player_trial/MainWindow.cs, PreGameChrome.cs,
  Program.cs и этот файл статуса; ядро, слой вида и спеки не тронуты. Не коммитить.
- В tasklist нет player_trial.exe и MSBuild.exe.

## Решения на своё усмотрение

- Режим входа ведут два метода окна: UpdateLoginMode (в тике одиночного пути: два человека
  и больше — при неоконченном счёте одиночного SwitchLoginMode(toDuo: true), при оконченном —
  SetDuoJoinOffer(true), кнопка «Войти вдвоём» в ряду кнопок результата) и StepRitualDuo
  (оба места пусты дольше RitualTracker.GraceSec в живом входе — SwitchLoginMode(toDuo: false)).
  SwitchLoginMode сбрасывает оба счёта (одиночный и два парных), часы и строки мест.
- DuoLoginEngaged в живом режиме возвращает preGame.LoginDuoMode (единственный источник
  режима — PreGameChrome.duoLoginOn); аргумент opts.Players больше не читается нигде в
  пути входа; Options.WithPlayers удалён (шаг «--players 1» заменён одиночным демо-входом).
- Закрепление профиля за местом — duoSlotProfiles[side]: узнанный (сходство >= KnownAt)
  закрепляется сам при конце счёта; «Это я», «Выбрать профиль» и «Новый профиль» закрепляют
  через AcceptDuoSlot / ветки duo в SelectProfile и CreateProfile. Закрепление в памяти;
  запись в хранилище не дублируется: левый входит через EnterAs (мерки пишутся там, как
  сегодня), правый в хранилище мерок не получает, а созданный правым профиль пишется в
  список с прежним текущим. «Играть вдовоём» видна только при двух пинах; EnterDuo и
  EnterSolo читают пины и мерки места до ResetDuoLogin.
- Вариант узнавания демо-входа — duoDemoMatchKind (Normal / RightNoMatch / RightSuggest),
  действует только в демо (DemoDuoMatch); в RightSuggest сходство = середина между
  SuggestAt (0.15) и KnownAt (0.50).
- Строка предложения места сокращена до «Слева: похоже, вы Имя» (без хвоста «— подтвердите
  или выберите профиль»), как в брифе; строки переносятся по словам (TextWrapping.Wrap,
  ширина 360), кнопки результата — под строкой, «Войти одному» — в ряду со строкой.
- Кнопки мест строятся каждый UpdateLoginDuo (RebuildDuoExtraRow), как RebuildLoginButtons
  у одиночного входа; перечисление DuoSlotButtons (None/Solo/Confirm/Choose) живёт в
  PreGameChrome, окно передаёт его в SetRitualDuo.
- «Отмена» карточки создания профиля ведёт на сведения профиля (как в одиночном входе),
  «Назад» экрана профилей — на вход вдвоём (ProfileReturnScreen); флаги duoSlotChoosing/
  duoSlotCreating чистятся в CloseProfiles и при закреплении.
- Строки/кнопки панели пересчитываются методом UpdateDuoLoginPanel и вне тика (после
  закрепления профиля, смены режима): последние виды мест и позы хранятся в lastDuo*.
- Сцена входа вдвоём: колонки 180/240/180 (итог 600, с полями 626) вместо 190/260/190
  (640, с полями 664) — при окне 1265 колонка сцены 632.7; масштаб силуэтов считается от
  ширины колонки, как раньше. Проверка регрессии: рамка 12..614 внутри колонки 632.7.

## Не подтвердил / проблемы

- Живой прогон с сенсором не проводился (сенсора в этой среде нет): переключение входа на
  вдвоём при двух людях в кадре, выключение вдвоём после паузы и «Войти вдвоём» на
  одиночном результате проверены только логикой кода и демо-режимом регрессии.
- Вид снимков (налезания, размер силуэтов) не оценивался — по брифу снимки смотрит
  ведущий проекта; границы колонки проверены числами в регрессии (рамка 12..614 из 632.7).
- «Отмена» карточки создания возвращает на сведения профиля, а не сразу на вход вдвоём
  (как в одиночном входе); на вход вдвоём ведёт «Назад» экрана профилей — проверено регрессией.
