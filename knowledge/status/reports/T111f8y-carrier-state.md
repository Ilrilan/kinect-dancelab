# T111f8y: правило 10 выносов из AttemptFeature — состояние носителей в CarrierState

Статус: выполнено 22.12.2026, около 14:09 мск.
Бриф: .pm/task.md, копия репо C:\work\dancelab-wt\t111f8y, HEAD f82fb8f.

План: CarrierState.cs -> MainWindow.cs поля -> пересылки -> CreateAttemptFeature -> IAttemptHost -> AttemptFeature -> MediaFeature комментарии -> тесты -> доказательства -> сборка и тесты.

Ход:
- Создан tools/player_trial/Features/CarrierState.cs (12 свойств, шапка по образцу RestartState.cs), EOL нормализованы в CRLF.
- MainWindow.cs: 12 полей заменены свойствами-пересылками, добавлено поле carrierState с заголовком; часы, поля неудач, счётчики событий не тронуты.
- MainWindow.Play.cs: carrierState добавлен в new AttemptFeature(...), 12 явных реализаций IAttemptHost сняты, MusicTailClock/FallbackClock остались.
- IAttemptHost.cs: 12 членов сняты, комментарий-заголовок заменён на «часы носителей».
- AttemptFeature.cs: поле carrierState, параметр и присваивание конструктора, 12 пересылок перецелены на carrierState; часы остались на host.
- MediaFeature.cs: только два комментария.
- Тесты: StubAttemptHost (поля и 12 членов сняты, CarrierStateValue добавлен), 7 файлов с new AttemptFeature получили host.CarrierStateValue, AttemptStepTests 4 строки MediaOkValue -> CarrierStateValue.MediaOk.
- EOL: все правленные файлы CRLF/UTF-8 без BOM/перевод в конце (скрипт .pm/eol.cjs).
Дальше: доказательства 9-11, сборка и тесты (пункт 12).

Доказательства 9-11 (скрипт .pm/checks.cjs):
- git diff --numstat: 13 изменённых файлов + 2 новых (CarrierState.cs, отчёт); запрещённых файлов в диффе нет (Media/Card/Views/Advisor/Startup/Input/Duo, AttemptRestart/RestartMedia/AttemptPlayback, IRestartOwner/IPlaybackOwner, RecordCardFeature/ViewsFeature/HistoryFeature, Regression/, Shots/ — отсутствуют).
- Поиск: объявлений полей окна с 12 именами — 0; свойств-пересылок «private <тип> <имя> { get => carrierState.» — ровно 12; имён членов (с прописной) в IAttemptHost.cs — 0; «host.<Имя>» в AttemptFeature.cs — 0; «new CarrierState()» в tools/player_trial — ровно 1 (MainWindow.cs:255, поле окна).
- Обработчики media/media2/speedMedia (HEAD-строки 1243-1400, 158 строк) совпадают построчно с текущим файлом (найдены со сдвигом +4, строка 1247); TickCore (79 строк), ClockSeconds (28), GuardRestartClock (36) в MainWindow.Startup.cs идентичны HEAD.
- Строки кода (без комментариев и пустых): IAttemptHost.cs 46→34; AttemptFeature.cs 701→704; MainWindow.cs 1181→1182; MainWindow.Play.cs 168→156; StubAttemptHost.cs 95→77. Все пять ожиданий совпали.
Дальше: сборка и тесты.

Сборка и тесты (пункт 12):
- dotnet build DanceLab.sln -p:NuitrackNet=... : Build succeeded, 0 Warning(s), 0 Error(s).
- dotnet test DanceLab.sln --no-build -p:NuitrackNet=... : View 808 passed / 0 failed; Core 602 total (600 passed, 2 skipped); Capture 57 passed / 0 failed; Voice 10 total (9 passed, 1 skipped). Все четыре ожидания совпали.

Статус: выполнено. Все 8 пунктов «Что сделать» и 4 пункта «Доказательства» подтверждены.
Примечание: в свойствах-пересылках окна завершающие комментарии полей не дублировались — строки после замены взяты дословно из брифа («Строки после замены»), перенесённые комментарии-назначения живут в CarrierState (пункт 1 брифа).
