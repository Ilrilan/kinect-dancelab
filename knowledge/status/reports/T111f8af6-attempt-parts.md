# T111f8af6: фича попытки, шаг 6 (корень композиции отдельно от фасада)

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/af6-parts (ветка af6-parts)

## План

1. Прочитать AttemptFeature.cs целиком, образец AttemptOwnerHost.cs и отчёт T111f8af5.
2. Составить таблицу сущностей и членов.
3. Вынести сборку графа в AttemptParts (internal sealed) + интерфейс IAttemptCoreActions.
4. Фича: конструктор прежний (22 параметра), parts = new AttemptParts(..., core: this), явные реализации IAttemptCoreActions.
5. Проверка: copy_check.sh af6-parts af6, самопроверка отступов (wsonly 0).

## Сделано

- Разобран AttemptFeature.cs (234 строки кода). Вынесена сборка графа объектов (флаги хода,
  два держателя поверхностей, тринадцать сущностей) в новый корень композиции.
- Новый файл tools/player_trial/Features/AttemptParts.cs (104 строки кода): internal interface
  IAttemptCoreActions (12 методов по фактическим лямбдам конструктора) и internal sealed class
  AttemptParts: приватные поля с прежними именами (state, flow, flags, stopPoseOps, startGateOps,
  playback, restart, videoFrame, userDisplay, pauseScreens, finalOverlay, liveRun, hudOps,
  commands, stageOps), внутренние свойства только для чтения (State, Flags, StopPoseOps,
  StartGateOps, Playback, Restart, VideoFrame, UserDisplay, PauseScreens, FinalOverlay, LiveRun,
  HudOps, Commands, StageOps); конструктор принимает те же 22 объекта, что фича, плюс core.
  Держатели (AttemptOwnerHost, AttemptOpsHost) построены локальными переменными (фича держала
  их полями, но вне конструктора они не читаются; поле дало бы предупреждение о неиспользуемом
  значении).
- Лямбды: 17 лямбд, звавших методы фичи, заменены на core.X (выбрано вместо прямых вызовов
  сущностей: одно место-переходник, тело метода фичи одно, поведение то же); лямбды, читавшие
  поля частей, читают поля AttemptParts (restart!.Restart, playback!.PauseFromStopPose,
  playback.Pause); две лямбды поверхностей фичи (Views.CurrentCamera, Card.BackToLibrary)
  разрешают переданные фабрики в момент вызова (views(), card()); CoverageOk заменена на
  comparison => host.CoverageOk(comparison) (закрытый метод фичи делал ровно это).
- AttemptFeature.cs (176 строк кода): конструктор прежние 22 параметра, хранит carrierState,
  media, countdownTimer, строит parts = new AttemptParts(..., core: this); класс реализует
  IAttemptCoreActions 12 явными реализациями по одной строке; все переходники фасада и явные
  реализации IAttemptActions читают parts.X; валидация flow перенесена в AttemptParts (та же
  строка flow ?? throw ArgumentNullException, исключение бросается при сборке графа, как прежде
  при конструировании фичи).
- Сняты поля фичи (не читаются внутри фичи, проверено поиском по файлу): host, game, flow,
  journal, restartState, media2, speedMedia, follower, playerPicker, soloBody, duoPlayers,
  cardFactory, mediaFactory, historyFactory, loginFactory, viewsFactory, sceneFactory и 13
  полей сущностей; сняты свойства Card, Media, History, Login, Views (читались только
  конструктором) и CoverageOk. Оставлены поля: parts, carrierState (mediaOk, musicEnded,
  CarrierHalted, Hold), media (CarrierAtEnd), countdownTimer (CountdownRunning).
- Тестов с новыми фактами нет (AttemptParts это сборка графа, по частному брифу).
- Размеры (locfile.cjs, без комментариев и пустых строк): AttemptFeature.cs 234 -> 176,
  AttemptParts.cs 104 (новый).
- dead_fwd2 по tools/player_trial: 3 unused в чужих файлах (MainWindow.Input.cs 1,
  PreGameChrome.Card.cs 2), в AttemptFeature.cs и AttemptParts.cs unused 0 (вашие файлы не
  трогал по запрету брифа).
- Самопроверка отступов pairs_norm: AttemptFeature.cs pairs 196, same 4, wsonly 0, differs 94,
  unpaired 98; AttemptParts.cs pairs 0, same 0, wsonly 0, differs 0, unpaired 0 (новый файл).
- Быстрая сборка PlayerTrial.csproj с -p:NuitrackNet=... : Build succeeded, без предупреждений.
  (Первая попытка сборки без свойства NuitrackNet падала на ссылке nuitrack.net: это параметр
  запуска, как в copy_check.sh, не ошибка кода.)

| Файл | До | После |
| --- | --- | --- |
| tools/player_trial/Features/AttemptFeature.cs | 234 | 176 |
| tools/player_trial/Features/AttemptParts.cs | нет | 104 |

Числа тестов до правок (ожидание частного брифа): Core 1085 (2 пропуска), Capture 93,
Voice 22 (1 пропуск), View (не названо). После задачи число фактов прежнее.

- Имена AttemptParts и IAttemptCoreActions проверены поиском до создания (grep по tools, src,
  tests): в проекте не встречались.
- Полная проверка copy_check.sh af6-parts af6: build exit 0, ошибок сборки 0, предупреждений нет;
  четыре строки Passed!:
  - Passed! Failed: 0, Passed: 1085, Skipped: 2, Total: 1087 - DanceLab.Core.Tests.dll (net48)
  - Passed! Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests.dll (net48)
  - Passed! Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll (net48)
  - Passed! Failed: 0, Passed: 2413, Skipped: 0, Total: 2413 - DanceLab.View.Tests.dll (net48)
  - test exit 0. Число фактов прежнее (Core 1085, Capture 93, Voice 22, View 2413).

## Неверно или неточно

- Частный бриф называет в AttemptFeature.cs «семь явных реализаций IAttemptActions»: в файле их
  18 (члены IAttemptActions), не семь. Правка не требуется, отмечено для точности.
- «Восемьдесят с лишним однострочных переходников»: фактически их около 70; порядок тот же.

## Пропущено

нет

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка af6): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2413 (без новых фактов), отказов 0.
- `AttemptParts.cs` прочитан не целиком: интерфейс, поля, свойства и сигнатура конструктора (первые 110 строк); тело конструктора сверено построчно сверкой строк. Отмечено честно; второй контур прочтёт файл целиком.
- Сверка строк (split_norm.cjs, префикс `parts.`, замена имён свойств на прежние имена полей): 58 строк старого файла, которых нет в новых, это объявление класса, снятые поля и свойства, строки конструктора (уехали в `AttemptParts`; лямбды стали вызовами `core.X`) и одна строка-ложное срабатывание замены имён (переходник `Restart`). Сверка отступов (pairs_norm.cjs): 0 пар, изменившихся только пробелами.
- Отступления исполнителя приняты: число явных реализаций `IAttemptActions` в брифе ведущий назвал неверно (семь вместо восемнадцати), на работу не повлияло.
- Замечание для архитектурного критика: `AttemptParts` это держатель графа с конструктором из 23 параметров (как и конструктор фичи); вопрос о группировке параметров открыт.
- Расход: 40 вызовов, около 1,42 миллиона токенов.
