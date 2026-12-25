# T111f8cl4: зачистка после шага 1 держателей и части входа

Дата: 2026-12-25. Статус: выполнено.

## Сделано

1. Пробелы после запятых, утилита comma_space.cjs. Пробный прогон: 9 файлов, 58 вставок, разбивка по файлам совпала с ожиданием ведущего (DuoLoginEntrance 8, DuoLoginHeadAnswers 1, DuoLoginProfiles 8, PreGameLogin 3, PreGameRitualProfiles 4, FlowLoginButtons 14, LoginBlockUpdater 4, LoginPanelFits.SuggestLogin 6, LoginRowStability 10). Рабочий прогон с --apply: APPLIED files 9, insertions 58. После применения искал вручную по шаблону строки с LoginScreenProbe и запятой без пробела: 0 пропусков утилиты (8 совпадений широкого шаблона оказались запятыми перед переводом строки, их трогать не нужно). Ручных правок запятых не потребовалось.
2. Пометки в держателях, правки руками (Edit):
   - tools/player_trial/Features/CarrierState.cs, строки 57-62: у SpeedSoundFailedFile, SpeedSoundFailedStep, SpeedSoundFailMessage, SpeedMediaOpenedCount, SpeedMediaFailedCount, SpeedSoundRetries снят хвост "// internal: ..." с разделителем, смысловой текст сохранён.
   - CarrierState.cs, строки 63-70: у CurrentVideoFile, PendingRestore, PendingResume, SwitchingCamera комментарий снят целиком; у CurrentVideoFile2 остался "открытый файл второй камеры; null: режим призрака (S133)"; у MusicEndSeconds, MusicTailClock, MediaEndedCount снят только хвост пометки.
   - tools/player_trial/Attempt/RestartState.cs, строка 36: у FallbackClock комментарий снят целиком.
   - Прежние члены до блока T111f8mw5 не тронуты (дифф начинается от строки 54).
3. tools/player_trial/LoginRitualState.cs, строка 20: "установщики двух свойств внутренние" заменено на "установщики четырёх свойств внутренние".

Самопроверка отступов (pairs_norm, требование wsonly 0):
- duo_ent: pairs 8, wsonly 0, unpaired 0
- duo_head: pairs 1, wsonly 0, unpaired 0
- duo_prof: pairs 8, wsonly 0, unpaired 0
- preg_login: pairs 3, wsonly 0, unpaired 0
- preg_ritual: pairs 4, wsonly 0, unpaired 0
- flow_login: pairs 14, wsonly 0, unpaired 0
- block_upd: pairs 4, wsonly 0, unpaired 0
- panel_fits: pairs 6, wsonly 0, unpaired 0
- row_stab: pairs 10, wsonly 0, unpaired 0
- carrier: pairs 14, wsonly 0, unpaired 0
- restart: pairs 1, wsonly 0, unpaired 0
- ritual: pairs 1, wsonly 0, unpaired 0
Диффы carrier, restart, ritual проверены глазами: менялись только комментарии, тела и объявления не тронуты.

Полная проверка copy_check.sh cl4-cleanup cl4: сборка без ошибок и предупреждений (0 Error(s), 0 Warning(s), build exit 0, test exit 0), четыре строки Passed!:
- DanceLab.Core.Tests: Failed 0, Passed 1085
- DanceLab.Capture.Tests: Failed 0, Passed 93
- DanceLab.Voice.Tests: Failed 0, Passed 22
- DanceLab.View.Tests: Failed 0, Passed 2480

## Неверно или неточно

Нет. Ожидания ведущего по утилите (9 файлов, 58 вставок, разбивка по файлам) и по числу пометок (14 в CarrierState, 1 в RestartState, 4 свойства в LoginRitualState) подтвердились кодом.

## Пропущено

Нет.


## Первый контур ведущего (21:09 мск)

Проверено по копии cl4-cleanup против базы 650a1e56.

- Порог по журналам копии: сборка без ошибок и предупреждений, четыре строки прохождений, отказов 0, вида 2480.
- Дифф: 12 файлов, 74 добавленные и 74 снятые строки, все строки парные, непарных нет.
- 58 пар: вставка пробела после запятой, объяснена механической подстановкой (запятая без пробела перед следующим знаком). Повторный пробный прогон утилиты на правленой копии даёт 0 вставок: пропусков нет.
- 16 пар: различие только в концевом комментарии, строки кода совпадают: пятнадцать строк держателей и одна строка LoginRitualState, прочитаны.
- Код поведения не менялся: в девяти файлах менялись только пробелы между аргументами вызовов, в трёх файлах только комментарии.

Принятые отклонения

- В CarrierState.cs после снятия пометок осталось прежнее выравнивание пробелов перед комментариями (по два-пять лишних пробелов у части строк). Бриф выравнивание не требовал; косметика, в список мелкой зачистки.

Расход: один исполнитель, 27 вызовов, около 0,45 миллиона токенов.
