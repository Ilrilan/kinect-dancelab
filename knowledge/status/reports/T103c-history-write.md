# T103c: запись попытки в историю профиля (player_trial)

Задача: окно player_trial пишет попытки (оконченные и прерванные) в историю
профиля, удаляет историю вместе с профилем, текст подтверждения удаления;
шаги регрессии pregame.

Спека: specs/player/trial-history.md (разделы: сценарии S1-S4, Contract 2
«Запись попытки», 1 «Файлы», 8 «Тесты» — второй абзац).
Файлы: tools/player_trial/MainWindow.cs, tools/player_trial/PreGameChrome.cs.
Классы ядра: TrialAttempt, TrialHistory (готовы, не менять).

## Ход работы

- [x] Прочитана спека и факты кода
- [x] Правки MainWindow.cs (поле attemptOpen, AppendAttempt, 5 точек вызова, DeleteHistoryFile)
- [x] Правка PreGameChrome.cs (MakeDeleteConfirm, вторая строка)
- [x] Шаги регрессии pregame (шаг 9, проверки 9a-9e)
- [x] dotnet build DanceLab.sln — 0 предупреждений, 0 ошибок (после двух итераций:
      гейт attemptOpen в AppendAttempt забыли добавить — поймал CS0414; CS8604 —
      net48-сборки не дают поток nullable через IsNullOrEmpty, поставлен
      profileId! под гейтом; CS0128 — конфликт с существующим savedProfiles)
- [x] dotnet test DanceLab.sln — 304 из 304 (View 56, Core 196, Capture 45, Voice 7)
- [x] dotnet test DanceLab.sln — перепрогон подтверждён: 304 из 304
      (View 56, Core 196, Capture 45, Voice 7), 0 не пройдено
- [x] Регрессия pregame — все PASS: 95 проверок, 0 FAIL, RESULT: PASS
      (data/preview/trial-regress-pregame.log, прогон 20:46:05-20:46:35, 30 с;
      проверки истории 9a-9e — PASS)
- [x] git status — этой задачей меняются только MainWindow.cs, PreGameChrome.cs и
      этот файл статуса; в дереве есть чужие незакоммиченные файлы параллельной
      работы (knowledge/status/reports/T106a-music-speed-tool.md,
      tools/aist_import/music_speed.py) — не этой задачи, не тронуты

## Итоговый отчёт (завершение после сбоя, 2026-12-17)

Код предыдущего исполнителя цел и доделок не потребовал: дифф сверён с
контрактом (specs/player/trial-history.md, раздел 2) и фактами кода. Поле
attemptOpen (MainWindow.cs:351), AppendAttempt (:1274) с гашением флага и
порогом трети, точки вызова: BackToLibrary:1115, FinishPlayback:3463,
RestartFromZero:3757, StopNow:4078; attemptOpen поднимается на первом
оценённом кадре (:1916), гасится в LoadRecord (:1360); DeleteHistoryFile в
DeleteProfile (:1183); вторая строка подтверждения удаления
(PreGameChrome.cs, MakeDeleteConfirm). Сигнатуры TrialAttempt/TrialScore/
TrialHistory.Append/Load сверены с src/DanceLab.Core — совпадают.

Числа:
- dotnet build DanceLab.sln — 0 предупреждений, 0 ошибок.
- dotnet test DanceLab.sln — 304 из 304: View 56, Core 196, Capture 45,
  Voice 7, не пройдено 0.
- Регрессия pregame (--seq gLO_sBM_cAll_d14_mLO5_ch01 --ui game --no-sensor):
  95 проверок PASS, 0 FAIL, RESULT: PASS (20:46:35.444), 30 с. Новые проверки
  шага 9: оконченная попытка — одна строка done=True total=0.72 errors=3
  speed=1, покрытие 0.8 (среднее 24/30); рестарт после записи не добавляет;
  выход до трети (clock=0.00 из треть=2.46) строки не даёт; после перемотки на
  половину (clock=3.68) — строка done=False sec=3.68; подтверждение удаления
  говорит про историю; удаление профиля удаляет файл истории.

