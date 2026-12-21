# Критик, партия 10: повтор по записям без пометки лица — прежнее правило «в кадре один человек» (T132b)

Копия `C:\work\dancelab-wt\crit9` на e9c6a3e («до» — d72f33b). Чек-лист ведущего проекта — 8 пунктов, бюджет 12 минут; отчёт получен в 14:52 мск. Вердикт: заливать можно. Независимый прогон в копии: сборка 0 ошибок и 0 предупреждений; тесты решения одним вызовом — View 595, Capture 57, Core 508 и 2 штатных пропуска, Voice 9 и 1 штатный пропуск.

Повтор по записям владельца у ведущего проекта (основная папка на e9c6a3e, `--regress capture`): «movements» — 6 проверок из 6 (кивков 7, покачиваний 9 — те же секунды, что в прогоне 20.12); «pointing» — 5 из 5.

Разбор замечаний ведущим проекта (21.12.2026, 14:52 мск):
- замечание (пункт 5): неполнота формулировки чек-листа ведущего — не названо удаление прежнего факта `Replay_OldRecordingWithoutMark_NoAngles_CoarseHeadPathStays` (заменён двумя фактами: запись без пометки с одним человеком — углы есть; с двумя — углов нет); код и арифметика фактов 9 → 10 подтверждены.

## Отчёт критика, партия 10 — T132b, копия C:\work\dancelab-wt\crit9 на e9c6a3e

**Подтверждено**

1: подтверждено — `git diff --numstat d72f33b e9c6a3e -- tools/player_trial/PlayerSession.cs` → `8  6`. Дифф ровно три ханка: условие (`if (faceBodyId.HasValue)` → `if (faceBodyId.HasValue && other.ContainsKey("faceBodyId"))`, сейчас строка 210), комментарий в `else if` (1 строка → 2, сейчас 220–221), XML-комментарий над методом (4 строки → 5, сейчас 188–192). Других изменений нет.

2: подтверждено по коду e9c6a3e — (а) PlayerSession.cs:210–217: ключ есть → `TryReadFaceBodyId` (чужое/нечитаемое → false, строки 213–216, 243–255); тело ветки идентично d72f33b (проверено `git show d72f33b`). (б) 218–223: ключа нет → `else if` → один человек → чтение углов (225–237 → true); на d72f33b здесь была ложь (`if (faceBodyId.HasValue)` → `TryReadFaceBodyId` без ключа → false). (в) 218–222: ключа нет, `Users.Count != 1` → false; на d72f33b тоже ложь. (г) номер не задан → условие 210 ложно → тот же `else if`, как d72f33b.

3: подтверждено — `TryGetUser` PlayerSession.cs:153–171 не менялся (в диффе ханка нет), строка 164: `if (faceValid && (faceBodyId == null || faceBodyId == id))` — углы только телу с id = номеру игрока. Источник номера: MainWindow.Capture.cs:128 `playerPicker.PlayerId`; src/DanceLab.Core/Play/PlayerPicker.cs:168 `PlayerId => _player.Id`; slot.Id присваивается из `person.Id` (PlayerPicker.cs:317), а `PersonAt` строится с `u.Id` из `frame.Users` (MainWindow.Capture.cs:179) — номер игрока = TrackedUser.Id.

4: подтверждено — KinectPoseSource.cs:344–355: `faceTracked` = fresh (345), углы и `faceBodyId` пишутся только внутри `if (fresh)` (348–355), `faceBodyId` — только при `IsTrackingIdValid` (352–354). Живой кадр со свежим лицом всегда имеет ключ → случай (а); не свежее — ключа и углов нет, `faceTracked=false` отсекает на PlayerSession.cs:225.

5: подтверждено — на e9c6a3e 10 `[Fact]`, на d72f33b 9. Добавлены оба названных факта (строки 156, 171); переименование `RecordingWithoutBodyMark_False_Zeros` → `RecordingWithoutBodyMark_SingleUser_True_SameValues` (строка 92) с `Assert.True` (96). Остальные 7 фактов не менялись — ханки диффа покрывают только шапку класса (9–19), переименованный факт (89–100) и блок replay (153–188).

6: подтверждено — факт 1: строка 163 кадр на 1 человека без пометки, 162 `session.FaceBodyId = PlayerId`, 165–167 `TryGetUser(PlayerId)` истина и углы -12.5/27.25 (истина `TryReadFaceAngles` доказана через подмешивание, PlayerSession.cs:164–166). Факт 2: 175–178 `Assert.False` и нули; 185–187 у позы игрока `HeadYawDeg`/`HeadPitchDeg` — `IsNaN`.

7: подтверждено — python-проверка байтов: PlayerSession.cs 306 CRLF, 0 LF-only, 0 CR-only, BOM=false, UTF-8 валиден; PlayerSessionFaceTests.cs 229 CRLF, 0 LF-only, BOM=false, UTF-8 валиден.

8: подтверждено — `dotnet build .../crit9/DanceLab.sln -v q -nologo -p:NuitrackNet=...`: «Предупреждений: 0, Ошибок: 0». `dotnet test --no-build`: View 595 пройдено / 0 не пройдено / 0 пропущено; Core 508 / 0 / 2; Capture 57 / 0 / 0; Voice 9 / 0 / 1 — все числа совпали с ожиданием ведущего.

**Неверно или неточно**

Пункт 5 (неполнота формулировки, не ошибка кода): чек-лист не упомянул удаление факта `Replay_OldRecordingWithoutMark_NoAngles_CoarseHeadPathStays` (на d72f33b — строка 154 файла тестов). Без этого удаления арифметика 9 → 10 не сходится: 9 − 0 + 2 новых = 11. Удаление подтверждено диффом (`-public void Replay_OldRecordingWithoutMark_NoAngles_CoarseHeadPathStays`). На вердикт по коду не влияет.

**Пропущено**

Нет.

Полный прогон: `dotnet build DanceLab.sln -v q -nologo -p:NuitrackNet=...` — 0 ошибок / 0 предупреждений; `dotnet test DanceLab.sln --no-build -p:NuitrackNet=...` — 1169 пройдено, 0 не пройдено, 3 пропущено (View 595, Core 508+2, Capture 57, Voice 9+1).
