# T107c3 — хвосты первого контура вдвоём (мерки правого игрока, «Отмена» карточки, регрессия)

Статус: сделано (18.12.2026, 00:13-00:21 МСК; принято первым контуром в 00:24: сборка 0/0, тесты 347, duo 35 из 35, pregame 132 из 132)

Бриф: микрозадача T107c3 по спеке `specs/player/trial-duel.md` (Contract → «4. Окно», «Вход», Tasks).
Файлы: `tools/player_trial/MainWindow.cs`, при необходимости `PreGameChrome.cs`.

План:
1. Мерки правого игрока в `EnterDuo` — дописать версией в его профиль (как `EnterAs`), не делая текущим; `preGame.SetProfiles`.
2. «Отмена» карточки создания профиля места (`duoSlotCreating`) — возврат на вход вдвоём.
3. Опечатка «Играть вдовоём» → «Играть вдвоём» в `RunDuoRegression`.
4. Проверки регрессии `--regress duo` (см. бриф).

## Ход работы

- Прочитаны спека trial-duel.md (раздел 4, строка «Вход», Tasks T107c3), отчёт
  T107c2, MainWindow.cs (EnterDuo/EnterSolo/EnterAs, CreateProfile/SelectProfile/
  CloseProfiles/ResetDuoLogin, RunDuoRegression), PreGameChrome.cs (карточка
  правки профиля, Show/ProfileReturnScreen, свойства для регрессии),
  UserProfile.cs (Versions, WithVersion).
- Пункт 1: в EnterDuo правому игроку (duoSlotProfiles[1], duoRitualMeasures[1]
  валидны) мерки дописываются `WithVersion` до ResetDuoLogin, `profiles` с прежним
  текущим, затем `SaveProfiles()` + `preGame.SetProfiles(profiles)` — тот же
  способ, что у ветки duo в CreateProfile; в EnterAs левый входит как раньше,
  двойного дописывания нет (SelectProfile/CreateProfile duo-ветки мерки не пишут).
- Пункт 2: в PreGameChrome флаг `loginDuoCreateMode` (SetLoginDuoCreateMode,
  свойство LoginDuoCreateMode); «Отмена» панели правки при флаге вызывает
  ProfileClosed → CloseProfiles → Show(ProfileReturnScreen=вход); окно ставит
  флаг в OpenDuoSlotNewProfile, снимает в CloseProfiles, CreateProfile (duo) и
  ResetDuoLogin. Кнопке добавлено поле profileCancelButton +
  ProfileCancelButtonElement для регрессии.
- Пункт 3: «вдовоём» → «вдвоём», 7 вхождений в RunDuoRegression (замена
  replace_all по MainWindow.cs — вне регрессии вхождений не было).
- Пункт 4: в RunDuoRegression добавлены проверки: у «Гость» на одну версию
  мерок больше после «Играть вдвоём» (шаг 3); «Отмена» карточки создания
  возвращает на вход вдвоём с той же строкой правого места и duo-режимом,
  повторное «Новый профиль» снова открывает карточку, «Сохранить» возвращает
  на вход вдвоём (шаг 8). Ожидаю 35 проверок вместо 31.

(дальше — сборка и прогоны)

## Прогон и результаты

- `dotnet build-server shutdown`; `dotnet build DanceLab.sln` — 0 предупреждений,
  0 ошибок (перед тестами и повторно в конце).
- `dotnet test DanceLab.sln` — все проекты: Core 219, View 76, Capture 45,
  Voice 7, не пройдено 0 (числа как до правки).
- Регрессия duo (`--seq gLO_sBM_cAll_d14_mLO5_ch01 --ui game --regress duo
  --no-sensor --players 2`): 35 проверок, 35 PASS, 0 FAIL, `RESULT: PASS`
  (последняя строка журнала `data/preview/trial-regress-duo.log`, читалась
  скриптом как UTF-8), код выхода 0. Новые проверки:
  «мерки правого места дописались версией в „Гость“» — версий 2 (до: 1),
  текущий «Аня» (существующая проверка шага 3);
  «„Отмена“ карточки создания вернула на вход вдвоём без изменений» —
  screen=Login, duoMode=True, строка правого не изменилась;
  «повторное „Новый профиль“ снова открыло карточку создания» — PASS;
  «„Новый профиль“ правого вернул на вход вдвоём» — screen=Login, duoMode=True.
- Регрессия pregame (`--seq gLO_sBM_cAll_d14_mLO5_ch01 --ui game --regress
  pregame --no-sensor`): 132 проверки, 132 PASS, 0 FAIL, `RESULT: PASS`,
  код выхода 0 (число как до правки).
- `tasklist`: player_trial.exe и MSBuild.exe не остались.
- `git status --short`: изменены только tools/player_trial/MainWindow.cs и
  PreGameChrome.cs плюс этот файл статуса; ядро, слой вида, спеки не тронуты.
  Не коммитить. Старые журналы регрессий убраны в %TEMP%\pg_t107c3\.

## Решения на своё усмотрение

- Способ дописывания мерок правого — ветка duo в CreateProfile (SaveProfiles +
  SetProfiles с прежним текущим), а не ApplyProfiles: правый не становится
  текущим, библиотека не открывается. `WithLastUsed` правому не пишется —
  правый не «входит», узнавание в следующий раз работает по версиям мерок.
- Дописывание правого делается до EnterAs левого (EnterAs строит список из
  текущего хранилища и сохраняет правую правку) и до ResetDuoLogin (мерки и
  закрепления читаются до сброса).
- Флаг duo-создания живёт в PreGameChrome (loginDuoCreateMode +
  SetLoginDuoCreateMode/LoginDuoCreateMode) рядом с duoLoginOn; «Отмена» панели
  правки при флаге вызывает ProfileClosed — экран возврата решает CloseProfiles
  (ProfileReturnScreen=вход, строки мест и закрепления сохраняются). В
  одиночном входе поведение «Отмена» не изменилось.
- Флаг снимается окном в трёх местах чистки duoSlotCreating: CloseProfiles,
  ветка duo в CreateProfile, ResetDuoLogin.
- Дополнительная проверка «повторное „Новый профиль“ снова открыло карточку» —
  защита сценария: без неё неудачное переоткрытие увело бы CreateProfile в
  одиночную ветку и исказило бы хранилище.

## Не подтвердил / проблемы

- Живой прогон с сенсором не проводился (сенсора нет): ветка дописывания мерок
  правого при живом «Играть вдвоём» проверена демо-режимом регрессии.
- Вне брифа, не тронуто: та же опечатка «вдовоём» в PreGameChrome.cs — 7 мест
  (комментарии строк 355-359, 497-498, 1620, 1913-1914, 1934 и текст кнопки
  «Войти вдовоём» в строке 1917, видимый в UI). Бриф ограничивает правку
  типографики RunDuoRegression; на кнопку менять текст не стал — на неё,
  вероятно, завязаны проверки pregame-регрессии. Требует отдельного решения ПМ.
- Мерки «Гость» после «Играть вдвоём» в демо — это демо-мерки счёта (Match
  принудительный); в живом входе дописываются фактические мерки места, что
  соответствует спеке.