Запуск регрессии (важно): команда с позиционным seq из брифа регрессию не
запускает — Parse читает seq только из --seq (Program.cs:272), а без --ui game
сценарий pregame не вызывается вовсе (ветка `opts.Ui == "game"` в
ApplyStartup, MainWindow.cs:1546; умолчание --ui debug — окно живёт как обычная
проба и не закрывается; журнал при этом не пишется никогда — он пишется одним
куском в конце сценария, MainWindow.cs:6109). Первый прогон с командой брифа
завис в таком «вечном» окне на ch02 — процесс убит (PID 8348), перезапуск с
`--seq gLO_sBM_cAll_d14_mLO5_ch01 --ui game --regress pregame --no-sensor`
прошёл за 30 с. Утренние прогоны в журнале (seq=ch01, 18 с, без шага 9 —
старый бинарник до сборки 16:35) подтверждают, что предыдущий исполнитель
запускал с теми же флагами.

Рабочие файлы профилей регрессия не трогает: data/profiles/ не существовало до
и не появилось после; шаг 9 использует %TEMP%\player_trial_regress_history и
удаляет его в finally (проверено — каталога нет); собственное временное
хранилище сценария data/preview/pre-game/profiles-regress.json обновилось, как
и задумано (хранилище регрессии, не рабочее).

Решения исполнителей:
- Прежний исполнитель: AppendAttempt всегда гашит attemptOpen (вызов = конец
  попытки), отдельного присваивания в RestartFromZero нет; длительность танца —
  время последнего кадра эталона (TrackDurationSec); для записи без каталога —
  стиль/класс/номер разбираются из имени, как в GameTrackTitle; SayDebug —
  печать и в журнал, и в статус; ошибки записи истории и удаления файла игру
  не прерывают; шаг 9 задаёт оценку руками (без сенсора скоринга нет), часы —
  позиция носителя media.Position; дополнительная проверка 9d «носитель
  перемотан дальше трети» (WaitFor до 3 с).
- Этот исполнитель: только завершение проверки и этот отчёт; код не менялся.

## Лог

Прочитаны спека (S1-S4, Contract 1, 2, 8), факты кода (пункты 1, 2, 3, 7, 8),
TrialAttempt.cs, TrialHistory.cs. Ключевые точки в MainWindow.cs: поле lastScore:346,
скоринг 1787-1792, FinishPlayback 3323-3339 (finalDurationSec:3336), BackToLibrary
1106-1115, RestartFromZero 3628-3666, StopNow 3948-3974, LoadRecord 1221+ (сброс
1234-1237), DeleteProfile 1173-1178, ClockSeconds 3243-3262, TitleEntry 2264,
MakeDeleteConfirm PreGameChrome:1801. Длительность танца у окна: время последнего
кадра эталона track.Frames[last].TSec (используется на тике :1661-1662).
Отладочная печать окна: saySink (журнал, :3075) + SetStatus (образец ошибки
сохранения профилей :1214).

План правок: поле attemptOpen; AppendAttempt(done, sec) с гашением флага и
третьей танца для прерванной; точки вызова в 5 методах; DeleteHistoryFile в
DeleteProfile; вторая строка в MakeDeleteConfirm; шаг 9 регрессии pregame
(временный профиль в %TEMP%, оценка руками, часы — позиция носителя).

## Продолжение после сбоя (2026-12-17, второй исполнитель)

Дифф прочитан целиком: код цел — оборванных методов нет, дубликатов нет.
Проверено: 1 определение AppendAttempt, 1 блок шага 9, 1 правка MakeDeleteConfirm;
точки вызова AppendAttempt — BackToLibrary:1115, FinishPlayback:3463,
RestartFromZero:3757, StopNow:4078; attemptOpen поднимается на скоринге:1916,
гасится в LoadRecord:1360 и в самом AppendAttempt; сигнатуры TrialAttempt,
TrialScore, TrialHistory.Append/Load сверены с src/DanceLab.Core. Доделывать
ничего не пришлось. Рабочего data/profiles/ перед прогоном не существует —
проверка «регрессия не трогает рабочие файлы» будет по отсутствию каталога
после прогона. Перепрогон сборки и тестов запущен для подтверждения.
